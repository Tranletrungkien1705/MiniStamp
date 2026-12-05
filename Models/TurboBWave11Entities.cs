using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 11 FINAL-B — 12 màn hình cuối cùng 1:1 từ 2019.6.InBrandCloud
// Tách file riêng để không xung đột W1–W10.
// ═════════════════════════════════════════════════════════════════════════════

// ── Mở rộng SysUser phục vụ Sys_User/Index.cshtml (V21 Sys_User.cs:36,46-48,58) ──
public partial class SysUser
{
    public string? CustomerCodeSys { get; set; }       // Mã khách hàng hệ thống (:46)
    public string? CustomerCode { get; set; }          // Mã khách hàng (:47)
    public string? CustomerName { get; set; }          // Tên khách hàng (:48)
    public string? Avatar { get; set; }                // Ảnh đại diện nội bộ (:36)
    public string? ACAvatar { get; set; }              // Ảnh đại diện tài khoản tập trung (:58)
}

// ── 4. Đối tượng Menu/Button/Func ReportServer (port 1:1 từ RptSv_Sys_Object.cs:9-20, 9 cột) ──
public class RptSvSysObject : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ObjectCode { get; set; } = "";       // Mã đối tượng Menu/Button/Func (:11)
    public string? NetworkID { get; set; }             // Mã mạng lưới (:12)
    public string ObjectName { get; set; } = "";       // Tên/Mô tả đối tượng (:13)
    public string? ServiceCode { get; set; } = "RPTSV"; // Mã dịch vụ (:14)
    public string ObjectType { get; set; } = "MENU";   // Loại đối tượng: MENU / BUTTON / FUNC (:15)
    public string? FlagExecModal { get; set; } = "0";  // Cờ mở modal popup 1/0 (:16)
    public string? FlagActive { get; set; } = "1";     // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:18)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:19)
}

// ── 5 & 6. Nhóm người dùng ReportServer (port 1:1 từ RptSv_Sys_Group.cs:9-20, 5 cột) ──
public class RptSvSysGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";        // Mã nhóm người dùng ReportServer (:11)
    public string GroupName { get; set; } = "";        // Tên nhóm người dùng ReportServer (:13)
    public string? FlagActive { get; set; } = "1";     // Trạng thái hoạt động 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:19)
}

// ── 5 & 6b. Người dùng trong nhóm ReportServer (port 1:1 từ RptSv_Sys_UserInGroup.cs:9-23, 6 cột) ──
public class RptSvSysUserInGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";        // Mã nhóm ReportServer (:11)
    public string UserCode { get; set; } = "";         // Mã tài khoản ReportServer (:13)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:15)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:17)
    public string? su_UserCode { get; set; }           // Mã người dùng join RptSv_Sys_User (:20)
    public string? su_UserName { get; set; }           // Tên người dùng join RptSv_Sys_User (:22)
}

// ── 4 & 5. Quyền truy cập nhóm ReportServer (port 1:1 từ RptSv_Sys_Access.cs:9-31, 10 cột) ──
public class RptSvSysAccess : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";        // Mã nhóm ReportServer (:11)
    public string ObjectCode { get; set; } = "";       // Mã đối tượng MENU/BUTTON/FUNC (:13)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:15)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:17)
    public string? so_ObjectCode { get; set; }         // Mã đối tượng join (:20)
    public string? so_ObjectName { get; set; }         // Tên đối tượng join (:22)
    public string? so_ServiceCode { get; set; }        // Mã dịch vụ join (:24)
    public string? so_ObjectType { get; set; }         // Loại đối tượng join (:26)
    public string? so_FlagExecModal { get; set; }      // Cờ modal join (:28)
    public string? so_FlagActive { get; set; }         // Cờ hoạt động join (:30)
}

// ── 4b. Ánh xạ FUNC vào Menu ReportServer (port 1:1 từ RptSv_Sys_Access/GetFunction, 4 cột) ──
public class RptSvSysObjectFunction : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string MenuCode { get; set; } = "";         // Mã MENU cha ReportServer
    public string FuncCode { get; set; } = "";         // Mã FUNC được gán vào MENU
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }               // Người cập nhật cuối
}

