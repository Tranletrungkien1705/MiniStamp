using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 8 — Service & DTOs (12 màn hình 1:1 từ 2019.6.InBrandCloud)
// Toàn bộ mã lỗi lấy 100% từ Error.DMS.Chain.cs / Error.idN.TVAN.cs / Error.idN.OS.PrdCenter.cs / Error.idN.InBrand*.cs.
// ═════════════════════════════════════════════════════════════════════════════

public class BalanceSerialPatch
{
    public string? InvCode { get; set; }
    public string? ProductLotNo { get; set; }
    public string? RefNo_Type { get; set; }
    public string? RefNo_PK { get; set; }
    public string? BlockStatus { get; set; }
    public string? FlagNG { get; set; }
}

public class WorkShopPatch
{
    public string? WorkShopName { get; set; }
    public string? NetworkID { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagInventory { get; set; }
}

public class ProductionAndBrokenReportVm
{
    public string RptType { get; set; } = "DAY";
    public string WorkShopCode { get; set; } = "";
    public string CreateDTimeFrom { get; set; } = "";
    public string CreateDTimeTo { get; set; } = "";
    public decimal SumOfToTalQtyProduction { get; set; }
    public decimal SumOfToTalQtyBrokenPrd { get; set; }
    public decimal SumOfToTalQtyBrokenNK { get; set; }
    public decimal SumOfToTalQtyBrokenInv { get; set; }
    public List<MstWorkShop> WorkShops { get; set; } = new();
    public List<RptProductionAndBroken> Rows { get; set; } = new();
}

public class StampBalanceReportVm
{
    public string InvCode { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string LotNo { get; set; } = "";
    public string ReportDateUTC { get; set; } = "";
    public decimal TotalQtyID { get; set; }
    public List<MstInventory> Inventories { get; set; } = new();
    public List<DvpInvStampGeneralBalance> Rows { get; set; } = new();
}

public class PromotionProductVm
{
    public string PRMCodeSys { get; set; } = "";
    public decimal Qty { get; set; } = 1;
    public decimal UnitPrice { get; set; } = 0;
    public List<PrmPromotion> Promotions { get; set; } = new();
    public List<PrmPromotionPrm> Tiers { get; set; } = new();
    public List<PrmPromotionPrmSpec> Specs { get; set; } = new();
    public decimal MatchedUnitDiscount { get; set; }
    public decimal MatchedOrderDiscount { get; set; }
    public decimal EstimatedFinalTotal { get; set; }
}

public class PromotionTierSaveRequest
{
    public string PRMCodeSys { get; set; } = "";
    public int Idx { get; set; } = 1;
    public decimal Qty { get; set; } = 1;
    public decimal UPDc { get; set; }
    public decimal UPRateDc { get; set; }
    public decimal UPDcMax { get; set; }
    public decimal ValOrdDc { get; set; }
    public decimal ValOrdRateDc { get; set; }
    public decimal ValOrdDcMax { get; set; }
    public string? FlagOverwriteUPSell { get; set; } = "0";
    public string? FlagMulti { get; set; } = "0";
    public string? MapIdx { get; set; }
    public string? RefCode { get; set; }
    public string? RefType { get; set; } = "PRODUCT";
    public string? U_RefName { get; set; }
    public string? U_UnitCode { get; set; }
}

public class LoginRequestW8
{
    public string UserCodeLogin { get; set; } = "";
    public string PasswordLogin { get; set; } = "";
    public bool RememberMe { get; set; }
    public string? RedirectUrl { get; set; }
    public string? IpAddress { get; set; }
}

public class LoginResultW8
{
    public string UserCode { get; set; } = "";
    public string UserName { get; set; } = "";
    public string? MST { get; set; }
    public string? NetworkID { get; set; }
    public bool RememberMe { get; set; }
    public string RedirectUrl { get; set; } = "/";
    public string LoginDTimeUTC { get; set; } = "";
}

public class TempGroupPatch
{
    public string? InvoiceTGroupName { get; set; }
    public string? VATType { get; set; }
    public string? Spec_Prd_Type { get; set; }
    public string? FilePathThumbnail { get; set; }
    public string? InvoiceTGroupBody { get; set; }
    public string? TTType { get; set; }
    public string? FlagActive { get; set; }
}

public class InvoiceTypePatch
{
    public string? InvoiceTypeName { get; set; }
    public string? NetworkID { get; set; }
    public string? Remark { get; set; }
    public string? TTType { get; set; }
    public string? FlagActive { get; set; }
}

public class VATRatePatch
{
    public decimal? VATRate { get; set; }
    public string? VATDesc { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class TableHangHoaVm
{
    public string TGroupCode { get; set; } = "";
    public string Type { get; set; } = "SPEC";
    public string TInvoiceCode { get; set; } = "";
    public string VATType { get; set; } = "1VAT";
    public List<MstVATRate> VATRates { get; set; } = new();
    public List<OSPrdCenterMstSpec> Specs { get; set; } = new();
    public List<InvoiceInvoiceDtl> Lines { get; set; } = new();
    public decimal ValGoodsNotTaxable { get; set; }
    public decimal ValGoodsNotChargeTax { get; set; }
    public decimal ValGoodsVAT5 { get; set; }
    public decimal ValGoodsVAT10 { get; set; }
    public decimal ValVAT5 { get; set; }
    public decimal ValVAT10 { get; set; }
}

// ── ProvincePatch dùng chung từ InBrandBizService.Wave10.cs ──

public class DistrictPatch
{
    public string? ProvinceCode { get; set; }
    public string? DistrictName { get; set; }
    public string? FlagActive { get; set; }
}

public interface ITurboBWave8Service
{
    // 1. ModalCommon/Serial
    Task<(List<InvInventoryBalanceSerial> Items, int Total)> SearchBalanceSerialsAsync(
        string? productCode, string? invCode, string? serialNo, string? blockStatus, string? flagNG, int page, int pageSize);
    Task<BizResult<InvInventoryBalanceSerial>> CreateBalanceSerialAsync(InvInventoryBalanceSerial item, string actor);
    Task<BizResult<InvInventoryBalanceSerial>> UpdateBalanceSerialAsync(int id, BalanceSerialPatch patch, string actor);
    Task<BizResult<bool>> DeleteBalanceSerialAsync(int id);

    // 2. Reports/Rpt_ProductionAndBroken
    Task<ProductionAndBrokenReportVm> GetProductionAndBrokenAsync(string? rptType, string? workShopCode, string? fromDate, string? toDate);
    Task<BizResult<MstWorkShop>> CreateWorkShopAsync(MstWorkShop ws, string actor);
    Task<BizResult<MstWorkShop>> UpdateWorkShopAsync(string workShopCode, WorkShopPatch patch, string actor);

    // 3. Reports/Rpt_Inv_InventoryBalance
    Task<StampBalanceReportVm> GetStampGeneralBalanceAsync(string? invCode, string? productCode, string? lotNo, string? reportDateUtc);
    Task<BizResult<DvpInvStampGeneralBalance>> CreateStampGeneralBalanceAsync(DvpInvStampGeneralBalance item, string actor);

    // 4. Ord_OrderTemp/LoadProductOfPromotion
    Task<PromotionProductVm> GetPromotionProductsAsync(string? prmCodeSys, decimal qty, decimal unitPrice);
    Task<BizResult<PrmPromotionPrm>> SavePromotionTierAndSpecAsync(PromotionTierSaveRequest req, string actor);

    // 5. Mst_Product/SearchProduct
    Task<(List<Product> Items, int Total)> SearchProductsByIdOrKeywordAsync(string? prdId, string? productGrpCode, int page, int pageSize);

    // 6. Account/Login
    Task<BizResult<LoginResultW8>> LoginAsync(LoginRequestW8 req);
    Task<List<SysUserLoginLog>> GetRecentLoginLogsAsync(string? userCode, int take = 20);

    // 7. Invoice_TempInvoice/InvoiceTemGroup_Selected
    Task<(List<InvoiceTempGroup> Items, int Total)> SearchTempGroupsAsync(string? ttType, string? vatType, string? flagActive, int page, int pageSize);
    Task<BizResult<InvoiceTempGroup>> CreateOrSelectTempGroupAsync(InvoiceTempGroup item, string actor);
    Task<BizResult<InvoiceTempGroup>> UpdateTempGroupAsync(string code, TempGroupPatch patch, string actor);

    // 8. Invoice_TempInvoice/LoadInvoiceType
    Task<(List<MstInvoiceType> Items, int Total)> SearchInvoiceTypesAsync(string? ttType, string? flagActive, string? keyword, int page, int pageSize);
    Task<BizResult<MstInvoiceType>> CreateInvoiceTypeAsync(MstInvoiceType item, string actor);
    Task<BizResult<MstInvoiceType>> UpdateInvoiceTypeAsync(string invoiceType, InvoiceTypePatch patch, string actor);
    Task<BizResult<bool>> DeleteInvoiceTypeAsync(string invoiceType);

    // 9. Invoice_Invoice/LoadTableHangHoa
    Task<TableHangHoaVm> GetTableHangHoaAsync(string? tgroupCode, string? type, string? tInvoiceCode, string? invoiceCode);
    Task<BizResult<MstVATRate>> CreateVATRateAsync(MstVATRate item, string actor);
    Task<BizResult<MstVATRate>> UpdateVATRateAsync(string vatRateCode, VATRatePatch patch, string actor);
    Task<BizResult<bool>> DeleteVATRateAsync(string vatRateCode);

    // 10. Invoice_Invoice/LoadMauHD
    Task<(List<InvoiceTempInvoice> Items, int Total)> LoadMauHDAsync(string? invoiceType, string? ttType, string? flagActive, int page, int pageSize);

    // 11. LoadData/LoadMst_District
    Task<(List<MstDistrict> Items, int Total)> SearchDistrictsAsync(string? provinceCode, string? flagActive, string? keyword, int page, int pageSize);
    Task<List<MstProvince>> GetProvincesAsync(string? flagActive = null);
    Task<BizResult<MstProvince>> CreateProvinceAsync(MstProvince item, string actor);
    Task<BizResult<MstProvince>> UpdateProvinceAsync(string provinceCode, ProvincePatch patch, string actor);
    Task<BizResult<MstDistrict>> CreateDistrictAsync(MstDistrict item, string actor);
    Task<BizResult<MstDistrict>> UpdateDistrictAsync(string districtCode, DistrictPatch patch, string actor);
    Task<BizResult<bool>> DeleteDistrictAsync(string districtCode);

    // 12. AdminBase/LoadMst_GovTaxIDInSolution
    Task<(List<MstGovTaxID> Items, int Total)> SearchGovTaxIdInSolutionAsync(string? districtCode, string? provinceCode, string? flagActive, string? keyword, int page, int pageSize);
}

public class TurboBWave8Service(AppDbContext db) : ITurboBWave8Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    private static string HashPassword(string raw) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);

