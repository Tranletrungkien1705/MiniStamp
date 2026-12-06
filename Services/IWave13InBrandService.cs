using MiniStamp.Models;

namespace MiniStamp.Services;

/// <summary>
/// Giao diện dịch vụ SOLID cho 26 màn hình hoàn thiện 100% 2019.6.InBrandCloud:
/// CKFinder Media Manager, ShowPopupLicense, UserMapInventory, BindDataMst_Inventory,
/// Cascading Lookups (Province/District/NNT), Temp_PrintTemp *_BK, Invoice Templates (1VAT/NVAT/Mau*),
/// và Email Templates &amp; Dispatch (SendMail*).
/// </summary>
public interface IWave13InBrandService
{
    // ── 1. CKFinder Media Manager (connector, popup, popups, standalone) ──

    /// <summary>Lấy danh sách tệp phương tiện trong thư viện, lọc theo thư mục và từ khóa.</summary>
    Task<List<SysMediaFile>> GetMediaFilesAsync(string? folder, string? q);

    /// <summary>Thực thi lệnh CKFinder connector (Init, GetFolders, GetFiles, QuickUpload, DeleteFile).</summary>
    Task<BizResult<CkFinderConnectorResult>> ExecuteCkFinderCommandAsync(
        string command, string? folder, string? fileName, string? mimeType, long sizeBytes, string? remark, string actor = "api");

    /// <summary>Tải lên tệp phương tiện mới vào thư viện.</summary>
    Task<BizResult<SysMediaFile>> UploadMediaFileAsync(MediaUploadRequest req, string actor = "api");

    /// <summary>Xóa tệp phương tiện theo ID.</summary>
    Task<BizResult<bool>> DeleteMediaFileAsync(int id);

    // ── 2. License Store (ShowPopupLicense) ──

    /// <summary>Lấy danh sách gói bản quyền OS_Inos_Package phục vụ ShowPopupLicense.</summary>
    Task<List<OSInosPackage>> GetLicensePackagesAsync(string? orgId);

    /// <summary>Tính tạm tính, chiết khấu và tổng thanh toán cho giỏ gói License.</summary>
    Task<BizResult<LicenseCalcSummary>> CalculateLicenseOrderAsync(LicensePurchaseRequest req);

    /// <summary>Mua và kích hoạt gói License cho tổ chức/MST (cập nhật InosLicOrder + InvoiceLicense + MstNNT).</summary>
    Task<BizResult<LicensePurchaseResult>> PurchaseLicenseBundleAsync(LicensePurchaseRequest req, string actor = "api");

    // ── 3. User-Inventory Mapping & BindDataMst_Inventory ──

    /// <summary>Tìm kiếm danh sách kho có phân trang (port 1:1 BindDataMst_Inventory.cshtml).</summary>
    Task<(List<MstInventory> Items, int Total)> SearchInventoriesPagedAsync(
        string? q, string? invType, string? flagActive, int page = 0, int pageSize = 20);

    /// <summary>Lấy danh sách người dùng kèm trạng thái gán vào kho cụ thể (port 1:1 GetUserMapInventory.cshtml).</summary>
    Task<BizResult<UserMapInventoryViewModel>> GetUserMapInventoryAsync(string invCode);

    /// <summary>Lưu phân quyền danh sách User được phép thao tác trên kho.</summary>
    Task<BizResult<List<MstUserMapInventory>>> SaveUserMapInventoryAsync(string invCode, List<string> userCodes, string actor = "api");

    // ── 4. Cascading Lookups (LoadProvince, LoadDistrict, LoadMst_DistrictInSolution, LoadMst_NNT) ──

    /// <summary>Tải danh sách Tỉnh/Thành phố đang hoạt động.</summary>
    Task<List<MstProvince>> LoadProvincesAsync(string? q);

    /// <summary>Tải danh sách Quận/Huyện theo mã Tỉnh/Thành phố.</summary>
    Task<List<MstDistrict>> LoadDistrictsAsync(string? provinceCode, string? q);

    /// <summary>Tải danh sách Người nộp thuế / Doanh nghiệp (Mst_NNT) đang hoạt động.</summary>
    Task<List<MstNNT>> LoadMstNntsAsync(string? mst, string? q);

    // ── 5. Temp_PrintTemp *_BK (Index_BK, Create_BK, Detail_BK, Update_BK) ──

    /// <summary>Tra cứu danh sách mẫu tem in *_BK có phân trang và lọc theo loại tem.</summary>
    Task<(List<TempPrintTemp> Items, int Total)> SearchPrintTempsBkAsync(string? q, string? tempType, string? status, int page = 0, int pageSize = 20);

    /// <summary>Lấy chi tiết 1 mẫu tem in *_BK theo Id hoặc PrintTempCode.</summary>
    Task<BizResult<TempPrintTemp>> GetPrintTempBkAsync(string idOrCode);

