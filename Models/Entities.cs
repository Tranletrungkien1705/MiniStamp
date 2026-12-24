using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ── Multi-tenant ─────────────────────────────────────────────────────
public class Org
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
public interface IOrgOwned { Guid OrgId { get; set; } }

public enum StampStatus { Generated = 0, Activated = 1, Void = 2 }

// ── Sản phẩm (mở rộng 1:1 từ Mst_Product — VinaCore.MiniStamp.Common/Models/ProductCenter/Mst_Product.cs:11-89) ──
public class Product : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ MiniStamp (cột DB "OrgId")
    public string Code { get; set; } = "";              // Mã ngắn nội bộ (đồng bộ với ProductCode/ProductCodeUser)
    public string Name { get; set; } = "";              // Tên sản phẩm (đồng bộ với ProductName)
    public string? Manufacturer { get; set; }           // Nhà sản xuất
    public string? Description { get; set; }            // Mô tả ngắn
    public int WarrantyMonths { get; set; } = 12;       // Số tháng bảo hành

    // ── 68 cột nguồn Mst_Product (Const.Main.cs:2533-2582 & Mst_Product.cs:13-88) ──
    [Column("MstOrgID")]
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (cột DB "MstOrgID" tránh đụng cột tenant "OrgId")
    public string? ProductCode { get; set; }            // Mã sản phẩm hệ thống (Mst_Product.cs:14)
    public string? NetworkID { get; set; }              // Mã mạng lưới (Mst_Product.cs:15)
    public string? ProductLevelSys { get; set; }        // Cấp sản phẩm hệ thống: ROOTPRD / BASEPRD / L2PRD (:16)
    public string? ProductCodeUser { get; set; }        // Mã hàng hóa người dùng nhập (:17)
    public string? BrandCode { get; set; }              // Mã thương hiệu (:18)
    public string? ProductType { get; set; }            // Loại sản phẩm: PRODUCT / COMBO / SERVICE (:19)
    public string? ProductGrpCode { get; set; }         // Mã nhóm hàng hóa (:20)
    public string? ProductName { get; set; }            // Tên hàng hóa (:21)
    public string? ProductNameEN { get; set; }          // Tên hàng hóa tiếng Anh (:22)
    public string? ProductBarCode { get; set; }         // Mã vạch Bar code (:23)
    public string? ProductCodeNetwork { get; set; }     // Mã hàng hóa toàn mạng lưới (:24)
    public string? ProductCodeBase { get; set; }        // Mã hàng hóa cơ bản Base (:25)
    public string? ProductCodeRoot { get; set; }        // Mã hàng hóa gốc Root (:26)
    public string? ProductImagePathList { get; set; }   // Danh sách đường dẫn ảnh (:27)
    public string? ProductFilePathList { get; set; }    // Danh sách file đính kèm (:28)
    public string? FlagSerial { get; set; }             // Cờ quản lý theo Serial 1/0 (:29)
    public string? FlagLot { get; set; }                // Cờ quản lý theo Lô 1/0 (:30)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi đơn vị (:31)
    public string? VATRateCode { get; set; }            // Mã thuế suất VAT (:32)
    public string? UnitCode { get; set; }               // Mã đơn vị tính cơ bản (:33)
    public string? FlagSell { get; set; }               // Cờ cho phép bán 1/0 (:34)
    public string? FlagBuy { get; set; }                // Cờ cho phép mua 1/0 (:35)
    public decimal UPBuy { get; set; }                  // Đơn giá mua (:36)
    public decimal UPSell { get; set; }                 // Đơn giá bán (:37)
    public decimal QtyMaxSt { get; set; }               // Tồn kho tối đa (:38)
    public decimal QtyMinSt { get; set; }               // Tồn kho tối thiểu (:39)
    public decimal QtyEffSt { get; set; }               // Tồn kho tối ưu (:40)
    public string? ListOfPrdDynamicFieldValue { get; set; } // Giá trị các trường động bổ sung dạng JSON (:41)
    public string? ProductStd { get; set; }             // Tiêu chuẩn sản phẩm (:42)
    public string? ProductExpiry { get; set; }          // Hạn sử dụng (:43)
    public string? ProductQuyCach { get; set; }         // Quy cách đóng gói (:44)
    public string? ProductMnfUrl { get; set; }          // Đường dẫn nhà sản xuất (:45)
    public string? ProductIntro { get; set; }           // Giới thiệu sản phẩm (:46)
    public string? ProductUserGuide { get; set; }       // Hướng dẫn sử dụng (:47)
    public string? ProductDrawing { get; set; }         // Bản vẽ sản phẩm (:48)
    public string? ProductOrigin { get; set; }          // Xuất xứ sản phẩm (:49)
    public string? FlagFG { get; set; }                 // Cờ thành phẩm 1/0 (:50)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:51)
    public string? CreateBy { get; set; }               // Người tạo (:52)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:53)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:54)
    public string? FlagActive { get; set; } = "1";      // Trạng thái kinh doanh 1/0 (:55)
    public string? Remark { get; set; }                 // Ghi chú (:56)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm ghi log sửa cuối UTC (:57)
    public string? LogLUBy { get; set; }                // Người ghi log sửa cuối (:58)
    public string? ListAttribute { get; set; }          // Danh sách thuộc tính sản phẩm JSON (:59)
    public string? ListBOM { get; set; }                // Danh sách thành phần BOM JSON (:60)
    public string? ProductDelType { get; set; }         // Loại xóa sản phẩm (:61)
    public string? mb_BrandName { get; set; }           // Tên thương hiệu hiển thị (:62)
    public string? mpg_ProductGrpName { get; set; }     // Tên nhóm hàng hiển thị (:63)
    public string? mpt_ProductType { get; set; }        // Mã loại sản phẩm join (:65)
    public string? mpt_ProductTypeName { get; set; }    // Tên loại sản phẩm hiển thị (:66)
    public decimal? mvat_VATRate { get; set; }          // Phần trăm thuế VAT (:67)
    public string? DTimeUsed { get; set; }              // Thời điểm sử dụng gần nhất (:69)
    public string? CustomField1 { get; set; }           // Trường tùy biến 1 (:70)
    public string? CustomField2 { get; set; }           // Trường tùy biến 2 (:71)
    public string? CustomField3 { get; set; }           // Trường tùy biến 3 (:72)
    public string? CustomField4 { get; set; }           // Trường tùy biến 4 (:73)
    public string? CustomField5 { get; set; }           // Trường tùy biến 5 (:74)
    public string? SolutionCode { get; set; }           // Mã giải pháp (:75)
    public string? CodeGuid { get; set; }               // Mã GUID định danh (:77)
    public string? GTIN { get; set; }                   // Mã GTIN quốc tế (:78)
    public string? SSCCType { get; set; }               // Loại mã SSCC (:79)
    public string? FlagProduct { get; set; }            // Cờ sản phẩm 1/0 (:80)
    public decimal? ppdtl_ValPrice { get; set; }        // Giá hàng hóa theo bảng giá (:83)
    public string? ELTSMSTId { get; set; }              // Mã đồng bộ ElasticSearch (:87)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (:88)
}

// ── Khách hàng / Đối tác (port 1:1 từ Mst_Customer — Models/Customer/Mst_Customer.cs:12-89, 76 cột) ──
public class MstCustomer : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:14)
    public string CustomerCodeSys { get; set; } = "";   // Mã khách hàng hệ thống (:15)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:16)
    public string CustomerCode { get; set; } = "";      // Mã khách hàng hiển thị (:17)
    public string? CustomerType { get; set; }           // Mã loại khách hàng (:18)
    public string? CustomerGrpCode { get; set; }        // Mã nhóm khách hàng (:19)
    public string? CustomerSourceCode { get; set; }     // Mã nguồn khách hàng (:20)
    public string CustomerName { get; set; } = "";      // Tên khách hàng (:21)
    public string? CustomerNameEN { get; set; }         // Tên khách hàng tiếng Anh (:22)
    public string? CustomerGender { get; set; }         // Giới tính: male / female / other (:23)
    public string? CustomerPhoneNo { get; set; }        // Điện thoại cố định (:24)
    public string? CustomerMobilePhone { get; set; }    // Điện thoại di động (:25)
    public string? ProvinceCode { get; set; }           // Mã tỉnh/thành (:26)
    public string? DistrictCode { get; set; }           // Mã quận/huyện (:27)
    public string? WardCode { get; set; }               // Mã phường/xã (:28)
    public string? AreaCode { get; set; }               // Mã khu vực (:29)
    public string? CustomerAvatarName { get; set; }     // Tên ảnh đại diện (:30)
    public string? CustomerAvatarSpec { get; set; }     // Thông số ảnh đại diện (:31)
    public string? FlagCustomerAvatarPath { get; set; } // Cờ đường dẫn ảnh đại diện (:32)
    public string? CustomerAvatarPath { get; set; }     // Đường dẫn ảnh đại diện (:33)
    public string? CustomerAddress { get; set; }        // Địa chỉ khách hàng (:34)
    public string? CustomerEmail { get; set; }          // Email khách hàng (:35)
    public string? CustomerDateOfBirth { get; set; }    // Ngày sinh / Ngày thành lập (:36)
    public string? GovIDType { get; set; }              // Mã loại giấy tờ tùy thân (:37)
    public string? GovIDCardNo { get; set; }            // Số giấy tờ CMND/CCCD/GPKD (:38)
    public string? GovIDCardDate { get; set; }          // Ngày cấp giấy tờ (:39)
    public string? GovIDCardPlace { get; set; }         // Nơi cấp giấy tờ (:40)
    public string? TaxCode { get; set; }                // Mã số thuế nội bộ (:41)
    public string? BankCode { get; set; }               // Mã ngân hàng (:42)
    public string? BankName { get; set; }               // Tên ngân hàng (:43)
    public string? BankAccountNo { get; set; }          // Số tài khoản ngân hàng (:44)
    public string? RepresentName { get; set; }          // Người đại diện (:45)
    public string? RepresentPosition { get; set; }      // Chức vụ người đại diện (:46)
    public string? UserCodeOwner { get; set; }          // Người sở hữu / phụ trách (:47)
    public string? ContactName { get; set; }            // Người liên hệ (:48)
    public string? ContactPhone { get; set; }           // Điện thoại liên hệ (:49)
    public string? ContactEmail { get; set; }           // Email liên hệ (:50)
    public string? Fax { get; set; }                    // Số Fax (:51)
    public string? Facebook { get; set; }               // Tài khoản Facebook (:52)
    public string? InvoiceCustomerName { get; set; }    // Người mua hàng trên hóa đơn (:53)
    public string? InvoiceCustomerAddress { get; set; } // Địa chỉ nhận hợp đồng/hóa đơn (:54)
    public string? InvoiceOrgName { get; set; }         // Tên tổ chức xuất hóa đơn (:55)
    public string? InvoiceEmailSend { get; set; }       // Email nhận hợp đồng/hóa đơn (:56)
    public string? MST { get; set; }                    // Mã số thuế hóa đơn (:57)
    public string? ListOfCustDynamicFieldValue { get; set; } // Giá trị trường động khách hàng JSON (:58)
    public string? FlagDealer { get; set; } = "0";      // Cờ Đại lý 1/0 (:59)
    public string? FlagSupplier { get; set; } = "0";    // Cờ Nhà cung cấp 1/0 (:60)
    public string? FlagEndUser { get; set; } = "0";     // Cờ Khách hàng cuối 1/0 (:61)
    public string? FlagShipper { get; set; } = "0";     // Cờ Đơn vị giao hàng 1/0 (:62)
    public string? FlagBank { get; set; } = "0";        // Cờ Ngân hàng 1/0 (:63)
    public string? FlagInsurrance { get; set; } = "0";  // Cờ Bảo hiểm 1/0 (:64)
    public string? DTimeUsed { get; set; }              // Thời điểm sử dụng gần nhất (:65)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:66)
    public string? CreateBy { get; set; }               // Người tạo (:67)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:68)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:69)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:70)
    public string? GLN { get; set; }                    // Mã định danh vị trí toàn cầu GLN (:71)
    public string? Remark { get; set; }                 // Ghi chú (:72)
    public string? Coordinates { get; set; }            // Tọa độ bản đồ (:73)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:74)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:75)
    public string? Org_NNTFullName { get; set; }        // Tên đầy đủ tổ chức (:76)
    public string? Network_NNTFullName { get; set; }    // Tên đầy đủ mạng lưới (:77)
    public string? mct_CustomerTypeName { get; set; }   // Tên loại khách hàng hiển thị (:78)
    public string? mcg_CustomerGrpName { get; set; }    // Tên nhóm khách hàng hiển thị (:79)
    public string? mcs_CustomerSourceName { get; set; } // Tên nguồn khách hàng hiển thị (:80)
    public string? mp_ProvinceName { get; set; }        // Tên tỉnh/thành hiển thị (:81)
    public string? md_DistrictName { get; set; }        // Tên quận/huyện hiển thị (:82)
    public string? mw_WardName { get; set; }            // Tên phường/xã hiển thị (:83)
    public string? ma_AreaName { get; set; }            // Tên khu vực hiển thị (:84)
    public string? mg_GovIDTypeName { get; set; }       // Tên loại giấy tờ hiển thị (:85)
    public string? SolutionCode { get; set; }           // Mã giải pháp (:86)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (:87)
    public string? OrgIDCTMInvoice { get; set; }        // Mã Org KH xuất hóa đơn (:88)
    public string? CTMCodeSysInvoice { get; set; }      // Mã hệ thống KH xuất hóa đơn (:89)
}

// ── Chi tiết phiếu xuất kho (port 1:1 từ InvF_InventoryOutDtl — Models/Inventory/InvF_InventoryOutDtl.cs:9-75 + Lot/Serial/Cover) ──
public class InvFInventoryOutDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    // ── 26 cột nguồn InvF_InventoryOutDtl.cs:11-73 ──
    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho (:11)
    public string? InvCodeOutActual { get; set; }       // Mã kho / vị trí xuất thực tế (:13)
    public string? ProductCodeRoot { get; set; }        // Mã hàng hóa gốc (:15)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:17)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:19)
    public decimal Qty { get; set; }                    // Số lượng xuất (:21)
    public decimal UPOut { get; set; }                  // Đơn giá xuất / Giá bán (:23)
    public decimal UPOutDesc { get; set; }              // Giảm giá đơn vị (:25)
    public decimal ValOut { get; set; }                 // Tổng tiền hàng detail (:27)
    public decimal ValOutDesc { get; set; }             // Tổng tiền giảm giá detail (:29)
    public decimal ValOutAfterDesc { get; set; }        // Thành tiền sau giảm giá (:31)
    public string? UnitCode { get; set; }               // Đơn vị tính (:33)
    public string? IF_InvOutStatusDtl { get; set; }     // Trạng thái chi tiết phiếu xuất (:35)
    public string? Remark { get; set; }                 // Ghi chú (:37)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:39)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:41)
    public string? FlagLot { get; set; } = "0";         // Cờ quản lý Lô 1/0 (:44)
    public string? FlagSerial { get; set; } = "0";      // Cờ quản lý Serial 1/0 (:47)
    public string? ProductType { get; set; }            // Loại hàng hóa: PRODUCT / COMBO (:50)
    public string? mp_ProductCodeUser { get; set; }     // Mã hàng hóa người dùng (:53)
    public string? mp_ProductCodeBase { get; set; }     // Mã hàng hóa cơ bản (:56)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa (TV) (:59)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi đơn vị (:62)
    public decimal QtyInv { get; set; }                 // Số lượng tồn kho (:65)
    public string? mii_InvCode { get; set; }            // Mã kho hiển thị (:71)
    public string? mii_InvName { get; set; }            // Tên kho hiển thị (:73)

    // ── 7 cột bổ sung từ Load_Table_InvF_InventoryOutDtl.cshtml (Cover + InstLot + InstSerial) ──
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string? ListInvCodeOutActual { get; set; }   // Danh sách vị trí xuất thực tế (InvF_InventoryOutCover.cs:65)
    public decimal QtyTotalOK { get; set; }             // Tổng tồn kho khả dụng (Load_Table_InvF_InventoryOutDtl.cshtml:389)
    public string? ProductLotNo { get; set; }           // Số lô xuất (InvF_InventoryOutInstLot :293)
    public string? ProductionDate { get; set; }         // Ngày sản xuất lô (:294)
    public string? ExpiredDate { get; set; }            // Hạn sử dụng lô (:295)
    public string? SerialNo { get; set; }               // Số Serial xuất (InvF_InventoryOutInstSerial :336)
}

// ── Lô tem (1 lần sinh tem cho 1 SP + lô SX) ─────────────────────────
public class StampBatch : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string Code { get; set; } = "";
    public int ProductId { get; set; }
    public string LotNo { get; set; } = "";
    public DateTime MfgDate { get; set; } = DateTime.Today;
    public int Quantity { get; set; }
    public string CreatedBy { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // ── Enterprise Lifecycle: Generated -> Printed -> AssignedToOutbound -> ActivatedByCustomer -> Revoked/Recalled ──
    public string LifecycleStatus { get; set; } = "Generated";
    public string? AssignedOutNo { get; set; }
    public string? AssignedDealerCode { get; set; }
    public string? AssignedAreaCode { get; set; }
    public DateTime? PrintedAt { get; set; }
    public string? PrintedBy { get; set; }
    public DateTime? AssignedAt { get; set; }
    public string? AssignedBy { get; set; }
    public DateTime? RecalledAt { get; set; }
    public string? RecallReason { get; set; }

    public Product Product { get; set; } = null!;
    public List<Stamp> Stamps { get; set; } = [];
}

// ── Tem (mỗi con tem = 1 QR duy nhất toàn cục) ───────────────────────
public class Stamp : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string QrId { get; set; } = "";        // mã QR duy nhất TOÀN CỤC (người tiêu dùng quét)
    public string Pin { get; set; } = "";         // mã PIN cào (xác thực phụ)
    public int BatchId { get; set; }
    public int ProductId { get; set; }
    public StampStatus Status { get; set; } = StampStatus.Generated;

    // kích hoạt bảo hành (người dùng cuối)
    public DateTime? ActivatedAt { get; set; }
    public string? ActivatedPhone { get; set; }
    public DateTime? WarrantyEnd { get; set; }
    public string? WarrantyCustomerName { get; set; }
    public string? WarrantyVinOrSerial { get; set; }

    // chống giả: đếm số lần quét + mốc + khóa PIN
    public int ScanCount { get; set; }
    public DateTime? FirstScanAt { get; set; }
    public DateTime? LastScanAt { get; set; }
    public int FailedPinCount { get; set; }
    public DateTime? PinLockedUntilUtc { get; set; }

    // quay thưởng
    public bool HasSpun { get; set; }
    public string? PrizeWon { get; set; }

    public StampBatch Batch { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

// ── Nhật ký quét (truy vết + GPS) ────────────────────────────────────
public class ScanLog : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StampId { get; set; }
    public DateTime ScannedAt { get; set; } = DateTime.Now;
    public string? Ip { get; set; }
    public string Result { get; set; } = "";   // Genuine / Suspicious / ...
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? DetectedArea { get; set; }
    public string? DeviceFingerprint { get; set; }
    public int RiskScore { get; set; }
}

// ── Quà quay thưởng ──────────────────────────────────────────────────
public class LotteryReward : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string Name { get; set; } = "";
    public int Weight { get; set; } = 1;    // trọng số xác suất
    public int Stock { get; set; } = 100;
    public bool IsLose { get; set; }        // ô "Chúc bạn may mắn lần sau"
}

