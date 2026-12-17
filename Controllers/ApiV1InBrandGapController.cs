using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Các API đóng khoảng trống P3 InBrandCloud: ELTSSyncManual, QueSync, InvInventoryDVP,
/// InvInventoryManufacturedID, PackBlockSamePrd.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public class ApiV1InBrandGapController(IInBrandGapService gap) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    // ── 1. ELTSSyncManual (20 actions consolidated + route aliases) ──
    [HttpGet("elts-sync/jobs")]
    public async Task<IActionResult> ListEltsJobs([FromQuery] string? syncScope, [FromQuery] string? status, [FromQuery] string? q)
        => Ok(new { items = await gap.ListEltsJobsAsync(syncScope, status, q) });

    [HttpPost("elts-sync/trigger")]
    [HttpPost("elts-sync/snapshot")]
    public async Task<IActionResult> TriggerElts([FromBody] EltsTriggerReq req)
        => FromBiz(await gap.TriggerEltsSyncAsync(req, "api"));

    [HttpPost("elts-sync/jobs/{id:int}/retry")]
    public async Task<IActionResult> RetryElts(int id)
        => FromBiz(await gap.RetryEltsJobAsync(id, "api"));

    [HttpGet("elts-sync/warnings")]
    public async Task<IActionResult> ListWarnings([FromQuery] string? flagResolved)
        => Ok(new { items = await gap.ListWarningsAsync(flagResolved) });

    [HttpPost("elts-sync/warnings/{id:int}/resolve")]
    public async Task<IActionResult> ResolveWarning(int id)
        => FromBiz(await gap.ResolveWarningAsync(id, "api"));

    // ── 2. QueSync (16 actions) ──
    [HttpGet("que-sync")]
    public async Task<IActionResult> ListQueSync([FromQuery] string? tableCode, [FromQuery] string? flagSync, [FromQuery] string? flagSyncBL, [FromQuery] string? q)
        => Ok(new { items = await gap.ListQueSyncsAsync(tableCode, flagSync, flagSyncBL, q) });

    [HttpGet("que-sync/by-table/{tableCode}")]
    public async Task<IActionResult> ListQueSyncByTable(string tableCode)
        => Ok(new { items = await gap.ListQueSyncsAsync(tableCode, null, null, null) });

    [HttpPost("que-sync")]
    public async Task<IActionResult> CreateQueSync([FromBody] QueSyncCreateReq req)
        => FromBiz(await gap.CreateQueSyncAsync(req, "api"));

    [HttpPost("que-sync/{id:int}/dispatch")]
    public async Task<IActionResult> DispatchQueSync(int id)
        => FromBiz(await gap.DispatchQueSyncAsync(id, "api"));

    [HttpGet("que-sync/logs")]
    public async Task<IActionResult> ListQueSyncLogs([FromQuery] string? queSyncNo, [FromQuery] string? tableCode)
        => Ok(new { items = await gap.ListQueSyncLogsAsync(queSyncNo, tableCode) });

    // ── 3. InvInventoryDVP (8 actions) ──
    [HttpGet("dvp-inventory/balance")]
    [HttpGet("dvp-inventory/stamp-general/balance")]
    public async Task<IActionResult> GetDvpBalance([FromQuery] string? productCode, [FromQuery] string? invCode)
        => Ok(await gap.GetDvpBalanceOverviewAsync(productCode, invCode));

    [HttpPost("dvp-inventory/out")]
    public async Task<IActionResult> SaveDvpOut([FromBody] DvpOutSaveReq req)
        => FromBiz(await gap.SaveDvpOutAsync(req, "api"));

    [HttpPost("dvp-inventory/stamp-general/calc")]
    public async Task<IActionResult> CalcDvpStamp([FromBody] DvpStampCalcReq req)
        => FromBiz(await gap.CalcOrDispatchStampGeneralAsync(req, commit: false, "api"));

    [HttpPost("dvp-inventory/stamp-general/dispatch")]
    public async Task<IActionResult> DispatchDvpStamp([FromBody] DvpStampCalcReq req)
        => FromBiz(await gap.CalcOrDispatchStampGeneralAsync(req, commit: true, "api"));

    // ── 4. InvInventoryManufacturedID (7+2 actions) ──
    [HttpGet("manufactured-ids")]
    public async Task<IActionResult> ListManufacturedIds(
        [FromQuery] string? lineCode, [FromQuery] string? shiftCode, [FromQuery] string? boxNo,
        [FromQuery] string? flagCompleted, [FromQuery] string? flagBroken, [FromQuery] string? q)
        => Ok(new { items = await gap.ListManufacturedIdsAsync(lineCode, shiftCode, boxNo, flagCompleted, flagBroken, q) });

    [HttpPost("manufactured-ids/add-multi")]
    public async Task<IActionResult> AddManufacturedId([FromBody] MfgIdAddReq req)
        => FromBiz(await gap.AddManufacturedIdAsync(req, "api"));

    [HttpPost("manufactured-ids/complete")]
    public async Task<IActionResult> CompleteManufacturedId([FromQuery] string idNo)
        => FromBiz(await gap.CompleteManufacturedIdAsync(idNo, "api"));

    [HttpPost("manufactured-ids/broken")]
    public async Task<IActionResult> BrokenManufacturedId([FromBody] MfgBrokenReq req)
        => FromBiz(await gap.MarkBrokenManufacturedIdAsync(req, "api"));

    // ── 5. PackBlockSamePrd (7 actions) ──
    [HttpGet("pack-blocks")]
    public async Task<IActionResult> ListPackBlocks(
        [FromQuery] string? blockType, [FromQuery] string? productCode,
        [FromQuery] string? boxNo, [FromQuery] string? idNo, [FromQuery] string? q)
        => Ok(new { items = await gap.ListPackBlocksAsync(blockType, productCode, boxNo, idNo, q) });

    [HttpGet("pack-blocks/by-id/{idNo}")]
    public async Task<IActionResult> ListPackBlocksById(string idNo)
        => Ok(new { items = await gap.ListPackBlocksAsync(null, null, null, idNo, null) });

    [HttpGet("pack-blocks/by-box/{boxNo}")]
    public async Task<IActionResult> ListPackBlocksByBox(string boxNo)
        => Ok(new { items = await gap.ListPackBlocksAsync(null, null, boxNo, null, null) });

    [HttpPost("pack-blocks")]
    public async Task<IActionResult> CreatePackBlock([FromBody] PackBlockSaveReq req)
        => FromBiz(await gap.CreatePackBlockAsync(req, "api"));

    [HttpDelete("pack-blocks/{id:int}")]
    public async Task<IActionResult> DeletePackBlock(int id)
        => FromBiz(await gap.DeletePackBlockAsync(id));
}
