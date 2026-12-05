using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 9 (FINAL-B) — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. OS_PrdCenter_Mst_Brand ────────────────────────────────────────────────
public class OS_PrdCenter_Mst_BrandController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? brandCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchBrandsAsync(brandCode, keyword, flagActive, page, recordCount);
        ViewBag.BrandCode = brandCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstBrand input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateBrandAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo Brand '{res.Data!.BrandCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string brandCode)
    {
        var res = await w9.DeleteBrandAsync(brandCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa Brand '{brandCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 2. OS_PrdCenter_Mst_Model ────────────────────────────────────────────────
public class OS_PrdCenter_Mst_ModelController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? modelCode, string? brandCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchModelsAsync(modelCode, brandCode, keyword, flagActive, page, recordCount);
        var (brands, _) = await w9.SearchBrandsAsync(null, null, "1", 0, 100);
        ViewBag.Brands = brands;
        ViewBag.ModelCode = modelCode ?? "";
        ViewBag.BrandCode = brandCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstModel input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateModelAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo Model '{res.Data!.ModelCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string modelCode)
    {
        var res = await w9.DeleteModelAsync(modelCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa Model '{modelCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 3. OS_PrdCenter_Mst_CurrencyEx ───────────────────────────────────────────
public class OS_PrdCenter_Mst_CurrencyExController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? currencyCode, string? keyword, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchCurrencyExsAsync(currencyCode, keyword, page, recordCount);
        ViewBag.CurrencyCode = currencyCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstCurrencyEx input)
    {
        var res = await w9.CreateCurrencyExAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã thêm tiền tệ '{res.Data!.CurrencyCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string currencyCode)
    {
        var res = await w9.DeleteCurrencyExAsync(currencyCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa tiền tệ '{currencyCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 4. OS_PrdCenter_Mst_SpecPrice ────────────────────────────────────────────
public class OS_PrdCenter_Mst_SpecPriceController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? specCode, string? unitCode, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchSpecPricesAsync(specCode, unitCode, flagActive, page, recordCount);
        ViewBag.SpecCode = specCode ?? "";
        ViewBag.UnitCode = unitCode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstSpecPrice input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateSpecPriceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu bảng giá '{res.Data!.SpecCode}/{res.Data.UnitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode, string unitCode)
    {
        var res = await w9.DeleteSpecPriceAsync(specCode, unitCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa bảng giá '{specCode}/{unitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 5. OS_PrdCenter_Mst_SpecType1 ────────────────────────────────────────────
public class OS_PrdCenter_Mst_SpecType1Controller(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? specType1, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchSpecType1sAsync(specType1, keyword, flagActive, page, recordCount);
        ViewBag.SpecType1 = specType1 ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstSpecType1 input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateSpecType1Async(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo SpecType1 '{res.Data!.SpecType1}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specType1)
    {
        var res = await w9.DeleteSpecType1Async(specType1);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa SpecType1 '{specType1}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 6. OS_PrdCenter_Mst_SpecType2 ────────────────────────────────────────────
public class OS_PrdCenter_Mst_SpecType2Controller(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? specType2, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchSpecType2sAsync(specType2, keyword, flagActive, page, recordCount);
        ViewBag.SpecType2 = specType2 ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstSpecType2 input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateSpecType2Async(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo SpecType2 '{res.Data!.SpecType2}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specType2)
    {
        var res = await w9.DeleteSpecType2Async(specType2);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa SpecType2 '{specType2}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 7. OS_PrdCenter_Mst_SpecUnit ─────────────────────────────────────────────
public class OS_PrdCenter_Mst_SpecUnitController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? specCode, string? unitCode, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchSpecUnitsAsync(specCode, unitCode, flagActive, page, recordCount);
        ViewBag.SpecCode = specCode ?? "";
        ViewBag.UnitCode = unitCode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstSpecUnit input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateSpecUnitAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo quy đổi '{res.Data!.SpecCode}/{res.Data.UnitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string specCode, string unitCode)
    {
        var res = await w9.DeleteSpecUnitAsync(specCode, unitCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa quy đổi '{specCode}/{unitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 8. RptSvND_Notify ────────────────────────────────────────────────────────
public class RptSvND_NotifyController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? notifyId, string? notifyTitle, string? notifyStatus, string? dTimeFrom, string? dTimeTo, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchNotifiesAsync(notifyId, notifyTitle, notifyStatus, dTimeFrom, dTimeTo, page, recordCount);
        ViewBag.NotifyId = notifyId ?? "";
        ViewBag.NotifyTitle = notifyTitle ?? "";
        ViewBag.NotifyStatus = notifyStatus ?? "";
        ViewBag.DTimeFrom = dTimeFrom ?? "";
        ViewBag.DTimeTo = dTimeTo ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RptSvNDNotify input)
    {
        var res = await w9.CreateNotifyAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo bản tin '{res.Data!.NotifyID}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string notifyId)
    {
        var res = await w9.SendNotifyAsync(notifyId, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã gửi bản tin '{notifyId}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string notifyId)
    {
        var res = await w9.DeleteNotifyAsync(notifyId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa bản tin '{notifyId}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 9. RptSvND_Plc_ExchangePolicy ────────────────────────────────────────────
public class RptSvND_Plc_ExchangePolicyController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? policyNo)
    {
        var vm = await w9.GetExchangePolicyAsync(policyNo);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
        ExchangePolicySaveRequest req,
        string? addProductCode, string? addProductName, decimal addValExchangePoint, decimal addQtyRemain,
        string? removeProductCode,
        string[]? editProductCodes, decimal[]? editPoints, decimal[]? editQtys)
    {
        var current = await w9.GetExchangePolicyAsync(req.PolicyNo);
        var items = current.Details.Select(d => new ExchangePolicyDtlDto
        {
            ProductCode = d.ProductCode,
            ProductCodeUser = d.ProductCodeUser,
            ProductName = d.ProductName,
            ValExchangePoint = d.ValExchangePoint,
            QtyRemain = d.QtyRemain,
            ProductImagePath = d.ProductImagePath
        }).ToList();

        if (editProductCodes != null)
        {
            for (var i = 0; i < editProductCodes.Length; i++)
            {
                var pc = editProductCodes[i]?.Trim();
                var found = items.FirstOrDefault(x => string.Equals(x.ProductCode, pc, StringComparison.OrdinalIgnoreCase));
                if (found != null)
                {
                    if (editPoints != null && i < editPoints.Length) found.ValExchangePoint = editPoints[i];
                    if (editQtys != null && i < editQtys.Length) found.QtyRemain = editQtys[i];
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(removeProductCode))
            items.RemoveAll(x => string.Equals(x.ProductCode, removeProductCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(addProductCode))
        {
            items.RemoveAll(x => string.Equals(x.ProductCode, addProductCode.Trim(), StringComparison.OrdinalIgnoreCase));
            items.Add(new ExchangePolicyDtlDto
            {
                ProductCode = addProductCode.Trim(),
                ProductCodeUser = addProductCode.Trim(),
                ProductName = string.IsNullOrWhiteSpace(addProductName) ? addProductCode.Trim() : addProductName.Trim(),
                ValExchangePoint = addValExchangePoint,
                QtyRemain = addQtyRemain
            });
        }
        req.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        req.Items = items;
        var res = await w9.SaveExchangePolicyAsync(req, "web");
        var savedNo = res.Ok ? (res.Data!.Policy?.PolicyNo ?? req.PolicyNo) : req.PolicyNo;
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu chính sách '{savedNo}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { policyNo = savedNo });
    }
}

// ── 10. Sys_Modules ──────────────────────────────────────────────────────────
public class Sys_ModulesController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? solutionCode, string? moduleCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w9.SearchModulesAsync(solutionCode, moduleCode, keyword, flagActive, page, recordCount);
        ViewBag.SolutionCode = solutionCode ?? "";
        ViewBag.ModuleCode = moduleCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SysModule input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w9.CreateModuleAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo Module '{res.Data!.ModuleCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string moduleCode)
    {
        var res = await w9.DeleteModuleAsync(moduleCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa Module '{moduleCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 11. View_ColumnInGroup ───────────────────────────────────────────────────
public class View_ColumnInGroupController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? role)
    {
        var vm = await w9.GetColumnInGroupAsync(role);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string groupViewCode, List<string>? visibleColumnCodes, string? remark)
    {
        var res = await w9.SaveColumnInGroupAsync(new ColumnInGroupSaveRequest
        {
            GroupViewCode = groupViewCode,
            VisibleColumnCodes = visibleColumnCodes ?? [],
            Remark = remark
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã cập nhật phân quyền cột cho '{groupViewCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { role = groupViewCode });
    }
}

// ── 12. Invoice_SSE (GenEngine V10) ──────────────────────────────────────────
public class Invoice_SSEController(ITurboBWave9Service w9) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? invoiceCode)
    {
        var vm = await w9.GetInvoiceSseAsync(invoiceCode);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveAndIssue(InvoiceSseIssueRequest req)
    {
        req.FlagPrint = TurboBPagination.FormFlag(Request, "FlagPrint");
        var res = await w9.ApproveAndIssueSseAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ký số & phát hành hóa đơn '{res.Data!.InvoiceCode}' (Hash: {res.Data.XmlHash})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { invoiceCode = req.InvoiceCode });
    }
}
