using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>Hai tiến trình cùng sống lúc deploy: một việc chỉ được gửi ra cổng ngoài một lần.</summary>
[Collection("VinaProcessEnvironment")] // đổi biến môi trường của cả tiến trình
public class JobSyncClaimTests
{
    private const string Worker = "JobSync_EtemNNToBlockChain";

    [Fact]
    public Task HaiLuotSongSong_ChiGuiMotLan_Sqlite()
    {
        var file = Path.Combine(Path.GetTempPath(), $"ministamp_job_{Guid.NewGuid():N}.db");
        return RunAsync(o => o.UseSqlite($"Data Source={file}"));
    }

    /// <summary>Chỉ kiểm khi có PostgreSQL thử: đặt MINISTAMP_TEST_PG là chuỗi kết nối tới máy chủ, tài khoản có quyền tạo cơ sở dữ liệu.</summary>
    [Fact]
    public async Task HaiLuotSongSong_ChiGuiMotLan_Postgres()
    {
        if (Environment.GetEnvironmentVariable("MINISTAMP_TEST_PG") is not { Length: > 0 } conn) return;
        // mỗi lượt một cơ sở dữ liệu riêng do chính bài thử tạo, xong thì bỏ: chạy lại không vướng dữ liệu lượt trước
        var own = new Npgsql.NpgsqlConnectionStringBuilder(conn) { Database = $"ministamp_job_{Guid.NewGuid():N}" }.ConnectionString;
        try { await RunAsync(o => o.UseNpgsql(own)); }
        finally
        {
            await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(own).Options, new TenantContext { OrgId = TenantContext.DefaultOrgId });
            await db.Database.EnsureDeletedAsync();
        }
    }

    private static async Task RunAsync(Action<DbContextOptionsBuilder<AppDbContext>> use)
    {
        AppDbContext Open()
        {
            var o = new DbContextOptionsBuilder<AppDbContext>();
            use(o);
            return new AppDbContext(o.Options, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        }
        await using (var db = Open())
        {
            await db.Database.EnsureCreatedAsync();
            db.JobSyncWorkerStates.Add(new JobSyncWorkerState { WorkerCode = Worker, WorkerName = "Blockchain" });
            db.MstSvQueSyncs.Add(new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-1", TableCode = "T", RefNo = "R", FlagSync = "0", FlagSyncBL = "0" });
            await db.SaveChangesAsync();
        }

        var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var url = $"http://127.0.0.1:{((IPEndPoint)probe.LocalEndpoint).Port}/";
        probe.Stop();
        using var gateway = new HttpListener();
        gateway.Prefixes.Add(url);
        gateway.Start();
        var sent = 0;
        var serving = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    var ctx = await gateway.GetContextAsync();
                    Interlocked.Increment(ref sent);
                    _ = Task.Run(async () =>
                    {
                        await Task.Delay(1500); // đủ lâu để lượt thứ hai bắt đầu khi lượt đầu chưa xong
                        ctx.Response.ContentType = "application/json";
                        await ctx.Response.OutputStream.WriteAsync("{\"txHash\":\"0xabc\"}"u8.ToArray());
                        ctx.Response.Close();
                    });
                }
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException) { }
        });

        var old = Environment.GetEnvironmentVariable("BLOCKCHAIN_RPC_URL");
        Environment.SetEnvironmentVariable("BLOCKCHAIN_RPC_URL", url);
        try
        {
            await using var a = Open();
            await using var b = Open();
            var results = await Task.WhenAll(new JobSyncService(a).RunWorkerAsync(Worker, "a"), new JobSyncService(b).RunWorkerAsync(Worker, "b"));
            Assert.Equal(1, sent);
            Assert.Single(results, r => r.Ok);
            Assert.Equal("JobSync_AlreadyRunning", results.Single(r => !r.Ok).ErrorCode);

            await using var check = Open();
            Assert.Equal("1", (await check.MstSvQueSyncs.SingleAsync(q => q.QueSyncNo == "QS-1")).FlagSyncBL);
            Assert.Equal(1, await check.JobSyncExecutionLogs.CountAsync());
            Assert.Null((await check.JobSyncWorkerStates.SingleAsync()).RunningUntilUTC); // xong thì trả chỗ

            // tiến trình thứ hai tới nhịp ngay sau khi lượt đầu xong: không chạy lặp, còn người dùng bấm tay thì được
            Assert.False((await new JobSyncService(check).RunWorkerAsync(Worker, "worker-bg", TimeSpan.FromMinutes(2))).Ok);
            Assert.Equal(1, await check.JobSyncExecutionLogs.CountAsync());
            await check.JobSyncWorkerStates.ExecuteUpdateAsync(u => u.SetProperty(x => x.LastRunDTimeUTC, "2020-01-01 00:00:00"));
            Assert.True((await new JobSyncService(check).RunWorkerAsync(Worker, "worker-bg", TimeSpan.FromMinutes(2))).Ok);

            // tiến trình trước chết giữa chừng: còn hạn thì chờ, hết hạn thì nhận lại được
            var later = DateTime.UtcNow.AddMinutes(1).ToString("yyyy-MM-dd HH:mm:ss.fffffff");
            await check.JobSyncWorkerStates.ExecuteUpdateAsync(u => u.SetProperty(x => x.RunningUntilUTC, later));
            Assert.False((await new JobSyncService(check).RunWorkerAsync(Worker)).Ok);
            await check.JobSyncWorkerStates.ExecuteUpdateAsync(u => u.SetProperty(x => x.RunningUntilUTC, "2020-01-01 00:00:00.0000000"));
            Assert.True((await new JobSyncService(check).RunWorkerAsync(Worker)).Ok);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BLOCKCHAIN_RPC_URL", old);
            gateway.Close();
            await serving;
        }
    }
}
