using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 9 (FINAL-B) — 12 màn hình 1:1 từ 2019.6.InBrandCloud (V21 + GenEngine V10)
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Danh mục Thương hiệu (port 1:1 từ OS_PrdCenter_Mst_Brand.cs, 9 cột) ──
public class OSPrdCenterMstBrand : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string BrandCode { get; set; } = "";            // Mã thương hiệu (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string BrandName { get; set; } = "";            // Tên thương hiệu (:17)
    public string? NetworkBrandCode { get; set; }          // Mã thương hiệu chung mạng lưới (:19)
    public string? Remark { get; set; }                    // Ghi chú (:21)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:23)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:27)
}

// ── 2. Danh mục Dòng sản phẩm / Model (port 1:1 từ OS_PrdCenter_Mst_Model.cs, 13 cột) ──
public class OSPrdCenterMstModel : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string ModelCode { get; set; } = "";            // Mã model (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string ModelName { get; set; } = "";            // Tên model (:17)
    public string? OrgModelCode { get; set; }              // Mã model tại đơn vị (:19)
    public string? BrandCode { get; set; }                 // Mã thương hiệu (:21)
    public string? NetworkModelCode { get; set; }          // Mã model chung mạng lưới (:23)
    public string? Remark { get; set; }                    // Ghi chú (:25)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:27)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:29)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:31)
    public string? mb_BrandCode { get; set; }              // Mã Brand join (:34)
    public string? mb_BrandName { get; set; }              // Tên Brand join (:36)
}

// ── 3. Danh mục Tiền tệ & Tỷ giá (port 1:1 từ OS_PrdCenter_Mst_CurrencyEx.cs, 11 cột) ──
public class OSPrdCenterMstCurrencyEx : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string CurrencyCode { get; set; } = "";         // Mã tiền tệ: VND, USD, EUR... (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string CurrencyName { get; set; } = "";         // Tên tiền tệ (:15)
    public string? BaseCurrencyCode { get; set; } = "VND"; // Đồng tiền quy đổi gốc (:17)
    public decimal BuyRate { get; set; } = 1;              // Tỷ giá mua (:19)
    public decimal SellRate { get; set; } = 1;             // Tỷ giá bán (:21)
    public string? UpdatedTime { get; set; }               // Thời điểm cập nhật tỷ giá (:23)
    public string? InterEx { get; set; }                   // Nguồn tỷ giá liên ngân hàng (:25)
    public string? Remark { get; set; }                    // Ghi chú (:27)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:29)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:31)
}

// ── 4. Bảng giá Đặc tả Sản phẩm (port 1:1 từ OS_PrdCenter_Mst_SpecPrice.cs, 15 cột) ──
public class OSPrdCenterMstSpecPrice : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string SpecCode { get; set; } = "";             // Mã đặc tả sản phẩm (:13)
    public string UnitCode { get; set; } = "";             // Mã đơn vị tính (:15)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:17)
    public decimal BuyPrice { get; set; }                  // Giá mua (:19)
    public decimal SellPrice { get; set; }                 // Giá bán (:21)
    public string? CurrencyCode { get; set; } = "VND";     // Mã tiền tệ (:23)
    public decimal DiscountVND { get; set; }               // Chiết khấu VNĐ (:25)
    public string? VATRateCode { get; set; } = "VAT10";    // Mã thuế suất VAT (:27)
    public string? EffectDTimeStart { get; set; }          // Thời điểm bắt đầu hiệu lực (:29)
    public string? EffectDTimeEnd { get; set; }            // Thời điểm kết thúc hiệu lực (:31)
    public string? Remark { get; set; }                    // Ghi chú (:33)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:35)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:37)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:39)
}

// ── 5. Danh mục Loại đặc tả 1 (port 1:1 từ OS_PrdCenter_Mst_SpecType1.cs, 8 cột) ──
public class OSPrdCenterMstSpecType1 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string SpecType1 { get; set; } = "";            // Mã nhóm đặc tả 1 (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string SpecType1Name { get; set; } = "";        // Tên nhóm đặc tả 1 (:17)
    public string? Remark { get; set; }                    // Ghi chú (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 6. Danh mục Loại đặc tả 2 (port 1:1 từ OS_PrdCenter_Mst_SpecType2.cs, 8 cột) ──
public class OSPrdCenterMstSpecType2 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string SpecType2 { get; set; } = "";            // Mã nhóm đặc tả 2 (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string SpecType2Name { get; set; } = "";        // Tên nhóm đặc tả 2 (:17)
    public string? Remark { get; set; }                    // Ghi chú (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 7. Quy đổi Đơn vị tính Đặc tả (port 1:1 từ OS_PrdCenter_Mst_SpecUnit.cs, 16 cột) ──
