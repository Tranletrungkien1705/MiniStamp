using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record PublicVerifyResponse(
    bool Found,
    bool Genuine,
    string QrId,
    string Title,
    string Message,
    int RiskScore,
    string RiskLevel,
    bool PinRequired,
    bool PinVerified,
    bool PinLocked,
    List<string> Warnings,
    List<string> FraudSignals,
    object? Product,
    object? Batch,
    object? Stamp);

public sealed class PublicVerifyReq
{
    public string QrId { get; set; } = "";
    public string? Pin { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? DetectedArea { get; set; }
    public string? DeviceFingerprint { get; set; }
}

public sealed class PublicWarrantyActivateReq
{
    public string QrId { get; set; } = "";
    public string? Pin { get; set; }
    public string Phone { get; set; } = "";
    public string? CustomerName { get; set; }
    public string? VinOrSerial { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? DetectedArea { get; set; }
    public bool PdplConsent { get; set; } = true;
}

public sealed class ResolveFraudAlertReq
{
    public string Status { get; set; } = "CONFIRMED_FAKE"; // INVESTIGATING | CONFIRMED_FAKE | DISMISSED
    public string? Note { get; set; }
}

public sealed class AssignBatchOutboundReq
{
    public string? InvOutNo { get; set; }
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
}

public sealed class RecallBatchReq
{
    public string? Reason { get; set; }
    public bool RevokeAllStamps { get; set; } = true;
}

public sealed record FraudBiSummary(
    int TotalBatches,
    int TotalStamps,
    int ActivatedCount,
    int VoidOrRecalledCount,
    int TotalScans24h,
    int OpenAlertsCount,
    int CriticalAlertsCount,
    int ConfirmedFakeCount,
    int GeoAnomalyCount,
    int ImpossibleTravelCount,
    Dictionary<string, int> BatchesByLifecycle,
    List<object> AreaBreakdown,
    List<object> RecentAlerts,
    List<object> TopScannedStamps);

public sealed record FraudAlertRow(
    int Id,
    string AlertNo,
    int StampId,
    string QrId,
    string? ProductName,
    int BatchId,
    string? BatchCode,
    string AlertType,
    string Severity,
    int RiskScore,
    double? DistanceKm,
    double? TravelSpeedKmh,
    string? AssignedAreaCode,
    string? DetectedArea,
    string? IpAddress,
    string Status,
    string? ResolutionNote,
    DateTime DetectedAtUtc,
    DateTime? ResolvedAtUtc,
    string? ResolvedBy);

public sealed record BatchLifecycleRow(
    int Id,
    string Code,
    int ProductId,
    string ProductCode,
    string ProductName,
    string LotNo,
    DateTime MfgDate,
    int Quantity,
    int ActivatedCount,
    int VoidCount,
    string LifecycleStatus,
    string? AssignedOutNo,
    string? AssignedDealerCode,
    string? AssignedAreaCode,
    DateTime? PrintedAt,
    string? PrintedBy,
    DateTime? AssignedAt,
    string? AssignedBy,
    DateTime? RecalledAt,
    string? RecallReason,
    DateTime CreatedAt,
    string CreatedBy);

public interface IStampEnterpriseService
{
    Task<PublicVerifyResponse> VerifyPublicWithGpsAsync(PublicVerifyReq req, string? ip);
    Task<(bool ok, string msg, object? certificate)> ActivateWarrantyPublicAsync(PublicWarrantyActivateReq req, string? ip);

    Task<List<FraudAlertRow>> ListFraudAlertsAsync(string? status, string? severity, string? q, string? areaCode = null);
    Task<(bool ok, string msg)> ResolveFraudAlertAsync(int id, ResolveFraudAlertReq req, string actor);

    Task<List<BatchLifecycleRow>> ListBatchLifecyclesAsync(string? lifecycleStatus, string? q);
    Task<(bool ok, string msg)> MarkBatchPrintedAsync(int batchId, string actor);
    Task<(bool ok, string msg)> AssignBatchToOutboundAsync(int batchId, AssignBatchOutboundReq req, string actor);
    Task<(bool ok, string msg)> RecallBatchAsync(int batchId, RecallBatchReq req, string actor);

