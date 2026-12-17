using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// API JSON mỏng (Thin Controller) cho 26 màn hình hoàn thiện 100% 2019.6.InBrandCloud (Wave 13).
/// Tuân thủ SOLID: chỉ điều hướng request tới IWave13InBrandService &amp; IInBrandBizService và chuẩn hóa HTTP response.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/w13")]
[Produces("application/json")]
public class ApiV1Wave13Controller(IWave13InBrandService w13, IInBrandBizService biz) : ControllerBase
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

    // ── 1. CKFinder Media Manager (connector, popup, popups, standalone) ──

    /// <summary>Lấy danh sách tệp phương tiện trong thư viện CKFinder nội bộ.</summary>
    [HttpGet("media")]
    public async Task<IActionResult> ListMedia([FromQuery] string? folder, [FromQuery] string? q)
        => Ok(await w13.GetMediaFilesAsync(folder, q));

    /// <summary>Thực thi lệnh CKFinder Connector (Init, GetFolders, GetFiles, QuickUpload, DeleteFile).</summary>
    [HttpPost("media/connector")]
    public async Task<IActionResult> Connector([FromBody] CkFinderCommandReq req)
        => FromBiz(await w13.ExecuteCkFinderCommandAsync(
            req.Command ?? "GetFiles", req.Folder, req.FileName, req.MimeType, req.SizeBytes, req.Remark, "api"), x => x);

    /// <summary>Tải lên tệp phương tiện mới.</summary>
    [HttpPost("media")]
    public async Task<IActionResult> UploadMedia([FromBody] MediaUploadRequest req)
        => FromBiz(await w13.UploadMediaFileAsync(req, "api"), x => x);

    /// <summary>Xóa tệp phương tiện theo ID.</summary>
    [HttpDelete("media/{id:int}")]
    public async Task<IActionResult> DeleteMedia(int id)
        => FromBiz(await w13.DeleteMediaFileAsync(id), ok => new { ok, id });

    // ── 2. License Store (ShowPopupLicense) ──

    /// <summary>Lấy danh sách gói bản quyền OS_Inos_Package.</summary>
    [HttpGet("license/packages")]
    public async Task<IActionResult> GetLicensePackages([FromQuery] string? orgId)
        => Ok(await w13.GetLicensePackagesAsync(orgId));

    /// <summary>Tính tạm tính và chiết khấu giỏ gói License.</summary>
    [HttpPost("license/calculate")]
    public async Task<IActionResult> CalculateLicense([FromBody] LicensePurchaseRequest req)
        => FromBiz(await w13.CalculateLicenseOrderAsync(req), x => x);

    /// <summary>Mua và kích hoạt gói bản quyền từ ShowPopupLicense.</summary>
    [HttpPost("license/purchase")]
    public async Task<IActionResult> PurchaseLicense([FromBody] LicensePurchaseRequest req)
        => FromBiz(await w13.PurchaseLicenseBundleAsync(req, "api"), x => x);

    // ── 3. User-Inventory Mapping & BindDataMst_Inventory ──

    /// <summary>Tìm kiếm danh sách kho có phân trang (port 1:1 BindDataMst_Inventory.cshtml).</summary>
    [HttpGet("inventories/bind-data")]
    public async Task<IActionResult> BindDataInventories(
        [FromQuery] string? q, [FromQuery] string? invType, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w13.SearchInventoriesPagedAsync(q, invType, flagActive, page, pageSize);
        return Ok(new { items, total, page, pageSize });
    }

    /// <summary>Lấy danh sách User kèm trạng thái gán vào kho (port 1:1 GetUserMapInventory.cshtml).</summary>
    [HttpGet("user-map-inventory")]
    public async Task<IActionResult> GetUserMapInventory([FromQuery] string invCode)
        => FromBiz(await w13.GetUserMapInventoryAsync(invCode), x => x);

    /// <summary>Lưu danh sách User được phép thao tác trên kho.</summary>
    [HttpPost("user-map-inventory")]
    public async Task<IActionResult> SaveUserMapInventory([FromBody] SaveUserMapInventoryRequest req)
        => FromBiz(await w13.SaveUserMapInventoryAsync(req.InvCode, req.UserCodes, "api"),
            list => new { invCode = req.InvCode, assignedCount = list.Count, items = list });

    // ── 4. Cascading Lookups (Province / District / Mst_NNT) ──

    /// <summary>Tải danh sách Tỉnh/Thành phố (LoadProvince).</summary>
    [HttpGet("lookups/provinces")]
    public async Task<IActionResult> LoadProvinces([FromQuery] string? q)
        => Ok(await w13.LoadProvincesAsync(q));

    /// <summary>Tải danh sách Quận/Huyện theo Tỉnh/TP (LoadDistrict / LoadMst_DistrictInSolution).</summary>
    [HttpGet("lookups/districts")]
    public async Task<IActionResult> LoadDistricts([FromQuery] string? provinceCode, [FromQuery] string? q)
        => Ok(await w13.LoadDistrictsAsync(provinceCode, q));

    /// <summary>Tải danh sách Doanh nghiệp / Người nộp thuế (LoadMst_NNT).</summary>
    [HttpGet("lookups/nnts")]
    public async Task<IActionResult> LoadNnts([FromQuery] string? mst, [FromQuery] string? q)
        => Ok(await w13.LoadMstNntsAsync(mst, q));

    // ── 5. Temp_PrintTemp *_BK (Index_BK, Create_BK, Detail_BK, Update_BK) ──

    /// <summary>Tra cứu mẫu tem in *_BK có phân trang.</summary>
    [HttpGet("print-temps-bk")]
    public async Task<IActionResult> ListPrintTempsBk(
        [FromQuery] string? q, [FromQuery] string? tempType, [FromQuery] string? status,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w13.SearchPrintTempsBkAsync(q, tempType, status, page, pageSize);
        return Ok(new { items, total, page, pageSize });
    }

    /// <summary>Lấy chi tiết mẫu tem in *_BK.</summary>
    [HttpGet("print-temps-bk/{idOrCode}")]
    public async Task<IActionResult> GetPrintTempBk(string idOrCode)
        => FromBiz(await w13.GetPrintTempBkAsync(idOrCode), x => x);

    /// <summary>Tạo mới mẫu tem in *_BK.</summary>
    [HttpPost("print-temps-bk")]
    public async Task<IActionResult> CreatePrintTempBk([FromBody] PrintTempBkCreateRequest req)
        => FromBiz(await w13.CreatePrintTempBkAsync(req, "api"), x => x);

    /// <summary>Cập nhật mẫu tem in *_BK.</summary>
    [HttpPut("print-temps-bk/{id:int}")]
    public async Task<IActionResult> UpdatePrintTempBk(int id, [FromBody] PrintTempPatch patch)
        => FromBiz(await w13.UpdatePrintTempBkAsync(id, patch, "api"), x => x);

    // ── 6. Invoice Template Presets (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT) ──

    /// <summary>Lấy danh sách 6 bộ mẫu hóa đơn chuẩn.</summary>
    [HttpGet("invoice-templates")]
    public async Task<IActionResult> ListInvoiceTemplates()
        => Ok(await w13.GetInvoiceTemplatePresetsAsync());

    /// <summary>Xem trước HTML mẫu hóa đơn gắn thông tin Mst_NNT thật.</summary>
    [HttpGet("invoice-templates/{presetCode}/preview")]
    public async Task<IActionResult> PreviewInvoiceTemplate(string presetCode, [FromQuery] string? mst)
        => FromBiz(await w13.RenderInvoiceTemplatePreviewAsync(presetCode, mst), x => x);

    /// <summary>Áp dụng mẫu hóa đơn vào danh mục Invoice_TempInvoice.</summary>
    [HttpPost("invoice-templates/{presetCode}/apply")]
    public async Task<IActionResult> ApplyInvoiceTemplate(string presetCode, [FromBody] ApplyInvoiceTemplateRequest req)
        => FromBiz(await w13.ApplyInvoiceTemplatePresetAsync(presetCode, req.MST, req.FormNo, req.Sign, "api"), x => x);

    // ── 7. Email Templates & Dispatch Log (SendMail*) ──

    /// <summary>Lấy danh sách 4 mẫu email thông báo chuẩn.</summary>
    [HttpGet("email-templates")]
    public IActionResult ListEmailTemplates()
        => Ok(w13.GetEmailTemplateDefinitions());

    /// <summary>Kết xuất xem trước nội dung email.</summary>
    [HttpPost("email-templates/preview")]
    public async Task<IActionResult> PreviewEmail([FromBody] SendEmailRequest req)
        => FromBiz(await w13.PreviewEmailTemplateAsync(req.TemplateCode, req), x => x);

    /// <summary>Gửi email thông báo và ghi nhật ký SysEmailLogs.</summary>
    [HttpPost("email-templates/send")]
    public async Task<IActionResult> SendEmail([FromBody] SendEmailRequest req)
        => FromBiz(await w13.SendEmailNotificationAsync(req, "api"), x => x);

    /// <summary>Tra cứu nhật ký email đã gửi.</summary>
    [HttpGet("email-templates/logs")]
    public async Task<IActionResult> GetEmailLogs([FromQuery] string? templateCode, [FromQuery] string? mst, [FromQuery] string? q)
        => Ok(await w13.GetEmailLogsAsync(templateCode, mst, q));

    /// <summary>Lưu chứng từ xuất chéo kho (ExportCross) qua API Wave 13.</summary>
    [HttpPost("export-cross")]
    public async Task<IActionResult> SaveExportCross([FromBody] ExportCrossLinesSaveRequest req)
        => FromBiz(await biz.SaveExportCrossLinesAsync(req, "api"), x => x);
}

/// <summary>DTO yêu cầu gửi tới CKFinder connector.</summary>
public class CkFinderCommandReq
{
    /// <summary>Tên lệnh: Init | GetFolders | GetFiles | QuickUpload | DeleteFile.</summary>
    public string? Command { get; set; }

    /// <summary>Thư mục hiện tại.</summary>
    public string? Folder { get; set; }

    /// <summary>Tên tệp (cho QuickUpload / DeleteFile).</summary>
    public string? FileName { get; set; }

    /// <summary>Kiểu MIME.</summary>
    public string? MimeType { get; set; }

    /// <summary>Kích thước tệp.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Ghi chú.</summary>
    public string? Remark { get; set; }
}
