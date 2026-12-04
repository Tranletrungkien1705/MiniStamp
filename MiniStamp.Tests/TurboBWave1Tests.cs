using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave1Tests
{
    private static (AppDbContext db, ITurboBService tb, IInBrandBizService core, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBService(db, core), core, conn);
    }

    // ── 1. Mst_Customer/AdditionalInformation ────────────────────────────────
    [Fact]
    public async Task AdditionalInformation_ValidUpdateAndGuards()
    {
        var (db, tb, core, conn) = NewEnv(); using (conn)
        {
            db.MstGovIDTypes.Add(new MstGovIDType { GovIDType = "CCCD", GovIDTypeName = "Căn cước công dân", FlagActive = "1" });
            await db.SaveChangesAsync();

            var c = await core.ValidateAndCreateCustomerAsync(new MstCustomer
            {
                CustomerCode = "KH-TB1", CustomerName = "Công ty A", CustomerType = "TOCHUC"
            });
            Assert.True(c.Ok);

            // Guard: invalid JSON
            var badJson = await tb.UpdateCustomerAdditionalInfoAsync(c.Data!.Id, new CustomerAdditionalInfoInput
            {
                ListOfCustDynamicFieldValue = "{not-valid-json"
            });
            Assert.False(badJson.Ok);
            Assert.Equal("Customer_DynamicField_SaveX_Input_TblInvalid", badJson.ErrorCode);

            // Guard: unknown GovIDType
            var badGov = await tb.UpdateCustomerAdditionalInfoAsync(c.Data.Id, new CustomerAdditionalInfoInput
            {
                GovIDType = "UNKNOWN_DOC"
            });
            Assert.False(badGov.Ok);
            Assert.Equal("Mst_GovIDType_CheckDB_GovIDTypeNotFound", badGov.ErrorCode);

            // Positive update + preserves CustomerName & CustomerCode
            var ok = await tb.UpdateCustomerAdditionalInfoAsync(c.Data.Id, new CustomerAdditionalInfoInput
            {
                RepresentName = "Nguyễn Văn An",
                RepresentPosition = "Giám đốc",
                GovIDType = "CCCD",
                GovIDCardNo = "001090001234",
                BankAccountNo = "123456789",
                BankName = "Vietcombank",
                InvoiceOrgName = "Công ty A",
                MST = "0101234567",
                ListOfCustDynamicFieldValue = "{\"CHANNEL\":\"Đại lý cấp 1\"}"
            });
            Assert.True(ok.Ok);
            Assert.Equal("Công ty A", ok.Data!.CustomerName);
            Assert.Equal("Căn cước công dân", ok.Data.mg_GovIDTypeName);
            Assert.Equal("{\"CHANNEL\":\"Đại lý cấp 1\"}", ok.Data.ListOfCustDynamicFieldValue);

            var df = await tb.CreateCustomerDynamicFieldAsync(new CustomerDynamicField { Code = "TAX_OFF", Title = "Chi cục thuế" });
            Assert.True(df.Ok);
        }
    }

    // ── 2. Mst_TplViewEvent ──────────────────────────────────────────────────
    [Fact]
    public async Task TplViewEvent_CrudPartialPutAndFlagBGGuard()
    {
        var (_, tb, _, conn) = NewEnv(); using (conn)
        {
            var bad = await tb.CreateTplViewEventAsync(new MstTplViewEvent { TplVECode = "", TplVEDesc = "x", TplVEDetail = "{}" });
            Assert.False(bad.Ok);
            Assert.Equal("Mst_TplViewEvent_Create_InvalidTplVECode", bad.ErrorCode);

            // Built-in FlagBG=1 cannot be updated or deleted
            var bg = await tb.CreateTplViewEventAsync(new MstTplViewEvent
            {
                TplVECode = "TPL.SYS", TplVEDesc = "System", TplVEDetail = "{}", FlagBG = "1"
            });
            Assert.True(bg.Ok);
            var updBg = await tb.UpdateTplViewEventAsync(bg.Data!.Id, new TplViewEventPatch { TplVEDesc = "Hacked" });
            Assert.False(updBg.Ok);
            Assert.Equal("Mst_TplViewEvent_CheckDB_FlagBGNotMatched", updBg.ErrorCode);
            var delBg = await tb.DeleteTplViewEventAsync(bg.Data.Id);
            Assert.False(delBg.Ok);
            Assert.Equal("Mst_TplViewEvent_CheckDB_FlagBGNotMatched", delBg.ErrorCode);

            // Regular template partial update preserves Remark & CTECode
            var u = await tb.CreateTplViewEventAsync(new MstTplViewEvent
            {
                TplVECode = "TPL.USR", TplVEDesc = "User tpl", TplVEDetail = "{\"a\":1}", CTECode = "CTE.XK", Remark = "Keep"
            });
            Assert.True(u.Ok);
            var upd = await tb.UpdateTplViewEventAsync(u.Data!.Id, new TplViewEventPatch { TplVEDesc = "Updated desc" });
            Assert.True(upd.Ok);
            Assert.Equal("Updated desc", upd.Data!.TplVEDesc);
            Assert.Equal("Keep", upd.Data.Remark);
            Assert.Equal("CTE.XK", upd.Data.CTECode);
            Assert.True((await tb.DeleteTplViewEventAsync(u.Data.Id)).Ok);
        }
    }

    // ── 3. Mst_UserMapInventory ──────────────────────────────────────────────
    [Fact]
    public async Task UserMapInventory_SaveAndGuards()
    {
        var (db, tb, _, conn) = NewEnv(); using (conn)
        {
            db.SysUsers.Add(new SysUser { UserCode = "kien", UserName = "Kiên", FlagActive = "1" });
            db.SysUsers.Add(new SysUser { UserCode = "admin", UserName = "Admin", FlagActive = "1" });
            await db.SaveChangesAsync();

            var inv = await tb.CreateInventoryAsync(new MstInventory { InvCode = "KHO.01", InvName = "Kho 01", FlagActive = "1", FlagIn_Out = "1" });
            Assert.True(inv.Ok);

            var badInv = await tb.SaveUserMapInventoryAsync("KHO.NONE", new[] { "kien" }, null);
            Assert.False(badInv.Ok);
            Assert.Equal("Mst_UserMapInventory_Save_MstUserMapInventoryTblNotFound", badInv.ErrorCode);

            var badUser = await tb.SaveUserMapInventoryAsync("KHO.01", new[] { "ghost" }, null);
            Assert.False(badUser.Ok);
            Assert.Equal("Mst_UserMapInventory_Save_Mst_UserMapInventoryTblInvalid", badUser.ErrorCode);

            var badEmpty = await tb.SaveUserMapInventoryAsync("KHO.01", Array.Empty<string>(), null);
            Assert.False(badEmpty.Ok);
            Assert.Equal("Mst_UserMapInventory_Save_Mst_UserMapInventoryTblInvalid", badEmpty.ErrorCode);

            var invClosed = await tb.CreateInventoryAsync(new MstInventory { InvCode = "KHO.NOINOUT", InvName = "Kho đóng", FlagActive = "1", FlagIn_Out = "0" });
            Assert.True(invClosed.Ok);
            var badInOut = await tb.SaveUserMapInventoryAsync("KHO.NOINOUT", new[] { "kien" }, null);
            Assert.False(badInOut.Ok);
            Assert.Equal("Mst_Inventory_CheckDB_InventoryStatusNotMatched", badInOut.ErrorCode);

            var ok = await tb.SaveUserMapInventoryAsync("KHO.01", new[] { "kien", "admin", "kien" }, "Gán test");
            Assert.True(ok.Ok);
            Assert.Equal(2, ok.Data!.Count);
            Assert.All(ok.Data, x => Assert.Equal("NET001", x.NetworkID));
        }
    }

    // ── 4. Mst_ColumnConfigGroup ─────────────────────────────────────────────
    [Fact]
    public async Task ColumnConfigGroup_FormatRangeAndPartialPut()
    {
        var (_, tb, _, conn) = NewEnv(); using (conn)
        {
            var badFmt = await tb.CreateColumnConfigGroupAsync(new MstColumnConfigGroup
            {
                ColumnConfigGrpCode = "QTY", ColumnGrpName = "SL", ColumnGrpFormat = -1
            });
            Assert.False(badFmt.Ok);
            Assert.Equal("Mst_ColumnConfigGroup_Create_Invalid_GrpFormat", badFmt.ErrorCode);

            var bigFmt = await tb.CreateColumnConfigGroupAsync(new MstColumnConfigGroup
            {
                ColumnConfigGrpCode = "QTY12", ColumnGrpName = "SL 12", ColumnGrpFormat = 12
            });
            Assert.True(bigFmt.Ok);

            var c = await tb.CreateColumnConfigGroupAsync(new MstColumnConfigGroup
            {
                ColumnConfigGrpCode = "QTY", ColumnGrpName = "Số lượng", ColumnGrpFormat = 3, ColumnGrpDesc = "Mô tả gốc"
            });
            Assert.True(c.Ok);

            var upd = await tb.UpdateColumnConfigGroupAsync(c.Data!.Id, new ColumnConfigGroupPatch { ColumnGrpFormat = 4 });
            Assert.True(upd.Ok);
            Assert.Equal(4, upd.Data!.ColumnGrpFormat);
            Assert.Equal("Số lượng", upd.Data.ColumnGrpName);
            Assert.Equal("Mô tả gốc", upd.Data.ColumnGrpDesc);
        }
    }

    // ── 5. Mst_InvInType ─────────────────────────────────────────────────────
    [Fact]
    public async Task InvInType_CrudAndInUseDeleteGuard()
    {
        var (db, tb, _, conn) = NewEnv(); using (conn)
        {
            var c = await tb.CreateInvInTypeAsync(new MstInvInType { InvInType = "NHAP99", InvInTypeName = "Nhập mẫu", FlagActive = "1", FlagStatistic = "1" });
            Assert.True(c.Ok);

            var dup = await tb.CreateInvInTypeAsync(new MstInvInType { InvInType = "NHAP99", InvInTypeName = "Dup" });
            Assert.False(dup.Ok);
            Assert.Equal("Mst_InvInType_CheckDB_InvInTypeExist", dup.ErrorCode);

            var upd = await tb.UpdateInvInTypeAsync(c.Data!.Id, new InvInTypePatch { InvInTypeName = "Nhập mẫu 2" });
            Assert.True(upd.Ok);
            Assert.Equal("1", upd.Data!.FlagStatistic);

            db.InventoryIns.Add(new InvFInventoryIn { IF_InvInNo = "PNK-TEST", InvInType = "NHAP99" });
            await db.SaveChangesAsync();

            var delBlocked = await tb.DeleteInvInTypeAsync(c.Data.Id);
            Assert.False(delBlocked.Ok);
            Assert.Equal("Mst_InvInType_Delete_InvInTypeNotAllowDelete", delBlocked.ErrorCode);
        }
    }

    // ── 6. Mst_InvOutType ────────────────────────────────────────────────────
    [Fact]
    public async Task InvOutType_CrudAndInUseDeleteGuard()
    {
        var (db, tb, _, conn) = NewEnv(); using (conn)
        {
            var c = await tb.CreateInvOutTypeAsync(new MstInvOutType { InvOutType = "XUAT99", InvOutTypeName = "Xuất mẫu", FlagActive = "1", FlagStatistic = "0" });
            Assert.True(c.Ok);

            var upd = await tb.UpdateInvOutTypeAsync(c.Data!.Id, new InvOutTypePatch { InvOutTypeName = "Xuất mẫu 2" });
            Assert.True(upd.Ok);
            Assert.Equal("0", upd.Data!.FlagStatistic);

            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK-TEST", InvOutType = "XUAT99" });
            await db.SaveChangesAsync();

            var delBlocked = await tb.DeleteInvOutTypeAsync(c.Data.Id);
            Assert.False(delBlocked.Ok);
            Assert.Equal("Mst_InvOutType_Delete_InvOutTypeNotAllowDelete", delBlocked.ErrorCode);
        }
    }

    // ── 7. Mst_TemplateNWType ────────────────────────────────────────────────
    [Fact]
    public async Task TemplateNWType_CrudAndStatusGuard()
    {
        var (_, tb, _, conn) = NewEnv(); using (conn)
        {
            var badStatus = await tb.CreateTemplateNWTypeAsync(new MstTemplateNWType
            {
                TplNWType = "FRUIT", TplNWTDesc = "Hoa quả", TplNWTStatus = "BAD"
            });
            Assert.False(badStatus.Ok);
            Assert.Equal("Mst_TemplateNWType_SaveX_InvalidStatus", badStatus.ErrorCode);

            var ok = await tb.CreateTemplateNWTypeAsync(new MstTemplateNWType
            {
                TplNWType = "FRUIT", TplNWTDesc = "Hoa quả", TplNWTStatus = "PENDING", Remark = "R1"
            });
            Assert.True(ok.Ok);

            var upd = await tb.UpdateTemplateNWTypeAsync(ok.Data!.Id, new TemplateNWTypePatch { TplNWTDesc = "Trái cây sạch" });
            Assert.True(upd.Ok);
            Assert.Equal("Trái cây sạch", upd.Data!.TplNWTDesc);
            Assert.Equal("R1", upd.Data.Remark);
            Assert.True((await tb.DeleteTemplateNWTypeAsync(ok.Data.Id)).Ok);

            var approved = await tb.CreateTemplateNWTypeAsync(new MstTemplateNWType
            {
                TplNWType = "AGRO2", TplNWTDesc = "Đã duyệt", TplNWTStatus = "APPROVE"
            });
            Assert.True(approved.Ok);
            var updBlocked = await tb.UpdateTemplateNWTypeAsync(approved.Data!.Id, new TemplateNWTypePatch { TplNWTDesc = "Sửa" });
            Assert.False(updBlocked.Ok);
            Assert.Equal("Mst_TemplateNWType_SaveX_InvalidStatus", updBlocked.ErrorCode);
            var delBlocked = await tb.DeleteTemplateNWTypeAsync(approved.Data.Id);
            Assert.False(delBlocked.Ok);
            Assert.Equal("Mst_TemplateNWType_SaveX_InvalidStatus", delBlocked.ErrorCode);
        }
    }

    // ── 8. Rpt_Inv_InventoryBalance ──────────────────────────────────────────
    [Fact]
    public async Task InventoryBalance_AggregatesWarehousesAndConvertsChildUnits()
    {
        var (db, tb, _, conn) = NewEnv(); using (conn)
        {
            db.Products.AddRange(
                new Product { Code = "SP.THUNG", Name = "Thùng", ProductCode = "PRD.THUNG", ProductCodeBase = "PRD.THUNG", UnitCode = "THUNG", ValConvert = 12 },
                new Product { Code = "SP.CHAI", Name = "Chai", ProductCode = "PRD.CHAI", ProductCodeBase = "PRD.THUNG", UnitCode = "CHAI", ValConvert = 1 }
            );
            db.RptInvInventoryBalances.AddRange(
                new RptInvInventoryBalance { InvCode = "KHO.HN", ProductCode = "PRD.THUNG", mp_ProductCodeBase = "PRD.THUNG", mp_ProductCodeUser = "SP.THUNG", mp_ProductName = "Nước suối", mp_UnitCode = "THUNG", mp_ValConvert = 12, QtyTotalOK = 10, QtyAvailOK = 9, QtyBlockOK = 1, ReportDateUTC = "2026-12-04" },
                new RptInvInventoryBalance { InvCode = "KHO.HCM", ProductCode = "PRD.THUNG", mp_ProductCodeBase = "PRD.THUNG", mp_ProductCodeUser = "SP.THUNG", mp_ProductName = "Nước suối", mp_UnitCode = "THUNG", mp_ValConvert = 12, QtyTotalOK = 5, QtyAvailOK = 5, QtyBlockOK = 0, ReportDateUTC = "2026-12-04" }
            );
            await db.SaveChangesAsync();

            var rpt = await tb.GetInventoryBalanceReportAsync(null, "PRD.THUNG", "2026-12-04");
            Assert.Single(rpt);
            Assert.Equal(15m, rpt[0].QtyTotalOK);
            Assert.Equal("KHO.HCM,KHO.HN".Length, rpt[0].ListInvCode.Length);
            Assert.Single(rpt[0].ListChild);
            Assert.Equal(180m, rpt[0].ListChild[0].QtyTotalOK);
        }
    }

    // ── 9 & 10. Rpt_ProductionAndBroken DAY & MONTH + MigrateSqliteAutoAsync ─
    [Fact]
    public async Task ProductionAndBroken_DayAndMonthAndMigrateAuto()
    {
        var (db, tb, _, conn) = NewEnv(); using (conn)
        {
            var neg = await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12-04", ToTalQtyProduction = -1 });
            Assert.False(neg.Ok);
            Assert.Equal("Rpt_ProductionAndBroken", neg.ErrorCode);

            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12-04", ShiftCode = "Shift3", ToTalQtyProduction = 100, ToTalQtyBrokenPrd = 1, ToTalQtyBrokenNK = 1, RptType = "DAY" });
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12-04", ShiftCode = "Shift1", ToTalQtyProduction = 200, ToTalQtyBrokenPrd = 2, ToTalQtyBrokenNK = 1, RptType = "DAY" });
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12-04", ShiftCode = "Shift2", ToTalQtyProduction = 300, ToTalQtyBrokenPrd = 3, ToTalQtyBrokenNK = 0, RptType = "DAY" });
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12-04", ShiftCode = "ShiftAll", ToTalQtyProduction = 600, ToTalQtyBrokenPrd = 6, ToTalQtyBrokenNK = 2, ToTalQtyBrokenInv = 4, RptType = "DAY" });

            var dayRpt = await tb.GetProductionAndBrokenDayAsync("2026-12-01", "2026-12-31", null);
            Assert.Single(dayRpt.ListDay);
            Assert.Equal(4, dayRpt.ListDay[0].Shifts.Count);
            Assert.Equal("Shift3", dayRpt.ListDay[0].Shifts[0].ShiftCode);
            Assert.Equal(600, dayRpt.SumOfToTalQtyProduction);
            Assert.Equal(4, dayRpt.SumOfToTalQtyBrokenInv);

            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12", WorkShopCode = "L1", ToTalQtyProduction = 1000, ToTalQtyBrokenPrd = 10, ToTalQtyBrokenNK = 2, ToTalQtyBrokenInv = 1, RptType = "MONTH" });
            await tb.CreateProductionAndBrokenAsync(new RptProductionAndBroken { ReportDate = "2026-12", WorkShopCode = "L2", ToTalQtyProduction = 500, ToTalQtyBrokenPrd = 5, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 2, RptType = "MONTH" });

            var monthRpt = await tb.GetProductionAndBrokenMonthAsync("2026-01", "2026-12", null);
            Assert.Single(monthRpt.ListMonth);
            Assert.Equal(1500, monthRpt.ListMonth[0].ToTalQtyProduction);
            Assert.Equal(3, monthRpt.SumOfToTalQtyBrokenInv);

            // Idempotent SQLite migration check
            await Seeder.MigrateSqliteAutoAsync(db);
        }
    }
}
