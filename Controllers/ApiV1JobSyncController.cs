using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Giám sát Worker đồng bộ Blockchain, Elasticsearch &amp; Tự động sinh Sự kiện Xuất kho (JobSync).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/job-sync")]
public class ApiV1JobSyncController(IJobSyncService svc, IStampExportService exportSvc, IInBrandGapService gap) : ControllerBase
{
    private const string PdfMime = "application/pdf";
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    [HttpGet("workers")]
    [HttpGet("/api/v1/jobsync/workers")]
    public async Task<IActionResult> ListWorkers()
        => Ok(new { items = await svc.ListWorkersAsync() });

    [HttpGet("/api/v1/jobsync/status")]
    public async Task<IActionResult> GetQueueStatus()
    {
        var workers = await svc.ListWorkersAsync();
        var logs = await svc.ListLogsAsync(null);
        var eltsJobs = await gap.ListEltsJobsAsync(null, null, null);
        var queSyncs = await gap.ListQueSyncsAsync(null, null, null, null);
        return Ok(new
        {
            workers,
            recentLogs = logs.Take(15),
            elts = new
            {
                total = eltsJobs.Count,
                pending = eltsJobs.Count(x => x.Status is "PENDING" or "PENDING_GATEWAY"),
                synced = eltsJobs.Count(x => x.Status is "SYNCED" or "SUCCEEDED")
            },
            queSync = new
            {
                total = queSyncs.Count,
                pendingElts = queSyncs.Count(x => x.FlagSync == "0"),
                pendingBlockchain = queSyncs.Count(x => x.FlagSyncBL == "0")
            }
        });
    }

    [HttpPost("workers/{code}/run")]
    [HttpPost("/api/v1/jobsync/workers/{code}/run")]
    [HttpPost("/api/v1/jobsync/trigger/{code}")]
    public async Task<IActionResult> RunWorker(string code)
        => FromBiz(await svc.RunWorkerAsync(code, "manual"));

    [HttpPost("workers/{code}/toggle")]
    [HttpPost("/api/v1/jobsync/workers/{code}/toggle")]
    public async Task<IActionResult> ToggleWorker(string code, [FromQuery] bool? enabled)
        => FromBiz(await svc.ToggleWorkerAsync(code, enabled));

    [HttpGet("logs")]
    [HttpGet("/api/v1/jobsync/logs")]
    public async Task<IActionResult> ListLogs([FromQuery] string? workerCode)
        => Ok(new { items = await svc.ListLogsAsync(workerCode) });

    [HttpGet("/api/v1/jobsync/elts-sync")]
    public async Task<IActionResult> ListEltsSyncJobs([FromQuery] string? syncScope, [FromQuery] string? status, [FromQuery] string? q)
        => Ok(new { items = await gap.ListEltsJobsAsync(syncScope, status, q) });

    [HttpPost("/api/v1/jobsync/elts-sync")]
    public async Task<IActionResult> TriggerEltsSync([FromBody] EltsTriggerReq req)
        => FromBiz(await gap.TriggerEltsSyncAsync(req, "manual"));

    [HttpGet("/api/v1/jobsync/que-sync")]
    public async Task<IActionResult> ListQueSync([FromQuery] string? tableCode, [FromQuery] string? flagSync, [FromQuery] string? flagSyncBL, [FromQuery] string? q)
        => Ok(new { items = await gap.ListQueSyncsAsync(tableCode, flagSync, flagSyncBL, q) });

    [HttpPost("/api/v1/jobsync/que-sync")]
    public async Task<IActionResult> CreateQueSync([FromBody] QueSyncCreateReq req)
        => FromBiz(await gap.CreateQueSyncAsync(req, "manual"));

    [HttpPost("/api/v1/jobsync/que-sync/{id:int}/dispatch")]
    public async Task<IActionResult> DispatchQueSync(int id)
        => FromBiz(await gap.DispatchQueSyncAsync(id, "manual"));

    [HttpGet("export.xlsx")]
    public async Task<IActionResult> ExportExcel()
    {
        var logs = await svc.ListLogsAsync(null);
        var bytes = exportSvc.ExportTableExcel(new TableExportRequest(
            "Nhật ký Đồng bộ JobSync (Blockchain · ELTS · Xuất kho)",
            $"Tổng {logs.Count} lượt thực thi",
            "MiniStamp-JobSync.xlsx",
            ["Mã Worker", "Mã phiên", "Số lô", "Thành công", "Lỗi", "TxHash / Chỉ mục", "Trạng thái", "Tóm tắt", "Thời gian"],
            logs.Select(l => new List<object?> { l.WorkerCode, l.RunNo, l.BatchCount, l.SuccessCount, l.ErrorCount, l.BlockChainTxHash ?? l.ElasticIndex ?? "—", l.Status, l.Summary, l.FinishedDTimeUTC }).ToList(),
            [26, 18, 10, 12, 10, 28, 14, 38, 20]));
        return File(bytes, XlsxMime, $"MiniStamp-JobSync-{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet("export.pdf")]
    public async Task<IActionResult> ExportPdf()
    {
        var logs = await svc.ListLogsAsync(null);
        var bytes = exportSvc.ExportTablePdf(new TableExportRequest(
            "BÁO CÁO GIÁM SÁT ĐỒNG BỘ BLOCKCHAIN & SỰ KIỆN XUẤT KHO",
            $"Tổng {logs.Count} lượt chạy Worker JobSync",
            "MiniStamp-JobSync.pdf",
            ["Mã Worker", "Phiên chạy", "SL", "Thành công", "TxHash / Chỉ mục", "Trạng thái", "Tóm tắt"],
            logs.Take(80).Select(l => new List<object?> { l.WorkerCode, l.RunNo, l.BatchCount, l.SuccessCount, l.BlockChainTxHash ?? l.ElasticIndex ?? "—", l.Status, l.Summary }).ToList(),
            [1.6, 1.1, 0.5, 0.7, 1.6, 0.9, 2.2]));
        return File(bytes, PdfMime, $"MiniStamp-JobSync-{DateTime.Now:yyyyMMdd}.pdf");
    }
}
