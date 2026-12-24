using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 5 — Service & DTOs (12 màn hình 1:1 từ GenEngine V10)
// Không dùng mã lỗi bịa: toàn bộ ErrorCode lấy trực tiếp từ Error.idN.TVAN.cs / Error.DMS.Chain.cs / Error.idN.InBrand.cs.
// ═════════════════════════════════════════════════════════════════════════════

public class CreateOldRequest : RegisterCreateRequest
{
    public string? ShortName { get; set; }
    public string? BusinessRegNo { get; set; }
    public string? PresentBy { get; set; }
    public string? NNTPosition { get; set; }
    public string? PresentIDNo { get; set; }
    public string? PresentIDType { get; set; }
    public string? GovTaxID { get; set; }
    public string? NNTFax { get; set; }
    public string? NNTPhone { get; set; }
    public string? ContactPhone { get; set; }
    public string? Website { get; set; }
}

public class AccountForgetRequest
{
    public string Email { get; set; } = "";
    public string MST { get; set; } = "";
}

public class ForgetPasswordRequest
{
    public string Email { get; set; } = "";
}

public class CompleteResetPasswordRequest
{
    public string ResetCode { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
}

public class SysGroupPatch
{
    public string? GroupName { get; set; }
    public string? FlagActive { get; set; }
    public string? MST { get; set; }
}

public class SaveMenuFunctionsRequest
{
    public string MenuCode { get; set; } = "";
    public List<string> FuncCodes { get; set; } = new();
    public List<string>? VisibleFuncCodes { get; set; }
    public bool Scoped { get; set; }
}

public class SaveGroupObjectsRequest
{
    public string GroupCode { get; set; } = "";
    public List<string> ObjectCodes { get; set; } = new();
    public List<string>? VisibleObjectCodes { get; set; }
    public bool Scoped { get; set; }
}

public class SaveGroupUsersRequest
{
    public string GroupCode { get; set; } = "";
    public List<string> UserCodes { get; set; } = new();
    public List<string>? VisibleUserCodes { get; set; }
    public bool Scoped { get; set; }
}

public class ReportbroSaveRequest
{
    public string? InvoiceTGroupCode { get; set; }
    public string InvoiceTGroupName { get; set; } = "";
    public string MST { get; set; } = "";
    public string VATType { get; set; } = "1VAT";
    public string Spec_Prd_Type { get; set; } = "SPEC";
    public string? FlagActive { get; set; } = "1";
    public string? TTType { get; set; } = "TT32";
    public string? FilePathThumbnail { get; set; }
    public string? InvoiceTGroupBody { get; set; }
    public List<string> MasterFields { get; set; } = new();
    public List<string> DetailFields { get; set; } = new();
}

public class InvoiceInputSearchFilter
{
    public string? CustomerMST { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceNo { get; set; }
    public string? InvoiceCode { get; set; }
    public string? NgayHdFrom { get; set; }
    public string? NgayHdTo { get; set; }
    public int Page { get; set; } = 0;
    public int RecordCount { get; set; } = 10;
}

public class InvoiceInputCreateDto
{
    public InvoiceInvoiceInput Invoice { get; set; } = new();
    public List<InvoiceInvoiceInputDtl> Details { get; set; } = new();
}

public class InvoiceInputPatch
{
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceNo { get; set; }
    public string? InvoiceDateUTC { get; set; }
    public string? NNTFullName { get; set; }
    public string? CustomerNNTName { get; set; }
    public string? CustomerNNTAddress { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? mpm_PaymentMethodName { get; set; }
    public string? InvoiceStatus { get; set; }
    public string? InvoicePDFFilePath { get; set; }
    public string? Remark { get; set; }
}

public class MstNntListFilter
{
    public string? DLCode { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? FlagActive { get; set; }
    public int Page { get; set; } = 0;
    public int RecordCount { get; set; } = 10;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int ItemCount { get; set; }
    public int PageCount { get; set; }
}

public class CustomerX201VatSummary
{
    public InvoiceInvoice Invoice { get; set; } = new();
    public List<InvoiceInvoiceDtl> Details { get; set; } = new();
    public decimal TienHHKhongChiuThue { get; set; }
    public decimal TienHHThueSuat0 { get; set; }
    public decimal TienHHThueSuat5 { get; set; }
    public decimal TienHHThueSuat10 { get; set; }
    public decimal TienThueKhongChiuThue { get; set; }
    public decimal TienThueThueSuat0 { get; set; }
    public decimal TienThueThueSuat5 { get; set; }
    public decimal TienThueThueSuat10 { get; set; }
    public decimal TongTienChuaThue { get; set; }
    public decimal TongTienThue { get; set; }
    public decimal TongTienCoThue { get; set; }
    public string SoTienBangChu { get; set; } = "";
    public string NguoiBanHang { get; set; } = "";
}

public interface ITurboBWave5Service
{
    // 1. Register/CreateOld
    Task<BizResult<RegisterResult>> RegisterCreateOldAsync(CreateOldRequest req, string actor = "web");

    // 2 & 10. Invoice_TempInvoice/CreateReportbro & InvoiceTempGroup/Import
    Task<BizResult<string>> LoadReportbroBodyAsync(string invoiceTGroupCode);
    Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> SaveReportbroTemplateAsync(ReportbroSaveRequest req, string actor = "web");
    Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> ImportTempGroupJsonAsync(ReportbroSaveRequest req, string actor = "web");

    // 3. Register/CustomerX201VAT
    Task<CustomerX201VatSummary> GetCustomerX201VatAsync(string? invoiceCode);

    // 4 & 5. Account/Forget & Register/ForgetPassword
    Task<List<PasswordResetLog>> ListPasswordResetLogsAsync(string? q);
    Task<BizResult<PasswordResetLog>> RequestAccountForgetAsync(AccountForgetRequest req, string actor = "web");
    Task<BizResult<PasswordResetLog>> RequestForgetPasswordAsync(ForgetPasswordRequest req, string actor = "web");
    Task<BizResult<PasswordResetLog>> CompletePasswordResetAsync(CompleteResetPasswordRequest req, string actor = "web");

    // 6. Register/GenerateQRCode
    Task<List<GeneratedQrCode>> ListQrCodesAsync(string? q);
    Task<BizResult<GeneratedQrCode>> GenerateQrCodeAsync(string qrContent, string? refType, string? refCode, string actor = "web");
    Task<BizResult<bool>> DeleteQrCodeAsync(int id);

    // 7. Sys_Access/GetFunction
    Task<List<SysObject>> ListMenuObjectsAsync();
    Task<List<SysObject>> ListFuncObjectsAsync(string? keyword);
    Task<List<string>> GetMenuFuncCodesAsync(string menuCode);
    Task<BizResult<List<string>>> SaveMenuFunctionsAsync(SaveMenuFunctionsRequest req, string actor = "web");

