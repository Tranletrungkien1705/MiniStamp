using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave5Tests
{
    private static (AppDbContext db, ITurboBWave5Service w5, ITurboBWave4Service w4, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBWave5Service(db, core), new TurboBWave4Service(db), conn);
    }

    // ── 1. Register/CreateOld ────────────────────────────────────────────────
    [Fact]
    public async Task RegisterCreateOld_GuardsAndPersistsExtendedNntFields()
    {
        var (_, w5, _, conn) = NewEnv(); using (conn)
        {
            var badTerms = await w5.RegisterCreateOldAsync(new CreateOldRequest
            {
                MST = "0107778889", NNTFullName = "Công ty Old", ContactName = "An",
                ContactEmail = "old@test.vn", Password = "secret123", Repassword = "secret123", AgreeTerms = false
            });
            Assert.False(badTerms.Ok);

            var ok = await w5.RegisterCreateOldAsync(new CreateOldRequest
            {
                MST = "0107778889", NNTFullName = "Công ty Cổ điển W5", ShortName = "OLDW5",
                BusinessRegNo = "0107778889-KD", PresentBy = "Trần Văn An", NNTPosition = "Giám đốc",
                GovTaxID = "10100", NNTFax = "02438889999", NNTPhone = "02438887777", ContactPhone = "0912000111",
                Website = "https://oldw5.vn", ContactName = "Trần Văn An", ContactEmail = "oldw5@test.vn",
                DLCode = "DL-VN-01", PackageId = "PKG-PRO", PackageName = "InBrand Pro", PackagePrice = 6000000, Qty = 2,
                Password = "secret123", Repassword = "secret123", AgreeTerms = true
            });
            Assert.True(ok.Ok);
            Assert.Equal("OLDW5", ok.Data!.Nnt.ShortName);
            Assert.Equal("0107778889-KD", ok.Data.Nnt.BusinessRegNo);
            Assert.Equal("https://oldw5.vn", ok.Data.Nnt.Website);
        }
    }

    // ── 2 & 10. CreateReportbro & InvoiceTempGroup/Import ────────────────────
    [Fact]
    public async Task Reportbro_And_ImportTempGroup_ValidatesAndPersists()
    {
        var (_, w5, _, conn) = NewEnv(); using (conn)
        {
            var badVat = await w5.SaveReportbroTemplateAsync(new ReportbroSaveRequest
            {
                InvoiceTGroupCode = "TGP.RB.BAD", InvoiceTGroupName = "Sai VAT", VATType = "INVALID"
            });
            Assert.False(badVat.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempGroup_Create_InvalidVATType", badVat.ErrorCode);

            var badJson = await w5.ImportTempGroupJsonAsync(new ReportbroSaveRequest
            {
                InvoiceTGroupCode = "TGP.IMP.BAD", InvoiceTGroupName = "Sai JSON", VATType = "1VAT",
                InvoiceTGroupBody = "{ invalid json"
            });
            Assert.False(badJson.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempGroup_Create", badJson.ErrorCode);

            var ok = await w5.ImportTempGroupJsonAsync(new ReportbroSaveRequest
            {
                InvoiceTGroupCode = "TGP.IMP.W5", InvoiceTGroupName = "Mẫu ReportBro W5",
                MST = "0106881234", VATType = "1VAT", Spec_Prd_Type = "SPEC",
                InvoiceTGroupBody = "{\"version\":2,\"docElements\":[{\"elementType\":\"text\",\"id\":1}]}",
                MasterFields = new() { "InvoiceCF1", "InvoiceCF2" },
                DetailFields = new() { "InvoiceDCF1" }
            });
            Assert.True(ok.Ok);
            Assert.Equal(3, ok.Data.Fields.Count);

            var loaded = await w5.LoadReportbroBodyAsync("TGP.IMP.W5");
            Assert.True(loaded.Ok);
            Assert.Contains("docElements", loaded.Data!);
        }
    }

    // ── 3. Register/CustomerX201VAT ──────────────────────────────────────────
    [Fact]
    public async Task CustomerX201Vat_ComputesTaxBucketsAndWords()
    {
        var (_, w5, w4, conn) = NewEnv(); using (conn)
        {
            var inv = await w4.Create1VatInvoiceAsync(
                new InvoiceInvoice { InvoiceCode = "INV-X20-W5", CustomerNNTName = "Cty X20", CustomerMST = "0101234567" },
                new List<InvoiceInvoiceDtl>
                {
                    new() { SpecCode = "SP1", SpecName = "Sản phẩm 1", Qty = 2, UnitPrice = 500000, VATRate = 10 }
                });
            Assert.True(inv.Ok);

            var summary = await w5.GetCustomerX201VatAsync("INV-X20-W5");
            Assert.Equal(1000000m, summary.TongTienChuaThue);
            Assert.Equal(100000m, summary.TongTienThue);
            Assert.Equal(1100000m, summary.TongTienCoThue);
            Assert.Equal(1000000m, summary.TienHHThueSuat10);
            Assert.Contains("triệu", summary.SoTienBangChu);
        }
    }

    // ── 4, 5 & 6. Account/Forget, ForgetPassword, GenerateQRCode ─────────────
    [Fact]
    public async Task ForgetPassword_And_GenerateQrCode_FlowsAndGuards()
    {
        var (db, w5, _, conn) = NewEnv(); using (conn)
        {
            var badEmail = await w5.RequestForgetPasswordAsync(new ForgetPasswordRequest { Email = "bad-email" });
            Assert.False(badEmail.Ok);
            Assert.Equal("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", badEmail.ErrorCode);

            var missingMst = await w5.RequestAccountForgetAsync(new AccountForgetRequest { Email = "u@w5.vn", MST = "9999999999" });
            Assert.False(missingMst.Ok);
            Assert.Equal("ErridNTVAN.Mst_NNT_CheckDB_NNTNotFound", missingMst.ErrorCode);

            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Lâm Thao" });
            db.SysUsers.Add(new SysUser { UserCode = "u@w5.vn", EMail = "u@w5.vn", MST = "0106881234", UserName = "User W5", FlagActive = "1" });
            await db.SaveChangesAsync();

            var req1 = await w5.RequestAccountForgetAsync(new AccountForgetRequest { Email = "u@w5.vn", MST = "0106881234" });
            Assert.True(req1.Ok);
            Assert.Equal("PENDING", req1.Data!.Status);

            var done = await w5.CompletePasswordResetAsync(new CompleteResetPasswordRequest
            {
                ResetCode = req1.Data.ResetCode, NewPassword = "newpass123", ConfirmPassword = "newpass123"
            });
            Assert.True(done.Ok);
            Assert.Equal("COMPLETED", done.Data!.Status);

            var badQr = await w5.GenerateQrCodeAsync("", "CUSTOM", null);
            Assert.False(badQr.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", badQr.ErrorCode);

            var okQr = await w5.GenerateQrCodeAsync("https://minitrace.onrender.com/trace?code=W5QR01", "STAMP", "W5QR01");
            Assert.True(okQr.Ok);
            Assert.StartsWith("data:image/png;base64,", okQr.Data!.QrCodeBase64);
        }
    }

    // ── 7, 8 & 9. Sys_Access & Sys_Group (Non-FUNC filter, Anti-Wipe, Union) ─
    [Fact]
    public async Task SysAccess_And_SysGroup_FilterNonFunc_AntiWipeKeyword_And_UnionRecompute()
    {
        var (db, w5, _, conn) = NewEnv(); using (conn)
        {
            db.SysObjects.AddRange(
                new SysObject { ObjectCode = "MNU_A", ObjectName = "Menu A", ObjectType = "MENU", FlagActive = "1" },
                new SysObject { ObjectCode = "MNU_B", ObjectName = "Menu B", ObjectType = "MENU", FlagActive = "1" },
                new SysObject { ObjectCode = "BTN_X", ObjectName = "Button X", ObjectType = "BUTTON", FlagActive = "1" },
                new SysObject { ObjectCode = "FUNC_A1", ObjectName = "Func A1", ObjectType = "FUNC", FlagActive = "1" },
                new SysObject { ObjectCode = "FUNC_A2", ObjectName = "Func A2", ObjectType = "FUNC", FlagActive = "1" },
                new SysObject { ObjectCode = "FUNC_B1", ObjectName = "Func B1", ObjectType = "FUNC", FlagActive = "1" });
            db.SysGroups.Add(new SysGroup { GroupCode = "GRP_1", GroupName = "Nhóm 1", FlagActive = "1" });
            db.SysUsers.AddRange(
                new SysUser { UserCode = "alice@w5.vn", UserName = "Alice", FlagActive = "1" },
                new SysUser { UserCode = "bob@w5.vn", UserName = "Bob", FlagActive = "1" });
            await db.SaveChangesAsync();

            // 1) GetSysObject chỉ trả ObjectType != "FUNC"
            var assignable = await w5.ListNonFuncObjectsAsync(null);
            Assert.DoesNotContain(assignable, x => x.ObjectType == "FUNC");
            Assert.Equal(3, assignable.Count);

            // 2) Gán FUNC_A1 cho MNU_A, FUNC_B1 cho MNU_B
            await w5.SaveMenuFunctionsAsync(new SaveMenuFunctionsRequest { MenuCode = "MNU_A", FuncCodes = new() { "FUNC_A1" } });
            await w5.SaveMenuFunctionsAsync(new SaveMenuFunctionsRequest { MenuCode = "MNU_B", FuncCodes = new() { "FUNC_B1" } });

            // 3) Gán MNU_A + BTN_X vào GRP_1 -> union phải tự động có MNU_A + BTN_X + FUNC_A1
            var acc1 = await w5.SaveGroupObjectsAsync(new SaveGroupObjectsRequest
            {
                GroupCode = "GRP_1", ObjectCodes = new() { "MNU_A", "BTN_X" }
            });
            Assert.True(acc1.Ok);
            Assert.Contains(acc1.Data!, a => a.ObjectCode == "MNU_A");
            Assert.Contains(acc1.Data!, a => a.ObjectCode == "BTN_X");
            Assert.Contains(acc1.Data!, a => a.ObjectCode == "FUNC_A1");
            Assert.DoesNotContain(acc1.Data!, a => a.ObjectCode == "FUNC_B1");

            // 4) Anti-wipe khi lọc keyword ở GetSysObject: chỉ hiển thị "MNU_B", tích MNU_B -> KHÔNG wipe MNU_A & BTN_X!
            var acc2 = await w5.SaveGroupObjectsAsync(new SaveGroupObjectsRequest
            {
                GroupCode = "GRP_1",
                ObjectCodes = new() { "MNU_B" },
                VisibleObjectCodes = new() { "MNU_B" }
            });
            Assert.True(acc2.Ok);
            Assert.Contains(acc2.Data!, a => a.ObjectCode == "MNU_A");
            Assert.Contains(acc2.Data!, a => a.ObjectCode == "BTN_X");
            Assert.Contains(acc2.Data!, a => a.ObjectCode == "MNU_B");
            Assert.Contains(acc2.Data!, a => a.ObjectCode == "FUNC_A1");
            Assert.Contains(acc2.Data!, a => a.ObjectCode == "FUNC_B1");

            // 5) Anti-wipe khi lọc keyword ở GetFunction + Recompute union: chỉ hiển thị FUNC_A2, tích FUNC_A2 -> giữ FUNC_A1 và tự sync vào GRP_1!
            var fnRes = await w5.SaveMenuFunctionsAsync(new SaveMenuFunctionsRequest
            {
                MenuCode = "MNU_A",
                FuncCodes = new() { "FUNC_A2" },
                VisibleFuncCodes = new() { "FUNC_A2" }
            });
            Assert.True(fnRes.Ok);
            Assert.Contains("FUNC_A1", fnRes.Data!);
            Assert.Contains("FUNC_A2", fnRes.Data!);
            var grpAccessAfterMenuUpd = await w5.GetGroupAccessesAsync("GRP_1");
            Assert.Contains(grpAccessAfterMenuUpd, a => a.ObjectCode == "FUNC_A2");

            // 6) Anti-wipe khi lọc keyword ở GetSysUser: gán alice trước, sau đó lọc chỉ thấy bob và tích bob -> giữ nguyên alice!
            await w5.SaveGroupUsersAsync(new SaveGroupUsersRequest { GroupCode = "GRP_1", UserCodes = new() { "alice@w5.vn" } });
            var usr2 = await w5.SaveGroupUsersAsync(new SaveGroupUsersRequest
            {
                GroupCode = "GRP_1", UserCodes = new() { "bob@w5.vn" }, VisibleUserCodes = new() { "bob@w5.vn" }
            });
            Assert.True(usr2.Ok);
            Assert.Equal(2, usr2.Data!.Count);
        }
    }

    // ── 11 & 12. InvoiceOut & ListNNT ────────────────────────────────────────
    [Fact]
    public async Task InvoiceOut_And_ListNNT_SearchPaginationPartialPut()
    {
        var (db, w5, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w5.CreateInvoiceInputAsync(new InvoiceInputCreateDto
            {
                Invoice = new InvoiceInvoiceInput { InvoiceCode = "INVIN-EMPTY" },
                Details = new()
            });
            Assert.False(bad.Ok);
            Assert.Equal("ErridNTVAN.Invoice_InvoiceInput_SaveX_Input_InvoiceDtlTblNotFound", bad.ErrorCode);

            var ok = await w5.CreateInvoiceInputAsync(new InvoiceInputCreateDto
            {
                Invoice = new InvoiceInvoiceInput
                {
                    InvoiceCode = "INVIN-W5-01", MST = "0106717566", CustomerMST = "0106881234",
                    NNTFullName = "Doanh nghiệp Test", FormNo = "01GTKT0/001", Sign = "ID/26E", InvoiceNo = "0000999",
                    InvoiceDateUTC = "2026-12-05", Remark = "Ghi chú gốc"
                },
                Details = new() { new() { SpecCode = "SVC01", SpecName = "Dịch vụ W5", Qty = 2, UnitPrice = 500000, VATRate = 10 } }
            });
            Assert.True(ok.Ok);
            Assert.Equal(1100000m, ok.Data.Invoice.TotalValPmt);

            // Partial PUT giữ nguyên Remark
            var upd = await w5.UpdateInvoiceInputAsync(ok.Data.Invoice.Id, new InvoiceInputPatch { InvoiceStatus = "APPROVED" });
            Assert.True(upd.Ok);
            Assert.Equal("Ghi chú gốc", upd.Data!.Remark);
            Assert.Equal("APPROVED", upd.Data.InvoiceStatus);

            var searchIn = await w5.SearchInvoiceInputsAsync(new InvoiceInputSearchFilter { MST = "010671", Page = 0, RecordCount = 10 });
            Assert.Equal(1, searchIn.ItemCount);

            // ListNNT filter
            db.MstNNTs.AddRange(
                new MstNNT { MST = "0101112223", NNTFullName = "Cty Alpha", DLCode = "DL-VN-01", FlagActive = "1" },
                new MstNNT { MST = "0104445556", NNTFullName = "Cty Beta", DLCode = "DL_HCM", FlagActive = "0" });
            await db.SaveChangesAsync();

            var nntPage = await w5.SearchNNTsAdminAsync(new MstNntListFilter { DLCode = "DL-VN-01", FlagActive = "1", Page = 0, RecordCount = 10 });
            Assert.Equal(1, nntPage.ItemCount);
            Assert.Equal("0101112223", nntPage.Items[0].MST);
        }
    }
}
