using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Trung tâm Máy in Tem Honeywell &amp; Spooler (port 1:1 2019.6.InBrandCloud/Dev/PrinterMng).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/printer-mng")]
public class ApiV1PrinterMngController(IPrinterMngService svc) : ControllerBase
{
    private const string PdfMime = "application/pdf";
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    [HttpGet("orders")]
    [HttpGet("jobs")]
    public async Task<IActionResult> ListOrders([FromQuery] string? q, [FromQuery] string? status)
        => Ok(new { items = await svc.ListOrdersAsync(q, status) });

    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder([FromBody] PrintOrderCreateReq req)
        => FromBiz(await svc.CreateOrderAsync(req, "api"));

    [HttpPost("jobs")]
    public async Task<IActionResult> CreateJob([FromBody] PrintOrderCreateReq req)
    {
        var created = await svc.CreateOrderAsync(req, "api");
        if (!created.Ok) return FromBiz(created);
        var payload = await svc.BuildZplAndTsplForOrderAsync(created.Data!.Id, Math.Min(created.Data.PrintQty, 12));
        return Ok(new
        {
            job = created.Data,
            id = created.Data.Id,
            printOrdNo = created.Data.PrintOrdNo,
            zpl = payload.Data?.Zpl ?? "",
            tspl = payload.Data?.Tspl ?? "",
            webSerial = payload.Data?.WebSerial
        });
    }

    [HttpPost("jobs/{id:int}/reprint")]
    public async Task<IActionResult> ReprintJob(int id, [FromBody] PrintBatchExecuteReq? req)
        => FromBiz(await svc.ReprintJobAsync(id, req?.BatchQty ?? 12, "api"));

    [HttpPost("jobs/{id:int}/error")]
    public async Task<IActionResult> AddJobError(int id, [FromBody] PrintJobErrorReq req)
        => FromBiz(await svc.AddJobErrorAsync(id, req, "api"));

    [HttpGet("zpl/{id:int}")]
    public async Task<IActionResult> GetJobZplTspl(int id, [FromQuery] int count = 12, [FromQuery] string? format = null)
    {
        var r = await svc.BuildZplAndTsplForOrderAsync(id, count);
        if (!r.Ok) return FromBiz(r);
        if (string.Equals(format, "zpl", StringComparison.OrdinalIgnoreCase) || string.Equals(format, "raw", StringComparison.OrdinalIgnoreCase))
            return File(System.Text.Encoding.UTF8.GetBytes(r.Data!.Zpl), "text/plain; charset=utf-8", $"{r.Data.PrintOrdNo}.zpl");
        if (string.Equals(format, "tspl", StringComparison.OrdinalIgnoreCase))
            return File(System.Text.Encoding.UTF8.GetBytes(r.Data!.Tspl), "text/plain; charset=utf-8", $"{r.Data.PrintOrdNo}.tspl");
        return Ok(r.Data);
    }

    [HttpPost("orders/{id:int}/print-batch")]
    public async Task<IActionResult> ExecuteBatch(int id, [FromBody] PrintBatchExecuteReq? req)
        => FromBiz(await svc.ExecutePrintBatchAsync(id, req?.BatchQty ?? 14, "api"));

    [HttpGet("orders/{id:int}/zpl")]
    public async Task<IActionResult> GetZpl(int id, [FromQuery] int count = 12)
    {
        var r = await svc.BuildZplForOrderAsync(id, count);
        if (!r.Ok) return FromBiz(r);
        return Content(r.Data!, "text/plain; charset=utf-8");
    }

    [HttpGet("orders/{id:int}/labels.pdf")]
    public async Task<IActionResult> DownloadLabelsPdf(int id, [FromQuery] int count = 12)
    {
        var r = await svc.BuildThermalLabelsPdfAsync(id, count);
        if (!r.Ok) return FromBiz(r);
        return File(r.Data!, PdfMime, $"Honeywell-Labels-{id}.pdf");
    }

    [HttpGet("export.xlsx")]
    public async Task<IActionResult> ExportExcel()
        => File(await svc.ExportOrdersExcelAsync(), XlsxMime, $"MiniStamp-PrinterMng-{DateTime.Now:yyyyMMdd}.xlsx");

    [HttpGet("errors")]
    public async Task<IActionResult> ListErrors([FromQuery] string? printOrdNo)
        => Ok(new { items = await svc.ListErrorsAsync(printOrdNo) });

    [HttpPost("errors")]
    public async Task<IActionResult> AddError([FromBody] PrintErrorAddReq req)
        => FromBiz(await svc.AddErrorAndReprintAsync(req, "api"));

    [HttpPost("errors/{id:int}/resolve")]
    public async Task<IActionResult> ResolveError(int id)
        => FromBiz(await svc.ResolveErrorAsync(id, "api"));

    [HttpGet("scanner-qc")]
    public async Task<IActionResult> ListScannerQc([FromQuery] string? printOrdNo)
        => Ok(new { items = await svc.ListScannerQcLogsAsync(printOrdNo) });

    [HttpPost("scanner-qc/verify")]
    public async Task<IActionResult> VerifyScannerQc([FromBody] ScannerQcCheckReq req)
        => FromBiz(await svc.VerifyScannerQcAsync(req));
}
