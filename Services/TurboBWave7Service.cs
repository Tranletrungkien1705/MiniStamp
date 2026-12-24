using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 7 — Service & DTOs (12 màn hình 1:1 từ 2019.6.InBrandCloud)
// Toàn bộ mã lỗi lấy 100% từ Error.DMS.Chain.cs / Error.idN.TVAN.cs / Error.idN.OS.PrdCenter.cs / Error.idN.InBrand*.cs.
// ═════════════════════════════════════════════════════════════════════════════

public class MstGovTaxIdPatch
{
    public string? NetworkID { get; set; }
    public string? GovTaxIDParent { get; set; }
    public string? GovTaxIDBUCode { get; set; }
    public string? GovTaxIDBUPattern { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? GovTaxIDLevel { get; set; }
    public string? GovTaxName { get; set; }
    public string? Level { get; set; }
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? FlagActive { get; set; }
}

public class InvoiceImportExcelPatch
{
    public string? CustomerNNTName { get; set; }
    public string? CustomerMST { get; set; }
    public string? SpecName { get; set; }
    public decimal? Qty { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? VATRate { get; set; }
    public string? InvoiceStatus { get; set; }
    public string? ImportResult { get; set; }
    public string? FlagResult { get; set; }
    public string? Remark { get; set; }
}

public class LoadInvoiceTypeByTTTypeModel
{
    public string TTType { get; set; } = "TT68";
    public string FormNo { get; set; } = "1";
    public string Sign { get; set; } = "";
    public string InvoiceNNTTypeCode { get; set; } = "T";
    public string KTTC { get; set; } = "AA";
    public string HasCQTCode { get; set; } = "C";
    public InvoiceTempInvoice? TempInvoice { get; set; }
    public List<MstInvoiceNNTType> NntTypes { get; set; } = new();
    public List<InvoiceTempGroup> TempGroups { get; set; } = new();
}

public class SaveTempInvoiceTTTypeRequest
{
    public string TInvoiceCode { get; set; } = "";
    public string TInvoiceName { get; set; } = "";
    public string MST { get; set; } = "";
    public string TTType { get; set; } = "TT68";
    public string FormNo { get; set; } = "";
    public string Sign { get; set; } = "";
    public string InvoiceType { get; set; } = "01GTKT";
    public string InvoiceNNTTypeCode { get; set; } = "T";
    public string? InvoiceTGroupCode { get; set; }
}

public class ProductIdPatch
{
    public string? SpecCode { get; set; }
    public string? LOTNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? BuyDate { get; set; }
    public string? WarrantyStartDate { get; set; }
    public string? WarrantyExpiredDate { get; set; }
    public int? WarrantyDuration { get; set; }
    public string? Buyer { get; set; }
    public string? ProductIDStatus { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
    public string? Code { get; set; }
}

public class AdminChangePasswordRequest
{
    public string UserCode { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
}

public class NotificationSettingSaveRequest
{
    public string UserCode { get; set; } = "";
    public long NetworkId { get; set; }
    public long UserId { get; set; }
    public bool Sound { get; set; }
    public bool Popup { get; set; }
    public bool Scoped { get; set; }
    public List<string>? VisibleTypeCodes { get; set; }
    public List<NotificationSettingItemDto> Items { get; set; } = new();
}

public class NotificationSettingItemDto
{
    public string SolutionCode { get; set; } = "";
    public string SolutionName { get; set; } = "";
    public string TypeCode { get; set; } = "";
    public string? Description { get; set; }
    public bool Enable { get; set; }
}

public class NotificationSettingViewModel
{
    public NotificationSetting Setting { get; set; } = new();
    public List<NotificationSettingItem> SystemItems { get; set; } = new();
    public List<NotificationSettingItem> SolutionItems { get; set; } = new();
    public List<NotificationSettingItem> AllItems { get; set; } = new();
}

public class ProductOtherInfoPatch
{
    public string? ProductNameEN { get; set; }
    public string? ProductStd { get; set; }
    public string? GTIN { get; set; }
    public string? FlagSerial { get; set; }
    public string? FlagLot { get; set; }
    public string? ProductOrigin { get; set; }
    public string? SSCCType { get; set; }
    public string? ProductQuyCach { get; set; }
    public string? ProductMnfUrl { get; set; }
    public string? ProductIntro { get; set; }
    public string? ProductUserGuide { get; set; }
    public string? ProductDrawing { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
}

public class ProductOtherInfoViewModel
{
    public Product Product { get; set; } = new();
    public List<ProductCustomField> CustomFields { get; set; } = new();
    public List<MstSSCCType> SSCCTypes { get; set; } = new();
    public List<Product> AllProducts { get; set; } = new();
}

public interface ITurboBWave7Service
{
    // 1. Invoice_ImportExcel
    Task<(List<InvoiceImportExcel> Items, int Total)> SearchImportExcelAsync(string? keyword, string? status, string? formNo, string? sign, int page, int pageSize);
    Task<BizResult<InvoiceImportExcel>> CreateImportExcelAsync(InvoiceImportExcel item, string actor);
    Task<BizResult<InvoiceImportExcel>> UpdateImportExcelAsync(int id, InvoiceImportExcelPatch patch, string actor);
    Task<BizResult<bool>> DeleteImportExcelAsync(int id);