    // 8 & 9. Sys_Group/GetSysObject & Sys_Group/GetSysUser
    Task<List<SysGroup>> ListGroupsAsync(string? q);
    Task<BizResult<SysGroup>> CreateGroupAsync(SysGroup input, string actor = "web");
    Task<BizResult<SysGroup>> UpdateGroupAsync(int id, SysGroupPatch patch, string actor = "web");
    Task<List<SysObject>> ListNonFuncObjectsAsync(string? keyword);
    Task<List<SysAccess>> GetGroupAccessesAsync(string groupCode);
    Task<BizResult<List<SysAccess>>> SaveGroupObjectsAsync(SaveGroupObjectsRequest req, string actor = "web");
    Task<List<SysUser>> ListUsersForGroupAsync(string? keyword);
    Task<List<SysUserInGroup>> GetUsersInGroupAsync(string groupCode);
    Task<BizResult<List<SysUserInGroup>>> SaveGroupUsersAsync(SaveGroupUsersRequest req, string actor = "web");

    // 11. Invoice_Invoice/InvoiceOut (Invoice_InvoiceInput)
    Task<PagedResult<InvoiceInvoiceInput>> SearchInvoiceInputsAsync(InvoiceInputSearchFilter filter);
    Task<BizResult<(InvoiceInvoiceInput Invoice, List<InvoiceInvoiceInputDtl> Details)>> CreateInvoiceInputAsync(InvoiceInputCreateDto dto, string actor = "web");
    Task<BizResult<InvoiceInvoiceInput>> UpdateInvoiceInputAsync(int id, InvoiceInputPatch patch, string actor = "web");
    Task<BizResult<bool>> DeleteInvoiceInputAsync(int id);

    // 12. Mst_NNT/ListNNT
    Task<List<MstDealer>> ListDealersAsync();
    Task<PagedResult<MstNNT>> SearchNNTsAdminAsync(MstNntListFilter filter);
}

public class TurboBWave5Service(AppDbContext db, IInBrandBizService coreBiz) : ITurboBWave5Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    // ═════════════════════════════════════════════════════════════════════════
    // 1. Register/CreateOld
    // ═════════════════════════════════════════════════════════════════════════
    private static readonly Regex MstRxW5 = new(@"^\d{10}(\-\d{3})?$", RegexOptions.Compiled);

    public async Task<BizResult<RegisterResult>> RegisterCreateOldAsync(CreateOldRequest req, string actor = "web")
    {
        var mstCheck = (req.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mstCheck) || !MstRxW5.IsMatch(mstCheck))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", "Mã số thuế (MST) bắt buộc gồm 10 chữ số (hoặc 10-3 chữ số chi nhánh)!");

        var baseRes = await coreBiz.RegisterCreateAsync(req, actor);
        if (!baseRes.Ok) return baseRes;

        var nnt = baseRes.Data!.Nnt;
        if (!string.IsNullOrWhiteSpace(req.ShortName)) nnt.ShortName = req.ShortName.Trim();
        if (!string.IsNullOrWhiteSpace(req.BusinessRegNo)) nnt.BusinessRegNo = req.BusinessRegNo.Trim();
        if (!string.IsNullOrWhiteSpace(req.PresentBy)) nnt.PresentBy = req.PresentBy.Trim();
        if (!string.IsNullOrWhiteSpace(req.NNTPosition)) nnt.NNTPosition = req.NNTPosition.Trim();
        if (!string.IsNullOrWhiteSpace(req.PresentIDNo)) nnt.PresentIDNo = req.PresentIDNo.Trim();
        if (!string.IsNullOrWhiteSpace(req.PresentIDType)) nnt.PresentIDType = req.PresentIDType.Trim();
        if (!string.IsNullOrWhiteSpace(req.GovTaxID)) nnt.GovTaxID = req.GovTaxID.Trim();
        if (!string.IsNullOrWhiteSpace(req.NNTFax)) nnt.NNTFax = req.NNTFax.Trim();
        if (!string.IsNullOrWhiteSpace(req.NNTPhone)) nnt.NNTPhone = req.NNTPhone.Trim();
        if (!string.IsNullOrWhiteSpace(req.ContactPhone)) nnt.ContactPhone = req.ContactPhone.Trim();
        if (!string.IsNullOrWhiteSpace(req.Website)) nnt.Website = req.Website.Trim();
        nnt.LogLUDTimeUTC = NowUtc();
        nnt.LogLUBy = actor;
        await db.SaveChangesAsync();

        return BizResult<RegisterResult>.Success(baseRes.Data);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 2 & 10. Invoice_TempInvoice/CreateReportbro & InvoiceTempGroup/Import
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<string>> LoadReportbroBodyAsync(string invoiceTGroupCode)
    {
        var code = (invoiceTGroupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<string>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode", "Mã loại mẫu hóa đơn không được trống.");

        var grp = await db.InvoiceTempGroups.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceTGroupCode == code);
        if (grp == null)
            return BizResult<string>.Missing("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", $"Không tìm thấy loại mẫu '{code}'.");

        var body = string.IsNullOrWhiteSpace(grp.InvoiceTGroupBody)
            ? DefaultReportbroJson(grp.InvoiceTGroupName, grp.MST)
            : grp.InvoiceTGroupBody;
        return BizResult<string>.Success(body);
    }

    public Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> SaveReportbroTemplateAsync(ReportbroSaveRequest req, string actor = "web")
        => SaveOrImportTempGroupAsync(req, isImport: false, actor);

    public Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> ImportTempGroupJsonAsync(ReportbroSaveRequest req, string actor = "web")
        => SaveOrImportTempGroupAsync(req, isImport: true, actor);

