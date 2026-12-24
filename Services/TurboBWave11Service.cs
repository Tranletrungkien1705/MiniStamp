using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 11 FINAL-B — Service & DTOs (12 màn hình cuối cùng 1:1)
// Toàn bộ mã lỗi tra trực tiếp từ Error*.cs trong 2019.6.InBrandCloud.
// ═════════════════════════════════════════════════════════════════════════════

public class SysUserCreateRequest
{
    public string UserCode { get; set; } = "";
    public string UserName { get; set; } = "";
    public string UserPassword { get; set; } = "";
    public string? NetworkID { get; set; }
    public string? PhoneNo { get; set; }
    public string? EMail { get; set; }
    public string? MST { get; set; }
    public string? OrganCode { get; set; }
    public string? DepartmentCode { get; set; }
    public string? Position { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? Avatar { get; set; }
    public string? ACAvatar { get; set; }
    public string? FlagDLAdmin { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagNNTAdmin { get; set; }
    public string? FlagActive { get; set; }
    public string? ACLanguage { get; set; }
    public string? ACTimeZone { get; set; }
    public string? ACId { get; set; }
    public string? ACPhone { get; set; }
}

public class SysUserPatchW11
{
    public string? UserName { get; set; }
    public string? UserPasswordNew { get; set; }
    public string? PhoneNo { get; set; }
    public string? EMail { get; set; }
    public string? MST { get; set; }
    public string? OrganCode { get; set; }
    public string? DepartmentCode { get; set; }
    public string? Position { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? Avatar { get; set; }
    public string? ACAvatar { get; set; }
    public string? FlagDLAdmin { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagNNTAdmin { get; set; }
    public string? FlagActive { get; set; }
    public string? ACLanguage { get; set; }
    public string? ACTimeZone { get; set; }
    public string? ACPhone { get; set; }
}

public class RptSvSysGroupPatch
{
    public string? GroupName { get; set; }
    public string? FlagActive { get; set; }
}

public class RptSvSaveMenuFunctionsRequest
{
    public string MenuCode { get; set; } = "";
    public List<string> FuncCodes { get; set; } = new();
    public List<string>? VisibleFuncCodes { get; set; }
    public bool Scoped { get; set; }
}

public class RptSvSaveObjectGroupsRequest
{
    public string ObjectCode { get; set; } = "";
    public List<string> GroupCodes { get; set; } = new();
    public List<string>? VisibleGroupCodes { get; set; }
    public bool Scoped { get; set; }
}

public class RptSvSaveGroupObjectsRequest
{
    public string GroupCode { get; set; } = "";
    public List<string> ObjectCodes { get; set; } = new();
    public List<string>? VisibleObjectCodes { get; set; }
    public bool Scoped { get; set; }
}

public class RptSvSaveGroupUsersRequest
{
    public string GroupCode { get; set; } = "";
    public List<string> UserCodes { get; set; } = new();
    public List<string>? VisibleUserCodes { get; set; }
    public bool Scoped { get; set; }
}

public class RptSvSysUserCreateRequest
{
    public string UserCode { get; set; } = "";
    public string UserName { get; set; } = "";
    public string UserPassword { get; set; } = "";
    public string? NetworkID { get; set; }
    public string? DLCode { get; set; }
    public string? PhoneNo { get; set; }
    public string? UserID { get; set; }
    public string? md_DLBUCode { get; set; }
    public string? md_DLBUPattern { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagActive { get; set; }
}

public class RptSvSysUserPatch
{
    public string? UserName { get; set; }
    public string? UserPasswordNew { get; set; }
    public string? NetworkID { get; set; }
    public string? DLCode { get; set; }
    public string? PhoneNo { get; set; }
    public string? UserID { get; set; }
    public string? md_DLBUCode { get; set; }
    public string? md_DLBUPattern { get; set; }
    public string? FlagSysAdmin { get; set; }
    public string? FlagActive { get; set; }
}

public class RptSvChangePasswordRequest
{
    public string UserCode { get; set; } = "";
    public string? OldPassword { get; set; }
    public string NewPassword { get; set; } = "";
    public bool RequireOldPassword { get; set; } = true;
}

public class DmsInvoiceCreateRequest
{
    public string InvoiceCode { get; set; } = "";
    public string MST { get; set; } = "0106881234";
    public string? NetworkID { get; set; } = "NET001";
    public string? OS_DMS_RefNo { get; set; }
    public string? OS_DMS_RefID { get; set; }
    public string? FormNo { get; set; } = "01GTKT0/001";
    public string? Sign { get; set; } = "IB/26E";
    public string? CustomerNNTCode { get; set; }
    public string? CustomerNNTName { get; set; }
    public string? CustomerMST { get; set; }
    public string? CustomerNNTBuyerName { get; set; }
    public string? PaymentMethodCode { get; set; } = "TM/CK";
    public string? Remark { get; set; }
    public List<OSInvoiceInvoiceTempDtl> Details { get; set; } = new();
}

public class DmsUpdSignStatusItem
{
    public string InvoiceCode { get; set; } = "";
    public string SignStatus { get; set; } = "SUCCESS";
    public string? DetailErr { get; set; }
    public string? FileBase64Pdf { get; set; }
}

public class InvoiceIndexSearchFilter
{
    public string? MST { get; set; }
    public string? FromDate { get; set; }
    public string? ToDate { get; set; }
    public string? NgayHDFrom { get; set; }
    public string? NgayHDTo { get; set; }
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceNo { get; set; }
    public string? InvoiceCode { get; set; }
    public string? CustomerNNTName { get; set; }
    public string? CustomerMST { get; set; }
    public string? CustomerNNTBuyerName { get; set; }
    public string? SourceInvoiceCode { get; set; }
    public string? InvoiceStatus { get; set; }
    public bool IsProvide { get; set; }
    public bool IsSign { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; } = 10;
}

public class TempInvoiceLicenseSummary
{
    public decimal TotalQty { get; set; }
    public decimal TotalQtyUsed { get; set; }
    public decimal TotalQtyIssued { get; set; }
    public decimal Remaining => Math.Max(0m, TotalQty - TotalQtyUsed);
}

public class ImportExcelBatchRowDto
{
    public string InvoiceCode { get; set; } = "";
    public string CustomerNNTCode { get; set; } = "";
    public string? CustomerNNTName { get; set; }
    public string? CustomerMST { get; set; }
    public string? EmailSend { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecName { get; set; }
    public decimal Qty { get; set; } = 1m;
    public decimal UnitPrice { get; set; }
    public decimal VATRate { get; set; } = 10m;
    public string? Remark { get; set; }
}

public class ImportExcelBatchRequest
{
    public string TInvoiceCode { get; set; } = "";
    public bool CheckCustomer { get; set; }
    public List<ImportExcelBatchRowDto> Rows { get; set; } = new();
}

public interface ITurboBWave11Service
{
    // 1. Sys_Access/Index
    Task<(List<SysObject> Menus, List<SysAccess> Accesses, List<SysGroup> AllGroups)> GetSysAccessIndexAsync(string? keyword, string? objectCode);

    // 2. Sys_Group/Index
    Task<(List<SysGroup> Items, int Total)> SearchSysGroupsAsync(string? groupCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<bool>> DeleteSysGroupAsync(string groupCode);

    // 3. Sys_User/Index
    Task<(List<SysUser> Items, int Total)> SearchSysUsersAsync(string? userCode, string? keyword, string? flagActive, string? flagSysAdmin, int page, int pageSize);
    Task<BizResult<SysUser>> GetSysUserAsync(string userCode);
    Task<BizResult<SysUser>> CreateSysUserAsync(SysUserCreateRequest req, string actor);
    Task<BizResult<SysUser>> UpdateSysUserAsync(string userCode, SysUserPatchW11 patch, string actor);
    Task<BizResult<bool>> DeleteSysUserAsync(string userCode);

    // 4. RptSv_Sys_Access/Index
    Task<(List<RptSvSysObject> Menus, List<RptSvSysAccess> Accesses, List<RptSvSysGroup> AllGroups, List<RptSvSysObject> Funcs, List<string> SelectedFuncCodes)> GetRptSvAccessIndexAsync(string? keyword, string? objectCode);
    Task<BizResult<List<RptSvSysAccess>>> SaveRptSvAccessGroupsAsync(RptSvSaveObjectGroupsRequest req, string actor);
    Task<BizResult<List<string>>> SaveRptSvMenuFunctionsAsync(RptSvSaveMenuFunctionsRequest req, string actor);

    // 5 & 6. RptSv_Sys_Group/Index & RptSv_Sys_GroupOnlyAssign/Index
    Task<(List<RptSvSysGroup> Items, int Total)> SearchRptSvGroupsAsync(string? groupCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<RptSvSysGroup>> GetRptSvGroupAsync(string groupCode);
    Task<BizResult<RptSvSysGroup>> CreateRptSvGroupAsync(RptSvSysGroup input, string actor);
    Task<BizResult<RptSvSysGroup>> UpdateRptSvGroupAsync(string groupCode, RptSvSysGroupPatch patch, string actor);
    Task<BizResult<bool>> DeleteRptSvGroupAsync(string groupCode);
    Task<(List<RptSvSysObject> NonFuncObjects, List<RptSvSysAccess> Accesses)> GetRptSvGroupObjectsAsync(string groupCode, string? keyword);
    Task<BizResult<List<RptSvSysAccess>>> SaveRptSvGroupObjectsAsync(RptSvSaveGroupObjectsRequest req, string actor);
    Task<(List<RptSvSysUser> Users, List<RptSvSysUserInGroup> Assigned)> GetRptSvGroupUsersAsync(string groupCode, string? keyword);
    Task<BizResult<List<RptSvSysUserInGroup>>> SaveRptSvGroupUsersAsync(RptSvSaveGroupUsersRequest req, string actor);

    // 7. RptSv_Sys_User/Index
    Task<(List<RptSvSysUser> Items, int Total)> SearchRptSvUsersAsync(string? userCode, string? dlCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<RptSvSysUser>> GetRptSvUserAsync(string userCode);
    Task<BizResult<RptSvSysUser>> CreateRptSvUserAsync(RptSvSysUserCreateRequest req, string actor);
    Task<BizResult<RptSvSysUser>> UpdateRptSvUserAsync(string userCode, RptSvSysUserPatch patch, string actor);
    Task<BizResult<RptSvSysUser>> ChangeRptSvPasswordAsync(RptSvChangePasswordRequest req, string actor);
    Task<BizResult<bool>> DeleteRptSvUserAsync(string userCode);

    // 8. DMS_Invoice/Index
    Task<(List<OSInvoiceInvoiceTemp> Items, int Total)> SearchDmsInvoicesAsync(string? osDmsRefId, string? networkId, string? mst, string? signStatus, string? keyword, int page, int pageSize);
    Task<BizResult<(OSInvoiceInvoiceTemp Header, List<OSInvoiceInvoiceTempDtl> Details)>> GetDmsInvoiceAsync(string invoiceCode);
    Task<BizResult<(OSInvoiceInvoiceTemp Header, List<OSInvoiceInvoiceTempDtl> Details)>> CreateDmsInvoiceAsync(DmsInvoiceCreateRequest req, string actor);
    Task<BizResult<List<OSInvoiceInvoiceTemp>>> UpdateDmsMultiSignStatusAsync(List<DmsUpdSignStatusItem> items, string actor);
    Task<BizResult<bool>> DeleteDmsInvoiceAsync(string invoiceCode);

    // 9. Invoice_ImportExcel/Index
    Task<(List<MstInvoiceType> InvoiceTypes, List<InvoiceTempInvoice> TempInvoices, List<InvoiceImportExcel> Rows)> GetImportExcelIndexAsync(string? invoiceType, string? flagResult, string? keyword);
    Task<BizResult<List<InvoiceImportExcel>>> ValidateAndImportBatchAsync(ImportExcelBatchRequest req, string actor);
    Task<BizResult<List<InvoiceInvoice>>> CommitValidImportRowsAsync(string tInvoiceCode, string actor);

    // 10. Invoice_Invoice/Index
    Task<(List<InvoiceInvoice> Items, int Total, List<MstNNT> NNTs)> SearchInvoicesFullAsync(InvoiceIndexSearchFilter filter);
    Task<BizResult<InvoiceInvoice>> AllocateInvoiceNoAsync(string invoiceCode, string actor);
    Task<BizResult<InvoiceInvoice>> SignAndIssueInvoiceAsync(string invoiceCode, bool sendMail, string actor);
    Task<BizResult<InvoiceInvoice>> SendInvoiceMailAsync(string invoiceCode, string actor);
    Task<BizResult<InvoiceInvoice>> CancelInvoiceAsync(string invoiceCode, string? reason, string actor);
    Task<BizResult<InvoiceInvoice>> SoftDeleteInvoiceAsync(string invoiceCode, string? reason, string actor);

    // 11. Invoice_TempInvoice/Index
    Task<(List<InvoiceTempInvoice> Items, int Total, TempInvoiceLicenseSummary Summary, List<MstNNT> NNTs, List<MstInvoiceType> InvoiceTypes)> SearchTempInvoicesIndexAsync(
        string? mst, string? invoiceType, string? formNo, string? sign, string? tInvoiceName, string? tInvoiceStatus, bool isRelease, int page, int pageSize);
    Task<BizResult<InvoiceTempInvoice>> IssueTempInvoiceAsync(string tInvoiceCode, string actor);
    Task<BizResult<InvoiceTempInvoice>> DeactivateTempInvoiceAsync(string tInvoiceCode, string actor);
    Task<BizResult<bool>> DeleteTempInvoiceAsync(string tInvoiceCode);

    // 12. InvoiceTempGroup/Index
    Task<(List<InvoiceTempGroup> Items, int Total)> SearchTempGroupsIndexAsync(string? mst, string? vatType, string? flagActive, string? keyword, int page, int pageSize);
}

public class TurboBWave11Service(AppDbContext db) : ITurboBWave11Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);

    private async Task<BizResult<T>> FailTxAsync<T>(IDbContextTransaction tx, string code, string msg, int status = 400)
    {
        await tx.RollbackAsync();
        db.ChangeTracker.Clear();
        return Fail<T>(code, msg, status);
    }

    // ── 1. Sys_Access/Index ──────────────────────────────────────────────────
    public async Task<(List<SysObject> Menus, List<SysAccess> Accesses, List<SysGroup> AllGroups)> GetSysAccessIndexAsync(
        string? keyword, string? objectCode)
    {
        var q = db.SysObjects.AsNoTracking().Where(x => x.ObjectType == "MENU");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ObjectCode, pat, "\\") || EF.Functions.Like(x.ObjectName, pat, "\\"));
        }
        var menus = await q.OrderBy(x => x.ObjectCode).AsNoTracking().ToListAsync();
        var activeObj = string.IsNullOrWhiteSpace(objectCode)
            ? (menus.FirstOrDefault()?.ObjectCode ?? "")
            : objectCode.Trim();
        var accesses = string.IsNullOrEmpty(activeObj)
            ? new List<SysAccess>()
            : await db.SysAccesses.AsNoTracking().Where(a => a.ObjectCode == activeObj).OrderBy(a => a.GroupCode).ToListAsync();
        var groups = await db.SysGroups.AsNoTracking().OrderBy(g => g.GroupCode).ToListAsync();
        return (menus, accesses, groups);
    }

    // ── 2. Sys_Group/Index ───────────────────────────────────────────────────
    public async Task<(List<SysGroup> Items, int Total)> SearchSysGroupsAsync(
        string? groupCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.SysGroups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(groupCode))
        {
            var gc = groupCode.Trim();
            q = q.Where(x => x.GroupCode == gc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.GroupName, pat, "\\")
                || EF.Functions.Like(x.GroupCode, pat, "\\")
                || (x.MST != null && EF.Functions.Like(x.MST, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GroupCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<bool>> DeleteSysGroupAsync(string groupCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return Fail<bool>("ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm người dùng không được trống.", 400);

        var gc = groupCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var grp = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == gc);
            if (grp == null)
                return await FailTxAsync<bool>(tx, "ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{gc}'.", 404);

            var userLinks = await db.SysUserInGroups.Where(x => x.GroupCode == gc).ToListAsync();
            var accessLinks = await db.SysAccesses.Where(x => x.GroupCode == gc).ToListAsync();
            db.SysUserInGroups.RemoveRange(userLinks);
            db.SysAccesses.RemoveRange(accessLinks);
            db.SysGroups.Remove(grp);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 3. Sys_User/Index ────────────────────────────────────────────────────
    public async Task<(List<SysUser> Items, int Total)> SearchSysUsersAsync(
        string? userCode, string? keyword, string? flagActive, string? flagSysAdmin, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.SysUsers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(userCode))
        {
            var uc = userCode.Trim();
            q = q.Where(x => x.UserCode == uc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.UserName, pat, "\\")
                || EF.Functions.Like(x.UserCode, pat, "\\")
                || (x.EMail != null && EF.Functions.Like(x.EMail, pat, "\\"))
                || (x.PhoneNo != null && EF.Functions.Like(x.PhoneNo, pat, "\\"))
                || (x.ACPhone != null && EF.Functions.Like(x.ACPhone, pat, "\\"))
                || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(flagSysAdmin))
        {
            var fs = flagSysAdmin.Trim();
            q = q.Where(x => x.FlagSysAdmin == fs);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UserCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<SysUser>> GetSysUserAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng không được trống.", 400);
        var uc = userCode.Trim();
        var user = await db.SysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == uc);
        return user == null
            ? Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy người dùng '{uc}'.", 404)
            : BizResult<SysUser>.Success(user);
    }

    public async Task<BizResult<SysUser>> CreateSysUserAsync(SysUserCreateRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.UserCode))
            return Fail<SysUser>("ErridNTVAN.Sys_User_Create_InvalidUserCode", "Mã người dùng (UserCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.UserName))
            return Fail<SysUser>("ErridNTVAN.Sys_User_Create_InvalidUserName", "Họ tên người dùng (UserName) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.UserPassword) || req.UserPassword.Trim().Length < 6)
            return Fail<SysUser>("ErridNTVAN.Sys_User_Create_InvalidUserPassword", "Mật khẩu phải có ít nhất 6 ký tự.", 400);
        if (TenantContext.IsBlockedSampleKey(req.UserPassword))
            return Fail<SysUser>("ErridNTVAN.Sys_User_Create_InvalidUserPassword", StampPassword.BlockedMessage, 400);

        var uc = req.UserCode.Trim();
        var flagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        var flagSysAdmin = string.IsNullOrWhiteSpace(req.FlagSysAdmin) ? "0" : req.FlagSysAdmin.Trim();
        if (flagActive is not ("0" or "1"))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);
        if (flagSysAdmin is not ("0" or "1"))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_FlagSysAdminNotMatched", "FlagSysAdmin chỉ nhận '1' hoặc '0'.", 400);

        if (await db.SysUsers.AnyAsync(x => x.UserCode == uc))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeExist", $"Tài khoản '{uc}' đã tồn tại.", 409);

        var row = new SysUser
        {
            UserCode = uc,
            NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
            UserName = req.UserName.Trim(),
            UserPassword = StampPassword.Hash(req.UserPassword.Trim()),
            PhoneNo = req.PhoneNo?.Trim(),
            EMail = string.IsNullOrWhiteSpace(req.EMail) ? uc : req.EMail.Trim(),
            MST = req.MST?.Trim(),
            OrganCode = req.OrganCode?.Trim(),
            DepartmentCode = req.DepartmentCode?.Trim(),
            Position = req.Position?.Trim(),
            CustomerCodeSys = req.CustomerCodeSys?.Trim(),
            CustomerCode = req.CustomerCode?.Trim(),
            CustomerName = req.CustomerName?.Trim(),
            Avatar = req.Avatar?.Trim(),
            FlagDLAdmin = string.IsNullOrWhiteSpace(req.FlagDLAdmin) ? "0" : req.FlagDLAdmin.Trim(),
            FlagSysAdmin = flagSysAdmin,
            FlagNNTAdmin = string.IsNullOrWhiteSpace(req.FlagNNTAdmin) ? "1" : req.FlagNNTAdmin.Trim(),
            FlagActive = flagActive,
            ACId = string.IsNullOrWhiteSpace(req.ACId) ? $"AC-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}" : req.ACId.Trim(),
            ACEmail = string.IsNullOrWhiteSpace(req.EMail) ? uc : req.EMail.Trim(),
            ACName = req.UserName.Trim(),
            ACPhone = string.IsNullOrWhiteSpace(req.ACPhone) ? req.PhoneNo?.Trim() : req.ACPhone.Trim(),
            ACAvatar = req.ACAvatar?.Trim(),
            ACLanguage = string.IsNullOrWhiteSpace(req.ACLanguage) ? "vi" : req.ACLanguage.Trim(),
            ACTimeZone = string.IsNullOrWhiteSpace(req.ACTimeZone) ? "7" : req.ACTimeZone.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.SysUsers.Add(row);
        await db.SaveChangesAsync();
        return BizResult<SysUser>.Success(row);
    }

    public async Task<BizResult<SysUser>> UpdateSysUserAsync(string userCode, SysUserPatchW11 patch, string actor)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<SysUser>("ErridNTVAN.Sys_User_Update_InvalidUserCode", "Mã người dùng không được trống.", 400);

        var uc = userCode.Trim();
        var row = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
        if (row == null)
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy người dùng '{uc}'.", 404);

        if (patch.UserName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.UserName))
                return Fail<SysUser>("ErridNTVAN.Sys_User_Update_InvalidUserName", "Họ tên người dùng không được trống.", 400);
            row.UserName = patch.UserName.Trim();
            row.ACName = row.UserName;
        }
        if (!string.IsNullOrWhiteSpace(patch.UserPasswordNew))
        {
            if (patch.UserPasswordNew.Trim().Length < 6)
                return Fail<SysUser>("ErridNTVAN.Sys_User_Update_InvalidUserPassword", "Mật khẩu mới phải có ít nhất 6 ký tự.", 400);
            if (TenantContext.IsBlockedSampleKey(patch.UserPasswordNew))
                return Fail<SysUser>("ErridNTVAN.Sys_User_Update_InvalidUserPassword", StampPassword.BlockedMessage, 400);
            row.UserPassword = StampPassword.Hash(patch.UserPasswordNew.Trim());
        }
        if (patch.PhoneNo != null) row.PhoneNo = patch.PhoneNo.Trim();
        if (patch.ACPhone != null) row.ACPhone = patch.ACPhone.Trim();
        if (patch.EMail != null) { row.EMail = patch.EMail.Trim(); row.ACEmail = row.EMail; }
        if (patch.MST != null) row.MST = patch.MST.Trim();
        if (patch.OrganCode != null) row.OrganCode = patch.OrganCode.Trim();
        if (patch.DepartmentCode != null) row.DepartmentCode = patch.DepartmentCode.Trim();
        if (patch.Position != null) row.Position = patch.Position.Trim();
        if (patch.CustomerCodeSys != null) row.CustomerCodeSys = patch.CustomerCodeSys.Trim();
        if (patch.CustomerCode != null) row.CustomerCode = patch.CustomerCode.Trim();
        if (patch.CustomerName != null) row.CustomerName = patch.CustomerName.Trim();
        if (patch.Avatar != null) row.Avatar = patch.Avatar.Trim();
        if (patch.ACAvatar != null) row.ACAvatar = patch.ACAvatar.Trim();
        if (patch.FlagDLAdmin != null) row.FlagDLAdmin = patch.FlagDLAdmin.Trim();
        if (patch.FlagNNTAdmin != null) row.FlagNNTAdmin = patch.FlagNNTAdmin.Trim();
        if (patch.ACLanguage != null) row.ACLanguage = patch.ACLanguage.Trim();
        if (patch.ACTimeZone != null) row.ACTimeZone = patch.ACTimeZone.Trim();
        if (patch.FlagSysAdmin != null)
        {
            var fs = patch.FlagSysAdmin.Trim();
            if (fs is not ("0" or "1"))
                return Fail<SysUser>("ErridNTVAN.Sys_User_Update_InvalidFlagSysAdmin", "FlagSysAdmin chỉ nhận '1' hoặc '0'.", 400);
            row.FlagSysAdmin = fs;
        }
        if (patch.FlagActive != null)
        {
            var fa = patch.FlagActive.Trim();
            if (fa is not ("0" or "1"))
                return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);
            if (fa == "1" && row.FlagActive != "1" && !await StampPassword.HasRoleAsync(db, row))
                return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_FlagActiveNotMatched", StampPassword.ChooseRoleMessage, 400);
            row.FlagActive = fa;
        }

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysUser>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteSysUserAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<bool>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng không được trống.", 400);
        var uc = userCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var row = await db.SysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
            if (row == null)
                return await FailTxAsync<bool>(tx, "ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy người dùng '{uc}'.", 404);

            var groupLinks = await db.SysUserInGroups.Where(x => x.UserCode == uc).ToListAsync();
            db.SysUserInGroups.RemoveRange(groupLinks);
            db.SysUsers.Remove(row);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 4. RptSv_Sys_Access/Index ────────────────────────────────────────────
    public async Task<(List<RptSvSysObject> Menus, List<RptSvSysAccess> Accesses, List<RptSvSysGroup> AllGroups, List<RptSvSysObject> Funcs, List<string> SelectedFuncCodes)>
        GetRptSvAccessIndexAsync(string? keyword, string? objectCode)
    {
        var q = db.RptSvSysObjects.AsNoTracking().Where(x => x.ObjectType == "MENU");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ObjectCode, pat, "\\") || EF.Functions.Like(x.ObjectName, pat, "\\"));
        }
        var menus = await q.OrderBy(x => x.ObjectCode).AsNoTracking().ToListAsync();
        var activeObj = string.IsNullOrWhiteSpace(objectCode)
            ? (menus.FirstOrDefault()?.ObjectCode ?? "")
            : objectCode.Trim();
        var accesses = string.IsNullOrEmpty(activeObj)
            ? new List<RptSvSysAccess>()
            : await db.RptSvSysAccesses.AsNoTracking().Where(a => a.ObjectCode == activeObj).OrderBy(a => a.GroupCode).ToListAsync();
        var groups = await db.RptSvSysGroups.AsNoTracking().OrderBy(g => g.GroupCode).ToListAsync();
        var funcs = await db.RptSvSysObjects.AsNoTracking().Where(x => x.ObjectType == "FUNC").OrderBy(x => x.ObjectCode).ToListAsync();
        var selectedFuncs = string.IsNullOrEmpty(activeObj)
            ? new List<string>()
            : await db.RptSvSysObjectFunctions.AsNoTracking().Where(f => f.MenuCode == activeObj).Select(f => f.FuncCode).ToListAsync();
        return (menus, accesses, groups, funcs, selectedFuncs);
    }

