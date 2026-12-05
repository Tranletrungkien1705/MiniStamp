using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 5 — 12 màn hình 1:1 từ 2019.6.InBrandCloud\Dev\GenEngine\V10
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Mở rộng MstNNT phục vụ Register/CreateOld.cshtml ──
public partial class MstNNT
{
    public string? ShortName { get; set; }                  // Tên viết tắt doanh nghiệp (Register/CreateOld.cshtml:365)
}

// ── 2. Đối tượng chức năng/Menu/Button phân quyền (port 1:1 từ Sys_Object.cs:9-26, 8 cột) ──
public class SysObject : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ObjectCode { get; set; } = "";           // Mã đối tượng MENU/BUTTON/FUNC (:11)
    public string ObjectName { get; set; } = "";           // Tên/Mô tả đối tượng (:13)
    public string? ServiceCode { get; set; } = "GENENGINE"; // Mã dịch vụ (:15)
    public string ObjectType { get; set; } = "MENU";       // Loại đối tượng: MENU / BUTTON / FUNC (:17)
    public string? FlagExecModal { get; set; } = "0";      // Cờ mở modal popup 1/0 (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 3. Nhóm người dùng (port 1:1 từ Sys_Group.cs:9-22, 6 cột) ──
public class SysGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";            // Mã nhóm người dùng (:11)
    public string GroupName { get; set; } = "";            // Tên nhóm người dùng (:13)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:19)
    public string? MST { get; set; }                       // Mã số thuế đơn vị (:21)
}

// ── 4. Người dùng trong nhóm (port 1:1 từ Sys_UserInGroup.cs:9-25, 7 cột) ──
public class SysUserInGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";            // Mã nhóm người dùng (:11)
    public string UserCode { get; set; } = "";             // Mã người dùng (:13)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:15)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:17)
    public string? MST { get; set; }                       // Mã số thuế đơn vị (:19)
    public string? su_UserCode { get; set; }               // Mã người dùng join Sys_User (:22)
    public string? su_UserName { get; set; }               // Tên người dùng join Sys_User (:24)
}

// ── 5. Quyền truy cập của nhóm (port 1:1 từ Sys_Access.cs:9-31, 10 cột) ──
public class SysAccess : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupCode { get; set; } = "";            // Mã nhóm người dùng (:11)
    public string ObjectCode { get; set; } = "";           // Mã đối tượng MENU/BUTTON/FUNC (:13)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:15)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:17)
    public string? so_ObjectCode { get; set; }             // Mã đối tượng join Sys_Object (:20)
    public string? so_ObjectName { get; set; }             // Tên đối tượng join Sys_Object (:22)
    public string? so_ServiceCode { get; set; }            // Mã dịch vụ join (:24)
    public string? so_ObjectType { get; set; }             // Loại đối tượng join: MENU/BUTTON/FUNC (:26)
    public string? so_FlagExecModal { get; set; }          // Cờ modal join (:28)
    public string? so_FlagActive { get; set; }             // Cờ hoạt động join (:30)
}

// ── 6. Ánh xạ FUNC vào Menu (port 1:1 từ FuncInMenu.cs:8-12 & Sys_AccessController.UpdateSysObjectFunctions) ──
public class SysObjectFunction : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string MenuCode { get; set; } = "";             // Mã MENU cha (:10)
    public string FuncCode { get; set; } = "";             // Mã FUNC được gán (:11)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 7a. Hóa đơn đầu vào (port 1:1 từ Invoice_InvoiceInput.cs:9-100, 88 cột) ──
