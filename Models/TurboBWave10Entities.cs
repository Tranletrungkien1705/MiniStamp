using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 10 — Entities 1:1 từ 2019.6.InBrandCloud (13 màn hình)
// Tất cả đều implement IOrgOwned + QueryFilter đa-tenant.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Danh mục Đơn vị tính ProductCenter (port 1:1 OS_PrdCenter_Mst_Unit.cs:9-24, 7 cột) ──
public class OSPrdCenterMstUnit : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string UnitCode { get; set; } = "";             // Mã đơn vị (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string UnitName { get; set; } = "";             // Tên đơn vị (:15)
    public string? Remark { get; set; }                    // Ghi chú (:17)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
}

// ── 2. Danh mục Thuế suất VAT ProductCenter (port 1:1 OS_PrdCenter_Mst_VATRate.cs:9-25, 7 cột) ──
public class OSPrdCenterMstVATRate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string VATRateCode { get; set; } = "";          // Mã thuế suất VAT (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public decimal VATRate { get; set; }                   // Thuế suất VAT (%) (:15)
    public string VATDesc { get; set; } = "";              // Mô tả thuế suất (:17)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
}

// ── 3. Trường tùy chỉnh Spec (port 1:1 OS_PrdCenter_Mst_SpecCustomField.cs:9-28, 9 cột) ──
public class OSPrdCenterMstSpecCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string SpecCustomFieldCode { get; set; } = "";  // Mã trường tùy chỉnh Spec (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string SpecCustomFieldName { get; set; } = "";  // Tên hiển thị trường Spec (:17)
    public string? DBPhysicalType { get; set; } = "TEXT";  // Kiểu dữ liệu vật lý DB (:19)
    public string? Remark { get; set; }                    // Ghi chú (:21)
    public string? FlagActive { get; set; } = "1";         // Cờ kích hoạt 1/0 (:23)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:27)
}

// ── 4. OS_PrdCenter_Prd_ProductID: dùng lại OSPrdCenterPrdProductID (37 cột, Wave 7) ──

// ── 5. Trường tùy chỉnh ProductID (port 1:1 OS_PrdCenter_Prd_PrdIDCustomField.cs:10-29, 9 cột) ──
public class OSPrdCenterPrdPrdIDCustomField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string PrdCustomFieldCode { get; set; } = "";   // Mã trường tùy chỉnh ProductID (:14)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:16)
    public string PrdCustomFieldName { get; set; } = "";   // Tên hiển thị trường ProductID (:18)
    public string? DBPhysicalType { get; set; } = "TEXT";  // Kiểu dữ liệu vật lý DB (:20)
    public string? Remark { get; set; }                    // Ghi chú (:22)
    public string? FlagActive { get; set; } = "1";         // Cờ kích hoạt 1/0 (:24)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:26)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:28)
}

// ── 6. Product_CustomField: dùng lại ProductCustomField (8 cột, Wave 7) ──
// ── 7. Invoice_CustomField: dùng lại InvoiceCustomField + InvoiceDtlCustomField (8+8 cột, Wave 5) ──

// ── 8. Hộp thư Thông báo hệ thống (port 1:1 Notification/Index.cshtml + NotificationController.cs:52-68, 16 cột) ──
public class InosNotification : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string NotifyCode { get; set; } = "";           // Mã thông báo định danh duy nhất
    public long NetworkId { get; set; } = 10001;           // Mã mạng lưới Inos (:54)
    public string SolutionCode { get; set; } = "INBRAND";  // Mã phân hệ phát sinh thông báo (:55)
    public string TypeCode { get; set; } = "SYSTEM";       // Mã loại thông báo (:56)
    public string? SubType { get; set; }                   // Loại phụ thông báo (:57)
    public long UserId { get; set; } = 1001;               // Mã người dùng Inos (:58)
    public string UserCode { get; set; } = "";             // Tài khoản nhận thông báo
    public string Title { get; set; } = "";                // Tiêu đề thông báo tóm tắt
    public string? Detail { get; set; }                    // Nội dung chi tiết thông báo (:59)
    public string? Params { get; set; }                    // Tham số JSON đính kèm (:63)
    public string Status { get; set; } = "UNREAD";         // Trạng thái: UNREAD / READ / DONE (:64)
    public string? EmailStatus { get; set; } = "NONE";     // Trạng thái gửi email (:65)
    public string? FirebaseStatus { get; set; } = "NONE";  // Trạng thái đẩy Firebase (:66)
    public string? CreateDTimeUTC { get; set; }            // Thời gian tạo UTC (:67)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 9a. Đơn đặt hàng tem (port 1:1 Ord_OrderSR.cs:9-106, 38 cột cốt lõi) ──
