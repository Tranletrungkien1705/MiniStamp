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
/// Unit Tests Wave 12 FINAL-A (8 màn vét cuối Dev\V21):
/// 1-3. Import/Scripts_ImportErrorData, Scripts_MappingInfoData, Scripts_UploadFile_Common
/// 4. InvF_InventoryIn/Scripts (InfoJson anti-wipe + PENDING->APPROVE/CANCEL transaction)
/// 5. Ord_OrderTemp/ShowPopupDetailTemp (partial update anti-wipe)
/// 6. Reports/RptInv_InventoryBalance (multi-invCode + ValConvert scaling + child SKUs)
/// 7. Reports/RptInv_VerifiedIDInOut_ByPeriod (CRUD + QtyRemain auto-calc + partial anti-wipe)
/// 8. Reports/Show_PopupTonKhoLot (DVP_Inv_StampGeneralBalance CRUD + guards + anti-wipe)
/// 9. Tenant isolation + MigrateSqliteAutoAsync idempotency + All 8 MVC ViewResults
/// </summary>
public class Wave12Tests
{
    private static (AppDbContext db, IInBrandBizService biz, SqliteConnection conn) NewEnv(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new InBrandBizService(db), conn);
    }

    // ── 1/8, 2/8, 3/8: Import Scripts Validation ──
    [Fact]
    public void W12_1To3_Import_Scripts_Validation_And_RealErrorCodes()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var errEmptyBatch = biz.ValidateImportErrorBatch(new ImportErrorValidateReq { IF_SUIENo = "", Qty = 1, Lines = ["A"] });
            Assert.False(errEmptyBatch.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUserImportErr_Save_InvalidIF_SUIENo", errEmptyBatch.ErrorCode);

            var errBadQty = biz.ValidateImportErrorBatch(new ImportErrorValidateReq { IF_SUIENo = "SUIE-01", Qty = 0, Lines = ["A"] });
            Assert.False(errBadQty.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUserImportErr_Save_InvalidValue", errBadQty.ErrorCode);

            var errDup = biz.ValidateImportErrorBatch(new ImportErrorValidateReq { IF_SUIENo = "SUIE-01", Qty = 2, Lines = ["TEM-001", "TEM-001"] });
            Assert.False(errDup.Ok);
            Assert.Equal(409, errDup.StatusCode);

            var errOk = biz.ValidateImportErrorBatch(new ImportErrorValidateReq
            {
                IF_SUIENo = "SUIE-01", Qty = 2, FileName = "err.xlsx", Lines = ["ERR1234567890-A", "ERR1234567890-B"]
            });
            Assert.True(errOk.Ok);
            Assert.Equal(2, errOk.Data!.LineCount);
            Assert.Equal("ERR123456789", errOk.Data.ParsedPrefixes[0]);

            var mapDup = biz.ValidateMappingInfoBatch(new MappingInfoValidateReq { IF_SUINo = "SUI-01", Lines = ["UZ-1", "UZ-1"] });
            Assert.False(mapDup.Ok);
            Assert.Equal("ErridInBrand.Inv_StampUser_Add_StampUserIDNo_UserExist", mapDup.ErrorCode);

            var mapOk = biz.ValidateMappingInfoBatch(new MappingInfoValidateReq
            {
                IF_SUINo = "SUI-01", FileName = "map.xlsx", Lines = ["UZ893601234001-01"]
            });
            Assert.True(mapOk.Ok);
            Assert.Equal("UZ8936012340", mapOk.Data!.ParsedPrefixes[0]);

            var badExt = biz.CheckUploadFileSpec("malware.exe", 100);
            Assert.False(badExt.Ok);
            var okFile = biz.CheckUploadFileSpec("data.xlsx", 2048);
            Assert.True(okFile.Ok);
            Assert.Equal(".xlsx", okFile.Data!.Extension);
        }
    }

    // ── 4/8: InvF_InventoryIn/Scripts ──
    [Fact]
    public async Task W12_4_InvIn_Scripts_InfoJson_And_StatusTransition()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var hdr = new InvFInventoryIn
            {
                IF_InvInNo = "PNK.W12", IF_InvInNo_User = "PNK-USER-01",
                InvCodeIn = "KHO.HN", IF_InvInStatus = "PENDING", Remark = "Gốc"
            };
            db.InventoryIns.Add(hdr);
            db.InventoryInDtls.Add(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK.W12", InvCodeInActual = "KHO.HN", ProductCode = "PRD.1", Qty = 10, IF_InvInStatusDtl = "PENDING"
            });
            await db.SaveChangesAsync();

            var upd = await biz.UpdateInvInInfoJsonAsync(hdr.Id, new InvInScriptsPatch { InfoJson = "{\"note\":\"W12\"}" }, "kien");
            Assert.True(upd.Ok);
            Assert.Equal("PNK-USER-01", upd.Data!.IF_InvInNo_User); // anti-wipe
            Assert.Equal("{\"note\":\"W12\"}", upd.Data.InfoJson);

            var appr = await biz.TransitionInvInStatusAsync(hdr.Id, "APPROVE", "Đã duyệt W12", "kien");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.IF_InvInStatus);
            Assert.Equal("kien", appr.Data.ApprBy);
            var dtl = await db.InventoryInDtls.FirstAsync(x => x.IF_InvInNo == "PNK.W12");
            Assert.Equal("APPROVE", dtl.IF_InvInStatusDtl);

            var twice = await biz.TransitionInvInStatusAsync(hdr.Id, "CANCEL", null, "kien");
            Assert.False(twice.Ok);
            Assert.Equal(409, twice.StatusCode);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_CheckDB_StatusNotMatched", twice.ErrorCode);
        }
    }

    // ── 5/8: Ord_OrderTemp/ShowPopupDetailTemp ──
    [Fact]
    public async Task W12_5_ShowPopupDetailTemp_AntiWipe_And_Missing()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var tpl = new TempPrintTemp
            {
                PrintTempCode = "TMP.W12", PrintTempName = "Mẫu W12", NNTName = "Brand X",
                StampMaterial = "Decal vỡ", FlagPIN = "1", FlagActive = "1", Remark = "Ghi chú gốc"
            };
            db.PrintTemps.Add(tpl);
            await db.SaveChangesAsync();

            var patch = await biz.UpdateTempPrintDetailPopupAsync(tpl.Id, new TempPrintDetailPopupPatch { PrintTempName = "Mẫu W12 Mới" }, "kien");
            Assert.True(patch.Ok);
            Assert.Equal("Mẫu W12 Mới", patch.Data!.PrintTempName);
            Assert.Equal("Decal vỡ", patch.Data.StampMaterial); // anti-wipe
            Assert.Equal("Ghi chú gốc", patch.Data.Remark); // anti-wipe

            var miss = await biz.UpdateTempPrintDetailPopupAsync(99999, new TempPrintDetailPopupPatch { PrintTempName = "X" });
            Assert.False(miss.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", miss.ErrorCode);
        }
    }

    // ── 6/8: Reports/RptInv_InventoryBalance ──
    [Fact]
    public async Task W12_6_RptInvInventoryBalance_MultiInv_ValConvert_ChildSkus()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.AddRange(
                new Product { Code = "SP.BASE", Name = "Sữa hộp", ProductCode = "SP.BASE", ProductCodeUser = "SP01", ProductCodeBase = "SP.BASE", ProductName = "Sữa hộp", UnitCode = "THUNG", ValConvert = 12m, ProductGrpCode = "GRP1" },
                new Product { Code = "SP.CHILD", Name = "Sữa lốc", ProductCode = "SP.CHILD", ProductCodeUser = "SP01-LOC", ProductCodeBase = "SP.BASE", ProductName = "Sữa lốc", UnitCode = "LOC", ValConvert = 4m, ProductGrpCode = "GRP1" });
            db.InvInventoryBalances.AddRange(
                new InvInventoryBalance { InvCode = "KHO.1", ProductCode = "SP.BASE", mp_ProductCodeBase = "SP.BASE", mp_UnitCode = "THUNG", mp_ValConvert = 12m, QtyTotalOK = 5m, QtyAvailOK = 4m, QtyBlockOK = 1m },
                new InvInventoryBalance { InvCode = "KHO.2", ProductCode = "SP.BASE", mp_ProductCodeBase = "SP.BASE", mp_UnitCode = "THUNG", mp_ValConvert = 12m, QtyTotalOK = 3m, QtyAvailOK = 3m, QtyBlockOK = 0m });
            await db.SaveChangesAsync();

            var rows = await biz.SearchRptInvInventoryBalanceAsync(["KHO.1", "KHO.2"], null, "GRP1", DateTime.UtcNow.ToString("yyyy-MM-dd"));
            Assert.Single(rows);
            Assert.Equal(96m, rows[0].QtyTotalOK); // (5+3) * 12
            Assert.Equal(84m, rows[0].QtyAvailOK);
            Assert.Equal(12m, rows[0].QtyBlockOK);
            Assert.Contains("KHO.1", rows[0].ListInvCode);
            Assert.Contains("KHO.2", rows[0].ListInvCode);
            Assert.Single(rows[0].Children);
            Assert.Equal("SP.CHILD", rows[0].Children[0].ProductCode);
        }
    }

    // ── 7/8: Reports/RptInv_VerifiedIDInOut_ByPeriod ──
    [Fact]
    public async Task W12_7_RptVerifiedIdInOutByPeriod_Crud_QtyRemain_AntiWipe()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var bad = await biz.CreateVerifiedIdInOutByPeriodAsync(new RptInvVerifiedIDInOutByPeriod { RefNoSys = "PX1", ProductName = "SP1", QtyInit = -1 });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", bad.ErrorCode);

            var cr = await biz.CreateVerifiedIdInOutByPeriodAsync(new RptInvVerifiedIDInOutByPeriod
            {
                RefNoSys = "PX-W12-01", Factory = "Xưởng A", CustomerName = "Đại lý 1", AreaName = "MB",
                ProductName = "NPK 20kg", QtyInit = 200m, QtyVerified = 180m, UnitCode = "BOX"
            });
            Assert.True(cr.Ok);
            Assert.Equal(20m, cr.Data!.QtyRemain);

            var patch = await biz.UpdateVerifiedIdInOutByPeriodAsync(cr.Data.Id, new VerifiedIdInOutByPeriodPatch { QtyVerified = 195m });
            Assert.True(patch.Ok);
            Assert.Equal("Xưởng A", patch.Data!.Factory); // anti-wipe
            Assert.Equal(5m, patch.Data.QtyRemain);
        }
    }

    // ── 8/8: Reports/Show_PopupTonKhoLot ──
    [Fact]
    public async Task W12_8_ShowPopupTonKhoLot_Crud_Dup_And_AntiWipe()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstInventories.Add(new MstInventory { InvCode = "KHO.W12", InvName = "Kho W12", FlagActive = "1" });
            db.Products.Add(new Product { Code = "SP.W12", Name = "SP W12", ProductCode = "SP.W12", ProductCodeUser = "SPW12", UnitCode = "BAO", ValConvert = 1m });
            await db.SaveChangesAsync();

            var cr = await biz.CreateStampGeneralBalanceAsync(new DvpInvStampGeneralBalance
            {
                ProductCode = "SP.W12", InvCode = "KHO.W12", InvLocalCode = "KE-01", LotNo = "LOT-W12-01", QtyID = 150m
            });
            Assert.True(cr.Ok);
            Assert.Equal("Kho W12", cr.Data!.mii_InvName);

            var dup = await biz.CreateStampGeneralBalanceAsync(new DvpInvStampGeneralBalance
            {
                ProductCode = "SP.W12", InvCode = "KHO.W12", InvLocalCode = "KE-01", LotNo = "LOT-W12-01", QtyID = 10m
            });
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);
            Assert.Equal("ErridInBrand.Rpt_Inv_InventoryBalanceLot", dup.ErrorCode);

            var patch = await biz.UpdateStampGeneralBalanceAsync(cr.Data.Id, new StampGeneralBalancePatch { QtyID = 175m });
            Assert.True(patch.Ok);
            Assert.Equal("BAO", patch.Data!.mp_UnitCode); // anti-wipe
            Assert.Equal(175m, patch.Data.QtyID);
        }
    }

    // ── Tenant Isolation + MigrateSqliteAutoAsync + All 8 MVC Views ──
    [Fact]
    public async Task W12_TenantIsolation_MigrateAuto_And_All_8_Mvc_Views()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var orgA = TenantContext.DefaultOrgId;
        var orgB = Guid.NewGuid();

        using (var dbA = new AppDbContext(opt, new TenantContext { OrgId = orgA }))
        {
            dbA.Database.EnsureCreated();
            await Seeder.MigrateSqliteAutoAsync(dbA);
            await Seeder.SeedAsync(dbA);
            var bizA = new InBrandBizService(dbA);

            Assert.IsType<ViewResult>(await new ImportController(dbA, bizA).Scripts_ImportErrorData());
            Assert.IsType<ViewResult>(await new ImportController(dbA, bizA).Scripts_MappingInfoData());
            Assert.IsType<ViewResult>(await new ImportController(dbA, bizA).Scripts_UploadFile_Common());
            Assert.IsType<ViewResult>(await new InventoryInController(dbA, bizA).Scripts(null, null, null));
            Assert.IsType<ViewResult>(await new OrderTempController(dbA, bizA).ShowPopupDetailTemp(null));
            Assert.IsType<ViewResult>(await new ReportsController(dbA).RptInv_InventoryBalance(bizA, null, null, null, null));
            Assert.IsType<ViewResult>(await new ReportsController(dbA).RptInv_VerifiedIDInOut_ByPeriod(null, null, null, null, null));
            Assert.IsType<ViewResult>(await new ReportsController(dbA).Show_PopupTonKhoLot(null, null, null));
        }

        using (var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgB }))
        {
            Assert.Empty(await dbB.RptInvVerifiedIDInOutByPeriods.ToListAsync());
            Assert.Empty(await dbB.DvpInvStampGeneralBalances.ToListAsync());
        }
        conn.Close();
    }

    // ── Master Polish: NormFlag("false"/"0") + SearchProduct escape '_' ──
    [Fact]
    public async Task W12_Polish_FlagFalseToZero_And_SearchProduct_UnderscoreEscape()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var tpl = new TempPrintTemp
            {
                PrintTempCode = "TMP.POLISH", PrintTempName = "Mẫu Polish",
                FlagPIN = "1", FlagActive = "1"
            };
            db.PrintTemps.Add(tpl);
            db.Products.AddRange(
                new Product { Code = "SP_1", Name = "Hàng gạch dưới", ProductCode = "SP_1", ProductCodeUser = "SP_1", ProductName = "Hàng gạch dưới" },
                new Product { Code = "SPX1", Name = "Hàng chữ X", ProductCode = "SPX1", ProductCodeUser = "SPX1", ProductName = "Hàng chữ X" });
            await db.SaveChangesAsync();

            var turnOffFalse = await biz.UpdateTempPrintDetailPopupAsync(tpl.Id, new TempPrintDetailPopupPatch
            {
                FlagPIN = "false",
                FlagActive = "false"
            }, "kien");
            Assert.True(turnOffFalse.Ok);
            Assert.Equal("0", turnOffFalse.Data!.FlagPIN);
            Assert.Equal("0", turnOffFalse.Data.FlagActive);

            var turnOn = await biz.UpdateTempPrintDetailPopupAsync(tpl.Id, new TempPrintDetailPopupPatch
            {
                FlagActive = "1"
            }, "kien");
            Assert.True(turnOn.Ok);
            Assert.Equal("1", turnOn.Data!.FlagActive);

            var turnOffZero = await biz.UpdateTempPrintDetailPopupAsync(tpl.Id, new TempPrintDetailPopupPatch
            {
                FlagActive = "0"
            }, "kien");
            Assert.True(turnOffZero.Ok);
            Assert.Equal("0", turnOffZero.Data!.FlagActive);

            var ctrl = new ReportsController(db);
            var jsonRes = Assert.IsType<JsonResult>(await ctrl.SearchProduct("SP_1"));
            var items = Assert.IsAssignableFrom<System.Collections.IEnumerable>(jsonRes.Value);
            var list = items.Cast<object>().ToList();
            Assert.Single(list);
            var codeProp = list[0].GetType().GetProperty("ProductCode");
            Assert.Equal("SP_1", codeProp?.GetValue(list[0])?.ToString());
        }
    }
}
