using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// API tài liệu pháp lý hóa đơn điện tử (port 1:1 GenEngine/V10 QDSuDungHDDT.docx).
/// Hỗ trợ xem trước JSON và tải trực tiếp file PDF (PdfSharpCore) + Word OOXML (.docx).
/// </summary>
[ApiController]
[Route("api/v1/legal-docs")]
public class LegalDocsController(ILegalDocService legalSvc) : ControllerBase
{
    private const string PdfMime = "application/pdf";
    private const string DocxMime = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    [AllowAnonymous]
    [HttpGet("qd-su-dung-hddt")]
    public async Task<IActionResult> PreviewQdHddt(
        [FromQuery] string? mst, [FromQuery] string? decisionNo, [FromQuery] string? effectiveDate,
        [FromQuery] string? certSubject, [FromQuery] string? certSerial,
        [FromQuery] string? formNo, [FromQuery] string? sign, [FromQuery] string? directorName)
    {
        var model = await legalSvc.ResolveQdHddtAsync(mst, decisionNo, effectiveDate, certSubject, certSerial, formNo, sign, directorName);
        return Ok(model);
    }

    [AllowAnonymous]
    [HttpGet("qd-su-dung-hddt.pdf")]
    public async Task<IActionResult> DownloadQdHddtPdf(
        [FromQuery] string? mst, [FromQuery] string? decisionNo, [FromQuery] string? effectiveDate,
        [FromQuery] string? certSubject, [FromQuery] string? certSerial,
        [FromQuery] string? formNo, [FromQuery] string? sign, [FromQuery] string? directorName)
    {
        var model = await legalSvc.ResolveQdHddtAsync(mst, decisionNo, effectiveDate, certSubject, certSerial, formNo, sign, directorName);
        var bytes = legalSvc.RenderQdHddtPdf(model);
        return File(bytes, PdfMime, $"QDSuDungHDDT-{model.Mst}.pdf");
    }

    [AllowAnonymous]
    [HttpGet("/api/v1/templates/qd-su-dung-hddt/pdf")]
    public async Task<IActionResult> DownloadQdHddtTemplateVinaPdf(
        [FromQuery] string? mst, [FromQuery] string? decisionNo, [FromQuery] string? effectiveDate,
        [FromQuery] string? certSubject, [FromQuery] string? certSerial,
        [FromQuery] string? formNo, [FromQuery] string? sign, [FromQuery] string? directorName)
    {
        var model = await legalSvc.ResolveQdHddtAsync(mst, decisionNo, effectiveDate, certSubject, certSerial, formNo, sign, directorName);
        var bytes = legalSvc.RenderQdHddtVinaPdf(model);
        return File(bytes, PdfMime, $"QDSuDungHDDT-{model.Mst}.pdf");
    }

    [AllowAnonymous]
    [HttpGet("qd-su-dung-hddt.docx")]
    public async Task<IActionResult> DownloadQdHddtDocx(
        [FromQuery] string? mst, [FromQuery] string? decisionNo, [FromQuery] string? effectiveDate,
        [FromQuery] string? certSubject, [FromQuery] string? certSerial,
        [FromQuery] string? formNo, [FromQuery] string? sign, [FromQuery] string? directorName)
    {
        var model = await legalSvc.ResolveQdHddtAsync(mst, decisionNo, effectiveDate, certSubject, certSerial, formNo, sign, directorName);
        var bytes = legalSvc.RenderQdHddtDocx(model);
        return File(bytes, DocxMime, $"QDSuDungHDDT-{model.Mst}.docx");
    }
}