public class InvoiceInvoiceInput : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";          // Số tra cứu hóa đơn (:11)
    public string MST { get; set; } = "";                  // Mã số thuế bên bán (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string? RefNo { get; set; }                     // Số tham chiếu (:14)
    public string? FormNo { get; set; }                    // Mẫu số hóa đơn (:15)
    public string? Sign { get; set; }                      // Ký hiệu hóa đơn (:16)
    public string? SourceInvoiceCode { get; set; } = "INVOICEIN"; // Nguồn hóa đơn (:17)
    public string? InvoiceAdjType { get; set; }            // Loại điều chỉnh (:18)
    public string? PaymentMethodCode { get; set; } = "TM/CK"; // Mã hình thức thanh toán (:19)
    public string? InvoiceType2 { get; set; }              // Phân loại hóa đơn phụ (:20)
    public string? InvoiceDateUTC { get; set; }            // Ngày hóa đơn yyyy-MM-dd (:21)
    public string? CustomerNNTCode { get; set; }           // Mã khách hàng NNT (:22)
    public string? CustomerNNTName { get; set; }           // Tên bên mua (:23)
    public string? CustomerNNTAddress { get; set; }        // Địa chỉ bên mua / hóa đơn (:24)
    public string? CustomerNNTPhone { get; set; }          // SĐT khách hàng (:25)
    public string? CustomerNNTBankName { get; set; }       // Ngân hàng khách hàng (:26)
    public string? CustomerNNTEmail { get; set; }          // Email khách hàng (:27)
    public string? CustomerNNTAccNo { get; set; }          // Số tài khoản khách hàng (:28)
    public string? CustomerNNTBuyerName { get; set; }      // Tên người mua hàng (:29)
    public string? CustomerMST { get; set; }               // MST bên mua (:30)
    public string? TInvoiceCode { get; set; }              // Mã mẫu hóa đơn (:31)
    public string? InvoiceNo { get; set; }                 // Số hóa đơn (:32)
    public string? EmailSend { get; set; }                 // Email nhận (:33)
    public string? InvoiceFileSpec { get; set; }           // Nội dung XML hóa đơn (:34)
    public string? InvoiceFilePath { get; set; }           // Đường dẫn file XML (:35)
    public string? InvoicePDFFilePath { get; set; }        // Đường dẫn file PDF (:36)
    public decimal TotalValInvoice { get; set; }           // Tổng tiền hàng trước thuế (:37)
    public decimal TotalValVAT { get; set; }               // Tổng tiền thuế VAT (:38)
    public decimal TotalValPmt { get; set; }               // Tổng tiền thanh toán (:39)
    public string? CreateDTimeUTC { get; set; }            // Ngày tạo hóa đơn UTC (:40)
    public string? CreateBy { get; set; }                  // Người tạo hóa đơn (:41)
    public string? InvoiceNoDTimeUTC { get; set; }         // Ngày cấp số UTC (:42)
    public string? InvoiceNoBy { get; set; }               // Người cấp số (:43)
    public string? SignDTimeUTC { get; set; }              // Thời gian ký UTC (:44)
    public string? SignBy { get; set; }                    // Người ký (:45)
    public string? ApprDTimeUTC { get; set; }              // Thời gian duyệt UTC (:46)
    public string? ApprBy { get; set; }                    // Người duyệt (:47)
    public string? CancelDTimeUTC { get; set; }            // Thời gian hủy UTC (:48)
    public string? CancelBy { get; set; }                  // Người hủy (:49)
    public string? SendEmailDTimeUTC { get; set; }         // Thời gian gửi email UTC (:50)
    public string? SendEmailBy { get; set; }               // Người gửi email (:51)
    public string? IssuedDTimeUTC { get; set; }            // Thời gian phát hành UTC (:52)
    public string? IssuedBy { get; set; }                  // Người phát hành (:53)
    public string? AttachedDelFilePath { get; set; }       // File xóa đính kèm (:54)
    public string? DeleteReason { get; set; }              // Lý do xóa (:55)
    public string? DeleteDTimeUTC { get; set; }            // Thời gian xóa UTC (:56)
    public string? DeleteBy { get; set; }                  // Người xóa (:57)
    public string? ChangeDTimeUTC { get; set; }            // Thời gian in chuyển đổi UTC (:58)
    public string? ChangeBy { get; set; }                  // Người in chuyển đổi (:59)
    public string? InvoiceVerifyCQTCode { get; set; }      // Mã xác thực CQT (:60)
    public string? CurrencyCode { get; set; } = "VND";     // Loại tiền tệ (:61)
    public decimal CurrencyRate { get; set; } = 1;         // Tỷ giá quy đổi (:62)
    public decimal ValGoodsNotTaxable { get; set; }        // Tiền hàng không chịu thuế (:63)
    public decimal ValGoodsNotChargeTax { get; set; }      // Tiền hàng không tính thuế (:64)
    public decimal ValGoodsVAT5 { get; set; }              // Tiền hàng 5% (:65)
    public decimal ValVAT5 { get; set; }                   // Tiền thuế 5% (:66)
    public decimal ValGoodsVAT10 { get; set; }             // Tiền hàng 10% (:67)
    public decimal ValVAT10 { get; set; }                  // Tiền thuế 10% (:68)
    public string? NNTFullName { get; set; }               // Tên bên bán (:69)
    public string? NNTFullAdress { get; set; }             // Địa chỉ bên bán (:70)
    public string? NNTPhone { get; set; }                  // SĐT bên bán (:71)
    public string? NNTFax { get; set; }                    // Fax bên bán (:72)
    public string? NNTEmail { get; set; }                  // Email bên bán (:73)
    public string? NNTWebsite { get; set; }                // Website bên bán (:74)
    public string? NNTAccNo { get; set; }                  // STK bên bán (:75)
    public string? NNTBankName { get; set; }               // Ngân hàng bên bán (:76)
    public string? LUDTimeUTC { get; set; }                // Thời gian sửa cuối UTC (:77)
    public string? LUBy { get; set; }                      // Người sửa cuối (:78)
    public string? Remark { get; set; }                    // Ghi chú (:79)
    public string? InvoiceCF1 { get; set; }                // Trường tùy biến 1 (:80)
    public string? InvoiceCF2 { get; set; }                // Trường tùy biến 2 (:81)
    public string? InvoiceCF3 { get; set; }                // Trường tùy biến 3 (:82)
    public string? InvoiceCF4 { get; set; }                // Trường tùy biến 4 (:83)
    public string? InvoiceCF5 { get; set; }                // Trường tùy biến 5 (:84)
    public string? InvoiceCF6 { get; set; }                // Trường tùy biến 6 (:85)
    public string? InvoiceCF7 { get; set; }                // Trường tùy biến 7 (:86)
    public string? InvoiceCF8 { get; set; }                // Trường tùy biến 8 (:87)
    public string? InvoiceCF9 { get; set; }                // Trường tùy biến 9 (:88)
    public string? InvoiceCF10 { get; set; }               // Trường tùy biến 10 (:89)
    public string? InvoiceStatus { get; set; } = "ISSUED"; // Trạng thái hóa đơn (:90)
    public string? FlagChange { get; set; } = "0";         // Cờ chuyển đổi (:91)
    public string? FlagPushOutSite { get; set; } = "0";    // Cờ đẩy ra ngoài (:92)
    public string? FlagDeleteOutSite { get; set; } = "0";  // Cờ đẩy xóa (:93)
    public string? LogLUDTimeUTC { get; set; }             // Thời gian log cuối UTC (:94)
    public string? LogLUBy { get; set; }                   // Người log cuối (:95)
    public string? mpm_PaymentMethodCode { get; set; }     // Mã HTTT join (:98)
    public string? mpm_PaymentMethodName { get; set; }     // Tên HTTT join (:99)
}