    // ── 1. ModalCommon/Serial ────────────────────────────────────────────────
    public async Task<(List<InvInventoryBalanceSerial> Items, int Total)> SearchBalanceSerialsAsync(
        string? productCode, string? invCode, string? serialNo, string? blockStatus, string? flagNG, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvInventoryBalanceSerials.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.ProductCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var ic = invCode.Trim();
            q = q.Where(x => x.InvCode == ic);
        }
        if (!string.IsNullOrWhiteSpace(serialNo))
        {
            var pat = $"%{EscapeLike(serialNo.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.SerialNo, pat, "\\")
                || (x.ProductLotNo != null && EF.Functions.Like(x.ProductLotNo, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(blockStatus))
        {
            var bs = blockStatus.Trim();
            q = q.Where(x => x.BlockStatus == bs);
        }
        if (!string.IsNullOrWhiteSpace(flagNG))
        {
            var ng = flagNG.Trim();
            q = q.Where(x => x.FlagNG == ng);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InvCode).ThenBy(x => x.SerialNo).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<InvInventoryBalanceSerial>> CreateBalanceSerialAsync(InvInventoryBalanceSerial item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.InvCode))
            return Fail<InvInventoryBalanceSerial>("ErridInBrand.Inv_InventoryBalanceSerial_OutInvX_InvalidInvCode", "Mã kho (InvCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.ProductCode) || string.IsNullOrWhiteSpace(item.SerialNo))
            return Fail<InvInventoryBalanceSerial>("ErridInBrand.Inv_InventoryBalanceSerial_OutInvX_InventoryBalanceSerialTblInvalid", "Cần nhập Mã sản phẩm (ProductCode) và Số Serial (SerialNo).", 400);

        item.InvCode = item.InvCode.Trim();
        item.ProductCode = item.ProductCode.Trim();
        item.SerialNo = item.SerialNo.Trim();

        if (await db.InvInventoryBalanceSerials.AnyAsync(x => x.InvCode == item.InvCode && x.ProductCode == item.ProductCode && x.SerialNo == item.SerialNo))
            return Fail<InvInventoryBalanceSerial>("ErridInBrand.Inv_InventoryBalanceSerial_Map_SerialNoExistInInvGen", $"Serial '{item.SerialNo}' đã tồn tại trong kho '{item.InvCode}'.", 409);

        item.OrgID ??= "ORG001";
        item.NetworkID ??= "NET001";
        item.BlockStatus = string.IsNullOrWhiteSpace(item.BlockStatus) ? "0" : item.BlockStatus.Trim();
        item.FlagNG = string.IsNullOrWhiteSpace(item.FlagNG) ? "0" : item.FlagNG.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.InvInventoryBalanceSerials.Add(item);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalanceSerial>.Success(item);
    }

    public async Task<BizResult<InvInventoryBalanceSerial>> UpdateBalanceSerialAsync(int id, BalanceSerialPatch patch, string actor)
    {
        var cur = await db.InvInventoryBalanceSerials.FirstOrDefaultAsync(x => x.Id == id);
        if (cur == null)
            return Fail<InvInventoryBalanceSerial>("ErridInBrand.Inv_InventoryBalanceSerial_UpdBoxX_InventoryBalanceSerialNotFound", $"Không tìm thấy Serial #{id}.", 404);

        if (patch.InvCode != null) cur.InvCode = patch.InvCode.Trim();
        if (patch.ProductLotNo != null) cur.ProductLotNo = patch.ProductLotNo.Trim();
        if (patch.RefNo_Type != null) cur.RefNo_Type = patch.RefNo_Type.Trim();
        if (patch.RefNo_PK != null) cur.RefNo_PK = patch.RefNo_PK.Trim();
        if (patch.BlockStatus != null) cur.BlockStatus = patch.BlockStatus.Trim();
        if (patch.FlagNG != null) cur.FlagNG = patch.FlagNG.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalanceSerial>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteBalanceSerialAsync(int id)
    {
        var cur = await db.InvInventoryBalanceSerials.FirstOrDefaultAsync(x => x.Id == id);
        if (cur == null)
            return Fail<bool>("ErridInBrand.Inv_InventoryBalanceSerial_UpdBoxX_InventoryBalanceSerialNotFound", $"Không tìm thấy Serial #{id}.", 404);
        db.InvInventoryBalanceSerials.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 2. Reports/Rpt_ProductionAndBroken ───────────────────────────────────
    public async Task<ProductionAndBrokenReportVm> GetProductionAndBrokenAsync(string? rptType, string? workShopCode, string? fromDate, string? toDate)
    {
        var rt = string.IsNullOrWhiteSpace(rptType) ? "DAY" : rptType.Trim().ToUpperInvariant();
        var wsList = await db.MstWorkShops.AsNoTracking().Where(w => w.FlagActive == "1").OrderBy(w => w.WorkShopCode).ToListAsync();

        var q = db.RptProductionAndBrokens.AsNoTracking().Where(r => r.RptType == rt);
        if (!string.IsNullOrWhiteSpace(workShopCode))
        {
            var wc = workShopCode.Trim();
            q = q.Where(r => r.WorkShopCode == wc);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(r => r.ReportDate != null && string.Compare(r.ReportDate, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(r => r.ReportDate != null && string.Compare(r.ReportDate, td) <= 0);
        }

        var rows = await q.OrderBy(r => r.ReportDate).ThenBy(r => r.WorkShopCode).AsNoTracking().ToListAsync();
        return new ProductionAndBrokenReportVm
        {
            RptType = rt,
            WorkShopCode = workShopCode?.Trim() ?? "",
            CreateDTimeFrom = fromDate?.Trim() ?? "",
            CreateDTimeTo = toDate?.Trim() ?? "",
            SumOfToTalQtyProduction = rows.Sum(r => r.ToTalQtyProduction),
            SumOfToTalQtyBrokenPrd = rows.Sum(r => r.ToTalQtyBrokenPrd),
            SumOfToTalQtyBrokenNK = rows.Sum(r => r.ToTalQtyBrokenNK),
            SumOfToTalQtyBrokenInv = rows.Sum(r => r.ToTalQtyBrokenInv),
            WorkShops = wsList,
            Rows = rows
        };
    }

    public async Task<BizResult<MstWorkShop>> CreateWorkShopAsync(MstWorkShop ws, string actor)
    {
        if (string.IsNullOrWhiteSpace(ws.WorkShopCode) || string.IsNullOrWhiteSpace(ws.WorkShopName))
            return Fail<MstWorkShop>("ErridInBrand.Mst_WorkShop_Get", "Cần nhập Mã dây chuyền (WorkShopCode) và Tên dây chuyền (WorkShopName).", 400);

        ws.WorkShopCode = ws.WorkShopCode.Trim();
        ws.WorkShopName = ws.WorkShopName.Trim();
        if (await db.MstWorkShops.AnyAsync(x => x.WorkShopCode == ws.WorkShopCode))
            return Fail<MstWorkShop>("ErridInBrand.Mst_WorkShop_Get", $"Dây chuyền '{ws.WorkShopCode}' đã tồn tại.", 409);

        ws.OrgID ??= "ORG001";
        ws.NetworkID ??= "NET001";
        ws.FlagActive = string.IsNullOrWhiteSpace(ws.FlagActive) ? "1" : ws.FlagActive.Trim();
        ws.FlagInventory = string.IsNullOrWhiteSpace(ws.FlagInventory) ? "0" : ws.FlagInventory.Trim();
        ws.LogLUDTimeUTC = NowUtc();
        ws.LogLUBy = actor;
        db.MstWorkShops.Add(ws);
        await db.SaveChangesAsync();
        return BizResult<MstWorkShop>.Success(ws);
    }

    public async Task<BizResult<MstWorkShop>> UpdateWorkShopAsync(string workShopCode, WorkShopPatch patch, string actor)
    {
        var code = workShopCode.Trim();
        var cur = await db.MstWorkShops.FirstOrDefaultAsync(x => x.WorkShopCode == code);
        if (cur == null)
            return Fail<MstWorkShop>("ErridInBrand.Mst_WorkShop_Get", $"Không tìm thấy dây chuyền '{code}'.", 404);

        if (patch.WorkShopName != null) cur.WorkShopName = patch.WorkShopName.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        if (patch.FlagInventory != null) cur.FlagInventory = patch.FlagInventory.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstWorkShop>.Success(cur);
    }

    // ── 3. Reports/Rpt_Inv_InventoryBalance ──────────────────────────────────
    public async Task<StampBalanceReportVm> GetStampGeneralBalanceAsync(string? invCode, string? productCode, string? lotNo, string? reportDateUtc)
    {
        var invs = await db.MstInventories.AsNoTracking().Where(i => i.FlagActive == "1").OrderBy(i => i.InvCode).ToListAsync();
        var q = db.DvpInvStampGeneralBalances.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var ic = invCode.Trim();
            q = q.Where(x => x.InvCode == ic);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.ProductCode == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(lotNo))
        {
            var pat = $"%{EscapeLike(lotNo.Trim())}%";
            q = q.Where(x => x.LotNo != null && EF.Functions.Like(x.LotNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(reportDateUtc))
        {
            var rd = reportDateUtc.Trim();
            q = q.Where(x => x.CreateDTime == null || string.Compare(x.CreateDTime, rd) <= 0);
        }

        var rows = await q.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).AsNoTracking().ToListAsync();
        return new StampBalanceReportVm
        {
            InvCode = invCode?.Trim() ?? "",
            ProductCode = productCode?.Trim() ?? "",
            LotNo = lotNo?.Trim() ?? "",
            ReportDateUTC = reportDateUtc?.Trim() ?? DateTime.UtcNow.ToString("yyyy-MM-dd"),
            TotalQtyID = rows.Sum(x => x.QtyID),
            Inventories = invs,
            Rows = rows
        };
    }

    public async Task<BizResult<DvpInvStampGeneralBalance>> CreateStampGeneralBalanceAsync(DvpInvStampGeneralBalance item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.InvCode))
            return Fail<DvpInvStampGeneralBalance>("ErridInBrand.Rpt_Inv_InventoryBalance_InventoryNotFound", "Mã kho (InvCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.ProductCode))
            return Fail<DvpInvStampGeneralBalance>("ErridInBrand.Rpt_Inv_InventoryBalance", "Mã sản phẩm (ProductCode) không được trống.", 400);

        var now = NowUtc();
        item.InvCode = item.InvCode.Trim();
        item.ProductCode = item.ProductCode.Trim();
        item.NetworkID ??= "NET001";
        item.OrgID ??= "ORG001";
        item.CreateDTime ??= DateTime.UtcNow.ToString("yyyy-MM-dd");
        item.CreateBy ??= actor;
        item.LUDTime = now;
        item.LUBy = actor;
        item.LogLUDTime = now;
        item.LogLUBy = actor;
        item.mp_ProductCode ??= item.ProductCode;
        item.mp_ProductCodeBase ??= item.ProductCode;
        item.mp_ProductCodeUser ??= item.ProductCode;
        item.mii_InvCode ??= item.InvCode;
        db.DvpInvStampGeneralBalances.Add(item);
        await db.SaveChangesAsync();
        return BizResult<DvpInvStampGeneralBalance>.Success(item);
    }

    // ── 4. Ord_OrderTemp/LoadProductOfPromotion ──────────────────────────────
    public async Task<PromotionProductVm> GetPromotionProductsAsync(string? prmCodeSys, decimal qty, decimal unitPrice)
    {
        var promos = await db.Promotions.AsNoTracking().OrderBy(p => p.PRMCodeSys).ToListAsync();
        var code = !string.IsNullOrWhiteSpace(prmCodeSys)
            ? prmCodeSys.Trim()
            : promos.FirstOrDefault()?.PRMCodeSys ?? "PRM-2026-001";

        var tiersRaw = await db.PrmPromotionPrms.AsNoTracking()
            .Where(t => t.PRMCodeSys == code && t.FlagActive == "1")
            .OrderBy(t => t.Idx)
            .ToListAsync();
        var tiers = tiersRaw.OrderBy(t => t.Qty).ThenBy(t => t.Idx).ToList();
        var specs = await db.PrmPromotionPrmSpecs.AsNoTracking()
            .Where(s => s.PRMCodeSys == code && s.FlagActive == "1")
            .OrderBy(s => s.Idx)
            .ToListAsync();

        qty = Math.Max(0, qty);
        unitPrice = Math.Max(0, unitPrice);
        var matched = tiers.Where(t => qty >= t.Qty).OrderByDescending(t => t.Qty).FirstOrDefault();
        decimal unitDc = 0;
        decimal ordDc = 0;
        if (matched != null)
        {
            unitDc = matched.UPDc > 0
                ? matched.UPDc
                : (matched.UPRateDc > 0 ? Math.Min(unitPrice * matched.UPRateDc / 100m, matched.UPDcMax > 0 ? matched.UPDcMax : decimal.MaxValue) : 0);
            var lineTotal = Math.Max(0, (unitPrice - unitDc) * qty);
            ordDc = matched.ValOrdDc > 0
                ? matched.ValOrdDc
                : (matched.ValOrdRateDc > 0 ? Math.Min(lineTotal * matched.ValOrdRateDc / 100m, matched.ValOrdDcMax > 0 ? matched.ValOrdDcMax : decimal.MaxValue) : 0);
        }

        var est = Math.Max(0, (unitPrice - unitDc) * qty - ordDc);
        return new PromotionProductVm
        {
            PRMCodeSys = code,
            Qty = qty,
            UnitPrice = unitPrice,
            Promotions = promos,
            Tiers = tiers,
            Specs = specs,
            MatchedUnitDiscount = unitDc,
            MatchedOrderDiscount = ordDc,
            EstimatedFinalTotal = est
        };
    }

    public async Task<BizResult<PrmPromotionPrm>> SavePromotionTierAndSpecAsync(PromotionTierSaveRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.PRMCodeSys) || req.Qty <= 0)
            return Fail<PrmPromotionPrm>("ErridInBrand.Map_IDInBox_Save_Prm_Promotion_Multi_Case1.5", "Cần nhập Mã CTKM (PRMCodeSys) và Số lượng tối thiểu > 0.", 400);

        var code = req.PRMCodeSys.Trim();
        var now = NowUtc();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var tier = await db.PrmPromotionPrms.FirstOrDefaultAsync(x => x.PRMCodeSys == code && x.Idx == req.Idx);
            if (tier == null)
            {
                tier = new PrmPromotionPrm
                {
                    PRMCodeSys = code,
                    Idx = req.Idx <= 0 ? 1 : req.Idx,
                    NetworkID = "NET001",
                    Qty = req.Qty,
                    UPDc = req.UPDc,
                    UPRateDc = req.UPRateDc,
                    UPDcMax = req.UPDcMax,
                    ValOrdDc = req.ValOrdDc,
                    ValOrdRateDc = req.ValOrdRateDc,
                    ValOrdDcMax = req.ValOrdDcMax,
                    CurrencyCode = "VND",
                    ExchangeRate = 1,
                    FlagOverwriteUPSell = string.IsNullOrWhiteSpace(req.FlagOverwriteUPSell) ? "0" : req.FlagOverwriteUPSell.Trim(),
                    FlagActive = "1",
                    FlagMulti = string.IsNullOrWhiteSpace(req.FlagMulti) ? "0" : req.FlagMulti.Trim(),
                    MapIdx = string.IsNullOrWhiteSpace(req.MapIdx) ? $"M{req.Idx}" : req.MapIdx.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.PrmPromotionPrms.Add(tier);
            }
            else
            {
                tier.Qty = req.Qty;
                tier.UPDc = req.UPDc;
                tier.UPRateDc = req.UPRateDc;
                tier.UPDcMax = req.UPDcMax;
                tier.ValOrdDc = req.ValOrdDc;
                tier.ValOrdRateDc = req.ValOrdRateDc;
                tier.ValOrdDcMax = req.ValOrdDcMax;
                if (!string.IsNullOrWhiteSpace(req.MapIdx)) tier.MapIdx = req.MapIdx.Trim();
                tier.LogLUDTimeUTC = now;
                tier.LogLUBy = actor;
            }

            if (!string.IsNullOrWhiteSpace(req.RefCode))
            {
                var rc = req.RefCode.Trim();
                var spec = await db.PrmPromotionPrmSpecs.FirstOrDefaultAsync(s => s.PRMCodeSys == code && s.Idx == tier.Idx && s.RefCode == rc);
                if (spec == null)
                {
                    db.PrmPromotionPrmSpecs.Add(new PrmPromotionPrmSpec
                    {
                        PRMCodeSys = code,
                        Idx = tier.Idx,
                        OrgID = "ORG001",
                        RefCode = rc,
                        RefType = string.IsNullOrWhiteSpace(req.RefType) ? "PRODUCT" : req.RefType.Trim(),
                        FlagActive = "1",
                        U_RefCode = rc,
                        U_RefName = string.IsNullOrWhiteSpace(req.U_RefName) ? rc : req.U_RefName.Trim(),
                        U_UnitCode = req.U_UnitCode?.Trim(),
                        MapIdx = tier.MapIdx,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(req.U_RefName)) spec.U_RefName = req.U_RefName.Trim();
                    if (!string.IsNullOrWhiteSpace(req.U_UnitCode)) spec.U_UnitCode = req.U_UnitCode.Trim();
                    spec.LogLUDTimeUTC = now;
                    spec.LogLUBy = actor;
                }
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<PrmPromotionPrm>.Success(tier);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<PrmPromotionPrm>("ErridInBrand.Map_IDInBox_Save_Prm_Promotion_Multi_Case1.5", ex.Message, 400);
        }
    }

    // ── 5. Mst_Product/SearchProduct ─────────────────────────────────────────
    public async Task<(List<Product> Items, int Total)> SearchProductsByIdOrKeywordAsync(string? prdId, string? productGrpCode, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(prdId))
        {
            var raw = prdId.Trim();
            var matchedSpecs = await db.OSPrdCenterPrdProductIDs.AsNoTracking()
                .Where(p => p.ProductID == raw)
                .Select(p => p.SpecCode)
                .ToListAsync();

            var pat = $"%{EscapeLike(raw)}%";
            q = q.Where(x => EF.Functions.Like(x.Code, pat, "\\")
                || EF.Functions.Like(x.Name, pat, "\\")
                || (x.ProductCode != null && EF.Functions.Like(x.ProductCode, pat, "\\"))
                || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat, "\\"))
                || matchedSpecs.Contains(x.Code)
                || (x.ProductCodeUser != null && matchedSpecs.Contains(x.ProductCodeUser))
                || (x.ProductCode != null && matchedSpecs.Contains(x.ProductCode)));
        }
        if (!string.IsNullOrWhiteSpace(productGrpCode))
        {
            var grp = productGrpCode.Trim();
            q = q.Where(x => x.ProductGrpCode == grp);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.Code).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    // ── 6. Account/Login ─────────────────────────────────────────────────────
    public async Task<BizResult<LoginResultW8>> LoginAsync(LoginRequestW8 req)
    {
        if (string.IsNullOrWhiteSpace(req.UserCodeLogin))
            return Fail<LoginResultW8>("ErridInBrand.Sys_User_CheckDB_UserCodeNotFound", "Tên đăng nhập (UserCodeLogin) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.PasswordLogin))
            return Fail<LoginResultW8>("ErridInBrand.Sys_User_Login_InvalidPassword", "Mật khẩu đăng nhập không được trống.", 400);

        var uc = req.UserCodeLogin.Trim();
        var ucLower = uc.ToLowerInvariant();
        var now = NowUtc();
        var user = await db.SysUsers.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserCode.ToLower() == ucLower || (u.EMail != null && u.EMail.ToLower() == ucLower));
        if (user == null)
        {
            db.SysUserLoginLogs.Add(new SysUserLoginLog
            {
                UserCode = uc, IpAddress = req.IpAddress, RememberMe = req.RememberMe,
                LoginStatus = "FAILED", RedirectUrl = req.RedirectUrl, LoginDTimeUTC = now
            });
            await db.SaveChangesAsync();
            return Fail<LoginResultW8>("ErridInBrand.Sys_User_CheckDB_UserCodeNotFound", $"Không tìm thấy tài khoản '{uc}'.", 404);
        }
        if (user.FlagActive != "1")
        {
            db.SysUserLoginLogs.Add(new SysUserLoginLog
            {
                UserCode = user.UserCode, MST = user.MST, NetworkID = user.NetworkID,
                IpAddress = req.IpAddress, RememberMe = req.RememberMe,
                LoginStatus = "LOCKED", RedirectUrl = req.RedirectUrl, LoginDTimeUTC = now
            });
            await db.SaveChangesAsync();
            return Fail<LoginResultW8>("ErridInBrand.Sys_User_CheckDB_FlagActiveNotMatched", $"Tài khoản '{user.UserCode}' đang ngừng hoạt động.", 400);
        }

        var hashed = HashPassword(req.PasswordLogin);
        var legacyHashed = TurboBWave3Seeder.HashPassword(req.PasswordLogin);
        var stored = user.UserPassword ?? "";
        // Tài khoản chưa có mật khẩu không đăng nhập được; chuỗi băm đã lưu không được dùng thay mật khẩu.
        var storedIsHash = stored.StartsWith("SHA256:", StringComparison.Ordinal) || (stored.Length == 64 && stored.All(Uri.IsHexDigit));
        // Tài khoản mẫu chưa ai đổi mật khẩu: ngoài máy phát triển thì không cho vào.
        var untouchedSample = user.LogLUBy == "seed" && TenantContext.IsBlockedSampleKey(req.PasswordLogin);
        var passwordMatched = stored.Length > 0 && !untouchedSample
            && (string.Equals(stored, hashed, StringComparison.OrdinalIgnoreCase)
                || string.Equals(stored, legacyHashed, StringComparison.OrdinalIgnoreCase)
                || (!storedIsHash && string.Equals(stored, req.PasswordLogin, StringComparison.Ordinal)));
        if (!passwordMatched)
        {
            db.SysUserLoginLogs.Add(new SysUserLoginLog
            {
                UserCode = user.UserCode, MST = user.MST, NetworkID = user.NetworkID,
                IpAddress = req.IpAddress, RememberMe = req.RememberMe,
                LoginStatus = "FAILED", RedirectUrl = req.RedirectUrl, LoginDTimeUTC = now
            });
            await db.SaveChangesAsync();
            return Fail<LoginResultW8>("ErridInBrand.Sys_User_Login_InvalidPassword", "Mật khẩu đăng nhập không chính xác.", 400);
        }

        db.SysUserLoginLogs.Add(new SysUserLoginLog
        {
            UserCode = user.UserCode, MST = user.MST, NetworkID = user.NetworkID,
            IpAddress = req.IpAddress, RememberMe = req.RememberMe,
            LoginStatus = "SUCCESS", RedirectUrl = string.IsNullOrWhiteSpace(req.RedirectUrl) ? "/" : req.RedirectUrl.Trim(),
            LoginDTimeUTC = now
        });
        await db.SaveChangesAsync();

        return BizResult<LoginResultW8>.Success(new LoginResultW8
        {
            UserCode = user.UserCode,
            UserName = user.UserName,
            MST = user.MST,
            NetworkID = user.NetworkID,
            RememberMe = req.RememberMe,
            RedirectUrl = string.IsNullOrWhiteSpace(req.RedirectUrl) ? "/" : req.RedirectUrl.Trim(),
            LoginDTimeUTC = now
        });
    }

    public async Task<List<SysUserLoginLog>> GetRecentLoginLogsAsync(string? userCode, int take = 20)
    {
        var q = db.SysUserLoginLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(userCode))
        {
            var uc = userCode.Trim();
            q = q.Where(x => x.UserCode == uc);
        }
        return await q.OrderByDescending(x => x.Id).Take(Math.Clamp(take, 1, 100)).AsNoTracking().ToListAsync();
    }

    // ── 7. Invoice_TempInvoice/InvoiceTemGroup_Selected ──────────────────────
    public async Task<(List<InvoiceTempGroup> Items, int Total)> SearchTempGroupsAsync(string? ttType, string? vatType, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceTempGroups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(ttType))
        {
            var tt = ttType.Trim();
            q = q.Where(x => x.TTType == tt);
        }
        if (!string.IsNullOrWhiteSpace(vatType))
        {
            var vt = vatType.Trim();
            q = q.Where(x => x.VATType == vt);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InvoiceTGroupCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<InvoiceTempGroup>> CreateOrSelectTempGroupAsync(InvoiceTempGroup item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.InvoiceTGroupCode))
            return Fail<InvoiceTempGroup>("ErridInBrand.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode", "Mã nhóm mẫu hóa đơn không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.InvoiceTGroupName))
            return Fail<InvoiceTempGroup>("ErridInBrand.Invoice_TempGroup_Create_InvalidInvoiceTGroupName", "Tên nhóm mẫu hóa đơn không được trống.", 400);

        var code = item.InvoiceTGroupCode.Trim();
        if (await db.InvoiceTempGroups.AnyAsync(x => x.InvoiceTGroupCode == code))
            return Fail<InvoiceTempGroup>("ErridInBrand.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist", $"Nhóm mẫu hóa đơn '{code}' đã tồn tại.", 409);

        item.InvoiceTGroupCode = code;
        item.InvoiceTGroupName = item.InvoiceTGroupName.Trim();
        item.MST = string.IsNullOrWhiteSpace(item.MST) ? "0106881234" : item.MST.Trim();
        item.VATType = string.IsNullOrWhiteSpace(item.VATType) ? "1VAT" : item.VATType.Trim();
        item.Spec_Prd_Type = string.IsNullOrWhiteSpace(item.Spec_Prd_Type) ? "SPEC" : item.Spec_Prd_Type.Trim();
        item.TTType = string.IsNullOrWhiteSpace(item.TTType) ? "TT68" : item.TTType.Trim();
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.InvoiceTempGroups.Add(item);
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempGroup>.Success(item);
    }

    public async Task<BizResult<InvoiceTempGroup>> UpdateTempGroupAsync(string code, TempGroupPatch patch, string actor)
    {
        var key = code.Trim();
        var cur = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.InvoiceTGroupCode == key);
        if (cur == null)
            return Fail<InvoiceTempGroup>("ErridInBrand.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", $"Không tìm thấy nhóm mẫu '{key}'.", 404);

        if (patch.InvoiceTGroupName != null) cur.InvoiceTGroupName = patch.InvoiceTGroupName.Trim();
        if (patch.VATType != null) cur.VATType = patch.VATType.Trim();
        if (patch.Spec_Prd_Type != null) cur.Spec_Prd_Type = patch.Spec_Prd_Type.Trim();
        if (patch.FilePathThumbnail != null) cur.FilePathThumbnail = patch.FilePathThumbnail.Trim();
        if (patch.InvoiceTGroupBody != null) cur.InvoiceTGroupBody = patch.InvoiceTGroupBody;
        if (patch.TTType != null) cur.TTType = patch.TTType.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempGroup>.Success(cur);
    }

