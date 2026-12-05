using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 12 FINAL-A MVC CONTROLLERS (8 MÀN VÉT CUỐI Dev\V21 — ZERO OVERLAP W1–W11 & mod-b)
// 1. Import/Scripts_ImportErrorData.cshtml
// 2. Import/Scripts_MappingInfoData.cshtml
// 3. Import/Scripts_UploadFile_Common.cshtml
// 4. InvF_InventoryIn/Scripts.cshtml
// 5. Ord_OrderTemp/ShowPopupDetailTemp.cshtml
// 6. Reports/RptInv_InventoryBalance.cshtml
// 7. Reports/RptInv_VerifiedIDInOut_ByPeriod.cshtml
// 8. Reports/Show_PopupTonKhoLot.cshtml
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/8, 2/8, 3/8: Import Scripts Views ──
public partial class ImportController
{
    [HttpGet("/Import/Scripts_ImportErrorData")]
    public async Task<IActionResult> Scripts_ImportErrorData()
    {
        var batches = await db.DvpInvStampUserImportErrs.AsNoTracking()
            .OrderByDescending(x => x.Id).Take(20).ToListAsync();
        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return View("Scripts_ImportErrorData", batches);
    }

    [HttpGet("/Import/Scripts_MappingInfoData")]
    public async Task<IActionResult> Scripts_MappingInfoData()
    {
        var batches = await db.DvpInvStampUsers.AsNoTracking()
            .OrderByDescending(x => x.Id).Take(20).ToListAsync();
        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return View("Scripts_MappingInfoData", batches);
    }

    [HttpGet("/Import/Scripts_UploadFile_Common")]
    public async Task<IActionResult> Scripts_UploadFile_Common()
    {
        ViewBag.ErrCount = await db.DvpInvStampUserImportErrs.AsNoTracking().CountAsync();
        ViewBag.MapCount = await db.DvpInvStampUsers.AsNoTracking().CountAsync();
        return View("Scripts_UploadFile_Common");
    }
}

