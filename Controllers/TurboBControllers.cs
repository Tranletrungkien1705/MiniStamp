using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 1 — 8 MVC Controllers cho 10 màn hình 1:1
// ═════════════════════════════════════════════════════════════════════════════

internal static class TurboBPagination
{
    public static (int page, int recordcount, int itemCount, int pageCount) Compute(int total, int page, int recordcount)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;
        var pageCount = total == 0 ? 0 : (total % recordcount == 0 ? total / recordcount : total / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        return (page, recordcount, total, pageCount);
    }

    public static string FormFlag(HttpRequest req, string key)
        => req.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";
}

// ── 1. Views/Mst_Customer/AdditionalInformation.cshtml ───────────────────────
public class Mst_CustomerController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public async Task<IActionResult> AdditionalInformation(int? id, string? customerCodeSys)
    {
        var customers = await db.Customers.OrderBy(x => x.CustomerCode).ToListAsync();
        MstCustomer? current = null;
        if (id.HasValue && id.Value > 0)
            current = customers.FirstOrDefault(x => x.Id == id.Value);
        else if (!string.IsNullOrWhiteSpace(customerCodeSys))
            current = customers.FirstOrDefault(x => x.CustomerCodeSys == customerCodeSys.Trim());
        current ??= customers.FirstOrDefault();

        ViewBag.Customers = customers;
        ViewBag.ListMst_GovIDType = await db.MstGovIDTypes.Where(x => x.FlagActive == "1").OrderBy(x => x.GovIDType).ToListAsync();
        ViewBag.ListCustomer_DynamicField = await db.CustomerDynamicFields.Where(x => x.FlagActive == "1").OrderBy(x => x.Code).ToListAsync();
        return View("AdditionalInformation", current ?? new MstCustomer());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAdditionalInformation(
        int id, CustomerAdditionalInfoInput input, string[]? dynKeys, string[]? dynVals)
    {
        if (dynKeys != null && dynVals != null)
        {
            var dict = new Dictionary<string, string>();
            for (int i = 0; i < Math.Min(dynKeys.Length, dynVals.Length); i++)
            {
                var k = dynKeys[i]?.Trim();
                if (!string.IsNullOrWhiteSpace(k))
                    dict[k] = dynVals[i]?.Trim() ?? "";
            }
            input.ListOfCustDynamicFieldValue = dict.Count > 0 ? JsonSerializer.Serialize(dict) : "{}";
        }

        var res = await tb.UpdateCustomerAdditionalInfoAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật thông tin bổ sung KH '{res.Data!.CustomerCode} — {res.Data.CustomerName}'.";
        return RedirectToAction(nameof(AdditionalInformation), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDynamicField(int customerId, CustomerDynamicField input)
    {
        var res = await tb.CreateCustomerDynamicFieldAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm trường thông tin động '{res.Data!.Code} — {res.Data.Title}'.";
        return RedirectToAction(nameof(AdditionalInformation), new { id = customerId });
    }
}

// ── 2. Views/Mst_TplViewEvent/BindData_Mst_TplViewEvent.cshtml ───────────────
public class Mst_TplViewEventController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? tplvecode, int page = 0, int recordcount = 20)
        => BindData_Mst_TplViewEvent(tplvecode, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindData_Mst_TplViewEvent(string? tplvecode, int page = 0, int recordcount = 20)
    {
        var q = db.MstTplViewEvents.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tplvecode))
        {
            var pat = $"%{tplvecode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TplVECode, pat)
                          || EF.Functions.Like(x.TplVEDesc, pat)
                          || (x.CTECode != null && EF.Functions.Like(x.CTECode, pat)));
        }
        var total = await q.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await q.OrderByDescending(x => x.Id).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.TplVECode = tplvecode ?? "";
        return View("BindData_Mst_TplViewEvent", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTplViewEvent input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagBG = TurboBPagination.FormFlag(Request, "FlagBG");
        var res = await tb.CreateTplViewEventAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Tạo mới template '{res.Data!.TplVECode}' thành công.";
        return RedirectToAction(nameof(BindData_Mst_TplViewEvent));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TplViewEventPatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await tb.UpdateTplViewEventAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật template '{res.Data!.TplVECode}'.";
        return RedirectToAction(nameof(BindData_Mst_TplViewEvent));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await tb.DeleteTplViewEventAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa template thành công.";
        return RedirectToAction(nameof(BindData_Mst_TplViewEvent));
    }
}

