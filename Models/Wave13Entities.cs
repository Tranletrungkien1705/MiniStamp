using System.Text.Json.Serialization;

namespace MiniStamp.Models;

/// <summary>
/// Tệp phương tiện / tài liệu mẫu tem lưu trữ trong thư viện CKFinder nội bộ (port 1:1 ckfinder connector/popup/standalone).
/// </summary>
public class SysMediaFile : IOrgOwned
{
    /// <summary>Khóa chính tự tăng.</summary>
    public int Id { get; set; }

    /// <summary>Khóa tenant nội bộ MiniStamp.</summary>
    [JsonIgnore]
    public Guid OrgId { get; set; }

    /// <summary>Mã định danh tệp duy nhất trong tenant.</summary>
    public string FileCode { get; set; } = "";

    /// <summary>Tên tệp hiển thị (bao gồm phần mở rộng).</summary>
    public string FileName { get; set; } = "";

    /// <summary>Thư mục phân loại (VD: /StampTemplates, /ProductImages, /Logos, /Invoices).</summary>
    public string Folder { get; set; } = "/StampTemplates";

    /// <summary>Kiểu MIME của tệp (image/png, application/pdf, text/html...).</summary>
    public string MimeType { get; set; } = "image/png";

    /// <summary>Kích thước tệp tính theo byte.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Đường dẫn truy cập tệp.</summary>
    public string Url { get; set; } = "";

    /// <summary>Đường dẫn ảnh thu nhỏ (thumbnail).</summary>
    public string? ThumbUrl { get; set; }

    /// <summary>Loại lưu trữ (LOCAL / CLOUD / VIRTUAL).</summary>
    public string StorageType { get; set; } = "LOCAL";

    /// <summary>Người tải lên.</summary>
    public string? UploadedBy { get; set; }

    /// <summary>Thời điểm tải lên UTC (yyyy-MM-dd HH:mm:ss).</summary>
    public string? CreatedDTimeUTC { get; set; }

    /// <summary>Cờ hoạt động (1: hoạt động, 0: ngưng).</summary>
    public string FlagActive { get; set; } = "1";

    /// <summary>Ghi chú mô tả tệp.</summary>
    public string? Remark { get; set; }
}

/// <summary>
/// Nhật ký gửi email thông báo hóa đơn điện tử &amp; đăng ký dịch vụ (port 1:1 SendMail, SendMailActive, SendMailIsDelete, SendMailRegister).
/// </summary>
public class SysEmailLog : IOrgOwned
{
    /// <summary>Khóa chính tự tăng.</summary>
    public int Id { get; set; }

    /// <summary>Khóa tenant nội bộ MiniStamp.</summary>
    [JsonIgnore]
    public Guid OrgId { get; set; }

    /// <summary>Mã mẫu email: SEND_MAIL_INVOICE | SEND_MAIL_ACTIVE | SEND_MAIL_DELETE | SEND_MAIL_REGISTER.</summary>
    public string TemplateCode { get; set; } = "SEND_MAIL_INVOICE";

    /// <summary>Mã số thuế doanh nghiệp liên quan.</summary>
    public string? MST { get; set; }

    /// <summary>Địa chỉ email người nhận.</summary>
    public string RecipientEmail { get; set; } = "";

    /// <summary>Tên đơn vị / người nhận.</summary>
    public string? RecipientName { get; set; }

    /// <summary>Tiêu đề thư.</summary>
    public string Subject { get; set; } = "";

    /// <summary>Nội dung HTML đã kết xuất.</summary>
    public string BodyHtml { get; set; } = "";

    /// <summary>Số tham chiếu (số hóa đơn, mã đơn hàng hoặc mã kích hoạt).</summary>
    public string? RefNo { get; set; }

    /// <summary>Trạng thái gửi: SENT | QUEUED | FAILED.</summary>
    public string Status { get; set; } = "SENT";

    /// <summary>Tài khoản thực hiện gửi.</summary>
    public string? SentBy { get; set; }

    /// <summary>Thời điểm gửi UTC (yyyy-MM-dd HH:mm:ss).</summary>
    public string? SentDTimeUTC { get; set; }
}

/// <summary>
/// Bộ mẫu hóa đơn chuẩn theo quy định thuế &amp; đăng ký doanh nghiệp (port 1:1 1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT).
/// </summary>
public class InvoiceTemplatePreset : IOrgOwned
{
    /// <summary>Khóa chính tự tăng.</summary>
    public int Id { get; set; }

    /// <summary>Khóa tenant nội bộ MiniStamp.</summary>
    [JsonIgnore]
    public Guid OrgId { get; set; }

    /// <summary>Mã mẫu chuẩn: 1VAT | NVAT | MAU1VAT | MAUBASIC | MAUKHX20 | MAUNVAT.</summary>
    public string PresetCode { get; set; } = "";

    /// <summary>Tên mẫu hóa đơn hiển thị.</summary>
    public string PresetName { get; set; } = "";

    /// <summary>Loại thuế suất áp dụng: 1VAT | NVAT | BASIC | CUSTOM.</summary>
    public string VATType { get; set; } = "1VAT";

    /// <summary>Mẫu số hóa đơn mặc định (VD: 01GTKT0/001).</summary>
    public string FormNo { get; set; } = "01GTKT0/001";

    /// <summary>Ký hiệu hóa đơn mặc định (VD: IB/26E).</summary>
    public string SignPattern { get; set; } = "IB/26E";

    /// <summary>Mô tả bố cục &amp; nghiệp vụ áp dụng.</summary>
    public string? LayoutDescription { get; set; }

    /// <summary>Khung HTML thể hiện mẫu hóa đơn.</summary>
    public string PreviewHtml { get; set; } = "";

    /// <summary>Cờ mẫu mặc định (1/0).</summary>
    public string IsDefault { get; set; } = "0";

    /// <summary>Cờ hiệu lực (1/0).</summary>
    public string FlagActive { get; set; } = "1";

    /// <summary>Thời điểm cập nhật cuối UTC.</summary>
    public string? LogLUDTimeUTC { get; set; }

    /// <summary>Người cập nhật cuối.</summary>
    public string? LogLUBy { get; set; }
}