    // ── 8. Invoice_TempInvoice/LoadInvoiceType ───────────────────────────────
    public async Task<(List<MstInvoiceType> Items, int Total)> SearchInvoiceTypesAsync(string? ttType, string? flagActive, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.MstInvoiceTypes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(ttType))
        {
            var tt = ttType.Trim();
            q = q.Where(x => x.TTType == tt);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceType, pat, "\\") || EF.Functions.Like(x.InvoiceTypeName, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.InvoiceType).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<MstInvoiceType>> CreateInvoiceTypeAsync(MstInvoiceType item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.InvoiceType) || string.IsNullOrWhiteSpace(item.InvoiceTypeName))
            return Fail<MstInvoiceType>("ErridInBrand.Mst_InvoiceType_Get", "Cần nhập Mã loại hóa đơn (InvoiceType) và Tên loại hóa đơn.", 400);

        var key = item.InvoiceType.Trim();
        if (await db.MstInvoiceTypes.AnyAsync(x => x.InvoiceType == key))
            return Fail<MstInvoiceType>("ErridInBrand.Mst_InvoiceType_CheckDB_TempInvoiceExist", $"Loại hóa đơn '{key}' đã tồn tại.", 409);

        item.InvoiceType = key;
        item.InvoiceTypeName = item.InvoiceTypeName.Trim();
        item.NetworkID ??= "NET001";
        item.TTType = string.IsNullOrWhiteSpace(item.TTType) ? "TT68" : item.TTType.Trim();
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.MstInvoiceTypes.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstInvoiceType>.Success(item);
    }

