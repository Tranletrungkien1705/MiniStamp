using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record AuditTrailEntrySummary(
    int Id,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityDisplay,
    string Action,
    string Actor,
    string? ActorRole,
    string? Reason,
    int ChangedCount,
    DateTime CreatedAtUtc,
    List<FieldChange> ChangedFields);

public sealed record AuditTrailListResult(
    int Total,
    int Page,
    int PageSize,
    List<AuditTrailEntrySummary> Items,
    List<string> EntityTypes,
    List<string> Actions);

public sealed record AuditDiffDetailResult(
    int Id,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityDisplay,
    string Action,
    string Actor,
    string? ActorRole,
    string? Reason,
    DateTime CreatedAtUtc,
    string? BeforeJson,
    string? AfterJson,
    JsonNode? Before,
    JsonNode? After,
    int ChangedCount,
    List<FieldChange> FieldChanges,
    List<FieldChange> AllFields);

public sealed record AuditRestorePreviewResult(
    int EntryId,
    string EntryCode,
    string EntityType,
    string EntityId,
    string EntityDisplay,
    string Target,
    bool EntityFound,
    bool CanRestore,
    string Summary,
    JsonNode? CurrentSnapshot,
    JsonNode? TargetSnapshot,
    int DiffCount,
    List<FieldChange> RestoreChanges);

public interface IAuditTrailService
{
    EntityAuditLog AddEntry(
        string entityType,
        string entityId,
        string entityDisplay,
        string action,
        string actor,
        object? beforeObj,
        object? afterObj,
        string? reason = null,
        string? actorRole = null);

    Task<EntityAuditLog> RecordAsync(
        string entityType,
        string entityId,
        string entityDisplay,
        string action,
        string actor,
        object? beforeObj,
        object? afterObj,
        string? reason = null,
        string? actorRole = null);

    Task<AuditTrailListResult> QueryAsync(
        string? entityType = null,
        string? entityId = null,
        string? action = null,
        string? actor = null,
        string? q = null,
        int page = 1,
        int pageSize = 25);

    Task<AuditDiffDetailResult?> GetDiffAsync(int entryId);

    Task<AuditRestorePreviewResult?> RestorePreviewAsync(int entryId, string target = "before");
}