// ── 7b. Chi tiết hóa đơn đầu vào (port 1:1 từ Invoice_InvoiceInputDtl.cs:9-65, 26 cột) ──
public class InvoiceInvoiceInputDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";          // Số tra cứu hóa đơn (:12)
    public int Idx { get; set; } = 1;                      // Thứ tự dòng (:14)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:16)
    public string? SpecCode { get; set; }                  // Mã hàng hóa Spec (:18)
    public string? SpecName { get; set; }                  // Tên hàng hóa Spec (:20)
    public string? ProductID { get; set; }                 // Mã sản phẩm (:22)
    public string? ProductName { get; set; }               // Tên sản phẩm (:24)
    public string? VATRateCode { get; set; } = "VAT10";    // Mã thuế suất (:26)
    public decimal VATRate { get; set; } = 10;             // Tỷ lệ thuế % (:28)
    public string? UnitCode { get; set; } = "CAI";         // Mã đơn vị tính (:30)
    public string? UnitName { get; set; } = "Cái";         // Tên đơn vị tính (:32)
    public decimal UnitPrice { get; set; }                 // Đơn giá (:34)
    public decimal Qty { get; set; } = 1;                  // Số lượng (:36)
    public decimal ValInvoice { get; set; }                // Thành tiền chưa thuế (:38)
    public decimal ValTax { get; set; }                    // Tiền thuế (:40)
    public string? InventoryCode { get; set; }             // Mã kho (:42)
    public decimal DiscountRate { get; set; }              // Tỷ lệ chiết khấu (:44)
    public decimal ValDiscount { get; set; }               // Tiền chiết khấu (:46)
    public string? InvoiceDtlStatus { get; set; } = "ACTIVE"; // Trạng thái dòng (:48)
    public string? Remark { get; set; }                    // Ghi chú (:50)
    public string? InvoiceDCF1 { get; set; }               // Trường tùy biến dòng 1 (:52)
    public string? InvoiceDCF2 { get; set; }               // Trường tùy biến dòng 2 (:54)
    public string? InvoiceDCF3 { get; set; }               // Trường tùy biến dòng 3 (:56)
    public string? InvoiceDCF4 { get; set; }               // Trường tùy biến dòng 4 (:58)
    public string? InvoiceDCF5 { get; set; }               // Trường tùy biến dòng 5 (:60)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:62)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:64)
}

