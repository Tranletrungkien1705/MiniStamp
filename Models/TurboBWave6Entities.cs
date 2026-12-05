using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 6 — 12 màn hình 1:1 từ 2019.6.InBrandCloud\Dev\GenEngine\V10
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Mẫu hóa đơn phát hành (port 1:1 từ Invoice_TempInvoice.cs:9-109, 51 cột nghiệp vụ) ──
public class InvoiceTempInvoice : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string TInvoiceCode { get; set; } = "";         // Mã mẫu hóa đơn (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string MST { get; set; } = "";                  // Mã số thuế doanh nghiệp (:15)
    public string? PaymentMethodCode { get; set; } = "TM/CK"; // Hình thức thanh toán mặc định (:17)
    public string InvoiceType { get; set; } = "01GTKT";    // Loại hóa đơn: 01GTKT / 02GTTT (:19)
    public string TInvoiceName { get; set; } = "";         // Tên mẫu hóa đơn (:21)
    public string FormNo { get; set; } = "";               // Mẫu số hóa đơn (:23)
    public string Sign { get; set; } = "";                 // Ký hiệu hóa đơn (:25)
    public string? EffDateStart { get; set; }              // Ngày bắt đầu hiệu lực yyyy-MM-dd (:27)
    public string? EffDateEnd { get; set; }                // Ngày hết hiệu lực yyyy-MM-dd (:29)
    public string? InvoiceCode { get; set; }               // Mã hóa đơn liên kết (:31)
    public string? NNTName { get; set; }                   // Tên NNT trên mẫu (:33)
    public string? NNTAddress { get; set; }                // Địa chỉ NNT trên mẫu (:35)
    public string? NNTPhone { get; set; }                  // Điện thoại NNT (:37)
    public string? NNTFax { get; set; }                    // Fax NNT (:39)
    public string? NNTEmail { get; set; }                  // Email NNT (:41)
    public string? NNTWebsite { get; set; }                // Website NNT (:43)
    public string? NNTAccNo { get; set; }                  // Số tài khoản NNT (:45)
    public string? NNTBankName { get; set; }               // Tên ngân hàng NNT (:47)
    public string? LogoFilePath { get; set; }              // Đường dẫn logo mẫu hóa đơn (:49)
    public string? TInvoiceBody { get; set; }              // Nội dung HTML/XML mẫu hóa đơn (:51)
    public string? WatermarkFilePath { get; set; }         // Đường dẫn hình nền chìm watermark (:53)
    public string? InvoiceTGroupCode { get; set; }         // Mã nhóm mẫu hóa đơn (:55)
    public string? StartInvoiceNo { get; set; }            // Từ số hóa đơn (:57)
    public string? EndInvoiceNo { get; set; }              // Đến số hóa đơn (:59)
    public decimal QtyUsed { get; set; }                   // Số lượng hóa đơn đã sử dụng (:61)
    public string? LastInvoiceNo { get; set; }             // Số hóa đơn cấp phát gần nhất
    public string? LastInvoiceDateUTC { get; set; }        // Ngày hóa đơn cấp phát gần nhất yyyy-MM-dd
    public string? CreateDTimeUTC { get; set; }            // Thời điểm tạo UTC (:63)
    public string? CreateBy { get; set; }                  // Người tạo (:65)
    public string? LUDTimeUTC { get; set; }                // Thời điểm cập nhật UTC (:67)
    public string? LUBy { get; set; }                      // Người cập nhật (:69)
    public string? Remark { get; set; }                    // Ghi chú (:71)
    public string? TInvoiceStatus { get; set; } = "PENDING"; // Trạng thái: PENDING / ISSUED / INACTIVE (:73)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:75)
    public string? UpdQtyInvoiceNoDTimeUTC { get; set; }   // Thời điểm cập nhật dải số UTC (:77)
    public string? UpdQtyInvoiceBy { get; set; }           // Người cập nhật dải số (:79)
    public string? IssuedDTimeUTC { get; set; }            // Thời điểm phát hành UTC (:81)
    public string? Issuedby { get; set; }                  // Người phát hành (:83)
    public string? InActiveDTimeUTC { get; set; }          // Thời điểm ngừng sử dụng UTC (:85)
    public string? InActiveBy { get; set; }                // Người ngừng sử dụng (:87)
    public string? LogLUDTimeUTC { get; set; }             // Vết cập nhật cuối UTC (:89)
    public string? LogLUBy { get; set; }                   // Người sửa log cuối (:91)
    public string? TInvoiceFilePathXML { get; set; }       // Đường dẫn file XML mẫu (:93)
    public string? mgtid_GovTaxID { get; set; }            // Mã cơ quan thuế join (:96)
    public string? mgtid_GovTaxName { get; set; }          // Tên cơ quan thuế join (:97)
    public string? mit_InvoiceType { get; set; }           // Mã loại hóa đơn join (:99)
    public string? mit_InvoiceTypeName { get; set; }       // Tên loại hóa đơn join (:100)
    public string? itg_InvoiceTGroupCode { get; set; }     // Mã nhóm mẫu join (:102)
    public string? itg_Spec_Prd_Type { get; set; }         // Kiểu SP nhóm mẫu join (:103)
    public string? itg_InvoiceTGroupName { get; set; }     // Tên nhóm mẫu join (:105)
    public string? itg_VATType { get; set; }               // Kiểu VAT nhóm mẫu join: 1VAT/NVAT (:107)
    public string? itg_TTType { get; set; }                // Thông tư áp dụng join: TT32/TT68 (:108)
}

