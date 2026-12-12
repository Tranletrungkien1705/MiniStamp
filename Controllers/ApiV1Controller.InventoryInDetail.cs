using Microsoft.AspNetCore.Mvc;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

public partial class ApiV1Controller
{
    private string CurrentActorName()
        => User?.Identity?.Name
           ?? User?.FindFirst("email")?.Value
           ?? User?.FindFirst("sub")?.Value
           ?? "api";

    private string CurrentVerifyBaseUrl()
        => Request?.Host.HasValue == true
            ? $"{Request.Scheme}://{Request.Host}"
            : "";

    [HttpGet("inventory-in/{id:int}/detail")]
    public async Task<IActionResult> GetInventoryInDetail(
        int id,
        [FromQuery] string? qrSearch = null,
        [FromQuery] string? qrProductCode = null,
        [FromQuery] string? qrStatus = null,
        [FromQuery] int qrPage = 1,
        [FromQuery] int qrPageSize = 20)
    {
        var res = await biz.GetInventoryInDetailAsync(
            id,
            qrSearch: qrSearch,
            qrProductCode: qrProductCode,
            qrStatus: qrStatus,
            qrPage: qrPage,
            qrPageSize: qrPageSize,
            verifyBaseUrl: CurrentVerifyBaseUrl());
        return FromBiz(res, x => x);
    }

    [HttpPost("inventory-in/full")]
    public async Task<IActionResult> CreateInventoryInFull([FromBody] InventoryInFullCreateRequest req)
    {
        var res = await biz.CreateInventoryInFullAsync(req, CurrentActorName(), CurrentVerifyBaseUrl());
        return FromBiz(res, x => new { id = x.Header.Id, item = x.Header, detail = x });
    }

    [HttpPost("inventory-in/{id:int}/generate-qrs")]
    public async Task<IActionResult> GenerateInventoryInQrs(int id, [FromBody] InventoryInGenerateQrRequest? req = null)
    {
        var res = await biz.GenerateInventoryInQrsAsync(id, req ?? new InventoryInGenerateQrRequest(), CurrentActorName(), CurrentVerifyBaseUrl());
        return FromBiz(res, x => x);
    }

    [HttpGet("inventory-in/{id:int}/pdf")]
    public async Task<IActionResult> ExportInventoryInPdf(int id, [FromServices] IStampExportService exportSvc)
    {
        var res = await biz.GetInventoryInDetailAsync(id, qrPage: 1, qrPageSize: 50, verifyBaseUrl: CurrentVerifyBaseUrl());
        if (!res.Ok || res.Data == null)
            return NotFound(new { errorCode = res.ErrorCode, error = res.Error });
        var bytes = exportSvc.ExportInventoryInDetailPdf(res.Data);
        var fname = $"PhieuNhapKho-{res.Data.Header.IF_InvInNo}.pdf";
        return File(bytes, "application/pdf", fname);
    }

    [HttpGet("inventory-in/{id:int}/excel")]
    public async Task<IActionResult> ExportInventoryInExcel(int id, [FromServices] IStampExportService exportSvc)
    {
        var res = await biz.GetInventoryInDetailAsync(id, qrPage: 1, qrPageSize: 200, verifyBaseUrl: CurrentVerifyBaseUrl());
        if (!res.Ok || res.Data == null)
            return NotFound(new { errorCode = res.ErrorCode, error = res.Error });
        var bytes = exportSvc.ExportInventoryInDetailExcel(res.Data);
        var fname = $"PhieuNhapKho-{res.Data.Header.IF_InvInNo}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fname);
    }
}
