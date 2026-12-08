using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Enterprise Anti-Counterfeit Fraud Alert Engine, QR Batch Lifecycle,
/// Electronic Warranty Activation &amp; Fraud Analytics BI APIs.
/// </summary>
[ApiController]
[Route("api/v1/stamp-pro")]
[Produces("application/json")]
public class ApiV1StampProController(IStampEnterpriseService ent, IStampService stampSvc) : ControllerBase
{
    private string Actor() => User?.Identity?.Name ?? User?.FindFirst("sub")?.Value ?? "api";

    // ── Public QR Verify & Electronic Warranty Activation (no auth required) ──

    [AllowAnonymous]
    [HttpGet("/api/v1/public/sample-stamps")]
    public async Task<IActionResult> SampleStamps([FromQuery] int count = 4)
        => Ok(new { items = await stampSvc.SampleStampsAsync(Math.Clamp(count, 1, 10)) });

    [AllowAnonymous]
    [HttpPost("/api/v1/public/verify")]
    public async Task<IActionResult> PublicVerify([FromBody] PublicVerifyReq req)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return Ok(await ent.VerifyPublicWithGpsAsync(req, ip));
    }

    [AllowAnonymous]
    [HttpPost("/api/v1/public/activate-warranty")]
    public async Task<IActionResult> PublicActivateWarranty([FromBody] PublicWarrantyActivateReq req)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var (ok, msg, cert) = await ent.ActivateWarrantyPublicAsync(req, ip);
        return ok ? Ok(new { ok, msg, certificate = cert }) : BadRequest(new { ok = false, error = msg });
    }

    [AllowAnonymous]
    [HttpPost("/api/v1/public/spin/{code}")]
    public async Task<IActionResult> PublicSpin(string code)
    {
        var (ok, prize) = await stampSvc.SpinAsync(code);
        return ok ? Ok(new { ok, prize }) : BadRequest(new { ok = false, error = prize });
    }

    // ── 1. Fraud Alert Engine ──

    [HttpGet("fraud-alerts")]
    public async Task<IActionResult> ListFraudAlerts([FromQuery] string? status, [FromQuery] string? severity, [FromQuery] string? q)
        => Ok(new { items = await ent.ListFraudAlertsAsync(status, severity, q) });

    [HttpPost("fraud-alerts/{id:int}/resolve")]
    public async Task<IActionResult> ResolveFraudAlert(int id, [FromBody] ResolveFraudAlertReq req)
    {
        var (ok, msg) = await ent.ResolveFraudAlertAsync(id, req, Actor());
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok = false, error = msg });
    }

    // ── 2. QR Batch Lifecycle ──

    [HttpGet("batches")]
    public async Task<IActionResult> ListBatchLifecycles([FromQuery] string? lifecycleStatus, [FromQuery] string? q)
        => Ok(new { items = await ent.ListBatchLifecyclesAsync(lifecycleStatus, q) });

    [HttpPost("batches/{id:int}/mark-printed")]
    public async Task<IActionResult> MarkPrinted(int id)
    {
        var (ok, msg) = await ent.MarkBatchPrintedAsync(id, Actor());
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok = false, error = msg });
    }

    [HttpPost("batches/{id:int}/assign-outbound")]
    public async Task<IActionResult> AssignOutbound(int id, [FromBody] AssignBatchOutboundReq req)
    {
        var (ok, msg) = await ent.AssignBatchToOutboundAsync(id, req, Actor());
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok = false, error = msg });
    }

    [HttpPost("batches/{id:int}/recall")]
    public async Task<IActionResult> RecallBatch(int id, [FromBody] RecallBatchReq req)
    {
        var (ok, msg) = await ent.RecallBatchAsync(id, req, Actor());
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok = false, error = msg });
    }

    // ── 3. Warranty Activations & Fraud Analytics BI ──

    [HttpGet("warranties")]
    public async Task<IActionResult> ListWarranties([FromQuery] string? q, [FromQuery] int? batchId)
        => Ok(new { items = await ent.ListWarrantyActivationsAsync(q, batchId) });

    [HttpGet("bi/fraud-analytics")]
    public async Task<IActionResult> FraudAnalyticsBi([FromQuery] string? areaCode, [FromQuery] int days = 30)
        => Ok(await ent.GetFraudAnalyticsBiAsync(areaCode, days));
}
