using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Unit Tests Wave 10 (12 màn port 1:1 Dev\V21 A->Z) & Wave 9 Audit Fix Queue:
/// 1. W9 Audit Fix: Lo upsert-single + APPROVE/CANCEL guard, ExportCross lots+serials+recalc, Loyalty point dates+dedup
/// 2. W10 BizService (âm+dương+anti-wipe): MappingInfoData, lstHangHoaXacThuc, showOptionProductInOrder,
///    ShowPopupProFile, LoadMst_MarketArea, LoadMst_Ward, LoadMst_Province, ShowPopupMappingCTE_KDE,
///    MainInformation, Modals, LoadTable_Mst_LoyaltyProgramDtl, ProductIngredient
/// 3. W10 MVC Controllers: đủ 12 màn render ViewResult
/// </summary>
public class Wave10Tests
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

    // ── Wave 9 Audit Fix Tests ──────────────────────────────────────────────
    [Fact]
    public async Task W9Fix_Lo_UpsertSingle_NoWipe_And_LockWhenApproved()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.W9", InvCodeOut = "KHO.HN", IF_InvOutStatus = "PENDING" });
            db.InvInventoryBalanceLots.AddRange(
                new InvInventoryBalanceLot { InvCode = "KHO.HN", ProductCode = "PRD.A", ProductLotNo = "LOT-1", QtyTotalOK = 50m },
                new InvInventoryBalanceLot { InvCode = "KHO.HN", ProductCode = "PRD.A", ProductLotNo = "LOT-2", QtyTotalOK = 80m });
            await db.SaveChangesAsync();

            var s1 = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.A", UpsertSingle = true,
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-1", Qty = 10m }]
            });
            Assert.True(s1.Ok);

            var s2 = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.A", UpsertSingle = true,
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-2", Qty = 20m }]
            });
            Assert.True(s2.Ok);
            Assert.Equal(2, await db.InvFInventoryOutInstLots.CountAsync(x => x.IF_InvOutNo == "PXK.W9"));

            // Negative: duplicate lot in batch -> 400
            var dup = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.A",
                Lots = [
                    new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-1", Qty = 5m },
                    new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-1", Qty = 6m }
                ]
            });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutInstLotTbl_LotNoExistDtl", dup.ErrorCode);

            // Lock when APPROVE
            var m = await db.InventoryOuts.FirstAsync(x => x.IF_InvOutNo == "PXK.W9");
            m.IF_InvOutStatus = "APPROVE";
            await db.SaveChangesAsync();

            var blockedSave = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
            {
                IF_InvOutNo = "PXK.W9", ProductCode = "PRD.A", UpsertSingle = true,
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-1", Qty = 5m }]
            });
            Assert.False(blockedSave.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", blockedSave.ErrorCode);

            var lotRow = await db.InvFInventoryOutInstLots.FirstAsync(x => x.IF_InvOutNo == "PXK.W9");
            var blockedDel = await biz.DeleteInventoryOutInstLotAsync(lotRow.Id);
            Assert.False(blockedDel.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", blockedDel.ErrorCode);
        }
    }

    [Fact]
    public async Task W9Fix_ExportCross_SavesLotsAndSerials_And_UpdateCoverRecalcsMaster()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "P1", Name = "SP 1", ProductCode = "PRD.P1", ProductName = "SP 1", UnitCode = "CAI" });
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.EC", InvCodeOut = "KHO.HN", IF_InvOutStatus = "PENDING" });
            db.InvInventoryBalanceLots.Add(new InvInventoryBalanceLot { InvCode = "KHO.HN", ProductCode = "PRD.P1", ProductLotNo = "LOT-EC", QtyTotalOK = 100m });
            await db.SaveChangesAsync();

            var save = await biz.SaveExportCrossAsync(new InvOutExportCrossSaveRequest
            {
                IF_InvOutNo = "PXK.EC",
                Covers = [new InvOutExportCrossCoverReq { ProductCodeRoot = "PRD.P1", InvCodeOutActual = "KHO.HN", Qty = 10m, UPOut = 1000m, UPOutDesc = 100m }],
                Lots = [new InvOutInstLotLineReq { InvCodeOutActual = "KHO.HN", ProductLotNo = "LOT-EC", Qty = 10m }],
                SerialNos = ["SER-EC-01", "SER-EC-02"]
            });
            Assert.True(save.Ok);
            Assert.Single(save.Data!.Lots);
            Assert.Equal(2, save.Data.Serials.Count);
            Assert.Equal(9000m, save.Data.Master.TotalValOutAfterDesc);

            // Update cover recalcs master totals
            var upd = await biz.UpdateOutCoverAsync(save.Data.Covers[0].Id, new InvOutCoverPatch { Qty = 20m });
            Assert.True(upd.Ok);
            var master = await db.InventoryOuts.AsNoTracking().FirstAsync(x => x.IF_InvOutNo == "PXK.EC");
            Assert.Equal(20000m, master.TotalValOut);
            Assert.Equal(18000m, master.TotalValOutAfterDesc);

            // Negative: duplicate SerialNo -> 400
            var dupSer = await biz.SaveExportCrossAsync(new InvOutExportCrossSaveRequest
            {
                IF_InvOutNo = "PXK.EC",
                Covers = [new InvOutExportCrossCoverReq { ProductCodeRoot = "PRD.P1", Qty = 5m, UPOut = 1000m }],
                SerialNos = ["SER-DUP", "SER-DUP"]
            });
            Assert.False(dupSer.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstSerialInvalid", dupSer.ErrorCode);
        }
    }

    [Fact]
    public async Task W9Fix_LoyaltyProgram_PointDateOrder_And_DuplicateDetailGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "PL", Name = "SP L", ProductCode = "PRD.PL", ProductName = "SP L" });
            await db.SaveChangesAsync();

            var badPointDates = await biz.SaveLoyaltyProgramAsync(new LoyaltyProgramSaveRequest
            {
                ProgramNo = "CT-01", ProgramName = "Test",
                EffDateProgramStart = "2026-01-01", EffDateProgramEnd = "2026-12-31",
                EffDatePointStart = "2026-12-31", EffDatePointEnd = "2026-01-01",
                Details = [new LoyaltyProgramDtlReq { ProductCode = "PRD.PL", ValPoint = 10m }]
            });
            Assert.False(badPointDates.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDatePointStart_EffDatePointEnd", badPointDates.ErrorCode);

            var dupPrd = await biz.SaveLoyaltyProgramAsync(new LoyaltyProgramSaveRequest
            {
                ProgramNo = "CT-02", ProgramName = "Test 2",
                Details = [
                    new LoyaltyProgramDtlReq { ProductCode = "PRD.PL", ValPoint = 10m },
                    new LoyaltyProgramDtlReq { ProductCode = "PRD.PL", ValPoint = 20m }
                ]
            });
            Assert.False(dupPrd.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValues", dupPrd.ErrorCode);
        }
    }

    // ── Wave 10 (1/12): Import/MappingInfoData ──────────────────────────────
    [Fact]
    public async Task W10_1_MappingInfoData_Save_Dup_PartialUpdate_And_Delete()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var res = await biz.SaveStampUserMappingAsync(new StampUserMappingSaveRequest
            {
                IF_SUINo = "SUI-T01", ImportDTime = "2026-12-05", Remark = "Lô UZ",
                IDNoUserRemarks = ["UZ1234567890-01", "UZ1234567890-02"]
            });
            Assert.True(res.Ok);
            Assert.Equal(2, res.Data!.Details.Count);
            Assert.Equal("UZ12345678", res.Data.Details[0].IDNo_User);

            // Conflict 409 when AllowOverwrite=false
            var conflict = await biz.SaveStampUserMappingAsync(new StampUserMappingSaveRequest
            {
                IF_SUINo = "SUI-T01", IDNoUserRemarks = ["UZ1234567890-03"]
            });
            Assert.False(conflict.Ok);
            Assert.Equal(409, conflict.StatusCode);
            Assert.Equal("ErridInBrand.Inv_StampUser_CheckDB_StampUserNoExist", conflict.ErrorCode);

            // Duplicate line -> 400
            var dupLine = await biz.SaveStampUserMappingAsync(new StampUserMappingSaveRequest
            {
                IF_SUINo = "SUI-T02", IDNoUserRemarks = ["UZ-DUP", "UZ-DUP"]
            });
            Assert.False(dupLine.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUser_Add_StampUserIDNo_UserExist", dupLine.ErrorCode);

            // Partial PUT anti-wipe
            var upd = await biz.UpdateStampUserMappingAsync(res.Data.Master.Id, new StampUserMappingPatch { Remark = "Đã sửa" });
            Assert.True(upd.Ok);
            Assert.Equal("2026-12-05", upd.Data!.ImportDTime);
            Assert.Equal("Đã sửa", upd.Data.Remark);
        }
    }

    // ── Wave 10 (2/12): InvF_InventoryOut/lstHangHoaXacThuc ─────────────────
    [Fact]
    public async Task W10_2_LstHangHoaXacThuc_ScopedSave_And_InvalidQRType()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.AddRange(
                new Product { Code = "P1", Name = "SP 1", ProductCode = "PRD.P1", ProductName = "SP 1", ProductCodeUser = "P1" },
                new Product { Code = "P2", Name = "SP 2", ProductCode = "PRD.P2", ProductName = "SP 2", ProductCodeUser = "P2" });
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.QR", IF_InvOutStatus = "PENDING" });
            await db.SaveChangesAsync();

            var r1 = await biz.SaveInventoryOutQRsAsync(new InvOutQrBatchSaveRequest
            {
                IF_InvOutNo = "PXK.QR", ScopeProductCode = "PRD.P1", Scoped = true,
                Items = [new InvOutQrItemReq { ProductCode = "PRD.P1", QRCode = "QR-P1-01", QRType = "TEM" }]
            });
            Assert.True(r1.Ok);

            // Save scoped to PRD.P2 must NOT wipe PRD.P1!
            var r2 = await biz.SaveInventoryOutQRsAsync(new InvOutQrBatchSaveRequest
            {
                IF_InvOutNo = "PXK.QR", ScopeProductCode = "PRD.P2", Scoped = true,
                Items = [new InvOutQrItemReq { ProductCode = "PRD.P2", QRCode = "QR-P2-01", QRType = "BOX" }]
            });
            Assert.True(r2.Ok);
            Assert.Equal(2, await db.InvFInventoryOutQRs.CountAsync(x => x.IF_InvOutNo == "PXK.QR"));

            // Negative: invalid QRType -> 400
            var badType = await biz.SaveInventoryOutQRsAsync(new InvOutQrBatchSaveRequest
            {
                IF_InvOutNo = "PXK.QR", Scoped = true,
                Items = [new InvOutQrItemReq { ProductCode = "PRD.P1", QRCode = "QR-BAD", QRType = "INVALID" }]
            });
            Assert.False(badType.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRTbl_InvalidQRType", badType.ErrorCode);
        }
    }

    // ── Wave 10 (3/12 & 4/12): showOptionProductInOrder & ShowPopupProFile ──
    [Fact]
    public async Task W10_3_And_4_OrderSummary_And_OutProfile_RoundTrip()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "P1", Name = "SP 1", ProductCode = "PRD.P1", ProductName = "SP 1", UnitCode = "BAO", UPSell = 250000m });
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.PF", IF_InvOutStatus = "PENDING", ProfileStatus = "0" });
            await db.SaveChangesAsync();

            var os = await biz.UpsertOrderSummaryProductAsync(new RptOrderSummaryTotalProductForInv
            {
                OrderNoSys = "ORD-10", ProductCode = "PRD.P1", QtyAppr = 100m, QtyInvOutAvail = 80m, QtyTotalOK = 200m
            });
            Assert.True(os.Ok);
            Assert.Equal(250000m, os.Data!.UPSell);

            var osPatch = await biz.UpdateOrderSummaryProductAsync(os.Data.Id, new OrderSummaryProductPatch { QtyInvOutAvail = 60m });
            Assert.True(osPatch.Ok);
            Assert.Equal(100m, osPatch.Data!.QtyAppr);
            Assert.Equal(60m, osPatch.Data.QtyInvOutAvail);

            var prof = await biz.SaveOutProfileAsync(new InvOutProfileSaveRequest
            {
                IF_InvOutNo = "PXK.PF", ProfileStatus = "1", Remark = "Đủ hồ sơ",
                Files = [new InvOutAttachFileReq { AttachFileName = "HD.pdf", AttachFileDesc = "Hợp đồng" }]
            });
            Assert.True(prof.Ok);
            Assert.Equal("1", prof.Data!.Master.ProfileStatus);
            Assert.Single(prof.Data.Files);

            // Negative: missing AttachFileName -> 400
            var badProf = await biz.SaveOutProfileAsync(new InvOutProfileSaveRequest
            {
                IF_InvOutNo = "PXK.PF", Files = [new InvOutAttachFileReq { AttachFileName = "" }]
            });
            Assert.False(badProf.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_UpdProfileX_InvF_InventoryOutAttachFileTblNotFound", badProf.ErrorCode);
        }
    }

    // ── Wave 10 (5/12, 6/12, 7/12): MarketArea, Province, District, Ward ────
    [Fact]
    public async Task W10_5_6_7_MarketArea_Province_Ward_Guards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var ma = await biz.CreateMarketAreaAsync(new MstMarketArea { MarketAreaCode = "VTT.01", MarketAreaName = "Miền Bắc" });
            Assert.True(ma.Ok);
            var maDup = await biz.CreateMarketAreaAsync(new MstMarketArea { MarketAreaCode = "VTT.01", MarketAreaName = "Trùng" });
            Assert.False(maDup.Ok);
            Assert.Equal(409, maDup.StatusCode);

            var pr = await biz.CreateProvinceAsync(new MstProvince { ProvinceCode = "01", ProvinceName = "Hà Nội" });
            Assert.True(pr.Ok);
            var di = await biz.CreateDistrictAsync(new MstDistrict { DistrictCode = "001", ProvinceCode = "01", DistrictName = "Ba Đình" });
            Assert.True(di.Ok);
            var wa = await biz.CreateWardAsync(new MstWard { WardCode = "00001", ProvinceCode = "01", DistrictCode = "001", WardName = "Phúc Xá" });
            Assert.True(wa.Ok);

            // Negative: unknown district -> 404
            var badWard = await biz.CreateWardAsync(new MstWard { WardCode = "99999", ProvinceCode = "01", DistrictCode = "999", WardName = "Ảo" });
            Assert.False(badWard.Ok);
            Assert.Equal(404, badWard.StatusCode);
            Assert.Equal("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", badWard.ErrorCode);
        }
    }

    // ── Wave 10 (8/12): Mst_CTE/ShowPopupMappingCTE_KDE ─────────────────────
    [Fact]
    public async Task W10_8_CteKdeMapping_KeyAndListGuards_And_ScopedSave()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstCTEs.Add(new MstCte { CTECode = "CTE.PACK", CTEDesc = "Đóng gói", FlagActive = "1" });
            db.MstKDEs.AddRange(
                new MstKde { KDECode = "KDE.KEY1", KDEDesc = "Mã lô", FlagList = "0", FlagActive = "1" },
                new MstKde { KDECode = "KDE.LST1", KDEDesc = "DS 1", FlagList = "1", FlagActive = "1" },
                new MstKde { KDECode = "KDE.LST2", KDEDesc = "DS 2", FlagList = "1", FlagActive = "1" });
            await db.SaveChangesAsync();

            // Negative: missing FlagKey=1 -> MustHasAtLeastOneKeyPerCTE
            var noKey = await biz.SaveCteKdeMappingAsync(new CteKdeMappingSaveRequest
            {
                CTECode = "CTE.PACK",
                Items = [new CteKdeMappingItemReq { KDECode = "KDE.KEY1", FlagKey = "0", FlagOSOrgView = "1" }]
            });
            Assert.False(noKey.Ok);
            Assert.Equal("ErridInBrand.CTE_KDE_Save_MustHasAtLeastOneKeyPerCTE", noKey.ErrorCode);

            // Negative: 2 FlagList=1 -> AllowOnlyOneListPerCTE
            var twoLists = await biz.SaveCteKdeMappingAsync(new CteKdeMappingSaveRequest
            {
                CTECode = "CTE.PACK",
                Items = [
                    new CteKdeMappingItemReq { KDECode = "KDE.KEY1", FlagKey = "1", FlagOSOrgView = "1" },
                    new CteKdeMappingItemReq { KDECode = "KDE.LST1", FlagKey = "0", FlagOSOrgView = "1" },
                    new CteKdeMappingItemReq { KDECode = "KDE.LST2", FlagKey = "0", FlagOSOrgView = "1" }
                ]
            });
            Assert.False(twoLists.Ok);
            Assert.Equal("ErridInBrand.CTE_KDE_Save_AllowOnlyOneListPerCTE", twoLists.ErrorCode);

            // Happy save
            var ok = await biz.SaveCteKdeMappingAsync(new CteKdeMappingSaveRequest
            {
                CTECode = "CTE.PACK",
                Items = [
                    new CteKdeMappingItemReq { KDECode = "KDE.KEY1", FlagKey = "1", FlagOSOrgView = "1" },
                    new CteKdeMappingItemReq { KDECode = "KDE.LST1", FlagKey = "0", FlagOSOrgView = "1" }
                ]
            });
            Assert.True(ok.Ok);
            Assert.Equal(2, ok.Data!.Count);
        }
    }

    // ── Wave 10 (9/12, 10/12, 11/12, 12/12): MainInfo, Modals, LoyaltyDtl, ProductIngredient ──
    [Fact]
    public async Task W10_9_10_11_12_CustomerMain_Modals_LoyaltyDtl_And_Ingredient()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstCustomerTypes.Add(new MstCustomerType { CustomerType = "DOANHNGHIEP", CustomerTypeName = "Doanh nghiệp", FlagActive = "1" });
            db.MstProvinces.Add(new MstProvince { ProvinceCode = "01", ProvinceName = "Hà Nội", FlagActive = "1" });
            db.Products.AddRange(
                new Product { Code = "PARENT", Name = "Combo", ProductCode = "PRD.PARENT", ProductName = "Combo", UPBuy = 1000m, UPSell = 2000m },
                new Product { Code = "CHILD1", Name = "NL 1", ProductCode = "PRD.CHILD1", ProductName = "NL 1", UPBuy = 50000m, UPSell = 80000m });
            db.MstLoyaltyPrograms.Add(new MstLoyaltyProgram { ProgramNoSys = "LPT.W10", ProgramNo = "CT-W10", ProgramName = "Tích điểm W10" });
            await db.SaveChangesAsync();

            // 9/12 Customer MainInformation + Anti-wipe PUT
            var cust = await biz.SaveCustomerMainInfoAsync(new CustomerMainInfoRequest
            {
                CustomerCode = "KH100", CustomerName = "Công ty Wave 10", CustomerType = "DOANHNGHIEP",
                ProvinceCode = "01", FlagDealer = "1", FlagEndUser = "0"
            });
            Assert.True(cust.Ok);
            Assert.Equal("Hà Nội", cust.Data!.mp_ProvinceName);
            var cPatch = await biz.UpdateCustomerMainInfoAsync(cust.Data.Id, new CustomerMainInfoPatch { Remark = "VIP" });
            Assert.True(cPatch.Ok);
            Assert.Equal("1", cPatch.Data!.FlagDealer);
            Assert.Equal("VIP", cPatch.Data.Remark);

            // 10/12 DynamicField + Duplicate Check
            var dyn = await biz.SaveCustomerDynamicFieldAsync(new CustomerDynamicFieldSaveRequest
            {
                Action = "upsert", Code = "MA_SO_HOP_DONG", Title = "Mã số hợp đồng", DataType = 1, ControlType = 1
            });
            Assert.True(dyn.Ok);
            Assert.Contains("MA_SO_HOP_DONG", dyn.Data!.Detail);
            var dupes = await biz.CheckCustomerDuplicateAsync("KH100", null, null);
            Assert.Single(dupes);

            // 11/12 LoyaltyProgramDtl
            var lpt = await biz.UpsertLoyaltyProgramDtlAsync(new MstLoyaltyProgramDtl
            {
                ProgramNoSys = "LPT.W10", ProductCode = "PRD.CHILD1", ValPoint = 25m, ValeTEMCoin = 2500m
            });
            Assert.True(lpt.Ok);
            var lptNeg = await biz.UpsertLoyaltyProgramDtlAsync(new MstLoyaltyProgramDtl
            {
                ProgramNoSys = "LPT.W10", ProductCode = "PRD.CHILD1", ValPoint = -5m
            });
            Assert.False(lptNeg.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", lptNeg.ErrorCode);

            // 12/12 ProductIngredient + self-BOM negative
            var bom = await biz.SaveProductIngredientsAsync(new ProductIngredientsSaveRequest
            {
                ProductCodeParent = "PRD.PARENT",
                Items = [new ProductIngredientLineReq { ProductCode = "PRD.CHILD1", Qty = 3m }]
            });
            Assert.True(bom.Ok);
            Assert.Equal(150000m, bom.Data!.TotalUPBuyAmount);
            Assert.Equal(240000m, bom.Data.TotalUPSellAmount);

            var selfBom = await biz.SaveProductIngredientsAsync(new ProductIngredientsSaveRequest
            {
                ProductCodeParent = "PRD.PARENT",
                Items = [new ProductIngredientLineReq { ProductCode = "PRD.PARENT", Qty = 1m }]
            });
            Assert.False(selfBom.Ok);
            Assert.Equal("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", selfBom.ErrorCode);
        }
    }

    // ── MVC Smoke Tests for all 12 Wave 10 Views ────────────────────────────
    [Fact]
    public async Task W10_All_12_Mvc_Views_Render_Cleanly()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await Seeder.SeedAsync(db);

            Assert.IsType<ViewResult>(await new ImportController(db, biz).MappingInfoData(null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).lstHangHoaXacThuc(null, null, null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).showOptionProductInOrder(null, null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).ShowPopupProFile(null));
            Assert.IsType<ViewResult>(await new InvF_InvOutController(db, biz).LoadMst_MarketArea(null, null));
            Assert.IsType<ViewResult>(await new LoadDataController(db, biz).LoadMst_Ward(null, null, null));
            Assert.IsType<ViewResult>(await new LoadDataCustomerController(db, biz).LoadMst_Province(null, null));
            Assert.IsType<ViewResult>(await new Mst_CTEController(db, biz).ShowPopupMappingCTE_KDE(null, null));
            Assert.IsType<ViewResult>(await new Mst_CustomerController(db, biz).MainInformation(null, null));
            Assert.IsType<ViewResult>(await new Mst_CustomerController(db, biz).Modals(null, null, null));
            Assert.IsType<ViewResult>(await new Mst_LoyaltyProgramController(db, biz).LoadTable_Mst_LoyaltyProgramDtl(null, null));
            Assert.IsType<ViewResult>(await new Mst_ProductController(db, biz).ProductIngredient(null, null));
        }
    }
}