    public async Task<BizResult<List<RptSvSysAccess>>> SaveRptSvAccessGroupsAsync(RptSvSaveObjectGroupsRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.ObjectCode))
            return Fail<List<RptSvSysAccess>>("ErridInBrand.RptSv_Sys_Object_CheckDB_ObjectCodeNotFound", "Mã đối tượng không được trống.", 400);

        var oc = req.ObjectCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var obj = await db.RptSvSysObjects.AsNoTracking().FirstOrDefaultAsync(x => x.ObjectCode == oc);
            if (obj == null)
                return await FailTxAsync<List<RptSvSysAccess>>(tx, "ErridInBrand.RptSv_Sys_Object_CheckDB_ObjectCodeNotFound", $"Không tìm thấy đối tượng '{oc}'.", 404);

            var targetGroups = (req.GroupCodes ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
            var existing = await db.RptSvSysAccesses.Where(a => a.ObjectCode == oc).ToListAsync();
            if (req.Scoped)
            {
                if (req.VisibleGroupCodes == null || req.VisibleGroupCodes.Count == 0)
                    return await FailTxAsync<List<RptSvSysAccess>>(tx, "ErridInBrand.RptSv_Sys_Access_Save_InputTblDtlNotFound", "Thiếu danh sách nhóm hiển thị trong phạm vi lọc.", 400);
                var visSet = new HashSet<string>(req.VisibleGroupCodes.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
                db.RptSvSysAccesses.RemoveRange(existing.Where(a => visSet.Contains(a.GroupCode)));
                targetGroups = targetGroups.Where(g => visSet.Contains(g)).ToList();
            }
            else
            {
                db.RptSvSysAccesses.RemoveRange(existing);
            }

            var now = NowUtc();
            foreach (var gc in targetGroups)
            {
                db.RptSvSysAccesses.Add(new RptSvSysAccess
                {
                    GroupCode = gc,
                    ObjectCode = oc,
                    so_ObjectCode = obj.ObjectCode,
                    so_ObjectName = obj.ObjectName,
                    so_ServiceCode = obj.ServiceCode,
                    so_ObjectType = obj.ObjectType,
                    so_FlagExecModal = obj.FlagExecModal,
                    so_FlagActive = obj.FlagActive,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
        var updated = await db.RptSvSysAccesses.AsNoTracking().Where(a => a.ObjectCode == oc).OrderBy(a => a.GroupCode).ToListAsync();
        return BizResult<List<RptSvSysAccess>>.Success(updated);
    }

    public async Task<BizResult<List<string>>> SaveRptSvMenuFunctionsAsync(RptSvSaveMenuFunctionsRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.MenuCode))
            return Fail<List<string>>("ErridInBrand.RptSv_Sys_Object_CheckDB_ObjectCodeNotFound", "Mã Menu không được trống.", 400);

        var mc = req.MenuCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var menu = await db.RptSvSysObjects.AsNoTracking().FirstOrDefaultAsync(x => x.ObjectCode == mc);
            if (menu == null)
                return await FailTxAsync<List<string>>(tx, "ErridInBrand.RptSv_Sys_Object_CheckDB_ObjectCodeNotFound", $"Không tìm thấy Menu '{mc}'.", 404);

            var targetFuncs = (req.FuncCodes ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
            var existing = await db.RptSvSysObjectFunctions.Where(f => f.MenuCode == mc).ToListAsync();
            if (req.Scoped)
            {
                if (req.VisibleFuncCodes == null || req.VisibleFuncCodes.Count == 0)
                    return await FailTxAsync<List<string>>(tx, "ErridInBrand.RptSv_Sys_Access_Save_InputTblDtlNotFound", "Thiếu danh sách FUNC hiển thị trong phạm vi lọc.", 400);
                var visSet = new HashSet<string>(req.VisibleFuncCodes.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
                db.RptSvSysObjectFunctions.RemoveRange(existing.Where(f => visSet.Contains(f.FuncCode)));
                targetFuncs = targetFuncs.Where(f => visSet.Contains(f)).ToList();
            }
            else
            {
                db.RptSvSysObjectFunctions.RemoveRange(existing);
            }

            var now = NowUtc();
            foreach (var fc in targetFuncs)
            {
                db.RptSvSysObjectFunctions.Add(new RptSvSysObjectFunction
                {
                    MenuCode = mc,
                    FuncCode = fc,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            await db.SaveChangesAsync();

            // Recompute union MENU+BUTTON+FUNC trên RptSvSysAccesses cho tất cả nhóm đang được gán MenuCode này
            var affectedGroups = await db.RptSvSysAccesses.AsNoTracking()
                .Where(x => x.ObjectCode == mc)
                .Select(x => x.GroupCode)
                .Distinct()
                .ToListAsync();
            foreach (var g in affectedGroups)
                await RecomputeRptSvGroupAccessUnionInternalAsync(g, menuButtonOverride: null, actor);

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
        var saved = await db.RptSvSysObjectFunctions.AsNoTracking().Where(f => f.MenuCode == mc).Select(f => f.FuncCode).ToListAsync();
        return BizResult<List<string>>.Success(saved);
    }

    private async Task<List<RptSvSysAccess>> RecomputeRptSvGroupAccessUnionInternalAsync(
        string groupCode, HashSet<string>? menuButtonOverride, string actor)
    {
        var allObjects = await db.RptSvSysObjects.AsNoTracking().ToDictionaryAsync(x => x.ObjectCode, StringComparer.OrdinalIgnoreCase);
        var currentAccesses = await db.RptSvSysAccesses.Where(x => x.GroupCode == groupCode).ToListAsync();

        var baseMenuButtons = menuButtonOverride ?? new HashSet<string>(
            currentAccesses.Where(x => x.so_ObjectType != "FUNC"
                                    && allObjects.TryGetValue(x.ObjectCode, out var obj)
                                    && obj.ObjectType != "FUNC")
                           .Select(x => x.ObjectCode),
            StringComparer.OrdinalIgnoreCase);

        var selectedMenus = baseMenuButtons
            .Where(c => allObjects.TryGetValue(c, out var obj) && obj.ObjectType == "MENU")
            .ToList();

        var mappedFuncs = selectedMenus.Count == 0
            ? new List<string>()
            : await db.RptSvSysObjectFunctions.AsNoTracking()
                .Where(f => selectedMenus.Contains(f.MenuCode))
                .Select(f => f.FuncCode)
                .Distinct()
                .ToListAsync();

        var unionCodes = new HashSet<string>(baseMenuButtons, StringComparer.OrdinalIgnoreCase);
        foreach (var fc in mappedFuncs)
        {
            if (allObjects.ContainsKey(fc)) unionCodes.Add(fc);
        }

        db.RptSvSysAccesses.RemoveRange(currentAccesses);
        var now = NowUtc();
        var nextRows = new List<RptSvSysAccess>();
        foreach (var code in unionCodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            if (!allObjects.TryGetValue(code, out var obj)) continue;
            var row = new RptSvSysAccess
            {
                GroupCode = groupCode,
                ObjectCode = obj.ObjectCode,
                so_ObjectCode = obj.ObjectCode,
                so_ObjectName = obj.ObjectName,
                so_ServiceCode = obj.ServiceCode,
                so_ObjectType = obj.ObjectType,
                so_FlagExecModal = obj.FlagExecModal,
                so_FlagActive = obj.FlagActive,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            nextRows.Add(row);
            db.RptSvSysAccesses.Add(row);
        }
        await db.SaveChangesAsync();
        return nextRows;
    }

    // ── 5 & 6. RptSv_Sys_Group & RptSv_Sys_GroupOnlyAssign ───────────────────
    public async Task<(List<RptSvSysGroup> Items, int Total)> SearchRptSvGroupsAsync(
        string? groupCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.RptSvSysGroups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(groupCode))
        {
            var gc = groupCode.Trim();
            q = q.Where(x => x.GroupCode == gc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.GroupName, pat, "\\") || EF.Functions.Like(x.GroupCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GroupCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<RptSvSysGroup>> GetRptSvGroupAsync(string groupCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm không được trống.", 400);
        var gc = groupCode.Trim();
        var grp = await db.RptSvSysGroups.AsNoTracking().FirstOrDefaultAsync(x => x.GroupCode == gc);
        return grp == null
            ? Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm ReportServer '{gc}'.", 404)
            : BizResult<RptSvSysGroup>.Success(grp);
    }

    public async Task<BizResult<RptSvSysGroup>> CreateRptSvGroupAsync(RptSvSysGroup input, string actor)
    {
        if (string.IsNullOrWhiteSpace(input.GroupCode))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_Create_InvalidGroupCode", "Mã nhóm (GroupCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(input.GroupName))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_Create_InvalidGroupName", "Tên nhóm (GroupName) không được trống.", 400);

        var gc = input.GroupCode.Trim();
        var fa = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (fa is not ("0" or "1"))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);

        if (await db.RptSvSysGroups.AnyAsync(x => x.GroupCode == gc))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeExist", $"Nhóm '{gc}' đã tồn tại.", 409);

        var row = new RptSvSysGroup
        {
            GroupCode = gc,
            GroupName = input.GroupName.Trim(),
            FlagActive = fa,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.RptSvSysGroups.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptSvSysGroup>.Success(row);
    }

    public async Task<BizResult<RptSvSysGroup>> UpdateRptSvGroupAsync(string groupCode, RptSvSysGroupPatch patch, string actor)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm không được trống.", 400);

        var gc = groupCode.Trim();
        var row = await db.RptSvSysGroups.FirstOrDefaultAsync(x => x.GroupCode == gc);
        if (row == null)
            return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{gc}'.", 404);

        if (patch.GroupName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.GroupName))
                return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_Update_InvalidGroupName", "Tên nhóm không được trống.", 400);
            row.GroupName = patch.GroupName.Trim();
        }
        if (patch.FlagActive != null)
        {
            var fa = patch.FlagActive.Trim();
            if (fa is not ("0" or "1"))
                return Fail<RptSvSysGroup>("ErridInBrand.RptSv_Sys_Group_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);
            row.FlagActive = fa;
        }
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvSysGroup>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteRptSvGroupAsync(string groupCode)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
            return Fail<bool>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm không được trống.", 400);
        var gc = groupCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var row = await db.RptSvSysGroups.FirstOrDefaultAsync(x => x.GroupCode == gc);
            if (row == null)
                return await FailTxAsync<bool>(tx, "ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{gc}'.", 404);

            db.RptSvSysUserInGroups.RemoveRange(await db.RptSvSysUserInGroups.Where(x => x.GroupCode == gc).ToListAsync());
            db.RptSvSysAccesses.RemoveRange(await db.RptSvSysAccesses.Where(x => x.GroupCode == gc).ToListAsync());
            db.RptSvSysGroups.Remove(row);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<(List<RptSvSysObject> NonFuncObjects, List<RptSvSysAccess> Accesses)> GetRptSvGroupObjectsAsync(string groupCode, string? keyword)
    {
        var q = db.RptSvSysObjects.AsNoTracking().Where(x => x.ObjectType != "FUNC");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ObjectCode, pat, "\\") || EF.Functions.Like(x.ObjectName, pat, "\\"));
        }
        var objs = await q.OrderBy(x => x.ObjectCode).AsNoTracking().ToListAsync();
        var accesses = string.IsNullOrWhiteSpace(groupCode)
            ? new List<RptSvSysAccess>()
            : await db.RptSvSysAccesses.AsNoTracking().Where(a => a.GroupCode == groupCode.Trim()).OrderBy(a => a.ObjectCode).ToListAsync();
        return (objs, accesses);
    }

    public async Task<BizResult<List<RptSvSysAccess>>> SaveRptSvGroupObjectsAsync(RptSvSaveGroupObjectsRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.GroupCode))
            return Fail<List<RptSvSysAccess>>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm không được trống.", 400);

        var gc = req.GroupCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var grp = await db.RptSvSysGroups.AsNoTracking().FirstOrDefaultAsync(x => x.GroupCode == gc);
            if (grp == null)
                return await FailTxAsync<List<RptSvSysAccess>>(tx, "ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{gc}'.", 404);

            var targetObjs = (req.ObjectCodes ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
            var existing = await db.RptSvSysAccesses.Where(a => a.GroupCode == gc).ToListAsync();
            if (req.Scoped)
            {
                if (req.VisibleObjectCodes == null || req.VisibleObjectCodes.Count == 0)
                    return await FailTxAsync<List<RptSvSysAccess>>(tx, "ErridInBrand.RptSv_Sys_Access_Save_InputTblDtlNotFound", "Thiếu danh sách đối tượng hiển thị trong phạm vi lọc.", 400);
                var visSet = new HashSet<string>(req.VisibleObjectCodes.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
                db.RptSvSysAccesses.RemoveRange(existing.Where(a => visSet.Contains(a.ObjectCode)));
                targetObjs = targetObjs.Where(o => visSet.Contains(o)).ToList();
            }
            else
            {
                db.RptSvSysAccesses.RemoveRange(existing);
            }

            // Union các FUNC gắn vào MENU đã chọn
            var allObjs = await db.RptSvSysObjects.AsNoTracking().ToDictionaryAsync(o => o.ObjectCode);
            var menuFuncs = await db.RptSvSysObjectFunctions.AsNoTracking().Where(f => targetObjs.Contains(f.MenuCode)).Select(f => f.FuncCode).ToListAsync();
            var finalCodes = targetObjs.Concat(menuFuncs).Distinct().ToList();

            var now = NowUtc();
            foreach (var oc in finalCodes)
            {
                allObjs.TryGetValue(oc, out var meta);
                db.RptSvSysAccesses.Add(new RptSvSysAccess
                {
                    GroupCode = gc,
                    ObjectCode = oc,
                    so_ObjectCode = oc,
                    so_ObjectName = meta?.ObjectName,
                    so_ServiceCode = meta?.ServiceCode,
                    so_ObjectType = meta?.ObjectType,
                    so_FlagExecModal = meta?.FlagExecModal,
                    so_FlagActive = meta?.FlagActive,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
        var saved = await db.RptSvSysAccesses.AsNoTracking().Where(a => a.GroupCode == gc).OrderBy(a => a.ObjectCode).ToListAsync();
        return BizResult<List<RptSvSysAccess>>.Success(saved);
    }

    public async Task<(List<RptSvSysUser> Users, List<RptSvSysUserInGroup> Assigned)> GetRptSvGroupUsersAsync(string groupCode, string? keyword)
    {
        var q = db.RptSvSysUsers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.UserCode, pat, "\\") || EF.Functions.Like(x.UserName, pat, "\\"));
        }
        var users = await q.OrderBy(x => x.UserCode).AsNoTracking().ToListAsync();
        var assigned = string.IsNullOrWhiteSpace(groupCode)
            ? new List<RptSvSysUserInGroup>()
            : await db.RptSvSysUserInGroups.AsNoTracking().Where(u => u.GroupCode == groupCode.Trim()).OrderBy(u => u.UserCode).ToListAsync();
        return (users, assigned);
    }

    public async Task<BizResult<List<RptSvSysUserInGroup>>> SaveRptSvGroupUsersAsync(RptSvSaveGroupUsersRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.GroupCode))
            return Fail<List<RptSvSysUserInGroup>>("ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", "Mã nhóm không được trống.", 400);

        var gc = req.GroupCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var grp = await db.RptSvSysGroups.AsNoTracking().FirstOrDefaultAsync(x => x.GroupCode == gc);
            if (grp == null)
                return await FailTxAsync<List<RptSvSysUserInGroup>>(tx, "ErridInBrand.RptSv_Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{gc}'.", 404);

            var targetUsers = (req.UserCodes ?? new List<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
            var existing = await db.RptSvSysUserInGroups.Where(u => u.GroupCode == gc).ToListAsync();
            if (req.Scoped)
            {
                if (req.VisibleUserCodes == null || req.VisibleUserCodes.Count == 0)
                    return await FailTxAsync<List<RptSvSysUserInGroup>>(tx, "ErridInBrand.RptSv_Sys_UserInGroup_Save_InputTblDtlNotFound", "Thiếu danh sách người dùng hiển thị trong phạm vi lọc.", 400);
                var visSet = new HashSet<string>(req.VisibleUserCodes.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()));
                db.RptSvSysUserInGroups.RemoveRange(existing.Where(u => visSet.Contains(u.UserCode)));
                targetUsers = targetUsers.Where(u => visSet.Contains(u)).ToList();
            }
            else
            {
                db.RptSvSysUserInGroups.RemoveRange(existing);
            }

            var userDict = await db.RptSvSysUsers.AsNoTracking().ToDictionaryAsync(u => u.UserCode);
            var now = NowUtc();
            foreach (var uc in targetUsers)
            {
                userDict.TryGetValue(uc, out var meta);
                db.RptSvSysUserInGroups.Add(new RptSvSysUserInGroup
                {
                    GroupCode = gc,
                    UserCode = uc,
                    su_UserCode = uc,
                    su_UserName = meta?.UserName ?? uc,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
        var saved = await db.RptSvSysUserInGroups.AsNoTracking().Where(u => u.GroupCode == gc).OrderBy(u => u.UserCode).ToListAsync();
        return BizResult<List<RptSvSysUserInGroup>>.Success(saved);
    }

    // ── 7. RptSv_Sys_User/Index ──────────────────────────────────────────────
    public async Task<(List<RptSvSysUser> Items, int Total)> SearchRptSvUsersAsync(
        string? userCode, string? dlCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.RptSvSysUsers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(userCode))
        {
            var uc = userCode.Trim();
            q = q.Where(x => x.UserCode == uc);
        }
        if (!string.IsNullOrWhiteSpace(dlCode))
        {
            var dc = dlCode.Trim();
            q = q.Where(x => x.DLCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.UserName, pat, "\\")
                || EF.Functions.Like(x.UserCode, pat, "\\")
                || (x.PhoneNo != null && EF.Functions.Like(x.PhoneNo, pat, "\\"))
                || (x.DLCode != null && EF.Functions.Like(x.DLCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UserCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<RptSvSysUser>> GetRptSvUserAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng không được trống.", 400);
        var uc = userCode.Trim();
        var user = await db.RptSvSysUsers.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == uc);
        return user == null
            ? Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{uc}'.", 404)
            : BizResult<RptSvSysUser>.Success(user);
    }

    public async Task<BizResult<RptSvSysUser>> CreateRptSvUserAsync(RptSvSysUserCreateRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.UserCode))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Create_InvalidUserCode", "Mã tài khoản (UserCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.UserName))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Create_InvalidUserName", "Tên người dùng (UserName) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.UserPassword) || req.UserPassword.Trim().Length < 6)
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Create_InvalidUserPassword", "Mật khẩu phải có ít nhất 6 ký tự.", 400);
        if (TenantContext.IsBlockedSampleKey(req.UserPassword))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Create_InvalidUserPassword", StampPassword.BlockedMessage, 400);

        var uc = req.UserCode.Trim();
        var fa = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim();
        var fs = string.IsNullOrWhiteSpace(req.FlagSysAdmin) ? "0" : req.FlagSysAdmin.Trim();
        if (fa is not ("0" or "1"))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);
        if (fs is not ("0" or "1"))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_FlagSysAdminNotMatched", "FlagSysAdmin chỉ nhận '1' hoặc '0'.", 400);

        if (await db.RptSvSysUsers.AnyAsync(x => x.UserCode == uc))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeExist", $"Tài khoản ReportServer '{uc}' đã tồn tại.", 409);

        var row = new RptSvSysUser
        {
            UserCode = uc,
            NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
            DLCode = string.IsNullOrWhiteSpace(req.DLCode) ? "DL-VN-01" : req.DLCode.Trim(),
            UserName = req.UserName.Trim(),
            UserPassword = StampPassword.Hash(req.UserPassword.Trim()),
            PhoneNo = req.PhoneNo?.Trim(),
            UserID = string.IsNullOrWhiteSpace(req.UserID) ? $"UID-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}" : req.UserID.Trim(),
            md_DLBUCode = req.md_DLBUCode?.Trim(),
            md_DLBUPattern = req.md_DLBUPattern?.Trim(),
            FlagSysAdmin = fs,
            FlagActive = fa,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.RptSvSysUsers.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptSvSysUser>.Success(row);
    }

    public async Task<BizResult<RptSvSysUser>> UpdateRptSvUserAsync(string userCode, RptSvSysUserPatch patch, string actor)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Update_InvalidUserCode", "Mã tài khoản không được trống.", 400);

        var uc = userCode.Trim();
        var row = await db.RptSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
        if (row == null)
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{uc}'.", 404);

        if (patch.UserName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.UserName))
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Update_InvalidUserName", "Tên người dùng không được trống.", 400);
            row.UserName = patch.UserName.Trim();
        }
        if (!string.IsNullOrWhiteSpace(patch.UserPasswordNew))
        {
            if (patch.UserPasswordNew.Trim().Length < 6)
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Update_InvalidUserPassword", "Mật khẩu mới phải có ít nhất 6 ký tự.", 400);
            if (TenantContext.IsBlockedSampleKey(patch.UserPasswordNew))
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Update_InvalidUserPassword", StampPassword.BlockedMessage, 400);
            row.UserPassword = StampPassword.Hash(patch.UserPasswordNew.Trim());
        }
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.DLCode != null) row.DLCode = patch.DLCode.Trim();
        if (patch.PhoneNo != null) row.PhoneNo = patch.PhoneNo.Trim();
        if (patch.UserID != null) row.UserID = patch.UserID.Trim();
        if (patch.md_DLBUCode != null) row.md_DLBUCode = patch.md_DLBUCode.Trim();
        if (patch.md_DLBUPattern != null) row.md_DLBUPattern = patch.md_DLBUPattern.Trim();
        if (patch.FlagSysAdmin != null)
        {
            var fs = patch.FlagSysAdmin.Trim();
            if (fs is not ("0" or "1"))
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_Update_InvalidFlagSysAdmin", "FlagSysAdmin chỉ nhận '1' hoặc '0'.", 400);
            row.FlagSysAdmin = fs;
        }
        if (patch.FlagActive != null)
        {
            var fa = patch.FlagActive.Trim();
            if (fa is not ("0" or "1"))
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.", 400);
            row.FlagActive = fa;
        }

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvSysUser>.Success(row);
    }

    public async Task<BizResult<RptSvSysUser>> ChangeRptSvPasswordAsync(RptSvChangePasswordRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.UserCode))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", "Mã tài khoản không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Trim().Length < 6)
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_ChangePassword_InvalidPasswordNew", "Mật khẩu mới phải có ít nhất 6 ký tự.", 400);
        if (TenantContext.IsBlockedSampleKey(req.NewPassword))
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_ChangePassword_InvalidPasswordNew", StampPassword.BlockedMessage, 400);

        var uc = req.UserCode.Trim();
        var row = await db.RptSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
        if (row == null)
            return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{uc}'.", 404);

        if (req.RequireOldPassword)
        {
            if (string.IsNullOrWhiteSpace(req.OldPassword) || !StampPassword.Matches(row.UserPassword, req.OldPassword.Trim()))
                return Fail<RptSvSysUser>("ErridInBrand.RptSv_Sys_User_ChangePassword_InvalidPasswordOld", "Mật khẩu cũ không đúng.", 400);
        }

        row.UserPassword = StampPassword.Hash(req.NewPassword.Trim());
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvSysUser>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteRptSvUserAsync(string userCode)
    {
        if (string.IsNullOrWhiteSpace(userCode))
            return Fail<bool>("ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", "Mã tài khoản không được trống.", 400);
        var uc = userCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var row = await db.RptSvSysUsers.FirstOrDefaultAsync(x => x.UserCode == uc);
            if (row == null)
                return await FailTxAsync<bool>(tx, "ErridInBrand.RptSv_Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{uc}'.", 404);

            db.RptSvSysUserInGroups.RemoveRange(await db.RptSvSysUserInGroups.Where(x => x.UserCode == uc).ToListAsync());
            db.RptSvSysUsers.Remove(row);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 8. DMS_Invoice/Index ─────────────────────────────────────────────────
    public async Task<(List<OSInvoiceInvoiceTemp> Items, int Total)> SearchDmsInvoicesAsync(
        string? osDmsRefId, string? networkId, string? mst, string? signStatus, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSInvoiceInvoiceTemps.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(osDmsRefId))
        {
            var r = osDmsRefId.Trim();
            q = q.Where(x => x.OS_DMS_RefID == r);
        }
        if (!string.IsNullOrWhiteSpace(networkId))
        {
            var n = networkId.Trim();
            q = q.Where(x => x.NetworkID == n);
        }
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            q = q.Where(x => x.MST == m);
        }
        if (!string.IsNullOrWhiteSpace(signStatus))
        {
            var ss = signStatus.Trim();
            q = q.Where(x => x.SignStatus == ss);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceCode, pat, "\\")
                || (x.OS_DMS_RefNo != null && EF.Functions.Like(x.OS_DMS_RefNo, pat, "\\"))
                || (x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<(OSInvoiceInvoiceTemp Header, List<OSInvoiceInvoiceTempDtl> Details)>> GetDmsInvoiceAsync(string invoiceCode)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>("ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn DMS không được trống.", 400);

        var ic = invoiceCode.Trim();
        var hdr = await db.OSInvoiceInvoiceTemps.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceCode == ic);
        if (hdr == null)
            return Fail<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>("ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn DMS '{ic}'.", 404);

        var dtls = await db.OSInvoiceInvoiceTempDtls.AsNoTracking().Where(d => d.InvoiceCode == ic).OrderBy(d => d.Idx).ToListAsync();
        return BizResult<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>.Success((hdr, dtls));
    }

    public async Task<BizResult<(OSInvoiceInvoiceTemp Header, List<OSInvoiceInvoiceTempDtl> Details)>> CreateDmsInvoiceAsync(
        DmsInvoiceCreateRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.InvoiceCode))
            return Fail<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>("ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_InvalidInvoiceCode", "Số tra cứu hóa đơn DMS (InvoiceCode) không được trống.", 400);
        if (req.Details == null || req.Details.Count == 0)
            return Fail<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>("ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_Input_InvoiceDtlTblNotFound", "Hóa đơn DMS phải có ít nhất 1 dòng hàng hóa.", 400);

        var ic = req.InvoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (await db.OSInvoiceInvoiceTemps.AnyAsync(x => x.InvoiceCode == ic))
                return await FailTxAsync<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceExist", $"Hóa đơn DMS '{ic}' đã tồn tại.", 409);

            var now = NowUtc();
            var dtls = new List<OSInvoiceInvoiceTempDtl>();
            decimal sumGoods = 0m, sumVat = 0m;
            for (var i = 0; i < req.Details.Count; i++)
            {
                var d = req.Details[i];
                if (d.Qty <= 0 || d.UnitPrice < 0)
                    return await FailTxAsync<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_Input_InvoiceDtlTblInvalid", $"Dòng hàng #{i + 1} có số lượng/đơn giá không hợp lệ.", 400);

                var valInv = d.ValInvoice > 0 ? d.ValInvoice : Math.Round(d.Qty * d.UnitPrice - d.ValDiscount, 2);
                var valTax = d.ValTax > 0 ? d.ValTax : Math.Round(valInv * d.VATRate / 100m, 2);
                sumGoods += valInv;
                sumVat += valTax;

                dtls.Add(new OSInvoiceInvoiceTempDtl
                {
                    InvoiceCode = ic,
                    Idx = i + 1,
                    NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
                    SpecCode = d.SpecCode?.Trim(),
                    SpecName = d.SpecName?.Trim(),
                    ProductID = d.ProductID?.Trim(),
                    ProductName = d.ProductName?.Trim(),
                    VATRateCode = string.IsNullOrWhiteSpace(d.VATRateCode) ? $"VAT{(int)d.VATRate}" : d.VATRateCode.Trim(),
                    VATRate = d.VATRate,
                    UnitCode = d.UnitCode?.Trim(),
                    UnitName = d.UnitName?.Trim(),
                    UnitPrice = d.UnitPrice,
                    Qty = d.Qty,
                    ValInvoice = valInv,
                    ValTax = valTax,
                    InventoryCode = d.InventoryCode?.Trim(),
                    DiscountRate = d.DiscountRate,
                    ValDiscount = d.ValDiscount,
                    InvoiceDtlStatus = "ACTIVE",
                    Remark = d.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            var hdr = new OSInvoiceInvoiceTemp
            {
                InvoiceCode = ic,
                MST = string.IsNullOrWhiteSpace(req.MST) ? "0106881234" : req.MST.Trim(),
                NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
                OS_DMS_RefNo = string.IsNullOrWhiteSpace(req.OS_DMS_RefNo) ? $"DMS-{ic}" : req.OS_DMS_RefNo.Trim(),
                OS_DMS_RefID = string.IsNullOrWhiteSpace(req.OS_DMS_RefID) ? "DMS_BATCH_01" : req.OS_DMS_RefID.Trim(),
                FormNo = string.IsNullOrWhiteSpace(req.FormNo) ? "01GTKT0/001" : req.FormNo.Trim(),
                Sign = string.IsNullOrWhiteSpace(req.Sign) ? "IB/26E" : req.Sign.Trim(),
                InvoiceDateUTC = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                CustomerNNTCode = req.CustomerNNTCode?.Trim(),
                CustomerNNTName = req.CustomerNNTName?.Trim(),
                CustomerMST = req.CustomerMST?.Trim(),
                CustomerNNTBuyerName = req.CustomerNNTBuyerName?.Trim(),
                PaymentMethodCode = string.IsNullOrWhiteSpace(req.PaymentMethodCode) ? "TM/CK" : req.PaymentMethodCode.Trim(),
                InvoiceType2 = "DMS",
                TotalValInvoice = sumGoods,
                TotalValVAT = sumVat,
                TotalValPmt = sumGoods + sumVat,
                InvoiceStatus = "PENDING",
                SignStatus = "PENDING",
                CreateDTimeUTC = now,
                CreateBy = actor,
                LogLUDTimeUTC = now,
                LogLUBy = actor,
                Remark = req.Remark?.Trim()
            };

            db.OSInvoiceInvoiceTemps.Add(hdr);
            db.OSInvoiceInvoiceTempDtls.AddRange(dtls);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<(OSInvoiceInvoiceTemp, List<OSInvoiceInvoiceTempDtl>)>.Success((hdr, dtls));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<List<OSInvoiceInvoiceTemp>>> UpdateDmsMultiSignStatusAsync(List<DmsUpdSignStatusItem> items, string actor)
    {
        if (items == null || items.Count == 0)
            return Fail<List<OSInvoiceInvoiceTemp>>("ErridNTVAN.OS_Invoice_InvoiceTemp_UpdMultiSignStatus_Input_OS_Invoice_InvoiceTemptblNotFound", "Danh sách hóa đơn DMS cập nhật trạng thái ký không được trống.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var updated = new List<OSInvoiceInvoiceTemp>();
            var now = NowUtc();
            foreach (var it in items)
            {
                if (string.IsNullOrWhiteSpace(it.InvoiceCode))
                    return await FailTxAsync<List<OSInvoiceInvoiceTemp>>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_InvalidInvoiceCode", "Số tra cứu hóa đơn DMS không được trống.", 400);

                var ss = (it.SignStatus ?? "").Trim().ToUpperInvariant();
                if (ss is not ("PENDING" or "SUCCESS" or "FAILED"))
                    return await FailTxAsync<List<OSInvoiceInvoiceTemp>>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_SaveX_InvalidSignStatus", $"Trạng thái ký '{it.SignStatus}' không hợp lệ (chỉ nhận PENDING/SUCCESS/FAILED).", 400);

                var ic = it.InvoiceCode.Trim();
                var row = await db.OSInvoiceInvoiceTemps.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
                if (row == null)
                    return await FailTxAsync<List<OSInvoiceInvoiceTemp>>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn DMS '{ic}'.", 404);

                row.SignStatus = ss;
                if (it.DetailErr != null) row.DetailErr = it.DetailErr.Trim();
                if (it.FileBase64Pdf != null) row.FileBase64Pdf = it.FileBase64Pdf;
                if (ss == "SUCCESS")
                {
                    row.InvoiceStatus = "ISSUED";
                    row.SignDTimeUTC = now;
                    row.SignBy = actor;
                    row.IssuedDTimeUTC = now;
                    row.IssuedBy = actor;
                    if (string.IsNullOrWhiteSpace(row.InvoiceNo))
                        row.InvoiceNo = (1000000 + row.Id).ToString()[^7..];
                    var dtls = await db.OSInvoiceInvoiceTempDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
                    foreach (var d in dtls) d.InvoiceDtlStatus = "ISSUED";
                }
                else if (ss == "FAILED")
                {
                    row.InvoiceStatus = "PENDING";
                }
                row.LogLUDTimeUTC = now;
                row.LogLUBy = actor;
                updated.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<OSInvoiceInvoiceTemp>>.Success(updated);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<bool>> DeleteDmsInvoiceAsync(string invoiceCode)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<bool>("ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn DMS không được trống.", 400);
        var ic = invoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var row = await db.OSInvoiceInvoiceTemps.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
            if (row == null)
                return await FailTxAsync<bool>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn DMS '{ic}'.", 404);
            if (row.SignStatus == "SUCCESS")
                return await FailTxAsync<bool>(tx, "ErridNTVAN.OS_Invoice_InvoiceTemp_CheckDB_InvoiceStatusNotMatched", $"Hóa đơn DMS '{ic}' đã ký số thành công, không thể xóa.", 409);

            var dtls = await db.OSInvoiceInvoiceTempDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
            db.OSInvoiceInvoiceTempDtls.RemoveRange(dtls);
            db.OSInvoiceInvoiceTemps.Remove(row);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 9. Invoice_ImportExcel/Index ─────────────────────────────────────────
    public async Task<(List<MstInvoiceType> InvoiceTypes, List<InvoiceTempInvoice> TempInvoices, List<InvoiceImportExcel> Rows)>
        GetImportExcelIndexAsync(string? invoiceType, string? flagResult, string? keyword)
    {
        var invTypes = await db.MstInvoiceTypes.AsNoTracking().OrderBy(x => x.InvoiceType).ToListAsync();
        var tq = db.InvoiceTempInvoices.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(invoiceType))
        {
            var it = invoiceType.Trim();
            tq = tq.Where(x => x.InvoiceType == it);
        }
        var tempInvs = await tq.OrderBy(x => x.TInvoiceCode).AsNoTracking().ToListAsync();

        var rq = db.InvoiceImportExcels.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagResult))
        {
            var fr = flagResult.Trim();
            rq = rq.Where(x => x.FlagResult == fr);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            rq = rq.Where(x => EF.Functions.Like(x.InvoiceCode, pat, "\\")
                || EF.Functions.Like(x.CustomerNNTCode, pat, "\\")
                || (x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, pat, "\\"))
                || EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        var rows = await rq.OrderByDescending(x => x.Id).Take(100).AsNoTracking().ToListAsync();
        return (invTypes, tempInvs, rows);
    }

    public async Task<BizResult<List<InvoiceImportExcel>>> ValidateAndImportBatchAsync(ImportExcelBatchRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.TInvoiceCode))
            return Fail<List<InvoiceImportExcel>>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", "Phải chọn mẫu hóa đơn (TInvoiceCode).", 400);
        if (req.Rows == null || req.Rows.Count == 0)
            return Fail<List<InvoiceImportExcel>>("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceTblNotFound", "Danh sách dòng import Excel không được trống.", 400);

        var tCode = req.TInvoiceCode.Trim();
        var tmpl = await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.TInvoiceCode == tCode);
        if (tmpl == null)
            return Fail<List<InvoiceImportExcel>>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{tCode}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var customers = await db.MstCustomerNNTs.AsNoTracking().ToDictionaryAsync(c => c.CustomerNNTCode);
            var specs = await db.MstSpecs.AsNoTracking().ToDictionaryAsync(s => s.SpecCode);
            var saved = new List<InvoiceImportExcel>();

            for (var i = 0; i < req.Rows.Count; i++)
            {
                var r = req.Rows[i];
                var ic = (r.InvoiceCode ?? "").Trim();
                var cCode = (r.CustomerNNTCode ?? "").Trim();
                var sCode = (r.SpecCode ?? "").Trim();
                var flag = "1";
                var msg = "Hợp lệ — sẵn sàng phát hành";

                if (string.IsNullOrEmpty(ic) || string.IsNullOrEmpty(cCode) || string.IsNullOrEmpty(sCode) || r.Qty <= 0 || r.UnitPrice < 0)
                {
                    flag = "0";
                    msg = "Thiếu InvoiceCode/CustomerNNTCode/SpecCode hoặc Qty<=0.";
                }
                else if (req.CheckCustomer && !customers.ContainsKey(cCode))
                {
                    flag = "2";
                    msg = $"Không tìm thấy khách hàng '{cCode}' trong danh mục.";
                }
                else if (await db.InvoiceImportExcels.AnyAsync(x => x.InvoiceCode == ic) || await db.InvoiceInvoices.AnyAsync(x => x.InvoiceCode == ic))
                {
                    flag = "2";
                    msg = $"Số tra cứu '{ic}' đã tồn tại.";
                }

                customers.TryGetValue(cCode, out var cust);
                specs.TryGetValue(sCode, out var spec);
                var valInv = Math.Round(r.Qty * r.UnitPrice, 2);
                var valTax = Math.Round(valInv * r.VATRate / 100m, 2);

                var row = new InvoiceImportExcel
                {
                    InvoiceCode = string.IsNullOrEmpty(ic) ? $"IMP-ERR-{i + 1}-{Guid.NewGuid().ToString("N")[..4]}" : ic,
                    FormNo = tmpl.FormNo,
                    Sign = tmpl.Sign,
                    InvoiceStatus = "PENDING",
                    Idx = i + 1,
                    InvoiceDateUTC = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    CustomerNNTCode = cCode,
                    CustomerNNTName = r.CustomerNNTName ?? cust?.CustomerNNTName ?? cCode,
                    CustomerMST = r.CustomerMST ?? cust?.CustomerMST,
                    EmailSend = r.EmailSend ?? cust?.ContactEmail,
                    SpecCode = sCode,
                    SpecName = r.SpecName ?? spec?.SpecName ?? sCode,
                    VATRate = r.VATRate,
                    VATRateCode = $"VAT{(int)r.VATRate}",
                    UnitPrice = r.UnitPrice,
                    Qty = r.Qty,
                    ValInvoice = valInv,
                    ValTax = valTax,
                    Remark = r.Remark,
                    FlagResult = flag,
                    ImportResult = msg
                };
                db.InvoiceImportExcels.Add(row);
                saved.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<InvoiceImportExcel>>.Success(saved);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<List<InvoiceInvoice>>> CommitValidImportRowsAsync(string tInvoiceCode, string actor)
    {
        if (string.IsNullOrWhiteSpace(tInvoiceCode))
            return Fail<List<InvoiceInvoice>>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", "Phải chọn mẫu hóa đơn (TInvoiceCode).", 400);

        var tCode = tInvoiceCode.Trim();
        var tmpl = await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.TInvoiceCode == tCode);
        if (tmpl == null)
            return Fail<List<InvoiceInvoice>>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{tCode}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var validRows = await db.InvoiceImportExcels.Where(x => x.FlagResult == "1" && x.InvoiceStatus != "COMMITTED").ToListAsync();
            if (validRows.Count == 0)
                return await FailTxAsync<List<InvoiceInvoice>>(tx, "ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceTblNotFound", "Không có dòng hợp lệ (FlagResult=1) chưa kết chuyển.", 400);

            var created = new List<InvoiceInvoice>();
            var now = NowUtc();
            foreach (var r in validRows)
            {
                if (await db.InvoiceInvoices.AnyAsync(x => x.InvoiceCode == r.InvoiceCode))
                {
                    r.FlagResult = "2";
                    r.ImportResult = $"Số tra cứu '{r.InvoiceCode}' đã tồn tại trong Invoice_Invoice.";
                    continue;
                }
                var inv = new InvoiceInvoice
                {
                    InvoiceCode = r.InvoiceCode,
                    MST = tmpl.MST,
                    NetworkID = tmpl.NetworkID ?? "NET001",
                    FormNo = tmpl.FormNo,
                    Sign = tmpl.Sign,
                    TInvoiceCode = tmpl.TInvoiceCode,
                    SourceInvoiceCode = "INVOICEROOT",
                    PaymentMethodCode = r.PaymentMethodCode ?? "TM/CK",
                    InvoiceDateUTC = r.InvoiceDateUTC ?? DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    CustomerNNTCode = r.CustomerNNTCode,
                    CustomerNNTName = r.CustomerNNTName,
                    CustomerMST = r.CustomerMST,
                    CustomerNNTBuyerName = r.CustomerNNTBuyerName,
                    EmailSend = r.EmailSend,
                    TotalValInvoice = r.ValInvoice,
                    TotalValVAT = r.ValTax,
                    TotalValPmt = r.ValInvoice + r.ValTax,
                    InvoiceStatus = "PENDING",
                    CreateDTimeUTC = now,
                    CreateBy = actor,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor,
                    Remark = r.Remark
                };
                var dtl = new InvoiceInvoiceDtl
                {
                    InvoiceCode = r.InvoiceCode,
                    Idx = 1,
                    NetworkID = inv.NetworkID,
                    SpecCode = r.SpecCode,
                    SpecName = r.SpecName,
                    VATRateCode = r.VATRateCode,
                    VATRate = r.VATRate,
                    UnitCode = r.UnitCode,
                    UnitName = r.UnitName,
                    UnitPrice = r.UnitPrice,
                    Qty = r.Qty,
                    ValInvoice = r.ValInvoice,
                    ValTax = r.ValTax,
                    InvoiceDtlStatus = "ACTIVE",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InvoiceInvoices.Add(inv);
                db.InvoiceInvoiceDtls.Add(dtl);
                r.InvoiceStatus = "COMMITTED";
                r.ImportResult = "Đã đẩy sang Invoice_Invoice (PENDING)";
                created.Add(inv);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<InvoiceInvoice>>.Success(created);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 10. Invoice_Invoice/Index ────────────────────────────────────────────
    public async Task<(List<InvoiceInvoice> Items, int Total, List<MstNNT> NNTs)> SearchInvoicesFullAsync(InvoiceIndexSearchFilter filter)
    {
        var page = Math.Max(0, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var q = db.InvoiceInvoices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.MST)) { var v = filter.MST.Trim(); q = q.Where(x => x.MST == v); }
        if (!string.IsNullOrWhiteSpace(filter.FormNo)) { var v = filter.FormNo.Trim(); q = q.Where(x => x.FormNo == v); }
        if (!string.IsNullOrWhiteSpace(filter.Sign)) { var v = filter.Sign.Trim(); q = q.Where(x => x.Sign == v); }
        if (!string.IsNullOrWhiteSpace(filter.InvoiceNo)) { var v = filter.InvoiceNo.Trim(); q = q.Where(x => x.InvoiceNo == v); }
        if (!string.IsNullOrWhiteSpace(filter.InvoiceCode)) { var v = filter.InvoiceCode.Trim(); q = q.Where(x => x.InvoiceCode == v); }
        if (!string.IsNullOrWhiteSpace(filter.CustomerMST)) { var v = filter.CustomerMST.Trim(); q = q.Where(x => x.CustomerMST == v); }
        if (!string.IsNullOrWhiteSpace(filter.SourceInvoiceCode)) { var v = filter.SourceInvoiceCode.Trim(); q = q.Where(x => x.SourceInvoiceCode == v); }
        if (!string.IsNullOrWhiteSpace(filter.InvoiceStatus)) { var v = filter.InvoiceStatus.Trim(); q = q.Where(x => x.InvoiceStatus == v); }
        if (filter.IsProvide)
            q = q.Where(x => x.InvoiceStatus == "PENDING" && string.IsNullOrEmpty(x.InvoiceNo));
        if (filter.IsSign)
            q = q.Where(x => x.InvoiceStatus == "PENDING" && !string.IsNullOrEmpty(x.InvoiceNo));

        if (!string.IsNullOrWhiteSpace(filter.CustomerNNTName))
        {
            var pat = $"%{EscapeLike(filter.CustomerNNTName.Trim())}%";
            q = q.Where(x => x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(filter.CustomerNNTBuyerName))
        {
            var pat = $"%{EscapeLike(filter.CustomerNNTBuyerName.Trim())}%";
            q = q.Where(x => x.CustomerNNTBuyerName != null && EF.Functions.Like(x.CustomerNNTBuyerName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(filter.FromDate))
        {
            var fd = filter.FromDate.Trim();
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(filter.ToDate))
        {
            var td = filter.ToDate.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, td) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(filter.NgayHDFrom))
        {
            var hdFrom = filter.NgayHDFrom.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, hdFrom) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(filter.NgayHDTo))
        {
            var hdTo = filter.NgayHDTo.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, hdTo) <= 0);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        var nnts = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        return (items, total, nnts);
    }

    private async Task AllocateNumberInternalAsync(InvoiceInvoice inv, string now, string actor)
    {
        var tmpl = !string.IsNullOrWhiteSpace(inv.TInvoiceCode)
            ? await db.InvoiceTempInvoices.FirstOrDefaultAsync(t => t.TInvoiceCode == inv.TInvoiceCode)
            : await db.InvoiceTempInvoices.FirstOrDefaultAsync(t => t.MST == inv.MST && t.FormNo == inv.FormNo && t.Sign == inv.Sign);

        var existingNos = await db.InvoiceInvoices.AsNoTracking()
            .Where(x => x.FormNo == inv.FormNo && x.Sign == inv.Sign && x.InvoiceNo != null)
            .Select(x => x.InvoiceNo!)
            .ToListAsync();
        var maxExisting = existingNos.Select(s => int.TryParse(s, out var n) ? n : 0).DefaultIfEmpty(0).Max();
        var startNo = (tmpl != null && int.TryParse(tmpl.StartInvoiceNo, out var sn) && sn > 0) ? sn : 1;
        var nextFromTmpl = tmpl != null ? startNo + (int)tmpl.QtyUsed : 1;
        var nextNo = Math.Max(maxExisting + 1, nextFromTmpl);

        inv.InvoiceNo = nextNo.ToString("D7");
        inv.InvoiceNoDTimeUTC = now;
        inv.InvoiceNoBy = actor;

        if (tmpl != null)
        {
            tmpl.QtyUsed += 1m;
            tmpl.LastInvoiceNo = inv.InvoiceNo;
            tmpl.LastInvoiceDateUTC = inv.InvoiceDateUTC ?? now[..10];
            tmpl.LogLUDTimeUTC = now;
            tmpl.LogLUBy = actor;
        }
        var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(l => l.MST == inv.MST);
        if (lic != null)
        {
            lic.TotalQtyUsed += 1m;
            lic.LogLUDTimeUTC = now;
            lic.LogLUBy = actor;
        }
    }

    public async Task<BizResult<InvoiceInvoice>> AllocateInvoiceNoAsync(string invoiceCode, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn không được trống.", 400);

        var ic = invoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
            if (inv == null)
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);
            if (inv.InvoiceStatus is not ("PENDING" or "DRAFT"))
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_CheckDB_CheckDB_InvoiceStatusNotMatched", $"Chỉ được cấp số cho hóa đơn PENDING/DRAFT (hiện tại '{inv.InvoiceStatus}').", 409);
            if (!string.IsNullOrWhiteSpace(inv.InvoiceNo))
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_AllocatedInv_NotAllowAllocatedInv", $"Hóa đơn '{ic}' đã được cấp số '{inv.InvoiceNo}'.", 409);

            var now = NowUtc();
            await AllocateNumberInternalAsync(inv, now, actor);
            inv.InvoiceStatus = "PENDING";
            inv.LogLUDTimeUTC = now;
            inv.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceInvoice>.Success(inv);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvoiceInvoice>> SignAndIssueInvoiceAsync(string invoiceCode, bool sendMail, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn không được trống.", 400);

        var ic = invoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
            if (inv == null)
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);
            if (inv.InvoiceStatus is not ("PENDING" or "APPROVED"))
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_CheckDB_CheckDB_InvoiceStatusNotMatched", $"Chỉ được ký phát hành hóa đơn PENDING/APPROVED (hiện tại '{inv.InvoiceStatus}').", 409);

            var dtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
            if (dtls.Count == 0)
                return await FailTxAsync<InvoiceInvoice>(tx, "ErridNTVAN.Invoice_Invoice_Issued_InvoiceDtlNotFound", $"Hóa đơn '{ic}' không có chi tiết hàng hóa.", 400);

            var now = NowUtc();
            if (string.IsNullOrWhiteSpace(inv.InvoiceNo))
                await AllocateNumberInternalAsync(inv, now, actor);

            inv.InvoiceStatus = "ISSUED";
            inv.SignDTimeUTC = now;
            inv.SignBy = actor;
            inv.SignedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            inv.ApprDTimeUTC ??= now;
            inv.ApprBy ??= actor;
            inv.IssuedDTimeUTC = now;
            inv.IssuedBy = actor;
            if (sendMail)
            {
                inv.SendEmailDTimeUTC = now;
                inv.SendEmailBy = actor;
            }
            inv.LogLUDTimeUTC = now;
            inv.LogLUBy = actor;

            foreach (var d in dtls) d.InvoiceDtlStatus = "ISSUED";
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceInvoice>.Success(inv);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvoiceInvoice>> SendInvoiceMailAsync(string invoiceCode, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn không được trống.", 400);

        var ic = invoiceCode.Trim();
        var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
        if (inv == null)
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);
        if (inv.InvoiceStatus != "ISSUED")
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_CheckDB_InvoiceStatusNotMatched", "Chỉ được gửi email cho hóa đơn đã phát hành (ISSUED).", 409);

        inv.SendEmailDTimeUTC = NowUtc();
        inv.SendEmailBy = actor;
        inv.LogLUDTimeUTC = NowUtc();
        inv.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvoiceInvoice>.Success(inv);
    }

    public async Task<BizResult<InvoiceInvoice>> CancelInvoiceAsync(string invoiceCode, string? reason, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn không được trống.", 400);

        var ic = invoiceCode.Trim();
        var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
        if (inv == null)
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);
        if (inv.InvoiceStatus is not ("PENDING" or "APPROVED"))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_CheckDB_InvoiceStatusNotMatched", $"Chỉ được hủy hóa đơn PENDING/APPROVED (hiện tại '{inv.InvoiceStatus}').", 409);
        if (inv.InvoiceStatus == "PENDING" && string.IsNullOrWhiteSpace(inv.InvoiceNo))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_Cancel_InvoiceNoIsNotNull", $"Hóa đơn PENDING '{ic}' chưa được cấp số hóa đơn nên không thể hủy.", 400);

        var now = NowUtc();
        inv.InvoiceStatus = "CANCELED";
        inv.CancelDTimeUTC = now;
        inv.CancelBy = actor;
        if (!string.IsNullOrWhiteSpace(reason)) inv.DeleteReason = reason.Trim();
        inv.LogLUDTimeUTC = now;
        inv.LogLUBy = actor;

        var dtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
        foreach (var d in dtls)
        {
            d.InvoiceDtlStatus = "CANCELED";
            d.LogLUDTimeUTC = now;
            d.LogLUBy = actor;
        }
        await db.SaveChangesAsync();
        return BizResult<InvoiceInvoice>.Success(inv);
    }

    public async Task<BizResult<InvoiceInvoice>> SoftDeleteInvoiceAsync(string invoiceCode, string? reason, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Số tra cứu hóa đơn không được trống.", 400);

        var ic = invoiceCode.Trim();
        var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
        if (inv == null)
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);

        var now = NowUtc();
        var dtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
        if (inv.InvoiceStatus == "ISSUED")
        {
            inv.InvoiceStatus = "DELETED";
            inv.DeleteDTimeUTC = now;
            inv.DeleteBy = actor;
            if (!string.IsNullOrWhiteSpace(reason)) inv.DeleteReason = reason.Trim();
            inv.LogLUDTimeUTC = now;
            inv.LogLUBy = actor;
            foreach (var d in dtls)
            {
                d.InvoiceDtlStatus = "DELETED";
                d.LogLUDTimeUTC = now;
                d.LogLUBy = actor;
            }
            await db.SaveChangesAsync();
            return BizResult<InvoiceInvoice>.Success(inv);
        }

        if (inv.InvoiceStatus == "PENDING" && string.IsNullOrWhiteSpace(inv.InvoiceNo))
        {
            db.InvoiceInvoiceDtls.RemoveRange(dtls);
            db.InvoiceInvoices.Remove(inv);
            await db.SaveChangesAsync();
            inv.InvoiceStatus = "DELETED";
            inv.DeleteDTimeUTC = now;
            inv.DeleteBy = actor;
            if (!string.IsNullOrWhiteSpace(reason)) inv.DeleteReason = reason.Trim();
            return BizResult<InvoiceInvoice>.Success(inv);
        }

        return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_SaveX_StatusNotMatched", $"Không thể xóa hóa đơn trạng thái '{inv.InvoiceStatus}' (chỉ xóa ISSUED hoặc PENDING chưa cấp số).", 409);
    }

    // ── 11. Invoice_TempInvoice/Index ────────────────────────────────────────
    public async Task<(List<InvoiceTempInvoice> Items, int Total, TempInvoiceLicenseSummary Summary, List<MstNNT> NNTs, List<MstInvoiceType> InvoiceTypes)>
        SearchTempInvoicesIndexAsync(string? mst, string? invoiceType, string? formNo, string? sign, string? tInvoiceName, string? tInvoiceStatus, bool isRelease, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceTempInvoices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(mst)) { var v = mst.Trim(); q = q.Where(x => x.MST == v); }
        if (!string.IsNullOrWhiteSpace(invoiceType)) { var v = invoiceType.Trim(); q = q.Where(x => x.InvoiceType == v); }
        if (!string.IsNullOrWhiteSpace(formNo)) { var v = formNo.Trim(); q = q.Where(x => x.FormNo == v); }
        if (!string.IsNullOrWhiteSpace(sign)) { var v = sign.Trim(); q = q.Where(x => x.Sign == v); }
        if (isRelease)
            q = q.Where(x => x.TInvoiceStatus == "PENDING");
        else if (!string.IsNullOrWhiteSpace(tInvoiceStatus))
        {
            var v = tInvoiceStatus.Trim();
            q = q.Where(x => x.TInvoiceStatus == v);
        }
        if (!string.IsNullOrWhiteSpace(tInvoiceName))
        {
            var pat = $"%{EscapeLike(tInvoiceName.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.TInvoiceName, pat, "\\") || EF.Functions.Like(x.TInvoiceCode, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        // Tránh SumAsync trên decimal SQLite — nạp vào bộ nhớ
        var licQuery = db.InvoiceLicenses.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst)) { var m = mst.Trim(); licQuery = licQuery.Where(l => l.MST == m); }
        var lics = await licQuery.ToListAsync();
        var summary = new TempInvoiceLicenseSummary
        {
            TotalQty = lics.Sum(l => l.TotalQty),
            TotalQtyUsed = lics.Sum(l => l.TotalQtyUsed),
            TotalQtyIssued = lics.Sum(l => l.TotalQtyIssued)
        };

        var nnts = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        var invTypes = await db.MstInvoiceTypes.AsNoTracking().OrderBy(t => t.InvoiceType).ToListAsync();
        return (items, total, summary, nnts, invTypes);
    }

    public async Task<BizResult<InvoiceTempInvoice>> IssueTempInvoiceAsync(string tInvoiceCode, string actor)
    {
        if (string.IsNullOrWhiteSpace(tInvoiceCode))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", "Mã mẫu hóa đơn không được trống.", 400);

        var tc = tInvoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var row = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.TInvoiceCode == tc);
            if (row == null)
                return await FailTxAsync<InvoiceTempInvoice>(tx, "ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{tc}'.", 404);
            if (row.TInvoiceStatus != "PENDING")
                return await FailTxAsync<InvoiceTempInvoice>(tx, "ErridNTVAN.Invoice_TempInvoice_CheckDB_StatusNotMatched", $"Mẫu '{tc}' phải ở trạng thái PENDING để phát hành.", 409);

            if (!int.TryParse(row.StartInvoiceNo, out var startNo) || !int.TryParse(row.EndInvoiceNo, out var endNo) || startNo <= 0 || endNo <= 0 || endNo < startNo)
                return await FailTxAsync<InvoiceTempInvoice>(tx, "ErridNTVAN.Invoice_TempInvoice_IssuedX_InvalidEndInvoiceNoAndStatrInvoiceNo", $"Dải số hóa đơn ({row.StartInvoiceNo} - {row.EndInvoiceNo}) không hợp lệ.", 400);

            var now = NowUtc();
            row.TInvoiceStatus = "ISSUED";
            row.IssuedDTimeUTC = now;
            row.Issuedby = actor;
            row.LogLUDTimeUTC = now;
            row.LogLUBy = actor;

            var rangeCount = endNo - startNo + 1;
            var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(l => l.MST == row.MST);
            if (lic != null) lic.TotalQtyIssued += rangeCount;

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceTempInvoice>.Success(row);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvoiceTempInvoice>> DeactivateTempInvoiceAsync(string tInvoiceCode, string actor)
    {
        if (string.IsNullOrWhiteSpace(tInvoiceCode))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", "Mã mẫu hóa đơn không được trống.", 400);

        var tc = tInvoiceCode.Trim();
        var row = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.TInvoiceCode == tc);
        if (row == null)
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{tc}'.", 404);
        if (row.TInvoiceStatus != "ISSUED")
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_StatusNotMatched", "Chỉ được ngừng sử dụng mẫu hóa đơn đang ISSUED.", 409);

        var now = NowUtc();
        row.TInvoiceStatus = "INACTIVE";
        row.FlagActive = "0";
        row.InActiveDTimeUTC = now;
        row.InActiveBy = actor;
        row.LogLUDTimeUTC = now;
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempInvoice>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteTempInvoiceAsync(string tInvoiceCode)
    {
        if (string.IsNullOrWhiteSpace(tInvoiceCode))
            return Fail<bool>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", "Mã mẫu hóa đơn không được trống.", 400);

        var tc = tInvoiceCode.Trim();
        var row = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.TInvoiceCode == tc);
        if (row == null)
            return Fail<bool>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{tc}'.", 404);
        if (row.TInvoiceStatus != "PENDING")
            return Fail<bool>("ErridNTVAN.Invoice_TempInvoice_SaveX_StatusNotMatched", $"Chỉ được xóa mẫu hóa đơn PENDING (hiện tại '{row.TInvoiceStatus}').", 409);

        db.InvoiceTempInvoices.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 12. InvoiceTempGroup/Index ───────────────────────────────────────────
    public async Task<(List<InvoiceTempGroup> Items, int Total)> SearchTempGroupsIndexAsync(
        string? mst, string? vatType, string? flagActive, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceTempGroups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(mst)) { var v = mst.Trim(); q = q.Where(x => x.MST == v); }
        if (!string.IsNullOrWhiteSpace(vatType)) { var v = vatType.Trim(); q = q.Where(x => x.VATType == v); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var v = flagActive.Trim(); q = q.Where(x => x.FlagActive == v); }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceTGroupCode, pat, "\\") || EF.Functions.Like(x.InvoiceTGroupName, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InvoiceTGroupCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }
}
