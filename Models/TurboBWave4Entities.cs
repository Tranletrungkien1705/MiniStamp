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

// ── 12. Danh mục CTE - Sự kiện theo dõi (port 1:1 từ Mst_CTE.cs:9-24, 11 cột) ──
public class MstCTE : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string CTECode { get; set; } = "";              // Mã CTE - sự kiện theo dõi (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string CTEDesc { get; set; } = "";              // Mô tả sự kiện (:13)
    public string? TplNWType { get; set; }                 // Loại tổ chức (:14)
    public string? TplVECode { get; set; }                 // Mã template hiển thị (:15)
    public string? APIsLink { get; set; }                  // Đường dẫn APIs tích hợp (:16)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:17)
    public string? LogLUDTime { get; set; }                // Thời điểm cập nhật cuối (:18)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:19)
    public string? ELTSCTEId { get; set; }                 // ID đồng bộ ElasticSearch (:20)
    public string? mtve_TplVEDetail { get; set; }          // Chi tiết của Template join (:23)
}

// ── 10a. Danh mục KDE - Thành phần dữ liệu sự kiện (port 1:1 từ Mst_KDE.cs:9-30, 12 cột) ──
public class MstKDE : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string KDECode { get; set; } = "";              // Mã KDE thành phần (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string KDEDesc { get; set; } = "";              // Mô tả thành phần (:13)
    public string DataType { get; set; } = "TEXT";         // Kiểu dữ liệu: TEXT/NUMBER/DATE/DATETIME/SELECTLIST/MASTER (:14)
    public string? RefNoList { get; set; }                 // Danh sách chọn phân cách bằng dấu ';' (:15)
    public string? TplNWType { get; set; }                 // Loại tổ chức (:16)
    public string? FlagList { get; set; } = "0";           // Cờ dạng danh sách / textarea 1/0 (:17)
    public string? FlagQuery { get; set; } = "0";          // Cờ cho phép truy vấn 1/0 (:18)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:19)
    public string? LogLUDTime { get; set; }                // Thời điểm cập nhật cuối (:20)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:21)
    public string? ELTSKDEId { get; set; }                 // ID đồng bộ ElasticSearch (:22)
}

// ── 10b & 12b. Mapping CTE - KDE (port 1:1 từ CTE_KDE.cs:9-30, 13 cột) ──
public class CTEKDE : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string CTECode { get; set; } = "";              // Mã CTE (:11)
    public string KDECode { get; set; } = "";              // Mã KDE (:12)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string? TplNWType { get; set; }                 // Loại tổ chức (:15)
    public string? FlagOSOrgView { get; set; } = "1";      // Cờ cho user ngoài org xem 1/0 (:16)
    public string? FlagKey { get; set; } = "0";            // Cờ đánh dấu KDE là trường khóa bắt buộc 1/0 (:17)
    public string? LogLUDTime { get; set; }                // Thời điểm cập nhật cuối (:19)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:20)
    public string? ELTSCTEKDEId { get; set; }              // ID đồng bộ ElasticSearch (:21)
    public string? KDEDesc { get; set; }                   // Mô tả KDE join (:25)
    public string? mkde_DataType { get; set; }             // Kiểu dữ liệu KDE join (:26)
    public string? mkde_RefNoList { get; set; }            // Danh sách lựa chọn KDE join (:27)
    public string? mkde_FlagList { get; set; }             // Cờ danh sách KDE join (:28)
}

