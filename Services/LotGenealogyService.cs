using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record GenealogyNodeDto(
    string Id,
    string NodeType,
    string Code,
    string Label,
    int Level,
    int Hop,
    string Direction,
    string Status,
    string? ProductCode,
    string? ProductName,
    string? AreaCode,
    decimal Quantity,
    string? Unit,
    string? EventRefNo,
    string? EventAtUtc);

public sealed record GenealogyEdgeDto(
    string Id,
    string FromId,
    string ToId,
    string FromNodeType,
    string FromNodeCode,
    string ToNodeType,
    string ToNodeCode,
    string RelationType,
    string RelationLabel,
    decimal Quantity,
    string? Unit,
    string? EventRefNo,
    string? AreaCode,
    string? EventAtUtc);

public sealed record GenealogyBlastSummaryDto(
    int RawBatchesCount,
    int StampBatchesCount,
    int CartonsAndPalletsCount,
    int WarehousesCount,
    int DealersCount,
    int StampUnitsCount,
    int ConsumerScansCount,
    List<string> Warehouses,
    List<string> Dealers,
    List<string> Cartons,
    List<string> BatchCodes,
    List<string> SampleQrIds);

public sealed record GenealogyGraphDto(
    string Query,
    string Direction,
    int Depth,
    bool Found,
    List<string> SeedNodeIds,
    List<GenealogyNodeDto> Nodes,
    List<GenealogyEdgeDto> Edges,
    GenealogyBlastSummaryDto Summary);

public sealed record TraceableLotOptionDto(
    int BatchId,
    string BatchCode,
    string LotNo,
    string ProductCode,
    string ProductName,
    string LifecycleStatus,
    int StampCount,
    int ActivatedCount,
    int VoidOrRecalledCount,
    string? AssignedOutNo,
    string? AssignedDealerCode,
    string? AssignedAreaCode,
    DateTime MfgDate);

public sealed record GenealogyOverviewDto(
    int TotalEdges,
    int TotalBatches,
    int TotalRecallCampaigns,
    List<TraceableLotOptionDto> Lots,
    List<RecallCampaignSummaryDto> RecentCampaigns);

public sealed class SimulateRecallRequest
{
    public string LotCode { get; set; } = "";
    public string? Reason { get; set; }
}

public sealed class QuarantineRecallRequest
{
    public string? Reason { get; set; }
    public bool ConfirmQuarantine { get; set; } = true;
}

public sealed record RecallCampaignSummaryDto(
    int Id,
    string CampaignCode,
    string LotCode,
    string? BatchCode,
    string? ProductCode,
    string? ProductName,
    string Reason,
    string Status,
    int ImpactedWarehousesCount,
    int ImpactedDealersCount,
    int ImpactedCartonsCount,
    int ImpactedStampsCount,
    int ImpactedScansCount,
    int QuarantinedStampsCount,
    string? SimulatedBy,
    DateTime SimulatedAtUtc,
    string? QuarantinedBy,
    DateTime? QuarantinedAtUtc,
    string? NoticeSummary);

public sealed record RecallDetailDto(
    RecallCampaignSummaryDto Campaign,
    GenealogyBlastSummaryDto BlastRadius,
    string PrintableNotice,
    string NoticePdfUrl);

public sealed record RecallQuarantineResult(
    RecallCampaignSummaryDto Campaign,
    int QuarantinedBatchesCount,
    int QuarantinedStampsCount,
    int TotalImpactedStamps,
    string PrintableNotice,
    string NoticePdfUrl);

public interface ILotGenealogyService
{
    Task<GenealogyOverviewDto> GetOverviewAsync();
    Task<GenealogyGraphDto> GetGenealogyAsync(string lotOrSerial, string direction = "both", int depth = 6);
    Task<List<RecallCampaignSummaryDto>> ListRecallsAsync();
    Task<RecallDetailDto?> GetRecallAsync(int id);
    Task<(bool ok, string error, RecallDetailDto? data)> SimulateRecallAsync(SimulateRecallRequest req, string actor);
    Task<(bool ok, string error, RecallQuarantineResult? data)> QuarantineRecallAsync(int campaignId, QuarantineRecallRequest req, string actor);
    Task<byte[]?> ExportRecallNoticePdfAsync(int campaignId);
}

public class LotGenealogyService(AppDbContext db, ITenantContext tenant, IAuditTrailService? audit = null) : ILotGenealogyService
{
    private readonly IAuditTrailService _audit = audit ?? new AuditTrailService(db);

    private static string NodeKey(string nodeType, string nodeCode)
        => $"{nodeType.Trim().ToUpperInvariant()}:{nodeCode.Trim().ToUpperInvariant()}";

    private static int NodeLevel(string nodeType) => nodeType.ToUpperInvariant() switch
    {
        "RAW_BATCH" => 0,
        "STAMP_BATCH" => 1,
        "CARTON" => 2,
        "PALLET" => 2,
        "WAREHOUSE" => 3,
        "DEALER" => 4,
        "STAMP_UNIT" => 5,
        "CONSUMER_SCAN" => 6,
        _ => 3
    };

    private static string RelationLabel(string rel) => rel.ToUpperInvariant() switch
    {
        "PRODUCED_AS" => "Sản xuất thành lô",
        "ISSUED_TO_BATCH" => "Phát hành lô tem QR",
        "PACKED_INTO_CARTON" => "Đóng gói vào thùng",
        "PALLETIZED_TO" => "Xếp lên Pallet",
        "STORED_AT" => "Nhập lưu kho",
        "SHIPPED_TO_DEALER" => "Xuất phân phối đại lý",
        "CONTAINS_STAMP" => "Chứa mã tem QR",
        "SCANNED_BY_CONSUMER" => "Khách hàng quét / BH",
        _ => rel
    };

