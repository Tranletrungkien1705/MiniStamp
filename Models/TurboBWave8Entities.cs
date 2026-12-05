using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 8 — 12 màn hình 1:1 từ 2019.6.InBrandCloud (V21 Z→N + GenEngine V10)
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Số Serial tồn kho theo kho & sản phẩm (port 1:1 từ Models/Inventory/Inv_InventoryBalanceSerial.cs, 12 cột) ──
public class InvInventoryBalanceSerial : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:11)
    public string InvCode { get; set; } = "";              // Mã kho (:13)
    public string ProductCode { get; set; } = "";          // Mã sản phẩm (:15)
    public string SerialNo { get; set; } = "";             // Số serial (:17)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:19)
    public string? ProductLotNo { get; set; }              // Số lô sản xuất (:21)
    public string? RefNo_Type { get; set; }                // Loại chứng từ tham chiếu (:23)
    public string? RefNo_PK { get; set; }                  // Khóa chứng từ tham chiếu (:25)
    public string? BlockStatus { get; set; } = "0";        // Trạng thái khóa serial 1/0 (:27)
    public string? FlagNG { get; set; } = "0";             // Cờ hàng lỗi NG 1/0 (:29)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:31)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:33)
}

// ── 2. Danh mục Xưởng sản xuất / Dây chuyền (port 1:1 từ Mst_WorkShop.cs, 8 cột) ──
public class MstWorkShop : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string WorkShopCode { get; set; } = "";         // Mã xưởng / dây chuyền (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string WorkShopName { get; set; } = "";         // Tên xưởng / dây chuyền (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:14)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:15)
    public string? FlagInventory { get; set; } = "0";      // Cờ xưởng kiêm kho 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:18)
}

// ── 3. Báo cáo tổng hợp tồn kho tem / vật tư (port 1:1 từ DVP_Inv_StampGeneralBalance.cs, 22 cột) ──
public class DvpInvStampGeneralBalance : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? NetworkID { get; set; }                 // Mã mạng lưới (:11)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:12)
    public string ProductCode { get; set; } = "";          // Mã loại sản phẩm (:13)
    public string InvCode { get; set; } = "";              // Mã kho (:14)
    public string? InvLocalCode { get; set; }              // Mã vị trí trong kho (:15)
    public string? LotNo { get; set; }                     // Số lô sản xuất (:16)
    public string? CreateDTime { get; set; }               // Thời điểm tạo (:17)
    public string? CreateBy { get; set; }                  // Người tạo (:18)
    public string? LUDTime { get; set; }                   // Thời điểm sửa cuối (:19)
    public string? LUBy { get; set; }                      // Người sửa cuối (:20)
    public string? LogLUDTime { get; set; }                // Log thời điểm sửa (:21)
    public string? LogLUBy { get; set; }                   // Log người sửa (:22)
    public decimal QtyID { get; set; }                     // Số lượng tồn ID/tem (:23)
    public string? mp_ProductCode { get; set; }            // Mã loại SP join (:24)
    public string? mp_ProductName { get; set; }            // Tên loại SP join (:25)
    public string? mp_ProductCodeBase { get; set; }        // Mã loại SP gốc (:26)
    public string? mp_ProductCodeUser { get; set; }        // Mã loại SP người dùng (:27)
    public string? mp_UnitCode { get; set; }               // Mã đơn vị tính (:28)
    public decimal mp_ValConvert { get; set; } = 1;        // Giá trị quy đổi (:29)
    public string? mii_InvCode { get; set; }               // Mã kho hiển thị (:30)
    public string? mii_InvName { get; set; }               // Tên kho hiển thị (:31)
    public string? mp_FlagSerial { get; set; } = "0";      // Cờ quản lý Serial 1/0 (:32)
}

