using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 3 — 12 màn hình 1:1 từ 2019.6.InBrandCloud (V21 + GenEngine/V10)
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── Mở rộng MstNNT phục vụ Mst_NNT/StopService.cshtml (5 cột ngừng dịch vụ) ──
public partial class MstNNT
{
    public string? ServiceStopReason { get; set; }         // Lý do ngừng dịch vụ: 1 / 2 / 3 / 4 (Mst_NNT.cs:87)
    public string? ServiceStopDetails { get; set; }        // Chi tiết lý do ngừng dịch vụ (Mst_NNT.cs:89)
    public string? ServiceStopStatus { get; set; }         // Trạng thái ngừng dịch vụ: PENDING / APPROVED / CANCEL (Mst_NNT.cs:91)
    public string? ServiceStopDTimeUTC { get; set; }       // Thời điểm gửi yêu cầu ngừng dịch vụ UTC
    public string? ServiceStopBy { get; set; }             // Người yêu cầu ngừng dịch vụ
}

// ── 1. Nhóm hàng hóa (port 1:1 từ Mst_ProductGroup.cs:9-24, 13 cột — phục vụ ShowPopupSearchProduct) ──
public class MstProductGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string ProductGrpCode { get; set; } = "";       // Mã nhóm hàng hóa (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string? ProductGrpCodeParent { get; set; }      // Mã nhóm cha (:14)
    public string? ProductGrpBUCode { get; set; }          // Mã BU nhóm hàng (:15)
    public string? ProductGrpBUPattern { get; set; }       // Mẫu phân quyền BU (:16)
    public string ProductGrpName { get; set; } = "";       // Tên nhóm hàng hóa (:17)
    public string? ProductGrpDesc { get; set; }            // Mô tả nhóm hàng (:18)
    public string? BrandCode { get; set; }                 // Mã thương hiệu (:19)
    public string? ProductGrpLevel { get; set; }           // Cấp nhóm hàng (:20)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:22)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
}

// ── 2a. Tổng hợp tích điểm đại lý/cửa hàng (port 1:1 từ RptSvND_StorePoint.cs:9-44, 28 cột) ──
public class RptSvNDStorePoint : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PhoneNumber { get; set; } = "";          // Số điện thoại người tích điểm (:11)
    public string ProgramNoSys { get; set; } = "";         // Mã chương trình hệ thống sinh (:12)
    public string? OrgID { get; set; }                     // OrgID của chương trình (:13)
    public string ProgramNo { get; set; } = "";            // Mã chương trình (:14)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? UserID { get; set; }                    // Mã người dùng (:16)
    public decimal TotalValPoint { get; set; }             // Tổng số điểm tích (:17)
    public decimal TotalValPointUsed { get; set; }         // Tổng điểm đã sử dụng (:18)
    public decimal TotalValPointExpired { get; set; }      // Tổng điểm hết hạn (:19)
    public string? ExpiryDTime { get; set; }               // Hạn sử dụng điểm (:20)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:21)
    public string? Remark { get; set; }                    // Ghi chú (:22)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm sửa cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người sửa cuối (:24)
    public string? ProductID { get; set; }                 // ID sản phẩm gần nhất (:27)
    public string? ProductCode { get; set; }               // Mã sản phẩm (:28)
    public string? OrgID_PD { get; set; }                  // OrgID sản phẩm (:29)
    public string? WarrantyNo { get; set; }                // Số thứ tự kích hoạt BH (:30)
    public string? WarrantyDTimeUTC { get; set; }          // Thời điểm kích hoạt BH UTC (:31)
    public string? WarrantyBy { get; set; }                // Người kích hoạt BH (:32)
    public string? WarrantyGPSLat { get; set; }            // Vĩ độ GPS (:33)
    public string? WarrantyGPSLong { get; set; }           // Kinh độ GPS (:34)
    public string? WarrantyIPAddress { get; set; }         // Địa chỉ IP kích hoạt (:35)
    public string? MST { get; set; }                       // Mã số thuế doanh nghiệp (:36)
    public string? NNTFullName { get; set; }               // Tên doanh nghiệp (:38)
    public string? NNTLogoFilePath { get; set; }           // Link ảnh logo doanh nghiệp (:39)
    public decimal TotalValPointAvail { get; set; }        // Tổng điểm khả dụng (:40)
    public string? FlagGift { get; set; } = "0";           // Cờ quà tặng hiệu lực 1/0 (:42)
}

