using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 10 — MVC Controllers cho 13 màn hình 1:1
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. OS_PrdCenter_Mst_Unit ─────────────────────────────────────────────────
public class OS_PrdCenter_Mst_UnitController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? unitCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w10.SearchUnitsAsync(unitCode, keyword, flagActive, page, recordCount);
        ViewBag.UnitCode = unitCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstUnit input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w10.CreateUnitAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo đơn vị '{res.Data!.UnitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string unitCode)
    {
        var res = await w10.DeleteUnitAsync(unitCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa đơn vị '{unitCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 2. OS_PrdCenter_Mst_VATRate ──────────────────────────────────────────────
public class OS_PrdCenter_Mst_VATRateController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? vatRateCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w10.SearchVATRatesAsync(vatRateCode, keyword, flagActive, page, recordCount);
        ViewBag.VATRateCode = vatRateCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstVATRate input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w10.CreateVATRateAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo thuế suất '{res.Data!.VATRateCode}' ({res.Data.VATRate}%)." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string vatRateCode)
    {
        var res = await w10.DeleteVATRateAsync(vatRateCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa thuế suất '{vatRateCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 3. OS_PrdCenter_Mst_SpecCustomField ──────────────────────────────────────
public class OS_PrdCenter_Mst_SpecCustomFieldController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await w10.ListSpecCustomFieldsAsync(null);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string[] codes, string[] names, string[] dbTypes, string[] remarks)
    {
        var list = new List<SpecCustomFieldSaveItem>();
        for (var i = 0; i < (codes?.Length ?? 0); i++)
        {
            var c = codes![i]?.Trim() ?? "";
            if (string.IsNullOrEmpty(c)) continue;
            list.Add(new SpecCustomFieldSaveItem
            {
                SpecCustomFieldCode = c,
                SpecCustomFieldName = i < (names?.Length ?? 0) ? (names![i] ?? "") : c,
                DBPhysicalType = i < (dbTypes?.Length ?? 0) ? dbTypes![i] : "TEXT",
                Remark = i < (remarks?.Length ?? 0) ? remarks![i] : null,
                FlagActive = TurboBPagination.FormFlag(Request, $"FlagActive_{i}")
            });
        }
        var res = await w10.SaveSpecCustomFieldsAsync(list, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu {res.Data!.Count} trường tùy chỉnh Spec." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 4. OS_PrdCenter_Prd_ProductID ────────────────────────────────────────────
public class OS_PrdCenter_Prd_ProductIDController(AppDbContext db, ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? orgId, string? productId, string? specCode, string? ms_SpecName, string? buyer, string? brand, string? modelCode,
        int page = 0, int recordCount = 10)
    {
        var (items, total) = await w10.SearchOSProductIdsAsync(orgId, productId, specCode, ms_SpecName, buyer, brand, modelCode, page, recordCount);
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(x => x.OrgID).ToListAsync();
        ViewBag.CustomFields = await w10.ListPrdIDCustomFieldsAsync("1");
        ViewBag.OrgID = orgId ?? "";
        ViewBag.ProductID = productId ?? "";
        ViewBag.SpecCode = specCode ?? "";
        ViewBag.SpecName = ms_SpecName ?? "";
        ViewBag.Buyer = buyer ?? "";
        ViewBag.Brand = brand ?? "";
        ViewBag.ModelCode = modelCode ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterPrdProductID input)
    {
        var res = await w10.CreateOSProductIdAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo ProductID '{res.Data!.ProductID}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string productId)
    {
        var res = await w10.DeleteOSProductIdAsync(productId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa ProductID '{productId}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 5. OS_PrdCenter_PrdPrdIDCustomField ──────────────────────────────────────
public class OS_PrdCenter_PrdPrdIDCustomFieldController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await w10.ListPrdIDCustomFieldsAsync(null);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string[] codes, string[] names, string[] dbTypes, string[] remarks)
    {
        var list = new List<PrdIDCustomFieldSaveItem>();
        for (var i = 0; i < (codes?.Length ?? 0); i++)
        {
            var c = codes![i]?.Trim() ?? "";
            if (string.IsNullOrEmpty(c)) continue;
            list.Add(new PrdIDCustomFieldSaveItem
            {
                PrdCustomFieldCode = c,
                PrdCustomFieldName = i < (names?.Length ?? 0) ? (names![i] ?? "") : c,
                DBPhysicalType = i < (dbTypes?.Length ?? 0) ? dbTypes![i] : "TEXT",
                Remark = i < (remarks?.Length ?? 0) ? remarks![i] : null,
                FlagActive = TurboBPagination.FormFlag(Request, $"FlagActive_{i}")
            });
        }
        var res = await w10.SavePrdIDCustomFieldsAsync(list, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu {res.Data!.Count} trường tùy chỉnh ProductID." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 6. Product_CustomField ───────────────────────────────────────────────────
public class Product_CustomFieldController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await w10.ListProductCustomFieldsAsync(null);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string[] codes, string[] names, string[] dbTypes)
    {
        var list = new List<ProductCustomFieldSaveItem>();
        for (var i = 0; i < (codes?.Length ?? 0); i++)
        {
            var c = codes![i]?.Trim() ?? "";
            if (string.IsNullOrEmpty(c)) continue;
            list.Add(new ProductCustomFieldSaveItem
            {
                ProductCustomFieldCode = c,
                ProductCustomFieldName = i < (names?.Length ?? 0) ? (names![i] ?? "") : c,
                DBPhysicalType = i < (dbTypes?.Length ?? 0) ? dbTypes![i] : "TEXT",
                FlagActive = TurboBPagination.FormFlag(Request, $"FlagActive_{i}")
            });
        }
        var res = await w10.SaveProductCustomFieldsAsync(list, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu {res.Data!.Count} trường tùy chỉnh sản phẩm." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 7. Invoice_CustomField ───────────────────────────────────────────────────
public class Invoice_CustomFieldController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? networkId, string? orgId)
    {
        var vm = await w10.GetInvoiceCustomFieldsAsync(networkId, orgId);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        string orgId, string? networkId,
        string[]? masterCodes, string[]? masterNames, string[]? masterTypes,
        string[]? detailCodes, string[]? detailNames, string[]? detailTypes)
    {
        var masters = new List<InvoiceCustomFieldSaveItem>();
        for (var i = 0; i < (masterCodes?.Length ?? 0); i++)
        {
            var c = masterCodes![i]?.Trim() ?? "";
            if (string.IsNullOrEmpty(c)) continue;
            masters.Add(new InvoiceCustomFieldSaveItem
            {
                InvoiceCustomFieldCode = c,
                InvoiceCustomFieldName = i < (masterNames?.Length ?? 0) ? (masterNames![i] ?? "") : c,
                DBPhysicalType = i < (masterTypes?.Length ?? 0) ? masterTypes![i] : "TEXT",
                FlagActive = TurboBPagination.FormFlag(Request, $"MasterActive_{i}")
            });
        }
        var details = new List<InvoiceDtlCustomFieldSaveItem>();
        for (var i = 0; i < (detailCodes?.Length ?? 0); i++)
        {
            var c = detailCodes![i]?.Trim() ?? "";
            if (string.IsNullOrEmpty(c)) continue;
            details.Add(new InvoiceDtlCustomFieldSaveItem
            {
                InvoiceDtlCustomFieldCode = c,
                InvoiceDtlCustomFieldName = i < (detailNames?.Length ?? 0) ? (detailNames![i] ?? "") : c,
                DBPhysicalType = i < (detailTypes?.Length ?? 0) ? detailTypes![i] : "TEXT",
                FlagActive = TurboBPagination.FormFlag(Request, $"DetailActive_{i}")
            });
        }
        var res = await w10.SaveInvoiceCustomFieldsAsync(new InvoiceCustomFieldBatchRequest
        {
            OrgID = orgId,
            NetworkID = networkId,
            MasterFields = masters,
            DetailFields = details
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã lưu cấu hình trường động hóa đơn cho '{orgId}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { networkId, orgId });
    }
}

// ── 8. Notification/Index ────────────────────────────────────────────────────
public partial class NotificationController
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] ITurboBWave10Service w10, string? status, string? keyword, int page = 0, int recordCount = 10)
    {
        var (items, total, unread) = await w10.SearchNotificationsAsync(status, keyword, page, recordCount);
        ViewBag.Status = status ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.UnreadCount = unread;
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNoti([FromServices] ITurboBWave10Service w10, InosNotification input)
    {
        var res = await w10.CreateNotificationAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo thông báo '{res.Data!.NotifyCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead([FromServices] ITurboBWave10Service w10, string notifyCode)
    {
        var res = await w10.MarkNotificationReadAsync(notifyCode, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã đánh dấu đã đọc '{notifyCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead([FromServices] ITurboBWave10Service w10)
    {
        var res = await w10.MarkAllNotificationsReadAsync("web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã đánh dấu đã đọc {res.Data} thông báo." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 9. Ord_OrderTemp/Index ───────────────────────────────────────────────────
public partial class Ord_OrderTempController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave10Service w10,
        string? orderNo, string? printTempCode, string? orderStatus, string? fromDate, string? toDate, int page = 0, int recordCount = 10)
    {
        var vm = await w10.SearchOrderSRsAsync(orderNo, printTempCode, orderStatus, fromDate, toDate, page, recordCount);
        ViewBag.PrintTemps = await db.PrintTemps.AsNoTracking().OrderBy(x => x.PrintTempCode).ToListAsync();
        ViewBag.OrderNo = orderNo ?? "";
        ViewBag.PrintTempCode = printTempCode ?? "";
        ViewBag.OrderStatus = orderStatus ?? "";
        ViewBag.FromDate = fromDate ?? "";
        ViewBag.ToDate = toDate ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.PageCount = Math.Max(1, (vm.Total + recordCount - 1) / recordCount);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrder(
        [FromServices] ITurboBWave10Service w10,
        string? orderNo, string? customerName, string? customerContactPhone, string? estimatedDeliverDate,
        string printTempCode, decimal qtyOrd, decimal upOrd, decimal totalValPmt, string? remark)
    {
        var res = await w10.CreateOrderSRAsync(new OrdOrderSRCreateRequest
        {
            OrderNo = orderNo,
            CustomerName = customerName,
            CustomerContactPhone = customerContactPhone,
            EstimatedDeliverDate = estimatedDeliverDate,
            TotalValPmt = totalValPmt,
            Remark = remark,
            Details = new List<OrdOrderSRDtlInput>
            {
                new() { ProductCode = printTempCode, QtyOrd = qtyOrd, UPOrd = upOrd }
            }
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo đơn đặt tem '{res.Data.Order.OrderNo}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeOrderStatus([FromServices] ITurboBWave10Service w10, string orderNo, string targetStatus)
    {
        var res = await w10.ChangeOrderSRStatusAsync(orderNo, targetStatus, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đơn '{orderNo}' đã chuyển sang {res.Data!.OrderStatus}." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMultiOrders([FromServices] ITurboBWave10Service w10, string[]? orderNos)
    {
        var res = await w10.DeleteOrderSRsAsync(orderNos ?? Array.Empty<string>());
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa {res.Data} đơn đặt tem." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 10. Temp_PrintTemp/Index ─────────────────────────────────────────────────
public partial class Temp_PrintTempController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] ITurboBWave10Service w10,
        string? printTempCode, string? fromDate, string? toDate, string? stampMaterial, string? printTempType, string? productCode, string? flagActive,
        int page = 0, int recordCount = 10)
    {
        var (items, total) = await w10.SearchPrintTempsIndexAsync(printTempCode, fromDate, toDate, stampMaterial, printTempType, productCode, flagActive, page, recordCount);
        ViewBag.PrintTempCode = printTempCode ?? "";
        ViewBag.FromDate = fromDate ?? "";
        ViewBag.ToDate = toDate ?? "";
        ViewBag.StampMaterial = stampMaterial ?? "";
        ViewBag.PrintTempType = printTempType ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Index", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTemplate([FromServices] ITurboBWave10Service w10, TempPrintTemp input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagPIN = TurboBPagination.FormFlag(Request, "FlagPIN");
        var res = await w10.CreatePrintTempAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo mẫu tem '{res.Data!.PrintTempCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeTemplateStatus([FromServices] ITurboBWave10Service w10, string printTempCode, string targetStatus)
    {
        var res = await w10.ChangePrintTempStatusAsync(printTempCode, targetStatus, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Mẫu '{printTempCode}' đã chuyển sang {res.Data!.PrintTempStatus}." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 11. RenderPdfToImage/Index ───────────────────────────────────────────────
public class RenderPdfToImageController(ITurboBWave10Service w10) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var jobs = await w10.ListRenderPdfJobsAsync();
        return View("Index", jobs);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Record(RenderPdfJob input)
    {
        var res = await w10.RecordRenderPdfJobAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã ghi nhận kết quả render '{res.Data!.JobCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index));
    }
}

// ── 12. RptSvND_ExchangePoint/Index ──────────────────────────────────────────
public partial class RptSvND_ExchangePointController
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] ITurboBWave10Service w10, string? phoneNumber)
    {
        var vm = await w10.GetExchangePointViewAsync(phoneNumber);
        return View("Index", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveExchange([FromServices] ITurboBWave10Service w10, string phoneNumber, string? exchangeNo, string? remark, string[]? productCodes, decimal[]? qtys)
    {
        var products = new List<ExchangePointProductInput>();
        for (var i = 0; i < (productCodes?.Length ?? 0); i++)
        {
            var pc = productCodes![i]?.Trim() ?? "";
            var qty = i < (qtys?.Length ?? 0) ? qtys![i] : 0m;
            if (!string.IsNullOrEmpty(pc) && qty > 0)
                products.Add(new ExchangePointProductInput { ProductCode = pc, Qty = qty });
        }
        var res = await w10.SaveExchangePointAsync(new ExchangePointCreateRequest
        {
            ExchangeNo = exchangeNo,
            PhoneNumber = phoneNumber,
            Remark = remark,
            Products = products
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã đổi quà thành công ({res.Data!.ExchangeNo} — {res.Data.ValUsedPoint:N0} điểm)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Index), new { phoneNumber });
    }
}

// ── 13. RptSvND_StorePoint/Index ─────────────────────────────────────────────
public partial class RptSvND_StorePointController
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] ITurboBWave10Service w10, string? phoneNumber, string? programNo, int page = 0, int recordCount = 10)
    {
        var vm = await w10.SearchStorePointsIndexAsync(phoneNumber, programNo, page, recordCount);
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.PageCount = Math.Max(1, (vm.Total + recordCount - 1) / recordCount);
        return View("Index", vm);
    }
}
