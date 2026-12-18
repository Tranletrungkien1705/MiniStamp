using System.Text.Json.Serialization;

namespace MiniStamp.Models;

/// <summary>
/// Cạnh truy xuất nguồn gốc đa chặng (Lot Genealogy Tree):
/// RawBatch -> StampBatch -> Carton/Pallet -> Warehouse -> Dealer -> ConsumerScan.
/// </summary>
public class LotGenealogyEdge : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string EdgeCode { get; set; } = "";
    public string FromNodeType { get; set; } = "";      // RAW_BATCH | STAMP_BATCH | CARTON | PALLET | WAREHOUSE | DEALER | STAMP_UNIT | CONSUMER_SCAN
    public string FromNodeCode { get; set; } = "";
    public string FromNodeLabel { get; set; } = "";
    public string ToNodeType { get; set; } = "";
    public string ToNodeCode { get; set; } = "";
    public string ToNodeLabel { get; set; } = "";
    public string RelationType { get; set; } = "";      // PRODUCED_AS | ISSUED_TO_BATCH | PACKED_INTO_CARTON | PALLETIZED_TO | STORED_AT | SHIPPED_TO_DEALER | CONTAINS_STAMP | SCANNED_BY_CONSUMER
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public string? LotNo { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
    public string? EventRefNo { get; set; }
    public string? AreaCode { get; set; }
    public DateTime EventAtUtc { get; set; } = DateTime.UtcNow;
    public string? MetadataJson { get; set; }
}

/// <summary>
/// Chiến dịch mô phỏng &amp; thực thi thu hồi cách ly lô hàng / tem QR (Mock Recall &amp; Quarantine).
/// </summary>
public class RecallCampaign : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string CampaignCode { get; set; } = "";
    public string LotCode { get; set; } = "";
    public string? BatchCode { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "SIMULATED";    // SIMULATED | QUARANTINED | CANCELLED

    public int ImpactedWarehousesCount { get; set; }
    public int ImpactedDealersCount { get; set; }
    public int ImpactedCartonsCount { get; set; }
    public int ImpactedStampsCount { get; set; }
    public int ImpactedScansCount { get; set; }

    public string? BlastRadiusJson { get; set; }
    public string? NoticeSummary { get; set; }

    public string? SimulatedBy { get; set; }
    public DateTime SimulatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? QuarantinedBy { get; set; }
    public DateTime? QuarantinedAtUtc { get; set; }
    public int QuarantinedStampsCount { get; set; }
}

/// <summary>
/// Chi tiết chênh lệch từng trường (Field-level Diff) cho Audit Trail &amp; Restore Preview.
/// </summary>
public sealed record FieldChange(
    string Field,
    string Label,
    string? OldValue,
    string? NewValue,
    string ChangeType);

/// <summary>
/// Nhật ký kiểm toán thay đổi cấp trường (EntityAuditLog) với BeforeJson / AfterJson &amp; danh sách FieldChange.
/// </summary>
public class EntityAuditLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore]
    public Guid OrgId { get; set; }

    public string EntryCode { get; set; } = "";
    public string EntityType { get; set; } = "";        // StampBatch | Stamp | RecallCampaign | InvFInventoryIn | InvFInventoryOut
    public string EntityId { get; set; } = "";
    public string EntityDisplay { get; set; } = "";
    public string Action { get; set; } = "";            // CREATE | UPDATE | APPROVE | CANCEL | PRINT | ASSIGN_OUTBOUND | GENERATE_QR | RECALL | REVOKE | QUARANTINE
    public string Actor { get; set; } = "api";
    public string? ActorRole { get; set; }
    public string? Reason { get; set; }
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string? ChangedFieldsJson { get; set; }
    public int ChangedCount { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
