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

// ── Sản phẩm (mở rộng 1:1 từ Mst_Product — idn.Skycic.InBrand.Common/Models/ProductCentrer/Mst_Product.cs:11-89) ──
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

    // chống giả: đếm số lần quét + mốc
    public int ScanCount { get; set; }
    public DateTime? FirstScanAt { get; set; }
    public DateTime? LastScanAt { get; set; }

    // quay thưởng
    public bool HasSpun { get; set; }
    public string? PrizeWon { get; set; }

    public StampBatch Batch { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

// ── Nhật ký quét (truy vết) ──────────────────────────────────────────
public class ScanLog : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StampId { get; set; }
    public DateTime ScannedAt { get; set; } = DateTime.Now;
    public string? Ip { get; set; }
    public string Result { get; set; } = "";   // Genuine / Suspicious / ...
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
