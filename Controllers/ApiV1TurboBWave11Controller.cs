using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình cuối cùng MiniStamp Turbo-B Wave 11 FINAL-B.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w11")]
[Produces("application/json")]
public class ApiV1TurboBWave11Controller(ITurboBWave11Service w11, ITurboBWave6Service w6, ITurboBWave5Service w5) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode switch
        {
            404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
            409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
            _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
        };
    }

    private static object ProjectSysGroup(SysGroup g) => new
    {
        g.Id, g.GroupCode, g.GroupName, g.MST, g.FlagActive, g.LogLUDTimeUTC, g.LogLUBy
    };

    private static object ProjectSysUser(SysUser u) => new
    {
        u.Id, u.UserCode, u.NetworkID, u.UserName, u.PhoneNo, u.EMail, u.MST,
        u.OrganCode, u.DepartmentCode, u.Position, u.CustomerCodeSys, u.CustomerCode, u.CustomerName,
        u.Avatar, u.ACAvatar, u.FlagDLAdmin, u.FlagSysAdmin, u.FlagNNTAdmin, u.OrgID, u.FlagActive,
        u.ACId, u.ACEmail, u.ACLanguage, u.ACName, u.ACPhone, u.ACTimeZone, u.LogLUDTimeUTC, u.LogLUBy
    };

    private static object ProjectRptSvGroup(RptSvSysGroup g) => new
    {
        g.Id, g.GroupCode, g.GroupName, g.FlagActive, g.LogLUDTimeUTC, g.LogLUBy
    };

    private static object ProjectRptSvUser(RptSvSysUser u) => new
    {
        u.Id, u.UserCode, u.NetworkID, u.DLCode, u.UserName, u.PhoneNo, u.UserID,
        u.md_DLBUCode, u.md_DLBUPattern, u.FlagSysAdmin, u.FlagActive, u.LogLUDTimeUTC, u.LogLUBy
    };

    private static object ProjectDmsInvoice(OSInvoiceInvoiceTemp x) => new
    {
        x.Id, x.InvoiceCode, x.MST, x.NetworkID, x.RefNo, x.FormNo, x.Sign, x.SourceInvoiceCode,
        x.InvoiceAdjType, x.PaymentMethodCode, x.InvoiceType2, x.InvoiceDateUTC,
        x.CustomerNNTCode, x.CustomerNNTName, x.CustomerMST, x.CustomerNNTBuyerName,
        x.TInvoiceCode, x.InvoiceNo, x.TotalValInvoice, x.TotalValVAT, x.TotalValPmt,
        x.InvoiceStatus, x.SignStatus, x.OS_DMS_RefNo, x.OS_DMS_RefID,
        x.SignDTimeUTC, x.SignBy, x.IssuedDTimeUTC, x.IssuedBy, x.DetailErr,
        x.CreateDTimeUTC, x.CreateBy, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectInvoice(InvoiceInvoice x) => new
    {
        x.Id, x.InvoiceCode, x.MST, x.NetworkID, x.FormNo, x.Sign, x.InvoiceNo,
        x.SourceInvoiceCode, x.PaymentMethodCode, x.InvoiceDateUTC,
        x.CustomerNNTCode, x.CustomerNNTName, x.CustomerMST, x.CustomerNNTBuyerName,
        x.TInvoiceCode, x.TotalValInvoice, x.TotalValVAT, x.TotalValPmt,
        x.InvoiceStatus, x.FlagChange, x.InvoiceNoDTimeUTC, x.InvoiceNoBy,
        x.SignDTimeUTC, x.SignBy, x.IssuedDTimeUTC, x.IssuedBy,
        x.SendEmailDTimeUTC, x.SendEmailBy, x.CancelDTimeUTC, x.CancelBy,
        x.DeleteDTimeUTC, x.DeleteBy, x.DeleteReason, x.CreateDTimeUTC, x.CreateBy
    };

    private static object ProjectTempInvoice(InvoiceTempInvoice x) => new
    {
        x.Id, x.TInvoiceCode, x.NetworkID, x.MST, x.PaymentMethodCode, x.InvoiceType,
        x.TInvoiceName, x.FormNo, x.Sign, x.EffDateStart, x.EffDateEnd,
        x.StartInvoiceNo, x.EndInvoiceNo, x.QtyUsed, x.LastInvoiceNo, x.LastInvoiceDateUTC, x.TInvoiceStatus, x.FlagActive,
        x.IssuedDTimeUTC, x.Issuedby, x.InActiveDTimeUTC, x.InActiveBy,
        x.CreateDTimeUTC, x.CreateBy, x.LogLUDTimeUTC, x.LogLUBy
    };

    // ── 1. Sys_Access ────────────────────────────────────────────────────────
    [HttpGet("sys-access")]
    public async Task<IActionResult> GetSysAccess([FromQuery] string? objectCode, [FromQuery] string? keyword)
    {
        var (menus, accesses, groups) = await w11.GetSysAccessIndexAsync(keyword, objectCode);
        return Ok(new
        {
            menus = menus.Select(m => new { m.ObjectCode, m.ObjectName, m.ServiceCode, m.FlagActive }),
            accesses = accesses.Select(a => new { a.GroupCode, a.ObjectCode, a.so_ObjectType, a.LogLUDTimeUTC }),
            groups = groups.Select(ProjectSysGroup)
        });
    }

    // ── 2. Sys_Group ─────────────────────────────────────────────────────────
    [HttpGet("sys-groups")]
    public async Task<IActionResult> SearchSysGroups(
        [FromQuery] string? groupCode, [FromQuery] string? keyword, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchSysGroupsAsync(groupCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSysGroup) });
    }

    [HttpPost("sys-groups")]
    public async Task<IActionResult> CreateSysGroup([FromBody] SysGroup input)
        => FromBiz(await w5.CreateGroupAsync(input, User?.Identity?.Name ?? "api"), ProjectSysGroup);

    [HttpDelete("sys-groups/{groupCode}")]
    public async Task<IActionResult> DeleteSysGroup(string groupCode)
        => FromBiz(await w11.DeleteSysGroupAsync(groupCode), _ => new { deleted = true, groupCode });

    // ── 3. Sys_User ──────────────────────────────────────────────────────────
    [HttpGet("sys-users")]
    public async Task<IActionResult> SearchSysUsers(
        [FromQuery] string? userCode, [FromQuery] string? keyword, [FromQuery] string? flagActive,
        [FromQuery] string? flagSysAdmin, [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchSysUsersAsync(userCode, keyword, flagActive, flagSysAdmin, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSysUser) });
    }

    [HttpGet("sys-users/{userCode}")]
    public async Task<IActionResult> GetSysUser(string userCode)
        => FromBiz(await w11.GetSysUserAsync(userCode), ProjectSysUser);

    [HttpPost("sys-users")]
    public async Task<IActionResult> CreateSysUser([FromBody] SysUserCreateRequest req)
        => FromBiz(await w11.CreateSysUserAsync(req, User?.Identity?.Name ?? "api"), ProjectSysUser);

    [HttpPut("sys-users/{userCode}")]
    public async Task<IActionResult> UpdateSysUser(string userCode, [FromBody] SysUserPatchW11 patch)
        => FromBiz(await w11.UpdateSysUserAsync(userCode, patch, User?.Identity?.Name ?? "api"), ProjectSysUser);

    [HttpDelete("sys-users/{userCode}")]
    public async Task<IActionResult> DeleteSysUser(string userCode)
        => FromBiz(await w11.DeleteSysUserAsync(userCode), _ => new { deleted = true, userCode });

    // ── 4. RptSv_Sys_Access ──────────────────────────────────────────────────
    [HttpGet("rptsv-sys-access")]
    public async Task<IActionResult> GetRptSvAccess([FromQuery] string? objectCode, [FromQuery] string? keyword)
    {
        var (menus, accesses, groups, funcs, selectedFuncs) = await w11.GetRptSvAccessIndexAsync(keyword, objectCode);
        return Ok(new
        {
            menus = menus.Select(m => new { m.ObjectCode, m.ObjectName, m.ServiceCode, m.FlagActive }),
            accesses = accesses.Select(a => new { a.GroupCode, a.ObjectCode, a.so_ObjectType, a.LogLUDTimeUTC }),
            groups = groups.Select(ProjectRptSvGroup),
            funcs = funcs.Select(f => new { f.ObjectCode, f.ObjectName, f.FlagActive }),
            selectedFuncCodes = selectedFuncs
        });
    }

    [HttpPost("rptsv-sys-access/groups")]
    public async Task<IActionResult> SaveRptSvAccessGroups([FromBody] RptSvSaveObjectGroupsRequest req)
        => FromBiz(await w11.SaveRptSvAccessGroupsAsync(req, User?.Identity?.Name ?? "api"),
            list => new { count = list.Count, items = list.Select(a => new { a.GroupCode, a.ObjectCode }) });

    [HttpPost("rptsv-sys-access/funcs")]
    public async Task<IActionResult> SaveRptSvMenuFunctions([FromBody] RptSvSaveMenuFunctionsRequest req)
        => FromBiz(await w11.SaveRptSvMenuFunctionsAsync(req, User?.Identity?.Name ?? "api"),
            list => new { count = list.Count, funcCodes = list });

    // ── 5 & 6. RptSv_Sys_Group & RptSv_Sys_GroupOnlyAssign ───────────────────
    [HttpGet("rptsv-sys-groups")]
    public async Task<IActionResult> SearchRptSvGroups(
        [FromQuery] string? groupCode, [FromQuery] string? keyword, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchRptSvGroupsAsync(groupCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectRptSvGroup) });
    }

    [HttpGet("rptsv-sys-groups/{groupCode}")]
    public async Task<IActionResult> GetRptSvGroup(string groupCode)
        => FromBiz(await w11.GetRptSvGroupAsync(groupCode), ProjectRptSvGroup);

    [HttpPost("rptsv-sys-groups")]
    public async Task<IActionResult> CreateRptSvGroup([FromBody] RptSvSysGroup input)
        => FromBiz(await w11.CreateRptSvGroupAsync(input, User?.Identity?.Name ?? "api"), ProjectRptSvGroup);

    [HttpPut("rptsv-sys-groups/{groupCode}")]
    public async Task<IActionResult> UpdateRptSvGroup(string groupCode, [FromBody] RptSvSysGroupPatch patch)
        => FromBiz(await w11.UpdateRptSvGroupAsync(groupCode, patch, User?.Identity?.Name ?? "api"), ProjectRptSvGroup);

    [HttpDelete("rptsv-sys-groups/{groupCode}")]
    public async Task<IActionResult> DeleteRptSvGroup(string groupCode)
        => FromBiz(await w11.DeleteRptSvGroupAsync(groupCode), _ => new { deleted = true, groupCode });

    [HttpPost("rptsv-sys-groups/objects")]
    public async Task<IActionResult> SaveRptSvGroupObjects([FromBody] RptSvSaveGroupObjectsRequest req)
        => FromBiz(await w11.SaveRptSvGroupObjectsAsync(req, User?.Identity?.Name ?? "api"),
            list => new { count = list.Count, objectCodes = list.Select(x => x.ObjectCode) });

    [HttpPost("rptsv-sys-groups/users")]
    public async Task<IActionResult> SaveRptSvGroupUsers([FromBody] RptSvSaveGroupUsersRequest req)
        => FromBiz(await w11.SaveRptSvGroupUsersAsync(req, User?.Identity?.Name ?? "api"),
            list => new { count = list.Count, userCodes = list.Select(x => x.UserCode) });

    // ── 7. RptSv_Sys_User ────────────────────────────────────────────────────
    [HttpGet("rptsv-sys-users")]
    public async Task<IActionResult> SearchRptSvUsers(
        [FromQuery] string? userCode, [FromQuery] string? dlCode, [FromQuery] string? keyword,
        [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchRptSvUsersAsync(userCode, dlCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectRptSvUser) });
    }

    [HttpGet("rptsv-sys-users/{userCode}")]
    public async Task<IActionResult> GetRptSvUser(string userCode)
        => FromBiz(await w11.GetRptSvUserAsync(userCode), ProjectRptSvUser);

    [HttpPost("rptsv-sys-users")]
    public async Task<IActionResult> CreateRptSvUser([FromBody] RptSvSysUserCreateRequest req)
        => FromBiz(await w11.CreateRptSvUserAsync(req, User?.Identity?.Name ?? "api"), ProjectRptSvUser);

    [HttpPut("rptsv-sys-users/{userCode}")]
    public async Task<IActionResult> UpdateRptSvUser(string userCode, [FromBody] RptSvSysUserPatch patch)
        => FromBiz(await w11.UpdateRptSvUserAsync(userCode, patch, User?.Identity?.Name ?? "api"), ProjectRptSvUser);

    [HttpPost("rptsv-sys-users/change-password")]
    public async Task<IActionResult> ChangeRptSvPassword([FromBody] RptSvChangePasswordRequest req)
        => FromBiz(await w11.ChangeRptSvPasswordAsync(req, User?.Identity?.Name ?? "api"), ProjectRptSvUser);

    [HttpDelete("rptsv-sys-users/{userCode}")]
    public async Task<IActionResult> DeleteRptSvUser(string userCode)
        => FromBiz(await w11.DeleteRptSvUserAsync(userCode), _ => new { deleted = true, userCode });

    // ── 8. DMS_Invoice ───────────────────────────────────────────────────────
    [HttpGet("dms-invoices")]
    public async Task<IActionResult> SearchDmsInvoices(
        [FromQuery] string? osDmsRefId, [FromQuery] string? networkId, [FromQuery] string? mst,
        [FromQuery] string? signStatus, [FromQuery] string? keyword,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchDmsInvoicesAsync(osDmsRefId, networkId, mst, signStatus, keyword, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectDmsInvoice) });
    }

    [HttpGet("dms-invoices/{invoiceCode}")]
    public async Task<IActionResult> GetDmsInvoice(string invoiceCode)
        => FromBiz(await w11.GetDmsInvoiceAsync(invoiceCode), x => new
        {
            header = ProjectDmsInvoice(x.Header),
            details = x.Details.Select(d => new
            {
                d.Idx, d.SpecCode, d.SpecName, d.VATRateCode, d.VATRate, d.UnitCode, d.UnitName,
                d.UnitPrice, d.Qty, d.ValInvoice, d.ValTax, d.InvoiceDtlStatus
            })
        });

    [HttpPost("dms-invoices")]
    public async Task<IActionResult> CreateDmsInvoice([FromBody] DmsInvoiceCreateRequest req)
        => FromBiz(await w11.CreateDmsInvoiceAsync(req, User?.Identity?.Name ?? "api"), x => new
        {
            header = ProjectDmsInvoice(x.Header),
            detailCount = x.Details.Count
        });

    [HttpPost("dms-invoices/sign-status")]
    public async Task<IActionResult> UpdateDmsSignStatus([FromBody] List<DmsUpdSignStatusItem> items)
        => FromBiz(await w11.UpdateDmsMultiSignStatusAsync(items, User?.Identity?.Name ?? "api"),
            list => new { count = list.Count, items = list.Select(ProjectDmsInvoice) });

    [HttpDelete("dms-invoices/{invoiceCode}")]
    public async Task<IActionResult> DeleteDmsInvoice(string invoiceCode)
        => FromBiz(await w11.DeleteDmsInvoiceAsync(invoiceCode), _ => new { deleted = true, invoiceCode });

    // ── 9. Invoice_ImportExcel ───────────────────────────────────────────────
    [HttpGet("import-excel")]
    public async Task<IActionResult> GetImportExcel([FromQuery] string? invoiceType, [FromQuery] string? flagResult, [FromQuery] string? keyword)
    {
        var (invTypes, tempInvs, rows) = await w11.GetImportExcelIndexAsync(invoiceType, flagResult, keyword);
        return Ok(new
        {
            invoiceTypeCount = invTypes.Count,
            tempInvoiceCount = tempInvs.Count,
            total = rows.Count,
            items = rows.Select(r => new
            {
                r.Id, r.InvoiceCode, r.FormNo, r.Sign, r.InvoiceStatus,
                r.CustomerNNTCode, r.CustomerNNTName, r.CustomerMST,
                r.SpecCode, r.SpecName, r.Qty, r.UnitPrice, r.ValInvoice, r.ValTax,
                r.FlagResult, r.ImportResult
            })
        });
    }

    [HttpPost("import-excel/batch")]
    public async Task<IActionResult> ImportExcelBatch([FromBody] ImportExcelBatchRequest req)
        => FromBiz(await w11.ValidateAndImportBatchAsync(req, User?.Identity?.Name ?? "api"),
            list => new
            {
                total = list.Count,
                valid = list.Count(x => x.FlagResult == "1"),
                items = list.Select(x => new { x.InvoiceCode, x.FlagResult, x.ImportResult, x.ValInvoice, x.ValTax })
            });

    [HttpPost("import-excel/commit")]
    public async Task<IActionResult> CommitImportRows([FromQuery] string tInvoiceCode)
        => FromBiz(await w11.CommitValidImportRowsAsync(tInvoiceCode, User?.Identity?.Name ?? "api"),
            list => new { committed = list.Count, items = list.Select(ProjectInvoice) });

    // ── 10. Invoice_Invoice ──────────────────────────────────────────────────
    [HttpGet("invoices")]
    public async Task<IActionResult> SearchInvoices([FromQuery] InvoiceIndexSearchFilter filter)
    {
        var (items, total, _) = await w11.SearchInvoicesFullAsync(filter);
        return Ok(new { total, page = filter.Page, pageSize = filter.PageSize, items = items.Select(ProjectInvoice) });
    }

    [HttpPost("invoices/{invoiceCode}/allocate")]
    public async Task<IActionResult> AllocateInvoiceNo(string invoiceCode)
        => FromBiz(await w11.AllocateInvoiceNoAsync(invoiceCode, User?.Identity?.Name ?? "api"), ProjectInvoice);

    [HttpPost("invoices/{invoiceCode}/sign")]
    public async Task<IActionResult> SignInvoice(string invoiceCode, [FromQuery] bool sendMail = false)
        => FromBiz(await w11.SignAndIssueInvoiceAsync(invoiceCode, sendMail, User?.Identity?.Name ?? "api"), ProjectInvoice);

    [HttpPost("invoices/{invoiceCode}/send-mail")]
    public async Task<IActionResult> SendInvoiceMail(string invoiceCode)
        => FromBiz(await w11.SendInvoiceMailAsync(invoiceCode, User?.Identity?.Name ?? "api"), ProjectInvoice);

    [HttpPost("invoices/{invoiceCode}/cancel")]
    public async Task<IActionResult> CancelInvoice(string invoiceCode, [FromQuery] string? reason = null)
        => FromBiz(await w11.CancelInvoiceAsync(invoiceCode, reason, User?.Identity?.Name ?? "api"), ProjectInvoice);

    [HttpDelete("invoices/{invoiceCode}")]
    public async Task<IActionResult> SoftDeleteInvoice(string invoiceCode, [FromQuery] string? reason = null)
        => FromBiz(await w11.SoftDeleteInvoiceAsync(invoiceCode, reason, User?.Identity?.Name ?? "api"), ProjectInvoice);

    // ── 11. Invoice_TempInvoice ──────────────────────────────────────────────
    [HttpGet("temp-invoices")]
    public async Task<IActionResult> SearchTempInvoices(
        [FromQuery] string? mst, [FromQuery] string? invoiceType, [FromQuery] string? formNo,
        [FromQuery] string? sign, [FromQuery] string? tInvoiceName, [FromQuery] string? tInvoiceStatus,
        [FromQuery] bool isRelease = false, [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total, summary, _, _) = await w11.SearchTempInvoicesIndexAsync(
            mst, invoiceType, formNo, sign, tInvoiceName, tInvoiceStatus, isRelease, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            summary = new { summary.TotalQty, summary.TotalQtyUsed, summary.TotalQtyIssued, summary.Remaining },
            items = items.Select(ProjectTempInvoice)
        });
    }

    [HttpPost("temp-invoices/{tInvoiceCode}/issue")]
    public async Task<IActionResult> IssueTempInvoice(string tInvoiceCode)
        => FromBiz(await w11.IssueTempInvoiceAsync(tInvoiceCode, User?.Identity?.Name ?? "api"), ProjectTempInvoice);

    [HttpPost("temp-invoices/{tInvoiceCode}/deactivate")]
    public async Task<IActionResult> DeactivateTempInvoice(string tInvoiceCode)
        => FromBiz(await w11.DeactivateTempInvoiceAsync(tInvoiceCode, User?.Identity?.Name ?? "api"), ProjectTempInvoice);

    [HttpDelete("temp-invoices/{tInvoiceCode}")]
    public async Task<IActionResult> DeleteTempInvoice(string tInvoiceCode)
        => FromBiz(await w11.DeleteTempInvoiceAsync(tInvoiceCode), _ => new { deleted = true, tInvoiceCode });

    // ── 12. InvoiceTempGroup ─────────────────────────────────────────────────
    [HttpGet("temp-groups")]
    public async Task<IActionResult> SearchTempGroups(
        [FromQuery] string? mst, [FromQuery] string? vatType, [FromQuery] string? flagActive,
        [FromQuery] string? keyword, [FromQuery] int page = 0, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await w11.SearchTempGroupsIndexAsync(mst, vatType, flagActive, keyword, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(g => new
            {
                g.Id, g.InvoiceTGroupCode, g.MST, g.VATType, g.InvoiceTGroupName,
                g.FilePathThumbnail, g.Spec_Prd_Type, g.FlagActive, g.TTType, g.LogLUDTimeUTC, g.LogLUBy
            })
        });
    }

    [HttpDelete("temp-groups/{invoiceTGroupCode}")]
    public async Task<IActionResult> DeleteTempGroup(string invoiceTGroupCode)
        => FromBiz(await w6.DeleteTempGroupAsync(invoiceTGroupCode), _ => new { deleted = true, invoiceTGroupCode });
}