    /// <summary>Tạo mới mẫu tem in từ màn hình Create_BK.</summary>
    Task<BizResult<TempPrintTemp>> CreatePrintTempBkAsync(PrintTempBkCreateRequest req, string actor = "api");

    /// <summary>Cập nhật mẫu tem in từ màn hình Update_BK.</summary>
    Task<BizResult<TempPrintTemp>> UpdatePrintTempBkAsync(int id, PrintTempPatch patch, string actor = "api");

    // ── 6. Invoice Template Presets (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT) ──

    /// <summary>Lấy danh sách 6 bộ mẫu hóa đơn chuẩn.</summary>
    Task<List<InvoiceTemplatePreset>> GetInvoiceTemplatePresetsAsync();

    /// <summary>Kết xuất HTML xem trước mẫu hóa đơn gắn với thông tin thật của Mst_NNT.</summary>
    Task<BizResult<InvoiceTemplatePreviewDto>> RenderInvoiceTemplatePreviewAsync(string presetCode, string? mst);

    /// <summary>Áp dụng mẫu hóa đơn chuẩn vào danh mục Invoice_TempInvoice của doanh nghiệp.</summary>
    Task<BizResult<InvoiceTempInvoice>> ApplyInvoiceTemplatePresetAsync(string presetCode, string mst, string? formNo, string? sign, string actor = "api");

    // ── 7. Email Templates & Dispatch Log (SendMail, SendMailActive, SendMailIsDelete, SendMailRegister) ──

    /// <summary>Lấy danh sách 4 mẫu email thông báo chuẩn.</summary>
    List<EmailTemplateDefinition> GetEmailTemplateDefinitions();

    /// <summary>Kết xuất nội dung email xem trước theo mẫu và tham số.</summary>
    Task<BizResult<EmailRenderedPreview>> PreviewEmailTemplateAsync(string templateCode, EmailPreviewRequest req);

    /// <summary>Gửi và ghi nhật ký email thông báo vào SysEmailLogs.</summary>
    Task<BizResult<SysEmailLog>> SendEmailNotificationAsync(SendEmailRequest req, string actor = "api");

    /// <summary>Tra cứu nhật ký email đã gửi.</summary>
    Task<List<SysEmailLog>> GetEmailLogsAsync(string? templateCode, string? mst, string? q);
}

/// <summary>Yêu cầu tải lên tệp phương tiện mới vào thư viện CKFinder nội bộ.</summary>
public class MediaUploadRequest
{
    /// <summary>Tên tệp (VD: tem-npk-2026.png).</summary>
    public string FileName { get; set; } = "";

    /// <summary>Thư mục đích (VD: /StampTemplates).</summary>
    public string? Folder { get; set; } = "/StampTemplates";

    /// <summary>Kiểu MIME.</summary>
    public string? MimeType { get; set; }

    /// <summary>Kích thước byte.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Đường dẫn URL tùy chỉnh (nếu có).</summary>
    public string? Url { get; set; }

    /// <summary>Ghi chú mô tả.</summary>
    public string? Remark { get; set; }
}

/// <summary>Kết quả thực thi lệnh CKFinder connector.</summary>
public record CkFinderConnectorResult(
    string Command,
    string CurrentFolder,
    List<string> Folders,
    List<SysMediaFile> Files,
    SysMediaFile? AffectedFile);

/// <summary>Dòng gói License trong giỏ mua ShowPopupLicense.</summary>
public class LicenseCartItem
{
    /// <summary>Mã gói giải pháp OS_Inos_Package.</summary>
    public string PackageId { get; set; } = "";

    /// <summary>Số lượng gói cần mua.</summary>
    public int Qty { get; set; } = 1;
}

/// <summary>Yêu cầu tính giá / mua gói bản quyền từ ShowPopupLicense.</summary>
public class LicensePurchaseRequest
{
    /// <summary>Mã số thuế doanh nghiệp mua gói.</summary>
    public string MST { get; set; } = "0106881234";

    /// <summary>OrgID giải pháp.</summary>
    public string? OrgIdRef { get; set; } = "ORG001";

    /// <summary>Mã giảm giá (tùy chọn, VD: INBRAND10).</summary>
    public string? DiscountCode { get; set; }

    /// <summary>Phương thức thanh toán: VNPAY | BANK | CASH.</summary>
    public string? PaymentMethod { get; set; } = "VNPAY";

    /// <summary>Danh sách gói cần mua.</summary>
    public List<LicenseCartItem> Items { get; set; } = [];
}

/// <summary>Chi tiết 1 dòng tính giá gói License.</summary>
public record LicenseCalcLine(string PackageId, string PackageName, int Qty, decimal UnitPrice, decimal Amount, bool IsDiscountable);

/// <summary>Tổng hợp tạm tính và giảm giá của giỏ gói License.</summary>
public record LicenseCalcSummary(
    decimal TotalAmount,
    decimal DiscountRate,
    decimal DiscountAmount,
    decimal TotalCost,
    List<LicenseCalcLine> Lines);

