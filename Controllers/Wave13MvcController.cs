using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Controller MVC Razor mỏng (Thin Controller) phục vụ 26 màn hình Razor port 1:1 từ 2019.6.InBrandCloud (Wave 13).
/// </summary>
public class Wave13MvcController(IWave13InBrandService w13, AppDbContext db) : Controller
{
    // ── 1..4: CKFinder Media Manager ────────────────────────────────────────

    /// <summary>Trang CKFinder Connector (port 1:1 connector.aspx).</summary>
    [HttpGet("/Media/Connector")]
    public async Task<IActionResult> Connector(string? folder, string? q)
    {
        ViewBag.Folder = folder ?? "/StampTemplates";
        ViewBag.Query = q ?? "";
        var files = await w13.GetMediaFilesAsync(folder, q);
        return View("~/Views/Media/Connector.cshtml", files);
    }

    /// <summary>Trang chọn 1 tệp CKFinder Popup (port 1:1 popup.aspx).</summary>
    [HttpGet("/Media/Popup")]
    public async Task<IActionResult> Popup(string? folder)
    {
        ViewBag.Folder = folder ?? "/StampTemplates";
        var files = await w13.GetMediaFilesAsync(folder, null);
        return View("~/Views/Media/Popup.cshtml", files);
    }

    /// <summary>Trang chọn nhiều tệp CKFinder Popups (port 1:1 popups.aspx).</summary>
    [HttpGet("/Media/Popups")]
    public async Task<IActionResult> Popups(string? folder)
    {
        ViewBag.Folder = folder ?? "/StampTemplates";
        var files = await w13.GetMediaFilesAsync(folder, null);
        return View("~/Views/Media/Popups.cshtml", files);
    }

    /// <summary>Trang trình quản lý tệp độc lập CKFinder Standalone (port 1:1 standalone.aspx).</summary>
    [HttpGet("/Media/Standalone")]
    public async Task<IActionResult> Standalone(string? folder, string? q)
    {
        ViewBag.Folder = folder ?? "/StampTemplates";
        ViewBag.Query = q ?? "";
        var files = await w13.GetMediaFilesAsync(folder, q);
        return View("~/Views/Media/Standalone.cshtml", files);
    }

    // ── 5..6 & 16..19: Invoice & Register Templates ─────────────────────────

    /// <summary>Mẫu hóa đơn 1 thuế suất preset (port 1:1 Invoice_Invoice/1VAT.cshtml — preset gallery).</summary>
    [HttpGet("/Wave13/Invoice/1VAT")]
    public async Task<IActionResult> Template1Vat(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("1VAT", mst);
        return View("~/Views/Invoice_Invoice/1VAT_Preset.cshtml", res.Data);
    }

    /// <summary>Mẫu hóa đơn nhiều thuế suất (port 1:1 Invoice_Invoice/NVAT.cshtml).</summary>
    [HttpGet("/Invoice_Invoice/NVAT")]
    public async Task<IActionResult> TemplateNVat(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("NVAT", mst);
        return View("~/Views/Invoice_Invoice/NVAT.cshtml", res.Data);
    }

    /// <summary>Mẫu đăng ký hóa đơn 1 VAT (port 1:1 Register/Mau1VAT.cshtml).</summary>
    [HttpGet("/Register/Mau1VAT")]
    public async Task<IActionResult> Mau1VAT(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("MAU1VAT", mst);
        return View("~/Views/Register/Mau1VAT.cshtml", res.Data);
    }

    /// <summary>Mẫu đăng ký hóa đơn cơ bản (port 1:1 Register/MauBasic.cshtml).</summary>
    [HttpGet("/Register/MauBasic")]
    public async Task<IActionResult> MauBasic(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("MAUBASIC", mst);
        return View("~/Views/Register/MauBasic.cshtml", res.Data);
    }

    /// <summary>Mẫu đăng ký hóa đơn X20 (port 1:1 Register/MauKHX20.cshtml).</summary>
    [HttpGet("/Register/MauKHX20")]
    public async Task<IActionResult> MauKHX20(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("MAUKHX20", mst);
        return View("~/Views/Register/MauKHX20.cshtml", res.Data);
    }

    /// <summary>Mẫu đăng ký hóa đơn nhiều VAT (port 1:1 Register/MauNVAT.cshtml).</summary>
    [HttpGet("/Register/MauNVAT")]
    public async Task<IActionResult> MauNVAT(string? mst)
    {
        var res = await w13.RenderInvoiceTemplatePreviewAsync("MAUNVAT", mst);
        return View("~/Views/Register/MauNVAT.cshtml", res.Data);
    }

    // ── 7..10: Cascading Lookups ─────────────────────────────────────────────