// ── 7. Tài khoản ReportServer / Đại lý (port 1:1 từ RptSv_Sys_User.cs:9-48, 13 cột) ──
public class RptSvSysUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string UserCode { get; set; } = "";         // Mã đăng nhập tài khoản (:11)
    public string? NetworkID { get; set; }             // Mã mạng lưới (:13)
    public string? DLCode { get; set; }                // Mã đại lý (:15)
    public string UserName { get; set; } = "";         // Họ tên người dùng (:17)
    [JsonIgnore]
    public string? UserPassword { get; set; }          // Mật khẩu đã mã hóa — ẩn khỏi JSON (:19)
    public string? PhoneNo { get; set; }               // Số điện thoại (:23)
    public string? UserID { get; set; }                // ID tài khoản tập trung (:31)
    public string? md_DLBUCode { get; set; }           // Mã đơn vị đại lý join Mst_Dealer (:35)
    public string? md_DLBUPattern { get; set; }        // Mẫu hóa đơn đại lý join Mst_Dealer (:37)
    public string? FlagSysAdmin { get; set; } = "0";   // Cờ quản trị hệ thống 1/0 (:39)
    public string? FlagActive { get; set; } = "1";     // Trạng thái hoạt động 1/0 (:43)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:45)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:47)
}

// ── 8a. Hóa đơn tạm DMS chờ ký số (port 1:1 từ OS_Invoice_InvoiceTemp.cs:9-107, 98 cột) ──
public class OSInvoiceInvoiceTemp : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";      // Số tra cứu hóa đơn (:11)
    public string MST { get; set; } = "";              // Mã số thuế đơn vị bán (:12)
    public string? NetworkID { get; set; }             // Mã mạng lưới (:13)
    public string? RefNo { get; set; }                 // Số tham chiếu (:14)
    public string? FormNo { get; set; }                // Mẫu số hóa đơn (:15)
    public string? Sign { get; set; }                  // Ký hiệu hóa đơn (:16)
    public string? SourceInvoiceCode { get; set; } = "INVOICEROOT"; // Nguồn hóa đơn (:17)
    public string? InvoiceAdjType { get; set; }        // Loại điều chỉnh (:18)
    public string? PaymentMethodCode { get; set; } = "TM/CK"; // Hình thức thanh toán (:19)
    public string? InvoiceType2 { get; set; } = "DMS"; // Loại hóa đơn: DMS / ... (:20)
    public string? InvoiceDateUTC { get; set; }        // Ngày hóa đơn yyyy-MM-dd (:21)
    public string? CustomerNNTCode { get; set; }       // Mã khách hàng NNT (:22)
    public string? CustomerNNTName { get; set; }       // Tên khách hàng (:23)
    public string? CustomerNNTAddress { get; set; }    // Địa chỉ khách hàng (:24)
    public string? CustomerNNTPhone { get; set; }      // Số điện thoại khách hàng (:25)
    public string? CustomerNNTBankName { get; set; }   // Tên ngân hàng khách hàng (:26)
    public string? CustomerNNTEmail { get; set; }      // Email khách hàng (:27)
    public string? CustomerNNTAccNo { get; set; }      // Số tài khoản khách hàng (:28)
    public string? CustomerNNTBuyerName { get; set; }  // Tên người mua hàng (:29)
    public string? CustomerMST { get; set; }           // Mã số thuế khách hàng (:30)
    public string? TInvoiceCode { get; set; }          // Mã mẫu hóa đơn (:31)
    public string? InvoiceNo { get; set; }             // Số hóa đơn (:32)
    public string? EmailSend { get; set; }             // Email nhận hóa đơn (:33)
    public string? InvoiceFileSpec { get; set; }       // Nội dung XML/HTML hóa đơn (:34)
    public string? InvoiceFilePath { get; set; }       // Đường dẫn file hóa đơn (:35)
    public string? InvoicePDFFilePath { get; set; }    // Đường dẫn file PDF (:36)
    public decimal TotalValInvoice { get; set; }       // Tổng tiền hàng trước thuế (:37)
    public decimal TotalValVAT { get; set; }           // Tổng tiền thuế VAT (:38)
    public decimal TotalValPmt { get; set; }           // Tổng tiền thanh toán (:39)
    public string? CreateDTimeUTC { get; set; }        // Ngày tạo hóa đơn UTC (:40)
    public string? CreateBy { get; set; }              // Người tạo hóa đơn (:41)
    public string? InvoiceNoDTimeUTC { get; set; }     // Thời điểm cấp số UTC (:42)
    public string? InvoiceNoBy { get; set; }           // Người cấp số (:43)
    public string? SignDTimeUTC { get; set; }          // Thời gian ký hóa đơn UTC (:44)
    public string? SignBy { get; set; }                // Người ký hóa đơn (:45)
    public string? ApprDTimeUTC { get; set; }          // Thời điểm duyệt UTC (:46)
    public string? ApprBy { get; set; }                // Người duyệt (:47)
    public string? CancelDTimeUTC { get; set; }        // Thời gian hủy UTC (:48)
    public string? CancelBy { get; set; }              // Người hủy (:49)
    public string? SendEmailDTimeUTC { get; set; }     // Thời gian gửi email UTC (:50)
    public string? SendEmailBy { get; set; }           // Người gửi email (:51)
    public string? IssuedDTimeUTC { get; set; }        // Thời gian phát hành UTC (:52)
    public string? IssuedBy { get; set; }              // Người phát hành (:53)
    public string? AttachedDelFilePath { get; set; }   // File đính kèm hủy (:54)
    public string? DeleteReason { get; set; }          // Lý do xóa/hủy (:55)
    public string? DeleteDTimeUTC { get; set; }        // Thời gian xóa UTC (:56)
    public string? DeleteBy { get; set; }              // Người xóa (:57)
    public string? ChangeDTimeUTC { get; set; }        // Thời gian in chuyển đổi UTC (:58)
    public string? ChangeBy { get; set; }              // Người in chuyển đổi (:59)
    public string? InvoiceVerifyCQTCode { get; set; }  // Mã xác thực CQT (:60)
    public string? CurrencyCode { get; set; } = "VND"; // Loại tiền tệ (:61)
    public decimal CurrencyRate { get; set; } = 1m;    // Tỷ giá quy đổi (:62)
    public decimal ValGoodsNotTaxable { get; set; }    // Tiền hàng không chịu thuế (:63)
    public decimal ValGoodsNotChargeTax { get; set; }  // Tiền hàng không tính thuế (:64)
    public decimal ValGoodsVAT5 { get; set; }          // Tiền hàng thuế 5% (:65)
    public decimal ValVAT5 { get; set; }               // Tiền thuế 5% (:66)
    public decimal ValGoodsVAT10 { get; set; }         // Tiền hàng thuế 10% (:67)
    public decimal ValVAT10 { get; set; }              // Tiền thuế 10% (:68)
    public string? NNTFullName { get; set; }           // Tên người nộp thuế (:69)
    public string? NNTFullAdress { get; set; }         // Địa chỉ người nộp thuế (:70)
    public string? NNTPhone { get; set; }              // Điện thoại NNT (:71)
    public string? NNTFax { get; set; }                // Fax NNT (:72)
    public string? NNTEmail { get; set; }              // Email NNT (:73)
    public string? NNTWebsite { get; set; }            // Website NNT (:74)
    public string? NNTAccNo { get; set; }              // Số tài khoản NNT (:75)
    public string? NNTBankName { get; set; }           // Ngân hàng NNT (:76)
    public string? LUDTimeUTC { get; set; }            // Thời gian sửa cuối UTC (:77)
    public string? LUBy { get; set; }                  // Người sửa cuối (:78)
    public string? Remark { get; set; }                // Ghi chú (:79)
    public string? InvoiceCF1 { get; set; }            // Trường tùy biến 1 (:80)
    public string? InvoiceCF2 { get; set; }            // Trường tùy biến 2 (:81)
    public string? InvoiceCF3 { get; set; }            // Trường tùy biến 3 (:82)
    public string? InvoiceCF4 { get; set; }            // Trường tùy biến 4 (:83)
    public string? InvoiceCF5 { get; set; }            // Trường tùy biến 5 (:84)
    public string? InvoiceCF6 { get; set; }            // Trường tùy biến 6 (:85)
    public string? InvoiceCF7 { get; set; }            // Trường tùy biến 7 (:86)
    public string? InvoiceCF8 { get; set; }            // Trường tùy biến 8 (:87)
    public string? InvoiceCF9 { get; set; }            // Trường tùy biến 9 (:88)
    public string? InvoiceCF10 { get; set; }           // Trường tùy biến 10 (:89)
    public string? InvoiceStatus { get; set; } = "PENDING"; // Trạng thái hóa đơn (:90)
    public string? FlagChange { get; set; } = "1";     // Cờ in chuyển đổi 1/0 (:91)
    public string? FlagPushOutSite { get; set; } = "0"; // Cờ đồng bộ ra ngoài 1/0 (:92)
    public string? FlagDeleteOutSite { get; set; } = "0"; // Cờ xóa đồng bộ ngoài 1/0 (:93)
    public string? LogLUDTimeUTC { get; set; }         // Vết cập nhật cuối UTC (:94)
    public string? LogLUBy { get; set; }               // Người sửa log cuối (:95)
    public string? OS_DMS_RefNo { get; set; }          // Mã hóa đơn DMS (:96)
    public string? OS_DMS_RefID { get; set; }          // ID tham chiếu DMS (:97)
    public string? SignStatus { get; set; } = "PENDING"; // Trạng thái ký số: PENDING / SUCCESS / FAILED (:98)
    public string? mpm_PaymentMethodCode { get; set; } // Mã HTTT join (:101)
    public string? mpm_PaymentMethodName { get; set; } // Tên HTTT join (:102)
    public string? NNTContactName { get; set; }        // Tên người liên hệ NNT (:104)
    public string? NNTProvinceCode { get; set; }       // Mã tỉnh NNT (:105)
    public string? NNTProvinceName { get; set; }       // Tên tỉnh NNT (:106)
    public string? DetailErr { get; set; }             // Chi tiết lỗi ký số DMS (DemoESign)
    public string? FileBase64Pdf { get; set; }         // Nội dung PDF Base64 sau ký số (DemoESign)
}