// ── Wave 2 (1/4): Hàng hóa khuyến mại theo bảng giá (port 1:1 từ Prm_Promotion_Product_PrdPrice — ModelsUI/LQDMS/Prm_PromotionPrm_PrmSpec.cs:22-57, 32 cột) ──
public class PrmPromotionProductPrdPrice : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string PRMCodeSys { get; set; } = "";        // Mã CTKM hệ thống (:24)
    public string? PRMCode { get; set; }                // Mã chương trình khuyến mại (:25)
    public string? PRMMainType { get; set; }            // Loại CTKM chính (:26)
    public string? PRMPrdType { get; set; }             // Loại hàng hóa KM (:27)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa hệ thống (:28)
    public string? ProductCodeUser { get; set; }        // Mã hàng hóa người dùng (:29)
    public string? ProductName { get; set; }            // Tên hàng hóa (:30)
    public string? UnitCode { get; set; }               // Mã đơn vị tính (:31)
    public string? VATRateCode { get; set; }            // Mã thuế suất VAT (:32)
    public decimal VATRate { get; set; }                // Phần trăm thuế VAT (:33)
    public int Idx { get; set; }                        // Thứ tự dòng khuyến mại (:34)
    public int MapIdx { get; set; }                     // Thứ tự ánh xạ nhóm (:35)
    public string? RefCode { get; set; }                // Mã tham chiếu SP / Nhóm SP / Voucher (:36)
    public string? RefType { get; set; } = "PRODUCT";   // Loại tham chiếu: PRODUCT / PRODUCTGROUP / VOUCHERISSUE (:37)
    public decimal Qty { get; set; } = 1;               // Số lượng khuyến mại / đặt (:38)
    public decimal UPDc { get; set; }                   // Giảm giá trực tiếp trên đơn giá (:39)
    public decimal UPRateDc { get; set; }               // Tỷ lệ % giảm giá trên đơn giá (:40)
    public decimal UPDcMax { get; set; }                // Giảm giá đơn giá tối đa (:41)
    public decimal ValOrdDc { get; set; }               // Giảm giá trực tiếp trên đơn hàng (:42)
    public decimal ValOrdRateDc { get; set; }           // Tỷ lệ % giảm giá đơn hàng (:43)
    public decimal ValOrdDcMax { get; set; }            // Giảm giá đơn hàng tối đa (:44)
    public string? CurrencyCode { get; set; } = "VND";  // Mã tiền tệ (:45)
    public decimal ExchangeRate { get; set; } = 1;      // Tỷ giá quy đổi (:46)
    public string? FlagOverwriteUPSell { get; set; } = "0"; // Cờ ghi đè giá bán 1/0 (:47)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:48)
    public decimal ValPrice { get; set; }               // Giá trong bảng giá (:49)
    public decimal CommissionRate { get; set; }         // Tỷ lệ hoa hồng % (:50)
    public string? ProductImagePath { get; set; }       // Đường dẫn ảnh đại diện SP (:51)
    public string? ProductImagePathList { get; set; }   // Danh sách đường dẫn ảnh (ShowPopupSelectPromotionProduct.cshtml:80)
    public string? PrdPriceCode { get; set; }           // Mã bảng giá áp dụng (:54)
    public string? CmsPolicyCodeSys { get; set; }       // Mã chính sách hoa hồng hệ thống (:56)
}

// ── Wave 2 (2/4): Mẫu tem in (port 1:1 từ Temp_PrintTemp — Models/Temp_PrintTemp.cs:9-92 + Biz/Temp.cs, 61 cột) ──
public class TempPrintTemp : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string PrintTempCode { get; set; } = "";     // Mã mẫu tem hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? PrintTempDesc { get; set; }          // Mô tả ngắn mẫu tem (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:14)
    public string? PrintTempBody { get; set; }          // Nội dung bố cục mẫu in (:15)
    public string? PrintTempType { get; set; }          // Hình thức sử dụng: BOX / CARTON / TEM (:17)
    public string? BusinessType { get; set; }           // Mã lĩnh vực kinh doanh (:19)
    public string? LogoFilePath { get; set; }           // Đường dẫn file Logo (:21)
    public string? LogoFilePathBase64 { get; set; }     // Dữ liệu Base64 Logo (:23)
    public string? NNTName { get; set; }                // Tên thương hiệu / doanh nghiệp in trên tem (:25)
    public string? BackgroundFilePath { get; set; }     // Đường dẫn ảnh nền (:27)
    public string? BackgroundFilePathBase64 { get; set; } // Dữ liệu Base64 ảnh nền (:29)
    public string? ImageUrl { get; set; }               // Đường dẫn ảnh mẫu tem (:31)
    public string? TempType { get; set; }               // Mã kích thước tem VD: TEM40X30 (:32)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:34)
    public string? CreateBy { get; set; }               // Người tạo (:35)
    public string? LUDTimeUTC { get; set; }             // Thời gian cập nhật cuối UTC (:36)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:37)
    public string? ApprDTimeUTC { get; set; }           // Thời gian duyệt UTC (Biz/Temp.cs:3278)
    public string? ApprBy { get; set; }                 // Người duyệt (Biz/Temp.cs:3279)
    public string? CancelDTimeUTC { get; set; }         // Thời gian hủy UTC (Biz/Temp.cs:3640)
    public string? CancelBy { get; set; }               // Người hủy (Biz/Temp.cs:3641)
    public string? PrintTempStatus { get; set; } = "PENDING"; // Trạng thái duyệt: PENDING / APPROVE / CANCEL (:42)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:43)
    public string? Remark { get; set; }                 // Ghi chú / Mô tả chi tiết (:44)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm ghi log sửa cuối UTC (:45)
    public string? LogLUBy { get; set; }                // Người ghi log sửa cuối (:46)
    public string? mptt_PrintTempType { get; set; }     // Mã hình thức sử dụng join (:47)
    public string? mptt_PrintTempTypeName { get; set; } // Tên hình thức sử dụng tem (:48)
    public string? mbt_BusinessType { get; set; }       // Mã lĩnh vực join (:49)
    public string? mbt_BusinessTypeName { get; set; }   // Tên lĩnh vực hiển thị (:50)
    public string? mttp_TempType { get; set; }          // Mã kích thước tem join (:52)
    public string? mttp_TempTypeName { get; set; }      // Tên kích thước tem hiển thị (:54)
    public string? LogoFilePathName { get; set; }       // Tên file Logo (:57)
    public string? FlagUploadLogoFilePathBase64 { get; set; } // Cờ upload Logo 1/0 (:59)
    public string? BackgroundFilePathName { get; set; } // Tên file ảnh nền (:61)
    public string? FlagUploadBackgroundFilePathBase64 { get; set; } // Cờ upload ảnh nền 1/0 (:63)
    public string? PrintTempCodeUser { get; set; }      // Mã mẫu in người dùng (:66)
    public string? LQRefNo { get; set; }                // Mã sản phẩm người dùng trong LQDMS (:67)
    public string? LQRefNoSys { get; set; }             // Mã sản phẩm hệ thống trong LQDMS (:68)
    public string? LQOrgID { get; set; }                // Mã OrgID hàng hóa LQDMS (:69)
    public string? PrintTempParent { get; set; }        // Mã nhóm mẫu / mẫu cha (:70)
    public string? PrintTempBUCode { get; set; }        // Mã BU mẫu tem (:71)
    public string? PrintTempBUPattern { get; set; }     // Mẫu phân quyền BU (:72)
    public int PrintTempLevel { get; set; } = 1;        // Cấp độ mẫu tem (:73)
    public string? LastUsedDTimeUTC { get; set; }       // Thời điểm sử dụng gần nhất UTC (:74)
    public string? PrintTempName { get; set; }          // Tên mẫu tem (:75)
    public string? FlagPIN { get; set; } = "0";         // Cờ có số PIN 1/0 (:76)
    public string? TempFilePath { get; set; }           // Đường dẫn file PDF mẫu tem (:77)
    public string? TempFileName { get; set; }           // Tên file PDF mẫu tem (:78)
    public string? StampMaterial { get; set; }          // Chất liệu tem (:79)
    public string? GlueType { get; set; }               // Loại keo dán (:80)
    public string? ManufactureType { get; set; }        // Loại gia công (:81)
    public string? StampType { get; set; }              // Quy cách tem (:82)
    public string? PrintInkType { get; set; }           // Loại màu mực in (:83)
    public string? FlagUploadImageUrlBase64 { get; set; } // Cờ upload ảnh mẫu tem 1/0 (:84)
    public string? FlagUploadTempFilePathBase64 { get; set; } // Cờ upload file PDF mẫu tem 1/0 (:85)
    public decimal t_mpf_UPSell { get; set; }           // Đơn giá mẫu tem (:88)
    public string? FlagUsed { get; set; } = "0";        // Cờ đã sử dụng sinh tem 1/0 (:89)
    public string? ImageUrlName { get; set; }           // Tên file ảnh mẫu tem (:90)
    public string? DVSDNNTName { get; set; }            // Tên đơn vị sử dụng tem (Tab_InfoTemp.cshtml:176)
    public string? TemBody { get; set; }                // Link PDF xem trước mẫu tem (Temp_PrintTempUI / BindDataTem.cshtml)
    public string? FilePathLocal { get; set; }          // Đường dẫn file xem trước cục bộ (Temp_PrintTempUI / BindDataTem.cshtml)
}

// ── Wave 2 (3/4): Phiếu xuất kho master (port 1:1 từ InvF_InventoryOut — Models/Inventory/InvF_InventoryOut.cs:9-118, 52 cột) ──
public class InvFInventoryOut : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:15)
    public string? InvOutType { get; set; }             // Mã loại phiếu xuất kho (:17)
    public string? InvCodeOut { get; set; }             // Mã kho xuất (:19)
    public string? IF_InvAudNo { get; set; }            // Số phiếu kiểm kê liên quan (:21)
    public string? CustomerCode { get; set; }           // Mã khách hàng nhận (:23)
    public string? OrderNoSys { get; set; }             // Số đơn hàng hệ thống (:25)
    public string? OrderNo { get; set; }                // Số đơn hàng (:27)
    public string? OrderType { get; set; }              // Loại đơn hàng (:29)
    public string? RefNoSys { get; set; }               // Số chứng từ tham chiếu hệ thống (:31)
    public string? RefNo { get; set; }                  // Số RefNo tham chiếu (:35)
    public string? RefType { get; set; }                // Loại tham chiếu: ORDERDL / ORDERSO / RO / INVOUT (:39)
    public string? UseReceive { get; set; }             // Người nhận hàng (:43)
    public decimal TotalValOut { get; set; }            // Tổng tiền hàng xuất (:45)
    public decimal TotalValOutDesc { get; set; }        // Tổng tiền giảm giá (:47)
    public decimal TotalValOutAfterDesc { get; set; }   // Tổng tiền sau giảm giá (:49)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:51)
    public string? CreateBy { get; set; }               // Người tạo (:53)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:55)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:57)
    public string? ApprDTimeUTC { get; set; }           // Thời điểm duyệt / xuất UTC (:59)
    public string? ApprBy { get; set; }                 // Người duyệt (:61)
    public string? ProfileStatus { get; set; }          // Trạng thái hồ sơ (:63)
    public string? IF_InvOutStatus { get; set; } = "PENDING"; // Trạng thái phiếu xuất: PENDING / APPROVE / CANCEL (:64)
    public string? Remark { get; set; }                 // Nội dung xuất / Ghi chú (:66)
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:68)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:70)
    public string? InvFCFOutCode01 { get; set; }        // Code xuất khẩu (:73)
    public string? InvFCFOutCode02 { get; set; }        // Số Container (:75)
    public string? InvFCFOutCode03 { get; set; }        // Biển số xe (:77)
    public string? InvFCFOutCode04 { get; set; }        // Trường mở rộng 04 (:79)
    public string? InvFCFOutCode05 { get; set; }        // Trường mở rộng 05 (:81)
    public string? InvFCFOutCode06 { get; set; }        // Trường mở rộng 06 (:83)
    public string? InvFCFOutCode07 { get; set; }        // Trường mở rộng 07 (:85)
    public string? InvFCFOutCode08 { get; set; }        // Trường mở rộng 08 (:87)
    public string? InvFCFOutCode09 { get; set; }        // Trường mở rộng 09 (:89)
    public string? InvFCFOutCode10 { get; set; }        // Trường mở rộng 10 (:91)
    public string? mct_CustomerCode { get; set; }       // Mã khách hàng join (:94)
    public string? mct_CustomerCodeSys { get; set; }    // Mã hệ thống khách hàng join (:95)
    public string? mct_CustomerName { get; set; }       // Tên khách hàng hiển thị (:97)
    public string? miot_InvOutType { get; set; }        // Mã loại xuất kho join (:100)
    public string? miot_InvOutTypeName { get; set; }    // Tên loại xuất kho hiển thị (:102)
    public string? mii_InvCode { get; set; }            // Mã kho xuất join (:105)
    public string? mii_InvName { get; set; }            // Tên kho xuất hiển thị (:107)
    public string? IF_InvOutNo_Root { get; set; }       // Số phiếu xuất gốc (xuất chéo) (:109)
    public string? FlagCallInBrand { get; set; } = "0"; // Cờ đồng bộ InBrand 1/0 (:110)
    public string? FlagNotify { get; set; } = "0";      // Cờ thông báo 1/0 (:111)
    public string? ShippingCustomerCode { get; set; }   // Mã đơn vị vận tải (:113)
    public string? ShippingAreaCode { get; set; }       // Mã vùng vận tải (:115)
    public string? AreaCode { get; set; }               // Mã vùng thị trường (:117)

    // ── Wave 9 (3/12): 9 cột bổ sung từ DVP_InvF_InventoryOut.cs (Info_InvF_InventoryOut.cshtml) ──
    public string? IF_InvOutNo_User { get; set; }       // Số phiếu xuất người dùng / RefNo (DVP_InvF_InventoryOut:12)
    public string? InvOutDTime { get; set; }            // Thời gian xuất kho (DVP_InvF_InventoryOut:17)
    public string? InfoJson { get; set; }               // Thông tin bổ sung JSON (DVP_InvF_InventoryOut:20)
    public string? CreateDTime { get; set; }            // Thời gian tạo hiển thị (DVP_InvF_InventoryOut:21)
    public string? LUDTime { get; set; }                // Thời gian sửa cuối hiển thị (DVP_InvF_InventoryOut:23)
    public string? ApprDTime { get; set; }              // Thời gian duyệt hiển thị (DVP_InvF_InventoryOut:25)
    public string? CancelDTime { get; set; }            // Thời gian hủy phiếu (DVP_InvF_InventoryOut:27)
    public string? CancelBy { get; set; }               // Người hủy phiếu (DVP_InvF_InventoryOut:28)
    public string? LogLUDTime { get; set; }             // Vết sửa cuối hiển thị (DVP_InvF_InventoryOut:31)
}

// ── Wave 2 (4/4): Phiếu nhập kho master (port 1:1 từ DVP_InvF_InventoryIn.cs:9-38 + InvF_InventoryIn.cs:9-58, 58 cột) ──
public class InvFInventoryIn : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    // ── 24 cột DVP_InvF_InventoryIn.cs ──
    public string IF_InvInNo { get; set; } = "";        // Số phiếu nhập kho hệ thống (:11)
    public string? IF_InvInNo_User { get; set; }        // Số phiếu nhập kho người dùng / RefNo (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:14)
    public string? InvCodeIn { get; set; }              // Mã kho nhập (:15)
    public string? InvInDTime { get; set; }             // Thời gian nhập kho (:16)
    public string? CustomerCode { get; set; }           // Mã khách hàng / nhà cung cấp (:17)
    public string? AreaCode { get; set; }               // Mã vùng thị trường (:18)
    public string? IF_InvInStatus { get; set; } = "PENDING"; // Trạng thái phiếu nhập: PENDING / APPROVE / CANCEL (:19)
    public string? Remark { get; set; }                 // Nội dung nhập / Ghi chú (:20)
    public string? InfoJson { get; set; }               // Dữ liệu chi tiết bổ sung JSON (:21)
    public string? CreateDTime { get; set; }            // Thời gian tạo (:22)
    public string? CreateBy { get; set; }               // Người tạo (:23)
    public string? LUDTime { get; set; }                // Thời gian cập nhật cuối (:24)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:25)
    public string? ApprDTime { get; set; }              // Thời gian duyệt nhập kho (:26)
    public string? ApprBy { get; set; }                 // Người duyệt (:27)
    public string? CancelDTime { get; set; }            // Thời gian hủy phiếu (:28)
    public string? CancelBy { get; set; }               // Người hủy phiếu (:29)
    public string? LogLUDTime { get; set; }             // Vết cập nhật cuối (:30)
    public string? LogLUBy { get; set; }                // Người cập nhật log (:31)
    public string? mct_CustomerCode { get; set; }       // Mã KH hiển thị (:34)
    public string? mct_CustomerCodeSys { get; set; }    // Mã hệ thống KH join (:35)
    public string? mct_CustomerName { get; set; }       // Tên KH / NCC hiển thị (:37)

    // ── 34 cột bổ sung từ Models/InvF_InventoryIn.cs:14-57 ──
    public string? InvInType { get; set; }              // Mã loại nhập kho (:14)
    public string? IF_InvAudNo { get; set; }            // Số phiếu kiểm kê (:16)
    public string? InvoiceNo { get; set; }              // Số hóa đơn (:18)
    public string? OrderNoSys { get; set; }             // Số đơn hàng hệ thống (:19)
    public string? OrderNo { get; set; }                // Số đơn hàng (:20)
    public string? OrderType { get; set; }              // Loại đơn hàng (:21)
    public string? RefNoSys { get; set; }               // Số tham chiếu hệ thống (:22)
    public string? RefNo { get; set; }                  // Số tham chiếu (:23)
    public string? RefType { get; set; }                // Loại tham chiếu (:24)
    public string? UserDeliver { get; set; }            // Người giao hàng (:25)
    public decimal TotalValIn { get; set; }             // Tổng tiền hàng nhập (:26)
    public decimal TotalValInDesc { get; set; }         // Tổng tiền giảm giá (:27)
    public decimal TotalValInAfterDesc { get; set; }    // Tổng tiền sau giảm giá (:28)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:29)
    public string? LUDTimeUTC { get; set; }             // Thời gian cập nhật cuối UTC (:31)
    public string? ApprDTimeUTC { get; set; }           // Thời gian duyệt UTC (:33)
    public string? FlagQR { get; set; } = "0";          // Cờ xác thực QR 1/0 (:35)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:38)
    public string? miit_InvInType { get; set; }         // Mã loại nhập kho join (:42)
    public string? miit_InvInTypeName { get; set; }     // Tên loại nhập kho (:43)
    public string? mii_InvCode { get; set; }            // Mã kho nhập join (:44)
    public string? mii_InvName { get; set; }            // Tên kho nhập hiển thị (:45)
    public string? su_UserCode_Create { get; set; }     // Mã user tạo (:46)
    public string? su_UserName_Create { get; set; }     // Tên user tạo (:47)
    public string? InvFCFInCode01 { get; set; }         // Số hợp đồng (:48)
    public string? InvFCFInCode02 { get; set; }         // Số Container (:49)
    public string? InvFCFInCode03 { get; set; }         // Biển số xe (:50)
    public string? InvFCFInCode04 { get; set; }         // Trường mở rộng 04 (:51)
    public string? InvFCFInCode05 { get; set; }         // Trường mở rộng 05 (:52)
    public string? InvFCFInCode06 { get; set; }         // Trường mở rộng 06 (:53)
    public string? InvFCFInCode07 { get; set; }         // Trường mở rộng 07 (:54)
    public string? InvFCFInCode08 { get; set; }         // Trường mở rộng 08 (:55)
    public string? InvFCFInCode09 { get; set; }         // Trường mở rộng 09 (:56)
    public string? InvFCFInCode10 { get; set; }         // Trường mở rộng 10 (:57)
}

