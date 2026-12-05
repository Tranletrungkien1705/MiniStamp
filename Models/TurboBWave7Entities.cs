using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 7 — 12 màn hình 1:1 từ 2019.6.InBrandCloud (GenEngine V10 + V21 Z→A)
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Bảng dữ liệu Import Excel hóa đơn (port 1:1 từ Invoice_ImportExcel.cs:10-77, 48 cột) ──
public class InvoiceImportExcel : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";          // Số tra cứu hóa đơn (:12)
    public string? InvoiceNo { get; set; }                 // Số hóa đơn (:14)
    public string? FormNo { get; set; }                    // Mẫu số hóa đơn (:17)
    public string? Sign { get; set; }                      // Ký hiệu hóa đơn (:18)
    public string? InvoiceStatus { get; set; } = "DRAFT";  // Trạng thái hóa đơn (:19)
    public string? MailSentDateTime { get; set; }          // Thời điểm gửi mail (:20)
    public string? CustomerNNTBankName { get; set; }       // Tên ngân hàng khách hàng (:22)

    // Master (22 cột)
    public int Idx { get; set; } = 1;                      // Số thứ tự dòng import (:25)
    public string? InvoiceDateUTC { get; set; }            // Ngày hóa đơn yyyy-MM-dd (:26)
    public string CustomerNNTCode { get; set; } = "";      // Mã khách hàng (*) (:27)
    public string? CustomerNNTName { get; set; }           // Tên khách hàng (:28)
    public string? CustomerNNTAddress { get; set; }        // Địa chỉ khách hàng (:29)
    public string? CustomerNNTBuyerName { get; set; }      // Người mua hàng (:30)
    public string? CustomerMST { get; set; }               // Mã số thuế khách hàng (:31)
    public string? CustomerNNTPhone { get; set; }          // Điện thoại khách hàng (:32)
    public string? CustomerNNTAccNo { get; set; }          // Tài khoản ngân hàng (:33)
    public string? EmailSend { get; set; }                 // Email nhận hóa đơn (:34)
    public string? PaymentMethodCode { get; set; } = "TM/CK"; // Hình thức thanh toán (*) (:35)
    public string? Remark { get; set; }                    // Diễn giải hóa đơn (:36)
    public string? InvoiceCF1 { get; set; }                // Trường tùy biến Master 1 (:37)
    public string? InvoiceCF2 { get; set; }                // Trường tùy biến Master 2 (:38)
    public string? InvoiceCF3 { get; set; }                // Trường tùy biến Master 3 (:39)
    public string? InvoiceCF4 { get; set; }                // Trường tùy biến Master 4 (:40)
    public string? InvoiceCF5 { get; set; }                // Trường tùy biến Master 5 (:41)
    public string? InvoiceCF6 { get; set; }                // Trường tùy biến Master 6 (:42)
    public string? InvoiceCF7 { get; set; }                // Trường tùy biến Master 7 (:43)
    public string? InvoiceCF8 { get; set; }                // Trường tùy biến Master 8 (:44)
    public string? InvoiceCF9 { get; set; }                // Trường tùy biến Master 9 (:45)
    public string? InvoiceCF10 { get; set; }               // Trường tùy biến Master 10 (:46)

    // Detail (19 cột)
    public string SpecCode { get; set; } = "";             // Mã hàng hóa/dịch vụ (*) (:49)
    public string? SpecName { get; set; }                  // Tên hàng hóa, dịch vụ (:50)
    public string? VATRateCode { get; set; } = "VAT10";    // Mã thuế suất (:51)
    public decimal VATRate { get; set; } = 10;             // Thuế suất % (*) (:52)
    public string? UnitCode { get; set; } = "CAI";         // Mã đơn vị tính (*) (:53)
    public string? UnitName { get; set; } = "Cái";         // Tên đơn vị tính (:54)
    public decimal UnitPrice { get; set; }                 // Đơn giá (*) (:55)
    public decimal Qty { get; set; } = 1;                  // Số lượng (:56)
    public decimal ValInvoice { get; set; }                // Thành tiền chưa thuế (*) (:57)
    public decimal ValTax { get; set; }                    // Tiền thuế VAT (*) (:58)
    public string? InventoryCode { get; set; }             // Mã kho (:59)
    public decimal DiscountRate { get; set; }              // Tỉ lệ chiết khấu (:60)
    public decimal ValDiscount { get; set; }               // Tiền chiết khấu (:61)
    public string? RemarkDtl { get; set; }                 // Diễn giải chi tiết (:62)
    public string? InvoiceDCF1 { get; set; }               // Trường tùy biến Detail 1 (:63)
    public string? InvoiceDCF2 { get; set; }               // Trường tùy biến Detail 2 (:64)
    public string? InvoiceDCF3 { get; set; }               // Trường tùy biến Detail 3 (:65)
    public string? InvoiceDCF4 { get; set; }               // Trường tùy biến Detail 4 (:66)
    public string? InvoiceDCF5 { get; set; }               // Trường tùy biến Detail 5 (:67)

    // Kết quả import
    public string? ImportResult { get; set; }              // Kết quả import / thông báo lỗi (:70)
    public string FlagResult { get; set; } = "1";          // Cờ kết quả: 0=Lỗi kiểm tra, 1=Thành công, 2=Lỗi nghiệp vụ (:76)
}

