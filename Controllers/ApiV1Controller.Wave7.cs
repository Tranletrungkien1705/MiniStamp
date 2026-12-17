using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

[Authorize]
public partial class ApiV1Controller
{
    // ── 1/12 & 2/12: RptSvND_StorePoint & RptSvND_ExchangePoint ─────────────
    private static object ProjectStorePoint(RptSvNDStorePoint x) => new
    {
        x.Id, x.PhoneNumber, x.ProgramNoSys, x.OrgID, x.ProgramNo, x.NetworkID, x.UserID,
        x.TotalValPoint, x.TotalValPointUsed, x.TotalValPointExpired,
        totalValPointNotUsed = Math.Max(0, x.TotalValPoint - x.TotalValPointUsed - x.TotalValPointExpired),
        x.TotalValPointAvail, x.ExpiryDTime, x.FlagActive, x.FlagGift, x.Remark,
        x.LogLUDTimeUTC, x.LogLUBy, x.ProductID, x.ProductCode, x.OrgID_PD,
        x.WarrantyNo, x.WarrantyDTimeUTC, x.WarrantyBy, x.WarrantyGPSLat, x.WarrantyGPSLong, x.WarrantyIPAddress,
        x.MST, x.NNTFullName, x.NNTLogoFilePath
    };

    private static object ProjectExchangePoint(RptSvNDExchangePoint x) => new
    {
        x.Id, x.ExchangeNo, x.OrgID, x.NetworkID, x.PhoneNumber, x.UserID,
        x.CustomerName, x.CustomerAddress, x.ValUsedPoint, x.MST, x.NNTFullName,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.FlagActive,
        x.Remark, x.LogLUDTimeUTC, x.LogLUBy, x.ContentType
    };

