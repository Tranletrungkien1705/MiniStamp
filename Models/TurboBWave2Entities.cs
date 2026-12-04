using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 2 — 12 màn hình 1:1 từ 2019.6.InBrandCloud\Dev\V21
// Tách file riêng để tránh merge conflict với master và Turbo-B Wave 1.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Danh mục cấp kho (port 1:1 từ Mst_InventoryLevelType.cs:8-16, 6 cột) ──
public class MstInventoryLevelType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:10)
    public string InvLevelType { get; set; } = "";      // Mã cấp kho (:11)
    public string InvLevelTypeName { get; set; } = "";  // Tên cấp kho (:12)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:13)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:14)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:15)
}

// ── 2. Danh mục loại kho (port 1:1 từ Mst_InventoryType.cs:8-16, 6 cột) ──
public class MstInventoryType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:10)
    public string InvType { get; set; } = "";           // Mã loại kho (:11)
    public string InvTypeName { get; set; } = "";       // Tên loại kho (:12)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:13)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:14)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:15)
}

// ── 3. Danh mục đơn vị tính (port 1:1 từ ProductCentrer\Mst_Unit.cs:9-27, 10 cột) ──
public class MstUnit : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string UnitCode { get; set; } = "";          // Mã đơn vị hệ thống (:11)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:12)
    public string? UnitCodeUser { get; set; }           // Mã đơn vị người dùng nhập (:13)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string UnitName { get; set; } = "";          // Tên đơn vị (:17)
    public string? Remark { get; set; }                 // Mô tả / ghi chú (:19)
    public string? CodeGuid { get; set; }               // Mã GUID định danh (:20)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:22)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:24)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:26)
}

// ── 4a. Chương trình tích điểm (port 1:1 từ Mst_LoyaltyProgram.cs:9-28, 17 cột) ──
public class MstLoyaltyProgram : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ProgramNoSys { get; set; } = "";      // Mã chương trình hệ thống (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                  // Mã tổ chức nguồn (:13)
    public string ProgramNo { get; set; } = "";         // Mã chương trình người dùng (:14)
    public string ProgramName { get; set; } = "";       // Tên chương trình (:15)
    public string? EffDateProgramStart { get; set; }    // Thời gian bắt đầu chương trình (:16)
    public string? EffDateProgramEnd { get; set; }      // Thời gian kết thúc chương trình (:17)
    public string? EffDatePointStart { get; set; }      // Thời gian sử dụng điểm từ (:18)
    public string? EffDatePointEnd { get; set; }        // Thời gian sử dụng điểm đến (:19)
    public string? CreateDTimeUTC { get; set; }         // Thời điểm tạo UTC (:20)
    public string? CreateBy { get; set; }               // Người tạo (:21)
    public string? LUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:22)
    public string? LUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? FlagActive { get; set; } = "1";      // Trạng thái hoạt động 1/0 (:24)
    public string? Remark { get; set; }                 // Ghi chú (:25)
    public string? LogLUDTimeUTC { get; set; }          // Vết sửa cuối UTC (:26)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:27)
}

// ── 4b. Chi tiết sản phẩm tích điểm (port 1:1 từ Mst_LoyaltyProgramDtl.cs:9-31, 16 cột) ──
public class MstLoyaltyProgramDtl : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string ProgramNoSys { get; set; } = "";      // Mã chương trình HT (:11)
    public string? NetworkID { get; set; }              // Mã mạng lưới (:12)
    public string? OrgID_PDG { get; set; }              // OrgID nhóm sản phẩm (:13)
    public string? ProductGrpCode { get; set; }         // Mã nhóm sản phẩm (:14)
    public string? OrgID_PD { get; set; }               // OrgID sản phẩm (:15)
    public string ProductCode { get; set; } = "";       // Mã sản phẩm (:16)
    public decimal ValPoint { get; set; }               // Điểm tích lũy (:17)
    public decimal? ValeTEMCoin { get; set; }           // Quy đổi ra eTEM coin (:18)
    public string? FlagActive { get; set; } = "1";      // Trạng thái 1/0 (:19)
    public string? Remark { get; set; }                 // Ghi chú (:20)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm sửa cuối UTC (:21)
    public string? LogLUBy { get; set; }                // Người sửa cuối (:22)
    public string? md_ProductName { get; set; }         // Tên sản phẩm join (:25)
    public string? md_ProductCodeUser { get; set; }     // Mã SP người dùng join (:28)
    public string? ProductCodeUser { get; set; }        // Mã SP người dùng (:29)
    public string? ProductName { get; set; }            // Tên SP hiển thị (:30)
}

