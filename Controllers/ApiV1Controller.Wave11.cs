using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 11 API ENDPOINTS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21 A→M)
// ═════════════════════════════════════════════════════════════════════════════
[Authorize]
public partial class ApiV1Controller
{
    // ── 1/12: Event_Event/Script (Batch Delete & LoadKDEByCTECode) ──
    [HttpPost("events/delete-multi")]
    public async Task<IActionResult> EventsDeleteMulti([FromBody] int[] ids)
        => FromBiz(await biz.DeleteMultiEventsAsync(ids ?? []), count => new { deleted = count });

    [HttpGet("events/kdes-by-cte")]
    public async Task<IActionResult> EventsKdesByCte([FromQuery] string? cteCode)
    {
        var rows = await biz.LoadKdesByCteCodeAsync(cteCode);
        return Ok(rows.Select(x => new
        {
            x.Id, x.CTECode, x.KDECode, x.KDEDesc, x.NetworkID,
            x.FlagKey, x.FlagOSOrgView, x.mkde_DataType, x.mkde_RefNoList, x.mkde_FlagList
        }));
    }

    // ── 2/12: Inv_InventorySecret/RecordCount (Inv_InventorySecret — 12 cột) ──
    private static object ProjectSecret(InvInventorySecret x) => new
    {
        x.Id, x.SerialNo, x.NetworkID, x.MST, x.OrgID, x.GenTimesNo,
        x.SecretNo, x.QR_SerialNo, x.FlagMap, x.FlagUsed, x.Remark,
        x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-secrets")]
    public async Task<IActionResult> InvSecrets([FromQuery] string? flagUsed, [FromQuery] string? genTimesNo, [FromQuery] string? q, [FromQuery] int? recordcount)
    {
        var query = db.InvInventorySecrets.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagUsed)) query = query.Where(x => x.FlagUsed == flagUsed.Trim());
        if (!string.IsNullOrWhiteSpace(genTimesNo)) query = query.Where(x => x.GenTimesNo == genTimesNo.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW12(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.SerialNo, pat, "\\")
                                  || (x.SecretNo != null && EF.Functions.Like(x.SecretNo, pat, "\\"))
                                  || (x.QR_SerialNo != null && EF.Functions.Like(x.QR_SerialNo, pat, "\\")));
        }
        var ordered = query.OrderByDescending(x => x.Id);
        var rows = recordcount is > 0 ? await ordered.Take(recordcount.Value).AsNoTracking().ToListAsync() : await ordered.ToListAsync();
        return Ok(rows.Select(ProjectSecret));
    }

    [HttpPost("inv-secrets")]
    public async Task<IActionResult> CreateInvSecret([FromBody] InvInventorySecret input)
        => FromBiz(await biz.CreateInventorySecretAsync(input, "api"), ProjectSecret);

    [HttpPut("inv-secrets/{id:int}")]
    public async Task<IActionResult> UpdateInvSecret(int id, [FromBody] InventorySecretPatch patch)
        => FromBiz(await biz.UpdateInventorySecretAsync(id, patch, "api"), ProjectSecret);

    [HttpPost("inv-secrets/flag-used")]
    public async Task<IActionResult> UpdateInvSecretFlagUsed([FromBody] InvSecretFlagUsedReq req)
        => FromBiz(await biz.UpdateInventorySecretFlagUsedAsync(req.SerialNo, req.FlagUsed, req.Remark, "api"), ProjectSecret);

    [HttpDelete("inv-secrets/{id:int}")]
    public async Task<IActionResult> DeleteInvSecret(int id)
        => FromBiz(await biz.DeleteInventorySecretAsync(id), ok => new { ok });

    // ── 3/12 & 4/12: InvF_InventoryInInstLot & TemplateBatch ──
    private static object ProjectInInstLot(InvFInventoryInInstLot x) => new
    {
        x.Id, x.IF_InvInNo, x.InvCodeInActual, x.ProductCode, x.ProductLotNo, x.NetworkID,
        x.Qty, x.ProductionDate, x.ExpiredDate, x.ValDateExpired, x.Remark, x.IF_InvInILStatus,
        x.LogLUDTimeUTC, x.LogLUBy, x.mp_ProductCode, x.mp_ProductName,
        x.mp_ProductCodeUser, x.mp_ProductCodeBase, x.mp_FlagLot, x.mp_FlagSerial, x.mp_ValConvert
    };

    [HttpGet("inv-in-inst-lots")]
    public async Task<IActionResult> InvInInstLots([FromQuery] string? ifInvInNo, [FromQuery] string? productCode, [FromQuery] string? productLotNo)
    {
        var query = db.InvFInventoryInInstLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo)) query = query.Where(x => x.IF_InvInNo == ifInvInNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCode)) query = query.Where(x => x.ProductCode == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(productLotNo))
        {
            var pat = $"%{EscapeLikeW12(productLotNo.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.ProductLotNo, pat, "\\"));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInInstLot));
    }

    [HttpPost("inv-in-inst-lots")]
    public async Task<IActionResult> CreateInvInInstLot([FromBody] InvFInventoryInInstLot input)
        => FromBiz(await biz.SaveInvInInstLotAsync(input, "api"), ProjectInInstLot);

    [HttpPut("inv-in-inst-lots/{id:int}")]
    public async Task<IActionResult> UpdateInvInInstLot(int id, [FromBody] InvInInstLotPatch patch)
        => FromBiz(await biz.UpdateInvInInstLotAsync(id, patch, "api"), ProjectInInstLot);

    [HttpDelete("inv-in-inst-lots/{id:int}")]
    public async Task<IActionResult> DeleteInvInInstLot(int id)
        => FromBiz(await biz.DeleteInvInInstLotAsync(id), ok => new { ok });

    [HttpPost("inv-in-template-batch")]
    public async Task<IActionResult> SaveInvInTemplateBatch([FromBody] InvInTemplateBatchRequest req)
        => FromBiz(await biz.SaveInvInTemplateBatchAsync(req, "api"), r => new
        {
            ifInvInNo = r.Master.IF_InvInNo,
            totalValIn = r.Master.TotalValIn,
            r.TotalQty,
            r.TotalUserQty,
            count = r.Details.Count
        });

    // ── 5/12, 6/12, 7/12: ExportCross Lines & Calc ──
    private static object ProjectExportCrossCover(InvFInventoryOutCover x) => new
    {
        x.Id, x.OrgID, x.IF_InvOutNo, x.InvCodeOutActual, x.ProductCodeRoot, x.NetworkID,
        x.Qty, x.QtyOut, x.QtyRemain, x.UPOut, x.UPOutDesc, x.ValOut, x.ValOutDesc, x.ValOutAfterDesc,
        x.UnitCode, x.IF_InvOutStatusDtl, x.Remark, x.LogLUDTimeUTC, x.LogLUBy,
        x.FlagLot, x.FlagSerial, x.ValConvert, x.ProductType,
        x.mp_root_ProductCodeBase, x.mp_root_ProductName, x.mp_root_ProductCodeUser,
        x.ListInvCodeOutActual, x.ListInvNameOutActual, x.QtyInv, x.QtyTotolOK
    };

    [HttpGet("export-cross-covers")]
    public async Task<IActionResult> ExportCrossCovers([FromQuery] string? ifInvOutNo, [FromQuery] string? q)
    {
        var query = db.InvFInventoryOutCovers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) query = query.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW12(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCodeRoot, pat, "\\")
                                  || (x.mp_root_ProductName != null && EF.Functions.Like(x.mp_root_ProductName, pat, "\\")));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectExportCrossCover));
    }

    [HttpPost("export-cross-lines")]
    public async Task<IActionResult> SaveExportCrossLines([FromBody] ExportCrossLinesSaveRequest req)
        => FromBiz(await biz.SaveExportCrossLinesAsync(req, "api"), r => new
        {
            ifInvOutNo = r.Master.IF_InvOutNo,
            r.TotalValOut,
            r.TotalValOutDesc,
            r.TotalValOutAfterDesc,
            r.TotalQtyOut,
            covers = r.Covers.Select(ProjectExportCrossCover)
        });

    // ── 8/12: InvF_InvOut/Templates ──
    private static object ProjectWave11InvFInvOutDtl(InvFInvOutDtl x) => new
    {
        x.Id, x.IF_InvOutNo, x.ProductCode, x.Qty, x.QtyConvert, x.LogLUDTime, x.LogLUBy,
        x.ProductName, x.UnitCode, x.ValConvert, x.ProductCodeUser, x.UnitCodeParent, x.FlagProduct
    };

    [HttpGet("invf-invout-dtls")]
    public async Task<IActionResult> InvFInvOutDtls([FromQuery] string? ifInvOutNo)
    {
        var query = db.InvFInvOutDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) query = query.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        var rows = await query.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectWave11InvFInvOutDtl));
    }

    [HttpPost("invf-invout-dtls")]
    public async Task<IActionResult> SaveInvFInvOutDtlLine([FromBody] InvFInvOutDtlLineRequest req)
        => FromBiz(await biz.SaveInvFInvOutDtlLineAsync(req, "api"), ProjectWave11InvFInvOutDtl);

    [HttpDelete("invf-invout-dtls/{id:int}")]
    public async Task<IActionResult> DeleteInvFInvOutDtlLine(int id)
        => FromBiz(await biz.DeleteInvFInvOutDtlLineAsync(id), ok => new { ok });

    // ── 9/12: LoadDataCustomer/LoadMst_GovIDType ──
    private static object ProjectGovIDType(MstGovIDType x) => new
    {
        x.Id, x.GovIDType, x.NetworkID, x.GovIDTypeName, x.Remark,
        x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("gov-id-types")]
    public async Task<IActionResult> GovIdTypes([FromQuery] string? q)
    {
        var query = db.MstGovIDTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW12(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.GovIDType, pat, "\\") || EF.Functions.Like(x.GovIDTypeName, pat, "\\"));
        }
        var rows = await query.OrderBy(x => x.GovIDType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectGovIDType));
    }

    [HttpPost("gov-id-types")]
    public async Task<IActionResult> CreateGovIdType([FromBody] MstGovIDType input)
        => FromBiz(await biz.CreateGovIDTypeAsync(input, "api"), ProjectGovIDType);

    [HttpPut("gov-id-types/{id:int}")]
    public async Task<IActionResult> UpdateGovIdType(int id, [FromBody] GovIDTypePatch patch)
        => FromBiz(await biz.UpdateGovIDTypeAsync(id, patch, "api"), ProjectGovIDType);

    [HttpDelete("gov-id-types/{id:int}")]
    public async Task<IActionResult> DeleteGovIdType(int id)
        => FromBiz(await biz.DeleteGovIDTypeAsync(id), ok => new { ok });

    // ── 11/12: Mst_DataType & Mst_MasterData ──
    [HttpGet("mst-data-types")]
    public async Task<IActionResult> MstDataTypes()
    {
        var rows = await db.MstDataTypes.AsNoTracking().OrderBy(x => x.DataType).ToListAsync();
        return Ok(rows.Select(x => new { x.Id, x.DataType, x.NetworkID, x.DataTypeDesc, x.FlagActive, x.LogLUDTime, x.LogLUBy }));
    }

    [HttpGet("mst-master-datas")]
    public async Task<IActionResult> MstMasterDatas()
    {
        var rows = await db.MstMasterDatas.AsNoTracking().OrderBy(x => x.MDCode).ToListAsync();
        return Ok(rows.Select(x => new { x.Id, x.MDCode, x.NetworkID, x.TableName, x.FlagActive, x.LogLUDTime, x.LogLUBy }));
    }

    // ── 12/12: Mst_TplViewEvent/Mst_TplViewEvent_Info ──
    private static object ProjectTplViewEvent(MstTplViewEvent x) => new
    {
        x.Id, x.TplVECode, x.NetworkID, x.TplVEDesc, x.CTECode, x.TplVEDetail,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.Remark,
        x.FlagActive, x.FlagBG, x.LogLUDTimeUTC, x.LogLUBy, x.ELTSTplVEId,
        x.mcte_CTEDesc, x.FunctionActionType
    };

    [HttpGet("tpl-view-events")]
    public async Task<IActionResult> TplViewEvents([FromQuery] string? q)
    {
        var query = db.MstTplViewEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW12(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.TplVECode, pat, "\\")
                                  || EF.Functions.Like(x.TplVEDesc, pat, "\\"));
        }
        var rows = await query.OrderBy(x => x.TplVECode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectTplViewEvent));
    }

    [HttpPost("tpl-view-events")]
    public async Task<IActionResult> CreateTplViewEvent([FromBody] MstTplViewEvent input)
        => FromBiz(await biz.CreateTplViewEventAsync(input, "api"), ProjectTplViewEvent);

    [HttpPut("tpl-view-events/{id:int}")]
    public async Task<IActionResult> UpdateTplViewEvent(int id, [FromBody] TplViewEventPatch patch)
        => FromBiz(await biz.UpdateTplViewEventAsync(id, patch, "api"), ProjectTplViewEvent);

    [HttpDelete("tpl-view-events/{id:int}")]
    public async Task<IActionResult> DeleteTplViewEvent(int id)
        => FromBiz(await biz.DeleteTplViewEventAsync(id), ok => new { ok });
}

public class InvSecretFlagUsedReq
{
    public string SerialNo { get; set; } = "";
    public string FlagUsed { get; set; } = "1";
    public string? Remark { get; set; }
}