// ── 2b. Chi tiết tích điểm cửa hàng (port 1:1 từ RptSvND_StorePointDtl.cs:9-29, 17 cột) ──
public class RptSvNDStorePointDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PhoneNumber { get; set; } = "";          // Số điện thoại (:11)
    public string ProgramNoSys { get; set; } = "";         // Mã chương trình hệ thống (:12)
    public string? OrgID { get; set; }                     // OrgID của chương trình (:13)
    public string ProductID { get; set; } = "";            // ID sản phẩm / mã tem (:14)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? WarrantyNo { get; set; }                // Số thứ tự kích hoạt (:16)
    public string? WarrantyDTimeUTC { get; set; }          // Thời điểm kích hoạt UTC (:17)
    public string? WarrantyBy { get; set; }                // Người kích hoạt (:18)
    public string? WarrantyGPSLat { get; set; }            // Tọa độ X - Vĩ độ (:19)
    public string? WarrantyGPSLong { get; set; }           // Tọa độ Y - Kinh độ (:20)
    public decimal ValPoint { get; set; }                  // Điểm tích được (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:22)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? ContentType { get; set; }               // Loại nội dung (:24)
    public string? mlp_ProgramNo { get; set; }             // Mã chương trình tích điểm người dùng (:26)
    public string? mlpdl_ProductCodeUser { get; set; }     // Mã hàng hóa người dùng (:27)
    public string? mlpdl_ProductName { get; set; }         // Tên hàng hóa (:28)
}

// ── 3. Tồn kho theo Lô: dùng lại RptInvInventoryBalanceLot (15 cột) đã khai báo trong TurboBEntities.cs ──

// ── 4. Gói giải pháp InOS (port 1:1 từ OS_Inos_Package.cs:9-25, 14 cột — BuyPackage.cshtml) ──
public class OSInosPackage : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức (:11)
    public string PackageId { get; set; } = "";            // Mã gói giải pháp (:12)
    public string Name { get; set; } = "";                 // Tên gói giải pháp (:13)
    public string? LicenseType { get; set; } = "YEAR";     // Loại bản quyền (:14)
    public string? Subscription { get; set; } = "12M";     // Chu kỳ thuê bao (:15)
    public decimal Price { get; set; }                     // Đơn giá gói VND (:16)
    public string? ImageUrl { get; set; }                  // Ảnh đại diện gói (:17)
    public string? IntroUrl { get; set; }                  // Link giới thiệu (:18)
    public string? Description { get; set; }               // Mô tả ngắn gói (:19)
    public string? Detail { get; set; }                    // Mô tả chi tiết tính năng (:20)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:22)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? IsDiscountable { get; set; } = "1";     // Cho phép áp mã giảm giá 1/0 (:24)
}

// ── 9 & 10a. Loại mẫu hóa đơn (port 1:1 từ Invoice_TempGroup.cs:9-28, 11 cột) ──
public class InvoiceTempGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceTGroupCode { get; set; } = "";    // Mã loại mẫu hóa đơn (:11)
    public string MST { get; set; } = "";                  // Mã số thuế áp dụng (:13)
    public string VATType { get; set; } = "1VAT";          // Loại hóa đơn VAT: 1VAT / nVAT (:15)
    public string InvoiceTGroupName { get; set; } = "";    // Tên loại mẫu hóa đơn (:17)
    public string? InvoiceTGroupBody { get; set; }         // Nội dung HTML thiết kế mẫu (:19)
    public string? FilePathThumbnail { get; set; }         // Link ảnh logo thumbnail (:21)
    public string Spec_Prd_Type { get; set; } = "SPEC";    // Loại sản phẩm: SPEC / PROCDUCT_ID (:23)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:25)
    public string? TTType { get; set; }                    // Loại thông tư / mẫu (:27)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 9 & 10b. Trường tùy chỉnh trong loại mẫu hóa đơn (port 1:1 từ Invoice_TempGroupField.cs:9-34, 12 cột) ──
public class InvoiceTempGroupField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceTGroupCode { get; set; } = "";    // Mã loại mẫu hóa đơn (:11)
    public string DBFieldName { get; set; } = "";          // Tên cột/trường DB (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string TCFType { get; set; } = "Master";        // Nhóm trường: Master / Detail (:17)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? DBPhysicalType { get; set; }            // Kiểu vật lý DB (:25)
    public string? icf_InvoiceCustomFieldCode { get; set; } // Mã trường tùy chỉnh hóa đơn (:27)
    public string? icf_InvoiceCustomFieldName { get; set; } // Tên trường tùy chỉnh hóa đơn (:29)
    public string? idcf_InvoiceDtlCustomFieldCode { get; set; } // Mã trường tùy chỉnh hàng hóa (:31)
    public string? idcf_InvoiceDtlCustomFieldName { get; set; } // Tên trường tùy chỉnh hàng hóa (:33)
}

