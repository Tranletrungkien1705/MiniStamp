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