    // 2. Mst_GovTaxID
    Task<(List<MstGovTaxID> Items, int Total)> SearchGovTaxIdsAsync(string? govTaxId, string? provinceCode, string? districtCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<MstGovTaxID>> CreateGovTaxIdAsync(MstGovTaxID item, string actor);
    Task<BizResult<MstGovTaxID>> UpdateGovTaxIdAsync(string govTaxId, MstGovTaxIdPatch patch, string actor);
    Task<BizResult<bool>> DeleteGovTaxIdAsync(string govTaxId);

    // 3. Invoice_TempInvoice / LoadInvoiceTypeByTTType
    Task<LoadInvoiceTypeByTTTypeModel> GetInvoiceTypeByTTTypeAsync(string? ttType, string? tInvoiceCode, string? invoiceNntTypeCode);
    Task<BizResult<InvoiceTempInvoice>> SaveTempInvoiceTTTypeAsync(SaveTempInvoiceTTTypeRequest req, string actor);

    // 4. Invoice_Invoice / LoadProductID
    Task<(List<OSPrdCenterPrdProductID> Items, int Total)> SearchProductIdsAsync(string? specCode, string? productId, string? lotNo, string? status, int page, int pageSize);
    Task<BizResult<OSPrdCenterPrdProductID>> CreateProductIdAsync(OSPrdCenterPrdProductID item, string actor);
    Task<BizResult<OSPrdCenterPrdProductID>> UpdateProductIdAsync(string productId, ProductIdPatch patch, string actor);
    Task<BizResult<bool>> DeleteProductIdAsync(string productId);

    // 5 & 6. Account/Reset & Register/ResetPassword
    Task<BizResult<SysUser>> ResetPasswordByEmailOrCodeAsync(ResetPasswordRequest req, string sourceScreen, string actor);

    // 7. Sys_User/ShowPopupChangePassword
    Task<BizResult<SysUser>> AdminChangePasswordAsync(AdminChangePasswordRequest req, string actor);

    // 8. Notification/Setting
    Task<NotificationSettingViewModel> GetNotificationSettingAsync(string? userCode);
    Task<BizResult<NotificationSettingViewModel>> SaveNotificationSettingAsync(NotificationSettingSaveRequest req, string actor);

    // 9. Reports/RptInvF_InventoryOutFGSum
    Task<(List<RptInvFInventoryOutFGSum> Items, decimal TotalQtyOut)> GetRptOutFgSumAsync(string? mst, string? partCode, string? fromDate, string? toDate);
    Task<BizResult<RptInvFInventoryOutFGSum>> CreateRptOutFgSumAsync(RptInvFInventoryOutFGSum item);

    // 10. Reports/RptInvF_InventoryInFGSum
    Task<(List<RptInvFInventoryInFGSum> Items, decimal TotalQtyIn)> GetRptInFgSumAsync(string? partCode, string? fromDate, string? toDate);
    Task<BizResult<RptInvFInventoryInFGSum>> CreateRptInFgSumAsync(RptInvFInventoryInFGSum item);

    // 11. Reports/Rpt_Import_Error
    Task<(List<DvpRptStampUserImportErrSum> Items, decimal TotalQtyErr, decimal TotalSerial)> GetRptImportErrorAsync(string? maDotSx, string? fromDate, string? toDate);
    Task<BizResult<DvpRptStampUserImportErrSum>> CreateRptImportErrorAsync(DvpRptStampUserImportErrSum item);

    // 12. Mst_Product/ProductOtherInformation
    Task<BizResult<ProductOtherInfoViewModel>> GetProductOtherInfoAsync(string? productCode);
    Task<BizResult<Product>> UpdateProductOtherInfoAsync(string productCode, ProductOtherInfoPatch patch, string actor);
    Task<BizResult<ProductCustomField>> UpsertProductCustomFieldAsync(ProductCustomField cf, string actor);
    Task<BizResult<MstSSCCType>> UpsertSSCCTypeAsync(MstSSCCType sscc, string actor);
}

public class TurboBWave7Service(AppDbContext db) : ITurboBWave7Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);

    // ── 1. Invoice_ImportExcel/LoadTableInvoice_ImportExcel ──────────────────
    public async Task<(List<InvoiceImportExcel> Items, int Total)> SearchImportExcelAsync(
        string? keyword, string? status, string? formNo, string? sign, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceImportExcels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var p = $"%{keyword.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceCode, p)
                || (x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, p))
                || EF.Functions.Like(x.SpecCode, p)
                || (x.InvoiceNo != null && EF.Functions.Like(x.InvoiceNo, p)));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            q = q.Where(x => x.InvoiceStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(formNo))
        {
            var fn = formNo.Trim();
            q = q.Where(x => x.FormNo == fn);
        }
        if (!string.IsNullOrWhiteSpace(sign))
        {
            var sg = sign.Trim();
            q = q.Where(x => x.Sign == sg);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<InvoiceImportExcel>> CreateImportExcelAsync(InvoiceImportExcel item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.InvoiceCode))
            return Fail<InvoiceImportExcel>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", "Số tra cứu hóa đơn (InvoiceCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.CustomerNNTCode) || string.IsNullOrWhiteSpace(item.SpecCode))
            return Fail<InvoiceImportExcel>("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceTblInvalid", "Cần nhập mã khách hàng (CustomerNNTCode) và mã hàng hóa (SpecCode).", 400);

        item.InvoiceCode = item.InvoiceCode.Trim();
        item.CustomerNNTCode = item.CustomerNNTCode.Trim();
        item.SpecCode = item.SpecCode.Trim();
        if (item.Idx <= 0) item.Idx = 1;
        if (string.IsNullOrWhiteSpace(item.InvoiceDateUTC)) item.InvoiceDateUTC = DateTime.UtcNow.ToString("yyyy-MM-dd");
        if (string.IsNullOrWhiteSpace(item.InvoiceStatus)) item.InvoiceStatus = "DRAFT";
        if (item.ValInvoice == 0 && item.UnitPrice > 0 && item.Qty > 0)
            item.ValInvoice = Math.Max(0, item.UnitPrice * item.Qty - item.ValDiscount);
        if (item.ValTax == 0 && item.VATRate > 0)
            item.ValTax = Math.Round(item.ValInvoice * item.VATRate / 100m, 0);
        if (string.IsNullOrWhiteSpace(item.FlagResult)) item.FlagResult = "1";
        if (string.IsNullOrWhiteSpace(item.ImportResult)) item.ImportResult = "Hợp lệ";

        var dup = await db.InvoiceImportExcels.AnyAsync(x => x.InvoiceCode == item.InvoiceCode && x.Idx == item.Idx);
        if (dup)
            return Fail<InvoiceImportExcel>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceExist", $"Dòng import '{item.InvoiceCode}#{item.Idx}' đã tồn tại.", 409);

        db.InvoiceImportExcels.Add(item);
        await db.SaveChangesAsync();
        return BizResult<InvoiceImportExcel>.Success(item);
    }