    /// <summary>Partial tải danh sách Tỉnh/TP (port 1:1 Invoice_Invoice/LoadProvince.cshtml).</summary>
    [HttpGet("/Invoice_Invoice/LoadProvince")]
    public async Task<IActionResult> LoadProvince(string? q)
        => View("~/Views/Invoice_Invoice/LoadProvince.cshtml", await w13.LoadProvincesAsync(q));

    /// <summary>Partial tải danh sách Quận/Huyện theo Tỉnh (port 1:1 Invoice_Invoice/LoadDistrict.cshtml).</summary>
    [HttpGet("/Invoice_Invoice/LoadDistrict")]
    public async Task<IActionResult> LoadDistrict(string? provinceCode, string? q)
        => View("~/Views/Invoice_Invoice/LoadDistrict.cshtml", await w13.LoadDistrictsAsync(provinceCode, q));

    /// <summary>Partial tải Quận/Huyện trong giải pháp (port 1:1 AdminBase/LoadMst_DistrictInSolution.cshtml).</summary>
    [HttpGet("/AdminBase/LoadMst_DistrictInSolution")]
    public async Task<IActionResult> LoadMst_DistrictInSolution(string? provinceCode, string? q)
        => View("~/Views/AdminBase/LoadMst_DistrictInSolution.cshtml", await w13.LoadDistrictsAsync(provinceCode, q));

    /// <summary>Partial tải danh sách NNT (port 1:1 LoadData/LoadMst_NNT.cshtml).</summary>
    [HttpGet("/LoadData/LoadMst_NNT")]
    public async Task<IActionResult> LoadMst_NNT(string? mst, string? q)
        => View("~/Views/LoadData/LoadMst_NNT.cshtml", await w13.LoadMstNntsAsync(mst, q));

    // ── 11..12: Inventory BindData & UserMapInventory ────────────────────────

    /// <summary>Danh sách kho phân trang (port 1:1 Mst_Inventory/BindDataMst_Inventory.cshtml).</summary>
    [HttpGet("/Mst_Inventory/BindDataMst_Inventory")]
    public async Task<IActionResult> BindDataMst_Inventory(string? q, string? invType, int page = 0, int recordcount = 20)
    {
        var (items, total) = await w13.SearchInventoriesPagedAsync(q, invType, null, page, recordcount);
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.Total = total;
        ViewBag.Query = q ?? "";
        return View("~/Views/Mst_Inventory/BindDataMst_Inventory.cshtml", items);
    }

    /// <summary>Gán người dùng vào kho (port 1:1 Mst_UserMapInventory/GetUserMapInventory.cshtml).</summary>
    [HttpGet("/Mst_UserMapInventory/GetUserMapInventory")]
    public async Task<IActionResult> GetUserMapInventory(string? invCode)
    {
        var code = string.IsNullOrWhiteSpace(invCode)
            ? (await db.MstInventories.AsNoTracking().Select(x => x.InvCode).FirstOrDefaultAsync() ?? "KHO.TONG")
            : invCode.Trim();
        var res = await w13.GetUserMapInventoryAsync(code);
        ViewBag.InvCode = code;
        return View("~/Views/Mst_UserMapInventory/GetUserMapInventory.cshtml",
            res.Data ?? new UserMapInventoryViewModel(code, code, []));
    }

    // ── 13..16: Temp_PrintTemp *_BK ──────────────────────────────────────────

    /// <summary>Danh sách mẫu tem in *_BK (port 1:1 Temp_PrintTemp/Index_BK.cshtml).</summary>
    [HttpGet("/Temp_PrintTemp/Index_BK")]
    public async Task<IActionResult> Index_BK(string? q, string? tempType, int page = 0, int recordcount = 20)
    {
        var (items, total) = await w13.SearchPrintTempsBkAsync(q, tempType, null, page, recordcount);
        ViewBag.Total = total;
        ViewBag.Query = q ?? "";
        return View("~/Views/Temp_PrintTemp/Index_BK.cshtml", items);
    }

    /// <summary>Tạo mới mẫu tem in *_BK (port 1:1 Temp_PrintTemp/Create_BK.cshtml).</summary>
    [HttpGet("/Temp_PrintTemp/Create_BK")]
    public IActionResult Create_BK()
    {
        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return View("~/Views/Temp_PrintTemp/Create_BK.cshtml", new TempPrintTemp { PrintTempCode = $"TMP-{DateTime.UtcNow:yyMMddHHmm}" });
    }