// ── Wave 3 (1/6): Đợt sinh tem bảo vệ thương hiệu (port 1:1 từ Inv_GenTimes.cs:9-72, 32 cột) ──
public class InvGenTimes : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string GenTimesNo { get; set; } = "";        // Số đợt sinh tem (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:15)
    public string? PrintTempCode { get; set; }          // Mã mẫu tem in (:17)
    public string? ConfigDomain { get; set; }           // Cấu hình tên miền QR (:19)
    public string? PrintTempBody { get; set; }          // Nội dung thiết kế mẫu tem JSON (:21)
    public string? NNTName { get; set; }                // Tên công ty hiển thị trên tem (:23)
    public string? LogoFilePath { get; set; }           // Đường dẫn logo công ty (:25)
    public string? BackgroundFilePath { get; set; }     // Đường dẫn ảnh nền tem (:27)
    public string? ProductCode { get; set; }            // Mã hàng hóa ghép tem (:29)
    public string? ProductName { get; set; }            // Tên hàng hóa ghép tem (:31)
    public string? QRType { get; set; } = "PRODID";     // Loại tem: PRODID / BOX / CARTON (:33)
    public string? QRTemplate { get; set; }             // Mã URL Template QR (:35)
    public string? FlagMap { get; set; } = "0";         // Cờ ghép thông tin sản phẩm 1/0 (:37)
    public string? FlagPIN { get; set; } = "0";         // Cờ sinh kèm mã PIN 1/0 (:39)
    public int Qty { get; set; }                        // Số lượng tem phát hành (:41)
    public string? Remark { get; set; }                 // Ghi chú đợt sinh tem (:43)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:45)
    public string? CreateBy { get; set; }               // Người tạo (:47)
    public string? PrintOrdNo { get; set; }             // Mã đơn hàng đặt in (:49)
    public int QtyPrintStart { get; set; }              // Số thứ tự bắt đầu lệnh in (:51)
    public int QtyPrintEnd { get; set; }                // Số thứ tự kết thúc lệnh in (:53)
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:55)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:57)
    public string? ProductionLotNo { get; set; }        // Lô sản xuất (:59)
    public string? ProductionDate { get; set; }         // Ngày sản xuất (:61)
    public string? ShiftInCode { get; set; }            // Ca sản xuất (:63)
    public string? UserKCS { get; set; }                // Nhân viên KCS (:65)
    public int QtyPrintTotal { get; set; }              // Tổng số lượng đơn hàng in (:67)
    public int QtyPrintedTotal { get; set; }            // Tổng số lượng đã in (:68)
    public int QtyPrintRemain { get; set; }             // Số lượng còn lại phải in (:70)
    public string? OrderSRNoSys { get; set; }           // Mã đơn hàng mua hệ thống (:71)
}

// ── Wave 3 (2/6): Danh mục hàng hóa / thông số kỹ thuật Product Center (port 1:1 từ OS_PrdCenter_Mst_Spec.cs:9-96, 41 cột) ──
public class OSPrdCenterMstSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string SpecCode { get; set; } = "";          // Mã hàng hóa / thông số kỹ thuật (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string SpecName { get; set; } = "";          // Tên hàng hóa / thông số (:17)
    public string? SpecDesc { get; set; }               // Mô tả chi tiết (:19)
    public string? ModelCode { get; set; }              // Mã Model (:21)
    public string? SpecType1 { get; set; }              // Loại sản phẩm (:23)
    public string? SpecType2 { get; set; }              // Nhóm sản phẩm (:25)
    public string? Color { get; set; }                  // Màu sắc (:27)
    public string? FlagHasSerial { get; set; } = "0";   // Cờ quản lý Serial 1/0 (:29)
    public string? FlagHasLOT { get; set; } = "0";      // Cờ quản lý LOT 1/0 (:31)
    public string? DefaultUnitCode { get; set; }        // Đơn vị thường dùng (:33)
    public string? StandardUnitCode { get; set; }       // Đơn vị tiêu chuẩn (:35)
    public string? NetworkSpecCode { get; set; }        // Mã hàng hóa chung mạng lưới (:37)
    public string? Remark { get; set; }                 // Ghi chú (:39)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:41)
    public string? FlagExist { get; set; } = "1";       // Cờ tồn tại hệ thống (:43)
    public string? CustomField1 { get; set; }           // Trường tùy chỉnh 1 (:45)
    public string? CustomField2 { get; set; }           // Trường tùy chỉnh 2 (:47)
    public string? CustomField3 { get; set; }           // Trường tùy chỉnh 3 (:49)
    public string? CustomField4 { get; set; }           // Trường tùy chỉnh 4 (:51)
    public string? CustomField5 { get; set; }           // Trường tùy chỉnh 5 (:53)
    public string? CustomField6 { get; set; }           // Trường tùy chỉnh 6 (:55)
    public string? CustomField7 { get; set; }           // Trường tùy chỉnh 7 (:57)
    public string? CustomField8 { get; set; }           // Trường tùy chỉnh 8 (:59)
    public string? CustomField9 { get; set; }           // Trường tùy chỉnh 9 (:61)
    public string? CustomField10 { get; set; }          // Trường tùy chỉnh 10 (:63)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:65)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:67)
    public string? mst1_SpecType1 { get; set; }         // Mã loại SP join (:70)
    public string? mst1_SpecType1Name { get; set; }     // Tên loại SP join (:72)
    public string? mst2_SpecType2 { get; set; }         // Mã nhóm SP join (:74)
    public string? mst2_SpecType2Name { get; set; }     // Tên nhóm SP join (:76)
    public string? msc_SpecCustomFieldCode { get; set; } // Mã cấu hình custom field (:78)
    public string? msc_SpecCustomFieldName { get; set; } // Tên cấu hình custom field (:80)
    public string? mm_ModelCode { get; set; }           // Mã model join (:82)
    public string? mb_BrandCode { get; set; }           // Mã thương hiệu join (:84)
    public string? mb_BrandName { get; set; }           // Tên thương hiệu join (:86)
    public string? msp_UnitCode { get; set; }           // Mã đơn vị giá join (:88)
    public decimal msp_BuyPrice { get; set; }           // Giá nhập tham chiếu (:90)
    public decimal msp_SellPrice { get; set; }          // Giá bán tham chiếu (:92)
    public string? msp_UnitName { get; set; }           // Tên đơn vị hiển thị (:94)
}

// ── Wave 3 (3/6 & 5/6): Đơn vị / Chi nhánh / Người nộp thuế (port 1:1 từ Mst_NNT.cs:9-150, 64 cột) ──
public partial class MstNNT : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string MST { get; set; } = "";               // Mã số thuế (:11)
    public string? OrgID { get; set; }                  // Mã chi nhánh / OrgID (:13)
    public string NNTFullName { get; set; } = "";       // Tên doanh nghiệp / NNT (:15)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:17)
    public string? MSTParent { get; set; }              // Đơn vị trực thuộc (:19)
    public string? MSTBUCode { get; set; }              // Mã đơn vị nghiệp vụ (:21)
    public string? MSTBUPattern { get; set; }           // Mẫu phân quyền BU (:23)
    public string? MSTLevel { get; set; }               // Cấp đơn vị (:25)
    public string? ProvinceCode { get; set; }           // Mã tỉnh/thành phố (:27)
    public string? DistrictCode { get; set; }           // Mã quận/huyện (:29)
    public string? DLCode { get; set; }                 // Mã đại lý (:33)
    public string? NNTAddress { get; set; }             // Địa chỉ trụ sở chính (:35)
    public string? NNTMobile { get; set; }              // Điện thoại di động (:37)
    public string? NNTPhone { get; set; }               // Điện thoại cố định (:39)
    public string? NNTFax { get; set; }                 // Số Fax (:41)
    public string? PresentBy { get; set; }              // Người đại diện pháp luật (:43)
    public string? BusinessRegNo { get; set; }          // Giấy phép kinh doanh (:45)
    public string? NNTPosition { get; set; }            // Chức vụ người đại diện (:47)
    public string? PresentIDNo { get; set; }            // Số giấy tờ tùy thân (:49)
    public string? PresentIDType { get; set; }          // Loại giấy tờ tùy thân (:51)
    public string? GovTaxID { get; set; }               // Cơ quan thuế quản lý (:53)
    public string? ContactName { get; set; }            // Tên người liên hệ (:55)
    public string? ContactPhone { get; set; }           // Điện thoại liên hệ (:57)
    public string? ContactEmail { get; set; }           // Email liên hệ (:59)
    public string? Website { get; set; }                // Website doanh nghiệp (:61)
    public string? CANumber { get; set; }               // Số chứng thư số (:63)
    public string? CAOrg { get; set; }                  // Tổ chức cấp chứng thư số (:65)
    public string? CAEffDTimeUTCStart { get; set; }     // Bắt đầu hiệu lực CTS UTC (:67)
    public string? CAEffDTimeUTCEnd { get; set; }       // Hết hiệu lực CTS UTC (:69)
    public string? PackageCode { get; set; }            // Mã gói cước (:71)
    public string? CreatedDate { get; set; }            // Ngày tạo (:73)
    public string? CreateDTime { get; set; }            // Thời gian tạo (:75)
    public string? CreateBy { get; set; }               // Người tạo (:77)
    public string? AccNo { get; set; }                  // Số tài khoản ngân hàng (:79)
    public string? AccHolder { get; set; }              // Chủ tài khoản (:81)
    public string? BankName { get; set; }               // Tại ngân hàng (:83)
    public string? BizType { get; set; }                // Loại hình tổ chức (:85)
    public string? BizFieldCode { get; set; }           // Lĩnh vực hoạt động (:87)
    public string? BizSizeCode { get; set; }            // Quy mô tổ chức (:89)
    public string? DealerType { get; set; }             // Loại đại lý NPP/NCC (:91)
    public string? RegisterStatus { get; set; }         // Trạng thái đăng ký (:93)
    public string? TCTStatus { get; set; }              // Trạng thái Tổng cục Thuế (:95)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:97)
    public string? Remark { get; set; }                 // Ghi chú (:99)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian sửa cuối UTC (:101)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:103)
    public string? mgt_GovTaxID { get; set; }           // Mã CQT join (:106)
    public string? mgt_GovTaxName { get; set; }         // Tên CQT join (:108)
    public string? DepartmentCode { get; set; }         // Mã bộ phận (:112)
    public string? DepartmentName { get; set; }         // Tên bộ phận (:113)
    public string? mp_ProvinceCode { get; set; }        // Mã tỉnh join (:120)
    public string? mp_ProvinceName { get; set; }        // Tên tỉnh join (:121)
    public string? md_DistrictCode { get; set; }        // Mã huyện join (:123)
    public string? md_DistrictName { get; set; }        // Tên huyện join (:124)
    public int QtyLicense { get; set; }                 // Số lượng license tem (:127)
    public string? LogoFilePath { get; set; }           // Đường dẫn logo (:132)
    public string? LogoFilePathName { get; set; }       // Tên file logo (:134)
    public string? OrgIDSln { get; set; }               // Mã OrgID giải pháp (:140)
    public string? TplNWType { get; set; }              // Mã template eTemNN (:142)
    public string? ELTSMSTId { get; set; }              // ID đồng bộ ElasticSearch (:143)
    public string? GLN { get; set; }                    // Mã GLN định danh địa điểm (:146)
    public string? ma_AreaName { get; set; }            // Tên vùng thị trường (:147)
    public string? SolutionCode { get; set; }           // Mã giải pháp (:148)
    public string? LogoFilePathFull { get; set; }       // Đường dẫn tuyệt đối logo (:149)
    public string? UserName { get; set; }               // Tên tài khoản quản trị NNT (Mst_NNT.cs)
    public string? UserPassword { get; set; }           // Mật khẩu tài khoản NNT (Mst_NNT.cs)
    public string? UserPasswordRepeat { get; set; }     // Nhập lại mật khẩu NNT (Mst_NNT.cs)
    public string? CTSPath { get; set; }                // Đường dẫn file chứng thư số (Mst_NNT.cs)
    public string? CTSPwd { get; set; }                 // Mật khẩu chứng thư số (Mst_NNT.cs)
    public string? msio_OrderId { get; set; }           // Mã đơn hàng liên kết InOS (Mst_NNT.cs)
    public string? ipmio_Status { get; set; }           // Trạng thái đơn hàng InOS (Mst_NNT.cs)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (Mst_NNT.cs)
}

// ── Wave 3 (4/6): Chương trình khuyến mãi đơn hàng (port 1:1 từ Prm_Promotion.cs:9-52, 37 cột) ──
public class PrmPromotion : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string PRMCodeSys { get; set; } = "";        // Mã chương trình hệ thống sinh (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string? CustomerCodeSys { get; set; }        // Mã hệ thống khách hàng (:14)
    public string PRMCode { get; set; } = "";           // Mã chương trình người dùng (:15)
    public string? PRMMainType { get; set; } = "PRODUCT"; // Khuyến mại theo: PRODUCT / ORDER (:16)
    public string? PRMPrdType { get; set; } = "PRODUCTUPDCBYQTY"; // Hình thức KM (:17)
    public string PRMName { get; set; } = "";           // Tên chương trình khuyến mãi (:18)
    public decimal BudgetVal { get; set; }              // Ngân sách khuyến mãi (:19)
    public string? EffDTimeStart { get; set; }          // Thời gian bắt đầu hiệu lực (:20)
    public string? EffDTimeEnd { get; set; }            // Thời gian kết thúc hiệu lực (:21)
    public string? FlagParallel { get; set; } = "0";    // Áp dụng đồng thời CTKM khác (:22)
    public string? FlagMulti { get; set; } = "1";       // Nhân KM theo số lượng mua (:23)
    public string? FlagAllOrg { get; set; } = "1";      // Áp dụng tất cả chi nhánh (:24)
    public string? FlagAllUserCode { get; set; } = "1"; // Áp dụng tất cả người tạo (:25)
    public string? FlagAllCustomerGrp { get; set; } = "1"; // Áp dụng tất cả nhóm KH (:26)
    public string? FlagAllMonth { get; set; } = "1";    // Tất cả tháng (:27)
    public string? FlagAllDay { get; set; } = "1";      // Tất cả ngày (:28)
    public string? FlagAllDayOfWeek { get; set; } = "1"; // Tất cả thứ (:29)
    public string? FlagAllTime { get; set; } = "1";     // Tất cả giờ (:30)
    public string? FlagAllBirthDay { get; set; } = "1"; // Tất cả loại sinh nhật (:31)
    public string? BirthDayEffType { get; set; }        // Kiểu áp dụng sinh nhật (:32)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:33)
    public string? CreateBy { get; set; }               // Người tạo (:34)
    public string? LUDTimeUTC { get; set; }             // Thời gian sửa cuối UTC (:35)
    public string? LUBy { get; set; }                   // Người sửa cuối (:36)
    public string? InActiveDTimeUTC { get; set; }       // Thời gian ngưng hiệu lực UTC (:37)
    public string? InActiveBy { get; set; }             // Người ngưng hiệu lực (:38)
    public string? PRMStatus { get; set; } = "ACTIVE";  // Trạng thái: ACTIVE / INACTIVE (:39)
    public string? FlagShow { get; set; } = "1";        // Cờ hiển thị (:40)
    public string? Remark { get; set; }                 // Mô tả chương trình (:41)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:42)
    public string? LogLUBy { get; set; }                // Người sửa log (:43)
    public string? mprmmt_PRMMainType { get; set; }     // Kiểu KM join (:45)
    public string? mprmmt_PRMMainTypeName { get; set; } // Tên kiểu KM join (:47)
    public string? mprmpt_PRMPrmType { get; set; }      // Hình thức KM join (:49)
    public string? mprmpt_PRMPrmTypeName { get; set; }  // Tên hình thức KM join (:51)
}

// ── Wave 3 (6/6): Quản lý thông tin xác thực kho (port 1:1 từ Inv_InventoryVerifiedID.cs:9-154, 74 cột) ──
public class InvInventoryVerifiedID : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string IDNo { get; set; } = "";              // Mã xác thực tem IDNo (:11)
    public string? PIN { get; set; }                    // Mã PIN phủ cào (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:19)
    public string? ProductCode { get; set; }            // Mã sản phẩm ghép với IDNo (:21)
    public string? ProductionLotNo { get; set; }        // Lô sản xuất (:23)
    public string? ProductionDate { get; set; }         // Ngày sản xuất (:25)
    public string? ShiftInCode { get; set; }            // Ca sản xuất (:27)
    public string? UserKCS { get; set; }                // Nhân viên KCS (:29)
    public string? BoxNo { get; set; }                  // Mã QR hộp (:31)
    public string? CanNo { get; set; }                  // Mã QR thùng (:33)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:35)
    public string? CreateBy { get; set; }               // Người tạo (:37)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:39)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:41)
    public string? MapIDDTimeUTC { get; set; }          // Thời điểm map IDNo với SP UTC (:43)
    public string? MapIDBy { get; set; }                // Người map IDNo (:45)
    public string? MapBoxDTimeUTC { get; set; }         // Thời điểm map hộp UTC (:47)
    public string? MapBoxBy { get; set; }               // Người map hộp (:49)
    public string? MapCanDTimeUTC { get; set; }         // Thời điểm map thùng UTC (:51)
    public string? MapCanBy { get; set; }               // Người map thùng (:53)
    public string? IF_InvInNo { get; set; }             // Mã phiếu nhập kho (:55)
    public string? InvInDTime { get; set; }             // Thời điểm nhập kho (:57)
    public string? InvBy { get; set; }                  // Người nhập kho (:59)
    public string? IF_InvOutNo { get; set; }            // Mã phiếu xuất kho (:61)
    public string? InvOutDTime { get; set; }            // Thời điểm xuất kho (:63)
    public string? InvOutBy { get; set; }               // Người xuất kho (:65)
    public string? CustomerCode { get; set; }           // Mã khách hàng (:67)
    public string? CustomerCodeCurr { get; set; }       // Mã khách hàng hiện tại (:69)
    public string? SecretNo { get; set; }               // Mã bí mật xác thực (:71)
    public string? WarrantyDateStart { get; set; }      // Ngày kích hoạt bảo hành (:73)
    public string? PackageDate { get; set; }            // Thời điểm đóng gói (:75)
    public string? PrintDate { get; set; }              // Ngày in tem (:77)
    public string? DealerNameUser { get; set; }         // Mã đại lý kích hoạt BH (:79)
    public string? WarrantyNo { get; set; }             // Số thứ tự kích hoạt BH (:81)
    public string? IVerifiedIDInOutNo { get; set; }     // Mã lần xuất ghép (:83)
    public string? PhoneNoUser { get; set; }            // SĐT khách hàng kích hoạt BH (:85)
    public string? FlagNG { get; set; } = "0";          // Cờ hàng lỗi NG 1/0 (:87)
    public string? FlagMap { get; set; } = "0";         // Cờ đã ghép SP 1/0 (:89)
    public string? FlagUI { get; set; } = "0";          // Cờ hiển thị UI 1/0 (:91)
    public string? FlagSales { get; set; } = "0";       // Cờ đã bán 1/0 (:93)
    public string? FlagBox { get; set; } = "0";         // Cờ đã đóng hộp 1/0 (:95)
    public string? FlagCan { get; set; } = "0";         // Cờ đã đóng thùng 1/0 (:97)
    public string? FlagPIN { get; set; } = "0";         // Cờ có mã PIN 1/0 (:99)
    public string? ProofImagePath { get; set; }         // Đường dẫn ảnh bằng chứng (:101)
    public string? ProofImagePathName { get; set; }     // Tên file ảnh bằng chứng (:102)
    public string? OrgID_Inv { get; set; }              // Mã OrgID kho (:104)
    public string? InvCode { get; set; }                // Mã kho (:106)
    public string? InvName { get; set; }                // Tên kho (:107)
    public string? FlagShow { get; set; } = "1";        // Cờ phân biệt PBH(1)/Xưởng(0) (:108)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:110)
    public string? LogLUBy { get; set; }                // Người sửa log (:112)
    public string? mg_AgentCode { get; set; }           // Mã đại lý join (:115)
    public string? mg_AgentName { get; set; }           // Tên đại lý join (:117)
    public string? mp_ProductCode { get; set; }         // Mã SP join (:119)
    public string? mp_ProductName { get; set; }         // Tên SP join (:121)
    public string? mp_ProductCodeUser { get; set; }     // Mã SP người dùng join (:123)
    public string? mg_MST { get; set; }                 // MST tổ chức quản lý (:125)
    public string? mg_NNTFullName { get; set; }         // Tên tổ chức quản lý (:127)
    public string? mc_CustomerCodeSys { get; set; }     // Mã hệ thống KH join (:130)
    public string? mc_CustomerCode { get; set; }        // Mã KH join (:131)
    public string? mc_CustomerName { get; set; }        // Tên KH join (:133)
    public string? IDType { get; set; } = "NORMAL";     // Loại tem: BOX / NORMAL (:135)
    public string? mma_AreaCode { get; set; }           // Mã vùng thị trường phân bổ (:137)
    public string? mma_AreaName { get; set; }           // Tên vùng thị trường phân bổ (:138)
    public string? IPAddress { get; set; }              // Địa chỉ IP khi KHBH (:139)
    public string? MapLatitude { get; set; }            // Vĩ độ GPS khi KHBH (:140)
    public string? MapLongitude { get; set; }           // Kinh độ GPS khi KHBH (:141)
    public string? StampCode { get; set; }              // Mã tem truyền vào ID/BOX/CAN (:142)
    public string? StampType { get; set; }              // Loại tem ID / BOX / CAN (:143)
    public string? RefNoSys { get; set; }               // Số tham chiếu hệ thống (:146)
    public string? CustomerName { get; set; }           // Tên khách hàng (:147)
    public string? AreaName { get; set; }               // Tên vùng quét thực tế (:148)
    public string? PlateNo { get; set; }                // Biển số xe (:149)
    public string? MoocNo { get; set; }                 // Số mooc (:150)
    public string? DriverName { get; set; }             // Tên tài xế (:151)
    public string? DriverPhoneNo { get; set; }          // SĐT tài xế (:152)
    public string? QR_PIN { get; set; }                 // Chuỗi QR kèm mã PIN xác thực (Inv_InventoryVerifiedID.cs)
}