// ── 2. Hạn mức bản quyền hóa đơn NNT (port 1:1 từ Invoice_license.cs:9-28, 9 cột) ──
public class InvoiceLicense : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string MST { get; set; } = "";                  // Mã số thuế đơn vị (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public decimal TotalQty { get; set; }                  // Tổng số lượng hóa đơn đã mua (:15)
    public decimal TotalQtyIssued { get; set; }            // Tổng số lượng đã thông báo phát hành (:17)
    public decimal TotalQtyUsed { get; set; }              // Tổng số lượng hóa đơn đã sử dụng (:19)
    public string? FlagActive { get; set; } = "1";         // Cờ hoạt động 1/0 (:21)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:23)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:25)
    public decimal Qty { get; set; }                       // Số lượng còn lại / bổ sung gần nhất (:27)
}

// ── 3. Danh mục loại hóa đơn (port 1:1 từ Mst_InvoiceType.cs:9-26, 8 cột) ──
public class MstInvoiceType : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string InvoiceType { get; set; } = "";          // Mã loại hóa đơn: 01GTKT / 02GTTT (:11)
    public string? NetworkID { get; set; }                 // Mã mạng lưới (:13)
    public string InvoiceTypeName { get; set; } = "";      // Tên loại hóa đơn (:15)
    public string? Remark { get; set; }                    // Ghi chú (:17)
    public string? FlagActive { get; set; } = "1";         // Trạng thái hoạt động 1/0 (:19)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:21)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:23)
    public string? TTType { get; set; } = "TT32";          // Thông tư áp dụng: TT32 / TT68 (:25)
}

