using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Công cụ Hỗ trợ Kỹ thuật eTem (port 1:1 13 tool ToolSupportEtem: CRC, HashPIN, ELTS, PXK, Neutral, Block, Noti).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/tool-support")]
public class ApiV1ToolSupportController(IInBrandGapService gap) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    [HttpGet("catalog")]
    [HttpGet("/api/v1/etem-support/catalog")]
    public IActionResult GetCatalog()
        => Ok(new { items = gap.GetToolSupportCatalog() });

    [HttpGet("logs")]
    [HttpGet("/api/v1/etem-support/logs")]
    public async Task<IActionResult> ListLogs([FromQuery] string? toolCode)
        => Ok(new { items = await gap.ListToolLogsAsync(toolCode) });

    [HttpPost("execute")]
    [HttpPost("/api/v1/etem-support/execute")]
    public async Task<IActionResult> Execute([FromBody] ToolSupportRunReq req)
        => FromBiz(await gap.ExecuteToolAsync(req, "api"));

    [HttpPost("/api/v1/etem-support/batch-generate")]
    public async Task<IActionResult> GenerateBatchCodes([FromBody] EtemBatchGenerateReq req)
    {
        var count = Math.Clamp(req.Quantity <= 0 ? 10 : req.Quantity, 1, 500);
        var prefix = string.IsNullOrWhiteSpace(req.Prefix) ? "ETEM" : req.Prefix.Trim().ToUpperInvariant();
        var batchCode = string.IsNullOrWhiteSpace(req.BatchCode) ? $"BATCH-{DateTime.UtcNow:yyMMddHHmm}" : req.BatchCode.Trim().ToUpperInvariant();
        var codes = Enumerable.Range(1, count).Select(i =>
        {
            var idNo = $"{prefix}-{batchCode}-{i:D5}";
            var pin = $"{(100000 + Math.Abs(HashCode.Combine(idNo, i)) % 899999):D6}";
            return new { seq = i, idNo, pin, batchCode, productCode = req.ProductCode ?? "PRD.SP001" };
        }).ToList();

        await gap.ExecuteToolAsync(new ToolSupportRunReq("TOOL.HASHPIN", $"{batchCode}:{count}", $"{prefix} ({count} mã)"), "api");
        return Ok(new { batchCode, prefix, productCode = req.ProductCode ?? "PRD.SP001", count = codes.Count, items = codes });
    }

    [HttpGet("lookup-serial-range")]
    [HttpGet("/api/v1/etem-support/verify-range")]
    public async Task<IActionResult> LookupSerialRange([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? batchCode)
        => Ok(await gap.LookupSerialRangeAsync(from, to, batchCode));

    [HttpGet("/api/v1/etem-support/pack-blocks")]
    public async Task<IActionResult> ListPackBlocks([FromQuery] string? blockType, [FromQuery] string? productCode, [FromQuery] string? boxNo, [FromQuery] string? idNo, [FromQuery] string? q)
        => Ok(new { items = await gap.ListPackBlocksAsync(blockType, productCode, boxNo, idNo, q) });

    [HttpPost("/api/v1/etem-support/pack-blocks")]
    public async Task<IActionResult> CreatePackBlock([FromBody] PackBlockSaveReq req)
        => FromBiz(await gap.CreatePackBlockAsync(req, "api"));

    [HttpPost("repair-activation")]
    [HttpPost("/api/v1/etem-support/repair-activation")]
    public async Task<IActionResult> RepairActivation([FromBody] RepairActivationReq req)
        => FromBiz(await gap.RepairActivationAsync(req, "api"));
}

public sealed record EtemBatchGenerateReq(string? Prefix, string? BatchCode, string? ProductCode, int Quantity = 10);