// ── 2. Danh mục Cơ quan Thuế (port 1:1 từ Mst_GovTaxID.cs:8-41, 16 cột) ──
public class MstGovTaxID : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GovTaxID { get; set; } = "";             // Mã cơ quan thuế (:10)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string? GovTaxIDParent { get; set; }            // Mã cơ quan thuế cấp trên (:14)
    public string? GovTaxIDBUCode { get; set; }            // Mã BU cơ quan thuế (:16)
    public string? GovTaxIDBUPattern { get; set; }         // Mẫu phân quyền BU (:18)
    public string? ProvinceCode { get; set; }              // Mã tỉnh/thành phố (:20)
    public string? DistrictCode { get; set; }              // Mã quận/huyện (:22)
    public string? GovTaxIDLevel { get; set; }             // Cấp cơ quan thuế (:24)
    public string GovTaxName { get; set; } = "";           // Tên cơ quan thuế (:26)
    public string? Level { get; set; }                     // Cấp hành chính (:28)
    public string? Address { get; set; }                   // Địa chỉ cơ quan thuế (:30)
    public string? ContactEmail { get; set; }              // Email liên hệ (:32)
    public string? ContactPhone { get; set; }              // Số điện thoại liên hệ (:34)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:36)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:38)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:40)
}

// ── 3. Loại đối tượng người nộp thuế trên ký hiệu hóa đơn TT68 (port 1:1 từ Mst_InvoiceNNTType.cs:9-21, 5 cột) ──
public class MstInvoiceNNTType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceNNTTypeCode { get; set; } = "";   // Mã loại hóa đơn NNT (T/D/L/M/N/B/G/H) (:11)
    public string Desc { get; set; } = "";                 // Mô tả loại hóa đơn NNT (:13)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:19)
}

