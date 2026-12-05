using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 7 (1/12 & 2/12): RptSvND_StorePoint & RptSvND_ExchangePoint ──
    Task<BizResult<RptSvNDStorePoint>> CreateStorePointAsync(RptSvNDStorePoint input, string actor = "api");
    Task<BizResult<RptSvNDExchangePointFullResult>> SaveExchangePointAsync(ExchangePointSaveRequest req, string actor = "api");
    Task<BizResult<bool>> DeleteExchangePointAsync(int id);

    // ── Wave 7 (8/12): InvF_InventoryOut/TabXacThuc (InvF_InventoryOutQR) ──
    Task<BizResult<InvFInventoryOutQR>> AddInventoryOutQRAsync(InvFInventoryOutQR input, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryOutQRAsync(int id);

    // ── Wave 7 (10/12 & 11/12): ShowTonKho & ShowTonKhoPhanBo (Inv_InventoryBalance) ──
    Task<BizResult<InvInventoryBalance>> UpsertInventoryBalanceAsync(InvInventoryBalance input, string actor = "api");
    Task<BizResult<InvInventoryBalance>> UpdateInventoryBalanceAsync(int id, InventoryBalancePatch patch, string actor = "api");
    Task<BizResult<decimal>> AllocateOutStockByLocationsAsync(string ifInvOutNo, string productCode, List<LocationOutQtyReq> allocations, string actor = "api");

    // ── Wave 7 (5/12, 7/12, 9/12): Ord_OrderTempDtl, TTXT, Pmt_PaymentOrder ──
    Task<BizResult<OrdOrderTempFullResult>> SaveOrderTempDtlsAsync(string orderSRNoSys, List<OrdOrderTempDtl> lines, string? estimatedDeliverDate, string? remark, string actor = "api");
    Task<BizResult<OrdOrderTempDtl>> UpdateOrderTempTTXTAsync(int dtlId, OrderTempTTXTPatch patch, string actor = "api");
    Task<BizResult<PmtPaymentOrder>> CreatePaymentOrderAsync(PmtPaymentOrder input, string actor = "api");
    Task<BizResult<PmtPaymentOrder>> UpdatePaymentOrderAsync(int id, PaymentOrderPatch patch, string actor = "api");

    // ── Wave 7 (12/12): InvF_InventoryInFG/ShowPopupSerial ──
    Task<BizResult<InvFInventoryInFGInstSerial>> CreateInFGSerialAsync(InvFInventoryInFGInstSerial input, string actor = "api");
    Task<BizResult<bool>> DeleteInFGSerialAsync(int id);
}

// ── DTOs & Partial Patches Wave 7 (null = giữ nguyên, chống wipe cột khi partial PUT) ──
public class ExchangePointSaveItem
{
    public string ProductCode { get; set; } = "";
    public decimal Qty { get; set; }
}

public class ExchangePointSaveRequest
{
    public string? ExchangeNo { get; set; }
    public string PhoneNumber { get; set; } = "";
    public string? CustomerName { get; set; }
    public string? CustomerAddress { get; set; }
    public string? Remark { get; set; }
    public List<ExchangePointSaveItem> Items { get; set; } = [];
}

public record RptSvNDExchangePointFullResult(
    RptSvNDExchangePoint Master,
    List<RptSvNDExchangePointInstProduct> Products,
    List<RptSvNDExchangePointInstProgram> Programs);

public class InventoryBalancePatch
{
    public decimal? QtyTotalOK { get; set; }
    public decimal? QtyBlockOK { get; set; }
    public decimal? QtyTotalNG { get; set; }
    public decimal? QtyBlockNG { get; set; }
    public string? mp_ProductCodeBase { get; set; }
    public string? mp_ProductCodeUser { get; set; }
    public string? mp_ProductName { get; set; }
    public string? mp_ProductCodeRoot { get; set; }
    public string? mp_ProductNameEN { get; set; }
    public string? mp_FlagLot { get; set; }
    public string? mp_FlagSerial { get; set; }
    public string? mp_ProductType { get; set; }
    public string? mp_UnitCode { get; set; }
    public decimal? mp_ValConvert { get; set; }
    public decimal? Qty { get; set; }
    public decimal? ValMixBase { get; set; }
    public decimal? ValMixBaseDesc { get; set; }
    public decimal? ValMixBaseAfterDesc { get; set; }
    public decimal? TotalValMixBase { get; set; }
    public decimal? TotalValMixBaseDesc { get; set; }
    public decimal? TotalValMixBaseAfterDesc { get; set; }
    public decimal? UPInv { get; set; }
    public decimal? TotalValInv { get; set; }
}

public record LocationOutQtyReq(string InvCode, decimal QtyOut);

public record OrdOrderTempFullResult(OrdOrderTemp Master, List<OrdOrderTempDtl> Details);

public class OrderTempTTXTPatch
{
    public string? PrintTempCode { get; set; }
    public string? FlagTTXT { get; set; }
    public string? ProductCodeEtem { get; set; }
    public string? ProductionLotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ShiftInCode { get; set; }
    public string? KCS { get; set; }
    public string? Remark { get; set; }
}