// ── 6a. Hóa đơn điện tử (port 1:1 từ Invoice_Invoice.cs:9-146, đầy đủ cột nghiệp vụ) ──
public class InvoiceInvoice : IOrgOwned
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
    public string? SourceInvoiceCode { get; set; } = "INVOICEROOT"; // Nguồn hóa đơn (:17)
    public string? InvoiceAdjType { get; set; }            // Loại điều chỉnh: ADJINCREASE/ADJDESCREASE/NORMAL (:18)
    public string? PaymentMethodCode { get; set; } = "TM/CK"; // Hình thức thanh toán (:19)
    public string? InvoiceType2 { get; set; }              // Phân loại hóa đơn phụ (:20)
    public string? InvoiceDateUTC { get; set; }            // Ngày hóa đơn yyyy-MM-dd (:21)
    public string? CustomerNNTCode { get; set; }           // Mã khách hàng NNT (:22)
    public string? CustomerNNTName { get; set; }           // Tên khách hàng (:23)
    public string? CustomerNNTAddress { get; set; }        // Địa chỉ khách hàng (:24)
    public string? CustomerNNTPhone { get; set; }          // SĐT khách hàng (:25)
    public string? CustomerNNTBankName { get; set; }       // Ngân hàng khách hàng (:26)
    public string? CustomerNNTEmail { get; set; }          // Email khách hàng (:27)
    public string? CustomerNNTAccNo { get; set; }          // Số tài khoản khách hàng (:28)
    public string? CustomerNNTBuyerName { get; set; }      // Tên người mua hàng (:29)
    public string? CustomerMST { get; set; }               // Mã số thuế khách hàng (:30)
    public string? TInvoiceCode { get; set; }              // Mã mẫu hóa đơn (:31)
    public string? InvoiceNo { get; set; }                 // Số hóa đơn đã cấp (:32)
    public string? EmailSend { get; set; }                 // Email nhận hóa đơn (:33)
    public string? InvoiceFileSpec { get; set; }           // Nội dung XML/HTML hóa đơn (:34)
    public string? InvoiceFilePath { get; set; }           // Đường dẫn file hóa đơn (:35)
    public string? InvoicePDFFilePath { get; set; }        // Đường dẫn file PDF (:36)
    public decimal TotalValInvoice { get; set; }           // Tổng tiền hàng trước thuế (:37)
    public decimal TotalValVAT { get; set; }               // Tổng tiền thuế VAT (:38)
    public decimal TotalValPmt { get; set; }               // Tổng tiền thanh toán (:39)
    public string? CreateDTimeUTC { get; set; }            // Thời điểm tạo hóa đơn UTC (:40)
    public string? CreateBy { get; set; }                  // Người tạo hóa đơn (:41)
    public string? InvoiceNoDTimeUTC { get; set; }         // Thời điểm cấp số UTC (:42)
    public string? InvoiceNoBy { get; set; }               // Người cấp số (:43)
    public string? SignDTimeUTC { get; set; }              // Thời điểm ký hóa đơn UTC (:44)
    public string? SignBy { get; set; }                    // Người ký hóa đơn (:45)
    public string? ApprDTimeUTC { get; set; }              // Thời điểm duyệt UTC (:46)
    public string? ApprBy { get; set; }                    // Người duyệt (:47)
    public string? CancelDTimeUTC { get; set; }            // Thời điểm hủy UTC (:48)
    public string? CancelBy { get; set; }                  // Người hủy (:49)
    public string? SendEmailDTimeUTC { get; set; }         // Thời điểm gửi email UTC (:50)
    public string? SendEmailBy { get; set; }               // Người gửi email (:51)
    public string? IssuedDTimeUTC { get; set; }            // Thời điểm phát hành UTC (:52)
    public string? IssuedBy { get; set; }                  // Người phát hành (:53)
    public string? DeleteDTimeUTC { get; set; }            // Thời điểm xóa UTC (:54)
    public string? DeleteBy { get; set; }                  // Người xóa (:55)
    public string? AttachedDelFileSpec { get; set; }       // Nội dung file biên bản hủy đính kèm (:56)
    public string? AttachedDelFilePath { get; set; }       // Đường dẫn file biên bản hủy đính kèm (:57)
    public string? DeleteReason { get; set; }              // Lý do hủy/xóa (:58)
    public string? ChangeDTimeUTC { get; set; }            // Thời điểm in chuyển đổi UTC (:59)
    public string? ChangeBy { get; set; }                  // Người in chuyển đổi (:60)
    public string? InvoiceVerifyCQTCode { get; set; }      // Mã xác thực CQT (:61)
    public string? CurrencyCode { get; set; } = "VND";     // Loại tiền tệ (:62)
    public decimal CurrencyRate { get; set; } = 1;         // Tỷ giá quy đổi (:63)
    public decimal ValGoodsNotTaxable { get; set; }        // Hàng hóa không chịu thuế (:64)
    public decimal ValGoodsNotChargeTax { get; set; }      // Hàng hóa không tính thuế (:65)
    public decimal ValGoodsVAT5 { get; set; }              // Tiền hàng thuế suất 5% (:66)
    public decimal ValVAT5 { get; set; }                   // Tiền thuế 5% (:67)
    public decimal ValGoodsVAT10 { get; set; }             // Tiền hàng thuế suất 10% (:68)
    public decimal ValVAT10 { get; set; }                  // Tiền thuế 10% (:69)
    public string? NNTFullName { get; set; }               // Tên đơn vị bán (:70)
    public string? NNTFullAdress { get; set; }             // Địa chỉ đơn vị bán (:71)
    public string? NNTPhone { get; set; }                  // ĐT đơn vị bán (:72)
    public string? NNTFax { get; set; }                    // Fax đơn vị bán (:73)
    public string? NNTEmail { get; set; }                  // Email đơn vị bán (:74)
    public string? NNTWebsite { get; set; }                // Website đơn vị bán (:75)
    public string? NNTAccNo { get; set; }                  // STK đơn vị bán (:76)
    public string? NNTBankName { get; set; }               // Ngân hàng đơn vị bán (:77)
    public string? LUDTimeUTC { get; set; }                // Thời điểm cập nhật cuối UTC (:78)
    public string? LUBy { get; set; }                      // Người cập nhật cuối (:79)
    public string? Remark { get; set; }                    // Ghi chú (:80)
    public string? InvoiceCF1 { get; set; }                // Trường tùy biến hóa đơn 1 (:81)
    public string? InvoiceCF2 { get; set; }                // Trường tùy biến hóa đơn 2 (:82)
    public string? InvoiceCF3 { get; set; }                // Trường tùy biến hóa đơn 3 (:83)
    public string? InvoiceCF4 { get; set; }                // Trường tùy biến hóa đơn 4 (:84)
    public string? InvoiceCF5 { get; set; }                // Trường tùy biến hóa đơn 5 (:85)
    public string? InvoiceCF6 { get; set; }                // Trường tùy biến hóa đơn 6 (:86)
    public string? InvoiceCF7 { get; set; }                // Trường tùy biến hóa đơn 7 (:87)
    public string? InvoiceCF8 { get; set; }                // Trường tùy biến hóa đơn 8 (:88)
    public string? InvoiceCF9 { get; set; }                // Trường tùy biến hóa đơn 9 - Loại hàng hóa/DV (:89)
    public string? InvoiceCF10 { get; set; }               // Trường tùy biến hóa đơn 10 (:90)
    public string? InvoiceStatus { get; set; } = "DRAFT";  // Trạng thái hóa đơn: DRAFT / ISSUED / CANCEL (:91)
    public string? FlagChange { get; set; } = "1";         // Cờ in chuyển đổi 1/0 (:92)
    public string? FlagConfirm { get; set; } = "0";        // Cờ xác nhận kiểm tra hàng hóa 1/0 (:93)
    public string? FlagCheckCustomer { get; set; } = "0";  // Cờ kiểm tra khách hàng 1/0 (:94)
    public string? FlagPushOutSite { get; set; } = "0";    // Cờ đồng bộ ra ngoài 1/0 (:95)
    public string? FlagDeleteOutSite { get; set; } = "0";  // Cờ xóa đồng bộ 1/0 (:96)
    public string? LogLUDTimeUTC { get; set; }             // Vết cập nhật cuối UTC (:97)
    public string? LogLUBy { get; set; }                   // Người sửa log cuối (:98)
    public string? SignedDate { get; set; }                // Ngày ký hóa đơn (:99)
    public string? mpm_PaymentMethodName { get; set; }     // Tên hình thức thanh toán join (:109)
    public string? iti_InvoiceTGroupCode { get; set; }     // Mã loại mẫu hóa đơn join (:115)
    public string? iti_InvoiceType { get; set; }           // Loại hóa đơn join: 01GTKT/02GTTT (:116)
    public string? itg_InvoiceTGroupCode { get; set; }     // Mã nhóm mẫu join (:120)
    public string? itg_Spec_Prd_Type { get; set; } = "SPEC"; // Loại quản lý SP: SPEC/PROCDUCT_ID (:121)
    public string? itg_VATType { get; set; } = "1VAT";     // Loại VAT mẫu: 1VAT/nVAT (:123)
    public string? CopiedFromInvoiceCode { get; set; }     // Số tra cứu hóa đơn nguồn khi CopyAndCreate
}

