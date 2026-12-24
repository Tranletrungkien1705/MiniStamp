using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 4 — Service & Partial Patch DTOs (12 màn hình 1:1)
// ═════════════════════════════════════════════════════════════════════════════

public class ContactInquiryPatch
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? MST { get; set; }
    public string? Subject { get; set; }
    public string? Message { get; set; }
    public string? Status { get; set; }
}

public class MstCustomerNNTPatch
{
    public string? NetworkID { get; set; }
    public string? AccCenterCode { get; set; }
    public string? CustomerNNTName { get; set; }
    public string? CustomerNNTType { get; set; }
    public string? CustomerNNTAddress { get; set; }
    public string? CustomerNNTEmail { get; set; }
    public string? CustomerNNTPhone { get; set; }
    public string? CustomerNNTFax { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? CustomerNNTDOB { get; set; }
    public string? CustomerMST { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? AccNo { get; set; }
    public string? BankName { get; set; }
    public string? GovIDType { get; set; }
    public string? GovID { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? mp_ProvinceName { get; set; }
    public string? md_DistrictName { get; set; }
}

public class MstCTEPatch
{
    public string? NetworkID { get; set; }
    public string? CTEDesc { get; set; }
    public string? TplNWType { get; set; }
    public string? TplVECode { get; set; }
    public string? APIsLink { get; set; }
    public string? FlagActive { get; set; }
    public string? mtve_TplVEDetail { get; set; }
}

public class MstKDEPatch
{
    public string? KDEDesc { get; set; }
    public string? DataType { get; set; }
    public string? RefNoList { get; set; }
    public string? TplNWType { get; set; }
    public string? FlagList { get; set; }
    public string? FlagQuery { get; set; }
    public string? FlagActive { get; set; }
}

public class EventSaveInput
{
    public EventEvent Event { get; set; } = new();
    public List<EventEventSpec> Specs { get; set; } = new();
}

public class EventPatch
{
    public string? GLNOrgCode { get; set; }
    public string? GLNOrgName { get; set; }
    public string? GPSLat { get; set; }
    public string? GPSLong { get; set; }
    public string? EventStatus { get; set; }
    public string? Remark { get; set; }
    public List<EventEventSpec>? Specs { get; set; }
}

public class CteKdeMappingItem
{
    public string KDECode { get; set; } = "";
    public string? FlagKey { get; set; } = "0";
    public string? FlagOSOrgView { get; set; } = "1";
}

public class CksSignSubmitRequest
{
    public int? Id { get; set; }
    public string? MST { get; set; }
    public string ServiceStopReason { get; set; } = "1";
    public string? ServiceStopDetails { get; set; }
    public string? ReqStopDate { get; set; }
    public string? FlagKKTDT { get; set; } = "1";
    public string? ContentSigned { get; set; }
}

public class OrdOrderTempItemPatch
{
    public decimal? QtyOrd { get; set; }
    public decimal? QtyAppr { get; set; }
    public decimal? UPAppr { get; set; }
    public decimal? UPDc { get; set; }
    public string? Remark { get; set; }
    public string? Status { get; set; }
}

public interface ITurboBWave4Service
{
    // 1. Invoice_Invoice/1VAT
    Task<List<InvoiceInvoice>> List1VatInvoicesAsync(string? q);
    Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> Create1VatInvoiceAsync(InvoiceInvoice input, List<InvoiceInvoiceDtl> details, string actor = "api");

    // 2. Home/About (Rpt_InvoiceForDashboard)
    Task<List<RptInvoiceForDashboard>> GetDashboardAboutAsync(string? mst);
    Task<BizResult<RptInvoiceForDashboard>> UpsertDashboardRowAsync(RptInvoiceForDashboard input);

    // 3. Home/Contact (ContactInquiry)
    Task<List<ContactInquiry>> ListContactInquiriesAsync(string? q);
    Task<BizResult<ContactInquiry>> CreateContactInquiryAsync(ContactInquiry input, string actor = "api");
    Task<BizResult<ContactInquiry>> UpdateContactInquiryAsync(int id, ContactInquiryPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteContactInquiryAsync(int id);

    // 4 & 5. Register/Active & Register/ActiveAccount
    Task<BizResult<MstNNT>> ActivateMstAsync(string mst, string actor = "api");
    Task<BizResult<SysUser>> ActivateAccountAsync(string uuid, string? networkId, string actor = "api");

    // 6. Invoice_Invoice/AddCustomerNNT (Mst_CustomerNNT)
    Task<List<MstCustomerNNT>> ListCustomerNNTsAsync(string? q, string? mst);
    Task<BizResult<MstCustomerNNT>> CreateCustomerNNTAsync(MstCustomerNNT input, string actor = "api");
    Task<BizResult<MstCustomerNNT>> UpdateCustomerNNTAsync(int id, MstCustomerNNTPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCustomerNNTAsync(int id);

    // 7. Mst_NNT/CKS
    Task<BizResult<string>> BuildStopServiceXmlAsync(string mst, string? reason, string? details);
    Task<BizResult<MstNNT>> SignAndSubmitCksStopServiceAsync(CksSignSubmitRequest req, string actor = "api");

    // 8. Ord_OrderTemp/BindData_SearchTemp
    Task<List<TempPrintTemp>> SearchOrderPrintTempsAsync(string? q, string? tempType);
    Task<List<OrdOrderTempItem>> ListOrderTempItemsAsync(string? orderTempNo);
    Task<BizResult<OrdOrderTempItem>> AddOrderTempItemAsync(OrdOrderTempItem input, string actor = "api");
    Task<BizResult<OrdOrderTempItem>> UpdateOrderTempItemAsync(int id, OrdOrderTempItemPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteOrderTempItemAsync(int id);

    // 9. Temp_PrintTemp/BindData_Temp_PrintTemp
    Task<List<TempPrintTemp>> ListPrintTempsAsync(string? q, string? flagActive);
    Task<BizResult<int>> DeleteMultiPrintTempsAsync(IEnumerable<string> printTempCodes);

    // 10, 11, 12. Mst_CTE, Mst_KDE, CTE_KDE, Event_Event
    Task<List<MstCTE>> ListMstCTEsAsync(string? q);
    Task<BizResult<MstCTE>> CreateMstCTEAsync(MstCTE input, string actor = "api");
    Task<BizResult<MstCTE>> UpdateMstCTEAsync(int id, MstCTEPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteMstCTEAsync(int id);

    Task<List<MstKDE>> ListMstKDEsAsync(string? q);
    Task<BizResult<MstKDE>> CreateMstKDEAsync(MstKDE input, string actor = "api");
    Task<BizResult<MstKDE>> UpdateMstKDEAsync(int id, MstKDEPatch patch, string actor = "api");

    Task<List<CTEKDE>> GetCteKdeMappingsAsync(string cteCode);
    Task<BizResult<List<CTEKDE>>> SaveCteKdeMappingsAsync(string cteCode, List<CteKdeMappingItem> items, string actor = "api");

    Task<List<EventEvent>> ListEventsAsync(string? q, string? cteCode);
    Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> GetEventAsync(string eventNo);
    Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> SaveEventAsync(EventSaveInput input, string actor = "api");
    Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> UpdateEventAsync(int id, EventPatch patch, string actor = "api");
    Task<BizResult<int>> DeleteMultiEventsAsync(IEnumerable<string> eventNos);
}

public class TurboBWave4Service(AppDbContext db) : ITurboBWave4Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    // ═════════════════════════════════════════════════════════════════════════
    // 1. Invoice_Invoice/1VAT
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<InvoiceInvoice>> List1VatInvoicesAsync(string? q)
    {
        var query = db.InvoiceInvoices.AsNoTracking()
            .Where(x => x.itg_VATType == "1VAT" || x.itg_VATType == null);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvoiceCode, pat)
                                  || (x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, pat))
                                  || (x.CustomerMST != null && EF.Functions.Like(x.CustomerMST, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> Create1VatInvoiceAsync(
        InvoiceInvoice input, List<InvoiceInvoiceDtl> details, string actor = "api")
    {
        var code = string.IsNullOrWhiteSpace(input.InvoiceCode)
            ? $"INV1VAT{DateTime.UtcNow:yyyyMMddHHmmss}"
            : input.InvoiceCode.Trim();
        if (await db.InvoiceInvoices.AnyAsync(x => x.InvoiceCode == code))
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad(
                "ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceExist", $"Số tra cứu hóa đơn '{code}' đã tồn tại.");
        if (details == null || details.Count == 0)
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad(
                "ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblNotFound", "Hóa đơn 1VAT phải có ít nhất 1 dòng hàng hóa.");

        var now = NowUtc();
        decimal sumInv = 0m, sumVat = 0m;
        var dtlRows = new List<InvoiceInvoiceDtl>();
        int idx = 1;
        // Hóa đơn 1VAT dùng chung một mức thuế suất cho cả hóa đơn (mặc định từ dòng đầu tiên)
        var commonVatRate = details[0].VATRate;
        var commonVatCode = string.IsNullOrWhiteSpace(details[0].VATRateCode) ? $"VAT{(int)commonVatRate}" : details[0].VATRateCode!.Trim();

        foreach (var d in details)
        {
            var spec = (d.SpecCode ?? d.ProductID ?? "").Trim();
            if (string.IsNullOrWhiteSpace(spec))
                return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad(
                    "ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblInvalid", "Dòng hàng hóa thiếu mã hàng hóa.");
            var valInv = d.ValInvoice > 0 ? d.ValInvoice : Math.Round(d.Qty * d.UnitPrice - d.ValDiscount, 2);
            var valTax = Math.Round(valInv * commonVatRate / 100m, 2);
            sumInv += valInv;
            sumVat += valTax;
            dtlRows.Add(new InvoiceInvoiceDtl
            {
                InvoiceCode = code,
                Idx = idx++,
                NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
                SpecCode = spec,
                SpecName = (d.SpecName ?? d.ProductName ?? spec).Trim(),
                ProductID = (d.ProductID ?? spec).Trim(),
                ProductName = (d.ProductName ?? d.SpecName ?? spec).Trim(),
                VATRateCode = commonVatCode,
                VATRate = commonVatRate,
                VATDesc = $"{commonVatRate:0}%",
                UnitCode = string.IsNullOrWhiteSpace(d.UnitCode) ? "CAI" : d.UnitCode.Trim(),
                UnitName = string.IsNullOrWhiteSpace(d.UnitName) ? "Cái" : d.UnitName.Trim(),
                UnitPrice = d.UnitPrice,
                Qty = d.Qty <= 0 ? 1 : d.Qty,
                ValDiscount = d.ValDiscount,
                ValInvoice = valInv,
                ValTax = valTax,
                InvoiceDtlStatus = "ACTIVE",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }

        var row = new InvoiceInvoice
        {
            InvoiceCode = code,
            MST = string.IsNullOrWhiteSpace(input.MST) ? "0106881234" : input.MST.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            FormNo = string.IsNullOrWhiteSpace(input.FormNo) ? "1" : input.FormNo.Trim(),
            Sign = string.IsNullOrWhiteSpace(input.Sign) ? "C26T1V" : input.Sign.Trim(),
            SourceInvoiceCode = "INVOICEROOT",
            PaymentMethodCode = string.IsNullOrWhiteSpace(input.PaymentMethodCode) ? "TM/CK" : input.PaymentMethodCode.Trim(),
            InvoiceDateUTC = string.IsNullOrWhiteSpace(input.InvoiceDateUTC) ? DateTime.Today.ToString("yyyy-MM-dd") : input.InvoiceDateUTC.Trim(),
            CustomerNNTCode = input.CustomerNNTCode?.Trim(),
            CustomerNNTName = input.CustomerNNTName?.Trim(),
            CustomerNNTAddress = input.CustomerNNTAddress?.Trim(),
            CustomerNNTPhone = input.CustomerNNTPhone?.Trim(),
            CustomerNNTEmail = input.CustomerNNTEmail?.Trim(),
            CustomerNNTBuyerName = input.CustomerNNTBuyerName?.Trim(),
            CustomerMST = input.CustomerMST?.Trim(),
            TInvoiceCode = string.IsNullOrWhiteSpace(input.TInvoiceCode) ? "TPL.1VAT.001" : input.TInvoiceCode.Trim(),
            InvoiceNo = input.InvoiceNo?.Trim(),
            TotalValInvoice = sumInv,
            TotalValVAT = sumVat,
            TotalValPmt = sumInv + sumVat,
            ValGoodsVAT5 = commonVatRate == 5 ? sumInv : 0,
            ValVAT5 = commonVatRate == 5 ? sumVat : 0,
            ValGoodsVAT10 = commonVatRate == 10 ? sumInv : 0,
            ValVAT10 = commonVatRate == 10 ? sumVat : 0,
            CurrencyCode = string.IsNullOrWhiteSpace(input.CurrencyCode) ? "VND" : input.CurrencyCode.Trim(),
            CurrencyRate = input.CurrencyRate <= 0 ? 1 : input.CurrencyRate,
            NNTFullName = input.NNTFullName?.Trim() ?? "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
            NNTFullAdress = input.NNTFullAdress?.Trim(),
            InvoiceStatus = string.IsNullOrWhiteSpace(input.InvoiceStatus) ? "DRAFT" : input.InvoiceStatus.Trim(),
            FlagChange = string.IsNullOrWhiteSpace(input.FlagChange) ? "1" : input.FlagChange.Trim(),
            FlagConfirm = string.IsNullOrWhiteSpace(input.FlagConfirm) ? "0" : input.FlagConfirm.Trim(),
            FlagCheckCustomer = string.IsNullOrWhiteSpace(input.FlagCheckCustomer) ? "0" : input.FlagCheckCustomer.Trim(),
            iti_InvoiceTGroupCode = "TGP.01GTKT",
            iti_InvoiceType = "01GTKT",
            itg_InvoiceTGroupCode = "TGP.01GTKT",
            itg_Spec_Prd_Type = "SPEC",
            itg_VATType = "1VAT",
            Remark = input.Remark?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = actor,
            LUDTimeUTC = now,
            LUBy = actor,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };

        db.InvoiceInvoices.Add(row);
        db.InvoiceInvoiceDtls.AddRange(dtlRows);
        await db.SaveChangesAsync();
        return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Success((row, dtlRows));
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 2. Home/About (Rpt_InvoiceForDashboard)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvoiceForDashboard>> GetDashboardAboutAsync(string? mst)
    {
        var query = db.RptInvoiceForDashboards.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            query = query.Where(x => x.MST == m);
        }
        var rows = await query.OrderBy(x => x.Id).AsNoTracking().ToListAsync();

        // Đồng bộ số liệu phát sinh mới nhất từ bảng InvoiceInvoices nếu lọc hoặc có hóa đơn thực
        var invQuery = db.InvoiceInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            invQuery = invQuery.Where(x => x.MST == m);
        }
        var allInvoices = await invQuery.AsNoTracking().ToListAsync();
        if (rows.Count == 0 && allInvoices.Count > 0)
        {
            var targetMst = string.IsNullOrWhiteSpace(mst) ? allInvoices[0].MST : mst.Trim();
            var todayStr = DateTime.Today.ToString("yyyy-MM-dd");
            var monthPrefix = DateTime.Today.ToString("yyyy-MM");
            var yearPrefix = DateTime.Today.ToString("yyyy");
            rows = new List<RptInvoiceForDashboard>
            {
                new() { MST = targetMst, ReportType = "InvoiceInvoiceDate", TotalAmontAfterVAT = allInvoices.Where(i => i.InvoiceDateUTC == todayStr).Sum(i => i.TotalValPmt), TotalQtyInvoice = allInvoices.Count(i => i.InvoiceDateUTC == todayStr) },
                new() { MST = targetMst, ReportType = "InvoiceInvoiceMonth", TotalAmontAfterVAT = allInvoices.Where(i => (i.InvoiceDateUTC ?? "").StartsWith(monthPrefix)).Sum(i => i.TotalValPmt), TotalQtyInvoice = allInvoices.Count(i => (i.InvoiceDateUTC ?? "").StartsWith(monthPrefix)) },
                new() { MST = targetMst, ReportType = "InvoiceInvoiceQuarter", TotalAmontAfterVAT = allInvoices.Sum(i => i.TotalValPmt), TotalQtyInvoice = allInvoices.Count },
                new() { MST = targetMst, ReportType = "InvoiceInvoiceYear", TotalAmontAfterVAT = allInvoices.Where(i => (i.InvoiceDateUTC ?? "").StartsWith(yearPrefix)).Sum(i => i.TotalValPmt), TotalQtyInvoice = allInvoices.Count(i => (i.InvoiceDateUTC ?? "").StartsWith(yearPrefix)) },
                new() { MST = targetMst, ReportType = "InvoiceCreateDate", TotalQtyInvoice = allInvoices.Count(i => i.InvoiceDateUTC == todayStr) },
                new() { MST = targetMst, ReportType = "InvoicePending", TotalQtyInvoice = allInvoices.Count(i => i.InvoiceStatus == "DRAFT") },
                new() { MST = targetMst, ReportType = "InvoiceLicense", TotalQty = 10000, TotalQtyIssued = allInvoices.Count(i => i.InvoiceStatus == "ISSUED"), TotalQtyUsed = allInvoices.Count, QtyRemain = Math.Max(0, 10000 - allInvoices.Count) }
            };
        }
        return rows;
    }

    public async Task<BizResult<RptInvoiceForDashboard>> UpsertDashboardRowAsync(RptInvoiceForDashboard input)
    {
        var mst = (input.MST ?? "").Trim();
        var rptType = (input.ReportType ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mst))
            return BizResult<RptInvoiceForDashboard>.Bad("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", "Mã số thuế không được trống.");
        if (string.IsNullOrWhiteSpace(rptType))
            return BizResult<RptInvoiceForDashboard>.Bad("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "ReportType không được trống.");

        var row = await db.RptInvoiceForDashboards.FirstOrDefaultAsync(x => x.MST == mst && x.ReportType == rptType);
        if (row == null)
        {
            row = new RptInvoiceForDashboard
            {
                MST = mst,
                ReportType = rptType,
                TotalAmontAfterVAT = input.TotalAmontAfterVAT,
                TotalQtyInvoice = input.TotalQtyInvoice,
                TotalQty = input.TotalQty,
                TotalQtyIssued = input.TotalQtyIssued,
                TotalQtyUsed = input.TotalQtyUsed,
                QtyRemain = input.QtyRemain > 0 ? input.QtyRemain : Math.Max(0, input.TotalQty - input.TotalQtyUsed)
            };
            db.RptInvoiceForDashboards.Add(row);
        }
        else
        {
            row.TotalAmontAfterVAT = input.TotalAmontAfterVAT;
            row.TotalQtyInvoice = input.TotalQtyInvoice;
            row.TotalQty = input.TotalQty;
            row.TotalQtyIssued = input.TotalQtyIssued;
            row.TotalQtyUsed = input.TotalQtyUsed;
            row.QtyRemain = input.QtyRemain > 0 ? input.QtyRemain : Math.Max(0, input.TotalQty - input.TotalQtyUsed);
        }
        await db.SaveChangesAsync();
        return BizResult<RptInvoiceForDashboard>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 3. Home/Contact (ContactInquiry)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<ContactInquiry>> ListContactInquiriesAsync(string? q)
    {
        var query = db.ContactInquiries.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InquiryCode, pat)
                                  || EF.Functions.Like(x.FullName, pat)
                                  || EF.Functions.Like(x.Email, pat)
                                  || EF.Functions.Like(x.Subject, pat));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<ContactInquiry>> CreateContactInquiryAsync(ContactInquiry input, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(input.FullName))
            return BizResult<ContactInquiry>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidCustomerNNTName", "Họ tên người liên hệ không được trống.");
        if (string.IsNullOrWhiteSpace(input.Email) || !EmailRx.IsMatch(input.Email.Trim()))
            return BizResult<ContactInquiry>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", "Email liên hệ không hợp lệ.");
        if (string.IsNullOrWhiteSpace(input.Message))
            return BizResult<ContactInquiry>.Bad("ErridNTVAN.Mst_CustomerNNT_Create", "Nội dung liên hệ không được trống.");

        var now = NowUtc();
        var code = string.IsNullOrWhiteSpace(input.InquiryCode)
            ? $"CT{DateTime.UtcNow:yyyyMMddHHmmss}"
            : input.InquiryCode.Trim();
        var row = new ContactInquiry
        {
            InquiryCode = code,
            FullName = input.FullName.Trim(),
            Email = input.Email.Trim(),
            Phone = input.Phone?.Trim(),
            MST = input.MST?.Trim(),
            Subject = string.IsNullOrWhiteSpace(input.Subject) ? "Hỗ trợ khách hàng" : input.Subject.Trim(),
            Message = input.Message.Trim(),
            Status = "NEW",
            CreatedDTimeUTC = now,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.ContactInquiries.Add(row);
        await db.SaveChangesAsync();
        return BizResult<ContactInquiry>.Success(row);
    }

    public async Task<BizResult<ContactInquiry>> UpdateContactInquiryAsync(int id, ContactInquiryPatch patch, string actor = "api")
    {
        var row = await db.ContactInquiries.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<ContactInquiry>.Missing("ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", "Không tìm thấy yêu cầu liên hệ.");

        if (patch.FullName != null) row.FullName = patch.FullName.Trim();
        if (patch.Email != null)
        {
            if (!EmailRx.IsMatch(patch.Email.Trim()))
                return BizResult<ContactInquiry>.Bad("ErridNTVAN.Mst_CustomerNNT_Update_InvalidContactEmail", "Email liên hệ không hợp lệ.");
            row.Email = patch.Email.Trim();
        }
        if (patch.Phone != null) row.Phone = patch.Phone.Trim();
        if (patch.MST != null) row.MST = patch.MST.Trim();
        if (patch.Subject != null) row.Subject = patch.Subject.Trim();
        if (patch.Message != null) row.Message = patch.Message.Trim();
        if (patch.Status != null) row.Status = patch.Status.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<ContactInquiry>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteContactInquiryAsync(int id)
    {
        var row = await db.ContactInquiries.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", "Không tìm thấy yêu cầu liên hệ.");
        db.ContactInquiries.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 4 & 5. Register/Active & Register/ActiveAccount
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstNNT>> ActivateMstAsync(string mst, string actor = "api")
    {
        var m = (mst ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", "Mã số thuế kích hoạt không được trống.");

        var nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.MST == m);
        if (nnt == null)
            return BizResult<MstNNT>.Missing("ErridInBrand.Mst_NNT_CheckDB_NNTNotFound", $"Không tìm thấy đơn vị có MST '{m}'.");

        var now = NowUtc();
        nnt.RegisterStatus = "APPROVE";
        nnt.TCTStatus = "ACTIVE";
        nnt.FlagActive = "1";
        nnt.LogLUDTimeUTC = now;
        nnt.LogLUBy = actor;

        var users = await db.SysUsers.Where(u => u.MST == m && u.FlagActive != "1").ToListAsync();
        foreach (var u in users)
        {
            if (!await StampPassword.HasRoleAsync(db, u)) continue; // người chưa có vai thì quản trị viên chọn vai rồi mới bật
            u.FlagActive = "1";
            u.LogLUDTimeUTC = now;
            u.LogLUBy = actor;
        }
        await db.SaveChangesAsync();
        return BizResult<MstNNT>.Success(nnt);
    }

    public async Task<BizResult<SysUser>> ActivateAccountAsync(string uuid, string? networkId, string actor = "api")
    {
        var u = (uuid ?? "").Trim();
        if (string.IsNullOrWhiteSpace(u))
            return BizResult<SysUser>.Bad("ErridInBrand.Sys_User_Activate", "Mã kích hoạt tài khoản (UUID) không được trống.");

        var query = db.SysUsers.Where(x => x.UUID == u);
        if (!string.IsNullOrWhiteSpace(networkId))
        {
            var net = networkId.Trim();
            query = query.Where(x => x.NetworkID == net);
        }
        var user = await query.FirstOrDefaultAsync();
        if (user == null)
            return BizResult<SysUser>.Missing("ErridInBrand.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản có UUID '{u}'.");

        if (user.FlagActive != "1" && !await StampPassword.HasRoleAsync(db, user))
            return BizResult<SysUser>.Bad("ErridInBrand.Sys_User_Activate", StampPassword.ChooseRoleMessage);
        user.FlagActive = "1";
        user.LogLUDTimeUTC = NowUtc();
        user.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysUser>.Success(user);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 6. Invoice_Invoice/AddCustomerNNT (Mst_CustomerNNT)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<MstCustomerNNT>> ListCustomerNNTsAsync(string? q, string? mst)
    {
        var query = db.MstCustomerNNTs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            query = query.Where(x => x.MST == m);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerNNTCode, pat)
                                  || EF.Functions.Like(x.CustomerNNTName, pat)
                                  || (x.CustomerMST != null && EF.Functions.Like(x.CustomerMST, pat))
                                  || (x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstCustomerNNT>> CreateCustomerNNTAsync(MstCustomerNNT input, string actor = "api")
    {
        var code = (input.CustomerNNTCode ?? "").Trim();
        var mst = string.IsNullOrWhiteSpace(input.MST) ? "0106881234" : input.MST.Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidCustomerNNTCode", "Mã khách hàng (CustomerNNTCode) không được trống.");
        if (string.IsNullOrWhiteSpace(mst))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidMST", "Mã số thuế đơn vị (MST) không được trống.");
        if (string.IsNullOrWhiteSpace(input.CustomerNNTType))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidCustomerNNTType", "Loại khách hàng không được trống.");
        if (string.IsNullOrWhiteSpace(input.CustomerNNTName))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidCustomerNNTName", "Tên tổ chức / khách hàng không được trống.");
        if (string.IsNullOrWhiteSpace(input.ContactEmail) || !EmailRx.IsMatch(input.ContactEmail.Trim()))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Create_InvalidContactEmail", "Email liên hệ không hợp lệ.");

        if (await db.MstCustomerNNTs.AnyAsync(x => x.MST == mst && x.CustomerNNTCode == code))
            return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTExist", $"Khách hàng '{code}' của MST '{mst}' đã tồn tại.");

        var now = NowUtc();
        var row = new MstCustomerNNT
        {
            CustomerNNTCode = code,
            MST = mst,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            AccCenterCode = input.AccCenterCode?.Trim(),
            CustomerNNTName = input.CustomerNNTName.Trim(),
            CustomerNNTType = input.CustomerNNTType.Trim(),
            CustomerNNTAddress = input.CustomerNNTAddress?.Trim(),
            CustomerNNTEmail = input.CustomerNNTEmail?.Trim() ?? input.ContactEmail.Trim(),
            CustomerNNTPhone = input.CustomerNNTPhone?.Trim(),
            CustomerNNTFax = input.CustomerNNTFax?.Trim(),
            ContactName = input.ContactName?.Trim(),
            ContactPhone = input.ContactPhone?.Trim(),
            ContactEmail = input.ContactEmail.Trim(),
            CustomerNNTDOB = input.CustomerNNTDOB?.Trim(),
            CustomerMST = input.CustomerMST?.Trim(),
            ProvinceCode = input.ProvinceCode?.Trim(),
            DistrictCode = input.DistrictCode?.Trim(),
            AccNo = input.AccNo?.Trim(),
            BankName = input.BankName?.Trim(),
            GovIDType = input.GovIDType?.Trim(),
            GovID = input.GovID?.Trim(),
            Remark = input.Remark?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim(),
            mp_ProvinceCode = input.ProvinceCode?.Trim(),
            mp_ProvinceName = input.mp_ProvinceName?.Trim(),
            md_DistrictCode = input.DistrictCode?.Trim(),
            md_DistrictName = input.md_DistrictName?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.MstCustomerNNTs.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstCustomerNNT>.Success(row);
    }

    public async Task<BizResult<MstCustomerNNT>> UpdateCustomerNNTAsync(int id, MstCustomerNNTPatch patch, string actor = "api")
    {
        var row = await db.MstCustomerNNTs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstCustomerNNT>.Missing("ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", "Không tìm thấy khách hàng NNT.");

        if (patch.CustomerNNTName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.CustomerNNTName))
                return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Update_InvalidCustomerNNTName", "Tên khách hàng không được trống.");
            row.CustomerNNTName = patch.CustomerNNTName.Trim();
        }
        if (patch.CustomerNNTType != null)
        {
            if (string.IsNullOrWhiteSpace(patch.CustomerNNTType))
                return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Update_InvalidCustomerNNTType", "Loại khách hàng không được trống.");
            row.CustomerNNTType = patch.CustomerNNTType.Trim();
        }
        if (patch.ContactEmail != null)
        {
            if (!EmailRx.IsMatch(patch.ContactEmail.Trim()))
                return BizResult<MstCustomerNNT>.Bad("ErridNTVAN.Mst_CustomerNNT_Update_InvalidContactEmail", "Email liên hệ không hợp lệ.");
            row.ContactEmail = patch.ContactEmail.Trim();
        }
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.AccCenterCode != null) row.AccCenterCode = patch.AccCenterCode.Trim();
        if (patch.CustomerNNTAddress != null) row.CustomerNNTAddress = patch.CustomerNNTAddress.Trim();
        if (patch.CustomerNNTEmail != null) row.CustomerNNTEmail = patch.CustomerNNTEmail.Trim();
        if (patch.CustomerNNTPhone != null) row.CustomerNNTPhone = patch.CustomerNNTPhone.Trim();
        if (patch.CustomerNNTFax != null) row.CustomerNNTFax = patch.CustomerNNTFax.Trim();
        if (patch.ContactName != null) row.ContactName = patch.ContactName.Trim();
        if (patch.ContactPhone != null) row.ContactPhone = patch.ContactPhone.Trim();
        if (patch.CustomerNNTDOB != null) row.CustomerNNTDOB = patch.CustomerNNTDOB.Trim();
        if (patch.CustomerMST != null) row.CustomerMST = patch.CustomerMST.Trim();
        if (patch.ProvinceCode != null) { row.ProvinceCode = patch.ProvinceCode.Trim(); row.mp_ProvinceCode = row.ProvinceCode; }
        if (patch.DistrictCode != null) { row.DistrictCode = patch.DistrictCode.Trim(); row.md_DistrictCode = row.DistrictCode; }
        if (patch.mp_ProvinceName != null) row.mp_ProvinceName = patch.mp_ProvinceName.Trim();
        if (patch.md_DistrictName != null) row.md_DistrictName = patch.md_DistrictName.Trim();
        if (patch.AccNo != null) row.AccNo = patch.AccNo.Trim();
        if (patch.BankName != null) row.BankName = patch.BankName.Trim();
        if (patch.GovIDType != null) row.GovIDType = patch.GovIDType.Trim();
        if (patch.GovID != null) row.GovID = patch.GovID.Trim();
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive.Trim();

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstCustomerNNT>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteCustomerNNTAsync(int id)
    {
        var row = await db.MstCustomerNNTs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", "Không tìm thấy khách hàng NNT.");
        db.MstCustomerNNTs.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 7. Mst_NNT/CKS (Mẫu 03-ĐK/T-VAN)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<string>> BuildStopServiceXmlAsync(string mst, string? reason, string? details)
    {
        var m = (mst ?? "").Trim();
        if (string.IsNullOrWhiteSpace(m))
            return BizResult<string>.Bad("ErridInBrand.Mst_NNT_Create_InvalidNNTCode", "Mã số thuế không được trống.");
        var nnt = await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync(x => x.MST == m);
        if (nnt == null)
            return BizResult<string>.Missing("ErridInBrand.Mst_NNT_CheckDB_NNTNotFound", $"Không tìm thấy đơn vị MST '{m}'.");

        var reqDate = DateTime.Today.ToString("yyyy-MM-dd");
        var xml = $"<TDonDKyNgungTVAN mau=\"03-ĐK/T-VAN\"><MST>{System.Security.SecurityElement.Escape(nnt.MST)}</MST>" +
                  $"<TenNNT>{System.Security.SecurityElement.Escape(nnt.NNTFullName)}</TenNNT>" +
                  $"<CQThue>{System.Security.SecurityElement.Escape(nnt.mgt_GovTaxName ?? "")}</CQThue>" +
                  $"<ThoiDiemNgung>{reqDate}</ThoiDiemNgung>" +
                  $"<LyDoMa>{System.Security.SecurityElement.Escape(reason ?? "1")}</LyDoMa>" +
                  $"<LyDoChiTiet>{System.Security.SecurityElement.Escape(details ?? "")}</LyDoChiTiet></TDonDKyNgungTVAN>";
        return BizResult<string>.Success(xml);
    }

    public async Task<BizResult<MstNNT>> SignAndSubmitCksStopServiceAsync(CksSignSubmitRequest req, string actor = "api")
    {
        MstNNT? nnt = null;
        if (req.Id.HasValue && req.Id.Value > 0)
            nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.Id == req.Id.Value);
        else if (!string.IsNullOrWhiteSpace(req.MST))
        {
            var m = req.MST.Trim();
            nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.MST == m);
        }
        if (nnt == null)
            return BizResult<MstNNT>.Missing("ErridInBrand.Mst_NNT_CheckDB_NNTNotFound", "Không tìm thấy đơn vị NNT để ký nộp ngừng dịch vụ.");

        var now = NowUtc();
        var xmlRes = await BuildStopServiceXmlAsync(nnt.MST, req.ServiceStopReason, req.ServiceStopDetails);
        nnt.ServiceStopReason = string.IsNullOrWhiteSpace(req.ServiceStopReason) ? "1" : req.ServiceStopReason.Trim();
        nnt.ServiceStopDetails = req.ServiceStopDetails?.Trim();
        nnt.ReqStopDate = string.IsNullOrWhiteSpace(req.ReqStopDate) ? DateTime.Today.ToString("yyyy-MM-dd") : req.ReqStopDate.Trim();
        nnt.FlagKKTDT = string.IsNullOrWhiteSpace(req.FlagKKTDT) ? "1" : req.FlagKKTDT.Trim();
        nnt.StopServiceSignedXml = string.IsNullOrWhiteSpace(req.ContentSigned) ? xmlRes.Data : req.ContentSigned.Trim();
        nnt.ServiceStopStatus = "SIGNED_SUBMITTED";
        nnt.ServiceStopDTimeUTC = now;
        nnt.ServiceStopBy = actor;
        nnt.LogLUDTimeUTC = now;
        nnt.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstNNT>.Success(nnt);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 8. Ord_OrderTemp/BindData_SearchTemp
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<TempPrintTemp>> SearchOrderPrintTempsAsync(string? q, string? tempType)
    {
        var query = db.PrintTemps.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(tempType))
        {
            var tt = tempType.Trim();
            query = query.Where(x => x.TempType == tt);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempCodeUser != null && EF.Functions.Like(x.PrintTempCodeUser, pat))
                                  || EF.Functions.Like(x.PrintTempName, pat)
                                  || (x.LQRefNo != null && EF.Functions.Like(x.LQRefNo, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<List<OrdOrderTempItem>> ListOrderTempItemsAsync(string? orderTempNo)
    {
        var query = db.OrdOrderTempItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderTempNo))
        {
            var no = orderTempNo.Trim();
            query = query.Where(x => x.OrderTempNo == no);
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<OrdOrderTempItem>> AddOrderTempItemAsync(OrdOrderTempItem input, string actor = "api")
    {
        var ptCode = (input.PrintTempCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(ptCode))
            return BizResult<OrdOrderTempItem>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", "Mã mẫu tem (PrintTempCode) không được trống.");

        var tpl = await db.PrintTemps.AsNoTracking().FirstOrDefaultAsync(x => x.PrintTempCode == ptCode);
        if (tpl == null)
            return BizResult<OrdOrderTempItem>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", $"Không tìm thấy mẫu tem '{ptCode}'.");

        var qty = input.QtyOrd > 0 ? input.QtyOrd : (input.QtyInit > 0 ? input.QtyInit : 1);
        var up = input.UPAppr > 0 ? input.UPAppr : tpl.t_mpf_UPSell;
        var upActual = Math.Max(0, up - input.UPDc);
        var tp = Math.Round(qty * upActual, 2);

        var row = new OrdOrderTempItem
        {
            OrderTempNo = string.IsNullOrWhiteSpace(input.OrderTempNo) ? $"OT{DateTime.UtcNow:yyyyMMddHHmmss}" : input.OrderTempNo.Trim(),
            PrintTempCode = tpl.PrintTempCode,
            PrintTempCodeUser = tpl.PrintTempCodeUser,
            PrintTempName = tpl.PrintTempName,
            LQRefNo = tpl.LQRefNo,
            LQRefNoSys = tpl.LQRefNoSys,
            LQOrgID = tpl.LQOrgID ?? tpl.OrgID,
            t_mpf_UPSell = tpl.t_mpf_UPSell,
            QtyInit = qty,
            QtyOrd = qty,
            QtyAppr = qty,
            UPAppr = up,
            UPDc = input.UPDc,
            UPActual = upActual,
            TPAppr = tp,
            Remark = input.Remark?.Trim(),
            Status = string.IsNullOrWhiteSpace(input.Status) ? "DRAFT" : input.Status.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.OrdOrderTempItems.Add(row);
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTempItem>.Success(row);
    }

    public async Task<BizResult<OrdOrderTempItem>> UpdateOrderTempItemAsync(int id, OrdOrderTempItemPatch patch, string actor = "api")
    {
        var row = await db.OrdOrderTempItems.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<OrdOrderTempItem>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy dòng đặt mẫu tem.");

        if (patch.QtyOrd.HasValue)
        {
            row.QtyOrd = patch.QtyOrd.Value;
            row.QtyAppr = patch.QtyAppr ?? patch.QtyOrd.Value;
        }
        else if (patch.QtyAppr.HasValue)
        {
            row.QtyAppr = patch.QtyAppr.Value;
        }
        if (patch.UPAppr.HasValue) row.UPAppr = patch.UPAppr.Value;
        if (patch.UPDc.HasValue) row.UPDc = patch.UPDc.Value;
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();
        if (patch.Status != null) row.Status = patch.Status.Trim();

        row.UPActual = Math.Max(0, row.UPAppr - row.UPDc);
        row.TPAppr = Math.Round(row.QtyAppr * row.UPActual, 2);
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTempItem>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteOrderTempItemAsync(int id)
    {
        var row = await db.OrdOrderTempItems.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy dòng đặt mẫu tem.");
        db.OrdOrderTempItems.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 9. Temp_PrintTemp/BindData_Temp_PrintTemp
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<TempPrintTemp>> ListPrintTempsAsync(string? q, string? flagActive)
    {
        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            query = query.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempCodeUser != null && EF.Functions.Like(x.PrintTempCodeUser, pat))
                                  || EF.Functions.Like(x.PrintTempName, pat)
                                  || (x.StampMaterial != null && EF.Functions.Like(x.StampMaterial, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<int>> DeleteMultiPrintTempsAsync(IEnumerable<string> printTempCodes)
    {
        var codes = printTempCodes.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
        if (codes.Count == 0)
            return BizResult<int>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", "Chưa chọn mẫu tem để xóa.");

        var targets = await db.PrintTemps.Where(x => codes.Contains(x.PrintTempCode)).ToListAsync();
        if (targets.Count == 0)
            return BizResult<int>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy mẫu tem cần xóa.");

        foreach (var t in targets)
        {
            if (t.PrintTempStatus == "APPROVE")
                return BizResult<int>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Mẫu tem '{t.PrintTempCode}' đang ở trạng thái APPROVE, không được xóa!");
        }
        db.PrintTemps.RemoveRange(targets);
        await db.SaveChangesAsync();
        return BizResult<int>.Success(targets.Count);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 10, 11, 12. Mst_CTE, Mst_KDE, CTE_KDE, Event_Event
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<MstCTE>> ListMstCTEsAsync(string? q)
    {
        var query = db.MstCTEs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CTECode, pat)
                                  || EF.Functions.Like(x.CTEDesc, pat)
                                  || (x.mtve_TplVEDetail != null && EF.Functions.Like(x.mtve_TplVEDetail, pat)));
        }
        return await query.OrderBy(x => x.CTECode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstCTE>> CreateMstCTEAsync(MstCTE input, string actor = "api")
    {
        var code = (input.CTECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstCTE>.Bad("ErridInBrand.Mst_CTE_Create_InvalidCTECode", "Mã CTE không được trống.");
        if (string.IsNullOrWhiteSpace(input.CTEDesc))
            return BizResult<MstCTE>.Bad("ErridInBrand.Mst_CTE_Create_InvalidCTEDesc", "Mô tả CTE không được trống.");
        if (await db.MstCTEs.AnyAsync(x => x.CTECode == code))
            return BizResult<MstCTE>.Bad("ErridInBrand.Mst_CTE_CheckDB_MstCTEExist", $"Mã CTE '{code}' đã tồn tại.");

        var row = new MstCTE
        {
            CTECode = code,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            CTEDesc = input.CTEDesc.Trim(),
            TplNWType = string.IsNullOrWhiteSpace(input.TplNWType) ? "ETEM_V2" : input.TplNWType.Trim(),
            TplVECode = input.TplVECode?.Trim(),
            APIsLink = input.APIsLink?.Trim() ?? "/api/v1/turbo-b/w4/events",
            FlagActive = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim(),
            mtve_TplVEDetail = input.mtve_TplVEDetail?.Trim(),
            LogLUDTime = NowUtc(),
            LogLUBy = actor
        };
        db.MstCTEs.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstCTE>.Success(row);
    }

    public async Task<BizResult<MstCTE>> UpdateMstCTEAsync(int id, MstCTEPatch patch, string actor = "api")
    {
        var row = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstCTE>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", "Không tìm thấy CTE.");

        if (patch.CTEDesc != null)
        {
            if (string.IsNullOrWhiteSpace(patch.CTEDesc))
                return BizResult<MstCTE>.Bad("ErridInBrand.Mst_CTE_Update_InvalidCTEDesc", "Mô tả CTE không được trống.");
            row.CTEDesc = patch.CTEDesc.Trim();
        }
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.TplNWType != null) row.TplNWType = patch.TplNWType.Trim();
        if (patch.TplVECode != null) row.TplVECode = patch.TplVECode.Trim();
        if (patch.APIsLink != null) row.APIsLink = patch.APIsLink.Trim();
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive.Trim();
        if (patch.mtve_TplVEDetail != null) row.mtve_TplVEDetail = patch.mtve_TplVEDetail.Trim();
        row.LogLUDTime = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstCTE>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteMstCTEAsync(int id)
    {
        var row = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", "Không tìm thấy CTE.");
        if (await db.EventEvents.AnyAsync(e => e.CTECode == row.CTECode))
            return BizResult<bool>.Bad("ErridInBrand.Mst_CTE_DeleteX_CTECodeNotAllowDelete", $"CTE '{row.CTECode}' đang được sử dụng trong sự kiện, không thể xóa!");

        var mappings = await db.CteKdes.Where(m => m.CTECode == row.CTECode).ToListAsync();
        db.CteKdes.RemoveRange(mappings);
        db.MstCTEs.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<List<MstKDE>> ListMstKDEsAsync(string? q)
    {
        var query = db.MstKDEs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.KDECode, pat) || EF.Functions.Like(x.KDEDesc, pat));
        }
        return await query.OrderBy(x => x.KDECode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstKDE>> CreateMstKDEAsync(MstKDE input, string actor = "api")
    {
        var code = (input.KDECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstKDE>.Bad("ErridInBrand.Mst_KDE_Create_InvalidKDECode", "Mã KDE không được trống.");
        if (string.IsNullOrWhiteSpace(input.KDEDesc))
            return BizResult<MstKDE>.Bad("ErridInBrand.Mst_KDE_Create_InvalidKDEDesc", "Mô tả KDE không được trống.");
        if (await db.MstKDEs.AnyAsync(x => x.KDECode == code))
            return BizResult<MstKDE>.Bad("ErridInBrand.Mst_KDE_CheckDB_MstKDEExist", $"Mã KDE '{code}' đã tồn tại.");

        var row = new MstKDE
        {
            KDECode = code,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            KDEDesc = input.KDEDesc.Trim(),
            DataType = string.IsNullOrWhiteSpace(input.DataType) ? "TEXT" : input.DataType.Trim().ToUpperInvariant(),
            RefNoList = input.RefNoList?.Trim(),
            TplNWType = string.IsNullOrWhiteSpace(input.TplNWType) ? "ETEM_V2" : input.TplNWType.Trim(),
            FlagList = string.IsNullOrWhiteSpace(input.FlagList) ? "0" : input.FlagList.Trim(),
            FlagQuery = string.IsNullOrWhiteSpace(input.FlagQuery) ? "0" : input.FlagQuery.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim(),
            LogLUDTime = NowUtc(),
            LogLUBy = actor
        };
        db.MstKDEs.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstKDE>.Success(row);
    }

    public async Task<BizResult<MstKDE>> UpdateMstKDEAsync(int id, MstKDEPatch patch, string actor = "api")
    {
        var row = await db.MstKDEs.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstKDE>.Missing("ErridInBrand.Mst_KDE_CheckDB_MstKDENotFound", "Không tìm thấy KDE.");
        if (patch.KDEDesc != null) row.KDEDesc = patch.KDEDesc.Trim();
        if (patch.DataType != null) row.DataType = patch.DataType.Trim().ToUpperInvariant();
        if (patch.RefNoList != null) row.RefNoList = patch.RefNoList.Trim();
        if (patch.TplNWType != null) row.TplNWType = patch.TplNWType.Trim();
        if (patch.FlagList != null) row.FlagList = patch.FlagList.Trim();
        if (patch.FlagQuery != null) row.FlagQuery = patch.FlagQuery.Trim();
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive.Trim();
        row.LogLUDTime = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstKDE>.Success(row);
    }

    public async Task<List<CTEKDE>> GetCteKdeMappingsAsync(string cteCode)
    {
        var code = (cteCode ?? "").Trim();
        return await db.CteKdes.AsNoTracking()
            .Where(x => x.CTECode == code)
            .OrderByDescending(x => x.FlagKey)
            .ThenBy(x => x.KDECode)
            .ToListAsync();
    }

    public async Task<BizResult<List<CTEKDE>>> SaveCteKdeMappingsAsync(string cteCode, List<CteKdeMappingItem> items, string actor = "api")
    {
        var code = (cteCode ?? "").Trim();
        var cte = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.CTECode == code);
        if (cte == null)
            return BizResult<List<CTEKDE>>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", $"Không tìm thấy CTE '{code}'.");
        if (items == null || items.Count == 0)
            return BizResult<List<CTEKDE>>.Bad("ErridInBrand.CTE_KDE_Save_InputCTE_KDENotFound", "Phải chọn ít nhất 1 KDE để mapping.");
        if (!items.Any(x => x.FlagKey == "1"))
            return BizResult<List<CTEKDE>>.Bad("ErridInBrand.CTE_KDE_Save_MustHasAtLeastOneKeyPerCTE", "Mỗi CTE phải có ít nhất 1 KDE là trường khóa (FlagKey = 1).");

        var kdeMap = await db.MstKDEs.AsNoTracking().ToDictionaryAsync(k => k.KDECode);
        int listKdeCount = 0;
        foreach (var it in items)
        {
            var kCode = (it.KDECode ?? "").Trim();
            if (!kdeMap.TryGetValue(kCode, out var kde))
                return BizResult<List<CTEKDE>>.Bad("ErridInBrand.CTE_KDE_Save_Mst_KDENotFound", $"Không tìm thấy KDE '{kCode}'.");
            if (kde.FlagList == "1") listKdeCount++;
        }
        if (listKdeCount > 1)
            return BizResult<List<CTEKDE>>.Bad("ErridInBrand.CTE_KDE_Save_AllowOnlyOneListPerCTE", "Mỗi CTE chỉ được phép có tối đa 1 KDE dạng danh sách (FlagList = 1).");

        var now = NowUtc();
        var old = await db.CteKdes.Where(x => x.CTECode == code).ToListAsync();
        db.CteKdes.RemoveRange(old);

        var added = new List<CTEKDE>();
        foreach (var it in items)
        {
            var kCode = (it.KDECode ?? "").Trim();
            var kde = kdeMap[kCode];

            var row = new CTEKDE
            {
                CTECode = code,
                KDECode = kCode,
                NetworkID = cte.NetworkID ?? "NET001",
                TplNWType = cte.TplNWType ?? "ETEM_V2",
                FlagKey = it.FlagKey == "1" ? "1" : "0",
                FlagOSOrgView = it.FlagOSOrgView == "0" ? "0" : "1",
                KDEDesc = kde.KDEDesc,
                mkde_DataType = kde.DataType,
                mkde_RefNoList = kde.RefNoList,
                mkde_FlagList = kde.FlagList,
                LogLUDTime = now,
                LogLUBy = actor
            };
            added.Add(row);
        }
        db.CteKdes.AddRange(added);
        await db.SaveChangesAsync();
        return BizResult<List<CTEKDE>>.Success(added);
    }

    public async Task<List<EventEvent>> ListEventsAsync(string? q, string? cteCode)
    {
        var query = db.EventEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var cc = cteCode.Trim();
            query = query.Where(x => x.CTECode == cc);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.EventNo, pat)
                                  || EF.Functions.Like(x.CTECode, pat)
                                  || (x.CTEDesc != null && EF.Functions.Like(x.CTEDesc, pat))
                                  || (x.GLNOrgName != null && EF.Functions.Like(x.GLNOrgName, pat))
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> GetEventAsync(string eventNo)
    {
        var eno = (eventNo ?? "").Trim();
        var ev = await db.EventEvents.AsNoTracking().FirstOrDefaultAsync(x => x.EventNo == eno);
        if (ev == null)
            return BizResult<(EventEvent, List<EventEventSpec>)>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", $"Không tìm thấy sự kiện '{eno}'.");
        var specs = await db.EventEventSpecs.AsNoTracking()
            .Where(x => x.EventNo == eno)
            .OrderBy(x => x.Id)
            .ToListAsync();
        return BizResult<(EventEvent, List<EventEventSpec>)>.Success((ev, specs));
    }

    public async Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> SaveEventAsync(EventSaveInput input, string actor = "api")
    {
        var evIn = input.Event ?? new EventEvent();
        var cteCode = (evIn.CTECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(cteCode))
            return BizResult<(EventEvent, List<EventEventSpec>)>.Bad("ErridInBrand.Event_Event_Save_InvalidCTE", "Loại sự kiện (CTECode) không được trống.");

        var cte = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.CTECode == cteCode);
        if (cte == null)
            return BizResult<(EventEvent, List<EventEventSpec>)>.Bad("ErridInBrand.Event_Event_Save_InvalidCTE", $"Mã CTE '{cteCode}' không tồn tại.");

        var mappings = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == cteCode).ToListAsync();
        var mapDict = mappings.ToDictionary(x => x.KDECode);
        var specsIn = input.Specs ?? new List<EventEventSpec>();

        // Kiểm tra trường khóa bắt buộc FlagKey == "1"
        foreach (var reqMap in mappings.Where(m => m.FlagKey == "1"))
        {
            var matched = specsIn.FirstOrDefault(s => s.KDECode == reqMap.KDECode);
            if (matched == null || string.IsNullOrWhiteSpace(matched.KDEValue))
                return BizResult<(EventEvent, List<EventEventSpec>)>.Bad(
                    "ErridInBrand.Event_Event_Save_KDEValueKeyNotAllowNullOrEmpty",
                    $"Trường khóa bắt buộc '{reqMap.KDEDesc ?? reqMap.KDECode}' không được để trống.");
        }

        var eventNo = string.IsNullOrWhiteSpace(evIn.EventNo)
            ? $"EVT{DateTime.UtcNow:yyyyMMddHHmmss}"
            : evIn.EventNo.Trim();
        if (await db.EventEvents.AnyAsync(x => x.EventNo == eventNo))
            return BizResult<(EventEvent, List<EventEventSpec>)>.Bad(
                "ErridInBrand.Event_Event_CheckDB_EventExist", $"Mã sự kiện '{eventNo}' đã tồn tại.");

        var now = NowUtc();
        var evRow = new EventEvent
        {
            EventNo = eventNo,
            NetworkID = string.IsNullOrWhiteSpace(evIn.NetworkID) ? "NET001" : evIn.NetworkID.Trim(),
            OrgID = string.IsNullOrWhiteSpace(evIn.OrgID) ? "ORG001" : evIn.OrgID.Trim(),
            CTECode = cteCode,
            CTEDesc = cte.CTEDesc,
            TplVECode = evIn.TplVECode?.Trim() ?? cte.TplVECode,
            TplVEDetail = evIn.TplVEDetail?.Trim() ?? cte.mtve_TplVEDetail,
            UIStyleCode = evIn.UIStyleCode?.Trim(),
            GLNOrgCode = evIn.GLNOrgCode?.Trim() ?? "8936012340000",
            GLNOrgName = evIn.GLNOrgName?.Trim() ?? "Nhà máy Supe Lâm Thao",
            GPSLat = evIn.GPSLat?.Trim(),
            GPSLong = evIn.GPSLong?.Trim(),
            EventStatus = string.IsNullOrWhiteSpace(evIn.EventStatus) ? "ACTIVE" : evIn.EventStatus.Trim(),
            Remark = evIn.Remark?.Trim(),
            BlockChainKeyEventIdInit = $"BC-{eventNo}",
            BlockChainKeyEventIdCurr = $"BC-{eventNo}",
            CreateDTimeUTC = now,
            CreateBy = actor,
            LUDTimeUTC = now,
            LUBy = actor,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };

        var specRows = new List<EventEventSpec>();
        foreach (var s in specsIn)
        {
            var kCode = (s.KDECode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(kCode))
                return BizResult<(EventEvent, List<EventEventSpec>)>.Bad("ErridInBrand.Event_Event_Save_InvalidKDECode", "Mã KDE không được trống.");
            mapDict.TryGetValue(kCode, out var mp);
            specRows.Add(new EventEventSpec
            {
                EventNo = eventNo,
                CTECode = cteCode,
                KDECode = kCode,
                NetworkID = evRow.NetworkID,
                KDEValue = s.KDEValue?.Trim(),
                KDEValueKeys = s.KDEValueKeys?.Trim(),
                EventStatusSpec = "ACTIVE",
                KDEDesc = mp?.KDEDesc ?? s.KDEDesc,
                mkde_DataType = mp?.mkde_DataType ?? s.mkde_DataType ?? "TEXT",
                mkde_RefNoList = mp?.mkde_RefNoList ?? s.mkde_RefNoList,
                mkde_FlagList = mp?.mkde_FlagList ?? s.mkde_FlagList ?? "0",
                ctekde_FlagKey = mp?.FlagKey ?? s.ctekde_FlagKey ?? "0",
                FlagOSOrgView = mp?.FlagOSOrgView ?? "1",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }

        db.EventEvents.Add(evRow);
        db.EventEventSpecs.AddRange(specRows);
        await db.SaveChangesAsync();
        return BizResult<(EventEvent, List<EventEventSpec>)>.Success((evRow, specRows));
    }

    public async Task<BizResult<(EventEvent Event, List<EventEventSpec> Specs)>> UpdateEventAsync(int id, EventPatch patch, string actor = "api")
    {
        var ev = await db.EventEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (ev == null)
            return BizResult<(EventEvent, List<EventEventSpec>)>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Không tìm thấy sự kiện.");

        if (patch.GLNOrgCode != null) ev.GLNOrgCode = patch.GLNOrgCode.Trim();
        if (patch.GLNOrgName != null) ev.GLNOrgName = patch.GLNOrgName.Trim();
        if (patch.GPSLat != null) ev.GPSLat = patch.GPSLat.Trim();
        if (patch.GPSLong != null) ev.GPSLong = patch.GPSLong.Trim();
        if (patch.EventStatus != null) ev.EventStatus = patch.EventStatus.Trim();
        if (patch.Remark != null) ev.Remark = patch.Remark.Trim();

        var now = NowUtc();
        if (patch.Specs != null)
        {
            var mappings = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == ev.CTECode).ToListAsync();
            foreach (var reqMap in mappings.Where(m => m.FlagKey == "1"))
            {
                var matched = patch.Specs.FirstOrDefault(s => s.KDECode == reqMap.KDECode);
                if (matched == null || string.IsNullOrWhiteSpace(matched.KDEValue))
                    return BizResult<(EventEvent, List<EventEventSpec>)>.Bad(
                        "ErridInBrand.Event_Event_Save_KDEValueKeyNotAllowNullOrEmpty",
                        $"Trường khóa bắt buộc '{reqMap.KDEDesc ?? reqMap.KDECode}' không được để trống.");
            }
            var oldSpecs = await db.EventEventSpecs.Where(s => s.EventNo == ev.EventNo).ToListAsync();
            db.EventEventSpecs.RemoveRange(oldSpecs);
            var mapDict = mappings.ToDictionary(x => x.KDECode);
            foreach (var s in patch.Specs)
            {
                mapDict.TryGetValue(s.KDECode, out var mp);
                db.EventEventSpecs.Add(new EventEventSpec
                {
                    EventNo = ev.EventNo,
                    CTECode = ev.CTECode,
                    KDECode = s.KDECode.Trim(),
                    NetworkID = ev.NetworkID,
                    KDEValue = s.KDEValue?.Trim(),
                    KDEValueKeys = s.KDEValueKeys?.Trim(),
                    EventStatusSpec = "ACTIVE",
                    KDEDesc = mp?.KDEDesc ?? s.KDEDesc,
                    mkde_DataType = mp?.mkde_DataType ?? s.mkde_DataType ?? "TEXT",
                    mkde_RefNoList = mp?.mkde_RefNoList ?? s.mkde_RefNoList,
                    mkde_FlagList = mp?.mkde_FlagList ?? s.mkde_FlagList ?? "0",
                    ctekde_FlagKey = mp?.FlagKey ?? s.ctekde_FlagKey ?? "0",
                    FlagOSOrgView = mp?.FlagOSOrgView ?? "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
        }

        ev.LUDTimeUTC = now;
        ev.LUBy = actor;
        ev.LogLUDTimeUTC = now;
        ev.LogLUBy = actor;
        await db.SaveChangesAsync();
        var specs = await db.EventEventSpecs.AsNoTracking().Where(s => s.EventNo == ev.EventNo).OrderBy(s => s.Id).ToListAsync();
        return BizResult<(EventEvent, List<EventEventSpec>)>.Success((ev, specs));
    }

    public async Task<BizResult<int>> DeleteMultiEventsAsync(IEnumerable<string> eventNos)
    {
        var nos = eventNos.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
        if (nos.Count == 0)
            return BizResult<int>.Bad("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Chưa chọn sự kiện để xóa.");

        var evs = await db.EventEvents.Where(x => nos.Contains(x.EventNo)).ToListAsync();
        if (evs.Count == 0)
            return BizResult<int>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Không tìm thấy sự kiện cần xóa.");

        var specs = await db.EventEventSpecs.Where(s => nos.Contains(s.EventNo)).ToListAsync();
        db.EventEventSpecs.RemoveRange(specs);
        db.EventEvents.RemoveRange(evs);
        await db.SaveChangesAsync();
        return BizResult<int>.Success(evs.Count);
    }
}