    Task<List<object>> ListWarrantyActivationsAsync(string? q, int? batchId);
    Task<FraudBiSummary> GetFraudAnalyticsBiAsync(string? areaCode, int days = 30);
}

public class StampEnterpriseService(AppDbContext db, IAuditTrailService? audit = null) : IStampEnterpriseService
{
    private readonly IAuditTrailService _audit = audit ?? new AuditTrailService(db);
    public static double CalculateHaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = (lat2 - lat1) * Math.PI / 180.0;
        var dLon = (lon2 - lon1) * Math.PI / 180.0;
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(R * c, 2);
    }

    public async Task<PublicVerifyResponse> VerifyPublicWithGpsAsync(PublicVerifyReq req, string? ip)
    {
        var qr = (req.QrId ?? "").Trim();
        var s = await db.Stamps.IgnoreQueryFilters()
            .Include(x => x.Product)
            .Include(x => x.Batch)
            .FirstOrDefaultAsync(x => x.QrId == qr);

        if (s == null)
        {
            return new PublicVerifyResponse(false, false, qr,
                "KHÔNG XÁC THỰC ĐƯỢC",
                "Mã QR không tồn tại trong hệ thống MiniStamp — cảnh giác hàng giả mạo!",
                100, "CRITICAL", false, false, false,
                ["Không tìm thấy bản ghi phát hành cho mã QR này."], ["UNKNOWN_QR"],
                null, null, null);
        }

        var nowUtc = DateTime.UtcNow;
        var pinLocked = s.PinLockedUntilUtc.HasValue && s.PinLockedUntilUtc.Value > nowUtc;
        var pinSupplied = !string.IsNullOrWhiteSpace(req.Pin);
        var pinMatched = pinSupplied && string.Equals(s.Pin, req.Pin!.Trim(), StringComparison.OrdinalIgnoreCase);

        if (pinSupplied && !pinLocked && !pinMatched)
        {
            s.FailedPinCount++;
            if (s.FailedPinCount >= 5)
            {
                s.PinLockedUntilUtc = nowUtc.AddMinutes(15);
                pinLocked = true;
            }
        }
        else if (pinMatched)
        {
            s.FailedPinCount = 0;
            s.PinLockedUntilUtc = null;
        }

        var warnings = new List<string>();
        var signals = new List<string>();
        var riskScore = 0;

        if (s.Status == StampStatus.Void || s.Batch?.LifecycleStatus is "Recalled" or "Revoked")
        {
            warnings.Add($"Tem hoặc Lô {s.Batch?.Code} đã bị thu hồi / vô hiệu ({s.Batch?.RecallReason ?? "Chính sách NCC"}).");
            signals.Add("REVOKED_OR_RECALLED");
            riskScore += 90;
        }

        if (s.Batch?.LifecycleStatus is "Generated" or "Printed")
        {
            warnings.Add($"Cảnh báo: Lô tem {s.Batch.Code} chưa được xác nhận xuất kho phân phối (hiện đang ở trạng thái {s.Batch.LifecycleStatus}).");
            signals.Add("UNRELEASED_SCAN");
            riskScore += 45;
        }

        // Kiểm tra quét lặp bất thường & Impossible Travel GPS
        var prevGpsLog = await db.ScanLogs.IgnoreQueryFilters()
            .Where(l => l.StampId == s.Id && l.Latitude != null && l.Longitude != null)
            .OrderByDescending(l => l.ScannedAt)
            .FirstOrDefaultAsync();

        double? distKm = null;
        double? speedKmh = null;
        if (req.Latitude.HasValue && req.Longitude.HasValue && prevGpsLog is { Latitude: not null, Longitude: not null })
        {
            distKm = CalculateHaversineKm(prevGpsLog.Latitude.Value, prevGpsLog.Longitude.Value, req.Latitude.Value, req.Longitude.Value);
            var elapsedHours = Math.Max(0.016, Math.Abs((DateTime.Now - prevGpsLog.ScannedAt).TotalHours));
            if (elapsedHours <= 12.0 && distKm > 5.0)
            {
                speedKmh = Math.Round(distKm.Value / elapsedHours, 1);
                if (speedKmh > 150.0)
                {
                    warnings.Add($"Phát hiện Impossible Travel: Quét cách vị trí trước {distKm:0.##} km trong {(elapsedHours * 60):0} phút ({speedKmh:0.#} km/h).");
                    signals.Add("IMPOSSIBLE_TRAVEL");
                    riskScore += 65;
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(s.Batch?.AssignedAreaCode) && !string.IsNullOrWhiteSpace(req.DetectedArea))
        {
            if (!string.Equals(s.Batch.AssignedAreaCode.Trim(), req.DetectedArea.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                warnings.Add($"Cảnh báo Lấn vùng phân phối: Tem gán vùng '{s.Batch.AssignedAreaCode}' nhưng phát hiện quét tại '{req.DetectedArea.Trim()}'.");
                signals.Add("GEO_ANOMALY");
                riskScore += 40;
            }
        }

        s.ScanCount++;
        s.FirstScanAt ??= DateTime.Now;
        s.LastScanAt = DateTime.Now;

        if (s.ScanCount > 20)
        {
            warnings.Add($"Tem đã bị quét {s.ScanCount} lần — dấu hiệu bị sao chép mã QR.");
            signals.Add("OVER_SCAN");
            riskScore += 35;
        }

        if (pinLocked)
        {
            warnings.Add("Nhập sai mã PIN >= 5 lần — tạm khóa xác thực PIN 15 phút.");
            signals.Add("PIN_LOCKOUT");
            riskScore += 50;
        }

        if (s.ActivatedAt != null)
            warnings.Add($"Tem đã kích hoạt bảo hành ngày {s.ActivatedAt:dd/MM/yyyy} cho SĐT {MaskPhone(s.ActivatedPhone)}.");

        riskScore = Math.Min(100, riskScore);
        var riskLevel = riskScore >= 75 ? "CRITICAL" : riskScore >= 40 ? "HIGH" : riskScore >= 20 ? "MEDIUM" : "LOW";

        db.ScanLogs.Add(new ScanLog
        {
            OrgId = s.OrgId,
            StampId = s.Id,
            Ip = ip,
            Result = riskScore >= 40 ? $"Suspicious ({string.Join(",", signals)})" : (s.Status == StampStatus.Void ? "Void" : "Genuine"),
            Latitude = req.Latitude,
            Longitude = req.Longitude,
            DetectedArea = req.DetectedArea?.Trim(),
            DeviceFingerprint = req.DeviceFingerprint?.Trim(),
            RiskScore = riskScore
        });

        // Tạo Fraud Alert nếu phát hiện tín hiệu rủi ro >= 35
        if (riskScore >= 35 && signals.Count > 0)
        {
            var primarySignal = signals.Contains("IMPOSSIBLE_TRAVEL") ? "IMPOSSIBLE_TRAVEL"
                : signals.Contains("GEO_ANOMALY") ? "GEO_ANOMALY"
                : signals.Contains("UNRELEASED_SCAN") ? "UNRELEASED_SCAN"
                : signals.Contains("PIN_LOCKOUT") ? "PIN_LOCKOUT"
                : "OVER_SCAN";

            var seq = await db.StampFraudAlerts.IgnoreQueryFilters().CountAsync() + 1;
            db.StampFraudAlerts.Add(new StampFraudAlert
            {
                OrgId = s.OrgId,
                AlertNo = $"FRD-{DateTime.UtcNow:yyMMdd}-{seq:D4}",
                StampId = s.Id,
                QrId = s.QrId,
                ProductId = s.ProductId,
                ProductName = s.Product?.Name,
                BatchId = s.BatchId,
                BatchCode = s.Batch?.Code,
                AlertType = primarySignal,
                Severity = riskLevel,
                RiskScore = riskScore,
                PreviousLat = prevGpsLog?.Latitude,
                PreviousLng = prevGpsLog?.Longitude,
                CurrentLat = req.Latitude,
                CurrentLng = req.Longitude,
                DistanceKm = distKm,
                TravelSpeedKmh = speedKmh,
                AssignedAreaCode = s.Batch?.AssignedAreaCode,
                DetectedArea = req.DetectedArea?.Trim(),
                DeviceFingerprint = req.DeviceFingerprint?.Trim(),
                IpAddress = ip,
                Status = "OPEN",
                DetectedAtUtc = nowUtc
            });
        }

        await db.SaveChangesAsync();

        var genuine = s.Status != StampStatus.Void && s.Batch?.LifecycleStatus is not ("Recalled" or "Revoked");
        var title = !genuine ? "TEM ĐÃ VÔ HIỆU / THU HỒI"
            : riskScore >= 65 ? "CẢNH BÁO RỦI RO GIẢ MẠO CAO"
            : "SẢN PHẨM CHÍNH HÃNG";
        var msg = !genuine ? "Tem không còn hiệu lực sử dụng."
            : riskScore >= 65 ? "Phát hiện dấu hiệu quét bất thường — vui lòng đối chiếu mã PIN và liên hệ tổng đài NSX."
            : "Xác thực QR hợp lệ từ hệ thống MiniStamp QR Shield.";

        return new PublicVerifyResponse(
            true, genuine, s.QrId, title, msg, riskScore, riskLevel,
            PinRequired: !pinMatched, PinVerified: pinMatched, PinLocked: pinLocked,
            warnings, signals,
            Product: s.Product == null ? null : new { s.Product.Id, s.Product.Code, s.Product.Name, s.Product.Manufacturer, s.Product.WarrantyMonths, s.Product.ProductImagePathList, s.Product.ProductFilePathList, s.Product.ProductIntro, s.Product.Description },
            Batch: s.Batch == null ? null : new { s.Batch.Id, s.Batch.Code, s.Batch.LotNo, s.Batch.MfgDate, s.Batch.LifecycleStatus, s.Batch.AssignedAreaCode, s.Batch.AssignedDealerCode },
            Stamp: new { s.Id, s.QrId, s.ScanCount, status = (int)s.Status, statusText = Ui.Status(s.Status).text, activated = s.ActivatedAt, s.WarrantyEnd, s.WarrantyCustomerName, s.WarrantyVinOrSerial, s.HasSpun, prize = s.PrizeWon });
    }

    public async Task<(bool ok, string msg, object? certificate)> ActivateWarrantyPublicAsync(PublicWarrantyActivateReq req, string? ip)
    {
        if (string.IsNullOrWhiteSpace(req.QrId) || string.IsNullOrWhiteSpace(req.Phone))
            return (false, "Vui lòng nhập đầy đủ Mã QR và Số điện thoại kích hoạt.", null);
        if (!req.PdplConsent)
            return (false, "Cần đồng ý điều khoản xử lý dữ liệu bảo hành (Nghị định 13/2023 PDPL).", null);

        var s = await db.Stamps.IgnoreQueryFilters()
            .Include(x => x.Product)
            .Include(x => x.Batch)
            .FirstOrDefaultAsync(x => x.QrId == req.QrId.Trim());
        if (s == null) return (false, "Mã QR không tồn tại trong hệ thống.", null);
        if (s.Status == StampStatus.Void || s.Batch?.LifecycleStatus is "Recalled" or "Revoked")
            return (false, "Tem đã bị vô hiệu / thu hồi — không thể kích hoạt bảo hành.", null);
        if (s.PinLockedUntilUtc.HasValue && s.PinLockedUntilUtc.Value > DateTime.UtcNow)
            return (false, "Tem đang bị tạm khóa do nhập sai PIN quá 5 lần. Vui lòng thử lại sau 15 phút.", null);

        if (!string.IsNullOrWhiteSpace(req.Pin) && !string.Equals(s.Pin, req.Pin.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            s.FailedPinCount++;
            if (s.FailedPinCount >= 5) s.PinLockedUntilUtc = DateTime.UtcNow.AddMinutes(15);
            await db.SaveChangesAsync();
            return (false, $"Mã PIN cào không đúng (sai {s.FailedPinCount}/5 lần).", null);
        }

        if (s.ActivatedAt != null)
            return (false, $"Tem đã kích hoạt bảo hành ngày {s.ActivatedAt:dd/MM/yyyy} (Hết hạn {s.WarrantyEnd:dd/MM/yyyy}).", null);

        s.ActivatedAt = DateTime.Now;
        s.ActivatedPhone = req.Phone.Trim();
        s.WarrantyCustomerName = req.CustomerName?.Trim();
        s.WarrantyVinOrSerial = req.VinOrSerial?.Trim();
        s.Status = StampStatus.Activated;
        s.WarrantyEnd = DateTime.Today.AddMonths(Math.Max(1, s.Product?.WarrantyMonths ?? 12));
        s.FailedPinCount = 0;

        if (s.Batch != null && s.Batch.LifecycleStatus is "Generated" or "Printed" or "AssignedToOutbound")
            s.Batch.LifecycleStatus = "ActivatedByCustomer";

        db.ScanLogs.Add(new ScanLog
        {
            OrgId = s.OrgId,
            StampId = s.Id,
            Ip = ip,
            Result = "WarrantyActivated",
            Latitude = req.Latitude,
            Longitude = req.Longitude,
            DetectedArea = req.DetectedArea?.Trim(),
            RiskScore = 0
        });

        await db.SaveChangesAsync();

        var cert = new
        {
            qrId = s.QrId,
            productName = s.Product?.Name ?? "",
            manufacturer = s.Product?.Manufacturer ?? "",
            lotNo = s.Batch?.LotNo ?? "",
            batchCode = s.Batch?.Code ?? "",
            customerName = s.WarrantyCustomerName ?? req.Phone.Trim(),
            phone = s.ActivatedPhone,
            vinOrSerial = s.WarrantyVinOrSerial,
            activatedAt = s.ActivatedAt,
            warrantyEnd = s.WarrantyEnd,
            warrantyMonths = s.Product?.WarrantyMonths ?? 12
        };
        return (true, $"Kích hoạt bảo hành điện tử thành công — Hiệu lực đến {s.WarrantyEnd:dd/MM/yyyy}.", cert);
    }

    public async Task<List<FraudAlertRow>> ListFraudAlertsAsync(string? status, string? severity, string? q, string? areaCode = null)
    {
        var query = db.StampFraudAlerts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(a => a.Status == status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(severity)) query = query.Where(a => a.Severity == severity.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(areaCode))
        {
            var ac = areaCode.Trim();
            query = query.Where(a => a.AssignedAreaCode == ac || a.DetectedArea == ac);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(a => a.QrId.Contains(kw) || a.AlertNo.Contains(kw) || (a.BatchCode != null && a.BatchCode.Contains(kw)) || (a.ProductName != null && a.ProductName.Contains(kw)));
        }

        var rows = await query.OrderByDescending(a => a.DetectedAtUtc).Take(300).AsNoTracking().ToListAsync();
        return rows.Select(a => new FraudAlertRow(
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
        )).ToList();
    }

    public async Task<(bool ok, string msg)> ResolveFraudAlertAsync(int id, ResolveFraudAlertReq req, string actor)
    {
        var alert = await db.StampFraudAlerts.FirstOrDefaultAsync(a => a.Id == id);
        if (alert == null) return (false, "Không tìm thấy cảnh báo gian lận.");

        var st = (req.Status ?? "CONFIRMED_FAKE").Trim().ToUpperInvariant();
        if (st is not ("INVESTIGATING" or "CONFIRMED_FAKE" or "DISMISSED"))
            return (false, "Trạng thái xử lý cảnh báo không hợp lệ.");

        alert.Status = st;
        alert.ResolutionNote = req.Note?.Trim();
        alert.ResolvedAtUtc = DateTime.UtcNow;
        alert.ResolvedBy = actor;

        if (st == "CONFIRMED_FAKE")
        {
            var stamp = await db.Stamps.FirstOrDefaultAsync(s => s.Id == alert.StampId);
            if (stamp != null) stamp.Status = StampStatus.Void;
        }

        await db.SaveChangesAsync();
        return (true, $"Đã cập nhật cảnh báo {alert.AlertNo} sang trạng thái {st}.");
    }

    public async Task<List<BatchLifecycleRow>> ListBatchLifecyclesAsync(string? lifecycleStatus, string? q)
    {
        var query = db.Batches.AsNoTracking().Include(b => b.Product).AsQueryable();
        if (!string.IsNullOrWhiteSpace(lifecycleStatus))
            query = query.Where(b => b.LifecycleStatus == lifecycleStatus.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(b => b.Code.Contains(kw) || b.LotNo.Contains(kw) || (b.Product != null && b.Product.Name.Contains(kw)));
        }

        var batches = await query.OrderByDescending(b => b.CreatedAt).AsNoTracking().ToListAsync();
        var actCounts = await db.Stamps.AsNoTracking().Where(s => s.Status == StampStatus.Activated)
            .GroupBy(s => s.BatchId).Select(g => new { g.Key, Cnt = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Cnt);
        var voidCounts = await db.Stamps.AsNoTracking().Where(s => s.Status == StampStatus.Void)
            .GroupBy(s => s.BatchId).Select(g => new { g.Key, Cnt = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Cnt);

        return batches.Select(b => new BatchLifecycleRow(
            b.Id,
            b.Code,
            b.ProductId,
            b.Product?.Code ?? "",
            b.Product?.Name ?? "",
            b.LotNo,
            b.MfgDate,
            b.Quantity,
            actCounts.GetValueOrDefault(b.Id, 0),
            voidCounts.GetValueOrDefault(b.Id, 0),
            string.IsNullOrWhiteSpace(b.LifecycleStatus) ? "Generated" : b.LifecycleStatus,
            b.AssignedOutNo,
            b.AssignedDealerCode,
            b.AssignedAreaCode,
            b.PrintedAt,
            b.PrintedBy,
            b.AssignedAt,
            b.AssignedBy,
            b.RecalledAt,
            b.RecallReason,
            b.CreatedAt,
            b.CreatedBy
        )).ToList();
    }

    public async Task<(bool ok, string msg)> MarkBatchPrintedAsync(int batchId, string actor)
    {
        var b = await db.Batches.FirstOrDefaultAsync(x => x.Id == batchId);
        if (b == null) return (false, "Không tìm thấy lô tem.");
        if (b.LifecycleStatus is "Recalled" or "Revoked")
            return (false, $"Lô tem {b.Code} đã bị {b.LifecycleStatus}, không thể chuyển trạng thái in.");

        var before = new { b.Code, b.LotNo, b.LifecycleStatus, b.PrintedBy };
        b.LifecycleStatus = "Printed";
        b.PrintedAt = DateTime.UtcNow;
        b.PrintedBy = actor;
        _audit.AddEntry(
            "StampBatch",
            b.Code,
            $"Lô tem {b.Code} (Lô SX {b.LotNo})",
            "PRINT",
            actor,
            before,
            new { b.Code, b.LotNo, b.LifecycleStatus, b.PrintedBy },
            reason: $"Xác nhận in lô tem {b.Code}");
        await db.SaveChangesAsync();
        return (true, $"Đã xác nhận in thành công lô tem {b.Code} (Printed).");
    }

    public async Task<(bool ok, string msg)> AssignBatchToOutboundAsync(int batchId, AssignBatchOutboundReq req, string actor)
    {
        var b = await db.Batches.FirstOrDefaultAsync(x => x.Id == batchId);
        if (b == null) return (false, "Không tìm thấy lô tem.");
        if (b.LifecycleStatus is "Recalled" or "Revoked")
            return (false, $"Lô tem {b.Code} đã bị thu hồi ({b.LifecycleStatus}).");

        var before = new
        {
            b.Code,
            b.LotNo,
            b.LifecycleStatus,
            b.AssignedOutNo,
            b.AssignedDealerCode,
            b.AssignedAreaCode,
            b.AssignedBy
        };
        b.LifecycleStatus = "AssignedToOutbound";
        b.AssignedOutNo = string.IsNullOrWhiteSpace(req.InvOutNo) ? $"PX-QR-{b.Id:D4}" : req.InvOutNo.Trim();
        b.AssignedDealerCode = req.DealerCode?.Trim();
        b.AssignedAreaCode = req.AreaCode?.Trim();
        b.AssignedAt = DateTime.UtcNow;
        b.AssignedBy = actor;
        _audit.AddEntry(
            "StampBatch",
            b.Code,
            $"Lô tem {b.Code} (Lô SX {b.LotNo})",
            "ASSIGN_OUTBOUND",
            actor,
            before,
            new
            {
                b.Code,
                b.LotNo,
                b.LifecycleStatus,
                b.AssignedOutNo,
                b.AssignedDealerCode,
                b.AssignedAreaCode,
                b.AssignedBy
            },
            reason: $"Gắn lô tem {b.Code} vào phiếu xuất {b.AssignedOutNo}");
        await db.SaveChangesAsync();
        return (true, $"Đã gắn lô tem {b.Code} vào phiếu xuất {b.AssignedOutNo} (Khu vực: {b.AssignedAreaCode ?? "Toàn quốc"}).");
    }

    public async Task<(bool ok, string msg)> RecallBatchAsync(int batchId, RecallBatchReq req, string actor)
    {
        var b = await db.Batches.Include(x => x.Stamps).FirstOrDefaultAsync(x => x.Id == batchId);
        if (b == null) return (false, "Không tìm thấy lô tem.");

        var before = new
        {
            b.Code,
            b.LotNo,
            b.LifecycleStatus,
            b.RecallReason,
            voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void)
        };
        b.LifecycleStatus = req.RevokeAllStamps ? "Recalled" : "Revoked";
        b.RecalledAt = DateTime.UtcNow;
        b.RecallReason = string.IsNullOrWhiteSpace(req.Reason) ? "Thu hồi khẩn cấp theo yêu cầu quản trị" : req.Reason.Trim();

        int voided = 0;
        foreach (var s in b.Stamps)
        {
            if (s.Status != StampStatus.Void)
            {
                s.Status = StampStatus.Void;
                voided++;
            }
        }
        _audit.AddEntry(
            "StampBatch",
            b.Code,
            $"Lô tem {b.Code} (Lô SX {b.LotNo})",
            "RECALL",
            actor,
            before,
            new
            {
                b.Code,
                b.LotNo,
                b.LifecycleStatus,
                b.RecallReason,
                voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void),
                revokedCount = voided
            },
            reason: b.RecallReason);
        await db.SaveChangesAsync();
        return (true, $"Đã {b.LifecycleStatus} lô tem {b.Code} và vô hiệu hóa {voided} mã QR.");
    }

    public async Task<List<object>> ListWarrantyActivationsAsync(string? q, int? batchId)
    {
        var query = db.Stamps.AsNoTracking()
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .Where(s => s.Status == StampStatus.Activated || s.ActivatedAt != null);

        if (batchId.HasValue) query = query.Where(s => s.BatchId == batchId.Value);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(s => s.QrId.Contains(kw) || (s.ActivatedPhone != null && s.ActivatedPhone.Contains(kw))
                || (s.WarrantyCustomerName != null && s.WarrantyCustomerName.Contains(kw))
                || (s.WarrantyVinOrSerial != null && s.WarrantyVinOrSerial.Contains(kw)));
        }

        var list = await query.OrderByDescending(s => s.ActivatedAt).Take(300).AsNoTracking().ToListAsync();
        return list.Select(s => (object)new
        {
            s.Id,
            s.QrId,
            productCode = s.Product?.Code ?? "",
            productName = s.Product?.Name ?? "",
            batchCode = s.Batch?.Code ?? "",
            lotNo = s.Batch?.LotNo ?? "",
            s.ActivatedPhone,
            s.WarrantyCustomerName,
            s.WarrantyVinOrSerial,
            s.ActivatedAt,
            s.WarrantyEnd,
            warrantyMonths = s.Product?.WarrantyMonths ?? 12,
            s.ScanCount,
            s.PrizeWon
        }).ToList();
    }

    public async Task<FraudBiSummary> GetFraudAnalyticsBiAsync(string? areaCode, int days = 30)
    {
        var batches = await db.Batches.AsNoTracking().Include(b => b.Product).ToListAsync();
        var stamps = await db.Stamps.AsNoTracking().Include(s => s.Product).Include(s => s.Batch).ToListAsync();
        var alerts = await db.StampFraudAlerts.AsNoTracking()
            .Where(a => string.IsNullOrWhiteSpace(areaCode) || a.AssignedAreaCode == areaCode || a.DetectedArea == areaCode)
            .OrderByDescending(a => a.DetectedAtUtc)
            .ToListAsync();

        var since24h = DateTime.Now.AddHours(-24);
        var scans24h = await db.ScanLogs.AsNoTracking().CountAsync(l => l.ScannedAt >= since24h);

        var byLifecycle = batches
            .GroupBy(b => string.IsNullOrWhiteSpace(b.LifecycleStatus) ? "Generated" : b.LifecycleStatus)
            .ToDictionary(g => g.Key, g => g.Count());

        var areaGroups = alerts
            .GroupBy(a => a.DetectedArea ?? a.AssignedAreaCode ?? "Không xác định")
            .Select(g => (object)new
            {
                area = g.Key,
                totalAlerts = g.Count(),
                openAlerts = g.Count(x => x.Status is "OPEN" or "INVESTIGATING"),
                confirmedFake = g.Count(x => x.Status == "CONFIRMED_FAKE"),
                avgRiskScore = Math.Round(g.Average(x => x.RiskScore), 1)
            })
            .OrderByDescending(x => ((dynamic)x).totalAlerts)
            .ToList();

        var recentAlerts = alerts.Take(100).Select(a => (object)new
        {
            a.Id, a.AlertNo, a.QrId, a.ProductName, a.BatchCode, a.AlertType, a.Severity,
            a.RiskScore, a.DistanceKm, a.TravelSpeedKmh, a.AssignedAreaCode, a.DetectedArea, a.Status, a.DetectedAtUtc
        }).ToList();

        var topScanned = stamps
            .OrderByDescending(s => s.ScanCount)
            .Take(20)
            .Select(s => (object)new
            {
                s.QrId,
                productName = s.Product?.Name ?? "",
                batchCode = s.Batch?.Code ?? "",
                s.ScanCount,
                status = Ui.Status(s.Status).text,
                s.ActivatedPhone
            }).ToList();

        return new FraudBiSummary(
            TotalBatches: batches.Count,
            TotalStamps: stamps.Count,
            ActivatedCount: stamps.Count(s => s.Status == StampStatus.Activated),
            VoidOrRecalledCount: stamps.Count(s => s.Status == StampStatus.Void),
            TotalScans24h: scans24h,
            OpenAlertsCount: alerts.Count(a => a.Status is "OPEN" or "INVESTIGATING"),
            CriticalAlertsCount: alerts.Count(a => a.Severity is "CRITICAL" or "HIGH"),
            ConfirmedFakeCount: alerts.Count(a => a.Status == "CONFIRMED_FAKE"),
            GeoAnomalyCount: alerts.Count(a => a.AlertType == "GEO_ANOMALY"),
            ImpossibleTravelCount: alerts.Count(a => a.AlertType == "IMPOSSIBLE_TRAVEL"),
            BatchesByLifecycle: byLifecycle,
            AreaBreakdown: areaGroups,
            RecentAlerts: recentAlerts,
            TopScannedStamps: topScanned);
    }

    private static string MaskPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 6) return phone ?? "—";
        return phone[..3] + "****" + phone[^3..];
    }
}
