using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using VinaCore.Core;
using Xunit;

namespace MiniStamp.Tests;

public sealed class TraceGenealogyAndAuditTests
{
    private static async Task<(WebApplication app, HttpClient guestClient, HttpClient adminClient, string dbPath)> StartTestHostAsync()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"ministamp_trace_audit_{Guid.NewGuid():N}.db");
        var conn = $"Data Source={dbPath}";

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(conn));
        builder.Services.AddScoped<ITenantContext, TenantContext>();
        builder.Services.AddScoped<IAuditTrailService, AuditTrailService>();
        builder.Services.AddScoped<ILotGenealogyService, LotGenealogyService>();
        builder.Services.AddScoped<IStampService, StampService>();
        builder.Services.AddScoped<IInBrandBizService, InBrandBizService>();
        builder.Services.AddScoped<IStampEnterpriseService, StampEnterpriseService>();
        builder.Services.AddScoped<IStampExportService, StampExportService>();
        builder.Services.AddScoped<IPrinterMngService, PrinterMngService>();
        builder.Services.AddScoped<IJobSyncService, JobSyncService>();
        builder.Services.AddScoped<ITurboBWave8Service, TurboBWave8Service>();
        builder.Services.AddHttpClient();
        builder.Services.AddDataProtection();
        builder.Services.AddSingleton<IStampCookieAuthService, StampCookieAuthService>();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        builder.Services.AddAuthorization(o =>
        {
            o.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser().Build();
        });
        builder.Services.AddFleetObs();
        builder.Services.AddControllers().AddApplicationPart(typeof(ApiV1Controller).Assembly);

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await Seeder.SeedAsync(db);
            var admin = await db.SysUsers.FirstAsync(u => u.UserCode == "admin@lamthao.vn");
            admin.UserPassword = TurboBWave3Seeder.HashPassword("TraceAudit#2026");
            await db.SaveChangesAsync();
        }

        app.UseAuthentication();
        app.Use((ctx, next) =>
        {
            if (!(ctx.User?.Identity?.IsAuthenticated ?? false)
                && ctx.Request.Cookies.TryGetValue(StampCookieAuthService.CookieName, out var raw))
            {
                var authSvc = ctx.RequestServices.GetRequiredService<IStampCookieAuthService>();
                var p = authSvc.TryReadPrincipal(raw);
                if (p is not null) ctx.User = p;
            }
            return next();
        });
        app.UseAuthorization();
        app.MapControllers();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        var guestClient = new HttpClient(new HttpClientHandler { UseCookies = false }) { BaseAddress = new Uri(address) };
        var adminClient = new HttpClient(new HttpClientHandler { UseCookies = true, CookieContainer = new CookieContainer() })
        {
            BaseAddress = new Uri(address)
        };
        return (app, guestClient, adminClient, dbPath);
    }

    private static async Task LoginAdminAsync(HttpClient adminClient)
    {
        var loginResp = await adminClient.PostAsJsonAsync("/api/v1/turbo-b/w8/account/login", new
        {
            UserCodeLogin = "admin@lamthao.vn",
            PasswordLogin = "TraceAudit#2026",
            RememberMe = true,
            RedirectUrl = "/"
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
    }

    [Fact]
    public async Task LotGenealogyBfs_MultiHop_ForwardBackward_And_AtomicQuarantine_Works()
    {
        var (app, guestClient, adminClient, dbPath) = await StartTestHostAsync();
        try
        {
            // Auth guard check
            Assert.Equal(HttpStatusCode.Unauthorized, (await guestClient.GetAsync("/api/v1/trace/genealogy")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await guestClient.PostAsJsonAsync("/api/v1/recalls/simulate", new { lotCode = "L2026-001" })).StatusCode);

            await LoginAdminAsync(adminClient);

            // 1. Overview
            var overview = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/trace/genealogy");
            Assert.True(overview.GetProperty("totalBatches").GetInt32() >= 1);
            Assert.True(overview.GetProperty("lots").GetArrayLength() >= 1);

            // 2. Multi-hop BFS (both directions from LOTSEED01)
            var graphBoth = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/trace/genealogy/LOTSEED01?direction=both&depth=6");
            Assert.True(graphBoth.GetProperty("found").GetBoolean());
            var nodes = graphBoth.GetProperty("nodes").EnumerateArray().ToList();
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "RAW_BATCH");
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "STAMP_BATCH");
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "CARTON");
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "WAREHOUSE");
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "DEALER");
            Assert.Contains(nodes, n => n.GetProperty("nodeType").GetString() == "CONSUMER_SCAN");

            // Backward BFS from DEALER KH002 should trace back to WAREHOUSE -> PALLET -> CARTON -> STAMP_BATCH -> RAW_BATCH
            var graphBwd = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/trace/genealogy/KH002?direction=backward&depth=6");
            Assert.True(graphBwd.GetProperty("found").GetBoolean());
            var bwdTypes = graphBwd.GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeType").GetString()).ToHashSet();
            Assert.Contains("STAMP_BATCH", bwdTypes);
            Assert.Contains("RAW_BATCH", bwdTypes);

            // Forward BFS from RAW-NPK-2026-01 should trace forward to DEALER & CONSUMER_SCAN
            var graphFwd = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/trace/genealogy/RAW-NPK-2026-01?direction=forward&depth=6");
            Assert.True(graphFwd.GetProperty("found").GetBoolean());
            var fwdTypes = graphFwd.GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeType").GetString()).ToHashSet();
            Assert.Contains("DEALER", fwdTypes);
            Assert.Contains("CONSUMER_SCAN", fwdTypes);

            // 3. Create a fresh batch with stamps for isolated simulate + quarantine test
            var products = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/products");
            var prodId = products[0].GetProperty("id").GetInt32();
            var createBatchResp = await adminClient.PostAsJsonAsync("/api/v1/batches", new
            {
                productId = prodId,
                lotNo = "LOT-SIM-2026-X",
                mfgDate = DateTime.Today,
                quantity = 8
            });
            Assert.Equal(HttpStatusCode.OK, createBatchResp.StatusCode);
            var batchId = (await createBatchResp.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

            // Simulate mock recall
            var simResp = await adminClient.PostAsJsonAsync("/api/v1/recalls/simulate", new
            {
                lotCode = "LOT-SIM-2026-X",
                reason = "Kiểm tra thu hồi thử nghiệm độ ẩm bao bì"
            });
            Assert.Equal(HttpStatusCode.OK, simResp.StatusCode);
            var simJson = await simResp.Content.ReadFromJsonAsync<JsonElement>();
            var campaignId = simJson.GetProperty("campaign").GetProperty("id").GetInt32();
            Assert.Equal("SIMULATED", simJson.GetProperty("campaign").GetProperty("status").GetString());
            Assert.Equal(8, simJson.GetProperty("campaign").GetProperty("impactedStampsCount").GetInt32());

            // 4. Atomic Quarantine flip -> batch Recalled & all 8 stamps Void (RECALLED)
            var qResp = await adminClient.PostAsJsonAsync($"/api/v1/recalls/{campaignId}/quarantine", new
            {
                reason = "Xác nhận cách ly lô LOT-SIM-2026-X",
                confirmQuarantine = true
            });
            Assert.Equal(HttpStatusCode.OK, qResp.StatusCode);
            var qJson = await qResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("QUARANTINED", qJson.GetProperty("campaign").GetProperty("status").GetString());
            Assert.Equal(8, qJson.GetProperty("quarantinedStampsCount").GetInt32());
            Assert.Contains("ĐÃ THỰC THI CÁCH LY", qJson.GetProperty("printableNotice").GetString());

            // Verify batch stamps are all voided in DB
            var batchDetail = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/batches/{batchId}");
            Assert.Equal(8, batchDetail.GetProperty("voided").GetInt32());

            // 5. Recall PDF notice returns real %PDF-
            var pdfResp = await adminClient.GetAsync($"/api/v1/recalls/{campaignId}/notice.pdf");
            Assert.Equal(HttpStatusCode.OK, pdfResp.StatusCode);
            var pdfBytes = await pdfResp.Content.ReadAsByteArrayAsync();
            Assert.True(pdfBytes.Length > 400);
            Assert.Equal("%PDF-", Encoding.ASCII.GetString(pdfBytes, 0, 5));
        }
        finally
        {
            guestClient.Dispose();
            adminClient.Dispose();
            await app.StopAsync();
            await app.DisposeAsync();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task AuditTrail_FieldDiff_And_DryRunRestorePreview_CaptureMutations()
    {
        var (app, guestClient, adminClient, dbPath) = await StartTestHostAsync();
        try
        {
            Assert.Equal(HttpStatusCode.Unauthorized, (await guestClient.GetAsync("/api/v1/audit-trail")).StatusCode);
            await LoginAdminAsync(adminClient);

            // 1. Trigger StampBatch issue + AssignOutbound + Recall mutations
            var products = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/products");
            var prodId = products[0].GetProperty("id").GetInt32();
            var bResp = await adminClient.PostAsJsonAsync("/api/v1/batches", new
            {
                productId = prodId,
                lotNo = "LOT-AUD-2026",
                mfgDate = DateTime.Today,
                quantity = 5
            });
            Assert.Equal(HttpStatusCode.OK, bResp.StatusCode);
            var batchId = (await bResp.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

            var assignResp = await adminClient.PostAsJsonAsync($"/api/v1/stamp-pro/batches/{batchId}/assign-outbound", new
            {
                invOutNo = "PX-AUD-01",
                dealerCode = "KH001",
                areaCode = "MB"
            });
            Assert.Equal(HttpStatusCode.OK, assignResp.StatusCode);

            // 2. Trigger InventoryIn create + update + approve mutations
            var invNo = $"PNK-AUD-{Guid.NewGuid():N}"[..14].ToUpperInvariant();
            var invInCreate = await adminClient.PostAsJsonAsync("/api/v1/inventory-in", new
            {
                iF_InvInNo = invNo,
                invCodeIn = "KHO.HN.A01",
                totalValIn = 1000000,
                totalValInDesc = 0,
                remark = "Khởi tạo test audit"
            });
            Assert.Equal(HttpStatusCode.OK, invInCreate.StatusCode);
            var invInId = (await invInCreate.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

            var invInUpdate = await adminClient.PutAsJsonAsync($"/api/v1/inventory-in/{invInId}", new
            {
                userDeliver = "Nguyễn Văn Kiểm Toán",
                remark = "Đã bổ sung người giao hàng"
            });
            Assert.Equal(HttpStatusCode.OK, invInUpdate.StatusCode);

            var invInApprove = await adminClient.PostAsJsonAsync($"/api/v1/inventory-in/{invInId}/approve", new
            {
                remark = "Duyệt phiếu kiểm toán"
            });
            Assert.Equal(HttpStatusCode.OK, invInApprove.StatusCode);

            // 3. Query audit trail for InvFInventoryIn
            var trail = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/audit-trail?entityType=InvFInventoryIn&entityId={Uri.EscapeDataString(invNo)}");
            Assert.True(trail.GetProperty("total").GetInt32() >= 3);
            var items = trail.GetProperty("items").EnumerateArray().ToList();
            var approveEntry = items.First(x => x.GetProperty("action").GetString() == "APPROVE");
            var approveEntryId = approveEntry.GetProperty("id").GetInt32();

            // 4. Inspect field diff for APPROVE entry
            var diffResp = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/audit-trail/{approveEntryId}/diff");
            Assert.Equal("APPROVE", diffResp.GetProperty("action").GetString());
            var fieldChanges = diffResp.GetProperty("fieldChanges").EnumerateArray().ToList();
            Assert.Contains(fieldChanges, fc =>
                string.Equals(fc.GetProperty("field").GetString(), "iF_InvInStatus", StringComparison.OrdinalIgnoreCase) &&
                fc.GetProperty("oldValue").GetString() == "PENDING" &&
                fc.GetProperty("newValue").GetString() == "APPROVE");

            // 5. Dry-Run Restore Preview -> compares current APPROVE state vs BeforeJson (PENDING) without mutating DB
            var previewResp = await adminClient.PostAsJsonAsync($"/api/v1/audit-trail/{approveEntryId}/restore-preview", new { target = "before" });
            Assert.Equal(HttpStatusCode.OK, previewResp.StatusCode);
            var previewJson = await previewResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(previewJson.GetProperty("entityFound").GetBoolean());
            Assert.True(previewJson.GetProperty("canRestore").GetBoolean());
            var restoreChanges = previewJson.GetProperty("restoreChanges").EnumerateArray().ToList();
            Assert.Contains(restoreChanges, rc =>
                string.Equals(rc.GetProperty("field").GetString(), "iF_InvInStatus", StringComparison.OrdinalIgnoreCase) &&
                rc.GetProperty("oldValue").GetString() == "APPROVE" &&
                rc.GetProperty("newValue").GetString() == "PENDING");

            // Confirm live entity in DB was NOT mutated by dry-run preview
            var liveInvIn = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/inventory-in/{invInId}");
            Assert.Equal("APPROVE", liveInvIn.GetProperty("iF_InvInStatus").GetString());

            // 6. Query audit trail for StampBatch ASSIGN_OUTBOUND
            var batchTrail = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/audit-trail?entityType=StampBatch&action=ASSIGN_OUTBOUND");
            Assert.True(batchTrail.GetProperty("total").GetInt32() >= 1);
        }
        finally
        {
            guestClient.Dispose();
            adminClient.Dispose();
            await app.StopAsync();
            await app.DisposeAsync();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }
}