// ── 4. Mã định danh sản phẩm / serial truy xuất (port 1:1 từ OS_PrdCenter_Prd_ProductID.cs:10-87, 36 cột) ──
public class OSPrdCenterPrdProductID : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string ProductID { get; set; } = "";            // Mã định danh sản phẩm / Serial (:14)
    public string SpecCode { get; set; } = "";             // Mã hàng hóa Spec (:16)
    public string? PrdCustomFieldCode { get; set; }        // Mã bộ trường tùy chỉnh (:18)
    public string? ProductionDate { get; set; }            // Ngày sản xuất yyyy-MM-dd (:20)
    public string? LOTNo { get; set; }                     // Số lô sản xuất (:22)
    public string? BuyDate { get; set; }                   // Ngày mua yyyy-MM-dd (:24)
    public string? SecretNo { get; set; }                  // Mã bí mật xác thực (:26)
    public string? WarrantyStartDate { get; set; }         // Ngày bắt đầu bảo hành (:28)
    public string? WarrantyExpiredDate { get; set; }       // Ngày hết hạn bảo hành (:30)
    public int? WarrantyDuration { get; set; }             // Thời hạn bảo hành (tháng) (:32)
    public string? RefNo1 { get; set; }                    // Số tham chiếu 1 (:34)
    public string? RefBiz1 { get; set; }                   // Nghiệp vụ tham chiếu 1 (:36)
    public string? RefNo2 { get; set; }                    // Số tham chiếu 2 (:38)
    public string? RefBiz2 { get; set; }                   // Nghiệp vụ tham chiếu 2 (:40)
    public string? RefNo3 { get; set; }                    // Số tham chiếu 3 (:42)
    public string? RefBiz3 { get; set; }                   // Nghiệp vụ tham chiếu 3 (:44)
    public string? Buyer { get; set; }                     // Người mua / chủ sở hữu (:46)
    public string? NetworkProductIDCode { get; set; }      // Mã ProductID toàn mạng lưới (:48)
    public string? ProductIDStatus { get; set; } = "ACTIVE"; // Trạng thái định danh: ACTIVE/SOLD/WARRANTY (:50)
    public string? CustomField1 { get; set; }              // Trường tùy chỉnh 1 (:52)
    public string? CustomField2 { get; set; }              // Trường tùy chỉnh 2 (:54)
    public string? CustomField3 { get; set; }              // Trường tùy chỉnh 3 (:56)
    public string? CustomField4 { get; set; }              // Trường tùy chỉnh 4 (:58)
    public string? CustomField5 { get; set; }              // Trường tùy chỉnh 5 (:60)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:62)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:64)
    public string? FlagExist { get; set; } = "1";          // Cờ tồn tại (:66)
    public string? ms_SpecCode { get; set; }               // Mã Spec join (:68)
    public string? ms_SpecName { get; set; }               // Tên Spec join (:69)
    public string? ms_SpecDesc { get; set; }               // Mô tả Spec join (:70)
    public string? ppidc_PrdCustomFieldCode { get; set; }  // Mã custom field join (:72)
    public string? ppidc_PrdCustomFieldName { get; set; }  // Tên custom field join (:74)
    public string? mm_ModelCode { get; set; }              // Mã model sản phẩm join (:76)
    public string? mb_BrandCode { get; set; }              // Mã thương hiệu join (:78)
    public string? mb_BrandName { get; set; }              // Tên thương hiệu join (:80)
    public string? msp_UnitCode { get; set; }              // Mã đơn vị tính join (:82)
    public string? msp_UnitName { get; set; }              // Tên đơn vị tính join (:84)
    public string? ms_CustomField1 { get; set; }           // Trường tùy chỉnh Spec join (:86)
}

// ── 8a. Cài đặt thông báo người dùng (port 1:1 từ NotificationController.cs:338-413 & Setting.cshtml, 5 cột) ──
public class NotificationSetting : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public long UserId { get; set; }                       // Mã người dùng Inos (NotificationController.cs:342)
    public long NetworkId { get; set; }                    // Mã mạng lưới (:306)
    public string UserCode { get; set; } = "";             // Mã đăng nhập gắn cấu hình
    public bool Sound { get; set; } = true;                // Bật âm thanh thông báo (:46)
    public bool Popup { get; set; } = true;                // Bật popup thông báo (:78)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 8b. Chi tiết từng loại thông báo bật/tắt (port 1:1 từ Setting.cshtml:255-262, 7 cột) ──
