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
using Xunit;

namespace MiniStamp.Tests;

/// <summary>Ở máy chủ thật: tài khoản mẫu không vào được bằng mật khẩu có trong mã nguồn, quản trị viên vào bằng MiniSSO vẫn đặt lại được mật khẩu.</summary>
[Collection("VinaProcessEnvironment")] // đổi biến môi trường của cả tiến trình
public class SampleAccountTests
{
    private const string Issuer = "http://127.0.0.1:9";
    private static readonly SymmetricSecurityKey Key = new(Encoding.UTF8.GetBytes("khoa-ky-chi-dung-trong-bai-kiem-tra-32"));

    [Fact]
    public async Task TaiKhoanMau_BiTuChoi_QuanTriQuaSsoDatLaiMatKhauDuoc()
    {
        var oldEnv = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var oldAdmins = Environment.GetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS");
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production");
        Environment.SetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS", "chu@app.vn");
        try
        {
            Environment.SetEnvironmentVariable("CONNECTION_STRING", $"Data Source={Path.Combine(Path.GetTempPath(), $"ministamp_mau_{Guid.NewGuid():N}.db")}");
            Environment.SetEnvironmentVariable("SSO_AUTHORITY", Issuer);
            await using var factory = new WebApplicationFactory<TenantContext>().WithWebHostBuilder(b => b.UseEnvironment("Production")
                .ConfigureServices(s => s.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, o =>
                {
                    o.Authority = null;
                    o.Configuration = null;
                    o.ConfigurationManager = null;
                    o.TokenValidationParameters = new TokenValidationParameters { ValidIssuer = Issuer, ValidateAudience = false, IssuerSigningKey = Key, NameClaimType = "name", RoleClaimType = "role" };
                })));
            using var admin = Client(factory, "Admin");
            using var staff = Client(factory, "Production");
            using var sameMail = Client(factory, "Production", "chu@app.vn"); // trùng email tài khoản có cờ quản trị, MiniSSO không xác minh email
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var user = await db.SysUsers.FirstAsync(u => u.UserCode == "demo@vinacore.vn");
                Assert.NotEqual(TurboBWave3Seeder.HashPassword("123456"), user.UserPassword); // bộ nạp sinh mật khẩu ngẫu nhiên
                user.UserPassword = TurboBWave3Seeder.HashPassword("123456"); // cơ sở dữ liệu cũ còn mật khẩu mẫu
                await db.SaveChangesAsync();
                Assert.Equal("1", (await db.SysUsers.AsNoTracking().FirstAsync(u => u.UserCode == "chu@app.vn")).FlagSysAdmin);
            }

            Task<HttpResponseMessage> Login(string password) => staff.PostAsJsonAsync("/api/v1/turbo-b/w8/account/login", new { userCodeLogin = "demo@vinacore.vn", passwordLogin = password });
            Task<HttpResponseMessage> Reset(HttpClient who) => who.PostAsJsonAsync("/api/v1/turbo-b/w7/sys-users/change-password", new { userCode = "demo@vinacore.vn", newPassword = "Mat-khau-moi-1", confirmPassword = "Mat-khau-moi-1" });

            var blocked = await Login("123456");
            Assert.False(blocked.IsSuccessStatusCode);
            Assert.Contains("Mật khẩu mặc định đã bị khóa", (await blocked.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>()).GetProperty("error").GetString());
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync("/api/v1/turbo-b/w7/sys-users/change-password", new { userCode = "demo@vinacore.vn", newPassword = "123456", confirmPassword = "123456" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await Reset(staff)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await Reset(sameMail)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await Reset(admin)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await Login("Mat-khau-moi-1")).StatusCode);
        }
        finally
        {
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", oldEnv);
            Environment.SetEnvironmentVariable("VINA_GLOBAL_ADMIN_EMAILS", oldAdmins);
        }
    }

    private static HttpClient Client(WebApplicationFactory<TenantContext> factory, string role, string email = "nv@app.vn")
    {
        var token = new JwtSecurityToken(Issuer, claims: [new Claim("sub", "sso-" + role), new Claim("name", "Người dùng SSO"), new Claim("role", role), new Claim("email", email)],
            expires: DateTime.UtcNow.AddHours(1), signingCredentials: new SigningCredentials(Key, SecurityAlgorithms.HmacSha256));
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        return client;
    }
}
