using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniStamp.Data;
using MiniStamp.Endpoints;
using MiniStamp.Models;
using MiniStamp.Services;
using Serilog;
using VinaCore.Core;
using VinaCore.Core.Auth;
using VinaCore.Core.Copilot;

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;   // giữ claim gốc từ MiniSSO
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
FleetObs.ConfigureLogger("ministamp");

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=ministamp.db";
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (DbUtil.IsPostgres(conn)) o.UseNpgsql(DbUtil.ToNpgsql(conn));
    else o.UseSqlite(conn);
});
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<IAuditTrailService, AuditTrailService>();
builder.Services.AddScoped<ILotGenealogyService, LotGenealogyService>();
builder.Services.AddScoped<IStampService, StampService>();
builder.Services.AddScoped<IInBrandBizService, InBrandBizService>();
builder.Services.AddScoped<IStampEnterpriseService, StampEnterpriseService>();
builder.Services.AddScoped<IStampExportService, StampExportService>();
builder.Services.AddScoped<ILegalDocService, LegalDocService>();
builder.Services.AddScoped<IPrinterMngService, PrinterMngService>();
builder.Services.AddScoped<IJobSyncService, JobSyncService>();
builder.Services.AddScoped<IInBrandGapService, InBrandGapService>();
builder.Services.AddHostedService<JobSyncBackgroundWorker>();
builder.Services.Configure<ForwardedHeadersOptions>(opts =>
{
    opts.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    opts.KnownNetworks.Clear();
    opts.KnownProxies.Clear();
});
builder.Services.AddScoped<ITurboBService, TurboBService>();
builder.Services.AddScoped<ITurboBWave2Service, TurboBWave2Service>();
builder.Services.AddScoped<ITurboBWave3Service, TurboBWave3Service>();
builder.Services.AddScoped<ITurboBWave4Service, TurboBWave4Service>();
builder.Services.AddScoped<ITurboBWave5Service, TurboBWave5Service>();
builder.Services.AddScoped<ITurboBWave6Service, TurboBWave6Service>();
builder.Services.AddScoped<ITurboBWave7Service, TurboBWave7Service>();
builder.Services.AddScoped<ITurboBWave8Service, TurboBWave8Service>();
builder.Services.AddScoped<ITurboBWave9Service, TurboBWave9Service>();
builder.Services.AddScoped<ITurboBWave10Service, TurboBWave10Service>();
builder.Services.AddScoped<ITurboBWave11Service, TurboBWave11Service>();
builder.Services.AddScoped<IWave13InBrandService, Wave13InBrandService>();
builder.Services.AddHttpClient();   // đồng bộ danh mục từ MiniPIM
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .SetIsOriginAllowed(origin =>
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var u)) return false;
        return u.Host is "ministamp-adcz.onrender.com" or "vinacore-ministamp.vercel.app"
            || (u.Host is "localhost" or "127.0.0.1" && !builder.Environment.IsProduction());
    })
    .AllowCredentials().AllowAnyHeader().AllowAnyMethod()));
// SSO chung: tin token MiniSSO (OIDC RS256).
var ssoAuthority = Environment.GetEnvironmentVariable("SSO_AUTHORITY");
if (string.IsNullOrWhiteSpace(ssoAuthority))
    throw new InvalidOperationException("Thiếu cấu hình bắt buộc SSO_AUTHORITY (URL MiniSSO).");
