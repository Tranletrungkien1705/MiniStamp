using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Unit Tests Wave 9 (12 màn port 1:1 V21) & Wave 8 Audit Fixes:
/// 1. W8 Audit Fix: InventoryBalance 6 cột mở rộng + Event_Event_Info MVC Update + FlagKey guard + 3 cột Spec + Tab_ThanhToan PmtStatus=CANCEL recalc
/// 2. W9 BizService (âm+dương): StampUserImportErr, BalanceLot/OutInstLot, ExportCross, MapCustomerAndArea, LoyaltyProgram
/// 3. W9 Anti-cycle parent (âm+dương): MstArea, MstCustomerGroup, MstCustomerSource
/// 4. W9 MVC Controllers: đủ 12 màn CHUA_CO
/// </summary>
public class Wave9Tests
{
    private static (AppDbContext db, IInBrandBizService biz, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new InBrandBizService(db), conn);
    }

    private static DefaultHttpContext MakeFormContext(Dictionary<string, StringValues> form)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.ContentType = "application/x-www-form-urlencoded";
        ctx.Request.Form = new FormCollection(form);
        return ctx;
    }

    // ── Wave 8 Audit Fix Tests ──────────────────────────────────────────────
    [Fact]
    public async Task W8Fix_InventoryBalance_6ExtraColumns_And_PartialUpdate()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var up = await biz.UpsertInventoryBalanceAsync(new InvInventoryBalance
            {
                InvCode = "KHO.HN", ProductCode = "PRD.W8",
                QtyTotalOK = 100m, QtyBlockOK = 10m,
                Qty = 100m, ValMixBase = 50000m, ValMixBaseDesc = 2000m, ValMixBaseAfterDesc = 48000m,
                TotalValMixBase = 5000000m, TotalValMixBaseDesc = 200000m, TotalValMixBaseAfterDesc = 4800000m
            });
            Assert.True(up.Ok);

            // Partial PUT chỉ cập nhật QtyTotalOK -> 6 cột mở rộng phải được giữ nguyên
            var patched = await biz.UpdateInventoryBalanceAsync(up.Data!.Id, new InventoryBalancePatch
            {
                QtyTotalOK = 120m,
                TotalValMixBaseAfterDesc = 5760000m
            });
            Assert.True(patched.Ok);
            Assert.Equal(100m, patched.Data!.Qty);
            Assert.Equal(2000m, patched.Data.ValMixBaseDesc);
            Assert.Equal(48000m, patched.Data.ValMixBaseAfterDesc);
            Assert.Equal(5000000m, patched.Data.TotalValMixBase);
            Assert.Equal(200000m, patched.Data.TotalValMixBaseDesc);
            Assert.Equal(5760000m, patched.Data.TotalValMixBaseAfterDesc);
        }
    }

    [Fact]
    public async Task W8Fix_EventInfo_MvcUpdate_FlagKeyGuard_And_3SpecColumns()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstCTEs.Add(new MstCte { CTECode = "CTE.W8", CTEDesc = "SX", FlagActive = "1" });
            db.MstKDEs.AddRange(
                new MstKde { KDECode = "KDE.LOT", KDEDesc = "Số lô", FlagOSOrgView = "1", FlagQuery = "1", FlagActive = "1" },
                new MstKde { KDECode = "KDE.QC", KDEDesc = "QC", FlagOSOrgView = "0", FlagQuery = "0", FlagActive = "1" }
            );
            db.CteKdes.AddRange(
                new CteKde { CTECode = "CTE.W8", KDECode = "KDE.LOT", FlagKey = "1", FlagOSOrgView = "1" },
                new CteKde { CTECode = "CTE.W8", KDECode = "KDE.QC", FlagKey = "0", FlagOSOrgView = "0" }
            );
            await db.SaveChangesAsync();

            var created = await biz.SaveEventAsync(new EventSaveRequest
            {
                EventNo = "EVT-W8-FIX", CTECode = "CTE.W8", UIStyleCode = "1",
                Specs = [new EventSpecLineReq { KDECode = "KDE.LOT", KDEValue = "LOT-01" }]
            });
            Assert.True(created.Ok);

            // Test âm: UpdateEventAsync bỏ trống FlagKey="1" -> ErridInBrand.Event_Event_Save_EventNotEnoughKeyValues
            var missingKey = await biz.UpdateEventAsync(created.Data!.Master.Id, new EventUpdatePatch
            {
                Specs = [new EventSpecLineReq { KDECode = "KDE.QC", KDEValue = "OK" }]
            });
            Assert.False(missingKey.Ok);
            Assert.Equal("ErridInBrand.Event_Event_Save_EventNotEnoughKeyValues", missingKey.ErrorCode);

            // Test dương: UpdateEventAsync đủ FlagKey -> giữ đủ FlagOSOrgView, FlagQuery, ctekde_FlagKey
            var updated = await biz.UpdateEventAsync(created.Data.Master.Id, new EventUpdatePatch
            {
                Specs =
                [
                    new EventSpecLineReq { KDECode = "KDE.LOT", KDEValue = "LOT-02" },
                    new EventSpecLineReq { KDECode = "KDE.QC", KDEValue = "PASS" }
                ]
            });
            Assert.True(updated.Ok);
            var lotSpec = updated.Data!.Specs.First(s => s.KDECode == "KDE.LOT");
            Assert.Equal("1", lotSpec.FlagOSOrgView);
            Assert.Equal("1", lotSpec.FlagQuery);
            Assert.Equal("1", lotSpec.ctekde_FlagKey);

            // Test MVC SaveEvent ở chế độ Xem/Sửa (eventNo đã tồn tại) + bind uiStyleCode
            var ctrl = new Event_EventController(db, biz)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = MakeFormContext(new Dictionary<string, StringValues> { ["EventStatus"] = "1" })
                },
                TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
            };
            var redir = await ctrl.SaveEvent("EVT-W8-FIX", "CTE.W8", null, "2", "Updated via MVC",
                ["KDE.LOT"], ["LOT-03"]);
            Assert.IsType<RedirectToActionResult>(redir);
            Assert.True(ctrl.TempData.ContainsKey("Success"));
            var reloaded = await db.EventEvents.AsNoTracking().FirstAsync(x => x.EventNo == "EVT-W8-FIX");
            Assert.Equal("2", reloaded.UIStyleCode);
            Assert.Equal("Updated via MVC", reloaded.Remark);
        }
    }

    [Fact]
    public async Task W8Fix_TabThanhToan_StatusCancel_RecalcsOrderTemp()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateOrderTempAsync(new OrdOrderTemp { OrderSRNoSys = "ORD-CAN-W8", OrderNo = "DH-CAN-W8" });
            await biz.SaveOrderTempDtlsAsync("ORD-CAN-W8", [new OrdOrderTempDtl { ProductCode = "TMP.1", QtyOrd = 10, UPOrd = 1000 }], null, null);
            var pmt = await biz.CreatePaymentOrderAsync(new PmtPaymentOrder { OrderNoSys = "ORD-CAN-W8", PmtMethodType = "BANK", PmtVal = 10000m });
            Assert.True(pmt.Ok);

            // Chỉ đổi PmtStatus = "CANCEL" với PmtVal = null -> phải recalc TotalValPmt về 0
            var cancel = await biz.UpdatePaymentOrderAsync(pmt.Data!.Id, new PaymentOrderPatch { PmtStatus = "CANCEL" });
            Assert.True(cancel.Ok);
            var ord = await db.OrdOrderTemps.AsNoTracking().FirstAsync(x => x.OrderSRNoSys == "ORD-CAN-W8");
            Assert.Equal(0m, ord.TotalValPmt);
            Assert.Equal(10000m, ord.TotalValRemain);
            Assert.Equal("PENDING", ord.PaymentStatus);
        }
    }

    // ── Wave 9 BizService Tests (Âm + Dương) ────────────────────────────────
    [Fact]
    public async Task W9_StampUserImportErr_Guards_And_PartialUpdate()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var badQty = await biz.SaveStampUserImportErrAsync(new StampImportErrSaveRequest
            {
                IF_SUIENo = "SUIE-T1", Qty = 0, IDNoUserRemarks = ["A001"]
            });
            Assert.False(badQty.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUserImportErr_Save_InvalidValue", badQty.ErrorCode);

            var dupLine = await biz.SaveStampUserImportErrAsync(new StampImportErrSaveRequest
            {
                IF_SUIENo = "SUIE-T1", Qty = 2, IDNoUserRemarks = ["A001", "A001"]
            });
            Assert.False(dupLine.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblInvalid", dupLine.ErrorCode);

            var ok = await biz.SaveStampUserImportErrAsync(new StampImportErrSaveRequest
            {
                IF_SUIENo = "SUIE-T1", Qty = 2, Remark = "Ca 1", IDNoUserRemarks = ["ID-001-REMARK", "ID-002-REMARK"]
            });
            Assert.True(ok.Ok);
            Assert.Equal(2, ok.Data!.Details.Count);

            var patch = await biz.UpdateStampUserImportErrAsync(ok.Data.Master.Id, new StampImportErrPatch { Qty = 5 });
            Assert.True(patch.Ok);
            Assert.Equal(5, patch.Data!.Qty);
            Assert.Equal("Ca 1", patch.Data.Remark);
        }
    }

    [Fact]
    public async Task W9_BalanceLot_And_OutInstLot_Validation_And_ExportCross()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "SP.LOT", Name = "SP Lot", ProductCode = "PRD.LOT", UnitCode = "CAI" });
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.W9", InvCodeOut = "KHO.1", IF_InvOutStatus = "PENDING" });
            await db.SaveChangesAsync();

            var lot = await biz.UpsertBalanceLotAsync(new InvInventoryBalanceLot
            {
                InvCode = "KHO.1", ProductCode = "PRD.LOT", ProductLotNo = "LOT-W9-01",
                QtyTotalOK = 50m, QtyBlockOK = 5m, ProductionDate = "2026-01-01", ExpiredDate = "2027-01-01"
            });
            Assert.True(lot.Ok);

            // Test âm: xuất vượt tồn lô
            var over = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.LOT",
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.1", ProductLotNo = "LOT-W9-01", Qty = 999m }]
            });
            Assert.False(over.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", over.ErrorCode);

            // Test dương: xuất lô hợp lệ
            var okLot = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.LOT",
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.1", ProductLotNo = "LOT-W9-01", Qty = 10m }]
            });
            Assert.True(okLot.Ok);
            Assert.Single(okLot.Data!);

            // ExportCross
            var ec = await biz.SaveExportCrossAsync(new InvOutExportCrossSaveRequest
            {
                IF_InvOutNo = "PXK.W9",
                Covers = [new InvOutExportCrossCoverReq { ProductCodeRoot = "PRD.LOT", InvCodeOutActual = "KHO.1", Qty = 10m, UPOut = 10000m, UPOutDesc = 1000m }]
            });
            Assert.True(ec.Ok);
            Assert.Equal(90000m, ec.Data!.Master.TotalValOutAfterDesc);
        }
    }

    [Fact]
    public async Task W9_SelfCycle_And_AncestorCycle_ParentGuards_Area_Group_Source()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            // 1. Area
            var a1 = await biz.CreateAreaAsync(new MstArea { AreaCode = "KV.A", AreaName = "Khu A" });
            var a2 = await biz.CreateAreaAsync(new MstArea { AreaCode = "KV.B", AreaCodeParent = "KV.A", AreaName = "Khu B" });
            Assert.True(a1.Ok && a2.Ok);

            var selfArea = await biz.CreateAreaAsync(new MstArea { AreaCode = "KV.SELF", AreaCodeParent = "KV.SELF", AreaName = "Self" });
            Assert.False(selfArea.Ok);
            Assert.Equal("ErridInBrand.Mst_AreaMarket_Create_InvalidAreaCodeParent", selfArea.ErrorCode);

            var cycArea = await biz.UpdateAreaAsync(a1.Data!.Id, new MstAreaPatch { AreaCodeParent = "KV.B" });
            Assert.False(cycArea.Ok);
            Assert.Equal("ErridInBrand.Mst_AreaMarket_Update_InvalidAreaCodeParent", cycArea.ErrorCode);

            // 2. CustomerGroup
            var g1 = await biz.CreateCustomerGroupAsync(new MstCustomerGroup { CustomerGrpCode = "NKH.A", CustomerGrpName = "Nhóm A" });
            var g2 = await biz.CreateCustomerGroupAsync(new MstCustomerGroup { CustomerGrpCode = "NKH.B", CustomerGrpCodeParent = "NKH.A", CustomerGrpName = "Nhóm B" });
            Assert.True(g1.Ok && g2.Ok);

            var cycGrp = await biz.UpdateCustomerGroupAsync(g1.Data!.Id, new MstCustomerGroupPatch { CustomerGrpCodeParent = "NKH.B" });
            Assert.False(cycGrp.Ok);
            Assert.Equal("ErrProductCenter.Mst_CustomerGroup_Update", cycGrp.ErrorCode);

            // 3. CustomerSource
            var s1 = await biz.CreateCustomerSourceAsync(new MstCustomerSource { CustomerSourceCode = "NG.A", CustomerSourceName = "Nguồn A" });
            var s2 = await biz.CreateCustomerSourceAsync(new MstCustomerSource { CustomerSourceCode = "NG.B", CustomerSourceCodeParent = "NG.A", CustomerSourceName = "Nguồn B" });
            Assert.True(s1.Ok && s2.Ok);

            var cycSrc = await biz.UpdateCustomerSourceAsync(s1.Data!.Id, new MstCustomerSourcePatch { CustomerSourceCodeParent = "NG.B" });
            Assert.False(cycSrc.Ok);
            Assert.Equal("ErrProductCenter.Mst_CustomerSource_Update", cycSrc.ErrorCode);
        }
    }

    [Fact]
    public async Task W9_MapCustomerAndArea_And_LoyaltyProgram_Guards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Customers.Add(new MstCustomer { CustomerCodeSys = "CSYS.1", CustomerCode = "KH1", CustomerName = "KH 1", FlagActive = "1" });
            db.Products.Add(new Product { Code = "SP.LY", Name = "SP Loyalty", ProductCode = "PRD.LY", FlagActive = "1" });
            await db.SaveChangesAsync();
            await biz.CreateAreaAsync(new MstArea { AreaCode = "KV.1", AreaName = "Khu vực 1" });

            var map = await biz.UpsertMapCustomerAndAreaAsync(new MapCustomerAndArea { CustomerCodeSys = "CSYS.1", MarketAreaCode = "KV.1" });
            Assert.True(map.Ok);
            Assert.Equal("Khu vực 1", map.Data!.mma_MarketAreaName);

            var badDate = await biz.SaveLoyaltyProgramAsync(new LoyaltyProgramSaveRequest
            {
                ProgramNo = "LP-01", ProgramName = "CT Lỗi ngày",
                EffDateProgramStart = "2026-12-31", EffDateProgramEnd = "2026-01-01"
            });
            Assert.False(badDate.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDateProgramStart_EffDateProgramEnd", badDate.ErrorCode);

            var okLp = await biz.SaveLoyaltyProgramAsync(new LoyaltyProgramSaveRequest
            {
                ProgramNo = "LP-01", ProgramName = "CT Tích điểm",
                EffDateProgramStart = "2026-01-01", EffDateProgramEnd = "2026-12-31",
                Details = [new LoyaltyProgramDtlReq { ProductCode = "PRD.LY", ValPoint = 25m }]
            });
            Assert.True(okLp.Ok);
            Assert.Single(okLp.Data!.Details);
        }
    }

    [Fact]
    public async Task W9_All12MvcScreens_RenderViewsSuccessfully()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await Seeder.SeedAsync(db);

            var r1 = await new EmailContentController(db).DatHangThanhCong(null) as ViewResult;
            Assert.Equal("DatHangThanhCong", r1?.ViewName);

            var r2 = await new ImportController(db, biz).ImportErrorData(null, null) as ViewResult;
            Assert.Equal("ImportErrorData", r2?.ViewName);

            var invOutCtrl = new InvF_InventoryOutController(db, biz);
            var r3 = await invOutCtrl.Info_InvF_InventoryOut(null) as ViewResult;
            Assert.Equal("Info_InvF_InventoryOut", r3?.ViewName);

            var r4 = await invOutCtrl.Lo(null, null, null, null, null) as ViewResult;
            Assert.Equal("Lo", r4?.ViewName);

            var r5 = await invOutCtrl.Load_Table_InvF_InventoryOutDtlExportCross(null, null, null, null) as ViewResult;
            Assert.Equal("Load_Table_InvF_InventoryOutDtlExportCross", r5?.ViewName);

            var r6 = await new Inv_InventoryVerifiedID_ActivateByTBHController(db, biz).LoadAreaByCustomer(null, null) as ViewResult;
            Assert.Equal("LoadAreaByCustomer", r6?.ViewName);

            var r7 = await new Mst_ProductController(db, biz).LoadData(null, null, null) as ViewResult;
            Assert.Equal("LoadData", r7?.ViewName);

            var r8 = await new Mst_LoyaltyProgramController(db, biz).LoadDataMst_Product(null, null, null) as ViewResult;
            Assert.Equal("LoadDataMst_Product", r8?.ViewName);

            var ldcCtrl = new LoadDataCustomerController(db, biz);
            var r9 = await ldcCtrl.LoadMst_Area(null, null, null) as ViewResult;
            Assert.Equal("LoadMst_Area", r9?.ViewName);
            var r10 = await ldcCtrl.LoadMst_Customer(null, null, null) as ViewResult;
            Assert.Equal("LoadMst_Customer", r10?.ViewName);
            var r11 = await ldcCtrl.LoadMst_CustomerGroup(null, null) as ViewResult;
            Assert.Equal("LoadMst_CustomerGroup", r11?.ViewName);
            var r12 = await ldcCtrl.LoadMst_CustomerSource(null, null) as ViewResult;
            Assert.Equal("LoadMst_CustomerSource", r12?.ViewName);
        }
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