// ── Wave 4 (2/6): Chi tiết phiếu nhập kho (port 1:1 từ InvF_InventoryInDtl.cs + DVP_InvF_InventoryInDtl.cs, 36 cột) ──
public class InvFInventoryInDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string IF_InvInNo { get; set; } = "";        // Số phiếu nhập kho (:11)
    public string? InvCodeIn { get; set; }              // Mã kho nhập nguồn (DVP:12)
    public string? InvCodeInActual { get; set; }        // Mã kho / vị trí nhập thực tế (:12)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:13)
    public string? ProductCodeRoot { get; set; }        // Mã sản phẩm gốc
    public string? ProductCodeBase { get; set; }        // Mã sản phẩm cơ bản (DVP:14)
    public string? UserProductCode { get; set; }        // Mã sản phẩm người dùng nhập (DVP:15)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public decimal Qty { get; set; }                    // Số lượng nhập kho (:15)
    public decimal UserQty { get; set; }                // Số lượng theo đơn vị user nhập (DVP:18)
    public decimal QtyReturn { get; set; }              // Số lượng đã trả (:16)
    public decimal UPIn { get; set; }                   // Đơn giá nhập (:17)
    public decimal UPInDesc { get; set; }               // Giá giảm đơn vị (:18)
    public decimal ValInvIn { get; set; }               // Tiền nhập kho = Qty * UPIn (:19)
    public decimal ValInDesc { get; set; }              // Tiền giảm = Qty * UPInDesc (:20)
    public decimal ValInAfterDesc { get; set; }         // Thành tiền sau giảm = ValInvIn - ValInDesc (:21)
    public decimal Price { get; set; }                  // Giá niêm yết (DVP:21)
    public decimal UserPrice { get; set; }              // Đơn giá user nhập (DVP:22)
    public string? UnitCode { get; set; }               // Đơn vị tính chuẩn (:22)
    public string? UserUnitCode { get; set; }           // Đơn vị tính user nhập (DVP:20)
    public string? IF_InvInStatusDtl { get; set; } = "PENDING"; // Trạng thái chi tiết: PENDING / APPROVE / CANCEL (:23)
    public string? LotNo { get; set; }                  // Số lô nhập (DVP:23)
    public string? ProductionDate { get; set; }         // Ngày sản xuất lô
    public string? ExpiredDate { get; set; }            // Hạn sử dụng lô
    public string? SerialNo { get; set; }               // Số Serial nhập
    public string? Remark { get; set; }                 // Ghi chú (:24)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật local (DVP:25)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:26)
    public string? mp_ProductCode { get; set; }         // Mã SP join (:27)
    public string? mp_ProductName { get; set; }         // Tên SP join (:28)
    public string? mp_ProductCodeUser { get; set; }     // Mã SP user join (:29)
    public string? mp_ProductCodeBase { get; set; }     // Mã SP base join (:30)
    public string? mp_FlagLot { get; set; } = "0";      // Cờ quản lý Lô 1/0 (:31)
    public string? mp_FlagSerial { get; set; } = "0";   // Cờ quản lý Serial 1/0 (:32)
    public decimal mp_ValConvert { get; set; } = 1;     // Giá trị quy đổi (:33)
    public string? mii_InvCode { get; set; }            // Mã kho hiển thị (:34)
    public string? mii_InvName { get; set; }            // Tên kho hiển thị (:35)
}

// ── Wave 4 (3/6): Quản lý mã hộp (port 1:1 từ Inv_InventoryBox.cs + Inv_GenTimesBox.cs, 13 cột) ──
public class InvInventoryBox : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string BoxNo { get; set; } = "";             // Mã hộp hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:15)
    public string? GenTimesBoxNo { get; set; }          // Số đợt sinh mã hộp (Inv_GenTimesBox:11)
    public string? SecretNo { get; set; }               // Mã bí mật hộp (:19)
    public string? QR_BoxNo { get; set; }               // Mã QR hộp (:21)
    public string? FlagMap { get; set; } = "0";         // Trạng thái nhập kho / map SP 1/0 (:23)
    public string? FlagUsed { get; set; } = "0";        // Trạng thái đã in 1/0 (:25)
    public int Qty { get; set; } = 1;                   // Số lượng trong đợt sinh (Inv_GenTimesBox:17)
    public string? Remark { get; set; }                 // Ghi chú (:27)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:29)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:31)
}

// ── Wave 4 (5/6 & 6/6): Mạng lưới tenant (port 1:1 từ MstSv_Mst_Network.cs, 16 cột) ──
public class MstNetwork : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string NetworkID { get; set; } = "";         // Mã mạng lưới (:11)
    public string NetworkName { get; set; } = "";       // Tên mạng lưới (:13)
    public string? GroupNetworkID { get; set; }         // Mã nhóm mạng lưới (:15)
    public string? CoreAddr { get; set; }               // Địa chỉ Core API (:17)
    public string? PingAddr { get; set; }               // Địa chỉ Ping (:19)
    public string? XSysAddr { get; set; }               // Địa chỉ XSys (:21)
    public string? WSUrlAddr { get; set; }              // Địa chỉ WebService (:23)
    public string? WSUrlAddrNew { get; set; }           // Địa chỉ WebService mới (:24)
    public string? DBUrlAddr { get; set; }              // Chuỗi kết nối DB (:26)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:28)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian sửa cuối UTC (:30)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:32)
    public string? MST { get; set; }                    // Mã số thuế liên kết (:35)
    public string? OrgIDSln { get; set; }               // Mã OrgID giải pháp (:37)
    public string? MinVersion { get; set; }             // Phiên bản tối thiểu (:39)
    public string? SolutionCode { get; set; } = "INBRAND"; // Mã giải pháp (:43)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng
}

// ── Wave 4 (4/6): Tài khoản người dùng hệ thống (port 1:1 từ Sys_User.cs, 25+5 cột) ──
public partial class SysUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string UserCode { get; set; } = "";          // Tên đăng nhập / Email (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string UserName { get; set; } = "";          // Họ tên người dùng (:16)
    [JsonIgnore]
    public string? UserPassword { get; set; }           // Mật khẩu (ẩn khỏi JSON trả ra) (:18)
    [JsonIgnore]
    public string? UserPasswordNew { get; set; }        // Mật khẩu mới khi đổi mật khẩu
    public string? Avatar { get; set; }                 // Ảnh đại diện
    public string? CustomerCodeSys { get; set; }        // Mã hệ thống khách hàng liên kết
    public string? CustomerCode { get; set; }           // Mã khách hàng liên kết
    public string? CustomerName { get; set; }           // Tên khách hàng liên kết
    public string? PhoneNo { get; set; }                // Số điện thoại (:22)
    public string? EMail { get; set; }                  // Email (:24)
    public string? MST { get; set; }                    // Mã số thuế đơn vị (:26)
    public string? OrganCode { get; set; }              // Mã cơ quan (:28)
    public string? DepartmentCode { get; set; }         // Mã phòng ban (:30)
    public string? Position { get; set; }               // Chức vụ (:32)
    [JsonIgnore]
    public string? VerificationCode { get; set; }       // Mã xác thực email (:34)
    public string? UUID { get; set; }                   // Mã kích hoạt duy nhất (:38)
    public string? FlagDLAdmin { get; set; } = "0";     // Cờ quản trị đại lý (:40)
    public string? FlagSysAdmin { get; set; } = "0";    // Cờ quản trị hệ thống (:42)
    public string? FlagNNTAdmin { get; set; } = "1";    // Cờ quản trị NNT (:44)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:45)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:50)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian sửa cuối UTC (:52)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:54)
    public string? ACId { get; set; }                   // ID tài khoản tập trung (:56)
    public string? ACEmail { get; set; }                // Email tài khoản tập trung (:60)
    public string? ACLanguage { get; set; } = "vi";     // Ngôn ngữ (:62)
    public string? ACName { get; set; }                 // Tên hiển thị tài khoản tập trung (:64)
    public string? ACPhone { get; set; }                // SĐT tài khoản tập trung (:66)
    public string? ACTimeZone { get; set; } = "7";      // Múi giờ (:68)
    public string? ACAvatar { get; set; }               // Avatar tài khoản tập trung
    public string? mo_OrganCode { get; set; }           // Mã tổ chức join
    public string? mo_OrganName { get; set; }           // Tên tổ chức join
    public string? mdept_DepartmentCode { get; set; }   // Mã phòng ban join
    public string? mdept_DepartmentName { get; set; }   // Tên phòng ban join
    public string? mnnt_DealerType { get; set; }        // Loại đại lý NNT join
}

// ── Wave 4 (4/6, 5/6, 6/6): Đơn hàng đăng ký gói giải pháp (port 1:1 từ Inos_LicOrder.cs + Register/Create.cshtml, 21 cột) ──
public class InosLicOrder : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string OrderNo { get; set; } = "";           // Số đơn hàng đăng ký
    public string? PaymentCode { get; set; }            // Mã thanh toán (:15)
    public string? OrgIdRef { get; set; }               // OrgId giải pháp (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới liên kết
    public string? MST { get; set; }                    // Mã số thuế tổ chức đăng ký
    public string? PackageId { get; set; }              // Mã gói giải pháp
    public string? PackageName { get; set; }            // Tên gói giải pháp
    public decimal PackagePrice { get; set; }           // Đơn giá gói
    public int Qty { get; set; } = 1;                   // Số lượng gói
    public string? DLCode { get; set; } = "DL-VN-01";   // Mã đại lý giới thiệu
    public string? DiscountCode { get; set; }           // Mã giảm giá (:13)
    public decimal TotalAmount { get; set; }            // Tổng tiền tạm tính
    public decimal DiscountAmount { get; set; }         // Số tiền giảm giá
    public decimal TotalCost { get; set; }              // Tổng tiền thanh toán sau giảm (:14)
    public string? PaymentMethod { get; set; } = "VNPAY"; // Hình thức: VNPAY / CASH / BANK
    public string? PaymentStatus { get; set; } = "PENDING"; // Trạng thái: PENDING / PAID / CANCEL (:16)
    public string? PaymentStatusDesc { get; set; }      // Mô tả trạng thái thanh toán
    public string? Status { get; set; } = "PENDING";    // Trạng thái đơn hàng tổng quát
    public bool AgreeTerms { get; set; }                // Đồng ý điều khoản sử dụng
    public string? Remark { get; set; }                 // Ghi chú (:21)
    public string? CreateUserId { get; set; }           // Người tạo đơn (:20)
    public string? CreateDTime { get; set; }            // Thời điểm tạo local
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:18)
    public string? ApproveDTime { get; set; }           // Thời điểm duyệt local
    public string? ApproveDTimeUTC { get; set; }        // Thời điểm duyệt/thanh toán UTC (:19)
}

// ── Wave 5 (2/6): Danh mục kho (port 1:1 từ Mst_Inventory — Models/Mst_Inventory.cs:8-34, 23 cột) ──
public class MstInventory : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:10)
    public string InvCode { get; set; } = "";           // Mã kho (khóa nghiệp vụ) (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? InvCodeParent { get; set; }          // Mã kho cha (:13)
    public string? InvBUCode { get; set; }              // Mã đơn vị kinh doanh kho (:14)
    public string? InvBUPattern { get; set; }           // Mẫu phân cấp BU kho (:15)
    public int InvLevel { get; set; } = 1;              // Cấp độ phân cấp kho (:16)
    public string? InvLevelType { get; set; }           // Mã cấp kho: TW / CN / DL (:17)
    public string? InvType { get; set; }                // Mã loại kho: KHOBAN / KHONL / KHOTP (:18)
    public string InvName { get; set; } = "";           // Tên kho (:19)
    public string? InvAddress { get; set; }             // Địa chỉ kho (:20)
    public string? InvContactName { get; set; }         // Người quản lý / liên hệ (:21)
    public string? InvContactPhone { get; set; }        // Số điện thoại liên hệ (:22)
    public string? InvContactEmail { get; set; }        // Email liên hệ (:23)
    public string? FlagIn_Out { get; set; } = "1";      // Cờ kho nhập/xuất 1/0 (:24)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:25)
    public string? Remark { get; set; }                 // Ghi chú (:26)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:27)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:28)
    public string? GLNCode { get; set; }                // Mã địa chỉ toàn cầu GLN (:29)
    public string? mgln_GLNName { get; set; }           // Tên địa chỉ GLN join (:31)
    public string? mgln_GPSLat { get; set; }            // Vĩ độ GPS (:32)
    public string? mgln_GPSLong { get; set; }           // Kinh độ GPS (:33)
}

// ── Wave 5 (3/6): Thành phần dữ liệu sự kiện KDE (port 1:1 từ Mst_KDE — Models/eTEMTruyXuat/Mst_KDE.cs:9-30, 16 cột) ──
public class MstKde : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string KDECode { get; set; } = "";           // Mã KDE (thành phần dữ liệu) (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string KDEDesc { get; set; } = "";           // Mô tả thành phần KDE (:13)
    public string? DataType { get; set; } = "STRING";   // Kiểu dữ liệu: STRING / NUMBER / DATE / SELECTLIST / MASTER (:14)
    public string? RefNoList { get; set; }              // Danh sách giá trị chọn hoặc bảng tham chiếu (:15)
    public string? TplNWType { get; set; }              // Loại tổ chức áp dụng (:16)
    public string? FlagList { get; set; } = "0";        // Cờ hiển thị danh sách 1/0 (:17)
    public string? FlagQuery { get; set; } = "0";       // Cờ cho phép truy vấn 1/0 (:18)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:19)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:20)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:21)
    public string? ELTSKDEId { get; set; }              // Mã đồng bộ ElasticSearch (:22)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (:24)
    public string? APIsLink { get; set; }               // Liên kết API mapping CTE_KDE (:27)
    public string? FlagOSOrgView { get; set; } = "0";   // Cờ hiển thị tổ chức ngoài (:28)
    public string? FlagKey { get; set; } = "0";         // Cờ trường khóa CTE_KDE (:29)
}

// ── Wave 5 (4/6): Sự kiện theo dõi truy xuất CTE (port 1:1 từ Mst_CTE — Models/eTEMTruyXuat/Mst_CTE.cs:9-24, 12 cột) ──
public class MstCte : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string CTECode { get; set; } = "";           // Mã CTE (sự kiện theo dõi) (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string CTEDesc { get; set; } = "";           // Mô tả sự kiện CTE (:13)
    public string? TplNWType { get; set; }              // Loại tổ chức (:14)
    public string? TplVECode { get; set; } = "TPLVE01"; // Mã Template hiển thị sự kiện (:15)
    public string? APIsLink { get; set; }               // Liên kết API sự kiện (:16)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
    public string? ELTSCTEId { get; set; }              // Mã đồng bộ ElasticSearch (:20)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (:22)
    public string? mtve_TplVEDetail { get; set; }       // Chi tiết Template hiển thị (:23)
}

// ── Wave 5 (5/6): Loại khách hàng (port 1:1 từ Mst_CustomerType — Models/Customer/Mst_CustomerType.cs:9-18, 7 cột) ──
public class MstCustomerType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string CustomerType { get; set; } = "";      // Mã loại khách hàng (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string CustomerTypeName { get; set; } = "";  // Tên loại khách hàng (:13)
    public string? CustomerTypeDesc { get; set; }       // Mô tả loại khách hàng (:14)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:16)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:17)
}

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 6 (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── Wave 6 (1/12): Danh mục loại thông báo (Mst_NotifyType.cs — 5 cột nguồn) ──
public class MstNotifyType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string NotifyType { get; set; } = "";        // Mã loại thông báo (:11)
    public string NotifyDesc { get; set; } = "";        // Mô tả loại thông báo (:12)
    public string? DefaultActive { get; set; } = "0";   // Mặc định bật cho người dùng mới 1/0 (:13)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:14)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:15)
}

// ── Wave 6 (1/12): Danh sách người dùng quản lý thông báo (Mst_ManageNotify.cs — 4 cột nguồn) ──
public class MstManageNotify : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string UserCode { get; set; } = "";          // Mã người dùng / Email (:11)
    public string UserName { get; set; } = "";          // Họ tên người dùng (:12)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:13)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:14)
}

// ── Wave 6 (1/12): Ma trận phân quyền thông báo theo User (Map_UserInNotifyType.cs — 5 cột nguồn) ──
public class MapUserInNotifyType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string UserCode { get; set; } = "";          // Mã người dùng (:11)
    public string NotifyType { get; set; } = "";        // Mã loại thông báo (:12)
    public string? FlagNotify { get; set; } = "0";      // Cờ cho phép nhận thông báo 1/0 (:13)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:14)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:15)
}

