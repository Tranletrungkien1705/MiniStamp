using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/export")]
public class ExportController(IStampExportService svc) : ControllerBase
{
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string PdfMime = "application/pdf";

    [HttpGet("stamp.xlsx")]
    public async Task<IActionResult> ExportStampExcel()
    {
        var bytes = await svc.ExportStampExcelAsync();
        return File(bytes, XlsxMime, $"MiniStamp-Report-{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet("stamp.pdf")]
    public async Task<IActionResult> ExportStampPdf()
    {
        var bytes = await svc.ExportStampPdfAsync();
        return File(bytes, PdfMime, $"MiniStamp-Report-{DateTime.Now:yyyyMMdd}.pdf");
    }

    [HttpGet("fraud-bi.xlsx")]
    public async Task<IActionResult> ExportFraudBiExcel([FromQuery] string? areaCode)
    {
        var bytes = await svc.ExportFraudBiExcelAsync(areaCode);
        return File(bytes, XlsxMime, $"MiniStamp-FraudBI-{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet("fraud-bi.pdf")]
    public async Task<IActionResult> ExportFraudBiPdf([FromQuery] string? areaCode)
    {
        var bytes = await svc.ExportFraudBiPdfAsync(areaCode);
        return File(bytes, PdfMime, $"MiniStamp-FraudBI-{DateTime.Now:yyyyMMdd}.pdf");
    }

    [HttpPost("table.xlsx")]
    public IActionResult ExportTableExcel([FromBody] TableExportRequest req)
    {
        if (req.Headers == null || req.Headers.Count == 0)
            return BadRequest(new { error = "Cần danh sách cột Headers." });
        var bytes = svc.ExportTableExcel(req);
        var fname = string.IsNullOrWhiteSpace(req.FileName) ? "ministamp-export.xlsx" : EnsureExt(req.FileName, ".xlsx");
        return File(bytes, XlsxMime, fname);
    }

    [HttpPost("table.pdf")]
    public IActionResult ExportTablePdf([FromBody] TableExportRequest req)
    {
        if (req.Headers == null || req.Headers.Count == 0)
            return BadRequest(new { error = "Cần danh sách cột Headers." });
        var bytes = svc.ExportTablePdf(req);
        var fname = string.IsNullOrWhiteSpace(req.FileName) ? "ministamp-export.pdf" : EnsureExt(req.FileName, ".pdf");
        return File(bytes, PdfMime, fname);
    }

    private static string EnsureExt(string name, string ext)
        => name.EndsWith(ext, StringComparison.OrdinalIgnoreCase) ? name : name + ext;
}
