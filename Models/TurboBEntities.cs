using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 1 — 10 màn hình 1:1 từ 2019.6.InBrandCloud\Dev\V21
// Tách file riêng để tránh merge conflict với master.
// ═════════════════════════════════════════════════════════════════════════════

// ── MstGovIDType, CustomerDynamicField, MstTplViewEvent, MstInventory, MstInvOutType: đã hợp nhất vào Models/Entities.cs ──

// ── 3b. Phân quyền người dùng theo kho (port 1:1 từ Mst_UserMapInventory.cs:8-16, 6 cột) ──
public class MstUserMapInventory : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:10)
    public string? NetworkID { get; set; }              // Mã mạng lưới
    public string UserCode { get; set; } = "";          // Mã người dùng (:11)
    public string InvCode { get; set; } = "";           // Mã kho được gán (:12)
    public string? Remark { get; set; }                 // Ghi chú (:13)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:14)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:15)
}

// ── 4. Nhóm cấu hình hiển thị số thập phân (port 1:1 từ Mst_ColumnConfigGroup.cs:9-20, 9 cột) ──
public class MstColumnConfigGroup : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ColumnConfigGrpCode { get; set; } = ""; // Mã nhóm cấu hình (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string ColumnGrpName { get; set; } = "";     // Tên nhóm cấu hình (:14)
    public int ColumnGrpFormat { get; set; } = 2;       // Số chữ số phần thập phân (:15)
    public string? ColumnGrpDesc { get; set; }          // Mô tả nhóm cấu hình (:16)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:18)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:19)
}

// ── 5. Danh mục loại nhập kho (port 1:1 từ Mst_InvInType.cs:9-19, 8 cột) ──
public class MstInvInType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string InvInType { get; set; } = "";         // Mã loại nhập kho (:12)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string InvInTypeName { get; set; } = "";     // Tên loại nhập kho (:14)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:15)
    public string? FlagStatistic { get; set; } = "1";   // Cờ tính thống kê 1/0 (:16)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:17)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:18)
}

// ── MstInvOutType: đã hợp nhất vào Models/Entities.cs ──

// ── 7. Danh mục loại tổ chức mẫu truy xuất (port 1:1 từ Mst_TemplateNWType.cs:9-31, 11 cột) ──
public class MstTemplateNWType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string TplNWType { get; set; } = "";         // Mã loại tổ chức VD: FRUIT, AGRO (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:13)
    public string TplNWTDesc { get; set; } = "";        // Tên / Mô tả loại tổ chức (:15)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:16)
    public string? CreateBy { get; set; }               // Người tạo (:18)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:20)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:22)
    public string? TplNWTStatus { get; set; } = "PENDING"; // Trạng thái mẫu: PENDING / APPROVE / CANCEL (:24)
    public string? Remark { get; set; }                 // Ghi chú (:26)
    public string? LogLUDTimeUTC { get; set; }          // Vết cập nhật cuối UTC (:28)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:30)
}

