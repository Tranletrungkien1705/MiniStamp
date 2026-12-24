using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using VinaCore.Core.Security;

namespace MiniStamp.Services;

/// <summary>Mật khẩu của app: băm có muối, vẫn nhận các dạng băm cũ để đăng nhập một lần rồi nâng cấp.</summary>
public static class StampPassword
{
    public const string BlockedMessage = "Mật khẩu mặc định đã bị khóa, hãy đăng nhập bằng MiniSSO hoặc nhờ quản trị đặt lại";
    public const string ChooseRoleMessage = "Hãy chọn phòng ban, chức vụ hoặc nhóm quyền cho người dùng trước khi bật tài khoản.";

    public static string Hash(string raw) => VinaPasswordHash.HashPassword(raw);

    public static bool IsCurrent(string? stored) => stored?.StartsWith(VinaPasswordHash.SchemePrefix, StringComparison.Ordinal) == true;

    /// <summary>Chuỗi băm đã lưu không bao giờ dùng thay mật khẩu được; tài khoản chưa có mật khẩu thì không khớp gì.</summary>
    public static bool Matches(string? stored, string? input)
    {
        if (string.IsNullOrEmpty(stored) || string.IsNullOrEmpty(input)) return false;
        if (IsCurrent(stored)) return VinaPasswordHash.VerifyPassword(input, stored);
        if (stored.StartsWith("SHA256:", StringComparison.Ordinal)) return Same(stored, TurboBWave3Seeder.HashPassword(input));
        if (stored.Length == 64 && stored.All(Uri.IsHexDigit)) return Same(stored.ToUpperInvariant(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))));
        return !stored.StartsWith("HASH:", StringComparison.Ordinal) && Same(stored, input);
    }

    /// <summary>Tài khoản chưa có vai nào thì chưa được bật.</summary>
    public static async Task<bool> HasRoleAsync(AppDbContext db, SysUser user) =>
        user.FlagSysAdmin == "1" || user.FlagNNTAdmin == "1" || user.FlagDLAdmin == "1" || !string.IsNullOrWhiteSpace(user.DepartmentCode) || !string.IsNullOrWhiteSpace(user.Position)
        || await db.SysUserInGroups.AnyAsync(g => g.UserCode == user.UserCode);

    private static bool Same(string a, string b) => CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