// ── Wave 6 (2/12): View website phiếu xuất kho (InvF_FrmOut_GetViewWebsite.cs — 35 cột nguồn) ──
public class InvFFrmOutGetViewWebsite : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string IF_FONo { get; set; } = "";           // Số phiếu xuất website (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string? QRCodeVersion { get; set; }          // Phiên bản mã QR (:14)
    public string? IF_InvOutNoUser { get; set; }        // Số phiếu xuất người dùng (:15)
    public string? InvOutDateUser { get; set; }         // Ngày xuất người dùng (:16)
    public string? CustomerCode { get; set; }           // Mã khách hàng (:17)
    public string? MarketAreaCode { get; set; }         // Mã vùng thị trường (:18)
    public string? InvCode { get; set; }                // Mã kho xuất (:19)
    public string? TransportType { get; set; }          // Loại phương tiện vận chuyển (:20)
    public string? LicensePlates { get; set; }          // Biển số xe (:21)
    public string? ExInfo { get; set; }                 // Thông tin mở rộng (:22)
    public string? QRCode { get; set; }                 // Chuỗi QR phiếu xuất (:23)
    public string? Remark { get; set; }                 // Ghi chú (:24)
    public string? FOutStatus { get; set; } = "PENDING"; // Trạng thái phiếu (:25)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:26)
    public string? CreateBy { get; set; }               // Người tạo (:27)
    public string? ApprDTimeUTC { get; set; }           // Thời điểm duyệt UTC (:28)
    public string? ApprBy { get; set; }                 // Người duyệt (:29)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:30)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:31)
    public string? iffod_ProductCodeUser { get; set; }  // Mã hàng người dùng (:32)
    public string? iffod_UnitCode { get; set; }         // Đơn vị tính xuất (:33)
    public decimal iffod_Qty { get; set; }              // Số lượng xuất (Tấn) (:34)
    public string? iffod_FOutStatusDtl { get; set; } = "NOTPROCESSED"; // Trạng thái dòng chi tiết (:35)
    public string? mp_ProductCodeBase { get; set; }     // Mã hàng cơ bản (:36)
    public string? mp_ProductCode { get; set; }         // Mã hàng hệ thống (:37)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa (:38)
    public string? mp_ProductnameEN { get; set; }       // Tên hàng hóa tiếng Anh (:39)
    public string? mp_UnitCode { get; set; }            // Đơn vị tính gốc (:40)
    public decimal mp_ValConvert { get; set; } = 1;     // Hệ số quy đổi (Tấn -> Bao) (:41)
    public string? FlagExist { get; set; } = "1";       // Cờ tồn tại trên hệ thống 1/0 (:42)
    public string? mc_CustomerCodeSys { get; set; }     // Mã hệ thống khách hàng (:43)
    public string? mc_CustomerName { get; set; }        // Tên khách hàng (:44)
    public string? mma_MarketAreaName { get; set; }     // Tên vùng thị trường (:45)
}

// ── Wave 6 (3/12 & 4/12): Lệnh xuất kho thị trường (InvF_InvOut.cs — 20 cột master + 12 cột detail) ──
public class InvFInvOut : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho hệ thống (:11)
    public string? NetWorkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string FormNoUser { get; set; } = "";        // Số phiếu xuất kho người dùng (:14)
    public string? RefNo { get; set; }                  // Số lệnh xuất hàng / tham chiếu (:15)
    public string? InvOutType { get; set; }             // Mã loại xuất kho (:16)
    public string? InvOutTypeName { get; set; }         // Tên loại xuất kho cache (:17)
    public string? InvCode { get; set; }                // Mã kho xuất (:18)
    public string? InvName { get; set; }                // Tên kho xuất cache (:19)
    public string? TransportType { get; set; }          // Hình thức vận chuyển (:20)
    public string? PlateNo { get; set; }                // Biển số xe / số phương tiện (:21)
    public string? CustomerCodeSys { get; set; }        // Mã đại lý hệ thống (:22)
    public string? MarketAreaCode { get; set; }         // Mã vùng thị trường (:23)
    public string? CreateDTime { get; set; }            // Thời gian tạo (:24)
    public string? CreateBy { get; set; }               // Người tạo (:25)
    public string? LogLUDTime { get; set; }             // Thời gian cập nhật cuối (:26)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:27)
    public string? CustomerName { get; set; }           // Tên đại lý (:28)
    public string? CustomerCode { get; set; }           // Mã đại lý (:29)
    public string? MarketAreaName { get; set; }         // Tên vùng thị trường (:30)
}

public class InvFInvOutDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho hệ thống (:34)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:35)
    public decimal Qty { get; set; }                    // Số lượng xuất (Tấn) (:36)
    public decimal QtyConvert { get; set; }             // Số lượng bao quy đổi (:37)
    public string? LogLUDTime { get; set; }             // Thời gian cập nhật cuối (:38)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:39)
    public string? ProductName { get; set; }            // Tên sản phẩm (:40)
    public string? UnitCode { get; set; }               // Đơn vị tính (:41)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi (:42)
    public string? ProductCodeUser { get; set; }        // Mã sản phẩm người dùng (:43)
    public string? UnitCodeParent { get; set; }         // Đơn vị sản phẩm cha (:44)
    public string? FlagProduct { get; set; } = "1";     // Cờ 1=SP chính / 0=Khuyến mại (:46)
}

// ── Wave 6 (5/12): Phiếu xuất kho thành phẩm & chi tiết (InvF_InventoryOutFG.cs + Dtl — 23 + 7 cột nguồn) ──
public class InvFInventoryOutFG : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvOutFGNo { get; set; } = "";     // Số phiếu xuất kho thành phẩm (:11)
    public string? MST { get; set; }                    // Mã số thuế đơn vị (:13)
    public string? FormOutType { get; set; } = "MAVACH"; // Hình thức xuất: MAVACH / KHONGMAVACH (:15)
    public string? InvOutType { get; set; }             // Mã loại xuất kho (:17)
    public string? InvCode { get; set; }                // Mã kho xuất (:19)
    public string? PMType { get; set; }                 // Nhóm sản phẩm (:21)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:23)
    public string? CreateBy { get; set; }               // Người tạo (:25)
    public string? ApprDTimeUTC { get; set; }           // Thời gian duyệt UTC (:27)
    public string? ApprBy { get; set; }                 // Người duyệt (:29)
    public string? LUDTimeUTC { get; set; }             // Thời gian sửa cuối UTC (:31)
    public string? LUBy { get; set; }                   // Người sửa cuối (:33)
    public string? IF_InvOutFGStatus { get; set; } = "PENDING"; // Trạng thái: PENDING / APPROVE / CANCEL (:35)
    public string? Remark { get; set; }                 // Ghi chú (:37)
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:39)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:41)
    public string? InvFOutType { get; set; }            // Kiểu phiếu xuất kho TP (:43)
    public string? PlateNo { get; set; }                // Biển số xe (:45)
    public string? MoocNo { get; set; }                 // Số rơ-mooc (:47)
    public string? DriverName { get; set; }             // Tên tài xế (:49)
    public string? DriverPhoneNo { get; set; }          // SĐT tài xế (:51)
    public string? AgentCode { get; set; }              // Mã đại lý (:53)
    public string? CustomerName { get; set; }           // Tên khách hàng (:55)
}

public class InvFInventoryOutFGDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvOutFGNo { get; set; } = "";     // Số phiếu xuất kho thành phẩm (:13)
    public string PartCode { get; set; } = "";          // Mã sản phẩm thành phẩm (:15)
    public string? PartName { get; set; }               // Tên sản phẩm hiển thị
    public decimal Qty { get; set; }                    // Số lượng xuất (:17)
    public string? IF_InvOutFGStatusDtl { get; set; } = "PENDING"; // Trạng thái dòng chi tiết (:19)
    public string? Remark { get; set; }                 // Ghi chú (:21)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:25)
}

// ── Wave 6 (6/12): Phiếu nhập kho thành phẩm & chi tiết Import Excel (InvF_InventoryInFG.cs + Dtl — 17 + 7 cột nguồn) ──
public class InvFInventoryInFG : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvInFGNo { get; set; } = "";      // Mã phiếu nhập kho thành phẩm (:11)
    public string? FormInType { get; set; } = "MAVACH"; // Hình thức nhập: MAVACH / KHONGMAVACH (:13)
    public string? InvInType { get; set; }              // Loại nhập kho (:15)
    public string? DLCode { get; set; }                 // Mã đại lý / đơn vị (:17)
    public string? MST { get; set; }                    // Mã số thuế đơn vị (:19)
    public string? InvCode { get; set; }                // Mã kho nhập (:21)
    public string? PMType { get; set; }                 // Nhóm sản phẩm (:23)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:25)
    public string? CreateBy { get; set; }               // Người tạo (:27)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:29)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:31)
    public string? ApprDTimeUTC { get; set; }           // Thời điểm duyệt UTC (:33)
    public string? ApprBy { get; set; }                 // Người duyệt (:35)
    public string? IF_InvInFGStatus { get; set; } = "PENDING"; // Trạng thái: PENDING / APPROVE / CANCEL (:37)
    public string? Remark { get; set; }                 // Ghi chú (:39)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:41)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:43)
}

public class InvFInventoryInFGDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvInFGNo { get; set; } = "";      // Mã phiếu nhập kho thành phẩm (:11)
    public string PartCode { get; set; } = "";          // Mã sản phẩm thành phẩm (:13)
    public string? PartName { get; set; }               // Tên sản phẩm thành phẩm hiển thị (UI)
    public decimal Qty { get; set; }                    // Số lượng nhập (:15)
    public string? ProductionDate { get; set; }         // Ngày sản xuất lô (:17)
    public string? IF_InvInFGStatusDtl { get; set; } = "PENDING"; // Trạng thái chi tiết (:19)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:23)
}

// ── Wave 6 (8/12): Danh sách Serial nhập kho (InvF_InventoryInInstSerial.cs + DVP — 21 cột nguồn) ──
public class InvFInventoryInInstSerial : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvInNo { get; set; } = "";        // Mã phiếu nhập kho (:11)
    public string? InvCodeIn { get; set; }              // Mã kho nhập nguồn (DVP:12)
    public string? InvCodeInActual { get; set; }        // Mã kho nhập thực tế (:12)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:13)
    public string SerialNo { get; set; } = "";          // Mã tem / Serial (:14)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string? LotNo { get; set; }                  // Số lô (DVP:16)
    public string? BoxNo { get; set; }                  // Mã hộp đóng gói (DVP:29)
    public string? IF_InvInISStatus { get; set; } = "PENDING"; // Trạng thái serial (:16)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật local (DVP:18)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
    public string? mp_ProductCode { get; set; }         // Mã sản phẩm join (:19)
    public string? mp_ProductName { get; set; }         // Tên sản phẩm join (:20)
    public string? mp_ProductCodeUser { get; set; }     // Mã sản phẩm user join (:21)
    public string? mp_ProductCodeBase { get; set; }     // Mã sản phẩm base join (:22)
    public string? mp_FlagLot { get; set; } = "0";      // Cờ quản lý Lot (:23)
    public string? mp_FlagSerial { get; set; } = "1";   // Cờ quản lý Serial (:24)
    public decimal mp_ValConvert { get; set; } = 1;     // Hệ số quy đổi (:25)
    public string? mii_InvCode { get; set; }            // Mã kho join (DVP:26)
    public string? mii_InvName { get; set; }            // Tên kho join (DVP:27)
}

// ── Wave 6 (9/12 & 10/12): Lịch sử truy xuất GPS kiểm tra lấn vùng (Search_GPSSearch.cs — 13 cột nguồn) ──
public class SearchGPSSearch : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? AutoID { get; set; }                 // Mã tự sinh lần quét (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? ACCCode { get; set; }                // Mã tài khoản tra cứu (:13)
    public string? PhoneNumber { get; set; }            // Số điện thoại người quét (:14)
    public string ProductID { get; set; } = "";         // Mã tem sản phẩm tra cứu (:15)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm truy vấn UTC (:16)
    public string? CreateBy { get; set; }               // Người tạo truy vấn (:17)
    public string? LocationX { get; set; }              // Vĩ độ Location_X (:18)
    public string? LocationY { get; set; }              // Kinh độ Location_Y (:19)
    public string? IPAdress { get; set; }               // Địa chỉ IP truy vấn (:20)
    public string? IPLocation { get; set; }             // Vị trí địa lý theo IP/GPS (:21)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:22)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:23)
}

// ── Wave 6 (11/12): Đơn hàng đặt tem tạm (Ord_OrderSR.cs — 75 cột nguồn) ──
public class OrdOrderTemp : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId" tránh đụng "OrgID")

    public string OrderSRNoSys { get; set; } = "";      // Số đơn hàng hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã chi nhánh nguồn (:13)
    public string? UserCodeSM { get; set; }             // Nhân viên kinh doanh (:14)
    public string? CustomerCodeSysUserSM { get; set; }  // Mã hệ thống KH của NVKD (:15)
    public string? CustomerCodeUserSM { get; set; }     // Mã KH của NVKD (:16)
    public string? CustomerNameUserSM { get; set; }     // Tên KH của NVKD (:17)
    public string? UserCodeCreate { get; set; }         // Người tạo đơn (:18)
    public string? CustomerCodeSysUserCreate { get; set; } // Mã hệ thống người tạo (:19)
    public string? CustomerCodeUserCreate { get; set; } // Mã người tạo (:20)
    public string? CustomerNameUserCreate { get; set; } // Tên người tạo (:21)
    public string? OrderType { get; set; } = "ORDERTEMP"; // Loại đơn hàng (:22)
    public string OrderNo { get; set; } = "";           // Số đơn hàng hiển thị (:23)
    public string? CustomerCodeSysPartner { get; set; } // Mã hệ thống đối tác (:24)
    public string? CustomerCodePartner { get; set; }    // Mã đối tác (:25)
    public string? CustomerCodeSys { get; set; }        // Mã hệ thống khách hàng (:26)
    public string? CustomerCode { get; set; }           // Mã khách hàng (:27)
    public string? CustomerName { get; set; }           // Tên khách hàng (:28)
    public string? CustomerContactName { get; set; }    // Người liên hệ (:29)
    public string? CustomerContactPhone { get; set; }   // Điện thoại liên hệ (:30)
    public string? CustomerAreaCode { get; set; }       // Mã vùng thị trường (:31)
    public string? CustomerAreaName { get; set; }       // Tên vùng thị trường (:32)
    public string? PrdPriceCode { get; set; }           // Mã bảng giá (:33)
    public string? CmsPolicyCodeSys { get; set; }       // Mã chính sách hoa hồng (:34)
    public string? RemarkDL { get; set; }               // Ghi chú đại lý (:35)
    public string? RemarkOrg { get; set; }              // Ghi chú nhà phân phối (:36)
    public string? FlagInvoice { get; set; } = "0";     // Cờ xuất hóa đơn VAT 1/0 (:37)
    public string? FlagContract { get; set; } = "0";    // Cờ xuất hợp đồng 1/0 (:38)
    public string? FlagLQ { get; set; } = "0";          // Cờ LQ thu tiền 1/0 (:39)
    public decimal TotalValOrderAppr { get; set; }      // Tổng tiền hàng (:40)
    public decimal TotalValOrderApprAfterDiffer { get; set; } // Tổng tiền hàng sau chênh (:41)
    public decimal TotalValOrderDc { get; set; }        // Tổng giảm giá đơn hàng (:42)
    public decimal TotalValReceivables { get; set; }    // Tổng phải thu sau giảm (:43)
    public decimal TotalValDifferReturn { get; set; }   // Tổng trả vênh (:44)
    public decimal TotalValPmt { get; set; }            // Tổng đã thanh toán (:45)
    public decimal TotalValRemain { get; set; }         // Số tiền còn lại (:46)
    public decimal ValLQReceive { get; set; }           // Tiền LQ nhận (:47)
    public decimal ValPartnerReceive { get; set; }      // Tiền đối tác nhận (:48)
    public string? InvoiceNetworkID { get; set; }       // NetworkID hóa đơn (:49)
    public string? InvoiceType { get; set; }            // Loại hóa đơn (:50)
    public string? InvoiceCode { get; set; }            // Mã hóa đơn (:51)
    public string? TInvoiceCode { get; set; }           // Mẫu hóa đơn (:52)
    public string? InvoiceNo { get; set; }              // Số hóa đơn (:53)
    public string? InvoiceFormNo { get; set; }          // Ký hiệu mẫu số HĐ (:54)
    public string? InvoiceSign { get; set; }            // Ký hiệu hóa đơn (:55)
    public string? ContractNetworkID { get; set; }      // NetworkID hợp đồng (:56)
    public string? ContractCode { get; set; }           // Mã hợp đồng (:57)
    public string? ContractNo { get; set; }             // Số hợp đồng (:58)
    public string? TContractCode { get; set; }          // Mẫu hợp đồng (:59)
    public string? ContractType { get; set; }           // Loại hợp đồng (:60)
    public string? PaymentMethodCode { get; set; } = "TTSAU"; // Phương thức thanh toán (:61)
    public string? EstimatedDeliverDate { get; set; }   // Ngày giao hàng dự kiến (:62)
    public string? EndUserDTimeUTC { get; set; }        // Thời điểm người dùng cuối (:68)
    public string? CurrencyCode { get; set; } = "VND";  // Loại tiền tệ (:69)
    public decimal ExchangeRate { get; set; } = 1;      // Tỷ giá (:70)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:71)
    public string? CreateBy { get; set; }               // Người tạo (:72)
    public string? CreateByCustomerCodeSys { get; set; } // Mã hệ thống KH tạo (:73)
    public string? CreateByCustomerCode { get; set; }   // Mã KH tạo (:74)
    public string? CreateByCustomerName { get; set; }   // Tên KH tạo (:75)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:76)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:77)
    public string? LUByCustomerCodeSys { get; set; }    // Mã hệ thống KH sửa cuối (:78)
    public string? LUByCustomerCode { get; set; }       // Mã KH sửa cuối (:79)
    public string? LUByCustomerName { get; set; }       // Tên KH sửa cuối (:80)
    public string? ApprDTimeUTC { get; set; }           // Thời điểm duyệt UTC (:81)
    public string? ApprBy { get; set; }                 // Người duyệt (:82)
    public string? ApprByCustomerCodeSys { get; set; }  // Mã hệ thống KH duyệt (:83)
    public string? ApprByCustomerCode { get; set; }     // Mã KH duyệt (:84)
    public string? ApprByCustomerName { get; set; }     // Tên KH duyệt (:85)
    public string? CancelDTimeUTC { get; set; }         // Thời điểm hủy UTC (:86)
    public string? CancelBy { get; set; }               // Người hủy (:87)
    public string? CancelByCustomerCodeSys { get; set; } // Mã hệ thống KH hủy (:88)
    public string? CancelByCustomerCode { get; set; }   // Mã KH hủy (:89)
    public string? CancelByCustomerName { get; set; }   // Tên KH hủy (:90)
    public string? OrderStatus { get; set; } = "PENDING"; // Trạng thái đơn hàng (:91)
    public string? DeliverStatus { get; set; } = "PENDING"; // Trạng thái giao hàng (:92)
    public string? InvoiceStatus { get; set; } = "PENDING"; // Trạng thái hóa đơn (:93)
    public string? PaymentStatus { get; set; } = "PENDING"; // Trạng thái thanh toán (:94)
    public string? GenerateStatus { get; set; } = "PENDING"; // Trạng thái sinh tem (:95)
    public string? Remark { get; set; }                 // Ghi chú chung (:96)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:97)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:98)
    public string? CustomerNetworkID { get; set; }      // NetworkID khách hàng (:103)
    public string? ct_MST { get; set; }                 // MST của khách hàng trong đơn hàng (:105)
}

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 7 ENTITIES (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── Wave 7 (1/12 & 2/12): Điểm tích lũy theo SĐT & chương trình (RptSvND_StorePoint.cs — 28 cột nguồn) ──
public class RptSvNDStorePoint : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PhoneNumber { get; set; } = "";       // Số điện thoại tích điểm (:11)
    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống sinh (:12)
    public string? OrgID { get; set; }                  // OrgID của mã chương trình (:13)
    public string? ProgramNo { get; set; }              // Mã chương trình hiển thị (:14)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string? UserID { get; set; }                 // Mã người dùng Inos (:16)
    public decimal TotalValPoint { get; set; }          // Tổng số điểm tích (:17)
    public decimal TotalValPointUsed { get; set; }      // Số điểm đã dùng (:18)
    public decimal TotalValPointExpired { get; set; }   // Số điểm hết hạn (:19)
    public string? ExpiryDTime { get; set; }            // Hạn sử dụng điểm (:20)
    public string? FlagActive { get; set; } = "1";      // Cờ hoạt động 1/0 (:21)
    public string? Remark { get; set; }                 // Ghi chú (:22)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm sửa cuối UTC (:23)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:24)
    public string? ProductID { get; set; }              // ID tem sản phẩm kích hoạt (:27)
    public string? ProductCode { get; set; }            // Mã loại sản phẩm (:28)
    public string? OrgID_PD { get; set; }               // OrgID của sản phẩm (:29)
    public string? WarrantyNo { get; set; }             // Số thứ tự bảo hành (:30)
    public string? WarrantyDTimeUTC { get; set; }       // Thời điểm bảo hành UTC (:31)
    public string? WarrantyBy { get; set; }             // Người kích hoạt bảo hành (:32)
    public string? WarrantyGPSLat { get; set; }         // Vĩ độ GPS bảo hành (:33)
    public string? WarrantyGPSLong { get; set; }        // Kinh độ GPS bảo hành (:34)
    public string? WarrantyIPAddress { get; set; }      // IP kích hoạt bảo hành (:35)
    public string? MST { get; set; }                    // Mã số thuế doanh nghiệp (:36)
    public string? NNTFullName { get; set; }            // Tên doanh nghiệp (:38)
    public string? NNTLogoFilePath { get; set; }        // Đường dẫn logo doanh nghiệp (:39)
    public decimal TotalValPointAvail { get; set; }     // Tổng điểm khả dụng của Org (:40)
    public string? FlagGift { get; set; } = "1";        // Cờ có chương trình đổi quà 1/0 (:42)
}