public class OSPrdCenterMstSpecUnit : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string SpecCode { get; set; } = "";             // Mã đặc tả sản phẩm (:13)
    public string UnitCode { get; set; } = "";             // Mã đơn vị quy đổi (:15)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:17)
    public string? StandardUnitCode { get; set; }          // Mã đơn vị chuẩn (:19)
    public string? SpecUnitDesc { get; set; }              // Mô tả đơn vị quy đổi (:21)
    public decimal Qty { get; set; } = 1;                  // Số lượng quy đổi về đơn vị chuẩn (:23)
    public decimal Length { get; set; }                    // Chiều dài (:25)
    public decimal Width { get; set; }                     // Chiều rộng (:27)
    public decimal Height { get; set; }                    // Chiều cao (:29)
    public decimal Volume { get; set; }                    // Thể tích (:31)
    public decimal Weight { get; set; }                    // Khối lượng (:33)
    public string? Remark { get; set; }                    // Ghi chú (:35)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:37)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:39)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:41)
}

// ── 8. Chiến dịch Bản tin Thông báo (port 1:1 từ RptSvND_Notify.cs, 24 cột) ──
public class RptSvNDNotify : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string NotifyID { get; set; } = "";             // Mã bản tin thông báo (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:13)
    public string? TopicID { get; set; }                   // Mã chủ đề Firebase (:14)
    public string? NotifyType { get; set; }                // Loại thông báo (:15)
    public string? NotifyChannelID { get; set; }           // Kênh gửi thông báo (:16)
    public string? NotifyDTimeFrom { get; set; }           // Thời điểm hiệu lực từ (:17)
    public string? NotifyDTimeTo { get; set; }             // Thời điểm hiệu lực đến (:18)
    public string NotifyTitle { get; set; } = "";          // Tiêu đề thông báo (:19)
    public string? NotifyContent { get; set; }             // Nội dung thông báo (:20)
    public int QtyNotiSent { get; set; }                   // Số lượng đã gửi (:21)
    public int QtyUserRead { get; set; }                   // Số người dùng đã đọc (:22)
    public int QtyTotalRead { get; set; }                  // Tổng lượt đọc (:23)
    public string? NotifyStatus { get; set; } = "PENDING"; // Trạng thái: PENDING (Chờ duyệt) / APPROVE (Đã duyệt/gửi) (:24)
    public string? NNTName { get; set; }                   // Tên đơn vị phát hành (:25)
    public string? LogoFilePath { get; set; }              // Đường dẫn logo (:26)
    public string? FirebaseTimeStamp { get; set; }         // Dấu thời gian gửi Firebase (:27)
    public string? CreateDTimeUTC { get; set; }            // Thời điểm tạo UTC (:28)
    public string? CreateBy { get; set; }                  // Người tạo (:29)
    public string? LUDTimeUTC { get; set; }                // Thời điểm sửa cuối UTC (:30)
    public string? LUBy { get; set; }                      // Người sửa cuối (:31)
    public string? Remark { get; set; }                    // Ghi chú (:32)
    public string? LogLUDTimeUTC { get; set; }             // Log thời điểm cập nhật UTC (:33)
    public string? LogLUBy { get; set; }                   // Log người cập nhật (:34)
}

// ── 9a. Chính sách Đổi điểm Quà tặng (port 1:1 từ RptSvND_Plc_ExchangePolicy.cs, 17 cột) ──
public class RptSvNDPlcExchangePolicy : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PolicyNo { get; set; } = "";             // Mã chính sách đổi quà (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string? EffDatePolicyFrom { get; set; }         // Thời gian bắt đầu chính sách (:14)
    public string? EffDatePolicyTo { get; set; }           // Thời gian kết thúc chính sách (:15)
    public string? ExchangeGuide { get; set; }             // Hướng dẫn đổi quà (:16)
    public string? MST { get; set; }                       // Mã số thuế đơn vị (:17)
    public string? NNTFullName { get; set; }               // Tên đầy đủ đơn vị (:19)
    public string? CreateDTimeUTC { get; set; }            // Thời điểm tạo UTC (:20)
    public string? CreateBy { get; set; }                  // Người tạo (:21)
    public string? LUDTimeUTC { get; set; }                // Thời điểm sửa cuối UTC (:22)
    public string? LUBy { get; set; }                      // Người sửa cuối (:23)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:24)
    public string? Remark { get; set; }                    // Ghi chú (:25)
    public string? LogLUDTimeUTC { get; set; }             // Log thời điểm cập nhật UTC (:26)
    public string? LogLUBy { get; set; }                   // Log người cập nhật (:27)
}