public class NotificationSettingItem : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public long NetworkId { get; set; }                    // Mã mạng lưới
    public string UserCode { get; set; } = "";             // Mã đăng nhập gắn cấu hình
    public string SolutionCode { get; set; } = "";         // Mã phân hệ giải pháp / System (:257)
    public string SolutionName { get; set; } = "";         // Tên hiển thị phân hệ (:258)
    public string TypeCode { get; set; } = "";             // Mã loại thông báo (:259)
    public string? Description { get; set; }               // Mô tả chi tiết thông báo (:260)
    public bool Enable { get; set; } = true;               // Cờ cho phép nhận thông báo (:261)
}

// ── 9. Báo cáo tổng hợp xuất kho thành phẩm (port 1:1 từ Rpt_InvFInventoryOutFGSum.cs:9-24, 7 cột + bộ lọc) ──
public class RptInvFInventoryOutFGSum : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvCode { get; set; } = "";              // Mã kho (:11)
    public string? DLCode { get; set; }                    // Mã đơn vị / đại lý gốc (:13)
    public string? AgentCode { get; set; }                 // Mã đại lý nhận (:15)
    public string? AgentName { get; set; }                 // Tên đại lý nhận (:17)
    public string PartCode { get; set; } = "";             // Mã sản phẩm (:19)
    public string? PartName { get; set; }                  // Tên sản phẩm (:21)
    public decimal TotalQtyOut { get; set; }               // Tổng số lượng xuất (:23)
    public string? ApprDTimeUTC { get; set; }              // Ngày duyệt xuất kho yyyy-MM-dd (ReportsController.cs:315)
}

// ── 10. Báo cáo tổng hợp nhập kho thành phẩm (port 1:1 từ Rpt_InvFInventoryInFGSum.cs:9-21, 5 cột + bộ lọc) ──
public class RptInvFInventoryInFGSum : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvCode { get; set; } = "";              // Mã kho (:12)
    public string? DLCode { get; set; }                    // Mã đơn vị (:14)
    public string PartCode { get; set; } = "";             // Mã sản phẩm (:16)
    public string? PartName { get; set; }                  // Tên sản phẩm (:18)
    public decimal TotalQtyIn { get; set; }                // Tổng số lượng nhập (:20)
    public string? ApprDTimeUTC { get; set; }              // Ngày duyệt nhập kho yyyy-MM-dd (ReportsController.cs:97)
}

// ── 11. Báo cáo tổng hợp dữ liệu import tem & lỗi (port 1:1 từ DVP_Rpt_StampUserImportErrSum.cs:9-14, 3 cột + bộ lọc) ──
public class DvpRptStampUserImportErrSum : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string IF_SUIENo { get; set; } = "";            // Mã đợt sản xuất import lỗi (:11)
    public decimal Qty { get; set; }                       // Số lượng tem lỗi (:12)
    public decimal TotalIDNo_User { get; set; }            // Số lượng serial đã import (:13)
    public string? ImportDTimeUTC { get; set; }            // Ngày import yyyy-MM-dd (ReportsController.cs:2218)
    public string? Remark { get; set; }                    // Ghi chú nguyên nhân lỗi
}

// ── 12a. Cấu hình trường tùy chỉnh sản phẩm (port 1:1 từ Product_CustomField.cs:9-19, 8 cột) ──
public class ProductCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string ProductCustomFieldCode { get; set; } = ""; // Mã trường tùy biến CustomField1..5 (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string ProductCustomFieldName { get; set; } = ""; // Tên hiển thị trường tùy biến (:14)
    public string? DBPhysicalType { get; set; } = "TEXT";  // Kiểu dữ liệu: TEXT/DATE/DATETIME/NUMBER/IMAGE (:15)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:18)
}

// ── 12b. Danh mục loại SSCC (port 1:1 từ Mst_SSCCType.cs:9-22, 6 cột) ──
public class MstSSCCType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string SSCCType { get; set; } = "";             // Mã loại SSCC (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string SSCCTypeName { get; set; } = "";         // Tên loại SSCC (:15)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:21)
}
