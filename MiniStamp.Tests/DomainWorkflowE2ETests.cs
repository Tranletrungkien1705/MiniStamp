using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Services;
using VinaCore.Core;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Full HTTP E2E workflow for MiniStamp:
/// Guest 401 guard + Public QR Verify preserved -> Admin Login -> Lot Print Batch ->
/// Activate/Dispatch -> Public Verify Scan Quota & Counterfeit Alert -> Recall Quarantine + Export (XLSX/PDF).
/// </summary>
public sealed class DomainWorkflowE2ETests
{
    private static async Task<(WebApplication app, HttpClient guestClient, HttpClient adminClient, string dbPath)> StartTestHostAsync()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"ministamp_e2e_{Guid.NewGuid():N}.db");
        var conn = $"Data Source={dbPath}";

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(conn));
        builder.Services.AddScoped<ITenantContext, TenantContext>();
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
            admin.UserPassword = TurboBWave3Seeder.HashPassword("E2eAdmin#2026");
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

        // Public /api/verify route matching Program.cs
        app.MapGet("/api/verify", async (string code, IStampService svc, HttpContext ctx) =>
        {
            var r = await svc.VerifyAsync(code, ctx.Connection.RemoteIpAddress?.ToString());
            return Results.Ok(new
            {
                found = r.Found,
                genuine = r.Genuine,
                title = r.Title,
                message = r.Message,
                scanCount = r.Stamp?.ScanCount,
                warnings = r.Warnings
            });
        }).AllowAnonymous();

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

    [Fact]
    public async Task EndToEnd_LotPrint_Dispatch_VerifyQuota_Alert_Recall_And_Export()
    {
        var (app, guestClient, adminClient, dbPath) = await StartTestHostAsync();
        try
        {
            // 1. Guest access control: mutating & export endpoints must return 401; public verify remains accessible
            var unauthBatch = await guestClient.PostAsJsonAsync("/api/v1/batches", new { productId = 1, lotNo = "UNAUTH", quantity = 1 });
            Assert.Equal(HttpStatusCode.Unauthorized, unauthBatch.StatusCode);

            var unauthExport = await guestClient.GetAsync("/api/v1/export/stamp.xlsx");
            Assert.Equal(HttpStatusCode.Unauthorized, unauthExport.StatusCode);

            var unauthRecall = await guestClient.PostAsJsonAsync("/api/v1/stamp-pro/batches/1/recall", new { reason = "test" });
            Assert.Equal(HttpStatusCode.Unauthorized, unauthRecall.StatusCode);

            var publicVerifyUnknown = await guestClient.GetAsync("/api/verify?code=UNKNOWN-E2E-000");
            Assert.Equal(HttpStatusCode.OK, publicVerifyUnknown.StatusCode);
            var unknownJson = await publicVerifyUnknown.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(unknownJson.GetProperty("found").GetBoolean());

            var publicV1VerifyUnknown = await guestClient.GetAsync("/api/v1/verify/UNKNOWN-E2E-000");
            Assert.Equal(HttpStatusCode.OK, publicV1VerifyUnknown.StatusCode);

            // 2. Admin login
            var loginResp = await adminClient.PostAsJsonAsync("/api/v1/turbo-b/w8/account/login", new
            {
                UserCodeLogin = "admin@lamthao.vn",
                PasswordLogin = "E2eAdmin#2026",
                RememberMe = true,
                RedirectUrl = "/"
            });
            Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);

            // 3. Create Lot Print Batch -> Mark Printed -> Activate/Dispatch (Assign Outbound)
            var productsResp = await adminClient.GetFromJsonAsync<JsonElement>("/api/v1/products");
            Assert.True(productsResp.GetArrayLength() > 0);
            var productId = productsResp[0].GetProperty("id").GetInt32();

            var batchCreateResp = await adminClient.PostAsJsonAsync("/api/v1/batches", new
            {
                productId,
                lotNo = "LOT-E2E-2026",
                mfgDate = DateTime.Today,
                quantity = 5
            });
            Assert.Equal(HttpStatusCode.OK, batchCreateResp.StatusCode);
            var batchId = (await batchCreateResp.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
            Assert.True(batchId > 0);

            var batchDetail = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/batches/{batchId}");
            var stamps = batchDetail.GetProperty("stamps");
            Assert.Equal(5, stamps.GetArrayLength());
            var qrQuotaTarget = stamps[0].GetProperty("qrId").GetString()!;
            var qrWarrantyTarget = stamps[1].GetProperty("qrId").GetString()!;
            var pinWarrantyTarget = stamps[1].GetProperty("pin").GetString()!;
            var qrRecallCheck = stamps[2].GetProperty("qrId").GetString()!;

            var markPrintedResp = await adminClient.PostAsync($"/api/v1/stamp-pro/batches/{batchId}/mark-printed", null);
            Assert.Equal(HttpStatusCode.OK, markPrintedResp.StatusCode);

            var assignResp = await adminClient.PostAsJsonAsync($"/api/v1/stamp-pro/batches/{batchId}/assign-outbound", new
            {
                invOutNo = "PX-E2E-001",
                dealerCode = "DL-E2E-MB",
                areaCode = "MB"
            });
            Assert.Equal(HttpStatusCode.OK, assignResp.StatusCode);

            // 4. Customer warranty activation via public portal
            var actResp = await guestClient.PostAsJsonAsync("/api/v1/public/activate-warranty", new
            {
                qrId = qrWarrantyTarget,
                pin = pinWarrantyTarget,
                phone = "0912345678",
                customerName = "Khách hàng E2E",
                detectedArea = "MB",
                pdplConsent = true
            });
            Assert.Equal(HttpStatusCode.OK, actResp.StatusCode);
            var actJson = await actResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(actJson.GetProperty("ok").GetBoolean());

            // 5. Public Verify Scan Quota (>20 scans) + Geo-Anomaly / Impossible Travel Counterfeit Alert
            JsonElement lastVerifyJson = default;
            for (var i = 1; i <= 21; i++)
            {
                var isRemoteScan = i == 21;
                var verifyResp = await guestClient.PostAsJsonAsync("/api/v1/public/verify", new
                {
                    qrId = qrQuotaTarget,
                    latitude = isRemoteScan ? 10.8231 : 21.0285,
                    longitude = isRemoteScan ? 106.6297 : 105.8542,
                    detectedArea = isRemoteScan ? "MN" : "MB",
                    deviceFingerprint = $"e2e-device-{i}"
                });
                Assert.Equal(HttpStatusCode.OK, verifyResp.StatusCode);
                lastVerifyJson = await verifyResp.Content.ReadFromJsonAsync<JsonElement>();
            }

            Assert.True(lastVerifyJson.GetProperty("found").GetBoolean());
            Assert.Equal(21, lastVerifyJson.GetProperty("stamp").GetProperty("scanCount").GetInt32());
            var signals = lastVerifyJson.GetProperty("fraudSignals").EnumerateArray().Select(s => s.GetString()).ToList();
            Assert.Contains("OVER_SCAN", signals);
            Assert.Contains("GEO_ANOMALY", signals);
            Assert.Contains("IMPOSSIBLE_TRAVEL", signals);
            Assert.True(lastVerifyJson.GetProperty("riskScore").GetInt32() >= 65);

            var alertsResp = await adminClient.GetFromJsonAsync<JsonElement>($"/api/v1/stamp-pro/fraud-alerts?q={Uri.EscapeDataString(qrQuotaTarget)}");
            var alertItems = alertsResp.GetProperty("items");
            Assert.True(alertItems.GetArrayLength() > 0);
            var alertId = alertItems[0].GetProperty("id").GetInt32();

            var resolveResp = await adminClient.PostAsJsonAsync($"/api/v1/stamp-pro/fraud-alerts/{alertId}/resolve", new
            {
                status = "CONFIRMED_FAKE",
                note = "Xác nhận giả mạo từ E2E scan quota"
            });
            Assert.Equal(HttpStatusCode.OK, resolveResp.StatusCode);

            // 6. Recall Quarantine -> Verify Revoked + Export XLSX & PDF
            var recallResp = await adminClient.PostAsJsonAsync($"/api/v1/stamp-pro/batches/{batchId}/recall", new
            {
                reason = "Kiểm dịch thu hồi lô E2E",
                revokeAllStamps = true
            });
            Assert.Equal(HttpStatusCode.OK, recallResp.StatusCode);

            var revokedVerifyResp = await guestClient.PostAsJsonAsync("/api/v1/public/verify", new
            {
                qrId = qrRecallCheck,
                detectedArea = "MB"
            });
            Assert.Equal(HttpStatusCode.OK, revokedVerifyResp.StatusCode);
            var revokedJson = await revokedVerifyResp.Content.ReadFromJsonAsync<JsonElement>();
            Assert.False(revokedJson.GetProperty("genuine").GetBoolean());
            var revokedSignals = revokedJson.GetProperty("fraudSignals").EnumerateArray().Select(s => s.GetString()).ToList();
            Assert.Contains("REVOKED_OR_RECALLED", revokedSignals);

            var xlsxResp = await adminClient.GetAsync("/api/v1/export/stamp.xlsx");
            Assert.Equal(HttpStatusCode.OK, xlsxResp.StatusCode);
            var xlsxBytes = await xlsxResp.Content.ReadAsByteArrayAsync();
            Assert.True(xlsxBytes.Length > 100);
            Assert.Equal((byte)'P', xlsxBytes[0]);
            Assert.Equal((byte)'K', xlsxBytes[1]);

            var pdfResp = await adminClient.GetAsync("/api/v1/export/fraud-bi.pdf");
            Assert.Equal(HttpStatusCode.OK, pdfResp.StatusCode);
            var pdfBytes = await pdfResp.Content.ReadAsByteArrayAsync();
            Assert.True(pdfBytes.Length > 200);
            Assert.StartsWith("%PDF-", Encoding.ASCII.GetString(pdfBytes, 0, 5));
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