var ssoClientSecret = Environment.GetEnvironmentVariable("SSO_CLIENT_SECRET") ?? "";
if (string.IsNullOrWhiteSpace(ssoClientSecret))
    Log.Warning("SSO_CLIENT_SECRET chưa được cấu hình — đăng nhập mật khẩu cục bộ qua MiniSSO sẽ bị từ chối.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.Authority = ssoAuthority;
    o.RequireHttpsMetadata = ssoAuthority.StartsWith("https");
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = ssoAuthority,
        ValidateAudience = false, ValidateLifetime = true, NameClaimType = "name", RoleClaimType = "role"
    };
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            if (string.IsNullOrEmpty(ctx.Token) && ctx.Request.Cookies.TryGetValue("vc_access_token", out var cookieToken))
                ctx.Token = cookieToken;
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization(o =>
{
    // Khóa mặc định: mọi endpoint không khai báo [AllowAnonymous] đều yêu cầu đăng nhập.
    o.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().Build();
});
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
    opts.Persona = new VinaCopilotPersona(
        BotName: "StampCopilot",
        SystemCode: "MiniStamp",
        RoleTitle: "Vận hành Tem QR · Sản xuất · Máy in · Admin",
        WelcomeMessage: "Xin chào! Tôi là StampCopilot — hỗ trợ tra cứu serial tem QR, hàng đợi máy in Honeywell, tiến độ đồng bộ Blockchain/ELTS và lập lệnh in tem nháp.",
        SuggestedPrompts:
        [
            "Kiểm tra trạng thái serial tem QR gần nhất",
            "Xem hàng đợi máy in Honeywell Spooler",
            "Kiểm tra hàng đợi đồng bộ Blockchain & ELTS",
            "Tạo lệnh in tem nháp SP001 số lượng 70 cái"
        ],
        SystemInstruction: "Luôn gọi tool khi người dùng tra cứu serial tem QR, xem hàng đợi máy in Honeywell, kiểm tra đồng bộ Blockchain/ELTS hoặc tạo lệnh in tem nháp.");
    opts.ResolveActor = StampCookieAuthService.ResolveActor;
});
builder.Services.AddFleetObs();
builder.Services.AddControllers(o =>
{
    o.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(
        new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build()));
});

var app = builder.Build();
if (DbUtil.IsPostgres(conn))
{
    // Trên cloud (Neon Postgres WAN): bind port 8080 ngay để qua Render port-scan, seed chạy nền 1 lần ngay khi khởi động
    app.Lifetime.ApplicationStarted.Register(() => _ = Task.Run(async () =>
    {
        try
        {
            await using var startupLock = await VinaCore.Core.Data.VinaSafeMigrator.LockStartupAsync(conn, "ministamp");
            using var scope = app.Services.CreateScope();
            await Seeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
        }
        catch (Exception ex) { Log.Error(ex, "Background Neon seed error"); }
    }));
}
else
{
    await using var startupLock = await VinaCore.Core.Data.VinaSafeMigrator.LockStartupAsync(conn, "ministamp");
    using var scope = app.Services.CreateScope();
    await Seeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
}

app.UseForwardedHeaders();
app.UseFleetObs();
FleetObs.ReportLicense(ssoAuthority, "ministamp");
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.Use((ctx, next) =>
{
    if (!(ctx.User?.Identity?.IsAuthenticated ?? false)
        && ctx.Request.Cookies.TryGetValue(StampCookieAuthService.CookieName, out var rawCookie))
    {
        var authSvc = ctx.RequestServices.GetRequiredService<IStampCookieAuthService>();
        var principal = authSvc.TryReadPrincipal(rawCookie);
        if (principal is not null) ctx.User = principal;
    }
    return next();
});
app.UseAuthorization();
app.Use(MiniStamp.Services.AccountGate.InvokeAsync);

// Lưu đụng nhau hoặc vướng khóa trong cơ sở dữ liệu: báo 409 dễ hiểu thay cho lỗi 500.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (!ctx.Response.HasStarted)
    {
        app.Logger.LogWarning(ex, "Không lưu được dữ liệu: {Path}", ctx.Request.Path);
        ctx.Response.StatusCode = StatusCodes.Status409Conflict;
        await ctx.Response.WriteAsJsonAsync(new { error = ex is Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException
            ? "Dữ liệu vừa được người khác thay đổi. Hãy tải lại rồi thử lại."
            : "Không lưu được: dữ liệu bị trùng mã, thiếu bản ghi liên quan hoặc đang được chứng từ khác sử dụng." });
    }
});

// Quản lý tài khoản và đặt lại mật khẩu của người khác: chỉ quản trị viên.
app.Use(MiniStamp.Services.UserAdminGuard.Run);

