global using MstCTE = MiniStamp.Models.MstCte;
global using MstKDE = MiniStamp.Models.MstKde;
global using CTEKDE = MiniStamp.Models.CteKde;

using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 4 — 12 màn hình 1:1 từ 2019.6.InBrandCloud (GenEngine + V21)
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 7. Mở rộng MstNNT phục vụ Mst_NNT/CKS.cshtml (Mẫu 03-ĐK/T-VAN) ──
public partial class MstNNT
{
    public string? ReqStopDate { get; set; }               // Ngày đề nghị ngừng dịch vụ T-VAN yyyy-MM-dd (CKS.cshtml:53)
    public string? FlagKKTDT { get; set; } = "1";          // Cờ thủ tục kê khai thuế điện tử 1/0 (CKS.cshtml:125)
    public string? StopServiceSignedXml { get; set; }      // Nội dung XML/chữ ký số đã ký nộp ngừng dịch vụ (CKS.cshtml:240)
}

// ── 2. Tổng hợp Dashboard hóa đơn & bản quyền (port 1:1 từ Rpt_InvoiceForDashboard.cs:9-26, 8 cột) ──
public class RptInvoiceForDashboard : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string MST { get; set; } = "";                  // Mã số thuế (:11)
    public string ReportType { get; set; } = "";           // Loại dòng báo cáo: InvoiceInvoiceDate/Month/Quarter/Year/CreateDate/Pending/License (:13)
    public decimal TotalAmontAfterVAT { get; set; }        // Tổng doanh thu sau VAT (:15)
    public decimal TotalQtyInvoice { get; set; }           // Tổng số hóa đơn (:17)
    public decimal TotalQty { get; set; }                  // Tổng số lượng đã mua (:19)
    public decimal TotalQtyIssued { get; set; }            // Tổng số lượng đã phát hành (:21)
    public decimal TotalQtyUsed { get; set; }              // Tổng số lượng đã sử dụng (:23)
    public decimal QtyRemain { get; set; }                 // Tổng số lượng còn lại (:25)
}

// ── 3. Yêu cầu liên hệ / Hỗ trợ (phục vụ Home/Contact.cshtml, 11 cột) ──
public class ContactInquiry : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InquiryCode { get; set; } = "";          // Mã yêu cầu liên hệ
    public string FullName { get; set; } = "";             // Họ tên người liên hệ
    public string Email { get; set; } = "";                // Email liên hệ
    public string? Phone { get; set; }                     // Số điện thoại
    public string? MST { get; set; }                       // Mã số thuế doanh nghiệp
    public string Subject { get; set; } = "";              // Tiêu đề liên hệ (Support / Marketing / Kỹ thuật)
    public string Message { get; set; } = "";              // Nội dung yêu cầu hỗ trợ
    public string? Status { get; set; } = "NEW";           // Trạng thái xử lý: NEW / IN_PROGRESS / RESOLVED
    public string? CreatedDTimeUTC { get; set; }           // Thời điểm gửi UTC
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}

// ── 6. Khách hàng NNT lập hóa đơn (port 1:1 từ Mst_CustomerNNT.cs:9-70, 29 cột — AddCustomerNNT.cshtml) ──
public class MstCustomerNNT : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string CustomerNNTCode { get; set; } = "";      // Mã khách hàng (:11)
    public string MST { get; set; } = "";                  // Mã số thuế bên bán (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:15)
    public string? AccCenterCode { get; set; }             // Mã tài khoản trung tâm (:17)
    public string CustomerNNTName { get; set; } = "";      // Tên tổ chức / khách hàng (:19)
    public string CustomerNNTType { get; set; } = "";      // Loại khách hàng (:21)
    public string? CustomerNNTAddress { get; set; }        // Địa chỉ khách hàng (:23)
    public string? CustomerNNTEmail { get; set; }          // Email khách hàng (:25)
    public string? CustomerNNTPhone { get; set; }          // Số điện thoại (:27)
    public string? CustomerNNTFax { get; set; }            // Số Fax (:29)
    public string? ContactName { get; set; }               // Tên người liên hệ (:31)
    public string? ContactPhone { get; set; }              // SĐT người liên hệ (:33)
    public string? ContactEmail { get; set; }              // Email người liên hệ (:35)
    public string? CustomerNNTDOB { get; set; }            // Ngày sinh yyyy-MM-dd (:37)
    public string? CustomerMST { get; set; }               // MST khách hàng (:39)
    public string? ProvinceCode { get; set; }              // Mã tỉnh/thành phố (:41)
    public string? DistrictCode { get; set; }              // Mã quận/huyện (:43)
    public string? AccNo { get; set; }                     // Số tài khoản ngân hàng (:45)
    public string? BankName { get; set; }                  // Tên ngân hàng (:47)
    public string? GovIDType { get; set; }                 // Loại giấy tờ tùy thân (:49)
    public string? GovID { get; set; }                     // Số giấy tờ (:51)
    public string? Remark { get; set; }                    // Ghi chú (:53)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:55)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:57)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:59)
    public string? mp_ProvinceCode { get; set; }           // Mã tỉnh join (:63)
    public string? mp_ProvinceName { get; set; }           // Tên tỉnh join (:64)
    public string? md_DistrictCode { get; set; }           // Mã huyện join (:66)
    public string? md_DistrictName { get; set; }           // Tên huyện join (:67)
}

// ── MstCTE, MstKDE, CTEKDE, EventEvent, EventEventSpec: đã hợp nhất vào Models/Entities.cs ──

// ── 8. Dòng chọn mẫu tem đặt hàng (phục vụ Ord_OrderTemp/BindData_SearchTemp.cshtml, 19 cột) ──
public class OrdOrderTempItem : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string OrderTempNo { get; set; } = "";          // Số đơn đặt mẫu tem
    public string PrintTempCode { get; set; } = "";        // Mã mẫu tem hệ thống (Temp_PrintTemp)
    public string? PrintTempCodeUser { get; set; }         // Mã mẫu tem người dùng
    public string? PrintTempName { get; set; }             // Tên mẫu tem
    public string? LQRefNo { get; set; }                   // Mã tham chiếu hàng hóa
    public string? LQRefNoSys { get; set; }                // Mã tham chiếu hệ thống
    public string? LQOrgID { get; set; }                   // OrgID liên quan
    public decimal t_mpf_UPSell { get; set; }              // Đơn giá mẫu tem
    public decimal QtyInit { get; set; }                   // Số lượng khởi tạo
    public decimal QtyOrd { get; set; }                    // Số lượng đặt hàng
    public decimal QtyAppr { get; set; }                   // Số lượng duyệt
    public decimal UPAppr { get; set; }                    // Đơn giá duyệt
    public decimal UPDc { get; set; }                      // Giảm giá đơn vị
    public decimal UPActual { get; set; }                  // Đơn giá thực tế sau giảm
    public decimal TPAppr { get; set; }                    // Thành tiền
    public string? Remark { get; set; }                    // Ghi chú dòng đặt mẫu
    public string? Status { get; set; } = "DRAFT";         // Trạng thái: DRAFT / CONFIRMED / CANCEL
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối
}