// ── 11. Sự kiện truy xuất nguồn gốc (port 1:1 từ Event_Event.cs:9-45, 29 cột) ──
public class EventEvent : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string EventNo { get; set; } = "";              // Mã sự kiện (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:12)
    public string? OrgID { get; set; }                     // Mã tổ chức nguồn (:13)
    public string CTECode { get; set; } = "";              // Mã loại sự kiện CTE (:14)
    public string? TplVECode { get; set; }                 // Mã template hiển thị (:15)
    public string? TplVEDetail { get; set; }               // Chi tiết template hiển thị (:16)
    public string? UIStyleCode { get; set; }               // Mã giao diện hiển thị (:17)
    public string? GLNOrgCode { get; set; }                // Mã địa điểm GLN tổ chức (:18)
    public string? GLNOrgName { get; set; }                // Tên địa điểm GLN tổ chức (:19)
    public string? GPSLat { get; set; }                    // Vĩ độ GPS (:20)
    public string? GPSLong { get; set; }                   // Kinh độ GPS (:21)
    public string? CreateDTimeUTC { get; set; }            // Thời điểm tạo UTC (:22)
    public string? CreateBy { get; set; }                  // Người tạo (:23)
    public string? LUDTimeUTC { get; set; }                // Thời điểm sửa cuối UTC (:24)
    public string? LUBy { get; set; }                      // Người sửa cuối (:25)
    public string? EventStatus { get; set; } = "ACTIVE";   // Trạng thái sự kiện: ACTIVE / INACTIVE (:26)
    public string? Remark { get; set; }                    // Ghi chú sự kiện (:27)
    public string? LogLUDTimeUTC { get; set; }             // Vết cập nhật cuối UTC (:28)
    public string? LogLUBy { get; set; }                   // Người sửa log (:29)
    public string? ELTSEventId { get; set; }               // ID đồng bộ ElasticSearch (:30)
    public string? ELTSElementId { get; set; }             // Element ID ElasticSearch (:31)
    public string? KDEDesc { get; set; }                   // Tóm tắt KDE join (:37)
    public string? CTEDesc { get; set; }                   // Tên loại sự kiện join (:38)
    public string? OrgName { get; set; }                   // Tên tổ chức join (:39)
    public string? NetworkName { get; set; }               // Tên mạng lưới join (:40)
    public string? mtpve_TplVEDesc { get; set; }           // Mô tả template join (:41)
    public string? mtpve_TplVEDetail { get; set; }         // Chi tiết template join (:42)
    public string? BlockChainKeyEventIdCurr { get; set; }  // Mã khóa chuỗi sự kiện hiện tại (:43)
    public string? BlockChainKeyEventIdInit { get; set; }  // Mã khóa chuỗi sự kiện khởi tạo (:44)
}

// ── 10c. Chi tiết giá trị KDE của sự kiện (port 1:1 từ Event_EventSpec.cs:9-33, 20 cột) ──
public class EventEventSpec : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string EventNo { get; set; } = "";              // Mã sự kiện (:11)
    public string CTECode { get; set; } = "";              // Mã CTE (:12)
    public string KDECode { get; set; } = "";              // Mã KDE (:13)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:14)
    public string? KDEValue { get; set; }                  // Giá trị KDE (:15)
    public string? KDEValueKeys { get; set; }              // Giá trị khóa ghép (OrgID|KeyValue) cho kiểu MASTER (:16)
    public string? EventStatusSpec { get; set; } = "ACTIVE"; // Trạng thái dòng KDE (:17)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:19)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:20)
    public string? ELTSEventId { get; set; }               // ID ElasticSearch Event (:22)
    public string? ELTSEventSpecId { get; set; }           // ID ElasticSearch EventSpec (:23)
    public string? KDEDesc { get; set; }                   // Mô tả KDE (:25)
    public string? FlagOSOrgView { get; set; } = "1";      // Cờ cho user ngoài org xem (:26)
    public string? FlagQuery { get; set; } = "0";          // Cờ truy vấn (:28)
    public string? mkde_DataType { get; set; }             // Kiểu dữ liệu KDE (:29)
    public string? mkde_RefNoList { get; set; }            // Danh sách lựa chọn KDE (:30)
    public string? mkde_FlagList { get; set; }             // Cờ danh sách KDE (:31)
    public string? ctekde_FlagKey { get; set; }            // Cờ khóa bắt buộc (:32)
}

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
