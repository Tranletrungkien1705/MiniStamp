using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MiniStamp.Data;
using MiniStamp.Models;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>Người tự đăng ký MiniSSO (vai User) không lấy được quyền, mã băm hay mật khẩu của ai.</summary>
[Collection("VinaProcessEnvironment")] // đổi biến môi trường của cả tiến trình
public class RegisterEscalationTests : IAsyncLifetime
{
    private const string Issuer = "http://sso.invalid";
    private const string Existing = "demo@vinacore.vn";
    private const string Stranger = "nguoi.la@ngoai.vn";
    private static readonly SymmetricSecurityKey Key = new(Encoding.UTF8.GetBytes("khoa-ky-chi-dung-trong-bai-kiem-tra-32"));
    private static readonly string[] Names = ["ASPNETCORE_ENVIRONMENT", "CONNECTION_STRING", "SSO_AUTHORITY"];
    private readonly string?[] _old = Names.Select(Environment.GetEnvironmentVariable).ToArray();
    private WebApplicationFactory<TenantContext> _factory = null!;

    public Task InitializeAsync()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production");
        Environment.SetEnvironmentVariable("CONNECTION_STRING", $"Data Source={Path.Combine(Path.GetTempPath(), $"ministamp_dk_{Guid.NewGuid():N}.db")}");
        Environment.SetEnvironmentVariable("SSO_AUTHORITY", Issuer);
        _factory = new WebApplicationFactory<TenantContext>().WithWebHostBuilder(b => b.UseEnvironment("Production")
            .ConfigureServices(s => s.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, o =>
            {
                o.Authority = null;
                o.Configuration = null;
                o.ConfigurationManager = null;
                o.TokenValidationParameters = new TokenValidationParameters { ValidIssuer = Issuer, ValidateAudience = false, IssuerSigningKey = Key, NameClaimType = "name", RoleClaimType = "role" };
            })));
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        for (var i = 0; i < Names.Length; i++) Environment.SetEnvironmentVariable(Names[i], _old[i]);
    }

    [Fact]
    public async Task VaiUser_DangKyRoiDangNhap_KhongLayDuocQuyen()
    {
        using var user = Client("User");
        var before = await UsersAsync();
        var register = await user.PostAsJsonAsync("/api/v1/register/create", Registration(Stranger, "0311222333"));
        Assert.True(register.IsSuccessStatusCode, await register.Content.ReadAsStringAsync());

        var login = await LoginAsync(user, Stranger, "Mat-khau-la-9");
        var did = "không có cookie";
        if (login.Headers.TryGetValues("Set-Cookie", out var cookies)) did = await TryWithCookieAsync(cookies.First());
        Assert.False(login.IsSuccessStatusCode || login.Headers.Contains("Set-Cookie"), $"đăng nhập {(int)login.StatusCode}\n{did}");

        var created = Assert.Single((await UsersAsync()).ExceptBy(before.Select(u => u.UserCode), u => u.UserCode));
        Assert.Equal(("0", "0", "0", "0"), (created.FlagActive, created.FlagSysAdmin, created.FlagNNTAdmin, created.FlagDLAdmin));

        // cầm mã kích hoạt của chính mình cũng không tự bật được; quản trị viên phải chọn vai lúc bật
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/v1/turbo-b/w4/register/active-account", new { uuid = created.UUID })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/v1/turbo-b/w4/register/active", new { mst = created.MST })).StatusCode);
        using var admin = Client("Admin");
        var path = "/api/v1/turbo-b/w11/sys-users/" + Stranger;
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync(path, new { flagActive = "1" })).StatusCode);
        Assert.False((await LoginAsync(user, Stranger, "Mat-khau-la-9")).IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync(path, new { flagActive = "1", position = "Nhân viên kho" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await LoginAsync(user, Stranger, "Mat-khau-la-9")).StatusCode);
    }

    [Fact]
    public async Task CookieCuaAppMangVaiThap_KhongLamDuocViecQuanTri()
    {
        await SetPasswordAsync(Existing, "Mat-khau-goc-9");
        using var user = Client("User");
        var login = await LoginAsync(user, Existing, "Mat-khau-goc-9");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var did = await TryWithCookieAsync(login.Headers.GetValues("Set-Cookie").First());
        Assert.DoesNotContain("quản trị: 200", did);
        Assert.StartsWith("$vc-pbkdf2$", (await UsersAsync()).Single(u => u.UserCode == Existing).UserPassword); // băm cũ được nâng cấp
    }

    [Fact]
    public async Task KhachVaVaiUser_KhongGhiDeTaiKhoanDaCo_KhongDoiMatKhauNguoiKhac()
    {
        await SetPasswordAsync(Existing, "Mat-khau-goc-9");
        using var user = Client("User");
        using var guest = _factory.CreateClient();
        var before = await SnapshotAsync();
        var seen = new List<string>();
        foreach (var code in new[] { Existing, Existing.ToUpperInvariant() })
            await Try("đăng ký trùng " + code, 400, user.PostAsJsonAsync("/api/v1/register/create", Registration(code, "031122244" + seen.Count)));
        foreach (var (name, client, status) in new[] { ("khách", guest, 401), ("User", user, 403) })
        {
            await Try(name + " đổi mật khẩu", status, client.PostAsJsonAsync("/api/v1/turbo-b/w7/sys-users/change-password", new { userCode = Existing, newPassword = "Ke-gian-99", confirmPassword = "Ke-gian-99" }));
            await Try(name + " quên mật khẩu", status, client.PostAsJsonAsync("/api/v1/turbo-b/w5/register/forget-password", new { email = Existing }));
            await Try(name + " hoàn tất đặt lại", status, client.PostAsJsonAsync("/api/v1/turbo-b/w5/account/complete-reset", new { resetCode = "X", newPassword = "Ke-gian-99", confirmPassword = "Ke-gian-99" }));
        }
        if (before != await SnapshotAsync()) seen.Add("SAI bảng tài khoản bị đổi");
        Assert.True(seen.All(x => !x.StartsWith("SAI")), string.Join("\n", seen));

        async Task Try(string name, int want, Task<HttpResponseMessage> call)
        {
            var got = (int)(await call).StatusCode;
            seen.Add($"{(got == want ? "đúng" : "SAI")} {name}: {got}");
        }
    }

    [Fact]
    public async Task VaiUser_DocMoiDuongGet_KhongThayMaBamVaMaXacNhan()
    {
        const string code = "MA-XAC-NHAN-BI-MAT-78";
        await SetPasswordAsync(Existing, "Mat-khau-goc-9", code);
        var secrets = (await UsersAsync()).SelectMany(u => new[] { u.UserPassword, u.UserPasswordNew, u.VerificationCode }).Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();
        Assert.Contains(code, secrets);
        using var user = Client("User");
        var paths = _factory.Services.GetServices<Microsoft.AspNetCore.Routing.EndpointDataSource>().SelectMany(d => d.Endpoints).OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<Microsoft.AspNetCore.Routing.HttpMethodMetadata>()?.HttpMethods.Contains("GET") == true)
            .Select(e => "/" + e.RoutePattern.RawText!.TrimStart('/')).Where(p => p.StartsWith("/api/") && !p.Contains('{')).Distinct().ToList();
        paths.AddRange([$"/api/v1/turbo-b/w11/sys-users/{Existing}", "/api/v1/turbo-b/w11/sys-users?pageSize=500"]);
        var leaks = new List<string>();
        foreach (var path in paths)
        {
            using var res = await user.GetAsync(path);
            var body = await res.Content.ReadAsStringAsync();
            if (secrets.Any(s => body.Contains(s!))) leaks.Add($"{path} ({(int)res.StatusCode})");
        }
        Assert.True(leaks.Count == 0, "Lộ: " + string.Join(", ", leaks));
    }

    [Fact]
    public async Task NhapSaiNhieuLan_ChiChanDungDiaChiDo()
    {
        await SetPasswordAsync(Existing, "Mat-khau-goc-9");
        async Task<HttpResponseMessage> Login(string ip, string password)
        {
            using var c = Client("User");
            c.DefaultRequestHeaders.Add("CF-Connecting-IP", ip);
            return await LoginAsync(c, Existing, password);
        }
        for (var i = 0; i < 5; i++) Assert.False((await Login("203.0.113.7", "sai-" + i)).IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Login("203.0.113.7", "Mat-khau-goc-9")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login("203.0.113.8", "Mat-khau-goc-9")).StatusCode);
    }

    /// <summary>Chỉ mang cookie của app, không kèm phiên MiniSSO: thử một việc thường và một việc của quản trị.</summary>
    private async Task<string> TryWithCookieAsync(string setCookie)
    {
        using var session = _factory.CreateClient();
        session.DefaultRequestHeaders.Add("Cookie", setCookie.Split(';')[0]);
        var read = await session.GetAsync("/api/v1/turbo-b/w11/sys-users");
        var admin = await session.PutAsJsonAsync("/api/v1/turbo-b/w11/sys-users/" + Existing, new { flagSysAdmin = "1" });
        var chat = await session.PostAsJsonAsync("/api/v1/copilot/chat", new { message = "Xin chào" });
        return $"đọc danh sách: {(int)read.StatusCode}\nviệc quản trị: {(int)admin.StatusCode}\ntrợ lý: {(int)chat.StatusCode} {await chat.Content.ReadAsStringAsync()}";
    }

    private static object Registration(string email, string mst) => new
    {
        agreeTerms = true, mst, nntFullName = "Công ty Người Lạ", contactName = "B", contactEmail = email, userCode = email, password = "Mat-khau-la-9", repassword = "Mat-khau-la-9",
        verificationCode = "111", flagSysAdmin = "1", flagNNTAdmin = "1", flagActive = "1", position = "Quản lý in tem", roles = new[] { "Admin" }
    };

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string code, string password) =>
        client.PostAsJsonAsync("/api/v1/turbo-b/w8/account/login", new { userCodeLogin = code, passwordLogin = password });

    private async Task<string> SnapshotAsync() => string.Join("\n", (await UsersAsync()).Select(u =>
        string.Join("|", u.UserCode, u.UserPassword, u.VerificationCode, u.FlagActive, u.FlagSysAdmin, u.FlagNNTAdmin, u.FlagDLAdmin, u.Position, u.EMail, u.MST)));

    private async Task<List<SysUser>> UsersAsync()
    {
        using var scope = _factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<AppDbContext>().SysUsers.IgnoreQueryFilters().AsNoTracking().OrderBy(u => u.Id).ToListAsync();
    }

    private async Task SetPasswordAsync(string userCode, string password, string? verificationCode = null)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var u = await db.SysUsers.FirstAsync(x => x.UserCode == userCode);
        u.UserPassword = TurboBWave3Seeder.HashPassword(password);
        u.VerificationCode = verificationCode;
        await db.SaveChangesAsync();
    }

    private HttpClient Client(string role)
    {
        var token = new JwtSecurityToken(Issuer, claims: [new Claim("sub", "sso-" + role), new Claim("name", "Người dùng SSO"), new Claim("role", role)],
            expires: DateTime.UtcNow.AddHours(1), signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256));
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return client;
    }
}