// ── 6b. Chi tiết dòng hàng hóa đơn (port 1:1 từ Invoice_InvoiceDtl.cs:9-74, 28 cột) ──
public class InvoiceInvoiceDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";          // Số tra cứu hóa đơn (:11)
    public int Idx { get; set; }                           // Số thứ tự dòng hàng (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? SpecCode { get; set; }                  // Mã hàng hóa Spec (:17)
    public string? SpecName { get; set; }                  // Tên hàng hóa Spec (:19)
    public string? ProductID { get; set; }                 // Mã sản phẩm (:21)
    public string? ProductName { get; set; }               // Tên sản phẩm (:23)
    public string? VATRateCode { get; set; }               // Mã thuế suất VAT (:25)
    public decimal VATRate { get; set; }                   // Tỷ lệ thuế % (:27)
    public string? VATDesc { get; set; }                   // Mô tả thuế suất (:29)
    public string? UnitCode { get; set; }                  // Mã đơn vị tính (:31)
    public string? UnitName { get; set; }                  // Tên đơn vị tính (:33)
    public decimal UnitPrice { get; set; }                 // Đơn giá (:35)
    public decimal Qty { get; set; }                       // Số lượng (:37)
    public decimal ValInvoice { get; set; }                // Thành tiền = UnitPrice * Qty - ValDiscount (:39)
    public decimal ValTax { get; set; }                    // Tiền thuế = ValInvoice * VATRate / 100 (:41)
    public string? InventoryCode { get; set; }             // Mã kho (:43)
    public decimal DiscountRate { get; set; }              // Tỷ lệ chiết khấu % (:45)
    public decimal ValDiscount { get; set; }               // Tiền chiết khấu (:47)
    public string? InvoiceDtlStatus { get; set; } = "ACTIVE"; // Trạng thái dòng (:49)
    public string? Remark { get; set; }                    // Ghi chú (:51)
    public string? InvoiceDCF1 { get; set; }               // Trường tùy biến chi tiết 1 (:53)
    public string? InvoiceDCF2 { get; set; }               // Trường tùy biến chi tiết 2 (:55)
    public string? InvoiceDCF3 { get; set; }               // Trường tùy biến chi tiết 3 (:57)
    public string? InvoiceDCF4 { get; set; }               // Trường tùy biến chi tiết 4 (:59)
    public string? InvoiceDCF5 { get; set; }               // Trường tùy biến chi tiết 5 (:61)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:63)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:65)
}

