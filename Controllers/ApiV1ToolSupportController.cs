using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Công cụ Hỗ trợ Kỹ thuật eTem (port 1:1 13 tool ToolSupportEtem: CRC, HashPIN, ELTS, PXK, Neutral, Block, Noti).
/// </summary>
[ApiController]
[Route("api/v1/tool-support")]
public class ApiV1ToolSupportController(IInBrandGapService gap) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    [HttpGet("catalog")]
    public IActionResult GetCatalog()
        => Ok(new { items = gap.GetToolSupportCatalog() });

    [HttpGet("logs")]
    public async Task<IActionResult> ListLogs([FromQuery] string? toolCode)
        => Ok(new { items = await gap.ListToolLogsAsync(toolCode) });

    [HttpPost("execute")]
    public async Task<IActionResult> Execute([FromBody] ToolSupportRunReq req)
        => FromBiz(await gap.ExecuteToolAsync(req, "api"));

    [HttpGet("lookup-serial-range")]
    public async Task<IActionResult> LookupSerialRange([FromQuery] string? from, [FromQuery] string? to, [FromQuery] string? batchCode)
        => Ok(await gap.LookupSerialRangeAsync(from, to, batchCode));

    [HttpPost("repair-activation")]
    public async Task<IActionResult> RepairActivation([FromBody] RepairActivationReq req)
        => FromBiz(await gap.RepairActivationAsync(req, "api"));
}
