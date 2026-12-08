namespace MiniStamp.Models;

/// <summary>
/// Cảnh báo gian lận chống giả QR &amp; bất thường vị trí GPS / vận tốc di chuyển (Impossible Travel).
/// </summary>
public class StampFraudAlert : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public string AlertNo { get; set; } = "";
    public int StampId { get; set; }
    public string QrId { get; set; } = "";
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int BatchId { get; set; }
    public string? BatchCode { get; set; }
    public string AlertType { get; set; } = "GEO_ANOMALY";     // IMPOSSIBLE_TRAVEL | GEO_ANOMALY | OVER_SCAN | UNRELEASED_SCAN | PIN_LOCKOUT | VELOCITY
    public string Severity { get; set; } = "HIGH";             // LOW | MEDIUM | HIGH | CRITICAL
    public int RiskScore { get; set; }                         // 0..100
    public double? PreviousLat { get; set; }
    public double? PreviousLng { get; set; }
    public double? CurrentLat { get; set; }
    public double? CurrentLng { get; set; }
    public double? DistanceKm { get; set; }
    public double? TravelSpeedKmh { get; set; }
    public string? AssignedAreaCode { get; set; }
    public string? DetectedArea { get; set; }
    public string? DeviceFingerprint { get; set; }
    public string? IpAddress { get; set; }
    public string Status { get; set; } = "OPEN";               // OPEN | INVESTIGATING | CONFIRMED_FAKE | DISMISSED
    public string? ResolutionNote { get; set; }
    public DateTime DetectedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAtUtc { get; set; }
    public string? ResolvedBy { get; set; }

    public Stamp? Stamp { get; set; }
}