// ── Wave 7 (2/12): Chi tiết lượt kích hoạt tích điểm (RptSvND_StorePointDtl.cs — 17 cột nguồn) ──
public class RptSvNDStorePointDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string PhoneNumber { get; set; } = "";       // Số điện thoại (:11)
    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống (:12)
    public string? OrgID { get; set; }                  // OrgID chương trình (:13)
    public string? ProductID { get; set; }              // ID sản phẩm kích hoạt (:14)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string? WarrantyNo { get; set; }             // Số thứ tự kích hoạt (:16)
    public string? WarrantyDTimeUTC { get; set; }       // Thời điểm kích hoạt UTC (:17)
    public string? WarrantyBy { get; set; }             // Người kích hoạt (:18)
    public string? WarrantyGPSLat { get; set; }         // Tọa độ X (:19)
    public string? WarrantyGPSLong { get; set; }        // Tọa độ Y (:20)
    public decimal ValPoint { get; set; }               // Điểm tích được (:21)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm sửa cuối UTC (:22)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:23)
    public string? ContentType { get; set; }            // Loại nguồn phát sinh (:24)
    public string? mlp_ProgramNo { get; set; }          // Mã chương trình người dùng (:26)
    public string? mlpdl_ProductCodeUser { get; set; }  // Mã sản phẩm người dùng (:27)
    public string? mlpdl_ProductName { get; set; }      // Tên sản phẩm (:28)
}

// ── Wave 7 (1/12): Chính sách đổi quà (RptSvND_Plc_ExchangePolicy.cs — 16 cột nguồn) ──
public class RptSvNDPlcExchangePolicy : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string PolicyNo { get; set; } = "";          // Mã chính sách đổi quà (:11)
    public string? OrgID { get; set; }                  // OrgID (:12)
    public string? NetworkID { get; set; }              // NetworkID (:13)
    public string? EffDatePolicyFrom { get; set; }      // Thời gian bắt đầu chính sách (:14)
    public string? EffDatePolicyTo { get; set; }        // Thời gian kết thúc chính sách (:15)
    public string? ExchangeGuide { get; set; }          // Hướng dẫn đổi quà (:16)
    public string? MST { get; set; }                    // Mã số thuế (:17)
    public string? NNTFullName { get; set; }            // Tên doanh nghiệp (:19)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:20)
    public string? CreateBy { get; set; }               // Người tạo (:21)
    public string? LUDTimeUTC { get; set; }             // Thời gian cập nhật cuối UTC (:22)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? FlagActive { get; set; } = "1";      // Cờ hoạt động 1/0 (:24)
    public string? Remark { get; set; }                 // Ghi chú (:25)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:26)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:27)
}

// ── Wave 7 (1/12): Danh mục sản phẩm quy đổi trong chính sách (RptSvND_Plc_ExchangePolicyDtl.cs — 12 cột nguồn) ──
public class RptSvNDPlcExchangePolicyDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string PolicyNo { get; set; } = "";          // Mã chính sách đổi quà (:11)
    public string? OrgID { get; set; }                  // OrgID (:12)
    public string ProductCode { get; set; } = "";       // Mã loại sản phẩm quy đổi (:13)
    public string? OrgID_PD { get; set; }               // OrgID của sản phẩm quy đổi (:14)
    public string? NetworkID { get; set; }              // NetworkID (:15)
    public string? ProductCodeUser { get; set; }        // Mã sản phẩm người dùng (:16)
    public string? ProductName { get; set; }            // Tên sản phẩm quy đổi (:17)
    public decimal ValExchangePoint { get; set; }       // Điểm quy đổi cho 1 sản phẩm (:18)
    public decimal QtyRemain { get; set; }              // Số lượng quà còn lại (:19)
    public string? ProductImagePath { get; set; }       // Link ảnh sản phẩm (:20)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:22)
}

// ── Wave 7 (1/12): Phiếu đổi điểm nhận hàng (RptSvND_ExchangePoint.cs — 17 cột nguồn + 2 cột view) ──
public class RptSvNDExchangePoint : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string ExchangeNo { get; set; } = "";        // Mã phiếu đổi điểm (:11)
    public string? OrgID { get; set; }                  // OrgID (:12)
    public string? NetworkID { get; set; }              // NetworkID (:13)
    public string PhoneNumber { get; set; } = "";       // Số điện thoại khách hàng (:14)
    public string? UserID { get; set; }                 // UserID Inos (:15)
    public string? CustomerName { get; set; }           // Họ và tên khách hàng (BindDataRptSvND_ExchangePoint.cshtml:41)
    public string? CustomerAddress { get; set; }        // Địa chỉ nhận quà (BindDataRptSvND_ExchangePoint.cshtml:50)
    public decimal ValUsedPoint { get; set; }           // Tổng điểm quy đổi đã trừ (:16)
    public string? MST { get; set; }                    // Mã số thuế (:17)
    public string? NNTFullName { get; set; }            // Tên doanh nghiệp (:18)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:19)
    public string? CreateBy { get; set; }               // Người tạo (:20)
    public string? LUDTimeUTC { get; set; }             // Thời gian cập nhật cuối UTC (:21)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:22)
    public string? FlagActive { get; set; } = "1";      // Cờ hoạt động 1/0 (:23)
    public string? Remark { get; set; }                 // Ghi chú (:24)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:25)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:26)
    public string? ContentType { get; set; }            // Kênh thực hiện (:27)
}

// ── Wave 7 (1/12): Chi tiết sản phẩm đã đổi điểm (RptSvND_ExchangePointInstProduct.cs — 10 cột nguồn) ──
public class RptSvNDExchangePointInstProduct : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string ExchangeNo { get; set; } = "";        // Mã phiếu đổi điểm (:11)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm đổi (:12)
    public string? OrgID_PD { get; set; }               // OrgID sản phẩm (:13)
    public string? NetworkID { get; set; }              // NetworkID (:14)
    public decimal Qty { get; set; }                    // Số lượng đổi (:15)
    public decimal ValPoint { get; set; }               // Điểm quy đổi (:16)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:18)
    public string? peppdt_ProductCodeUser { get; set; } // Mã sản phẩm người dùng (:19)
    public string? peppdt_ProductName { get; set; }     // Tên sản phẩm (:21)
}

// ── Wave 7 (1/12): Chi tiết trừ điểm theo từng chương trình (RptSvND_ExchangePointInstProgram.cs — 7 cột nguồn) ──
public class RptSvNDExchangePointInstProgram : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string ExchangeNo { get; set; } = "";        // Mã phiếu đổi điểm (:11)
    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống (:12)
    public string? OrgID_PG { get; set; }               // OrgID chương trình (:13)
    public string? NetworkID { get; set; }              // NetworkID (:14)
    public decimal ValPoint { get; set; }               // Số điểm đã trừ (:15)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:16)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:17)
}

// ── Wave 7 (8/12): Danh sách mã xác thực QR xuất kho (InvF_InventoryOutQR.cs — 11 cột nguồn + 2 cột liên kết) ──
public class InvFInventoryOutQR : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho liên kết
    public string? OrgID { get; set; }                  // OrgID
    public string? IF_InvInNo { get; set; }             // Số phiếu nhập nguồn (:11)
    public string QRCode { get; set; } = "";            // Mã tra cứu / mã xác thực (:13)
    public string? NetworkID { get; set; }              // NetworkID (:15)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:17)
    public string? BoxNo { get; set; }                  // Mã hộp (:19)
    public string? CanNo { get; set; }                  // Mã thùng (:21)
    public string? QRType { get; set; } = "TEM";        // Loại: TEM / CARTON / BOX (:23)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:25)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:27)
    public string? mp_ProductCodeUser { get; set; }     // Mã hàng hóa người dùng (:30)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa (:33)
}

// ── Wave 7 (10/12 & 11/12): Tồn kho theo kho & hàng hóa (Inv_InventoryBalance.cs — 12 cột nguồn + 3 cột join) ──
public class InvInventoryBalance : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // OrgID (:11)
    public string InvCode { get; set; } = "";           // Mã kho / vị trí tồn kho (:13)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:15)
    public string? NetworkID { get; set; }              // NetworkID (:17)
    public decimal QtyTotalOK { get; set; }             // Tổng tồn kho OK (:19)
    public decimal QtyBlockOK { get; set; }             // Số lượng giữ chỗ OK (:21)
    public decimal QtyAvailOK { get; set; }             // Số lượng khả dụng OK (:23)
    public decimal QtyTotalNG { get; set; }             // Tổng tồn kho lỗi NG (:25)
    public decimal QtyBlockNG { get; set; }             // Số lượng giữ chỗ NG (:27)
    public decimal QtyAvailNG { get; set; }             // Số lượng khả dụng NG (:29)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:31)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:33)
    public string? mp_ProductCodeBase { get; set; }     // Mã hàng hóa cơ bản (ShowTonKho)
    public string? mp_ProductCodeUser { get; set; }     // Mã hàng hóa người dùng (ShowTonKho)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa (ShowTonKho)
    public string? mp_ProductCodeRoot { get; set; }     // Mã hàng hóa gốc Root (Rpt_Inv_InventoryBalance.cs:19)
    public string? mp_ProductNameEN { get; set; }       // Tên hàng hóa tiếng Anh (:25)
    public string? mp_FlagLot { get; set; }             // Cờ quản lý Lô 1/0 (:27)
    public string? mp_FlagSerial { get; set; }          // Cờ quản lý Serial 1/0 (:29)
    public string? mp_ProductType { get; set; }         // Loại hàng hóa (:31)
    public string? mp_UnitCode { get; set; }            // Mã đơn vị tính (:33)
    public decimal mp_ValConvert { get; set; } = 1;     // Hệ số quy đổi (:35)
    public decimal Qty { get; set; }                    // Số lượng quy đổi (Rpt_Inv_InventoryBalance.cs:37)
    public decimal ValMixBase { get; set; }             // Giá trị quy đổi cơ sở (:39)
    public decimal ValMixBaseDesc { get; set; }         // Giảm trừ giá trị quy đổi cơ sở (:41)
    public decimal ValMixBaseAfterDesc { get; set; }    // Giá trị quy đổi sau giảm (:43)
    public decimal TotalValMixBase { get; set; }        // Tổng giá trị quy đổi cơ sở (:45)
    public decimal TotalValMixBaseDesc { get; set; }    // Tổng giảm trừ giá trị quy đổi (:47)
    public decimal TotalValMixBaseAfterDesc { get; set; } // Tổng giá trị quy đổi sau giảm (:49)
    public decimal UPInv { get; set; }                  // Đơn giá tồn kho (:57)
    public decimal TotalValInv { get; set; }            // Giá trị tồn kho (:59)
    // ── Bổ sung cột từ Turbo-B Wave 2 (RptInv_BalanceSerial — Inv_InventoryBalance.cs) ──
    public string PartCode { get; set; } = "";          // Mã sản phẩm / linh kiện (:13)
    public string? PartName { get; set; }               // Tên sản phẩm join từ Mst_Part
    public string? MST { get; set; }                    // Mã số thuế (:17)
    public decimal QtyPlanTotal { get; set; }           // Tổng kế hoạch / hiển thị tồn (:31)
    public decimal QtyPlanBlock { get; set; }           // Kế hoạch khóa (:33)
    public decimal QtyPlanAvail { get; set; }           // Kế hoạch khả dụng (:35)
}

// ── Wave 7 (5/12 & 9/12): Chi tiết đơn đặt tem & thông tin ghép TTXT (Ord_OrderSRDtl.cs — 36 cột + 7 cột TTXT) ──
public class OrdOrderTempDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string OrderSRNoSys { get; set; } = "";      // Số đơn hàng hệ thống (:11)
    public string? OrgID { get; set; }                  // OrgID (:12)
    public string ProductCode { get; set; } = "";       // Mã mẫu tem / hàng hóa (:13)
    public string? NetworkID { get; set; }              // NetworkID (:14)
    public string? ProductName { get; set; }            // Tên mẫu tem / hàng hóa (:15)
    public string? UnitCode { get; set; }               // Mã đơn vị tính (:16)
    public string? UnitName { get; set; }               // Tên đơn vị tính (:17)
    public decimal QtyOrd { get; set; }                 // Số lượng đặt ban đầu (:18)
    public decimal QtyAppr { get; set; }                // Số lượng duyệt (:19)
    public decimal UPPrdPrice { get; set; }             // Đơn giá bảng giá (:20)
    public decimal UPOrd { get; set; }                  // Đơn giá đặt (:21)
    public decimal UPAppr { get; set; }                 // Giá bán C5 (:22)
    public decimal UPDc { get; set; }                   // Giảm giá CTKM C4 (:23)
    public decimal UPRateDc { get; set; }               // % giảm giá (:24)
    public decimal TPOrd { get; set; }                  // Thành tiền gốc (:25)
    public decimal TPAppr { get; set; }                 // Thành tiền duyệt Td = S2 * C5 (:26)
    public decimal TPDc { get; set; }                   // Tiền giảm Tg = S2 * C4 (:27)
    public string? VATRateCode { get; set; }            // Mã thuế suất VAT (:28)
    public decimal VATRate { get; set; }                // Thuế suất VAT (:29)
    public decimal UPDiffer { get; set; }               // Chênh giá C11 (:30)
    public decimal TaxDiffer { get; set; }              // Thuế chênh C12 (:31)
    public decimal TPApprAfterDiffer { get; set; }      // Thành tiền sau chênh C13 (:32)
    public decimal ValReceipt { get; set; }             // Thu xử lý C14 (:33)
    public decimal TPDifferReturn { get; set; }         // Trả vênh C15 (:34)
    public decimal UPActual { get; set; }               // Giá bán thực tế G (:35)
    public decimal TPCalcCommision { get; set; }        // Tiền tính hoa hồng (:36)
    public decimal CommissionRate { get; set; }         // Hoa hồng % (:37)
    public decimal ValCommission { get; set; }          // Tiền hoa hồng (:38)
    public decimal UPInvoice { get; set; }              // Đơn giá xuất hóa đơn (:39)
    public string? CurrencyCode { get; set; } = "VND";  // Loại tiền tệ (:40)
    public decimal ExchangeRate { get; set; } = 1;      // Tỷ giá (:41)
    public string? OrderStatusDtl { get; set; } = "PENDING"; // Trạng thái chi tiết (:42)
    public string? Remark { get; set; }                 // Ghi chú (:43)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:44)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:45)
    public string? ProductImagePath { get; set; }       // Đường dẫn ảnh mẫu tem (:47)

    // 7 cột ghép thông tin xác thực từ Template_Ord_OrderTemp.cshtml (:69-105)
    public string? PrintTempCode { get; set; }          // Mã mẫu tem liên kết
    public string? FlagTTXT { get; set; } = "0";        // Cờ ghép thông tin xác thực 1/0
    public string? ProductCodeEtem { get; set; }        // Mã sản phẩm eTem
    public string? ProductionLotNo { get; set; }        // Lô sản xuất
    public string? ProductionDate { get; set; }         // Ngày sản xuất
    public string? ShiftInCode { get; set; }            // Ca sản xuất
    public string? KCS { get; set; }                    // Nhân viên KCS
}