    [HttpGet("store-points")]
    public async Task<IActionResult> StorePoints([FromQuery] string? phoneNumber, [FromQuery] string? programNo)
    {
        var q = db.RptSvNDStorePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phoneNumber)) q = q.Where(x => x.PhoneNumber == phoneNumber.Trim());
        if (!string.IsNullOrWhiteSpace(programNo)) q = q.Where(x => x.ProgramNo != null && EF.Functions.Like(x.ProgramNo, $"%{programNo.Trim()}%"));
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectStorePoint));
    }

    [HttpPost("store-points")]
    public async Task<IActionResult> CreateStorePoint([FromBody] RptSvNDStorePoint input)
        => FromBiz(await biz.CreateStorePointAsync(input, "api"), ProjectStorePoint);

    [HttpGet("exchange-points")]
    public async Task<IActionResult> ExchangePoints([FromQuery] string? phoneNumber)
    {
        var q = db.RptSvNDExchangePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phoneNumber)) q = q.Where(x => x.PhoneNumber == phoneNumber.Trim());
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectExchangePoint));
    }

    [HttpGet("exchange-points/{id:int}")]
    public async Task<IActionResult> GetExchangePoint(int id)
    {
        var m = await db.RptSvNDExchangePoints.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound(new { errorCode = "ErridInBrand.RptSvND_ExchangePoint_CheckDB_ExchangePointNotFound" });
        var prods = await db.RptSvNDExchangePointInstProducts.AsNoTracking().Where(p => p.ExchangeNo == m.ExchangeNo).ToListAsync();
        var progs = await db.RptSvNDExchangePointInstPrograms.AsNoTracking().Where(p => p.ExchangeNo == m.ExchangeNo).ToListAsync();
        return Ok(new { master = ProjectExchangePoint(m), products = prods, programs = progs });
    }

    [HttpPost("exchange-points")]
    public async Task<IActionResult> SaveExchangePoint([FromBody] ExchangePointSaveRequest req)
        => FromBiz(await biz.SaveExchangePointAsync(req, "api"), r => new { master = ProjectExchangePoint(r.Master), products = r.Products, programs = r.Programs });

    [HttpDelete("exchange-points/{id:int}")]
    public async Task<IActionResult> DeleteExchangePoint(int id)
        => FromBiz(await biz.DeleteExchangePointAsync(id), ok => new { ok });

    // ── 8/12: InvF_InventoryOut/TabXacThuc (InvF_InventoryOutQR) ────────────
    private static object ProjectOutQR(InvFInventoryOutQR x) => new
    {
        x.Id, x.IF_InvOutNo, x.OrgID, x.IF_InvInNo, x.QRCode, x.NetworkID,
        x.ProductCode, x.BoxNo, x.CanNo, x.QRType, x.LogLUDTimeUTC, x.LogLUBy,
        x.mp_ProductCodeUser, x.mp_ProductName
    };

    [HttpGet("inventory-out-qrs")]
    public async Task<IActionResult> InventoryOutQRs([FromQuery] string? ifInvOutNo, [FromQuery] string? qrCode)
    {
        var q = db.InvFInventoryOutQRs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) q = q.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        if (!string.IsNullOrWhiteSpace(qrCode)) q = q.Where(x => EF.Functions.Like(x.QRCode, $"%{qrCode.Trim()}%"));
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectOutQR));
    }

    [HttpPost("inventory-out-qrs")]
    public async Task<IActionResult> AddInventoryOutQR([FromBody] InvFInventoryOutQR input)
        => FromBiz(await biz.AddInventoryOutQRAsync(input, "api"), ProjectOutQR);

    [HttpDelete("inventory-out-qrs/{id:int}")]
    public async Task<IActionResult> DeleteInventoryOutQR(int id)
        => FromBiz(await biz.DeleteInventoryOutQRAsync(id), ok => new { ok });

    // ── 4/12: InvF_InventoryOut/ComboAppr ───────────────────────────────────
    [HttpGet("inventory-out-combos")]
    public async Task<IActionResult> InventoryOutCombos([FromQuery] string? ifInvOutNo, [FromQuery] string? productCodeRoot)
    {
        var q = db.InventoryOutDtls.AsNoTracking().Where(x => x.ProductType == "COMBO" || (x.ProductCodeRoot != null && x.ProductCodeRoot != x.ProductCode));
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) q = q.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCodeRoot)) q = q.Where(x => x.ProductCodeRoot == productCodeRoot.Trim());
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows);
    }

    // ── 10/12 & 11/12: ShowTonKho & ShowTonKhoPhanBo (Inv_InventoryBalance) ─
    private static object ProjectBalance(InvInventoryBalance x) => new
    {
        x.Id, x.OrgID, x.InvCode, x.ProductCode, x.NetworkID,
        x.QtyTotalOK, x.QtyBlockOK, x.QtyAvailOK,
        x.QtyTotalNG, x.QtyBlockNG, x.QtyAvailNG,
        x.LogLUDTimeUTC, x.LogLUBy,
        x.mp_ProductCodeBase, x.mp_ProductCodeUser, x.mp_ProductName,
        x.mp_ProductCodeRoot, x.mp_ProductNameEN, x.mp_FlagLot, x.mp_FlagSerial,
        x.mp_ProductType, x.mp_UnitCode, x.mp_ValConvert,
        x.Qty, x.ValMixBase, x.ValMixBaseDesc, x.ValMixBaseAfterDesc,
        x.TotalValMixBase, x.TotalValMixBaseDesc, x.TotalValMixBaseAfterDesc,
        x.UPInv, x.TotalValInv
    };

    [HttpGet("inventory-balances")]
    public async Task<IActionResult> InventoryBalances([FromQuery] string? productCode, [FromQuery] string? invCode)
    {
        var q = db.InvInventoryBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode)) q = q.Where(x => x.ProductCode == productCode.Trim() || x.mp_ProductCodeBase == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(invCode)) q = q.Where(x => x.InvCode == invCode.Trim());
        var rows = await q.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).ToListAsync();
        return Ok(rows.Select(ProjectBalance));
    }

    [HttpPost("inventory-balances")]
    public async Task<IActionResult> UpsertInventoryBalance([FromBody] InvInventoryBalance input)
        => FromBiz(await biz.UpsertInventoryBalanceAsync(input, "api"), ProjectBalance);

    [HttpPut("inventory-balances/{id:int}")]
    public async Task<IActionResult> UpdateInventoryBalance(int id, [FromBody] InventoryBalancePatch patch)
        => FromBiz(await biz.UpdateInventoryBalanceAsync(id, patch, "api"), ProjectBalance);

    [HttpPost("inventory-balances/allocate")]
    public async Task<IActionResult> AllocateOutStock([FromBody] AllocateStockReq req)
        => FromBiz(await biz.AllocateOutStockByLocationsAsync(req.IF_InvOutNo ?? "", req.ProductCode ?? "", req.Allocations ?? [], "api"), sum => new { ok = true, allocatedQty = sum });

    // ── 5/12, 7/12, 9/12: Ord_OrderTempDtl, TTXT, Pmt_PaymentOrder ──────────
    private static object ProjectOrderTempDtl(OrdOrderTempDtl d) => new
    {
        d.Id, d.OrderSRNoSys, d.OrgID, d.ProductCode, d.NetworkID, d.ProductName, d.UnitCode, d.UnitName,
        d.QtyOrd, d.QtyAppr, d.UPPrdPrice, d.UPOrd, d.UPAppr, d.UPDc, d.UPRateDc, d.TPOrd, d.TPAppr, d.TPDc,
        d.VATRateCode, d.VATRate, d.UPDiffer, d.TaxDiffer, d.TPApprAfterDiffer, d.ValReceipt, d.TPDifferReturn,
        d.UPActual, d.TPCalcCommision, d.CommissionRate, d.ValCommission, d.UPInvoice, d.CurrencyCode, d.ExchangeRate,
        d.OrderStatusDtl, d.Remark, d.LogLUDTimeUTC, d.LogLUBy, d.ProductImagePath,
        d.PrintTempCode, d.FlagTTXT, d.ProductCodeEtem, d.ProductionLotNo, d.ProductionDate, d.ShiftInCode, d.KCS
    };

    private static object ProjectPaymentOrder(PmtPaymentOrder p) => new
    {
        p.Id, p.PmtOrdNoSys, p.NetworkID, p.OrgID, p.CustomerCodeSysUser, p.CustomerCodeUser, p.CustomerNameUser,
        p.PmtOrdType, p.PmtOrdNoPayGate, p.PmtPayGateOSCode, p.PmtMethodType, p.OrderNoSys, p.OrderNo, p.OrderSysType,
        p.UserCodeOwner, p.PmtVal, p.CurrencyCode, p.ExchangeRate, p.CreateDTimeUTC, p.CreateBy,
        p.CreateByCustomerCodeSys, p.CreateByCustomerCode, p.CreateByCustomerName,
        p.LUDTimeUTC, p.LUBy, p.LUByCustomerCodeSys, p.LUByCustomerCode, p.LUByCustomerName,
        p.ProcessDTimeUTC, p.ProcessBy, p.ProcessByCustomerCodeSys, p.ProcessByCustomerCode, p.ProcessByCustomerName,
        p.ApprDTimeUTC, p.ApprBy, p.ApprByCustomerCodeSys, p.ApprByCustomerCode, p.ApprByCustomerName,
        p.CancelDTimeUTC, p.CancelBy, p.CancelByCustomerCodeSys, p.CancelByCustomerCode, p.CancelByCustomerName,
        p.PmtStatus, p.Remark, p.LogLUDTimeUTC, p.LogLUBy,
        p.mc_CustomerCodeSys, p.mc_CustomerCode, p.mc_CustomerName, p.mc_MST
    };

    [HttpGet("order-temp-dtls")]
    public async Task<IActionResult> OrderTempDtls([FromQuery] string? orderSRNoSys)
    {
        var q = db.OrdOrderTempDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderSRNoSys)) q = q.Where(x => x.OrderSRNoSys == orderSRNoSys.Trim());
        var rows = await q.OrderBy(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectOrderTempDtl));
    }

    [HttpPost("order-temp-dtls/save")]
    public async Task<IActionResult> SaveOrderTempDtls([FromBody] OrderTempDtlsSaveReq req)
        => FromBiz(await biz.SaveOrderTempDtlsAsync(req.OrderSRNoSys ?? "", req.Lines ?? [], req.EstimatedDeliverDate, req.Remark, "api"),
            r => new { master = ProjectOrderTemp(r.Master), details = r.Details.Select(ProjectOrderTempDtl) });

    [HttpPut("order-temp-dtls/{id:int}/ttxt")]
    public async Task<IActionResult> UpdateOrderTempTTXT(int id, [FromBody] OrderTempTTXTPatch patch)
        => FromBiz(await biz.UpdateOrderTempTTXTAsync(id, patch, "api"), ProjectOrderTempDtl);

    [HttpGet("payment-orders")]
    public async Task<IActionResult> PaymentOrders([FromQuery] string? orderNoSys)
    {
        var q = db.PmtPaymentOrders.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderNoSys)) q = q.Where(x => x.OrderNoSys == orderNoSys.Trim());
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectPaymentOrder));
    }

    [HttpPost("payment-orders")]
    public async Task<IActionResult> CreatePaymentOrder([FromBody] PmtPaymentOrder input)
        => FromBiz(await biz.CreatePaymentOrderAsync(input, "api"), ProjectPaymentOrder);

    [HttpPut("payment-orders/{id:int}")]
    public async Task<IActionResult> UpdatePaymentOrder(int id, [FromBody] PaymentOrderPatch patch)
        => FromBiz(await biz.UpdatePaymentOrderAsync(id, patch, "api"), ProjectPaymentOrder);

    // ── 12/12: InvF_InventoryInFG/ShowPopupSerial ───────────────────────────
    private static object ProjectInFGSerial(InvFInventoryInFGInstSerial x) => new
    {
        x.Id, x.IF_InvInFGNo, x.PartCode, x.SerialNo,
        barcodeUrl = "https://etem.vn/tracuu?ProdID=" + x.SerialNo,
        x.IF_InvInFGISStatus, x.LogLUDTimeUTC, x.LogLUBy, x.OrgID, x.NetworkID, x.mp_PartName
    };

    [HttpGet("inventory-in-fg-serials")]
    public async Task<IActionResult> InventoryInFGSerials([FromQuery] string? ifInvInFgNo, [FromQuery] string? partCode)
    {
        var q = db.InvFInventoryInFGInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInFgNo)) q = q.Where(x => x.IF_InvInFGNo == ifInvInFgNo.Trim());
        if (!string.IsNullOrWhiteSpace(partCode)) q = q.Where(x => x.PartCode == partCode.Trim());
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectInFGSerial));
    }

    [HttpPost("inventory-in-fg-serials")]
    public async Task<IActionResult> CreateInFGSerial([FromBody] InvFInventoryInFGInstSerial input)
        => FromBiz(await biz.CreateInFGSerialAsync(input, "api"), ProjectInFGSerial);

    [HttpDelete("inventory-in-fg-serials/{id:int}")]
    public async Task<IActionResult> DeleteInFGSerial(int id)
        => FromBiz(await biz.DeleteInFGSerialAsync(id), ok => new { ok });
}

public class AllocateStockReq { public string? IF_InvOutNo { get; set; } public string? ProductCode { get; set; } public List<LocationOutQtyReq>? Allocations { get; set; } }
public class OrderTempDtlsSaveReq { public string? OrderSRNoSys { get; set; } public string? EstimatedDeliverDate { get; set; } public string? Remark { get; set; } public List<OrdOrderTempDtl>? Lines { get; set; } }