    public async Task<BizResult<MstInvoiceType>> UpdateInvoiceTypeAsync(string invoiceType, InvoiceTypePatch patch, string actor)
    {
        var key = invoiceType.Trim();
        var cur = await db.MstInvoiceTypes.FirstOrDefaultAsync(x => x.InvoiceType == key);
        if (cur == null)
            return Fail<MstInvoiceType>("ErridInBrand.Mst_InvoiceType_CheckDB_TempInvoiceNotFound", $"Không tìm thấy loại hóa đơn '{key}'.", 404);

        if (patch.InvoiceTypeName != null) cur.InvoiceTypeName = patch.InvoiceTypeName.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.TTType != null) cur.TTType = patch.TTType.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstInvoiceType>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteInvoiceTypeAsync(string invoiceType)
    {
        var key = invoiceType.Trim();
        var cur = await db.MstInvoiceTypes.FirstOrDefaultAsync(x => x.InvoiceType == key);
        if (cur == null)
            return Fail<bool>("ErridInBrand.Mst_InvoiceType_CheckDB_TempInvoiceNotFound", $"Không tìm thấy loại hóa đơn '{key}'.", 404);
        db.MstInvoiceTypes.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 9. Invoice_Invoice/LoadTableHangHoa ──────────────────────────────────
    public async Task<TableHangHoaVm> GetTableHangHoaAsync(string? tgroupCode, string? type, string? tInvoiceCode, string? invoiceCode)
    {
        var vatRates = (await db.MstVATRates.AsNoTracking().Where(v => v.FlagActive == "1").ToListAsync())
            .OrderBy(v => v.VATRate)
            .ToList();
        var specs = await db.MstSpecs.AsNoTracking().OrderBy(s => s.SpecCode).Take(50).ToListAsync();

        var qLines = db.InvoiceInvoiceDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(invoiceCode))
        {
            var ic = invoiceCode.Trim();
            qLines = qLines.Where(l => l.InvoiceCode == ic);
        }
        var lines = await qLines.OrderBy(l => l.Id).Take(100).AsNoTracking().ToListAsync();

        string vatType = "1VAT";
        if (!string.IsNullOrWhiteSpace(tInvoiceCode))
        {
            var tic = tInvoiceCode.Trim();
            var tpl = await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(t => t.TInvoiceCode == tic);
            if (!string.IsNullOrWhiteSpace(tpl?.itg_VATType)) vatType = tpl.itg_VATType!;
        }
        else if (!string.IsNullOrWhiteSpace(tgroupCode))
        {
            var gc = tgroupCode.Trim();
            var grp = await db.InvoiceTempGroups.AsNoTracking().FirstOrDefaultAsync(g => g.InvoiceTGroupCode == gc);
            if (!string.IsNullOrWhiteSpace(grp?.VATType)) vatType = grp.VATType;
        }

        // Tính tổng tiền hàng & thuế theo từng nhóm VAT trong bộ nhớ (không dùng SumAsync decimal trên SQLite)
        return new TableHangHoaVm
        {
            TGroupCode = tgroupCode?.Trim() ?? "",
            Type = string.IsNullOrWhiteSpace(type) ? "SPEC" : type.Trim(),
            TInvoiceCode = tInvoiceCode?.Trim() ?? "",
            VATType = vatType,
            VATRates = vatRates,
            Specs = specs,
            Lines = lines,
            ValGoodsNotTaxable = lines.Where(l => l.VATRateCode == "KCT" || l.VATRate < 0).Sum(l => l.ValInvoice),
            ValGoodsNotChargeTax = lines.Where(l => l.VATRate == 0 && l.VATRateCode != "KCT").Sum(l => l.ValInvoice),
            ValGoodsVAT5 = lines.Where(l => l.VATRate == 5).Sum(l => l.ValInvoice),
            ValGoodsVAT10 = lines.Where(l => l.VATRate == 10).Sum(l => l.ValInvoice),
            ValVAT5 = lines.Where(l => l.VATRate == 5).Sum(l => l.ValTax),
            ValVAT10 = lines.Where(l => l.VATRate == 10).Sum(l => l.ValTax)
        };
    }

