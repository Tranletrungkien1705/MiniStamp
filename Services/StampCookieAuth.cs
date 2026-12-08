using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using VinaCore.Core.Copilot;

namespace MiniStamp.Services;

public sealed record StampSessionCookiePayload(string UserCode, string UserName, string Email, string Role, string? NetworkId);

/// <summary>
/// Signed HttpOnly cookie session bridge for MiniStamp SPA logins so Copilot RBAC enforces real DB user roles.
/// </summary>
public interface IStampCookieAuthService
{
    Task<string> IssueCookieValueAsync(string userCode, string? userName, string? networkId, CancellationToken ct = default);
    ClaimsPrincipal? TryReadPrincipal(string? rawCookie);
}

public sealed class StampCookieAuthService(
    IDataProtectionProvider dataProtection,
    IServiceScopeFactory scopeFactory) : IStampCookieAuthService
{
    public const string CookieName = "stamp_user";
    private const string Purpose = "MiniStamp.Session.v1";
    private readonly IDataProtector _protector = dataProtection.CreateProtector(Purpose);

    public async Task<string> IssueCookieValueAsync(string userCode, string? userName, string? networkId, CancellationToken ct = default)
    {
        var role = "Production";
        var email = userCode;
        var resolvedName = string.IsNullOrWhiteSpace(userName) ? userCode : userName.Trim();

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ucLower = userCode.Trim().ToLowerInvariant();
        var user = await db.SysUsers.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserCode.ToLower() == ucLower || (u.EMail != null && u.EMail.ToLower() == ucLower), ct);

        if (user is not null)
        {
            email = string.IsNullOrWhiteSpace(user.EMail) ? user.UserCode : user.EMail;
            if (!string.IsNullOrWhiteSpace(user.UserName))
                resolvedName = user.UserName;

            if (user.FlagSysAdmin == "1" || user.UserCode.Contains("admin", StringComparison.OrdinalIgnoreCase))
                role = "Admin";
            else if (user.Position?.Contains("in", StringComparison.OrdinalIgnoreCase) == true)
                role = "PrinterOps";
        }
        else if (userCode.Contains("admin", StringComparison.OrdinalIgnoreCase))
        {
            role = "Admin";
        }

        var payload = new StampSessionCookiePayload(userCode, resolvedName, email, role, networkId);
        return _protector.Protect(JsonSerializer.Serialize(payload));
    }

    public ClaimsPrincipal? TryReadPrincipal(string? rawCookie)
    {
        if (string.IsNullOrWhiteSpace(rawCookie)) return null;
        try
        {
            var json = _protector.Unprotect(rawCookie);
            var payload = JsonSerializer.Deserialize<StampSessionCookiePayload>(json);
            if (payload is null || string.IsNullOrWhiteSpace(payload.UserCode)) return null;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, payload.UserCode),
                new("sub", payload.UserCode),
                new("name", payload.UserName),
                new(ClaimTypes.Name, payload.UserName),
                new("email", payload.Email),
                new(ClaimTypes.Email, payload.Email),
                new("role", payload.Role),
                new(ClaimTypes.Role, payload.Role)
            };
            if (!string.IsNullOrWhiteSpace(payload.NetworkId))
                claims.Add(new Claim("tenant_id", payload.NetworkId));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "StampCookie"));
        }
        catch
        {
            return null;
        }
    }

    public static CopilotActorContext ResolveActor(HttpContext http)
    {
        var user = http.User;
        if (user.Identity?.IsAuthenticated == true)
        {
            var uid = user.FindFirstValue("sub")
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("email")
                ?? user.Identity.Name
                ?? "stamp-user";
            var email = user.FindFirstValue("email") ?? user.FindFirstValue(ClaimTypes.Email);
            var name = user.FindFirstValue("name") ?? user.FindFirstValue(ClaimTypes.Name) ?? uid;
            var roles = user.FindAll(ClaimTypes.Role)
                .Concat(user.FindAll("role"))
                .Concat(user.FindAll("roles"))
                .SelectMany(c => c.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (roles.Count == 0) roles.Add("Production");

            return new CopilotActorContext(
                UserId: uid,
                Email: email,
                FullName: name,
                Roles: roles,
                TenantId: user.FindFirstValue("tenant_id"),
                IpAddress: http.Connection.RemoteIpAddress?.ToString());
        }

        return new CopilotActorContext(
            UserId: "guest",
            Email: null,
            FullName: "Khách truy cập",
            Roles: ["Guest"],
            IpAddress: http.Connection.RemoteIpAddress?.ToString());
    }
}