// ── 6. Báo cáo tổng kết phiếu xuất kho theo kỳ (port 1:1 từ Rpt_Inv_VerifiedIDInOut_ByPeriod.cs:9-20, 9 cột) ──
public class RptInvVerifiedIDInOutByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string Factory { get; set; } = "";           // Xưởng (:11)
    public string CreateDTime { get; set; } = "";       // Thời gian tạo yyyy-MM-dd (:12)
    public string RefNoSys { get; set; } = "";          // Số phiếu xuất kho (:13)
    public string CustomerName { get; set; } = "";      // Tên đại lý (:14)
    public string AreaName { get; set; } = "";          // Vùng thị trường (:15)
    public string ProductName { get; set; } = "";       // Tên sản phẩm (:16)
    public decimal QtyInit { get; set; }                // Số lượng dự kiến (:17)
    public decimal QtyVerified { get; set; }            // Số lượng thực tế (:18)
    public decimal QtyRemain { get; set; }              // Số lượng chênh lệch (:19)
}

// ── 7. Báo cáo phiếu xuất nghi ngờ theo kỳ (port 1:1 từ Rpt_Inv_VerifiedIDInOut_DoubtByPeriod.cs:9-21, 10 cột) ──
public class RptInvVerifiedIDInOutDoubtByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string RefNoSys { get; set; } = "";          // Số phiếu xuất kho (:11)
    public string Factory { get; set; } = "";           // Xưởng (:12)
    public string CreateDTimeUTC { get; set; } = "";    // Thời gian tạo UTC yyyy-MM-dd (:13)
    public string ProductName { get; set; } = "";       // Tên sản phẩm (:14)
    public string CustomerName { get; set; } = "";      // Tên đại lý (:15)
    public string AreaName { get; set; } = "";          // Vùng thị trường (:16)
    public decimal QtySaves { get; set; }               // Số lần lưu (:17)
    public decimal QtyPlan { get; set; }                // Số lượng dự kiến (:18)
    public decimal QtyVerified { get; set; }            // Số lượng quét thực tế (:19)
    public decimal QtyRemain { get; set; }              // Số lượng chênh lệch (:20)
}

// ── 8. Báo cáo vòng đời mã ID tem theo kỳ (port 1:1 từ Rpt_InvIVID_LifeCircleIDNoByPeriod.cs:9-25, 12 cột) ──
public class RptInvIVIDLifeCircleIDNoByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string PeriodMonth { get; set; } = "";       // Tháng báo cáo yyyy-MM (:11)
    public string? OrgID { get; set; }                  // OrgID của xưởng (:13)
    public string InvCode { get; set; } = "";           // Mã xưởng (:14)
    public string InvName { get; set; } = "";           // Tên xưởng (:15)
    public decimal QtyVerifiedID { get; set; }          // SL tem kích hoạt sản xuất (:16)
    public decimal DeltaVerifiedID { get; set; }        // Chênh kỳ trước kích hoạt SX (:17)
    public decimal QtySales { get; set; }               // SL tem kích hoạt xuất bán (:18)
    public decimal DeltaSales { get; set; }             // Chênh kỳ trước xuất bán (:19)
    public decimal QtySearch { get; set; }              // SL tem đã được tra cứu (:20)
    public decimal DeltaSearch { get; set; }            // Chênh kỳ trước tra cứu (:21)
    public decimal QtyWarranty { get; set; }            // SL tem kích hoạt bảo hành (:22)
    public decimal DeltaWarranty { get; set; }          // Chênh kỳ trước bảo hành (:23)
}

