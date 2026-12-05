using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave7Tests
{
    private static (AppDbContext db, ITurboBWave7Service w7, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new TurboBWave7Service(db), conn);
    }

    // ── 1. Invoice_ImportExcel ───────────────────────────────────────────────
    [Fact]
    public async Task ImportExcel_CRUD_PartialPut_And_Guards()
    {
        var (_, w7, conn) = NewEnv(); using (conn)
        {
            var bad = await w7.CreateImportExcelAsync(new InvoiceImportExcel { InvoiceCode = "" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal(400, bad.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", bad.ErrorCode);

            var ok = await w7.CreateImportExcelAsync(new InvoiceImportExcel
            {
                InvoiceCode = "IMP-W7-001", Idx = 1, CustomerNNTCode = "CUS1", CustomerNNTName = "Khách W7",
                SpecCode = "SP001", SpecName = "NPK", Qty = 10, UnitPrice = 50000, VATRate = 10, FormNo = "01GTKT0/001", Sign = "LT/26E"
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal(500000m, ok.Data!.ValInvoice);
            Assert.Equal(50000m, ok.Data.ValTax);

            var dup = await w7.CreateImportExcelAsync(new InvoiceImportExcel
            {
                InvoiceCode = "IMP-W7-001", Idx = 1, CustomerNNTCode = "CUS1", SpecCode = "SP001"
            }, "test");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceExist", dup.ErrorCode);

            // Partial PUT anti-wipe: only Remark updated, CustomerNNTName preserved
            var patched = await w7.UpdateImportExcelAsync(ok.Data.Id, new InvoiceImportExcelPatch { Remark = "Đã đối chiếu" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Khách W7", patched.Data!.CustomerNNTName);
            Assert.Equal("Đã đối chiếu", patched.Data.Remark);

            var (items, total) = await w7.SearchImportExcelAsync("IMP-W7", null, "01GTKT0/001", "LT/26E", 0, 10);
            Assert.Equal(1, total);
            Assert.Single(items);

            var notFound = await w7.UpdateImportExcelAsync(99999, new InvoiceImportExcelPatch { Remark = "x" }, "test");
            Assert.False(notFound.Ok);
            Assert.Equal(404, notFound.StatusCode);
        }
    }

    // ── 2. Mst_GovTaxID ──────────────────────────────────────────────────────
    [Fact]
    public async Task GovTaxId_CRUD_ExactProvince_And_Guards()
    {
        var (_, w7, conn) = NewEnv(); using (conn)
        {
            var bad = await w7.CreateGovTaxIdAsync(new MstGovTaxID { GovTaxID = "", GovTaxName = "CQT" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridNTVAN.Mst_GovTaxID_Create_InvalidGovTaxID", bad.ErrorCode);

            var ok = await w7.CreateGovTaxIdAsync(new MstGovTaxID
            {
                GovTaxID = "10500", GovTaxName = "Chi cục Thuế Ba Đình", ProvinceCode = "01", DistrictCode = "001", Address = "Hà Nội", FlagActive = "1"
            }, "test");
            Assert.True(ok.Ok);

            var dup = await w7.CreateGovTaxIdAsync(new MstGovTaxID { GovTaxID = "10500", GovTaxName = "Trùng" }, "test");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);
            Assert.Equal("ErridNTVAN.Mst_GovTaxID_CheckDB_GovTaxIDExist", dup.ErrorCode);

            var patch = await w7.UpdateGovTaxIdAsync("10500", new MstGovTaxIdPatch { ContactPhone = "02438889999" }, "test");
            Assert.True(patch.Ok);
            Assert.Equal("Chi cục Thuế Ba Đình", patch.Data!.GovTaxName);
            Assert.Equal("02438889999", patch.Data.ContactPhone);

            // Exact GovTaxID, ProvinceCode & DistrictCode filter
            var (sub, subTotal) = await w7.SearchGovTaxIdsAsync("105", null, null, null, null, 0, 10);
            Assert.Equal(0, subTotal);
            var (subDist, subDistTotal) = await w7.SearchGovTaxIdsAsync(null, "01", "00", null, null, 0, 10);
            Assert.Equal(0, subDistTotal);
            var (exact, exactTotal) = await w7.SearchGovTaxIdsAsync("10500", "01", "001", "Ba Đình", "1", 0, 10);
            Assert.Equal(1, exactTotal);

            var nf = await w7.DeleteGovTaxIdAsync("NOPE");
            Assert.False(nf.Ok);
            Assert.Equal(404, nf.StatusCode);
        }
    }

    // ── 3. Invoice_TempInvoice/LoadInvoiceTypeByTTType ───────────────────────
    [Fact]
    public async Task LoadInvoiceTypeByTTType_TT68_And_Guards()
    {
        var (db, w7, conn) = NewEnv(); using (conn)
        {
            db.MstInvoiceNNTTypes.Add(new MstInvoiceNNTType { InvoiceNNTTypeCode = "T", Desc = "Doanh nghiệp", FlagActive = "1" });
            await db.SaveChangesAsync();

            var badNnt = await w7.SaveTempInvoiceTTTypeAsync(new SaveTempInvoiceTTTypeRequest
            {
                TInvoiceCode = "T-BAD", MST = "0106881234", TTType = "TT68", FormNo = "1", Sign = "C26ZAA", InvoiceNNTTypeCode = "Z"
            }, "test");
            Assert.False(badNnt.Ok);
            Assert.Equal("ErridNTVAN.Mst_InvoiceNNTType_Get", badNnt.ErrorCode);

            var ok = await w7.SaveTempInvoiceTTTypeAsync(new SaveTempInvoiceTTTypeRequest
            {
                TInvoiceCode = "T-TT68-1", TInvoiceName = "Mẫu TT68", MST = "0106881234",
                TTType = "TT68", FormNo = "1", Sign = "1k26taa", InvoiceNNTTypeCode = "T"
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal("1K26TAA", ok.Data!.Sign);

            // Fallback MST + uppercase duplicate check
            var dupUpper = await w7.SaveTempInvoiceTTTypeAsync(new SaveTempInvoiceTTTypeRequest
            {
                TInvoiceCode = "T-TT68-DUP", MST = "", TTType = "TT68", FormNo = "1", Sign = "1K26TAA", InvoiceNNTTypeCode = "T"
            }, "test");
            Assert.False(dupUpper.Ok);
            Assert.Equal(409, dupUpper.StatusCode);

            // TT32 CheckFormatSign
            var badTt32 = await w7.SaveTempInvoiceTTTypeAsync(new SaveTempInvoiceTTTypeRequest
            {
                TInvoiceCode = "T-TT32-BAD", MST = "0106881234", TTType = "TT32", FormNo = "01GTKT0/001", Sign = "BAD"
            }, "test");
            Assert.False(badTt32.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_CheckFormatSign", badTt32.ErrorCode);

            var vm = await w7.GetInvoiceTypeByTTTypeAsync("TT68", "T-TT68-1", "T");
            Assert.Equal("TT68", vm.TTType);
            Assert.Equal("1K26TAA", vm.Sign);
            Assert.Equal("K", vm.HasCQTCode);
            Assert.Single(vm.NntTypes);
        }
    }

    // ── 4. Invoice_Invoice/LoadProductID ─────────────────────────────────────
    [Fact]
    public async Task ProductId_CRUD_And_PartialPut()
    {
        var (_, w7, conn) = NewEnv(); using (conn)
        {
            var bad = await w7.CreateProductIdAsync(new OSPrdCenterPrdProductID { ProductID = "", SpecCode = "SP1" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Prd_ProductID_Create", bad.ErrorCode);

            var ok = await w7.CreateProductIdAsync(new OSPrdCenterPrdProductID
            {
                ProductID = "PID-W7-001", SpecCode = "SP001", LOTNo = "LOT-99", WarrantyDuration = 12, Buyer = "Anh A"
            }, "test");
            Assert.True(ok.Ok);

            var dup = await w7.CreateProductIdAsync(new OSPrdCenterPrdProductID { ProductID = "PID-W7-001", SpecCode = "SP001" }, "test");
            Assert.False(dup.Ok);
            Assert.Equal(409, dup.StatusCode);

            var patched = await w7.UpdateProductIdAsync("PID-W7-001", new ProductIdPatch { ProductIDStatus = "WARRANTY" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Anh A", patched.Data!.Buyer);
            Assert.Equal("WARRANTY", patched.Data.ProductIDStatus);

            var nf = await w7.UpdateProductIdAsync("PID-NONE", new ProductIdPatch { Buyer = "x" }, "test");
            Assert.False(nf.Ok);
            Assert.Equal(404, nf.StatusCode);
        }
    }

    // ── 5, 6, 7. Account/Reset, Register/ResetPassword, Sys_User/ShowPopupChangePassword ──
    [Fact]
    public async Task PasswordReset_And_AdminChangePassword_Work_And_Validate()
    {
        var (db, w7, conn) = NewEnv(); using (conn)
        {
            db.SysUsers.Add(new SysUser { UserCode = "u@lamthao.vn", UserName = "User", EMail = "u@lamthao.vn", FlagActive = "1" });
            db.PasswordResetLogs.Add(new PasswordResetLog { ResetCode = "UUID-W7-123", Email = "u@lamthao.vn", UserCode = "u@lamthao.vn", Status = "PENDING" });
            await db.SaveChangesAsync();

            var badShort = await w7.ResetPasswordByEmailOrCodeAsync(new ResetPasswordRequest
            {
                Email = "u@lamthao.vn", NewPassword = "123", ConfirmPassword = "123"
            }, "Account/Reset", "test");
            Assert.False(badShort.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", badShort.ErrorCode);

            var badCode = await w7.ResetPasswordByEmailOrCodeAsync(new ResetPasswordRequest
            {
                Email = "u@lamthao.vn", NewPassword = "secret123", ConfirmPassword = "secret123", Code = "WRONG-UUID"
            }, "Register/ResetPassword", "test");
            Assert.False(badCode.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_ResetPassword", badCode.ErrorCode);

            var okReg = await w7.ResetPasswordByEmailOrCodeAsync(new ResetPasswordRequest
            {
                Email = "u@lamthao.vn", NewPassword = "secret123", ConfirmPassword = "secret123", Code = "UUID-W7-123"
            }, "Register/ResetPassword", "test");
            Assert.True(okReg.Ok);
            var log = await db.PasswordResetLogs.AsNoTracking().FirstAsync(x => x.ResetCode == "UUID-W7-123");
            Assert.Equal("COMPLETED", log.Status);

            var nfAdmin = await w7.AdminChangePasswordAsync(new AdminChangePasswordRequest
            {
                UserCode = "missing@x.vn", NewPassword = "secret123", ConfirmPassword = "secret123"
            }, "test");
            Assert.False(nfAdmin.Ok);
            Assert.Equal(404, nfAdmin.StatusCode);

            var okAdmin = await w7.AdminChangePasswordAsync(new AdminChangePasswordRequest
            {
                UserCode = "u@lamthao.vn", NewPassword = "newpass456", ConfirmPassword = "newpass456"
            }, "test");
            Assert.True(okAdmin.Ok);
        }
    }

    // ── 8. Notification/Setting (Scoped Anti-Wipe) ───────────────────────────
    [Fact]
    public async Task NotificationSetting_Save_And_ScopedAntiWipe()
    {
        var (db, w7, conn) = NewEnv(); using (conn)
        {
            db.NotificationSettings.Add(new NotificationSetting { UserCode = "u@test.vn", Sound = true, Popup = true });
            db.NotificationSettingItems.AddRange(
                new NotificationSettingItem { UserCode = "u@test.vn", SolutionCode = "INBRAND", SolutionName = "InBrand", TypeCode = "T1", Enable = true },
                new NotificationSettingItem { UserCode = "u@test.vn", SolutionCode = "System", SolutionName = "Sys", TypeCode = "T2", Enable = true });
            await db.SaveChangesAsync();

            // Scoped = true with empty VisibleTypeCodes must NOT disable/wipe T1 or T2
            var scopedEmpty = await w7.SaveNotificationSettingAsync(new NotificationSettingSaveRequest
            {
                UserCode = "u@test.vn", Sound = false, Popup = true, Scoped = true, VisibleTypeCodes = new(),
                Items = new() { new NotificationSettingItemDto { SolutionCode = "INBRAND", TypeCode = "T1", Enable = false } }
            }, "test");
            Assert.True(scopedEmpty.Ok);
            Assert.False(scopedEmpty.Data!.Setting.Sound);
            Assert.True(scopedEmpty.Data.AllItems.First(i => i.TypeCode == "T1").Enable);

            // Scoped = true with VisibleTypeCodes = ["T1"] updates only T1, preserves T2
            var scopedT1 = await w7.SaveNotificationSettingAsync(new NotificationSettingSaveRequest
            {
                UserCode = "u@test.vn", Sound = true, Popup = false, Scoped = true, VisibleTypeCodes = new() { "T1" },
                Items = new() { new NotificationSettingItemDto { SolutionCode = "INBRAND", TypeCode = "T1", Enable = false } }
            }, "test");
            Assert.True(scopedT1.Ok);
            Assert.False(scopedT1.Data!.AllItems.First(i => i.TypeCode == "T1").Enable);
            Assert.True(scopedT1.Data.AllItems.First(i => i.TypeCode == "T2").Enable);
        }
    }

    // ── 9, 10, 11. Reports OutFG / InFG / Import_Error ───────────────────────
    [Fact]
    public async Task Reports_OutFg_InFg_And_ImportError_Work()
    {
        var (_, w7, conn) = NewEnv(); using (conn)
        {
            var rOut = await w7.CreateRptOutFgSumAsync(new RptInvFInventoryOutFGSum
            {
                InvCode = "KHO1", AgentCode = "0106881234", PartCode = "SP001", TotalQtyOut = 120, ApprDTimeUTC = "2026-12-01"
            });
            Assert.True(rOut.Ok);
            var (outItems, outSum) = await w7.GetRptOutFgSumAsync("0106881234", "SP001", "2026-12-01", "2026-12-31");
            Assert.Single(outItems);
            Assert.Equal(120m, outSum);

            var rIn = await w7.CreateRptInFgSumAsync(new RptInvFInventoryInFGSum
            {
                InvCode = "KHO1", PartCode = "SP001", TotalQtyIn = 350, ApprDTimeUTC = "2026-12-01"
            });
            Assert.True(rIn.Ok);
            var (inItems, inSum) = await w7.GetRptInFgSumAsync("SP001", "2026-12-01", "2026-12-31");
            Assert.Single(inItems);
            Assert.Equal(350m, inSum);

            var rErr = await w7.CreateRptImportErrorAsync(new DvpRptStampUserImportErrSum
            {
                IF_SUIENo = "SUIE-W7-1", Qty = 7, TotalIDNo_User = 1000, ImportDTimeUTC = "2026-12-01"
            });
            Assert.True(rErr.Ok);
            var (subErr, _, _) = await w7.GetRptImportErrorAsync("SUIE-W7", "2026-12-01", "2026-12-31");
            Assert.Empty(subErr);
            var (errItems, errSum, serSum) = await w7.GetRptImportErrorAsync("SUIE-W7-1", "2026-12-01", "2026-12-31");
            Assert.Single(errItems);
            Assert.Equal(7m, errSum);
            Assert.Equal(1000m, serSum);
        }
    }

    // ── 12. Mst_Product/ProductOtherInformation ──────────────────────────────
    [Fact]
    public async Task ProductOtherInfo_PartialPut_And_CustomFields_Work()
    {
        var (db, w7, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product
            {
                Code = "SP-W7", ProductCode = "PRD.SP-W7", Name = "SP Test W7", ProductOrigin = "Việt Nam",
                ProductStd = "TCVN-1", FlagSerial = "1", FlagLot = "0"
            });
            await db.SaveChangesAsync();

            await w7.UpsertProductCustomFieldAsync(new ProductCustomField { ProductCustomFieldCode = "CustomField1", ProductCustomFieldName = "Số công bố" }, "test");
            await w7.UpsertSSCCTypeAsync(new MstSSCCType { SSCCType = "SSCC-PALLET", SSCCTypeName = "Pallet" }, "test");

            var badFlag = await w7.UpdateProductOtherInfoAsync("PRD.SP-W7", new ProductOtherInfoPatch { FlagSerial = "9" }, "test");
            Assert.False(badFlag.Ok);
            Assert.Equal("ErridInBrand.Mst_Product_Update_Input_FlagSerialInvalid", badFlag.ErrorCode);

            // Partial PUT updates only GTIN and CustomField1; keeps ProductOrigin & ProductStd intact
            var patched = await w7.UpdateProductOtherInfoAsync("PRD.SP-W7", new ProductOtherInfoPatch
            {
                GTIN = "0893600000001", SSCCType = "SSCC-PALLET", CustomField1 = "CB-2026"
            }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Việt Nam", patched.Data!.ProductOrigin);
            Assert.Equal("TCVN-1", patched.Data.ProductStd);
            Assert.Equal("0893600000001", patched.Data.GTIN);
            Assert.Equal("CB-2026", patched.Data.CustomField1);

            var nf = await w7.GetProductOtherInfoAsync("NOPE");
            Assert.False(nf.Ok);
            Assert.Equal(404, nf.StatusCode);
            Assert.Equal("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", nf.ErrorCode);
        }
    }
}