// ── 4a. Chi tiết mức khuyến mãi (port 1:1 từ LQDMS/Prm_PromotionPrm.cs, 19 cột) ──
public class PrmPromotionPrm : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PRMCodeSys { get; set; } = "";           // Mã CTKM hệ thống (:11)
    public int Idx { get; set; } = 1;                      // Thứ tự mức khuyến mãi (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public decimal Qty { get; set; } = 1;                  // Số lượng tối thiểu áp dụng (:14)
    public decimal UPDc { get; set; }                      // Giảm giá sản phẩm theo tiền (:15)
    public decimal UPRateDc { get; set; }                  // Giảm giá sản phẩm theo % (:16)
    public decimal UPDcMax { get; set; }                   // Giảm giá SP tối đa ứng với % (:17)
    public decimal ValOrdDc { get; set; }                  // Giảm giá đơn hàng theo tiền (:18)
    public decimal ValOrdRateDc { get; set; }              // Giảm giá đơn hàng theo % (:19)
    public decimal ValOrdDcMax { get; set; }               // Giảm giá đơn hàng tối đa (:20)
    public string? CurrencyCode { get; set; } = "VND";     // Loại tiền tệ mặc định VND (:21)
    public decimal ExchangeRate { get; set; } = 1;         // Tỉ giá quy đổi mặc định 1 (:22)
    public string? FlagOverwriteUPSell { get; set; } = "0"; // Ghi đè giá bán Case 1.5 (:23)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:24)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:26)
    public string? FlagMulti { get; set; } = "0";          // Cờ áp dụng nhiều lần (:27)
    public decimal SetCountOrd { get; set; }               // Số suất đơn hàng áp dụng (:28)
    public string? MapIdx { get; set; }                    // Mã nhóm liên kết Case 1.5 (:31)
}

// ── 4b. Hàng hóa / nhóm hàng áp dụng trong CTKM (port 1:1 từ LQDMS/Prm_PromotionPrmSpec.cs, 15 cột) ──
public class PrmPromotionPrmSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PRMCodeSys { get; set; } = "";           // Mã CTKM hệ thống (:11)
    public int Idx { get; set; } = 1;                      // Thứ tự dòng (:12)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:13)
    public string RefCode { get; set; } = "";              // Mã hàng hóa / nhóm / voucher (:14)
    public string? RefType { get; set; } = "PRODUCT";      // Loại tham chiếu PRODUCT/PRODUCTGROUP (:15)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:18)
    public string? U_RefCode { get; set; }                 // Mã hiển thị người dùng nhập (:20)
    public string? U_RefName { get; set; }                 // Tên hiển thị người dùng nhập (:22)
    public string? U_UnitCode { get; set; }                // Đơn vị tính (:24)
    public string? U_VATRateCode { get; set; }             // Mã thuế suất VAT (:26)
    public decimal? U_VATRate { get; set; }                // Thuế suất % (:28)
    public string? MapIdx { get; set; }                    // Mã nhóm liên kết Case 1.5 (:30)
    public string? ProductImagePath { get; set; }          // Đường dẫn ảnh sản phẩm (:31)
}

// ── 6. Nhật ký đăng nhập hệ thống (port 1:1 từ AccountController.Login + LoginModel.cs, 8 cột) ──
public class SysUserLoginLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string UserCode { get; set; } = "";             // Mã đăng nhập (UserCodeLogin)
    public string? MST { get; set; }                       // Mã số thuế đơn vị
    public string? NetworkID { get; set; }                 // Mã mạng lưới
    public string? IpAddress { get; set; }                 // Địa chỉ IP đăng nhập
    public bool RememberMe { get; set; }                   // Ghi nhớ phiên đăng nhập
    public string LoginStatus { get; set; } = "SUCCESS";   // Trạng thái: SUCCESS / FAILED / LOCKED
    public string? RedirectUrl { get; set; }               // URL chuyển hướng sau đăng nhập
    public string? LoginDTimeUTC { get; set; }             // Thời điểm đăng nhập UTC
}

// ── 9. Danh mục Thuế suất VAT (port 1:1 từ Mst_VATRate.cs, 8 cột) ──
public class MstVATRate : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string VATRateCode { get; set; } = "";          // Mã thuế suất: VAT0/VAT5/VAT8/VAT10/KCT (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public decimal VATRate { get; set; }                   // Mức thuế suất % (:15)
    public string VATDesc { get; set; } = "";              // Mô tả thuế suất (:17)
    public string? Remark { get; set; }                    // Ghi chú (:19)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
}

// ── 11a. Danh mục Tỉnh / Thành phố (port 1:1 từ Mst_Province.cs, 5 cột) ──
public class MstProvince : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ProvinceCode { get; set; } = "";         // Mã tỉnh/thành phố (:11)
    public string ProvinceName { get; set; } = "";         // Tên tỉnh/thành phố (:13)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:19)
}

// ── 11b & 12. Danh mục Quận / Huyện (port 1:1 từ Mst_District.cs, 6 cột) ──
public class MstDistrict : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string DistrictCode { get; set; } = "";         // Mã quận/huyện (:11)
    public string ProvinceCode { get; set; } = "";         // Mã tỉnh/thành phố trực thuộc (:13)
    public string DistrictName { get; set; } = "";         // Tên quận/huyện (:15)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:21)
}