    public async Task<BizResult<MstVATRate>> CreateVATRateAsync(MstVATRate item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.VATRateCode) || string.IsNullOrWhiteSpace(item.VATDesc))
            return Fail<MstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", "Cần nhập Mã thuế suất (VATRateCode) và Mô tả thuế suất (VATDesc).", 400);

        var key = item.VATRateCode.Trim();
        if (await db.MstVATRates.AnyAsync(x => x.VATRateCode == key))
            return Fail<MstVATRate>("ErridInBrand.Mst_VATRate_CheckDB_VATRateExist", $"Thuế suất '{key}' đã tồn tại.", 409);

        item.VATRateCode = key;
        item.VATDesc = item.VATDesc.Trim();
        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.MstVATRates.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstVATRate>.Success(item);
    }

    public async Task<BizResult<MstVATRate>> UpdateVATRateAsync(string vatRateCode, VATRatePatch patch, string actor)
    {
        var key = vatRateCode.Trim();
        var cur = await db.MstVATRates.FirstOrDefaultAsync(x => x.VATRateCode == key);
        if (cur == null)
            return Fail<MstVATRate>("ErridInBrand.Mst_VATRate_CheckDB_VATRateNotFound", $"Không tìm thấy thuế suất '{key}'.", 404);

        if (patch.VATRate.HasValue) cur.VATRate = patch.VATRate.Value;
        if (patch.VATDesc != null) cur.VATDesc = patch.VATDesc.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstVATRate>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteVATRateAsync(string vatRateCode)
    {
        var key = vatRateCode.Trim();
        var cur = await db.MstVATRates.FirstOrDefaultAsync(x => x.VATRateCode == key);
        if (cur == null)
            return Fail<bool>("ErridInBrand.Mst_VATRate_CheckDB_VATRateNotFound", $"Không tìm thấy thuế suất '{key}'.", 404);
        db.MstVATRates.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 10. Invoice_Invoice/LoadMauHD ────────────────────────────────────────
    public async Task<(List<InvoiceTempInvoice> Items, int Total)> LoadMauHDAsync(string? invoiceType, string? ttType, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceTempInvoices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(invoiceType))
        {
            var it = invoiceType.Trim();
            q = q.Where(x => x.InvoiceType == it);
        }
        if (!string.IsNullOrWhiteSpace(ttType))
        {
            var tt = ttType.Trim();
            q = q.Where(x => x.itg_TTType == tt);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TInvoiceCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    // ── 11. LoadData/LoadMst_District ────────────────────────────────────────
    public async Task<(List<MstDistrict> Items, int Total)> SearchDistrictsAsync(string? provinceCode, string? flagActive, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.MstDistricts.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(provinceCode))
        {
            var pc = provinceCode.Trim();
            q = q.Where(x => x.ProvinceCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.DistrictCode, pat, "\\") || EF.Functions.Like(x.DistrictName, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ProvinceCode).ThenBy(x => x.DistrictCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<List<MstProvince>> GetProvincesAsync(string? flagActive = null)
    {
        var q = db.MstProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        return await q.OrderBy(x => x.ProvinceCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstProvince>> CreateProvinceAsync(MstProvince item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.ProvinceCode))
            return Fail<MstProvince>("ErridInBrand.Mst_Province_Create_InvalidProvinceCode", "Mã tỉnh/thành phố (ProvinceCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.ProvinceName))
            return Fail<MstProvince>("ErridInBrand.Mst_Province_Create_InvalidProvinceName", "Tên tỉnh/thành phố (ProvinceName) không được trống.", 400);

        var code = item.ProvinceCode.Trim();
        if (await db.MstProvinces.AnyAsync(x => x.ProvinceCode == code))
            return Fail<MstProvince>("ErridInBrand.Mst_Province_CheckDB_ProvinceExist", $"Tỉnh/TP '{code}' đã tồn tại.", 409);

        item.ProvinceCode = code;
        item.ProvinceName = item.ProvinceName.Trim();
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.MstProvinces.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstProvince>.Success(item);
    }

    public async Task<BizResult<MstProvince>> UpdateProvinceAsync(string provinceCode, ProvincePatch patch, string actor)
    {
        var code = provinceCode.Trim();
        var cur = await db.MstProvinces.FirstOrDefaultAsync(x => x.ProvinceCode == code);
        if (cur == null)
            return Fail<MstProvince>("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/TP '{code}'.", 404);

        if (patch.ProvinceName != null) cur.ProvinceName = patch.ProvinceName.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstProvince>.Success(cur);
    }

    public async Task<BizResult<MstDistrict>> CreateDistrictAsync(MstDistrict item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.DistrictCode))
            return Fail<MstDistrict>("ErridInBrand.Mst_District_Create_InvalidDistrictCode", "Mã quận/huyện (DistrictCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.DistrictName))
            return Fail<MstDistrict>("ErridInBrand.Mst_District_Create_InvalidDistrictName", "Tên quận/huyện (DistrictName) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.ProvinceCode))
            return Fail<MstDistrict>("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", "Cần chọn Mã tỉnh/thành phố (ProvinceCode).", 400);

        var pCode = item.ProvinceCode.Trim();
        if (!await db.MstProvinces.AnyAsync(p => p.ProvinceCode == pCode))
            return Fail<MstDistrict>("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/TP '{pCode}'.", 404);

        var dCode = item.DistrictCode.Trim();
        if (await db.MstDistricts.AnyAsync(x => x.DistrictCode == dCode))
            return Fail<MstDistrict>("ErridInBrand.Mst_District_CheckDB_DistrictExist", $"Quận/huyện '{dCode}' đã tồn tại.", 409);

        item.DistrictCode = dCode;
        item.ProvinceCode = pCode;
        item.DistrictName = item.DistrictName.Trim();
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.MstDistricts.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstDistrict>.Success(item);
    }

    public async Task<BizResult<MstDistrict>> UpdateDistrictAsync(string districtCode, DistrictPatch patch, string actor)
    {
        var code = districtCode.Trim();
        var cur = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == code);
        if (cur == null)
            return Fail<MstDistrict>("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy quận/huyện '{code}'.", 404);

        if (patch.ProvinceCode != null)
        {
            var pc = patch.ProvinceCode.Trim();
            if (!await db.MstProvinces.AnyAsync(p => p.ProvinceCode == pc))
                return Fail<MstDistrict>("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/TP '{pc}'.", 404);
            cur.ProvinceCode = pc;
        }
        if (patch.DistrictName != null) cur.DistrictName = patch.DistrictName.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstDistrict>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteDistrictAsync(string districtCode)
    {
        var code = districtCode.Trim();
        var cur = await db.MstDistricts.FirstOrDefaultAsync(x => x.DistrictCode == code);
        if (cur == null)
            return Fail<bool>("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy quận/huyện '{code}'.", 404);
        db.MstDistricts.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 12. AdminBase/LoadMst_GovTaxIDInSolution ─────────────────────────────
    public async Task<(List<MstGovTaxID> Items, int Total)> SearchGovTaxIdInSolutionAsync(
        string? districtCode, string? provinceCode, string? flagActive, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.MstGovTaxIDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(districtCode))
        {
            var dc = districtCode.Trim();
            q = q.Where(x => x.DistrictCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(provinceCode))
        {
            var pc = provinceCode.Trim();
            q = q.Where(x => x.ProvinceCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.GovTaxID, pat, "\\") || EF.Functions.Like(x.GovTaxName, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.GovTaxID).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }
}
