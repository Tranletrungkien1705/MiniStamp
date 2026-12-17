using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 9 (FINAL-B) — Service & DTOs (12 màn hình 1:1)
// Toàn bộ mã lỗi lấy 100% từ Error.idN.OS.PrdCenter.cs / Error.InBrand.RptSvQLND.cs / Error.DMS.Chain.cs / Error.idN.TVAN.cs.
// ═════════════════════════════════════════════════════════════════════════════

public class BrandPatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? BrandName { get; set; }
    public string? NetworkBrandCode { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class ModelPatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? ModelName { get; set; }
    public string? OrgModelCode { get; set; }
    public string? BrandCode { get; set; }
    public string? NetworkModelCode { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class CurrencyExPatch
{
    public string? CurrencyName { get; set; }
    public string? BaseCurrencyCode { get; set; }
    public decimal? BuyRate { get; set; }
    public decimal? SellRate { get; set; }
    public string? UpdatedTime { get; set; }
    public string? InterEx { get; set; }
    public string? Remark { get; set; }
}

public class SpecPricePatch
{
    public decimal? BuyPrice { get; set; }
    public decimal? SellPrice { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal? DiscountVND { get; set; }
    public string? VATRateCode { get; set; }
    public string? EffectDTimeStart { get; set; }
    public string? EffectDTimeEnd { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class SpecTypePatch
{
    public string? SpecTypeName { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class SpecUnitPatch
{
    public string? StandardUnitCode { get; set; }
    public string? SpecUnitDesc { get; set; }
    public decimal? Qty { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public decimal? Volume { get; set; }
    public decimal? Weight { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class NotifyPatch
{
    public string? TopicID { get; set; }
    public string? NotifyType { get; set; }
    public string? NotifyChannelID { get; set; }
    public string? NotifyDTimeFrom { get; set; }
    public string? NotifyDTimeTo { get; set; }
    public string? NotifyTitle { get; set; }
    public string? NotifyContent { get; set; }
    public string? NotifyStatus { get; set; }
    public string? Remark { get; set; }
}

public class ExchangePolicyDtlDto
{
    public string ProductCode { get; set; } = "";
    public string? ProductCodeUser { get; set; }
    public string? ProductName { get; set; }
    public decimal ValExchangePoint { get; set; }
    public decimal QtyRemain { get; set; }
    public string? ProductImagePath { get; set; }
}

public class ExchangePolicySaveRequest
{
    public string PolicyNo { get; set; } = "";
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? EffDatePolicyFrom { get; set; }
    public string? EffDatePolicyTo { get; set; }
    public string? ExchangeGuide { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
    public List<ExchangePolicyDtlDto>? Items { get; set; }
}

public class ExchangePolicyVm
{
    public RptSvNDPlcExchangePolicy? Policy { get; set; }
    public List<RptSvNDPlcExchangePolicyDtl> Details { get; set; } = new();
    public List<Product> AvailableProducts { get; set; } = new();
}

public class SysModulePatch
{
    public string? SolutionCode { get; set; }
    public string? ModuleName { get; set; }
    public string? Description { get; set; }
    public int? QtyInvoice { get; set; }
    public decimal? ValCapacity { get; set; }
    public string? FlagActive { get; set; }
    public string? ss_SolutionName { get; set; }
}

public class ColumnInGroupVm
{
    public string Role { get; set; } = "";
    public List<ViewGroupView> Groups { get; set; } = new();
    public List<ViewColumnView> VisibleColumns { get; set; } = new();
    public List<ViewColumnView> HiddenColumns { get; set; } = new();
}

public class ColumnInGroupSaveRequest
{
    public string GroupViewCode { get; set; } = "";
    public List<string>? VisibleColumnCodes { get; set; }
    public string? Remark { get; set; }
}

public class InvoiceSseIssueRequest
{
    public string InvoiceCode { get; set; } = "";
    public string? NetworkID { get; set; }
    public string? MST { get; set; }
    public string? SignDate { get; set; }
    public string? SerialNumberCA { get; set; }
    public string? FlagPrint { get; set; } = "0";
}

public class InvoiceSseVm
{
    public InvoiceInvoice? Invoice { get; set; }
    public List<InvoiceInvoice> AvailableInvoices { get; set; } = new();
    public List<InvoiceSseLog> Logs { get; set; } = new();
    public string Today { get; set; } = "";
}

public interface ITurboBWave9Service
{
    // 1. OS_PrdCenter_Mst_Brand
    Task<(List<OSPrdCenterMstBrand> Items, int Total)> SearchBrandsAsync(string? brandCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstBrand>> CreateBrandAsync(OSPrdCenterMstBrand item, string actor);
    Task<BizResult<OSPrdCenterMstBrand>> UpdateBrandAsync(string brandCode, BrandPatch patch, string actor);
    Task<BizResult<bool>> DeleteBrandAsync(string brandCode);

    // 2. OS_PrdCenter_Mst_Model
    Task<(List<OSPrdCenterMstModel> Items, int Total)> SearchModelsAsync(string? modelCode, string? brandCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstModel>> CreateModelAsync(OSPrdCenterMstModel item, string actor);
    Task<BizResult<OSPrdCenterMstModel>> UpdateModelAsync(string modelCode, ModelPatch patch, string actor);
    Task<BizResult<bool>> DeleteModelAsync(string modelCode);

    // 3. OS_PrdCenter_Mst_CurrencyEx
    Task<(List<OSPrdCenterMstCurrencyEx> Items, int Total)> SearchCurrencyExsAsync(string? currencyCode, string? keyword, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstCurrencyEx>> CreateCurrencyExAsync(OSPrdCenterMstCurrencyEx item, string actor);
    Task<BizResult<OSPrdCenterMstCurrencyEx>> UpdateCurrencyExAsync(string currencyCode, CurrencyExPatch patch, string actor);
    Task<BizResult<bool>> DeleteCurrencyExAsync(string currencyCode);

    // 4. OS_PrdCenter_Mst_SpecPrice
    Task<(List<OSPrdCenterMstSpecPrice> Items, int Total)> SearchSpecPricesAsync(string? specCode, string? unitCode, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstSpecPrice>> CreateSpecPriceAsync(OSPrdCenterMstSpecPrice item, string actor);
    Task<BizResult<OSPrdCenterMstSpecPrice>> UpdateSpecPriceAsync(string specCode, string unitCode, SpecPricePatch patch, string actor);
    Task<BizResult<bool>> DeleteSpecPriceAsync(string specCode, string unitCode);

    // 5. OS_PrdCenter_Mst_SpecType1
    Task<(List<OSPrdCenterMstSpecType1> Items, int Total)> SearchSpecType1sAsync(string? code, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstSpecType1>> CreateSpecType1Async(OSPrdCenterMstSpecType1 item, string actor);
    Task<BizResult<OSPrdCenterMstSpecType1>> UpdateSpecType1Async(string code, SpecTypePatch patch, string actor);
    Task<BizResult<bool>> DeleteSpecType1Async(string code);

    // 6. OS_PrdCenter_Mst_SpecType2
    Task<(List<OSPrdCenterMstSpecType2> Items, int Total)> SearchSpecType2sAsync(string? code, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstSpecType2>> CreateSpecType2Async(OSPrdCenterMstSpecType2 item, string actor);
    Task<BizResult<OSPrdCenterMstSpecType2>> UpdateSpecType2Async(string code, SpecTypePatch patch, string actor);
    Task<BizResult<bool>> DeleteSpecType2Async(string code);

    // 7. OS_PrdCenter_Mst_SpecUnit
    Task<(List<OSPrdCenterMstSpecUnit> Items, int Total)> SearchSpecUnitsAsync(string? specCode, string? unitCode, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstSpecUnit>> CreateSpecUnitAsync(OSPrdCenterMstSpecUnit item, string actor);
    Task<BizResult<OSPrdCenterMstSpecUnit>> UpdateSpecUnitAsync(string specCode, string unitCode, SpecUnitPatch patch, string actor);
    Task<BizResult<bool>> DeleteSpecUnitAsync(string specCode, string unitCode);

    // 8. RptSvND_Notify
    Task<(List<RptSvNDNotify> Items, int Total)> SearchNotifiesAsync(string? notifyId, string? notifyTitle, string? notifyStatus, string? dTimeFrom, string? dTimeTo, int page, int pageSize);
    Task<BizResult<RptSvNDNotify>> CreateNotifyAsync(RptSvNDNotify item, string actor);
    Task<BizResult<RptSvNDNotify>> UpdateNotifyAsync(string notifyId, NotifyPatch patch, string actor);
    Task<BizResult<RptSvNDNotify>> SendNotifyAsync(string notifyId, string actor);
    Task<BizResult<bool>> DeleteNotifyAsync(string notifyId);

    // 9. RptSvND_Plc_ExchangePolicy
    Task<ExchangePolicyVm> GetExchangePolicyAsync(string? policyNo);
    Task<BizResult<ExchangePolicyVm>> SaveExchangePolicyAsync(ExchangePolicySaveRequest req, string actor);

    // 10. Sys_Modules
    Task<(List<SysModule> Items, int Total)> SearchModulesAsync(string? solutionCode, string? moduleCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<SysModule>> CreateModuleAsync(SysModule item, string actor);
    Task<BizResult<SysModule>> UpdateModuleAsync(string moduleCode, SysModulePatch patch, string actor);
    Task<BizResult<bool>> DeleteModuleAsync(string moduleCode);

    // 11. View_ColumnInGroup
    Task<ColumnInGroupVm> GetColumnInGroupAsync(string? role);
    Task<BizResult<ColumnInGroupVm>> SaveColumnInGroupAsync(ColumnInGroupSaveRequest req, string actor);

    // 12. Invoice_SSE
    Task<InvoiceSseVm> GetInvoiceSseAsync(string? invoiceCode);
    Task<BizResult<InvoiceSseLog>> ApproveAndIssueSseAsync(InvoiceSseIssueRequest req, string actor, DateTime? serverTodayUtc = null);
}

public class TurboBWave9Service(AppDbContext db) : ITurboBWave9Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);

    // ── 1. OS_PrdCenter_Mst_Brand ────────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstBrand> Items, int Total)> SearchBrandsAsync(
        string? brandCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstBrands.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(brandCode))
        {
            var bc = brandCode.Trim();
            q = q.Where(x => x.BrandCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.BrandName, pat, "\\")
                || (x.NetworkBrandCode != null && EF.Functions.Like(x.NetworkBrandCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.BrandCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstBrand>> CreateBrandAsync(OSPrdCenterMstBrand item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.BrandCode))
            return Fail<OSPrdCenterMstBrand>("ErridInBrand.OS_PrdCenter_Mst_Brand_Create", "Mã Brand (BrandCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.BrandName))
            return Fail<OSPrdCenterMstBrand>("ErridInBrand.OS_PrdCenter_Mst_Brand_Create", "Tên Brand (BrandName) không được trống.", 400);

        item.BrandCode = item.BrandCode.Trim();
        item.BrandName = item.BrandName.Trim();
        if (await db.OSPrdCenterMstBrands.AnyAsync(x => x.BrandCode == item.BrandCode))
            return Fail<OSPrdCenterMstBrand>("ErridInBrand.Mst_Brand_CheckDB_NotExistNetworkBrandCode", $"Brand '{item.BrandCode}' đã tồn tại.", 409);

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstBrands.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstBrand>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstBrand>> UpdateBrandAsync(string brandCode, BrandPatch patch, string actor)
    {
        var bc = brandCode.Trim();
        var cur = await db.OSPrdCenterMstBrands.FirstOrDefaultAsync(x => x.BrandCode == bc);
        if (cur == null)
            return Fail<OSPrdCenterMstBrand>("ErridInBrand.OS_PrdCenter_Mst_Brand_Update", $"Không tìm thấy Brand '{bc}'.", 404);

        if (patch.OrgID != null) cur.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.BrandName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.BrandName))
                return Fail<OSPrdCenterMstBrand>("ErridInBrand.OS_PrdCenter_Mst_Brand_Update", "Tên Brand không được trống.", 400);
            cur.BrandName = patch.BrandName.Trim();
        }
        if (patch.NetworkBrandCode != null) cur.NetworkBrandCode = patch.NetworkBrandCode.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstBrand>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteBrandAsync(string brandCode)
    {
        var bc = brandCode.Trim();
        var cur = await db.OSPrdCenterMstBrands.FirstOrDefaultAsync(x => x.BrandCode == bc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_Brand_Delete", $"Không tìm thấy Brand '{bc}'.", 404);
        db.OSPrdCenterMstBrands.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 2. OS_PrdCenter_Mst_Model ────────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstModel> Items, int Total)> SearchModelsAsync(
        string? modelCode, string? brandCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstModels.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(modelCode))
        {
            var mc = modelCode.Trim();
            q = q.Where(x => x.ModelCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(brandCode))
        {
            var bc = brandCode.Trim();
            q = q.Where(x => x.BrandCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ModelName, pat, "\\")
                || (x.OrgModelCode != null && EF.Functions.Like(x.OrgModelCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModelCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstModel>> CreateModelAsync(OSPrdCenterMstModel item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.ModelCode) || string.IsNullOrWhiteSpace(item.ModelName))
            return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Create", "Cần nhập Mã Model và Tên Model.", 400);

        item.ModelCode = item.ModelCode.Trim();
        item.ModelName = item.ModelName.Trim();
        if (await db.OSPrdCenterMstModels.AnyAsync(x => x.ModelCode == item.ModelCode))
            return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Create", $"Model '{item.ModelCode}' đã tồn tại.", 409);

        if (string.IsNullOrWhiteSpace(item.BrandCode))
            return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Create", "Mã Brand (BrandCode) không được trống.", 400);

        var bc = item.BrandCode.Trim();
        item.BrandCode = bc;
        var brand = await db.OSPrdCenterMstBrands.AsNoTracking().FirstOrDefaultAsync(b => b.BrandCode == bc);
        if (brand == null)
            return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Create", $"Không tìm thấy Brand '{bc}'.", 400);
        item.mb_BrandCode = brand.BrandCode;
        item.mb_BrandName = brand.BrandName;

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstModels.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstModel>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstModel>> UpdateModelAsync(string modelCode, ModelPatch patch, string actor)
    {
        var mc = modelCode.Trim();
        var cur = await db.OSPrdCenterMstModels.FirstOrDefaultAsync(x => x.ModelCode == mc);
        if (cur == null)
            return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Update", $"Không tìm thấy Model '{mc}'.", 404);

        if (patch.OrgID != null) cur.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.ModelName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.ModelName))
                return Fail<OSPrdCenterMstModel>("ErridInBrand.OS_PrdCenter_Mst_Model_Update", "Tên Model không được trống.", 400);
            cur.ModelName = patch.ModelName.Trim();
        }
        if (patch.OrgModelCode != null) cur.OrgModelCode = patch.OrgModelCode.Trim();
        if (patch.BrandCode != null)
        {
            var bc = patch.BrandCode.Trim();
            cur.BrandCode = bc;
            var brand = await db.OSPrdCenterMstBrands.AsNoTracking().FirstOrDefaultAsync(b => b.BrandCode == bc);
            cur.mb_BrandCode = brand?.BrandCode ?? bc;
            cur.mb_BrandName = brand?.BrandName ?? cur.mb_BrandName;
        }
        if (patch.NetworkModelCode != null) cur.NetworkModelCode = patch.NetworkModelCode.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstModel>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteModelAsync(string modelCode)
    {
        var mc = modelCode.Trim();
        var cur = await db.OSPrdCenterMstModels.FirstOrDefaultAsync(x => x.ModelCode == mc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_Model_Delete", $"Không tìm thấy Model '{mc}'.", 404);
        db.OSPrdCenterMstModels.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3. OS_PrdCenter_Mst_CurrencyEx ───────────────────────────────────────
    public async Task<(List<OSPrdCenterMstCurrencyEx> Items, int Total)> SearchCurrencyExsAsync(
        string? currencyCode, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstCurrencyExs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(currencyCode))
        {
            var cc = currencyCode.Trim().ToUpperInvariant();
            q = q.Where(x => x.CurrencyCode == cc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.CurrencyName, pat, "\\")
                || (x.InterEx != null && EF.Functions.Like(x.InterEx, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CurrencyCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstCurrencyEx>> CreateCurrencyExAsync(OSPrdCenterMstCurrencyEx item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.CurrencyCode) || string.IsNullOrWhiteSpace(item.CurrencyName))
            return Fail<OSPrdCenterMstCurrencyEx>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Create", "Cần nhập Mã tiền tệ và Tên tiền tệ.", 400);
        if (item.BuyRate <= 0 || item.SellRate <= 0 || item.BuyRate > item.SellRate)
            return Fail<OSPrdCenterMstCurrencyEx>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Create", "Tỷ giá phải > 0 và Tỷ giá mua <= Tỷ giá bán.", 400);

        item.CurrencyCode = item.CurrencyCode.Trim().ToUpperInvariant();
        item.CurrencyName = item.CurrencyName.Trim();
        if (await db.OSPrdCenterMstCurrencyExs.AnyAsync(x => x.CurrencyCode == item.CurrencyCode))
            return Fail<OSPrdCenterMstCurrencyEx>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Create", $"Tiền tệ '{item.CurrencyCode}' đã tồn tại.", 409);

        item.NetworkID ??= "NET001";
        item.BaseCurrencyCode = string.IsNullOrWhiteSpace(item.BaseCurrencyCode) ? "VND" : item.BaseCurrencyCode.Trim().ToUpperInvariant();
        item.UpdatedTime ??= NowUtc();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstCurrencyExs.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstCurrencyEx>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstCurrencyEx>> UpdateCurrencyExAsync(string currencyCode, CurrencyExPatch patch, string actor)
    {
        var cc = currencyCode.Trim().ToUpperInvariant();
        var cur = await db.OSPrdCenterMstCurrencyExs.FirstOrDefaultAsync(x => x.CurrencyCode == cc);
        if (cur == null)
            return Fail<OSPrdCenterMstCurrencyEx>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Update", $"Không tìm thấy tiền tệ '{cc}'.", 404);

        var nextBuy = patch.BuyRate ?? cur.BuyRate;
        var nextSell = patch.SellRate ?? cur.SellRate;
        if (nextBuy <= 0 || nextSell <= 0 || nextBuy > nextSell)
            return Fail<OSPrdCenterMstCurrencyEx>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Update", "Tỷ giá phải > 0 và Tỷ giá mua <= Tỷ giá bán.", 400);

        if (patch.CurrencyName != null) cur.CurrencyName = patch.CurrencyName.Trim();
        if (patch.BaseCurrencyCode != null) cur.BaseCurrencyCode = patch.BaseCurrencyCode.Trim().ToUpperInvariant();
        cur.BuyRate = nextBuy;
        cur.SellRate = nextSell;
        if (patch.UpdatedTime != null) cur.UpdatedTime = patch.UpdatedTime.Trim();
        if (patch.InterEx != null) cur.InterEx = patch.InterEx.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstCurrencyEx>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteCurrencyExAsync(string currencyCode)
    {
        var cc = currencyCode.Trim().ToUpperInvariant();
        var cur = await db.OSPrdCenterMstCurrencyExs.FirstOrDefaultAsync(x => x.CurrencyCode == cc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Delete", $"Không tìm thấy tiền tệ '{cc}'.", 404);
        db.OSPrdCenterMstCurrencyExs.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 4. OS_PrdCenter_Mst_SpecPrice ────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstSpecPrice> Items, int Total)> SearchSpecPricesAsync(
        string? specCode, string? unitCode, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstSpecPrices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(specCode))
        {
            var sc = specCode.Trim();
            q = q.Where(x => x.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var uc = unitCode.Trim();
            q = q.Where(x => x.UnitCode == uc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).ThenBy(x => x.UnitCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstSpecPrice>> CreateSpecPriceAsync(OSPrdCenterMstSpecPrice item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.SpecCode) || string.IsNullOrWhiteSpace(item.UnitCode))
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Create", "Cần nhập Mã đặc tả (SpecCode) và Đơn vị tính (UnitCode).", 400);
        if (item.BuyPrice < 0 || item.SellPrice < 0 || item.DiscountVND < 0)
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Create", "Giá mua, giá bán và chiết khấu không được âm.", 400);
        if (!string.IsNullOrWhiteSpace(item.EffectDTimeStart) && !string.IsNullOrWhiteSpace(item.EffectDTimeEnd)
            && string.CompareOrdinal(item.EffectDTimeStart.Trim(), item.EffectDTimeEnd.Trim()) > 0)
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Create", "Ngày bắt đầu hiệu lực phải <= ngày kết thúc.", 400);

        item.SpecCode = item.SpecCode.Trim();
        item.UnitCode = item.UnitCode.Trim();
        if (await db.OSPrdCenterMstSpecPrices.AnyAsync(x => x.SpecCode == item.SpecCode && x.UnitCode == item.UnitCode))
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Create", $"Bảng giá '{item.SpecCode}/{item.UnitCode}' đã tồn tại.", 409);

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.CurrencyCode = string.IsNullOrWhiteSpace(item.CurrencyCode) ? "VND" : item.CurrencyCode.Trim().ToUpperInvariant();
        item.VATRateCode = string.IsNullOrWhiteSpace(item.VATRateCode) ? "VAT10" : item.VATRateCode.Trim().ToUpperInvariant();
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstSpecPrices.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecPrice>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstSpecPrice>> UpdateSpecPriceAsync(string specCode, string unitCode, SpecPricePatch patch, string actor)
    {
        var sc = specCode.Trim();
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstSpecPrices.FirstOrDefaultAsync(x => x.SpecCode == sc && x.UnitCode == uc);
        if (cur == null)
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Update", $"Không tìm thấy bảng giá '{sc}/{uc}'.", 404);

        var nextBuy = patch.BuyPrice ?? cur.BuyPrice;
        var nextSell = patch.SellPrice ?? cur.SellPrice;
        var nextDiscount = patch.DiscountVND ?? cur.DiscountVND;
        if (nextBuy < 0 || nextSell < 0 || nextDiscount < 0)
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Update", "Giá mua, giá bán và chiết khấu không được âm.", 400);

        cur.BuyPrice = nextBuy;
        cur.SellPrice = nextSell;
        cur.DiscountVND = nextDiscount;
        if (patch.CurrencyCode != null) cur.CurrencyCode = patch.CurrencyCode.Trim().ToUpperInvariant();
        if (patch.VATRateCode != null) cur.VATRateCode = patch.VATRateCode.Trim().ToUpperInvariant();
        if (patch.EffectDTimeStart != null) cur.EffectDTimeStart = patch.EffectDTimeStart.Trim();
        if (patch.EffectDTimeEnd != null) cur.EffectDTimeEnd = patch.EffectDTimeEnd.Trim();
        if (!string.IsNullOrWhiteSpace(cur.EffectDTimeStart) && !string.IsNullOrWhiteSpace(cur.EffectDTimeEnd)
            && string.CompareOrdinal(cur.EffectDTimeStart, cur.EffectDTimeEnd) > 0)
            return Fail<OSPrdCenterMstSpecPrice>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Update", "Ngày bắt đầu hiệu lực phải <= ngày kết thúc.", 400);
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecPrice>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteSpecPriceAsync(string specCode, string unitCode)
    {
        var sc = specCode.Trim();
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstSpecPrices.FirstOrDefaultAsync(x => x.SpecCode == sc && x.UnitCode == uc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_SpecPrice_Delete", $"Không tìm thấy bảng giá '{sc}/{uc}'.", 404);
        db.OSPrdCenterMstSpecPrices.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 5. OS_PrdCenter_Mst_SpecType1 ────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstSpecType1> Items, int Total)> SearchSpecType1sAsync(
        string? code, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstSpecType1s.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(code))
        {
            var c = code.Trim();
            q = q.Where(x => x.SpecType1 == c);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.SpecType1Name, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecType1).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstSpecType1>> CreateSpecType1Async(OSPrdCenterMstSpecType1 item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.SpecType1) || string.IsNullOrWhiteSpace(item.SpecType1Name))
            return Fail<OSPrdCenterMstSpecType1>("ErridInBrand.OS_PrdCenter_Mst_SpecType1_Create", "Cần nhập Mã và Tên SpecType1.", 400);

        item.SpecType1 = item.SpecType1.Trim();
        item.SpecType1Name = item.SpecType1Name.Trim();
        if (await db.OSPrdCenterMstSpecType1s.AnyAsync(x => x.SpecType1 == item.SpecType1))
            return Fail<OSPrdCenterMstSpecType1>("ErridInBrand.OS_PrdCenter_Mst_SpecType1_Create", $"SpecType1 '{item.SpecType1}' đã tồn tại.", 409);

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstSpecType1s.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecType1>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstSpecType1>> UpdateSpecType1Async(string code, SpecTypePatch patch, string actor)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterMstSpecType1s.FirstOrDefaultAsync(x => x.SpecType1 == c);
        if (cur == null)
            return Fail<OSPrdCenterMstSpecType1>("ErridInBrand.OS_PrdCenter_Mst_SpecType1_Update", $"Không tìm thấy SpecType1 '{c}'.", 404);

        if (patch.SpecTypeName != null) cur.SpecType1Name = patch.SpecTypeName.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecType1>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteSpecType1Async(string code)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterMstSpecType1s.FirstOrDefaultAsync(x => x.SpecType1 == c);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_SpecType1_Delete", $"Không tìm thấy SpecType1 '{c}'.", 404);
        db.OSPrdCenterMstSpecType1s.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 6. OS_PrdCenter_Mst_SpecType2 ────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstSpecType2> Items, int Total)> SearchSpecType2sAsync(
        string? code, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstSpecType2s.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(code))
        {
            var c = code.Trim();
            q = q.Where(x => x.SpecType2 == c);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.SpecType2Name, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecType2).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstSpecType2>> CreateSpecType2Async(OSPrdCenterMstSpecType2 item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.SpecType2) || string.IsNullOrWhiteSpace(item.SpecType2Name))
            return Fail<OSPrdCenterMstSpecType2>("ErridInBrand.OS_PrdCenter_Mst_SpecType2_Create", "Cần nhập Mã và Tên SpecType2.", 400);

        item.SpecType2 = item.SpecType2.Trim();
        item.SpecType2Name = item.SpecType2Name.Trim();
        if (await db.OSPrdCenterMstSpecType2s.AnyAsync(x => x.SpecType2 == item.SpecType2))
            return Fail<OSPrdCenterMstSpecType2>("ErridInBrand.OS_PrdCenter_Mst_SpecType2_Create", $"SpecType2 '{item.SpecType2}' đã tồn tại.", 409);

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstSpecType2s.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecType2>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstSpecType2>> UpdateSpecType2Async(string code, SpecTypePatch patch, string actor)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterMstSpecType2s.FirstOrDefaultAsync(x => x.SpecType2 == c);
        if (cur == null)
            return Fail<OSPrdCenterMstSpecType2>("ErridInBrand.OS_PrdCenter_Mst_SpecType2_Update", $"Không tìm thấy SpecType2 '{c}'.", 404);

        if (patch.SpecTypeName != null) cur.SpecType2Name = patch.SpecTypeName.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecType2>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteSpecType2Async(string code)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterMstSpecType2s.FirstOrDefaultAsync(x => x.SpecType2 == c);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_SpecType2_Delete", $"Không tìm thấy SpecType2 '{c}'.", 404);
        db.OSPrdCenterMstSpecType2s.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 7. OS_PrdCenter_Mst_SpecUnit ─────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstSpecUnit> Items, int Total)> SearchSpecUnitsAsync(
        string? specCode, string? unitCode, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstSpecUnits.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(specCode))
        {
            var sc = specCode.Trim();
            q = q.Where(x => x.SpecCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var uc = unitCode.Trim();
            q = q.Where(x => x.UnitCode == uc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SpecCode).ThenBy(x => x.UnitCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstSpecUnit>> CreateSpecUnitAsync(OSPrdCenterMstSpecUnit item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.SpecCode) || string.IsNullOrWhiteSpace(item.UnitCode))
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Create", "Cần nhập SpecCode và UnitCode.", 400);
        if (item.Qty <= 0)
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Create", "Số lượng quy đổi (Qty) phải > 0.", 400);
        if (item.Length < 0 || item.Width < 0 || item.Height < 0 || item.Weight < 0)
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Create", "Kích thước (Dài/Rộng/Cao) và Khối lượng không được âm.", 400);

        item.SpecCode = item.SpecCode.Trim();
        item.UnitCode = item.UnitCode.Trim();
        if (await db.OSPrdCenterMstSpecUnits.AnyAsync(x => x.SpecCode == item.SpecCode && x.UnitCode == item.UnitCode))
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Create", $"Đơn vị quy đổi '{item.SpecCode}/{item.UnitCode}' đã tồn tại.", 409);

        if (item.Volume <= 0 && item.Length > 0 && item.Width > 0 && item.Height > 0)
            item.Volume = item.Length * item.Width * item.Height;

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstSpecUnits.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecUnit>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstSpecUnit>> UpdateSpecUnitAsync(string specCode, string unitCode, SpecUnitPatch patch, string actor)
    {
        var sc = specCode.Trim();
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstSpecUnits.FirstOrDefaultAsync(x => x.SpecCode == sc && x.UnitCode == uc);
        if (cur == null)
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Update", $"Không tìm thấy đơn vị quy đổi '{sc}/{uc}'.", 404);

        var nextQty = patch.Qty ?? cur.Qty;
        if (nextQty <= 0)
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Update", "Số lượng quy đổi (Qty) phải > 0.", 400);
        if ((patch.Length ?? cur.Length) < 0 || (patch.Width ?? cur.Width) < 0 || (patch.Height ?? cur.Height) < 0 || (patch.Weight ?? cur.Weight) < 0)
            return Fail<OSPrdCenterMstSpecUnit>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Update", "Kích thước (Dài/Rộng/Cao) và Khối lượng không được âm.", 400);

        if (patch.StandardUnitCode != null) cur.StandardUnitCode = patch.StandardUnitCode.Trim();
        if (patch.SpecUnitDesc != null) cur.SpecUnitDesc = patch.SpecUnitDesc.Trim();
        cur.Qty = nextQty;
        if (patch.Length.HasValue) cur.Length = patch.Length.Value;
        if (patch.Width.HasValue) cur.Width = patch.Width.Value;
        if (patch.Height.HasValue) cur.Height = patch.Height.Value;
        if (patch.Volume.HasValue) cur.Volume = patch.Volume.Value;
        else if (cur.Volume <= 0 && cur.Length > 0 && cur.Width > 0 && cur.Height > 0)
            cur.Volume = cur.Length * cur.Width * cur.Height;
        if (patch.Weight.HasValue) cur.Weight = patch.Weight.Value;
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecUnit>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteSpecUnitAsync(string specCode, string unitCode)
    {
        var sc = specCode.Trim();
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstSpecUnits.FirstOrDefaultAsync(x => x.SpecCode == sc && x.UnitCode == uc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_SpecUnit_Delete", $"Không tìm thấy đơn vị quy đổi '{sc}/{uc}'.", 404);
        db.OSPrdCenterMstSpecUnits.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 8. RptSvND_Notify ────────────────────────────────────────────────────
    public async Task<(List<RptSvNDNotify> Items, int Total)> SearchNotifiesAsync(
        string? notifyId, string? notifyTitle, string? notifyStatus, string? dTimeFrom, string? dTimeTo, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.RptSvNDNotifies.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(notifyId))
        {
            var id = notifyId.Trim();
            q = q.Where(x => x.NotifyID == id);
        }
        if (!string.IsNullOrWhiteSpace(notifyTitle))
        {
            var pat = $"%{EscapeLike(notifyTitle.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.NotifyTitle, pat, "\\")
                || (x.NotifyContent != null && EF.Functions.Like(x.NotifyContent, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(notifyStatus))
        {
            var st = notifyStatus.Trim().ToUpperInvariant();
            q = q.Where(x => x.NotifyStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(dTimeFrom))
        {
            var df = dTimeFrom.Trim();
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, df) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(dTimeTo))
        {
            var dt = dTimeTo.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, dt) <= 0);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<RptSvNDNotify>> CreateNotifyAsync(RptSvNDNotify item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.NotifyTitle))
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_Add", "Tiêu đề bản tin thông báo không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.NotifyContent))
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_Add", "Nội dung bản tin thông báo không được trống.", 400);
        var nowCmp = NowUtc();
        if (!string.IsNullOrWhiteSpace(item.NotifyDTimeTo) && string.CompareOrdinal(item.NotifyDTimeTo.Trim(), nowCmp) <= 0)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_AddX_InvalidNotifyDTimeToBeforeEffSysDate", "Thời gian kết thúc thông báo phải sau thời điểm hiện tại.", 400);
        if (!string.IsNullOrWhiteSpace(item.NotifyDTimeFrom) && !string.IsNullOrWhiteSpace(item.NotifyDTimeTo)
            && string.CompareOrdinal(item.NotifyDTimeFrom.Trim(), item.NotifyDTimeTo.Trim()) > 0)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_AddX_InvalidNotifyDTimeFromBeforeNotifyDTimeTo", "Thời gian bắt đầu thông báo phải trước thời gian kết thúc.", 400);

        item.NotifyID = string.IsNullOrWhiteSpace(item.NotifyID)
            ? $"NTF-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}"
            : item.NotifyID.Trim();
        if (await db.RptSvNDNotifies.AnyAsync(x => x.NotifyID == item.NotifyID))
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_CheckDB_NotifyExist", $"Bản tin '{item.NotifyID}' đã tồn tại.", 409);

        var now = NowUtc();
        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.NotifyTitle = item.NotifyTitle.Trim();
        item.NotifyContent = item.NotifyContent.Trim();
        item.NotifyStatus = string.IsNullOrWhiteSpace(item.NotifyStatus) ? "PENDING" : item.NotifyStatus.Trim().ToUpperInvariant();
        item.CreateDTimeUTC = now;
        item.CreateBy = actor;
        item.LUDTimeUTC = now;
        item.LUBy = actor;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = actor;
        db.RptSvNDNotifies.Add(item);
        await db.SaveChangesAsync();
        return BizResult<RptSvNDNotify>.Success(item);
    }

    public async Task<BizResult<RptSvNDNotify>> UpdateNotifyAsync(string notifyId, NotifyPatch patch, string actor)
    {
        var id = notifyId.Trim();
        var cur = await db.RptSvNDNotifies.FirstOrDefaultAsync(x => x.NotifyID == id);
        if (cur == null)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_CheckDB_NotifyNotFound", $"Không tìm thấy bản tin '{id}'.", 404);
        if (!string.IsNullOrWhiteSpace(cur.NotifyDTimeTo) && string.CompareOrdinal(cur.NotifyDTimeTo, NowUtc()) <= 0)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_UpdateX_InvalidNotifyDTimeTo", "Bản tin đã hết hiệu lực, không được phép sửa.", 400);

        if (patch.TopicID != null) cur.TopicID = patch.TopicID.Trim();
        if (patch.NotifyType != null) cur.NotifyType = patch.NotifyType.Trim();
        if (patch.NotifyChannelID != null) cur.NotifyChannelID = patch.NotifyChannelID.Trim();
        if (patch.NotifyDTimeFrom != null) cur.NotifyDTimeFrom = patch.NotifyDTimeFrom.Trim();
        if (patch.NotifyDTimeTo != null) cur.NotifyDTimeTo = patch.NotifyDTimeTo.Trim();
        if (!string.IsNullOrWhiteSpace(cur.NotifyDTimeFrom) && !string.IsNullOrWhiteSpace(cur.NotifyDTimeTo)
            && string.CompareOrdinal(cur.NotifyDTimeFrom, cur.NotifyDTimeTo) > 0)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_UpdateX_InvalidNotifyDTimeTo", "Thời gian kết thúc không hợp lệ.", 400);

        if (patch.NotifyTitle != null) cur.NotifyTitle = patch.NotifyTitle.Trim();
        if (patch.NotifyContent != null) cur.NotifyContent = patch.NotifyContent.Trim();
        if (patch.NotifyStatus != null) cur.NotifyStatus = patch.NotifyStatus.Trim().ToUpperInvariant();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();

        var now = NowUtc();
        cur.LUDTimeUTC = now;
        cur.LUBy = actor;
        cur.LogLUDTimeUTC = now;
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvNDNotify>.Success(cur);
    }

    public async Task<BizResult<RptSvNDNotify>> SendNotifyAsync(string notifyId, string actor)
    {
        var id = notifyId.Trim();
        var cur = await db.RptSvNDNotifies.FirstOrDefaultAsync(x => x.NotifyID == id);
        if (cur == null)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_CheckDB_NotifyNotFound", $"Không tìm thấy bản tin '{id}'.", 404);
        if (!string.IsNullOrWhiteSpace(cur.NotifyDTimeTo) && string.CompareOrdinal(cur.NotifyDTimeTo, NowUtc()) <= 0)
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_UpdateX_InvalidNotifyDTimeTo", "Bản tin đã hết hiệu lực, không được phép sửa.", 400);
        if (cur.NotifyStatus == "APPROVE")
            return Fail<RptSvNDNotify>("ErridInBrand.RptSvND_Notify_CheckDB_NotifyStatusNotMatched", $"Bản tin '{id}' đã được duyệt gửi trước đó.", 400);

        var now = NowUtc();
        cur.NotifyStatus = "APPROVE";
        cur.QtyNotiSent = Math.Max(1, cur.QtyNotiSent + 100);
        cur.FirebaseTimeStamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        cur.LUDTimeUTC = now;
        cur.LUBy = actor;
        cur.LogLUDTimeUTC = now;
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvNDNotify>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteNotifyAsync(string notifyId)
    {
        var id = notifyId.Trim();
        var cur = await db.RptSvNDNotifies.FirstOrDefaultAsync(x => x.NotifyID == id);
        if (cur == null)
            return Fail<bool>("ErridInBrand.RptSvND_Notify_CheckDB_NotifyNotFound", $"Không tìm thấy bản tin '{id}'.", 404);
        if (cur.NotifyStatus != "PENDING")
            return Fail<bool>("ErridInBrand.RptSvND_Notify_Delete", $"Chỉ được xóa bản tin ở trạng thái PENDING (hiện tại: {cur.NotifyStatus}).", 400);
        db.RptSvNDNotifies.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 9. RptSvND_Plc_ExchangePolicy ────────────────────────────────────────
    public async Task<ExchangePolicyVm> GetExchangePolicyAsync(string? policyNo)
    {
        var q = db.RptSvNDPlcExchangePolicies.AsNoTracking().AsQueryable();
        RptSvNDPlcExchangePolicy? pol;
        if (!string.IsNullOrWhiteSpace(policyNo))
        {
            var pn = policyNo.Trim();
            pol = await q.FirstOrDefaultAsync(x => x.PolicyNo == pn);
        }
        else
        {
            pol = await q.OrderBy(x => x.Id).FirstOrDefaultAsync();
        }

        var dtls = pol == null
            ? new List<RptSvNDPlcExchangePolicyDtl>()
            : await db.RptSvNDPlcExchangePolicyDtls.AsNoTracking()
                .Where(x => x.PolicyNo == pol.PolicyNo)
                .OrderBy(x => x.ProductCode)
                .Take(500)
                .ToListAsync();

        var prods = await db.Products.AsNoTracking().OrderBy(p => p.Code).Take(100).ToListAsync();
        return new ExchangePolicyVm { Policy = pol, Details = dtls, AvailableProducts = prods };
    }

    public async Task<BizResult<ExchangePolicyVm>> SaveExchangePolicyAsync(ExchangePolicySaveRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.PolicyNo))
            return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", "Mã chính sách (PolicyNo) không được trống.", 400);

        if (req.Items != null)
        {
            if (req.Items.Count == 0)
                return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_SaveX_InvFInventoryOutDtlTblNotFound", "Cần ít nhất 1 sản phẩm quy đổi điểm.", 400);
            if (req.Items.Any(i => string.IsNullOrWhiteSpace(i.ProductCode)))
                return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_SaveX_InvFInventoryOutDtlTblInvalid", "Mã sản phẩm quy đổi không hợp lệ.", 400);
            if (req.Items.Any(i => i.ValExchangePoint <= 0))
                return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_SaveX_InvalidValExchangePoint", "Điểm quy đổi cho 1 sản phẩm phải > 0.", 400);
            if (req.Items.Any(i => i.QtyRemain < 0))
                return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", "Số lượng tồn kho quà tặng không được âm.", 400);
        }
        var todayDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var effFrom = string.IsNullOrWhiteSpace(req.EffDatePolicyFrom) ? todayDate : req.EffDatePolicyFrom.Trim();
        var effTo = string.IsNullOrWhiteSpace(req.EffDatePolicyTo) ? "2100-01-01" : req.EffDatePolicyTo.Trim();
        if (string.CompareOrdinal(effFrom, effTo) > 0)
            return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", "Ngày bắt đầu hiệu lực chính sách không được sau ngày kết thúc.", 400);

        var pn = req.PolicyNo.Trim();
        var now = NowUtc();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var pol = await db.RptSvNDPlcExchangePolicies.FirstOrDefaultAsync(x => x.PolicyNo == pn);
            if ((pol == null || (!string.IsNullOrWhiteSpace(req.EffDatePolicyFrom) && !string.Equals(effFrom, pol.EffDatePolicyFrom, StringComparison.Ordinal)))
                && string.CompareOrdinal(effFrom, todayDate) < 0)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", "Ngày bắt đầu hiệu lực chính sách (EffDatePolicyFrom) phải >= ngày hiện tại.", 400);
            }

            if (pol == null)
            {
                pol = new RptSvNDPlcExchangePolicy
                {
                    PolicyNo = pn,
                    OrgID = req.OrgID ?? "ORG001",
                    NetworkID = req.NetworkID ?? "NET001",
                    EffDatePolicyFrom = effFrom,
                    EffDatePolicyTo = effTo,
                    ExchangeGuide = req.ExchangeGuide ?? "",
                    MST = req.MST ?? "0106881234",
                    NNTFullName = req.NNTFullName ?? "Đơn vị triển khai InBrand",
                    FlagActive = req.FlagActive ?? "1",
                    Remark = req.Remark ?? "",
                    CreateDTimeUTC = now,
                    CreateBy = actor,
                    LUDTimeUTC = now,
                    LUBy = actor,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.RptSvNDPlcExchangePolicies.Add(pol);
            }
            else if (req.Items != null)
            {
                var existing = await db.RptSvNDPlcExchangePolicyDtls.Where(x => x.PolicyNo == pn).ToListAsync();
                var oldMap = existing.ToDictionary(x => x.ProductCode, x => x.ValExchangePoint, StringComparer.OrdinalIgnoreCase);
                var newDedup = req.Items.GroupBy(i => i.ProductCode.Trim(), StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
                var structuralChange = oldMap.Count != newDedup.Count
                    || newDedup.Any(i => !oldMap.TryGetValue(i.ProductCode.Trim(), out var oldPts) || oldPts != i.ValExchangePoint);

                if (structuralChange)
                {
                    // RptSv.QLND.cs:4842-4943 — Khi thêm/bớt SP hoặc đổi điểm quy đổi trên policy cũ, sinh PolicyNo mới
                    var basePn = pn;
                    var seq = 2;
                    var nextPn = $"{basePn}-V{seq}";
                    while (await db.RptSvNDPlcExchangePolicies.AnyAsync(x => x.PolicyNo == nextPn))
                    {
                        seq++;
                        nextPn = $"{basePn}-V{seq}";
                    }
                    pol.FlagActive = "0";
                    pol.LUDTimeUTC = now;
                    pol.LUBy = actor;
                    pol.LogLUDTimeUTC = now;
                    pol.LogLUBy = actor;

                    pol = new RptSvNDPlcExchangePolicy
                    {
                        PolicyNo = nextPn,
                        OrgID = req.OrgID ?? pol.OrgID,
                        NetworkID = req.NetworkID ?? pol.NetworkID,
                        EffDatePolicyFrom = !string.IsNullOrWhiteSpace(req.EffDatePolicyFrom) ? effFrom : (string.CompareOrdinal(pol.EffDatePolicyFrom ?? todayDate, todayDate) < 0 ? todayDate : pol.EffDatePolicyFrom),
                        EffDatePolicyTo = !string.IsNullOrWhiteSpace(req.EffDatePolicyTo) ? effTo : pol.EffDatePolicyTo,
                        ExchangeGuide = req.ExchangeGuide != null ? req.ExchangeGuide.Trim() : pol.ExchangeGuide,
                        MST = req.MST != null ? req.MST.Trim() : pol.MST,
                        NNTFullName = req.NNTFullName != null ? req.NNTFullName.Trim() : pol.NNTFullName,
                        FlagActive = req.FlagActive ?? "1",
                        Remark = req.Remark != null ? req.Remark.Trim() : pol.Remark,
                        CreateDTimeUTC = now,
                        CreateBy = actor,
                        LUDTimeUTC = now,
                        LUBy = actor,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    };
                    db.RptSvNDPlcExchangePolicies.Add(pol);
                    pn = nextPn;
                }
                else
                {
                    if (req.EffDatePolicyFrom != null) pol.EffDatePolicyFrom = effFrom;
                    if (req.EffDatePolicyTo != null) pol.EffDatePolicyTo = effTo;
                    if (req.ExchangeGuide != null) pol.ExchangeGuide = req.ExchangeGuide.Trim();
                    if (req.MST != null) pol.MST = req.MST.Trim();
                    if (req.NNTFullName != null) pol.NNTFullName = req.NNTFullName.Trim();
                    if (req.FlagActive != null) pol.FlagActive = req.FlagActive.Trim();
                    if (req.Remark != null) pol.Remark = req.Remark.Trim();
                    pol.LUDTimeUTC = now;
                    pol.LUBy = actor;
                    pol.LogLUDTimeUTC = now;
                    pol.LogLUBy = actor;

                    foreach (var d in newDedup)
                    {
                        var row = existing.First(x => string.Equals(x.ProductCode, d.ProductCode.Trim(), StringComparison.OrdinalIgnoreCase));
                        row.QtyRemain = d.QtyRemain;
                        if (!string.IsNullOrWhiteSpace(d.ProductName)) row.ProductName = d.ProductName.Trim();
                        row.LogLUDTimeUTC = now;
                        row.LogLUBy = actor;
                    }
                    await db.SaveChangesAsync();
                    await tx.CommitAsync();
                    return BizResult<ExchangePolicyVm>.Success(await GetExchangePolicyAsync(pn));
                }
            }
            else
            {
                if (req.EffDatePolicyFrom != null) pol.EffDatePolicyFrom = effFrom;
                if (req.EffDatePolicyTo != null) pol.EffDatePolicyTo = effTo;
                if (req.ExchangeGuide != null) pol.ExchangeGuide = req.ExchangeGuide.Trim();
                if (req.MST != null) pol.MST = req.MST.Trim();
                if (req.NNTFullName != null) pol.NNTFullName = req.NNTFullName.Trim();
                if (req.FlagActive != null) pol.FlagActive = req.FlagActive.Trim();
                if (req.Remark != null) pol.Remark = req.Remark.Trim();
                pol.LUDTimeUTC = now;
                pol.LUBy = actor;
                pol.LogLUDTimeUTC = now;
                pol.LogLUBy = actor;
            }
            await db.SaveChangesAsync();

            if (req.Items != null)
            {
                var dedup = req.Items.GroupBy(i => i.ProductCode.Trim(), StringComparer.OrdinalIgnoreCase).Select(g => g.First());
                foreach (var d in dedup)
                {
                    db.RptSvNDPlcExchangePolicyDtls.Add(new RptSvNDPlcExchangePolicyDtl
                    {
                        PolicyNo = pn,
                        OrgID = pol.OrgID,
                        OrgID_PD = pol.OrgID,
                        NetworkID = pol.NetworkID,
                        ProductCode = d.ProductCode.Trim(),
                        ProductCodeUser = string.IsNullOrWhiteSpace(d.ProductCodeUser) ? d.ProductCode.Trim() : d.ProductCodeUser.Trim(),
                        ProductName = d.ProductName ?? d.ProductCode.Trim(),
                        ValExchangePoint = d.ValExchangePoint,
                        QtyRemain = d.QtyRemain,
                        ProductImagePath = d.ProductImagePath,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
                await db.SaveChangesAsync();
            }

            await tx.CommitAsync();
            return BizResult<ExchangePolicyVm>.Success(await GetExchangePolicyAsync(pn));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<ExchangePolicyVm>("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", ex.Message, 400);
        }
    }

    // ── 10. Sys_Modules ──────────────────────────────────────────────────────
    public async Task<(List<SysModule> Items, int Total)> SearchModulesAsync(
        string? solutionCode, string? moduleCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.SysModules.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(solutionCode))
        {
            var sc = solutionCode.Trim();
            q = q.Where(x => x.SolutionCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(moduleCode))
        {
            var mc = moduleCode.Trim();
            q = q.Where(x => x.ModuleCode == mc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ModuleName, pat, "\\")
                || (x.Description != null && EF.Functions.Like(x.Description, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ModuleCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<SysModule>> CreateModuleAsync(SysModule item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.ModuleCode))
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_Create_InvalidModuleCode", "Mã Module (ModuleCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.ModuleName))
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_Create_InvalidModuleName", "Tên Module (ModuleName) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.SolutionCode))
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_Create_InvalidModuleCode", "Mã Solution (SolutionCode) không được trống.", 400);
        if (item.QtyInvoice < 0 || item.ValCapacity < 0)
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_Create_InvalidModuleCode", "SL Hóa đơn và Dung lượng (GB) không được âm.", 400);

        item.ModuleCode = item.ModuleCode.Trim();
        item.ModuleName = item.ModuleName.Trim();
        if (await db.SysModules.AnyAsync(x => x.ModuleCode == item.ModuleCode))
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_CheckDB_ModulesExist", $"Module '{item.ModuleCode}' đã tồn tại.", 409);

        item.NetworkID ??= "NET001";
        item.SolutionCode = string.IsNullOrWhiteSpace(item.SolutionCode) ? "VNP.TVAN.HDDT" : item.SolutionCode.Trim();
        item.ss_SolutionCode ??= item.SolutionCode;
        item.ss_SolutionName ??= item.SolutionCode == "VNP.InBrand" ? "Giải pháp Chống giả InBrand" : "Giải pháp Hóa đơn điện tử";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.SysModules.Add(item);
        await db.SaveChangesAsync();
        return BizResult<SysModule>.Success(item);
    }

    public async Task<BizResult<SysModule>> UpdateModuleAsync(string moduleCode, SysModulePatch patch, string actor)
    {
        var mc = moduleCode.Trim();
        var cur = await db.SysModules.FirstOrDefaultAsync(x => x.ModuleCode == mc);
        if (cur == null)
            return Fail<SysModule>("ErridNTVAN.Sys_Modules_CheckDB_ModulesNotFound", $"Không tìm thấy Module '{mc}'.", 404);

        if (patch.ModuleName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.ModuleName))
                return Fail<SysModule>("ErridNTVAN.Sys_Modules_Update_InvalidModuleName", "Tên Module không được trống.", 400);
            cur.ModuleName = patch.ModuleName.Trim();
        }
        if (patch.SolutionCode != null)
        {
            cur.SolutionCode = patch.SolutionCode.Trim();
            cur.ss_SolutionCode = cur.SolutionCode;
        }
        if (patch.Description != null) cur.Description = patch.Description.Trim();
        if (patch.QtyInvoice.HasValue)
        {
            if (patch.QtyInvoice.Value < 0)
                return Fail<SysModule>("ErridNTVAN.Sys_Modules_Update_InvalidModuleName", "Số lượng hóa đơn không được âm.", 400);
            cur.QtyInvoice = patch.QtyInvoice.Value;
        }
        if (patch.ValCapacity.HasValue)
        {
            if (patch.ValCapacity.Value < 0)
                return Fail<SysModule>("ErridNTVAN.Sys_Modules_Update_InvalidModuleName", "Dung lượng lưu trữ (GB) không được âm.", 400);
            cur.ValCapacity = patch.ValCapacity.Value;
        }
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        if (patch.ss_SolutionName != null) cur.ss_SolutionName = patch.ss_SolutionName.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysModule>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteModuleAsync(string moduleCode)
    {
        var mc = moduleCode.Trim();
        var cur = await db.SysModules.FirstOrDefaultAsync(x => x.ModuleCode == mc);
        if (cur == null)
            return Fail<bool>("ErridNTVAN.Sys_Modules_CheckDB_ModulesNotFound", $"Không tìm thấy Module '{mc}'.", 404);
        db.SysModules.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 11. View_ColumnInGroup ───────────────────────────────────────────────
    public async Task<ColumnInGroupVm> GetColumnInGroupAsync(string? role)
    {
        var groups = await db.ViewGroupViews.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.GroupViewCode).Take(100).ToListAsync();
        var selectedRole = string.IsNullOrWhiteSpace(role) ? (groups.FirstOrDefault()?.GroupViewCode ?? "") : role.Trim();
        var allCols = await db.ViewColumnViews.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.ColumnViewCode).Take(200).ToListAsync();

        var assignedCodes = string.IsNullOrEmpty(selectedRole)
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : (await db.ViewColumnInGroups.AsNoTracking()
                .Where(x => x.GroupViewCode == selectedRole && x.FlagActive == "1")
                .Select(x => x.ColumnViewCode)
                .ToListAsync())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var visible = allCols.Where(c => assignedCodes.Contains(c.ColumnViewCode)).ToList();
        var hidden = allCols.Where(c => !assignedCodes.Contains(c.ColumnViewCode)).ToList();

        return new ColumnInGroupVm
        {
            Role = selectedRole,
            Groups = groups,
            VisibleColumns = visible,
            HiddenColumns = hidden
        };
    }

    public async Task<BizResult<ColumnInGroupVm>> SaveColumnInGroupAsync(ColumnInGroupSaveRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.GroupViewCode))
            return Fail<ColumnInGroupVm>("ErridInBrand.View_ColumnInGroup_Create_InvalidGroupViewCode", "Mã nhóm hiển thị (GroupViewCode) không được trống.", 400);

        var role = req.GroupViewCode.Trim();
        var grp = await db.ViewGroupViews.AsNoTracking().FirstOrDefaultAsync(x => x.GroupViewCode == role);
        if (grp == null)
            return Fail<ColumnInGroupVm>("ErridInBrand.View_ColumnInGroup_Create_InvalidGroupViewCode", $"Không tìm thấy nhóm hiển thị '{role}'.", 404);

        if (req.VisibleColumnCodes == null)
            return Fail<ColumnInGroupVm>("ErridInBrand.View_ColumnInGroup_Save_Input_View_ColumnInGroupTblNotFound", "Danh sách cột hiển thị không được null.", 400);

        var now = NowUtc();
        var allCols = await db.ViewColumnViews.AsNoTracking().ToDictionaryAsync(x => x.ColumnViewCode, StringComparer.OrdinalIgnoreCase);
        var cleanCodes = req.VisibleColumnCodes.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (var c in cleanCodes)
        {
            if (!allCols.ContainsKey(c))
                return Fail<ColumnInGroupVm>("ErridInBrand.View_ColumnInGroup_Create_InvalidColumnViewCode", $"Mã cột hiển thị '{c}' không tồn tại.", 400);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var old = await db.ViewColumnInGroups.Where(x => x.GroupViewCode == role).ToListAsync();
            db.ViewColumnInGroups.RemoveRange(old);
            await db.SaveChangesAsync();

            foreach (var c in cleanCodes)
            {
                var col = allCols[c];
                db.ViewColumnInGroups.Add(new ViewColumnInGroup
                {
                    GroupViewCode = role,
                    ColumnViewCode = col.ColumnViewCode,
                    NetworkID = "NET001",
                    FlagActive = "1",
                    Remark = req.Remark,
                    vgrv_GroupViewCode = grp.GroupViewCode,
                    vgrv_GroupViewName = grp.GroupViewName,
                    vclv_ColumnViewCode = col.ColumnViewCode,
                    vclv_ColumnViewName = col.ColumnViewName,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<ColumnInGroupVm>.Success(await GetColumnInGroupAsync(role));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<ColumnInGroupVm>("ErridInBrand.View_ColumnInGroup_Save", ex.Message, 400);
        }
    }

    // ── 12. Invoice_SSE (GenEngine V10) ──────────────────────────────────────
    public async Task<InvoiceSseVm> GetInvoiceSseAsync(string? invoiceCode)
    {
        var invs = await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();
        var selected = string.IsNullOrWhiteSpace(invoiceCode)
            ? invs.FirstOrDefault()
            : invs.FirstOrDefault(x => x.InvoiceCode == invoiceCode.Trim())
              ?? await db.InvoiceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceCode == invoiceCode.Trim());

        var logs = await db.InvoiceSseLogs.AsNoTracking()
            .Where(x => string.IsNullOrWhiteSpace(invoiceCode) || x.InvoiceCode == invoiceCode.Trim())
            .OrderByDescending(x => x.Id)
            .Take(50)
            .ToListAsync();

        return new InvoiceSseVm
        {
            Invoice = selected,
            AvailableInvoices = invs,
            Logs = logs,
            Today = DateTime.UtcNow.ToString("yyyy-MM-dd")
        };
    }

    public async Task<BizResult<InvoiceSseLog>> ApproveAndIssueSseAsync(InvoiceSseIssueRequest req, string actor, DateTime? serverTodayUtc = null)
    {
        if (string.IsNullOrWhiteSpace(req.InvoiceCode))
            return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", "Số tra cứu hóa đơn (InvoiceCode) không được trống.", 400);

        var today = (serverTodayUtc ?? DateTime.UtcNow).Date;
        var signDateStr = string.IsNullOrWhiteSpace(req.SignDate) ? today.ToString("yyyy-MM-dd") : req.SignDate.Trim();
        if (!DateTime.TryParseExact(signDateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var signDate))
            return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceDateUTCBeforeLastInvoiceDateUTC", "Ngày ký phải theo định dạng yyyy-MM-dd.", 400);

        // Quy tắc 60 ngày của Invoice_SSE/Index.cshtml (:93-98): không lùi quá 60 ngày hoặc vượt quá ngày server
        var oldestDate = today.AddDays(-60);
        if (signDate < oldestDate || signDate > today)
            return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceDateUTCBeforeLastInvoiceDateUTC", $"Ngày ký ({signDateStr}) không được lùi quá 60 ngày hoặc lớn hơn ngày hệ thống ({today:yyyy-MM-dd}).", 400);

        var ic = req.InvoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == ic);
            if (inv == null)
                return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{ic}'.", 404);
            if (inv.InvoiceStatus is not ("PENDING" or "APPROVED"))
                return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", $"Hóa đơn '{ic}' đang ở trạng thái {inv.InvoiceStatus}, chỉ cho phép ký số hóa đơn PENDING hoặc APPROVED.", 400);

            var now = NowUtc();
            if (string.IsNullOrWhiteSpace(inv.InvoiceNo))
                inv.InvoiceNo = $"000{DateTime.UtcNow:HHmmss}";
            inv.InvoiceStatus = "ISSUED";
            inv.ApprDTimeUTC ??= now;
            inv.ApprBy ??= actor;
            inv.IssuedDTimeUTC = now;
            inv.IssuedBy = actor;
            inv.SignedDate = signDateStr;
            inv.LogLUDTimeUTC = now;
            inv.LogLUBy = actor;

            var invDtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == ic).ToListAsync();
            foreach (var d in invDtls)
            {
                d.InvoiceDtlStatus = "ISSUED";
                d.LogLUDTimeUTC = now;
                d.LogLUBy = actor;
            }

            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{ic}|{signDateStr}|{req.SerialNumberCA}|{now}"));
            var log = new InvoiceSseLog
            {
                InvoiceCode = ic,
                NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? inv.NetworkID : req.NetworkID.Trim(),
                MST = string.IsNullOrWhiteSpace(req.MST) ? inv.MST : req.MST.Trim(),
                SignDate = signDateStr,
                SerialNumberCA = string.IsNullOrWhiteSpace(req.SerialNumberCA) ? "CA-USB-TOKEN-DEMO" : req.SerialNumberCA.Trim(),
                FlagPrint = req.FlagPrint == "1" ? "1" : "0",
                XmlHash = Convert.ToHexString(hashBytes)[..24],
                Status = "ISSUED",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            db.InvoiceSseLogs.Add(log);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceSseLog>.Success(log);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<InvoiceSseLog>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", ex.Message, 400);
        }
    }
}