    private async Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> SaveOrImportTempGroupAsync(
        ReportbroSaveRequest req, bool isImport, string actor)
    {
        var code = string.IsNullOrWhiteSpace(req.InvoiceTGroupCode)
            ? $"TGP.{(isImport ? "IMP" : "RB")}.{DateTime.UtcNow:yyMMddHHmmss}"
            : req.InvoiceTGroupCode.Trim();

        if (string.IsNullOrWhiteSpace(req.InvoiceTGroupName))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad(
                "ErridNTVAN.Invoice_TempGroup_Create_InvalidInvoiceTGroupName", "Tên loại mẫu hóa đơn không được để trống.");

        var vatType = string.IsNullOrWhiteSpace(req.VATType) ? "" : req.VATType.Trim();
        if (vatType is not ("1VAT" or "nVAT"))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad(
                "ErridNTVAN.Invoice_TempGroup_Create_InvalidVATType", "Loại hóa đơn VAT phải là '1VAT' hoặc 'nVAT'.");

        var specType = string.IsNullOrWhiteSpace(req.Spec_Prd_Type) ? "SPEC" : req.Spec_Prd_Type.Trim();
        if (specType is not ("SPEC" or "PROCDUCT_ID"))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad(
                "ErridNTVAN.Invoice_TempGroup_Create_InvalidSpec_Prd_Type", "Loại sản phẩm phải là 'SPEC' hoặc 'PROCDUCT_ID'.");

        var body = string.IsNullOrWhiteSpace(req.InvoiceTGroupBody)
            ? DefaultReportbroJson(req.InvoiceTGroupName.Trim(), req.MST)
            : req.InvoiceTGroupBody.Trim();

        if (body.StartsWith('{'))
        {
            try { using var doc = JsonDocument.Parse(body); }
            catch
            {
                return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad(
                    "ErridNTVAN.Invoice_TempGroup_Create", "Nội dung JSON ReportBro không đúng cú pháp.");
            }
        }

        if (await db.InvoiceTempGroups.AnyAsync(x => x.InvoiceTGroupCode == code))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad(
                "ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist", $"Mã loại mẫu '{code}' đã tồn tại.");

        var now = NowUtc();
        var mst = string.IsNullOrWhiteSpace(req.MST) ? "0106881234" : req.MST.Trim();
        var group = new InvoiceTempGroup
        {
            InvoiceTGroupCode = code,
            InvoiceTGroupName = req.InvoiceTGroupName.Trim(),
            MST = mst,
            VATType = vatType,
            Spec_Prd_Type = specType,
            FlagActive = req.FlagActive == "0" ? "0" : "1",
            TTType = string.IsNullOrWhiteSpace(req.TTType) ? "TT32" : req.TTType.Trim(),
            FilePathThumbnail = req.FilePathThumbnail?.Trim(),
            InvoiceTGroupBody = body,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.InvoiceTempGroups.Add(group);

        var fields = new List<InvoiceTempGroupField>();
        foreach (var f in (req.MasterFields ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            fields.Add(new InvoiceTempGroupField
            {
                InvoiceTGroupCode = code,
                DBFieldName = f.Trim(),
                NetworkID = "NET001",
                TCFType = "Master",
                FlagActive = "1",
                icf_InvoiceCustomFieldCode = f.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }
        foreach (var f in (req.DetailFields ?? new()).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            fields.Add(new InvoiceTempGroupField
            {
                InvoiceTGroupCode = code,
                DBFieldName = f.Trim(),
                NetworkID = "NET001",
                TCFType = "Detail",
                FlagActive = "1",
                idcf_InvoiceDtlCustomFieldCode = f.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }
        if (fields.Count > 0) db.InvoiceTempGroupFields.AddRange(fields);

        await db.SaveChangesAsync();
        return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Success((group, fields));
    }

    private static string DefaultReportbroJson(string title, string? mst) =>
        JsonSerializer.Serialize(new
        {
            version = 2,
            documentProperties = new { pageFormat = "A4", unit = "mm", orientation = "portrait" },
            parameters = new object[]
            {
                new { name = "MST", type = "string", testData = mst ?? "0106881234" },
                new { name = "TemplateTitle", type = "string", testData = title }
            },
            docElements = new object[]
            {
                new { elementType = "text", id = 1, content = title, x = 20, y = 20, width = 170, height = 20 }
            }
        });

    // ═════════════════════════════════════════════════════════════════════════
    // 3. Register/CustomerX201VAT
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<CustomerX201VatSummary> GetCustomerX201VatAsync(string? invoiceCode)
    {
        var query = db.InvoiceInvoices.AsNoTracking();
        InvoiceInvoice? inv = !string.IsNullOrWhiteSpace(invoiceCode)
            ? await query.FirstOrDefaultAsync(x => x.InvoiceCode == invoiceCode.Trim())
            : await query.OrderByDescending(x => x.itg_VATType == "1VAT").ThenBy(x => x.Id).FirstOrDefaultAsync();

        if (inv == null)
        {
            inv = new InvoiceInvoice
            {
                InvoiceCode = "INV1VAT-DEMO",
                FormNo = "01GTKT0/001",
                Sign = "LT/26E",
                InvoiceNo = "0000001",
                InvoiceDateUTC = DateTime.Today.ToString("yyyy-MM-dd"),
                MST = "0106881234",
                NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                NNTFullAdress = "Thị trấn Lâm Thao, Phú Thọ",
                CustomerNNTName = "Công ty TNHH Phân phối Minh Phát",
                CustomerMST = "0105556667",
                PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodName = "Tiền mặt / Chuyển khoản",
                itg_VATType = "1VAT"
            };
        }

        var dtls = await db.InvoiceInvoiceDtls.AsNoTracking()
            .Where(d => d.InvoiceCode == inv.InvoiceCode)
            .OrderBy(d => d.Idx)
            .ToListAsync();

        var sum = new CustomerX201VatSummary
        {
            Invoice = inv,
            Details = dtls,
            NguoiBanHang = (inv.NNTFullName ?? "CÔNG TY BÁN HÀNG").ToUpperInvariant()
        };

        foreach (var d in dtls)
        {
            var code = (d.VATRateCode ?? "").ToUpperInvariant();
            if (code is "KCT" or "NOTTAX")
            {
                sum.TienHHKhongChiuThue += d.ValInvoice;
                sum.TienThueKhongChiuThue += d.ValTax;
            }
            else if (d.VATRate == 0)
            {
                sum.TienHHThueSuat0 += d.ValInvoice;
                sum.TienThueThueSuat0 += d.ValTax;
            }
            else if (d.VATRate == 5)
            {
                sum.TienHHThueSuat5 += d.ValInvoice;
                sum.TienThueThueSuat5 += d.ValTax;
            }
            else
            {
                sum.TienHHThueSuat10 += d.ValInvoice;
                sum.TienThueThueSuat10 += d.ValTax;
            }
        }

        if (dtls.Count == 0)
        {
            sum.TienHHThueSuat10 = inv.TotalValInvoice;
            sum.TienThueThueSuat10 = inv.TotalValVAT;
        }

        sum.TongTienChuaThue = inv.TotalValInvoice > 0
            ? inv.TotalValInvoice
            : sum.TienHHKhongChiuThue + sum.TienHHThueSuat0 + sum.TienHHThueSuat5 + sum.TienHHThueSuat10;
        sum.TongTienThue = inv.TotalValVAT > 0
            ? inv.TotalValVAT
            : sum.TienThueKhongChiuThue + sum.TienThueThueSuat0 + sum.TienThueThueSuat5 + sum.TienThueThueSuat10;
        sum.TongTienCoThue = inv.TotalValPmt > 0 ? inv.TotalValPmt : sum.TongTienChuaThue + sum.TongTienThue;
        sum.SoTienBangChu = NumberToVietnameseWords((long)Math.Round(sum.TongTienCoThue));
        return sum;
    }

    private static string NumberToVietnameseWords(long number)
    {
        if (number <= 0) return "Không đồng";
        string[] digits = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        string[] scales = { "", " nghìn", " triệu", " tỷ" };
        var parts = new List<string>();
        int scaleIdx = 0;
        long n = number;
        while (n > 0 && scaleIdx < scales.Length)
        {
            int grp = (int)(n % 1000);
            if (grp > 0)
            {
                int h = grp / 100, t = (grp % 100) / 10, u = grp % 10;
                var seg = new List<string>();
                if (h > 0 || n >= 1000) seg.Add($"{digits[h]} trăm");
                if (t == 0 && u > 0 && (h > 0 || n >= 1000)) seg.Add("lẻ");
                else if (t == 1) seg.Add("mười");
                else if (t > 1) seg.Add($"{digits[t]} mươi");
                if (u == 1 && t > 1) seg.Add("mốt");
                else if (u == 5 && t >= 1) seg.Add("lăm");
                else if (u > 0) seg.Add(digits[u]);
                parts.Insert(0, string.Join(" ", seg) + scales[scaleIdx]);
            }
            n /= 1000;
            scaleIdx++;
        }
        var text = string.Join(" ", parts).Trim();
        return char.ToUpper(text[0]) + text[1..] + " đồng";
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 4 & 5. Account/Forget & Register/ForgetPassword
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<PasswordResetLog>> ListPasswordResetLogsAsync(string? q)
    {
        var query = db.PasswordResetLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.Email, pat)
                                  || EF.Functions.Like(x.ResetCode, pat)
                                  || (x.MST != null && EF.Functions.Like(x.MST, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<PasswordResetLog>> RequestAccountForgetAsync(AccountForgetRequest req, string actor = "web")
    {
        var email = (req.Email ?? "").Trim();
        var mst = (req.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(email) || !EmailRx.IsMatch(email))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", "Email không hợp lệ hoặc bị bỏ trống.");
        if (string.IsNullOrWhiteSpace(mst))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Mst_NNT_Create_InvalidNNTCode", "Mã số thuế không được để trống.");

        var nnt = await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync(x => x.MST == mst);
        if (nnt == null)
            return BizResult<PasswordResetLog>.Missing("ErridNTVAN.Mst_NNT_CheckDB_NNTNotFound", $"Không tìm thấy đơn vị với MST '{mst}'.");

        var emailLower = email.ToLowerInvariant();
        var user = await db.SysUsers.AsNoTracking()
            .FirstOrDefaultAsync(u => (u.EMail != null && u.EMail.ToLower() == emailLower)
                                   || u.UserCode.ToLower() == emailLower);
        if (user == null)
            return BizResult<PasswordResetLog>.Missing("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản với email '{email}'.");
        if (!string.IsNullOrWhiteSpace(user.MST) && !string.Equals(user.MST, mst, StringComparison.OrdinalIgnoreCase))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Sys_User_Login_InvalidInosUser", $"Tài khoản '{email}' không thuộc mã số thuế '{mst}'.");

        return await CreateResetLogAsync(email, mst, user.UserCode, "Account/Forget", actor);
    }

    public async Task<BizResult<PasswordResetLog>> RequestForgetPasswordAsync(ForgetPasswordRequest req, string actor = "web")
    {
        var email = (req.Email ?? "").Trim();
        if (string.IsNullOrWhiteSpace(email) || !EmailRx.IsMatch(email))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", "Email không hợp lệ hoặc bị bỏ trống.");

        var emailLower = email.ToLowerInvariant();
        var user = await db.SysUsers.AsNoTracking()
            .FirstOrDefaultAsync(u => (u.EMail != null && u.EMail.ToLower() == emailLower)
                                   || u.UserCode.ToLower() == emailLower);
        if (user == null)
            return BizResult<PasswordResetLog>.Missing("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản với email '{email}'.");

        return await CreateResetLogAsync(email, user.MST, user.UserCode, "Register/ForgetPassword", actor);
    }

    private async Task<BizResult<PasswordResetLog>> CreateResetLogAsync(string email, string? mst, string userCode, string screen, string actor)
    {
        var now = NowUtc();
        var log = new PasswordResetLog
        {
            ResetCode = $"RST{DateTime.UtcNow:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            Email = email,
            MST = mst,
            UserCode = userCode,
            SourceScreen = screen,
            Status = "PENDING",
            CreatedDTimeUTC = now,
            ExpiresDTimeUTC = DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss"),
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.PasswordResetLogs.Add(log);
        await db.SaveChangesAsync();
        return BizResult<PasswordResetLog>.Success(log);
    }

    public async Task<BizResult<PasswordResetLog>> CompletePasswordResetAsync(CompleteResetPasswordRequest req, string actor = "web")
    {
        var code = (req.ResetCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Sys_User_Login_InvalidAccessToken", "Mã xác nhận đặt lại mật khẩu không được trống.");
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 6)
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Sys_User_Login_InvalidInosUser", "Mật khẩu mới phải có ít nhất 6 ký tự.");
        if (req.NewPassword != req.ConfirmPassword)
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Sys_User_Login_InvalidInosUser", "Xác nhận mật khẩu mới không khớp.");

        if (TenantContext.IsBlockedSampleKey(req.NewPassword))
            return BizResult<PasswordResetLog>.Bad("ErridNTVAN.Sys_User_Login_InvalidInosUser", StampPassword.BlockedMessage);

        var log = await db.PasswordResetLogs.FirstOrDefaultAsync(x => x.ResetCode == code);
        if (log == null)
            return BizResult<PasswordResetLog>.Missing("ErridNTVAN.Sys_User_Login_InvalidAccessToken", $"Không tìm thấy yêu cầu đặt lại mật khẩu '{code}'.");

        var user = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == log.UserCode);
        if (user == null)
            return BizResult<PasswordResetLog>.Missing("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Không tìm thấy tài khoản cần đặt lại mật khẩu.");

        var now = NowUtc();
        user.UserPassword = StampPassword.Hash(req.NewPassword);
        user.LogLUDTimeUTC = now;
        user.LogLUBy = actor;
        log.Status = "COMPLETED";
        log.LogLUDTimeUTC = now;
        log.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<PasswordResetLog>.Success(log);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 6. Register/GenerateQRCode
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<GeneratedQrCode>> ListQrCodesAsync(string? q)
    {
        var query = db.GeneratedQrCodes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.QrContent, pat)
                                  || (x.RefCode != null && EF.Functions.Like(x.RefCode, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<GeneratedQrCode>> GenerateQrCodeAsync(string qrContent, string? refType, string? refCode, string actor = "web")
    {
        var content = (qrContent ?? "").Trim();
        if (string.IsNullOrWhiteSpace(content))
            return BizResult<GeneratedQrCode>.Bad("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", "Chuỗi nội dung tạo mã QR không được để trống.");

        var row = new GeneratedQrCode
        {
            QrContent = content,
            QrCodeBase64 = QrService.DataUri(content, 6),
            RefType = string.IsNullOrWhiteSpace(refType) ? "CUSTOM" : refType.Trim(),
            RefCode = refCode?.Trim(),
            CreatedDTimeUTC = NowUtc(),
            CreatedBy = actor
        };
        db.GeneratedQrCodes.Add(row);
        await db.SaveChangesAsync();
        return BizResult<GeneratedQrCode>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteQrCodeAsync(int id)
    {
        var row = await db.GeneratedQrCodes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Không tìm thấy mã QR cần xóa.");
        db.GeneratedQrCodes.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 7. Sys_Access/GetFunction
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<SysObject>> ListMenuObjectsAsync()
        => await db.SysObjects.AsNoTracking()
            .Where(x => x.ObjectType == "MENU" && x.FlagActive == "1")
            .OrderBy(x => x.ObjectCode)
            .ToListAsync();

    public async Task<List<SysObject>> ListFuncObjectsAsync(string? keyword)
    {
        var query = db.SysObjects.AsNoTracking().Where(x => x.ObjectType == "FUNC" && x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{keyword.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ObjectCode, pat) || EF.Functions.Like(x.ObjectName, pat));
        }
        return await query.OrderBy(x => x.ObjectCode).AsNoTracking().ToListAsync();
    }

    public async Task<List<string>> GetMenuFuncCodesAsync(string menuCode)
    {
        var m = (menuCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m)) return new();
        return await db.SysObjectFunctions.AsNoTracking()
            .Where(x => x.MenuCode == m)
            .OrderBy(x => x.FuncCode)
            .Select(x => x.FuncCode)
            .ToListAsync();
    }

    public async Task<BizResult<List<string>>> SaveMenuFunctionsAsync(SaveMenuFunctionsRequest req, string actor = "web")
    {
        var menuCode = (req.MenuCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(menuCode))
            return BizResult<List<string>>.Bad("ErridNTVAN.Sys_Object_CheckDB_ObjectCodeNotFound", "Mã Menu không được để trống.");

        var menuObj = await db.SysObjects.AsNoTracking().FirstOrDefaultAsync(x => x.ObjectCode == menuCode && x.ObjectType == "MENU");
        if (menuObj == null)
            return BizResult<List<string>>.Missing("ErridNTVAN.Sys_Object_CheckDB_ObjectCodeNotFound", $"Không tìm thấy Menu '{menuCode}'.");

        var validFuncs = await db.SysObjects.AsNoTracking()
            .Where(x => x.ObjectType == "FUNC" && x.FlagActive == "1")
            .Select(x => x.ObjectCode)
            .ToListAsync();
        var validSet = new HashSet<string>(validFuncs, StringComparer.OrdinalIgnoreCase);

        var selectedSet = new HashSet<string>(
            (req.FuncCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c) && validSet.Contains(c.Trim())).Select(c => c.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var existingRows = await db.SysObjectFunctions.Where(x => x.MenuCode == menuCode).ToListAsync();
        var finalCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (req.Scoped || req.VisibleFuncCodes != null)
        {
            // Anti-wipe khi lọc keyword (kể cả khi 0 dòng hiển thị): giữ nguyên những FUNC không nằm trong tập hiển thị hiện tại
            var visibleSet = new HashSet<string>(
                (req.VisibleFuncCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()),
                StringComparer.OrdinalIgnoreCase);
            foreach (var r in existingRows)
            {
                if (!visibleSet.Contains(r.FuncCode))
                    finalCodes.Add(r.FuncCode);
            }
        }
        foreach (var c in selectedSet) finalCodes.Add(c);

        db.SysObjectFunctions.RemoveRange(existingRows);
        var now = NowUtc();
        foreach (var fc in finalCodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            db.SysObjectFunctions.Add(new SysObjectFunction
            {
                MenuCode = menuCode,
                FuncCode = fc,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }
        await db.SaveChangesAsync();

        // Recompute union MENU+BUTTON+FUNC cho tất cả nhóm đang được gán menuCode
        var affectedGroups = await db.SysAccesses.AsNoTracking()
            .Where(x => x.ObjectCode == menuCode)
            .Select(x => x.GroupCode)
            .Distinct()
            .ToListAsync();
        foreach (var g in affectedGroups)
            await RecomputeGroupAccessUnionInternalAsync(g, menuButtonOverride: null, actor);

        return BizResult<List<string>>.Success(finalCodes.OrderBy(x => x).ToList());
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 8 & 9. Sys_Group/GetSysObject & Sys_Group/GetSysUser
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<SysGroup>> ListGroupsAsync(string? q)
    {
        var query = db.SysGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.GroupCode, pat) || EF.Functions.Like(x.GroupName, pat));
        }
        return await query.OrderBy(x => x.GroupCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<SysGroup>> CreateGroupAsync(SysGroup input, string actor = "web")
    {
        var code = (input.GroupCode ?? "").Trim();
        var name = (input.GroupName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<SysGroup>.Bad("ErridNTVAN.Sys_Group_Create_InvalidGroupCode", "Mã nhóm người dùng không được trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<SysGroup>.Bad("ErridNTVAN.Sys_Group_Create_InvalidGroupName", "Tên nhóm người dùng không được trống.");
        if (await db.SysGroups.AnyAsync(x => x.GroupCode == code))
            return BizResult<SysGroup>.Bad("ErridNTVAN.Sys_Group_CheckDB_GroupCodeExist", $"Nhóm người dùng '{code}' đã tồn tại.");

        var row = new SysGroup
        {
            GroupCode = code,
            GroupName = name,
            FlagActive = input.FlagActive == "0" ? "0" : "1",
            MST = string.IsNullOrWhiteSpace(input.MST) ? "0106881234" : input.MST.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.SysGroups.Add(row);
        await db.SaveChangesAsync();
        return BizResult<SysGroup>.Success(row);
    }

    public async Task<BizResult<SysGroup>> UpdateGroupAsync(int id, SysGroupPatch patch, string actor = "web")
    {
        var row = await db.SysGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<SysGroup>.Missing("ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", "Không tìm thấy nhóm người dùng.");
        if (patch.GroupName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.GroupName))
                return BizResult<SysGroup>.Bad("ErridNTVAN.Sys_Group_Update_InvalidGroupName", "Tên nhóm người dùng không được trống.");
            row.GroupName = patch.GroupName.Trim();
        }
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive == "0" ? "0" : "1";
        if (patch.MST != null) row.MST = patch.MST.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysGroup>.Success(row);
    }

    // Lọc bắt buộc ObjectType != "FUNC" cho màn GetSysObject
    public async Task<List<SysObject>> ListNonFuncObjectsAsync(string? keyword)
    {
        var query = db.SysObjects.AsNoTracking().Where(x => x.ObjectType != "FUNC" && x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{keyword.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ObjectCode, pat) || EF.Functions.Like(x.ObjectName, pat));
        }
        return await query.OrderBy(x => x.ObjectType).ThenBy(x => x.ObjectCode).AsNoTracking().ToListAsync();
    }

    public async Task<List<SysAccess>> GetGroupAccessesAsync(string groupCode)
    {
        var g = (groupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(g)) return new();
        return await db.SysAccesses.AsNoTracking()
            .Where(x => x.GroupCode == g)
            .OrderBy(x => x.so_ObjectType)
            .ThenBy(x => x.ObjectCode)
            .ToListAsync();
    }

    public async Task<BizResult<List<SysAccess>>> SaveGroupObjectsAsync(SaveGroupObjectsRequest req, string actor = "web")
    {
        var groupCode = (req.GroupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(groupCode))
            return BizResult<List<SysAccess>>.Bad("ErridNTVAN.Sys_Group_Create_InvalidGroupCode", "Mã nhóm người dùng không được trống.");
        if (!await db.SysGroups.AnyAsync(g => g.GroupCode == groupCode))
            return BizResult<List<SysAccess>>.Missing("ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{groupCode}'.");

        // Chỉ chấp nhận ObjectType != "FUNC" (MENU + BUTTON) làm input từ màn GetSysObject
        var nonFuncCodes = await db.SysObjects.AsNoTracking()
            .Where(x => x.ObjectType != "FUNC" && x.FlagActive == "1")
            .Select(x => x.ObjectCode)
            .ToListAsync();
        var nonFuncSet = new HashSet<string>(nonFuncCodes, StringComparer.OrdinalIgnoreCase);

        var selectedSet = new HashSet<string>(
            (req.ObjectCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c) && nonFuncSet.Contains(c.Trim())).Select(c => c.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var existingMenuButtons = await db.SysAccesses.AsNoTracking()
            .Where(x => x.GroupCode == groupCode && x.so_ObjectType != "FUNC")
            .Select(x => x.ObjectCode)
            .ToListAsync();

        var finalMenuButtons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (req.Scoped || req.VisibleObjectCodes != null)
        {
            // Anti-wipe khi lọc keyword (kể cả khi 0 dòng hiển thị): giữ nguyên MENU/BUTTON nằm ngoài visibleObjectCodes
            var visibleSet = new HashSet<string>(
                (req.VisibleObjectCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()),
                StringComparer.OrdinalIgnoreCase);
            foreach (var code in existingMenuButtons)
            {
                if (!visibleSet.Contains(code) && nonFuncSet.Contains(code))
                    finalMenuButtons.Add(code);
            }
        }
        foreach (var code in selectedSet) finalMenuButtons.Add(code);

        var unionRows = await RecomputeGroupAccessUnionInternalAsync(groupCode, finalMenuButtons, actor);
        return BizResult<List<SysAccess>>.Success(unionRows);
    }

    private async Task<List<SysAccess>> RecomputeGroupAccessUnionInternalAsync(
        string groupCode, HashSet<string>? menuButtonOverride, string actor)
    {
        var allObjects = await db.SysObjects.AsNoTracking().ToDictionaryAsync(x => x.ObjectCode, StringComparer.OrdinalIgnoreCase);
        var currentAccesses = await db.SysAccesses.Where(x => x.GroupCode == groupCode).ToListAsync();

        var baseMenuButtons = menuButtonOverride ?? new HashSet<string>(
            currentAccesses.Where(x => x.so_ObjectType != "FUNC"
                                    && allObjects.TryGetValue(x.ObjectCode, out var obj)
                                    && obj.ObjectType != "FUNC")
                           .Select(x => x.ObjectCode),
            StringComparer.OrdinalIgnoreCase);

        var selectedMenus = baseMenuButtons
            .Where(c => allObjects.TryGetValue(c, out var obj) && obj.ObjectType == "MENU")
            .ToList();

        var mappedFuncs = selectedMenus.Count == 0
            ? new List<string>()
            : await db.SysObjectFunctions.AsNoTracking()
                .Where(f => selectedMenus.Contains(f.MenuCode))
                .Select(f => f.FuncCode)
                .Distinct()
                .ToListAsync();

        // Union MENU + BUTTON + FUNC (loại trùng)
        var unionCodes = new HashSet<string>(baseMenuButtons, StringComparer.OrdinalIgnoreCase);
        foreach (var fc in mappedFuncs)
        {
            if (allObjects.ContainsKey(fc)) unionCodes.Add(fc);
        }

        db.SysAccesses.RemoveRange(currentAccesses);
        var now = NowUtc();
        var nextRows = new List<SysAccess>();
        foreach (var code in unionCodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            if (!allObjects.TryGetValue(code, out var obj)) continue;
            var row = new SysAccess
            {
                GroupCode = groupCode,
                ObjectCode = obj.ObjectCode,
                so_ObjectCode = obj.ObjectCode,
                so_ObjectName = obj.ObjectName,
                so_ServiceCode = obj.ServiceCode,
                so_ObjectType = obj.ObjectType,
                so_FlagExecModal = obj.FlagExecModal,
                so_FlagActive = obj.FlagActive,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            nextRows.Add(row);
            db.SysAccesses.Add(row);
        }
        await db.SaveChangesAsync();
        return nextRows;
    }

    public async Task<List<SysUser>> ListUsersForGroupAsync(string? keyword)
    {
        var query = db.SysUsers.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{keyword.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.UserCode, pat)
                                  || EF.Functions.Like(x.UserName, pat)
                                  || (x.EMail != null && EF.Functions.Like(x.EMail, pat)));
        }
        return await query.OrderBy(x => x.UserCode).AsNoTracking().ToListAsync();
    }

    public async Task<List<SysUserInGroup>> GetUsersInGroupAsync(string groupCode)
    {
        var g = (groupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(g)) return new();
        return await db.SysUserInGroups.AsNoTracking()
            .Where(x => x.GroupCode == g)
            .OrderBy(x => x.UserCode)
            .ToListAsync();
    }

    public async Task<BizResult<List<SysUserInGroup>>> SaveGroupUsersAsync(SaveGroupUsersRequest req, string actor = "web")
    {
        var groupCode = (req.GroupCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(groupCode))
            return BizResult<List<SysUserInGroup>>.Bad("ErridNTVAN.Sys_Group_Create_InvalidGroupCode", "Mã nhóm người dùng không được trống.");
        var grp = await db.SysGroups.AsNoTracking().FirstOrDefaultAsync(g => g.GroupCode == groupCode);
        if (grp == null)
            return BizResult<List<SysUserInGroup>>.Missing("ErridNTVAN.Sys_Group_CheckDB_GroupCodeNotFound", $"Không tìm thấy nhóm '{groupCode}'.");

        var usersByCode = await db.SysUsers.AsNoTracking().ToDictionaryAsync(u => u.UserCode, StringComparer.OrdinalIgnoreCase);
        var selectedSet = new HashSet<string>(
            (req.UserCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c) && usersByCode.ContainsKey(c.Trim())).Select(c => c.Trim()),
            StringComparer.OrdinalIgnoreCase);

        var existingRows = await db.SysUserInGroups.Where(x => x.GroupCode == groupCode).ToListAsync();
        var finalUserCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (req.Scoped || req.VisibleUserCodes != null)
        {
            // Anti-wipe khi lọc keyword (kể cả khi 0 dòng hiển thị): giữ nguyên user nằm ngoài kết quả lọc
            var visibleSet = new HashSet<string>(
                (req.VisibleUserCodes ?? new()).Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()),
                StringComparer.OrdinalIgnoreCase);
            foreach (var r in existingRows)
            {
                if (!visibleSet.Contains(r.UserCode))
                    finalUserCodes.Add(r.UserCode);
            }
        }
        foreach (var uc in selectedSet) finalUserCodes.Add(uc);

        db.SysUserInGroups.RemoveRange(existingRows);
        var now = NowUtc();
        var nextRows = new List<SysUserInGroup>();
        foreach (var uc in finalUserCodes.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            if (!usersByCode.TryGetValue(uc, out var u)) continue;
            var row = new SysUserInGroup
            {
                GroupCode = groupCode,
                UserCode = u.UserCode,
                MST = u.MST ?? grp.MST,
                su_UserCode = u.UserCode,
                su_UserName = u.UserName,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            nextRows.Add(row);
            db.SysUserInGroups.Add(row);
        }
        await db.SaveChangesAsync();
        return BizResult<List<SysUserInGroup>>.Success(nextRows);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 11. Invoice_Invoice/InvoiceOut (Invoice_InvoiceInput)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<PagedResult<InvoiceInvoiceInput>> SearchInvoiceInputsAsync(InvoiceInputSearchFilter f)
    {
        var q = db.InvoiceInvoiceInputs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.CustomerMST))
        {
            var cm = f.CustomerMST.Trim();
            q = q.Where(x => x.CustomerMST == cm);
        }
        if (!string.IsNullOrWhiteSpace(f.MST))
        {
            var pat = $"%{f.MST.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.MST, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.NNTFullName))
        {
            var pat = $"%{f.NNTFullName.Trim()}%";
            q = q.Where(x => x.NNTFullName != null && EF.Functions.Like(x.NNTFullName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.FormNo))
        {
            var fn = f.FormNo.Trim();
            q = q.Where(x => x.FormNo == fn);
        }
        if (!string.IsNullOrWhiteSpace(f.Sign))
        {
            var sg = f.Sign.Trim();
            q = q.Where(x => x.Sign == sg);
        }
        if (!string.IsNullOrWhiteSpace(f.InvoiceNo))
        {
            var ino = f.InvoiceNo.Trim();
            q = q.Where(x => x.InvoiceNo == ino);
        }
        if (!string.IsNullOrWhiteSpace(f.InvoiceCode))
        {
            var ic = f.InvoiceCode.Trim();
            q = q.Where(x => x.InvoiceCode == ic);
        }
        if (!string.IsNullOrWhiteSpace(f.NgayHdFrom))
        {
            var from = f.NgayHdFrom.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, from) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.NgayHdTo))
        {
            var to = f.NgayHdTo.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, to) <= 0);
        }

        var rc = f.RecordCount <= 0 ? 10 : f.RecordCount;
        var total = await q.CountAsync();
        var pc = total == 0 ? 0 : (total % rc == 0 ? total / rc : total / rc + 1);
        var page = f.Page < 0 ? 0 : (pc > 0 && f.Page >= pc ? pc - 1 : f.Page);
        var items = await q.OrderByDescending(x => x.Id).Skip(page * rc).Take(rc).AsNoTracking().ToListAsync();

        return new PagedResult<InvoiceInvoiceInput>
        {
            Items = items,
            PageIndex = page,
            PageSize = rc,
            ItemCount = total,
            PageCount = pc
        };
    }

    public async Task<BizResult<(InvoiceInvoiceInput Invoice, List<InvoiceInvoiceInputDtl> Details)>> CreateInvoiceInputAsync(
        InvoiceInputCreateDto dto, string actor = "web")
    {
        var inv = dto.Invoice ?? new InvoiceInvoiceInput();
        var code = string.IsNullOrWhiteSpace(inv.InvoiceCode)
            ? $"INVIN{DateTime.UtcNow:yyyyMMddHHmmss}"
            : inv.InvoiceCode.Trim();

        if (await db.InvoiceInvoiceInputs.AnyAsync(x => x.InvoiceCode == code))
            return BizResult<(InvoiceInvoiceInput, List<InvoiceInvoiceInputDtl>)>.Bad(
                "ErridNTVAN.Invoice_InvoiceInput_CheckDB_InvoiceExist", $"Hóa đơn đầu vào '{code}' đã tồn tại.");
        if (dto.Details == null || dto.Details.Count == 0)
            return BizResult<(InvoiceInvoiceInput, List<InvoiceInvoiceInputDtl>)>.Bad(
                "ErridNTVAN.Invoice_InvoiceInput_SaveX_Input_InvoiceDtlTblNotFound", "Hóa đơn đầu vào phải có ít nhất 1 dòng hàng hóa.");

        var now = NowUtc();
        decimal sumInv = 0m, sumVat = 0m, g5 = 0m, v5 = 0m, g10 = 0m, v10 = 0m;
        var dtls = new List<InvoiceInvoiceInputDtl>();
        int idx = 1;
        foreach (var d in dto.Details)
        {
            var spec = (d.SpecCode ?? d.ProductID ?? d.SpecName ?? "").Trim();
            if (string.IsNullOrWhiteSpace(spec))
                return BizResult<(InvoiceInvoiceInput, List<InvoiceInvoiceInputDtl>)>.Bad(
                    "ErridNTVAN.Invoice_InvoiceInput_SaveX_Input_InvoiceDtlTblInvalid", "Dòng hàng hóa thiếu mã/tên hàng hóa.");
            var qty = d.Qty <= 0 ? 1 : d.Qty;
            var valInv = d.ValInvoice > 0 ? d.ValInvoice : Math.Round(qty * d.UnitPrice - d.ValDiscount, 2);
            var valTax = d.ValTax > 0 ? d.ValTax : Math.Round(valInv * d.VATRate / 100m, 2);
            sumInv += valInv;
            sumVat += valTax;
            if (d.VATRate == 5) { g5 += valInv; v5 += valTax; }
            else if (d.VATRate == 10) { g10 += valInv; v10 += valTax; }

            dtls.Add(new InvoiceInvoiceInputDtl
            {
                InvoiceCode = code,
                Idx = idx++,
                NetworkID = string.IsNullOrWhiteSpace(inv.NetworkID) ? "NET001" : inv.NetworkID.Trim(),
                SpecCode = spec,
                SpecName = (d.SpecName ?? d.ProductName ?? spec).Trim(),
                ProductID = (d.ProductID ?? spec).Trim(),
                ProductName = (d.ProductName ?? d.SpecName ?? spec).Trim(),
                VATRateCode = string.IsNullOrWhiteSpace(d.VATRateCode) ? $"VAT{(int)d.VATRate}" : d.VATRateCode.Trim(),
                VATRate = d.VATRate,
                UnitCode = string.IsNullOrWhiteSpace(d.UnitCode) ? "CAI" : d.UnitCode.Trim(),
                UnitName = string.IsNullOrWhiteSpace(d.UnitName) ? "Cái" : d.UnitName.Trim(),
                UnitPrice = d.UnitPrice,
                Qty = qty,
                ValDiscount = d.ValDiscount,
                ValInvoice = valInv,
                ValTax = valTax,
                InvoiceDtlStatus = "ACTIVE",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }

        inv.InvoiceCode = code;
        inv.MST = string.IsNullOrWhiteSpace(inv.MST) ? "0106717566" : inv.MST.Trim();
        inv.CustomerMST = string.IsNullOrWhiteSpace(inv.CustomerMST) ? "0106881234" : inv.CustomerMST.Trim();
        inv.NetworkID = string.IsNullOrWhiteSpace(inv.NetworkID) ? "NET001" : inv.NetworkID.Trim();
        inv.FormNo = string.IsNullOrWhiteSpace(inv.FormNo) ? "01GTKT0/001" : inv.FormNo.Trim();
        inv.Sign = string.IsNullOrWhiteSpace(inv.Sign) ? "IN/26E" : inv.Sign.Trim();
        inv.InvoiceDateUTC = string.IsNullOrWhiteSpace(inv.InvoiceDateUTC) ? DateTime.Today.ToString("yyyy-MM-dd") : inv.InvoiceDateUTC.Trim();
        inv.SourceInvoiceCode ??= "INVOICEIN";
        inv.PaymentMethodCode ??= "TM/CK";
        inv.mpm_PaymentMethodCode ??= inv.PaymentMethodCode;
        inv.mpm_PaymentMethodName ??= "Tiền mặt / Chuyển khoản";
        inv.TotalValInvoice = sumInv;
        inv.TotalValVAT = sumVat;
        inv.TotalValPmt = sumInv + sumVat;
        inv.ValGoodsVAT5 = g5;
        inv.ValVAT5 = v5;
        inv.ValGoodsVAT10 = g10;
        inv.ValVAT10 = v10;
        inv.InvoiceStatus = string.IsNullOrWhiteSpace(inv.InvoiceStatus) ? "ISSUED" : inv.InvoiceStatus.Trim();
        inv.CreateDTimeUTC = now;
        inv.CreateBy = actor;
        inv.LogLUDTimeUTC = now;
        inv.LogLUBy = actor;

        db.InvoiceInvoiceInputs.Add(inv);
        db.InvoiceInvoiceInputDtls.AddRange(dtls);
        await db.SaveChangesAsync();
        return BizResult<(InvoiceInvoiceInput, List<InvoiceInvoiceInputDtl>)>.Success((inv, dtls));
    }

    public async Task<BizResult<InvoiceInvoiceInput>> UpdateInvoiceInputAsync(int id, InvoiceInputPatch patch, string actor = "web")
    {
        var row = await db.InvoiceInvoiceInputs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<InvoiceInvoiceInput>.Missing("ErridNTVAN.Invoice_InvoiceInput_CheckDB_InvoiceNotFound", "Không tìm thấy hóa đơn đầu vào.");

        if (patch.FormNo != null) row.FormNo = patch.FormNo.Trim();
        if (patch.Sign != null) row.Sign = patch.Sign.Trim();
        if (patch.InvoiceNo != null) row.InvoiceNo = patch.InvoiceNo.Trim();
        if (patch.InvoiceDateUTC != null) row.InvoiceDateUTC = patch.InvoiceDateUTC.Trim();
        if (patch.NNTFullName != null) row.NNTFullName = patch.NNTFullName.Trim();
        if (patch.CustomerNNTName != null) row.CustomerNNTName = patch.CustomerNNTName.Trim();
        if (patch.CustomerNNTAddress != null) row.CustomerNNTAddress = patch.CustomerNNTAddress.Trim();
        if (patch.PaymentMethodCode != null) row.PaymentMethodCode = patch.PaymentMethodCode.Trim();
        if (patch.mpm_PaymentMethodName != null) row.mpm_PaymentMethodName = patch.mpm_PaymentMethodName.Trim();
        if (patch.InvoiceStatus != null) row.InvoiceStatus = patch.InvoiceStatus.Trim();
        if (patch.InvoicePDFFilePath != null) row.InvoicePDFFilePath = patch.InvoicePDFFilePath.Trim();
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();

        row.LUDTimeUTC = NowUtc();
        row.LUBy = actor;
        row.LogLUDTimeUTC = row.LUDTimeUTC;
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvoiceInvoiceInput>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteInvoiceInputAsync(int id)
    {
        var row = await db.InvoiceInvoiceInputs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Invoice_InvoiceInput_CheckDB_InvoiceNotFound", "Không tìm thấy hóa đơn đầu vào.");

        var dtls = await db.InvoiceInvoiceInputDtls.Where(d => d.InvoiceCode == row.InvoiceCode).ToListAsync();
        db.InvoiceInvoiceInputDtls.RemoveRange(dtls);
        db.InvoiceInvoiceInputs.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 12. Mst_NNT/ListNNT
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<MstDealer>> ListDealersAsync()
        => await db.MstDealers.AsNoTracking().OrderBy(d => d.DLCode).ToListAsync();

    public async Task<PagedResult<MstNNT>> SearchNNTsAdminAsync(MstNntListFilter f)
    {
        var q = db.MstNNTs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DLCode))
        {
            var dl = f.DLCode.Trim();
            q = q.Where(x => x.DLCode == dl);
        }
        if (!string.IsNullOrWhiteSpace(f.MST))
        {
            var pat = $"%{f.MST.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.MST, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.NNTFullName))
        {
            var pat = $"%{f.NNTFullName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.NNTFullName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.ContactEmail))
        {
            var pat = $"%{f.ContactEmail.Trim()}%";
            q = q.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.ContactPhone))
        {
            var pat = $"%{f.ContactPhone.Trim()}%";
            q = q.Where(x => (x.ContactPhone != null && EF.Functions.Like(x.ContactPhone, pat))
                          || (x.NNTMobile != null && EF.Functions.Like(x.NNTMobile, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var rc = f.RecordCount <= 0 ? 10 : f.RecordCount;
        var total = await q.CountAsync();
        var pc = total == 0 ? 0 : (total % rc == 0 ? total / rc : total / rc + 1);
        var page = f.Page < 0 ? 0 : (pc > 0 && f.Page >= pc ? pc - 1 : f.Page);
        var items = await q.OrderByDescending(x => x.Id).Skip(page * rc).Take(rc).AsNoTracking().ToListAsync();

        return new PagedResult<MstNNT>
        {
            Items = items,
            PageIndex = page,
            PageSize = rc,
            ItemCount = total,
            PageCount = pc
        };
    }
}
