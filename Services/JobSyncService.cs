using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public interface IJobSyncService
{
    Task<List<JobSyncWorkerState>> ListWorkersAsync();
    Task<List<JobSyncExecutionLog>> ListLogsAsync(string? workerCode);
    Task<BizResult<JobSyncExecutionLog>> RunWorkerAsync(string workerCode, string actor = "api", TimeSpan? sinceLastRun = null);
    Task<BizResult<JobSyncWorkerState>> ToggleWorkerAsync(string workerCode, bool? enabled);
}

/// <summary>
/// Quản lý và thực thi 3 Worker đồng bộ từ 2019.6.InBrandCloud/Dev/JobSync:
/// - JobSync_EtemNNToBlockChain (neo Event_Event lên sổ cái hash Blockchain)
/// - JobSync_EtemNNToElasticSearch (cập nhật chỉ mục ELTS cho tem & hàng đợi)
/// - JobTaoSuKienXuatKho (quét InvF_InventoryOut đã duyệt tạo Event_Event CTE.XUATKHO)
/// </summary>
public sealed class JobSyncService(AppDbContext db) : IJobSyncService
{
    public async Task<List<JobSyncWorkerState>> ListWorkersAsync()
        => await db.JobSyncWorkerStates.AsNoTracking().OrderBy(x => x.Id).ToListAsync();

