using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<OSPrdCenterMstUnit> OSPrdCenterMstUnits => Set<OSPrdCenterMstUnit>();
    public DbSet<OSPrdCenterMstVATRate> OSPrdCenterMstVATRates => Set<OSPrdCenterMstVATRate>();
    public DbSet<OSPrdCenterMstSpecCustomField> OSPrdCenterMstSpecCustomFields => Set<OSPrdCenterMstSpecCustomField>();
    public DbSet<OSPrdCenterPrdPrdIDCustomField> OSPrdCenterPrdPrdIDCustomFields => Set<OSPrdCenterPrdPrdIDCustomField>();
    public DbSet<InosNotification> InosNotifications => Set<InosNotification>();
    public DbSet<OrdOrderSR> OrdOrderSRs => Set<OrdOrderSR>();
    public DbSet<OrdOrderSRDtl> OrdOrderSRDtls => Set<OrdOrderSRDtl>();
    public DbSet<RenderPdfJob> RenderPdfJobs => Set<RenderPdfJob>();
    public DbSet<RptSvNDExchangePoint> RptSvNDExchangePoints => Set<RptSvNDExchangePoint>();
    public DbSet<RptSvNDExchangePointInstProduct> RptSvNDExchangePointInstProducts => Set<RptSvNDExchangePointInstProduct>();
    public DbSet<RptSvNDExchangePointInstProgram> RptSvNDExchangePointInstPrograms => Set<RptSvNDExchangePointInstProgram>();

    private void OnModelCreatingTurboBWave10(ModelBuilder b)
    {
        b.Entity<OSPrdCenterMstUnit>(e =>
        {
            e.ToTable("OSPrdCenterMstUnits");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UnitCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstVATRate>(e =>
        {
            e.ToTable("OSPrdCenterMstVATRates");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.VATRateCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpecCustomField>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecCustomFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SpecCustomFieldCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterPrdPrdIDCustomField>(e =>
        {
            e.ToTable("OSPrdCenterPrdPrdIDCustomFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PrdCustomFieldCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InosNotification>(e =>
        {
            e.ToTable("InosNotifications");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.NotifyCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.Status });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderSR>(e =>
        {
            e.ToTable("OrdOrderSRs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OrderSRNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderSRDtl>(e =>
        {
            e.ToTable("OrdOrderSRDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderSRNoSys, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RenderPdfJob>(e =>
        {
            e.ToTable("RenderPdfJobs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.JobCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDExchangePoint>(e =>
        {
            e.ToTable("RptSvNDExchangePoints");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ExchangeNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.PhoneNumber });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDExchangePointInstProduct>(e =>
        {
            e.ToTable("RptSvNDExchangePointInstProducts");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ExchangeNo, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDExchangePointInstProgram>(e =>
        {
            e.ToTable("RptSvNDExchangePointInstPrograms");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ExchangeNo, x.ProgramNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBWave10Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstUnits"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""UnitCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""UnitName"" TEXT NOT NULL DEFAULT '', ""Remark"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstUnits_TenantOrgId_UnitCode"" ON ""OSPrdCenterMstUnits"" (""TenantOrgId"", ""UnitCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstVATRates"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""VATRateCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""VATRate"" TEXT NOT NULL DEFAULT '0', ""VATDesc"" TEXT NOT NULL DEFAULT '',
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstVATRates_TenantOrgId_VATRateCode"" ON ""OSPrdCenterMstVATRates"" (""TenantOrgId"", ""VATRateCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterMstSpecCustomFields"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""SpecCustomFieldCode"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL,
                    ""SpecCustomFieldName"" TEXT NOT NULL DEFAULT '', ""DBPhysicalType"" TEXT NULL,
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterMstSpecCustomFields_TenantOrgId_SpecCustomFieldCode"" ON ""OSPrdCenterMstSpecCustomFields"" (""TenantOrgId"", ""SpecCustomFieldCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterPrdPrdIDCustomFields"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""PrdCustomFieldCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""PrdCustomFieldName"" TEXT NOT NULL DEFAULT '', ""DBPhysicalType"" TEXT NULL,
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterPrdPrdIDCustomFields_TenantOrgId_PrdCustomFieldCode"" ON ""OSPrdCenterPrdPrdIDCustomFields"" (""TenantOrgId"", ""PrdCustomFieldCode"");",

                @"CREATE TABLE IF NOT EXISTS ""InosNotifications"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""NotifyCode"" TEXT NOT NULL DEFAULT '', ""NetworkId"" INTEGER NOT NULL DEFAULT 10001,
                    ""SolutionCode"" TEXT NOT NULL DEFAULT 'INBRAND', ""TypeCode"" TEXT NOT NULL DEFAULT 'SYSTEM',
                    ""SubType"" TEXT NULL, ""UserId"" INTEGER NOT NULL DEFAULT 1001, ""UserCode"" TEXT NOT NULL DEFAULT '',
                    ""Title"" TEXT NOT NULL DEFAULT '', ""Detail"" TEXT NULL, ""Params"" TEXT NULL,
                    ""Status"" TEXT NOT NULL DEFAULT 'UNREAD', ""EmailStatus"" TEXT NULL, ""FirebaseStatus"" TEXT NULL,
                    ""CreateDTimeUTC"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InosNotifications_TenantOrgId_NotifyCode"" ON ""InosNotifications"" (""TenantOrgId"", ""NotifyCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_InosNotifications_TenantOrgId_Status"" ON ""InosNotifications"" (""TenantOrgId"", ""Status"");",

                @"CREATE TABLE IF NOT EXISTS ""OrdOrderSRs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrderSRNoSys"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""OrgID"" TEXT NULL,
                    ""UserCodeSM"" TEXT NULL, ""UserCodeCreate"" TEXT NULL, ""OrderType"" TEXT NULL,
                    ""OrderNo"" TEXT NOT NULL DEFAULT '', ""CustomerCodeSysPartner"" TEXT NULL, ""CustomerCodePartner"" TEXT NULL,
                    ""CustomerCodeSys"" TEXT NULL, ""CustomerCode"" TEXT NULL, ""CustomerName"" TEXT NULL,
                    ""CustomerContactName"" TEXT NULL, ""CustomerContactPhone"" TEXT NULL, ""PrdPriceCode"" TEXT NULL,
                    ""FlagInvoice"" TEXT NULL, ""FlagContract"" TEXT NULL, ""FlagLQ"" TEXT NULL,
                    ""TotalValOrderAppr"" TEXT NOT NULL DEFAULT '0', ""TotalValOrderApprAfterDiffer"" TEXT NOT NULL DEFAULT '0',
                    ""TotalValOrderDc"" TEXT NOT NULL DEFAULT '0', ""TotalValReceivables"" TEXT NOT NULL DEFAULT '0',
                    ""TotalValPmt"" TEXT NOT NULL DEFAULT '0', ""TotalValRemain"" TEXT NOT NULL DEFAULT '0',
                    ""PaymentMethodCode"" TEXT NULL, ""EstimatedDeliverDate"" TEXT NULL, ""CurrencyCode"" TEXT NULL,
                    ""ExchangeRate"" TEXT NOT NULL DEFAULT '1', ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL,
                    ""ApprDTimeUTC"" TEXT NULL, ""ApprBy"" TEXT NULL, ""CancelDTimeUTC"" TEXT NULL, ""CancelBy"" TEXT NULL,
                    ""OrderStatus"" TEXT NOT NULL DEFAULT 'PENDING', ""DeliverStatus"" TEXT NULL, ""InvoiceStatus"" TEXT NULL,
                    ""PaymentStatus"" TEXT NULL, ""Remark"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL, ""ct_MST"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderSRs_TenantOrgId_OrderNo"" ON ""OrdOrderSRs"" (""TenantOrgId"", ""OrderNo"");",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderSRs_TenantOrgId_OrderSRNoSys"" ON ""OrdOrderSRs"" (""TenantOrgId"", ""OrderSRNoSys"");",

                @"CREATE TABLE IF NOT EXISTS ""OrdOrderSRDtls"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrderSRNoSys"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL, ""ProductCode"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""ProductName"" TEXT NULL, ""UnitCode"" TEXT NULL, ""UnitName"" TEXT NULL,
                    ""QtyOrd"" TEXT NOT NULL DEFAULT '0', ""QtyAppr"" TEXT NOT NULL DEFAULT '0',
                    ""UPOrd"" TEXT NOT NULL DEFAULT '0', ""UPAppr"" TEXT NOT NULL DEFAULT '0', ""UPDc"" TEXT NOT NULL DEFAULT '0',
                    ""TPOrd"" TEXT NOT NULL DEFAULT '0', ""TPAppr"" TEXT NOT NULL DEFAULT '0', ""UPActual"" TEXT NOT NULL DEFAULT '0',
                    ""OrderStatusDtl"" TEXT NULL, ""Remark"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderSRDtls_TenantOrgId_OrderSRNoSys_ProductCode"" ON ""OrdOrderSRDtls"" (""TenantOrgId"", ""OrderSRNoSys"", ""ProductCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RenderPdfJobs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""JobCode"" TEXT NOT NULL DEFAULT '', ""PdfUrl"" TEXT NOT NULL DEFAULT '',
                    ""PageNumber"" INTEGER NOT NULL DEFAULT 1, ""ImageWidth"" INTEGER NOT NULL DEFAULT 150,
                    ""ImageFormat"" TEXT NOT NULL DEFAULT 'PNG', ""Status"" TEXT NOT NULL DEFAULT 'RENDERED',
                    ""OutputPreviewInfo"" TEXT NULL, ""Remark"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RenderPdfJobs_TenantOrgId_JobCode"" ON ""RenderPdfJobs"" (""TenantOrgId"", ""JobCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDExchangePoints"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ExchangeNo"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL,
                    ""PhoneNumber"" TEXT NOT NULL DEFAULT '', ""UserID"" TEXT NULL, ""ValUsedPoint"" TEXT NOT NULL DEFAULT '0',
                    ""MST"" TEXT NULL, ""NNTFullName"" TEXT NULL, ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL,
                    ""LUDTimeUTC"" TEXT NULL, ""LUBy"" TEXT NULL, ""FlagActive"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL, ""ContentType"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDExchangePoints_TenantOrgId_ExchangeNo"" ON ""RptSvNDExchangePoints"" (""TenantOrgId"", ""ExchangeNo"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_RptSvNDExchangePoints_TenantOrgId_PhoneNumber"" ON ""RptSvNDExchangePoints"" (""TenantOrgId"", ""PhoneNumber"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDExchangePointInstProducts"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ExchangeNo"" TEXT NOT NULL DEFAULT '', ""ProductCode"" TEXT NOT NULL DEFAULT '',
                    ""OrgID_PD"" TEXT NULL, ""NetworkID"" TEXT NULL,
                    ""Qty"" TEXT NOT NULL DEFAULT '0', ""ValPoint"" TEXT NOT NULL DEFAULT '0',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""peppdt_ProductCodeUser"" TEXT NULL, ""peppdt_ProductName"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDExchangePointInstProducts_TenantOrgId_ExchangeNo_ProductCode"" ON ""RptSvNDExchangePointInstProducts"" (""TenantOrgId"", ""ExchangeNo"", ""ProductCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptSvNDExchangePointInstPrograms"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ExchangeNo"" TEXT NOT NULL DEFAULT '', ""ProgramNoSys"" TEXT NOT NULL DEFAULT '',
                    ""OrgID_PG"" TEXT NULL, ""NetworkID"" TEXT NULL, ""ValPoint"" TEXT NOT NULL DEFAULT '0',
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RptSvNDExchangePointInstPrograms_TenantOrgId_ExchangeNo_ProgramNoSys"" ON ""RptSvNDExchangePointInstPrograms"" (""TenantOrgId"", ""ExchangeNo"", ""ProgramNoSys"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstUnits\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"UnitCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"UnitName\" text NOT NULL DEFAULT '', \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstUnits_TenantOrgId_UnitCode\" ON ministamp.\"OSPrdCenterMstUnits\" (\"TenantOrgId\", \"UnitCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstVATRates\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"VATRateCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"VATRate\" numeric NOT NULL DEFAULT 0, \"VATDesc\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstVATRates_TenantOrgId_VATRateCode\" ON ministamp.\"OSPrdCenterMstVATRates\" (\"TenantOrgId\", \"VATRateCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterMstSpecCustomFields\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"SpecCustomFieldCode\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"NetworkID\" text NULL, \"SpecCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterMstSpecCustomFields_TenantOrgId_SpecCustomFieldCode\" ON ministamp.\"OSPrdCenterMstSpecCustomFields\" (\"TenantOrgId\", \"SpecCustomFieldCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterPrdPrdIDCustomFields\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"PrdCustomFieldCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"PrdCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NULL, \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterPrdPrdIDCustomFields_TenantOrgId_PrdCustomFieldCode\" ON ministamp.\"OSPrdCenterPrdPrdIDCustomFields\" (\"TenantOrgId\", \"PrdCustomFieldCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"InosNotifications\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"NotifyCode\" text NOT NULL DEFAULT '', \"NetworkId\" bigint NOT NULL DEFAULT 10001, \"SolutionCode\" text NOT NULL DEFAULT 'INBRAND', \"TypeCode\" text NOT NULL DEFAULT 'SYSTEM', \"SubType\" text NULL, \"UserId\" bigint NOT NULL DEFAULT 1001, \"UserCode\" text NOT NULL DEFAULT '', \"Title\" text NOT NULL DEFAULT '', \"Detail\" text NULL, \"Params\" text NULL, \"Status\" text NOT NULL DEFAULT 'UNREAD', \"EmailStatus\" text NULL, \"FirebaseStatus\" text NULL, \"CreateDTimeUTC\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_InosNotifications_TenantOrgId_NotifyCode\" ON ministamp.\"InosNotifications\" (\"TenantOrgId\", \"NotifyCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_InosNotifications_TenantOrgId_Status\" ON ministamp.\"InosNotifications\" (\"TenantOrgId\", \"Status\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OrdOrderSRs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrderSRNoSys\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"OrgID\" text NULL, \"UserCodeSM\" text NULL, \"UserCodeCreate\" text NULL, \"OrderType\" text NULL, \"OrderNo\" text NOT NULL DEFAULT '', \"CustomerCodeSysPartner\" text NULL, \"CustomerCodePartner\" text NULL, \"CustomerCodeSys\" text NULL, \"CustomerCode\" text NULL, \"CustomerName\" text NULL, \"CustomerContactName\" text NULL, \"CustomerContactPhone\" text NULL, \"PrdPriceCode\" text NULL, \"FlagInvoice\" text NULL, \"FlagContract\" text NULL, \"FlagLQ\" text NULL, \"TotalValOrderAppr\" numeric NOT NULL DEFAULT 0, \"TotalValOrderApprAfterDiffer\" numeric NOT NULL DEFAULT 0, \"TotalValOrderDc\" numeric NOT NULL DEFAULT 0, \"TotalValReceivables\" numeric NOT NULL DEFAULT 0, \"TotalValPmt\" numeric NOT NULL DEFAULT 0, \"TotalValRemain\" numeric NOT NULL DEFAULT 0, \"PaymentMethodCode\" text NULL, \"EstimatedDeliverDate\" text NULL, \"CurrencyCode\" text NULL, \"ExchangeRate\" numeric NOT NULL DEFAULT 1, \"CreateDTimeUTC\" text NULL, \"CreateBy\" text NULL, \"ApprDTimeUTC\" text NULL, \"ApprBy\" text NULL, \"CancelDTimeUTC\" text NULL, \"CancelBy\" text NULL, \"OrderStatus\" text NOT NULL DEFAULT 'PENDING', \"DeliverStatus\" text NULL, \"InvoiceStatus\" text NULL, \"PaymentStatus\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"ct_MST\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OrdOrderSRs_TenantOrgId_OrderNo\" ON ministamp.\"OrdOrderSRs\" (\"TenantOrgId\", \"OrderNo\")",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OrdOrderSRs_TenantOrgId_OrderSRNoSys\" ON ministamp.\"OrdOrderSRs\" (\"TenantOrgId\", \"OrderSRNoSys\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OrdOrderSRDtls\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrderSRNoSys\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"ProductCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"ProductName\" text NULL, \"UnitCode\" text NULL, \"UnitName\" text NULL, \"QtyOrd\" numeric NOT NULL DEFAULT 0, \"QtyAppr\" numeric NOT NULL DEFAULT 0, \"UPOrd\" numeric NOT NULL DEFAULT 0, \"UPAppr\" numeric NOT NULL DEFAULT 0, \"UPDc\" numeric NOT NULL DEFAULT 0, \"TPOrd\" numeric NOT NULL DEFAULT 0, \"TPAppr\" numeric NOT NULL DEFAULT 0, \"UPActual\" numeric NOT NULL DEFAULT 0, \"OrderStatusDtl\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OrdOrderSRDtls_TenantOrgId_OrderSRNoSys_ProductCode\" ON ministamp.\"OrdOrderSRDtls\" (\"TenantOrgId\", \"OrderSRNoSys\", \"ProductCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RenderPdfJobs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"JobCode\" text NOT NULL DEFAULT '', \"PdfUrl\" text NOT NULL DEFAULT '', \"PageNumber\" integer NOT NULL DEFAULT 1, \"ImageWidth\" integer NOT NULL DEFAULT 150, \"ImageFormat\" text NOT NULL DEFAULT 'PNG', \"Status\" text NOT NULL DEFAULT 'RENDERED', \"OutputPreviewInfo\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RenderPdfJobs_TenantOrgId_JobCode\" ON ministamp.\"RenderPdfJobs\" (\"TenantOrgId\", \"JobCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDExchangePoints\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ExchangeNo\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"NetworkID\" text NULL, \"PhoneNumber\" text NOT NULL DEFAULT '', \"UserID\" text NULL, \"ValUsedPoint\" numeric NOT NULL DEFAULT 0, \"MST\" text NULL, \"NNTFullName\" text NULL, \"CreateDTimeUTC\" text NULL, \"CreateBy\" text NULL, \"LUDTimeUTC\" text NULL, \"LUBy\" text NULL, \"FlagActive\" text NULL, \"Remark\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"ContentType\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDExchangePoints_TenantOrgId_ExchangeNo\" ON ministamp.\"RptSvNDExchangePoints\" (\"TenantOrgId\", \"ExchangeNo\")",
                "CREATE INDEX IF NOT EXISTS \"IX_RptSvNDExchangePoints_TenantOrgId_PhoneNumber\" ON ministamp.\"RptSvNDExchangePoints\" (\"TenantOrgId\", \"PhoneNumber\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDExchangePointInstProducts\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ExchangeNo\" text NOT NULL DEFAULT '', \"ProductCode\" text NOT NULL DEFAULT '', \"OrgID_PD\" text NULL, \"NetworkID\" text NULL, \"Qty\" numeric NOT NULL DEFAULT 0, \"ValPoint\" numeric NOT NULL DEFAULT 0, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"peppdt_ProductCodeUser\" text NULL, \"peppdt_ProductName\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDExchangePointInstProducts_TenantOrgId_ExchangeNo_ProductCode\" ON ministamp.\"RptSvNDExchangePointInstProducts\" (\"TenantOrgId\", \"ExchangeNo\", \"ProductCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptSvNDExchangePointInstPrograms\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ExchangeNo\" text NOT NULL DEFAULT '', \"ProgramNoSys\" text NOT NULL DEFAULT '', \"OrgID_PG\" text NULL, \"NetworkID\" text NULL, \"ValPoint\" numeric NOT NULL DEFAULT 0, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_RptSvNDExchangePointInstPrograms_TenantOrgId_ExchangeNo_ProgramNoSys\" ON ministamp.\"RptSvNDExchangePointInstPrograms\" (\"TenantOrgId\", \"ExchangeNo\", \"ProgramNoSys\")"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
    }
}

public static class TurboBWave10Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // 1. OSPrdCenterMstUnits
        if (!await db.OSPrdCenterMstUnits.AnyAsync())
        {
            db.OSPrdCenterMstUnits.AddRange(
                new OSPrdCenterMstUnit { UnitCode = "BAO", NetworkID = "NET001", UnitName = "Bao", Remark = "Bao đóng gói tiêu chuẩn", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstUnit { UnitCode = "CHAI", NetworkID = "NET001", UnitName = "Chai", Remark = "Chai thủy tinh / nhựa", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstUnit { UnitCode = "CAI", NetworkID = "NET001", UnitName = "Cái", Remark = "Đơn vị cái / chiếc", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstUnit { UnitCode = "THUNG", NetworkID = "NET001", UnitName = "Thùng", Remark = "Thùng carton quy đổi", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. OSPrdCenterMstVATRates
        if (!await db.OSPrdCenterMstVATRates.AnyAsync())
        {
            db.OSPrdCenterMstVATRates.AddRange(
                new OSPrdCenterMstVATRate { VATRateCode = "VAT0", NetworkID = "NET001", VATRate = 0m, VATDesc = "Thuế suất 0%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstVATRate { VATRateCode = "VAT5", NetworkID = "NET001", VATRate = 5m, VATDesc = "Thuế suất 5%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstVATRate { VATRateCode = "VAT8", NetworkID = "NET001", VATRate = 8m, VATDesc = "Thuế suất ưu đãi 8%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstVATRate { VATRateCode = "VAT10", NetworkID = "NET001", VATRate = 10m, VATDesc = "Thuế suất 10%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstVATRate { VATRateCode = "KCT", NetworkID = "NET001", VATRate = 0m, VATDesc = "Không chịu thuế", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 3. OSPrdCenterMstSpecCustomFields
        if (!await db.OSPrdCenterMstSpecCustomFields.AnyAsync())
        {
            db.OSPrdCenterMstSpecCustomFields.AddRange(
                new OSPrdCenterMstSpecCustomField { SpecCustomFieldCode = "CustomField1", OrgID = "ORG001", NetworkID = "NET001", SpecCustomFieldName = "Số công bố TCVN", DBPhysicalType = "TEXT", Remark = "Tiêu chuẩn kỹ thuật", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecCustomField { SpecCustomFieldCode = "CustomField2", OrgID = "ORG001", NetworkID = "NET001", SpecCustomFieldName = "Hạn sử dụng mặc định", DBPhysicalType = "TEXT", Remark = "Số tháng bảo quản", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecCustomField { SpecCustomFieldCode = "CustomField3", OrgID = "ORG001", NetworkID = "NET001", SpecCustomFieldName = "Xuất xứ vùng nguyên liệu", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecCustomField { SpecCustomFieldCode = "CustomField4", OrgID = "ORG001", NetworkID = "NET001", SpecCustomFieldName = "Ghi chú kiểm định", DBPhysicalType = "TEXT", FlagActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterMstSpecCustomField { SpecCustomFieldCode = "CustomField5", OrgID = "ORG001", NetworkID = "NET001", SpecCustomFieldName = "Mã tham chiếu ERP", DBPhysicalType = "TEXT", FlagActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 5. OSPrdCenterPrdPrdIDCustomFields
        if (!await db.OSPrdCenterPrdPrdIDCustomFields.AnyAsync())
        {
            db.OSPrdCenterPrdPrdIDCustomFields.AddRange(
                new OSPrdCenterPrdPrdIDCustomField { OrgID = "ORG001", PrdCustomFieldCode = "CustomField1", NetworkID = "NET001", PrdCustomFieldName = "Ca sản xuất", DBPhysicalType = "TEXT", Remark = "Ca sáng/chiều/đêm", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterPrdPrdIDCustomField { OrgID = "ORG001", PrdCustomFieldCode = "CustomField2", NetworkID = "NET001", PrdCustomFieldName = "Dây chuyền đóng gói", DBPhysicalType = "TEXT", Remark = "Line A/B/C", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterPrdPrdIDCustomField { OrgID = "ORG001", PrdCustomFieldCode = "CustomField3", NetworkID = "NET001", PrdCustomFieldName = "Mã QC kiểm tra", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterPrdPrdIDCustomField { OrgID = "ORG001", PrdCustomFieldCode = "CustomField4", NetworkID = "NET001", PrdCustomFieldName = "SĐT kích hoạt đại lý", DBPhysicalType = "TEXT", FlagActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OSPrdCenterPrdPrdIDCustomField { OrgID = "ORG001", PrdCustomFieldCode = "CustomField5", NetworkID = "NET001", PrdCustomFieldName = "Ghi chú bảo hành", DBPhysicalType = "TEXT", FlagActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 7. InvoiceCustomFields & InvoiceDtlCustomFields (seed mặc định nếu trống)
        if (!await db.InvoiceCustomFields.AnyAsync())
        {
            db.InvoiceCustomFields.AddRange(
                new InvoiceCustomField { InvoiceCustomFieldCode = "CustomField1", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Số hợp đồng tham chiếu", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceCustomField { InvoiceCustomFieldCode = "CustomField2", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Biển số xe vận chuyển", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceCustomField { InvoiceCustomFieldCode = "CustomField3", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Ngày giao hàng thực tế", DBPhysicalType = "DATE", FlagActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.InvoiceDtlCustomFields.AnyAsync())
        {
            db.InvoiceDtlCustomFields.AddRange(
                new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "DtlCustomField1", OrgID = "ORG001", NetworkID = "NET001", InvoiceDtlCustomFieldName = "Số lô (LotNo)", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "DtlCustomField2", OrgID = "ORG001", NetworkID = "NET001", InvoiceDtlCustomFieldName = "Hạn sử dụng", DBPhysicalType = "DATE", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 8. InosNotifications
        if (!await db.InosNotifications.AnyAsync())
        {
            db.InosNotifications.AddRange(
                new InosNotification { NotifyCode = "NOTI-2026-001", NetworkId = 10001, SolutionCode = "INBRAND", TypeCode = "STAMP_ORDER", UserId = 1001, UserCode = "admin@lamthao.vn", Title = "Đơn đặt hàng tem ORD-TEM-2026-01 chờ duyệt", Detail = "Khách hàng Minh Phát vừa gửi đơn đặt 50.000 tem QR chống giả.", Status = "UNREAD", EmailStatus = "SENT", FirebaseStatus = "SENT", CreateDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InosNotification { NotifyCode = "NOTI-2026-002", NetworkId = 10001, SolutionCode = "INBRAND", TypeCode = "VERIFY_ALERT", UserId = 1001, UserCode = "admin@lamthao.vn", Title = "Cảnh báo quét tem lặp lại bất thường", Detail = "Mã tem QR tại Hòa Bình được quét trên 5 thiết bị khác nhau trong 10 phút.", Status = "READ", EmailStatus = "SENT", FirebaseStatus = "NONE", CreateDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 9. OrdOrderSRs & OrdOrderSRDtls
        if (!await db.OrdOrderSRs.AnyAsync())
        {
            var ptCode = await db.PrintTemps.AsNoTracking().Select(x => x.PrintTempCode).FirstOrDefaultAsync() ?? "PT-NPK20-01";
            var ptName = await db.PrintTemps.AsNoTracking().Where(x => x.PrintTempCode == ptCode).Select(x => x.PrintTempName).FirstOrDefaultAsync() ?? "Mẫu tem NPK Lâm Thao";
            db.OrdOrderSRs.AddRange(
                new OrdOrderSR { OrderSRNoSys = "OSRSYS-2026-001", OrderNo = "ORD-TEM-2026-01", NetworkID = "NET001", OrgID = "ORG001", OrderType = "MOI", CustomerCodeSys = "CTMSYS.KH001", CustomerCode = "KH001", CustomerName = "Công ty TNHH Phân phối Minh Phát", CustomerContactName = "Nguyễn Văn Minh", CustomerContactPhone = "0912345678", ct_MST = "0106881234", EstimatedDeliverDate = "2026-12-20", TotalValOrderAppr = 1500000m, TotalValOrderApprAfterDiffer = 1500000m, TotalValReceivables = 1500000m, TotalValPmt = 500000m, TotalValRemain = 1000000m, OrderStatus = "PENDING", DeliverStatus = "WAIT", PaymentStatus = "PARTIAL", FlagInvoice = "1", FlagLQ = "1", Remark = "Đơn đặt tem QR đợt 1", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OrdOrderSR { OrderSRNoSys = "OSRSYS-2026-002", OrderNo = "ORD-TEM-2026-02", NetworkID = "NET001", OrgID = "ORG001", OrderType = "MOI", CustomerCodeSys = "CTMSYS.KH002", CustomerCode = "KH002", CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình", CustomerContactName = "Lê Đức Hòa", CustomerContactPhone = "0988776655", ct_MST = "5400456789", EstimatedDeliverDate = "2026-12-25", TotalValOrderAppr = 800000m, TotalValOrderApprAfterDiffer = 800000m, TotalValReceivables = 800000m, TotalValPmt = 800000m, TotalValRemain = 0m, OrderStatus = "APPROVE", DeliverStatus = "DELIVERED", PaymentStatus = "PAID", FlagInvoice = "1", FlagLQ = "1", Remark = "Đã duyệt và thanh toán đủ", CreateDTimeUTC = nowUtc, CreateBy = "seed", ApprDTimeUTC = nowUtc, ApprBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();

            db.OrdOrderSRDtls.AddRange(
                new OrdOrderSRDtl { OrderSRNoSys = "OSRSYS-2026-001", OrgID = "ORG001", NetworkID = "NET001", ProductCode = ptCode, ProductName = ptName, UnitCode = "TEM", UnitName = "Tem", QtyOrd = 5000m, QtyAppr = 5000m, UPOrd = 300m, UPAppr = 300m, UPActual = 300m, TPOrd = 1500000m, TPAppr = 1500000m, OrderStatusDtl = "PENDING", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new OrdOrderSRDtl { OrderSRNoSys = "OSRSYS-2026-002", OrgID = "ORG001", NetworkID = "NET001", ProductCode = ptCode, ProductName = ptName, UnitCode = "TEM", UnitName = "Tem", QtyOrd = 2000m, QtyAppr = 2000m, UPOrd = 400m, UPAppr = 400m, UPActual = 400m, TPOrd = 800000m, TPAppr = 800000m, OrderStatusDtl = "APPROVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 11. RenderPdfJobs
        if (!await db.RenderPdfJobs.AnyAsync())
        {
            db.RenderPdfJobs.Add(new RenderPdfJob
            {
                JobCode = "PDF-JOB-001", PdfUrl = "/samples/tem-npk-lamthao.pdf", PageNumber = 1, ImageWidth = 150,
                ImageFormat = "PNG", Status = "RENDERED", OutputPreviewInfo = "150x212px (Trang 1/1)",
                Remark = "Xem trước mẫu tem PDF mặc định", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // 12. RptSvNDExchangePoints (khớp SĐT seed 0903456789 trong StorePoint)
        if (!await db.RptSvNDExchangePoints.AnyAsync())
        {
            db.RptSvNDExchangePoints.Add(new RptSvNDExchangePoint
            {
                ExchangeNo = "EXC-2026-001", OrgID = "ORG001", NetworkID = "NET001", PhoneNumber = "0903456789",
                UserID = "USR-DL-01", ValUsedPoint = 10m, MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát & Hóa chất Lâm Thao",
                CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed", FlagActive = "1",
                Remark = "Đổi quà khởi tạo mùa vụ 2026", ContentType = "EXCHANGE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.RptSvNDExchangePointInstProducts.Add(new RptSvNDExchangePointInstProduct
            {
                ExchangeNo = "EXC-2026-001", ProductCode = "GIFT-AO01", OrgID_PD = "ORG001", NetworkID = "NET001",
                Qty = 1m, ValPoint = 10m, peppdt_ProductCodeUser = "AO-LT", peppdt_ProductName = "Áo bảo hộ Lâm Thao",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.RptSvNDExchangePointInstPrograms.Add(new RptSvNDExchangePointInstProgram
            {
                ExchangeNo = "EXC-2026-001", ProgramNoSys = "LP.SYS.202601", OrgID_PG = "ORG001", NetworkID = "NET001",
                ValPoint = 10m, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
    }
}