    public async Task<GenealogyOverviewDto> GetOverviewAsync()
    {
        var batches = await db.Batches.AsNoTracking()
            .Include(b => b.Product)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var stampStats = await db.Stamps.AsNoTracking()
            .GroupBy(s => s.BatchId)
            .Select(g => new
            {
                BatchId = g.Key,
                Total = g.Count(),
                Activated = g.Count(s => s.Status == StampStatus.Activated),
                Voided = g.Count(s => s.Status == StampStatus.Void)
            })
            .ToDictionaryAsync(x => x.BatchId);

        var lots = batches.Select(b =>
        {
            stampStats.TryGetValue(b.Id, out var st);
            return new TraceableLotOptionDto(
                b.Id,
                b.Code,
                b.LotNo,
                b.Product?.Code ?? "",
                b.Product?.Name ?? "—",
                string.IsNullOrWhiteSpace(b.LifecycleStatus) ? "Generated" : b.LifecycleStatus,
                st?.Total ?? b.Quantity,
                st?.Activated ?? 0,
                st?.Voided ?? 0,
                b.AssignedOutNo,
                b.AssignedDealerCode,
                b.AssignedAreaCode,
                b.MfgDate);
        }).ToList();

        var campaigns = await ListRecallsAsync();
        var edgeCount = await db.LotGenealogyEdges.AsNoTracking().CountAsync();

        return new GenealogyOverviewDto(edgeCount, batches.Count, campaigns.Count, lots, campaigns.Take(20).ToList());
    }

    public async Task<GenealogyGraphDto> GetGenealogyAsync(string lotOrSerial, string direction = "both", int depth = 6)
    {
        var q = (lotOrSerial ?? "").Trim();
        var normDir = NormalizeDirection(direction);
        var maxDepth = Math.Clamp(depth, 1, 10);

        if (string.IsNullOrWhiteSpace(q))
        {
            return new GenealogyGraphDto("", normDir, maxDepth, false, [], [], [],
                new GenealogyBlastSummaryDto(0, 0, 0, 0, 0, 0, 0, [], [], [], [], []));
        }

        var (nodesById, allEdges) = await BuildUnifiedGraphAsync(q);

        // Tìm seed nodes khớp q
        var seedIds = new List<string>();
        foreach (var n in nodesById.Values)
        {
            if (string.Equals(n.Code, q, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(n.Id, q, StringComparison.OrdinalIgnoreCase))
            {
                seedIds.Add(n.Id);
            }
        }

        // Nếu chưa khớp trực tiếp NodeCode -> tìm theo LotNo trên StampBatch hoặc Edge
        if (seedIds.Count == 0)
        {
            var matchingBatchCodes = await db.Batches.AsNoTracking()
                .Where(b => b.LotNo == q || b.Code == q || b.LotNo.Contains(q) || b.Code.Contains(q))
                .Select(b => b.Code)
                .ToListAsync();
            foreach (var bc in matchingBatchCodes)
            {
                var k = NodeKey("STAMP_BATCH", bc);
                if (nodesById.ContainsKey(k) && !seedIds.Contains(k)) seedIds.Add(k);
            }
        }

        if (seedIds.Count == 0)
        {
            foreach (var n in nodesById.Values)
            {
                if (n.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    n.Label.Contains(q, StringComparison.OrdinalIgnoreCase))
                {
                    seedIds.Add(n.Id);
                }
            }
        }

        if (seedIds.Count == 0)
        {
            return new GenealogyGraphDto(q, normDir, maxDepth, false, [], [], [],
                new GenealogyBlastSummaryDto(0, 0, 0, 0, 0, 0, 0, [], [], [], [], []));
        }

        var outAdj = new Dictionary<string, List<GenealogyEdgeDto>>(StringComparer.OrdinalIgnoreCase);
        var inAdj = new Dictionary<string, List<GenealogyEdgeDto>>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in allEdges)
        {
            if (!outAdj.TryGetValue(e.FromId, out var ol)) { ol = []; outAdj[e.FromId] = ol; }
            ol.Add(e);
            if (!inAdj.TryGetValue(e.ToId, out var il)) { il = []; inAdj[e.ToId] = il; }
            il.Add(e);
        }

        var visitedHop = new Dictionary<string, (int hop, string dir)>(StringComparer.OrdinalIgnoreCase);
        var includedEdgeIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var sid in seedIds)
            visitedHop[sid] = (0, "seed");

        if (normDir is "forward" or "both")
        {
            var queue = new Queue<(string id, int hop)>(seedIds.Select(id => (id, 0)));
            var seenFwd = new HashSet<string>(seedIds, StringComparer.OrdinalIgnoreCase);
            while (queue.Count > 0)
            {
                var (curr, hop) = queue.Dequeue();
                if (hop >= maxDepth) continue;
                if (!outAdj.TryGetValue(curr, out var edges)) continue;
                foreach (var edge in edges)
                {
                    includedEdgeIds.Add(edge.Id);
                    if (!visitedHop.ContainsKey(edge.ToId))
                        visitedHop[edge.ToId] = (hop + 1, "downstream");
                    if (seenFwd.Add(edge.ToId))
                        queue.Enqueue((edge.ToId, hop + 1));
                }
            }
        }

        if (normDir is "backward" or "both")
        {
            var queue = new Queue<(string id, int hop)>(seedIds.Select(id => (id, 0)));
            var seenBwd = new HashSet<string>(seedIds, StringComparer.OrdinalIgnoreCase);
            while (queue.Count > 0)
            {
                var (curr, hop) = queue.Dequeue();
                if (hop >= maxDepth) continue;
                if (!inAdj.TryGetValue(curr, out var edges)) continue;
                foreach (var edge in edges)
                {
                    includedEdgeIds.Add(edge.Id);
                    if (!visitedHop.ContainsKey(edge.FromId))
                        visitedHop[edge.FromId] = (hop + 1, "upstream");
                    if (seenBwd.Add(edge.FromId))
                        queue.Enqueue((edge.FromId, hop + 1));
                }
            }
        }

        var resultNodes = visitedHop.Keys
            .Where(nodesById.ContainsKey)
            .Select(id =>
            {
                var n = nodesById[id];
                var (hop, dir) = visitedHop[id];
                return n with { Hop = hop, Direction = dir };
            })
            .OrderBy(n => n.Level)
            .ThenBy(n => n.Hop)
            .ThenBy(n => n.Code)
            .ToList();

        var resultEdges = allEdges
            .Where(e => includedEdgeIds.Contains(e.Id) && visitedHop.ContainsKey(e.FromId) && visitedHop.ContainsKey(e.ToId))
            .OrderBy(e => nodesById.GetValueOrDefault(e.FromId)?.Level ?? 0)
            .ThenBy(e => e.FromNodeCode)
            .ToList();