// SSO chung: endpoint xác thực bằng token MiniSSO.
app.MapGet("/api/whoami", (ClaimsPrincipal u) => Results.Ok(new
{
    app = "ministamp",
    sub = u.FindFirst("sub")?.Value, name = u.Identity?.Name ?? u.FindFirst("name")?.Value,
    email = u.FindFirst("email")?.Value, tenant = u.FindFirst("tenant")?.Value,
    roles = u.FindAll("role").Select(c => c.Value)
})).RequireAuthorization();

app.MapVinaSsoAuthEndpoints(o =>
{
    o.Authority = ssoAuthority;
    o.LegacyPasswordClientSecret = ssoClientSecret;
});

// Multi-tenant (admin): org = cookie org_key / header X-Api-Key. Trang tra cứu công khai KHÔNG cần.
app.Use(async (ctx, next) =>
{
    var key = ctx.Request.Headers["X-Api-Key"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(key)) ctx.Request.Cookies.TryGetValue(TenantContext.CookieName, out key);
    if (TenantContext.IsBlockedSampleKey(key, app.Environment.EnvironmentName)) key = null;
    if (!string.IsNullOrWhiteSpace(key))
    {
        using var lookup = app.Services.CreateScope();
        var ldb = lookup.ServiceProvider.GetRequiredService<AppDbContext>();
        var org = await ldb.Orgs.FirstOrDefaultAsync(o => o.ApiKey == key);
        if (org != null)
        {
            ctx.RequestServices.GetRequiredService<ITenantContext>().OrgId = org.Id;
            if (!string.IsNullOrWhiteSpace(ctx.Request.Headers["X-Api-Key"].FirstOrDefault()))
                ctx.Items["ApiKeyOrgVerified"] = true;   // chỉ header X-Api-Key hợp lệ mới tính cho API tích hợp
        }
    }
    await next();
});
app.Use(MiniStamp.Services.SessionTenant.InvokeAsync);

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.Equals("/index.html", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/" + ctx.Request.QueryString.Value, permanent: true);
        return;
    }
    await next();
});
app.MapGet("/healthz", () => "ok").AllowAnonymous();
app.MapGet("/health", () => "ok").AllowAnonymous();

// API tích hợp: bắt buộc đăng nhập (JWT/cookie) HOẶC X-Api-Key hợp lệ khớp Org trong DB.
static async ValueTask<object?> RequireUserOrApiKey(EndpointFilterInvocationContext fc, EndpointFilterDelegate next)
{
    var c = fc.HttpContext;
    var ok = (c.User?.Identity?.IsAuthenticated ?? false) || c.Items.ContainsKey("ApiKeyOrgVerified");
    if (!ok) return Results.Json(new { error = "Cần đăng nhập hoặc X-Api-Key hợp lệ." }, statusCode: 401);
    return await next(fc);
}

// API tra cứu tem công khai (cho app/ứng dụng bên thứ 3)
app.MapGet("/api/verify", async (string code, IStampService svc, HttpContext ctx) =>
{
    var r = await svc.VerifyAsync(code, ctx.Connection.RemoteIpAddress?.ToString());
    return Results.Ok(new
    {
        found = r.Found, genuine = r.Genuine, title = r.Title, message = r.Message,
        product = r.Product?.Name, manufacturer = r.Product?.Manufacturer,
        lot = r.Batch?.LotNo, mfgDate = r.Batch?.MfgDate.ToString("yyyy-MM-dd"),
        scanCount = r.Stamp?.ScanCount, warnings = r.Warnings
    });
}).AllowAnonymous();

// API tích hợp: MiniService tra tình trạng bảo hành xe theo VIN
app.MapGet("/api/warranty", async (string vin, IStampService svc) =>
{
    var w = await svc.WarrantyByVinAsync(vin);
    if (w is null || !w.Found) return Results.NotFound(new { vin, found = false });
    return Results.Ok(new
    {
        vin, found = true, active = w.Active, product = w.Product, qrId = w.QrId,
        warrantyEnd = w.WarrantyEnd?.ToString("yyyy-MM-dd"), daysLeft = w.DaysLeft
    });
});

