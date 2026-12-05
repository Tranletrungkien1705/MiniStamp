using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave6Tests
{
    private static (AppDbContext db, ITurboBWave6Service w6, ITurboBWave5Service w5, ITurboBWave4Service w4, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBWave6Service(db), new TurboBWave5Service(db, core), new TurboBWave4Service(db), conn);
    }

    // ── 1, 2, 3. ViewInvoice, ViewInvoice1VAT, ViewInvoiceMultiPage ──────────
    [Fact]
    public async Task ViewInvoice_MultiPage_And_NotFound_Works()
    {
        var (db, w6, _, w4, conn) = NewEnv(); using (conn)
        {
            var notFound = await w6.GetInvoiceViewAsync("INV-NOPE", requireIfSpecified: true);
            Assert.False(notFound.Ok);
            Assert.Equal(404, notFound.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", notFound.ErrorCode);

            var dtls = Enumerable.Range(1, 15).Select(i => new InvoiceInvoiceDtl
            {
                SpecCode = $"SP{i:D2}",
                SpecName = $"Sản phẩm {i}",
                Qty = 1,
                UnitPrice = 100000,
                VATRate = 10
            }).ToList();
            var created = await w4.Create1VatInvoiceAsync(
                new InvoiceInvoice { InvoiceCode = "INV-MP-W6", MST = "0106881234", CustomerNNTName = "Khách MultiPage" },
                dtls);
            Assert.True(created.Ok);

            var viewRes = await w6.GetInvoiceViewAsync("INV-MP-W6", requireIfSpecified: true);
            Assert.True(viewRes.Ok);
            Assert.Equal(2, viewRes.Data!.Pages.Count);
            Assert.Equal(10, viewRes.Data.Pages[0].Count);
            Assert.Equal(5, viewRes.Data.Pages[1].Count);
            Assert.Equal(1500000m, viewRes.Data.TongTienChuaThue);
            Assert.Equal(150000m, viewRes.Data.TongTienThue);
            Assert.Equal(1650000m, viewRes.Data.TongTienCoThue);
            Assert.Contains("triệu", viewRes.Data.SoTienBangChu);
        }
    }

    // ── 8 & 9. SearchCustomer & Search / IssueInvoice ────────────────────────
    [Fact]
    public async Task Search_And_IssueInvoice_And_SearchCustomer_Works()
    {
        var (db, w6, _, w4, conn) = NewEnv(); using (conn)
        {
            db.InvoiceLicenses.Add(new InvoiceLicense { MST = "0106881234", TotalQty = 100, TotalQtyUsed = 0, Qty = 100 });
            db.MstCustomerNNTs.Add(new MstCustomerNNT
            {
                CustomerNNTCode = "CUS-W6-1", MST = "0106881234", CustomerNNTName = "Công ty Alpha W6",
                CustomerMST = "0109998887", CustomerNNTPhone = "0901234567", FlagActive = "1"
            });
            await db.SaveChangesAsync();

            var (cusSub, cusSubTotal) = await w6.SearchCustomerNntsAsync("010999", null, null, "Alpha", 0, 10);
            Assert.Equal(0, cusSubTotal);

            var (cusItems, cusTotal) = await w6.SearchCustomerNntsAsync("0109998887", null, null, "Alpha", 0, 10);
            Assert.Equal(1, cusTotal);
            Assert.Equal("CUS-W6-1", cusItems[0].CustomerNNTCode);

            await w4.Create1VatInvoiceAsync(new InvoiceInvoice { InvoiceCode = "INV-SRC-1", MST = "0106881234", CustomerNNTName = "Khách Search 1" },
                new() { new InvoiceInvoiceDtl { SpecCode = "S1", SpecName = "S1", Qty = 1, UnitPrice = 200000, VATRate = 10 } });
            await w4.Create1VatInvoiceAsync(new InvoiceInvoice { InvoiceCode = "INV-SRC-CAN", MST = "0106881234", InvoiceStatus = "CANCEL" },
                new() { new InvoiceInvoiceDtl { SpecCode = "S2", SpecName = "S2", Qty = 1, UnitPrice = 100000, VATRate = 10 } });

            var (invList, invTotal) = await w6.SearchInvoicesAsync("SRC-1", "0106881234", "Search", null, null, null, 0, 10);
            Assert.Equal(1, invTotal);
            Assert.Equal("INV-SRC-1", invList[0].InvoiceCode);

            var badIssue = await w6.IssueInvoiceAsync("INV-SRC-CAN", "CA-1", "test");
            Assert.False(badIssue.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_StatusNotMatched", badIssue.ErrorCode);

            var okIssue = await w6.IssueInvoiceAsync("INV-SRC-1", "CA-999", "test");
            Assert.True(okIssue.Ok);
            Assert.Equal("ISSUED", okIssue.Data!.InvoiceStatus);
            Assert.False(string.IsNullOrEmpty(okIssue.Data.InvoiceNo));
            var lic = await db.InvoiceLicenses.AsNoTracking().FirstAsync(x => x.MST == "0106881234");
            Assert.Equal(1m, lic.TotalQtyUsed);
            Assert.Equal(99m, lic.Qty);

            var reIssue = await w6.IssueInvoiceAsync("INV-SRC-1", "CA-999", "test");
            Assert.False(reIssue.Ok);
            Assert.Equal(400, reIssue.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_StatusNotMatched", reIssue.ErrorCode);
        }
    }

    // ── 4. ShowPopupGenNetwork & CheckOrderStatus ────────────────────────────
    [Fact]
    public async Task GenNetwork_HandlesPendingAndApprovedOrders()
    {
        var (db, w6, _, _, conn) = NewEnv(); using (conn)
        {
            var missing = await w6.CheckOrderStatusAndGenNetworkAsync(new CheckOrderStatusRequest { OrderNo = "NOPE" }, "test");
            Assert.False(missing.Ok);
            Assert.Equal(404, missing.StatusCode);

            db.MstNNTs.Add(new MstNNT { MST = "0105551112", NNTFullName = "Cty GenNet", RegisterStatus = "PENDING", FlagActive = "1" });
            db.InosLicOrders.AddRange(
                new InosLicOrder { OrderNo = "ORD-PEND", MST = "0105551112", PaymentStatus = "PENDING", Qty = 1 },
                new InosLicOrder { OrderNo = "ORD-APPR", MST = "0105551112", PaymentStatus = "APPROVED", Qty = 2 });
            await db.SaveChangesAsync();

            var pend = await w6.CheckOrderStatusAndGenNetworkAsync(new CheckOrderStatusRequest { OrderNo = "ORD-PEND" }, "test");
            Assert.True(pend.Ok);
            Assert.False(pend.Data!.NetworkGenerated);
            Assert.Null(pend.Data.Network);

            var appr = await w6.CheckOrderStatusAndGenNetworkAsync(new CheckOrderStatusRequest { OrderNo = "ORD-APPR" }, "test");
            Assert.True(appr.Ok);
            Assert.True(appr.Data!.NetworkGenerated);
            Assert.Equal("NW_0105551112", appr.Data.Network!.NetworkID);
            Assert.Equal("/Account/Login", appr.Data.RedirectUrl);
        }
    }

    // ── 5. Sys_User/ShowPopupChangePasswordCheckOld ──────────────────────────
    [Fact]
    public async Task ChangePasswordCheckOld_VerifiesOldPasswordAndUpdates()
    {
        var (db, w6, _, _, conn) = NewEnv(); using (conn)
        {
            db.SysUsers.Add(new SysUser { UserCode = "u_w6@test.vn", UserName = "User W6", UserPassword = "oldpass123", FlagActive = "1" });
            await db.SaveChangesAsync();

            var wrongOld = await w6.ChangePasswordCheckOldAsync(new ChangePasswordCheckOldRequest
            {
                UserCode = "u_w6@test.vn", OldPassword = "wrong", NewPassword = "newpass123", ConfirmPassword = "newpass123"
            }, "test");
            Assert.False(wrongOld.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordOld", wrongOld.ErrorCode);

            var badNew = await w6.ChangePasswordCheckOldAsync(new ChangePasswordCheckOldRequest
            {
                UserCode = "u_w6@test.vn", OldPassword = "oldpass123", NewPassword = "123", ConfirmPassword = "123"
            }, "test");
            Assert.False(badNew.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", badNew.ErrorCode);

            var ok = await w6.ChangePasswordCheckOldAsync(new ChangePasswordCheckOldRequest
            {
                UserCode = "u_w6@test.vn", OldPassword = "oldpass123", NewPassword = "newpass123", ConfirmPassword = "newpass123"
            }, "test");
            Assert.True(ok.Ok);

            var okAgain = await w6.ChangePasswordCheckOldAsync(new ChangePasswordCheckOldRequest
            {
                UserCode = "u_w6@test.vn", OldPassword = "newpass123", NewPassword = "finalpass1", ConfirmPassword = "finalpass1"
            }, "test");
            Assert.True(okAgain.Ok);
        }
    }

    // ── 6. Sys_Access/ShowDetailData (Scoped anti-wipe) ──────────────────────
    [Fact]
    public async Task ShowDetailData_ScopedAntiWipe_PreservesUnvisibleGroups()
    {
        var (db, w6, _, _, conn) = NewEnv(); using (conn)
        {
            db.SysObjects.Add(new SysObject { ObjectCode = "MNU_W6", ObjectName = "Menu W6", ObjectType = "MENU" });
            db.SysGroups.AddRange(
                new SysGroup { GroupCode = "GRP_A", GroupName = "Nhóm A" },
                new SysGroup { GroupCode = "GRP_B", GroupName = "Nhóm B" });
            db.SysAccesses.AddRange(
                new SysAccess { GroupCode = "GRP_A", ObjectCode = "MNU_W6", so_ObjectCode = "MNU_W6", so_ObjectType = "MENU" },
                new SysAccess { GroupCode = "GRP_B", ObjectCode = "MNU_W6", so_ObjectCode = "MNU_W6", so_ObjectType = "MENU" });
            await db.SaveChangesAsync();

            var emptyScoped = await w6.SaveAccessGroupsForObjectAsync(new SaveObjectGroupsRequest
            {
                ObjectCode = "MNU_W6", GroupCodes = new(), VisibleGroupCodes = new(), Scoped = true
            }, "test");
            Assert.False(emptyScoped.Ok);

            var scopedSave = await w6.SaveAccessGroupsForObjectAsync(new SaveObjectGroupsRequest
            {
                ObjectCode = "MNU_W6", GroupCodes = new(), VisibleGroupCodes = new() { "GRP_A" }, Scoped = true
            }, "test");
            Assert.True(scopedSave.Ok);
            Assert.NotNull(scopedSave.Data);
            Assert.Single(scopedSave.Data);
            Assert.Equal("GRP_B", scopedSave.Data[0].GroupCode);
        }
    }

    // ── 7. InvoiceTempGroup/ShowAllInvoiceTempGroup ──────────────────────────
    [Fact]
    public async Task ShowAllInvoiceTempGroup_DeleteGuardsAndCascades()
    {
        var (db, w6, _, _, conn) = NewEnv(); using (conn)
        {
            db.InvoiceTempGroups.AddRange(
                new InvoiceTempGroup { InvoiceTGroupCode = "TGP_USED", InvoiceTGroupName = "Đang dùng", MST = "0106881234", VATType = "1VAT" },
                new InvoiceTempGroup { InvoiceTGroupCode = "TGP_FREE", InvoiceTGroupName = "Chưa dùng", MST = "0106881234", VATType = "NVAT" });
            db.InvoiceTempGroupFields.Add(new InvoiceTempGroupField { InvoiceTGroupCode = "TGP_FREE", DBFieldName = "InvoiceCF1", TCFType = "Master" });
            db.InvoiceTempInvoices.Add(new InvoiceTempInvoice { TInvoiceCode = "TINV_LOCK", MST = "0106881234", FormNo = "01GTKT0/009", Sign = "LK/26E", InvoiceTGroupCode = "TGP_USED" });
            await db.SaveChangesAsync();

            var delBusy = await w6.DeleteTempGroupAsync("TGP_USED");
            Assert.False(delBusy.Ok);
            Assert.Equal(409, delBusy.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_TempGroup_Delete", delBusy.ErrorCode);

            var delOk = await w6.DeleteTempGroupAsync("TGP_FREE");
            Assert.True(delOk.Ok);
            Assert.Empty(await db.InvoiceTempGroupFields.Where(f => f.InvoiceTGroupCode == "TGP_FREE").ToListAsync());
        }
    }

    // ── 10 & 11. RptSv_Rpt_InvoiceSummary_01 & Rpt_InvoiceInvoice_ResultUsed ─
    [Fact]
    public async Task Reports_Summary01_And_ResultUsed_And_XmlExport_Work()
    {
        var (_, w6, _, _, conn) = NewEnv(); using (conn)
        {
            var badMonth = await w6.CreateInvoiceSummary01Async(new RptSvRptInvoiceSummary01 { MST = "0106881234", FormNo = "01", Sign = "AA/26E" }, "test");
            Assert.False(badMonth.Ok);
            Assert.Equal("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_Add_InvalidMonth", badMonth.ErrorCode);

            var okSum = await w6.CreateInvoiceSummary01Async(new RptSvRptInvoiceSummary01
            {
                Month = "2026-03", MST = "0106881234", FormNo = "01GTKT0/001", Sign = "LT/26E",
                InvoiceType = "01GTKT", NNTFullName = "Tên Gốc", TotalIssued = 500, TotalUsed = 50, InvoiceTotal = 50
            }, "test");
            Assert.True(okSum.Ok);

            var dupSum = await w6.CreateInvoiceSummary01Async(new RptSvRptInvoiceSummary01
            {
                Month = "2026-03", MST = "0106881234", FormNo = "01GTKT0/001", Sign = "LT/26E"
            }, "test");
            Assert.False(dupSum.Ok);
            Assert.Equal(409, dupSum.StatusCode);

            var patched = await w6.UpdateInvoiceSummary01Async(okSum.Data!.Id, new RptSvInvoiceSummary01Patch { TotalUsed = 65 }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Tên Gốc", patched.Data!.NNTFullName);
            Assert.Equal(65m, patched.Data.TotalUsed);

            var ru = await w6.CreateResultUsedAsync(new RptInvoiceInvoiceResultUsed
            {
                MST = "0106881234", TInvoiceCode = "T1", InvoiceType = "01GTKT", FormNo = "01GTKT0/001", Sign = "LT/26E",
                K1_TongSo = 200, K2_Total = 30, K2_TotalUsed = 28, K2_TotalDel = 2
            }, "test");
            Assert.True(ru.Ok);
            Assert.Equal(170m, ru.Data!.K3_EndPeriod_Remain);

            var ruSub = await w6.GetResultUsedAsync("0106881234", null, "GTKT0", "LT", null, null);
            Assert.Empty(ruSub);
            var ruExact = await w6.GetResultUsedAsync("0106881234", null, "01GTKT0/001", "LT/26E", null, null);
            Assert.Single(ruExact);

            var xml = await w6.ExportResultUsedXmlAsync("0106881234", null, null, null, null, null, "Q", "1/2026");
            Assert.Contains("<maTKhai>BC26_AC</maTKhai>", xml);
            Assert.Contains("<tonCuoiKy>170</tonCuoiKy>", xml);
        }
    }

    // ── 12. Home/License (BuyLicense + TempInvoice Partial PUT Anti-Wipe) ────
    [Fact]
    public async Task License_BuyAndTempInvoice_GuardsAndAntiWipe()
    {
        var (_, w6, _, _, conn) = NewEnv(); using (conn)
        {
            var badBuy = await w6.BuyLicensePackageAsync(new BuyLicenseRequest { MST = "0106881234", Items = new() }, "test");
            Assert.False(badBuy.Ok);
            Assert.Equal("ErridNTVAN.Invoice_license_IncreaseQtyX_InvalidQty", badBuy.ErrorCode);

            var okBuy = await w6.BuyLicensePackageAsync(new BuyLicenseRequest
            {
                MST = "0106881234",
                Items = new() { new BuyLicenseItem { PackageCode = "Q-200", PackageName = "Gói 200", UnitPrice = 200000, QtyLicensePerUnit = 200, Qty = 2 } }
            }, "test");
            Assert.True(okBuy.Ok);
            Assert.Equal(400m, okBuy.Data.License.TotalQty);

            var tpl = await w6.CreateTempInvoiceAsync(new InvoiceTempInvoice
            {
                TInvoiceCode = "TINV-W6-1", MST = "0106881234", TInvoiceName = "Mẫu Gốc W6",
                FormNo = "01GTKT0/005", Sign = "W6/26E", InvoiceType = "01GTKT"
            }, "test");
            Assert.True(tpl.Ok);

            var dupForm = await w6.CreateTempInvoiceAsync(new InvoiceTempInvoice
            {
                TInvoiceCode = "TINV-W6-2", MST = "0106881234", TInvoiceName = "Mẫu Trùng",
                FormNo = "01GTKT0/005", Sign = "W6/26E"
            }, "test");
            Assert.False(dupForm.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_CheckFormNo_ExistFormNo", dupForm.ErrorCode);

            var patched = await w6.UpdateTempInvoiceAsync("TINV-W6-1", new TempInvoicePatch { Remark = "Đã duyệt" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Mẫu Gốc W6", patched.Data!.TInvoiceName);
            Assert.Equal("Đã duyệt", patched.Data.Remark);
        }
    }

    // ── W5 Audit Fix Queue Regressions (3/3 nhóm) ────────────────────────────
    [Fact]
    public async Task W5AuditFix_ScopedZeroRows_ExactFilters_And_CreateOldInvalidMst()
    {
        var (db, _, w5, _, conn) = NewEnv(); using (conn)
        {
            // 1. Scoped anti-wipe khi lọc keyword ra 0 dòng trên cả 3 màn
            db.SysObjects.AddRange(
                new SysObject { ObjectCode = "MNU_1", ObjectName = "Menu 1", ObjectType = "MENU", FlagActive = "1" },
                new SysObject { ObjectCode = "FUNC_1", ObjectName = "Func 1", ObjectType = "FUNC", FlagActive = "1" });
            db.SysGroups.Add(new SysGroup { GroupCode = "GRP_1", GroupName = "Nhóm 1", FlagActive = "1" });
            db.SysUsers.Add(new SysUser { UserCode = "u1@test.vn", UserName = "U1", MST = "0106881234", FlagActive = "1" });
            db.SysObjectFunctions.Add(new SysObjectFunction { MenuCode = "MNU_1", FuncCode = "FUNC_1" });
            db.SysAccesses.Add(new SysAccess { GroupCode = "GRP_1", ObjectCode = "MNU_1", so_ObjectCode = "MNU_1", so_ObjectType = "MENU" });
            db.SysUserInGroups.Add(new SysUserInGroup { GroupCode = "GRP_1", UserCode = "u1@test.vn" });
            await db.SaveChangesAsync();

            var fRes = await w5.SaveMenuFunctionsAsync(new SaveMenuFunctionsRequest { MenuCode = "MNU_1", FuncCodes = new(), VisibleFuncCodes = null, Scoped = true });
            Assert.True(fRes.Ok);
            Assert.Single(fRes.Data!);

            var oRes = await w5.SaveGroupObjectsAsync(new SaveGroupObjectsRequest { GroupCode = "GRP_1", ObjectCodes = new(), VisibleObjectCodes = null, Scoped = true });
            Assert.True(oRes.Ok);
            Assert.Contains(oRes.Data!, a => a.ObjectCode == "MNU_1");

            var uRes = await w5.SaveGroupUsersAsync(new SaveGroupUsersRequest { GroupCode = "GRP_1", UserCodes = new(), VisibleUserCodes = null, Scoped = true });
            Assert.True(uRes.Ok);
            Assert.Single(uRes.Data!);

            // 2. Exact == trên InvoiceOut & DLCode chứa '_' trên ListNNT
            db.InvoiceInvoiceInputs.Add(new InvoiceInvoiceInput
            {
                InvoiceCode = "IN-EXACT-1", MST = "0106881234", CustomerMST = "0109990001",
                FormNo = "01GTKT0/001", Sign = "AA/26E", InvoiceNo = "0000123"
            });
            db.MstNNTs.AddRange(
                new MstNNT { MST = "0101112221", NNTFullName = "NNT Underscore", DLCode = "DL_1", FlagActive = "1" },
                new MstNNT { MST = "0101112222", NNTFullName = "NNT CharA", DLCode = "DLA1", FlagActive = "1" });
            await db.SaveChangesAsync();

            var subOut = await w5.SearchInvoiceInputsAsync(new InvoiceInputSearchFilter { CustomerMST = "0999", InvoiceCode = "EXACT" });
            Assert.Empty(subOut.Items);
            var exactOut = await w5.SearchInvoiceInputsAsync(new InvoiceInputSearchFilter { CustomerMST = "0109990001", InvoiceCode = "IN-EXACT-1" });
            Assert.Single(exactOut.Items);

            var dlPage = await w5.SearchNNTsAdminAsync(new MstNntListFilter { DLCode = "DL_1" });
            Assert.Single(dlPage.Items);
            Assert.Equal("0101112221", dlPage.Items[0].MST);

            // 3. CreateOld trả mã lỗi thật ErridInBrand.Mst_NNT_Create_InvalidNNTCode
            var badOld = await w5.RegisterCreateOldAsync(new CreateOldRequest
            {
                MST = "BAD", NNTFullName = "Test", ContactName = "An", ContactEmail = "an@test.vn",
                Password = "secret123", Repassword = "secret123", AgreeTerms = true
            });
            Assert.False(badOld.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", badOld.ErrorCode);
        }
    }
}