    public async Task<BizResult<InvoiceImportExcel>> UpdateImportExcelAsync(int id, InvoiceImportExcelPatch patch, string actor)
    {
        var row = await db.InvoiceImportExcels.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return Fail<InvoiceImportExcel>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy dòng import #{id}.", 404);

        if (patch.CustomerNNTName != null) row.CustomerNNTName = patch.CustomerNNTName.Trim();
        if (patch.CustomerMST != null) row.CustomerMST = patch.CustomerMST.Trim();
        if (patch.SpecName != null) row.SpecName = patch.SpecName.Trim();
        if (patch.Qty.HasValue) row.Qty = patch.Qty.Value;
        if (patch.UnitPrice.HasValue) row.UnitPrice = patch.UnitPrice.Value;
        if (patch.VATRate.HasValue) row.VATRate = patch.VATRate.Value;
        if (patch.InvoiceStatus != null) row.InvoiceStatus = patch.InvoiceStatus.Trim().ToUpperInvariant();
        if (patch.ImportResult != null) row.ImportResult = patch.ImportResult.Trim();
        if (patch.FlagResult != null) row.FlagResult = patch.FlagResult.Trim();
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();

        if (patch.Qty.HasValue || patch.UnitPrice.HasValue || patch.VATRate.HasValue)
        {
            row.ValInvoice = Math.Max(0, row.UnitPrice * row.Qty - row.ValDiscount);
            row.ValTax = row.VATRate > 0 ? Math.Round(row.ValInvoice * row.VATRate / 100m, 0) : 0;
        }

        await db.SaveChangesAsync();
        return BizResult<InvoiceImportExcel>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteImportExcelAsync(int id)
    {
        var row = await db.InvoiceImportExcels.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return Fail<bool>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy dòng import #{id}.", 404);
        db.InvoiceImportExcels.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 2. LoadData/LoadMst_GovTaxID ─────────────────────────────────────────
    public async Task<(List<MstGovTaxID> Items, int Total)> SearchGovTaxIdsAsync(
        string? govTaxId, string? provinceCode, string? districtCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.MstGovTaxIDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(govTaxId))
        {
            var g = govTaxId.Trim();
            q = q.Where(x => x.GovTaxID == g);
        }
        if (!string.IsNullOrWhiteSpace(provinceCode))
        {
            var pc = provinceCode.Trim();
            q = q.Where(x => x.ProvinceCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(districtCode))
        {
            var dc = districtCode.Trim();
            q = q.Where(x => x.DistrictCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var p = $"%{keyword.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.GovTaxID, p) || EF.Functions.Like(x.GovTaxName, p));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GovTaxID).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<MstGovTaxID>> CreateGovTaxIdAsync(MstGovTaxID item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.GovTaxID))
            return Fail<MstGovTaxID>("ErridNTVAN.Mst_GovTaxID_Create_InvalidGovTaxID", "Mã cơ quan thuế không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.GovTaxName))
            return Fail<MstGovTaxID>("ErridNTVAN.Mst_GovTaxID_Create_InvalidGovTaxName", "Tên cơ quan thuế không được trống.", 400);

        item.GovTaxID = item.GovTaxID.Trim();
        item.GovTaxName = item.GovTaxName.Trim();
        if (await db.MstGovTaxIDs.AnyAsync(x => x.GovTaxID == item.GovTaxID))
            return Fail<MstGovTaxID>("ErridNTVAN.Mst_GovTaxID_CheckDB_GovTaxIDExist", $"Cơ quan thuế '{item.GovTaxID}' đã tồn tại.", 409);

        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.MstGovTaxIDs.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstGovTaxID>.Success(item);
    }

    public async Task<BizResult<MstGovTaxID>> UpdateGovTaxIdAsync(string govTaxId, MstGovTaxIdPatch patch, string actor)
    {
        var code = govTaxId.Trim();
        var row = await db.MstGovTaxIDs.FirstOrDefaultAsync(x => x.GovTaxID == code);
        if (row == null)
            return Fail<MstGovTaxID>("ErridNTVAN.Mst_GovTaxID_CheckDB_GovTaxIDNotFound", $"Không tìm thấy cơ quan thuế '{code}'.", 404);

        if (patch.GovTaxName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.GovTaxName))
                return Fail<MstGovTaxID>("ErridNTVAN.Mst_GovTaxID_Update_InvalidGovTaxName", "Tên cơ quan thuế không được trống.", 400);
            row.GovTaxName = patch.GovTaxName.Trim();
        }
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.GovTaxIDParent != null) row.GovTaxIDParent = patch.GovTaxIDParent.Trim();
        if (patch.GovTaxIDBUCode != null) row.GovTaxIDBUCode = patch.GovTaxIDBUCode.Trim();
        if (patch.GovTaxIDBUPattern != null) row.GovTaxIDBUPattern = patch.GovTaxIDBUPattern.Trim();
        if (patch.ProvinceCode != null) row.ProvinceCode = patch.ProvinceCode.Trim();
        if (patch.DistrictCode != null) row.DistrictCode = patch.DistrictCode.Trim();
        if (patch.GovTaxIDLevel != null) row.GovTaxIDLevel = patch.GovTaxIDLevel.Trim();
        if (patch.Level != null) row.Level = patch.Level.Trim();
        if (patch.Address != null) row.Address = patch.Address.Trim();
        if (patch.ContactEmail != null) row.ContactEmail = patch.ContactEmail.Trim();
        if (patch.ContactPhone != null) row.ContactPhone = patch.ContactPhone.Trim();
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<MstGovTaxID>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteGovTaxIdAsync(string govTaxId)
    {
        var code = govTaxId.Trim();
        var row = await db.MstGovTaxIDs.FirstOrDefaultAsync(x => x.GovTaxID == code);
        if (row == null)
            return Fail<bool>("ErridNTVAN.Mst_GovTaxID_CheckDB_GovTaxIDNotFound", $"Không tìm thấy cơ quan thuế '{code}'.", 404);
        db.MstGovTaxIDs.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3. Invoice_TempInvoice/LoadInvoiceTypeByTTType ───────────────────────
    public async Task<LoadInvoiceTypeByTTTypeModel> GetInvoiceTypeByTTTypeAsync(string? ttType, string? tInvoiceCode, string? invoiceNntTypeCode)
    {
        var tt = string.IsNullOrWhiteSpace(ttType) ? "TT68" : ttType.Trim().ToUpperInvariant();
        if (tt != "TT32" && tt != "TT68") tt = "TT68";

        var nntTypes = await db.MstInvoiceNNTTypes.AsNoTracking()
            .Where(x => x.FlagActive == "1")
            .OrderBy(x => x.InvoiceNNTTypeCode)
            .ToListAsync();
        var groups = await db.InvoiceTempGroups.AsNoTracking()
            .Where(g => g.TTType == tt || g.TTType == null || g.TTType == "")
            .OrderBy(g => g.InvoiceTGroupCode)
            .ToListAsync();

        InvoiceTempInvoice? tpl = null;
        if (!string.IsNullOrWhiteSpace(tInvoiceCode))
        {
            var code = tInvoiceCode.Trim();
            tpl = await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(t => t.TInvoiceCode == code);
        }
        tpl ??= await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(t => t.itg_TTType == tt);

        var nntCode = !string.IsNullOrWhiteSpace(invoiceNntTypeCode)
            ? invoiceNntTypeCode.Trim().ToUpperInvariant()
            : (tpl?.Sign?.Length == 7 ? tpl.Sign.Substring(4, 1) : "T");
        var kttc = tpl?.Sign?.Length == 7 ? tpl.Sign.Substring(5, 2) : "AA";
        var hasCqt = tpl?.Sign?.Length == 7 && (tpl.Sign[1] == 'C' || tpl.Sign[1] == 'K') ? tpl.Sign[1].ToString() : "C";
        var invDigit = tpl?.Sign?.Length == 7 ? tpl.Sign[..1] : ((tpl?.InvoiceType ?? "").StartsWith("02") ? "2" : "1");
        var yy = DateTime.UtcNow.ToString("yy");
        var defaultSign = tt == "TT68" ? $"{invDigit}{hasCqt}{yy}{nntCode}{kttc}" : (tpl?.Sign ?? $"LT/{yy}E");
        var defaultFormNo = tt == "TT68" ? (tpl?.FormNo ?? "1") : (tpl?.FormNo ?? "01GTKT0/001");

        return new LoadInvoiceTypeByTTTypeModel
        {
            TTType = tt,
            FormNo = defaultFormNo,
            Sign = tpl?.Sign ?? defaultSign,
            InvoiceNNTTypeCode = nntCode,
            KTTC = kttc,
            HasCQTCode = hasCqt,
            TempInvoice = tpl,
            NntTypes = nntTypes,
            TempGroups = groups
        };
    }

    public async Task<BizResult<InvoiceTempInvoice>> SaveTempInvoiceTTTypeAsync(SaveTempInvoiceTTTypeRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.TInvoiceCode))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidTInvoiceCode", "Mã mẫu hóa đơn không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.FormNo))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidFormNo", "Mẫu số hóa đơn không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.Sign))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidSign", "Ký hiệu hóa đơn không được trống.", 400);