    /// <summary>Chi tiết mẫu tem in *_BK (port 1:1 Temp_PrintTemp/Detail_BK.cshtml).</summary>
    [HttpGet("/Temp_PrintTemp/Detail_BK")]
    public async Task<IActionResult> Detail_BK(string? id)
    {
        var key = string.IsNullOrWhiteSpace(id)
            ? (await db.PrintTemps.AsNoTracking().Select(x => x.PrintTempCode).FirstOrDefaultAsync() ?? "")
            : id;
        var res = await w13.GetPrintTempBkAsync(key);
        return View("~/Views/Temp_PrintTemp/Detail_BK.cshtml", res.Data ?? new TempPrintTemp());
    }

    /// <summary>Cập nhật mẫu tem in *_BK (port 1:1 Temp_PrintTemp/Update_BK.cshtml).</summary>
    [HttpGet("/Temp_PrintTemp/Update_BK")]
    public async Task<IActionResult> Update_BK(string? id)
    {
        var key = string.IsNullOrWhiteSpace(id)
            ? (await db.PrintTemps.AsNoTracking().Select(x => x.PrintTempCode).FirstOrDefaultAsync() ?? "")
            : id;
        var res = await w13.GetPrintTempBkAsync(key);
        return View("~/Views/Temp_PrintTemp/Update_BK.cshtml", res.Data ?? new TempPrintTemp());
    }

    // ── 17: ExportCross ──────────────────────────────────────────────────────

    /// <summary>Phiếu xuất chéo kho (port 1:1 InvF_InventoryOut/ExportCross.cshtml).</summary>
    [HttpGet("/InvF_InventoryOut/ExportCross")]
    public async Task<IActionResult> ExportCross(string? ifInvOutNo)
    {
        var covers = string.IsNullOrWhiteSpace(ifInvOutNo)
            ? await db.InvFInventoryOutCovers.AsNoTracking().OrderByDescending(x => x.Id).Take(30).ToListAsync()
            : await db.InvFInventoryOutCovers.AsNoTracking().Where(x => x.IF_InvOutNo == ifInvOutNo.Trim()).ToListAsync();
        ViewBag.IfInvOutNo = ifInvOutNo ?? covers.FirstOrDefault()?.IF_InvOutNo ?? "PXK20260001";
        return View("~/Views/InvF_InventoryOut/ExportCross.cshtml", covers);
    }

    // ── 18: License Popup ────────────────────────────────────────────────────

    /// <summary>Popup mua gói License (port 1:1 License/ShowPopupLicense.cshtml).</summary>
    [HttpGet("/License/ShowPopupLicense")]
    public async Task<IActionResult> ShowPopupLicense(string? orgId)
    {
        ViewBag.OrgId = orgId ?? "ORG001";
        var packages = await w13.GetLicensePackagesAsync(orgId);
        return View("~/Views/License/ShowPopupLicense.cshtml", packages);
    }

    // ── 22..25: Email Templates ──────────────────────────────────────────────

    /// <summary>Mẫu email hướng dẫn nhận hóa đơn (port 1:1 Register/SendMail.cshtml).</summary>
    [HttpGet("/Register/SendMail")]
    public async Task<IActionResult> SendMail(string? mst)
    {
        var res = await w13.PreviewEmailTemplateAsync("SEND_MAIL_INVOICE", new EmailPreviewRequest { MST = mst });
        return View("~/Views/Register/SendMail.cshtml", res.Data);
    }

    /// <summary>Mẫu email kích hoạt tài khoản (port 1:1 Register/SendMailActive.cshtml).</summary>
    [HttpGet("/Register/SendMailActive")]
    public async Task<IActionResult> SendMailActive(string? mst)
    {
        var res = await w13.PreviewEmailTemplateAsync("SEND_MAIL_ACTIVE", new EmailPreviewRequest { MST = mst });
        return View("~/Views/Register/SendMailActive.cshtml", res.Data);
    }

    /// <summary>Mẫu email thông báo xóa hóa đơn (port 1:1 Register/SendMailIsDelete.cshtml).</summary>
    [HttpGet("/Register/SendMailIsDelete")]
    public async Task<IActionResult> SendMailIsDelete(string? mst)
    {
        var res = await w13.PreviewEmailTemplateAsync("SEND_MAIL_DELETE", new EmailPreviewRequest { MST = mst });
        return View("~/Views/Register/SendMailIsDelete.cshtml", res.Data);
    }

    /// <summary>Mẫu email xác nhận đăng ký dịch vụ (port 1:1 Register/SendMailRegister.cshtml).</summary>
    [HttpGet("/Register/SendMailRegister")]
    public async Task<IActionResult> SendMailRegister(string? mst)
    {
        var res = await w13.PreviewEmailTemplateAsync("SEND_MAIL_REGISTER", new EmailPreviewRequest { MST = mst });
        return View("~/Views/Register/SendMailRegister.cshtml", res.Data);
    }
}
