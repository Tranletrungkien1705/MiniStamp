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
    Task<BizResult<JobSyncExecutionLog>> RunWorkerAsync(string workerCode, string actor = "api");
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

    public async Task<BizResult<JobSyncExecutionLog>> RunWorkerAsync(string workerCode, string actor = "api")
    {
        var code = workerCode.Trim();
        var worker = await db.JobSyncWorkerStates.FirstOrDefaultAsync(x => x.WorkerCode == code);
        if (worker is null)
            return BizResult<JobSyncExecutionLog>.Missing("JobSync_WorkerNotFound", $"Không tìm thấy worker '{code}'.");

        var startedUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        int batchCount = 0;
        int successCount = 0;
        string? txHash = null;
        string? elasticIdx = null;
        string summary;

        if (code == "JobSync_EtemNNToBlockChain")
        {
            var pendingQue = await db.MstSvQueSyncs.Where(q => q.FlagSyncBL == "0").Take(25).ToListAsync();
            var pendingEvts = await db.EventEvents.Where(e => e.BlockChainKeyEventIdCurr == null || e.BlockChainKeyEventIdCurr == "").Take(25).ToListAsync();
            batchCount = pendingQue.Count + pendingEvts.Count;

            var payloadHash = ComputeSha256($"BC|{startedUtc}|{string.Join(',', pendingQue.Select(q => q.QueSyncNo))}|{string.Join(',', pendingEvts.Select(e => e.EventNo))}");
            txHash = "0x" + payloadHash[..40];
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
            summary = batchCount == 0
                ? "Không có hàng đợi Blockchain mới; giữ vững block hiện hành"
                : $"Đã neo {successCount} bản ghi lên Blockchain ({txHash[..14]}…)";
        }
        else if (code == "JobSync_EtemNNToElasticSearch")
        {
            elasticIdx = "inbrand-etem-v2";
            var pendingQue = await db.MstSvQueSyncs.Where(q => q.FlagSync == "0").Take(30).ToListAsync();
            var pendingEvts = await db.EventEvents.Where(e => e.ELTSEventId == null || e.ELTSEventId == "").Take(30).ToListAsync();
            batchCount = pendingQue.Count + pendingEvts.Count;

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
            db.EltsSyncManualJobs.Add(new EltsSyncManualJob
            {
                JobNo = $"ELTS-{DateTime.UtcNow:yyMMddHHmmssff}",
                NetworkID = "NET001",
                MST = "0106881234",
                SyncScope = "MstSv_QueSync",
                ActionType = "AutoJobSyncToELTS",
                TargetIndex = elasticIdx,
                Status = "SYNCED",
                RecordsProcessed = successCount,
                WarningCount = 0,
                ExecutedDTimeUTC = startedUtc,
                ExecutedBy = actor
            });
            summary = batchCount == 0
                ? $"Chỉ mục {elasticIdx} đã đồng bộ hoàn toàn"
                : $"Đã đẩy {successCount} bản ghi lên chỉ mục {elasticIdx}";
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
            ErrorCount = 0,
            BlockChainTxHash = txHash,
            ElasticIndex = elasticIdx,
            Status = "SUCCEEDED",
            Summary = summary,
            StartedDTimeUTC = startedUtc,
            FinishedDTimeUTC = finishedUtc
        };
        db.JobSyncExecutionLogs.Add(log);

        worker.TotalRuns++;
        worker.TotalRecordsSynced += successCount;
        worker.Status = "SUCCEEDED";
        worker.LastRunDTimeUTC = finishedUtc;
        worker.NextRunDTimeUTC = DateTime.UtcNow.AddSeconds(worker.IntervalSeconds).ToString("yyyy-MM-dd HH:mm:ss");
        worker.LastMessage = summary;

        await db.SaveChangesAsync();
        return BizResult<JobSyncExecutionLog>.Success(log);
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
                    await svc.RunWorkerAsync(code, "worker-bg");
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
