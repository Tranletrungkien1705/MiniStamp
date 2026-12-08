using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

/// <summary>
/// Mở rộng DbContext cho các thực thể hoàn thiện 100% InBrandCloud V21 (Wave 13: CKFinder Media, Email Templates, Invoice Presets).
/// </summary>
public partial class AppDbContext
{
    /// <summary>Danh sách tệp phương tiện / mẫu tem trong thư viện CKFinder nội bộ.</summary>
    public DbSet<SysMediaFile> SysMediaFiles => Set<SysMediaFile>();

    /// <summary>Nhật ký gửi email thông báo hóa đơn &amp; đăng ký tài khoản.</summary>
    public DbSet<SysEmailLog> SysEmailLogs => Set<SysEmailLog>();

    /// <summary>Danh sách mẫu hóa đơn chuẩn (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT).</summary>
    public DbSet<InvoiceTemplatePreset> InvoiceTemplatePresets => Set<InvoiceTemplatePreset>();

    /// <summary>Cấu hình chỉ mục và bộ lọc multi-tenant cho các bảng Wave 13.</summary>
    private void OnModelCreatingWave13(ModelBuilder b)
    {
        b.Entity<SysMediaFile>(e =>
        {
            e.ToTable("SysMediaFiles");
            e.HasIndex(x => new { x.OrgId, x.FileCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.Folder });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        b.Entity<SysEmailLog>(e =>
        {
            e.ToTable("SysEmailLogs");
            e.HasIndex(x => new { x.OrgId, x.TemplateCode });
            e.HasIndex(x => new { x.OrgId, x.RecipientEmail });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        b.Entity<InvoiceTemplatePreset>(e =>
        {
            e.ToTable("InvoiceTemplatePresets");
            e.HasIndex(x => new { x.OrgId, x.PresetCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Tự động tạo bảng idempotent cho các bảng Wave 13 trên cả SQLite và PostgreSQL (schema ministamp).
/// </summary>
public static class Wave13Migration
{
    /// <summary>Đảm bảo các bảng Wave 13 tồn tại trên CSDL hiện tại (an toàn chạy nhiều lần).</summary>
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""SysMediaFiles"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""OrgId"" TEXT NOT NULL,
                    ""FileCode"" TEXT NOT NULL DEFAULT '',
                    ""FileName"" TEXT NOT NULL DEFAULT '',
                    ""Folder"" TEXT NOT NULL DEFAULT '/StampTemplates',
                    ""MimeType"" TEXT NOT NULL DEFAULT 'image/png',
                    ""SizeBytes"" INTEGER NOT NULL DEFAULT 0,
                    ""Url"" TEXT NOT NULL DEFAULT '',
                    ""ThumbUrl"" TEXT NULL,
                    ""StorageType"" TEXT NOT NULL DEFAULT 'LOCAL',
                    ""UploadedBy"" TEXT NULL,
                    ""CreatedDTimeUTC"" TEXT NULL,
                    ""FlagActive"" TEXT NOT NULL DEFAULT '1',
                    ""Remark"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_SysMediaFiles_OrgId_FileCode"" ON ""SysMediaFiles"" (""OrgId"", ""FileCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_SysMediaFiles_OrgId_Folder"" ON ""SysMediaFiles"" (""OrgId"", ""Folder"");",

                @"CREATE TABLE IF NOT EXISTS ""SysEmailLogs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""OrgId"" TEXT NOT NULL,
                    ""TemplateCode"" TEXT NOT NULL DEFAULT 'SEND_MAIL_INVOICE',
                    ""MST"" TEXT NULL,
                    ""RecipientEmail"" TEXT NOT NULL DEFAULT '',
                    ""RecipientName"" TEXT NULL,
                    ""Subject"" TEXT NOT NULL DEFAULT '',
                    ""BodyHtml"" TEXT NOT NULL DEFAULT '',
                    ""RefNo"" TEXT NULL,
                    ""Status"" TEXT NOT NULL DEFAULT 'SENT',
                    ""SentBy"" TEXT NULL,
                    ""SentDTimeUTC"" TEXT NULL
                );",
                @"CREATE INDEX IF NOT EXISTS ""IX_SysEmailLogs_OrgId_TemplateCode"" ON ""SysEmailLogs"" (""OrgId"", ""TemplateCode"");",

                @"CREATE TABLE IF NOT EXISTS ""InvoiceTemplatePresets"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""OrgId"" TEXT NOT NULL,
                    ""PresetCode"" TEXT NOT NULL DEFAULT '',
                    ""PresetName"" TEXT NOT NULL DEFAULT '',
                    ""VATType"" TEXT NOT NULL DEFAULT '1VAT',
                    ""FormNo"" TEXT NOT NULL DEFAULT '01GTKT0/001',
                    ""SignPattern"" TEXT NOT NULL DEFAULT 'IB/26E',
                    ""LayoutDescription"" TEXT NULL,
                    ""PreviewHtml"" TEXT NOT NULL DEFAULT '',
                    ""IsDefault"" TEXT NOT NULL DEFAULT '0',
                    ""FlagActive"" TEXT NOT NULL DEFAULT '1',
                    ""LogLUDTimeUTC"" TEXT NULL,
                    ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvoiceTemplatePresets_OrgId_PresetCode"" ON ""InvoiceTemplatePresets"" (""OrgId"", ""PresetCode"");"
            };
            foreach (var sql in statements)
                await db.Database.ExecuteSqlRawAsync(sql);
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ministamp.""SysMediaFiles"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""OrgId"" uuid NOT NULL,
                    ""FileCode"" text NOT NULL DEFAULT '',
                    ""FileName"" text NOT NULL DEFAULT '',
                    ""Folder"" text NOT NULL DEFAULT '/StampTemplates',
                    ""MimeType"" text NOT NULL DEFAULT 'image/png',
                    ""SizeBytes"" bigint NOT NULL DEFAULT 0,
                    ""Url"" text NOT NULL DEFAULT '',
                    ""ThumbUrl"" text NULL,
                    ""StorageType"" text NOT NULL DEFAULT 'LOCAL',
                    ""UploadedBy"" text NULL,
                    ""CreatedDTimeUTC"" text NULL,
                    ""FlagActive"" text NOT NULL DEFAULT '1',
                    ""Remark"" text NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_SysMediaFiles_OrgId_FileCode"" ON ministamp.""SysMediaFiles"" (""OrgId"", ""FileCode"");",

                @"CREATE TABLE IF NOT EXISTS ministamp.""SysEmailLogs"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""OrgId"" uuid NOT NULL,
                    ""TemplateCode"" text NOT NULL DEFAULT 'SEND_MAIL_INVOICE',
                    ""MST"" text NULL,
                    ""RecipientEmail"" text NOT NULL DEFAULT '',
                    ""RecipientName"" text NULL,
                    ""Subject"" text NOT NULL DEFAULT '',
                    ""BodyHtml"" text NOT NULL DEFAULT '',
                    ""RefNo"" text NULL,
                    ""Status"" text NOT NULL DEFAULT 'SENT',
                    ""SentBy"" text NULL,
                    ""SentDTimeUTC"" text NULL
                );",

                @"CREATE TABLE IF NOT EXISTS ministamp.""InvoiceTemplatePresets"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""OrgId"" uuid NOT NULL,
                    ""PresetCode"" text NOT NULL DEFAULT '',
                    ""PresetName"" text NOT NULL DEFAULT '',
                    ""VATType"" text NOT NULL DEFAULT '1VAT',
                    ""FormNo"" text NOT NULL DEFAULT '01GTKT0/001',
                    ""SignPattern"" text NOT NULL DEFAULT 'IB/26E',
                    ""LayoutDescription"" text NULL,
                    ""PreviewHtml"" text NOT NULL DEFAULT '',
                    ""IsDefault"" text NOT NULL DEFAULT '0',
                    ""FlagActive"" text NOT NULL DEFAULT '1',
                    ""LogLUDTimeUTC"" text NULL,
                    ""LogLUBy"" text NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvoiceTemplatePresets_OrgId_PresetCode"" ON ministamp.""InvoiceTemplatePresets"" (""OrgId"", ""PresetCode"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W13 DDL: " + ex.Message); }
        }
    }
}