        var code = req.TInvoiceCode.Trim();
        var mst = string.IsNullOrWhiteSpace(req.MST) ? "0106881234" : req.MST.Trim();
        var formNo = req.FormNo.Trim();
        var sign = req.Sign.Trim().ToUpperInvariant();
        var tt = string.IsNullOrWhiteSpace(req.TTType) ? "TT68" : req.TTType.Trim().ToUpperInvariant();
        var nntCode = string.IsNullOrWhiteSpace(req.InvoiceNNTTypeCode) ? "T" : req.InvoiceNNTTypeCode.Trim().ToUpperInvariant();

        if (tt == "TT68")
        {
            var validNnt = await db.MstInvoiceNNTTypes.AnyAsync(x => x.InvoiceNNTTypeCode == nntCode && x.FlagActive == "1");
            if (!validNnt)
                return Fail<InvoiceTempInvoice>("ErridNTVAN.Mst_InvoiceNNTType_Get", $"Loại đối tượng NNT '{nntCode}' không hợp lệ theo TT68.", 400);
            if (sign.Length != 7 || (sign[1] != 'C' && sign[1] != 'K') || !char.IsDigit(sign[0]) || !char.IsDigit(sign[2]) || !char.IsDigit(sign[3]))
                return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckFormatSign", "Ký hiệu TT68 phải đủ 7 ký tự (ví dụ 1C26TAA).", 400);
        }
        else if (tt == "TT32")
        {
            const string allowed = "ABCDEGHKLMNPQRSTUVXY";
            if (sign.Length != 6 || !allowed.Contains(sign[0]) || !allowed.Contains(sign[1]) || sign[2] != '/' || !char.IsDigit(sign[3]) || !char.IsDigit(sign[4]) || sign[5] != 'E')
                return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckFormatSign", "Ký hiệu TT32 phải đúng 6 ký tự dạng [2 chữ cái]/[yy]E (ví dụ LT/26E).", 400);
        }

