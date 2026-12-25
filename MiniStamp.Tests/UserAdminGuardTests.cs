using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>Người dùng thường không tự nâng quyền hay đổi mật khẩu của người khác được.</summary>
public class UserAdminGuardTests
{
    [Theory]
    [InlineData("PUT", "/api/v1/turbo-b/w11/sys-users/a", "Thủ kho", 403)]
    [InlineData("PUT", "/api/v1/turbo-b/w11/sys-users/a", "Admin", 200)]
    [InlineData("POST", "/api/v1/turbo-b/w5/sys-groups/users", "", 403)]
    [InlineData("GET", "/api/v1/turbo-b/w11/sys-users/a", "", 200)]
    [InlineData("GET", "/api/v1/turbo-b/w5/password-resets", "Production", 403)]
    [InlineData("POST", "/api/v1/turbo-b/w7/account/reset", "Production", 403)]
    [InlineData("POST", "/api/v1/turbo-b/w6/sys-users/change-password-check-old", "Production", 200)]
    [InlineData("POST", "/api/v1/register/orders/5/pay", "Production", 403)]
    [InlineData("POST", "/api/v1/register/orders/5/pay", "Admin", 200)]
    [InlineData("GET", "/api/v1/register/orders/5", "Production", 200)]
    public async Task ChiQuanTriVienDuocQuanLyTaiKhoan(string method, string path, string role, int status)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.Method = method;
        ctx.Request.Path = path;
        ctx.User = new ClaimsPrincipal(new ClaimsIdentity(role == "" ? [new Claim("sub", "u1")] : [new Claim("sub", "u1"), new Claim("role", role)], "Test"));
        await UserAdminGuard.Run(ctx, () => Task.CompletedTask);
        Assert.Equal(status, ctx.Response.StatusCode);
    }
}