// ── Wave 7 (7/12): Phiếu thanh toán đơn hàng đặt tem (Pmt_PaymentOrder.cs — 50 cột nguồn) ──
public class PmtPaymentOrder : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string PmtOrdNoSys { get; set; } = "";       // Số phiếu thanh toán hệ thống (:11)
    public string? NetworkID { get; set; }              // NetworkID (:12)
    public string? OrgID { get; set; }                  // OrgID (:13)
    public string? CustomerCodeSysUser { get; set; }    // Mã hệ thống khách hàng (:14)
    public string? CustomerCodeUser { get; set; }       // Mã khách hàng (:15)
    public string? CustomerNameUser { get; set; }       // Tên khách hàng (:16)
    public string? PmtOrdType { get; set; }             // Loại phiếu thanh toán (:17)
    public string? PmtOrdNoPayGate { get; set; }        // Mã giao dịch cổng thanh toán (:18)
    public string? PmtPayGateOSCode { get; set; }       // Mã đối tác cổng thanh toán (:19)
    public string? PmtMethodType { get; set; } = "TTSAU"; // Phương thức: TTSAU / BANK (:20)
    public string OrderNoSys { get; set; } = "";        // Số đơn hàng hệ thống (:21)
    public string? OrderNo { get; set; }                // Số đơn hàng hiển thị (:22)
    public string? OrderSysType { get; set; } = "ORDERTEMP"; // Loại đơn hàng (:23)
    public string? UserCodeOwner { get; set; }          // Chủ sở hữu (:24)
    public decimal PmtVal { get; set; }                 // Số tiền thanh toán (:25)
    public string? CurrencyCode { get; set; } = "VND";  // Loại tiền tệ (:26)
    public decimal ExchangeRate { get; set; } = 1;      // Tỷ giá (:27)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC (:28)
    public string? CreateBy { get; set; }               // Người tạo (:29)
    public string? CreateByCustomerCodeSys { get; set; } // Mã hệ thống KH tạo (:30)
    public string? CreateByCustomerCode { get; set; }   // Mã KH tạo (:31)
    public string? CreateByCustomerName { get; set; }   // Tên KH tạo (:32)
    public string? LUDTimeUTC { get; set; }             // Thời gian cập nhật cuối UTC (:33)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:34)
    public string? LUByCustomerCodeSys { get; set; }    // Mã hệ thống KH sửa cuối (:35)
    public string? LUByCustomerCode { get; set; }       // Mã KH sửa cuối (:36)
    public string? LUByCustomerName { get; set; }       // Tên KH sửa cuối (:37)
    public string? ProcessDTimeUTC { get; set; }        // Thời gian xử lý UTC (:38)
    public string? ProcessBy { get; set; }              // Người xử lý (:39)
    public string? ProcessByCustomerCodeSys { get; set; } // Mã hệ thống KH xử lý (:40)
    public string? ProcessByCustomerCode { get; set; }  // Mã KH xử lý (:41)
    public string? ProcessByCustomerName { get; set; }  // Tên KH xử lý (:42)
    public string? ApprDTimeUTC { get; set; }           // Thời gian duyệt UTC (:43)
    public string? ApprBy { get; set; }                 // Người duyệt (:44)
    public string? ApprByCustomerCodeSys { get; set; }  // Mã hệ thống KH duyệt (:45)
    public string? ApprByCustomerCode { get; set; }     // Mã KH duyệt (:46)
    public string? ApprByCustomerName { get; set; }     // Tên KH duyệt (:47)
    public string? CancelDTimeUTC { get; set; }         // Thời gian hủy UTC (:48)
    public string? CancelBy { get; set; }               // Người hủy (:49)
    public string? CancelByCustomerCodeSys { get; set; } // Mã hệ thống KH hủy (:50)
    public string? CancelByCustomerCode { get; set; }   // Mã KH hủy (:51)
    public string? CancelByCustomerName { get; set; }   // Tên KH hủy (:52)
    public string? PmtStatus { get; set; } = "PENDING"; // Trạng thái thanh toán (:53)
    public string? Remark { get; set; }                 // Ghi chú (:54)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:55)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:56)
    public string? mc_CustomerCodeSys { get; set; }     // Mã hệ thống KH join (:59)
    public string? mc_CustomerCode { get; set; }        // Mã KH join (:60)
    public string? mc_CustomerName { get; set; }        // Tên KH join (:61)
    public string? mc_MST { get; set; }                 // MST KH join (:62)
}

// ── Wave 7 (12/12): Danh sách Serial / Barcode phiếu nhập kho thành phẩm (InvF_InventoryInFGInstSerial.cs — 6 cột nguồn + 3 cột ngữ cảnh) ──
public class InvFInventoryInFGInstSerial : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvInFGNo { get; set; } = "";      // Số phiếu nhập kho thành phẩm (:11)
    public string PartCode { get; set; } = "";          // Mã sản phẩm (:13)
    public string SerialNo { get; set; } = "";          // Mã Serial / Barcode (:15)
    public string? IF_InvInFGISStatus { get; set; } = "PENDING"; // Trạng thái serial (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:21)
    public string? OrgID { get; set; }                  // OrgID
    public string? NetworkID { get; set; }              // NetworkID
    public string? mp_PartName { get; set; }            // Tên sản phẩm hiển thị
}

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 8 (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── Wave 8 (4/12 & 8/12): Thành phần BOM / Combo (Prd_BOM.cs — 15 cột nguồn) ──
public class PrdBom : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa thành phần (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? OrgIDParent { get; set; }            // Mã tổ chức hàng cha (:14)
    public string ProductCodeParent { get; set; } = ""; // Mã hàng hóa cha / Combo (:15)
    public decimal Qty { get; set; } = 1;               // Số lượng thành phần trong 1 Combo (:16)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
    public string? mp_ProductCode { get; set; }         // Mã hàng hóa join (:21)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa join (:23)
    public decimal mp_UPBuy { get; set; }               // Giá mua join (:25)
    public decimal mp_UPSell { get; set; }              // Giá bán join (:27)
    public string? mp_ProductCodeUser { get; set; }     // Mã hàng hóa người dùng (:29)
    public string? mp_UnitCode { get; set; }            // Đơn vị tính (:32)
}

// ── Wave 8 (3/12): Đơn hàng đặt hàng đại lý (BindDataOrd_Ord_OrderPO.cshtml — 18 cột) ──
public class OrdOrdOrderPO : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string OrderPONo { get; set; } = "";         // Số đơn hàng PO (:130, :148)
    public string? NetworkID { get; set; }              // Mã mạng lưới
    public string? OrgID { get; set; }                  // Mã tổ chức
    public string? AreaCode { get; set; }               // Mã vùng thị trường
    public string? AreaName { get; set; }               // Tên vùng thị trường (:146)
    public string? DealerCode { get; set; }             // Mã đại lý
    public string? mdls_DealerSubName { get; set; }     // Tên đại lý hiển thị (:147)
    public decimal TotalValOrdActual { get; set; }      // Tổng tiền đơn hàng (:84, :149)
    public decimal TotalValDiscountActual { get; set; } // Tiền chiết khấu (:89, :150)
    public decimal TotalPriceAfterDiscount { get; set; } // Thành tiền sau CK (:99, :152)
    public decimal TotalValPaid { get; set; }           // Thành tiền đã trả (:94, :154)
    public decimal TotalValRemain { get; set; }         // Thành tiền còn lại (:104, :157)
    public string? OrdStatus { get; set; } = "PENDING"; // Trạng thái: PENDING / APPROVE / DELIVERY / FINISH / CANCEL (:161-180)
    public string? CreateDTimeUTC { get; set; }         // Thời gian tạo UTC
    public string? CreateBy { get; set; }               // Người tạo
    public string? ApprDTimeUTC { get; set; }           // Thời gian duyệt UTC
    public string? ApprBy { get; set; }                 // Người duyệt
    public string? CancelDTimeUTC { get; set; }         // Thời gian hủy UTC
    public string? CancelBy { get; set; }               // Người hủy
    public string? Remark { get; set; }                 // Ghi chú
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC
    public string? LogLUBy { get; set; }                // Người sửa cuối
}

// ── Wave 8 (11/12): Danh mục loại xuất kho (Mst_InvOutType.cs — 8 cột nguồn) ──
public class MstInvOutType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string InvOutType { get; set; } = "";        // Mã loại xuất kho (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string InvOutTypeName { get; set; } = "";    // Tên loại xuất kho (:14)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:15)
    public string? FlagStatistic { get; set; } = "1";   // Cờ thống kê 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── Wave 8 (6/12): Danh mục địa điểm toàn cầu GLN (Mst_GLN.cs — 10 cột nguồn) ──
public class MstGln : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string GLNCode { get; set; } = "";           // Mã địa điểm GLN (:11)
    public string GLNName { get; set; } = "";           // Tên địa điểm GLN (:12)
    public string? GPSLat { get; set; }                 // Vĩ độ GPS (:13)
    public string? GPSLong { get; set; }                // Kinh độ GPS (:14)
    public string? OrgID { get; set; }                  // Mã tổ chức (:15)
    public string? Remark { get; set; }                 // Ghi chú (:16)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
    public string? ELTSGLNId { get; set; }              // Mã ElasticSearch (:20)
    public string? FunctionActionType { get; set; }     // Loại thao tác (:22)
}

// ── Wave 8 (6/12): Cấu hình mapping CTE - KDE (CTE_KDE.cs — 14 cột nguồn) ──
public class CteKde : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string CTECode { get; set; } = "";           // Mã sự kiện CTE (:11)
    public string KDECode { get; set; } = "";           // Mã thành phần KDE (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? TplNWType { get; set; }              // Loại tổ chức (:15)
    public string? FlagOSOrgView { get; set; } = "1";   // Cho phép user ngoài org xem 1/0 (:16)
    public string? FlagKey { get; set; } = "0";         // Cờ trường khóa bắt buộc 1/0 (:17)
    public string? LogLUDTime { get; set; }             // Thời gian cập nhật cuối (:19)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:20)
    public string? ELTSCTEKDEId { get; set; }           // Mã ElasticSearch (:21)
    public string? FunctionActionType { get; set; }     // Loại thao tác (:23)
    public string? KDEDesc { get; set; }                // Mô tả KDE join (:25)
    public string? mkde_DataType { get; set; }          // Kiểu dữ liệu KDE join (:26)
    public string? mkde_RefNoList { get; set; }         // RefNoList KDE join (:27)
    public string? mkde_FlagList { get; set; }          // FlagList KDE join (:28)
}

// ── Wave 8 (6/12): Sự kiện truy xuất nguồn gốc (Event_Event.cs — 29 cột nguồn) ──
public class EventEvent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string EventNo { get; set; } = "";           // Mã sự kiện (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức (:13)
    public string CTECode { get; set; } = "";           // Mã loại sự kiện CTE (:14)
    public string? TplVECode { get; set; }              // Mã mẫu hiển thị (:15)
    public string? TplVEDetail { get; set; }            // Chi tiết mẫu hiển thị (:16)
    public string? UIStyleCode { get; set; } = "0";     // Mã giao diện (:17)
    public string? GLNOrgCode { get; set; }             // Mã địa điểm GLN (:18)
    public string? GLNOrgName { get; set; }             // Tên địa điểm GLN (:19)
    public string? GPSLat { get; set; }                 // Vĩ độ GPS (:20)
    public string? GPSLong { get; set; }                // Kinh độ GPS (:21)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:22)
    public string? CreateBy { get; set; }               // Người tạo (:23)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:24)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:25)
    public string? EventStatus { get; set; } = "1";     // Trạng thái sự kiện 1/0 (:26)
    public string? Remark { get; set; }                 // Mô tả / Ghi chú (:27)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:28)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:29)
    public string? ELTSEventId { get; set; }            // Mã ElasticSearch Event (:30)
    public string? ELTSElementId { get; set; }          // Mã ElasticSearch Element (:31)
    public string? FunctionActionType { get; set; }     // Loại thao tác (:33)
    public string? KDEDesc { get; set; }                // Mô tả KDE (:37)
    public string? CTEDesc { get; set; }                // Mô tả CTE join (:38)
    public string? OrgName { get; set; }                // Tên tổ chức (:39)
    public string? NetworkName { get; set; }            // Tên mạng lưới (:40)
    public string? mtpve_TplVEDesc { get; set; }        // Mô tả TplVE (:41)
    public string? mtpve_TplVEDetail { get; set; }      // Chi tiết TplVE (:42)
    public string? BlockChainKeyEventIdCurr { get; set; } // Khóa Blockchain hiện tại (:43)
    public string? BlockChainKeyEventIdInit { get; set; } // Khóa Blockchain khởi tạo (:44)
}

// ── Wave 8 (6/12): Chi tiết giá trị KDE của sự kiện (Event_EventSpec.cs — 19 cột nguồn) ──
public class EventEventSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string EventNo { get; set; } = "";           // Mã sự kiện (:11)
    public string CTECode { get; set; } = "";           // Mã loại sự kiện CTE (:12)
    public string KDECode { get; set; } = "";           // Mã thành phần KDE (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? KDEValue { get; set; }               // Giá trị KDE (:15)
    public string? KDEValueKeys { get; set; }           // Khóa giá trị MASTER (:16)
    public string? EventStatusSpec { get; set; } = "1"; // Trạng thái chi tiết 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời gian cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:20)
    public string? ELTSEventId { get; set; }            // Mã ElasticSearch Event (:22)
    public string? ELTSEventSpecId { get; set; }        // Mã ElasticSearch EventSpec (:23)
    public string? KDEDesc { get; set; }                // Mô tả KDE (:25)
    public string? FlagOSOrgView { get; set; }          // Cờ xem ngoài org (:26)
    public string? FlagQuery { get; set; }              // Cờ truy vấn (:28)
    public string? mkde_DataType { get; set; }          // Kiểu dữ liệu KDE (:29)
    public string? mkde_RefNoList { get; set; }         // Danh sách tham chiếu (:30)
    public string? mkde_FlagList { get; set; }          // Cờ danh sách (:31)
    public string? ctekde_FlagKey { get; set; }         // Cờ trường khóa (:32)
}

// ── Wave 9 (2/12): Đợt import tem lỗi (DVP_Inv_StampUserImportErr.cs — 8 cột nguồn + Remark) ──
public class DvpInvStampUserImportErr : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_SUIENo { get; set; } = "";         // Mã đợt sản xuất / phiếu import lỗi (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string? ImportDTime { get; set; }            // Ngày giờ tạo / import (:14)
    public int Qty { get; set; }                        // Số lượng tem lỗi (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:16)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
    public string? Remark { get; set; }                 // Mô tả đợt import lỗi (ImportErrorData.cshtml:83)
}

// ── Wave 9 (2/12): Chi tiết tem lỗi import (DVP_Inv_StampUserImportErrDtl.cs — 8 cột nguồn) ──
public class DvpInvStampUserImportErrDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_SUIENo { get; set; } = "";         // Mã đợt sản xuất (:11)
    public string IDNo_User { get; set; } = "";         // Mã định danh tem rút gọn (:12)
    public string IDNo_UserRemark { get; set; } = "";   // Nội dung tem đầy đủ (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:16)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── Wave 9 (4/12): Tồn kho theo Lô (Inv_InventoryBalanceLot.cs — 16 cột nguồn) ──
public class InvInventoryBalanceLot : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string InvCode { get; set; } = "";           // Mã kho / vị trí (:13)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:15)
    public string ProductLotNo { get; set; } = "";      // Số lô (:17)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:19)
    public decimal QtyTotalOK { get; set; }             // Tổng tồn đạt (:21)
    public decimal QtyBlockOK { get; set; }             // Tồn đạt giữ chỗ (:23)
    public decimal QtyAvailOK { get; set; }             // Tồn đạt khả dụng (:25)
    public decimal QtyTotalNG { get; set; }             // Tổng tồn lỗi (:27)
    public decimal QtyBlockNG { get; set; }             // Tồn lỗi giữ chỗ (:29)
    public decimal QtyAvailNG { get; set; }             // Tồn lỗi khả dụng (:31)
    public string? ProductionDate { get; set; }         // Ngày sản xuất (:33)
    public string? ExpiredDate { get; set; }            // Ngày hết hạn (:35)
    public decimal? ValDateExpired { get; set; }        // Số ngày còn hạn (:37)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:39)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:41)
}

// ── Wave 9 (4/12 & 5/12): Chi tiết xuất kho theo Lô (InvF_InventoryOutInstLot.cs — 14 cột nguồn) ──
public class InvFInventoryOutInstLot : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất (:11)
    public string InvCodeOutActual { get; set; } = "";  // Mã kho xuất thực tế (:13)
    public string? ProductCodeRoot { get; set; }        // Hàng hóa gốc (:15)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:17)
    public string ProductLotNo { get; set; } = "";      // Số LOT (:19)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:21)
    public decimal Qty { get; set; }                    // Số lượng xuất (:23)
    public string? ExpiredDate { get; set; }            // Ngày hết hạn (:25)
    public string? ProductionDate { get; set; }         // Ngày sản xuất (:27)
    public string? IF_InvOutILStatus { get; set; } = "PENDING"; // Trạng thái (:29)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:31)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:33)
    public decimal QtyInv { get; set; }                 // SL tồn kho đã quy đổi (:36)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi (:38)
}

// ── Wave 9 (5/12): Chi tiết xuất kho theo Serial (InvF_InventoryOutInstSerial.cs — 10 cột nguồn) ──
public class InvFInventoryOutInstSerial : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất (:11)
    public string InvCodeOutActual { get; set; } = "";  // Mã kho xuất thực tế (:13)
    public string? ProductCodeRoot { get; set; }        // Mã hàng hóa gốc (:15)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:17)
    public string SerialNo { get; set; } = "";          // Số Serial (:19)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:21)
    public string? ProductLotNo { get; set; }           // Số LOT (:23)
    public string? IF_InvOutISStatus { get; set; } = "PENDING"; // Trạng thái (:25)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:27)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:29)
}

// ── Wave 9 (5/12): Bảng Cover xuất chéo (InvF_InventoryOutCover.cs — 26 cột nguồn) ──
public class InvFInventoryOutCover : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất (:12)
    public string? InvCodeOutActual { get; set; }       // Mã kho xuất thực tế (:14)
    public string ProductCodeRoot { get; set; } = "";   // Mã sản phẩm gốc (:16)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:18)
    public decimal Qty { get; set; }                    // Số lượng ban đầu (:20)
    public decimal UPOut { get; set; }                  // Đơn giá xuất / Giá bán (:22)
    public decimal UPOutDesc { get; set; }              // Giảm giá đơn vị (:24)
    public decimal ValOut { get; set; }                 // Tổng tiền hàng detail (:26)
    public decimal ValOutDesc { get; set; }             // Tổng tiền giảm detail (:28)
    public decimal ValOutAfterDesc { get; set; }        // Thành tiền detail (:30)
    public string? UnitCode { get; set; }               // Đơn vị tính (:32)
    public string? IF_InvOutStatusDtl { get; set; } = "PENDING"; // Trạng thái phiếu xuất (:34)
    public string? Remark { get; set; }                 // Ghi chú (:36)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:38)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:40)
    public string? FlagLot { get; set; } = "0";         // Cờ LOT (:44)
    public string? FlagSerial { get; set; } = "0";      // Cờ Serial (:47)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi (:50)
    public string? ProductType { get; set; }            // Loại hàng hóa: PRODUCT / COMBO (:53)
    public string? mp_root_ProductCodeBase { get; set; } // Mã hàng hóa cơ bản gốc (:56)
    public string? mp_root_ProductName { get; set; }    // Tên hàng hóa gốc (:59)
    public string? mp_root_ProductCodeUser { get; set; } // Mã hàng hóa người dùng gốc (:62)
    public string? ListInvCodeOutActual { get; set; }   // Danh sách mã kho xuất (:65)
    public string? ListInvNameOutActual { get; set; }   // Danh sách tên kho xuất (:68)
    public decimal QtyInv { get; set; }                 // Số lượng tồn (:71)
    public decimal QtyTotolOK { get; set; }             // Tồn kho khả dụng (:77)
    public decimal QtyOut { get; set; }                 // Số lượng xuất chéo (TemplateExportCross.cshtml)
    public decimal QtyRemain { get; set; }              // Số lượng còn lại = Qty - QtyOut
}

// ── Wave 9 (6/12): Mapping Khách hàng - Vùng thị trường (Map_CustomerAndArea.cs — 10 cột nguồn) ──
public class MapCustomerAndArea : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string CustomerCodeSys { get; set; } = "";   // Mã khách hàng hệ thống (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string MarketAreaCode { get; set; } = "";    // Mã vùng thị trường (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? Remark { get; set; }                 // Ghi chú (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
    public string? mma_MarketAreaCode { get; set; }     // Mã vùng join (:19)
    public string? mma_MarketAreaName { get; set; }     // Tên vùng thị trường join (:20)
}

// ── Wave 9 (7/12): Thuộc tính sản phẩm (Prd_Attribute.cs — 8 cột nguồn) ──
public class PrdAttribute : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:12)
    public string AttributeCode { get; set; } = "";     // Mã thuộc tính (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? AttributeValue { get; set; }         // Giá trị thuộc tính (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── Wave 9 (8/12): Chương trình tích điểm (Mst_LoyaltyProgram.cs — 17 cột nguồn) ──
public class MstLoyaltyProgram : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string ProgramNo { get; set; } = "";         // Mã chương trình người dùng (:14)
    public string ProgramName { get; set; } = "";       // Tên chương trình (:15)
    public string? EffDateProgramStart { get; set; }    // Ngày bắt đầu chương trình (:16)
    public string? EffDateProgramEnd { get; set; }      // Ngày kết thúc chương trình (:17)
    public string? EffDatePointStart { get; set; }      // Ngày bắt đầu sử dụng điểm (:18)
    public string? EffDatePointEnd { get; set; }        // Ngày kết thúc sử dụng điểm (:19)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:20)
    public string? CreateBy { get; set; }               // Người tạo (:21)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:22)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:24)
    public string? Remark { get; set; }                 // Ghi chú (:25)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:26)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:27)
}

