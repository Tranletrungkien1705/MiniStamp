using System.Text;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 8 — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. ModalCommon/Serial ────────────────────────────────────────────────────
public partial class ModalCommonController
{
    [HttpGet]
    public async Task<IActionResult> Serial(
        [FromServices] ITurboBWave8Service w8,
        string? productCode, string? invCode, string? serialNo, string? blockStatus, string? flagNG,
        int page = 0, int recordCount = 10)
    {
        var (items, total) = await w8.SearchBalanceSerialsAsync(productCode, invCode, serialNo, blockStatus, flagNG, page, recordCount);
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvCode = invCode ?? "";
        ViewBag.SerialNo = serialNo ?? "";
        ViewBag.BlockStatus = blockStatus ?? "";
        ViewBag.FlagNG = flagNG ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Serial", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSerial([FromServices] ITurboBWave8Service w8, InvInventoryBalanceSerial input)
    {
        input.BlockStatus = TurboBPagination.FormFlag(Request, "BlockStatus");
        input.FlagNG = TurboBPagination.FormFlag(Request, "FlagNG");
        var res = await w8.CreateBalanceSerialAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm Serial '{res.Data!.SerialNo}' vào kho '{res.Data.InvCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Serial), new { productCode = input.ProductCode, invCode = input.InvCode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSerial([FromServices] ITurboBWave8Service w8, int id)
    {
        var res = await w8.DeleteBalanceSerialAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa Serial #{id}." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Serial));
    }
}

// ── 2 & 3. Reports/Rpt_ProductionAndBroken & Reports/Rpt_Inv_InventoryBalance ─
public partial class ReportsController
{
    [HttpGet]
    public async Task<IActionResult> Rpt_ProductionAndBroken(
        [FromServices] ITurboBWave8Service w8,
        string? rptType, string? workShopCode, string? createDTimeFrom, string? createDTimeTo)
    {
        var vm = await w8.GetProductionAndBrokenAsync(rptType, workShopCode, createDTimeFrom, createDTimeTo);
        return View("Rpt_ProductionAndBroken", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateWorkShop([FromServices] ITurboBWave8Service w8, MstWorkShop input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        input.FlagInventory = TurboBPagination.FormFlag(Request, "FlagInventory");
        var res = await w8.CreateWorkShopAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm dây chuyền '{res.Data!.WorkShopCode} — {res.Data.WorkShopName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Rpt_ProductionAndBroken));
    }

    [HttpGet]
    public async Task<IActionResult> Rpt_ProductionAndBroken_Export(
        [FromServices] ITurboBWave8Service w8,
        string? rptType, string? workShopCode, string? createDTimeFrom, string? createDTimeTo)
    {
        var vm = await w8.GetProductionAndBrokenAsync(rptType, workShopCode, createDTimeFrom, createDTimeTo);
        var sb = new StringBuilder();
        sb.AppendLine("WorkShopCode,ReportDate,ShiftCode,ToTalQtyProduction,ToTalQtyBrokenPrd,ToTalQtyBrokenNK,ToTalQtyBrokenInv");
        foreach (var r in vm.Rows)
            sb.AppendLine($"{r.WorkShopCode},{r.ReportDate},{r.ShiftCode},{r.ToTalQtyProduction},{r.ToTalQtyBrokenPrd},{r.ToTalQtyBrokenNK},{r.ToTalQtyBrokenInv}");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", $"Rpt_ProductionAndBroken_{vm.RptType}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> Rpt_Inv_InventoryBalance(
        [FromServices] ITurboBWave8Service w8,
        string? invCode, string? productCode, string? lotNo, string? reportDateUTC)
    {
        var vm = await w8.GetStampGeneralBalanceAsync(invCode, productCode, lotNo, reportDateUTC);
        return View("Rpt_Inv_InventoryBalance", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStampBalance([FromServices] ITurboBWave8Service w8, DvpInvStampGeneralBalance input)
    {
        input.mp_FlagSerial = TurboBPagination.FormFlag(Request, "mp_FlagSerial");
        var res = await w8.CreateStampGeneralBalanceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận tồn tem '{res.Data!.ProductCode}' tại kho '{res.Data.InvCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Rpt_Inv_InventoryBalance), new { invCode = input.InvCode, productCode = input.ProductCode });
    }
}

// ── 4. Ord_OrderTemp/LoadProductOfPromotion ──────────────────────────────────
public partial class Ord_OrderTempController
{
    [HttpGet]
    public async Task<IActionResult> LoadProductOfPromotion(
        [FromServices] ITurboBWave8Service w8,
        string? prmCodeSys, decimal qty = 10, decimal unitPrice = 280000)
    {
        var vm = await w8.GetPromotionProductsAsync(prmCodeSys, qty, unitPrice);
        return View("LoadProductOfPromotion", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePromotionTier([FromServices] ITurboBWave8Service w8, PromotionTierSaveRequest req)
    {
        req.FlagMulti = TurboBPagination.FormFlag(Request, "FlagMulti");
        req.FlagOverwriteUPSell = TurboBPagination.FormFlag(Request, "FlagOverwriteUPSell");
        var res = await w8.SavePromotionTierAndSpecAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu mức khuyến mãi #{res.Data!.Idx} cho CTKM '{res.Data.PRMCodeSys}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadProductOfPromotion), new { prmCodeSys = req.PRMCodeSys });
    }
}

// ── 5. Mst_Product/SearchProduct ─────────────────────────────────────────────
public partial class Mst_ProductController
{
    [HttpGet]
    public async Task<IActionResult> SearchProduct(
        [FromServices] ITurboBWave8Service w8,
        string? prdId, string? productGrpCode, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w8.SearchProductsByIdOrKeywordAsync(prdId, productGrpCode, page, recordCount);
        ViewBag.PrdId = prdId ?? "";
        ViewBag.ProductGrpCode = productGrpCode ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("SearchProduct", items);
    }
}

// ── 6. Account/Login ─────────────────────────────────────────────────────────
public partial class AccountController
{
    [HttpGet]
    public async Task<IActionResult> Login([FromServices] ITurboBWave8Service w8, string? redirectUrl)
    {
        ViewBag.RedirectUrl = string.IsNullOrWhiteSpace(redirectUrl) ? "/" : redirectUrl;
        ViewBag.LoginLogs = await w8.GetRecentLoginLogsAsync(null, 15);
        return View("Login");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromServices] ITurboBWave8Service w8, LoginRequestW8 req)
    {
        req.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        var res = await w8.LoginAsync(req);
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.RedirectUrl = req.RedirectUrl ?? "/";
            ViewBag.UserCodeLogin = req.UserCodeLogin;
            ViewBag.LoginLogs = await w8.GetRecentLoginLogsAsync(null, 15);
            return View("Login");
        }
        TempData["Success"] = $"Đăng nhập thành công: {res.Data!.UserCode} ({res.Data.UserName}).";
        return RedirectToAction(nameof(Login), new { redirectUrl = res.Data.RedirectUrl });
    }
}

// ── 7 & 8. Invoice_TempInvoice/InvoiceTemGroup_Selected & LoadInvoiceType ────
public partial class Invoice_TempInvoiceController
{
    [HttpGet]
    public async Task<IActionResult> InvoiceTemGroup_Selected(
        [FromServices] ITurboBWave8Service w8,
        string? ttType, string? vatType, string? flagActive, int page = 0, int recordCount = 12)
    {
        var (items, total) = await w8.SearchTempGroupsAsync(ttType, vatType, flagActive, page, recordCount);
        ViewBag.TTType = ttType ?? "";
        ViewBag.VATType = vatType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("InvoiceTemGroup_Selected", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTempGroupSelected([FromServices] ITurboBWave8Service w8, InvoiceTempGroup input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w8.CreateOrSelectTempGroupAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm nhóm mẫu '{res.Data!.InvoiceTGroupCode} — {res.Data.InvoiceTGroupName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(InvoiceTemGroup_Selected), new { ttType = input.TTType });
    }

    [HttpGet]
    public async Task<IActionResult> LoadInvoiceType(
        [FromServices] ITurboBWave8Service w8,
        string? ttType, string? flagActive, string? keyword, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w8.SearchInvoiceTypesAsync(ttType, flagActive, keyword, page, recordCount);
        ViewBag.TTType = ttType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadInvoiceType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvoiceType([FromServices] ITurboBWave8Service w8, MstInvoiceType input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w8.CreateInvoiceTypeAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm loại hóa đơn '{res.Data!.InvoiceType} — {res.Data.InvoiceTypeName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadInvoiceType), new { ttType = input.TTType });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInvoiceType([FromServices] ITurboBWave8Service w8, string invoiceType)
    {
        var res = await w8.DeleteInvoiceTypeAsync(invoiceType);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa loại hóa đơn '{invoiceType}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadInvoiceType));
    }
}

// ── 9 & 10. Invoice_Invoice/LoadTableHangHoa & LoadMauHD ─────────────────────
public partial class Invoice_InvoiceController
{
    [HttpGet]
    public async Task<IActionResult> LoadTableHangHoa(
        [FromServices] ITurboBWave8Service w8,
        string? tgroupCode, string? type, string? tInvoiceCode, string? invoiceCode)
    {
        var vm = await w8.GetTableHangHoaAsync(tgroupCode, type, tInvoiceCode, invoiceCode);
        return View("LoadTableHangHoa", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVATRate([FromServices] ITurboBWave8Service w8, MstVATRate input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w8.CreateVATRateAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm thuế suất '{res.Data!.VATRateCode} — {res.Data.VATDesc}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTableHangHoa));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVATRate([FromServices] ITurboBWave8Service w8, string vatRateCode)
    {
        var res = await w8.DeleteVATRateAsync(vatRateCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa thuế suất '{vatRateCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTableHangHoa));
    }

    [HttpGet]
    public async Task<IActionResult> LoadMauHD(
        [FromServices] ITurboBWave8Service w8,
        string? invoiceType, string? ttType, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w8.LoadMauHDAsync(invoiceType, ttType, flagActive, page, recordCount);
        ViewBag.InvoiceType = invoiceType ?? "";
        ViewBag.TTType = ttType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadMauHD", items);
    }
}

// ── 11. LoadData/LoadMst_District ────────────────────────────────────────────
public partial class LoadDataController
{
    [HttpGet]
    public async Task<IActionResult> LoadMst_District(
        [FromServices] ITurboBWave8Service w8,
        string? provinceCode, string? flagActive, string? keyword, int page = 0, int recordCount = 15)
    {
        var (items, total) = await w8.SearchDistrictsAsync(provinceCode, flagActive, keyword, page, recordCount);
        ViewBag.Provinces = await w8.GetProvincesAsync();
        ViewBag.ProvinceCode = provinceCode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadMst_District", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProvince([FromServices] ITurboBWave8Service w8, MstProvince input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w8.CreateProvinceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm tỉnh/TP '{res.Data!.ProvinceCode} — {res.Data.ProvinceName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_District), new { provinceCode = input.ProvinceCode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDistrict([FromServices] ITurboBWave8Service w8, MstDistrict input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w8.CreateDistrictAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm quận/huyện '{res.Data!.DistrictCode} — {res.Data.DistrictName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_District), new { provinceCode = input.ProvinceCode });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDistrict([FromServices] ITurboBWave8Service w8, string districtCode)
    {
        var res = await w8.DeleteDistrictAsync(districtCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa quận/huyện '{districtCode}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_District));
    }
}

// ── 12. AdminBase/LoadMst_GovTaxIDInSolution ─────────────────────────────────
public partial class AdminBaseController(ITurboBWave8Service w8) : Controller
{
    [HttpGet]
    public async Task<IActionResult> LoadMst_GovTaxIDInSolution(
        string? districtCode, string? provinceCode, string? flagActive, string? keyword,
        int page = 0, int recordCount = 10)
    {
        var (items, total) = await w8.SearchGovTaxIdInSolutionAsync(districtCode, provinceCode, flagActive, keyword, page, recordCount);
        ViewBag.Provinces = await w8.GetProvincesAsync("1");
        var (districts, _) = await w8.SearchDistrictsAsync(provinceCode, "1", null, 0, 100);
        ViewBag.Districts = districts;
        ViewBag.DistrictCode = districtCode ?? "";
        ViewBag.ProvinceCode = provinceCode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadMst_GovTaxIDInSolution", items);
    }
}
