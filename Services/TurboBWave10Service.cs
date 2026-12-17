using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 10 — Service & DTOs (13 màn hình 1:1)
// Toàn bộ mã lỗi tra trực tiếp từ Error*.cs trong 2019.6.InBrandCloud.
// ═════════════════════════════════════════════════════════════════════════════

public class OSPrdUnitPatch
{
    public string? NetworkID { get; set; }
    public string? UnitName { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class OSPrdVATRatePatch
{
    public string? NetworkID { get; set; }
    public decimal? VATRate { get; set; }
    public string? VATDesc { get; set; }
    public string? FlagActive { get; set; }
}

public class SpecCustomFieldSaveItem
{
    public string SpecCustomFieldCode { get; set; } = "";
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string SpecCustomFieldName { get; set; } = "";
    public string? DBPhysicalType { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class PrdIDCustomFieldSaveItem
{
    public string PrdCustomFieldCode { get; set; } = "";
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string PrdCustomFieldName { get; set; } = "";
    public string? DBPhysicalType { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class ProductCustomFieldSaveItem
{
    public string ProductCustomFieldCode { get; set; } = "";
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string ProductCustomFieldName { get; set; } = "";
    public string? DBPhysicalType { get; set; }
    public string? FlagActive { get; set; }
}

public class InvoiceCustomFieldBatchRequest
{
    public string OrgID { get; set; } = "ORG001";
    public string? NetworkID { get; set; } = "NET001";
    public List<InvoiceCustomFieldSaveItem>? MasterFields { get; set; }
    public List<InvoiceDtlCustomFieldSaveItem>? DetailFields { get; set; }
}

public class InvoiceCustomFieldSaveItem
{
    public string InvoiceCustomFieldCode { get; set; } = "";
    public string InvoiceCustomFieldName { get; set; } = "";
    public string? DBPhysicalType { get; set; }
    public string? FlagActive { get; set; }
}

public class InvoiceDtlCustomFieldSaveItem
{
    public string InvoiceDtlCustomFieldCode { get; set; } = "";
    public string InvoiceDtlCustomFieldName { get; set; } = "";
    public string? DBPhysicalType { get; set; }
    public string? FlagActive { get; set; }
}

public class InvoiceCustomFieldVm
{
    public string NetworkID { get; set; } = "NET001";
    public string OrgID { get; set; } = "ORG001";
    public List<MstNNT> NNTs { get; set; } = new();
    public List<InvoiceCustomField> MasterFields { get; set; } = new();
    public List<InvoiceDtlCustomField> DetailFields { get; set; } = new();
}

public class OrdOrderSRCreateRequest
{
    public string? OrderNo { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? OrderType { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerContactName { get; set; }
    public string? CustomerContactPhone { get; set; }
    public string? ct_MST { get; set; }
    public string? EstimatedDeliverDate { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? FlagInvoice { get; set; }
    public string? FlagContract { get; set; }
    public decimal TotalValPmt { get; set; }
    public string? Remark { get; set; }
    public List<OrdOrderSRDtlInput>? Details { get; set; }
}

public class OrdOrderSRDtlInput
{
    public string ProductCode { get; set; } = "";
    public string? ProductName { get; set; }
    public string? UnitCode { get; set; }
    public string? UnitName { get; set; }
    public decimal QtyOrd { get; set; }
    public decimal UPOrd { get; set; }
    public decimal UPDc { get; set; }
    public string? Remark { get; set; }
}

public class OrdOrderSRSummaryVm
{
    public List<OrdOrderSR> Orders { get; set; } = new();
    public int Total { get; set; }
    public decimal SumTotalOrder { get; set; }
    public decimal SumTotalPaid { get; set; }
    public decimal SumTotalRemain { get; set; }
}

public class W10PrintTempPatch
{
    public string? PrintTempName { get; set; }
    public string? PrintTempCodeUser { get; set; }
    public string? PrintTempDesc { get; set; }
    public string? PrintTempType { get; set; }
    public string? StampMaterial { get; set; }
    public string? TempType { get; set; }
    public string? LQRefNo { get; set; }
    public decimal? t_mpf_UPSell { get; set; }
    public string? FlagPIN { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public class ExchangePointCreateRequest
{
    public string? ExchangeNo { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string PhoneNumber { get; set; } = "";
    public string? UserID { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? Remark { get; set; }
    public List<ExchangePointProductInput> Products { get; set; } = new();
}

public class ExchangePointProductInput
{
    public string ProductCode { get; set; } = "";
    public decimal Qty { get; set; }
}

public class ExchangePointVm
{
    public string ExchangeNo { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public decimal TotalPoint { get; set; }
    public decimal TotalPointUsed { get; set; }
    public decimal TotalPointExpired { get; set; }
    public decimal TotalPointAvail { get; set; }
    public List<RptSvNDStorePoint> StorePoints { get; set; } = new();
    public List<RptSvNDPlcExchangePolicyDtl> PolicyGifts { get; set; } = new();
    public List<RptSvNDExchangePoint> History { get; set; } = new();
}

public class StorePointVm
{
    public string PhoneNumber { get; set; } = "";
    public string ProgramNo { get; set; } = "";
    public decimal SumTotalValPoint { get; set; }
    public decimal SumTotalValPointUsed { get; set; }
    public decimal SumTotalValPointExpired { get; set; }
    public decimal SumTotalValPointAvail { get; set; }
    public List<RptSvNDStorePoint> Items { get; set; } = new();
    public List<RptSvNDStorePointDtl> Details { get; set; } = new();
    public int Total { get; set; }
}

public interface ITurboBWave10Service
{
    // 1. OS_PrdCenter_Mst_Unit
    Task<(List<OSPrdCenterMstUnit> Items, int Total)> SearchUnitsAsync(string? unitCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstUnit>> CreateUnitAsync(OSPrdCenterMstUnit item, string actor);
    Task<BizResult<OSPrdCenterMstUnit>> UpdateUnitAsync(string unitCode, OSPrdUnitPatch patch, string actor);
    Task<BizResult<bool>> DeleteUnitAsync(string unitCode);

    // 2. OS_PrdCenter_Mst_VATRate
    Task<(List<OSPrdCenterMstVATRate> Items, int Total)> SearchVATRatesAsync(string? vatRateCode, string? keyword, string? flagActive, int page, int pageSize);
    Task<BizResult<OSPrdCenterMstVATRate>> CreateVATRateAsync(OSPrdCenterMstVATRate item, string actor);
    Task<BizResult<OSPrdCenterMstVATRate>> UpdateVATRateAsync(string vatRateCode, OSPrdVATRatePatch patch, string actor);
    Task<BizResult<bool>> DeleteVATRateAsync(string vatRateCode);

    // 3. OS_PrdCenter_Mst_SpecCustomField
    Task<List<OSPrdCenterMstSpecCustomField>> ListSpecCustomFieldsAsync(string? flagActive);
    Task<BizResult<List<OSPrdCenterMstSpecCustomField>>> SaveSpecCustomFieldsAsync(List<SpecCustomFieldSaveItem> items, string actor);
    Task<BizResult<OSPrdCenterMstSpecCustomField>> UpdateSpecCustomFieldAsync(string code, SpecCustomFieldSaveItem patch, string actor);

    // 4. OS_PrdCenter_Prd_ProductID
    Task<(List<OSPrdCenterPrdProductID> Items, int Total)> SearchOSProductIdsAsync(
        string? orgId, string? productId, string? specCode, string? specName, string? buyer, string? brand, string? modelCode, int page, int pageSize);
    Task<BizResult<OSPrdCenterPrdProductID>> CreateOSProductIdAsync(OSPrdCenterPrdProductID item, string actor);
    Task<BizResult<OSPrdCenterPrdProductID>> UpdateOSProductIdAsync(string productId, ProductIdPatch patch, string actor);
    Task<BizResult<bool>> DeleteOSProductIdAsync(string productId);

    // 5. OS_PrdCenter_PrdPrdIDCustomField
    Task<List<OSPrdCenterPrdPrdIDCustomField>> ListPrdIDCustomFieldsAsync(string? flagActive);
    Task<BizResult<List<OSPrdCenterPrdPrdIDCustomField>>> SavePrdIDCustomFieldsAsync(List<PrdIDCustomFieldSaveItem> items, string actor);
    Task<BizResult<OSPrdCenterPrdPrdIDCustomField>> UpdatePrdIDCustomFieldAsync(string code, PrdIDCustomFieldSaveItem patch, string actor);

    // 6. Product_CustomField
    Task<List<ProductCustomField>> ListProductCustomFieldsAsync(string? flagActive);
    Task<BizResult<List<ProductCustomField>>> SaveProductCustomFieldsAsync(List<ProductCustomFieldSaveItem> items, string actor);

    // 7. Invoice_CustomField
    Task<InvoiceCustomFieldVm> GetInvoiceCustomFieldsAsync(string? networkId, string? orgId);
    Task<BizResult<InvoiceCustomFieldVm>> SaveInvoiceCustomFieldsAsync(InvoiceCustomFieldBatchRequest req, string actor);

    // 8. Notification/Index
    Task<(List<InosNotification> Items, int Total, int UnreadCount)> SearchNotificationsAsync(string? status, string? keyword, int page, int pageSize);
    Task<BizResult<InosNotification>> CreateNotificationAsync(InosNotification item, string actor);
    Task<BizResult<InosNotification>> MarkNotificationReadAsync(string notifyCode, string actor);
    Task<BizResult<int>> MarkAllNotificationsReadAsync(string actor);

    // 9. Ord_OrderTemp/Index
    Task<OrdOrderSRSummaryVm> SearchOrderSRsAsync(string? orderNo, string? printTempCode, string? orderStatus, string? fromDate, string? toDate, int page, int pageSize);
    Task<(OrdOrderSR? Order, List<OrdOrderSRDtl> Details)> GetOrderSRAsync(string orderNo);
    Task<BizResult<(OrdOrderSR Order, List<OrdOrderSRDtl> Details)>> CreateOrderSRAsync(OrdOrderSRCreateRequest req, string actor);
    Task<BizResult<OrdOrderSR>> ChangeOrderSRStatusAsync(string orderNo, string targetStatus, string actor);
    Task<BizResult<int>> DeleteOrderSRsAsync(IEnumerable<string> orderNos);

    // 10. Temp_PrintTemp/Index
    Task<(List<TempPrintTemp> Items, int Total)> SearchPrintTempsIndexAsync(
        string? printTempCode, string? fromDate, string? toDate, string? stampMaterial, string? printTempType, string? productCode, string? flagActive, int page, int pageSize);
    Task<BizResult<TempPrintTemp>> CreatePrintTempAsync(TempPrintTemp input, string actor);
    Task<BizResult<TempPrintTemp>> UpdatePrintTempAsync(string printTempCode, W10PrintTempPatch patch, string actor);
    Task<BizResult<TempPrintTemp>> ChangePrintTempStatusAsync(string printTempCode, string targetStatus, string actor);

    // 11. RenderPdfToImage/Index
    Task<List<RenderPdfJob>> ListRenderPdfJobsAsync();
    Task<BizResult<RenderPdfJob>> RecordRenderPdfJobAsync(RenderPdfJob req, string actor);

    // 12. RptSvND_ExchangePoint/Index
    Task<ExchangePointVm> GetExchangePointViewAsync(string? phoneNumber);
    Task<BizResult<RptSvNDExchangePoint>> SaveExchangePointAsync(ExchangePointCreateRequest req, string actor);

    // 13. RptSvND_StorePoint/Index
    Task<StorePointVm> SearchStorePointsIndexAsync(string? phoneNumber, string? programNo, int page, int pageSize);
}

public class TurboBWave10Service(AppDbContext db, ITurboBWave7Service w7) : ITurboBWave10Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);
    private async Task<BizResult<T>> FailTxAsync<T>(Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction tx, string code, string msg, int status = 400)
    {
        await tx.RollbackAsync();
        db.ChangeTracker.Clear();
        return Fail<T>(code, msg, status);
    }

    // ── 1. OS_PrdCenter_Mst_Unit ─────────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstUnit> Items, int Total)> SearchUnitsAsync(
        string? unitCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstUnits.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var uc = unitCode.Trim();
            q = q.Where(x => x.UnitCode == uc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.UnitName, pat, "\\")
                || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UnitCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstUnit>> CreateUnitAsync(OSPrdCenterMstUnit item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.UnitCode))
            return Fail<OSPrdCenterMstUnit>("ErridInBrand.OS_PrdCenter_Mst_Unit_Create", "Mã đơn vị (UnitCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.UnitName))
            return Fail<OSPrdCenterMstUnit>("ErridInBrand.OS_PrdCenter_Mst_Unit_Create", "Tên đơn vị (UnitName) không được trống.", 400);

        item.UnitCode = item.UnitCode.Trim();
        item.UnitName = item.UnitName.Trim();
        if (await db.OSPrdCenterMstUnits.AnyAsync(x => x.UnitCode == item.UnitCode))
            return Fail<OSPrdCenterMstUnit>("ErridInBrand.OS_PrdCenter_Mst_Unit_Create", $"Đơn vị '{item.UnitCode}' đã tồn tại.", 409);

        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstUnits.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstUnit>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstUnit>> UpdateUnitAsync(string unitCode, OSPrdUnitPatch patch, string actor)
    {
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstUnits.FirstOrDefaultAsync(x => x.UnitCode == uc);
        if (cur == null)
            return Fail<OSPrdCenterMstUnit>("ErridInBrand.OS_PrdCenter_Mst_Unit_Update", $"Không tìm thấy đơn vị '{uc}'.", 404);

        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.UnitName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.UnitName))
                return Fail<OSPrdCenterMstUnit>("ErridInBrand.OS_PrdCenter_Mst_Unit_Update", "Tên đơn vị không được trống.", 400);
            cur.UnitName = patch.UnitName.Trim();
        }
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstUnit>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteUnitAsync(string unitCode)
    {
        var uc = unitCode.Trim();
        var cur = await db.OSPrdCenterMstUnits.FirstOrDefaultAsync(x => x.UnitCode == uc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_Unit_Delete", $"Không tìm thấy đơn vị '{uc}'.", 404);
        db.OSPrdCenterMstUnits.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 2. OS_PrdCenter_Mst_VATRate ──────────────────────────────────────────
    public async Task<(List<OSPrdCenterMstVATRate> Items, int Total)> SearchVATRatesAsync(
        string? vatRateCode, string? keyword, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterMstVATRates.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(vatRateCode))
        {
            var vc = vatRateCode.Trim();
            q = q.Where(x => x.VATRateCode == vc);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.VATDesc, pat, "\\") || EF.Functions.Like(x.VATRateCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.VATRateCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<OSPrdCenterMstVATRate>> CreateVATRateAsync(OSPrdCenterMstVATRate item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.VATRateCode))
            return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", "Mã thuế suất (VATRateCode) không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.VATDesc))
            return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", "Mô tả thuế suất (VATDesc) không được trống.", 400);
        if (item.VATRate < 0 || item.VATRate > 100)
            return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", "Thuế suất VAT phải nằm trong khoảng 0..100.", 400);

        item.VATRateCode = item.VATRateCode.Trim();
        item.VATDesc = item.VATDesc.Trim();
        if (await db.OSPrdCenterMstVATRates.AnyAsync(x => x.VATRateCode == item.VATRateCode))
            return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", $"Mã thuế suất '{item.VATRateCode}' đã tồn tại.", 409);

        item.NetworkID ??= "NET001";
        item.FlagActive = string.IsNullOrWhiteSpace(item.FlagActive) ? "1" : item.FlagActive.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.OSPrdCenterMstVATRates.Add(item);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstVATRate>.Success(item);
    }

    public async Task<BizResult<OSPrdCenterMstVATRate>> UpdateVATRateAsync(string vatRateCode, OSPrdVATRatePatch patch, string actor)
    {
        var vc = vatRateCode.Trim();
        var cur = await db.OSPrdCenterMstVATRates.FirstOrDefaultAsync(x => x.VATRateCode == vc);
        if (cur == null)
            return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Update", $"Không tìm thấy thuế suất '{vc}'.", 404);

        if (patch.VATRate.HasValue)
        {
            if (patch.VATRate.Value < 0 || patch.VATRate.Value > 100)
                return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Update", "Thuế suất VAT phải nằm trong khoảng 0..100.", 400);
            cur.VATRate = patch.VATRate.Value;
        }
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (patch.VATDesc != null)
        {
            if (string.IsNullOrWhiteSpace(patch.VATDesc))
                return Fail<OSPrdCenterMstVATRate>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Update", "Mô tả thuế suất không được trống.", 400);
            cur.VATDesc = patch.VATDesc.Trim();
        }
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstVATRate>.Success(cur);
    }

    public async Task<BizResult<bool>> DeleteVATRateAsync(string vatRateCode)
    {
        var vc = vatRateCode.Trim();
        var cur = await db.OSPrdCenterMstVATRates.FirstOrDefaultAsync(x => x.VATRateCode == vc);
        if (cur == null)
            return Fail<bool>("ErridInBrand.OS_PrdCenter_Mst_VATRate_Delete", $"Không tìm thấy thuế suất '{vc}'.", 404);
        db.OSPrdCenterMstVATRates.Remove(cur);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3. OS_PrdCenter_Mst_SpecCustomField ──────────────────────────────────
    public async Task<List<OSPrdCenterMstSpecCustomField>> ListSpecCustomFieldsAsync(string? flagActive)
    {
        var q = db.OSPrdCenterMstSpecCustomFields.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        return await q.OrderBy(x => x.SpecCustomFieldCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<List<OSPrdCenterMstSpecCustomField>>> SaveSpecCustomFieldsAsync(List<SpecCustomFieldSaveItem> items, string actor)
    {
        if (items == null || items.Count == 0)
            return Fail<List<OSPrdCenterMstSpecCustomField>>("ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", "Danh sách trường tùy chỉnh Spec không được trống.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            foreach (var dto in items)
            {
                if (string.IsNullOrWhiteSpace(dto.SpecCustomFieldCode))
                    return await FailTxAsync<List<OSPrdCenterMstSpecCustomField>>(tx, "ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", "Mã trường SpecCustomFieldCode không được trống.", 400);

                var code = dto.SpecCustomFieldCode.Trim();
                var flag = string.IsNullOrWhiteSpace(dto.FlagActive) ? "0" : dto.FlagActive.Trim();
                if (flag == "1" && string.IsNullOrWhiteSpace(dto.SpecCustomFieldName))
                    return await FailTxAsync<List<OSPrdCenterMstSpecCustomField>>(tx, "ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", $"Trường '{code}' đang bật kích hoạt nên tên không được trống.", 400);

                var cur = await db.OSPrdCenterMstSpecCustomFields.FirstOrDefaultAsync(x => x.SpecCustomFieldCode == code);
                if (cur == null)
                {
                    db.OSPrdCenterMstSpecCustomFields.Add(new OSPrdCenterMstSpecCustomField
                    {
                        SpecCustomFieldCode = code,
                        OrgID = string.IsNullOrWhiteSpace(dto.OrgID) ? "ORG001" : dto.OrgID.Trim(),
                        NetworkID = string.IsNullOrWhiteSpace(dto.NetworkID) ? "NET001" : dto.NetworkID.Trim(),
                        SpecCustomFieldName = (dto.SpecCustomFieldName ?? code).Trim(),
                        DBPhysicalType = string.IsNullOrWhiteSpace(dto.DBPhysicalType) ? "TEXT" : dto.DBPhysicalType.Trim().ToUpperInvariant(),
                        Remark = dto.Remark?.Trim(),
                        FlagActive = flag,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
                else
                {
                    if (dto.OrgID != null) cur.OrgID = dto.OrgID.Trim();
                    if (dto.NetworkID != null) cur.NetworkID = dto.NetworkID.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.SpecCustomFieldName)) cur.SpecCustomFieldName = dto.SpecCustomFieldName.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.DBPhysicalType)) cur.DBPhysicalType = dto.DBPhysicalType.Trim().ToUpperInvariant();
                    if (dto.Remark != null) cur.Remark = dto.Remark.Trim();
                    if (dto.FlagActive != null) cur.FlagActive = flag;
                    cur.LogLUDTimeUTC = now;
                    cur.LogLUBy = actor;
                }
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<OSPrdCenterMstSpecCustomField>>.Success(await ListSpecCustomFieldsAsync(null));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<List<OSPrdCenterMstSpecCustomField>>("ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", ex.Message, 400);
        }
    }

    public async Task<BizResult<OSPrdCenterMstSpecCustomField>> UpdateSpecCustomFieldAsync(string code, SpecCustomFieldSaveItem patch, string actor)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterMstSpecCustomFields.FirstOrDefaultAsync(x => x.SpecCustomFieldCode == c);
        if (cur == null)
            return Fail<OSPrdCenterMstSpecCustomField>("ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", $"Không tìm thấy trường Spec '{c}'.", 404);

        if (patch.OrgID != null) cur.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (!string.IsNullOrWhiteSpace(patch.SpecCustomFieldName)) cur.SpecCustomFieldName = patch.SpecCustomFieldName.Trim();
        if (!string.IsNullOrWhiteSpace(patch.DBPhysicalType)) cur.DBPhysicalType = patch.DBPhysicalType.Trim().ToUpperInvariant();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpecCustomField>.Success(cur);
    }

    // ── 4. OS_PrdCenter_Prd_ProductID ────────────────────────────────────────
    public async Task<(List<OSPrdCenterPrdProductID> Items, int Total)> SearchOSProductIdsAsync(
        string? orgId, string? productId, string? specCode, string? specName, string? buyer, string? brand, string? modelCode, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OSPrdCenterPrdProductIDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(orgId))
        {
            var o = orgId.Trim();
            q = q.Where(x => x.OrgID == o);
        }
        if (!string.IsNullOrWhiteSpace(productId))
        {
            var pat = $"%{EscapeLike(productId.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.ProductID, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(specCode))
        {
            var pat = $"%{EscapeLike(specCode.Trim())}%";
            q = q.Where(x => x.SpecCode != null && EF.Functions.Like(x.SpecCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(specName))
        {
            var pat = $"%{EscapeLike(specName.Trim())}%";
            q = q.Where(x => x.ms_SpecName != null && EF.Functions.Like(x.ms_SpecName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(buyer))
        {
            var pat = $"%{EscapeLike(buyer.Trim())}%";
            q = q.Where(x => x.Buyer != null && EF.Functions.Like(x.Buyer, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(brand))
        {
            var pat = $"%{EscapeLike(brand.Trim())}%";
            q = q.Where(x => (x.mb_BrandCode != null && EF.Functions.Like(x.mb_BrandCode, pat, "\\"))
                || (x.mb_BrandName != null && EF.Functions.Like(x.mb_BrandName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(modelCode))
        {
            var pat = $"%{EscapeLike(modelCode.Trim())}%";
            q = q.Where(x => x.mm_ModelCode != null && EF.Functions.Like(x.mm_ModelCode, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public Task<BizResult<OSPrdCenterPrdProductID>> CreateOSProductIdAsync(OSPrdCenterPrdProductID item, string actor)
        => w7.CreateProductIdAsync(item, actor);

    public Task<BizResult<OSPrdCenterPrdProductID>> UpdateOSProductIdAsync(string productId, ProductIdPatch patch, string actor)
        => w7.UpdateProductIdAsync(productId, patch, actor);

    public Task<BizResult<bool>> DeleteOSProductIdAsync(string productId)
        => w7.DeleteProductIdAsync(productId);

    // ── 5. OS_PrdCenter_PrdPrdIDCustomField ──────────────────────────────────
    public async Task<List<OSPrdCenterPrdPrdIDCustomField>> ListPrdIDCustomFieldsAsync(string? flagActive)
    {
        var q = db.OSPrdCenterPrdPrdIDCustomFields.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        return await q.OrderBy(x => x.PrdCustomFieldCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<List<OSPrdCenterPrdPrdIDCustomField>>> SavePrdIDCustomFieldsAsync(List<PrdIDCustomFieldSaveItem> items, string actor)
    {
        if (items == null || items.Count == 0)
            return Fail<List<OSPrdCenterPrdPrdIDCustomField>>("ErridInBrand.OS_PrdCenter_Prd_PrdIDCustomField_Update", "Danh sách trường tùy chỉnh ProductID không được trống.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            foreach (var dto in items)
            {
                if (string.IsNullOrWhiteSpace(dto.PrdCustomFieldCode))
                    return await FailTxAsync<List<OSPrdCenterPrdPrdIDCustomField>>(tx, "ErridInBrand.OS_PrdCenter_Prd_PrdIDCustomField_Create", "Mã trường PrdCustomFieldCode không được trống.", 400);

                var code = dto.PrdCustomFieldCode.Trim();
                var flag = string.IsNullOrWhiteSpace(dto.FlagActive) ? "0" : dto.FlagActive.Trim();
                if (flag == "1" && string.IsNullOrWhiteSpace(dto.PrdCustomFieldName))
                    return await FailTxAsync<List<OSPrdCenterPrdPrdIDCustomField>>(tx, "ErridInBrand.OS_PrdCenter_Prd_PrdIDCustomField_Update", $"Trường '{code}' đang bật kích hoạt nên tên không được trống.", 400);

                var cur = await db.OSPrdCenterPrdPrdIDCustomFields.FirstOrDefaultAsync(x => x.PrdCustomFieldCode == code);
                if (cur == null)
                {
                    db.OSPrdCenterPrdPrdIDCustomFields.Add(new OSPrdCenterPrdPrdIDCustomField
                    {
                        OrgID = string.IsNullOrWhiteSpace(dto.OrgID) ? "ORG001" : dto.OrgID.Trim(),
                        PrdCustomFieldCode = code,
                        NetworkID = string.IsNullOrWhiteSpace(dto.NetworkID) ? "NET001" : dto.NetworkID.Trim(),
                        PrdCustomFieldName = (dto.PrdCustomFieldName ?? code).Trim(),
                        DBPhysicalType = string.IsNullOrWhiteSpace(dto.DBPhysicalType) ? "TEXT" : dto.DBPhysicalType.Trim().ToUpperInvariant(),
                        Remark = dto.Remark?.Trim(),
                        FlagActive = flag,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
                else
                {
                    if (dto.OrgID != null) cur.OrgID = dto.OrgID.Trim();
                    if (dto.NetworkID != null) cur.NetworkID = dto.NetworkID.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.PrdCustomFieldName)) cur.PrdCustomFieldName = dto.PrdCustomFieldName.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.DBPhysicalType)) cur.DBPhysicalType = dto.DBPhysicalType.Trim().ToUpperInvariant();
                    if (dto.Remark != null) cur.Remark = dto.Remark.Trim();
                    if (dto.FlagActive != null) cur.FlagActive = flag;
                    cur.LogLUDTimeUTC = now;
                    cur.LogLUBy = actor;
                }
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<OSPrdCenterPrdPrdIDCustomField>>.Success(await ListPrdIDCustomFieldsAsync(null));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<List<OSPrdCenterPrdPrdIDCustomField>>("ErridInBrand.OS_PrdCenter_Prd_PrdIDCustomField_Update", ex.Message, 400);
        }
    }

    public async Task<BizResult<OSPrdCenterPrdPrdIDCustomField>> UpdatePrdIDCustomFieldAsync(string code, PrdIDCustomFieldSaveItem patch, string actor)
    {
        var c = code.Trim();
        var cur = await db.OSPrdCenterPrdPrdIDCustomFields.FirstOrDefaultAsync(x => x.PrdCustomFieldCode == c);
        if (cur == null)
            return Fail<OSPrdCenterPrdPrdIDCustomField>("ErridInBrand.OS_PrdCenter_Prd_PrdIDCustomField_Update", $"Không tìm thấy trường ProductID '{c}'.", 404);

        if (patch.OrgID != null) cur.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) cur.NetworkID = patch.NetworkID.Trim();
        if (!string.IsNullOrWhiteSpace(patch.PrdCustomFieldName)) cur.PrdCustomFieldName = patch.PrdCustomFieldName.Trim();
        if (!string.IsNullOrWhiteSpace(patch.DBPhysicalType)) cur.DBPhysicalType = patch.DBPhysicalType.Trim().ToUpperInvariant();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterPrdPrdIDCustomField>.Success(cur);
    }

    // ── 6. Product_CustomField ───────────────────────────────────────────────
    public async Task<List<ProductCustomField>> ListProductCustomFieldsAsync(string? flagActive)
    {
        var q = db.ProductCustomFields.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        return await q.OrderBy(x => x.ProductCustomFieldCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<List<ProductCustomField>>> SaveProductCustomFieldsAsync(List<ProductCustomFieldSaveItem> items, string actor)
    {
        if (items == null || items.Count == 0)
            return Fail<List<ProductCustomField>>("ErrProductCenter.Product_CustomField_Save_Input_Product_CustomFieldTblNotFound", "Danh sách trường tùy biến sản phẩm không được trống.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            foreach (var dto in items)
            {
                if (string.IsNullOrWhiteSpace(dto.ProductCustomFieldCode))
                    return await FailTxAsync<List<ProductCustomField>>(tx, "ErrProductCenter.Product_CustomField_Save", "Mã trường ProductCustomFieldCode không được trống.", 400);

                var code = dto.ProductCustomFieldCode.Trim();
                var flag = string.IsNullOrWhiteSpace(dto.FlagActive) ? "0" : dto.FlagActive.Trim();
                var phys = string.IsNullOrWhiteSpace(dto.DBPhysicalType) ? "" : dto.DBPhysicalType.Trim().ToUpperInvariant();
                if (flag == "1")
                {
                    if (string.IsNullOrWhiteSpace(dto.ProductCustomFieldName))
                        return await FailTxAsync<List<ProductCustomField>>(tx, "ErrProductCenter.Product_CustomField_Save", $"Không được để trống tên trường '{code}' khi đang bật.", 400);
                    if (string.IsNullOrWhiteSpace(phys))
                        return await FailTxAsync<List<ProductCustomField>>(tx, "ErrProductCenter.Product_CustomField_Save", $"Không được để trống kiểu dữ liệu của '{code}' khi đang bật.", 400);
                }

                var cur = await db.ProductCustomFields.FirstOrDefaultAsync(x => x.ProductCustomFieldCode == code);
                if (cur == null)
                {
                    db.ProductCustomFields.Add(new ProductCustomField
                    {
                        OrgID = string.IsNullOrWhiteSpace(dto.OrgID) ? "ORG001" : dto.OrgID.Trim(),
                        ProductCustomFieldCode = code,
                        NetworkID = string.IsNullOrWhiteSpace(dto.NetworkID) ? "NET001" : dto.NetworkID.Trim(),
                        ProductCustomFieldName = (dto.ProductCustomFieldName ?? code).Trim(),
                        DBPhysicalType = string.IsNullOrWhiteSpace(phys) ? "TEXT" : phys,
                        FlagActive = flag,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
                else
                {
                    if (dto.OrgID != null) cur.OrgID = dto.OrgID.Trim();
                    if (dto.NetworkID != null) cur.NetworkID = dto.NetworkID.Trim();
                    if (!string.IsNullOrWhiteSpace(dto.ProductCustomFieldName)) cur.ProductCustomFieldName = dto.ProductCustomFieldName.Trim();
                    if (!string.IsNullOrWhiteSpace(phys)) cur.DBPhysicalType = phys;
                    if (dto.FlagActive != null) cur.FlagActive = flag;
                    cur.LogLUDTimeUTC = now;
                    cur.LogLUBy = actor;
                }
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<ProductCustomField>>.Success(await ListProductCustomFieldsAsync(null));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<List<ProductCustomField>>("ErrProductCenter.Product_CustomField_Save", ex.Message, 400);
        }
    }

    // ── 7. Invoice_CustomField ───────────────────────────────────────────────
    public async Task<InvoiceCustomFieldVm> GetInvoiceCustomFieldsAsync(string? networkId, string? orgId)
    {
        var nnts = await db.MstNNTs.AsNoTracking().OrderBy(x => x.OrgID).ToListAsync();
        var nid = string.IsNullOrWhiteSpace(networkId) ? (nnts.FirstOrDefault()?.NetworkID ?? "NET001") : networkId.Trim();
        var oid = string.IsNullOrWhiteSpace(orgId) ? (nnts.FirstOrDefault()?.OrgID ?? "ORG001") : orgId.Trim();

        var masters = await db.InvoiceCustomFields.AsNoTracking()
            .Where(x => x.OrgID == null || x.OrgID == oid)
            .OrderBy(x => x.InvoiceCustomFieldCode)
            .ToListAsync();
        var details = await db.InvoiceDtlCustomFields.AsNoTracking()
            .Where(x => x.OrgID == null || x.OrgID == oid)
            .OrderBy(x => x.InvoiceDtlCustomFieldCode)
            .ToListAsync();

        return new InvoiceCustomFieldVm
        {
            NetworkID = nid,
            OrgID = oid,
            NNTs = nnts,
            MasterFields = masters,
            DetailFields = details
        };
    }

    public async Task<BizResult<InvoiceCustomFieldVm>> SaveInvoiceCustomFieldsAsync(InvoiceCustomFieldBatchRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.OrgID))
            return Fail<InvoiceCustomFieldVm>("ErridInBrand.Invoice_CustomField_Create_InvalidOrgID", "Mã tổ chức (OrgID) không được trống.", 400);

        var oid = req.OrgID.Trim();
        var nid = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim();
        var hasMaster = req.MasterFields != null && req.MasterFields.Count > 0;
        var hasDetail = req.DetailFields != null && req.DetailFields.Count > 0;
        if (!hasMaster && !hasDetail)
            return Fail<InvoiceCustomFieldVm>("ErridInBrand.Invoice_CustomField_Update_CustomFieldblNotFound", "Cần gửi ít nhất 1 trường Master hoặc Hàng hóa để cập nhật.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            if (req.MasterFields != null)
            {
                foreach (var dto in req.MasterFields)
                {
                    if (string.IsNullOrWhiteSpace(dto.InvoiceCustomFieldCode))
                        return await FailTxAsync<InvoiceCustomFieldVm>(tx, "ErridInBrand.Invoice_CustomField_Create_InvalidInvoiceCustomFieldCode", "Mã trường hóa đơn không được trống.", 400);
                    var code = dto.InvoiceCustomFieldCode.Trim();
                    var flag = string.IsNullOrWhiteSpace(dto.FlagActive) ? "0" : dto.FlagActive.Trim();
                    if (flag == "1" && string.IsNullOrWhiteSpace(dto.InvoiceCustomFieldName))
                        return await FailTxAsync<InvoiceCustomFieldVm>(tx, "ErridInBrand.Invoice_CustomField_Update_InvalidInvoiceCustomFieldName", $"Tên trường '{code}' không được trống.", 400);

                    var cur = await db.InvoiceCustomFields.FirstOrDefaultAsync(x => x.InvoiceCustomFieldCode == code);
                    if (cur == null)
                    {
                        db.InvoiceCustomFields.Add(new InvoiceCustomField
                        {
                            InvoiceCustomFieldCode = code,
                            OrgID = oid,
                            NetworkID = nid,
                            InvoiceCustomFieldName = (dto.InvoiceCustomFieldName ?? code).Trim(),
                            DBPhysicalType = string.IsNullOrWhiteSpace(dto.DBPhysicalType) ? "TEXT" : dto.DBPhysicalType.Trim().ToUpperInvariant(),
                            FlagActive = flag,
                            LogLUDTimeUTC = now,
                            LogLUBy = actor
                        });
                    }
                    else
                    {
                        cur.OrgID = oid;
                        cur.NetworkID = nid;
                        if (!string.IsNullOrWhiteSpace(dto.InvoiceCustomFieldName)) cur.InvoiceCustomFieldName = dto.InvoiceCustomFieldName.Trim();
                        if (!string.IsNullOrWhiteSpace(dto.DBPhysicalType)) cur.DBPhysicalType = dto.DBPhysicalType.Trim().ToUpperInvariant();
                        if (dto.FlagActive != null) cur.FlagActive = flag;
                        cur.LogLUDTimeUTC = now;
                        cur.LogLUBy = actor;
                    }
                }
            }

            if (req.DetailFields != null)
            {
                foreach (var dto in req.DetailFields)
                {
                    if (string.IsNullOrWhiteSpace(dto.InvoiceDtlCustomFieldCode))
                        return await FailTxAsync<InvoiceCustomFieldVm>(tx, "ErridInBrand.Invoice_CustomField_Create_InvalidInvoiceCustomFieldCode", "Mã trường hàng hóa hóa đơn không được trống.", 400);
                    var code = dto.InvoiceDtlCustomFieldCode.Trim();
                    var flag = string.IsNullOrWhiteSpace(dto.FlagActive) ? "0" : dto.FlagActive.Trim();
                    if (flag == "1" && string.IsNullOrWhiteSpace(dto.InvoiceDtlCustomFieldName))
                        return await FailTxAsync<InvoiceCustomFieldVm>(tx, "ErridInBrand.Invoice_CustomField_Update_InvalidInvoiceCustomFieldName", $"Tên trường '{code}' không được trống.", 400);

                    var cur = await db.InvoiceDtlCustomFields.FirstOrDefaultAsync(x => x.InvoiceDtlCustomFieldCode == code);
                    if (cur == null)
                    {
                        db.InvoiceDtlCustomFields.Add(new InvoiceDtlCustomField
                        {
                            InvoiceDtlCustomFieldCode = code,
                            OrgID = oid,
                            NetworkID = nid,
                            InvoiceDtlCustomFieldName = (dto.InvoiceDtlCustomFieldName ?? code).Trim(),
                            DBPhysicalType = string.IsNullOrWhiteSpace(dto.DBPhysicalType) ? "TEXT" : dto.DBPhysicalType.Trim().ToUpperInvariant(),
                            FlagActive = flag,
                            LogLUDTimeUTC = now,
                            LogLUBy = actor
                        });
                    }
                    else
                    {
                        cur.OrgID = oid;
                        cur.NetworkID = nid;
                        if (!string.IsNullOrWhiteSpace(dto.InvoiceDtlCustomFieldName)) cur.InvoiceDtlCustomFieldName = dto.InvoiceDtlCustomFieldName.Trim();
                        if (!string.IsNullOrWhiteSpace(dto.DBPhysicalType)) cur.DBPhysicalType = dto.DBPhysicalType.Trim().ToUpperInvariant();
                        if (dto.FlagActive != null) cur.FlagActive = flag;
                        cur.LogLUDTimeUTC = now;
                        cur.LogLUBy = actor;
                    }
                }
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceCustomFieldVm>.Success(await GetInvoiceCustomFieldsAsync(nid, oid));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<InvoiceCustomFieldVm>("ErridInBrand.Invoice_CustomField_Update", ex.Message, 400);
        }
    }

    // ── 8. Notification/Index ────────────────────────────────────────────────
    public async Task<(List<InosNotification> Items, int Total, int UnreadCount)> SearchNotificationsAsync(
        string? status, string? keyword, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InosNotifications.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "ALL", StringComparison.OrdinalIgnoreCase) && status.Trim() != "99")
        {
            var st = status.Trim().ToUpperInvariant();
            if (st == "0") st = "UNREAD";
            else if (st == "1") st = "READ";
            q = q.Where(x => x.Status == st);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{EscapeLike(keyword.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.Title, pat, "\\")
                || (x.Detail != null && EF.Functions.Like(x.Detail, pat, "\\")));
        }

        var unreadCount = await db.InosNotifications.AsNoTracking().CountAsync(x => x.Status == "UNREAD");
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).ToListAsync();
        return (items, total, unreadCount);
    }

    public async Task<BizResult<InosNotification>> CreateNotificationAsync(InosNotification item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
            return Fail<InosNotification>("ErridInBrand.Mst_ManageNotify_Create", "Tiêu đề thông báo (Title) không được trống.", 400);

        var now = NowUtc();
        item.NotifyCode = string.IsNullOrWhiteSpace(item.NotifyCode)
            ? $"NOTI-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
            : item.NotifyCode.Trim();
        if (await db.InosNotifications.AnyAsync(x => x.NotifyCode == item.NotifyCode))
            return Fail<InosNotification>("ErridInBrand.Mst_ManageNotify_CheckDB_UserCodeExist", $"Mã thông báo '{item.NotifyCode}' đã tồn tại.", 409);

        item.Title = item.Title.Trim();
        item.SolutionCode = string.IsNullOrWhiteSpace(item.SolutionCode) ? "INBRAND" : item.SolutionCode.Trim();
        item.TypeCode = string.IsNullOrWhiteSpace(item.TypeCode) ? "SYSTEM" : item.TypeCode.Trim();
        item.UserCode = string.IsNullOrWhiteSpace(item.UserCode) ? actor : item.UserCode.Trim();
        item.Status = string.IsNullOrWhiteSpace(item.Status) ? "UNREAD" : item.Status.Trim().ToUpperInvariant();
        item.CreateDTimeUTC ??= now;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = actor;
        db.InosNotifications.Add(item);
        await db.SaveChangesAsync();
        return BizResult<InosNotification>.Success(item);
    }

    public async Task<BizResult<InosNotification>> MarkNotificationReadAsync(string notifyCode, string actor)
    {
        var nc = notifyCode.Trim();
        var cur = await db.InosNotifications.FirstOrDefaultAsync(x => x.NotifyCode == nc);
        if (cur == null)
            return Fail<InosNotification>("ErridInBrand.Mst_ManageNotify_CheckDB_UserCodeNotFound", $"Không tìm thấy thông báo '{nc}'.", 404);
        cur.Status = "READ";
        cur.LogLUDTimeUTC = NowUtc();
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InosNotification>.Success(cur);
    }

    public async Task<BizResult<int>> MarkAllNotificationsReadAsync(string actor)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var unread = await db.InosNotifications.Where(x => x.Status == "UNREAD").ToListAsync();
            foreach (var n in unread)
            {
                n.Status = "READ";
                n.LogLUDTimeUTC = now;
                n.LogLUBy = actor;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<int>.Success(unread.Count);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<int>("ErridInBrand.Mst_ManageNotify_Update", ex.Message, 400);
        }
    }

    // ── 9. Ord_OrderTemp/Index ───────────────────────────────────────────────
    public async Task<OrdOrderSRSummaryVm> SearchOrderSRsAsync(
        string? orderNo, string? printTempCode, string? orderStatus, string? fromDate, string? toDate, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.OrdOrderSRs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(orderNo))
        {
            var on = orderNo.Trim();
            q = q.Where(x => x.OrderNo == on || x.OrderSRNoSys == on);
        }
        if (!string.IsNullOrWhiteSpace(printTempCode))
        {
            var pt = printTempCode.Trim();
            var sysNos = await db.OrdOrderSRDtls.AsNoTracking()
                .Where(d => d.ProductCode == pt)
                .Select(d => d.OrderSRNoSys)
                .Distinct()
                .ToListAsync();
            q = q.Where(x => sysNos.Contains(x.OrderSRNoSys));
        }
        if (!string.IsNullOrWhiteSpace(orderStatus) && !string.Equals(orderStatus.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = orderStatus.Trim().ToUpperInvariant();
            q = q.Where(x => x.OrderStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, td) <= 0);
        }

        // Tránh SumAsync trên decimal SQLite: đọc các dòng khớp về C# để tổng hợp an toàn
        var allMatched = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        var orders = allMatched.Skip(page * pageSize).Take(pageSize).ToList();
        return new OrdOrderSRSummaryVm
        {
            Orders = orders,
            Total = allMatched.Count,
            SumTotalOrder = allMatched.Sum(x => x.TotalValOrderApprAfterDiffer),
            SumTotalPaid = allMatched.Sum(x => x.TotalValPmt),
            SumTotalRemain = allMatched.Sum(x => x.TotalValRemain)
        };
    }

    public async Task<(OrdOrderSR? Order, List<OrdOrderSRDtl> Details)> GetOrderSRAsync(string orderNo)
    {
        var on = orderNo.Trim();
        var ord = await db.OrdOrderSRs.AsNoTracking().FirstOrDefaultAsync(x => x.OrderNo == on || x.OrderSRNoSys == on);
        if (ord == null) return (null, new());
        var dtls = await db.OrdOrderSRDtls.AsNoTracking().Where(d => d.OrderSRNoSys == ord.OrderSRNoSys).OrderBy(d => d.Id).ToListAsync();
        return (ord, dtls);
    }

    public async Task<BizResult<(OrdOrderSR Order, List<OrdOrderSRDtl> Details)>> CreateOrderSRAsync(OrdOrderSRCreateRequest req, string actor)
    {
        if (req.Details == null || req.Details.Count == 0)
            return Fail<(OrdOrderSR, List<OrdOrderSRDtl>)>("ErridInBrand.Inos_OrderService_CreateOrder", "Đơn đặt hàng tem phải có ít nhất 1 dòng mẫu tem.", 400);

        var orderNo = string.IsNullOrWhiteSpace(req.OrderNo)
            ? $"ORD-TEM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
            : req.OrderNo.Trim();
        if (await db.OrdOrderSRs.AnyAsync(x => x.OrderNo == orderNo))
            return Fail<(OrdOrderSR, List<OrdOrderSRDtl>)>("ErridInBrand.Inos_OrderService_CreateOrder", $"Số đơn hàng '{orderNo}' đã có trong hệ thống.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var sysNo = $"OSRSYS-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}";
            var dtls = new List<OrdOrderSRDtl>();
            decimal totalAppr = 0m, totalDc = 0m;

            foreach (var line in req.Details)
            {
                if (string.IsNullOrWhiteSpace(line.ProductCode))
                    return await FailTxAsync<(OrdOrderSR, List<OrdOrderSRDtl>)>(tx, "ErridInBrand.Temp_PrintTemp_GetForOrder", "Mã mẫu tem (ProductCode) không được trống.", 400);
                if (line.QtyOrd <= 0)
                    return await FailTxAsync<(OrdOrderSR, List<OrdOrderSRDtl>)>(tx, "ErridInBrand.Inos_OrderService_CreateOrder", $"Số lượng đặt mẫu '{line.ProductCode}' phải > 0.", 400);

                var pc = line.ProductCode.Trim();
                var pt = await db.PrintTemps.AsNoTracking().FirstOrDefaultAsync(x => x.PrintTempCode == pc);
                var up = line.UPOrd > 0 ? line.UPOrd : (pt?.t_mpf_UPSell ?? 300m);
                var dc = Math.Max(0m, line.UPDc);
                var upActual = Math.Max(0m, up - dc);
                var tpOrd = up * line.QtyOrd;
                var tpAppr = upActual * line.QtyOrd;

                totalAppr += tpAppr;
                totalDc += dc * line.QtyOrd;

                dtls.Add(new OrdOrderSRDtl
                {
                    OrderSRNoSys = sysNo,
                    OrgID = string.IsNullOrWhiteSpace(req.OrgID) ? "ORG001" : req.OrgID.Trim(),
                    NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
                    ProductCode = pc,
                    ProductName = string.IsNullOrWhiteSpace(line.ProductName) ? (pt?.PrintTempName ?? pc) : line.ProductName.Trim(),
                    UnitCode = string.IsNullOrWhiteSpace(line.UnitCode) ? "TEM" : line.UnitCode.Trim(),
                    UnitName = string.IsNullOrWhiteSpace(line.UnitName) ? "Tem" : line.UnitName.Trim(),
                    QtyOrd = line.QtyOrd,
                    QtyAppr = line.QtyOrd,
                    UPOrd = up,
                    UPAppr = up,
                    UPDc = dc,
                    UPActual = upActual,
                    TPOrd = tpOrd,
                    TPAppr = tpAppr,
                    OrderStatusDtl = "PENDING",
                    Remark = line.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            var paid = Math.Max(0m, Math.Min(req.TotalValPmt, totalAppr));
            var order = new OrdOrderSR
            {
                OrderSRNoSys = sysNo,
                OrderNo = orderNo,
                NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
                OrgID = string.IsNullOrWhiteSpace(req.OrgID) ? "ORG001" : req.OrgID.Trim(),
                OrderType = string.IsNullOrWhiteSpace(req.OrderType) ? "MOI" : req.OrderType.Trim(),
                CustomerCodeSys = req.CustomerCodeSys?.Trim(),
                CustomerCode = req.CustomerCode?.Trim(),
                CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? "Khách đặt tem" : req.CustomerName.Trim(),
                CustomerContactName = req.CustomerContactName?.Trim(),
                CustomerContactPhone = req.CustomerContactPhone?.Trim(),
                ct_MST = req.ct_MST?.Trim(),
                EstimatedDeliverDate = string.IsNullOrWhiteSpace(req.EstimatedDeliverDate) ? DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd") : req.EstimatedDeliverDate.Trim(),
                PaymentMethodCode = string.IsNullOrWhiteSpace(req.PaymentMethodCode) ? "CK" : req.PaymentMethodCode.Trim(),
                FlagInvoice = req.FlagInvoice == "1" ? "1" : "0",
                FlagContract = req.FlagContract == "1" ? "1" : "0",
                TotalValOrderAppr = totalAppr,
                TotalValOrderApprAfterDiffer = totalAppr,
                TotalValOrderDc = totalDc,
                TotalValReceivables = totalAppr,
                TotalValPmt = paid,
                TotalValRemain = totalAppr - paid,
                OrderStatus = "PENDING",
                DeliverStatus = "WAIT",
                PaymentStatus = paid >= totalAppr ? "PAID" : (paid > 0 ? "PARTIAL" : "UNPAID"),
                Remark = req.Remark?.Trim(),
                CreateDTimeUTC = now,
                CreateBy = actor,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };

            db.OrdOrderSRs.Add(order);
            db.OrdOrderSRDtls.AddRange(dtls);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<(OrdOrderSR, List<OrdOrderSRDtl>)>.Success((order, dtls));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<(OrdOrderSR, List<OrdOrderSRDtl>)>("ErridInBrand.Inos_OrderService_CreateOrder", ex.Message, 400);
        }
    }

    public async Task<BizResult<OrdOrderSR>> ChangeOrderSRStatusAsync(string orderNo, string targetStatus, string actor)
    {
        var on = orderNo.Trim();
        var st = targetStatus.Trim().ToUpperInvariant();
        if (st is not ("APPROVE" or "CANCEL"))
            return Fail<OrdOrderSR>("ErridInBrand.Inos_OrderService_CreateOrder", "Trạng thái chuyển chỉ nhận APPROVE hoặc CANCEL.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var ord = await db.OrdOrderSRs.FirstOrDefaultAsync(x => x.OrderNo == on || x.OrderSRNoSys == on);
            if (ord == null)
                return await FailTxAsync<OrdOrderSR>(tx, "ErridInBrand.Temp_PrintTemp_VerifyIDInfor_CreateX_InvalidOrderSRNoSys", $"Không tìm thấy đơn hàng '{on}'.", 404);
            if (ord.OrderStatus != "PENDING")
                return await FailTxAsync<OrdOrderSR>(tx, "ErridInBrand.Inos_OrderService_CreateOrder", $"Đơn hàng '{on}' đang ở trạng thái {ord.OrderStatus}, chỉ được duyệt/hủy đơn PENDING.", 400);

            var now = NowUtc();
            ord.OrderStatus = st;
            if (st == "APPROVE") { ord.ApprDTimeUTC = now; ord.ApprBy = actor; }
            else { ord.CancelDTimeUTC = now; ord.CancelBy = actor; }
            ord.LogLUDTimeUTC = now;
            ord.LogLUBy = actor;

            var dtls = await db.OrdOrderSRDtls.Where(d => d.OrderSRNoSys == ord.OrderSRNoSys).ToListAsync();
            foreach (var d in dtls) { d.OrderStatusDtl = st; d.LogLUDTimeUTC = now; d.LogLUBy = actor; }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<OrdOrderSR>.Success(ord);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<OrdOrderSR>("ErridInBrand.Inos_OrderService_CreateOrder", ex.Message, 400);
        }
    }

    public async Task<BizResult<int>> DeleteOrderSRsAsync(IEnumerable<string> orderNos)
    {
        var list = (orderNos ?? Enumerable.Empty<string>()).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).Distinct().ToList();
        if (list.Count == 0)
            return Fail<int>("ErridInBrand.Temp_PrintTemp_VerifyIDInfor_CreateX_InvalidOrderSRNoSys", "Chưa chọn đơn hàng nào để xóa.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var orders = await db.OrdOrderSRs.Where(x => list.Contains(x.OrderNo) || list.Contains(x.OrderSRNoSys)).ToListAsync();
            if (orders.Count == 0)
                return await FailTxAsync<int>(tx, "ErridInBrand.Temp_PrintTemp_VerifyIDInfor_CreateX_InvalidOrderSRNoSys", "Không tìm thấy đơn hàng cần xóa.", 404);

            var sysNos = orders.Select(o => o.OrderSRNoSys).ToList();
            var dtls = await db.OrdOrderSRDtls.Where(d => sysNos.Contains(d.OrderSRNoSys)).ToListAsync();
            db.OrdOrderSRDtls.RemoveRange(dtls);
            db.OrdOrderSRs.RemoveRange(orders);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<int>.Success(orders.Count);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<int>("ErridInBrand.Inos_OrderService_CreateOrder", ex.Message, 400);
        }
    }

    // ── 10. Temp_PrintTemp/Index ─────────────────────────────────────────────
    public async Task<(List<TempPrintTemp> Items, int Total)> SearchPrintTempsIndexAsync(
        string? printTempCode, string? fromDate, string? toDate, string? stampMaterial, string? printTempType, string? productCode, string? flagActive, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.PrintTemps.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(printTempCode))
        {
            var pat = $"%{EscapeLike(printTempCode.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.PrintTempCode, pat, "\\")
                || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat, "\\"))
                || (x.PrintTempCodeUser != null && EF.Functions.Like(x.PrintTempCodeUser, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, td) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(stampMaterial) && !string.Equals(stampMaterial.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var sm = stampMaterial.Trim();
            q = q.Where(x => x.StampMaterial == sm);
        }
        if (!string.IsNullOrWhiteSpace(printTempType) && !string.Equals(printTempType.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var pt = printTempType.Trim();
            q = q.Where(x => x.PrintTempType == pt);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.LQRefNo == pc || x.PrintTempParent == pc);
        }
        if (!string.IsNullOrWhiteSpace(flagActive) && !string.Equals(flagActive.Trim(), "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<TempPrintTemp>> CreatePrintTempAsync(TempPrintTemp input, string actor)
    {
        if (string.IsNullOrWhiteSpace(input.PrintTempCode))
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", "Mã mẫu tem (PrintTempCode) không được trống.", 400);

        input.PrintTempCode = input.PrintTempCode.Trim();
        if (await db.PrintTemps.AnyAsync(x => x.PrintTempCode == input.PrintTempCode))
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempExist", $"Mẫu tem '{input.PrintTempCode}' đã tồn tại.", 409);

        var now = NowUtc();
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.PrintTempCodeUser ??= input.PrintTempCode;
        input.PrintTempName = string.IsNullOrWhiteSpace(input.PrintTempName) ? input.PrintTempCode : input.PrintTempName.Trim();
        input.PrintTempStatus = "PENDING";
        input.FlagActive = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        input.FlagPIN = input.FlagPIN == "1" ? "1" : "0";
        input.CreateDTimeUTC = now;
        input.CreateBy = actor;
        input.LUDTimeUTC = now;
        input.LUBy = actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.PrintTemps.Add(input);
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(input);
    }

    public async Task<BizResult<TempPrintTemp>> UpdatePrintTempAsync(string printTempCode, W10PrintTempPatch patch, string actor)
    {
        var code = printTempCode.Trim();
        var cur = await db.PrintTemps.FirstOrDefaultAsync(x => x.PrintTempCode == code);
        if (cur == null)
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", $"Không tìm thấy mẫu tem '{code}'.", 404);

        if (patch.PrintTempName != null) cur.PrintTempName = patch.PrintTempName.Trim();
        if (patch.PrintTempCodeUser != null) cur.PrintTempCodeUser = patch.PrintTempCodeUser.Trim();
        if (patch.PrintTempDesc != null) cur.PrintTempDesc = patch.PrintTempDesc.Trim();
        if (patch.PrintTempType != null) cur.PrintTempType = patch.PrintTempType.Trim();
        if (patch.StampMaterial != null) cur.StampMaterial = patch.StampMaterial.Trim();
        if (patch.TempType != null) cur.TempType = patch.TempType.Trim();
        if (patch.LQRefNo != null) cur.LQRefNo = patch.LQRefNo.Trim();
        if (patch.t_mpf_UPSell.HasValue) cur.t_mpf_UPSell = patch.t_mpf_UPSell.Value;
        if (patch.FlagPIN != null) cur.FlagPIN = patch.FlagPIN.Trim();
        if (patch.FlagActive != null) cur.FlagActive = patch.FlagActive.Trim();
        if (patch.Remark != null) cur.Remark = patch.Remark.Trim();

        var now = NowUtc();
        cur.LUDTimeUTC = now;
        cur.LUBy = actor;
        cur.LogLUDTimeUTC = now;
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(cur);
    }

    public async Task<BizResult<TempPrintTemp>> ChangePrintTempStatusAsync(string printTempCode, string targetStatus, string actor)
    {
        var code = printTempCode.Trim();
        var st = targetStatus.Trim().ToUpperInvariant();
        if (st is not ("APPROVE" or "CANCEL"))
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", "Trạng thái chuyển chỉ nhận APPROVE hoặc CANCEL.", 400);

        var cur = await db.PrintTemps.FirstOrDefaultAsync(x => x.PrintTempCode == code);
        if (cur == null)
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", $"Không tìm thấy mẫu tem '{code}'.", 404);

        var curStatus = (cur.PrintTempStatus ?? "PENDING").Trim().ToUpperInvariant();
        if (st == "APPROVE" && curStatus != "PENDING")
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Chỉ được duyệt (APPROVE) mẫu tem đang PENDING (hiện tại '{curStatus}').", 400);
        if (st == "CANCEL" && curStatus != "APPROVE")
            return Fail<TempPrintTemp>("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Chỉ được hủy (CANCEL) mẫu tem đã duyệt APPROVE (hiện tại '{curStatus}').", 400);

        var now = NowUtc();
        cur.PrintTempStatus = st;
        if (st == "APPROVE") { cur.ApprDTimeUTC = now; cur.ApprBy = actor; }
        else { cur.CancelDTimeUTC = now; cur.CancelBy = actor; }
        cur.LogLUDTimeUTC = now;
        cur.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(cur);
    }

    // ── 11. RenderPdfToImage/Index ───────────────────────────────────────────
    public async Task<List<RenderPdfJob>> ListRenderPdfJobsAsync()
        => await db.RenderPdfJobs.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();

    public async Task<BizResult<RenderPdfJob>> RecordRenderPdfJobAsync(RenderPdfJob req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.PdfUrl))
            return Fail<RenderPdfJob>("ErridInBrand.OS_PrdCenter_File_UploadFile", "Đường dẫn file PDF (PdfUrl) không được trống.", 400);
        if (req.PageNumber <= 0)
            return Fail<RenderPdfJob>("ErrVinaStamp.CmSys_InvalidTid", "Số trang PDF phải >= 1.", 400);
        if (req.ImageWidth < 32 || req.ImageWidth > 4096)
            return Fail<RenderPdfJob>("ErrVinaStamp.CmSys_InvalidTid", "Chiều rộng ảnh phải trong khoảng 32..4096 px.", 400);

        var jobCode = string.IsNullOrWhiteSpace(req.JobCode)
            ? $"PDF-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
            : req.JobCode.Trim();
        if (await db.RenderPdfJobs.AnyAsync(x => x.JobCode == jobCode))
            return Fail<RenderPdfJob>("ErrVinaStamp.CmSys_InvalidTid", $"Mã job '{jobCode}' đã tồn tại.", 409);

        var job = new RenderPdfJob
        {
            JobCode = jobCode,
            PdfUrl = req.PdfUrl.Trim(),
            PageNumber = req.PageNumber,
            ImageWidth = req.ImageWidth,
            ImageFormat = string.IsNullOrWhiteSpace(req.ImageFormat) ? "PNG" : req.ImageFormat.Trim().ToUpperInvariant(),
            Status = string.IsNullOrWhiteSpace(req.Status) ? "RENDERED" : req.Status.Trim().ToUpperInvariant(),
            OutputPreviewInfo = string.IsNullOrWhiteSpace(req.OutputPreviewInfo) ? $"{req.ImageWidth}px · Trang {req.PageNumber}" : req.OutputPreviewInfo.Trim(),
            Remark = req.Remark?.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.RenderPdfJobs.Add(job);
        await db.SaveChangesAsync();
        return BizResult<RenderPdfJob>.Success(job);
    }

    // ── 12. RptSvND_ExchangePoint/Index ──────────────────────────────────────
    public async Task<ExchangePointVm> GetExchangePointViewAsync(string? phoneNumber)
    {
        var phone = (phoneNumber ?? "").Trim();
        var sps = string.IsNullOrEmpty(phone)
            ? new List<RptSvNDStorePoint>()
            : await db.RptSvNDStorePoints.AsNoTracking().Where(x => x.PhoneNumber == phone).OrderBy(x => x.ProgramNo).ToListAsync();

        var total = sps.Sum(x => x.TotalValPoint);
        var used = sps.Sum(x => x.TotalValPointUsed);
        var expired = sps.Sum(x => x.TotalValPointExpired);
        var avail = sps.Sum(x => x.TotalValPointAvail);

        var gifts = await db.RptSvNDPlcExchangePolicyDtls.AsNoTracking().OrderBy(x => x.ProductCode).ToListAsync();
        var histQ = db.RptSvNDExchangePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(phone)) histQ = histQ.Where(x => x.PhoneNumber == phone);
        var hist = await histQ.OrderByDescending(x => x.Id).Take(30).ToListAsync();

        return new ExchangePointVm
        {
            ExchangeNo = $"EXC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            PhoneNumber = phone,
            TotalPoint = total,
            TotalPointUsed = used,
            TotalPointExpired = expired,
            TotalPointAvail = avail,
            StorePoints = sps,
            PolicyGifts = gifts,
            History = hist
        };
    }

    public async Task<BizResult<RptSvNDExchangePoint>> SaveExchangePointAsync(ExchangePointCreateRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.PhoneNumber))
            return Fail<RptSvNDExchangePoint>("ErridInBrand.RptSvND_ExchangePoint_Add", "Số điện thoại (PhoneNumber) không được trống.", 400);
        if (req.Products == null || req.Products.Count == 0 || req.Products.All(p => p.Qty <= 0))
            return Fail<RptSvNDExchangePoint>("ErridInBrand.RptSvND_ExchangePoint_AddX_RptSvNDExchangePointInstProductTblNotFound", "Cần chọn ít nhất 1 quà tặng có số lượng > 0.", 400);

        var phone = req.PhoneNumber.Trim();
        var exNo = string.IsNullOrWhiteSpace(req.ExchangeNo)
            ? $"EXC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
            : req.ExchangeNo.Trim();

        if (await db.RptSvNDExchangePoints.AnyAsync(x => x.ExchangeNo == exNo))
            return Fail<RptSvNDExchangePoint>("ErridInBrand.RptSvND_ExchangePoint_CheckDB_ExchangePointExist", $"Phiếu đổi điểm '{exNo}' đã tồn tại.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var todayDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            var allPoints = await db.RptSvNDStorePoints
                .Where(x => x.PhoneNumber == phone && x.FlagActive == "1")
                .ToListAsync();
            // RptSv.QLND.cs:6636-6642 — Chỉ tính điểm còn hạn (ExpiryDTime >= today) và trừ theo FEFO
            var storePoints = allPoints
                .Where(x => string.IsNullOrWhiteSpace(x.ExpiryDTime) || string.CompareOrdinal(x.ExpiryDTime.Trim(), todayDate) >= 0)
                .OrderBy(x => string.IsNullOrWhiteSpace(x.ExpiryDTime) ? "9999-12-31" : x.ExpiryDTime.Trim(), StringComparer.Ordinal)
                .ThenBy(x => x.Id)
                .ToList();
            var availPoints = storePoints.Sum(x => x.TotalValPointAvail);
            if (availPoints <= 0)
                return await FailTxAsync<RptSvNDExchangePoint>(tx, "ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", $"SĐT '{phone}' không còn điểm khả dụng (hoặc điểm đã hết hạn).", 400);

            decimal totalUsed = 0m;
            var prodRows = new List<RptSvNDExchangePointInstProduct>();
            foreach (var p in req.Products.Where(x => x.Qty > 0))
            {
                var pc = p.ProductCode.Trim();
                var gift = await db.RptSvNDPlcExchangePolicyDtls.FirstOrDefaultAsync(x => x.ProductCode == pc);
                if (gift == null)
                    return await FailTxAsync<RptSvNDExchangePoint>(tx, "ErridInBrand.RptSvND_ExchangePoint_AddX_RptSvNDExchangePointInstProductTblNotFound", $"Không tìm thấy quà đổi điểm '{pc}' trong chính sách.", 404);
                if (gift.QtyRemain < p.Qty)
                    return await FailTxAsync<RptSvNDExchangePoint>(tx, "ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidValUsedPoint", $"Quà '{pc}' chỉ còn {gift.QtyRemain} sản phẩm.", 400);

                var pts = gift.ValExchangePoint * p.Qty;
                totalUsed += pts;
                gift.QtyRemain -= p.Qty;
                gift.LogLUDTimeUTC = now;
                gift.LogLUBy = actor;

                prodRows.Add(new RptSvNDExchangePointInstProduct
                {
                    ExchangeNo = exNo,
                    ProductCode = pc,
                    OrgID_PD = gift.OrgID_PD ?? "ORG001",
                    NetworkID = gift.NetworkID ?? "NET001",
                    Qty = p.Qty,
                    ValPoint = pts,
                    peppdt_ProductCodeUser = gift.ProductCodeUser,
                    peppdt_ProductName = gift.ProductName,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            if (totalUsed <= 0)
                return await FailTxAsync<RptSvNDExchangePoint>(tx, "ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidValUsedPoint", "Tổng điểm quy đổi phải > 0.", 400);
            if (totalUsed > availPoints)
                return await FailTxAsync<RptSvNDExchangePoint>(tx, "ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", $"Điểm quy đổi ({totalUsed}) vượt quá điểm khả dụng ({availPoints}).", 400);

            // Trừ điểm tuần tự qua các chương trình tích điểm
            decimal rem = totalUsed;
            var progRows = new List<RptSvNDExchangePointInstProgram>();
            foreach (var sp in storePoints)
            {
                if (rem <= 0) break;
                if (sp.TotalValPointAvail <= 0) continue;
                var deduct = Math.Min(rem, sp.TotalValPointAvail);
                sp.TotalValPointAvail -= deduct;
                sp.TotalValPointUsed += deduct;
                sp.LogLUDTimeUTC = now;
                sp.LogLUBy = actor;
                rem -= deduct;

                progRows.Add(new RptSvNDExchangePointInstProgram
                {
                    ExchangeNo = exNo,
                    ProgramNoSys = sp.ProgramNoSys,
                    OrgID_PG = sp.OrgID ?? "ORG001",
                    NetworkID = sp.NetworkID ?? "NET001",
                    ValPoint = deduct,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            var doc = new RptSvNDExchangePoint
            {
                ExchangeNo = exNo,
                OrgID = string.IsNullOrWhiteSpace(req.OrgID) ? "ORG001" : req.OrgID.Trim(),
                NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
                PhoneNumber = phone,
                UserID = req.UserID?.Trim(),
                ValUsedPoint = totalUsed,
                MST = req.MST?.Trim(),
                NNTFullName = req.NNTFullName?.Trim(),
                CreateDTimeUTC = now,
                CreateBy = actor,
                LUDTimeUTC = now,
                LUBy = actor,
                FlagActive = "1",
                Remark = req.Remark?.Trim(),
                ContentType = "EXCHANGE",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };

            db.RptSvNDExchangePoints.Add(doc);
            db.RptSvNDExchangePointInstProducts.AddRange(prodRows);
            db.RptSvNDExchangePointInstPrograms.AddRange(progRows);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<RptSvNDExchangePoint>.Success(doc);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<RptSvNDExchangePoint>("ErridInBrand.RptSvND_ExchangePoint_Add", ex.Message, 400);
        }
    }

    // ── 13. RptSvND_StorePoint/Index ─────────────────────────────────────────
    public async Task<StorePointVm> SearchStorePointsIndexAsync(string? phoneNumber, string? programNo, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var mq = db.RptSvNDStorePoints.AsNoTracking().AsQueryable();
        var dq = db.RptSvNDStorePointDtls.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var pn = phoneNumber.Trim();
            mq = mq.Where(x => x.PhoneNumber == pn);
            dq = dq.Where(x => x.PhoneNumber == pn);
        }
        if (!string.IsNullOrWhiteSpace(programNo))
        {
            var pr = programNo.Trim();
            mq = mq.Where(x => x.ProgramNo == pr || x.ProgramNoSys == pr);
            dq = dq.Where(x => x.ProgramNoSys == pr || x.mlp_ProgramNo == pr);
        }

        // Tránh SumAsync trên decimal SQLite
        var all = await mq.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        var paged = all.Skip(page * pageSize).Take(pageSize).ToList();
        var dtls = await dq.OrderByDescending(x => x.Id).Take(50).ToListAsync();

        return new StorePointVm
        {
            PhoneNumber = phoneNumber?.Trim() ?? "",
            ProgramNo = programNo?.Trim() ?? "",
            SumTotalValPoint = all.Sum(x => x.TotalValPoint),
            SumTotalValPointUsed = all.Sum(x => x.TotalValPointUsed),
            SumTotalValPointExpired = all.Sum(x => x.TotalValPointExpired),
            SumTotalValPointAvail = all.Sum(x => x.TotalValPointAvail),
            Items = paged,
            Details = dtls,
            Total = all.Count
        };
    }
}