// ── 11 & 12. Giao dịch trả về VNPay (VnPayReturn + VnPayReturnLiceseAdd) ──
public class VnPayTransaction : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string OrderNo { get; set; } = "";              // Số đơn hàng InosLicOrder
    public string PaymentCode { get; set; } = "";          // Mã thanh toán VNPay TxnRef
    public string ReturnType { get; set; } = "REGISTER";   // Loại giao dịch: REGISTER / LICENSE_ADD
    public string? NetworkID { get; set; }                 // Mã mạng lưới
    public string? MST { get; set; }                       // Mã số thuế đơn vị
    public decimal Amount { get; set; }                    // Số tiền thanh toán VND
    public string? vnp_ResponseCode { get; set; }          // Mã kết quả VNPay: "00" = thành công
    public string? vnp_TransactionNo { get; set; }         // Mã giao dịch phía VNPay
    public string? vnp_BankCode { get; set; }              // Ngân hàng thanh toán
    public string? vnp_PayDate { get; set; }               // Ngày giờ thanh toán yyyyMMddHHmmss
    public string? vnp_OrderInfo { get; set; }             // Nội dung đơn hàng
    public string? vnp_SecureHash { get; set; }            // Chữ ký HMAC/MD5 kiểm chứng
    public bool SignatureValid { get; set; }               // Kết quả kiểm tra chữ ký
    public string PaymentStatus { get; set; } = "PENDING"; // Trạng thái: PAID / FAILED / INVALID_SIG
    public string? Message { get; set; }                   // Thông báo hiển thị người dùng
    public int LicenseQtyAdded { get; set; }               // Số lượng license cộng thêm (LICENSE_ADD)
    public string? CreateDTimeUTC { get; set; }            // Thời điểm ghi nhận UTC
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}
