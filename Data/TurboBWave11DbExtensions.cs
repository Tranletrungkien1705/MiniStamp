using System.Data;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<RptSvSysObject> RptSvSysObjects => Set<RptSvSysObject>();
    public DbSet<RptSvSysGroup> RptSvSysGroups => Set<RptSvSysGroup>();
    public DbSet<RptSvSysUserInGroup> RptSvSysUserInGroups => Set<RptSvSysUserInGroup>();
    public DbSet<RptSvSysAccess> RptSvSysAccesses => Set<RptSvSysAccess>();
    public DbSet<RptSvSysObjectFunction> RptSvSysObjectFunctions => Set<RptSvSysObjectFunction>();
    public DbSet<RptSvSysUser> RptSvSysUsers => Set<RptSvSysUser>();
    public DbSet<OSInvoiceInvoiceTemp> OSInvoiceInvoiceTemps => Set<OSInvoiceInvoiceTemp>();
    public DbSet<OSInvoiceInvoiceTempDtl> OSInvoiceInvoiceTempDtls => Set<OSInvoiceInvoiceTempDtl>();

    private void OnModelCreatingTurboBWave11(ModelBuilder b)
    {
        b.Entity<RptSvSysObject>(e =>
        {
            e.ToTable("RptSvSysObjects");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ObjectCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysGroup>(e =>
        {
            e.ToTable("RptSvSysGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysUserInGroup>(e =>
        {
            e.ToTable("RptSvSysUserInGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysAccess>(e =>
        {
            e.ToTable("RptSvSysAccesses");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysObjectFunction>(e =>
        {
            e.ToTable("RptSvSysObjectFunctions");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MenuCode, x.FuncCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvSysUser>(e =>
        {
            e.ToTable("RptSvSysUsers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.DLCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSInvoiceInvoiceTemp>(e =>
        {
            e.ToTable("OSInvoiceInvoiceTemps");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OS_DMS_RefID });
            e.HasIndex(x => new { x.OrgId, x.SignStatus });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSInvoiceInvoiceTempDtl>(e =>
        {
            e.ToTable("OSInvoiceInvoiceTempDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode, x.Idx }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBWave11Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""RptSvSysObjects"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ObjectCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""ObjectName"" TEXT NOT NULL DEFAULT '', ""ServiceCode"" TEXT NULL,
                    ""ObjectType"" TEXT NOT NULL DEFAULT 'MENU', ""FlagExecModal"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysObjects_TenantOrgId_ObjectCode"" ON ""RptSvSysObjects"" (""TenantOrgId"", ""ObjectCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvSysGroups"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GroupCode"" TEXT NOT NULL DEFAULT '', ""GroupName"" TEXT NOT NULL DEFAULT '',
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysGroups_TenantOrgId_GroupCode"" ON ""RptSvSysGroups"" (""TenantOrgId"", ""GroupCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvSysUserInGroups"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GroupCode"" TEXT NOT NULL DEFAULT '', ""UserCode"" TEXT NOT NULL DEFAULT '',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""su_UserCode"" TEXT NULL, ""su_UserName"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysUserInGroups_TenantOrgId_GroupCode_UserCode"" ON ""RptSvSysUserInGroups"" (""TenantOrgId"", ""GroupCode"", ""UserCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvSysAccesses"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GroupCode"" TEXT NOT NULL DEFAULT '', ""ObjectCode"" TEXT NOT NULL DEFAULT '',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""so_ObjectCode"" TEXT NULL, ""so_ObjectName"" TEXT NULL, ""so_ServiceCode"" TEXT NULL,
                    ""so_ObjectType"" TEXT NULL, ""so_FlagExecModal"" TEXT NULL, ""so_FlagActive"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysAccesses_TenantOrgId_GroupCode_ObjectCode"" ON ""RptSvSysAccesses"" (""TenantOrgId"", ""GroupCode"", ""ObjectCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvSysObjectFunctions"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""MenuCode"" TEXT NOT NULL DEFAULT '', ""FuncCode"" TEXT NOT NULL DEFAULT '',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysObjectFunctions_TenantOrgId_MenuCode_FuncCode"" ON ""RptSvSysObjectFunctions"" (""TenantOrgId"", ""MenuCode"", ""FuncCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvSysUsers"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""UserCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""DLCode"" TEXT NULL,
                    ""UserName"" TEXT NOT NULL DEFAULT '', ""UserPassword"" TEXT NULL, ""PhoneNo"" TEXT NULL,
                    ""UserID"" TEXT NULL, ""md_DLBUCode"" TEXT NULL, ""md_DLBUPattern"" TEXT NULL,
                    ""FlagSysAdmin"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvSysUsers_TenantOrgId_UserCode"" ON ""RptSvSysUsers"" (""TenantOrgId"", ""UserCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_RptSvSysUsers_TenantOrgId_DLCode"" ON ""RptSvSysUsers"" (""TenantOrgId"", ""DLCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSInvoiceInvoiceTemps"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceCode"" TEXT NOT NULL DEFAULT '', ""MST"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""RefNo"" TEXT NULL, ""FormNo"" TEXT NULL, ""Sign"" TEXT NULL, ""SourceInvoiceCode"" TEXT NULL,
                    ""InvoiceAdjType"" TEXT NULL, ""PaymentMethodCode"" TEXT NULL, ""InvoiceType2"" TEXT NULL,
                    ""InvoiceDateUTC"" TEXT NULL, ""CustomerNNTCode"" TEXT NULL, ""CustomerNNTName"" TEXT NULL,
                    ""CustomerNNTAddress"" TEXT NULL, ""CustomerNNTPhone"" TEXT NULL, ""CustomerNNTBankName"" TEXT NULL,
                    ""CustomerNNTEmail"" TEXT NULL, ""CustomerNNTAccNo"" TEXT NULL, ""CustomerNNTBuyerName"" TEXT NULL,
                    ""CustomerMST"" TEXT NULL, ""TInvoiceCode"" TEXT NULL, ""InvoiceNo"" TEXT NULL, ""EmailSend"" TEXT NULL,
                    ""InvoiceFileSpec"" TEXT NULL, ""InvoiceFilePath"" TEXT NULL, ""InvoicePDFFilePath"" TEXT NULL,
                    ""TotalValInvoice"" TEXT NOT NULL DEFAULT '0', ""TotalValVAT"" TEXT NOT NULL DEFAULT '0', ""TotalValPmt"" TEXT NOT NULL DEFAULT '0',
                    ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""InvoiceNoDTimeUTC"" TEXT NULL, ""InvoiceNoBy"" TEXT NULL,
                    ""SignDTimeUTC"" TEXT NULL, ""SignBy"" TEXT NULL, ""ApprDTimeUTC"" TEXT NULL, ""ApprBy"" TEXT NULL,
                    ""CancelDTimeUTC"" TEXT NULL, ""CancelBy"" TEXT NULL, ""SendEmailDTimeUTC"" TEXT NULL, ""SendEmailBy"" TEXT NULL,
                    ""IssuedDTimeUTC"" TEXT NULL, ""IssuedBy"" TEXT NULL, ""AttachedDelFilePath"" TEXT NULL, ""DeleteReason"" TEXT NULL,
                    ""DeleteDTimeUTC"" TEXT NULL, ""DeleteBy"" TEXT NULL, ""ChangeDTimeUTC"" TEXT NULL, ""ChangeBy"" TEXT NULL,
                    ""InvoiceVerifyCQTCode"" TEXT NULL, ""CurrencyCode"" TEXT NULL, ""CurrencyRate"" TEXT NOT NULL DEFAULT '1',
                    ""ValGoodsNotTaxable"" TEXT NOT NULL DEFAULT '0', ""ValGoodsNotChargeTax"" TEXT NOT NULL DEFAULT '0',
                    ""ValGoodsVAT5"" TEXT NOT NULL DEFAULT '0', ""ValVAT5"" TEXT NOT NULL DEFAULT '0',
                    ""ValGoodsVAT10"" TEXT NOT NULL DEFAULT '0', ""ValVAT10"" TEXT NOT NULL DEFAULT '0',
                    ""NNTFullName"" TEXT NULL, ""NNTFullAdress"" TEXT NULL, ""NNTPhone"" TEXT NULL, ""NNTFax"" TEXT NULL,
                    ""NNTEmail"" TEXT NULL, ""NNTWebsite"" TEXT NULL, ""NNTAccNo"" TEXT NULL, ""NNTBankName"" TEXT NULL,
                    ""LUDTimeUTC"" TEXT NULL, ""LUBy"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""InvoiceCF1"" TEXT NULL, ""InvoiceCF2"" TEXT NULL, ""InvoiceCF3"" TEXT NULL, ""InvoiceCF4"" TEXT NULL, ""InvoiceCF5"" TEXT NULL,
                    ""InvoiceCF6"" TEXT NULL, ""InvoiceCF7"" TEXT NULL, ""InvoiceCF8"" TEXT NULL, ""InvoiceCF9"" TEXT NULL, ""InvoiceCF10"" TEXT NULL,
                    ""InvoiceStatus"" TEXT NULL, ""FlagChange"" TEXT NULL, ""FlagPushOutSite"" TEXT NULL, ""FlagDeleteOutSite"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL, ""OS_DMS_RefNo"" TEXT NULL, ""OS_DMS_RefID"" TEXT NULL,
                    ""SignStatus"" TEXT NULL, ""mpm_PaymentMethodCode"" TEXT NULL, ""mpm_PaymentMethodName"" TEXT NULL,
                    ""NNTContactName"" TEXT NULL, ""NNTProvinceCode"" TEXT NULL, ""NNTProvinceName"" TEXT NULL,
                    ""DetailErr"" TEXT NULL, ""FileBase64Pdf"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSInvoiceInvoiceTemps_TenantOrgId_InvoiceCode"" ON ""OSInvoiceInvoiceTemps"" (""TenantOrgId"", ""InvoiceCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_OSInvoiceInvoiceTemps_TenantOrgId_OS_DMS_RefID"" ON ""OSInvoiceInvoiceTemps"" (""TenantOrgId"", ""OS_DMS_RefID"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_OSInvoiceInvoiceTemps_TenantOrgId_SignStatus"" ON ""OSInvoiceInvoiceTemps"" (""TenantOrgId"", ""SignStatus"");",

                @"CREATE TABLE IF NOT EXISTS ""OSInvoiceInvoiceTempDtls"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceCode"" TEXT NOT NULL DEFAULT '', ""Idx"" INTEGER NOT NULL DEFAULT 1,
                    ""NetworkID"" TEXT NULL, ""SpecCode"" TEXT NULL, ""SpecName"" TEXT NULL,
                    ""ProductID"" TEXT NULL, ""ProductName"" TEXT NULL, ""VATRateCode"" TEXT NULL,
                    ""VATRate"" TEXT NOT NULL DEFAULT '0', ""UnitCode"" TEXT NULL, ""UnitName"" TEXT NULL,
                    ""UnitPrice"" TEXT NOT NULL DEFAULT '0', ""Qty"" TEXT NOT NULL DEFAULT '0',
                    ""ValInvoice"" TEXT NOT NULL DEFAULT '0', ""ValTax"" TEXT NOT NULL DEFAULT '0',
                    ""InventoryCode"" TEXT NULL, ""DiscountRate"" TEXT NOT NULL DEFAULT '0', ""ValDiscount"" TEXT NOT NULL DEFAULT '0',
                    ""InvoiceDtlStatus"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""InvoiceDCF1"" TEXT NULL, ""InvoiceDCF2"" TEXT NULL, ""InvoiceDCF3"" TEXT NULL, ""InvoiceDCF4"" TEXT NULL, ""InvoiceDCF5"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSInvoiceInvoiceTempDtls_TenantOrgId_InvoiceCode_Idx"" ON ""OSInvoiceInvoiceTempDtls"" (""TenantOrgId"", ""InvoiceCode"", ""Idx"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W11 DDL: " + ex.Message); }

            // Bẫy #28: idempotent ADD COLUMN cho bảng SysUsers đã tồn tại
            await AddSqliteMissingColumnsAsync(db, "SysUsers", new[]
            {
                ("CustomerCodeSys", "TEXT NULL"),
                ("CustomerCode", "TEXT NULL"),
                ("CustomerName", "TEXT NULL"),
                ("Avatar", "TEXT NULL"),
                ("ACAvatar", "TEXT NULL")
            });
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "ALTER TABLE ministamp.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"CustomerCodeSys\" text NULL",
                "ALTER TABLE ministamp.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"CustomerCode\" text NULL",
                "ALTER TABLE ministamp.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"CustomerName\" text NULL",
                "ALTER TABLE ministamp.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"Avatar\" text NULL",
                "ALTER TABLE ministamp.\"SysUsers\" ADD COLUMN IF NOT EXISTS \"ACAvatar\" text NULL",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysObjects\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ObjectCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"ObjectName\" text NOT NULL DEFAULT '', \"ServiceCode\" text NULL, \"ObjectType\" text NOT NULL DEFAULT 'MENU', \"FlagExecModal\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysObjects_TenantOrgId_ObjectCode\" ON ministamp.\"RptSvSysObjects\" (\"TenantOrgId\", \"ObjectCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysGroups\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GroupCode\" text NOT NULL DEFAULT '', \"GroupName\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysGroups_TenantOrgId_GroupCode\" ON ministamp.\"RptSvSysGroups\" (\"TenantOrgId\", \"GroupCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysUserInGroups\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GroupCode\" text NOT NULL DEFAULT '', \"UserCode\" text NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"su_UserCode\" text NULL, \"su_UserName\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysUserInGroups_TenantOrgId_GroupCode_UserCode\" ON ministamp.\"RptSvSysUserInGroups\" (\"TenantOrgId\", \"GroupCode\", \"UserCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysAccesses\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GroupCode\" text NOT NULL DEFAULT '', \"ObjectCode\" text NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"so_ObjectCode\" text NULL, \"so_ObjectName\" text NULL, \"so_ServiceCode\" text NULL, \"so_ObjectType\" text NULL, \"so_FlagExecModal\" text NULL, \"so_FlagActive\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysAccesses_TenantOrgId_GroupCode_ObjectCode\" ON ministamp.\"RptSvSysAccesses\" (\"TenantOrgId\", \"GroupCode\", \"ObjectCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysObjectFunctions\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"MenuCode\" text NOT NULL DEFAULT '', \"FuncCode\" text NOT NULL DEFAULT '', \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysObjectFunctions_TenantOrgId_MenuCode_FuncCode\" ON ministamp.\"RptSvSysObjectFunctions\" (\"TenantOrgId\", \"MenuCode\", \"FuncCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvSysUsers\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"UserCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"DLCode\" text NULL, \"UserName\" text NOT NULL DEFAULT '', \"UserPassword\" text NULL, \"PhoneNo\" text NULL, \"UserID\" text NULL, \"md_DLBUCode\" text NULL, \"md_DLBUPattern\" text NULL, \"FlagSysAdmin\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvSysUsers_TenantOrgId_UserCode\" ON ministamp.\"RptSvSysUsers\" (\"TenantOrgId\", \"UserCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_RptSvSysUsers_TenantOrgId_DLCode\" ON ministamp.\"RptSvSysUsers\" (\"TenantOrgId\", \"DLCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSInvoiceInvoiceTemps\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvoiceCode\" text NOT NULL DEFAULT '', \"MST\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"RefNo\" text NULL, \"FormNo\" text NULL, \"Sign\" text NULL, \"SourceInvoiceCode\" text NULL, \"InvoiceAdjType\" text NULL, \"PaymentMethodCode\" text NULL, \"InvoiceType2\" text NULL, \"InvoiceDateUTC\" text NULL, \"CustomerNNTCode\" text NULL, \"CustomerNNTName\" text NULL, \"CustomerNNTAddress\" text NULL, \"CustomerNNTPhone\" text NULL, \"CustomerNNTBankName\" text NULL, \"CustomerNNTEmail\" text NULL, \"CustomerNNTAccNo\" text NULL, \"CustomerNNTBuyerName\" text NULL, \"CustomerMST\" text NULL, \"TInvoiceCode\" text NULL, \"InvoiceNo\" text NULL, \"EmailSend\" text NULL, \"InvoiceFileSpec\" text NULL, \"InvoiceFilePath\" text NULL, \"InvoicePDFFilePath\" text NULL, \"TotalValInvoice\" numeric NOT NULL DEFAULT 0, \"TotalValVAT\" numeric NOT NULL DEFAULT 0, \"TotalValPmt\" numeric NOT NULL DEFAULT 0, \"CreateDTimeUTC\" text NULL, \"CreateBy\" text NULL, \"InvoiceNoDTimeUTC\" text NULL, \"InvoiceNoBy\" text NULL, \"SignDTimeUTC\" text NULL, \"SignBy\" text NULL, \"ApprDTimeUTC\" text NULL, \"ApprBy\" text NULL, \"CancelDTimeUTC\" text NULL, \"CancelBy\" text NULL, \"SendEmailDTimeUTC\" text NULL, \"SendEmailBy\" text NULL, \"IssuedDTimeUTC\" text NULL, \"IssuedBy\" text NULL, \"AttachedDelFilePath\" text NULL, \"DeleteReason\" text NULL, \"DeleteDTimeUTC\" text NULL, \"DeleteBy\" text NULL, \"ChangeDTimeUTC\" text NULL, \"ChangeBy\" text NULL, \"InvoiceVerifyCQTCode\" text NULL, \"CurrencyCode\" text NULL, \"CurrencyRate\" numeric NOT NULL DEFAULT 1, \"ValGoodsNotTaxable\" numeric NOT NULL DEFAULT 0, \"ValGoodsNotChargeTax\" numeric NOT NULL DEFAULT 0, \"ValGoodsVAT5\" numeric NOT NULL DEFAULT 0, \"ValVAT5\" numeric NOT NULL DEFAULT 0, \"ValGoodsVAT10\" numeric NOT NULL DEFAULT 0, \"ValVAT10\" numeric NOT NULL DEFAULT 0, \"NNTFullName\" text NULL, \"NNTFullAdress\" text NULL, \"NNTPhone\" text NULL, \"NNTFax\" text NULL, \"NNTEmail\" text NULL, \"NNTWebsite\" text NULL, \"NNTAccNo\" text NULL, \"NNTBankName\" text NULL, \"LUDTimeUTC\" text NULL, \"LUBy\" text NULL, \"Remark\" text NULL, \"InvoiceCF1\" text NULL, \"InvoiceCF2\" text NULL, \"InvoiceCF3\" text NULL, \"InvoiceCF4\" text NULL, \"InvoiceCF5\" text NULL, \"InvoiceCF6\" text NULL, \"InvoiceCF7\" text NULL, \"InvoiceCF8\" text NULL, \"InvoiceCF9\" text NULL, \"InvoiceCF10\" text NULL, \"InvoiceStatus\" text NULL, \"FlagChange\" text NULL, \"FlagPushOutSite\" text NULL, \"FlagDeleteOutSite\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"OS_DMS_RefNo\" text NULL, \"OS_DMS_RefID\" text NULL, \"SignStatus\" text NULL, \"mpm_PaymentMethodCode\" text NULL, \"mpm_PaymentMethodName\" text NULL, \"NNTContactName\" text NULL, \"NNTProvinceCode\" text NULL, \"NNTProvinceName\" text NULL, \"DetailErr\" text NULL, \"FileBase64Pdf\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSInvoiceInvoiceTemps_TenantOrgId_InvoiceCode\" ON ministamp.\"OSInvoiceInvoiceTemps\" (\"TenantOrgId\", \"InvoiceCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_OSInvoiceInvoiceTemps_TenantOrgId_OS_DMS_RefID\" ON ministamp.\"OSInvoiceInvoiceTemps\" (\"TenantOrgId\", \"OS_DMS_RefID\")",
                "CREATE INDEX IF NOT EXISTS \"IX_OSInvoiceInvoiceTemps_TenantOrgId_SignStatus\" ON ministamp.\"OSInvoiceInvoiceTemps\" (\"TenantOrgId\", \"SignStatus\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSInvoiceInvoiceTempDtls\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvoiceCode\" text NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 1, \"NetworkID\" text NULL, \"SpecCode\" text NULL, \"SpecName\" text NULL, \"ProductID\" text NULL, \"ProductName\" text NULL, \"VATRateCode\" text NULL, \"VATRate\" numeric NOT NULL DEFAULT 0, \"UnitCode\" text NULL, \"UnitName\" text NULL, \"UnitPrice\" numeric NOT NULL DEFAULT 0, \"Qty\" numeric NOT NULL DEFAULT 0, \"ValInvoice\" numeric NOT NULL DEFAULT 0, \"ValTax\" numeric NOT NULL DEFAULT 0, \"InventoryCode\" text NULL, \"DiscountRate\" numeric NOT NULL DEFAULT 0, \"ValDiscount\" numeric NOT NULL DEFAULT 0, \"InvoiceDtlStatus\" text NULL, \"Remark\" text NULL, \"InvoiceDCF1\" text NULL, \"InvoiceDCF2\" text NULL, \"InvoiceDCF3\" text NULL, \"InvoiceDCF4\" text NULL, \"InvoiceDCF5\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSInvoiceInvoiceTempDtls_TenantOrgId_InvoiceCode_Idx\" ON ministamp.\"OSInvoiceInvoiceTempDtls\" (\"TenantOrgId\", \"InvoiceCode\", \"Idx\")"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W11 DDL: " + ex.Message); }
        }
    }

    private static async Task AddSqliteMissingColumnsAsync(AppDbContext db, string table, IEnumerable<(string Col, string Def)> cols)
    {
        if (string.IsNullOrWhiteSpace(table) || !System.Text.RegularExpressions.Regex.IsMatch(table, "^[A-Za-z0-9_]+$"))
            throw new ArgumentException("Invalid SQLite table identifier.", nameof(table));
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        await using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = string.Concat("PRAGMA table_info(\"", table, "\");");
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) existing.Add(r.GetString(1));
        }
        foreach (var (col, def) in cols)
        {
            if (existing.Contains(col)) continue;
            if (string.IsNullOrWhiteSpace(col) || !System.Text.RegularExpressions.Regex.IsMatch(col, "^[A-Za-z0-9_]+$"))
                throw new ArgumentException("Invalid SQLite column identifier.", nameof(cols));
            if (string.IsNullOrWhiteSpace(def) || def.Contains(';') || def.Contains("--") || def.Contains("/*"))
                throw new ArgumentException("Invalid SQLite column definition.", nameof(cols));
            var alterSql = string.Concat("ALTER TABLE \"", table, "\" ADD COLUMN \"", col, "\" ", def, ";");
            try { await db.Database.ExecuteSqlRawAsync(alterSql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W11 AlterCol: " + ex.Message); }
        }
    }
}

public static class TurboBWave11Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // 1. RptSvSysObjects (MENU + BUTTON + FUNC)
        if (!await db.RptSvSysObjects.AnyAsync())
        {
            db.RptSvSysObjects.AddRange(
                new RptSvSysObject { ObjectCode = "MNU_RPTSV_DASHBOARD", NetworkID = "NET001", ObjectName = "Trang chủ ReportServer", ServiceCode = "RPTSV", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "MNU_RPTSV_SYS_USER", NetworkID = "NET001", ObjectName = "Quản lý tài khoản ReportServer", ServiceCode = "RPTSV", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "MNU_RPTSV_SYS_GROUP", NetworkID = "NET001", ObjectName = "Quản lý nhóm người dùng ReportServer", ServiceCode = "RPTSV", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "MNU_RPTSV_SYS_ACCESS", NetworkID = "NET001", ObjectName = "Phân quyền menu/chức năng ReportServer", ServiceCode = "RPTSV", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "BTN_QL_ND_TAO", NetworkID = "NET001", ObjectName = "Nút Tạo tài khoản ReportServer", ServiceCode = "RPTSV", ObjectType = "BUTTON", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "BTN_QL_NHOM_ND_TAO", NetworkID = "NET001", ObjectName = "Nút Tạo nhóm ReportServer", ServiceCode = "RPTSV", ObjectType = "BUTTON", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "BTN_GAN_NGUOI_DUNG_VAO_NHOM_GAN", NetworkID = "NET001", ObjectName = "Nút Gán người dùng vào nhóm", ServiceCode = "RPTSV", ObjectType = "FUNC", FlagExecModal = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObject { ObjectCode = "BTN_QL_ND_TDMK", NetworkID = "NET001", ObjectName = "Chức năng Đổi mật khẩu ReportServer", ServiceCode = "RPTSV", ObjectType = "FUNC", FlagExecModal = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. RptSvSysGroups
        if (!await db.RptSvSysGroups.AnyAsync())
        {
            db.RptSvSysGroups.AddRange(
                new RptSvSysGroup { GroupCode = "RPTSV_ADMIN", GroupName = "Quản trị viên ReportServer", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysGroup { GroupCode = "RPTSV_DEALER", GroupName = "Nhóm đại lý ReportServer", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysGroup { GroupCode = "RPTSV_AUDIT", GroupName = "Nhóm kiểm tra báo cáo", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 3. RptSvSysUsers
        if (!await db.RptSvSysUsers.AnyAsync())
        {
            var seedUserHash = VinaCore.Core.Security.VinaPasswordHash.HashPassword(
                Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)));
            db.RptSvSysUsers.AddRange(
                new RptSvSysUser { UserCode = "rptsv.admin@vinacore.vn", NetworkID = "NET001", DLCode = "DL-VN-01", UserName = "Quản trị ReportServer", UserPassword = seedUserHash, PhoneNo = "0901000111", UserID = "UID_RPTSV_01", md_DLBUCode = "BU01", md_DLBUPattern = "01GTKT", FlagSysAdmin = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysUser { UserCode = "dealer01@vinacore.vn", NetworkID = "NET001", DLCode = "DL001", UserName = "Đại lý miền Bắc", UserPassword = seedUserHash, PhoneNo = "0902000222", UserID = "UID_RPTSV_02", md_DLBUCode = "DL001_BU", md_DLBUPattern = "02GTTT", FlagSysAdmin = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 4. RptSvSysUserInGroups & RptSvSysAccesses & RptSvSysObjectFunctions
        if (!await db.RptSvSysUserInGroups.AnyAsync())
        {
            db.RptSvSysUserInGroups.AddRange(
                new RptSvSysUserInGroup { GroupCode = "RPTSV_ADMIN", UserCode = "rptsv.admin@vinacore.vn", su_UserCode = "rptsv.admin@vinacore.vn", su_UserName = "Quản trị ReportServer", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysUserInGroup { GroupCode = "RPTSV_DEALER", UserCode = "dealer01@vinacore.vn", su_UserCode = "dealer01@vinacore.vn", su_UserName = "Đại lý miền Bắc", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvSysAccesses.AnyAsync())
        {
            db.RptSvSysAccesses.AddRange(
                new RptSvSysAccess { GroupCode = "RPTSV_ADMIN", ObjectCode = "MNU_RPTSV_DASHBOARD", so_ObjectCode = "MNU_RPTSV_DASHBOARD", so_ObjectName = "Trang chủ ReportServer", so_ServiceCode = "RPTSV", so_ObjectType = "MENU", so_FlagExecModal = "0", so_FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysAccess { GroupCode = "RPTSV_ADMIN", ObjectCode = "MNU_RPTSV_SYS_USER", so_ObjectCode = "MNU_RPTSV_SYS_USER", so_ObjectName = "Quản lý tài khoản ReportServer", so_ServiceCode = "RPTSV", so_ObjectType = "MENU", so_FlagExecModal = "0", so_FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysAccess { GroupCode = "RPTSV_ADMIN", ObjectCode = "MNU_RPTSV_SYS_GROUP", so_ObjectCode = "MNU_RPTSV_SYS_GROUP", so_ObjectName = "Quản lý nhóm người dùng ReportServer", so_ServiceCode = "RPTSV", so_ObjectType = "MENU", so_FlagExecModal = "0", so_FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvSysObjectFunctions.AnyAsync())
        {
            db.RptSvSysObjectFunctions.AddRange(
                new RptSvSysObjectFunction { MenuCode = "MNU_RPTSV_SYS_GROUP", FuncCode = "BTN_GAN_NGUOI_DUNG_VAO_NHOM_GAN", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvSysObjectFunction { MenuCode = "MNU_RPTSV_SYS_USER", FuncCode = "BTN_QL_ND_TDMK", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 5. OSInvoiceInvoiceTemps + Dtls (phục vụ DMS_Invoice)
        if (!await db.OSInvoiceInvoiceTemps.AnyAsync())
        {
            db.OSInvoiceInvoiceTemps.AddRange(
                new OSInvoiceInvoiceTemp
                {
                    InvoiceCode = "DMS-INV-001", MST = "0106881234", NetworkID = "NET001",
                    RefNo = "REF-DMS-001", FormNo = "01GTKT0/001", Sign = "IB/26E",
                    SourceInvoiceCode = "INVOICEROOT", PaymentMethodCode = "TM/CK", InvoiceType2 = "DMS",
                    InvoiceDateUTC = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    CustomerNNTCode = "KH001", CustomerNNTName = "Công ty CP Giải pháp DMS Việt",
                    CustomerMST = "0109876543", CustomerNNTBuyerName = "Nguyễn Văn An",
                    TInvoiceCode = "TINV_01GTKT", CurrencyCode = "VND", CurrencyRate = 1m,
                    TotalValInvoice = 1000000m, TotalValVAT = 100000m, TotalValPmt = 1100000m,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", InvoiceStatus = "PENDING",
                    OS_DMS_RefNo = "DMS-REF-2026-001", OS_DMS_RefID = "DMS_BATCH_01", SignStatus = "PENDING",
                    NNTFullName = "Công ty CP InBrand Demo", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OSInvoiceInvoiceTemp
                {
                    InvoiceCode = "DMS-INV-002", MST = "0106881234", NetworkID = "NET001",
                    RefNo = "REF-DMS-002", FormNo = "01GTKT0/001", Sign = "IB/26E",
                    SourceInvoiceCode = "INVOICEROOT", PaymentMethodCode = "TM/CK", InvoiceType2 = "DMS",
                    InvoiceDateUTC = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    CustomerNNTCode = "KH002", CustomerNNTName = "Công ty TNHH Thương mại B",
                    CustomerMST = "0312345678", CustomerNNTBuyerName = "Trần Thị Bình",
                    TInvoiceCode = "TINV_01GTKT", CurrencyCode = "VND", CurrencyRate = 1m,
                    TotalValInvoice = 500000m, TotalValVAT = 50000m, TotalValPmt = 550000m,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", InvoiceStatus = "ISSUED", InvoiceNo = "0000091",
                    OS_DMS_RefNo = "DMS-REF-2026-002", OS_DMS_RefID = "DMS_BATCH_01", SignStatus = "SUCCESS",
                    SignDTimeUTC = nowUtc, SignBy = "seed", IssuedDTimeUTC = nowUtc, IssuedBy = "seed",
                    NNTFullName = "Công ty CP InBrand Demo", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            db.OSInvoiceInvoiceTempDtls.AddRange(
                new OSInvoiceInvoiceTempDtl
                {
                    InvoiceCode = "DMS-INV-001", Idx = 1, NetworkID = "NET001", SpecCode = "SP001",
                    SpecName = "Phân bón NPK Lâm Thao 20kg", VATRateCode = "VAT10", VATRate = 10m,
                    UnitCode = "BAO", UnitName = "Bao", UnitPrice = 200000m, Qty = 5m,
                    ValInvoice = 1000000m, ValTax = 100000m, InvoiceDtlStatus = "ACTIVE",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OSInvoiceInvoiceTempDtl
                {
                    InvoiceCode = "DMS-INV-002", Idx = 1, NetworkID = "NET001", SpecCode = "SP001",
                    SpecName = "Phân bón NPK Lâm Thao 20kg", VATRateCode = "VAT10", VATRate = 10m,
                    UnitCode = "BAO", UnitName = "Bao", UnitPrice = 250000m, Qty = 2m,
                    ValInvoice = 500000m, ValTax = 50000m, InvoiceDtlStatus = "ISSUED",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }
    }
}
