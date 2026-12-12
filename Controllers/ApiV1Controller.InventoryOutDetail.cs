using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

public partial class ApiV1Controller
{
    [HttpGet("inventory-out/{id:int}/detail")]
    public async Task<IActionResult> GetInventoryOutDetail(int id)
    {
        var res = await biz.GetInventoryOutDetailAsync(id);
        return FromBiz(res, d => new
        {
            master = ProjectInventoryOut(d.Master),
            details = d.Details.Select(ProjectOutDtl),
            qrs = d.Qrs.Select(ProjectOutQr),
            lots = d.Lots.Select(ProjectOutInstLot),
            serials = d.Serials.Select(ProjectOutSerial),
            covers = d.Covers.Select(ProjectExportCrossCover),
            attachFiles = d.AttachFiles.Select(ProjectAttachFile),
            auditLogs = d.AuditLogs
        });
    }

    [HttpGet("inventory-out/{id:int}/pdf")]
    public async Task<IActionResult> ExportInventoryOutPdf(int id, [FromServices] IStampExportService exportSvc)
    {
        var res = await biz.GetInventoryOutDetailAsync(id);
        if (!res.Ok || res.Data == null)
            return NotFound(new { errorCode = res.ErrorCode, error = res.Error });
        var bytes = exportSvc.ExportInventoryOutDetailPdf(res.Data);
        var fname = $"PhieuXuatKho-{res.Data.Master.IF_InvOutNo}.pdf";
        return File(bytes, "application/pdf", fname);
    }

    [HttpGet("inventory-out/{id:int}/excel")]
    public async Task<IActionResult> ExportInventoryOutExcel(int id, [FromServices] IStampExportService exportSvc)
    {
        var res = await biz.GetInventoryOutDetailAsync(id);
        if (!res.Ok || res.Data == null)
            return NotFound(new { errorCode = res.ErrorCode, error = res.Error });
        var bytes = exportSvc.ExportInventoryOutDetailExcel(res.Data);
        var fname = $"PhieuXuatKho-{res.Data.Master.IF_InvOutNo}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fname);
    }

    [HttpGet("batches/{id:int}/detail")]
    public async Task<IActionResult> GetBatchFullDetail(int id)
    {
        var b = await db.Batches.AsNoTracking()
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (b == null)
            return NotFound(new { error = "Không tìm thấy lô tem QR." });

        var stamps = await db.Stamps.AsNoTracking()
            .Where(s => s.BatchId == id)
            .OrderBy(s => s.Id)
            .Take(500)
            .ToListAsync();

        var totalStamps = await db.Stamps.AsNoTracking().CountAsync(s => s.BatchId == id);
        var activatedCount = await db.Stamps.AsNoTracking().CountAsync(s => s.BatchId == id && s.Status == StampStatus.Activated);
        var voidedCount = await db.Stamps.AsNoTracking().CountAsync(s => s.BatchId == id && s.Status == StampStatus.Void);
        var totalScans = await db.Stamps.AsNoTracking().Where(s => s.BatchId == id).SumAsync(s => (int?)s.ScanCount) ?? 0;

        var stampIdMap = stamps.ToDictionary(s => s.Id, s => s.QrId);
        var allBatchStampIds = await db.Stamps.AsNoTracking()
            .Where(s => s.BatchId == id)
            .Select(s => s.Id)
            .ToListAsync();

        var scanLogs = allBatchStampIds.Count > 0
            ? await db.ScanLogs.AsNoTracking()
                .Where(l => allBatchStampIds.Contains(l.StampId))
                .OrderByDescending(l => l.ScannedAt)
                .Take(200)
                .ToListAsync()
            : [];

        var fraudAlerts = await db.StampFraudAlerts.AsNoTracking()
            .Where(a => a.BatchId == id)
            .OrderByDescending(a => a.DetectedAtUtc)
            .Take(100)
            .ToListAsync();

        return Ok(new
        {
            batch = new
            {
                b.Id,
                b.Code,
                b.ProductId,
                productCode = b.Product?.Code ?? b.Product?.ProductCode ?? "",
                product = b.Product?.Name ?? "",
                b.LotNo,
                b.MfgDate,
                b.Quantity,
                totalStamps,
                activated = activatedCount,
                voided = voidedCount,
                totalScans,
                b.CreatedBy,
                b.CreatedAt,
                b.LifecycleStatus,
                b.AssignedOutNo,
                b.AssignedDealerCode,
                b.AssignedAreaCode,
                b.PrintedAt,
                b.PrintedBy,
                b.AssignedAt,
                b.AssignedBy,
                b.RecalledAt,
                b.RecallReason
            },
            stamps = stamps.Select(s => new
            {
                s.Id,
                s.QrId,
                s.Pin,
                status = (int)s.Status,
                statusText = Ui.Status(s.Status).text,
                s.ScanCount,
                s.ActivatedPhone,
                s.ActivatedAt,
                s.WarrantyEnd,
                s.WarrantyCustomerName,
                s.PrizeWon,
                s.FirstScanAt,
                s.LastScanAt
            }),
            scanLogs = scanLogs.Select(l => new
            {
                l.Id,
                l.StampId,
                qrId = stampIdMap.GetValueOrDefault(l.StampId, $"#{l.StampId}"),
                l.ScannedAt,
                l.Ip,
                l.Result,
                l.Latitude,
                l.Longitude,
                l.DetectedArea,
                l.DeviceFingerprint,
                l.RiskScore
            }),
            fraudAlerts = fraudAlerts.Select(a => new
            {
                a.Id,
                a.AlertNo,
                a.StampId,
                a.QrId,
                a.ProductName,
                a.BatchId,
                a.BatchCode,
                a.AlertType,
                a.Severity,
                a.RiskScore,
                a.DistanceKm,
                a.TravelSpeedKmh,
                a.AssignedAreaCode,
                a.DetectedArea,
                a.IpAddress,
                a.Status,
                a.ResolutionNote,
                a.DetectedAtUtc,
                a.ResolvedAtUtc,
                a.ResolvedBy
            })
        });
    }
}