// ── Wave 9 (8/12): Chi tiết sản phẩm chương trình tích điểm (Mst_LoyaltyProgramDtl.cs — 15 cột nguồn) ──
public class MstLoyaltyProgramDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID_PDG { get; set; }              // OrgID nhóm sản phẩm (:13)
    public string? ProductGrpCode { get; set; }         // Mã nhóm sản phẩm (:14)
    public string? OrgID_PD { get; set; }               // OrgID sản phẩm (:15)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:16)
    public decimal ValPoint { get; set; }               // Điểm tích lũy (:17)
    public decimal? ValeTEMCoin { get; set; }           // Giá trị eTEM Coin (:18)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:19)
    public string? Remark { get; set; }                 // Ghi chú (:20)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:22)
    public string? md_ProductName { get; set; }         // Tên sản phẩm join (:25)
    public string? md_ProductCodeUser { get; set; }     // Mã sản phẩm ND join (:28)
    public string? ProductCodeUser { get; set; }        // Mã sản phẩm ND (:29)
    public string? ProductName { get; set; }            // Tên sản phẩm (:30)
}

// ── Wave 9 (9/12): Danh mục Khu vực (Mst_Area.cs — 13 cột nguồn) ──
public class MstArea : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string AreaCode { get; set; } = "";          // Mã khu vực (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? AreaCodeUser { get; set; }           // Mã khu vực người dùng (:14)
    public string? AreaCodeParent { get; set; }         // Mã khu vực cha (:15)
    public string? AreaBUCode { get; set; }             // Mã đơn vị khu vực (:16)
    public string? AreaBUPattern { get; set; }          // Pattern phân cấp khu vực (:17)
    public int AreaLevel { get; set; } = 1;             // Cấp bậc khu vực (:18)
    public string AreaName { get; set; } = "";          // Tên khu vực (:19)
    public string? AreaDesc { get; set; }               // Mô tả khu vực (:20)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:22)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:23)
}

// ── Wave 9 (9/12): Khách hàng thuộc Khu vực (Mst_CustomerInArea.cs — 8 cột nguồn) ──
public class MstCustomerInArea : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string CustomerCodeSys { get; set; } = "";   // Mã khách hàng hệ thống (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string AreaCode { get; set; } = "";          // Mã khu vực (:13)
    public string? ma_AreaName { get; set; }            // Tên khu vực join (:14)
    public string? ma_AreaCodeParent { get; set; }      // Mã khu vực cha join (:15)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── Wave 9 (11/12): Danh mục Nhóm khách hàng (Mst_CustomerGroup.cs — 12 cột nguồn) ──
public class MstCustomerGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string CustomerGrpCode { get; set; } = "";   // Mã nhóm khách hàng (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? CustomerGrpCodeParent { get; set; }  // Mã nhóm khách hàng cha (:14)
    public string? CustomerGrpBUCode { get; set; }      // Mã đơn vị nhóm KH (:15)
    public string? CustomerGrpBUPattern { get; set; }   // Pattern phân cấp nhóm KH (:16)
    public int CustomerGrpLevel { get; set; } = 1;      // Cấp bậc nhóm KH (:17)
    public string CustomerGrpName { get; set; } = "";   // Tên nhóm khách hàng (:18)
    public string? CustomerGrpDesc { get; set; }        // Mô tả nhóm khách hàng (:19)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:20)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:22)
}

// ── Wave 9 (12/12): Danh mục Nguồn khách hàng (Mst_CustomerSource.cs — 12 cột nguồn) ──
public class MstCustomerSource : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string CustomerSourceCode { get; set; } = ""; // Mã nguồn khách hàng (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? CustomerSourceCodeParent { get; set; } // Mã nguồn khách hàng cha (:14)
    public string? CustomerSourceBUCode { get; set; }   // Mã đơn vị nguồn KH (:15)
    public string? CustomerSourceBUPattern { get; set; } // Pattern phân cấp nguồn KH (:16)
    public int CustomerSourceLevel { get; set; } = 1;   // Cấp bậc nguồn KH (:17)
    public string CustomerSourceName { get; set; } = ""; // Tên nguồn khách hàng (:18)
    public string? CustomerSourceDesc { get; set; }     // Mô tả nguồn khách hàng (:19)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:20)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:22)
}

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 10 (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21 — A→Z)
// ═════════════════════════════════════════════════════════════════════════════

// ── Wave 10 (1/12): Đợt import & mapping dữ liệu tem Uzbekistan (DVP_Inv_StampUser.cs — 7 cột nguồn) ──
public class DvpInvStampUser : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_SUINo { get; set; } = "";          // Mã đợt sản xuất / import tem (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string? ImportDTime { get; set; }            // Thời gian import (:14)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:15)
    public string? LogLUDTime { get; set; }             // Thời gian cập nhật cuối (:16)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:17)
    public string? Remark { get; set; }                 // Mô tả đợt mapping (MappingInfoData.cshtml:75)
}

// ── Wave 10 (1/12): Chi tiết dòng tem mapping Uzbekistan (DVP_Inv_StampUserDtl.cs — 9 cột nguồn) ──
public class DvpInvStampUserDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_SUINo { get; set; } = "";          // Mã đợt sản xuất liên kết (:11)
    public string IDNo_User { get; set; } = "";         // Mã rút gọn ID tem (:12)
    public string IDNo_UserRemark { get; set; } = "";   // Nội dung đầy đủ tem import (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:14)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:15)
    public string? ImportDTime { get; set; }            // Thời gian import (:16)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:17)
    public string? LogLUDTime { get; set; }             // Thời gian cập nhật cuối (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
}

// ── Wave 10 (3/12): Tổng hợp nhu cầu sản phẩm theo đơn hàng xuất kho (Rpt_OrderSummary_TotalProductForInv.cs — 19 cột nguồn) ──
public class RptOrderSummaryTotalProductForInv : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string OrderNoSys { get; set; } = "";        // Số đơn hàng hệ thống (:11)
    public string? OrderNo { get; set; }                // Số đơn hàng hiển thị (:12)
    public string? OrderType { get; set; }              // Loại đơn hàng (:13)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:14)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:15)
    public decimal QtyInvOutAvail { get; set; }         // Số lượng còn có thể xuất (:16)
    public string? CustomerCodeSys { get; set; }        // Mã hệ thống khách hàng (:17)
    public decimal QtyAppr { get; set; }                // Số lượng đã duyệt từ đơn hàng (:18)
    public string? ProductCodeUser { get; set; }        // Mã hàng hóa người dùng (:21)
    public string? ProductName { get; set; }            // Tên hàng hóa (:22)
    public string? ProductCodeBase { get; set; }        // Mã hàng hóa gốc quy đổi (:23)
    public string? ProductCodeRoot { get; set; }        // Mã hàng hóa gốc (:24)
    public string? FlagLo { get; set; } = "0";          // Cờ quản lý lô 1/0 (:25)
    public string? FlagCombo { get; set; } = "0";       // Cờ combo 1/0 (:26)
    public string? FlagSerial { get; set; } = "0";      // Cờ quản lý serial 1/0 (:27)
    public string? UnitCode { get; set; }               // Đơn vị tính (:28)
    public decimal UPSell { get; set; }                 // Giá bán (:29)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi đơn vị (:30)
    public decimal QtyTotalOK { get; set; }             // Tồn kho khả dụng OK (:31)
}

// ── Wave 10 (4/12): Tệp đính kèm hồ sơ phiếu xuất kho (InvF_InventoryOutAttachFile.cs — 11 cột nguồn) ──
public class InvFInventoryOutAttachFile : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public int Idx { get; set; }                        // Số thứ tự tệp đính kèm (:11)
    public string IF_InvOutNo { get; set; } = "";       // Số phiếu xuất kho (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? AttachFilePath { get; set; }         // Đường dẫn lưu tệp (:14)
    public string? AttachFileSpec { get; set; }         // Nội dung/đặc tả tệp (:15)
    public string? FlagIsFilePath { get; set; } = "1";  // Cờ dùng đường dẫn (1) hay base64/upload (0) (:16)
    public string AttachFileName { get; set; } = "";    // Tên tệp đính kèm (:17)
    public string? AttachFileDesc { get; set; }         // Mô tả tệp đính kèm (:18)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:20)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:21)
}

// ── Wave 10 (5/12): Danh mục Vùng thị trường (Mst_MarketArea.cs — 9 cột nguồn) ──
public class MstMarketArea : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string MarketAreaCode { get; set; } = "";    // Mã vùng thị trường (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string MarketAreaName { get; set; } = "";    // Tên vùng thị trường (:14)
    public string? MarketAreaType { get; set; }         // Loại vùng thị trường (:15)
    public string? MarketAreaDesc { get; set; }         // Mô tả vùng thị trường (:16)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
}

// ── Wave 10 (7/12): Danh mục Tỉnh/Thành phố (Mst_Province.cs — 5 cột nguồn) ──
public class MstProvince : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string ProvinceCode { get; set; } = "";      // Mã tỉnh/thành phố (:11)
    public string ProvinceName { get; set; } = "";      // Tên tỉnh/thành phố (:13)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:15)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
}

// ── Wave 10 (6/12 phụ trợ): Danh mục Quận/Huyện (Mst_District.cs — 6 cột nguồn) ──
public class MstDistrict : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string DistrictCode { get; set; } = "";      // Mã quận/huyện (:11)
    public string ProvinceCode { get; set; } = "";      // Mã tỉnh/thành phố (:13)
    public string DistrictName { get; set; } = "";      // Tên quận/huyện (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:21)
}

// ── Wave 10 (6/12): Danh mục Phường/Xã (Mst_Ward.cs — 8 cột nguồn) ──
public class MstWard : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string WardCode { get; set; } = "";          // Mã phường/xã (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string ProvinceCode { get; set; } = "";      // Mã tỉnh/thành phố (:13)
    public string DistrictCode { get; set; } = "";      // Mã quận/huyện (:14)
    public string WardName { get; set; } = "";          // Tên phường/xã (:15)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── Wave 10 (10/12) + Turbo-B W1: Trường động thông tin khách hàng (Customer_DynamicField.cs) ──
public class CustomerDynamicField : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string Code { get; set; } = "";              // Mã trường động ParamType (:61)
    public string Title { get; set; } = "";             // Tiêu đề hiển thị ParamType (:62)
    public int DataType { get; set; } = 1;              // Kiểu dữ liệu: 1=String, 2=Int, 3=Double, 4=Bool, 5=DateTime, 6=Date (:63)
    public int ControlType { get; set; } = 1;           // Kiểu control: 0=Default, 1=TextBox, 3=Select (:64)
    public string? DefaultValue { get; set; }           // Giá trị mặc định (:65)
    public string? Detail { get; set; } = "[]";         // JSON danh sách CustomerDynamicFieldParamType (:16)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:34)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:35)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:36)
}

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 11 (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21 — A→M)
// ═════════════════════════════════════════════════════════════════════════════

// ── Wave 11 (2/12): Kho số bí mật tem xác thực (Inv_InventorySecret.cs — 12 cột nguồn) ──
public class InvInventorySecret : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string SerialNo { get; set; } = "";          // Số Serial tem (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string? MST { get; set; }                    // Mã số thuế đơn vị (:15)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:17)
    public string? GenTimesNo { get; set; }             // Mã đợt sinh tem (:19)
    public string? SecretNo { get; set; }               // Mã bí mật / PIN xác thực (:21)
    public string? QR_SerialNo { get; set; }            // Chuỗi QR đầy đủ Serial (:23)
    public string? FlagMap { get; set; } = "0";         // Cờ đã ghép đơn vị/SP 1/0 (:25)
    public string? FlagUsed { get; set; } = "0";        // Cờ đã sử dụng cấp số 1/0 (:27)
    public string? Remark { get; set; }                 // Ghi chú (:29)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:31)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:33)
}

// ── Wave 11 (3/12 & 4/12): Chi tiết Lô nhập kho (InvF_InventoryInInstLot.cs — 20 cột nguồn) ──
public class InvFInventoryInInstLot : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string IF_InvInNo { get; set; } = "";        // Mã phiếu nhập kho (:11)
    public string InvCodeInActual { get; set; } = "";   // Mã kho nhập thực tế (:12)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:13)
    public string ProductLotNo { get; set; } = "";      // Số LOT nhập (:14)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public decimal Qty { get; set; }                    // Số lượng nhập lô (:16)
    public string? ProductionDate { get; set; }         // Ngày sản xuất (:17)
    public string? ExpiredDate { get; set; }            // Ngày hết hạn (:18)
    public string? ValDateExpired { get; set; }         // Thời gian hết hạn (:19)
    public string? Remark { get; set; }                 // Ghi chú (:20)
    public string? IF_InvInILStatus { get; set; } = "PENDING"; // Trạng thái chi tiết lô (:21)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:22)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:23)
    public string? mp_ProductCode { get; set; }         // Mã SP join (:24)
    public string? mp_ProductName { get; set; }         // Tên SP join (:25)
    public string? mp_ProductCodeUser { get; set; }     // Mã SP người dùng join (:26)
    public string? mp_ProductCodeBase { get; set; }     // Mã SP cơ bản join (:27)
    public string? mp_FlagLot { get; set; } = "1";      // Cờ quản lý Lô (:28)
    public string? mp_FlagSerial { get; set; } = "0";   // Cờ quản lý Serial (:29)
    public decimal mp_ValConvert { get; set; } = 1;     // Giá trị quy đổi (:30)
}

// ── Wave 11 (9/12): Danh mục Loại giấy tờ tùy thân (Mst_GovIDType.cs — 7 cột nguồn) ──
public class MstGovIDType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string GovIDType { get; set; } = "";         // Mã loại giấy tờ (CCCD/CMND/HC) (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string GovIDTypeName { get; set; } = "";     // Tên loại giấy tờ (:15)
    public string? Remark { get; set; }                 // Ghi chú (:17)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:23)
}

// ── Wave 11 (11/12): Danh mục Kiểu dữ liệu KDE (Mst_DataType.cs — 6 cột nguồn) ──
public class MstDataType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string DataType { get; set; } = "";          // Mã kiểu dữ liệu: STRING/NUMBER/DATE/DATETIME/SELECTLIST/MASTER (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string DataTypeDesc { get; set; } = "";      // Mô tả kiểu dữ liệu (:13)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:14)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:15)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:16)
}

// ── Wave 11 (11/12): Danh mục Bảng tham chiếu MasterData KDE (Mst_MasterData.cs — 6 cột nguồn) ──
public class MstMasterData : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string MDCode { get; set; } = "";            // Mã bảng MasterData (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string TableName { get; set; } = "";         // Tên bảng hiển thị (:13)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:14)
    public string? LogLUDTime { get; set; }             // Thời điểm cập nhật cuối (:15)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:16)
}

// ── Wave 11 (12/12): Danh mục Template hiển thị sự kiện truy xuất (Mst_TplViewEvent.cs — 17 cột nguồn) ──
public class MstTplViewEvent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ

    public string TplVECode { get; set; } = "";         // Mã template hiển thị sự kiện (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string TplVEDesc { get; set; } = "";         // Mô tả template (:13)
    public string? CTECode { get; set; }                // Mã CTE liên kết (tùy chọn) (:14)
    public string TplVEDetail { get; set; } = "";       // Nội dung HTML/JSON chi tiết template (:15)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:16)
    public string? CreateBy { get; set; }               // Người tạo (:17)
    public string? LUDTimeUTC { get; set; }             // Thời điểm sửa cuối UTC (:18)
    public string? LUBy { get; set; }                   // Người sửa cuối (:19)
    public string? Remark { get; set; }                 // Ghi chú (:20)
    public string? FlagActive { get; set; } = "1";      // Cờ hiệu lực 1/0 (:21)
    public string? FlagBG { get; set; } = "0";          // Cờ Background (:23)
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:24)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:25)
    public string? ELTSTplVEId { get; set; }            // Mã đồng bộ ElasticSearch (:26)
    public string? mcte_CTEDesc { get; set; }           // Mô tả CTE join (:28)
    public string? FunctionActionType { get; set; }     // Loại thao tác chức năng (:30)
}

// ── Wave 12 (7/8): Báo cáo tổng kết về phiếu xuất kho theo kỳ (Rpt_Inv_VerifiedIDInOut_ByPeriod.cs — 9 cột nguồn + metadata) ──
public class RptInvVerifiedIDInOutByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string Factory { get; set; } = "";           // Tên xưởng sản xuất (:11)
    public string CreateDTime { get; set; } = "";       // Thời gian tạo yyyy-MM-dd HH:mm:ss (:12)
    public string RefNoSys { get; set; } = "";          // Mã phiếu xuất kho (:13)
    public string CustomerName { get; set; } = "";      // Tên đại lý / khách hàng (:14)
    public string AreaName { get; set; } = "";          // Tên vùng thị trường (:15)
    public string ProductName { get; set; } = "";       // Tên sản phẩm (:16)
    public decimal QtyInit { get; set; }                // Số lượng dự kiến (:17)
    public decimal QtyVerified { get; set; }            // Số lượng thực tế (:18)
    public decimal QtyRemain { get; set; }              // Số lượng chênh lệch (:19)
    public string UnitCode { get; set; } = "BOX";       // Đơn vị tính lọc: BOX / DONVI (RptInv_VerifiedIDInOut_ByPeriod.cshtml:38-39)
    public string? NetworkID { get; set; }              // Mã mạng lưới
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                // Người cập nhật cuối
}

// ── Wave 12 (8/8): Chi tiết tồn kho tem theo Lô & Vị trí (DVP_Inv_StampGeneralBalance.cs — 22 cột nguồn) ──
public class DvpInvStampGeneralBalance : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? NetworkID { get; set; }              // Mã mạng lưới (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string ProductCode { get; set; } = "";       // Mã loại sản phẩm (:13)
    public string InvCode { get; set; } = "";           // Mã kho (:14)
    public string InvLocalCode { get; set; } = "";      // Mã vị trí kho (:15)
    public string LotNo { get; set; } = "";             // Số Lô (:16)
    public string? CreateDTime { get; set; }            // Thời gian tạo (:17)
    public string? CreateBy { get; set; }               // Người tạo (:18)
    public string? LUDTime { get; set; }                // Thời gian cập nhật (:19)
    public string? LUBy { get; set; }                   // Người cập nhật (:20)
    public string? LogLUDTime { get; set; }             // Vết cập nhật cuối (:21)
    public string? LogLUBy { get; set; }                // Người cập nhật log (:22)
    public decimal QtyID { get; set; }                  // Số lượng tem tồn (:23)
    public string? mp_ProductCode { get; set; }         // Mã SP join (:24)
    public string? mp_ProductName { get; set; }         // Tên SP join (:25)
    public string? mp_ProductCodeBase { get; set; }     // Mã SP Base join (:26)
    public string? mp_ProductCodeUser { get; set; }     // Mã SP User join (:27)
    public string? mp_UnitCode { get; set; }            // Mã đơn vị join (:28)
    public decimal mp_ValConvert { get; set; } = 1;     // Giá trị quy đổi join (:29)
    public string? mii_InvCode { get; set; }            // Mã kho hiển thị join (:30)
    public string? mii_InvName { get; set; }            // Tên kho hiển thị join (:31)
    public string? mp_FlagSerial { get; set; } = "0";   // Cờ quản lý Serial 1/0 (:32)
}
