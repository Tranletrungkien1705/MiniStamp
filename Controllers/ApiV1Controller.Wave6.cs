using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

[Authorize]
public partial class ApiV1Controller
{
    // ── 1/12: Map_UserInNotifyType ──────────────────────────────────────────
    private static object ProjectNotifyType(MstNotifyType x) => new
    {
        x.Id, x.NotifyType, x.NotifyDesc, x.DefaultActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectMapUserNotify(MapUserInNotifyType x) => new
    {
        x.Id, x.UserCode, x.NotifyType, x.FlagNotify, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("notify-types")]
    public async Task<IActionResult> NotifyTypes()
    {
        var rows = await db.MstNotifyTypes.AsNoTracking().OrderBy(x => x.NotifyType).ToListAsync();
        return Ok(rows.Select(ProjectNotifyType));
    }

    [HttpPost("notify-types")]
    public async Task<IActionResult> CreateNotifyType([FromBody] MstNotifyType input)
        => FromBiz(await biz.CreateNotifyTypeAsync(input, "api"), ProjectNotifyType);

    [HttpDelete("notify-types/{id:int}")]
    public async Task<IActionResult> DeleteNotifyType(int id)
        => FromBiz(await biz.DeleteNotifyTypeAsync(id), ok => new { ok });

    [HttpGet("user-notify-types")]
    public async Task<IActionResult> UserNotifyTypes([FromQuery] string? userCode, [FromQuery] string? notifyType)
    {
        var q = db.MapUserInNotifyTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(userCode)) q = q.Where(x => x.UserCode == userCode.Trim());
        if (!string.IsNullOrWhiteSpace(notifyType)) q = q.Where(x => x.NotifyType == notifyType.Trim());
        var rows = await q.OrderBy(x => x.UserCode).ThenBy(x => x.NotifyType).ToListAsync();
        return Ok(rows.Select(ProjectMapUserNotify));
    }

    [HttpPut("user-notify-types/matrix")]
    public async Task<IActionResult> SaveUserNotifyMatrix([FromBody] List<MapUserNotifyPair> pairs)
        => FromBiz(await biz.SaveUserNotifyMatrixAsync(pairs, "api"), n => new { ok = true, updated = n });

    // ── 2/12: InvF_FrmOut_GetViewWebsite ────────────────────────────────────
    private static object ProjectFrmOutWebsite(InvFFrmOutGetViewWebsite x) => new
    {
        x.Id, x.IF_FONo, x.NetworkID, x.OrgID, x.QRCodeVersion, x.IF_InvOutNoUser, x.InvOutDateUser,
        x.CustomerCode, x.MarketAreaCode, x.InvCode, x.TransportType, x.LicensePlates, x.ExInfo, x.QRCode,
        x.Remark, x.FOutStatus, x.CreateDTimeUTC, x.CreateBy, x.ApprDTimeUTC, x.ApprBy,
        x.LogLUDTimeUTC, x.LogLUBy, x.iffod_ProductCodeUser, x.iffod_UnitCode, x.iffod_Qty,
        x.iffod_FOutStatusDtl, x.mp_ProductCodeBase, x.mp_ProductCode, x.mp_ProductName,
        x.mp_ProductnameEN, x.mp_UnitCode, x.mp_ValConvert,
        qtyConvert = x.mp_ValConvert > 0 ? Math.Round(x.iffod_Qty / x.mp_ValConvert, 2) : x.iffod_Qty,
        x.FlagExist, x.mc_CustomerCodeSys, x.mc_CustomerName, x.mma_MarketAreaName
    };

