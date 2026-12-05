using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 11 FINAL-B — MVC Controllers cho 12 màn hình cuối 1:1
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Sys_Access/Index ──────────────────────────────────────────────────────
public partial class Sys_AccessController
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] ITurboBWave11Service w11, string? objectCode, string? keyword)
    {
        var (menus, accesses, groups) = await w11.GetSysAccessIndexAsync(keyword, objectCode);
        var activeObj = string.IsNullOrWhiteSpace(objectCode) ? (menus.FirstOrDefault()?.ObjectCode ?? "") : objectCode.Trim();
        ViewBag.Menus = menus;
        ViewBag.ObjectCode = activeObj;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.AllGroups = groups;
        ViewBag.SelectedGroupCodes = accesses.Select(a => a.GroupCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return View("Index", menus);
    }
}

// ── 2. Sys_Group/Index ───────────────────────────────────────────────────────
public partial class Sys_GroupController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? groupCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchSysGroupsAsync(groupCode, keyword, flagActive, page, recordCount);
        ViewBag.GroupCode = groupCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGroupIndex([FromServices] ITurboBWave11Service w11, string groupCode)
    {
        var res = await w11.DeleteSysGroupAsync(groupCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa nhóm '{groupCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 3. Sys_User/Index ────────────────────────────────────────────────────────
public partial class Sys_UserController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? userCode, string? keyword, string? flagActive, string? flagSysAdmin, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchSysUsersAsync(userCode, keyword, flagActive, flagSysAdmin, page, recordCount);
        ViewBag.UserCode = userCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.FlagSysAdmin = flagSysAdmin ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSysUserIndex([FromServices] ITurboBWave11Service w11, SysUserCreateRequest req)
    {
        req.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        req.FlagSysAdmin = TurboBPagination.FormFlag(Request, "FlagSysAdmin");
        var res = await w11.CreateSysUserAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo người dùng '{res.Data!.UserCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSysUserIndex([FromServices] ITurboBWave11Service w11, string userCode)
    {
        var res = await w11.DeleteSysUserAsync(userCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa người dùng '{userCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 4. RptSv_Sys_Access/Index ────────────────────────────────────────────────
public class RptSv_Sys_AccessController(ITurboBWave11Service w11) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? objectCode, string? keyword)
    {
        var (menus, accesses, groups, funcs, selectedFuncs) = await w11.GetRptSvAccessIndexAsync(keyword, objectCode);
        var activeObj = string.IsNullOrWhiteSpace(objectCode) ? (menus.FirstOrDefault()?.ObjectCode ?? "") : objectCode.Trim();
        ViewBag.ObjectCode = activeObj;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Accesses = accesses;
        ViewBag.AllGroups = groups;
        ViewBag.SelectedGroupCodes = accesses.Select(a => a.GroupCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        ViewBag.Funcs = funcs;
        ViewBag.SelectedFuncCodes = selectedFuncs.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return View("Index", menus);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGroups(string objectCode, string[]? groupCodes, string[]? visibleGroupCodes, bool scoped = false)
    {
        var res = await w11.SaveRptSvAccessGroupsAsync(new RptSvSaveObjectGroupsRequest
        {
            ObjectCode = objectCode,
            GroupCodes = groupCodes?.ToList() ?? new(),
            VisibleGroupCodes = visibleGroupCodes?.ToList(),
            Scoped = scoped
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu {res.Data!.Count} nhóm vào '{objectCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { objectCode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFuncs(string menuCode, string[]? funcCodes)
    {
        var res = await w11.SaveRptSvMenuFunctionsAsync(new RptSvSaveMenuFunctionsRequest
        {
            MenuCode = menuCode,
            FuncCodes = funcCodes?.ToList() ?? new()
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã gắn {res.Data!.Count} FUNC vào Menu '{menuCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { objectCode = menuCode });
    }
}

// ── 5. RptSv_Sys_Group/Index ─────────────────────────────────────────────────
public class RptSv_Sys_GroupController(ITurboBWave11Service w11) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? groupCode, string? keyword, string? flagActive, string? assignGroupCode, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchRptSvGroupsAsync(groupCode, keyword, flagActive, page, recordCount);
        var activeGroup = string.IsNullOrWhiteSpace(assignGroupCode) ? (items.FirstOrDefault()?.GroupCode ?? "") : assignGroupCode.Trim();
        var (objs, accesses) = await w11.GetRptSvGroupObjectsAsync(activeGroup, null);
        ViewBag.GroupCode = groupCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.AssignGroupCode = activeGroup;
        ViewBag.NonFuncObjects = objs;
        ViewBag.AssignedObjectCodes = accesses.Select(a => a.ObjectCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RptSvSysGroup input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w11.CreateRptSvGroupAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo nhóm ReportServer '{res.Data!.GroupCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveObjects(string groupCode, string[]? objectCodes)
    {
        var res = await w11.SaveRptSvGroupObjectsAsync(new RptSvSaveGroupObjectsRequest
        {
            GroupCode = groupCode,
            ObjectCodes = objectCodes?.ToList() ?? new()
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu {res.Data!.Count} quyền vào nhóm '{groupCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { assignGroupCode = groupCode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string groupCode)
    {
        var res = await w11.DeleteRptSvGroupAsync(groupCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa nhóm '{groupCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 6. RptSv_Sys_GroupOnlyAssign/Index ───────────────────────────────────────
public class RptSv_Sys_GroupOnlyAssignController(ITurboBWave11Service w11) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? keyword, string? flagActive, string? assignGroupCode, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchRptSvGroupsAsync(null, keyword, flagActive, page, recordCount);
        var activeGroup = string.IsNullOrWhiteSpace(assignGroupCode) ? (items.FirstOrDefault()?.GroupCode ?? "") : assignGroupCode.Trim();
        var (users, assigned) = await w11.GetRptSvGroupUsersAsync(activeGroup, null);
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.AssignGroupCode = activeGroup;
        ViewBag.AllUsers = users;
        ViewBag.AssignedUserCodes = assigned.Select(u => u.UserCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveUsers(string groupCode, string[]? userCodes)
    {
        var res = await w11.SaveRptSvGroupUsersAsync(new RptSvSaveGroupUsersRequest
        {
            GroupCode = groupCode,
            UserCodes = userCodes?.ToList() ?? new()
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã gán {res.Data!.Count} tài khoản vào nhóm '{groupCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { assignGroupCode = groupCode });
    }
}

// ── 7. RptSv_Sys_User/Index ──────────────────────────────────────────────────
public class RptSv_Sys_UserController(ITurboBWave11Service w11) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? userCode, string? dlCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchRptSvUsersAsync(userCode, dlCode, keyword, flagActive, page, recordCount);
        ViewBag.UserCode = userCode ?? "";
        ViewBag.DLCode = dlCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RptSvSysUserCreateRequest req)
    {
        req.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        req.FlagSysAdmin = TurboBPagination.FormFlag(Request, "FlagSysAdmin");
        var res = await w11.CreateRptSvUserAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo tài khoản '{res.Data!.UserCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string userCode)
    {
        var res = await w11.DeleteRptSvUserAsync(userCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa tài khoản '{userCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 8. DMS_Invoice/Index ─────────────────────────────────────────────────────
public class DMS_InvoiceController(ITurboBWave11Service w11) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? osDmsRefId, string? networkId, string? mst, string? signStatus, string? keyword, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchDmsInvoicesAsync(osDmsRefId, networkId, mst, signStatus, keyword, page, recordCount);
        ViewBag.OsDmsRefId = osDmsRefId ?? "";
        ViewBag.NetworkID = networkId ?? "";
        ViewBag.MST = mst ?? "";
        ViewBag.SignStatus = signStatus ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DmsInvoiceCreateRequest req, string? specCode, string? specName, decimal qty = 1, decimal unitPrice = 0, decimal vatRate = 10)
    {
        if (req.Details.Count == 0 && !string.IsNullOrWhiteSpace(specCode))
        {
            req.Details.Add(new OSInvoiceInvoiceTempDtl
            {
                SpecCode = specCode.Trim(),
                SpecName = string.IsNullOrWhiteSpace(specName) ? specCode.Trim() : specName.Trim(),
                Qty = qty,
                UnitPrice = unitPrice,
                VATRate = vatRate
            });
        }
        var res = await w11.CreateDmsInvoiceAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo hóa đơn DMS '{res.Data.Header.InvoiceCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SignBatch(string[]? invoiceCodes)
    {
        var items = (invoiceCodes ?? Array.Empty<string>())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => new DmsUpdSignStatusItem { InvoiceCode = s.Trim(), SignStatus = "SUCCESS" })
            .ToList();
        var res = await w11.UpdateDmsMultiSignStatusAsync(items, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã ký số {res.Data!.Count} hóa đơn DMS." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 9. Invoice_ImportExcel/Index ─────────────────────────────────────────────
public partial class Invoice_ImportExcelController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? invoiceType, string? flagResult, string? keyword)
    {
        var (invTypes, tempInvs, rows) = await w11.GetImportExcelIndexAsync(invoiceType, flagResult, keyword);
        ViewBag.InvoiceTypes = invTypes;
        ViewBag.TempInvoices = tempInvs;
        ViewBag.InvoiceType = invoiceType ?? "";
        ViewBag.FlagResult = flagResult ?? "";
        ViewBag.Keyword = keyword ?? "";
        return View("Index", rows);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportBatchIndex(
        [FromServices] ITurboBWave11Service w11,
        string tInvoiceCode, ImportExcelBatchRowDto row)
    {
        var checkCustomer = TurboBPagination.FormFlag(Request, "CheckCustomer") == "1";
        var res = await w11.ValidateAndImportBatchAsync(new ImportExcelBatchRequest
        {
            TInvoiceCode = tInvoiceCode,
            CheckCustomer = checkCustomer,
            Rows = new List<ImportExcelBatchRowDto> { row }
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã nhập dòng '{res.Data![0].InvoiceCode}' (FlagResult={res.Data[0].FlagResult})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CommitValidIndex([FromServices] ITurboBWave11Service w11, string tInvoiceCode)
    {
        var res = await w11.CommitValidImportRowsAsync(tInvoiceCode, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã chuyển {res.Data!.Count} hóa đơn hợp lệ vào Invoice_Invoice."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult ExportTemplateCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("InvoiceCode,CustomerNNTCode,CustomerNNTName,CustomerMST,EmailSend,SpecCode,SpecName,Qty,UnitPrice,VATRate,Remark");
        sb.AppendLine("IMP-2026-001,KH001,Công ty Khách Hàng A,0109876543,ketoan@kha.vn,SP001,Phân bón NPK 20kg,2,200000,10,Import mẫu");
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(),
            "text/csv; charset=utf-8", "Invoice_ImportExcel_Template.csv");
    }
}

// ── 10. Invoice_Invoice/Index ────────────────────────────────────────────────
public partial class Invoice_InvoiceController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? mst, string? fromdate, string? todate, string? ngayhdfrom, string? ngayhdto,
        string? formno, string? sign, string? invoiceNo, string? invoiceCode,
        string? customerNNTName, string? mcnnt_CustomerMST, string? customerNNTBuyerName,
        string? sourceInvoiceCode, string? invoiceStatus,
        bool isprovide = false, bool issign = false, int page = 0, int recordCount = 10)
    {
        var filter = new InvoiceIndexSearchFilter
        {
            MST = mst, FromDate = fromdate, ToDate = todate,
            NgayHDFrom = ngayhdfrom, NgayHDTo = ngayhdto,
            FormNo = formno, Sign = sign, InvoiceNo = invoiceNo, InvoiceCode = invoiceCode,
            CustomerNNTName = customerNNTName, CustomerMST = mcnnt_CustomerMST, CustomerNNTBuyerName = customerNNTBuyerName,
            SourceInvoiceCode = sourceInvoiceCode, InvoiceStatus = invoiceStatus,
            IsProvide = isprovide, IsSign = issign, Page = page, PageSize = recordCount
        };
        var (items, total, nnts) = await w11.SearchInvoicesFullAsync(filter);
        ViewBag.Filter = filter;
        ViewBag.NNTs = nnts;
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> WorkflowAction(
        [FromServices] ITurboBWave11Service w11,
        string invoiceCode, string op, string? reason)
    {
        BizResult<InvoiceInvoice> res = op switch
        {
            "CAP_SO" => await w11.AllocateInvoiceNoAsync(invoiceCode, "web"),
            "KY" => await w11.SignAndIssueInvoiceAsync(invoiceCode, false, "web"),
            "KY_GUI" => await w11.SignAndIssueInvoiceAsync(invoiceCode, true, "web"),
            "GUI_MAIL" => await w11.SendInvoiceMailAsync(invoiceCode, "web"),
            "HUY" => await w11.CancelInvoiceAsync(invoiceCode, reason, "web"),
            _ => await w11.SoftDeleteInvoiceAsync(invoiceCode, reason, "web")
        };
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Thao tác {op} thành công cho '{res.Data!.InvoiceCode}' (Trạng thái: {res.Data.InvoiceStatus}, Số HĐ: {res.Data.InvoiceNo ?? "-"})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 11. Invoice_TempInvoice/Index ────────────────────────────────────────────
public partial class Invoice_TempInvoiceController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? mst, string? invoiceType, string? formNo, string? sign, string? tInvoiceName, string? tInvoiceStatus,
        bool isrelease = false, int page = 0, int recordCount = 10)
    {
        var (items, total, summary, nnts, invTypes) = await w11.SearchTempInvoicesIndexAsync(
            mst, invoiceType, formNo, sign, tInvoiceName, tInvoiceStatus, isrelease, page, recordCount);
        ViewBag.MST = mst ?? "";
        ViewBag.InvoiceType = invoiceType ?? "";
        ViewBag.FormNo = formNo ?? "";
        ViewBag.Sign = sign ?? "";
        ViewBag.TInvoiceName = tInvoiceName ?? "";
        ViewBag.TInvoiceStatus = tInvoiceStatus ?? "";
        ViewBag.IsRelease = isrelease;
        ViewBag.Summary = summary;
        ViewBag.NNTs = nnts;
        ViewBag.InvoiceTypes = invTypes;
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IssueTemp([FromServices] ITurboBWave11Service w11, string tInvoiceCode)
    {
        var res = await w11.IssueTempInvoiceAsync(tInvoiceCode, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã phát hành mẫu '{tInvoiceCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateTemp([FromServices] ITurboBWave11Service w11, string tInvoiceCode)
    {
        var res = await w11.DeactivateTempInvoiceAsync(tInvoiceCode, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã ngừng sử dụng mẫu '{tInvoiceCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTemp([FromServices] ITurboBWave11Service w11, string tInvoiceCode)
    {
        var res = await w11.DeleteTempInvoiceAsync(tInvoiceCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa mẫu '{tInvoiceCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 12. InvoiceTempGroup/Index ───────────────────────────────────────────────
public partial class InvoiceTempGroupController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave11Service w11,
        string? mst, string? vatType, string? flagActive, string? keyword, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w11.SearchTempGroupsIndexAsync(mst, vatType, flagActive, keyword, page, recordCount);
        ViewBag.MST = mst ?? "";
        ViewBag.VATType = vatType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFromIndex([FromServices] ITurboBWave6Service w6, string invoiceTGroupCode)
    {
        var res = await w6.DeleteTempGroupAsync(invoiceTGroupCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa loại mẫu '{invoiceTGroupCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}