public class AuditTrailService(AppDbContext db) : IAuditTrailService
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private static readonly Dictionary<string, string> FieldLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["code"] = "Mã đối tượng",
        ["lotNo"] = "Số lô SX",
        ["quantity"] = "Số lượng",
        ["lifecycleStatus"] = "Trạng thái vòng đời",
        ["assignedOutNo"] = "Số phiếu xuất kho",
        ["assignedDealerCode"] = "Mã đại lý",
        ["assignedAreaCode"] = "Khu vực phân phối",
        ["printedAt"] = "Thời điểm in tem",
        ["printedBy"] = "Người xác nhận in",
        ["assignedAt"] = "Thời điểm xuất kho",
        ["assignedBy"] = "Người xuất kho",
        ["recalledAt"] = "Thời điểm thu hồi",
        ["recallReason"] = "Lý do thu hồi",
        ["revokedCount"] = "Số tem vô hiệu",
        ["voidCount"] = "Số tem đã khóa/thu hồi",
        ["status"] = "Trạng thái",
        ["iF_InvInNo"] = "Số phiếu nhập kho",
        ["invCodeIn"] = "Mã kho nhập",
        ["iF_InvInStatus"] = "Trạng thái phiếu nhập",
        ["flagQR"] = "Cờ sinh mã QR",
        ["totalValIn"] = "Tổng tiền nhập",
        ["totalValInDesc"] = "Chiết khấu nhập",
        ["totalValInAfterDesc"] = "Thành tiền sau CK",
        ["userDeliver"] = "Người giao hàng",
        ["apprBy"] = "Người phê duyệt",
        ["apprDTimeUTC"] = "Thời điểm phê duyệt",
        ["cancelBy"] = "Người hủy phiếu",
        ["iF_InvOutNo"] = "Số phiếu xuất kho",
        ["invCodeOut"] = "Mã kho xuất",
        ["customerCode"] = "Mã đại lý / KH",
        ["mct_CustomerName"] = "Tên đại lý / KH",
        ["iF_InvOutStatus"] = "Trạng thái phiếu xuất",
        ["totalValOut"] = "Tổng tiền xuất",
        ["totalValOutDesc"] = "Chiết khấu xuất",
        ["totalValOutAfterDesc"] = "Thành tiền sau CK",
        ["areaCode"] = "Khu vực",
        ["shippingAreaCode"] = "Khu vực giao",
        ["remark"] = "Ghi chú",
        ["qrGeneratedCount"] = "Số QR sinh thêm",
        ["totalQrCount"] = "Tổng số mã QR",
        ["campaignCode"] = "Mã chiến dịch thu hồi",
        ["lotCode"] = "Mã lô kiểm tra",
        ["reason"] = "Lý do",
        ["quarantinedStampsCount"] = "Số tem QR đã cách ly",
        ["impactedStampsCount"] = "Số tem QR ảnh hưởng",
        ["impactedDealersCount"] = "Số đại lý ảnh hưởng",
        ["impactedWarehousesCount"] = "Số kho ảnh hưởng"
    };

    public EntityAuditLog AddEntry(
        string entityType,
        string entityId,
        string entityDisplay,
        string action,
        string actor,
        object? beforeObj,
        object? afterObj,
        string? reason = null,
        string? actorRole = null)
    {
        var beforeJson = beforeObj == null ? null : SerializeNode(beforeObj);
        var afterJson = afterObj == null ? null : SerializeNode(afterObj);
        var allFields = ComputeFieldDiffs(beforeJson, afterJson);
        var changedFields = allFields.Where(f => f.ChangeType != "UNCHANGED").ToList();

        var entry = new EntityAuditLog
        {
            EntryCode = $"AUD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            EntityType = entityType.Trim(),
            EntityId = entityId.Trim(),
            EntityDisplay = string.IsNullOrWhiteSpace(entityDisplay) ? $"{entityType} #{entityId}" : entityDisplay.Trim(),
            Action = action.Trim().ToUpperInvariant(),
            Actor = string.IsNullOrWhiteSpace(actor) ? "api" : actor.Trim(),
            ActorRole = actorRole?.Trim(),
            Reason = reason?.Trim(),
            BeforeJson = beforeJson,
            AfterJson = afterJson,
            ChangedFieldsJson = JsonSerializer.Serialize(changedFields, JsonOpts),
            ChangedCount = changedFields.Count,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.EntityAuditLogs.Add(entry);
        return entry;
    }

    public async Task<EntityAuditLog> RecordAsync(
        string entityType,
        string entityId,
        string entityDisplay,
        string action,
        string actor,
        object? beforeObj,
        object? afterObj,
        string? reason = null,
        string? actorRole = null)
    {
        var entry = AddEntry(entityType, entityId, entityDisplay, action, actor, beforeObj, afterObj, reason, actorRole);
        await db.SaveChangesAsync();
        return entry;
    }

    public async Task<AuditTrailListResult> QueryAsync(
        string? entityType = null,
        string? entityId = null,
        string? action = null,
        string? actor = null,
        string? q = null,
        int page = 1,
        int pageSize = 25)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.EntityAuditLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(entityType))
        {
            var et = entityType.Trim();
            query = query.Where(x => x.EntityType == et);
        }
        if (!string.IsNullOrWhiteSpace(entityId))
        {
            var eid = entityId.Trim();
            query = query.Where(x => x.EntityId.Contains(eid));
        }
        if (!string.IsNullOrWhiteSpace(action))
        {
            var act = action.Trim().ToUpperInvariant();
            query = query.Where(x => x.Action == act);
        }
        if (!string.IsNullOrWhiteSpace(actor))
        {
            var a = actor.Trim();
            query = query.Where(x => x.Actor.Contains(a));
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x =>
                x.EntryCode.Contains(kw) ||
                x.EntityId.Contains(kw) ||
                x.EntityDisplay.Contains(kw) ||
                x.Actor.Contains(kw) ||
                (x.Reason != null && x.Reason.Contains(kw)));
        }

        var total = await query.CountAsync();
        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync();

        var entityTypes = await db.EntityAuditLogs.AsNoTracking()
            .Select(x => x.EntityType)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        var actions = await db.EntityAuditLogs.AsNoTracking()
            .Select(x => x.Action)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        var items = rows.Select(r => new AuditTrailEntrySummary(
            r.Id,
            r.EntryCode,
            r.EntityType,
            r.EntityId,
            r.EntityDisplay,
            r.Action,
            r.Actor,
            r.ActorRole,
            r.Reason,
            r.ChangedCount,
            r.CreatedAtUtc,
            DeserializeChanges(r.ChangedFieldsJson))).ToList();

        return new AuditTrailListResult(total, page, pageSize, items, entityTypes, actions);
    }

    public async Task<AuditDiffDetailResult?> GetDiffAsync(int entryId)
    {
        var row = await db.EntityAuditLogs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == entryId);
        if (row == null) return null;

        var allFields = ComputeFieldDiffs(row.BeforeJson, row.AfterJson);
        var changedFields = allFields.Where(f => f.ChangeType != "UNCHANGED").ToList();

        return new AuditDiffDetailResult(
            row.Id,
            row.EntryCode,
            row.EntityType,
            row.EntityId,
            row.EntityDisplay,
            row.Action,
            row.Actor,
            row.ActorRole,
            row.Reason,
            row.CreatedAtUtc,
            row.BeforeJson,
            row.AfterJson,
            ParseJsonNode(row.BeforeJson),
            ParseJsonNode(row.AfterJson),
            changedFields.Count,
            changedFields,
            allFields);
    }

    public async Task<AuditRestorePreviewResult?> RestorePreviewAsync(int entryId, string target = "before")
    {
        var row = await db.EntityAuditLogs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == entryId);
        if (row == null) return null;

        var normTarget = string.Equals(target?.Trim(), "after", StringComparison.OrdinalIgnoreCase) ? "after" : "before";
        var targetJson = normTarget == "after" ? row.AfterJson : row.BeforeJson;
        var targetNode = ParseJsonNode(targetJson);

        var (found, liveObj) = await LoadLiveSnapshotAsync(row.EntityType, row.EntityId);
        var currentJson = liveObj == null ? null : SerializeNode(liveObj);
        var currentNode = ParseJsonNode(currentJson);

        List<FieldChange> changes;
        bool canRestore;
        string summary;

        if (targetNode == null)
        {
            changes = [];
            canRestore = false;
            summary = normTarget == "before"
                ? "Bản ghi này là sự kiện khởi tạo (Before trống), không có snapshot trước để khôi phục."
                : "Không có snapshot đích (After) hợp lệ.";
        }
        else if (!found || currentNode == null)
        {
            changes = ComputeFieldDiffs(null, targetJson).Where(c => c.ChangeType != "UNCHANGED").ToList();
            canRestore = false;
            summary = $"Không tìm thấy thực thể hiện hành ({row.EntityType}: {row.EntityId}) trong CSDL — chỉ xem trước snapshot đích.";
        }
        else
        {
            changes = ComputeFieldDiffs(currentJson, targetJson).Where(c => c.ChangeType != "UNCHANGED").ToList();
            canRestore = changes.Count > 0;
            summary = changes.Count == 0
                ? $"Trạng thái hiện tại của {row.EntityDisplay} đã khớp hoàn toàn với snapshot '{normTarget}'."
                : $"Xem trước Dry-Run: Sẽ khôi phục {changes.Count} trường trên {row.EntityDisplay} về trạng thái '{normTarget}' (chưa ghi vào CSDL).";
        }

        return new AuditRestorePreviewResult(
            row.Id,
            row.EntryCode,
            row.EntityType,
            row.EntityId,
            row.EntityDisplay,
            normTarget,
            found,
            canRestore,
            summary,
            currentNode,
            targetNode,
            changes.Count,
            changes);
    }

    public static List<FieldChange> ComputeFieldDiffs(string? beforeJson, string? afterJson)
    {
        var bObj = ParseJsonNode(beforeJson) as JsonObject;
        var aObj = ParseJsonNode(afterJson) as JsonObject;
        var keys = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        if (bObj != null) foreach (var kv in bObj) keys.Add(kv.Key);
        if (aObj != null) foreach (var kv in aObj) keys.Add(kv.Key);

        var result = new List<FieldChange>();
        foreach (var key in keys)
        {
            var hasB = TryGetIgnoreCase(bObj, key, out var bVal);
            var hasA = TryGetIgnoreCase(aObj, key, out var aVal);
            var bStr = FormatNode(bVal);
            var aStr = FormatNode(aVal);

            var bEmpty = !hasB || bVal == null || string.IsNullOrEmpty(bStr);
            var aEmpty = !hasA || aVal == null || string.IsNullOrEmpty(aStr);

            string changeType;
            if (string.Equals(bStr, aStr, StringComparison.Ordinal))
            {
                changeType = "UNCHANGED";
            }
            else if (bEmpty && !aEmpty)
            {
                changeType = "ADDED";
            }
            else if (!bEmpty && aEmpty)
            {
                changeType = "REMOVED";
            }
            else
            {
                changeType = "MODIFIED";
            }

            FieldLabels.TryGetValue(key, out var label);
            result.Add(new FieldChange(
                Field: key,
                Label: label ?? key,
                OldValue: bEmpty ? null : bStr,
                NewValue: aEmpty ? null : aStr,
                ChangeType: changeType));
        }

        return result;
    }

    private async Task<(bool found, object? snapshot)> LoadLiveSnapshotAsync(string entityType, string entityId)
    {
        switch (entityType)
        {
            case "StampBatch":
            {
                StampBatch? batch = null;
                if (int.TryParse(entityId, out var bid))
                    batch = await db.Batches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == bid);
                batch ??= await db.Batches.AsNoTracking().FirstOrDefaultAsync(b => b.Code == entityId || b.LotNo == entityId);
                if (batch == null) return (false, null);
                var voidCount = await db.Stamps.AsNoTracking().CountAsync(s => s.BatchId == batch.Id && s.Status == StampStatus.Void);
                return (true, new
                {
                    batch.Code,
                    batch.LotNo,
                    batch.Quantity,
                    batch.LifecycleStatus,
                    batch.AssignedOutNo,
                    batch.AssignedDealerCode,
                    batch.AssignedAreaCode,
                    batch.PrintedBy,
                    batch.AssignedBy,
                    batch.RecallReason,
                    voidCount
                });
            }
            case "InvFInventoryIn":
            {
                InvFInventoryIn? inv = null;
                if (int.TryParse(entityId, out var iid))
                    inv = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == iid);
                inv ??= await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvInNo == entityId);
                if (inv == null) return (false, null);
                return (true, new
                {
                    inv.IF_InvInNo,
                    inv.InvCodeIn,
                    inv.IF_InvInStatus,
                    inv.FlagQR,
                    inv.TotalValIn,
                    inv.TotalValInDesc,
                    inv.TotalValInAfterDesc,
                    inv.UserDeliver,
                    inv.AreaCode,
                    inv.ApprBy,
                    inv.CancelBy,
                    inv.Remark
                });
            }
            case "InvFInventoryOut":
            {
                InvFInventoryOut? invOut = null;
                if (int.TryParse(entityId, out var oid))
                    invOut = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == oid);
                invOut ??= await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == entityId);
                if (invOut == null) return (false, null);
                return (true, new
                {
                    invOut.IF_InvOutNo,
                    invOut.InvCodeOut,
                    invOut.CustomerCode,
                    invOut.mct_CustomerName,
                    invOut.IF_InvOutStatus,
                    invOut.TotalValOut,
                    invOut.TotalValOutDesc,
                    invOut.TotalValOutAfterDesc,
                    invOut.AreaCode,
                    invOut.ShippingAreaCode,
                    invOut.ApprBy,
                    invOut.Remark
                });
            }
            case "RecallCampaign":
            {
                RecallCampaign? rc = null;
                if (int.TryParse(entityId, out var cid))
                    rc = await db.RecallCampaigns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == cid);
                rc ??= await db.RecallCampaigns.AsNoTracking().FirstOrDefaultAsync(x => x.CampaignCode == entityId);
                if (rc == null) return (false, null);
                return (true, new
                {
                    rc.CampaignCode,
                    rc.LotCode,
                    rc.BatchCode,
                    rc.Status,
                    rc.Reason,
                    rc.ImpactedWarehousesCount,
                    rc.ImpactedDealersCount,
                    rc.ImpactedStampsCount,
                    rc.QuarantinedStampsCount
                });
            }
            default:
                return (false, null);
        }
    }

    private static string? SerializeNode(object? value)
    {
        if (value == null) return null;
        if (value is string s) return s;
        return JsonSerializer.Serialize(value, JsonOpts);
    }

    private static JsonNode? ParseJsonNode(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            return JsonNode.Parse(json);
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Trace.TraceWarning("AuditTrailService JSON parse warning: " + ex.Message);
            return null;
        }
    }

    private static List<FieldChange> DeserializeChanges(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<FieldChange>>(json, JsonOpts) ?? [];
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Trace.TraceWarning("AuditTrailService FieldChange parse warning: " + ex.Message);
            return [];
        }
    }

    private static bool TryGetIgnoreCase(JsonObject? obj, string key, out JsonNode? value)
    {
        value = null;
        if (obj == null) return false;
        foreach (var kv in obj)
        {
            if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                value = kv.Value;
                return true;
            }
        }
        return false;
    }

    private static string? FormatNode(JsonNode? node)
    {
        if (node == null) return null;
        if (node is JsonValue jv)
        {
            if (jv.TryGetValue<string>(out var s)) return s;
            if (jv.TryGetValue<bool>(out var b)) return b ? "true" : "false";
            if (jv.TryGetValue<decimal>(out var dec)) return dec.ToString(CultureInfo.InvariantCulture);
            if (jv.TryGetValue<double>(out var dbl)) return dbl.ToString(CultureInfo.InvariantCulture);
        }
        return node.ToJsonString();
    }
}