    [HttpGet("frm-out-website")]
    public async Task<IActionResult> FrmOutWebsite([FromQuery] string? q, [FromQuery] string? status, [FromQuery] string? productCodeBase, [FromQuery] string? periodTimeType)
    {
        var query = db.InvFFrmOutGetViewWebsites.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_FONo, pat)
                                  || (x.IF_InvOutNoUser != null && EF.Functions.Like(x.IF_InvOutNoUser, pat))
                                  || (x.mc_CustomerName != null && EF.Functions.Like(x.mc_CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.iffod_FOutStatusDtl == status.Trim());
        if (!string.IsNullOrWhiteSpace(productCodeBase))
            query = query.Where(x => x.mp_ProductCodeBase == productCodeBase.Trim());
        if (!string.IsNullOrWhiteSpace(periodTimeType))
        {
            var hours = periodTimeType.Trim().ToLowerInvariant() switch { "24h" => 24, "48h" => 48, "72h" => 72, _ => 0 };
            if (hours > 0)
            {
                var cutoff = DateTime.UtcNow.AddHours(-hours).ToString("yyyy-MM-dd HH:mm:ss");
                query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, cutoff) >= 0);
            }
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectFrmOutWebsite));
    }

    [HttpGet("frm-out-website/{id:int}")]
    public async Task<IActionResult> GetFrmOutWebsite(int id)
    {
        var row = await db.InvFFrmOutGetViewWebsites.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null ? NotFound(new { errorCode = "ErridInBrand.InvF_FrmOut_CheckDB_IF_InvOutNoUserNotFound" }) : Ok(ProjectFrmOutWebsite(row));
    }

    [HttpPost("frm-out-website")]
    public async Task<IActionResult> CreateFrmOutWebsite([FromBody] InvFFrmOutGetViewWebsite input)
        => FromBiz(await biz.CreateFrmOutWebsiteAsync(input, "api"), ProjectFrmOutWebsite);

    [HttpPut("frm-out-website/{id:int}")]
    public async Task<IActionResult> UpdateFrmOutWebsite(int id, [FromBody] FrmOutWebsitePatch patch)
        => FromBiz(await biz.UpdateFrmOutWebsiteAsync(id, patch, "api"), ProjectFrmOutWebsite);

    [HttpPost("frm-out-website/{id:int}/approve")]
    public async Task<IActionResult> ApproveFrmOutWebsite(int id)
        => FromBiz(await biz.ApproveFrmOutWebsiteAsync(id, "api"), ProjectFrmOutWebsite);

    [HttpDelete("frm-out-website/{id:int}")]
    public async Task<IActionResult> DeleteFrmOutWebsite(int id)
        => FromBiz(await biz.DeleteFrmOutWebsiteAsync(id), ok => new { ok });

    // ── 3/12 & 4/12: InvF_InvOut + InvF_InvOut_Info ─────────────────────────
    private static object ProjectInvFInvOut(InvFInvOut x) => new
    {
        x.Id, x.IF_InvOutNo, x.NetWorkID, x.OrgID, x.FormNoUser, x.RefNo, x.InvOutType, x.InvOutTypeName,
        x.InvCode, x.InvName, x.TransportType, x.PlateNo, x.CustomerCodeSys, x.MarketAreaCode,
        x.CreateDTime, x.CreateBy, x.LogLUDTime, x.LogLUBy, x.CustomerName, x.CustomerCode, x.MarketAreaName
    };

    private static object ProjectInvFInvOutDtl(InvFInvOutDtl d) => new
    {
        d.Id, d.IF_InvOutNo, d.ProductCode, d.Qty, d.QtyConvert, d.LogLUDTime, d.LogLUBy,
        d.ProductName, d.UnitCode, d.ValConvert, d.ProductCodeUser, d.UnitCodeParent, d.FlagProduct
    };

    [HttpGet("inv-outs")]
    public async Task<IActionResult> InvFInvOuts([FromQuery] string? ifInvOutNo, [FromQuery] string? formNoUser, [FromQuery] string? customerCodeSys, [FromQuery] string? createDTimeFrom, [FromQuery] string? createDTimeTo)
    {
        var q = db.InvFInvOuts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) q = q.Where(x => EF.Functions.Like(x.IF_InvOutNo, $"%{ifInvOutNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(formNoUser)) q = q.Where(x => EF.Functions.Like(x.FormNoUser, $"%{formNoUser.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(customerCodeSys)) q = q.Where(x => x.CustomerCodeSys == customerCodeSys.Trim());
        if (!string.IsNullOrWhiteSpace(createDTimeFrom))
        {
            var from = createDTimeFrom.Trim() + " 00:00:00";
            q = q.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, from) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createDTimeTo))
        {
            var to = createDTimeTo.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, to) <= 0);
        }
        var rows = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInvFInvOut));
    }

    [HttpGet("inv-outs/{id:int}/full")]
    public async Task<IActionResult> GetInvFInvOutFull(int id)
    {
        var m = await db.InvFInvOuts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound(new { errorCode = "ErridInBrand.InvF_InvOut_CheckDB_IF_InvOutNoNotFound" });
        var dtls = await db.InvFInvOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == m.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();
        return Ok(new { master = ProjectInvFInvOut(m), details = dtls.Select(ProjectInvFInvOutDtl) });
    }

    [HttpPost("inv-outs/full")]
    public async Task<IActionResult> SaveInvFInvOutFull([FromBody] InvFInvOutFullRequest req)
        => FromBiz(await biz.SaveInvOutFullAsync(req, "api"), r => new { master = ProjectInvFInvOut(r.Master), details = r.Details.Select(ProjectInvFInvOutDtl) });

    [HttpPut("inv-outs/{id:int}")]
    public async Task<IActionResult> UpdateInvFInvOut(int id, [FromBody] InvFInvOutPatch patch)
        => FromBiz(await biz.UpdateInvOutAsync(id, patch, "api"), ProjectInvFInvOut);

    [HttpDelete("inv-outs/{id:int}")]
    public async Task<IActionResult> DeleteInvFInvOut(int id)
        => FromBiz(await biz.DeleteInvOutAsync(id), ok => new { ok });

    // ── 5/12: InvF_InventoryOutFG ───────────────────────────────────────────
    private static object ProjectOutFG(InvFInventoryOutFG x) => new
    {
        x.Id, x.IF_InvOutFGNo, x.MST, x.FormOutType, x.InvOutType, x.InvCode, x.PMType,
        x.CreateDTimeUTC, x.CreateBy, x.ApprDTimeUTC, x.ApprBy, x.LUDTimeUTC, x.LUBy,
        x.IF_InvOutFGStatus, x.Remark, x.LogLUDTimeUTC, x.LogLUBy, x.InvFOutType,
        x.PlateNo, x.MoocNo, x.DriverName, x.DriverPhoneNo, x.AgentCode, x.CustomerName
    };

    [HttpGet("inventory-out-fg")]
    public async Task<IActionResult> InventoryOutFGs([FromQuery] string? q, [FromQuery] string? status)
    {
        var query = db.InvFInventoryOutFGs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_InvOutFGNo, pat)
                                  || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.IF_InvOutFGStatus == status.Trim());
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectOutFG));
    }

    [HttpGet("inventory-out-fg/{id:int}")]
    public async Task<IActionResult> GetInventoryOutFG(int id)
    {
        var m = await db.InvFInventoryOutFGs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound(new { errorCode = "ErridInBrand.InvF_InventoryOutFG_CheckDB_InvInFGNoNotFound" });
        var dtls = await db.InvFInventoryOutFGDtls.AsNoTracking().Where(d => d.IF_InvOutFGNo == m.IF_InvOutFGNo).OrderBy(d => d.Id).ToListAsync();
        return Ok(new
        {
            master = ProjectOutFG(m),
            details = dtls.Select(d => new { d.Id, d.IF_InvOutFGNo, d.PartCode, d.PartName, d.Qty, d.IF_InvOutFGStatusDtl, d.Remark, d.LogLUDTimeUTC, d.LogLUBy })
        });
    }

    [HttpPost("inventory-out-fg")]
    public async Task<IActionResult> CreateInventoryOutFG([FromBody] OutFgCreateReq req)
        => FromBiz(await biz.CreateInventoryOutFGAsync(req.Master, req.Details, "api"), ProjectOutFG);

    [HttpPut("inventory-out-fg/{id:int}")]
    public async Task<IActionResult> UpdateInventoryOutFG(int id, [FromBody] InvFInventoryOutFGPatch patch)
        => FromBiz(await biz.UpdateInventoryOutFGAsync(id, patch, "api"), ProjectOutFG);

    [HttpPost("inventory-out-fg/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryOutFG(int id, [FromBody] OutFgApproveReq? req)
        => FromBiz(await biz.ApproveInventoryOutFGAsync(id, req?.DtlIds, req?.Remark, "api"), ProjectOutFG);

    [HttpDelete("inventory-out-fg/{id:int}")]
    public async Task<IActionResult> DeleteInventoryOutFG(int id)
        => FromBiz(await biz.DeleteInventoryOutFGAsync(id), ok => new { ok });

    // ── 6/12: InvF_InventoryInFG ────────────────────────────────────────────
    private static object ProjectInFG(InvFInventoryInFG x) => new
    {
        x.Id, x.IF_InvInFGNo, x.FormInType, x.InvInType, x.DLCode, x.MST, x.InvCode, x.PMType,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.ApprDTimeUTC, x.ApprBy,
        x.IF_InvInFGStatus, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inventory-in-fg")]
    public async Task<IActionResult> InventoryInFGs([FromQuery] string? q, [FromQuery] string? status)
    {
        var query = db.InvFInventoryInFGs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => EF.Functions.Like(x.IF_InvInFGNo, $"%{q.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.IF_InvInFGStatus == status.Trim());
        var rows = await query.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectInFG));
    }

    [HttpGet("inventory-in-fg/{id:int}")]
    public async Task<IActionResult> GetInventoryInFG(int id)
    {
        var m = await db.InvFInventoryInFGs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound(new { errorCode = "ErridInBrand.InvF_InventoryInFG_CheckDB_InvInFGNoNotFound" });
        var dtls = await db.InvFInventoryInFGDtls.AsNoTracking().Where(d => d.IF_InvInFGNo == m.IF_InvInFGNo).OrderBy(d => d.Id).ToListAsync();
        return Ok(new
        {
            master = ProjectInFG(m),
            details = dtls.Select(d => new { d.Id, d.IF_InvInFGNo, d.PartCode, d.PartName, d.Qty, d.ProductionDate, d.IF_InvInFGStatusDtl, d.LogLUDTimeUTC, d.LogLUBy })
        });
    }

    [HttpPost("inventory-in-fg")]
    public async Task<IActionResult> CreateInventoryInFG([FromBody] InFgCreateReq req)
        => FromBiz(await biz.CreateInventoryInFGAsync(req.Master, req.Details, "api"), ProjectInFG);

    [HttpPut("inventory-in-fg/{id:int}")]
    public async Task<IActionResult> UpdateInventoryInFG(int id, [FromBody] InvFInventoryInFGPatch patch)
        => FromBiz(await biz.UpdateInventoryInFGAsync(id, patch, "api"), ProjectInFG);

    [HttpPost("inventory-in-fg/import")]
    public async Task<IActionResult> ImportInventoryInFG([FromBody] InFgImportReq req)
        => FromBiz(await biz.ImportInventoryInFGDtlsAsync(req.IF_InvInFGNo ?? "", req.Rows ?? [], "api"),
            list => list.Select(d => new { d.Id, d.IF_InvInFGNo, d.PartCode, d.PartName, d.Qty, d.ProductionDate, d.IF_InvInFGStatusDtl }));

    [HttpDelete("inventory-in-fg/{id:int}")]
    public async Task<IActionResult> DeleteInventoryInFG(int id)
        => FromBiz(await biz.DeleteInventoryInFGAsync(id), ok => new { ok });

    // ── 8/12: InvF_InventoryInInstSerial ────────────────────────────────────
    private static object ProjectInSerial(InvFInventoryInInstSerial x) => new
    {
        x.Id, x.IF_InvInNo, x.InvCodeIn, x.InvCodeInActual, x.ProductCode, x.SerialNo, x.NetworkID,
        x.LotNo, x.BoxNo, x.IF_InvInISStatus, x.LogLUDTime, x.LogLUDTimeUTC, x.LogLUBy,
        x.mp_ProductCode, x.mp_ProductName, x.mp_ProductCodeUser, x.mp_ProductCodeBase,
        x.mp_FlagLot, x.mp_FlagSerial, x.mp_ValConvert, x.mii_InvCode, x.mii_InvName
    };

    [HttpGet("inventory-in-serials")]
    public async Task<IActionResult> InventoryInSerials([FromQuery] string? ifInvInNo, [FromQuery] string? productCode, [FromQuery] string? serialNo)
    {
        var q = db.InvFInventoryInInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo)) q = q.Where(x => x.IF_InvInNo == ifInvInNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCode)) q = q.Where(x => x.ProductCode == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(serialNo)) q = q.Where(x => EF.Functions.Like(x.SerialNo, $"%{serialNo.Trim()}%"));
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectInSerial));
    }

    [HttpPost("inventory-in-serials")]
    public async Task<IActionResult> CreateInventoryInSerial([FromBody] InvFInventoryInInstSerial input)
        => FromBiz(await biz.CreateInventoryInSerialAsync(input, "api"), ProjectInSerial);

    [HttpDelete("inventory-in-serials/{id:int}")]
    public async Task<IActionResult> DeleteInventoryInSerial(int id)
        => FromBiz(await biz.DeleteInventoryInSerialAsync(id), ok => new { ok });

    // ── 9/12 & 10/12: CheckAreaByProductID (Search_GPSSearch) ───────────────
    private static object ProjectGpsSearch(SearchGPSSearch x) => new
    {
        x.Id, x.AutoID, x.NetworkID, x.ACCCode, x.PhoneNumber, x.ProductID,
        x.CreateDTimeUTC, x.CreateBy, x.LocationX, x.LocationY, x.IPAdress, x.IPLocation,
        x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("gps-searches")]
    public async Task<IActionResult> GpsSearches([FromQuery] string? productId)
    {
        var q = db.SearchGPSSearches.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productId)) q = q.Where(x => x.ProductID == productId.Trim());
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectGpsSearch));
    }

    [HttpPost("gps-searches")]
    public async Task<IActionResult> CreateGpsSearch([FromBody] SearchGPSSearch input)
        => FromBiz(await biz.CreateGpsSearchAsync(input, "api"), ProjectGpsSearch);

    [HttpGet("verified-ids/check-area")]
    public async Task<IActionResult> CheckAreaByProductId([FromQuery] string? productId)
    {
        var res = await biz.CheckAreaByProductIDAsync(productId);
        return Ok(new
        {
            productId = res.ProductID,
            hasAreaMismatch = res.HasAreaMismatch,
            mismatchDetail = res.MismatchDetail,
            verifiedInfo = res.VerifiedInfo == null ? null : new
            {
                res.VerifiedInfo.IDNo, res.VerifiedInfo.ProductCode, res.VerifiedInfo.InvOutDTime,
                res.VerifiedInfo.CustomerName, res.VerifiedInfo.mma_AreaCode, res.VerifiedInfo.mma_AreaName
            },
            gpsHistory = res.GpsHistory.Select(ProjectGpsSearch)
        });
    }

    // ── 11/12: Ord_OrderTemp ────────────────────────────────────────────────
    private static object ProjectOrderTemp(OrdOrderTemp x) => new
    {
        x.Id, x.OrderSRNoSys, x.NetworkID, x.OrgID, x.UserCodeSM, x.CustomerCodeSysUserSM, x.CustomerCodeUserSM,
        x.CustomerNameUserSM, x.UserCodeCreate, x.CustomerCodeSysUserCreate, x.CustomerCodeUserCreate, x.CustomerNameUserCreate,
        x.OrderType, x.OrderNo, x.CustomerCodeSysPartner, x.CustomerCodePartner, x.CustomerCodeSys, x.CustomerCode,
        x.CustomerName, x.CustomerContactName, x.CustomerContactPhone, x.CustomerAreaCode, x.CustomerAreaName,
        x.PrdPriceCode, x.CmsPolicyCodeSys, x.RemarkDL, x.RemarkOrg, x.FlagInvoice, x.FlagContract, x.FlagLQ,
        x.TotalValOrderAppr, x.TotalValOrderApprAfterDiffer, x.TotalValOrderDc, x.TotalValReceivables,
        x.TotalValDifferReturn, x.TotalValPmt, x.TotalValRemain, x.ValLQReceive, x.ValPartnerReceive,
        x.InvoiceNetworkID, x.InvoiceType, x.InvoiceCode, x.TInvoiceCode, x.InvoiceNo, x.InvoiceFormNo, x.InvoiceSign,
        x.ContractNetworkID, x.ContractCode, x.ContractNo, x.TContractCode, x.ContractType,
        x.PaymentMethodCode, x.EstimatedDeliverDate, x.EndUserDTimeUTC, x.CurrencyCode, x.ExchangeRate,
        x.CreateDTimeUTC, x.CreateBy, x.CreateByCustomerCodeSys, x.CreateByCustomerCode, x.CreateByCustomerName,
        x.LUDTimeUTC, x.LUBy, x.LUByCustomerCodeSys, x.LUByCustomerCode, x.LUByCustomerName,
        x.ApprDTimeUTC, x.ApprBy, x.ApprByCustomerCodeSys, x.ApprByCustomerCode, x.ApprByCustomerName,
        x.CancelDTimeUTC, x.CancelBy, x.CancelByCustomerCodeSys, x.CancelByCustomerCode, x.CancelByCustomerName,
        x.OrderStatus, x.DeliverStatus, x.InvoiceStatus, x.PaymentStatus, x.GenerateStatus,
        x.Remark, x.LogLUDTimeUTC, x.LogLUBy, x.CustomerNetworkID, x.ct_MST
    };

    [HttpGet("order-temps")]
    public async Task<IActionResult> OrderTemps([FromQuery] string? q, [FromQuery] string? orderStatus, [FromQuery] string? createDTimeUTCFrom, [FromQuery] string? createDTimeUTCTo)
    {
        var query = db.OrdOrderTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.OrderNo, pat)
                                  || EF.Functions.Like(x.OrderSRNoSys, pat)
                                  || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(orderStatus)) query = query.Where(x => x.OrderStatus == orderStatus.Trim());
        if (!string.IsNullOrWhiteSpace(createDTimeUTCFrom))
        {
            var fromStr = createDTimeUTCFrom.Trim();
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createDTimeUTCTo))
        {
            var toStr = createDTimeUTCTo.Trim();
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, toStr) <= 0);
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectOrderTemp));
    }

    [HttpGet("order-temps/{id:int}")]
    public async Task<IActionResult> GetOrderTemp(int id)
    {
        var row = await db.OrdOrderTemps.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null ? NotFound(new { errorCode = "ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound" }) : Ok(ProjectOrderTemp(row));
    }

    [HttpPost("order-temps")]
    public async Task<IActionResult> CreateOrderTemp([FromBody] OrdOrderTemp input)
        => FromBiz(await biz.CreateOrderTempAsync(input, "api"), ProjectOrderTemp);

    [HttpPut("order-temps/{id:int}")]
    public async Task<IActionResult> UpdateOrderTemp(int id, [FromBody] OrdOrderTempPatch patch)
        => FromBiz(await biz.UpdateOrderTempAsync(id, patch, "api"), ProjectOrderTemp);

    [HttpPost("order-temps/{id:int}/approve")]
    public async Task<IActionResult> ApproveOrderTemp(int id, [FromBody] RemarkReq? req)
        => FromBiz(await biz.ApproveOrderTempAsync(id, req?.Remark, "api"), ProjectOrderTemp);

    [HttpPost("order-temps/batch-delete")]
    public async Task<IActionResult> BatchDeleteOrderTemp([FromBody] BatchIdsReq req)
        => FromBiz(await biz.BatchDeleteOrderTempAsync(req.Ids ?? []), n => new { ok = true, deleted = n });
}

public class OutFgCreateReq { public InvFInventoryOutFG Master { get; set; } = new(); public List<InvFInventoryOutFGDtl>? Details { get; set; } }
public class OutFgApproveReq { public List<int>? DtlIds { get; set; } public string? Remark { get; set; } }
public class InFgCreateReq { public InvFInventoryInFG Master { get; set; } = new(); public List<InvFInventoryInFGDtl>? Details { get; set; } }
public class InFgImportReq { public string? IF_InvInFGNo { get; set; } public List<InvFInventoryInFGDtl>? Rows { get; set; } }