// ── 8a. Báo cáo tồn kho (port 1:1 từ Rpt_Inv_InventoryBalance.cs:9-60, 25 cột) ──
public class RptInvInventoryBalance : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string InvCode { get; set; } = "";           // Mã kho (:13)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa hệ thống (:15)
    public string? mp_ProductCodeBase { get; set; }     // Mã hàng hóa cơ sở (:17)
    public string? mp_ProductCodeRoot { get; set; }     // Mã hàng hóa gốc (:19)
    public string? mp_ProductCodeUser { get; set; }     // Mã hàng hóa hiển thị (:21)
    public string? mp_ProductName { get; set; }         // Tên hàng hóa TV (:23)
    public string? mp_ProductNameEN { get; set; }       // Tên hàng hóa EN (:25)
    public string? mp_FlagLot { get; set; } = "0";      // Cờ quản lý lô 1/0 (:27)
    public string? mp_FlagSerial { get; set; } = "0";   // Cờ quản lý serial 1/0 (:29)
    public string? mp_ProductType { get; set; }         // Loại hàng hóa (:31)
    public string? mp_UnitCode { get; set; }            // Đơn vị tính (:33)
    public decimal mp_ValConvert { get; set; } = 1;     // Hệ số quy đổi (:35)
    public decimal Qty { get; set; }                    // Số lượng chi tiết (:37)
    public decimal ValMixBase { get; set; }             // Giá trị quy đổi cơ sở (:39)
    public decimal ValMixBaseDesc { get; set; }         // Giảm giá cơ sở (:41)
    public decimal ValMixBaseAfterDesc { get; set; }    // Giá trị cơ sở sau giảm (:43)
    public decimal TotalValMixBase { get; set; }        // Tổng giá trị cơ sở (:45)
    public decimal TotalValMixBaseDesc { get; set; }    // Tổng giảm giá cơ sở (:47)
    public decimal TotalValMixBaseAfterDesc { get; set; } // Tổng giá trị sau giảm (:49)
    public decimal QtyTotalOK { get; set; }             // Số lượng tồn tổng OK (:51)
    public decimal QtyAvailOK { get; set; }             // Số lượng khả dụng Avail OK (:53)
    public decimal QtyBlockOK { get; set; }             // Số lượng tạm giữ Block OK (:55)
    public decimal UPInv { get; set; }                  // Đơn giá hàng tồn kho (:57)
    public decimal TotalValInv { get; set; }            // Tổng giá trị tồn kho (:59)
    public string? ReportDateUTC { get; set; }          // Ngày chốt báo cáo (yyyy-MM-dd)
}

// ── 8b. Chi tiết tồn kho theo Lô (port 1:1 từ Rpt_Inv_InventoryBalanceLot.cs:9-39, 15 cột) ──
public class RptInvInventoryBalanceLot : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string InvCode { get; set; } = "";           // Mã kho (:13)
    public string ProductLotNo { get; set; } = "";      // Mã lô sản xuất (:14)
    public string ProductCode { get; set; } = "";       // Mã hàng hóa (:16)
    public string? ProductCodeBase { get; set; }        // Mã hàng hóa cơ sở (:18)
    public string? ProductCodeRoot { get; set; }        // Mã hàng hóa gốc (:20)
    public string? ProductCodeUser { get; set; }        // Mã hàng hóa người dùng (:22)
    public string? ProductName { get; set; }            // Tên hàng hóa (:24)
    public string? ProductNameEN { get; set; }          // Tên hàng hóa EN (:26)
    public string? FlagLot { get; set; } = "1";         // Cờ quản lý lô (:28)
    public string? FlagSerial { get; set; } = "0";      // Cờ quản lý serial (:30)
    public string? ProductType { get; set; }            // Loại hàng hóa (:32)
    public string? UnitCode { get; set; }               // Đơn vị tính (:34)
    public decimal ValConvert { get; set; } = 1;        // Hệ số quy đổi (:36)
    public decimal Qty { get; set; }                    // Số lượng tồn lô (:38)
}

// ── 9 & 10. Báo cáo sản lượng sản xuất và rách vỡ DAY / MONTH (port 1:1 từ Rpt_ProductionAndBroken.cs:9-26, 8 cột + RptType) ──
public class RptProductionAndBroken : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:11)
    public string? WorkShopCode { get; set; }           // Mã dây chuyền / xưởng / kho (:12)
    public string ReportDate { get; set; } = "";        // Thời gian báo cáo yyyy-MM-dd hoặc yyyy-MM (:14)
    public string ShiftCode { get; set; } = "ShiftAll"; // Mã ca: Shift1 / Shift2 / Shift3 / ShiftAll (:16)
    public int ToTalQtyProduction { get; set; }         // Sản lượng sản xuất (:18)
    public int ToTalQtyBrokenPrd { get; set; }          // Sản lượng rách vỡ tại khu SX URE (:20)
    public int ToTalQtyBrokenNK { get; set; }           // Sản lượng rách vỡ tại nhập kho TP (:21)
    public int ToTalQtyBrokenInv { get; set; }          // Sản lượng rách vỡ tại chuyển kho & xuất hàng (:22)
    public string RptType { get; set; } = "DAY";        // Loại báo cáo: DAY / MONTH / YEAR
}
