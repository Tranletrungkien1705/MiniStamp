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
/// Unit Tests Wave 11 (12 màn port 1:1 Dev\V21 A->M):
/// 1. Event_Event/Script (DeleteMulti + LoadKDEByCTECode)
/// 2. Inv_InventorySecret/RecordCount (CRUD + FlagUsed + partial PUT anti-wipe + negative guards)
/// 3. InvF_InventoryIn/Template & Template_Scripts (InvF_InventoryInInstLot + TemplateBatch unit conversion + rollback)
/// 4. InvF_InventoryOut ExportCross (lst + Template + Template_Scripts: QtyRemain, ValOutAfterDesc, recalc + guards)
/// 5. InvF_InvOut/Templates (QtyConvert = Qty * ValConvert + ValConvert=0 guard)
/// 6. LoadDataCustomer/LoadMst_GovIDType (CRUD + duplicate + anti-wipe)
/// 7. Mst_CTE_Info, Mst_KDE_Info (DataType & MasterData), Mst_TplViewEvent_Info (CRUD + Delete_TplVECodeIsUsed guard)
/// 8. All 12 MVC Actions render ViewResult cleanly
/// </summary>
public class Wave11Tests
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

    // ── 1/12: Event_Event/Script ────────────────────────────────────────────
    [Fact]
    public async Task W11_1_EventScript_DeleteMulti_And_LoadKdeByCte()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.EventEvents.AddRange(
                new EventEvent { EventNo = "EVT.W11.1", CTECode = "CTE.SX" },
                new EventEvent { EventNo = "EVT.W11.2", CTECode = "CTE.SX" });
            db.EventEventSpecs.Add(new EventEventSpec { EventNo = "EVT.W11.1", CTECode = "CTE.SX", KDECode = "KDE.LOT", KDEValue = "L01" });
            db.CteKdes.Add(new CteKde { CTECode = "CTE.SX", KDECode = "KDE.LOT", KDEDesc = "Số lô", FlagKey = "1" });
            await db.SaveChangesAsync();

            var kdes = await biz.LoadKdesByCteCodeAsync("CTE.SX");
            Assert.Single(kdes);
            Assert.Equal("KDE.LOT", kdes[0].KDECode);

            var empty = await biz.DeleteMultiEventsAsync([]);
            Assert.False(empty.Ok);
            Assert.Equal("ErridInBrand.Event_Event_CheckDB_EventNotFound", empty.ErrorCode);

            var ids = await db.EventEvents.Select(x => x.Id).ToListAsync();
            var del = await biz.DeleteMultiEventsAsync(ids);
            Assert.True(del.Ok);
            Assert.Equal(2, del.Data);
            Assert.Empty(await db.EventEventSpecs.ToListAsync());
        }
    }

    // ── 2/12: Inv_InventorySecret/RecordCount ───────────────────────────────
    [Fact]
    public async Task W11_2_InventorySecret_Crud_FlagUsed_AntiWipe_And_Guards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var c = await biz.CreateInventorySecretAsync(new InvInventorySecret
            {
                SerialNo = "SEC-W11-01", SecretNo = "99112233", GenTimesNo = "GT2026", FlagMap = "1", FlagUsed = "0", Remark = "Gốc"
            });
            Assert.True(c.Ok);

            var dup = await biz.CreateInventorySecretAsync(new InvInventorySecret { SerialNo = "SEC-W11-01" });
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);
            Assert.Equal("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_Inv_InventorySecretInvalid", dup.ErrorCode);

            var badFlag = await biz.UpdateInventorySecretFlagUsedAsync("SEC-W11-01", "9", null);
            Assert.False(badFlag.Ok);
            Assert.Equal("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", badFlag.ErrorCode);

            var updFlag = await biz.UpdateInventorySecretFlagUsedAsync("SEC-W11-01", "1", null);
            Assert.True(updFlag.Ok);
            Assert.Equal("1", updFlag.Data!.FlagUsed);
            Assert.Equal("Gốc", updFlag.Data.Remark); // anti-wipe

            var alreadyUsed = await biz.UpdateInventorySecretFlagUsedAsync("SEC-W11-01", "0", null);
            Assert.False(alreadyUsed.Ok);
            Assert.Equal("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", alreadyUsed.ErrorCode);

            var patch = await biz.UpdateInventorySecretAsync(c.Data!.Id, new InventorySecretPatch { Remark = "Đã sửa" });
            Assert.True(patch.Ok);
            Assert.Equal("99112233", patch.Data!.SecretNo); // anti-wipe
            Assert.Equal("Đã sửa", patch.Data.Remark);
        }
    }

    // ── 3/12 & 4/12: InvF_InventoryIn/Template & Template_Scripts ───────────
    [Fact]
    public async Task W11_3_And_4_InvInInstLot_And_TemplateBatch_WithRollback()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "SP1", Name = "SP 1", ProductCode = "PRD.SP1", ProductName = "SP 1", UnitCode = "THUNG", ValConvert = 12m, UPBuy = 10000m });
            db.InventoryIns.Add(new InvFInventoryIn { IF_InvInNo = "PNK.W11", InvCodeIn = "KHO.HN", IF_InvInStatus = "PENDING" });
            await db.SaveChangesAsync();

            var lot = await biz.SaveInvInInstLotAsync(new InvFInventoryInInstLot
            {
                IF_InvInNo = "PNK.W11", InvCodeInActual = "KHO.HN", ProductCode = "PRD.SP1", ProductLotNo = "LOT-W11", Qty = 25m
            });
            Assert.True(lot.Ok);
            Assert.Equal("SP 1", lot.Data!.mp_ProductName);

            var dupLot = await biz.SaveInvInInstLotAsync(new InvFInventoryInInstLot
            {
                IF_InvInNo = "PNK.W11", InvCodeInActual = "KHO.HN", ProductCode = "PRD.SP1", ProductLotNo = "LOT-W11", Qty = 5m
            });
            Assert.False(dupLot.Ok);
            Assert.Equal(409, dupLot.StatusCode);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstLotTbl_LotNoExistDtl", dupLot.ErrorCode);

            // Empty lines guard (exact V21 Error.idN.InBrand.cs:2819 code)
            var emptyLines = await biz.SaveInvInTemplateBatchAsync(new InvInTemplateBatchRequest { IF_InvInNo = "PNK.W11", Lines = [] });
            Assert.False(emptyLines.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvFInventoryInDtlTblNotFound", emptyLines.ErrorCode);

            // Batch conversion: 3 * 12 = 36
            var batch = await biz.SaveInvInTemplateBatchAsync(new InvInTemplateBatchRequest
            {
                IF_InvInNo = "PNK.W11",
                Lines = [new InvInTemplateLineReq { ProductCode = "PRD.SP1", UserUnitCode = "THUNG", UserQty = 3m, ValConvert = 12m }]
            });
            Assert.True(batch.Ok);
            Assert.Equal(36m, batch.Data!.TotalQty);
            Assert.Equal(360000m, batch.Data.Master.TotalValIn);

            // Rollback on missing product in batch
            var badBatch = await biz.SaveInvInTemplateBatchAsync(new InvInTemplateBatchRequest
            {
                IF_InvInNo = "PNK.W11",
                Lines = [
                    new InvInTemplateLineReq { ProductCode = "PRD.SP1", UserQty = 1m },
                    new InvInTemplateLineReq { ProductCode = "PRD.NOTEXIST", UserQty = 1m }
                ]
            });
            Assert.False(badBatch.Ok);
            Assert.Equal("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", badBatch.ErrorCode);
            Assert.Single(await db.InventoryInDtls.Where(x => x.IF_InvInNo == "PNK.W11").ToListAsync());

            // Lock when APPROVE
            var m = await db.InventoryIns.FirstAsync(x => x.IF_InvInNo == "PNK.W11");
            m.IF_InvInStatus = "APPROVE";
            await db.SaveChangesAsync();

            var locked = await biz.DeleteInvInInstLotAsync(lot.Data.Id);
            Assert.False(locked.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", locked.ErrorCode);
        }
    }

    // ── 5/12, 6/12, 7/12: ExportCross Lines & Calc ──────────────────────────
    [Fact]
    public async Task W11_5_6_7_ExportCrossLines_Calc_And_Guards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "EC1", Name = "SP EC", ProductCode = "PRD.EC1", ProductName = "SP EC", UnitCode = "CAI" });
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK.W11", InvCodeOut = "KHO.HN", IF_InvOutStatus = "PENDING" });
            await db.SaveChangesAsync();

            // Negative: QtyOut > Qty
            var overQty = await biz.SaveExportCrossLinesAsync(new ExportCrossLinesSaveRequest
            {
                IF_InvOutNo = "PXK.W11",
                Lines = [new ExportCrossLineInput { ProductCodeRoot = "PRD.EC1", Qty = 10m, QtyOut = 15m, UPOut = 1000m, UPOutDesc = 100m }]
            });
            Assert.False(overQty.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", overQty.ErrorCode);

            // Negative: UPOut < UPOutDesc
            var badPrice = await biz.SaveExportCrossLinesAsync(new ExportCrossLinesSaveRequest
            {
                IF_InvOutNo = "PXK.W11",
                Lines = [new ExportCrossLineInput { ProductCodeRoot = "PRD.EC1", Qty = 10m, QtyOut = 5m, UPOut = 100m, UPOutDesc = 200m }]
            });
            Assert.False(badPrice.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutCoverTblInvalid", badPrice.ErrorCode);

            // Happy path
            var ok = await biz.SaveExportCrossLinesAsync(new ExportCrossLinesSaveRequest
            {
                IF_InvOutNo = "PXK.W11",
                Lines = [new ExportCrossLineInput { ProductCodeRoot = "PRD.EC1", Qty = 20m, QtyOut = 8m, UPOut = 50000m, UPOutDesc = 5000m }]
            });
            Assert.True(ok.Ok);
            Assert.Single(ok.Data!.Covers);
            Assert.Equal(12m, ok.Data.Covers[0].QtyRemain);
            Assert.Equal(400000m, ok.Data.TotalValOut);
            Assert.Equal(40000m, ok.Data.TotalValOutDesc);
            Assert.Equal(360000m, ok.Data.TotalValOutAfterDesc);

            // ReplaceAll = false keeps existing PRD.EC1 when upserting PRD.EC2
            db.Products.Add(new Product { Code = "EC2", Name = "SP EC2", ProductCode = "PRD.EC2", ProductName = "SP EC2", UnitCode = "CAI" });
            await db.SaveChangesAsync();
            var upsert = await biz.SaveExportCrossLinesAsync(new ExportCrossLinesSaveRequest
            {
                IF_InvOutNo = "PXK.W11",
                ReplaceAll = false,
                Lines = [new ExportCrossLineInput { ProductCodeRoot = "PRD.EC2", Qty = 10m, QtyOut = 2m, UPOut = 10000m, UPOutDesc = 0m }]
            });
            Assert.True(upsert.Ok);
            Assert.Equal(2, upsert.Data!.Covers.Count);
            Assert.Equal(380000m, upsert.Data.TotalValOutAfterDesc);
        }
    }

    // ── 8/12: InvF_InvOut/Templates ─────────────────────────────────────────
    [Fact]
    public async Task W11_8_InvFInvOutTemplates_QtyConvert_And_ValConvertGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "VO1", Name = "SP VO", ProductCode = "PRD.VO1", ProductName = "SP VO", UnitCode = "BAO", ValConvert = 1m });
            db.InvFInvOuts.Add(new InvFInvOut { IF_InvOutNo = "LXT.W11", FormNoUser = "PX-W11" });
            await db.SaveChangesAsync();

            var zeroVc = await biz.SaveInvFInvOutDtlLineAsync(new InvFInvOutDtlLineRequest
            {
                IF_InvOutNo = "LXT.W11", ProductCode = "PRD.VO1", Qty = 5m, ValConvert = 0m
            });
            Assert.False(zeroVc.Ok);
            Assert.Equal("ErridInBrand.InvF_InvOut_Save_ProductCodeInvalidValConvertEqualZero", zeroVc.ErrorCode);

            var ok = await biz.SaveInvFInvOutDtlLineAsync(new InvFInvOutDtlLineRequest
            {
                IF_InvOutNo = "LXT.W11", ProductCode = "PRD.VO1", Qty = 4m, ValConvert = 20m, UnitCode = "TAN"
            });
            Assert.True(ok.Ok);
            Assert.Equal(0.2m, ok.Data!.QtyConvert); // QtyConvert = Qty / ValConvert = 4 / 20 = 0.2
        }
    }

    // ── 9/12, 10/12, 11/12, 12/12: GovIDType, CTE_Info, KDE_Info, TplViewEvent_Info ──
    [Fact]
    public async Task W11_9_To_12_GovIDType_And_TplViewEvent_Guards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var gov = await biz.CreateGovIDTypeAsync(new MstGovIDType { GovIDType = "GPLX", GovIDTypeName = "Giấy phép lái xe", Remark = "Hạng B2" });
            Assert.True(gov.Ok);
            var govDup = await biz.CreateGovIDTypeAsync(new MstGovIDType { GovIDType = "gplx", GovIDTypeName = "Trùng" });
            Assert.False(govDup.Ok);
            Assert.Equal(409, govDup.StatusCode);
            Assert.Equal("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeExist", govDup.ErrorCode);

            var govPatch = await biz.UpdateGovIDTypeAsync(gov.Data!.Id, new GovIDTypePatch { GovIDTypeName = "Bằng lái xe" });
            Assert.True(govPatch.Ok);
            Assert.Equal("Hạng B2", govPatch.Data!.Remark); // anti-wipe

            var tpl = await biz.CreateTplViewEventAsync(new MstTplViewEvent
            {
                TplVECode = "TPL.W11", TplVEDesc = "Mẫu W11", TplVEDetail = "<div>{{EventNo}}</div>", Remark = "Gốc"
            });
            Assert.True(tpl.Ok);

            var tplPatch = await biz.UpdateTplViewEventAsync(tpl.Data!.Id, new TplViewEventPatch { TplVEDesc = "Mẫu W11 mới" });
            Assert.True(tplPatch.Ok);
            Assert.Equal("Gốc", tplPatch.Data!.Remark);

            // Used by MstCte -> cannot delete
            var cte = await biz.CreateCteAsync(new MstCte { CTECode = "CTE.W11", CTEDesc = "Sự kiện W11", TplVECode = "TPL.W11", APIsLink = "https://inbrand.vn/api/trace" });
            Assert.True(cte.Ok);

            var badCteTpl = await biz.CreateCteAsync(new MstCte { CTECode = "CTE.BAD", CTEDesc = "Bad", TplVECode = "TPL.NOTEXIST" });
            Assert.False(badCteTpl.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_Create_InvalidTplVECode", badCteTpl.ErrorCode);

            var badCteUrl = await biz.CreateCteAsync(new MstCte { CTECode = "CTE.BAD2", CTEDesc = "Bad URL", TplVECode = "TPL.W11", APIsLink = "not a valid url" });
            Assert.False(badCteUrl.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_Create", badCteUrl.ErrorCode);

            var ctePatch = await biz.UpdateCteAsync(cte.Data!.Id, new MstCtePatch { CTEDesc = "Sự kiện W11 cập nhật" });
            Assert.True(ctePatch.Ok);
            Assert.Equal("https://inbrand.vn/api/trace", ctePatch.Data!.APIsLink); // anti-wipe

            var tplDelBlocked = await biz.DeleteTplViewEventAsync(tpl.Data.Id);
            Assert.False(tplDelBlocked.Ok);
            Assert.Equal(409, tplDelBlocked.StatusCode);
            Assert.Equal("ErridInBrand.Mst_TplViewEvent_Delete_TplVECodeIsUsed", tplDelBlocked.ErrorCode);

            // Update TplViewEvent keeps CTECode immutable
            var tplUpdCte = await biz.UpdateTplViewEventAsync(tpl.Data.Id, new TplViewEventPatch { CTECode = "OTHER.CTE", TplVEDesc = "Đổi mô tả" });
            Assert.True(tplUpdCte.Ok);
            Assert.Null(tplUpdCte.Data!.CTECode);

            // FlagBG == "1" blocks Update and Delete
            var tplBg = await biz.CreateTplViewEventAsync(new MstTplViewEvent
            {
                TplVECode = "TPL.BG1", TplVEDesc = "Nền mặc định", TplVEDetail = "<div>BG</div>", FlagBG = "1"
            });
            Assert.True(tplBg.Ok);
            var bgUpd = await biz.UpdateTplViewEventAsync(tplBg.Data!.Id, new TplViewEventPatch { TplVEDesc = "Thử sửa" });
            Assert.False(bgUpd.Ok);
            Assert.Equal(409, bgUpd.StatusCode);
            Assert.Equal("ErridInBrand.Mst_TplViewEvent_CheckDB_FlagBGNotMatched", bgUpd.ErrorCode);
            var bgDel = await biz.DeleteTplViewEventAsync(tplBg.Data.Id);
            Assert.False(bgDel.Ok);
            Assert.Equal(409, bgDel.StatusCode);
            Assert.Equal("ErridInBrand.Mst_TplViewEvent_CheckDB_FlagBGNotMatched", bgDel.ErrorCode);

            // Mst_KDE: DataType & MasterData + block FlagList=1 on SELECTLIST/MASTER
            Assert.True((await biz.CreateDataTypeAsync(new MstDataType { DataType = "STRING", DataTypeDesc = "Chuỗi" })).Ok);
            Assert.True((await biz.CreateDataTypeAsync(new MstDataType { DataType = "SELECTLIST", DataTypeDesc = "Chọn" })).Ok);
            Assert.True((await biz.CreateDataTypeAsync(new MstDataType { DataType = "MASTER", DataTypeDesc = "Tham chiếu" })).Ok);
            Assert.True((await biz.CreateMasterDataAsync(new MstMasterData { MDCode = "MD.PRODUCT", TableName = "Mst_Product" })).Ok);

            var badKdeFlag = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE.SEL1", KDEDesc = "Chọn 1", DataType = "SELECTLIST", RefNoList = "A;B", FlagList = "1" });
            Assert.False(badKdeFlag.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_Create_InvalidFlagList", badKdeFlag.ErrorCode);

            var badKdeMd = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE.MD1", KDEDesc = "MD", DataType = "MASTER", RefNoList = "MD.NOPE", FlagList = "0" });
            Assert.False(badKdeMd.Ok);

            var okKdeMd = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE.MD2", KDEDesc = "MD OK", DataType = "MASTER", RefNoList = "MD.PRODUCT", FlagList = "0" });
            Assert.True(okKdeMd.Ok);
        }
    }

    // ── MVC Smoke Tests for all 12 Wave 11 Views ────────────────────────────
    [Fact]
    public async Task W11_All_12_Mvc_Views_Render_Cleanly()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await Seeder.SeedAsync(db);

            Assert.IsType<ViewResult>(await new Event_EventController(db, biz).Script(null, null, null, null));
            Assert.IsType<ViewResult>(await new Inv_InventorySecretController(db, biz).RecordCount(null, null, null, null));
            Assert.IsType<ViewResult>(await new InventoryInController(db, biz).Template(null, null, null));
            Assert.IsType<ViewResult>(await new InventoryInController(db, biz).Template_Scripts(null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).lstInvF_InventoryOutDtlExportCross(null, null, null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).TemplateExportCross(null, null));
            Assert.IsType<ViewResult>(await new InvF_InventoryOutController(db, biz).Template_ScriptsExportCross(null, null));
            Assert.IsType<ViewResult>(await new InvF_InvOutController(db, biz).Templates(null, null));
            Assert.IsType<ViewResult>(await new LoadDataCustomerController(db, biz).LoadMst_GovIDType(null, null));
            Assert.IsType<ViewResult>(await new Mst_CTEController(db, biz).Mst_CTE_Info(null, null));
            Assert.IsType<ViewResult>(await new Mst_KDEController(db, biz).Mst_KDE_Info(null, null));
            Assert.IsType<ViewResult>(await new Mst_TplViewEventController(db, biz).Mst_TplViewEvent_Info(null, null, null));
        }
    }
}
