using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 7 — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Invoice_ImportExcel/LoadTableInvoice_ImportExcel ──────────────────────
public class Invoice_ImportExcelController(ITurboBWave7Service w7) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? keyword, string? status, string? formNo, string? sign, int page = 0, int recordCount = 10)
        => LoadTableInvoice_ImportExcel(keyword, status, formNo, sign, page, recordCount);

    [HttpGet]
    public async Task<IActionResult> LoadTableInvoice_ImportExcel(
        string? keyword, string? status, string? formNo, string? sign, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w7.SearchImportExcelAsync(keyword, status, formNo, sign, page, recordCount);
        ViewBag.Keyword = keyword ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.FormNo = formNo ?? "";
        ViewBag.Sign = sign ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadTableInvoice_ImportExcel", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateImportRow(InvoiceImportExcel input)
    {
        var res = await w7.CreateImportExcelAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm dòng import hóa đơn '{res.Data!.InvoiceCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTableInvoice_ImportExcel));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImportRow(int id)
    {
        var res = await w7.DeleteImportExcelAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa dòng import #{id}." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTableInvoice_ImportExcel));
    }
}

// ── 2. LoadData/LoadMst_GovTaxID ─────────────────────────────────────────────
public partial class LoadDataController(ITurboBWave7Service w7) : Controller
{
    [HttpGet]
    public async Task<IActionResult> LoadMst_GovTaxID(
        string? govTaxId, string? provinceCode, string? districtCode, string? keyword, string? flagActive, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w7.SearchGovTaxIdsAsync(govTaxId, provinceCode, districtCode, keyword, flagActive, page, recordCount);
        ViewBag.GovTaxID = govTaxId ?? "";
        ViewBag.ProvinceCode = provinceCode ?? "";
        ViewBag.DistrictCode = districtCode ?? "";
        ViewBag.Keyword = keyword ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadMst_GovTaxID", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGovTaxId(MstGovTaxID input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w7.CreateGovTaxIdAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo cơ quan thuế '{res.Data!.GovTaxID} — {res.Data.GovTaxName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_GovTaxID));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGovTaxId(string govTaxId)
    {
        var res = await w7.DeleteGovTaxIdAsync(govTaxId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã xóa cơ quan thuế '{govTaxId}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_GovTaxID));
    }
}

// ── 3. Invoice_TempInvoice/LoadInvoiceTypeByTTType ───────────────────────────
public partial class Invoice_TempInvoiceController
{
    [HttpGet]
    public async Task<IActionResult> LoadInvoiceTypeByTTType(
        [FromServices] ITurboBWave7Service w7,
        string? ttType, string? tInvoiceCode, string? invoiceNNTTypeCode)
    {
        var vm = await w7.GetInvoiceTypeByTTTypeAsync(ttType, tInvoiceCode, invoiceNNTTypeCode);
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.TempInvoices = await db.InvoiceTempInvoices.AsNoTracking().OrderBy(t => t.TInvoiceCode).ToListAsync();
        return View("LoadInvoiceTypeByTTType", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTempInvoiceTTType(
        [FromServices] ITurboBWave7Service w7,
        SaveTempInvoiceTTTypeRequest req)
    {
        var res = await w7.SaveTempInvoiceTTTypeAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu cấu hình mẫu '{res.Data!.TInvoiceCode}' ({res.Data.itg_TTType} — {res.Data.FormNo} / {res.Data.Sign})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadInvoiceTypeByTTType), new { ttType = req.TTType, tInvoiceCode = req.TInvoiceCode, invoiceNNTTypeCode = req.InvoiceNNTTypeCode });
    }
}

// ── 4. Invoice_Invoice/LoadProductID ─────────────────────────────────────────
public partial class Invoice_InvoiceController
{
    [HttpGet]
    public async Task<IActionResult> LoadProductID(
        [FromServices] ITurboBWave7Service w7,
        string? specCode, string? productId, string? lotNo, string? status, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w7.SearchProductIdsAsync(specCode, productId, lotNo, status, page, recordCount);
        ViewBag.SpecCode = specCode ?? "";
        ViewBag.ProductID = productId ?? "";
        ViewBag.LOTNo = lotNo ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("LoadProductID", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProductId([FromServices] ITurboBWave7Service w7, OSPrdCenterPrdProductID input)
    {
        var res = await w7.CreateProductIdAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm mã định danh '{res.Data!.ProductID}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadProductID));
    }
}

// ── 5. Account/Reset ─────────────────────────────────────────────────────────
public partial class AccountController
{
    [HttpGet]
    public async Task<IActionResult> Reset(string? email, string? code)
    {
        ViewBag.Users = await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.Email = email ?? "";
        ViewBag.Code = code ?? "";
        return View("Reset");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reset([FromServices] ITurboBWave7Service w7, ResetPasswordRequest req)
    {
        var res = await w7.ResetPasswordByEmailOrCodeAsync(req, "Account/Reset", "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đặt lại mật khẩu thành công cho '{res.Data!.UserCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Reset), new { email = req.Email });
    }
}

// ── 6. Register/ResetPassword ────────────────────────────────────────────────
public partial class RegisterController
{
    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? code, string? email)
    {
        ViewBag.Logs = await db.PasswordResetLogs.AsNoTracking().OrderByDescending(l => l.Id).Take(10).ToListAsync();
        ViewBag.Code = code ?? "";
        ViewBag.Email = email ?? "";
        return View("ResetPassword");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword([FromServices] ITurboBWave7Service w7, ResetPasswordRequest req)
    {
        var res = await w7.ResetPasswordByEmailOrCodeAsync(req, "Register/ResetPassword", "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Xác nhận thay đổi mật khẩu thành công cho '{res.Data!.UserCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ResetPassword), new { email = req.Email, code = req.Code });
    }
}

// ── 7. Sys_User/ShowPopupChangePassword ──────────────────────────────────────
public partial class Sys_UserController
{
    [HttpGet]
    public async Task<IActionResult> ShowPopupChangePassword(string? usercode)
    {
        var users = await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.Users = users;
        ViewBag.UserCode = string.IsNullOrWhiteSpace(usercode) ? (users.FirstOrDefault()?.UserCode ?? "") : usercode.Trim();
        return View("ShowPopupChangePassword");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePasswordPopup([FromServices] ITurboBWave7Service w7, AdminChangePasswordRequest req)
    {
        var res = await w7.AdminChangePasswordAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Cập nhật mật khẩu thành công cho '{res.Data!.UserCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupChangePassword), new { usercode = req.UserCode });
    }
}

// ── 8. Notification/Setting ──────────────────────────────────────────────────
public class NotificationController(ITurboBWave7Service w7) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? userCode) => Setting(userCode);

    [HttpGet]
    public async Task<IActionResult> Setting(string? userCode)
    {
        var vm = await w7.GetNotificationSettingAsync(userCode);
        return View("Setting", vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Setting(string userCode, long networkId, long userId, List<string>? enabledTypeCodes, List<string>? visibleTypeCodes)
    {
        var current = await w7.GetNotificationSettingAsync(userCode);
        var enabledSet = new HashSet<string>(enabledTypeCodes ?? new(), StringComparer.OrdinalIgnoreCase);
        var visibleSet = new HashSet<string>(visibleTypeCodes ?? new(), StringComparer.OrdinalIgnoreCase);
        var req = new NotificationSettingSaveRequest
        {
            UserCode = userCode,
            NetworkId = networkId,
            UserId = userId,
            Sound = TurboBPagination.FormFlag(Request, "Sound") == "1",
            Popup = TurboBPagination.FormFlag(Request, "Popup") == "1",
            Scoped = true,
            VisibleTypeCodes = visibleTypeCodes ?? new(),
            Items = current.AllItems
                .Where(i => visibleSet.Count == 0 || visibleSet.Contains(i.TypeCode))
                .Select(i => new NotificationSettingItemDto
                {
                    SolutionCode = i.SolutionCode,
                    SolutionName = i.SolutionName,
                    TypeCode = i.TypeCode,
                    Description = i.Description,
                    Enable = enabledSet.Contains(i.TypeCode)
                }).ToList()
        };
        var res = await w7.SaveNotificationSettingAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật cấu hình thông báo cho '{userCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Setting), new { userCode });
    }
}

// ── 9, 10, 11. Reports: RptInvF_InventoryOutFGSum, RptInvF_InventoryInFGSum, Rpt_Import_Error ──
public partial class ReportsController
{
    [HttpGet]
    public async Task<IActionResult> RptInvF_InventoryOutFGSum(
        [FromServices] ITurboBWave7Service w7,
        string? mst, string? partcode, string? fromdate, string? todate)
    {
        var (items, totalQty) = await w7.GetRptOutFgSumAsync(mst, partcode, fromdate, todate);
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.MST = mst ?? "";
        ViewBag.PartCode = partcode ?? "";
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.TotalQtyOut = totalQty;
        return View("RptInvF_InventoryOutFGSum", items);
    }

    [HttpGet]
    public async Task<IActionResult> RptInvF_InventoryInFGSum(
        [FromServices] ITurboBWave7Service w7,
        string? partcode, string? fromdate, string? todate)
    {
        var (items, totalQty) = await w7.GetRptInFgSumAsync(partcode, fromdate, todate);
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.PartCode = partcode ?? "";
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.TotalQtyIn = totalQty;
        return View("RptInvF_InventoryInFGSum", items);
    }

    [HttpGet]
    public async Task<IActionResult> Rpt_Import_Error(
        [FromServices] ITurboBWave7Service w7,
        string? madotsx, string? fromdate, string? todate)
    {
        var (items, totalErr, totalSerial) = await w7.GetRptImportErrorAsync(madotsx, fromdate, todate);
        ViewBag.MaDotSx = madotsx ?? "";
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.TotalQtyErr = totalErr;
        ViewBag.TotalSerial = totalSerial;
        return View("Rpt_Import_Error", items);
    }
}

// ── 12. Mst_Product/ProductOtherInformation ──────────────────────────────────
public partial class Mst_ProductController
{
    [HttpGet]
    public async Task<IActionResult> ProductOtherInformation([FromServices] ITurboBWave7Service w7, string? productCode)
    {
        var res = await w7.GetProductOtherInfoAsync(productCode);
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View("ProductOtherInformation", new ProductOtherInfoViewModel());
        }
        return View("ProductOtherInformation", res.Data!);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProductOtherInformation(
        [FromServices] ITurboBWave7Service w7,
        string productCode, ProductOtherInfoPatch patch)
    {
        patch.FlagSerial = TurboBPagination.FormFlag(Request, "FlagSerial");
        patch.FlagLot = TurboBPagination.FormFlag(Request, "FlagLot");
        var res = await w7.UpdateProductOtherInfoAsync(productCode, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật thông tin mở rộng sản phẩm '{res.Data!.Code}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ProductOtherInformation), new { productCode });
    }
}
