using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Giám sát Worker đồng bộ Blockchain, Elasticsearch &amp; Tự động sinh Sự kiện Xuất kho (JobSync).
/// </summary>
[ApiController]
[Route("api/v1/job-sync")]
public class ApiV1JobSyncController(IJobSyncService svc, IStampExportService exportSvc) : ControllerBase
{
    private const string PdfMime = "application/pdf";
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    [HttpGet("workers")]
    public async Task<IActionResult> ListWorkers()
        => Ok(new { items = await svc.ListWorkersAsync() });

    [HttpPost("workers/{code}/run")]
    public async Task<IActionResult> RunWorker(string code)
        => FromBiz(await svc.RunWorkerAsync(code, "manual"));

    [HttpPost("workers/{code}/toggle")]
    public async Task<IActionResult> ToggleWorker(string code, [FromQuery] bool? enabled)
        => FromBiz(await svc.ToggleWorkerAsync(code, enabled));

    [HttpGet("logs")]
    public async Task<IActionResult> ListLogs([FromQuery] string? workerCode)
        => Ok(new { items = await svc.ListLogsAsync(workerCode) });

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