    public async Task<List<JobSyncExecutionLog>> ListLogsAsync(string? workerCode)
    {
        var q = db.JobSyncExecutionLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(workerCode))
            q = q.Where(x => x.WorkerCode == workerCode.Trim());
        return await q.OrderByDescending(x => x.Id).Take(100).ToListAsync();
    }

    public async Task<BizResult<JobSyncWorkerState>> ToggleWorkerAsync(string workerCode, bool? enabled)
    {
        var w = await db.JobSyncWorkerStates.FirstOrDefaultAsync(x => x.WorkerCode == workerCode.Trim());
        if (w is null)
            return BizResult<JobSyncWorkerState>.Missing("JobSync_WorkerNotFound", $"Không tìm thấy worker '{workerCode}'.");
        w.IsEnabled = enabled ?? !w.IsEnabled;
        w.Status = w.IsEnabled ? "IDLE" : "PAUSED";
        await db.SaveChangesAsync();
        return BizResult<JobSyncWorkerState>.Success(w);
    }

    /// <param name="sinceLastRun">Lượt tự động: bỏ qua nếu tiến trình khác vừa chạy xong trong khoảng này.</param>
    public async Task<BizResult<JobSyncExecutionLog>> RunWorkerAsync(string workerCode, string actor = "api", TimeSpan? sinceLastRun = null)
    {
        var code = workerCode.Trim();
        // Lúc deploy bản cũ và bản mới cùng sống: chỉ tiến trình nào giữ được dòng này mới gửi ra cổng ngoài. Hết hạn thì tiến trình khác nhận lại.
        var now = DateTime.UtcNow;
        var claim = now.AddMinutes(5).ToString(ClaimFormat);
        var free = now.ToString(ClaimFormat);
        var due = sinceLastRun is null ? null : (now - sinceLastRun.Value).ToString("yyyy-MM-dd HH:mm:ss");
        var claimed = await db.JobSyncWorkerStates
            .Where(x => x.WorkerCode == code && (x.RunningUntilUTC == null || string.Compare(x.RunningUntilUTC, free) < 0)
                && (due == null || x.LastRunDTimeUTC == null || string.Compare(x.LastRunDTimeUTC, due) < 0))
            .ExecuteUpdateAsync(u => u.SetProperty(x => x.RunningUntilUTC, claim));
        if (claimed == 0)
            return await db.JobSyncWorkerStates.AnyAsync(x => x.WorkerCode == code)
                ? BizResult<JobSyncExecutionLog>.Bad("JobSync_AlreadyRunning", "Tiến trình đồng bộ này đang chạy hoặc vừa chạy xong. Hãy thử lại sau ít phút.")
                : BizResult<JobSyncExecutionLog>.Missing("JobSync_WorkerNotFound", $"Không tìm thấy worker '{code}'.");
        try { return await RunClaimedAsync(code, actor); }
        finally
        {
            await db.JobSyncWorkerStates.Where(x => x.WorkerCode == code && x.RunningUntilUTC == claim)
                .ExecuteUpdateAsync(u => u.SetProperty(x => x.RunningUntilUTC, (string?)null));
        }
    }

    private const string ClaimFormat = "yyyy-MM-dd HH:mm:ss.fffffff";

    private async Task<BizResult<JobSyncExecutionLog>> RunClaimedAsync(string code, string actor)
    {
        var worker = await db.JobSyncWorkerStates.FirstAsync(x => x.WorkerCode == code);
        var startedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        int batchCount = 0;
        int successCount = 0;
        string? txHash = null;
        string? elasticIdx = null;
        string summary;
        int errorCount = 0;
        string runStatus = "SUCCEEDED";

        if (code == "JobSync_EtemNNToBlockChain")
        {
            var pendingQue = await db.MstSvQueSyncs.Where(q => q.FlagSyncBL == "0").Take(25).ToListAsync();
            var pendingEvts = await db.EventEvents.Where(e => e.BlockChainKeyEventIdCurr == null || e.BlockChainKeyEventIdCurr == "").Take(25).ToListAsync();
            batchCount = pendingQue.Count + pendingEvts.Count;

            var payloadHash = ComputeSha256($"BC|{startedUtc}|{string.Join(',', pendingQue.Select(q => q.QueSyncNo))}|{string.Join(',', pendingEvts.Select(e => e.EventNo))}");
            var rpcUrl = Environment.GetEnvironmentVariable("BLOCKCHAIN_RPC_URL");
            if (batchCount == 0)
            {
                summary = "Không có hàng đợi Blockchain mới; giữ vững block hiện hành";
            }
            else if (string.IsNullOrWhiteSpace(rpcUrl))
            {
                runStatus = "PENDING_GATEWAY";
                summary = $"Chưa cấu hình BLOCKCHAIN_RPC_URL — {batchCount} bản ghi vẫn ở hàng đợi, chưa neo lên Blockchain";
            }
            else
            {
                var (ok, remoteId, err) = await PostJsonAsync(rpcUrl, new
                {
                    hash = payloadHash,
                    queSyncNos = pendingQue.Select(q => q.QueSyncNo),
                    eventNos = pendingEvts.Select(e => e.EventNo)
                }, "BLOCKCHAIN_RPC_TOKEN", "txHash");
                if (ok && !string.IsNullOrWhiteSpace(remoteId))
                {
                    txHash = remoteId;
                    foreach (var q in pendingQue)
                    {
                        q.FlagSyncBL = "1";
                        q.LogLUDTimeUTC = startedUtc;
                        q.LogLUBy = actor;
                        successCount++;
                    }
                    foreach (var ev in pendingEvts)
                    {
                        ev.BlockChainKeyEventIdCurr = txHash;
                        ev.BlockChainKeyEventIdInit ??= txHash;
                        ev.LogLUDTimeUTC = startedUtc;
                        ev.LogLUBy = actor;
                        successCount++;
                    }
                    summary = $"Đã neo {successCount} bản ghi lên Blockchain ({txHash[..Math.Min(14, txHash.Length)]}…)";
                }
                else
                {
                    runStatus = "FAILED";
                    errorCount = batchCount;
                    summary = $"Gọi Blockchain thất bại: {err ?? "phản hồi không có txHash"}";
                }
            }
        }
        else if (code == "JobSync_EtemNNToElasticSearch")
        {
            elasticIdx = "inbrand-etem-v2";
            var pendingQue = await db.MstSvQueSyncs.Where(q => q.FlagSync == "0").Take(30).ToListAsync();
            var pendingEvts = await db.EventEvents.Where(e => e.ELTSEventId == null || e.ELTSEventId == "").Take(30).ToListAsync();
            batchCount = pendingQue.Count + pendingEvts.Count;

            var eltsUrl = Environment.GetEnvironmentVariable("ELTS_API_URL");
            if (batchCount == 0)
            {
                summary = $"Chỉ mục {elasticIdx} đã đồng bộ hoàn toàn";
            }
            else
            {
                string jobStatus;
                if (string.IsNullOrWhiteSpace(eltsUrl))
                {
                    runStatus = jobStatus = "PENDING_GATEWAY";
                    summary = $"Chưa cấu hình ELTS_API_URL — {batchCount} bản ghi vẫn ở hàng đợi, chưa đẩy lên chỉ mục {elasticIdx}";
                }
                else
                {
                    var (ok, _, err) = await PostJsonAsync(eltsUrl, new
                    {
                        index = elasticIdx,
                        queSyncNos = pendingQue.Select(q => q.QueSyncNo),
                        events = pendingEvts.Select(e => new { e.Id, e.EventNo })
                    }, "ELTS_API_TOKEN", null);
                    if (ok)
                    {
                        jobStatus = "SYNCED";
                        foreach (var q in pendingQue)
                        {
                            q.FlagSync = "1";
                            q.LogLUDTimeUTC = startedUtc;
                            q.LogLUBy = actor;
                            successCount++;
                        }
                        foreach (var ev in pendingEvts)
                        {
                            ev.ELTSEventId = $"ELTS-{ev.EventNo}";
                            ev.ELTSElementId = $"ELM-{ev.Id}";
                            ev.LogLUDTimeUTC = startedUtc;
                            ev.LogLUBy = actor;
                            successCount++;
                        }
                        summary = $"Đã đẩy {successCount} bản ghi lên chỉ mục {elasticIdx}";
                    }
                    else
                    {
                        runStatus = jobStatus = "FAILED";
                        errorCount = batchCount;
                        summary = $"Gọi ELTS thất bại: {err}";
                    }
                }
                var first = pendingEvts.FirstOrDefault();
                db.EltsSyncManualJobs.Add(new EltsSyncManualJob
                {
                    JobNo = $"ELTS-{DateTime.UtcNow:yyMMddHHmmssff}",
                    NetworkID = first?.NetworkID ?? "",
                    MST = Environment.GetEnvironmentVariable("ORG_TAX_CODE") ?? "",
                    SyncScope = "MstSv_QueSync",
                    ActionType = "AutoJobSyncToELTS",
                    TargetIndex = elasticIdx,
                    Status = jobStatus,
                    RecordsProcessed = successCount,
                    WarningCount = 0,
                    ExecutedDTimeUTC = startedUtc,
                    ExecutedBy = actor
                });
            }
        }
        else if (code == "JobTaoSuKienXuatKho")
        {
            var outs = await db.InventoryOuts.AsNoTracking()
                .Where(o => o.IF_InvOutStatus == "APPROVE")
                .OrderByDescending(o => o.Id)
                .Take(20)
                .ToListAsync();

            var existingRemarks = await db.EventEvents.AsNoTracking()
                .Select(e => e.Remark ?? "")
                .ToListAsync();

            foreach (var o in outs)
            {
                if (existingRemarks.Any(r => r.Contains(o.IF_InvOutNo))) continue;
                batchCount++;
                var evtNo = $"EVT-XK-{o.IF_InvOutNo}";
                if (!await db.EventEvents.AnyAsync(e => e.EventNo == evtNo))
                {
                    db.EventEvents.Add(new EventEvent
                    {
                        EventNo = evtNo,
                        NetworkID = o.NetworkID ?? "NET001",
                        OrgID = o.OrgID ?? "ORG001",
                        CTECode = "CTE.XUATKHO",
                        CTEDesc = "Xuất kho phân phối đại lý",
                        GLNOrgCode = o.InvCodeOut ?? "KHO.TONG",
                        GLNOrgName = o.mii_InvName ?? o.InvCodeOut ?? "Kho xuất hàng",
                        EventStatus = "1",
                        Remark = $"Tự động sinh từ phiếu xuất {o.IF_InvOutNo} ({o.CustomerCode})",
                        CreateDTimeUTC = startedUtc,
                        CreateBy = actor,
                        LogLUDTimeUTC = startedUtc,
                        LogLUBy = actor
                    });
                }
                var qsNo = $"QS-XK-{o.IF_InvOutNo}";
                if (!await db.MstSvQueSyncs.AnyAsync(q => q.QueSyncNo == qsNo))
                {
                    db.MstSvQueSyncs.Add(new MstSvQueSync
                    {
                        NetworkID = "NET001",
                        QueSyncNo = qsNo,
                        TableCode = "Event_VerifiedIDInOut",
                        RefNo = o.IF_InvOutNo,
                        FlagSync = "0",
                        FlagSyncBL = "0",
                        PayloadSummary = $"Sự kiện xuất kho {o.IF_InvOutNo}",
                        LogLUDTimeUTC = startedUtc,
                        LogLUBy = actor
                    });
                }
                successCount++;
            }
            summary = batchCount == 0
                ? "Tất cả phiếu xuất kho đã duyệt đều đã có sự kiện truy xuất"
                : $"Đã tự động tạo {successCount} sự kiện xuất kho & đẩy vào QueSync";
        }
        else
        {
            return BizResult<JobSyncExecutionLog>.Bad("JobSync_UnsupportedWorker", $"Worker '{code}' chưa được hỗ trợ.");
        }

        var finishedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var log = new JobSyncExecutionLog
        {
            WorkerCode = code,
            RunNo = $"RUN-{DateTime.UtcNow:yyMMddHHmmssff}",
            BatchCount = batchCount,
            SuccessCount = successCount,
            ErrorCount = errorCount,
            BlockChainTxHash = txHash,
            ElasticIndex = elasticIdx,
            Status = runStatus,
            Summary = summary,
            StartedDTimeUTC = startedUtc,
            FinishedDTimeUTC = finishedUtc
        };
        db.JobSyncExecutionLogs.Add(log);

        worker.TotalRuns++;
        worker.TotalRecordsSynced += successCount;
        worker.Status = runStatus;
        worker.LastRunDTimeUTC = finishedUtc;
        worker.NextRunDTimeUTC = DateTime.UtcNow.AddSeconds(worker.IntervalSeconds).ToString("yyyy-MM-dd HH:mm:ss");
        worker.LastMessage = summary;

        await db.SaveChangesAsync();
        return BizResult<JobSyncExecutionLog>.Success(log);
    }

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    /// <summary>POST JSON thật tới cổng ngoài. Trả (ok, giá trị trường idField nếu có, lỗi).</summary>
    private static async Task<(bool Ok, string? Id, string? Error)> PostJsonAsync(string url, object payload, string tokenEnv, string? idField)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            var token = Environment.GetEnvironmentVariable(tokenEnv);
            if (!string.IsNullOrWhiteSpace(token))
                req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            using var res = await Http.SendAsync(req);
            var body = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode) return (false, null, $"HTTP {(int)res.StatusCode}");
            string? id = null;
            if (idField != null)
            {
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(body);
                    if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object
                        && doc.RootElement.TryGetProperty(idField, out var p)) id = p.GetString();
                }
                catch (System.Text.Json.JsonException ex)
                {
                    Console.Error.WriteLine($"[MiniStamp] Sync response JSON parse skipped ({ex.GetType().Name})");
                }
            }
            return (true, id, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return (false, null, ex.Message);
        }
    }

    private static string ComputeSha256(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

/// <summary>
/// BackgroundService thực sự chạy nền an toàn trên Render Free 512MB (trì hoãn khởi động 20s để /healthz tức thì).
/// </summary>
public sealed class JobSyncBackgroundWorker(IServiceScopeFactory scopeFactory, ILogger<JobSyncBackgroundWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try { await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken); }
        catch (OperationCanceledException) { return; }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var svc = scope.ServiceProvider.GetRequiredService<IJobSyncService>();
                var enabled = await db.JobSyncWorkerStates.AsNoTracking()
                    .Where(w => w.IsEnabled)
                    .Select(w => w.WorkerCode)
                    .ToListAsync(stoppingToken);
                foreach (var code in enabled)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    await svc.RunWorkerAsync(code, "worker-bg", TimeSpan.FromSeconds(170)); // sát nhịp 3 phút bên dưới: hai tiến trình lệch pha cũng không chạy dày hơn một tiến trình
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "JobSync background cycle warning");
            }

            try { await Task.Delay(TimeSpan.FromMinutes(3), stoppingToken); }
            catch (OperationCanceledException) { break; }
        }
    }
}
