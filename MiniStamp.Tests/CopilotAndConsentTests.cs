using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniStamp.Data;
using MiniStamp.Services;
using VinaCore.Core;
using VinaCore.Core.Copilot;
using Xunit;

namespace MiniStamp.Tests;

public class CopilotAndConsentTests
{
    private static async Task<(WebApplication app, HttpClient client, string dbPath)> StartTestHostAsync()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"ministamp_copilot_{Guid.NewGuid():N}.db");
        var conn = $"Data Source={dbPath}";

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(conn));
        builder.Services.AddScoped<ITenantContext, TenantContext>();
        builder.Services.AddScoped<IStampService, StampService>();
        builder.Services.AddScoped<IStampExportService, StampExportService>();
        builder.Services.AddScoped<IPrinterMngService, PrinterMngService>();
        builder.Services.AddScoped<IJobSyncService, JobSyncService>();
        builder.Services.AddScoped<ITurboBWave8Service, TurboBWave8Service>();
        builder.Services.AddHttpClient();
        builder.Services.AddDataProtection();
        builder.Services.AddSingleton<IStampCookieAuthService, StampCookieAuthService>();
        builder.Services.AddSingleton<IVinaCopilotTool, CheckStampSerialTool>();
        builder.Services.AddSingleton<IVinaCopilotTool, ListPrinterSpoolQueueTool>();
        builder.Services.AddSingleton<IVinaCopilotTool, CreatePrintOrderDraftTool>();
        builder.Services.AddSingleton<IVinaCopilotTool, CheckJobSyncStatusTool>();
        builder.Services.AddVinaCorePlatform(opts =>
        {
            opts.ConnectionString = conn;
            opts.SystemCode = "MiniStamp";
            opts.Persona = new VinaCopilotPersona("StampCopilot", "MiniStamp", "Vận hành Tem QR · Sản xuất · Máy in · Admin");
            opts.ResolveActor = StampCookieAuthService.ResolveActor;
        });
        builder.Services.AddControllers().AddApplicationPart(typeof(MiniStamp.Controllers.ApiV1TurboBWave8Controller).Assembly);

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            await Seeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        }

        app.Use((ctx, next) =>
        {
            if (ctx.Request.Cookies.TryGetValue(StampCookieAuthService.CookieName, out var raw))
            {
                var authSvc = ctx.RequestServices.GetRequiredService<IStampCookieAuthService>();
                var p = authSvc.TryReadPrincipal(raw);
                if (p is not null) ctx.User = p;
            }
            return next();
        });
        app.UseVinaCorePlatform();
        app.MapControllers();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        var handler = new HttpClientHandler { CookieContainer = new CookieContainer() };
        var client = new HttpClient(handler) { BaseAddress = new Uri(address) };
        return (app, client, dbPath);
    }

    [Fact]
    public async Task ConsentEndpoints_And_StampCopilot_EnforceRbac_ConfirmBeforeWrite_AndReadRealDb()
    {
        var (app, client, dbPath) = await StartTestHostAsync();
        try
        {
            // 1. 2-Tier ND 13/2023 Consent (/policy, /accept 400 vs 200)
            var policyResp = await client.GetAsync("/api/v1/consent/policy");
            Assert.Equal(HttpStatusCode.OK, policyResp.StatusCode);
            var policyJson = await policyResp.Content.ReadAsStringAsync();
            Assert.Contains("2026.1", policyJson);

            var badConsent = await client.PostAsJsonAsync("/api/v1/consent/accept", new
            {
                userId = "op-01",
                email = "op@lamthao.vn",
                fullName = "Trần Văn Tem",
                consentProfileAndLogin = false,
                consentPreferencesAndAiHistory = true
            });
            Assert.Equal(HttpStatusCode.BadRequest, badConsent.StatusCode);

            var okConsent = await client.PostAsJsonAsync("/api/v1/consent/accept", new
            {
                userId = "op-01",
                email = "op@lamthao.vn",
                fullName = "Trần Văn Tem",
                consentProfileAndLogin = true,
                consentPreferencesAndAiHistory = true
            });
            Assert.Equal(HttpStatusCode.OK, okConsent.StatusCode);

            // 2. Unauthenticated Guest -> strictly blocked (401 Unauthorized)
            var guestMeta = await client.GetFromJsonAsync<JsonElement>("/api/v1/copilot/meta");
            Assert.Equal("StampCopilot", guestMeta.GetProperty("persona").GetProperty("botName").GetString());
            Assert.Equal(0, guestMeta.GetProperty("allowedTools").GetArrayLength());

            var guestBlocked = await client.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Tạo lệnh in tem nháp SP001 số lượng 70 cái" });
            Assert.Equal(HttpStatusCode.Unauthorized, guestBlocked.StatusCode);

            // 3. Provision test-only password on isolated test DB, then login via real account/login
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var admin = await db.SysUsers.FirstAsync(u => u.UserCode == "admin@lamthao.vn");
                admin.UserPassword = MiniStamp.Data.TurboBWave3Seeder.HashPassword("TestAdmin#2026");
                await db.SaveChangesAsync();
            }

            var loginResp = await client.PostAsJsonAsync("/api/v1/turbo-b/w8/account/login", new
            {
                UserCodeLogin = "admin@lamthao.vn",
                PasswordLogin = "TestAdmin#2026",
                RememberMe = true,
                RedirectUrl = "/"
            });
            Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

            var adminMeta = await client.GetFromJsonAsync<JsonElement>("/api/v1/copilot/meta");
            Assert.Equal(4, adminMeta.GetProperty("allowedTools").GetArrayLength());

            // 4. Execute all 3 ReadOnly real DB tools
            var serialResp = await client.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Kiểm tra trạng thái serial tem QR gần nhất" });
            Assert.Equal(HttpStatusCode.OK, serialResp.StatusCode);
            var serialJson = await serialResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("check_stamp_serial", serialJson.GetProperty("toolExecuted").GetString());
            Assert.True(serialJson.GetProperty("table").GetProperty("rows").GetArrayLength() > 0);

            var spoolResp = await client.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Xem hàng đợi máy in Honeywell Spooler" });
            Assert.Equal(HttpStatusCode.OK, spoolResp.StatusCode);
            var spoolJson = await spoolResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("list_printer_spool_queue", spoolJson.GetProperty("toolExecuted").GetString());

            var syncResp = await client.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Kiểm tra hàng đợi đồng bộ Blockchain & ELTS" });
            Assert.Equal(HttpStatusCode.OK, syncResp.StatusCode);
            var syncJson = await syncResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("check_jobsync_status", syncJson.GetProperty("toolExecuted").GetString());

            // 5. Mutating tool create_print_order_draft -> Confirm Card first, DB unchanged until confirmed!
            int beforeCount;
            using (var scope = app.Services.CreateScope())
            {
                beforeCount = await scope.ServiceProvider.GetRequiredService<AppDbContext>().MstPrintOrderJobs.CountAsync();
            }

            var draftResp = await client.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Tạo lệnh in tem nháp SP001 số lượng 84 cái" });
            Assert.Equal(HttpStatusCode.OK, draftResp.StatusCode);
            var draftJson = await draftResp.Content.ReadFromJsonAsync<JsonElement>();
            var actionId = draftJson.GetProperty("pendingAction").GetProperty("actionId").GetString();
            Assert.False(string.IsNullOrWhiteSpace(actionId));

            using (var scope = app.Services.CreateScope())
            {
                Assert.Equal(beforeCount, await scope.ServiceProvider.GetRequiredService<AppDbContext>().MstPrintOrderJobs.CountAsync());
            }

            var confirmResp = await client.PostAsync($"/api/v1/copilot/confirm/{actionId}", null);
            Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
            var confirmJson = await confirmResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("create_print_order_draft", confirmJson.GetProperty("toolExecuted").GetString());
            var ordNo = confirmJson.GetProperty("entityCode").GetString();
            Assert.False(string.IsNullOrWhiteSpace(ordNo));

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                Assert.Equal(beforeCount + 1, await db.MstPrintOrderJobs.CountAsync());
                var saved = await db.MstPrintOrderJobs.FirstOrDefaultAsync(x => x.PrintOrdNo == ordNo);
                Assert.NotNull(saved);
                Assert.Equal(84, saved!.PrintQty);
            }

            // 6. Engine-level RBAC check: Warehouse role cannot create print orders
            var engine = app.Services.GetRequiredService<VinaCopilotEngine>();
            var warehouseActor = new CopilotActorContext("wh-1", "wh@lamthao.vn", "Thủ kho", ["Warehouse"]);
            var denied = await engine.ChatAsync(new CopilotChatRequest("Tạo lệnh in tem nháp SP001"), warehouseActor);
            Assert.True(denied.BlockedByRbac);
            Assert.Null(denied.PendingAction);
        }
        finally
        {
            client.Dispose();
            await app.StopAsync();
            await app.DisposeAsync();
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath)) File.Delete(dbPath);
        }
    }
}