public class PaymentOrderPatch
{
    public string? PmtMethodType { get; set; }
    public string? PmtPayGateOSCode { get; set; }
    public string? PmtOrdNoPayGate { get; set; }
    public decimal? PmtVal { get; set; }
    public string? PmtStatus { get; set; }
    public string? Remark { get; set; }
}

public partial class InBrandBizService
{
    // ── Wave 7 (1/12 & 2/12): RptSvND_StorePoint & RptSvND_ExchangePoint ──
    public async Task<BizResult<RptSvNDStorePoint>> CreateStorePointAsync(RptSvNDStorePoint input, string actor = "api")
    {
        var phone = (input.PhoneNumber ?? "").Trim();
        var progSys = string.IsNullOrWhiteSpace(input.ProgramNoSys) ? $"PGSYS.{DateTime.UtcNow:yyyyMMddHHmmss}" : input.ProgramNoSys.Trim();
        if (string.IsNullOrWhiteSpace(phone))
            return BizResult<RptSvNDStorePoint>.Bad("ErridInBrand.RptSvND_StorePoint_Add", "Số điện thoại tích điểm không được để trống.");
        if (await db.RptSvNDStorePoints.AnyAsync(x => x.PhoneNumber == phone && x.ProgramNoSys == progSys))
            return BizResult<RptSvNDStorePoint>.Bad("ErridInBrand.RptSvND_StorePoint_CheckDB_StorePointExist", $"Bản ghi tích điểm '{phone}' - '{progSys}' đã tồn tại.");
        if (input.TotalValPoint < 0 || input.TotalValPointUsed < 0 || input.TotalValPointExpired < 0)
            return BizResult<RptSvNDStorePoint>.Bad("ErridInBrand.RptSvND_StorePoint_Add", "Số điểm tích / đã dùng / hết hạn không được âm.");

        var now = UtcNow();
        input.PhoneNumber = phone;
        input.ProgramNoSys = progSys;
        input.ProgramNo ??= progSys;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive ??= "1";
        input.FlagGift ??= "1";
        input.TotalValPointAvail = Math.Max(0, input.TotalValPoint - input.TotalValPointUsed - input.TotalValPointExpired);
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.RptSvNDStorePoints.Add(input);
        await db.SaveChangesAsync();
        return BizResult<RptSvNDStorePoint>.Success(input);
    }