public class OrdOrderSR : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string OrderSRNoSys { get; set; } = "";         // Số ĐH hệ thống (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                     // Chi nhánh / OrgID (:13)
    public string? UserCodeSM { get; set; }                // Nhân viên kinh doanh (:14)
    public string? UserCodeCreate { get; set; }            // Người tạo (:18)
    public string? OrderType { get; set; } = "MOI";        // Loại đơn hàng (:22)
    public string OrderNo { get; set; } = "";              // Số đơn hàng hiển thị (:23)
    public string? CustomerCodeSysPartner { get; set; }    // Mã đối tác hệ thống (:24)
    public string? CustomerCodePartner { get; set; }       // Mã đối tác (:25)
    public string? CustomerCodeSys { get; set; }           // Mã KH hệ thống (:26)
    public string? CustomerCode { get; set; }              // Mã khách hàng (:27)
    public string? CustomerName { get; set; }              // Tên khách hàng (:28)
    public string? CustomerContactName { get; set; }       // Người liên hệ (:29)
    public string? CustomerContactPhone { get; set; }      // ĐT liên hệ (:30)
    public string? PrdPriceCode { get; set; }              // Mã bảng giá (:33)
    public string? FlagInvoice { get; set; } = "0";        // Xuất hóa đơn VAT (:37)
    public string? FlagContract { get; set; } = "0";       // Xuất hợp đồng (:38)
    public string? FlagLQ { get; set; } = "1";             // LQ thu tiền (:39)
    public decimal TotalValOrderAppr { get; set; }         // Tổng tiền hàng duyệt (:40)
    public decimal TotalValOrderApprAfterDiffer { get; set; } // Tổng tiền hàng sau chênh (:41)
    public decimal TotalValOrderDc { get; set; }           // Giảm giá ĐH (:42)
    public decimal TotalValReceivables { get; set; }       // Tổng phải thu (:43)
    public decimal TotalValPmt { get; set; }               // Đã thanh toán (:45)
    public decimal TotalValRemain { get; set; }            // Còn lại phải thu (:46)
    public string? PaymentMethodCode { get; set; }         // Phương thức thanh toán (:61)
    public string? EstimatedDeliverDate { get; set; }      // Ngày giao hàng dự kiến (:62)
    public string? CurrencyCode { get; set; } = "VND";     // Loại tiền tệ (:69)
    public decimal ExchangeRate { get; set; } = 1m;        // Tỷ giá (:70)
    public string? CreateDTimeUTC { get; set; }            // Ngày tạo UTC (:71)
    public string? CreateBy { get; set; }                  // Người tạo (:72)
    public string? ApprDTimeUTC { get; set; }              // Thời điểm duyệt UTC (:81)
    public string? ApprBy { get; set; }                    // Người duyệt (:82)
    public string? CancelDTimeUTC { get; set; }            // Thời điểm hủy UTC (:86)
    public string? CancelBy { get; set; }                  // Người hủy (:87)
    public string OrderStatus { get; set; } = "PENDING";   // Trạng thái ĐH: PENDING / APPROVE / CANCEL (:91)
    public string? DeliverStatus { get; set; }             // Trạng thái giao hàng (:92)
    public string? InvoiceStatus { get; set; }             // Trạng thái xuất HĐ (:93)
    public string? PaymentStatus { get; set; }             // Trạng thái thanh toán (:94)
    public string? Remark { get; set; }                    // Ghi chú đơn hàng (:96)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:97)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:98)
    public string? ct_MST { get; set; }                    // MST khách hàng (:105)
}

// ── 9b. Chi tiết đơn đặt hàng tem (port 1:1 Ord_OrderSRDtl.cs:9-48, 18 cột) ──
public class OrdOrderSRDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string OrderSRNoSys { get; set; } = "";         // Số ĐH hệ thống (:11)
    public string? OrgID { get; set; }                     // OrgID (:12)
    public string ProductCode { get; set; } = "";          // Mã mẫu tem / hàng hóa (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:14)
    public string? ProductName { get; set; }               // Tên mẫu tem / hàng hóa (:15)
    public string? UnitCode { get; set; }                  // Mã ĐVT (:16)
    public string? UnitName { get; set; }                  // Tên ĐVT (:17)
    public decimal QtyOrd { get; set; }                    // Số lượng đặt (:18)
    public decimal QtyAppr { get; set; }                   // Số lượng duyệt (:19)
    public decimal UPOrd { get; set; }                     // Đơn giá đặt (:21)
    public decimal UPAppr { get; set; }                    // Đơn giá bán duyệt (:22)
    public decimal UPDc { get; set; }                      // Giảm giá đơn vị (:23)
    public decimal TPOrd { get; set; }                     // Thành tiền gốc (:25)
    public decimal TPAppr { get; set; }                    // Thành tiền duyệt (:26)
    public decimal UPActual { get; set; }                  // Đơn giá thực tế (:35)
    public string? OrderStatusDtl { get; set; } = "PENDING"; // Trạng thái dòng (:42)
    public string? Remark { get; set; }                    // Ghi chú dòng (:43)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:44)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:45)
}