// API tích hợp: MiniWMS nhập kho → phát nguyên lô tem chính hãng cho lô hàng (LotNo = số phiếu)
app.MapPost("/api/ext/wh-batch", async (WhBatchDto dto, IStampService svc, HttpContext ctx) =>
{
    if (string.IsNullOrWhiteSpace(dto.Product) || string.IsNullOrWhiteSpace(dto.LotNo))
        return Results.BadRequest(new { error = "Cần Product và LotNo." });
    if (dto.Quantity <= 0) return Results.BadRequest(new { error = "Số lượng phải > 0." });
    var (batchCode, quantity, firstQrId, product) = await svc.CreateWarehouseBatchAsync(
        dto.Product, dto.LotNo, dto.Quantity, dto.Manufacturer);
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    return Results.Ok(new
    {
        batchCode, quantity, product, firstQrId,
        sampleVerifyUrl = firstQrId is null ? null : $"{baseUrl}/#/public-verify?code={firstQrId}"
    });
}).AllowAnonymous().AddEndpointFilter(RequireUserOrApiKey);

// API tích hợp: MiniShowroom giao xe → phát tem chính hãng + kích hoạt bảo hành theo VIN
app.MapPost("/api/ext/vehicle-stamp", async (VehicleStampDto dto, IStampService svc, HttpContext ctx) =>
{
    var (qrId, pin, product, warrantyEnd) = await svc.CreateVehicleStampAsync(
        dto.VehicleModel, dto.Vin, dto.Plate, dto.BuyerPhone);
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    return Results.Ok(new
    {
        qrId, pin, product,
        warrantyEnd = warrantyEnd?.ToString("yyyy-MM-dd"),
        verifyUrl = $"{baseUrl}/#/public-verify?code={qrId}"
    });
}).AllowAnonymous().AddEndpointFilter(RequireUserOrApiKey);

// Đăng ký nhà sản xuất mới (nhận khách)
// Import hàng loạt Product thật từ Mst_CarModel (SQL nguồn 2010.HTC) — model xe = sản phẩm được dán tem/QR.
app.MapPost("/api/import/products", async (List<ImportProductDto> rows, AppDbContext db, HttpContext ctx) =>
{
    if (rows is null || rows.Count == 0) return Results.BadRequest(new { error = "Không có dữ liệu import." });
    int added = 0, skipped = 0;
    foreach (var r in rows)
    {
        if (string.IsNullOrWhiteSpace(r.ModelCode) || string.IsNullOrWhiteSpace(r.ModelName)) { skipped++; continue; }
        var code = r.ModelCode.Trim();
        if (await db.Products.AnyAsync(p => p.Code == code)) { skipped++; continue; }
        db.Products.Add(new Product
        {
            Code = code, Name = r.ModelName.Trim(), Manufacturer = string.IsNullOrWhiteSpace(r.Manufacturer) ? "Doanh nghiệp VinaCore" : r.Manufacturer.Trim(),
            Description = r.SegmentType, WarrantyMonths = 36
        });
        added++;
    }
    await db.SaveChangesAsync();
    return Results.Ok(new { added, skipped, total = rows.Count });
}).RequireAuthorization();

app.MapPost("/api/orgs/register", async (RegisterOrgDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name)) return Results.BadRequest(new { error = "Cần Name." });
    var org = new Org { Name = dto.Name.Trim(), ApiKey = "stp_" + Guid.NewGuid().ToString("N") };
    db.Orgs.Add(org);
    await db.SaveChangesAsync();
    return Results.Ok(new { orgId = org.Id, apiKey = org.ApiKey });
}).RequireAuthorization();

app.MapPost("/api/v1/auth/logout", (HttpResponse resp) =>
{
    resp.Cookies.Delete(StampCookieAuthService.CookieName);
    return Results.Ok(new { ok = true });
}).AllowAnonymous();

app.MapMasterCatalogEndpoints();
app.UseVinaCorePlatform();
app.MapControllers();
app.MapFallbackToFile("index.html").AllowAnonymous();
app.Run();

record RegisterOrgDto(string Name);
record VehicleStampDto(string VehicleModel, string? Vin, string? Plate, string? BuyerPhone);
record WhBatchDto(string Product, string LotNo, int Quantity, string? Manufacturer);
record ImportProductDto(string? ModelCode, string? ModelName, string? SegmentType, string? FlagActive, string? Manufacturer = null);
