using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 12 FINAL-A API ENDPOINTS (8 MÀN VÉT CUỐI Dev\V21)
// ═════════════════════════════════════════════════════════════════════════════
[Authorize]
public partial class ApiV1Controller
{
    private static string EscapeLikeW12(string raw)
        => raw.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    // ── 1/8, 2/8, 3/8: Import Scripts Validation & Template Spec ──
    [HttpPost("import-error-data/validate")]
    public IActionResult ValidateImportErrorData([FromBody] ImportErrorValidateReq req)
        => FromBiz(biz.ValidateImportErrorBatch(req ?? new ImportErrorValidateReq()), x => x);

    [HttpGet("import-error-data/template-spec")]
    public IActionResult ImportErrorTemplateSpec()
        => Ok(new
        {
            table = "Inv_StampUserImportErrDtl",
            requiredHeader = "IDNo_UserRemark",
            displayHeader = "Nội dung tem (*)",
            allowedExtensions = new[] { ".xlsx", ".xls", ".csv", ".txt" },
            prefixLength = 12
        });

    [HttpPost("mapping-info-data/validate")]
    public IActionResult ValidateMappingInfoData([FromBody] MappingInfoValidateReq req)
        => FromBiz(biz.ValidateMappingInfoBatch(req ?? new MappingInfoValidateReq()), x => x);

    [HttpGet("mapping-info-data/template-spec")]
    public IActionResult MappingInfoTemplateSpec()
        => Ok(new
        {
            table = "DVP_Inv_StampUserDtl",
            requiredHeader = "IDNo_UserRemark",
            displayHeader = "Nội dung tem (*)",
            allowedExtensions = new[] { ".xlsx", ".xls", ".csv", ".txt" },
            prefixLength = 12
        });

    [HttpPost("import/check-upload-file")]
    public IActionResult CheckUploadFile([FromBody] UploadFileCheckRequest req)
        => FromBiz(biz.CheckUploadFileSpec(req?.FileName, req?.FileSizeBytes ?? 0), x => x);

    // ── 4/8: InvF_InventoryIn/Scripts (DVP_InvF_InventoryIn — 24 cột + transition) ──
    private static object ProjectInvInDvp(InvFInventoryIn x) => new
    {
        x.Id, x.IF_InvInNo, x.IF_InvInNo_User, x.NetworkID, x.OrgID, x.InvCodeIn, x.InvInDTime,
        x.CustomerCode, x.AreaCode, x.IF_InvInStatus, x.Remark, x.InfoJson,
        x.CreateDTime, x.CreateBy, x.LUDTime, x.LUBy, x.ApprDTime, x.ApprBy,
        x.CancelDTime, x.CancelBy, x.LogLUDTime, x.LogLUBy,
        x.mct_CustomerCode, x.mct_CustomerCodeSys, x.mct_CustomerName
    };

    [HttpGet("inv-in/{id:int}/info-json")]
    public async Task<IActionResult> GetInvInInfoJson(int id)
    {
        var row = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row is null
            ? NotFound(new { errorCode = "ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", error = "Không tìm thấy phiếu nhập kho." })
            : Ok(ProjectInvInDvp(row));
    }

    [HttpPut("inv-in/{id:int}/info-json")]
    public async Task<IActionResult> UpdateInvInInfoJson(int id, [FromBody] InvInScriptsPatch patch)
        => FromBiz(await biz.UpdateInvInInfoJsonAsync(id, patch ?? new InvInScriptsPatch(), "api"), ProjectInvInDvp);

    [HttpPost("inv-in/{id:int}/transition")]
    public async Task<IActionResult> TransitionInvIn(int id, [FromBody] InvInTransitionReq req)
        => FromBiz(await biz.TransitionInvInStatusAsync(id, req?.TargetStatus ?? "", req?.Remark, "api"), ProjectInvInDvp);