// ── 10. Temp_PrintTemp: dùng lại TempPrintTemp (61 cột, Entities.cs) ──

// ── 11. Công việc render PDF sang ảnh xem trước (port 1:1 RenderPdfToImage/Index.cshtml, 10 cột) ──
public class RenderPdfJob : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string JobCode { get; set; } = "";              // Mã phiên render PDF -> ảnh
    public string PdfUrl { get; set; } = "";               // Đường dẫn / URL file PDF đầu vào
    public int PageNumber { get; set; } = 1;               // Số trang PDF cần render
    public int ImageWidth { get; set; } = 150;             // Chiều rộng ảnh xuất (px)
    public string ImageFormat { get; set; } = "PNG";       // Định dạng ảnh: PNG / JPEG
    public string Status { get; set; } = "RENDERED";       // Trạng thái: RENDERED / FAILED
    public string? OutputPreviewInfo { get; set; }         // Thông tin kết quả render / DataURL metadata
    public string? Remark { get; set; }                    // Ghi chú
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 12a. Phiếu đổi điểm nhận hàng (port 1:1 RptSvND_ExchangePoint.cs:9-28, 17 cột) ──
public class RptSvNDExchangePoint : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ExchangeNo { get; set; } = "";           // Số phiếu đổi điểm (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string PhoneNumber { get; set; } = "";          // Số điện thoại khách hàng (:14)
    public string? UserID { get; set; }                    // Mã người dùng (:15)
    public decimal ValUsedPoint { get; set; }              // Tổng điểm quy đổi (:16)
    public string? MST { get; set; }                       // Mã số thuế đơn vị (:17)
    public string? NNTFullName { get; set; }               // Tên đơn vị (:18)
    public string? CreateDTimeUTC { get; set; }            // Thời gian tạo UTC (:19)
    public string? CreateBy { get; set; }                  // Người tạo (:20)
    public string? LUDTimeUTC { get; set; }                // Thời gian sửa cuối UTC (:21)
    public string? LUBy { get; set; }                      // Người sửa cuối (:22)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hiệu lực 1/0 (:23)
    public string? Remark { get; set; }                    // Ghi chú / Địa chỉ nhận quà (:24)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:26)
    public string? ContentType { get; set; } = "EXCHANGE"; // Loại giao dịch đổi điểm (:27)
}

// ── 12b. Chi tiết sản phẩm đổi quà (port 1:1 RptSvND_ExchangePointInstProduct.cs:9-22, 11 cột) ──
public class RptSvNDExchangePointInstProduct : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ExchangeNo { get; set; } = "";           // Số phiếu đổi điểm (:11)
    public string ProductCode { get; set; } = "";          // Mã sản phẩm đổi quà (:12)
    public string? OrgID_PD { get; set; }                  // OrgID sản phẩm (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:14)
    public decimal Qty { get; set; }                       // Số lượng quà đổi (:15)
    public decimal ValPoint { get; set; }                  // Tổng điểm quy đổi dòng (:16)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:18)
    public string? peppdt_ProductCodeUser { get; set; }    // Mã sản phẩm người dùng (:19)
    public string? peppdt_ProductName { get; set; }        // Tên sản phẩm đổi quà (:21)
}

// ── 12c. Chi tiết trừ điểm theo chương trình (port 1:1 RptSvND_ExchangePointInstProgram.cs:9-18, 7 cột) ──
public class RptSvNDExchangePointInstProgram : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ExchangeNo { get; set; } = "";           // Số phiếu đổi điểm (:11)
    public string ProgramNoSys { get; set; } = "";         // Mã chương trình hệ thống (:12)
    public string? OrgID_PG { get; set; }                  // OrgID chương trình (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:14)
    public decimal ValPoint { get; set; }                  // Số điểm trừ từ chương trình (:15)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:16)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:17)
}

// ── 13. RptSvND_StorePoint: dùng lại RptSvNDStorePoint (28 cột) + RptSvNDStorePointDtl (17 cột, Wave 3) ──