// ── 4/8: InvF_InventoryIn/Scripts.cshtml ──
public partial class InventoryInController
{
    [HttpGet("/InvF_InventoryIn/Scripts")]
    [HttpGet("/InventoryIn/Scripts")]
    public async Task<IActionResult> Scripts(string? ifInvInNo, string? status, string? viewType, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InventoryIns.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo))
        {
            var no = ifInvInNo.Trim();
            query = query.Where(x => x.IF_InvInNo == no || x.IF_InvInNo_User == no);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.IF_InvInStatus == st);
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var selected = !string.IsNullOrWhiteSpace(ifInvInNo)
            ? items.FirstOrDefault() ?? await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvInNo == ifInvInNo.Trim())
            : items.FirstOrDefault();

        ViewBag.IfInvInNo = ifInvInNo ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.SelectedInvIn = selected;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("~/Views/InvF_InventoryIn/Scripts.cshtml", items);
    }

    [HttpPost("/InvF_InventoryIn/ScriptsUpdateInfoJson"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ScriptsUpdateInfoJson(int id, InvInScriptsPatch patch)
    {
        var res = await biz.UpdateInvInInfoJsonAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật InfoJson phiếu '{res.Data!.IF_InvInNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Scripts), new { ifInvInNo = res.Data?.IF_InvInNo });
    }

    [HttpPost("/InvF_InventoryIn/ScriptsTransitionStatus"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ScriptsTransitionStatus(int id, string targetStatus, string? remark)
    {
        var res = await biz.TransitionInvInStatusAsync(id, targetStatus, remark, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Phiếu '{res.Data!.IF_InvInNo}' đã chuyển sang {res.Data.IF_InvInStatus}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Scripts), new { ifInvInNo = res.Data?.IF_InvInNo });
    }
}

// ── 5/8: Ord_OrderTemp/ShowPopupDetailTemp.cshtml ──
public partial class OrderTempController
{
    [HttpGet("/Ord_OrderTemp/ShowPopupDetailTemp")]
    [HttpGet("/OrderTemp/ShowPopupDetailTemp")]
    [HttpPost("/Ord_OrderTemp/ShowPopupDetailTemp")]
    public async Task<IActionResult> ShowPopupDetailTemp(string? printtempcode)
    {
        var templates = await db.PrintTemps.AsNoTracking().OrderBy(x => x.PrintTempCode).ToListAsync();
        TempPrintTemp? obj = null;
        if (!string.IsNullOrWhiteSpace(printtempcode))
        {
            var code = printtempcode.Trim();
            obj = templates.FirstOrDefault(x => string.Equals(x.PrintTempCode, code, StringComparison.OrdinalIgnoreCase));
        }
        obj ??= templates.FirstOrDefault() ?? new TempPrintTemp();

        ViewBag.PrintTempCode = printtempcode ?? obj.PrintTempCode;
        ViewBag.AllTemplates = templates;
        return View("~/Views/Ord_OrderTemp/ShowPopupDetailTemp.cshtml", obj);
    }

    [HttpPost("/Ord_OrderTemp/UpdatePopupDetailTemp"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePopupDetailTemp(int id, string? printtempcode, TempPrintDetailPopupPatch patch)
    {
        var res = await biz.UpdateTempPrintDetailPopupAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật chi tiết mẫu tem '{res.Data!.PrintTempCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupDetailTemp), new { printtempcode = res.Data?.PrintTempCode ?? printtempcode });
    }
}

// ── 6/8, 7/8, 8/8: Reports Views ──
public partial class ReportsController
{
    private static string EscapeLikeRpt(string raw)
        => raw.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    // ── 6/8: Reports/RptInv_InventoryBalance.cshtml ──
    [HttpGet("/Reports/RptInv_InventoryBalance")]
    public async Task<IActionResult> RptInv_InventoryBalance(
        [FromServices] IInBrandBizService biz,
        string? invCodes, string? productCode, string? productGrpCode, string? reportdateutc,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var invArr = string.IsNullOrWhiteSpace(invCodes)
            ? null
            : invCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var allRows = await biz.SearchRptInvInventoryBalanceAsync(invArr, productCode, productGrpCode, reportdateutc);
        var itemCount = allRows.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = allRows.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.InvCodes = invCodes ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.ProductGrpCode = productGrpCode ?? "";
        ViewBag.ReportDateUTC = string.IsNullOrWhiteSpace(reportdateutc) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : reportdateutc.Trim();
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(i => i.InvCode).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("RptInv_InventoryBalance", paged);
    }

    [HttpPost("/Reports/DoSearchRptInvInventoryBalance")]
    public async Task<IActionResult> DoSearchRptInvInventoryBalance(
        [FromServices] IInBrandBizService biz,
        [FromForm] string[]? invcode, [FromForm] string? productcode,
        [FromForm] string? productgrpcode, [FromForm] string? reportdateutc)
    {
        var rows = await biz.SearchRptInvInventoryBalanceAsync(invcode, productcode, productgrpcode, reportdateutc);
        return Json(new { Success = true, Count = rows.Count, Data = rows });
    }

    [HttpGet("/Reports/SearchProduct")]
    public async Task<IActionResult> SearchProduct(string? prdid)
    {
        var q = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(prdid))
        {
            var pat = $"%{EscapeLikeRpt(prdid.Trim())}%";
            q = q.Where(p => EF.Functions.Like(p.Code, pat, "\\")
                          || (p.ProductCode != null && EF.Functions.Like(p.ProductCode, pat, "\\"))
                          || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat, "\\"))
                          || EF.Functions.Like(p.Name, pat, "\\")
                          || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat, "\\")));
        }
        var items = await q.OrderBy(p => p.Code).Take(20).Select(p => new
        {
            ProductCode = p.ProductCode ?? p.Code,
            ProductCodeUser = p.ProductCodeUser ?? p.Code,
            ProductName = p.ProductName ?? p.Name
        }).ToListAsync();
        return Json(items);
    }

    [HttpGet("/Reports/GetProductExactly")]
    public async Task<IActionResult> GetProductExactly(string? prdid)
    {
        var code = (prdid ?? "").Trim();
        var p = await db.Products.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProductCode == code || x.Code == code || x.ProductCodeUser == code);
        if (p is null) return Json(new { Data = (object?)null });
        return Json(new
        {
            Data = new
            {
                ProductCode = p.ProductCode ?? p.Code,
                ProductCodeUser = p.ProductCodeUser ?? p.Code,
                ProductName = p.ProductName ?? p.Name
            }
        });
    }

    [HttpGet("/Reports/ExportRptInvInventoryBalance")]
    public async Task<IActionResult> ExportRptInvInventoryBalance(
        [FromServices] IInBrandBizService biz,
        string? invCodes, string? productCode, string? productGrpCode, string? reportdateutc)
    {
        var invArr = string.IsNullOrWhiteSpace(invCodes)
            ? null
            : invCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var rows = await biz.SearchRptInvInventoryBalanceAsync(invArr, productCode, productGrpCode, reportdateutc);
        var sb = new StringBuilder();
        sb.AppendLine("ProductCode,ProductCodeUser,ProductName,UnitCode,ListInvCode,QtyTotalOK,QtyAvailOK,QtyBlockOK");
        foreach (var r in rows)
            sb.AppendLine($"\"{r.ProductCode}\",\"{r.ProductCodeUser}\",\"{r.ProductName.Replace("\"", "\"\"")}\",\"{r.UnitCode}\",\"{r.ListInvCode}\",{r.QtyTotalOK},{r.QtyAvailOK},{r.QtyBlockOK}");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "RptInv_InventoryBalance.csv");
    }

    // ── 7/8: Reports/RptInv_VerifiedIDInOut_ByPeriod.cshtml ──
    [HttpGet("/Reports/RptInv_VerifiedIDInOut_ByPeriod")]
    public async Task<IActionResult> RptInv_VerifiedIDInOut_ByPeriod(
        string? unitcode, string? createddatefrom, string? createddateto, string? q, string? init,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.RptInvVerifiedIDInOutByPeriods.AsNoTracking().AsQueryable();
        var unit = (unitcode ?? "").Trim().ToUpperInvariant();
        if (unit is "BOX" or "DONVI")
            query = query.Where(x => x.UnitCode == unit);

        if (!string.IsNullOrWhiteSpace(createddatefrom))
        {
            var from = createddatefrom.Trim();
            query = query.Where(x => string.Compare(x.CreateDTime, from) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createddateto))
        {
            var to = createddateto.Trim() + " 23:59:59";
            query = query.Where(x => string.Compare(x.CreateDTime, to) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeRpt(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.RefNoSys, pat, "\\")
                                  || EF.Functions.Like(x.Factory, pat, "\\")
                                  || EF.Functions.Like(x.CustomerName, pat, "\\")
                                  || EF.Functions.Like(x.ProductName, pat, "\\"));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.UnitCode = unit;
        ViewBag.CreatedDateFrom = createddatefrom ?? "";
        ViewBag.CreatedDateTo = createddateto ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Init = init ?? "search";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("RptInv_VerifiedIDInOut_ByPeriod", items);
    }

    [HttpPost("/Reports/CreateRptInvVerifiedIDInOutByPeriod"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRptInvVerifiedIDInOutByPeriod(
        [FromServices] IInBrandBizService biz, RptInvVerifiedIDInOutByPeriod input)
    {
        var res = await biz.CreateVerifiedIdInOutByPeriodAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận dòng tổng kết xuất kho '{res.Data!.RefNoSys}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(RptInv_VerifiedIDInOut_ByPeriod));
    }

    [HttpGet("/Reports/RptInv_VerifiedIDInOut_ByPeriod_Export")]
    [HttpPost("/Reports/RptInv_VerifiedIDInOut_ByPeriod_Export")]
    public async Task<IActionResult> RptInv_VerifiedIDInOut_ByPeriod_Export(string? unitcode, string? createddatefrom, string? createddateto)
    {
        var query = db.RptInvVerifiedIDInOutByPeriods.AsNoTracking().AsQueryable();
        var unit = (unitcode ?? "").Trim().ToUpperInvariant();
        if (unit is "BOX" or "DONVI") query = query.Where(x => x.UnitCode == unit);
        if (!string.IsNullOrWhiteSpace(createddatefrom))
            query = query.Where(x => string.Compare(x.CreateDTime, createddatefrom.Trim()) >= 0);
        if (!string.IsNullOrWhiteSpace(createddateto))
            query = query.Where(x => string.Compare(x.CreateDTime, createddateto.Trim() + " 23:59:59") <= 0);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("RefNoSys,Factory,CustomerName,AreaName,ProductName,UnitCode,QtyInit,QtyVerified,QtyRemain");
        foreach (var r in rows)
            sb.AppendLine($"\"{r.RefNoSys}\",\"{r.Factory.Replace("\"", "\"\"")}\",\"{r.CustomerName.Replace("\"", "\"\"")}\",\"{r.AreaName}\",\"{r.ProductName.Replace("\"", "\"\"")}\",\"{r.UnitCode}\",{r.QtyInit},{r.QtyVerified},{r.QtyRemain}");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "RptInv_VerifiedIDInOut_ByPeriod.csv");
    }

    // ── 8/8: Reports/Show_PopupTonKhoLot.cshtml ──
    [HttpGet("/Reports/Show_PopupTonKhoLot")]
    [HttpPost("/Reports/Show_PopupTonKhoLot")]
    public async Task<IActionResult> Show_PopupTonKhoLot(
        string? productcode, string? listInvCode, string? lotNo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.DvpInvStampGeneralBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productcode))
        {
            var pc = productcode.Trim();
            query = query.Where(x => x.ProductCode == pc || x.mp_ProductCodeBase == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(listInvCode))
        {
            var invs = listInvCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            if (invs.Count > 0)
                query = query.Where(x => invs.Contains(x.InvCode));
        }
        if (!string.IsNullOrWhiteSpace(lotNo))
        {
            var pat = $"%{EscapeLikeRpt(lotNo.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.LotNo, pat, "\\"));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.ProductCode).ThenBy(x => x.LotNo).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.ProductCode = productcode ?? "";
        ViewBag.ListInvCode = listInvCode ?? "";
        ViewBag.LotNo = lotNo ?? "";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(i => i.InvCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Show_PopupTonKhoLot", items);
    }

    [HttpPost("/Reports/SaveTonKhoLot"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTonKhoLot(
        [FromServices] IInBrandBizService biz, DvpInvStampGeneralBalance input)
    {
        var res = await biz.CreateStampGeneralBalanceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu tồn kho lô '{res.Data!.LotNo}' tại vị trí '{res.Data.InvLocalCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Show_PopupTonKhoLot), new { productcode = input.ProductCode, listInvCode = input.InvCode });
    }
}