    public async Task<BizResult<RptSvNDExchangePointFullResult>> SaveExchangePointAsync(ExchangePointSaveRequest req, string actor = "api")
    {
        var phone = (req.PhoneNumber ?? "").Trim();
        if (string.IsNullOrWhiteSpace(phone))
            return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidValues", "Cần nhập số điện thoại khách hàng để đổi điểm.");
        var items = req.Items?.Where(i => !string.IsNullOrWhiteSpace(i.ProductCode) && i.Qty > 0).ToList() ?? [];
        if (items.Count == 0)
            return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_AddX_RptSvNDExchangePointInstProductTblNotFound", "Vui lòng chọn ít nhất 1 sản phẩm đổi điểm với số lượng > 0.");

        var exNo = string.IsNullOrWhiteSpace(req.ExchangeNo) ? $"EX-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : req.ExchangeNo.Trim();
        if (await db.RptSvNDExchangePoints.AnyAsync(x => x.ExchangeNo == exNo))
            return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_CheckDB_ExchangePointExist", $"Mã phiếu đổi điểm '{exNo}' đã tồn tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            decimal totalUsed = 0;
            var instProducts = new List<RptSvNDExchangePointInstProduct>();
            foreach (var it in items)
            {
                var pcode = it.ProductCode.Trim();
                var policyDtl = await db.RptSvNDPlcExchangePolicyDtls.FirstOrDefaultAsync(x => x.ProductCode == pcode || x.ProductCodeUser == pcode);
                if (policyDtl == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<RptSvNDExchangePointFullResult>.Missing("ErridInBrand.RptSvND_Plc_ExchangePolicy_CheckDB_ExchangePolicyNotFound", $"Không tìm thấy sản phẩm quy đổi '{pcode}' trong chính sách.");
                }
                if (policyDtl.QtyRemain < it.Qty)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidValues", $"Quà '{policyDtl.ProductName}' chỉ còn {policyDtl.QtyRemain}, không đủ đổi {it.Qty}.");
                }
                var linePoint = it.Qty * policyDtl.ValExchangePoint;
                totalUsed += linePoint;
                policyDtl.QtyRemain -= it.Qty;
                policyDtl.LogLUDTimeUTC = now;
                policyDtl.LogLUBy = actor;
                instProducts.Add(new RptSvNDExchangePointInstProduct
                {
                    ExchangeNo = exNo,
                    ProductCode = policyDtl.ProductCode,
                    OrgID_PD = policyDtl.OrgID_PD ?? "ORG001",
                    NetworkID = policyDtl.NetworkID ?? "NET001",
                    Qty = it.Qty,
                    ValPoint = linePoint,
                    peppdt_ProductCodeUser = policyDtl.ProductCodeUser,
                    peppdt_ProductName = policyDtl.ProductName,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            if (totalUsed <= 0)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidValUsedPoint", "Tổng điểm quy đổi phải > 0.");
            }

            var storePoints = await db.RptSvNDStorePoints
                .Where(x => x.PhoneNumber == phone && x.FlagActive == "1")
                .OrderBy(x => x.ExpiryDTime)
                .ThenBy(x => x.Id)
                .ToListAsync();
            var availTotal = storePoints.Sum(sp => Math.Max(0, sp.TotalValPoint - sp.TotalValPointUsed - sp.TotalValPointExpired));
            if (availTotal < totalUsed)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return BizResult<RptSvNDExchangePointFullResult>.Bad("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", $"Số điểm khả dụng ({availTotal:N0}) của SĐT '{phone}' không đủ để đổi {totalUsed:N0} điểm.");
            }

            // Trừ điểm FIFO theo từng chương trình tích điểm
            var remaining = totalUsed;
            var instPrograms = new List<RptSvNDExchangePointInstProgram>();
            foreach (var sp in storePoints)
            {
                if (remaining <= 0) break;
                var avail = Math.Max(0, sp.TotalValPoint - sp.TotalValPointUsed - sp.TotalValPointExpired);
                if (avail <= 0) continue;
                var deduct = Math.Min(avail, remaining);
                sp.TotalValPointUsed += deduct;
                sp.TotalValPointAvail = Math.Max(0, sp.TotalValPoint - sp.TotalValPointUsed - sp.TotalValPointExpired);
                sp.LogLUDTimeUTC = now;
                sp.LogLUBy = actor;
                remaining -= deduct;

                instPrograms.Add(new RptSvNDExchangePointInstProgram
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

            var master = new RptSvNDExchangePoint
            {
                ExchangeNo = exNo,
                OrgID = "ORG001",
                NetworkID = "NET001",
                PhoneNumber = phone,
                UserID = storePoints.FirstOrDefault()?.UserID ?? $"USR-{phone}",
                CustomerName = req.CustomerName?.Trim(),
                CustomerAddress = req.CustomerAddress?.Trim(),
                ValUsedPoint = totalUsed,
                MST = storePoints.FirstOrDefault()?.MST ?? "0106881234",
                NNTFullName = storePoints.FirstOrDefault()?.NNTFullName ?? "Supe Lâm Thao",
                CreateDTimeUTC = now,
                CreateBy = actor,
                LUDTimeUTC = now,
                LUBy = actor,
                FlagActive = "1",
                Remark = req.Remark?.Trim(),
                ContentType = "WEB",
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };

            db.RptSvNDExchangePoints.Add(master);
            db.RptSvNDExchangePointInstProducts.AddRange(instProducts);
            db.RptSvNDExchangePointInstPrograms.AddRange(instPrograms);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<RptSvNDExchangePointFullResult>.Success(new RptSvNDExchangePointFullResult(master, instProducts, instPrograms));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<bool>> DeleteExchangePointAsync(int id)
    {
        var existing = await db.RptSvNDExchangePoints.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.RptSvND_ExchangePoint_CheckDB_ExchangePointNotFound", "Không tìm thấy phiếu đổi điểm.");
        var prods = await db.RptSvNDExchangePointInstProducts.Where(p => p.ExchangeNo == existing.ExchangeNo).ToListAsync();
        var progs = await db.RptSvNDExchangePointInstPrograms.Where(p => p.ExchangeNo == existing.ExchangeNo).ToListAsync();
        if (prods.Count > 0) db.RptSvNDExchangePointInstProducts.RemoveRange(prods);
        if (progs.Count > 0) db.RptSvNDExchangePointInstPrograms.RemoveRange(progs);
        db.RptSvNDExchangePoints.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 7 (8/12): InvF_InventoryOut/TabXacThuc (InvF_InventoryOutQR) ──
    public async Task<BizResult<InvFInventoryOutQR>> AddInventoryOutQRAsync(InvFInventoryOutQR input, string actor = "api")
    {
        var invOutNo = (input.IF_InvOutNo ?? "").Trim();
        var qrCode = (input.QRCode ?? "").Trim();
        var qrType = string.IsNullOrWhiteSpace(input.QRType) ? "TEM" : input.QRType.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(invOutNo))
            return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");
        if (string.IsNullOrWhiteSpace(qrCode))
            return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRNotFound", "Mã xác thực (QRCode) không được để trống.");
        if (qrType is not ("TEM" or "CARTON" or "BOX"))
            return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRTbl_InvalidQRType", "Loại mã xác thực phải là TEM, CARTON hoặc BOX.");

        if (!await db.InventoryOuts.AnyAsync(x => x.IF_InvOutNo == invOutNo))
            return BizResult<InvFInventoryOutQR>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{invOutNo}'.");
        if (await db.InvFInventoryOutQRs.AnyAsync(x => x.IF_InvOutNo == invOutNo && x.QRCode == qrCode))
            return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRNotFound", $"Mã xác thực '{qrCode}' đã tồn tại trong phiếu '{invOutNo}'.");

        var pcode = (input.ProductCode ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(pcode))
        {
            var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pcode || p.Code == pcode || p.ProductCodeUser == pcode);
            if (prd != null)
            {
                input.ProductCode = prd.ProductCode ?? prd.Code;
                input.mp_ProductCodeUser ??= prd.ProductCodeUser ?? prd.Code;
                input.mp_ProductName ??= prd.ProductName ?? prd.Name;
            }
        }
        else
        {
            input.ProductCode = "PRD.SP001";
        }

        input.IF_InvOutNo = invOutNo;
        input.QRCode = qrCode;
        input.QRType = qrType;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.InvFInventoryOutQRs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOutQR>.Success(input);
    }

    public async Task<BizResult<bool>> DeleteInventoryOutQRAsync(int id)
    {
        var existing = await db.InvFInventoryOutQRs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_DelQRCode_InventoryOutQRNotFound", "Không tìm thấy mã xác thực xuất kho.");
        db.InvFInventoryOutQRs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 7 (10/12 & 11/12): ShowTonKho & ShowTonKhoPhanBo (Inv_InventoryBalance) ──
    public async Task<BizResult<InvInventoryBalance>> UpsertInventoryBalanceAsync(InvInventoryBalance input, string actor = "api")
    {
        var invCode = (input.InvCode ?? "").Trim();
        var prodCode = (input.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", "Mã kho không được để trống.");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Mst_Product_CheckDB_ProductCodeNotFound", "Mã hàng hóa không được để trống.");
        if (input.QtyTotalOK < 0 || input.QtyBlockOK < 0 || input.QtyTotalNG < 0 || input.QtyBlockNG < 0)
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng tồn kho không được âm.");

        var now = UtcNow();
        var existing = await db.InvInventoryBalances.FirstOrDefaultAsync(x => x.InvCode == invCode && x.ProductCode == prodCode);
        if (existing != null)
        {
            existing.QtyTotalOK = input.QtyTotalOK;
            existing.QtyBlockOK = input.QtyBlockOK;
            existing.QtyAvailOK = Math.Max(0, input.QtyTotalOK - input.QtyBlockOK);
            existing.QtyTotalNG = input.QtyTotalNG;
            existing.QtyBlockNG = input.QtyBlockNG;
            existing.QtyAvailNG = Math.Max(0, input.QtyTotalNG - input.QtyBlockNG);
            if (!string.IsNullOrWhiteSpace(input.mp_ProductName)) existing.mp_ProductName = input.mp_ProductName.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_ProductCodeRoot)) existing.mp_ProductCodeRoot = input.mp_ProductCodeRoot.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_ProductNameEN)) existing.mp_ProductNameEN = input.mp_ProductNameEN.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_FlagLot)) existing.mp_FlagLot = input.mp_FlagLot.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_FlagSerial)) existing.mp_FlagSerial = input.mp_FlagSerial.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_ProductType)) existing.mp_ProductType = input.mp_ProductType.Trim();
            if (!string.IsNullOrWhiteSpace(input.mp_UnitCode)) existing.mp_UnitCode = input.mp_UnitCode.Trim();
            if (input.mp_ValConvert > 0) existing.mp_ValConvert = input.mp_ValConvert;
            existing.Qty = input.Qty;
            existing.ValMixBase = input.ValMixBase;
            existing.ValMixBaseDesc = input.ValMixBaseDesc;
            existing.ValMixBaseAfterDesc = input.ValMixBaseAfterDesc;
            existing.TotalValMixBase = input.TotalValMixBase;
            existing.TotalValMixBaseDesc = input.TotalValMixBaseDesc;
            existing.TotalValMixBaseAfterDesc = input.TotalValMixBaseAfterDesc;
            existing.UPInv = input.UPInv;
            existing.TotalValInv = input.TotalValInv;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<InvInventoryBalance>.Success(existing);
        }

        var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prodCode || p.Code == prodCode);
        input.InvCode = invCode;
        input.ProductCode = prd?.ProductCode ?? prodCode;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.QtyAvailOK = Math.Max(0, input.QtyTotalOK - input.QtyBlockOK);
        input.QtyAvailNG = Math.Max(0, input.QtyTotalNG - input.QtyBlockNG);
        input.mp_ProductCodeBase ??= prd?.ProductCodeBase ?? input.ProductCode;
        input.mp_ProductCodeUser ??= prd?.ProductCodeUser ?? prd?.Code;
        input.mp_ProductName ??= prd?.ProductName ?? prd?.Name;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.InvInventoryBalances.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalance>.Success(input);
    }

    public async Task<BizResult<InvInventoryBalance>> UpdateInventoryBalanceAsync(int id, InventoryBalancePatch patch, string actor = "api")
    {
        var existing = await db.InvInventoryBalances.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvInventoryBalance>.Missing("ErridInBrand.Inv_InventoryBalance_Get", "Không tìm thấy bản ghi tồn kho.");
        if ((patch.QtyTotalOK.HasValue && patch.QtyTotalOK.Value < 0)
            || (patch.QtyBlockOK.HasValue && patch.QtyBlockOK.Value < 0)
            || (patch.QtyTotalNG.HasValue && patch.QtyTotalNG.Value < 0)
            || (patch.QtyBlockNG.HasValue && patch.QtyBlockNG.Value < 0))
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng tồn kho không được âm.");

        if (patch.QtyTotalOK.HasValue) existing.QtyTotalOK = patch.QtyTotalOK.Value;
        if (patch.QtyBlockOK.HasValue) existing.QtyBlockOK = patch.QtyBlockOK.Value;
        if (patch.QtyTotalNG.HasValue) existing.QtyTotalNG = patch.QtyTotalNG.Value;
        if (patch.QtyBlockNG.HasValue) existing.QtyBlockNG = patch.QtyBlockNG.Value;
        if (patch.mp_ProductCodeBase != null) existing.mp_ProductCodeBase = patch.mp_ProductCodeBase.Trim();
        if (patch.mp_ProductCodeUser != null) existing.mp_ProductCodeUser = patch.mp_ProductCodeUser.Trim();
        if (patch.mp_ProductName != null) existing.mp_ProductName = patch.mp_ProductName.Trim();
        if (patch.mp_ProductCodeRoot != null) existing.mp_ProductCodeRoot = patch.mp_ProductCodeRoot.Trim();
        if (patch.mp_ProductNameEN != null) existing.mp_ProductNameEN = patch.mp_ProductNameEN.Trim();
        if (patch.mp_FlagLot != null) existing.mp_FlagLot = patch.mp_FlagLot.Trim();
        if (patch.mp_FlagSerial != null) existing.mp_FlagSerial = patch.mp_FlagSerial.Trim();
        if (patch.mp_ProductType != null) existing.mp_ProductType = patch.mp_ProductType.Trim();
        if (patch.mp_UnitCode != null) existing.mp_UnitCode = patch.mp_UnitCode.Trim();
        if (patch.mp_ValConvert.HasValue && patch.mp_ValConvert.Value > 0) existing.mp_ValConvert = patch.mp_ValConvert.Value;
        if (patch.Qty.HasValue) existing.Qty = patch.Qty.Value;
        if (patch.ValMixBase.HasValue) existing.ValMixBase = patch.ValMixBase.Value;
        if (patch.ValMixBaseDesc.HasValue) existing.ValMixBaseDesc = patch.ValMixBaseDesc.Value;
        if (patch.ValMixBaseAfterDesc.HasValue) existing.ValMixBaseAfterDesc = patch.ValMixBaseAfterDesc.Value;
        if (patch.TotalValMixBase.HasValue) existing.TotalValMixBase = patch.TotalValMixBase.Value;
        if (patch.TotalValMixBaseDesc.HasValue) existing.TotalValMixBaseDesc = patch.TotalValMixBaseDesc.Value;
        if (patch.TotalValMixBaseAfterDesc.HasValue) existing.TotalValMixBaseAfterDesc = patch.TotalValMixBaseAfterDesc.Value;
        if (patch.UPInv.HasValue) existing.UPInv = patch.UPInv.Value;
        if (patch.TotalValInv.HasValue) existing.TotalValInv = patch.TotalValInv.Value;

        existing.QtyAvailOK = Math.Max(0, existing.QtyTotalOK - existing.QtyBlockOK);
        existing.QtyAvailNG = Math.Max(0, existing.QtyTotalNG - existing.QtyBlockNG);
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalance>.Success(existing);
    }

    public async Task<BizResult<decimal>> AllocateOutStockByLocationsAsync(string ifInvOutNo, string productCode, List<LocationOutQtyReq> allocations, string actor = "api")
    {
        var outNo = (ifInvOutNo ?? "").Trim();
        var pCode = (productCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(outNo))
            return BizResult<decimal>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");
        if (string.IsNullOrWhiteSpace(pCode))
            return BizResult<decimal>.Bad("ErridInBrand.Mst_Product_CheckDB_ProductCodeNotFound", "Mã hàng hóa không được để trống.");
        if (!await db.InventoryOuts.AnyAsync(x => x.IF_InvOutNo == outNo))
            return BizResult<decimal>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{outNo}'.");

        var valid = allocations?.Where(a => !string.IsNullOrWhiteSpace(a.InvCode)).ToList() ?? [];
        if (valid.Count == 0 || valid.All(a => a.QtyOut <= 0))
            return BizResult<decimal>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_QtyAllZero", "Tổng số lượng phân bổ xuất phải > 0.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var invList = new List<string>();
            decimal sumOut = 0;
            var now = UtcNow();
            foreach (var a in valid)
            {
                if (a.QtyOut < 0)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<decimal>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng xuất không được âm.");
                }
                if (a.QtyOut == 0) continue;
                var invCode = a.InvCode.Trim();
                var bal = await db.InvInventoryBalances.FirstOrDefaultAsync(b => b.InvCode == invCode && (b.ProductCode == pCode || b.mp_ProductCodeBase == pCode));
                if (bal == null || bal.QtyTotalOK < a.QtyOut)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<decimal>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng xuất ({a.QtyOut}) tại vị trí '{invCode}' vượt quá tồn kho ({bal?.QtyTotalOK ?? 0}).");
                }
                invList.Add(invCode);
                sumOut += a.QtyOut;
            }

            var dtl = await db.InventoryOutDtls.FirstOrDefaultAsync(d => d.IF_InvOutNo == outNo && d.ProductCode == pCode);
            if (dtl != null)
            {
                dtl.InvCodeOutActual = invList.FirstOrDefault();
                dtl.ListInvCodeOutActual = string.Join(", ", invList);
                dtl.Qty = sumOut;
                dtl.ValOut = sumOut * dtl.UPOut;
                dtl.ValOutAfterDesc = Math.Max(0, dtl.ValOut - sumOut * dtl.UPOutDesc);
                dtl.LogLUDTimeUTC = now;
                dtl.LogLUBy = actor;
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<decimal>.Success(sumOut);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── Wave 7 (5/12, 7/12, 9/12): Ord_OrderTempDtl, TTXT, Pmt_PaymentOrder ──
    public async Task<BizResult<OrdOrderTempFullResult>> SaveOrderTempDtlsAsync(string orderSRNoSys, List<OrdOrderTempDtl> lines, string? estimatedDeliverDate, string? remark, string actor = "api")
    {
        var sysNo = (orderSRNoSys ?? "").Trim();
        if (string.IsNullOrWhiteSpace(sysNo))
            return BizResult<OrdOrderTempFullResult>.Bad("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Số đơn hàng hệ thống không được để trống.");
        var master = await db.OrdOrderTemps.FirstOrDefaultAsync(x => x.OrderSRNoSys == sysNo);
        if (master == null)
            return BizResult<OrdOrderTempFullResult>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", $"Không tìm thấy đơn đặt tem '{sysNo}'.");

        var validLines = lines?.Where(l => !string.IsNullOrWhiteSpace(l.ProductCode)).ToList() ?? [];
        if (validLines.Count == 0)
            return BizResult<OrdOrderTempFullResult>.Bad("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Đơn đặt tem phải có ít nhất 1 dòng mẫu tem.");
        foreach (var l in validLines)
        {
            if (l.QtyOrd <= 0 || l.UPOrd < 0 || l.UPDc < 0)
                return BizResult<OrdOrderTempFullResult>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", $"Số lượng/đơn giá mẫu tem '{l.ProductCode}' không hợp lệ.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var old = await db.OrdOrderTempDtls.Where(d => d.OrderSRNoSys == sysNo).ToListAsync();
            if (old.Count > 0) db.OrdOrderTempDtls.RemoveRange(old);

            var saved = new List<OrdOrderTempDtl>();
            decimal sumAppr = 0, sumDc = 0, sumAfter = 0;
            foreach (var l in validLines)
            {
                var qty = l.QtyAppr > 0 ? l.QtyAppr : l.QtyOrd;
                var up = l.UPAppr > 0 ? l.UPAppr : l.UPOrd;
                var tp = qty * up;
                var dc = qty * l.UPDc;
                var after = Math.Max(0, tp - dc + l.UPDiffer * qty);
                var row = new OrdOrderTempDtl
                {
                    OrderSRNoSys = sysNo,
                    OrgID = master.OrgID ?? "ORG001",
                    NetworkID = master.NetworkID ?? "NET001",
                    ProductCode = l.ProductCode.Trim(),
                    ProductName = l.ProductName?.Trim() ?? l.ProductCode.Trim(),
                    UnitCode = l.UnitCode ?? "TEM",
                    UnitName = l.UnitName ?? "Tem",
                    QtyOrd = l.QtyOrd,
                    QtyAppr = qty,
                    UPPrdPrice = up,
                    UPOrd = up,
                    UPAppr = up,
                    UPDc = l.UPDc,
                    UPRateDc = l.UPRateDc,
                    TPOrd = tp,
                    TPAppr = tp,
                    TPDc = dc,
                    VATRateCode = l.VATRateCode?.Trim(),
                    VATRate = l.VATRate,
                    UPDiffer = l.UPDiffer,
                    TaxDiffer = l.TaxDiffer,
                    TPApprAfterDiffer = after,
                    ValReceipt = l.ValReceipt,
                    TPDifferReturn = l.TPDifferReturn,
                    UPActual = l.UPActual > 0 ? l.UPActual : up,
                    TPCalcCommision = l.TPCalcCommision,
                    CommissionRate = l.CommissionRate,
                    ValCommission = l.ValCommission,
                    UPInvoice = l.UPInvoice,
                    ProductImagePath = l.ProductImagePath?.Trim(),
                    CurrencyCode = master.CurrencyCode ?? "VND",
                    ExchangeRate = master.ExchangeRate > 0 ? master.ExchangeRate : 1,
                    OrderStatusDtl = "PENDING",
                    PrintTempCode = l.PrintTempCode ?? l.ProductCode.Trim(),
                    FlagTTXT = l.FlagTTXT is "1" ? "1" : "0",
                    ProductCodeEtem = l.ProductCodeEtem?.Trim(),
                    ProductionLotNo = l.ProductionLotNo?.Trim(),
                    ProductionDate = l.ProductionDate?.Trim(),
                    ShiftInCode = l.ShiftInCode?.Trim(),
                    KCS = l.KCS?.Trim(),
                    Remark = l.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.OrdOrderTempDtls.Add(row);
                saved.Add(row);
                sumAppr += tp;
                sumDc += dc;
                sumAfter += after;
            }

            if (!string.IsNullOrWhiteSpace(estimatedDeliverDate)) master.EstimatedDeliverDate = estimatedDeliverDate.Trim();
            if (remark != null) master.Remark = remark.Trim();
            master.TotalValOrderAppr = sumAppr;
            master.TotalValOrderDc = sumDc;
            master.TotalValOrderApprAfterDiffer = sumAfter;
            master.TotalValReceivables = sumAfter;
            master.TotalValRemain = Math.Max(0, sumAfter - master.TotalValPmt);
            master.PaymentStatus = master.TotalValRemain <= 0 && sumAfter > 0 ? "PAID" : (master.TotalValPmt > 0 ? "PARTIAL" : "PENDING");
            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<OrdOrderTempFullResult>.Success(new OrdOrderTempFullResult(master, saved));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<OrdOrderTempDtl>> UpdateOrderTempTTXTAsync(int dtlId, OrderTempTTXTPatch patch, string actor = "api")
    {
        var existing = await db.OrdOrderTempDtls.FirstOrDefaultAsync(x => x.Id == dtlId);
        if (existing == null)
            return BizResult<OrdOrderTempDtl>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy chi tiết mẫu tem trong đơn hàng.");

        if (patch.FlagTTXT != null) existing.FlagTTXT = patch.FlagTTXT is "1" or "true" ? "1" : "0";
        if (patch.PrintTempCode != null) existing.PrintTempCode = patch.PrintTempCode.Trim();
        if (patch.ProductCodeEtem != null) existing.ProductCodeEtem = patch.ProductCodeEtem.Trim();
        if (patch.ProductionLotNo != null) existing.ProductionLotNo = patch.ProductionLotNo.Trim();
        if (patch.ProductionDate != null) existing.ProductionDate = patch.ProductionDate.Trim();
        if (patch.ShiftInCode != null) existing.ShiftInCode = patch.ShiftInCode.Trim();
        if (patch.KCS != null) existing.KCS = patch.KCS.Trim();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTempDtl>.Success(existing);
    }

    public async Task<BizResult<PmtPaymentOrder>> CreatePaymentOrderAsync(PmtPaymentOrder input, string actor = "api")
    {
        var orderNoSys = (input.OrderNoSys ?? "").Trim();
        var method = string.IsNullOrWhiteSpace(input.PmtMethodType) ? "TTSAU" : input.PmtMethodType.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(orderNoSys))
            return BizResult<PmtPaymentOrder>.Bad("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Số đơn hàng hệ thống không được để trống.");
        if (method is not ("TTSAU" or "BANK"))
            return BizResult<PmtPaymentOrder>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidPaymentType", "Phương thức thanh toán phải là TTSAU hoặc BANK.");
        if (input.PmtVal < 0)
            return BizResult<PmtPaymentOrder>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Số tiền thanh toán không được âm.");

        var order = await db.OrdOrderTemps.FirstOrDefaultAsync(x => x.OrderSRNoSys == orderNoSys);
        if (order == null)
            return BizResult<PmtPaymentOrder>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", $"Không tìm thấy đơn hàng '{orderNoSys}'.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var pmtNo = string.IsNullOrWhiteSpace(input.PmtOrdNoSys) ? $"PMT-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : input.PmtOrdNoSys.Trim();
            input.PmtOrdNoSys = pmtNo;
            input.OrderNoSys = orderNoSys;
            input.OrderNo ??= order.OrderNo;
            input.OrderSysType ??= "ORDERTEMP";
            input.PmtMethodType = method;
            input.NetworkID ??= order.NetworkID ?? "NET001";
            input.OrgID ??= order.OrgID ?? "ORG001";
            input.CustomerCodeSysUser ??= order.CustomerCodeSys;
            input.CustomerCodeUser ??= order.CustomerCode;
            input.CustomerNameUser ??= order.CustomerName;
            input.PmtStatus = method == "BANK" && input.PmtVal > 0 ? "APPROVE" : (input.PmtVal > 0 ? "PARTIAL" : "PENDING");
            input.CreateDTimeUTC ??= now;
            input.CreateBy ??= actor;
            input.LogLUDTimeUTC = now;
            input.LogLUBy = actor;
            db.PmtPaymentOrders.Add(input);

            // Cập nhật lại tổng đã thanh toán & còn lại của đơn đặt tem
            order.PaymentMethodCode = method;
            order.TotalValPmt += input.PmtVal;
            order.TotalValRemain = Math.Max(0, order.TotalValReceivables - order.TotalValPmt);
            order.PaymentStatus = order.TotalValRemain <= 0 && order.TotalValReceivables > 0 ? "PAID" : (order.TotalValPmt > 0 ? "PARTIAL" : "PENDING");
            order.LogLUDTimeUTC = now;
            order.LogLUBy = actor;

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<PmtPaymentOrder>.Success(input);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<PmtPaymentOrder>> UpdatePaymentOrderAsync(int id, PaymentOrderPatch patch, string actor = "api")
    {
        var existing = await db.PmtPaymentOrders.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<PmtPaymentOrder>.Missing("ErridInBrand.Mst_PaymentType_CheckDB_PaymentTypeNotFound", "Không tìm thấy phiếu thanh toán.");
        if (patch.PmtVal.HasValue && patch.PmtVal.Value < 0)
            return BizResult<PmtPaymentOrder>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Số tiền thanh toán không được âm.");
        if (patch.PmtMethodType != null && patch.PmtMethodType.Trim().ToUpperInvariant() is not ("TTSAU" or "BANK"))
            return BizResult<PmtPaymentOrder>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidPaymentType", "Phương thức thanh toán phải là TTSAU hoặc BANK.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            if (patch.PmtMethodType != null) existing.PmtMethodType = patch.PmtMethodType.Trim().ToUpperInvariant();
            if (patch.PmtPayGateOSCode != null) existing.PmtPayGateOSCode = patch.PmtPayGateOSCode.Trim();
            if (patch.PmtOrdNoPayGate != null) existing.PmtOrdNoPayGate = patch.PmtOrdNoPayGate.Trim();
            if (patch.PmtVal.HasValue) existing.PmtVal = patch.PmtVal.Value;
            if (patch.PmtStatus != null) existing.PmtStatus = patch.PmtStatus.Trim().ToUpperInvariant();
            if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

            existing.LUDTimeUTC = now;
            existing.LUBy = actor;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();

            if ((patch.PmtVal.HasValue || patch.PmtStatus != null) && !string.IsNullOrWhiteSpace(existing.OrderNoSys))
            {
                var order = await db.OrdOrderTemps.FirstOrDefaultAsync(x => x.OrderSRNoSys == existing.OrderNoSys);
                if (order != null)
                {
                    var totalPaidList = await db.PmtPaymentOrders
                        .Where(p => p.OrderNoSys == existing.OrderNoSys && p.PmtStatus != "CANCEL")
                        .Select(p => p.PmtVal)
                        .ToListAsync();
                    var totalPaid = totalPaidList.Sum();
                    order.TotalValPmt = totalPaid;
                    order.TotalValRemain = Math.Max(0, order.TotalValReceivables - totalPaid);
                    order.PaymentStatus = order.TotalValRemain <= 0 && order.TotalValReceivables > 0
                        ? "PAID"
                        : (totalPaid > 0 ? "PARTIAL" : "PENDING");
                    order.LogLUDTimeUTC = now;
                    order.LogLUBy = actor;
                    await db.SaveChangesAsync();
                }
            }

            await tx.CommitAsync();
            return BizResult<PmtPaymentOrder>.Success(existing);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── Wave 7 (12/12): InvF_InventoryInFG/ShowPopupSerial ──
    public async Task<BizResult<InvFInventoryInFGInstSerial>> CreateInFGSerialAsync(InvFInventoryInFGInstSerial input, string actor = "api")
    {
        var fgNo = (input.IF_InvInFGNo ?? "").Trim();
        var part = (input.PartCode ?? "").Trim();
        var serial = (input.SerialNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fgNo))
            return BizResult<InvFInventoryInFGInstSerial>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvalidIF_InvInFGNo", "Số phiếu nhập kho TP không được để trống.");
        if (string.IsNullOrWhiteSpace(part))
            return BizResult<InvFInventoryInFGInstSerial>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvF_InventoryInFGInstSerialNotFound", "Mã sản phẩm không được để trống.");
        if (string.IsNullOrWhiteSpace(serial))
            return BizResult<InvFInventoryInFGInstSerial>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvF_InventoryInFGInstSerialNotFound", "Mã Serial / Barcode không được để trống.");
        if (await db.InvFInventoryInFGInstSerials.AnyAsync(x => x.IF_InvInFGNo == fgNo && x.SerialNo == serial))
            return BizResult<InvFInventoryInFGInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstSerialTbl_SerialNoExistDtl", $"Barcode '{serial}' đã tồn tại trong phiếu '{fgNo}'.");

        input.IF_InvInFGNo = fgNo;
        input.PartCode = part;
        input.SerialNo = serial;
        input.IF_InvInFGISStatus ??= "PENDING";
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.InvFInventoryInFGInstSerials.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInFGInstSerial>.Success(input);
    }

    public async Task<BizResult<bool>> DeleteInFGSerialAsync(int id)
    {
        var existing = await db.InvFInventoryInFGInstSerials.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryInFG_Save_InvF_InventoryInFGInstSerialNotFound", "Không tìm thấy Barcode nhập kho thành phẩm.");
        db.InvFInventoryInFGInstSerials.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }
}