// ── 9. Báo cáo tổng kết Block / ghép hộp theo kỳ (port 1:1 từ Rpt_Map_IDInBox_ByPeriod.cs:9-17, 6 cột + CreateDTime) ──
public class RptMapIDInBoxByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string Factory { get; set; } = "";           // Xưởng (:11)
    public string InvCode { get; set; } = "";           // Vị trí kho (:12)
    public string BoxNo { get; set; } = "";             // Mã Block / Hộp (:13)
    public decimal QtyPlan { get; set; }                // Số lượng kế hoạch (:14)
    public decimal QtyBlock { get; set; }               // Số lượng thực tế (:15)
    public decimal QtyRemain { get; set; }              // Độ lệch (:16)
    public string CreateDTime { get; set; } = "";       // Ngày phát sinh phục vụ lọc kỳ
}

// ── 10. Báo cáo tình hình sử dụng tem theo kỳ (port 1:1 từ Rpt_VerifiedIDAndSales_ByPeriod.cs:9-13 + bộ lọc Factory/Date) ──
public class RptVerifiedIDAndSalesByPeriod : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string Factory { get; set; } = "";           // Xưởng (cột lọc & hiển thị trên View)
    public string ReportDate { get; set; } = "";        // Ngày thống kê yyyy-MM-dd
    public decimal QtyProduced { get; set; }            // Số lượng tem sản xuất (:11)
    public decimal QtySales { get; set; }               // Số lượng tem xuất bán (:12)
}

// ── 11. Báo cáo tồn kho theo Serial / Part (port 1:1 từ Inv_InventoryBalance.cs:9-40, 15 cột) ──
public class InvInventoryBalance : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvCode { get; set; } = "";           // Mã kho (:11)
    public string PartCode { get; set; } = "";          // Mã sản phẩm / linh kiện (:13)
    public string? PartName { get; set; }               // Tên sản phẩm join hiển thị từ Mst_Part
    public string? NetworkID { get; set; }              // Mã mạng lưới (:15)
    public string? MST { get; set; }                    // Mã số thuế (:17)
    public decimal QtyTotalOK { get; set; }             // Tổng tồn đạt (:19)
    public decimal QtyBlockOK { get; set; }             // Tồn khóa đạt (:21)
    public decimal QtyAvailOK { get; set; }             // Tồn khả dụng đạt (:23)
    public decimal QtyTotalNG { get; set; }             // Tổng tồn lỗi (:25)
    public decimal QtyBlockNG { get; set; }             // Tồn khóa lỗi (:27)
    public decimal QtyAvailNG { get; set; }             // Tồn khả dụng lỗi (:29)
    public decimal QtyPlanTotal { get; set; }           // Tổng kế hoạch / hiển thị tồn (:31)
    public decimal QtyPlanBlock { get; set; }           // Kế hoạch khóa (:33)
    public decimal QtyPlanAvail { get; set; }           // Kế hoạch khả dụng (:35)
    public string? LogLUDTimeUTC { get; set; }          // Thời điểm cập nhật cuối UTC (:37)
    public string? LogLUBy { get; set; }                // Người cập nhật cuối (:39)
}

// ── 12. Báo cáo xuất - nhập - tồn theo tháng (port 1:1 từ Rpt_InvInventoryBalanceMonth.cs:9-28, 9 cột + PeriodMonth) ──
public class RptInvInventoryBalanceMonth : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                     // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvCode { get; set; } = "";           // Mã kho (:11)
    public string PartCode { get; set; } = "";          // Mã sản phẩm (:13)
    public string PartName { get; set; } = "";          // Tên sản phẩm (:15)
    public string? PartType { get; set; }               // Mã loại sản phẩm (:17)
    public string? PartTypeName { get; set; }           // Tên loại sản phẩm (:19)
    public string PeriodMonth { get; set; } = "";       // Tháng kỳ báo cáo yyyy-MM
    public decimal TotalQtyInvBegin { get; set; }       // Tồn đầu kỳ (:21)
    public decimal TotalQtyIn { get; set; }             // Số lượng nhập (:23)
    public decimal TotalQtyOut { get; set; }            // Số lượng xuất (:25)
    public decimal TotalQtyInvEnd { get; set; }         // Tồn cuối kỳ (:27)
}