// ── 8b. Chi tiết hóa đơn tạm DMS (port 1:1 từ OS_Invoice_InvoiceTempDtl.cs:9-65, 27 cột) ──
public class OSInvoiceInvoiceTempDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                    // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";      // Số tra cứu hóa đơn (:12)
    public int Idx { get; set; } = 1;                  // Số thứ tự dòng (:14)
    public string? NetworkID { get; set; }             // Mã mạng lưới (:16)
    public string? SpecCode { get; set; }              // Mã hàng hóa Spec (:18)
    public string? SpecName { get; set; }              // Tên hàng hóa Spec (:20)
    public string? ProductID { get; set; }             // Mã sản phẩm ID (:22)
    public string? ProductName { get; set; }           // Tên sản phẩm (:24)
    public string? VATRateCode { get; set; }           // Mã thuế suất VAT (:26)
    public decimal VATRate { get; set; }               // Tỷ lệ thuế % (:28)
    public string? UnitCode { get; set; }              // Mã đơn vị tính (:30)
    public string? UnitName { get; set; }              // Tên đơn vị tính (:32)
    public decimal UnitPrice { get; set; }             // Đơn giá (:34)
    public decimal Qty { get; set; }                   // Số lượng (:36)
    public decimal ValInvoice { get; set; }            // Thành tiền chưa thuế (:38)
    public decimal ValTax { get; set; }                // Tiền thuế VAT (:40)
    public string? InventoryCode { get; set; }         // Mã kho (:42)
    public decimal DiscountRate { get; set; }          // Tỷ lệ chiết khấu (:44)
    public decimal ValDiscount { get; set; }           // Tiền chiết khấu (:46)
    public string? InvoiceDtlStatus { get; set; } = "ACTIVE"; // Trạng thái dòng (:48)
    public string? Remark { get; set; }                // Ghi chú (:50)
    public string? InvoiceDCF1 { get; set; }           // Trường tùy biến chi tiết 1 (:52)
    public string? InvoiceDCF2 { get; set; }           // Trường tùy biến chi tiết 2 (:54)
    public string? InvoiceDCF3 { get; set; }           // Trường tùy biến chi tiết 3 (:56)
    public string? InvoiceDCF4 { get; set; }           // Trường tùy biến chi tiết 4 (:58)
    public string? InvoiceDCF5 { get; set; }           // Trường tùy biến chi tiết 5 (:60)
    public string? LogLUDTimeUTC { get; set; }         // Thời điểm cập nhật cuối UTC (:62)
    public string? LogLUBy { get; set; }               // Người cập nhật cuối (:64)
}
