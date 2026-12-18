using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 2 (tách file riêng tránh conflict master & W1).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w2")]
[Produces("application/json")]
public class ApiV1TurboBWave2Controller(ITurboBWave2Service w2, ITurboBService tb, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    // ── 1. Mst_InventoryLevelType (6 cột) ────────────────────────────────────
    private static object ProjectLevelType(MstInventoryLevelType x) => new
    {
        x.Id, x.OrgID, x.InvLevelType, x.InvLevelTypeName, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-level-types")]
    public async Task<IActionResult> ListLevelTypes([FromQuery] string? q)
    {
        var query = db.MstInventoryLevelTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvLevelType, pat) || EF.Functions.Like(x.InvLevelTypeName, pat));
        }
        var rows = await query.OrderBy(x => x.InvLevelType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectLevelType));
    }

    [HttpGet("inv-level-types/{id:int}")]
    public async Task<IActionResult> GetLevelType(int id)
    {
        var x = await db.MstInventoryLevelTypes.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_InventoryLevelType_CheckDB_InvLevelTypeNotFound", error = "Không tìm thấy cấp kho." })
            : Ok(ProjectLevelType(x));
    }

    [HttpPost("inv-level-types")]
    public async Task<IActionResult> CreateLevelType([FromBody] MstInventoryLevelType input)
        => FromBiz(await w2.CreateInventoryLevelTypeAsync(input, "api"), ProjectLevelType);

    [HttpPut("inv-level-types/{id:int}")]
    public async Task<IActionResult> UpdateLevelType(int id, [FromBody] InventoryLevelTypePatch patch)
        => FromBiz(await w2.UpdateInventoryLevelTypeAsync(id, patch, "api"), ProjectLevelType);

    [HttpDelete("inv-level-types/{id:int}")]
    public async Task<IActionResult> DeleteLevelType(int id)
        => FromBiz(await w2.DeleteInventoryLevelTypeAsync(id), _ => new { ok = true, deleted = true });

    // ── 2. Mst_InventoryType (6 cột) ─────────────────────────────────────────
    private static object ProjectInvType(MstInventoryType x) => new
    {
        x.Id, x.OrgID, x.InvType, x.InvTypeName, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-types")]
    public async Task<IActionResult> ListInvTypes([FromQuery] string? q)
    {
        var query = db.MstInventoryTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvType, pat) || EF.Functions.Like(x.InvTypeName, pat));
        }
        var rows = await query.OrderBy(x => x.InvType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInvType));
    }

    [HttpGet("inv-types/{id:int}")]
    public async Task<IActionResult> GetInvType(int id)
    {
        var x = await db.MstInventoryTypes.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_InventoryType_CheckDB_InvTypeNotFound", error = "Không tìm thấy loại kho." })
            : Ok(ProjectInvType(x));
    }

    [HttpPost("inv-types")]
    public async Task<IActionResult> CreateInvType([FromBody] MstInventoryType input)
        => FromBiz(await w2.CreateInventoryTypeAsync(input, "api"), ProjectInvType);

    [HttpPut("inv-types/{id:int}")]
    public async Task<IActionResult> UpdateInvType(int id, [FromBody] InventoryTypePatch patch)
        => FromBiz(await w2.UpdateInventoryTypeAsync(id, patch, "api"), ProjectInvType);

    [HttpDelete("inv-types/{id:int}")]
    public async Task<IActionResult> DeleteInvType(int id)
        => FromBiz(await w2.DeleteInventoryTypeAsync(id), _ => new { ok = true, deleted = true });

    // ── 3. Mst_Unit (10 cột) ─────────────────────────────────────────────────
    private static object ProjectUnit(MstUnit x) => new
    {
        x.Id, x.UnitCode, x.OrgID, x.UnitCodeUser, x.NetworkID, x.UnitName,
        x.Remark, x.CodeGuid, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("units")]
    public async Task<IActionResult> ListUnits([FromQuery] string? unitname, [FromQuery] string? flagactive)
    {
        var query = db.MstUnits.AsQueryable();
        if (!string.IsNullOrWhiteSpace(unitname))
        {
            var pat = $"%{unitname.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.UnitName, pat)
                                  || EF.Functions.Like(x.UnitCode, pat)
                                  || (x.UnitCodeUser != null && EF.Functions.Like(x.UnitCodeUser, pat)));
        }
        if (flagactive is "0" or "1")
        {
            var fa = flagactive;
            query = query.Where(x => x.FlagActive == fa);
        }
        var rows = await query.OrderBy(x => x.UnitCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectUnit));
    }

    [HttpGet("units/{id:int}")]
    public async Task<IActionResult> GetUnit(int id)
    {
        var x = await db.MstUnits.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_Unit_CheckDB_UnitCodeNotFound", error = "Không tìm thấy đơn vị." })
            : Ok(ProjectUnit(x));
    }

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit([FromBody] MstUnit input)
        => FromBiz(await w2.CreateUnitAsync(input, "api"), ProjectUnit);

    [HttpPut("units/{id:int}")]
    public async Task<IActionResult> UpdateUnit(int id, [FromBody] MstUnitPatch patch)
        => FromBiz(await w2.UpdateUnitAsync(id, patch, "api"), ProjectUnit);

    [HttpDelete("units/{id:int}")]
    public async Task<IActionResult> DeleteUnit(int id)
        => FromBiz(await w2.DeleteUnitAsync(id), _ => new { ok = true, deleted = true });

    // ── 4. Mst_LoyaltyProgram + Dtl (17 + 16 cột) ────────────────────────────
    private static object ProjectLoyaltyDtl(MstLoyaltyProgramDtl d) => new
    {
        d.Id, d.ProgramNoSys, d.NetworkID, d.OrgID_PDG, d.ProductGrpCode, d.OrgID_PD,
        d.ProductCode, d.ValPoint, d.ValeTEMCoin, d.FlagActive, d.Remark,
        d.LogLUDTimeUTC, d.LogLUBy, d.md_ProductName, d.md_ProductCodeUser,
        d.ProductCodeUser, d.ProductName
    };

    private static object ProjectLoyalty(MstLoyaltyProgram p, IEnumerable<MstLoyaltyProgramDtl> dtls) => new
    {
        p.Id, p.ProgramNoSys, p.NetworkID, p.OrgID, p.ProgramNo, p.ProgramName,
        p.EffDateProgramStart, p.EffDateProgramEnd, p.EffDatePointStart, p.EffDatePointEnd,
        p.CreateDTimeUTC, p.CreateBy, p.LUDTimeUTC, p.LUBy, p.FlagActive, p.Remark,
        p.LogLUDTimeUTC, p.LogLUBy,
        details = dtls.Select(ProjectLoyaltyDtl)
    };

    [HttpGet("loyalty-programs")]
    public async Task<IActionResult> ListLoyaltyPrograms([FromQuery] string? programno)
    {
        var query = db.MstLoyaltyPrograms.AsQueryable();
        if (!string.IsNullOrWhiteSpace(programno))
        {
            var pat = $"%{programno.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProgramNo, pat) || EF.Functions.Like(x.ProgramName, pat));
        }
        var progs = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        var sysCodes = progs.Select(x => x.ProgramNoSys).ToList();
        var dtls = await db.MstLoyaltyProgramDtls.AsNoTracking().Where(d => sysCodes.Contains(d.ProgramNoSys)).ToListAsync();
        return Ok(progs.Select(p => ProjectLoyalty(p, dtls.Where(d => d.ProgramNoSys == p.ProgramNoSys))));
    }

    [HttpGet("loyalty-programs/{id:int}")]
    public async Task<IActionResult> GetLoyaltyProgram(int id)
    {
        var p = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null)
            return NotFound(new { errorCode = "ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", error = "Không tìm thấy chương trình tích điểm." });
        var dtls = await db.MstLoyaltyProgramDtls.AsNoTracking().Where(d => d.ProgramNoSys == p.ProgramNoSys).OrderBy(d => d.Id).ToListAsync();
        return Ok(ProjectLoyalty(p, dtls));
    }

    [HttpPost("loyalty-programs")]
    public async Task<IActionResult> CreateLoyaltyProgram([FromBody] LoyaltyProgramCreateInput input)
        => FromBiz(await w2.CreateLoyaltyProgramAsync(input.Program, input.Details, "api"), x => ProjectLoyalty(x.Program, x.Details));

    [HttpPut("loyalty-programs/{id:int}")]
    public async Task<IActionResult> UpdateLoyaltyProgram(int id, [FromBody] LoyaltyProgramPatch patch)
        => FromBiz(await w2.UpdateLoyaltyProgramAsync(id, patch, "api"), x => ProjectLoyalty(x.Program, x.Details));

    [HttpDelete("loyalty-programs/{id:int}")]
    public async Task<IActionResult> DeleteLoyaltyProgram(int id)
        => FromBiz(await w2.DeleteLoyaltyProgramAsync(id), _ => new { ok = true, deleted = true });

    // ── 5. Reports/BindDataRpt_ProductionAndBroken_YEAR ──────────────────────
    [HttpGet("reports/production-broken-year")]
    public async Task<IActionResult> GetProductionBrokenYear(
        [FromQuery] string? yearfrom, [FromQuery] string? yearto, [FromQuery] string? workshopcode)
        => Ok(await w2.GetProductionAndBrokenYearAsync(yearfrom, yearto, workshopcode));

    [HttpPost("reports/production-broken-year")]
    public async Task<IActionResult> CreateProductionBrokenYear([FromBody] RptProductionAndBroken input)
    {
        input.RptType = "YEAR";
        input.ShiftCode = "ShiftAll";
        return FromBiz(await tb.CreateProductionAndBrokenAsync(input), x => new
        {
            x.Id, x.OrgID, x.RptType, x.ReportDate, x.ShiftCode, x.WorkShopCode,
            x.ToTalQtyProduction, x.ToTalQtyBrokenPrd, x.ToTalQtyBrokenNK, x.ToTalQtyBrokenInv
        });
    }

    // ── 6. Reports/Rpt_Inv_VerifiedIDInOut_ByPeriod ──────────────────────────
    private static object ProjectVerifiedInOut(RptInvVerifiedIDInOutByPeriod x) => new
    {
        x.Id, x.Factory, x.CreateDTime, x.RefNoSys, x.CustomerName, x.AreaName,
        x.ProductName, x.QtyInit, x.QtyVerified, x.QtyRemain
    };

    [HttpGet("reports/verified-id-inout")]
    public async Task<IActionResult> ListVerifiedIDInOut(
        [FromQuery] string? createddatefrom, [FromQuery] string? createddateto, [FromQuery] string? factory)
        => Ok((await w2.GetVerifiedIDInOutAsync(createddatefrom, createddateto, factory)).Select(ProjectVerifiedInOut));

    [HttpPost("reports/verified-id-inout")]
    public async Task<IActionResult> CreateVerifiedIDInOut([FromBody] RptInvVerifiedIDInOutByPeriod input)
        => FromBiz(await w2.CreateVerifiedIDInOutAsync(input), ProjectVerifiedInOut);

    // ── 7. Reports/Rpt_Inv_VerifiedIDInOut_DoubtByPeriod ─────────────────────
    private static object ProjectVerifiedInOutDoubt(RptInvVerifiedIDInOutDoubtByPeriod x) => new
    {
        x.Id, x.RefNoSys, x.Factory, x.CreateDTimeUTC, x.ProductName, x.CustomerName,
        x.AreaName, x.QtySaves, x.QtyPlan, x.QtyVerified, x.QtyRemain
    };

    [HttpGet("reports/verified-id-inout-doubt")]
    public async Task<IActionResult> ListVerifiedIDInOutDoubt(
        [FromQuery] string? createddatefrom, [FromQuery] string? createddateto, [FromQuery] string? factory)
        => Ok((await w2.GetVerifiedIDInOutDoubtAsync(createddatefrom, createddateto, factory)).Select(ProjectVerifiedInOutDoubt));

    [HttpPost("reports/verified-id-inout-doubt")]
    public async Task<IActionResult> CreateVerifiedIDInOutDoubt([FromBody] RptInvVerifiedIDInOutDoubtByPeriod input)
        => FromBiz(await w2.CreateVerifiedIDInOutDoubtAsync(input), ProjectVerifiedInOutDoubt);

    // ── 8. Reports/Rpt_InvIVID_LifeCircleIDNoByPeriod ────────────────────────
    private static object ProjectLifeCircle(RptInvIVIDLifeCircleIDNoByPeriod x) => new
    {
        x.Id, x.PeriodMonth, x.OrgID, x.InvCode, x.InvName,
        x.QtyVerifiedID, x.DeltaVerifiedID, x.QtySales, x.DeltaSales,
        x.QtySearch, x.DeltaSearch, x.QtyWarranty, x.DeltaWarranty
    };

    [HttpGet("reports/life-circle-id")]
    public async Task<IActionResult> ListLifeCircleIDNo(
        [FromQuery] string? monthfrom, [FromQuery] string? monthto, [FromQuery] string? invcode)
        => Ok((await w2.GetLifeCircleIDNoAsync(monthfrom, monthto, invcode)).Select(ProjectLifeCircle));

    [HttpPost("reports/life-circle-id")]
    public async Task<IActionResult> CreateLifeCircleIDNo([FromBody] RptInvIVIDLifeCircleIDNoByPeriod input)
        => FromBiz(await w2.CreateLifeCircleIDNoAsync(input), ProjectLifeCircle);

    // ── 9. Reports/Rpt_Map_IDInBox_ByPeriod ──────────────────────────────────
    private static object ProjectMapIDInBox(RptMapIDInBoxByPeriod x) => new
    {
        x.Id, x.Factory, x.InvCode, x.BoxNo, x.QtyPlan, x.QtyBlock, x.QtyRemain, x.CreateDTime
    };

    [HttpGet("reports/map-id-in-box")]
    public async Task<IActionResult> ListMapIDInBox(
        [FromQuery] string? createddatefrom, [FromQuery] string? createddateto, [FromQuery] string? factory)
        => Ok((await w2.GetMapIDInBoxAsync(createddatefrom, createddateto, factory)).Select(ProjectMapIDInBox));

    [HttpPost("reports/map-id-in-box")]
    public async Task<IActionResult> CreateMapIDInBox([FromBody] RptMapIDInBoxByPeriod input)
        => FromBiz(await w2.CreateMapIDInBoxAsync(input), ProjectMapIDInBox);

    // ── 10. Reports/Rpt_VerifiedIDAndSales_ByPeriod ──────────────────────────
    private static object ProjectVerifiedSales(RptVerifiedIDAndSalesByPeriod x) => new
    {
        x.Id, x.Factory, x.ReportDate, x.QtyProduced, x.QtySales
    };

    [HttpGet("reports/verified-id-sales")]
    public async Task<IActionResult> ListVerifiedIDAndSales(
        [FromQuery] string? factory, [FromQuery] string? datefrom, [FromQuery] string? dateto)
        => Ok((await w2.GetVerifiedIDAndSalesAsync(factory, datefrom, dateto)).Select(ProjectVerifiedSales));

    [HttpPost("reports/verified-id-sales")]
    public async Task<IActionResult> CreateVerifiedIDAndSales([FromBody] RptVerifiedIDAndSalesByPeriod input)
        => FromBiz(await w2.CreateVerifiedIDAndSalesAsync(input), ProjectVerifiedSales);

    // ── 11. Reports/RptInv_BalanceSerial (Inv_InventoryBalance) ──────────────
    private static object ProjectBalanceSerial(InvInventoryBalance x) => new
    {
        x.Id, x.InvCode, x.PartCode, x.PartName, x.NetworkID, x.MST,
        x.QtyTotalOK, x.QtyBlockOK, x.QtyAvailOK,
        x.QtyTotalNG, x.QtyBlockNG, x.QtyAvailNG,
        x.QtyPlanTotal, x.QtyPlanBlock, x.QtyPlanAvail,
        x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("reports/balance-serial")]
    public async Task<IActionResult> ListBalanceSerial([FromQuery] string? partcode, [FromQuery] string? q)
        => Ok((await w2.GetBalanceSerialAsync(partcode, q)).Select(ProjectBalanceSerial));

    [HttpPost("reports/balance-serial")]
    public async Task<IActionResult> CreateBalanceSerial([FromBody] InvInventoryBalance input)
        => FromBiz(await w2.CreateBalanceSerialAsync(input, "api"), ProjectBalanceSerial);

    // ── 12. Reports/RptInv_InventoryBalanceMonth ─────────────────────────────
    private static object ProjectBalanceMonth(RptInvInventoryBalanceMonth x) => new
    {
        x.Id, x.InvCode, x.PartCode, x.PartName, x.PartType, x.PartTypeName,
        x.PeriodMonth, x.TotalQtyInvBegin, x.TotalQtyIn, x.TotalQtyOut, x.TotalQtyInvEnd
    };

    [HttpGet("reports/inventory-balance-month")]
    public async Task<IActionResult> ListBalanceMonth(
        [FromQuery] string? frommonth, [FromQuery] string? tomonth, [FromQuery] string? q)
        => Ok((await w2.GetInventoryBalanceMonthAsync(frommonth, tomonth, q)).Select(ProjectBalanceMonth));

    [HttpPost("reports/inventory-balance-month")]
    public async Task<IActionResult> CreateBalanceMonth([FromBody] RptInvInventoryBalanceMonth input)
        => FromBiz(await w2.CreateInventoryBalanceMonthAsync(input), ProjectBalanceMonth);
}