        var summary = BuildSummaryFromGraph(resultNodes);
        return new GenealogyGraphDto(q, normDir, maxDepth, true, seedIds, resultNodes, resultEdges, summary);
    }

    public async Task<List<RecallCampaignSummaryDto>> ListRecallsAsync()
    {
        var list = await db.RecallCampaigns.AsNoTracking()
            .OrderByDescending(c => c.SimulatedAtUtc)
            .ThenByDescending(c => c.Id)
            .Take(100)
            .ToListAsync();
        return list.Select(MapCampaign).ToList();
    }

    public async Task<RecallDetailDto?> GetRecallAsync(int id)
    {
        var c = await db.RecallCampaigns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return null;
        var blast = DeserializeBlast(c.BlastRadiusJson);
        return new RecallDetailDto(
            MapCampaign(c),
            blast,
            BuildPrintableNotice(c, blast),
            $"/api/v1/recalls/{c.Id}/notice.pdf");
    }

    public async Task<(bool ok, string error, RecallDetailDto? data)> SimulateRecallAsync(SimulateRecallRequest req, string actor)
    {
        var lotCode = (req.LotCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(lotCode))
            return (false, "Vui lòng nhập Mã lô sản xuất, Mã lô tem hoặc Mã QR cần mô phỏng thu hồi.", null);

        var reason = string.IsNullOrWhiteSpace(req.Reason)
            ? $"Mô phỏng thu hồi & đánh giá phạm vi ảnh hưởng cho mã '{lotCode}'"
            : req.Reason.Trim();

        var graph = await GetGenealogyAsync(lotCode, "both", 6);
        var batches = await FindMatchingBatchesAsync(lotCode, graph.Summary.BatchCodes);

        if (!graph.Found && batches.Count == 0)
            return (false, $"Không tìm thấy dữ liệu lô hoặc tem QR khớp với '{lotCode}'.", null);

        var batchIds = batches.Select(b => b.Id).ToList();
        var stamps = batchIds.Count > 0
            ? await db.Stamps.AsNoTracking().Where(s => batchIds.Contains(s.BatchId)).ToListAsync()
            : await db.Stamps.AsNoTracking().Where(s => s.QrId == lotCode).ToListAsync();

        var stampIds = stamps.Select(s => s.Id).ToList();
        var scansCount = stampIds.Count > 0
            ? await db.ScanLogs.AsNoTracking().CountAsync(l => stampIds.Contains(l.StampId))
            : graph.Summary.ConsumerScansCount;

        var firstBatch = batches.FirstOrDefault();
        var prod = firstBatch != null
            ? await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == firstBatch.ProductId)
            : null;

        var dealers = graph.Summary.Dealers.ToList();
        if (firstBatch != null && !string.IsNullOrWhiteSpace(firstBatch.AssignedDealerCode) &&
            !dealers.Any(d => d.Contains(firstBatch.AssignedDealerCode, StringComparison.OrdinalIgnoreCase)))
        {
            var cust = await db.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerCode == firstBatch.AssignedDealerCode);
            dealers.Add(cust != null ? $"{cust.CustomerCode} - {cust.CustomerName}" : firstBatch.AssignedDealerCode);
        }

        var warehouses = graph.Summary.Warehouses.ToList();
        var cartons = graph.Summary.Cartons.ToList();
        var impactedStampsCount = Math.Max(stamps.Count, graph.Summary.StampUnitsCount);
        var impactedScansCount = Math.Max(scansCount, graph.Summary.ConsumerScansCount);

        var blast = new GenealogyBlastSummaryDto(
            RawBatchesCount: graph.Summary.RawBatchesCount,
            StampBatchesCount: Math.Max(batches.Count, graph.Summary.StampBatchesCount),
            CartonsAndPalletsCount: cartons.Count,
            WarehousesCount: warehouses.Count,
            DealersCount: dealers.Count,
            StampUnitsCount: impactedStampsCount,
            ConsumerScansCount: impactedScansCount,
            Warehouses: warehouses,
            Dealers: dealers,
            Cartons: cartons,
            BatchCodes: batches.Select(b => b.Code).Union(graph.Summary.BatchCodes).Distinct().ToList(),
            SampleQrIds: stamps.Take(25).Select(s => s.QrId).Union(graph.Summary.SampleQrIds).Distinct().Take(25).ToList());

        var seq = await db.RecallCampaigns.AsNoTracking().CountAsync() + 1;
        var campaign = new RecallCampaign
        {
            CampaignCode = $"RCL-{DateTime.UtcNow:yyyyMMdd}-{seq:D4}",
            LotCode = firstBatch?.LotNo ?? lotCode,
            BatchCode = firstBatch?.Code ?? blast.BatchCodes.FirstOrDefault(),
            ProductCode = prod?.Code ?? prod?.ProductCode,
            ProductName = prod?.Name ?? "Sản phẩm truy xuất MiniStamp",
            Reason = reason,
            Status = "SIMULATED",
            ImpactedWarehousesCount = blast.WarehousesCount,
            ImpactedDealersCount = blast.DealersCount,
            ImpactedCartonsCount = blast.CartonsAndPalletsCount,
            ImpactedStampsCount = blast.StampUnitsCount,
            ImpactedScansCount = blast.ConsumerScansCount,
            BlastRadiusJson = JsonSerializer.Serialize(blast),
            SimulatedBy = actor,
            SimulatedAtUtc = DateTime.UtcNow,
            QuarantinedStampsCount = 0
        };
        campaign.NoticeSummary = $"[MÔ PHỎNG] Lô {campaign.LotCode} ({campaign.BatchCode ?? "—"}): {campaign.ImpactedWarehousesCount} kho, {campaign.ImpactedDealersCount} đại lý, {campaign.ImpactedCartonsCount} kiện/pallet, {campaign.ImpactedStampsCount} tem QR, {campaign.ImpactedScansCount} lượt quét.";

        db.RecallCampaigns.Add(campaign);
        _audit.AddEntry(
            "RecallCampaign",
            campaign.CampaignCode,
            $"Chiến dịch mô phỏng thu hồi {campaign.CampaignCode} · Lô {campaign.LotCode}",
            "SIMULATE",
            actor,
            null,
            new
            {
                campaign.CampaignCode,
                campaign.LotCode,
                campaign.BatchCode,
                campaign.Status,
                campaign.Reason,
                campaign.ImpactedWarehousesCount,
                campaign.ImpactedDealersCount,
                campaign.ImpactedStampsCount
            },
            reason: reason,
            actorRole: "Quản trị Chất lượng & Thu hồi");
        await db.SaveChangesAsync();

        var dto = new RecallDetailDto(
            MapCampaign(campaign),
            blast,
            BuildPrintableNotice(campaign, blast),
            $"/api/v1/recalls/{campaign.Id}/notice.pdf");
        return (true, "", dto);
    }

    public async Task<(bool ok, string error, RecallQuarantineResult? data)> QuarantineRecallAsync(
        int campaignId,
        QuarantineRecallRequest req,
        string actor)
    {
        var campaign = await db.RecallCampaigns.FirstOrDefaultAsync(x => x.Id == campaignId);
        if (campaign == null)
            return (false, "Không tìm thấy chiến dịch thu hồi cần cách ly.", null);

        var reason = string.IsNullOrWhiteSpace(req.Reason) ? campaign.Reason : req.Reason.Trim();
        var blast = DeserializeBlast(campaign.BlastRadiusJson);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var campaignBefore = new
            {
                campaign.CampaignCode,
                campaign.Status,
                campaign.Reason,
                campaign.QuarantinedStampsCount
            };

            var batchQuery = db.Batches.Include(b => b.Stamps).AsQueryable();
            var targetCodes = blast.BatchCodes.ToList();
            if (!string.IsNullOrWhiteSpace(campaign.BatchCode) && !targetCodes.Contains(campaign.BatchCode))
                targetCodes.Add(campaign.BatchCode);

            var batches = await batchQuery
                .Where(b => b.LotNo == campaign.LotCode || b.Code == campaign.LotCode || targetCodes.Contains(b.Code))
                .ToListAsync();

            // Trường hợp lotCode là 1 QrId đơn lẻ
            var directStamps = await db.Stamps
                .Where(s => s.QrId == campaign.LotCode || blast.SampleQrIds.Contains(s.QrId))
                .ToListAsync();

            int flippedStamps = 0;
            int totalStampsTouched = 0;
            var nowUtc = DateTime.UtcNow;

            foreach (var b in batches)
            {
                var beforeBatch = new
                {
                    b.Code,
                    b.LotNo,
                    b.LifecycleStatus,
                    b.RecallReason,
                    voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void)
                };

                b.LifecycleStatus = "Recalled";
                b.RecalledAt = nowUtc;
                b.RecallReason = reason;

                foreach (var s in b.Stamps)
                {
                    totalStampsTouched++;
                    if (s.Status != StampStatus.Void)
                    {
                        s.Status = StampStatus.Void;
                        flippedStamps++;
                    }
                }

                var afterBatch = new
                {
                    b.Code,
                    b.LotNo,
                    b.LifecycleStatus,
                    b.RecallReason,
                    voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void),
                    stampStatus = "RECALLED"
                };

                _audit.AddEntry(
                    "StampBatch",
                    b.Code,
                    $"Lô tem {b.Code} (Lô SX {b.LotNo})",
                    "RECALL",
                    actor,
                    beforeBatch,
                    afterBatch,
                    reason: $"Cách ly theo chiến dịch {campaign.CampaignCode}: {reason}",
                    actorRole: "Quản trị Chất lượng & Thu hồi");
            }

            foreach (var s in directStamps)
            {
                if (batches.Any(b => b.Id == s.BatchId)) continue;
                totalStampsTouched++;
                if (s.Status != StampStatus.Void)
                {
                    s.Status = StampStatus.Void;
                    flippedStamps++;
                }
            }

            // Đánh dấu NG trên InvInventoryVerifiedID thuộc lô bị thu hồi
            var verifiedIds = await db.InventoryVerifiedIDs
                .Where(v => v.ProductionLotNo == campaign.LotCode)
                .ToListAsync();
            foreach (var v in verifiedIds)
            {
                v.FlagNG = "1";
                v.LogLUBy = actor;
                v.LogLUDTimeUTC = nowUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }

            campaign.Status = "QUARANTINED";
            campaign.Reason = reason;
            campaign.QuarantinedBy = actor;
            campaign.QuarantinedAtUtc = nowUtc;
            campaign.QuarantinedStampsCount = Math.Max(flippedStamps, totalStampsTouched);
            campaign.ImpactedStampsCount = Math.Max(campaign.ImpactedStampsCount, totalStampsTouched);
            campaign.NoticeSummary = $"[ĐÃ CÁCH LY KHẨN CẤP] {campaign.CampaignCode} · Lô {campaign.LotCode} · Đã khóa {campaign.QuarantinedStampsCount} tem QR sang trạng thái RECALLED tại {campaign.ImpactedWarehousesCount} kho & {campaign.ImpactedDealersCount} đại lý.";

            _audit.AddEntry(
                "RecallCampaign",
                campaign.CampaignCode,
                $"Cách ly khẩn cấp {campaign.CampaignCode} · Lô {campaign.LotCode}",
                "QUARANTINE",
                actor,
                campaignBefore,
                new
                {
                    campaign.CampaignCode,
                    campaign.Status,
                    campaign.Reason,
                    campaign.QuarantinedStampsCount,
                    quarantinedBatchesCount = batches.Count,
                    stampStatus = "RECALLED"
                },
                reason: reason,
                actorRole: "Quản trị Chất lượng & Thu hồi");

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var noticeText = BuildPrintableNotice(campaign, blast);
            return (true, "", new RecallQuarantineResult(
                MapCampaign(campaign),
                batches.Count,
                flippedStamps,
                Math.Max(totalStampsTouched, campaign.ImpactedStampsCount),
                noticeText,
                $"/api/v1/recalls/{campaign.Id}/notice.pdf"));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return (false, "Lỗi thực thi giao dịch cách ly lô hàng: " + ex.Message, null);
        }
    }

    public async Task<byte[]?> ExportRecallNoticePdfAsync(int campaignId)
    {
        var c = await db.RecallCampaigns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == campaignId);
        if (c == null) return null;

        var org = await db.Orgs.AsNoTracking().FirstOrDefaultAsync(o => o.Id == tenant.OrgId);
        var orgName = org?.Name ?? "Doanh nghiệp VinaCore MiniStamp";
        var blast = DeserializeBlast(c.BlastRadiusJson);
        var statusLabel = c.Status == "QUARANTINED" ? "ĐÃ CÁCH LY KHẨN CẤP (RECALLED)" : "BẢN MÔ PHỎNG THU HỒI (SIMULATED)";

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP QR SHIELD · THÔNG BÁO THU HỒI & CÁCH LY LÔ HÀNG",
            $"PHIẾU THÔNG BÁO THU HỒI LÔ {c.LotCode} ({c.CampaignCode})",
            $"Đơn vị phát hành: {orgName}  |  Trạng thái: {statusLabel}  |  Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"Mã chiến dịch: {c.CampaignCode} | Lô: {c.LotCode}",
            "Văn bản thông báo thu hồi lô hàng & vô hiệu hóa tem QR — Hệ thống MiniStamp",
            landscape: false);

        pdf.AddKpiRow(new (string, string)[]
        {
            ("Kho lưu trữ ảnh hưởng", c.ImpactedWarehousesCount.ToString("N0")),
            ("Đại lý phân phối", c.ImpactedDealersCount.ToString("N0")),
            ("Thùng / Pallet", c.ImpactedCartonsCount.ToString("N0")),
            ("Tem QR ảnh hưởng", c.ImpactedStampsCount.ToString("N0")),
            ("Tem đã cách ly", c.QuarantinedStampsCount.ToString("N0"))
        });

        pdf.AddSectionHeading("1. Thông tin Chiến dịch Thu hồi & Nguyên nhân");
        pdf.AddTable(
            ["Hạng mục", "Nội dung chi tiết"],
            [1.6, 3.8],
            [
                ["Mã chiến dịch", c.CampaignCode],
                ["Số lô SX / Mã lô", $"{c.LotCode} (Lô tem: {c.BatchCode ?? "—"})"],
                ["Sản phẩm", $"{c.ProductCode ?? ""} - {c.ProductName ?? "—"}"],
                ["Trạng thái xử lý", statusLabel],
                ["Lý do thu hồi", c.Reason],
                ["Người mô phỏng", $"{c.SimulatedBy ?? "—"} ({c.SimulatedAtUtc:dd/MM/yyyy HH:mm} UTC)"],
                ["Người thực thi cách ly", c.QuarantinedAtUtc.HasValue ? $"{c.QuarantinedBy ?? "—"} ({c.QuarantinedAtUtc:dd/MM/yyyy HH:mm} UTC)" : "Chưa kích hoạt cách ly thực tế"]
            ]);

        pdf.AddSectionHeading("2. Danh sách Kho & Đại lý trong Bán kính Ảnh hưởng (Blast Radius)");
        var scopeRows = new List<IReadOnlyList<string>>();
        foreach (var w in blast.Warehouses)
            scopeRows.Add(["Kho nội bộ", w, c.Status == "QUARANTINED" ? "Phong tỏa xuất kho" : "Cần kiểm tra tồn"]);
        foreach (var d in blast.Dealers)
            scopeRows.Add(["Đại lý phân phối", d, c.Status == "QUARANTINED" ? "Ngưng bán & hoàn trả lô" : "Cảnh báo dự kiến"]);
        foreach (var ct in blast.Cartons)
            scopeRows.Add(["Thùng / Pallet", ct, c.Status == "QUARANTINED" ? "Niêm phong cách ly" : "Theo dõi"]);
        if (scopeRows.Count == 0)
            scopeRows.Add(["Phạm vi chung", $"Lô {c.LotCode}", statusLabel]);

        pdf.AddTable(
            ["Phân loại nút", "Mã / Tên đơn vị", "Biện pháp xử lý"],
            [1.3, 2.7, 1.8],
            scopeRows);

        pdf.AddSectionHeading("3. Hướng dẫn Vận hành & Khóa Mã QR");
        pdf.AddTable(
            ["Bước", "Hành động bắt buộc"],
            [0.8, 4.6],
            [
                ["Bước 1", "Ngừng ngay mọi giao dịch xuất kho / bán lẻ đối với các mã thùng, pallet và serial thuộc lô nêu trên."],
                ["Bước 2", "Các mã QR đã cách ly tự động trả về cảnh báo 'TEM ĐÃ VÔ HIỆU / THU HỒI' trên Cổng Tra cứu Công khai."],
                ["Bước 3", "Đại lý lập biên bản kiểm đếm hoàn hàng về kho tổng để đối soát với Bộ phận KCS."]
            ]);

        return pdf.Finish();
    }

    private async Task<(Dictionary<string, GenealogyNodeDto> nodes, List<GenealogyEdgeDto> edges)> BuildUnifiedGraphAsync(string focusQuery)
    {
        var nodes = new Dictionary<string, GenealogyNodeDto>(StringComparer.OrdinalIgnoreCase);
        var edges = new List<GenealogyEdgeDto>();
        var edgeSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void UpsertNode(string type, string code, string label, string status = "ACTIVE", string? productCode = null, string? productName = null, string? areaCode = null, decimal qty = 0, string? unit = null, string? refNo = null, DateTime? at = null)
        {
            if (string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(code)) return;
            var id = NodeKey(type, code);
            if (!nodes.ContainsKey(id))
            {
                nodes[id] = new GenealogyNodeDto(
                    id, type.ToUpperInvariant(), code.Trim(), string.IsNullOrWhiteSpace(label) ? code.Trim() : label.Trim(),
                    NodeLevel(type), 0, "node", status, productCode, productName, areaCode, qty, unit, refNo,
                    at?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            }
        }

        void AddEdge(string fromType, string fromCode, string fromLabel, string toType, string toCode, string toLabel, string rel, decimal qty = 0, string? unit = null, string? refNo = null, string? areaCode = null, DateTime? at = null, string? prodCode = null, string? prodName = null, string fromStatus = "ACTIVE", string toStatus = "ACTIVE")
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode)) return;
            UpsertNode(fromType, fromCode, fromLabel, fromStatus, prodCode, prodName, areaCode, qty, unit, refNo, at);
            UpsertNode(toType, toCode, toLabel, toStatus, prodCode, prodName, areaCode, qty, unit, refNo, at);

            var fromId = NodeKey(fromType, fromCode);
            var toId = NodeKey(toType, toCode);
            var sig = $"{fromId}|{toId}|{rel.ToUpperInvariant()}";
            if (!edgeSet.Add(sig)) return;

            edges.Add(new GenealogyEdgeDto(
                $"E-{edges.Count + 1}",
                fromId, toId,
                fromType.ToUpperInvariant(), fromCode.Trim(),
                toType.ToUpperInvariant(), toCode.Trim(),
                rel.ToUpperInvariant(), RelationLabel(rel),
                qty, unit, refNo, areaCode,
                at?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)));
        }

        // 1. Cạnh khai báo tường minh từ bảng LotGenealogyEdges
        var explicitEdges = await db.LotGenealogyEdges.AsNoTracking().ToListAsync();
        foreach (var e in explicitEdges)
        {
            AddEdge(e.FromNodeType, e.FromNodeCode, e.FromNodeLabel,
                e.ToNodeType, e.ToNodeCode, e.ToNodeLabel,
                e.RelationType, e.Quantity, e.Unit, e.EventRefNo, e.AreaCode, e.EventAtUtc,
                e.ProductCode, e.ProductName);
        }

        // 2. Liên kết động từ StampBatch -> Warehouses / Dealers / Cartons / Stamps / ScanLogs
        var customers = await db.Customers.AsNoTracking().ToListAsync();
        var custMap = customers.ToDictionary(c => c.CustomerCode, c => c, StringComparer.OrdinalIgnoreCase);
        var inventories = await db.MstInventories.AsNoTracking().ToListAsync();
        var invMap = inventories.ToDictionary(i => i.InvCode, i => i, StringComparer.OrdinalIgnoreCase);

        var batches = await db.Batches.AsNoTracking().Include(b => b.Product).ToListAsync();
        var batchById = batches.ToDictionary(b => b.Id);
        var batchByLot = batches.GroupBy(b => b.LotNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        foreach (var b in batches)
        {
            var rawCode = string.IsNullOrWhiteSpace(b.LotNo) ? $"RAW-{b.Code}" : $"RAW-{b.LotNo}";
            var batchStatus = string.IsNullOrWhiteSpace(b.LifecycleStatus) ? "Generated" : b.LifecycleStatus;
            AddEdge("RAW_BATCH", rawCode, $"Lô nguyên liệu / SX {b.LotNo}",
                "STAMP_BATCH", b.Code, $"Lô tem {b.Code} ({b.LotNo} · {b.Quantity} tem)",
                "ISSUED_TO_BATCH", b.Quantity, "TEM", b.Code, b.AssignedAreaCode, b.CreatedAt,
                b.Product?.Code, b.Product?.Name, "ACTIVE", batchStatus);

            if (!string.IsNullOrWhiteSpace(b.AssignedDealerCode))
            {
                custMap.TryGetValue(b.AssignedDealerCode, out var dealer);
                var dealerLabel = dealer != null ? $"{dealer.CustomerCode} · {dealer.CustomerName}" : b.AssignedDealerCode;
                AddEdge("STAMP_BATCH", b.Code, $"Lô tem {b.Code}",
                    "DEALER", b.AssignedDealerCode, dealerLabel,
                    "SHIPPED_TO_DEALER", b.Quantity, "TEM", b.AssignedOutNo ?? b.Code, b.AssignedAreaCode, b.AssignedAt ?? b.CreatedAt,
                    b.Product?.Code, b.Product?.Name, batchStatus, "ACTIVE");
            }
        }

        // 3. Phiếu nhập kho + Block/Thùng + Phiếu xuất kho
        var invInDtls = await db.InventoryInDtls.AsNoTracking().ToListAsync();
        foreach (var d in invInDtls)
        {
            if (string.IsNullOrWhiteSpace(d.LotNo)) continue;
            var warehouseCode = string.IsNullOrWhiteSpace(d.InvCodeInActual) ? d.InvCodeIn : d.InvCodeInActual;
            if (string.IsNullOrWhiteSpace(warehouseCode)) continue;
            invMap.TryGetValue(warehouseCode, out var inv);
            var whLabel = inv != null ? $"{inv.InvCode} · {inv.InvName}" : warehouseCode;

            if (batchByLot.TryGetValue(d.LotNo, out var b))
            {
                AddEdge("STAMP_BATCH", b.Code, $"Lô tem {b.Code}",
                    "WAREHOUSE", warehouseCode, whLabel,
                    "STORED_AT", d.Qty, d.UnitCode, d.IF_InvInNo, null, null, d.ProductCode, d.mp_ProductName);
            }
            else
            {
                AddEdge("RAW_BATCH", $"RAW-{d.LotNo}", $"Lô SX {d.LotNo}",
                    "WAREHOUSE", warehouseCode, whLabel,
                    "STORED_AT", d.Qty, d.UnitCode, d.IF_InvInNo, null, null, d.ProductCode, d.mp_ProductName);
            }
        }

        var blocks = await db.DvpPackBlockSamePrds.AsNoTracking().ToListAsync();
        foreach (var blk in blocks)
        {
            var batchCode = !string.IsNullOrWhiteSpace(blk.LotNo) && batchByLot.TryGetValue(blk.LotNo, out var b)
                ? b.Code
                : null;
            if (!string.IsNullOrWhiteSpace(blk.BoxNo))
            {
                if (batchCode != null)
                {
                    AddEdge("STAMP_BATCH", batchCode, $"Lô tem {batchCode}",
                        "CARTON", blk.BoxNo, $"Thùng QR {blk.BoxNo}",
                        "PACKED_INTO_CARTON", blk.Qty, "SP", blk.BlockNo, null, null, blk.ProductCode, blk.ProductName);
                }
                if (!string.IsNullOrWhiteSpace(blk.BlockNo))
                {
                    AddEdge("CARTON", blk.BoxNo, $"Thùng QR {blk.BoxNo}",
                        "PALLET", blk.BlockNo, $"Kiện / Block {blk.BlockNo}",
                        "PALLETIZED_TO", blk.Qty, "SP", blk.BlockNo, null, null, blk.ProductCode, blk.ProductName);
                }
                if (!string.IsNullOrWhiteSpace(blk.InvCode) && !string.IsNullOrWhiteSpace(blk.BlockNo))
                {
                    invMap.TryGetValue(blk.InvCode, out var inv);
                    AddEdge("PALLET", blk.BlockNo, $"Kiện / Block {blk.BlockNo}",
                        "WAREHOUSE", blk.InvCode, inv != null ? $"{inv.InvCode} · {inv.InvName}" : blk.InvCode,
                        "STORED_AT", blk.Qty, "SP", blk.IF_InvInNo ?? blk.BlockNo, null, null, blk.ProductCode, blk.ProductName);
                }
            }
        }

        var invOuts = await db.InventoryOuts.AsNoTracking().ToListAsync();
        var invOutMap = invOuts.ToDictionary(o => o.IF_InvOutNo, o => o, StringComparer.OrdinalIgnoreCase);
        var invOutDtls = await db.InventoryOutDtls.AsNoTracking().ToListAsync();
        foreach (var d in invOutDtls)
        {
            if (!invOutMap.TryGetValue(d.IF_InvOutNo, out var outMaster)) continue;
            var whCode = d.InvCodeOutActual ?? outMaster.InvCodeOut;
            var dealerCode = outMaster.CustomerCode;
            if (!string.IsNullOrWhiteSpace(whCode) && !string.IsNullOrWhiteSpace(dealerCode))
            {
                invMap.TryGetValue(whCode, out var inv);
                custMap.TryGetValue(dealerCode, out var cust);
                AddEdge("WAREHOUSE", whCode, inv != null ? $"{inv.InvCode} · {inv.InvName}" : whCode,
                    "DEALER", dealerCode, cust != null ? $"{cust.CustomerCode} · {cust.CustomerName}" : (outMaster.mct_CustomerName ?? dealerCode),
                    "SHIPPED_TO_DEALER", d.Qty, d.UnitCode, d.IF_InvOutNo, outMaster.AreaCode, null, d.ProductCode, d.mp_ProductName);
            }
            if (!string.IsNullOrWhiteSpace(d.ProductLotNo) && batchByLot.TryGetValue(d.ProductLotNo, out var b) && !string.IsNullOrWhiteSpace(whCode))
            {
                invMap.TryGetValue(whCode, out var inv);
                AddEdge("STAMP_BATCH", b.Code, $"Lô tem {b.Code}",
                    "WAREHOUSE", whCode, inv != null ? $"{inv.InvCode} · {inv.InvName}" : whCode,
                    "STORED_AT", d.Qty, d.UnitCode, d.IF_InvOutNo, outMaster.AreaCode, null, d.ProductCode, d.mp_ProductName);
            }
        }

        // 4. Tem QR & lượt quét người tiêu dùng (giới hạn 150 tem để BFS nhanh & rõ ràng, luôn bao gồm QR đang tìm)
        var stamps = await db.Stamps.AsNoTracking()
            .Include(s => s.Product)
            .Where(s => s.QrId == focusQuery || s.ScanCount > 0 || s.Status != StampStatus.Generated ||
                        (s.Batch != null && (s.Batch.LotNo == focusQuery || s.Batch.Code == focusQuery)))
            .OrderByDescending(s => s.ScanCount)
            .ThenBy(s => s.Id)
            .Take(120)
            .ToListAsync();

        var stampIds = stamps.Select(s => s.Id).ToList();
        var scanLogs = stampIds.Count > 0
            ? await db.ScanLogs.AsNoTracking()
                .Where(l => stampIds.Contains(l.StampId))
                .OrderByDescending(l => l.ScannedAt)
                .Take(150)
                .ToListAsync()
            : [];
        var scansByStamp = scanLogs.GroupBy(l => l.StampId).ToDictionary(g => g.Key, g => g.ToList());

        foreach (var s in stamps)
        {
            if (!batchById.TryGetValue(s.BatchId, out var b)) continue;
            var stampStatus = s.Status == StampStatus.Void ? "RECALLED" : s.Status == StampStatus.Activated ? "ACTIVATED" : "GENERATED";
            AddEdge("STAMP_BATCH", b.Code, $"Lô tem {b.Code}",
                "STAMP_UNIT", s.QrId, $"Tem QR {s.QrId} ({stampStatus})",
                "CONTAINS_STAMP", 1, "TEM", b.Code, b.AssignedAreaCode, s.ActivatedAt ?? b.CreatedAt,
                s.Product?.Code, s.Product?.Name,
                string.IsNullOrWhiteSpace(b.LifecycleStatus) ? "Generated" : b.LifecycleStatus,
                stampStatus);

            if (scansByStamp.TryGetValue(s.Id, out var sLogs))
            {
                foreach (var log in sLogs.Take(5))
                {
                    var scanCode = $"SCAN-{log.Id}";
                    var areaInfo = string.IsNullOrWhiteSpace(log.DetectedArea) ? "Web/Mobile" : log.DetectedArea;
                    AddEdge("STAMP_UNIT", s.QrId, $"Tem QR {s.QrId}",
                        "CONSUMER_SCAN", scanCode, $"Quét QR #{log.Id} · {areaInfo} ({log.Result})",
                        "SCANNED_BY_CONSUMER", 1, "SCAN", s.QrId, log.DetectedArea, log.ScannedAt,
                        s.Product?.Code, s.Product?.Name, stampStatus, log.Result);
                }
            }
            else if (!string.IsNullOrWhiteSpace(s.ActivatedPhone))
            {
                var scanCode = $"ACT-{s.QrId}";
                AddEdge("STAMP_UNIT", s.QrId, $"Tem QR {s.QrId}",
                    "CONSUMER_SCAN", scanCode, $"Kích hoạt BH · {s.WarrantyCustomerName ?? s.ActivatedPhone}",
                    "SCANNED_BY_CONSUMER", 1, "BH", s.QrId, b.AssignedAreaCode, s.ActivatedAt,
                    s.Product?.Code, s.Product?.Name, stampStatus, "ACTIVATED");
            }
        }

        return (nodes, edges);
    }

    private async Task<List<StampBatch>> FindMatchingBatchesAsync(string lotOrSerial, List<string> graphBatchCodes)
    {
        var q = lotOrSerial.Trim();
        var byLotOrCode = await db.Batches.AsNoTracking()
            .Where(b => b.LotNo == q || b.Code == q || graphBatchCodes.Contains(b.Code))
            .ToListAsync();

        if (byLotOrCode.Count > 0) return byLotOrCode;

        var stamp = await db.Stamps.AsNoTracking().FirstOrDefaultAsync(s => s.QrId == q);
        if (stamp != null)
        {
            return await db.Batches.AsNoTracking().Where(b => b.Id == stamp.BatchId).ToListAsync();
        }

        return [];
    }

    private static string NormalizeDirection(string? dir)
    {
        var d = (dir ?? "both").Trim().ToLowerInvariant();
        return d is "forward" or "backward" or "both" ? d : "both";
    }

    private static GenealogyBlastSummaryDto BuildSummaryFromGraph(List<GenealogyNodeDto> nodes)
    {
        var warehouses = nodes.Where(n => n.NodeType == "WAREHOUSE").Select(n => n.Label).Distinct().ToList();
        var dealers = nodes.Where(n => n.NodeType == "DEALER").Select(n => n.Label).Distinct().ToList();
        var cartons = nodes.Where(n => n.NodeType is "CARTON" or "PALLET").Select(n => n.Code).Distinct().ToList();
        var batchCodes = nodes.Where(n => n.NodeType == "STAMP_BATCH").Select(n => n.Code).Distinct().ToList();
        var qrIds = nodes.Where(n => n.NodeType == "STAMP_UNIT").Select(n => n.Code).Distinct().ToList();
        var rawCount = nodes.Count(n => n.NodeType == "RAW_BATCH");
        var scanCount = nodes.Count(n => n.NodeType == "CONSUMER_SCAN");

        return new GenealogyBlastSummaryDto(
            RawBatchesCount: rawCount,
            StampBatchesCount: batchCodes.Count,
            CartonsAndPalletsCount: cartons.Count,
            WarehousesCount: warehouses.Count,
            DealersCount: dealers.Count,
            StampUnitsCount: qrIds.Count,
            ConsumerScansCount: scanCount,
            Warehouses: warehouses,
            Dealers: dealers,
            Cartons: cartons,
            BatchCodes: batchCodes,
            SampleQrIds: qrIds.Take(25).ToList());
    }

    private static RecallCampaignSummaryDto MapCampaign(RecallCampaign c) => new(
        c.Id, c.CampaignCode, c.LotCode, c.BatchCode, c.ProductCode, c.ProductName,
        c.Reason, c.Status, c.ImpactedWarehousesCount, c.ImpactedDealersCount,
        c.ImpactedCartonsCount, c.ImpactedStampsCount, c.ImpactedScansCount,
        c.QuarantinedStampsCount, c.SimulatedBy, c.SimulatedAtUtc,
        c.QuarantinedBy, c.QuarantinedAtUtc, c.NoticeSummary);

    private static readonly JsonSerializerOptions BlastJsonOpts = new(JsonSerializerDefaults.Web);

    private static GenealogyBlastSummaryDto DeserializeBlast(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new GenealogyBlastSummaryDto(0, 0, 0, 0, 0, 0, 0, [], [], [], [], []);
        try
        {
            var raw = JsonSerializer.Deserialize<GenealogyBlastSummaryDto>(json, BlastJsonOpts);
            if (raw == null) return new GenealogyBlastSummaryDto(0, 0, 0, 0, 0, 0, 0, [], [], [], [], []);
            return raw with
            {
                Warehouses = raw.Warehouses ?? [],
                Dealers = raw.Dealers ?? [],
                Cartons = raw.Cartons ?? [],
                BatchCodes = raw.BatchCodes ?? [],
                SampleQrIds = raw.SampleQrIds ?? []
            };
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Trace.TraceWarning("LotGenealogyService BlastRadius parse warning: " + ex.Message);
            return new GenealogyBlastSummaryDto(0, 0, 0, 0, 0, 0, 0, [], [], [], [], []);
        }
    }

    private static string BuildPrintableNotice(RecallCampaign c, GenealogyBlastSummaryDto blast)
    {
        var statusTxt = c.Status == "QUARANTINED"
            ? "ĐÃ THỰC THI CÁCH LY KHẨN CẤP (RECALLED)"
            : "BẢN MÔ PHỎNG ĐÁNH GIÁ RỦI RO (SIMULATED)";
        var warehousesList = blast.Warehouses ?? [];
        var dealersList = blast.Dealers ?? [];
        return string.Join("\n", [
            "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM · THÔNG BÁO THU HỒI LÔ HÀNG & TEM QR",
            $"Mã chiến dịch: {c.CampaignCode} | Trạng thái: {statusTxt}",
            $"Lô sản xuất / Truy xuất: {c.LotCode} (Lô tem: {c.BatchCode ?? "—"})",
            $"Sản phẩm: {c.ProductCode ?? ""} - {c.ProductName ?? "—"}",
            $"Lý do: {c.Reason}",
            $"Phạm vi ảnh hưởng: {c.ImpactedWarehousesCount} kho, {c.ImpactedDealersCount} đại lý, {c.ImpactedCartonsCount} thùng/pallet, {c.ImpactedStampsCount} tem QR, {c.ImpactedScansCount} lượt quét.",
            $"Kho liên quan: {(warehousesList.Count > 0 ? string.Join("; ", warehousesList) : "Chưa gán kho")}",
            $"Đại lý liên quan: {(dealersList.Count > 0 ? string.Join("; ", dealersList) : "Chưa xuất đại lý")}",
            $"Số tem QR đã khóa RECALLED: {c.QuarantinedStampsCount}",
            c.QuarantinedAtUtc.HasValue ? $"Thời điểm cách ly: {c.QuarantinedAtUtc:dd/MM/yyyy HH:mm} UTC bởi {c.QuarantinedBy}" : "Lưu ý: Đây là kết quả mô phỏng, chưa khóa tem QR thực tế."
        ]);
    }
}
