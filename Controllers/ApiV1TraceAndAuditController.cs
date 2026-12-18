using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

public sealed class RestorePreviewRequest
{
    public string? Target { get; set; } = "before";
}

/// <summary>
/// Truy xuất nguồn gốc đa chặng (Lot Genealogy BFS), Mô phỏng &amp; Cách ly Thu hồi (Mock Recall Quarantine)
/// và Nhật ký Kiểm toán Diff cấp trường (Field-Diff Audit Trail &amp; Restore Preview).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1")]
[Produces("application/json")]
public class ApiV1TraceAndAuditController(
    ILotGenealogyService genealogySvc,
    IAuditTrailService auditSvc) : ControllerBase
{
    private string Actor() =>
        User?.Identity?.Name
        ?? User?.FindFirst("email")?.Value
        ?? User?.FindFirst("sub")?.Value
        ?? "api";

    // ── 1. Lot Genealogy BFS ──

    [HttpGet("trace/genealogy")]
    public async Task<IActionResult> GenealogyOverview()
        => Ok(await genealogySvc.GetOverviewAsync());

    [HttpGet("trace/genealogy/{lotOrSerial}")]
    public async Task<IActionResult> TraceGenealogy(
        string lotOrSerial,
        [FromQuery] string direction = "both",
        [FromQuery] int depth = 6)
        => Ok(await genealogySvc.GetGenealogyAsync(Uri.UnescapeDataString(lotOrSerial), direction, depth));

    // ── 2. Mock Recall Simulation & Atomic Quarantine ──

    [HttpGet("recalls")]
    public async Task<IActionResult> ListRecalls()
        => Ok(new { items = await genealogySvc.ListRecallsAsync() });

    [HttpGet("recalls/{id:int}")]
    public async Task<IActionResult> GetRecall(int id)
    {
        var detail = await genealogySvc.GetRecallAsync(id);
        return detail == null ? NotFound(new { error = "Không tìm thấy chiến dịch thu hồi." }) : Ok(detail);
    }

    [HttpPost("recalls/simulate")]
    public async Task<IActionResult> SimulateRecall([FromBody] SimulateRecallRequest req)
    {
        var (ok, error, data) = await genealogySvc.SimulateRecallAsync(req, Actor());
        return ok ? Ok(data) : BadRequest(new { ok = false, error });
    }

    [HttpPost("recalls/{id:int}/quarantine")]
    public async Task<IActionResult> QuarantineRecall(int id, [FromBody] QuarantineRecallRequest? req = null)
    {
        var (ok, error, data) = await genealogySvc.QuarantineRecallAsync(id, req ?? new QuarantineRecallRequest(), Actor());
        if (!ok)
        {
            return error.Contains("Không tìm thấy", StringComparison.OrdinalIgnoreCase)
                ? NotFound(new { ok = false, error })
                : BadRequest(new { ok = false, error });
        }
        return Ok(data);
    }

    [HttpGet("recalls/{id:int}/notice.pdf")]
    public async Task<IActionResult> DownloadRecallNoticePdf(int id)
    {
        var bytes = await genealogySvc.ExportRecallNoticePdfAsync(id);
        if (bytes == null) return NotFound(new { error = "Không tìm thấy chiến dịch thu hồi." });
        return File(bytes, "application/pdf", $"ThongBaoThuHoi-{id}.pdf");
    }

    // ── 3. Audit Trail & Field-Diff Inspector ──

    [HttpGet("audit-trail")]
    public async Task<IActionResult> ListAuditTrail(
        [FromQuery] string? entityType = null,
        [FromQuery] string? entityId = null,
        [FromQuery] string? action = null,
        [FromQuery] string? actor = null,
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
        => Ok(await auditSvc.QueryAsync(entityType, entityId, action, actor, q, page, pageSize));

    [HttpGet("audit-trail/{entryId:int}/diff")]
    public async Task<IActionResult> GetAuditDiff(int entryId)
    {
        var diff = await auditSvc.GetDiffAsync(entryId);
        return diff == null ? NotFound(new { error = "Không tìm thấy bản ghi nhật ký kiểm toán." }) : Ok(diff);
    }

    [HttpPost("audit-trail/{entryId:int}/restore-preview")]
    public async Task<IActionResult> RestorePreview(int entryId, [FromBody] RestorePreviewRequest? req = null)
    {
        var preview = await auditSvc.RestorePreviewAsync(entryId, req?.Target ?? "before");
        return preview == null ? NotFound(new { error = "Không tìm thấy bản ghi nhật ký kiểm toán." }) : Ok(preview);
    }
}