// ── 4. Báo cáo tình hình sử dụng hóa đơn BC26/AC (port 1:1 từ Rpt_InvoiceInvoice_ResultUsed.cs:10-49, 19 cột + bộ lọc) ──
public class RptInvoiceInvoiceResultUsed : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string MST { get; set; } = "";                  // Mã số thuế đơn vị báo cáo
    public string? ReportDTimeFrom { get; set; }           // Kỳ báo cáo từ ngày yyyy-MM-dd
    public string? ReportDTimeTo { get; set; }             // Kỳ báo cáo đến ngày yyyy-MM-dd
    public string TInvoiceCode { get; set; } = "";         // Mã mẫu hóa đơn (:12)
    public string InvoiceType { get; set; } = "";          // Mã loại hóa đơn (:14)
    public string? InvoiceTypeName { get; set; }           // Tên loại hóa đơn (:16)
    public string FormNo { get; set; } = "";               // Mẫu số hóa đơn (:18)
    public string Sign { get; set; } = "";                 // Ký hiệu hóa đơn (:20)
    public decimal K1_TongSo { get; set; }                 // Tổng số tồn đầu kỳ + mua/phát hành trong kỳ (:22)
    public string? K1_BeginPeriod_Start { get; set; }      // Tồn đầu kỳ từ số (:24)
    public string? K1_BeginPeriod_End { get; set; }        // Tồn đầu kỳ đến số (:26)
    public string? K1_InPeriod_Start { get; set; }         // Phát hành trong kỳ từ số (:28)
    public string? K1_InPeriod_End { get; set; }           // Phát hành trong kỳ đến số (:30)
    public string? K2_TongSo_Start { get; set; }           // Số sử dụng/xóa trong kỳ từ số (:32)
    public string? K2_TongSo_End { get; set; }             // Số sử dụng/xóa trong kỳ đến số (:34)
    public decimal K2_Total { get; set; }                  // Tổng cộng sử dụng + xóa trong kỳ (:36)
    public decimal K2_TotalUsed { get; set; }              // Số lượng đã sử dụng (:38)
    public decimal K2_TotalDel { get; set; }               // Số lượng xóa bỏ (:40)
    public string? K2_ListInvoiceNoDel { get; set; }       // Danh sách số hóa đơn xóa bỏ (:42)
    public string? K3_EndPeriod_Start { get; set; }        // Tồn cuối kỳ từ số (:44)
    public string? K3_EndPeriod_End { get; set; }          // Tồn cuối kỳ đến số (:46)
    public decimal K3_EndPeriod_Remain { get; set; }       // Số lượng tồn cuối kỳ (:48)
}

// ── 5. Báo cáo tổng hợp tình hình sử dụng hóa đơn WebAdmin (port 1:1 từ RptSv_Rpt_InvoiceSummary_01.cs:9-29, 18 cột) ──
public class RptSvRptInvoiceSummary01 : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }                        // Khóa tenant nội bộ (cột DB "TenantOrgId")

    public string Month { get; set; } = "";                // Tháng/Ngày báo cáo yyyy-MM / yyyy-MM-dd (:11)
    public string MST { get; set; } = "";                  // Mã số thuế đơn vị (:12)
    public string FormNo { get; set; } = "";               // Mẫu số hóa đơn (:13)
    public string Sign { get; set; } = "";                 // Ký hiệu hóa đơn (:14)
    public string InvoiceType { get; set; } = "";          // Loại hóa đơn (:15)
    public string? NNTFullName { get; set; }               // Tên người nộp thuế (:16)
    public string? NNTAddress { get; set; }                // Địa chỉ người nộp thuế (:17)
    public string? StartInvoiceNo { get; set; }            // Số hóa đơn bắt đầu dải phát hành (:18)
    public string? EndInvoiceNo { get; set; }              // Số hóa đơn kết thúc dải phát hành (:19)
    public decimal TotalIssued { get; set; }               // Tổng số lượng phát hành (:20)
    public string? InvoiceNoFrom { get; set; }             // Từ số sử dụng trong kỳ (:21)
    public string? InvoiceNoTo { get; set; }               // Đến số sử dụng trong kỳ (:22)
    public decimal InvoiceTotal { get; set; }              // Tổng số hóa đơn sử dụng + xóa (:23)
    public decimal TotalUsed { get; set; }                 // Số lượng đã sử dụng (:24)
    public decimal TotalDel { get; set; }                  // Tổng số lượng đã xóa (:25)
    public string? ListInvoiceNoDel { get; set; }          // Danh sách số hóa đơn đã xóa (:26)
    public string? LogLUDTimeUTC { get; set; }             // Thời điểm cập nhật cuối UTC (:27)
    public string? LogLUBy { get; set; }                   // Người cập nhật cuối (:28)
}