// ── 3. Views/Mst_UserMapInventory/BindData_Mst_UserMapInventory.cshtml ───────
public class Mst_UserMapInventoryController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? search, string? selectedInvCode, int page = 0, int recordcount = 20)
        => BindData_Mst_UserMapInventory(search, selectedInvCode, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindData_Mst_UserMapInventory(string? search, string? selectedInvCode, int page = 0, int recordcount = 20)
    {
        var q = db.MstInventories.Where(x => x.FlagActive == "1" && x.FlagIn_Out == "1");
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pat = $"%{search.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.InvCode, pat) || EF.Functions.Like(x.InvName, pat));
        }
        var total = await q.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await q.OrderBy(x => x.InvCode).Skip(p * rc).Take(rc).ToListAsync();

        var mappings = await db.MstUserMapInventories.ToListAsync();
        var users = await db.SysUsers.Where(x => x.FlagActive == "1").OrderBy(x => x.UserCode).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Search = search ?? "";
        ViewBag.SelectedInvCode = selectedInvCode ?? items.FirstOrDefault()?.InvCode ?? "";
        ViewBag.Mappings = mappings;
        ViewBag.Users = users;
        return View("BindData_Mst_UserMapInventory", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMapping(string invCode, string[]? userCodes, string? remark)
    {
        var res = await tb.SaveUserMapInventoryAsync(invCode, userCodes ?? [], remark, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã gán {res.Data!.Count} người dùng vào kho '{invCode}'.";
        return RedirectToAction(nameof(BindData_Mst_UserMapInventory), new { selectedInvCode = invCode });
    }
}

// ── 4. Views/Mst_ColumnConfigGroup/BindDataMst_ColumnConfigGroup.cshtml ──────
public class Mst_ColumnConfigGroupController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_ColumnConfigGroup(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_ColumnConfigGroup(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstColumnConfigGroups.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var code = q.Trim();
            var pat = $"%{code}%";
            query = query.Where(x => x.ColumnConfigGrpCode == code || EF.Functions.Like(x.ColumnGrpName, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.ColumnConfigGrpCode).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_ColumnConfigGroup", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstColumnConfigGroup input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await tb.CreateColumnConfigGroupAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo nhóm cấu hình '{res.Data!.ColumnConfigGrpCode}'.";
        return RedirectToAction(nameof(BindDataMst_ColumnConfigGroup));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ColumnConfigGroupPatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await tb.UpdateColumnConfigGroupAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật nhóm cấu hình '{res.Data!.ColumnConfigGrpCode}'.";
        return RedirectToAction(nameof(BindDataMst_ColumnConfigGroup));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await tb.DeleteColumnConfigGroupAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa nhóm cấu hình thành công.";
        return RedirectToAction(nameof(BindDataMst_ColumnConfigGroup));
    }
}

// ── 5. Views/Mst_InvInType/BindDataMst_InvInType.cshtml ──────────────────────
public class Mst_InvInTypeController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_InvInType(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_InvInType(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstInvInTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvInType, pat) || EF.Functions.Like(x.InvInTypeName, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.InvInType).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_InvInType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInvInType input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagStatistic = TurboBPagination.FormFlag(Request, "FlagStatistic");
        var res = await tb.CreateInvInTypeAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Tạo mới loại nhập kho '{res.Data!.InvInType}' thành công.";
        return RedirectToAction(nameof(BindDataMst_InvInType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InvInTypePatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagStatistic = TurboBPagination.FormFlag(Request, "FlagStatistic");
        var res = await tb.UpdateInvInTypeAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Cập nhật loại nhập kho '{res.Data!.InvInType}' thành công.";
        return RedirectToAction(nameof(BindDataMst_InvInType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await tb.DeleteInvInTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa loại nhập kho thành công.";
        return RedirectToAction(nameof(BindDataMst_InvInType));
    }
}

// ── 6. Views/Mst_InvOutType/BindDataMst_InvOutType.cshtml ────────────────────
public class Mst_InvOutTypeController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_InvOutType(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_InvOutType(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstInvOutTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvOutType, pat) || EF.Functions.Like(x.InvOutTypeName, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.InvOutType).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_InvOutType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInvOutType input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagStatistic = TurboBPagination.FormFlag(Request, "FlagStatistic");
        var res = await tb.CreateInvOutTypeAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Tạo mới loại xuất kho '{res.Data!.InvOutType}' thành công.";
        return RedirectToAction(nameof(BindDataMst_InvOutType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InvOutTypePatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagStatistic = TurboBPagination.FormFlag(Request, "FlagStatistic");
        var res = await tb.UpdateInvOutTypeAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Cập nhật loại xuất kho '{res.Data!.InvOutType}' thành công.";
        return RedirectToAction(nameof(BindDataMst_InvOutType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await tb.DeleteInvOutTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa loại xuất kho thành công.";
        return RedirectToAction(nameof(BindDataMst_InvOutType));
    }
}

// ── 7. Views/Mst_TemplateNWType/BindDataMst_TemplateNWType.cshtml ────────────
public class Mst_TemplateNWTypeController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_TemplateNWType(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_TemplateNWType(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstTemplateNWTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.TplNWType, pat) || EF.Functions.Like(x.TplNWTDesc, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.TplNWType).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_TemplateNWType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstTemplateNWType input)
    {
        input.TplNWTStatus = Request.Form["TplNWTStatus"].FirstOrDefault()?.Trim();
        if (string.IsNullOrWhiteSpace(input.TplNWTStatus)) input.TplNWTStatus = "PENDING";
        var res = await tb.CreateTemplateNWTypeAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo loại tổ chức mẫu '{res.Data!.TplNWType}'.";
        return RedirectToAction(nameof(BindDataMst_TemplateNWType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TemplateNWTypePatch input)
    {
        input.TplNWTStatus = Request.Form["TplNWTStatus"].FirstOrDefault()?.Trim();
        var res = await tb.UpdateTemplateNWTypeAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật loại tổ chức mẫu '{res.Data!.TplNWType}'.";
        return RedirectToAction(nameof(BindDataMst_TemplateNWType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await tb.DeleteTemplateNWTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa loại tổ chức mẫu thành công.";
        return RedirectToAction(nameof(BindDataMst_TemplateNWType));
    }
}

// ── 8, 9, 10. Views/Reports/BindDataRpt_Inv_InventoryBalance & ProductionAndBroken_DAY / MONTH ──
public partial class ReportsController(AppDbContext db, ITurboBService tb) : Controller
{
    [HttpGet]
    public Task<IActionResult> Rpt_Inv_InventoryBalance(
        string[]? invcode, string? productcode, string? reportdateutc, int page = 0, int recordcount = 20)
        => BindDataRpt_Inv_InventoryBalance(invcode, productcode, reportdateutc, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataRpt_Inv_InventoryBalance(
        string[]? invcode, string? productcode, string? reportdateutc, int page = 0, int recordcount = 20)
    {
        var all = await tb.GetInventoryBalanceReportAsync(invcode, productcode, reportdateutc);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        var items = all.Skip(p * rc).Take(rc).ToList();

        ViewBag.Inventories = await db.MstInventories.Where(x => x.FlagActive == "1").OrderBy(x => x.InvCode).ToListAsync();
        ViewBag.Lots = await db.RptInvInventoryBalanceLots.OrderBy(x => x.ProductCode).ThenBy(x => x.ProductLotNo).ToListAsync();
        ViewBag.InvCodes = invcode ?? [];
        ViewBag.ProductCode = productcode ?? "";
        ViewBag.ReportDateUTC = reportdateutc ?? "";
        ViewBag.FlagShowPopup = string.IsNullOrWhiteSpace(reportdateutc) || reportdateutc == DateTime.Today.ToString("yyyy-MM-dd") ? "1" : "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("BindDataRpt_Inv_InventoryBalance", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInventoryBalance(RptInvInventoryBalance input)
    {
        var res = await tb.CreateInventoryBalanceAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận tồn kho '{res.Data!.ProductCode}' tại kho '{res.Data.InvCode}'.";
        return RedirectToAction(nameof(BindDataRpt_Inv_InventoryBalance));
    }

    [HttpGet]
    public Task<IActionResult> Rpt_ProductionAndBroken_DAY(string? createdtimefrom, string? createdtimeto, string? workshopcode)
        => BindDataRpt_ProductionAndBroken_DAY(createdtimefrom, createdtimeto, workshopcode);

    [HttpGet]
    public async Task<IActionResult> BindDataRpt_ProductionAndBroken_DAY(string? createdtimefrom, string? createdtimeto, string? workshopcode)
    {
        var model = await tb.GetProductionAndBrokenDayAsync(createdtimefrom, createdtimeto, workshopcode);
        ViewBag.WorkShopCode = workshopcode ?? "";
        ViewBag.CreateDTimeFrom = createdtimefrom ?? "";
        ViewBag.CreateDTimeTo = createdtimeto ?? "";
        ViewBag.WorkShops = await db.RptProductionAndBrokens
            .Where(x => x.WorkShopCode != null && x.WorkShopCode != "")
            .Select(x => x.WorkShopCode!).Distinct().OrderBy(x => x).ToListAsync();
        return View("BindDataRpt_ProductionAndBroken_DAY", model);
    }

    [HttpGet]
    public Task<IActionResult> Rpt_ProductionAndBroken_MONTH(string? createdtimefrom, string? createdtimeto, string? workshopcode)
        => BindDataRpt_ProductionAndBroken_MONTH(createdtimefrom, createdtimeto, workshopcode);

    [HttpGet]
    public async Task<IActionResult> BindDataRpt_ProductionAndBroken_MONTH(string? createdtimefrom, string? createdtimeto, string? workshopcode)
    {
        var model = await tb.GetProductionAndBrokenMonthAsync(createdtimefrom, createdtimeto, workshopcode);
        ViewBag.WorkShopCode = workshopcode ?? "";
        ViewBag.CreateDTimeFrom = createdtimefrom ?? "";
        ViewBag.CreateDTimeTo = createdtimeto ?? "";
        ViewBag.WorkShops = await db.RptProductionAndBrokens
            .Where(x => x.WorkShopCode != null && x.WorkShopCode != "")
            .Select(x => x.WorkShopCode!).Distinct().OrderBy(x => x).ToListAsync();
        return View("BindDataRpt_ProductionAndBroken_MONTH", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProductionAndBroken(RptProductionAndBroken input, string returnAction = "BindDataRpt_ProductionAndBroken_DAY")
    {
        var res = await tb.CreateProductionAndBrokenAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận sản lượng {res.Data!.RptType} ({res.Data.ReportDate} / {res.Data.ShiftCode}).";
        return RedirectToAction(returnAction == "BindDataRpt_ProductionAndBroken_MONTH"
            ? nameof(BindDataRpt_ProductionAndBroken_MONTH)
            : nameof(BindDataRpt_ProductionAndBroken_DAY));
    }
}
