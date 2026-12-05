using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave2Tests
{
    private static (AppDbContext db, ITurboBWave2Service w2, ITurboBService tb, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBWave2Service(db), new TurboBService(db, core), conn);
    }

    // ── 1. Mst_InventoryLevelType ────────────────────────────────────────────
    [Fact]
    public async Task InventoryLevelType_CrudPartialPutAndGuards()
    {
        var (_, w2, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w2.CreateInventoryLevelTypeAsync(new MstInventoryLevelType { InvLevelType = "", InvLevelTypeName = "Cap" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_InventoryLevelType_Create_InvalidInvLevelType", bad.ErrorCode);

            var badFlag = await w2.CreateInventoryLevelTypeAsync(new MstInventoryLevelType { InvLevelType = "C1", InvLevelTypeName = "Cap 1", FlagActive = "9" });
            Assert.False(badFlag.Ok);
            Assert.Equal("ErridInBrand.Mst_InventoryLevelType_CheckDB_FlagActiveNotMatched", badFlag.ErrorCode);

            var c = await w2.CreateInventoryLevelTypeAsync(new MstInventoryLevelType { InvLevelType = "CAP_TEST", InvLevelTypeName = "Cấp thử nghiệm", FlagActive = "1" });
            Assert.True(c.Ok);

            var dup = await w2.CreateInventoryLevelTypeAsync(new MstInventoryLevelType { InvLevelType = "CAP_TEST", InvLevelTypeName = "Dup" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_InventoryLevelType_CheckDB_InvLevelTypeExist", dup.ErrorCode);

            // Partial PUT keeps FlagActive when omitted
            var upd = await w2.UpdateInventoryLevelTypeAsync(c.Data!.Id, new InventoryLevelTypePatch { InvLevelTypeName = "Cấp đã sửa" });
            Assert.True(upd.Ok);
            Assert.Equal("Cấp đã sửa", upd.Data!.InvLevelTypeName);
            Assert.Equal("1", upd.Data.FlagActive);
            Assert.True((await w2.DeleteInventoryLevelTypeAsync(c.Data.Id)).Ok);
        }
    }

    // ── 2. Mst_InventoryType ─────────────────────────────────────────────────
    [Fact]
    public async Task InventoryType_CrudPartialPutAndGuards()
    {
        var (_, w2, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w2.CreateInventoryTypeAsync(new MstInventoryType { InvType = "T1", InvTypeName = "" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_InventoryType_Create_InvalidInvTypeName", bad.ErrorCode);

            var c = await w2.CreateInventoryTypeAsync(new MstInventoryType { InvType = "LOAI_TEST", InvTypeName = "Kho mẫu", FlagActive = "0" });
            Assert.True(c.Ok);

            var upd = await w2.UpdateInventoryTypeAsync(c.Data!.Id, new InventoryTypePatch { InvTypeName = "Kho mẫu 2" });
            Assert.True(upd.Ok);
            Assert.Equal("0", upd.Data!.FlagActive);
            Assert.True((await w2.DeleteInventoryTypeAsync(c.Data.Id)).Ok);
        }
    }

    // ── 3. Mst_Unit ──────────────────────────────────────────────────────────
    [Fact]
    public async Task Unit_CrudPartialPutAndGuards()
    {
        var (_, w2, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w2.CreateUnitAsync(new MstUnit { UnitCode = "", UnitCodeUser = "", UnitName = "Kg" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_Unit_Create_InvalidUnitCode", bad.ErrorCode);

            var c = await w2.CreateUnitAsync(new MstUnit { UnitCodeUser = "KG", UnitName = "Kilogram", Remark = "KeepRemark", FlagActive = "1" });
            Assert.True(c.Ok);
            Assert.Equal("UNIT.KG", c.Data!.UnitCode);

            var dupUser = await w2.CreateUnitAsync(new MstUnit { UnitCode = "UNIT.KG2", UnitCodeUser = "kg", UnitName = "Kilogram 2" });
            Assert.False(dupUser.Ok);
            Assert.Equal("ErridInBrand.Mst_Unit_CheckDB_UnitCodeUserExist", dupUser.ErrorCode);

            var dupName = await w2.CreateUnitAsync(new MstUnit { UnitCode = "UNIT.KG3", UnitCodeUser = "KG3", UnitName = "kilogram" });
            Assert.False(dupName.Ok);
            Assert.Equal("ErridInBrand.Mst_Unit_CheckDB_UnitNameExist", dupName.ErrorCode);

            var upd = await w2.UpdateUnitAsync(c.Data.Id, new MstUnitPatch { UnitName = "Kilogram chuẩn" });
            Assert.True(upd.Ok);
            Assert.Equal("Kilogram chuẩn", upd.Data!.UnitName);
            Assert.Equal("KeepRemark", upd.Data.Remark);
            Assert.True((await w2.DeleteUnitAsync(c.Data.Id)).Ok);
        }
    }

    // ── 4. Mst_LoyaltyProgram + Dtl ──────────────────────────────────────────
    [Fact]
    public async Task LoyaltyProgram_MasterDetailAndDatePointGuards()
    {
        var (db, w2, _, conn) = NewEnv(); using (conn)
        {
            var badDates = await w2.CreateLoyaltyProgramAsync(new MstLoyaltyProgram
            {
                ProgramNo = "LP.BAD", ProgramName = "Bad dates",
                EffDateProgramStart = "2026-12-31", EffDateProgramEnd = "2026-01-01"
            }, null);
            Assert.False(badDates.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDateProgramStart_EffDateProgramEnd", badDates.ErrorCode);

            var badPt = await w2.CreateLoyaltyProgramAsync(new MstLoyaltyProgram
            {
                ProgramNo = "LP.OK", ProgramName = "Good",
                EffDateProgramStart = "2026-01-01", EffDateProgramEnd = "2026-12-31"
            }, new List<MstLoyaltyProgramDtl> { new() { ProductCode = "PRD.SP001", ValPoint = -5 } });
            Assert.False(badPt.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", badPt.ErrorCode);

            var futureStart = DateTime.Today.AddDays(5).ToString("yyyy-MM-dd");
            var futureEnd = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd");
            var ok = await w2.CreateLoyaltyProgramAsync(new MstLoyaltyProgram
            {
                ProgramNo = "LP.2026.W2", ProgramName = "Tích điểm W2",
                EffDateProgramStart = futureStart, EffDateProgramEnd = futureEnd,
                EffDatePointStart = futureStart, EffDatePointEnd = futureEnd,
                Remark = "Ghi chú gốc"
            }, new List<MstLoyaltyProgramDtl>
            {
                new() { ProductCode = "PRD.SP001", ProductName = "NPK", ValPoint = 12, ValeTEMCoin = 1200 }
            });
            Assert.True(ok.Ok);
            Assert.Single(ok.Data.Details);

            var badUpdDates = await w2.UpdateLoyaltyProgramAsync(ok.Data.Program.Id, new LoyaltyProgramPatch
            {
                EffDateProgramStart = "2027-12-31", EffDateProgramEnd = "2027-01-01"
            });
            Assert.False(badUpdDates.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidEffDateProgramStart_EffDateProgramEnd", badUpdDates.ErrorCode);

            var upd = await w2.UpdateLoyaltyProgramAsync(ok.Data.Program.Id, new LoyaltyProgramPatch { ProgramName = "Tích điểm W2 Updated" });
            Assert.True(upd.Ok);
            Assert.Equal("Ghi chú gốc", upd.Data.Program.Remark);
            Assert.Single(upd.Data.Details);

            db.Products.Add(new Product { Code = "SP002", ProductCode = "PRD.SP002", ProductCodeUser = "SP002", Name = "Rượu vang Đà Lạt", ProductName = "Rượu vang Đà Lạt" });
            await db.SaveChangesAsync();
            var addDtl = await w2.AddLoyaltyProgramDetailAsync(ok.Data.Program.Id, new MstLoyaltyProgramDtl { ProductCode = "PRD.SP002", ValPoint = 25 });
            Assert.True(addDtl.Ok);
            Assert.Equal("Rượu vang Đà Lạt", addDtl.Data!.ProductName);
            Assert.True((await w2.DeleteLoyaltyProgramDetailAsync(addDtl.Data!.Id)).Ok);
            Assert.True((await w2.DeleteLoyaltyProgramAsync(ok.Data.Program.Id)).Ok);

            // Chương trình đã qua ngày bắt đầu hiệu lực bị chặn xóa
            var started = await w2.CreateLoyaltyProgramAsync(new MstLoyaltyProgram
            {
                ProgramNo = "LP.STARTED", ProgramName = "Đã chạy",
                EffDateProgramStart = "2025-01-01", EffDateProgramEnd = "2027-12-31"
            }, null);
            Assert.True(started.Ok);
            var delStarted = await w2.DeleteLoyaltyProgramAsync(started.Data.Program.Id);
            Assert.False(delStarted.Ok);
            Assert.Equal("ErridInBrand.Mst_LoyaltyProgram_DeleteX_Input_InvalidToday_EffDateProgramStart", delStarted.ErrorCode);
        }
    }

    // ── 5..12. All 8 Wave 2 Reports + MigrateSqliteAutoAsync ─────────────────
    [Fact]
    public async Task Wave2Reports_RoundTripAggregationsAndMigrateAuto()
    {
        var (db, w2, tb, conn) = NewEnv(); using (conn)
        {
            // 5. ProductionAndBroken YEAR
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { RptType = "YEAR", ReportDate = "2025", WorkShopCode = "L1", ToTalQtyProduction = 50000, ToTalQtyBrokenPrd = 100, ToTalQtyBrokenNK = 30, ToTalQtyBrokenInv = 10 });
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { RptType = "YEAR", ReportDate = "2026", WorkShopCode = "L1", ToTalQtyProduction = 70000, ToTalQtyBrokenPrd = 150, ToTalQtyBrokenNK = 40, ToTalQtyBrokenInv = 20 });
            var yr = await w2.GetProductionAndBrokenYearAsync("2025", "2026", null);
            Assert.Equal(2, yr.ListYear.Count);
            Assert.Equal(120000, yr.SumOfToTalQtyProduction);
            Assert.Equal(30, yr.SumOfToTalQtyBrokenInv);

            // 6. Rpt_Inv_VerifiedIDInOut_ByPeriod
            var r6 = await w2.CreateVerifiedIDInOutAsync(new RptInvVerifiedIDInOutByPeriod { RefNoSys = "PXK-01", Factory = "X1", CreateDTime = "2026-12-04", QtyInit = 100, QtyVerified = 95 });
            Assert.True(r6.Ok);
            Assert.Equal(5m, r6.Data!.QtyRemain);
            Assert.Single(await w2.GetVerifiedIDInOutAsync("2026-12-01", "2026-12-31", "PXK-01"));

            // 7. Rpt_Inv_VerifiedIDInOut_DoubtByPeriod
            var r7 = await w2.CreateVerifiedIDInOutDoubtAsync(new RptInvVerifiedIDInOutDoubtByPeriod { RefNoSys = "PXK-DB-01", Factory = "X1", CreateDTimeUTC = "2026-12-04", QtySaves = 3, QtyPlan = 200, QtyVerified = 180 });
            Assert.True(r7.Ok);
            Assert.Equal(20m, r7.Data!.QtyRemain);
            Assert.Single(await w2.GetVerifiedIDInOutDoubtAsync("2026-12-01", "2026-12-31", "PXK-DB-01"));

            // 8. Rpt_InvIVID_LifeCircleIDNoByPeriod
            var r8 = await w2.CreateLifeCircleIDNoAsync(new RptInvIVIDLifeCircleIDNoByPeriod { PeriodMonth = "2026-12", InvCode = "KHO.1", InvName = "Kho 1", QtyVerifiedID = 1000, QtySales = 800, QtySearch = 300, QtyWarranty = 50 });
            Assert.True(r8.Ok);
            Assert.Single(await w2.GetLifeCircleIDNoAsync("2026-12", "2026-12", "KHO.1"));

            // 9. Rpt_Map_IDInBox_ByPeriod
            var r9 = await w2.CreateMapIDInBoxAsync(new RptMapIDInBoxByPeriod { Factory = "X1", InvCode = "KHO.1", BoxNo = "BLK-01", QtyPlan = 50, QtyBlock = 48, CreateDTime = "2026-12-04" });
            Assert.True(r9.Ok);
            Assert.Equal(2m, r9.Data!.QtyRemain);
            Assert.Single(await w2.GetMapIDInBoxAsync("2026-12-01", "2026-12-31", "BLK-01"));

            // 10. Rpt_VerifiedIDAndSales_ByPeriod
            var r10 = await w2.CreateVerifiedIDAndSalesAsync(new RptVerifiedIDAndSalesByPeriod { Factory = "X1", ReportDate = "2026-12-04", QtyProduced = 500, QtySales = 400 });
            Assert.True(r10.Ok);
            Assert.Single(await w2.GetVerifiedIDAndSalesAsync("X1", "2026-12-01", "2026-12-31"));

            // 11. RptInv_BalanceSerial (Inv_InventoryBalance)
            var bad11 = await w2.CreateBalanceSerialAsync(new InvInventoryBalance { InvCode = "", PartCode = "SP.01", QtyTotalOK = 10 });
            Assert.False(bad11.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryBalance_Get", bad11.ErrorCode);
            var r11 = await w2.CreateBalanceSerialAsync(new InvInventoryBalance { InvCode = "KHO.1", PartCode = "SP.01", PartName = "SP 1", QtyTotalOK = 100, QtyBlockOK = 10 });
            Assert.True(r11.Ok);
            Assert.Equal(90m, r11.Data!.QtyAvailOK);
            Assert.Equal(100m, r11.Data.QtyPlanTotal);
            Assert.Single(await w2.GetBalanceSerialAsync("SP.01", null));

            // 12. RptInv_InventoryBalanceMonth
            var bad12 = await w2.CreateInventoryBalanceMonthAsync(new RptInvInventoryBalanceMonth { InvCode = "KHO.1", PartCode = "" });
            Assert.False(bad12.Ok);
            Assert.Equal("ErridInBrand.WAS_Rpt_InvInventoryBalanceMonth", bad12.ErrorCode);
            var r12 = await w2.CreateInventoryBalanceMonthAsync(new RptInvInventoryBalanceMonth { InvCode = "KHO.1", PartCode = "SP.01", PartName = "SP 1", PeriodMonth = "2026-12", TotalQtyInvBegin = 50, TotalQtyIn = 100, TotalQtyOut = 30 });
            Assert.True(r12.Ok);
            Assert.Equal(120m, r12.Data!.TotalQtyInvEnd);
            Assert.Single(await w2.GetInventoryBalanceMonthAsync("2026-12", "2026-12", "SP.01"));

            // Idempotent SQLite migration check
            await Seeder.MigrateSqliteAutoAsync(db);
        }
    }
}
