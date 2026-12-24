using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniStamp.Data;
using Xunit;

namespace MiniStamp.Tests;

[Collection("VinaProcessEnvironment")] // đổi biến môi trường của cả tiến trình
public class CorsAndRestartTests : IAsyncLifetime
{
    private static readonly string[] Names = ["ASPNETCORE_ENVIRONMENT", "CONNECTION_STRING", "SSO_AUTHORITY", "VINA_GLOBAL_ADMIN_EMAILS"];
    private readonly string?[] _old = Names.Select(Environment.GetEnvironmentVariable).ToArray();
    private WebApplicationFactory<TenantContext> _factory = null!;

    public Task InitializeAsync()
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production");
        Environment.SetEnvironmentVariable("CONNECTION_STRING", $"Data Source={Path.Combine(Path.GetTempPath(), $"ministamp_cors_{Guid.NewGuid():N}.db")}");
        Environment.SetEnvironmentVariable("SSO_AUTHORITY", "http://127.0.0.1:9");
        Environment.SetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS", "a@app.vn, B@app.vn;c@app.vn");
        _factory = new WebApplicationFactory<TenantContext>().WithWebHostBuilder(b => b.UseEnvironment("Production"));
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _factory.DisposeAsync();
        for (var i = 0; i < Names.Length; i++) Environment.SetEnvironmentVariable(Names[i], _old[i]);
    }

    [Theory]
    [InlineData("https://ministamp-adcz.onrender.com", true)]
    [InlineData("https://vinacore-ministamp.vercel.app", true)]
    [InlineData("https://ke-gian.onrender.com", false)]
    [InlineData("https://ministamp-adcz.onrender.com.ke-gian.vn", false)]
    [InlineData("http://localhost:5173", false)]
    public async Task ChiNhanDungDiaChiCuaApp(string origin, bool allowed)
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("Origin", origin);
        using var res = await client.GetAsync("/healthz");
        Assert.Equal(allowed, res.Headers.TryGetValues("Access-Control-Allow-Origin", out var got) && got.Single() == origin);
    }

    [Fact]
    public async Task ChiTaoQuanTriCoTrongBienMoiTruong_KhongCoMatKhau()
    {
        using var scope = _factory.Services.CreateScope();
        var made = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SysUsers.Where(u => u.UUID != null && u.UUID.StartsWith("USR-ADMIN-")).ToListAsync();
        Assert.Equal(["a@app.vn", "b@app.vn", "c@app.vn"], made.Select(u => u.UserCode).Order());
        Assert.All(made, u => Assert.True(string.IsNullOrEmpty(u.UserPassword)));
    }

    [Fact]
    public async Task KhoiDongLai_GiuMatKhauQuyenVaTrangThaiKhoa()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var admins = await db.SysUsers.Where(u => u.FlagSysAdmin == "1" && u.UserCode.Contains("@")).ToListAsync();
        Assert.True(admins.Count >= 4);
        foreach (var a in admins)
        {
            a.UserPassword = TurboBWave3Seeder.HashPassword("Mat-khau-da-doi-" + a.Id);
            a.FlagActive = a.FlagSysAdmin = a.FlagNNTAdmin = "0";
        }
        await db.SaveChangesAsync();
        var before = await SnapshotAsync(db);
        await Seeder.SeedAsync(db); // khởi động lại
        Assert.Equal(before, await SnapshotAsync(db));

        static async Task<string> SnapshotAsync(AppDbContext db) => string.Join("\n", (await db.SysUsers.IgnoreQueryFilters().AsNoTracking().OrderBy(u => u.Id).ToListAsync())
            .Select(u => $"{u.UserCode}|{u.UserPassword}|{u.FlagActive}|{u.FlagSysAdmin}|{u.FlagNNTAdmin}"));
    }
}