/// <summary>Kết quả hoàn tất mua gói License.</summary>
public record LicensePurchaseResult(
    InosLicOrder Order,
    LicenseCalcSummary Summary,
    decimal NewInvoiceQuota,
    int NewStampQuota);

/// <summary>Thông tin 1 người dùng kèm trạng thái gán kho.</summary>
public record UserInventoryMapItem(string UserCode, string UserName, string? Position, string? PhoneNo, bool Assigned);

/// <summary>Mô hình dữ liệu màn hình phân quyền User - Kho (GetUserMapInventory).</summary>
public record UserMapInventoryViewModel(string InvCode, string InvName, List<UserInventoryMapItem> Users);

/// <summary>Yêu cầu lưu gán danh sách User vào Kho.</summary>
public class SaveUserMapInventoryRequest
{
    /// <summary>Mã kho được gán.</summary>
    public string InvCode { get; set; } = "";

    /// <summary>Danh sách UserCode được cấp quyền.</summary>
    public List<string> UserCodes { get; set; } = [];
}

/// <summary>Yêu cầu tạo mẫu tem in từ màn hình Create_BK.</summary>
public class PrintTempBkCreateRequest
{
    /// <summary>Mã mẫu tem in duy nhất.</summary>
    public string PrintTempCode { get; set; } = "";

    /// <summary>Tên hoặc mô tả mẫu tem.</summary>
    public string? PrintTempName { get; set; }

    /// <summary>Mô tả chi tiết mẫu tem.</summary>
    public string? PrintTempDesc { get; set; }

    /// <summary>Loại mẫu tem (TEM40X30, TEM25X25...).</summary>
    public string? TempType { get; set; } = "TEM40X30";

    /// <summary>Chất liệu tem.</summary>
    public string? StampMaterial { get; set; } = "Decal vỡ chống bóc";

    /// <summary>Cờ có mã PIN phủ cào (1/0).</summary>
    public string? FlagPIN { get; set; } = "1";

    /// <summary>Đường dẫn tệp mẫu PDF/ảnh.</summary>
    public string? TempFilePath { get; set; }

    /// <summary>Ngày tạo hiển thị.</summary>
    public string? CreateDTimeUTC { get; set; }

    /// <summary>Ghi chú.</summary>
    public string? Remark { get; set; }
}

/// <summary>Kết quả xem trước mẫu hóa đơn gắn dữ liệu NNT thật.</summary>
public record InvoiceTemplatePreviewDto(
    string PresetCode,
    string PresetName,
    string VATType,
    string FormNo,
    string SignPattern,
    string LayoutDescription,
    string MST,
    string NNTFullName,
    string NNTAddress,
    string RenderedHtml);

/// <summary>Yêu cầu áp dụng mẫu hóa đơn vào doanh nghiệp.</summary>
public class ApplyInvoiceTemplateRequest
{
    /// <summary>Mã số thuế doanh nghiệp.</summary>
    public string MST { get; set; } = "0106881234";

    /// <summary>Mẫu số hóa đơn tùy chỉnh.</summary>
    public string? FormNo { get; set; }

    /// <summary>Ký hiệu hóa đơn tùy chỉnh.</summary>
    public string? Sign { get; set; }
}

/// <summary>Định nghĩa 1 mẫu email thông báo chuẩn.</summary>
public record EmailTemplateDefinition(string TemplateCode, string Title, string SourceView, string Description);

/// <summary>Tham số kết xuất xem trước mẫu email.</summary>
public class EmailPreviewRequest
{
    /// <summary>Mã số thuế doanh nghiệp.</summary>
    public string? MST { get; set; }

    /// <summary>Tên người nhận / doanh nghiệp.</summary>
    public string? RecipientName { get; set; }

    /// <summary>Email người nhận.</summary>
    public string? RecipientEmail { get; set; }

    /// <summary>Số hóa đơn / mã đơn hàng tham chiếu.</summary>
    public string? RefNo { get; set; }

    /// <summary>Mẫu số hóa đơn.</summary>
    public string? FormNo { get; set; }

    /// <summary>Ký hiệu hóa đơn.</summary>
    public string? Sign { get; set; }

    /// <summary>Mã tra cứu hóa đơn.</summary>
    public string? LookupCode { get; set; }
}

/// <summary>Kết quả kết xuất xem trước email.</summary>
public record EmailRenderedPreview(string TemplateCode, string Subject, string BodyHtml);

/// <summary>Yêu cầu gửi email thông báo và lưu nhật ký SysEmailLogs.</summary>
public class SendEmailRequest : EmailPreviewRequest
{
    /// <summary>Mã mẫu email: SEND_MAIL_INVOICE | SEND_MAIL_ACTIVE | SEND_MAIL_DELETE | SEND_MAIL_REGISTER.</summary>
    public string TemplateCode { get; set; } = "SEND_MAIL_INVOICE";
}
