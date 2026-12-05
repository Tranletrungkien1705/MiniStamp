using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<OSPrdCenterMstBrand> OSPrdCenterMstBrands => Set<OSPrdCenterMstBrand>();
    public DbSet<OSPrdCenterMstModel> OSPrdCenterMstModels => Set<OSPrdCenterMstModel>();
    public DbSet<OSPrdCenterMstCurrencyEx> OSPrdCenterMstCurrencyExs => Set<OSPrdCenterMstCurrencyEx>();
    public DbSet<OSPrdCenterMstSpecPrice> OSPrdCenterMstSpecPrices => Set<OSPrdCenterMstSpecPrice>();
    public DbSet<OSPrdCenterMstSpecType1> OSPrdCenterMstSpecType1s => Set<OSPrdCenterMstSpecType1>();
    public DbSet<OSPrdCenterMstSpecType2> OSPrdCenterMstSpecType2s => Set<OSPrdCenterMstSpecType2>();
    public DbSet<OSPrdCenterMstSpecUnit> OSPrdCenterMstSpecUnits => Set<OSPrdCenterMstSpecUnit>();
    public DbSet<RptSvNDNotify> RptSvNDNotifies => Set<RptSvNDNotify>();
    public DbSet<RptSvNDPlcExchangePolicy> RptSvNDPlcExchangePolicies => Set<RptSvNDPlcExchangePolicy>();
    public DbSet<RptSvNDPlcExchangePolicyDtl> RptSvNDPlcExchangePolicyDtls => Set<RptSvNDPlcExchangePolicyDtl>();
    public DbSet<SysModule> SysModules => Set<SysModule>();
    public DbSet<ViewGroupView> ViewGroupViews => Set<ViewGroupView>();
    public DbSet<ViewColumnView> ViewColumnViews => Set<ViewColumnView>();
    public DbSet<ViewColumnInGroup> ViewColumnInGroups => Set<ViewColumnInGroup>();
    public DbSet<InvoiceSseLog> InvoiceSseLogs => Set<InvoiceSseLog>();

    private void OnModelCreatingTurboBWave9(ModelBuilder b)
    {
        b.Entity<OSPrdCenterMstBrand>(e =>
        {
            e.ToTable("OSPrdCenterMstBrands");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.BrandCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstModel>(e =>
        {
            e.ToTable("OSPrdCenterMstModels");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ModelCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.BrandCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstCurrencyEx>(e =>
        {
            e.ToTable("OSPrdCenterMstCurrencyExs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CurrencyCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpecPrice>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecPrices");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SpecCode, x.UnitCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpecType1>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecType1s");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SpecType1 }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpecType2>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecType2s");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SpecType2 }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpecUnit>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecUnits");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SpecCode, x.UnitCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDNotify>(e =>
        {
            e.ToTable("RptSvNDNotifies");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.NotifyID }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDPlcExchangePolicy>(e =>
        {
            e.ToTable("RptSvNDPlcExchangePolicies");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PolicyNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDPlcExchangePolicyDtl>(e =>
        {
            e.ToTable("RptSvNDPlcExchangePolicyDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PolicyNo, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysModule>(e =>
        {
            e.ToTable("SysModules");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ModuleCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SolutionCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewGroupView>(e =>
        {
            e.ToTable("ViewGroupViews");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupViewCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewColumnView>(e =>
        {
            e.ToTable("ViewColumnViews");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ColumnViewCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ViewColumnInGroup>(e =>
        {
            e.ToTable("ViewColumnInGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupViewCode, x.ColumnViewCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceSseLog>(e =>
        {
            e.ToTable("InvoiceSseLogs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Migration idempotent cho Turbo-B Wave 9 (SQLite + PostgreSQL — đủ 100% cột & index).
/// </summary>
public static class TurboBWave9Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstBrands"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""BrandCode"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""BrandName"" TEXT NOT NULL DEFAULT '',
                    ""NetworkBrandCode"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstBrands_TenantOrgId_BrandCode"" ON ""OSPrdCenterMstBrands"" (""TenantOrgId"", ""BrandCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstModels"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""ModelCode"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""ModelName"" TEXT NOT NULL DEFAULT '',
                    ""OrgModelCode"" TEXT NULL, ""BrandCode"" TEXT NULL,
                    ""NetworkModelCode"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""mb_BrandCode"" TEXT NULL, ""mb_BrandName"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstModels_TenantOrgId_ModelCode"" ON ""OSPrdCenterMstModels"" (""TenantOrgId"", ""ModelCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstModels_TenantOrgId_BrandCode"" ON ""OSPrdCenterMstModels"" (""TenantOrgId"", ""BrandCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstCurrencyExs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""CurrencyCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""CurrencyName"" TEXT NOT NULL DEFAULT '', ""BaseCurrencyCode"" TEXT NULL,
                    ""BuyRate"" TEXT NOT NULL DEFAULT '1', ""SellRate"" TEXT NOT NULL DEFAULT '1',
                    ""UpdatedTime"" TEXT NULL, ""InterEx"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstCurrencyExs_TenantOrgId_CurrencyCode"" ON ""OSPrdCenterMstCurrencyExs"" (""TenantOrgId"", ""CurrencyCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstSpecPrices"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""SpecCode"" TEXT NOT NULL DEFAULT '',
                    ""UnitCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""BuyPrice"" TEXT NOT NULL DEFAULT '0', ""SellPrice"" TEXT NOT NULL DEFAULT '0',
                    ""CurrencyCode"" TEXT NULL, ""DiscountVND"" TEXT NOT NULL DEFAULT '0',
                    ""VATRateCode"" TEXT NULL, ""EffectDTimeStart"" TEXT NULL, ""EffectDTimeEnd"" TEXT NULL,
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstSpecPrices_TenantOrgId_SpecCode_UnitCode"" ON ""OSPrdCenterMstSpecPrices"" (""TenantOrgId"", ""SpecCode"", ""UnitCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstSpecType1s"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""SpecType1"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""SpecType1Name"" TEXT NOT NULL DEFAULT '',
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstSpecType1s_TenantOrgId_SpecType1"" ON ""OSPrdCenterMstSpecType1s"" (""TenantOrgId"", ""SpecType1"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstSpecType2s"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""SpecType2"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""SpecType2Name"" TEXT NOT NULL DEFAULT '',
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstSpecType2s_TenantOrgId_SpecType2"" ON ""OSPrdCenterMstSpecType2s"" (""TenantOrgId"", ""SpecType2"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstSpecUnits"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""SpecCode"" TEXT NOT NULL DEFAULT '',
                    ""UnitCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""StandardUnitCode"" TEXT NULL, ""SpecUnitDesc"" TEXT NULL,
                    ""Qty"" TEXT NOT NULL DEFAULT '1', ""Length"" TEXT NOT NULL DEFAULT '0',
                    ""Width"" TEXT NOT NULL DEFAULT '0', ""Height"" TEXT NOT NULL DEFAULT '0',
                    ""Volume"" TEXT NOT NULL DEFAULT '0', ""Weight"" TEXT NOT NULL DEFAULT '0',
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstSpecUnits_TenantOrgId_SpecCode_UnitCode"" ON ""OSPrdCenterMstSpecUnits"" (""TenantOrgId"", ""SpecCode"", ""UnitCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDNotifies"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""NotifyID"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""OrgID"" TEXT NULL,
                    ""TopicID"" TEXT NULL, ""NotifyType"" TEXT NULL, ""NotifyChannelID"" TEXT NULL,
                    ""NotifyDTimeFrom"" TEXT NULL, ""NotifyDTimeTo"" TEXT NULL,
                    ""NotifyTitle"" TEXT NOT NULL DEFAULT '', ""NotifyContent"" TEXT NULL,
                    ""QtyNotiSent"" INTEGER NOT NULL DEFAULT 0, ""QtyUserRead"" INTEGER NOT NULL DEFAULT 0, ""QtyTotalRead"" INTEGER NOT NULL DEFAULT 0,
                    ""NotifyStatus"" TEXT NULL, ""NNTName"" TEXT NULL, ""LogoFilePath"" TEXT NULL, ""FirebaseTimeStamp"" TEXT NULL,
                    ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LUDTimeUTC"" TEXT NULL, ""LUBy"" TEXT NULL,
                    ""Remark"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDNotifies_TenantOrgId_NotifyID"" ON ""RptSvNDNotifies"" (""TenantOrgId"", ""NotifyID"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDPlcExchangePolicies"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""PolicyNo"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL,
                    ""EffDatePolicyFrom"" TEXT NULL, ""EffDatePolicyTo"" TEXT NULL, ""ExchangeGuide"" TEXT NULL,
                    ""MST"" TEXT NULL, ""NNTFullName"" TEXT NULL,
                    ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LUDTimeUTC"" TEXT NULL, ""LUBy"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""Remark"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDPlcExchangePolicies_TenantOrgId_PolicyNo"" ON ""RptSvNDPlcExchangePolicies"" (""TenantOrgId"", ""PolicyNo"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDPlcExchangePolicyDtls"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""PolicyNo"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL, ""ProductCode"" TEXT NOT NULL DEFAULT '',
                    ""OrgID_PD"" TEXT NULL, ""NetworkID"" TEXT NULL, ""ProductCodeUser"" TEXT NULL, ""ProductName"" TEXT NULL,
                    ""ValExchangePoint"" TEXT NOT NULL DEFAULT '0', ""QtyRemain"" TEXT NOT NULL DEFAULT '0',
                    ""ProductImagePath"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDPlcExchangePolicyDtls_TenantOrgId_PolicyNo_ProductCode"" ON ""RptSvNDPlcExchangePolicyDtls"" (""TenantOrgId"", ""PolicyNo"", ""ProductCode"");",

                @"CREATE TABLE IF NOT EXISTS ""SysModules"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ModuleCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""SolutionCode"" TEXT NULL,
                    ""ModuleName"" TEXT NOT NULL DEFAULT '', ""Description"" TEXT NULL,
                    ""QtyInvoice"" INTEGER NOT NULL DEFAULT 0, ""ValCapacity"" TEXT NOT NULL DEFAULT '0',
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""ss_SolutionCode"" TEXT NULL, ""ss_SolutionName"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_SysModules_TenantOrgId_ModuleCode"" ON ""SysModules"" (""TenantOrgId"", ""ModuleCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_SysModules_TenantOrgId_SolutionCode"" ON ""SysModules"" (""TenantOrgId"", ""SolutionCode"");",

                @"CREATE TABLE IF NOT EXISTS ""ViewGroupViews"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GroupViewCode"" TEXT NOT NULL DEFAULT '', ""GroupViewName"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"ALTER TABLE ""ViewGroupViews"" ADD COLUMN ""Remark"" TEXT NULL;",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ViewGroupViews_TenantOrgId_GroupViewCode"" ON ""ViewGroupViews"" (""TenantOrgId"", ""GroupViewCode"");",

                @"CREATE TABLE IF NOT EXISTS ""ViewColumnViews"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ColumnViewCode"" TEXT NOT NULL DEFAULT '', ""ColumnViewName"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"ALTER TABLE ""ViewColumnViews"" ADD COLUMN ""Remark"" TEXT NULL;",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ViewColumnViews_TenantOrgId_ColumnViewCode"" ON ""ViewColumnViews"" (""TenantOrgId"", ""ColumnViewCode"");",

                @"CREATE TABLE IF NOT EXISTS ""ViewColumnInGroups"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GroupViewCode"" TEXT NOT NULL DEFAULT '', ""ColumnViewCode"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""FlagActive"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""vgrv_GroupViewCode"" TEXT NULL, ""vgrv_GroupViewName"" TEXT NULL,
                    ""vclv_ColumnViewCode"" TEXT NULL, ""vclv_ColumnViewName"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ViewColumnInGroups_TenantOrgId_GroupViewCode_ColumnViewCode"" ON ""ViewColumnInGroups"" (""TenantOrgId"", ""GroupViewCode"", ""ColumnViewCode"");",

                @"CREATE TABLE IF NOT EXISTS ""InvoiceSseLogs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""MST"" TEXT NULL,
                    ""SignDate"" TEXT NOT NULL DEFAULT '', ""SerialNumberCA"" TEXT NULL, ""FlagPrint"" TEXT NULL,
                    ""XmlHash"" TEXT NULL, ""Status"" TEXT NOT NULL DEFAULT 'ISSUED',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE INDEX IF NOT EXISTS ""IX_InvoiceSseLogs_TenantOrgId_InvoiceCode"" ON ""InvoiceSseLogs"" (""TenantOrgId"", ""InvoiceCode"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstBrands\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"BrandCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"BrandName\" text NOT NULL DEFAULT '', \"NetworkBrandCode\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstBrands_TenantOrgId_BrandCode\" ON ministamp.\"OSPrdCenterMstBrands\" (\"TenantOrgId\", \"BrandCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstModels\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"ModelCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"ModelName\" text NOT NULL DEFAULT '', \"OrgModelCode\" text NULL, \"BrandCode\" text NULL, \"NetworkModelCode\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"mb_BrandCode\" text NULL, \"mb_BrandName\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstModels_TenantOrgId_ModelCode\" ON ministamp.\"OSPrdCenterMstModels\" (\"TenantOrgId\", \"ModelCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstModels_TenantOrgId_BrandCode\" ON ministamp.\"OSPrdCenterMstModels\" (\"TenantOrgId\", \"BrandCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstCurrencyExs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"CurrencyCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"CurrencyName\" text NOT NULL DEFAULT '', \"BaseCurrencyCode\" text NULL, \"BuyRate\" numeric NOT NULL DEFAULT 1, \"SellRate\" numeric NOT NULL DEFAULT 1, \"UpdatedTime\" text NULL, \"InterEx\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstCurrencyExs_TenantOrgId_CurrencyCode\" ON ministamp.\"OSPrdCenterMstCurrencyExs\" (\"TenantOrgId\", \"CurrencyCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstSpecPrices\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"SpecCode\" text NOT NULL DEFAULT '', \"UnitCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"BuyPrice\" numeric NOT NULL DEFAULT 0, \"SellPrice\" numeric NOT NULL DEFAULT 0, \"CurrencyCode\" text NULL, \"DiscountVND\" numeric NOT NULL DEFAULT 0, \"VATRateCode\" text NULL, \"EffectDTimeStart\" text NULL, \"EffectDTimeEnd\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstSpecPrices_TenantOrgId_SpecCode_UnitCode\" ON ministamp.\"OSPrdCenterMstSpecPrices\" (\"TenantOrgId\", \"SpecCode\", \"UnitCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstSpecType1s\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"SpecType1\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"SpecType1Name\" text NOT NULL DEFAULT '', \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstSpecType1s_TenantOrgId_SpecType1\" ON ministamp.\"OSPrdCenterMstSpecType1s\" (\"TenantOrgId\", \"SpecType1\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstSpecType2s\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"SpecType2\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"SpecType2Name\" text NOT NULL DEFAULT '', \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstSpecType2s_TenantOrgId_SpecType2\" ON ministamp.\"OSPrdCenterMstSpecType2s\" (\"TenantOrgId\", \"SpecType2\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstSpecUnits\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"SpecCode\" text NOT NULL DEFAULT '', \"UnitCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"StandardUnitCode\" text NULL, \"SpecUnitDesc\" text NULL, \"Qty\" numeric NOT NULL DEFAULT 1, \"Length\" numeric NOT NULL DEFAULT 0, \"Width\" numeric NOT NULL DEFAULT 0, \"Height\" numeric NOT NULL DEFAULT 0, \"Volume\" numeric NOT NULL DEFAULT 0, \"Weight\" numeric NOT NULL DEFAULT 0, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstSpecUnits_TenantOrgId_SpecCode_UnitCode\" ON ministamp.\"OSPrdCenterMstSpecUnits\" (\"TenantOrgId\", \"SpecCode\", \"UnitCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDNotifies\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"NotifyID\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"OrgID\" text NULL, \"TopicID\" text NULL, \"NotifyType\" text NULL, \"NotifyChannelID\" text NULL, \"NotifyDTimeFrom\" text NULL, \"NotifyDTimeTo\" text NULL, \"NotifyTitle\" text NOT NULL DEFAULT '', \"NotifyContent\" text NULL, \"QtyNotiSent\" integer NOT NULL DEFAULT 0, \"QtyUserRead\" integer NOT NULL DEFAULT 0, \"QtyTotalRead\" integer NOT NULL DEFAULT 0, \"NotifyStatus\" text NULL, \"NNTName\" text NULL, \"LogoFilePath\" text NULL, \"FirebaseTimeStamp\" text NULL, \"CreateDTimeUTC\" text NULL, \"CreateBy\" text NULL, \"LUDTimeUTC\" text NULL, \"LUBy\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDNotifies_TenantOrgId_NotifyID\" ON ministamp.\"RptSvNDNotifies\" (\"TenantOrgId\", \"NotifyID\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDPlcExchangePolicies\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"PolicyNo\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"NetworkID\" text NULL, \"EffDatePolicyFrom\" text NULL, \"EffDatePolicyTo\" text NULL, \"ExchangeGuide\" text NULL, \"MST\" text NULL, \"NNTFullName\" text NULL, \"CreateDTimeUTC\" text NULL, \"CreateBy\" text NULL, \"LUDTimeUTC\" text NULL, \"LUBy\" text NULL, \"FlagActive\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDPlcExchangePolicies_TenantOrgId_PolicyNo\" ON ministamp.\"RptSvNDPlcExchangePolicies\" (\"TenantOrgId\", \"PolicyNo\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDPlcExchangePolicyDtls\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"PolicyNo\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"ProductCode\" text NOT NULL DEFAULT '', \"OrgID_PD\" text NULL, \"NetworkID\" text NULL, \"ProductCodeUser\" text NULL, \"ProductName\" text NULL, \"ValExchangePoint\" numeric NOT NULL DEFAULT 0, \"QtyRemain\" numeric NOT NULL DEFAULT 0, \"ProductImagePath\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDPlcExchangePolicyDtls_TenantOrgId_PolicyNo_ProductCode\" ON ministamp.\"RptSvNDPlcExchangePolicyDtls\" (\"TenantOrgId\", \"PolicyNo\", \"ProductCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"SysModules\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ModuleCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"SolutionCode\" text NULL, \"ModuleName\" text NOT NULL DEFAULT '', \"Description\" text NULL, \"QtyInvoice\" integer NOT NULL DEFAULT 0, \"ValCapacity\" numeric NOT NULL DEFAULT 0, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"ss_SolutionCode\" text NULL, \"ss_SolutionName\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_SysModules_TenantOrgId_ModuleCode\" ON ministamp.\"SysModules\" (\"TenantOrgId\", \"ModuleCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_SysModules_TenantOrgId_SolutionCode\" ON ministamp.\"SysModules\" (\"TenantOrgId\", \"SolutionCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"ViewGroupViews\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GroupViewCode\" text NOT NULL DEFAULT '', \"GroupViewName\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "ALTER TABLE ministamp.\"ViewGroupViews\" ADD COLUMN IF NOT EXISTS \"Remark\" text NULL",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ViewGroupViews_TenantOrgId_GroupViewCode\" ON ministamp.\"ViewGroupViews\" (\"TenantOrgId\", \"GroupViewCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"ViewColumnViews\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ColumnViewCode\" text NOT NULL DEFAULT '', \"ColumnViewName\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "ALTER TABLE ministamp.\"ViewColumnViews\" ADD COLUMN IF NOT EXISTS \"Remark\" text NULL",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ViewColumnViews_TenantOrgId_ColumnViewCode\" ON ministamp.\"ViewColumnViews\" (\"TenantOrgId\", \"ColumnViewCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"ViewColumnInGroups\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GroupViewCode\" text NOT NULL DEFAULT '', \"ColumnViewCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"FlagActive\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"vgrv_GroupViewCode\" text NULL, \"vgrv_GroupViewName\" text NULL, \"vclv_ColumnViewCode\" text NULL, \"vclv_ColumnViewName\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ViewColumnInGroups_TenantOrgId_GroupViewCode_ColumnViewCode\" ON ministamp.\"ViewColumnInGroups\" (\"TenantOrgId\", \"GroupViewCode\", \"ColumnViewCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"InvoiceSseLogs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvoiceCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"MST\" text NULL, \"SignDate\" text NOT NULL DEFAULT '', \"SerialNumberCA\" text NULL, \"FlagPrint\" text NULL, \"XmlHash\" text NULL, \"Status\" text NOT NULL DEFAULT 'ISSUED', \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_InvoiceSseLogs_TenantOrgId_InvoiceCode\" ON ministamp.\"InvoiceSseLogs\" (\"TenantOrgId\", \"InvoiceCode\")"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
    }
}

public static class TurboBWave9Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        // 1. OSPrdCenterMstBrands
        if (!await db.OSPrdCenterMstBrands.AnyAsync())
        {
            db.OSPrdCenterMstBrands.AddRange(
                new OSPrdCenterMstBrand { OrgID = "ORG001", BrandCode = "BR.LAMTHAO", NetworkID = "NET001", BrandName = "Supe Lâm Thao", NetworkBrandCode = "NB-LAMTHAO", Remark = "Thương hiệu phân bón truyền thống", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstBrand { OrgID = "ORG001", BrandCode = "BR.LADOFOODS", NetworkID = "NET001", BrandName = "Vang Đà Lạt (Ladofoods)", NetworkBrandCode = "NB-LADOFOODS", Remark = "Thương hiệu rượu vang", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstBrand { OrgID = "ORG001", BrandCode = "BR.KAROFI", NetworkID = "NET001", BrandName = "Karofi Việt Nam", NetworkBrandCode = "NB-KAROFI", Remark = "Thiết bị lọc nước", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. OSPrdCenterMstModels
        if (!await db.OSPrdCenterMstModels.AnyAsync())
        {
            db.OSPrdCenterMstModels.AddRange(
                new OSPrdCenterMstModel { OrgID = "ORG001", ModelCode = "MDL-NPK20", NetworkID = "NET001", ModelName = "NPK Lâm Thao 16-16-8 (20kg)", OrgModelCode = "LT-NPK-20", BrandCode = "BR.LAMTHAO", NetworkModelCode = "NM-NPK20", Remark = "Bao 20kg", FlagActive = "1", mb_BrandCode = "BR.LAMTHAO", mb_BrandName = "Supe Lâm Thao", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstModel { OrgID = "ORG001", ModelCode = "MDL-KAQ95", NetworkID = "NET001", ModelName = "Máy lọc nước Karofi KAQ-U95", OrgModelCode = "KR-KAQ95", BrandCode = "BR.KAROFI", NetworkModelCode = "NM-KAQ95", Remark = "10 lõi lọc thông minh", FlagActive = "1", mb_BrandCode = "BR.KAROFI", mb_BrandName = "Karofi Việt Nam", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 3. OSPrdCenterMstCurrencyExs
        if (!await db.OSPrdCenterMstCurrencyExs.AnyAsync())
        {
            db.OSPrdCenterMstCurrencyExs.AddRange(
                new OSPrdCenterMstCurrencyEx { CurrencyCode = "VND", NetworkID = "NET001", CurrencyName = "Việt Nam Đồng", BaseCurrencyCode = "VND", BuyRate = 1m, SellRate = 1m, UpdatedTime = nowUtc, InterEx = "SBV", Remark = "Đồng tiền cơ sở", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstCurrencyEx { CurrencyCode = "USD", NetworkID = "NET001", CurrencyName = "Đô la Mỹ", BaseCurrencyCode = "VND", BuyRate = 25250m, SellRate = 25450m, UpdatedTime = nowUtc, InterEx = "VCB", Remark = "Tỷ giá tham khảo Vietcombank", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstCurrencyEx { CurrencyCode = "EUR", NetworkID = "NET001", CurrencyName = "Euro", BaseCurrencyCode = "VND", BuyRate = 26900m, SellRate = 27450m, UpdatedTime = nowUtc, InterEx = "VCB", Remark = "Tỷ giá đồng Euro", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 4. OSPrdCenterMstSpecPrices
        if (!await db.OSPrdCenterMstSpecPrices.AnyAsync())
        {
            db.OSPrdCenterMstSpecPrices.AddRange(
                new OSPrdCenterMstSpecPrice { OrgID = "ORG001", SpecCode = "SPEC-SP001", UnitCode = "BAO", NetworkID = "NET001", BuyPrice = 210000m, SellPrice = 265000m, CurrencyCode = "VND", DiscountVND = 5000m, VATRateCode = "VAT0", EffectDTimeStart = "2026-01-01", EffectDTimeEnd = "2026-12-31", Remark = "Giá niêm yết bao 20kg", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecPrice { OrgID = "ORG001", SpecCode = "SPEC-SP003", UnitCode = "CAI", NetworkID = "NET001", BuyPrice = 4200000m, SellPrice = 5890000m, CurrencyCode = "VND", DiscountVND = 100000m, VATRateCode = "VAT10", EffectDTimeStart = "2026-01-01", EffectDTimeEnd = "2026-12-31", Remark = "Giá niêm yết máy lọc", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 5. OSPrdCenterMstSpecType1s
        if (!await db.OSPrdCenterMstSpecType1s.AnyAsync())
        {
            db.OSPrdCenterMstSpecType1s.AddRange(
                new OSPrdCenterMstSpecType1 { OrgID = "ORG001", SpecType1 = "ST1-NN", NetworkID = "NET001", SpecType1Name = "Vật tư nông nghiệp", Remark = "Phân bón, thuốc BVTV", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecType1 { OrgID = "ORG001", SpecType1 = "ST1-GD", NetworkID = "NET001", SpecType1Name = "Thiết bị gia dụng", Remark = "Điện gia dụng, máy lọc nước", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 6. OSPrdCenterMstSpecType2s
        if (!await db.OSPrdCenterMstSpecType2s.AnyAsync())
        {
            db.OSPrdCenterMstSpecType2s.AddRange(
                new OSPrdCenterMstSpecType2 { OrgID = "ORG001", SpecType2 = "ST2-TEMQR", NetworkID = "NET001", SpecType2Name = "Có tem QR chống giả", Remark = "Dán tem xác thực điện tử", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecType2 { OrgID = "ORG001", SpecType2 = "ST2-BH", NetworkID = "NET001", SpecType2Name = "Kích hoạt bảo hành", Remark = "Bảo hành điện tử 24 tháng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 7. OSPrdCenterMstSpecUnits
        if (!await db.OSPrdCenterMstSpecUnits.AnyAsync())
        {
            db.OSPrdCenterMstSpecUnits.AddRange(
                new OSPrdCenterMstSpecUnit { OrgID = "ORG001", SpecCode = "SPEC-SP001", UnitCode = "TAN", NetworkID = "NET001", StandardUnitCode = "BAO", SpecUnitDesc = "1 Tấn = 50 Bao 20kg", Qty = 50m, Length = 120m, Width = 100m, Height = 110m, Volume = 1320000m, Weight = 1000m, Remark = "Pallet 50 bao", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecUnit { OrgID = "ORG001", SpecCode = "SPEC-SP002", UnitCode = "THUNG", NetworkID = "NET001", StandardUnitCode = "CHAI", SpecUnitDesc = "1 Thùng = 6 Chai 750ml", Qty = 6m, Length = 32m, Width = 22m, Height = 33m, Volume = 23232m, Weight = 7.5m, Remark = "Thùng carton 6 chai", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 8. RptSvNDNotifies
        if (!await db.RptSvNDNotifies.AnyAsync())
        {
            db.RptSvNDNotifies.AddRange(
                new RptSvNDNotify { NotifyID = "NTF-2026-001", NetworkID = "NET001", OrgID = "ORG001", TopicID = "TOPIC-ALL", NotifyType = "PROMO", NotifyChannelID = "MOBILE_APP", NotifyDTimeFrom = "2026-01-01 00:00", NotifyDTimeTo = "2099-12-31 23:59", NotifyTitle = "Ưu đãi quét tem QR tích điểm Mùa vụ 2026", NotifyContent = "Quét mã QR trên bao NPK Lâm Thao để nhận điểm đổi quà.", QtyNotiSent = 1250, QtyUserRead = 840, QtyTotalRead = 1120, NotifyStatus = "APPROVE", NNTName = "Công ty CP Supe Phốt phát & Hóa chất Lâm Thao", CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed", Remark = "Chiến dịch chính", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvNDNotify { NotifyID = "NTF-2026-002", NetworkID = "NET001", OrgID = "ORG001", TopicID = "TOPIC-DEALER", NotifyType = "SYSTEM", NotifyChannelID = "SMS_PUSH", NotifyDTimeFrom = today + " 08:00", NotifyDTimeTo = "2099-12-31 20:00", NotifyTitle = "Thông báo bảo trì hệ thống xác thực tem", NotifyContent = "Bảo trì định kỳ từ 00:00 đến 02:00 Chủ nhật.", QtyNotiSent = 0, QtyUserRead = 0, QtyTotalRead = 0, NotifyStatus = "PENDING", NNTName = "Công ty CP Supe Phốt phát & Hóa chất Lâm Thao", CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed", Remark = "Chờ duyệt gửi", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 9. RptSvNDPlcExchangePolicies & Dtls
        if (!await db.RptSvNDPlcExchangePolicies.AnyAsync())
        {
            db.RptSvNDPlcExchangePolicies.Add(new RptSvNDPlcExchangePolicy
            {
                PolicyNo = "PLC-EX-2026-01", OrgID = "ORG001", NetworkID = "NET001",
                EffDatePolicyFrom = "2026-01-01", EffDatePolicyTo = "2100-01-01",
                ExchangeGuide = "Tích lũy điểm qua quét tem QR, quy đổi tại đại lý ủy quyền.",
                MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát & Hóa chất Lâm Thao",
                CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                FlagActive = "1", Remark = "Chính sách đổi quà 2026", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.RptSvNDPlcExchangePolicyDtls.AnyAsync())
        {
            db.RptSvNDPlcExchangePolicyDtls.AddRange(
                new RptSvNDPlcExchangePolicyDtl { PolicyNo = "PLC-EX-2026-01", OrgID = "ORG001", ProductCode = "GIFT-AO01", OrgID_PD = "ORG001", NetworkID = "NET001", ProductCodeUser = "AO-LT", ProductName = "Áo bảo hộ Lâm Thao", ValExchangePoint = 100m, QtyRemain = 200m, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new RptSvNDPlcExchangePolicyDtl { PolicyNo = "PLC-EX-2026-01", OrgID = "ORG001", ProductCode = "GIFT-BINH01", OrgID_PD = "ORG001", NetworkID = "NET001", ProductCodeUser = "BINH-GIU-NHIET", ProductName = "Bình giữ nhiệt InBrand", ValExchangePoint = 250m, QtyRemain = 85m, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 10. SysModules
        if (!await db.SysModules.AnyAsync())
        {
            db.SysModules.AddRange(
                new SysModule { ModuleCode = "MOD.TVAN.HDDT", NetworkID = "NET001", SolutionCode = "idocNet.TVAN.HDDT", ModuleName = "Phát hành Hóa đơn điện tử TVAN", Description = "Ký số, phát hành và gửi CQT theo TT78", QtyInvoice = 5000, ValCapacity = 2048m, FlagActive = "1", ss_SolutionCode = "idocNet.TVAN.HDDT", ss_SolutionName = "Giải pháp Hóa đơn điện tử", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysModule { ModuleCode = "MOD.INBRAND.STAMP", NetworkID = "NET001", SolutionCode = "idocNet.InBrand", ModuleName = "Quản lý Tem QR chống giả", Description = "Sinh tem, kích hoạt lô và truy xuất nguồn gốc", QtyInvoice = 100000, ValCapacity = 10240m, FlagActive = "1", ss_SolutionCode = "idocNet.InBrand", ss_SolutionName = "Giải pháp Chống giả InBrand", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 11. ViewGroupViews, ViewColumnViews, ViewColumnInGroups
        if (!await db.ViewGroupViews.AnyAsync())
        {
            db.ViewGroupViews.AddRange(
                new ViewGroupView { GroupViewCode = "ROLE_ADMIN_INV", GroupViewName = "Nhóm Quản trị Kho & Tem", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewGroupView { GroupViewCode = "ROLE_SALES_VIEW", GroupViewName = "Nhóm Kinh doanh Xem báo cáo", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.ViewColumnViews.AnyAsync())
        {
            db.ViewColumnViews.AddRange(
                new ViewColumnView { ColumnViewCode = "COL_PRODUCT_CODE", ColumnViewName = "Mã sản phẩm", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewColumnView { ColumnViewCode = "COL_UNIT_PRICE", ColumnViewName = "Đơn giá bán", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewColumnView { ColumnViewCode = "COL_COST_PRICE", ColumnViewName = "Giá vốn nhập", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewColumnView { ColumnViewCode = "COL_SERIAL_NO", ColumnViewName = "Số Serial / Lô", NetworkID = "NET001", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.ViewColumnInGroups.AnyAsync())
        {
            db.ViewColumnInGroups.AddRange(
                new ViewColumnInGroup { GroupViewCode = "ROLE_ADMIN_INV", ColumnViewCode = "COL_PRODUCT_CODE", NetworkID = "NET001", FlagActive = "1", vgrv_GroupViewCode = "ROLE_ADMIN_INV", vgrv_GroupViewName = "Nhóm Quản trị Kho & Tem", vclv_ColumnViewCode = "COL_PRODUCT_CODE", vclv_ColumnViewName = "Mã sản phẩm", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewColumnInGroup { GroupViewCode = "ROLE_ADMIN_INV", ColumnViewCode = "COL_COST_PRICE", NetworkID = "NET001", FlagActive = "1", vgrv_GroupViewCode = "ROLE_ADMIN_INV", vgrv_GroupViewName = "Nhóm Quản trị Kho & Tem", vclv_ColumnViewCode = "COL_COST_PRICE", vclv_ColumnViewName = "Giá vốn nhập", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ViewColumnInGroup { GroupViewCode = "ROLE_SALES_VIEW", ColumnViewCode = "COL_PRODUCT_CODE", NetworkID = "NET001", FlagActive = "1", vgrv_GroupViewCode = "ROLE_SALES_VIEW", vgrv_GroupViewName = "Nhóm Kinh doanh Xem báo cáo", vclv_ColumnViewCode = "COL_PRODUCT_CODE", vclv_ColumnViewName = "Mã sản phẩm", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 12. InvoiceSseLogs
        if (!await db.InvoiceSseLogs.AnyAsync())
        {
            var invCode = await db.InvoiceInvoices.AsNoTracking().Select(i => i.InvoiceCode).FirstOrDefaultAsync() ?? "INV-2026-0001";
            db.InvoiceSseLogs.Add(new InvoiceSseLog
            {
                InvoiceCode = invCode, NetworkID = "NET001", MST = "0106881234",
                SignDate = today, SerialNumberCA = "540100001234ABCD", FlagPrint = "0",
                XmlHash = "SHA256-SEED-SSE-001", Status = "ISSUED",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
    }
}
