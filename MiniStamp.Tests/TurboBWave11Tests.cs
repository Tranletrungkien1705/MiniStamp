using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave11Tests
{
    private static (AppDbContext db, ITurboBWave11Service w11, SqliteConnection conn) NewEnv(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new TurboBWave11Service(db), conn);
    }

    // ── 1 & 2. Sys_Access & Sys_Group ────────────────────────────────────────
    [Fact]
    public async Task SysAccess_And_SysGroup_Search_And_Delete()
    {
        var (db, w11, conn) = NewEnv(); using (conn)
        {
            db.SysObjects.Add(new SysObject { ObjectCode = "MNU_W11", ObjectName = "Menu 100% Mới", ObjectType = "MENU", FlagActive = "1" });
            db.SysGroups.AddRange(
                new SysGroup { GroupCode = "GRP_1", GroupName = "Nhóm 100% Test", MST = "0106881234", FlagActive = "1" },
                new SysGroup { GroupCode = "GRP_2", GroupName = "Nhóm Thường", MST = "0106881234", FlagActive = "0" });
            db.SysAccesses.Add(new SysAccess { GroupCode = "GRP_1", ObjectCode = "MNU_W11" });
            await db.SaveChangesAsync();

            var (menus, accesses, _) = await w11.GetSysAccessIndexAsync("100%", "MNU_W11");
            Assert.Single(menus);
            Assert.Single(accesses);

            var (likeItems, likeTotal) = await w11.SearchSysGroupsAsync(null, "100%", "1", 0, 10);
            Assert.Equal(1, likeTotal);
            Assert.Equal("GRP_1", likeItems[0].GroupCode);

            var delMissing = await w11.DeleteSysGroupAsync("NO_GRP");
            Assert.Equal(404, delMissing.StatusCode);
            Assert.Equal("ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", delMissing.ErrorCode);

            var delOk = await w11.DeleteSysGroupAsync("GRP_1");
            Assert.True(delOk.Ok);
            Assert.Empty(await db.SysAccesses.Where(a => a.GroupCode == "GRP_1").ToListAsync());
        }
    }

    // ── 3. Sys_User CRUD + Anti-Wipe + Password Preservation ─────────────────
    [Fact]
    public async Task SysUser_CRUD_AntiWipe_And_EscapeLike()
    {
        var (_, w11, conn) = NewEnv(); using (conn)
        {
            var bad = await w11.CreateSysUserAsync(new SysUserCreateRequest { UserCode = "", UserName = "X", UserPassword = "123" }, "test");
            Assert.Equal(400, bad.StatusCode);
            Assert.Equal("ErridNTVAN.Sys_User_Create_InvalidUserCode", bad.ErrorCode);

            var badPwd = await w11.CreateSysUserAsync(new SysUserCreateRequest { UserCode = "u1@test.vn", UserName = "User 100%", UserPassword = "12" }, "test");
            Assert.Equal("ErridNTVAN.Sys_User_Create_InvalidUserPassword", badPwd.ErrorCode);

            var ok = await w11.CreateSysUserAsync(new SysUserCreateRequest
            {
                UserCode = "u1@test.vn", UserName = "Nguyễn Văn 100%", UserPassword = "secret123",
                PhoneNo = "0909123456", CustomerName = "Khách VIP", Position = "Kế toán",
                Avatar = "/img/u1.png", ACAvatar = "/img/ac_u1.png"
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal("/img/u1.png", ok.Data!.Avatar);
            Assert.Equal("/img/ac_u1.png", ok.Data.ACAvatar);
            var originalHash = ok.Data.UserPassword;
            Assert.False(string.IsNullOrEmpty(originalHash));

            var dup = await w11.CreateSysUserAsync(new SysUserCreateRequest { UserCode = "u1@test.vn", UserName = "Dup", UserPassword = "secret123" }, "test");
            Assert.Equal(409, dup.StatusCode);
            Assert.Equal("ErridNTVAN.Sys_User_CheckDB_UserCodeExist", dup.ErrorCode);

            // Partial PUT không xóa mật khẩu, CustomerName hay ACAvatar
            var patched = await w11.UpdateSysUserAsync("u1@test.vn", new SysUserPatchW11 { Position = "Trưởng phòng", Avatar = "/img/u1_v2.png" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Trưởng phòng", patched.Data!.Position);
            Assert.Equal("Khách VIP", patched.Data.CustomerName);
            Assert.Equal("/img/u1_v2.png", patched.Data.Avatar);
            Assert.Equal("/img/ac_u1.png", patched.Data.ACAvatar);
            Assert.Equal(originalHash, patched.Data.UserPassword);

            // EscapeLike với 100%
            var (found, total) = await w11.SearchSysUsersAsync(null, "100%", "1", null, 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("u1@test.vn", found[0].UserCode);

            // Exact userCode miss
            var (_, missTotal) = await w11.SearchSysUsersAsync("u1@test", null, null, null, 0, 10);
            Assert.Equal(0, missTotal);
        }
    }

    // ── 4, 5, 6. RptSv_Sys_Access, RptSv_Sys_Group, RptSv_Sys_GroupOnlyAssign
    [Fact]
    public async Task RptSv_Sys_Workflow_And_UnionFuncs()
    {
        var (db, w11, conn) = NewEnv(); using (conn)
        {
            db.RptSvSysObjects.AddRange(
                new RptSvSysObject { ObjectCode = "M_RPT", ObjectName = "Menu Báo Cáo", ObjectType = "MENU", FlagActive = "1" },
                new RptSvSysObject { ObjectCode = "F_EXP", ObjectName = "Func Xuất Excel", ObjectType = "FUNC", FlagActive = "1" },
                new RptSvSysObject { ObjectCode = "F_PRT", ObjectName = "Func In Báo Cáo", ObjectType = "FUNC", FlagActive = "1" });
            await db.SaveChangesAsync();

            var gBad = await w11.CreateRptSvGroupAsync(new RptSvSysGroup { GroupCode = "", GroupName = "X" }, "test");
            Assert.Equal("ErridInBrand.RptSv_Sys_Group_Create_InvalidGroupCode", gBad.ErrorCode);

            var gOk = await w11.CreateRptSvGroupAsync(new RptSvSysGroup { GroupCode = "RPT_G1", GroupName = "Nhóm Báo Cáo" }, "test");
            Assert.True(gOk.Ok);

            var uOk = await w11.CreateRptSvUserAsync(new RptSvSysUserCreateRequest
            {
                UserCode = "rpt@vinacore.vn", UserName = "Báo Cáo 1", UserPassword = "password123", DLCode = "DL01"
            }, "test");
            Assert.True(uOk.Ok);

            // Gán FUNC vào Menu rồi gán Menu vào Group -> tự động union FUNC vào RptSvSysAccess
            var fSaved = await w11.SaveRptSvMenuFunctionsAsync(new RptSvSaveMenuFunctionsRequest
            {
                MenuCode = "M_RPT", FuncCodes = ["F_EXP"]
            }, "test");
            Assert.True(fSaved.Ok);

            var objSaved = await w11.SaveRptSvGroupObjectsAsync(new RptSvSaveGroupObjectsRequest
            {
                GroupCode = "RPT_G1", ObjectCodes = ["M_RPT"]
            }, "test");
            Assert.True(objSaved.Ok);
            Assert.Contains(objSaved.Data!, x => x.ObjectCode == "M_RPT");
            Assert.Contains(objSaved.Data!, x => x.ObjectCode == "F_EXP");

            // Cập nhật FUNC của Menu M_RPT -> tự động recompute union trên RptSvSysAccesses cho RPT_G1
            var fReSaved = await w11.SaveRptSvMenuFunctionsAsync(new RptSvSaveMenuFunctionsRequest
            {
                MenuCode = "M_RPT", FuncCodes = ["F_PRT"]
            }, "test");
            Assert.True(fReSaved.Ok);
            var recomputedCodes = await db.RptSvSysAccesses.AsNoTracking()
                .Where(x => x.GroupCode == "RPT_G1")
                .Select(x => x.ObjectCode)
                .ToListAsync();
            Assert.Contains("M_RPT", recomputedCodes);
            Assert.Contains("F_PRT", recomputedCodes);
            Assert.DoesNotContain("F_EXP", recomputedCodes);

            // Gán User vào Group (RptSv_Sys_GroupOnlyAssign)
            var usrSaved = await w11.SaveRptSvGroupUsersAsync(new RptSvSaveGroupUsersRequest
            {
                GroupCode = "RPT_G1", UserCodes = ["rpt@vinacore.vn"]
            }, "test");
            Assert.True(usrSaved.Ok);
            Assert.Single(usrSaved.Data!);
        }
    }

    // ── 7. RptSv_Sys_User Anti-Wipe & ChangePassword ─────────────────────────
    [Fact]
    public async Task RptSvSysUser_AntiWipe_And_ChangePassword()
    {
        var (_, w11, conn) = NewEnv(); using (conn)
        {
            var ok = await w11.CreateRptSvUserAsync(new RptSvSysUserCreateRequest
            {
                UserCode = "dl01@test.vn", UserName = "Đại lý 01", UserPassword = "oldpass123", DLCode = "DL01", PhoneNo = "0911222333"
            }, "test");
            Assert.True(ok.Ok);

            var patch = await w11.UpdateRptSvUserAsync("dl01@test.vn", new RptSvSysUserPatch { UserName = "Đại lý Mới" }, "test");
            Assert.True(patch.Ok);
            Assert.Equal("DL01", patch.Data!.DLCode);
            Assert.Equal("0911222333", patch.Data.PhoneNo);

            var wrongOld = await w11.ChangeRptSvPasswordAsync(new RptSvChangePasswordRequest
            {
                UserCode = "dl01@test.vn", OldPassword = "wrong", NewPassword = "newpass123", RequireOldPassword = true
            }, "test");
            Assert.Equal(400, wrongOld.StatusCode);
            Assert.Equal("ErridInBrand.RptSv_Sys_User_ChangePassword_InvalidPasswordOld", wrongOld.ErrorCode);

            var chgOk = await w11.ChangeRptSvPasswordAsync(new RptSvChangePasswordRequest
            {
                UserCode = "dl01@test.vn", OldPassword = "oldpass123", NewPassword = "newpass123", RequireOldPassword = true
            }, "test");
            Assert.True(chgOk.Ok);
        }
    }

    // ── 8. DMS_Invoice Workflow ──────────────────────────────────────────────
    [Fact]
    public async Task DmsInvoice_Create_SignBatch_And_DeleteGuard()
    {
        var (_, w11, conn) = NewEnv(); using (conn)
        {
            var badNoDtl = await w11.CreateDmsInvoiceAsync(new DmsInvoiceCreateRequest { InvoiceCode = "DMS-X" }, "test");
            Assert.Equal(400, badNoDtl.StatusCode);
            Assert.Equal("ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_Input_InvoiceDtlTblNotFound", badNoDtl.ErrorCode);

            var ok = await w11.CreateDmsInvoiceAsync(new DmsInvoiceCreateRequest
            {
                InvoiceCode = "DMS-01", CustomerNNTName = "Khách DMS 50%",
                Details = [new OSInvoiceInvoiceTempDtl { SpecCode = "SP1", Qty = 2m, UnitPrice = 100000m, VATRate = 10m }]
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal(220000m, ok.Data.Header.TotalValPmt);

            var badStatus = await w11.UpdateDmsMultiSignStatusAsync([new DmsUpdSignStatusItem { InvoiceCode = "DMS-01", SignStatus = "BOGUS" }], "test");
            Assert.Equal(400, badStatus.StatusCode);
            Assert.Equal("ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_InvalidSignStatus", badStatus.ErrorCode);

            var signed = await w11.UpdateDmsMultiSignStatusAsync([new DmsUpdSignStatusItem { InvoiceCode = "DMS-01", SignStatus = "SUCCESS" }], "test");
            Assert.True(signed.Ok);
            Assert.Equal("ISSUED", signed.Data![0].InvoiceStatus);

            var delSigned = await w11.DeleteDmsInvoiceAsync("DMS-01");
            Assert.Equal(409, delSigned.StatusCode);
        }
    }

    // ── 9, 10, 11, 12. Invoice_ImportExcel, Invoice_Invoice, TempInvoice, TempGroup ─
    [Fact]
    public async Task Invoice_EndToEnd_Import_Allocate_Sign_And_TempInvoice()
    {
        var (db, w11, conn) = NewEnv(); using (conn)
        {
            db.InvoiceTempGroups.Add(new InvoiceTempGroup { InvoiceTGroupCode = "TG1", InvoiceTGroupName = "Mẫu chuẩn", MST = "0106881234", FlagActive = "1" });
            db.InvoiceTempInvoices.AddRange(
                new InvoiceTempInvoice
                {
                    TInvoiceCode = "TM-01", MST = "0106881234", InvoiceType = "01GTKT", TInvoiceName = "Mẫu 01",
                    FormNo = "01GTKT0/001", Sign = "IB/26E", StartInvoiceNo = "1", EndInvoiceNo = "100", TInvoiceStatus = "PENDING", FlagActive = "1"
                },
                new InvoiceTempInvoice
                {
                    TInvoiceCode = "TM-BAD", MST = "0106881234", InvoiceType = "01GTKT", TInvoiceName = "Mẫu Lỗi Dải",
                    FormNo = "01GTKT0/002", Sign = "IB/26Z", StartInvoiceNo = "50", EndInvoiceNo = "10", TInvoiceStatus = "PENDING", FlagActive = "1"
                });
            db.InvoiceLicenses.Add(new InvoiceLicense { MST = "0106881234", TotalQty = 500m, TotalQtyUsed = 0m, TotalQtyIssued = 0m });
            db.MstCustomerNNTs.Add(new MstCustomerNNT { CustomerNNTCode = "KH-OK", CustomerNNTName = "Khách Hợp Lệ" });
            await db.SaveChangesAsync();

            // Guard StartInvoiceNo / EndInvoiceNo không hợp lệ
            var badRange = await w11.IssueTempInvoiceAsync("TM-BAD", "admin");
            Assert.Equal(400, badRange.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_IssuedX_InvalidEndInvoiceNoAndStatrInvoiceNo", badRange.ErrorCode);

            // Ngừng SD mẫu đang PENDING -> lỗi chuẩn CheckDB_StatusNotMatched
            var deactPending = await w11.DeactivateTempInvoiceAsync("TM-01", "admin");
            Assert.Equal(409, deactPending.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_CheckDB_StatusNotMatched", deactPending.ErrorCode);

            // Issue TempInvoice PENDING -> ISSUED, phát hành lại hoặc xóa phải 409 với đúng ErrorCode chuẩn
            var issuedTmpl = await w11.IssueTempInvoiceAsync("TM-01", "admin");
            Assert.True(issuedTmpl.Ok);
            Assert.Equal("ISSUED", issuedTmpl.Data!.TInvoiceStatus);

            var reIssue = await w11.IssueTempInvoiceAsync("TM-01", "admin");
            Assert.Equal(409, reIssue.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_CheckDB_StatusNotMatched", reIssue.ErrorCode);

            var delIssued = await w11.DeleteTempInvoiceAsync("TM-01");
            Assert.Equal(409, delIssued.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_TempInvoice_SaveX_StatusNotMatched", delIssued.ErrorCode);

            // Import Excel: 1 dòng hợp lệ, 1 dòng sai KH (CheckCustomer=true)
            var imp = await w11.ValidateAndImportBatchAsync(new ImportExcelBatchRequest
            {
                TInvoiceCode = "TM-01",
                CheckCustomer = true,
                Rows =
                [
                    new ImportExcelBatchRowDto { InvoiceCode = "INV-IMP-1", CustomerNNTCode = "KH-OK", SpecCode = "SP1", Qty = 2, UnitPrice = 100000, VATRate = 10 },
                    new ImportExcelBatchRowDto { InvoiceCode = "INV-IMP-2", CustomerNNTCode = "KH-NOPE", SpecCode = "SP1", Qty = 1, UnitPrice = 50000, VATRate = 10 }
                ]
            }, "test");
            Assert.True(imp.Ok);
            Assert.Equal("1", imp.Data!.First(x => x.InvoiceCode == "INV-IMP-1").FlagResult);
            Assert.Equal("2", imp.Data!.First(x => x.InvoiceCode == "INV-IMP-2").FlagResult);

            // Commit dòng hợp lệ -> Invoice_Invoice
            var committed = await w11.CommitValidImportRowsAsync("TM-01", "test");
            Assert.True(committed.Ok);
            Assert.Single(committed.Data!);

            // Hủy hóa đơn PENDING chưa cấp số phải trả Invoice_Invoice_Cancel_InvoiceNoIsNotNull
            var cancelNoInvNo = await w11.CancelInvoiceAsync("INV-IMP-1", "Chưa cấp số", "test");
            Assert.False(cancelNoInvNo.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_Cancel_InvoiceNoIsNotNull", cancelNoInvNo.ErrorCode);

            // Cấp số -> cập nhật QtyUsed, LastInvoiceNo, LastInvoiceDateUTC & TotalQtyUsed
            var alloc = await w11.AllocateInvoiceNoAsync("INV-IMP-1", "test");
            Assert.True(alloc.Ok);
            Assert.Equal("0000001", alloc.Data!.InvoiceNo);
            var tmplAfterAlloc = await db.InvoiceTempInvoices.AsNoTracking().FirstAsync(t => t.TInvoiceCode == "TM-01");
            var licAfterAlloc = await db.InvoiceLicenses.AsNoTracking().FirstAsync(l => l.MST == "0106881234");
            Assert.Equal(1m, tmplAfterAlloc.QtyUsed);
            Assert.Equal("0000001", tmplAfterAlloc.LastInvoiceNo);
            Assert.False(string.IsNullOrEmpty(tmplAfterAlloc.LastInvoiceDateUTC));
            Assert.Equal(1m, licAfterAlloc.TotalQtyUsed);

            var reAlloc = await w11.AllocateInvoiceNoAsync("INV-IMP-1", "test");
            Assert.Equal(409, reAlloc.StatusCode);

            // Ký & Gửi (đã có số nên không tăng QtyUsed lần 2) -> thử Hủy ISSUED phải 409 -> Xóa mềm ISSUED phải lan sang detail
            var signed = await w11.SignAndIssueInvoiceAsync("INV-IMP-1", true, "test");
            Assert.True(signed.Ok);
            Assert.Equal("ISSUED", signed.Data!.InvoiceStatus);
            var licAfterSign = await db.InvoiceLicenses.AsNoTracking().FirstAsync(l => l.MST == "0106881234");
            Assert.Equal(1m, licAfterSign.TotalQtyUsed);

            var cancelIssued = await w11.CancelInvoiceAsync("INV-IMP-1", "Không hợp lệ", "test");
            Assert.Equal(409, cancelIssued.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_CheckDB_CheckDB_InvoiceStatusNotMatched", cancelIssued.ErrorCode);

            var deletedIssued = await w11.SoftDeleteInvoiceAsync("INV-IMP-1", "Xóa mềm HĐ đã phát hành", "test");
            Assert.True(deletedIssued.Ok);
            Assert.Equal("DELETED", deletedIssued.Data!.InvoiceStatus);
            var dtlAfterDel = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == "INV-IMP-1").ToListAsync();
            Assert.All(dtlAfterDel, d => Assert.Equal("DELETED", d.InvoiceDtlStatus));

            var delAgain = await w11.SoftDeleteInvoiceAsync("INV-IMP-1", null, "test");
            Assert.Equal(409, delAgain.StatusCode);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_StatusNotMatched", delAgain.ErrorCode);

            // Test Hủy hóa đơn PENDING đã cấp số (lan InvoiceDtlStatus = CANCELED) & Xóa PENDING chưa cấp số
            db.InvoiceInvoices.AddRange(
                new InvoiceInvoice { InvoiceCode = "INV-PEND-CAP", MST = "0106881234", FormNo = "01GTKT0/001", Sign = "IB/26E", TInvoiceCode = "TM-01", InvoiceStatus = "PENDING", InvoiceDateUTC = "2026-12-05" },
                new InvoiceInvoice { InvoiceCode = "INV-PEND-RAW", MST = "0106881234", FormNo = "01GTKT0/001", Sign = "IB/26E", TInvoiceCode = "TM-01", InvoiceStatus = "PENDING", InvoiceDateUTC = "2026-12-05" });
            db.InvoiceInvoiceDtls.AddRange(
                new InvoiceInvoiceDtl { InvoiceCode = "INV-PEND-CAP", Idx = 1, SpecCode = "SP1", Qty = 1, UnitPrice = 10000, InvoiceDtlStatus = "ACTIVE" },
                new InvoiceInvoiceDtl { InvoiceCode = "INV-PEND-RAW", Idx = 1, SpecCode = "SP1", Qty = 1, UnitPrice = 10000, InvoiceDtlStatus = "ACTIVE" });
            await db.SaveChangesAsync();

            var alloc2 = await w11.AllocateInvoiceNoAsync("INV-PEND-CAP", "test");
            Assert.True(alloc2.Ok);
            Assert.Equal("0000002", alloc2.Data!.InvoiceNo);

            var canceledPend = await w11.CancelInvoiceAsync("INV-PEND-CAP", "Hủy sau cấp số", "test");
            Assert.True(canceledPend.Ok);
            Assert.Equal("CANCELED", canceledPend.Data!.InvoiceStatus);
            var capDtls = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == "INV-PEND-CAP").ToListAsync();
            Assert.All(capDtls, d => Assert.Equal("CANCELED", d.InvoiceDtlStatus));

            var delRawPend = await w11.SoftDeleteInvoiceAsync("INV-PEND-RAW", "Xóa nháp chưa cấp số", "test");
            Assert.True(delRawPend.Ok);
            Assert.Null(await db.InvoiceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceCode == "INV-PEND-RAW"));
            Assert.Empty(await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == "INV-PEND-RAW").ToListAsync());

            // TempGroup search
            var (tgItems, tgTotal) = await w11.SearchTempGroupsIndexAsync("0106881234", null, "1", "chuẩn", 0, 10);
            Assert.Equal(1, tgTotal);
            Assert.Equal("TG1", tgItems[0].InvoiceTGroupCode);
        }
    }

    // ── Multi-Tenant Isolation ───────────────────────────────────────────────
    [Fact]
    public async Task TenantIsolation_AcrossOrgIds_ForWave11Tables()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var orgA = Guid.NewGuid();
            var orgB = Guid.NewGuid();

            using (var dbA = new AppDbContext(opt, new TenantContext { OrgId = orgA }))
            {
                dbA.Database.EnsureCreated();
                var svcA = new TurboBWave11Service(dbA);
                await svcA.CreateRptSvGroupAsync(new RptSvSysGroup { GroupCode = "ISO_G", GroupName = "Group A" }, "a");
                await svcA.CreateRptSvUserAsync(new RptSvSysUserCreateRequest { UserCode = "iso@a.vn", UserName = "User A", UserPassword = "password123" }, "a");
                await svcA.CreateDmsInvoiceAsync(new DmsInvoiceCreateRequest
                {
                    InvoiceCode = "DMS-ISO-A",
                    Details = [new OSInvoiceInvoiceTempDtl { SpecCode = "SP1", Qty = 1, UnitPrice = 10000, VATRate = 10 }]
                }, "a");
            }

            using (var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgB }))
            {
                var svcB = new TurboBWave11Service(dbB);
                var (_, grpTotal) = await svcB.SearchRptSvGroupsAsync(null, null, null, 0, 10);
                var (_, usrTotal) = await svcB.SearchRptSvUsersAsync(null, null, null, null, 0, 10);
                var (_, dmsTotal) = await svcB.SearchDmsInvoicesAsync(null, null, null, null, null, 0, 10);
                Assert.Equal(0, grpTotal);
                Assert.Equal(0, usrTotal);
                Assert.Equal(0, dmsTotal);
            }
        }
    }
}
