using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 12 (6/8): Reports/RptInv_InventoryBalance ──
    Task<List<RptInvBalanceUIResult>> SearchRptInvInventoryBalanceAsync(
        string[]? invCodes, string? productCode, string? productGrpCode, string? reportDateUtc);

    // ── Wave 12 (7/8): Reports/RptInv_VerifiedIDInOut_ByPeriod ──
    Task<BizResult<RptInvVerifiedIDInOutByPeriod>> CreateVerifiedIdInOutByPeriodAsync(
        RptInvVerifiedIDInOutByPeriod input, string actor = "api");
    Task<BizResult<RptInvVerifiedIDInOutByPeriod>> UpdateVerifiedIdInOutByPeriodAsync(
        int id, VerifiedIdInOutByPeriodPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteVerifiedIdInOutByPeriodAsync(int id);

    // ── Wave 12 (8/8): Reports/Show_PopupTonKhoLot ──
    Task<BizResult<DvpInvStampGeneralBalance>> CreateStampGeneralBalanceAsync(
        DvpInvStampGeneralBalance input, string actor = "api");
    Task<BizResult<DvpInvStampGeneralBalance>> UpdateStampGeneralBalanceAsync(
        int id, StampGeneralBalancePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteStampGeneralBalanceAsync(int id);

    // ── Wave 12 (4/8): InvF_InventoryIn/Scripts ──
    Task<BizResult<InvFInventoryIn>> UpdateInvInInfoJsonAsync(
        int id, InvInScriptsPatch patch, string actor = "api");
    Task<BizResult<InvFInventoryIn>> TransitionInvInStatusAsync(
        int id, string targetStatus, string? remark, string actor = "api");

    // ── Wave 12 (5/8): Ord_OrderTemp/ShowPopupDetailTemp ──
    Task<BizResult<TempPrintTemp>> UpdateTempPrintDetailPopupAsync(
        int id, TempPrintDetailPopupPatch patch, string actor = "api");

    // ── Wave 12 (1/8, 2/8, 3/8): Import Scripts Validation Helpers ──
    BizResult<ImportValidateSummary> ValidateImportErrorBatch(ImportErrorValidateReq req);
    BizResult<ImportValidateSummary> ValidateMappingInfoBatch(MappingInfoValidateReq req);
    BizResult<UploadFileCheckResult> CheckUploadFileSpec(string? fileName, long fileSizeBytes);
}

// ── DTOs & Partial Patches Wave 12 (null = giữ nguyên, chống wipe cột khi partial PUT) ──

public class RptInvBalanceChildResult
{
    public string ProductCode { get; set; } = "";
    public string ProductCodeUser { get; set; } = "";
    public string ProductCodeBase { get; set; } = "";
    public string ProductCodeRoot { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string UnitCode { get; set; } = "CAI";
    public string FlagLot { get; set; } = "0";
    public string FlagSerial { get; set; } = "0";
    public decimal ValConvert { get; set; } = 1;
    public decimal QtyTotalOK { get; set; }
    public decimal QtyAvailOK { get; set; }
    public decimal QtyBlockOK { get; set; }
    public string ListInvCode { get; set; } = "";
}

public class RptInvBalanceUIResult
{
    public string OrgID { get; set; } = "ORG001";
    public string ProductCode { get; set; } = "";
    public string ProductCodeUser { get; set; } = "";
    public string ProductCodeBase { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string UnitCode { get; set; } = "CAI";
    public string FlagLot { get; set; } = "0";
    public string FlagSerial { get; set; } = "0";
    public decimal ValConvert { get; set; } = 1;
    public decimal QtyTotalOK { get; set; }
    public decimal QtyAvailOK { get; set; }
    public decimal QtyBlockOK { get; set; }
    public decimal ValMixBase { get; set; }
    public string ListInvCode { get; set; } = "";
    public bool FlagShowPopup { get; set; }
    public List<RptInvBalanceChildResult> Children { get; set; } = [];
}

public class VerifiedIdInOutByPeriodPatch
{
    public string? Factory { get; set; }
    public string? CreateDTime { get; set; }
    public string? CustomerName { get; set; }
    public string? AreaName { get; set; }
    public string? ProductName { get; set; }
    public decimal? QtyInit { get; set; }
    public decimal? QtyVerified { get; set; }
    public string? UnitCode { get; set; }
}

public class StampGeneralBalancePatch
{
    public decimal? QtyID { get; set; }
    public string? mp_UnitCode { get; set; }
    public decimal? mp_ValConvert { get; set; }
    public string? mii_InvName { get; set; }
    public string? mp_FlagSerial { get; set; }
}

public class InvInScriptsPatch
{
    public string? IF_InvInNo_User { get; set; }
    public string? AreaCode { get; set; }
    public string? InvCodeIn { get; set; }
    public string? Remark { get; set; }
    public string? InfoJson { get; set; }
}

public class TempPrintDetailPopupPatch
{
    public string? PrintTempName { get; set; }
    public string? PrintTempCodeUser { get; set; }
    public string? NNTName { get; set; }
    public string? Remark { get; set; }
    public string? StampMaterial { get; set; }
    public string? StampType { get; set; }
    public string? FlagPIN { get; set; }
    public string? FlagActive { get; set; }
    public string? PrintTempParent { get; set; }
    public string? LQRefNo { get; set; }
    public string? LQRefNoSys { get; set; }
}

public class ImportErrorValidateReq
{
    public string? IF_SUIENo { get; set; }
    public string? ImportDTime { get; set; }
    public int Qty { get; set; }
    public string? Remark { get; set; }
    public string? FileName { get; set; }
    public List<string> Lines { get; set; } = [];
}

public class MappingInfoValidateReq
{
    public string? IF_SUINo { get; set; }
    public string? ImportDTime { get; set; }
    public string? Remark { get; set; }
    public string? FileName { get; set; }
    public int IdNoPrefixLen { get; set; } = 12;
    public List<string> Lines { get; set; } = [];
}

public record ImportValidateSummary(bool Valid, string BatchNo, int LineCount, List<string> ParsedPrefixes);
public record UploadFileCheckResult(bool Valid, string FileName, string Extension, long FileSizeBytes);

public partial class InBrandBizService
{
    private static string EscapeLike(string raw)
        => raw.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    // ── 6/8: Reports/RptInv_InventoryBalance (multi-invCode + ValConvert + child SKUs) ──
    public async Task<List<RptInvBalanceUIResult>> SearchRptInvInventoryBalanceAsync(
        string[]? invCodes, string? productCode, string? productGrpCode, string? reportDateUtc)
    {
        var invSet = (invCodes ?? [])
            .SelectMany(x => (x ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var q = db.InvInventoryBalances.AsNoTracking().AsQueryable();
        if (invSet.Count > 0)
            q = q.Where(x => invSet.Contains(x.InvCode));

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.ProductCode == pc || x.mp_ProductCodeBase == pc || x.mp_ProductCodeUser == pc);
        }

        var balances = await q.AsNoTracking().ToListAsync();
        var products = await db.Products.AsNoTracking().ToListAsync();

        if (!string.IsNullOrWhiteSpace(productGrpCode))
        {
            var grp = productGrpCode.Trim();
            var matchingProductCodes = products
                .Where(p => string.Equals(p.ProductGrpCode, grp, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.ProductCode ?? p.Code)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            balances = balances.Where(b => matchingProductCodes.Contains(b.ProductCode)).ToList();
        }

        var todayStr = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var flagShowPopup = string.IsNullOrWhiteSpace(reportDateUtc) || reportDateUtc.Trim() == todayStr;

        var results = new List<RptInvBalanceUIResult>();
        foreach (var g in balances.GroupBy(b => b.ProductCode))
        {
            var first = g.First();
            var prd = products.FirstOrDefault(p => p.ProductCode == first.ProductCode || p.Code == first.ProductCode);
            var unitCode = first.mp_UnitCode ?? prd?.UnitCode ?? "CAI";
            var valConvert = first.mp_ValConvert > 0 ? first.mp_ValConvert : (prd?.ValConvert > 0 ? prd.ValConvert : 1m);

            // Tính tổng bằng C# (tránh SumAsync decimal trên SQLite)
            var qtyTotal = g.Sum(x => x.QtyTotalOK);
            var qtyAvail = g.Sum(x => x.QtyAvailOK);
            var qtyBlock = g.Sum(x => x.QtyBlockOK);

            // V21 ReportsController.cs:2619-2625: nếu đơn vị không phải "đơn vị" thì nhân hệ số ValConvert
            if (!string.IsNullOrWhiteSpace(unitCode) && !unitCode.Equals("đơn vị", StringComparison.OrdinalIgnoreCase))
            {
                qtyTotal *= valConvert;
                qtyAvail *= valConvert;
                qtyBlock *= valConvert;
            }

            var baseCode = first.mp_ProductCodeBase ?? prd?.ProductCodeBase ?? first.ProductCode;
            var listInvCode = string.Join(",", g.Select(x => x.InvCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct());

            var children = products
                .Where(p => !string.IsNullOrWhiteSpace(p.ProductCodeBase)
                         && string.Equals(p.ProductCodeBase, baseCode, StringComparison.OrdinalIgnoreCase)
                         && !string.Equals(p.ProductCode ?? p.Code, first.ProductCode, StringComparison.OrdinalIgnoreCase))
                .Select(child => new RptInvBalanceChildResult
                {
                    ProductCode = child.ProductCode ?? child.Code,
                    ProductCodeUser = child.ProductCodeUser ?? child.Code,
                    ProductCodeBase = child.ProductCodeBase ?? baseCode,
                    ProductCodeRoot = child.ProductCodeRoot ?? "",
                    ProductName = child.ProductName ?? child.Name,
                    UnitCode = child.UnitCode ?? "CAI",
                    FlagLot = child.FlagLot ?? "0",
                    FlagSerial = child.FlagSerial ?? "0",
                    ValConvert = child.ValConvert > 0 ? child.ValConvert : 1m,
                    QtyTotalOK = qtyTotal,
                    QtyAvailOK = qtyAvail,
                    QtyBlockOK = qtyBlock,
                    ListInvCode = listInvCode
                })
                .ToList();

            results.Add(new RptInvBalanceUIResult
            {
                OrgID = first.OrgID ?? "ORG001",
                ProductCode = first.ProductCode,
                ProductCodeUser = first.mp_ProductCodeUser ?? prd?.ProductCodeUser ?? prd?.Code ?? first.ProductCode,
                ProductCodeBase = baseCode,
                ProductName = first.mp_ProductName ?? prd?.ProductName ?? prd?.Name ?? "",
                UnitCode = unitCode,
                FlagLot = first.mp_FlagLot ?? prd?.FlagLot ?? "0",
                FlagSerial = first.mp_FlagSerial ?? prd?.FlagSerial ?? "0",
                ValConvert = valConvert,
                QtyTotalOK = qtyTotal,
                QtyAvailOK = qtyAvail,
                QtyBlockOK = qtyBlock,
                ValMixBase = first.ValMixBase,
                ListInvCode = listInvCode,
                FlagShowPopup = flagShowPopup,
                Children = children
            });
        }

        return results.OrderBy(r => r.ProductCodeUser).ToList();
    }

    // ── 7/8: Reports/RptInv_VerifiedIDInOut_ByPeriod ──
    public async Task<BizResult<RptInvVerifiedIDInOutByPeriod>> CreateVerifiedIdInOutByPeriodAsync(
        RptInvVerifiedIDInOutByPeriod input, string actor = "api")
    {
        var refNo = (input.RefNoSys ?? "").Trim();
        var prdName = (input.ProductName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(refNo) || string.IsNullOrWhiteSpace(prdName))
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad(
                "ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod",
                "Số phiếu xuất (RefNoSys) và Tên sản phẩm (ProductName) không được trống.");

        if (input.QtyInit < 0 || input.QtyVerified < 0)
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad(
                "ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod",
                "Số lượng dự kiến và thực tế không được âm.");

        var unit = string.IsNullOrWhiteSpace(input.UnitCode) ? "BOX" : input.UnitCode.Trim().ToUpperInvariant();
        if (unit is not ("BOX" or "DONVI"))
            unit = "BOX";

        input.RefNoSys = refNo;
        input.ProductName = prdName;
        input.Factory = string.IsNullOrWhiteSpace(input.Factory) ? "Xưởng Đóng Gói Số 1" : input.Factory.Trim();
        input.CustomerName = string.IsNullOrWhiteSpace(input.CustomerName) ? "Đại lý mặc định" : input.CustomerName.Trim();
        input.AreaName = string.IsNullOrWhiteSpace(input.AreaName) ? "Miền Bắc" : input.AreaName.Trim();
        input.CreateDTime = string.IsNullOrWhiteSpace(input.CreateDTime)
            ? DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            : input.CreateDTime.Trim();
        input.UnitCode = unit;
        input.QtyRemain = input.QtyInit - input.QtyVerified;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.LogLUDTimeUTC = NowUtc();
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;

        db.RptInvVerifiedIDInOutByPeriods.Add(input);
        await db.SaveChangesAsync();
        return BizResult<RptInvVerifiedIDInOutByPeriod>.Success(input);
    }

    public async Task<BizResult<RptInvVerifiedIDInOutByPeriod>> UpdateVerifiedIdInOutByPeriodAsync(
        int id, VerifiedIdInOutByPeriodPatch patch, string actor = "api")
    {
        var cur = await db.RptInvVerifiedIDInOutByPeriods.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Missing(
                "ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod",
                "Không tìm thấy dòng báo cáo tổng kết xuất kho.");

        if (patch.QtyInit.HasValue && patch.QtyInit.Value < 0)
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad(
                "ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", "SL dự kiến không được âm.");
        if (patch.QtyVerified.HasValue && patch.QtyVerified.Value < 0)
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad(
                "ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", "SL thực tế không được âm.");

        if (patch.Factory != null) cur.Factory = patch.Factory.Trim();
        if (patch.CreateDTime != null) cur.CreateDTime = patch.CreateDTime.Trim();
        if (patch.CustomerName != null) cur.CustomerName = patch.CustomerName.Trim();
        if (patch.AreaName != null) cur.AreaName = patch.AreaName.Trim();
        if (patch.ProductName != null) cur.ProductName = patch.ProductName.Trim();
        if (patch.UnitCode != null)
        {
            var u = patch.UnitCode.Trim().ToUpperInvariant();
            if (u is "BOX" or "DONVI") cur.UnitCode = u;
        }
        if (patch.QtyInit.HasValue) cur.QtyInit = patch.QtyInit.Value;
        if (patch.QtyVerified.HasValue) cur.QtyVerified = patch.QtyVerified.Value;
        cur.QtyRemain = cur.QtyInit - cur.QtyVerified;
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<RptInvVerifiedIDInOutByPeriod>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteVerifiedIdInOutByPeriodAsync(int id)
    {
        var cur = await db.RptInvVerifiedIDInOutByPeriods.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<bool>.Missing("ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", "Không tìm thấy dòng báo cáo.");
        db.RptInvVerifiedIDInOutByPeriods.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 8/8: Reports/Show_PopupTonKhoLot (DVP_Inv_StampGeneralBalance — 22 cột) ──
    public async Task<BizResult<DvpInvStampGeneralBalance>> CreateStampGeneralBalanceAsync(
        DvpInvStampGeneralBalance input, string actor = "api")
    {
        var prdCode = (input.ProductCode ?? "").Trim();
        var invCode = (input.InvCode ?? "").Trim();
        var invLocal = (input.InvLocalCode ?? invCode).Trim();
        var lotNo = (input.LotNo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(prdCode) || string.IsNullOrWhiteSpace(invCode) || string.IsNullOrWhiteSpace(lotNo))
            return BizResult<DvpInvStampGeneralBalance>.Bad(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot",
                "Mã hàng hóa (ProductCode), Mã kho (InvCode) và Số Lô (LotNo) không được trống.");

        if (input.QtyID < 0)
            return BizResult<DvpInvStampGeneralBalance>.Bad(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot",
                "Số lượng tồn kho theo lô (QtyID) không được âm.");

        if (await db.DvpInvStampGeneralBalances.AnyAsync(x =>
            x.ProductCode == prdCode && x.InvCode == invCode && x.InvLocalCode == invLocal && x.LotNo == lotNo))
        {
            return BizResult<DvpInvStampGeneralBalance>.Conflict(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot",
                $"Đã tồn tại tồn kho lô '{lotNo}' tại kho '{invCode}' / vị trí '{invLocal}'.");
        }

        var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prdCode || p.Code == prdCode);
        var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(i => i.InvCode == invCode);
        if (inv is null && !string.Equals(invCode, "KHO.TONG", StringComparison.OrdinalIgnoreCase)
            && !invCode.StartsWith("KHO.", StringComparison.OrdinalIgnoreCase))
        {
            return BizResult<DvpInvStampGeneralBalance>.Bad(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound",
                $"Kho '{invCode}' không tồn tại.");
        }

        input.ProductCode = prdCode;
        input.InvCode = invCode;
        input.InvLocalCode = invLocal;
        input.LotNo = lotNo;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.mp_ProductCode = input.mp_ProductCode ?? prd?.ProductCode ?? prdCode;
        input.mp_ProductName = input.mp_ProductName ?? prd?.ProductName ?? prd?.Name ?? prdCode;
        input.mp_ProductCodeBase = input.mp_ProductCodeBase ?? prd?.ProductCodeBase ?? prdCode;
        input.mp_ProductCodeUser = input.mp_ProductCodeUser ?? prd?.ProductCodeUser ?? prd?.Code ?? prdCode;
        input.mp_UnitCode = input.mp_UnitCode ?? prd?.UnitCode ?? "CAI";
        input.mp_ValConvert = input.mp_ValConvert > 0 ? input.mp_ValConvert : (prd?.ValConvert > 0 ? prd.ValConvert : 1m);
        input.mp_FlagSerial = NormFlag(input.mp_FlagSerial ?? prd?.FlagSerial, "0");
        input.mii_InvCode = input.mii_InvCode ?? inv?.InvCode ?? invCode;
        input.mii_InvName = input.mii_InvName ?? inv?.InvName ?? invCode;
        input.CreateDTime = string.IsNullOrWhiteSpace(input.CreateDTime) ? NowUtc() : input.CreateDTime;
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.LUDTime = NowUtc();
        input.LUBy = actor;
        input.LogLUDTime = NowUtc();
        input.LogLUBy = actor;

        db.DvpInvStampGeneralBalances.Add(input);
        await db.SaveChangesAsync();
        return BizResult<DvpInvStampGeneralBalance>.Success(input);
    }

    public async Task<BizResult<DvpInvStampGeneralBalance>> UpdateStampGeneralBalanceAsync(
        int id, StampGeneralBalancePatch patch, string actor = "api")
    {
        var cur = await db.DvpInvStampGeneralBalances.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<DvpInvStampGeneralBalance>.Missing(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Không tìm thấy dòng tồn kho lô.");

        if (patch.QtyID.HasValue && patch.QtyID.Value < 0)
            return BizResult<DvpInvStampGeneralBalance>.Bad(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Số lượng tồn kho lô không được âm.");
        if (patch.mp_ValConvert.HasValue && patch.mp_ValConvert.Value <= 0)
            return BizResult<DvpInvStampGeneralBalance>.Bad(
                "ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Hệ số quy đổi phải > 0.");

        if (patch.QtyID.HasValue) cur.QtyID = patch.QtyID.Value;
        if (patch.mp_UnitCode != null) cur.mp_UnitCode = patch.mp_UnitCode.Trim();
        if (patch.mp_ValConvert.HasValue) cur.mp_ValConvert = patch.mp_ValConvert.Value;
        if (patch.mii_InvName != null) cur.mii_InvName = patch.mii_InvName.Trim();
        if (patch.mp_FlagSerial != null) cur.mp_FlagSerial = NormFlag(patch.mp_FlagSerial, "0");
        cur.LUDTime = NowUtc();
        cur.LUBy = actor;
        cur.LogLUDTime = NowUtc();
        cur.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<DvpInvStampGeneralBalance>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteStampGeneralBalanceAsync(int id)
    {
        var cur = await db.DvpInvStampGeneralBalances.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<bool>.Missing("ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Không tìm thấy dòng tồn kho lô.");
        db.DvpInvStampGeneralBalances.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 4/8: InvF_InventoryIn/Scripts (DVP_InvF_InventoryIn InfoJson & Transition) ──
    public async Task<BizResult<InvFInventoryIn>> UpdateInvInInfoJsonAsync(
        int id, InvInScriptsPatch patch, string actor = "api")
    {
        var cur = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<InvFInventoryIn>.Missing(
                "ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound",
                "Không tìm thấy phiếu nhập kho.");

        if (patch.IF_InvInNo_User != null) cur.IF_InvInNo_User = patch.IF_InvInNo_User.Trim();
        if (patch.AreaCode != null) cur.AreaCode = patch.AreaCode.Trim();
        if (patch.InvCodeIn != null) cur.InvCodeIn = patch.InvCodeIn.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.InfoJson != null) cur.InfoJson = patch.InfoJson;
        cur.LUDTime = NowUtc();
        cur.LUDTimeUTC = NowUtc();
        cur.LUBy = actor;
        cur.LogLUDTime = NowUtc();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryIn>.Success(cur);
    }

    public async Task<BizResult<InvFInventoryIn>> TransitionInvInStatusAsync(
        int id, string targetStatus, string? remark, string actor = "api")
    {
        var status = (targetStatus ?? "").Trim().ToUpperInvariant();
        if (status is not ("APPROVE" or "CANCEL"))
            return BizResult<InvFInventoryIn>.Bad(
                "ErridInBrand.InvF_InventoryIn_CheckDB_StatusNotMatched",
                "Trạng thái đích phải là APPROVE hoặc CANCEL.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var cur = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
            if (cur is null)
                return BizResult<InvFInventoryIn>.Missing(
                    "ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound",
                    "Không tìm thấy phiếu nhập kho.");

            if (!string.Equals(cur.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
                return BizResult<InvFInventoryIn>.Conflict(
                    "ErridInBrand.InvF_InventoryIn_CheckDB_StatusNotMatched",
                    $"Phiếu '{cur.IF_InvInNo}' đang ở trạng thái '{cur.IF_InvInStatus}', chỉ cho phép chuyển từ PENDING.");

            var now = NowUtc();
            cur.IF_InvInStatus = status;
            if (!string.IsNullOrWhiteSpace(remark)) cur.Remark = remark.Trim();
            cur.LUDTime = now;
            cur.LUDTimeUTC = now;
            cur.LUBy = actor;
            cur.LogLUDTime = now;
            cur.LogLUDTimeUTC = now;
            cur.LogLUBy = actor;

            if (status == "APPROVE")
            {
                cur.ApprDTime = now;
                cur.ApprDTimeUTC = now;
                cur.ApprBy = actor;

                var dtls = await db.InventoryInDtls.Where(d => d.IF_InvInNo == cur.IF_InvInNo).ToListAsync();
                foreach (var d in dtls)
                {
                    d.IF_InvInStatusDtl = "APPROVE";
                    d.LogLUDTimeUTC = now;
                    d.LogLUBy = actor;
                }
            }
            else
            {
                cur.CancelDTime = now;
                cur.CancelBy = actor;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvFInventoryIn>.Success(cur);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 5/8: Ord_OrderTemp/ShowPopupDetailTemp (Temp_PrintTemp partial update) ──
    public async Task<BizResult<TempPrintTemp>> UpdateTempPrintDetailPopupAsync(
        int id, TempPrintDetailPopupPatch patch, string actor = "api")
    {
        var cur = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (cur is null)
            return BizResult<TempPrintTemp>.Missing(
                "ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound",
                "Không tìm thấy mẫu tem in.");

        if (patch.PrintTempName != null) cur.PrintTempName = patch.PrintTempName.Trim();
        if (patch.PrintTempCodeUser != null) cur.PrintTempCodeUser = patch.PrintTempCodeUser.Trim();
        if (patch.NNTName != null) cur.NNTName = patch.NNTName.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.StampMaterial != null) cur.StampMaterial = patch.StampMaterial.Trim();
        if (patch.StampType != null) cur.StampType = patch.StampType.Trim();
        if (patch.FlagPIN != null) cur.FlagPIN = NormFlag(patch.FlagPIN, "0");
        if (patch.FlagActive != null) cur.FlagActive = NormFlag(patch.FlagActive, "1");
        if (patch.PrintTempParent != null) cur.PrintTempParent = patch.PrintTempParent.Trim();
        if (patch.LQRefNo != null) cur.LQRefNo = patch.LQRefNo.Trim();
        if (patch.LQRefNoSys != null) cur.LQRefNoSys = patch.LQRefNoSys.Trim();
        cur.LUDTimeUTC = NowUtc();
        cur.LUBy = actor;
        cur.LastUsedDTimeUTC = NowUtc();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(cur);
    }

    // ── 1/8, 2/8, 3/8: Import Scripts Validation 1:1 (ImportController.cs + Scripts_*.cshtml) ──
    public BizResult<ImportValidateSummary> ValidateImportErrorBatch(ImportErrorValidateReq req)
    {
        var batchNo = (req.IF_SUIENo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(batchNo))
            return BizResult<ImportValidateSummary>.Bad(
                "ErridInBrand.Inv_StampUserImportErr_Save_InvalidIF_SUIENo",
                "Mã đợt sản xuất (IF_SUIENo) không được trống!");

        if (req.Qty <= 0)
            return BizResult<ImportValidateSummary>.Bad(
                "ErridInBrand.Inv_StampUserImportErr_Save_InvalidValue",
                "Số lượng phải > 0!");

        if (!string.IsNullOrWhiteSpace(req.FileName))
        {
            var chk = CheckUploadFileSpec(req.FileName, 1);
            if (!chk.Ok)
                return BizResult<ImportValidateSummary>.Bad(chk.ErrorCode!, chk.Error!);
        }

        var lines = (req.Lines ?? []).Select(x => (x ?? "").Trim()).ToList();
        if (lines.Count == 0 || lines.Any(string.IsNullOrWhiteSpace))
            return BizResult<ImportValidateSummary>.Bad(
                "ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblInvalid",
                "Nội dung tem không được trống!");

        var dup = lines.GroupBy(x => x, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1);
        if (dup != null)
            return BizResult<ImportValidateSummary>.Conflict(
                "ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblInvalid",
                $"Nội dung tem '{dup.Key}' bị lặp trong file excel!");

        var prefixes = lines.Select(x => x.Length >= 12 ? x[..12] : x).ToList();
        return BizResult<ImportValidateSummary>.Success(new ImportValidateSummary(true, batchNo, lines.Count, prefixes));
    }

    public BizResult<ImportValidateSummary> ValidateMappingInfoBatch(MappingInfoValidateReq req)
    {
        var batchNo = (req.IF_SUINo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(batchNo))
            return BizResult<ImportValidateSummary>.Bad(
                "ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblNotFound",
                "Mã đợt sản xuất (IF_SUINo) không được trống!");

        if (!string.IsNullOrWhiteSpace(req.FileName))
        {
            var chk = CheckUploadFileSpec(req.FileName, 1);
            if (!chk.Ok)
                return BizResult<ImportValidateSummary>.Bad(chk.ErrorCode!, chk.Error!);
        }

        var lines = (req.Lines ?? []).Select(x => (x ?? "").Trim()).ToList();
        if (lines.Count == 0 || lines.Any(string.IsNullOrWhiteSpace))
            return BizResult<ImportValidateSummary>.Bad(
                "ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblInvalid",
                "Nội dung tem không được trống!");

        var dup = lines.GroupBy(x => x, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1);
        if (dup != null)
            return BizResult<ImportValidateSummary>.Conflict(
                "ErridInBrand.Inv_StampUser_Add_StampUserIDNo_UserExist",
                $"Nội dung tem '{dup.Key}' bị lặp trong file excel!");

        var len = req.IdNoPrefixLen > 0 ? req.IdNoPrefixLen : 12;
        var prefixes = lines.Select(x => x.Length >= len ? x[..len] : x).ToList();
        return BizResult<ImportValidateSummary>.Success(new ImportValidateSummary(true, batchNo, lines.Count, prefixes));
    }

    public BizResult<UploadFileCheckResult> CheckUploadFileSpec(string? fileName, long fileSizeBytes)
    {
        var name = (fileName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<UploadFileCheckResult>.Bad(
                "ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblInvalid",
                "Nhập file cần Import.");

        var ext = Path.GetExtension(name).ToLowerInvariant();
        if (ext is not (".xlsx" or ".xls" or ".csv" or ".txt"))
            return BizResult<UploadFileCheckResult>.Bad(
                "ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblInvalid",
                "File Excel Import không hợp lệ! Chỉ hỗ trợ .xlsx, .xls, .csv, .txt.");

        if (fileSizeBytes <= 0)
            return BizResult<UploadFileCheckResult>.Bad(
                "ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblInvalid",
                "File upload rỗng.");

        return BizResult<UploadFileCheckResult>.Success(new UploadFileCheckResult(true, name, ext, fileSizeBytes));
    }
}