    // ── 5/8: Ord_OrderTemp/ShowPopupDetailTemp (Temp_PrintTemp) ──
    private static object ProjectDetailTempPopup(TempPrintTemp x) => new
    {
        x.Id, x.PrintTempCode, x.PrintTempCodeUser, x.PrintTempName, x.NNTName, x.OrgID, x.NetworkID,
        x.PrintTempType, x.mptt_PrintTempTypeName, x.TempType, x.mttp_TempTypeName,
        x.StampMaterial, x.StampType, x.FlagPIN, x.FlagActive, x.FlagUsed,
        x.PrintTempParent, x.LQRefNo, x.LQRefNoSys, x.DVSDNNTName,
        x.ImageUrl, x.TempFilePath, x.TempFileName, x.Remark,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.LastUsedDTimeUTC
    };

    [HttpGet("order-temp/detail-temp")]
    public async Task<IActionResult> GetOrderTempDetailTemp([FromQuery] string? printtempcode)
    {
        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(printtempcode))
        {
            var code = printtempcode.Trim();
            query = query.Where(x => x.PrintTempCode == code);
        }
        var rows = await query.OrderBy(x => x.PrintTempCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectDetailTempPopup));
    }

    [HttpPut("order-temp/detail-temp/{id:int}")]
    public async Task<IActionResult> UpdateOrderTempDetailTemp(int id, [FromBody] TempPrintDetailPopupPatch patch)
        => FromBiz(await biz.UpdateTempPrintDetailPopupAsync(id, patch ?? new TempPrintDetailPopupPatch(), "api"), ProjectDetailTempPopup);

    // ── 6/8: Reports/RptInv_InventoryBalance ──
    [HttpGet("reports/rpt-inv-balance")]
    public async Task<IActionResult> GetRptInvBalance(
        [FromQuery] string? invCodes, [FromQuery] string? productCode,
        [FromQuery] string? productGrpCode, [FromQuery] string? reportDateUtc)
    {
        var arr = string.IsNullOrWhiteSpace(invCodes)
            ? null
            : invCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var rows = await biz.SearchRptInvInventoryBalanceAsync(arr, productCode, productGrpCode, reportDateUtc);
        return Ok(rows);
    }

    [HttpGet("reports/search-product")]
    public async Task<IActionResult> ApiSearchRptProduct([FromQuery] string? prdid)
    {
        var q = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(prdid))
        {
            var pat = $"%{EscapeLikeW12(prdid.Trim())}%";
            q = q.Where(p => EF.Functions.Like(p.Code, pat, "\\")
                          || (p.ProductCode != null && EF.Functions.Like(p.ProductCode, pat, "\\"))
                          || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat, "\\"))
                          || EF.Functions.Like(p.Name, pat, "\\")
                          || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat, "\\")));
        }
        var items = await q.OrderBy(p => p.Code).Take(20).Select(p => new
        {
            ProductCode = p.ProductCode ?? p.Code,
            ProductCodeUser = p.ProductCodeUser ?? p.Code,
            ProductName = p.ProductName ?? p.Name,
            p.UnitCode,
            p.ValConvert
        }).AsNoTracking().ToListAsync();
        return Ok(items);
    }

    // ── 7/8: Reports/RptInv_VerifiedIDInOut_ByPeriod (9 cột nguồn + UnitCode) ──
    private static object ProjectVerifiedIdInOutByPeriod(RptInvVerifiedIDInOutByPeriod x) => new
    {
        x.Id, x.Factory, x.CreateDTime, x.RefNoSys, x.CustomerName, x.AreaName,
        x.ProductName, x.QtyInit, x.QtyVerified, x.QtyRemain, x.UnitCode,
        x.NetworkID, x.OrgID, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("reports/verified-id-inout-by-period")]
    public async Task<IActionResult> GetVerifiedIdInOutByPeriod(
        [FromQuery] string? unitcode, [FromQuery] string? createddatefrom,
        [FromQuery] string? createddateto, [FromQuery] string? q)
    {
        var query = db.RptInvVerifiedIDInOutByPeriods.AsNoTracking().AsQueryable();
        var unit = (unitcode ?? "").Trim().ToUpperInvariant();
        if (unit is "BOX" or "DONVI") query = query.Where(x => x.UnitCode == unit);
        if (!string.IsNullOrWhiteSpace(createddatefrom))
            query = query.Where(x => string.Compare(x.CreateDTime, createddatefrom.Trim()) >= 0);
        if (!string.IsNullOrWhiteSpace(createddateto))
            query = query.Where(x => string.Compare(x.CreateDTime, createddateto.Trim() + " 23:59:59") <= 0);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW12(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.RefNoSys, pat, "\\")
                                  || EF.Functions.Like(x.Factory, pat, "\\")
                                  || EF.Functions.Like(x.CustomerName, pat, "\\")
                                  || EF.Functions.Like(x.ProductName, pat, "\\"));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectVerifiedIdInOutByPeriod));
    }

    [HttpPost("reports/verified-id-inout-by-period")]
    public async Task<IActionResult> CreateVerifiedIdInOutByPeriod([FromBody] RptInvVerifiedIDInOutByPeriod input)
        => FromBiz(await biz.CreateVerifiedIdInOutByPeriodAsync(input, "api"), ProjectVerifiedIdInOutByPeriod);

    [HttpPut("reports/verified-id-inout-by-period/{id:int}")]
    public async Task<IActionResult> UpdateVerifiedIdInOutByPeriod(int id, [FromBody] VerifiedIdInOutByPeriodPatch patch)
        => FromBiz(await biz.UpdateVerifiedIdInOutByPeriodAsync(id, patch ?? new VerifiedIdInOutByPeriodPatch(), "api"), ProjectVerifiedIdInOutByPeriod);

    [HttpDelete("reports/verified-id-inout-by-period/{id:int}")]
    public async Task<IActionResult> DeleteVerifiedIdInOutByPeriod(int id)
        => FromBiz(await biz.DeleteVerifiedIdInOutByPeriodAsync(id), ok => new { ok });

    // ── 8/8: Reports/Show_PopupTonKhoLot (DVP_Inv_StampGeneralBalance — 22 cột) ──
    private static object ProjectStampGeneralBalance(DvpInvStampGeneralBalance x) => new
    {
        x.Id, x.NetworkID, x.OrgID, x.ProductCode, x.InvCode, x.InvLocalCode, x.LotNo,
        x.CreateDTime, x.CreateBy, x.LUDTime, x.LUBy, x.LogLUDTime, x.LogLUBy, x.QtyID,
        x.mp_ProductCode, x.mp_ProductName, x.mp_ProductCodeBase, x.mp_ProductCodeUser,
        x.mp_UnitCode, x.mp_ValConvert, x.mii_InvCode, x.mii_InvName, x.mp_FlagSerial
    };

    [HttpGet("reports/tonkho-lot")]
    public async Task<IActionResult> GetTonKhoLot(
        [FromQuery] string? productcode, [FromQuery] string? listInvCode, [FromQuery] string? lotNo)
    {
        var query = db.DvpInvStampGeneralBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productcode))
        {
            var pc = productcode.Trim();
            query = query.Where(x => x.ProductCode == pc || x.mp_ProductCodeBase == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(listInvCode))
        {
            var invs = listInvCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            if (invs.Count > 0) query = query.Where(x => invs.Contains(x.InvCode));
        }
        if (!string.IsNullOrWhiteSpace(lotNo))
        {
            var pat = $"%{EscapeLikeW12(lotNo.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.LotNo, pat, "\\"));
        }
        var rows = await query.OrderBy(x => x.ProductCode).ThenBy(x => x.LotNo).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectStampGeneralBalance));
    }

    [HttpPost("reports/tonkho-lot")]
    public async Task<IActionResult> CreateTonKhoLot([FromBody] DvpInvStampGeneralBalance input)
        => FromBiz(await biz.CreateStampGeneralBalanceAsync(input, "api"), ProjectStampGeneralBalance);

    [HttpPut("reports/tonkho-lot/{id:int}")]
    public async Task<IActionResult> UpdateTonKhoLot(int id, [FromBody] StampGeneralBalancePatch patch)
        => FromBiz(await biz.UpdateStampGeneralBalanceAsync(id, patch ?? new StampGeneralBalancePatch(), "api"), ProjectStampGeneralBalance);

    [HttpDelete("reports/tonkho-lot/{id:int}")]
    public async Task<IActionResult> DeleteTonKhoLot(int id)
        => FromBiz(await biz.DeleteStampGeneralBalanceAsync(id), ok => new { ok });
}

public record UploadFileCheckRequest(string? FileName, long FileSizeBytes);
public record InvInTransitionReq(string TargetStatus, string? Remark);
