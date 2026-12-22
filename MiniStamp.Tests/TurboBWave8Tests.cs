using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave8Tests
{
    private static (AppDbContext db, ITurboBWave8Service w8, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new TurboBWave8Service(db), conn);
    }

    // ── 1. ModalCommon/Serial ────────────────────────────────────────────────
    [Fact]
    public async Task BalanceSerial_CRUD_PartialPut_And_EscapeLike()
    {
        var (_, w8, conn) = NewEnv(); using (conn)
        {
            var badInv = await w8.CreateBalanceSerialAsync(new InvInventoryBalanceSerial { InvCode = "", ProductCode = "SP1", SerialNo = "S1" }, "test");
            Assert.False(badInv.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryBalanceSerial_OutInvX_InvalidInvCode", badInv.ErrorCode);

            var ok = await w8.CreateBalanceSerialAsync(new InvInventoryBalanceSerial
            {
                InvCode = "KHO-W8", ProductCode = "SP001", SerialNo = "SER_100%_W8", ProductLotNo = "LOT-W8"
            }, "test");
            Assert.True(ok.Ok);

            var dup = await w8.CreateBalanceSerialAsync(new InvInventoryBalanceSerial
            {
                InvCode = "KHO-W8", ProductCode = "SP001", SerialNo = "SER_100%_W8"
            }, "test");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);

            // Partial PUT updates only BlockStatus, preserves ProductLotNo
            var patched = await w8.UpdateBalanceSerialAsync(ok.Data!.Id, new BalanceSerialPatch { BlockStatus = "1" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("LOT-W8", patched.Data!.ProductLotNo);
            Assert.Equal("1", patched.Data.BlockStatus);

            // EscapeLike: searching literal "100%" must match SER_100%_W8 and not match unrelated serials
            await w8.CreateBalanceSerialAsync(new InvInventoryBalanceSerial { InvCode = "KHO-W8", ProductCode = "SP001", SerialNo = "SER-PLAIN-9" }, "test");
            var (matched, total) = await w8.SearchBalanceSerialsAsync("SP001", "KHO-W8", "100%", null, null, 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("SER_100%_W8", matched[0].SerialNo);

            // Exact InvCode: "KHO-W" must not match "KHO-W8"
            var (_, subInvTotal) = await w8.SearchBalanceSerialsAsync(null, "KHO-W", null, null, null, 0, 10);
            Assert.Equal(0, subInvTotal);
        }
    }

    // ── 2. Reports/Rpt_ProductionAndBroken ───────────────────────────────────
    [Fact]
    public async Task ProductionAndBroken_WorkShop_And_Totals_Work()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            var ws = await w8.CreateWorkShopAsync(new MstWorkShop { WorkShopCode = "WS-W8", WorkShopName = "Xưởng W8" }, "test");
            Assert.True(ws.Ok);

            var dupWs = await w8.CreateWorkShopAsync(new MstWorkShop { WorkShopCode = "WS-W8", WorkShopName = "Trùng" }, "test");
            Assert.False(dupWs.Ok);
            Assert.Equal(409, dupWs.StatusCode);

            var patched = await w8.UpdateWorkShopAsync("WS-W8", new WorkShopPatch { FlagInventory = "1" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Xưởng W8", patched.Data!.WorkShopName);
            Assert.Equal("1", patched.Data.FlagInventory);

            db.RptProductionAndBrokens.AddRange(
                new RptProductionAndBroken { RptType = "DAY", WorkShopCode = "WS-W8", ReportDate = "2026-12-01", ShiftCode = "1", ToTalQtyProduction = 500, ToTalQtyBrokenPrd = 4, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 2 },
                new RptProductionAndBroken { RptType = "DAY", WorkShopCode = "WS-W8", ReportDate = "2026-12-02", ShiftCode = "2", ToTalQtyProduction = 300, ToTalQtyBrokenPrd = 2, ToTalQtyBrokenNK = 0, ToTalQtyBrokenInv = 1 });
            await db.SaveChangesAsync();

            var vm = await w8.GetProductionAndBrokenAsync("DAY", "WS-W8", "2026-12-01", "2026-12-31");
            Assert.Equal(2, vm.Rows.Count);
            Assert.Equal(800m, vm.SumOfToTalQtyProduction);
            Assert.Equal(6m, vm.SumOfToTalQtyBrokenPrd);
            Assert.Equal(1m, vm.SumOfToTalQtyBrokenNK);
            Assert.Equal(3m, vm.SumOfToTalQtyBrokenInv);
        }
    }

    // ── 3. Reports/Rpt_Inv_InventoryBalance ──────────────────────────────────
    [Fact]
    public async Task StampGeneralBalance_Create_And_Filter_Work()
    {
        var (_, w8, conn) = NewEnv(); using (conn)
        {
            var bad = await w8.CreateStampGeneralBalanceAsync(new DvpInvStampGeneralBalance { InvCode = "", ProductCode = "SP1" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Rpt_Inv_InventoryBalance_InventoryNotFound", bad.ErrorCode);

            var ok = await w8.CreateStampGeneralBalanceAsync(new DvpInvStampGeneralBalance
            {
                InvCode = "KHO-W8", ProductCode = "SP001", LotNo = "LOT-88", QtyID = 2500, CreateDTime = "2026-12-01"
            }, "test");
            Assert.True(ok.Ok);

            var vm = await w8.GetStampGeneralBalanceAsync("KHO-W8", "SP001", "LOT-88", "2026-12-31");
            Assert.Single(vm.Rows);
            Assert.Equal(2500m, vm.TotalQtyID);
        }
    }

    // ── 4. Ord_OrderTemp/LoadProductOfPromotion ──────────────────────────────
    [Fact]
    public async Task PromotionTierAndSpec_Save_And_Calculate_Work()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            db.Promotions.Add(new PrmPromotion { PRMCodeSys = "PRM-W8", PRMCode = "KM-W8", PRMName = "KM Wave 8", PRMStatus = "ACTIVE" });
            await db.SaveChangesAsync();

            var bad = await w8.SavePromotionTierAndSpecAsync(new PromotionTierSaveRequest { PRMCodeSys = "", Qty = 0 }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Map_IDInBox_Save_Prm_Promotion_Multi_Case1.5", bad.ErrorCode);

            var saved = await w8.SavePromotionTierAndSpecAsync(new PromotionTierSaveRequest
            {
                PRMCodeSys = "PRM-W8", Idx = 1, Qty = 10, UPDc = 5000, ValOrdDc = 20000,
                RefCode = "SP001", RefType = "PRODUCT", U_RefName = "NPK", U_UnitCode = "BAO"
            }, "test");
            Assert.True(saved.Ok);

            var vm = await w8.GetPromotionProductsAsync("PRM-W8", 10, 100000);
            Assert.Single(vm.Tiers);
            Assert.Single(vm.Specs);
            Assert.Equal(5000m, vm.MatchedUnitDiscount);
            Assert.Equal(20000m, vm.MatchedOrderDiscount);
            Assert.Equal(930000m, vm.EstimatedFinalTotal);
        }
    }

    // ── 5. Mst_Product/SearchProduct ─────────────────────────────────────────
    [Fact]
    public async Task SearchProduct_ByProductId_And_Group_Works()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "SP001", ProductCode = "SP001", ProductCodeUser = "SP001", Name = "Phân bón NPK", ProductGrpCode = "GRP1" });
            db.OSPrdCenterPrdProductIDs.Add(new OSPrdCenterPrdProductID { ProductID = "PID-W8-999", SpecCode = "SP001" });
            await db.SaveChangesAsync();

            var (items, total) = await w8.SearchProductsByIdOrKeywordAsync("PID-W8-999", "GRP1", 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("SP001", items[0].Code);
        }
    }

    // ── 6. Account/Login ─────────────────────────────────────────────────────
    [Fact]
    public async Task Login_Validates_Active_Password_And_Writes_AuditLog()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            db.SysUsers.Add(new SysUser
            {
                UserCode = "w8@lamthao.vn", UserName = "W8 User", MST = "0106881234",
                FlagActive = "1", UserPassword = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("pass1234")))
            });
            await db.SaveChangesAsync();

            var wrong = await w8.LoginAsync(new LoginRequestW8 { UserCodeLogin = "w8@lamthao.vn", PasswordLogin = "wrong" });
            Assert.False(wrong.Ok);
            Assert.Equal("ErridInBrand.Sys_User_Login_InvalidPassword", wrong.ErrorCode);

            var ok = await w8.LoginAsync(new LoginRequestW8 { UserCodeLogin = "w8@lamthao.vn", PasswordLogin = "pass1234", RememberMe = true, RedirectUrl = "/Home" });
            Assert.True(ok.Ok);
            Assert.True(ok.Data!.RememberMe);

            var logs = await w8.GetRecentLoginLogsAsync("w8@lamthao.vn");
            Assert.Equal(2, logs.Count);

            // Chuỗi băm bị lộ không đăng nhập được; tài khoản chưa có mật khẩu cũng vậy
            var user = db.SysUsers.First(u => u.UserCode == "w8@lamthao.vn");
            Assert.False((await w8.LoginAsync(new LoginRequestW8 { UserCodeLogin = user.UserCode, PasswordLogin = user.UserPassword! })).Ok);
            user.UserPassword = "";
            await db.SaveChangesAsync();
            Assert.False((await w8.LoginAsync(new LoginRequestW8 { UserCodeLogin = user.UserCode, PasswordLogin = "batky123" })).Ok);
            Assert.Equal("SUCCESS", logs[0].LoginStatus);
        }
    }

    // ── 7 & 8. InvoiceTemGroup_Selected & LoadInvoiceType ────────────────────
    [Fact]
    public async Task TempGroup_And_InvoiceType_CRUD_Work()
    {
        var (_, w8, conn) = NewEnv(); using (conn)
        {
            var tg = await w8.CreateOrSelectTempGroupAsync(new InvoiceTempGroup
            {
                InvoiceTGroupCode = "TG-W8-01", InvoiceTGroupName = "Mẫu W8", MST = "0106881234", TTType = "TT68", VATType = "1VAT"
            }, "test");
            Assert.True(tg.Ok);

            var tgPatch = await w8.UpdateTempGroupAsync("TG-W8-01", new TempGroupPatch { VATType = "nVAT" }, "test");
            Assert.True(tgPatch.Ok);
            Assert.Equal("Mẫu W8", tgPatch.Data!.InvoiceTGroupName);
            Assert.Equal("nVAT", tgPatch.Data.VATType);

            var it = await w8.CreateInvoiceTypeAsync(new MstInvoiceType
            {
                InvoiceType = "01GTKT-W8", InvoiceTypeName = "HĐ GTGT W8", TTType = "TT68"
            }, "test");
            Assert.True(it.Ok);
            var (itList, itTotal) = await w8.SearchInvoiceTypesAsync("TT68", "1", "W8", 0, 10);
            Assert.Equal(1, itTotal);
            Assert.Single(itList);
        }
    }

    // ── 9 & 10. LoadTableHangHoa & LoadMauHD ─────────────────────────────────
    [Fact]
    public async Task LoadTableHangHoa_VATRates_And_LoadMauHD_Work()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            var vr = await w8.CreateVATRateAsync(new MstVATRate { VATRateCode = "VAT8", VATRate = 8, VATDesc = "Thuế 8%" }, "test");
            Assert.True(vr.Ok);

            db.InvoiceInvoiceDtls.AddRange(
                new InvoiceInvoiceDtl { InvoiceCode = "INV-W8", SpecCode = "SP1", VATRateCode = "VAT5", VATRate = 5, ValInvoice = 1000000, ValTax = 50000 },
                new InvoiceInvoiceDtl { InvoiceCode = "INV-W8", SpecCode = "SP2", VATRateCode = "VAT10", VATRate = 10, ValInvoice = 2000000, ValTax = 200000 });
            db.InvoiceTempInvoices.Add(new InvoiceTempInvoice
            {
                TInvoiceCode = "TINV-W8", TInvoiceName = "Mẫu W8", InvoiceType = "01GTKT", itg_TTType = "TT68",
                FormNo = "1", Sign = "C26TAA", itg_VATType = "1VAT", FlagActive = "1"
            });
            await db.SaveChangesAsync();

            var tbl = await w8.GetTableHangHoaAsync(null, "SPEC", "TINV-W8", "INV-W8");
            Assert.Equal(1000000m, tbl.ValGoodsVAT5);
            Assert.Equal(50000m, tbl.ValVAT5);
            Assert.Equal(2000000m, tbl.ValGoodsVAT10);
            Assert.Equal(200000m, tbl.ValVAT10);

            var (mauList, mauTotal) = await w8.LoadMauHDAsync("01GTKT", "TT68", "1", 0, 10);
            Assert.Equal(1, mauTotal);
            Assert.Equal("C26TAA", mauList[0].Sign);
        }
    }

    // ── 11 & 12. LoadMst_District & LoadMst_GovTaxIDInSolution ───────────────
    [Fact]
    public async Task District_Province_And_GovTaxIdInSolution_Work()
    {
        var (db, w8, conn) = NewEnv(); using (conn)
        {
            var badDist = await w8.CreateDistrictAsync(new MstDistrict { DistrictCode = "999", ProvinceCode = "NOPE", DistrictName = "Bad" }, "test");
            Assert.False(badDist.Ok);
            Assert.Equal("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", badDist.ErrorCode);

            await w8.CreateProvinceAsync(new MstProvince { ProvinceCode = "01", ProvinceName = "Hà Nội" }, "test");
            var dist = await w8.CreateDistrictAsync(new MstDistrict { DistrictCode = "005", ProvinceCode = "01", DistrictName = "Cầu Giấy" }, "test");
            Assert.True(dist.Ok);

            var patch = await w8.UpdateDistrictAsync("005", new DistrictPatch { DistrictName = "Quận Cầu Giấy" }, "test");
            Assert.True(patch.Ok);
            Assert.Equal("01", patch.Data!.ProvinceCode);

            db.MstGovTaxIDs.Add(new MstGovTaxID { GovTaxID = "10105", GovTaxName = "CCT Cầu Giấy", ProvinceCode = "01", DistrictCode = "005", FlagActive = "1" });
            await db.SaveChangesAsync();

            var (cqt, total) = await w8.SearchGovTaxIdInSolutionAsync("005", "01", "1", "Cầu Giấy", 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("10105", cqt[0].GovTaxID);
        }
    }

    // ── Tenant isolation check (HasQueryFilter) ──────────────────────────────
    [Fact]
    public async Task Wave8_Entities_Respect_TenantIsolation()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var orgA = Guid.NewGuid();
        var orgB = Guid.NewGuid();

        using (var dbA = new AppDbContext(opt, new TenantContext { OrgId = orgA }))
        {
            dbA.Database.EnsureCreated();
            dbA.MstWorkShops.Add(new MstWorkShop { WorkShopCode = "WS-A", WorkShopName = "A" });
            dbA.MstProvinces.Add(new MstProvince { ProvinceCode = "99", ProvinceName = "Prov A" });
            await dbA.SaveChangesAsync();
        }
        using (var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgB }))
        {
            Assert.Empty(await dbB.MstWorkShops.ToListAsync());
            Assert.Empty(await dbB.MstProvinces.ToListAsync());
        }
        conn.Dispose();
    }
}