// ── 8a. Trường tùy chỉnh hóa đơn (port 1:1 từ Invoice_CustomField.cs:9-26, 8 cột) ──
public class InvoiceCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCustomFieldCode { get; set; } = ""; // Mã trường tùy chỉnh (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string InvoiceCustomFieldName { get; set; } = ""; // Tên trường tùy chỉnh (:17)
    public string? DBPhysicalType { get; set; } = "NVARCHAR"; // Kiểu vật lý DB (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 8b. Trường tùy chỉnh hàng hóa hóa đơn (port 1:1 từ Invoice_DtlCustomField.cs:9-26, 8 cột) ──
public class InvoiceDtlCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceDtlCustomFieldCode { get; set; } = ""; // Mã trường tùy chỉnh hàng hóa (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string InvoiceDtlCustomFieldName { get; set; } = ""; // Tên trường tùy chỉnh hàng hóa (:17)
    public string? DBPhysicalType { get; set; } = "NVARCHAR"; // Kiểu vật lý DB (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 9. Danh mục đại lý (port 1:1 từ Mst_Dealer.cs:9-52, 20 cột — phục vụ Mst_NNT/ListNNT.cshtml) ──
public class MstDealer : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string DLCode { get; set; } = "";               // Mã đại lý (:11)
    public string? DLCodeParent { get; set; }              // Mã đại lý cha (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? DLBUCode { get; set; }                  // Mã BU đại lý (:17)
    public string? DLBUPattern { get; set; }               // Mẫu phân quyền BU (:19)
    public string? DLLevel { get; set; }                   // Cấp đại lý (:21)
    public string? ProvinceCode { get; set; }              // Mã tỉnh/thành (:23)
    public string DLName { get; set; } = "";               // Tên đại lý (:25)
    public string? DLType { get; set; }                    // Loại đại lý (:27)
    public string? DLAddress { get; set; }                 // Địa chỉ đại lý (:29)
    public string? DLPresentBy { get; set; }               // Người đại diện (:31)
    public string? DLGovIDNumber { get; set; }             // Số CMND/CCCD/GPKD (:33)
    public string? DLEmail { get; set; }                   // Email đại lý (:35)
    public string? DLPhoneNo { get; set; }                 // SĐT đại lý (:37)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:39)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:41)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:43)
    public int count_MST { get; set; }                     // Số lượng khách hàng NNT (:45)
    public string? mp_ProvinceCode { get; set; }           // Mã tỉnh join (:49)
    public string? mp_ProvinceName { get; set; }           // Tên tỉnh join (:51)
}

// ── 10. Lịch sử yêu cầu đặt lại mật khẩu (phục vụ Account/Forget.cshtml & Register/ForgetPassword.cshtml) ──
public class PasswordResetLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ResetCode { get; set; } = "";            // Mã token đặt lại mật khẩu
    public string Email { get; set; } = "";                // Email yêu cầu đặt lại
    public string? MST { get; set; }                       // Mã số thuế xác minh (Account/Forget)
    public string? UserCode { get; set; }                  // Mã tài khoản SysUser liên kết
    public string SourceScreen { get; set; } = "Account/Forget"; // Màn hình phát sinh yêu cầu
    public string Status { get; set; } = "PENDING";        // Trạng thái: PENDING / COMPLETED / EXPIRED
    public string? CreatedDTimeUTC { get; set; }           // Thời điểm tạo UTC
    public string? ExpiresDTimeUTC { get; set; }           // Thời điểm hết hạn UTC
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 11. Lịch sử sinh mã QR Code (phục vụ Register/GenerateQRCode.cshtml) ──
public class GeneratedQrCode : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string QrContent { get; set; } = "";            // Chuỗi nội dung mã hóa QR
    public string QrCodeBase64 { get; set; } = "";         // Chuỗi data URI PNG base64
    public string? RefType { get; set; } = "CUSTOM";       // Loại tham chiếu: INVOICE / STAMP / CUSTOM
    public string? RefCode { get; set; }                   // Mã đối tượng liên kết (nếu có)
    public string? CreatedDTimeUTC { get; set; }           // Thời điểm tạo UTC
    public string? CreatedBy { get; set; }                 // Người tạo
}