// ── 9b. Chi tiết Sản phẩm Đổi điểm (port 1:1 từ RptSvND_Plc_ExchangePolicyDtl.cs, 12 cột) ──
public class RptSvNDPlcExchangePolicyDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PolicyNo { get; set; } = "";             // Mã chính sách đổi quà (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string ProductCode { get; set; } = "";          // Mã loại sản phẩm quy đổi (:13)
    public string? OrgID_PD { get; set; }                  // OrgID của loại sản phẩm quy đổi (:14)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? ProductCodeUser { get; set; }           // Mã sản phẩm người dùng (:16)
    public string? ProductName { get; set; }               // Tên loại sản phẩm (:17)
    public decimal ValExchangePoint { get; set; }          // Điểm quy đổi cho 1 sản phẩm (:18)
    public decimal QtyRemain { get; set; }                 // Số lượng còn lại (:19)
    public string? ProductImagePath { get; set; }          // Đường dẫn ảnh sản phẩm (:20)
    public string? LogLUDTimeUTC { get; set; }             // Log thời điểm cập nhật UTC (:21)
    public string? LogLUBy { get; set; }                   // Log người cập nhật (:22)
}

// ── 10. Quản lý Gói Module Giải pháp (port 1:1 từ Sys_Modules.cs V21 & GenEngine V10, 12 cột) ──
public class SysModule : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ModuleCode { get; set; } = "";           // Mã module (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string? SolutionCode { get; set; } = "idocNet.TVAN.HDDT"; // Mã giải pháp (:15)
    public string ModuleName { get; set; } = "";           // Tên module (:17)
    public string? Description { get; set; }               // Mô tả chi tiết module (:19)
    public int QtyInvoice { get; set; }                    // Số lượng hóa đơn/tem cấp phép (:21)
    public decimal ValCapacity { get; set; }               // Dung lượng lưu trữ GB (:23)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:25)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:27)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:29)
    public string? ss_SolutionCode { get; set; }           // Mã solution join (:31)
    public string? ss_SolutionName { get; set; }           // Tên solution join (:33)
}

// ── 11a. Nhóm Hiển thị Cột (port 1:1 từ View_GroupView, 6 cột) ──
public class ViewGroupView : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupViewCode { get; set; } = "";        // Mã nhóm hiển thị
    public string GroupViewName { get; set; } = "";        // Tên nhóm hiển thị
    public string? NetworkID { get; set; }                 // Mã mạng lưới
    public string? Remark { get; set; }                    // Ghi chú nhóm hiển thị
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 11b. Danh mục Cột Hiển thị (port 1:1 từ View_ColumnView, 6 cột) ──
public class ViewColumnView : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ColumnViewCode { get; set; } = "";       // Mã cột hiển thị
    public string ColumnViewName { get; set; } = "";       // Tên cột hiển thị
    public string? NetworkID { get; set; }                 // Mã mạng lưới
    public string? Remark { get; set; }                    // Ghi chú nhóm hiển thị
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 11c. Phân quyền Hiển thị Cột theo Nhóm (port 1:1 từ View_ColumnInGroup.cs, 11 cột) ──
public class ViewColumnInGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string GroupViewCode { get; set; } = "";        // Mã nhóm hiển thị (:11)
    public string ColumnViewCode { get; set; } = "";       // Mã cột hiển thị (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:17)
    public string? Remark { get; set; }                    // Ghi chú (:19)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? vgrv_GroupViewCode { get; set; }        // Mã nhóm hiển thị join (:25)
    public string? vgrv_GroupViewName { get; set; }        // Tên nhóm hiển thị join (:27)
    public string? vclv_ColumnViewCode { get; set; }       // Mã cột hiển thị join (:29)
    public string? vclv_ColumnViewName { get; set; }       // Tên cột hiển thị join (:31)
}

// ── 12. Nhật ký Phát hành Hóa đơn Ký số SSE (port 1:1 từ GenEngine V10 Invoice_SSE, 10 cột) ──
public class InvoiceSseLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceCode { get; set; } = "";          // Số tra cứu hóa đơn (Invoice_SSE)
    public string? NetworkID { get; set; }                 // Mã mạng lưới
    public string? MST { get; set; }                       // Mã số thuế đơn vị phát hành
    public string SignDate { get; set; } = "";             // Ngày ký phát hành (yyyy-MM-dd, quy tắc <= 60 ngày)
    public string? SerialNumberCA { get; set; }            // Số serial chữ ký số USB Token / HSM
    public string? FlagPrint { get; set; } = "0";          // Cờ phát hành & in (0: chỉ phát hành, 1: phát hành & in)
    public string? XmlHash { get; set; }                   // Mã băm dữ liệu XML ký số
    public string Status { get; set; } = "ISSUED";         // Trạng thái ký số: ISSUED / FAILED
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm phát hành UTC
    public string? LogLUBy { get; set; }                   // Người thực hiện phát hành
}