        var existing = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.TInvoiceCode == code);
        var now = NowUtc();
        if (existing == null)
        {
            var dupForm = await db.InvoiceTempInvoices.AnyAsync(x => x.MST == mst && x.FormNo == formNo && x.Sign == sign);
            if (dupForm)
                return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckFormNo_ExistFormNo", "Mẫu số và ký hiệu hóa đơn đã tồn tại.", 409);

            existing = new InvoiceTempInvoice
            {
                TInvoiceCode = code,
                TInvoiceName = string.IsNullOrWhiteSpace(req.TInvoiceName) ? $"Mẫu HĐ {tt} {sign}" : req.TInvoiceName.Trim(),
                MST = mst,
                FormNo = formNo,
                Sign = sign,
                InvoiceType = string.IsNullOrWhiteSpace(req.InvoiceType) ? "01GTKT" : req.InvoiceType.Trim(),
                InvoiceTGroupCode = req.InvoiceTGroupCode?.Trim(),
                itg_TTType = tt,
                TInvoiceStatus = "PENDING",
                FlagActive = "1",
                CreateDTimeUTC = now,
                CreateBy = actor,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            db.InvoiceTempInvoices.Add(existing);
        }
        else
        {
            existing.FormNo = formNo;
            existing.Sign = sign;
            if (!string.IsNullOrWhiteSpace(req.TInvoiceName)) existing.TInvoiceName = req.TInvoiceName.Trim();
            if (!string.IsNullOrWhiteSpace(req.InvoiceType)) existing.InvoiceType = req.InvoiceType.Trim();
            if (req.InvoiceTGroupCode != null) existing.InvoiceTGroupCode = req.InvoiceTGroupCode.Trim();
            existing.itg_TTType = tt;
            existing.LUDTimeUTC = now;
            existing.LUBy = actor;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
        }
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempInvoice>.Success(existing);
    }

    // ── 4. Invoice_Invoice/LoadProductID ─────────────────────────────────────
    public async Task<(List<OSPrdCenterPrdProductID> Items, int Total)> SearchProductIdsAsync(
        string? specCode, string? productId, string? lotNo, string? status, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterPrdProductIDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(specCode))
        {
            var sc = specCode.Trim();
            q = q.Where(x => x.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(lotNo))
        {
            var ln = lotNo.Trim();
            q = q.Where(x => x.LOTNo == ln);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            q = q.Where(x => x.ProductIDStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(productId))
        {
            var p = $"%{productId.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ProductID, p) || (x.ms_SpecName != null && EF.Functions.Like(x.ms_SpecName, p)));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterPrdProductID>> CreateProductIdAsync(OSPrdCenterPrdProductID item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.ProductID) || string.IsNullOrWhiteSpace(item.SpecCode))
            return Fail<OSPrdCenterPrdProductID>("ErridInBrand.OS_PrdCenter_Prd_ProductID_Create", "Cần nhập ProductID và SpecCode.", 400);

        item.ProductID = item.ProductID.Trim();
        item.SpecCode = item.SpecCode.Trim();
        if (await db.OSPrdCenterPrdProductIDs.AnyAsync(x => x.ProductID == item.ProductID))
            return Fail<OSPrdCenterPrdProductID>("ErridInBrand.OS_PrdCenter_Prd_ProductID_Create", $"ProductID '{item.ProductID}' đã tồn tại.", 409);

        if (string.IsNullOrWhiteSpace(item.ProductIDStatus)) item.ProductIDStatus = "ACTIVE";
        if (string.IsNullOrWhiteSpace(item.FlagExist)) item.FlagExist = "1";
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterPrdProductIDs.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterPrdProductID>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterPrdProductID>> UpdateProductIdAsync(string productId, ProductIdPatch patch, string actor)
    {
        var pid = productId.Trim();
        var row = await db.OSPrdCenterPrdProductIDs.FirstOrDefaultAsync(x => x.ProductID == pid);
        if (row == null)
            return Fail<OSPrdCenterPrdProductID>("ErridInBrand.OS_PrdCenter_Prd_ProductID_Get", $"Không tìm thấy ProductID '{pid}'.", 404);

        if (patch.SpecCode != null) row.SpecCode = patch.SpecCode.Trim();
        if (patch.LOTNo != null) row.LOTNo = patch.LOTNo.Trim();
        if (patch.ProductionDate != null) row.ProductionDate = patch.ProductionDate.Trim();
        if (patch.BuyDate != null) row.BuyDate = patch.BuyDate.Trim();
        if (patch.WarrantyStartDate != null) row.WarrantyStartDate = patch.WarrantyStartDate.Trim();
        if (patch.WarrantyExpiredDate != null) row.WarrantyExpiredDate = patch.WarrantyExpiredDate.Trim();
        if (patch.WarrantyDuration.HasValue) row.WarrantyDuration = patch.WarrantyDuration.Value;
        if (patch.Buyer != null) row.Buyer = patch.Buyer.Trim();
        if (patch.ProductIDStatus != null) row.ProductIDStatus = patch.ProductIDStatus.Trim().ToUpperInvariant();
        if (patch.CustomField1 != null) row.CustomField1 = patch.CustomField1.Trim();
        if (patch.CustomField2 != null) row.CustomField2 = patch.CustomField2.Trim();
        if (patch.CustomField3 != null) row.CustomField3 = patch.CustomField3.Trim();
        if (patch.CustomField4 != null) row.CustomField4 = patch.CustomField4.Trim();
        if (patch.CustomField5 != null) row.CustomField5 = patch.CustomField5.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterPrdProductID>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteProductIdAsync(string productId)
    {
        var pid = productId.Trim();
        var row = await db.OSPrdCenterPrdProductIDs.FirstOrDefaultAsync(x => x.ProductID == pid);
        if (row == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Prd_ProductID_Delete", $"Không tìm thấy ProductID '{pid}'.", 404);
        db.OSPrdCenterPrdProductIDs.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 5 & 6. Account/Reset & Register/ResetPassword ────────────────────────
    public async Task<BizResult<SysUser>> ResetPasswordByEmailOrCodeAsync(ResetPasswordRequest req, string sourceScreen, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.Email))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Email tài khoản không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Trim().Length < 6)
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Mật khẩu mới phải có ít nhất 6 ký tự.", 400);
        if (TenantContext.IsBlockedSampleKey(req.NewPassword))
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", StampPassword.BlockedMessage, 400);
        if (!string.Equals(req.NewPassword, req.ConfirmPassword, StringComparison.Ordinal))
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Nhập lại mật khẩu mới không khớp.", 400);

        var email = req.Email.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == email || u.EMail == email || u.ACEmail == email);
            if (user == null)
                return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{email}'.", 404);
            if (user.FlagActive != "1")
                return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_FlagActiveNotMatched", $"Tài khoản '{user.UserCode}' đang ngừng hoạt động.", 400);

            if (!string.IsNullOrWhiteSpace(req.Code))
            {
                var resetCode = req.Code.Trim();
                var log = await db.PasswordResetLogs.FirstOrDefaultAsync(l => l.ResetCode == resetCode);
                if (log == null || !string.Equals(log.Email, email, StringComparison.OrdinalIgnoreCase) && !string.Equals(log.UserCode, user.UserCode, StringComparison.OrdinalIgnoreCase))
                    return Fail<SysUser>("ErridNTVAN.Sys_User_ResetPassword", "Mã đặt lại mật khẩu (UUIDCode) không hợp lệ.", 400);
                if (string.Equals(log.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                    return Fail<SysUser>("ErridNTVAN.Sys_User_ResetPassword", "Mã đặt lại mật khẩu đã được sử dụng trước đó.", 400);
                log.Status = "COMPLETED";
                log.LogLUDTimeUTC = NowUtc();
                log.LogLUBy = actor;
            }
            else
            {
                db.PasswordResetLogs.Add(new PasswordResetLog
                {
                    ResetCode = $"RST-{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
                    Email = email,
                    MST = user.MST,
                    UserCode = user.UserCode,
                    SourceScreen = sourceScreen,
                    Status = "COMPLETED",
                    CreatedDTimeUTC = NowUtc(),
                    ExpiresDTimeUTC = DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss"),
                    LogLUDTimeUTC = NowUtc(),
                    LogLUBy = actor
                });
            }

            user.UserPassword = StampPassword.Hash(req.NewPassword);
            user.LogLUDTimeUTC = NowUtc();
            user.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<SysUser>.Success(user);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<SysUser>("ErridNTVAN.Sys_User_ResetPassword", ex.Message, 400);
        }
    }

    // ── 7. Sys_User/ShowPopupChangePassword ──────────────────────────────────
    public async Task<BizResult<SysUser>> AdminChangePasswordAsync(AdminChangePasswordRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.UserCode))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Trim().Length < 6)
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Mật khẩu mới phải có ít nhất 6 ký tự.", 400);
        if (TenantContext.IsBlockedSampleKey(req.NewPassword))
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", StampPassword.BlockedMessage, 400);
        if (!string.Equals(req.NewPassword, req.ConfirmPassword, StringComparison.Ordinal))
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Nhập lại mật khẩu mới không khớp.", 400);

        var code = req.UserCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var user = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == code);
            if (user == null)
                return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy người dùng '{code}'.", 404);

            user.UserPassword = StampPassword.Hash(req.NewPassword);
            user.LogLUDTimeUTC = NowUtc();
            user.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<SysUser>.Success(user);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword", ex.Message, 400);
        }
    }

    // ── 8. Notification/Setting ──────────────────────────────────────────────
    public async Task<NotificationSettingViewModel> GetNotificationSettingAsync(string? userCode)
    {
        var uc = string.IsNullOrWhiteSpace(userCode) ? "admin@lamthao.vn" : userCode.Trim();
        var setting = await db.NotificationSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserCode == uc)
            ?? await db.NotificationSettings.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync()
            ?? new NotificationSetting { UserCode = uc, NetworkId = 10001, UserId = 1001, Sound = true, Popup = true };

        var items = await db.NotificationSettingItems.AsNoTracking()
            .Where(x => x.UserCode == setting.UserCode)
            .OrderBy(x => x.SolutionCode)
            .ThenBy(x => x.TypeCode)
            .ToListAsync();

        var excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "CUSTOMERCENTER", "CUSCENTER", "PRODUCTCENTER", "PRDCENTER" };
        var filtered = items.Where(i => !string.IsNullOrWhiteSpace(i.SolutionCode) && !excluded.Contains(i.SolutionCode)).ToList();

        return new NotificationSettingViewModel
        {
            Setting = setting,
            SystemItems = filtered.Where(i => string.Equals(i.SolutionCode, "System", StringComparison.Ordinal)).ToList(),
            SolutionItems = filtered.Where(i => !string.Equals(i.SolutionCode, "System", StringComparison.Ordinal)).ToList(),
            AllItems = items
        };
    }

    public async Task<BizResult<NotificationSettingViewModel>> SaveNotificationSettingAsync(NotificationSettingSaveRequest req, string actor)
    {
        var uc = string.IsNullOrWhiteSpace(req.UserCode) ? "admin@lamthao.vn" : req.UserCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var setting = await db.NotificationSettings.FirstOrDefaultAsync(x => x.UserCode == uc);
            if (setting == null)
            {
                setting = new NotificationSetting
                {
                    UserCode = uc,
                    NetworkId = req.NetworkId > 0 ? req.NetworkId : 10001,
                    UserId = req.UserId > 0 ? req.UserId : 1001,
                    Sound = req.Sound,
                    Popup = req.Popup,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.NotificationSettings.Add(setting);
            }
            else
            {
                setting.Sound = req.Sound;
                setting.Popup = req.Popup;
                if (req.NetworkId > 0) setting.NetworkId = req.NetworkId;
                setting.LogLUDTimeUTC = now;
                setting.LogLUBy = actor;
            }

            if (req.Items != null && req.Items.Count > 0)
            {
                if (req.Scoped && (req.VisibleTypeCodes == null || req.VisibleTypeCodes.Count == 0))
                {
                    await db.SaveChangesAsync();
                    await tx.CommitAsync();
                    return BizResult<NotificationSettingViewModel>.Success(await GetNotificationSettingAsync(uc));
                }

                var visibleSet = req.Scoped && req.VisibleTypeCodes != null
                    ? new HashSet<string>(req.VisibleTypeCodes.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()), StringComparer.OrdinalIgnoreCase)
                    : null;

                var existingItems = await db.NotificationSettingItems.Where(x => x.UserCode == uc).ToListAsync();
                foreach (var dto in req.Items)
                {
                    if (string.IsNullOrWhiteSpace(dto.TypeCode) || string.IsNullOrWhiteSpace(dto.SolutionCode)) continue;
                    var tc = dto.TypeCode.Trim();
                    if (visibleSet != null && !visibleSet.Contains(tc)) continue;
                    var sc = dto.SolutionCode.Trim();
                    var found = existingItems.FirstOrDefault(e => e.TypeCode == tc && e.SolutionCode == sc);
                    if (found != null)
                    {
                        found.Enable = dto.Enable;
                        if (!string.IsNullOrWhiteSpace(dto.SolutionName)) found.SolutionName = dto.SolutionName.Trim();
                        if (dto.Description != null) found.Description = dto.Description.Trim();
                    }
                    else
                    {
                        db.NotificationSettingItems.Add(new NotificationSettingItem
                        {
                            UserCode = uc,
                            NetworkId = setting.NetworkId,
                            SolutionCode = sc,
                            SolutionName = string.IsNullOrWhiteSpace(dto.SolutionName) ? sc : dto.SolutionName.Trim(),
                            TypeCode = tc,
                            Description = dto.Description?.Trim(),
                            Enable = dto.Enable
                        });
                    }
                }
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<NotificationSettingViewModel>.Success(await GetNotificationSettingAsync(uc));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<NotificationSettingViewModel>("ErridN.GenEngine.CmSys_InvalidTid", ex.Message, 400);
        }
    }

    // ── 9. Reports/RptInvF_InventoryOutFGSum ─────────────────────────────────
    public async Task<(List<RptInvFInventoryOutFGSum> Items, decimal TotalQtyOut)> GetRptOutFgSumAsync(
        string? mst, string? partCode, string? fromDate, string? toDate)
    {
        var q = db.RptInvFInventoryOutFGSums.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            q = q.Where(x => x.AgentCode == m || x.DLCode == m);
        }
        if (!string.IsNullOrWhiteSpace(partCode) && !string.Equals(partCode.Trim(), "Tất cả", StringComparison.OrdinalIgnoreCase))
        {
            var pc = partCode.Trim();
            q = q.Where(x => x.PartCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.ApprDTimeUTC == null || string.Compare(x.ApprDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(x => x.ApprDTimeUTC == null || string.Compare(x.ApprDTimeUTC, td) <= 0);
        }
        var items = await q.OrderBy(x => x.InvCode).ThenBy(x => x.PartCode).AsNoTracking().ToListAsync();
        return (items, items.Sum(x => x.TotalQtyOut));
    }

    public async Task<BizResult<RptInvFInventoryOutFGSum>> CreateRptOutFgSumAsync(RptInvFInventoryOutFGSum item)
    {
        if (string.IsNullOrWhiteSpace(item.InvCode) || string.IsNullOrWhiteSpace(item.PartCode))
            return Fail<RptInvFInventoryOutFGSum>("ErridInBrand.DVP_InvF_InventoryOut_Get", "Cần nhập mã kho (InvCode) và mã sản phẩm (PartCode).", 400);
        item.InvCode = item.InvCode.Trim();
        item.PartCode = item.PartCode.Trim();
        if (string.IsNullOrWhiteSpace(item.ApprDTimeUTC)) item.ApprDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd");
        db.RptInvFInventoryOutFGSums.Add(item);
        await db.SaveChangesAsync();
        return BizResult<RptInvFInventoryOutFGSum>.Success(item);
    }

    // ── 10. Reports/RptInvF_InventoryInFGSum ─────────────────────────────────
    public async Task<(List<RptInvFInventoryInFGSum> Items, decimal TotalQtyIn)> GetRptInFgSumAsync(
        string? partCode, string? fromDate, string? toDate)
    {
        var q = db.RptInvFInventoryInFGSums.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(partCode) && !string.Equals(partCode.Trim(), "Tất cả", StringComparison.OrdinalIgnoreCase))
        {
            var pc = partCode.Trim();
            q = q.Where(x => x.PartCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.ApprDTimeUTC == null || string.Compare(x.ApprDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(x => x.ApprDTimeUTC == null || string.Compare(x.ApprDTimeUTC, td) <= 0);
        }
        var items = await q.OrderBy(x => x.InvCode).ThenBy(x => x.PartCode).AsNoTracking().ToListAsync();
        return (items, items.Sum(x => x.TotalQtyIn));
    }

    public async Task<BizResult<RptInvFInventoryInFGSum>> CreateRptInFgSumAsync(RptInvFInventoryInFGSum item)
    {
        if (string.IsNullOrWhiteSpace(item.InvCode) || string.IsNullOrWhiteSpace(item.PartCode))
            return Fail<RptInvFInventoryInFGSum>("ErridInBrand.DVP_InvF_InventoryIn_Get", "Cần nhập mã kho (InvCode) và mã sản phẩm (PartCode).", 400);
        item.InvCode = item.InvCode.Trim();
        item.PartCode = item.PartCode.Trim();
        if (string.IsNullOrWhiteSpace(item.ApprDTimeUTC)) item.ApprDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd");
        db.RptInvFInventoryInFGSums.Add(item);
        await db.SaveChangesAsync();
        return BizResult<RptInvFInventoryInFGSum>.Success(item);
    }

    // ── 11. Reports/Rpt_Import_Error ─────────────────────────────────────────
    public async Task<(List<DvpRptStampUserImportErrSum> Items, decimal TotalQtyErr, decimal TotalSerial)> GetRptImportErrorAsync(
        string? maDotSx, string? fromDate, string? toDate)
    {
        var q = db.DvpRptStampUserImportErrSums.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(maDotSx))
        {
            var code = maDotSx.Trim();
            q = q.Where(x => x.IF_SUIENo == code);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.ImportDTimeUTC == null || string.Compare(x.ImportDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(x => x.ImportDTimeUTC == null || string.Compare(x.ImportDTimeUTC, td) <= 0);
        }
        var items = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return (items, items.Sum(x => x.Qty), items.Sum(x => x.TotalIDNo_User));
    }

    public async Task<BizResult<DvpRptStampUserImportErrSum>> CreateRptImportErrorAsync(DvpRptStampUserImportErrSum item)
    {
        if (string.IsNullOrWhiteSpace(item.IF_SUIENo))
            return Fail<DvpRptStampUserImportErrSum>("ErridN.GenEngine.CmSys_InvalidTid", "Mã đợt sản xuất (IF_SUIENo) không được trống.", 400);
        item.IF_SUIENo = item.IF_SUIENo.Trim();
        if (string.IsNullOrWhiteSpace(item.ImportDTimeUTC)) item.ImportDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd");
        db.DvpRptStampUserImportErrSums.Add(item);
        await db.SaveChangesAsync();
        return BizResult<DvpRptStampUserImportErrSum>.Success(item);
    }

    // ── 12. Mst_Product/ProductOtherInformation ──────────────────────────────
    public async Task<BizResult<ProductOtherInfoViewModel>> GetProductOtherInfoAsync(string? productCode)
    {
        var all = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        Product? prd = null;
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            prd = all.FirstOrDefault(p => p.ProductCode == pc || p.Code == pc || p.ProductCodeUser == pc);
            if (prd == null)
                return Fail<ProductOtherInfoViewModel>("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy sản phẩm '{pc}'.", 404);
        }
        prd ??= all.FirstOrDefault() ?? new Product { Code = "SP001", ProductCode = "PRD.SP001", Name = "Sản phẩm mẫu" };

        var cfs = await db.ProductCustomFields.AsNoTracking().Where(c => c.FlagActive == "1").OrderBy(c => c.ProductCustomFieldCode).ToListAsync();
        var ssccs = await db.MstSSCCTypes.AsNoTracking().Where(s => s.FlagActive == "1").OrderBy(s => s.SSCCType).ToListAsync();

        return BizResult<ProductOtherInfoViewModel>.Success(new ProductOtherInfoViewModel
        {
            Product = prd,
            CustomFields = cfs,
            SSCCTypes = ssccs,
            AllProducts = all
        });
    }

    public async Task<BizResult<Product>> UpdateProductOtherInfoAsync(string productCode, ProductOtherInfoPatch patch, string actor)
    {
        var pc = productCode.Trim();
        var prd = await db.Products.FirstOrDefaultAsync(p => p.ProductCode == pc || p.Code == pc || p.ProductCodeUser == pc);
        if (prd == null)
            return Fail<Product>("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy sản phẩm '{pc}'.", 404);

        if (patch.FlagSerial != null && patch.FlagSerial != "0" && patch.FlagSerial != "1")
            return Fail<Product>("ErridInBrand.Mst_Product_Update_Input_FlagSerialInvalid", "FlagSerial chỉ nhận 1 hoặc 0.", 400);
        if (patch.FlagLot != null && patch.FlagLot != "0" && patch.FlagLot != "1")
            return Fail<Product>("ErridInBrand.Mst_Product_Update_Input_FlagLotInvalid", "FlagLot chỉ nhận 1 hoặc 0.", 400);

        if (patch.ProductNameEN != null) prd.ProductNameEN = patch.ProductNameEN.Trim();
        if (patch.ProductStd != null) prd.ProductStd = patch.ProductStd.Trim();
        if (patch.GTIN != null) prd.GTIN = patch.GTIN.Trim();
        if (patch.FlagSerial != null) prd.FlagSerial = patch.FlagSerial.Trim();
        if (patch.FlagLot != null) prd.FlagLot = patch.FlagLot.Trim();
        if (patch.ProductOrigin != null) prd.ProductOrigin = patch.ProductOrigin.Trim();
        if (patch.SSCCType != null) prd.SSCCType = patch.SSCCType.Trim();
        if (patch.ProductQuyCach != null) prd.ProductQuyCach = patch.ProductQuyCach.Trim();
        if (patch.ProductMnfUrl != null) prd.ProductMnfUrl = patch.ProductMnfUrl.Trim();
        if (patch.ProductIntro != null) prd.ProductIntro = patch.ProductIntro.Trim();
        if (patch.ProductUserGuide != null) prd.ProductUserGuide = patch.ProductUserGuide.Trim();
        if (patch.ProductDrawing != null) prd.ProductDrawing = patch.ProductDrawing.Trim();
        if (patch.CustomField1 != null) prd.CustomField1 = patch.CustomField1.Trim();
        if (patch.CustomField2 != null) prd.CustomField2 = patch.CustomField2.Trim();
        if (patch.CustomField3 != null) prd.CustomField3 = patch.CustomField3.Trim();
        if (patch.CustomField4 != null) prd.CustomField4 = patch.CustomField4.Trim();
        if (patch.CustomField5 != null) prd.CustomField5 = patch.CustomField5.Trim();

        var now = NowUtc();
        prd.LUDTimeUTC = now;
        prd.LUBy = actor;
        prd.LogLUDTimeUTC = now;
        prd.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<Product>.Success(prd);
    }

    public async Task<BizResult<ProductCustomField>> UpsertProductCustomFieldAsync(ProductCustomField cf, string actor)
    {
        if (string.IsNullOrWhiteSpace(cf.ProductCustomFieldCode) || string.IsNullOrWhiteSpace(cf.ProductCustomFieldName))
            return Fail<ProductCustomField>("ErrProductCenter.Product_CustomField_Save", "Cần nhập ProductCustomFieldCode và ProductCustomFieldName.", 400);

        var code = cf.ProductCustomFieldCode.Trim();
        var existing = await db.ProductCustomFields.FirstOrDefaultAsync(x => x.ProductCustomFieldCode == code);
        var now = NowUtc();
        if (existing == null)
        {
            cf.ProductCustomFieldCode = code;
            cf.ProductCustomFieldName = cf.ProductCustomFieldName.Trim();
            cf.DBPhysicalType = string.IsNullOrWhiteSpace(cf.DBPhysicalType) ? "TEXT" : cf.DBPhysicalType.Trim().ToUpperInvariant();
            cf.FlagActive = string.IsNullOrWhiteSpace(cf.FlagActive) ? "1" : cf.FlagActive.Trim();
            cf.LogLUDTimeUTC = now;
            cf.LogLUBy = actor;
            db.ProductCustomFields.Add(cf);
            await db.SaveChangesAsync();
            return BizResult<ProductCustomField>.Success(cf);
        }
        existing.ProductCustomFieldName = cf.ProductCustomFieldName.Trim();
        if (!string.IsNullOrWhiteSpace(cf.DBPhysicalType)) existing.DBPhysicalType = cf.DBPhysicalType.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(cf.FlagActive)) existing.FlagActive = cf.FlagActive.Trim();
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<ProductCustomField>.Success(existing);
    }

    public async Task<BizResult<MstSSCCType>> UpsertSSCCTypeAsync(MstSSCCType sscc, string actor)
    {
        if (string.IsNullOrWhiteSpace(sscc.SSCCType) || string.IsNullOrWhiteSpace(sscc.SSCCTypeName))
            return Fail<MstSSCCType>("ErridInBrand.Mst_SSCCType_CheckDB_SSCCTypeNotFound", "Cần nhập SSCCType và SSCCTypeName.", 400);

        var code = sscc.SSCCType.Trim();
        var existing = await db.MstSSCCTypes.FirstOrDefaultAsync(x => x.SSCCType == code);
        var now = NowUtc();
        if (existing == null)
        {
            sscc.SSCCType = code;
            sscc.SSCCTypeName = sscc.SSCCTypeName.Trim();
            sscc.FlagActive = string.IsNullOrWhiteSpace(sscc.FlagActive) ? "1" : sscc.FlagActive.Trim();
            sscc.LogLUDTimeUTC = now;
            sscc.LogLUBy = actor;
            db.MstSSCCTypes.Add(sscc);
            await db.SaveChangesAsync();
            return BizResult<MstSSCCType>.Success(sscc);
        }
        existing.SSCCTypeName = sscc.SSCCTypeName.Trim();
        if (!string.IsNullOrWhiteSpace(sscc.FlagActive)) existing.FlagActive = sscc.FlagActive.Trim();
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstSSCCType>.Success(existing);
    }
}
