using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<InvoiceImportExcel> InvoiceImportExcels => Set<InvoiceImportExcel>();
    public DbSet<MstGovTaxID> MstGovTaxIDs => Set<MstGovTaxID>();
    public DbSet<MstInvoiceNNTType> MstInvoiceNNTTypes => Set<MstInvoiceNNTType>();
    public DbSet<OSPrdCenterPrdProductID> OSPrdCenterPrdProductIDs => Set<OSPrdCenterPrdProductID>();
    public DbSet<NotificationSetting> NotificationSettings => Set<NotificationSetting>();
    public DbSet<NotificationSettingItem> NotificationSettingItems => Set<NotificationSettingItem>();
    public DbSet<RptInvFInventoryOutFGSum> RptInvFInventoryOutFGSums => Set<RptInvFInventoryOutFGSum>();
    public DbSet<RptInvFInventoryInFGSum> RptInvFInventoryInFGSums => Set<RptInvFInventoryInFGSum>();
    public DbSet<DvpRptStampUserImportErrSum> DvpRptStampUserImportErrSums => Set<DvpRptStampUserImportErrSum>();
    public DbSet<ProductCustomField> ProductCustomFields => Set<ProductCustomField>();
    public DbSet<MstSSCCType> MstSSCCTypes => Set<MstSSCCType>();

    private void OnModelCreatingTurboBWave7(ModelBuilder b)
    {
        b.Entity<InvoiceImportExcel>(e =>
        {
            e.ToTable("InvoiceImportExcels");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode, x.Idx }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstGovTaxID>(e =>
        {
            e.ToTable("MstGovTaxIDs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GovTaxID }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInvoiceNNTType>(e =>
        {
            e.ToTable("MstInvoiceNNTTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceNNTTypeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterPrdProductID>(e =>
        {
            e.ToTable("OSPrdCenterPrdProductIDs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductID }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.SpecCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<NotificationSetting>(e =>
        {
            e.ToTable("NotificationSettings");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<NotificationSettingItem>(e =>
        {
            e.ToTable("NotificationSettingItems");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.SolutionCode, x.TypeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvFInventoryOutFGSum>(e =>
        {
            e.ToTable("RptInvFInventoryOutFGSums");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.PartCode, x.AgentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvFInventoryInFGSum>(e =>
        {
            e.ToTable("RptInvFInventoryInFGSums");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.PartCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpRptStampUserImportErrSum>(e =>
        {
            e.ToTable("DvpRptStampUserImportErrSums");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_SUIENo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ProductCustomField>(e =>
        {
            e.ToTable("ProductCustomFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductCustomFieldCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSSCCType>(e =>
        {
            e.ToTable("MstSSCCTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SSCCType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Migration idempotent cho Turbo-B Wave 7 (SQLite + PostgreSQL).
/// </summary>
public static class TurboBWave7Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""InvoiceImportExcels"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceCode"" TEXT NOT NULL DEFAULT '',
                    ""InvoiceNo"" TEXT NULL, ""FormNo"" TEXT NULL, ""Sign"" TEXT NULL,
                    ""InvoiceStatus"" TEXT NULL, ""MailSentDateTime"" TEXT NULL, ""CustomerNNTBankName"" TEXT NULL,
                    ""Idx"" INTEGER NOT NULL DEFAULT 1,
                    ""InvoiceDateUTC"" TEXT NULL, ""CustomerNNTCode"" TEXT NOT NULL DEFAULT '',
                    ""CustomerNNTName"" TEXT NULL, ""CustomerNNTAddress"" TEXT NULL, ""CustomerNNTBuyerName"" TEXT NULL,
                    ""CustomerMST"" TEXT NULL, ""CustomerNNTPhone"" TEXT NULL, ""CustomerNNTAccNo"" TEXT NULL,
                    ""EmailSend"" TEXT NULL, ""PaymentMethodCode"" TEXT NULL, ""Remark"" TEXT NULL,
                    ""InvoiceCF1"" TEXT NULL, ""InvoiceCF2"" TEXT NULL, ""InvoiceCF3"" TEXT NULL, ""InvoiceCF4"" TEXT NULL, ""InvoiceCF5"" TEXT NULL,
                    ""InvoiceCF6"" TEXT NULL, ""InvoiceCF7"" TEXT NULL, ""InvoiceCF8"" TEXT NULL, ""InvoiceCF9"" TEXT NULL, ""InvoiceCF10"" TEXT NULL,
                    ""SpecCode"" TEXT NOT NULL DEFAULT '', ""SpecName"" TEXT NULL,
                    ""VATRateCode"" TEXT NULL, ""VATRate"" TEXT NOT NULL DEFAULT '10',
                    ""UnitCode"" TEXT NULL, ""UnitName"" TEXT NULL,
                    ""UnitPrice"" TEXT NOT NULL DEFAULT '0', ""Qty"" TEXT NOT NULL DEFAULT '1',
                    ""ValInvoice"" TEXT NOT NULL DEFAULT '0', ""ValTax"" TEXT NOT NULL DEFAULT '0',
                    ""InventoryCode"" TEXT NULL, ""DiscountRate"" TEXT NOT NULL DEFAULT '0', ""ValDiscount"" TEXT NOT NULL DEFAULT '0',
                    ""RemarkDtl"" TEXT NULL,
                    ""InvoiceDCF1"" TEXT NULL, ""InvoiceDCF2"" TEXT NULL, ""InvoiceDCF3"" TEXT NULL, ""InvoiceDCF4"" TEXT NULL, ""InvoiceDCF5"" TEXT NULL,
                    ""ImportResult"" TEXT NULL, ""FlagResult"" TEXT NOT NULL DEFAULT '1'
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvoiceImportExcels_TenantOrgId_InvoiceCode_Idx"" ON ""InvoiceImportExcels"" (""TenantOrgId"", ""InvoiceCode"", ""Idx"");",

                @"CREATE TABLE IF NOT EXISTS ""MstGovTaxIDs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""GovTaxID"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""GovTaxIDParent"" TEXT NULL, ""GovTaxIDBUCode"" TEXT NULL, ""GovTaxIDBUPattern"" TEXT NULL,
                    ""ProvinceCode"" TEXT NULL, ""DistrictCode"" TEXT NULL, ""GovTaxIDLevel"" TEXT NULL,
                    ""GovTaxName"" TEXT NOT NULL DEFAULT '', ""Level"" TEXT NULL, ""Address"" TEXT NULL,
                    ""ContactEmail"" TEXT NULL, ""ContactPhone"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstGovTaxIDs_TenantOrgId_GovTaxID"" ON ""MstGovTaxIDs"" (""TenantOrgId"", ""GovTaxID"");",

                @"CREATE TABLE IF NOT EXISTS ""MstInvoiceNNTTypes"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceNNTTypeCode"" TEXT NOT NULL DEFAULT '',
                    ""Desc"" TEXT NOT NULL DEFAULT '',
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstInvoiceNNTTypes_TenantOrgId_InvoiceNNTTypeCode"" ON ""MstInvoiceNNTTypes"" (""TenantOrgId"", ""InvoiceNNTTypeCode"");",

                @"CREATE TABLE IF NOT EXISTS ""OSPrdCenterPrdProductIDs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""ProductID"" TEXT NOT NULL DEFAULT '', ""SpecCode"" TEXT NOT NULL DEFAULT '',
                    ""PrdCustomFieldCode"" TEXT NULL, ""ProductionDate"" TEXT NULL, ""LOTNo"" TEXT NULL, ""BuyDate"" TEXT NULL,
                    ""SecretNo"" TEXT NULL, ""WarrantyStartDate"" TEXT NULL, ""WarrantyExpiredDate"" TEXT NULL, ""WarrantyDuration"" INTEGER NULL,
                    ""RefNo1"" TEXT NULL, ""RefBiz1"" TEXT NULL, ""RefNo2"" TEXT NULL, ""RefBiz2"" TEXT NULL, ""RefNo3"" TEXT NULL, ""RefBiz3"" TEXT NULL,
                    ""Buyer"" TEXT NULL, ""NetworkProductIDCode"" TEXT NULL, ""ProductIDStatus"" TEXT NULL,
                    ""CustomField1"" TEXT NULL, ""CustomField2"" TEXT NULL, ""CustomField3"" TEXT NULL, ""CustomField4"" TEXT NULL, ""CustomField5"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL, ""FlagExist"" TEXT NULL,
                    ""ms_SpecCode"" TEXT NULL, ""ms_SpecName"" TEXT NULL, ""ms_SpecDesc"" TEXT NULL,
                    ""ppidc_PrdCustomFieldCode"" TEXT NULL, ""ppidc_PrdCustomFieldName"" TEXT NULL,
                    ""mm_ModelCode"" TEXT NULL, ""mb_BrandCode"" TEXT NULL, ""mb_BrandName"" TEXT NULL,
                    ""msp_UnitCode"" TEXT NULL, ""msp_UnitName"" TEXT NULL, ""ms_CustomField1"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OSPrdCenterPrdProductIDs_TenantOrgId_ProductID"" ON ""OSPrdCenterPrdProductIDs"" (""TenantOrgId"", ""ProductID"");",

                @"CREATE TABLE IF NOT EXISTS ""NotificationSettings"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""UserId"" INTEGER NOT NULL DEFAULT 0, ""NetworkId"" INTEGER NOT NULL DEFAULT 0,
                    ""UserCode"" TEXT NOT NULL DEFAULT '', ""Sound"" INTEGER NOT NULL DEFAULT 1, ""Popup"" INTEGER NOT NULL DEFAULT 1,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_NotificationSettings_TenantOrgId_UserCode"" ON ""NotificationSettings"" (""TenantOrgId"", ""UserCode"");",

                @"CREATE TABLE IF NOT EXISTS ""NotificationSettingItems"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""NetworkId"" INTEGER NOT NULL DEFAULT 0, ""UserCode"" TEXT NOT NULL DEFAULT '',
                    ""SolutionCode"" TEXT NOT NULL DEFAULT '', ""SolutionName"" TEXT NOT NULL DEFAULT '',
                    ""TypeCode"" TEXT NOT NULL DEFAULT '', ""Description"" TEXT NULL, ""Enable"" INTEGER NOT NULL DEFAULT 1
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_NotificationSettingItems_TenantOrgId_UserCode_SolutionCode_TypeCode"" ON ""NotificationSettingItems"" (""TenantOrgId"", ""UserCode"", ""SolutionCode"", ""TypeCode"");",

                @"CREATE TABLE IF NOT EXISTS ""RptInvFInventoryOutFGSums"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvCode"" TEXT NOT NULL DEFAULT '', ""DLCode"" TEXT NULL, ""AgentCode"" TEXT NULL, ""AgentName"" TEXT NULL,
                    ""PartCode"" TEXT NOT NULL DEFAULT '', ""PartName"" TEXT NULL, ""TotalQtyOut"" TEXT NOT NULL DEFAULT '0', ""ApprDTimeUTC"" TEXT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS ""RptInvFInventoryInFGSums"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvCode"" TEXT NOT NULL DEFAULT '', ""DLCode"" TEXT NULL,
                    ""PartCode"" TEXT NOT NULL DEFAULT '', ""PartName"" TEXT NULL, ""TotalQtyIn"" TEXT NOT NULL DEFAULT '0', ""ApprDTimeUTC"" TEXT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS ""DvpRptStampUserImportErrSums"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""IF_SUIENo"" TEXT NOT NULL DEFAULT '', ""Qty"" TEXT NOT NULL DEFAULT '0', ""TotalIDNo_User"" TEXT NOT NULL DEFAULT '0',
                    ""ImportDTimeUTC"" TEXT NULL, ""Remark"" TEXT NULL
                );",
                @"CREATE TABLE IF NOT EXISTS ""ProductCustomFields"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""ProductCustomFieldCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""ProductCustomFieldName"" TEXT NOT NULL DEFAULT '', ""DBPhysicalType"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_ProductCustomFields_TenantOrgId_ProductCustomFieldCode"" ON ""ProductCustomFields"" (""TenantOrgId"", ""ProductCustomFieldCode"");",

                @"CREATE TABLE IF NOT EXISTS ""MstSSCCTypes"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""SSCCType"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""SSCCTypeName"" TEXT NOT NULL DEFAULT '', ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstSSCCTypes_TenantOrgId_SSCCType"" ON ""MstSSCCTypes"" (""TenantOrgId"", ""SSCCType"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W7 DDL: " + ex.Message); }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "CREATE TABLE IF NOT EXISTS ministamp.\"InvoiceImportExcels\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvoiceCode\" text NOT NULL DEFAULT '', \"InvoiceNo\" text NULL, \"FormNo\" text NULL, \"Sign\" text NULL, \"InvoiceStatus\" text NULL, \"MailSentDateTime\" text NULL, \"CustomerNNTBankName\" text NULL, \"Idx\" integer NOT NULL DEFAULT 1, \"InvoiceDateUTC\" text NULL, \"CustomerNNTCode\" text NOT NULL DEFAULT '', \"CustomerNNTName\" text NULL, \"CustomerNNTAddress\" text NULL, \"CustomerNNTBuyerName\" text NULL, \"CustomerMST\" text NULL, \"CustomerNNTPhone\" text NULL, \"CustomerNNTAccNo\" text NULL, \"EmailSend\" text NULL, \"PaymentMethodCode\" text NULL, \"Remark\" text NULL, \"InvoiceCF1\" text NULL, \"InvoiceCF2\" text NULL, \"InvoiceCF3\" text NULL, \"InvoiceCF4\" text NULL, \"InvoiceCF5\" text NULL, \"InvoiceCF6\" text NULL, \"InvoiceCF7\" text NULL, \"InvoiceCF8\" text NULL, \"InvoiceCF9\" text NULL, \"InvoiceCF10\" text NULL, \"SpecCode\" text NOT NULL DEFAULT '', \"SpecName\" text NULL, \"VATRateCode\" text NULL, \"VATRate\" numeric NOT NULL DEFAULT 10, \"UnitCode\" text NULL, \"UnitName\" text NULL, \"UnitPrice\" numeric NOT NULL DEFAULT 0, \"Qty\" numeric NOT NULL DEFAULT 1, \"ValInvoice\" numeric NOT NULL DEFAULT 0, \"ValTax\" numeric NOT NULL DEFAULT 0, \"InventoryCode\" text NULL, \"DiscountRate\" numeric NOT NULL DEFAULT 0, \"ValDiscount\" numeric NOT NULL DEFAULT 0, \"RemarkDtl\" text NULL, \"InvoiceDCF1\" text NULL, \"InvoiceDCF2\" text NULL, \"InvoiceDCF3\" text NULL, \"InvoiceDCF4\" text NULL, \"InvoiceDCF5\" text NULL, \"ImportResult\" text NULL, \"FlagResult\" text NOT NULL DEFAULT '1')",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_InvoiceImportExcels_TenantOrgId_InvoiceCode_Idx\" ON ministamp.\"InvoiceImportExcels\" (\"TenantOrgId\", \"InvoiceCode\", \"Idx\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstGovTaxIDs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"GovTaxID\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"GovTaxIDParent\" text NULL, \"GovTaxIDBUCode\" text NULL, \"GovTaxIDBUPattern\" text NULL, \"ProvinceCode\" text NULL, \"DistrictCode\" text NULL, \"GovTaxIDLevel\" text NULL, \"GovTaxName\" text NOT NULL DEFAULT '', \"Level\" text NULL, \"Address\" text NULL, \"ContactEmail\" text NULL, \"ContactPhone\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstGovTaxIDs_TenantOrgId_GovTaxID\" ON ministamp.\"MstGovTaxIDs\" (\"TenantOrgId\", \"GovTaxID\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstInvoiceNNTTypes\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvoiceNNTTypeCode\" text NOT NULL DEFAULT '', \"Desc\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstInvoiceNNTTypes_TenantOrgId_InvoiceNNTTypeCode\" ON ministamp.\"MstInvoiceNNTTypes\" (\"TenantOrgId\", \"InvoiceNNTTypeCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"OSPrdCenterPrdProductIDs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"ProductID\" text NOT NULL DEFAULT '', \"SpecCode\" text NOT NULL DEFAULT '', \"PrdCustomFieldCode\" text NULL, \"ProductionDate\" text NULL, \"LOTNo\" text NULL, \"BuyDate\" text NULL, \"SecretNo\" text NULL, \"WarrantyStartDate\" text NULL, \"WarrantyExpiredDate\" text NULL, \"WarrantyDuration\" integer NULL, \"RefNo1\" text NULL, \"RefBiz1\" text NULL, \"RefNo2\" text NULL, \"RefBiz2\" text NULL, \"RefNo3\" text NULL, \"RefBiz3\" text NULL, \"Buyer\" text NULL, \"NetworkProductIDCode\" text NULL, \"ProductIDStatus\" text NULL, \"CustomField1\" text NULL, \"CustomField2\" text NULL, \"CustomField3\" text NULL, \"CustomField4\" text NULL, \"CustomField5\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"FlagExist\" text NULL, \"ms_SpecCode\" text NULL, \"ms_SpecName\" text NULL, \"ms_SpecDesc\" text NULL, \"ppidc_PrdCustomFieldCode\" text NULL, \"ppidc_PrdCustomFieldName\" text NULL, \"mm_ModelCode\" text NULL, \"mb_BrandCode\" text NULL, \"mb_BrandName\" text NULL, \"msp_UnitCode\" text NULL, \"msp_UnitName\" text NULL, \"ms_CustomField1\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_OSPrdCenterPrdProductIDs_TenantOrgId_ProductID\" ON ministamp.\"OSPrdCenterPrdProductIDs\" (\"TenantOrgId\", \"ProductID\")",
                "CREATE INDEX IF NOT EXISTS \"IX_OSPrdCenterPrdProductIDs_TenantOrgId_SpecCode\" ON ministamp.\"OSPrdCenterPrdProductIDs\" (\"TenantOrgId\", \"SpecCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"NotificationSettings\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"UserId\" bigint NOT NULL DEFAULT 0, \"NetworkId\" bigint NOT NULL DEFAULT 0, \"UserCode\" text NOT NULL DEFAULT '', \"Sound\" boolean NOT NULL DEFAULT true, \"Popup\" boolean NOT NULL DEFAULT true, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_NotificationSettings_TenantOrgId_UserCode\" ON ministamp.\"NotificationSettings\" (\"TenantOrgId\", \"UserCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"NotificationSettingItems\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"NetworkId\" bigint NOT NULL DEFAULT 0, \"UserCode\" text NOT NULL DEFAULT '', \"SolutionCode\" text NOT NULL DEFAULT '', \"SolutionName\" text NOT NULL DEFAULT '', \"TypeCode\" text NOT NULL DEFAULT '', \"Description\" text NULL, \"Enable\" boolean NOT NULL DEFAULT true)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_NotificationSettingItems_TenantOrgId_UserCode_SolutionCode_TypeCode\" ON ministamp.\"NotificationSettingItems\" (\"TenantOrgId\", \"UserCode\", \"SolutionCode\", \"TypeCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptInvFInventoryOutFGSums\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvCode\" text NOT NULL DEFAULT '', \"DLCode\" text NULL, \"AgentCode\" text NULL, \"AgentName\" text NULL, \"PartCode\" text NOT NULL DEFAULT '', \"PartName\" text NULL, \"TotalQtyOut\" numeric NOT NULL DEFAULT 0, \"ApprDTimeUTC\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_RptInvFInventoryOutFGSums_TenantOrgId_InvCode_PartCode_AgentCode\" ON ministamp.\"RptInvFInventoryOutFGSums\" (\"TenantOrgId\", \"InvCode\", \"PartCode\", \"AgentCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"RptInvFInventoryInFGSums\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"InvCode\" text NOT NULL DEFAULT '', \"DLCode\" text NULL, \"PartCode\" text NOT NULL DEFAULT '', \"PartName\" text NULL, \"TotalQtyIn\" numeric NOT NULL DEFAULT 0, \"ApprDTimeUTC\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_RptInvFInventoryInFGSums_TenantOrgId_InvCode_PartCode\" ON ministamp.\"RptInvFInventoryInFGSums\" (\"TenantOrgId\", \"InvCode\", \"PartCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"DvpRptStampUserImportErrSums\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"IF_SUIENo\" text NOT NULL DEFAULT '', \"Qty\" numeric NOT NULL DEFAULT 0, \"TotalIDNo_User\" numeric NOT NULL DEFAULT 0, \"ImportDTimeUTC\" text NULL, \"Remark\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_DvpRptStampUserImportErrSums_TenantOrgId_IF_SUIENo\" ON ministamp.\"DvpRptStampUserImportErrSums\" (\"TenantOrgId\", \"IF_SUIENo\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"ProductCustomFields\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"ProductCustomFieldCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"ProductCustomFieldName\" text NOT NULL DEFAULT '', \"DBPhysicalType\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_ProductCustomFields_TenantOrgId_ProductCustomFieldCode\" ON ministamp.\"ProductCustomFields\" (\"TenantOrgId\", \"ProductCustomFieldCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstSSCCTypes\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"SSCCType\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"SSCCTypeName\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstSSCCTypes_TenantOrgId_SSCCType\" ON ministamp.\"MstSSCCTypes\" (\"TenantOrgId\", \"SSCCType\")"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W7 DDL: " + ex.Message); }
        }
    }
}

public static class TurboBWave7Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        // 1. InvoiceImportExcels
        if (!await db.InvoiceImportExcels.AnyAsync())
        {
            db.InvoiceImportExcels.AddRange(
                new InvoiceImportExcel
                {
                    InvoiceCode = "IMP-2026-001", InvoiceNo = "0000101", FormNo = "01GTKT0/001", Sign = "LT/26E",
                    InvoiceStatus = "ISSUED", Idx = 1, InvoiceDateUTC = today,
                    CustomerNNTCode = "CUS001", CustomerNNTName = "Công ty TNHH Vật tư Nông nghiệp Phú Thọ",
                    CustomerNNTAddress = "Việt Trì, Phú Thọ", CustomerNNTBuyerName = "Nguyễn Văn Hùng",
                    CustomerMST = "2600112233", CustomerNNTPhone = "0912345678", EmailSend = "ketoan@vtphutho.vn",
                    PaymentMethodCode = "TM/CK", Remark = "Import lô hóa đơn phân bón tháng 12",
                    SpecCode = "SP001", SpecName = "Phân bón NPK Lâm Thao 20kg",
                    VATRateCode = "VAT0", VATRate = 0, UnitCode = "BAO", UnitName = "Bao",
                    UnitPrice = 280000, Qty = 50, ValInvoice = 14000000, ValTax = 0,
                    InventoryCode = "KHO-TP-01", ImportResult = "Import & phát hành thành công", FlagResult = "1"
                },
                new InvoiceImportExcel
                {
                    InvoiceCode = "IMP-2026-002", InvoiceNo = "", FormNo = "01GTKT0/001", Sign = "LT/26E",
                    InvoiceStatus = "DRAFT", Idx = 2, InvoiceDateUTC = today,
                    CustomerNNTCode = "CUS002", CustomerNNTName = "Đại lý Hóa chất Miền Bắc",
                    CustomerNNTAddress = "Hà Đông, Hà Nội", CustomerNNTBuyerName = "Trần Thị Lan",
                    CustomerMST = "0105554443", CustomerNNTPhone = "0988776655", EmailSend = "lan@hcmb.vn",
                    PaymentMethodCode = "CK", Remark = "Chờ kiểm tra mã hàng trước khi phát hành",
                    SpecCode = "SP002", SpecName = "Rượu vang Đà Lạt 750ml",
                    VATRateCode = "VAT10", VATRate = 10, UnitCode = "CHAI", UnitName = "Chai",
                    UnitPrice = 185000, Qty = 20, ValInvoice = 3700000, ValTax = 370000,
                    InventoryCode = "KHO-TP-02", ImportResult = "Hợp lệ — sẵn sàng phát hành", FlagResult = "1"
                });
            await db.SaveChangesAsync();
        }

        // 2. MstGovTaxIDs
        if (!await db.MstGovTaxIDs.AnyAsync())
        {
            db.MstGovTaxIDs.AddRange(
                new MstGovTaxID
                {
                    GovTaxID = "10100", NetworkID = "NET001", GovTaxIDParent = "10000",
                    GovTaxIDBUCode = "10100", GovTaxIDBUPattern = "10000.10100",
                    ProvinceCode = "01", DistrictCode = "001", GovTaxIDLevel = "2",
                    GovTaxName = "Chi cục Thuế Khu vực I - Hà Nội", Level = "CHI_CUC",
                    Address = "187 Giảng Võ, Đống Đa, Hà Nội", ContactEmail = "ccthn1@gdt.gov.vn",
                    ContactPhone = "02438512456", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstGovTaxID
                {
                    GovTaxID = "21700", NetworkID = "NET001", GovTaxIDParent = "20000",
                    GovTaxIDBUCode = "21700", GovTaxIDBUPattern = "20000.21700",
                    ProvinceCode = "25", DistrictCode = "230", GovTaxIDLevel = "2",
                    GovTaxName = "Cục Thuế Tỉnh Phú Thọ", Level = "CUC_THUE",
                    Address = "Đường Trần Phú, TP Việt Trì, Phú Thọ", ContactEmail = "ctphutho@gdt.gov.vn",
                    ContactPhone = "02103846711", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstGovTaxID
                {
                    GovTaxID = "70100", NetworkID = "NET001", GovTaxIDParent = "70000",
                    GovTaxIDBUCode = "70100", GovTaxIDBUPattern = "70000.70100",
                    ProvinceCode = "79", DistrictCode = "760", GovTaxIDLevel = "2",
                    GovTaxName = "Cục Thuế TP. Hồ Chí Minh", Level = "CUC_THUE",
                    Address = "63 Vũ Tông Phan, TP Thủ Đức, TP.HCM", ContactEmail = "cthcm@gdt.gov.vn",
                    ContactPhone = "02837702288", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 3. MstInvoiceNNTTypes (TT68 ký hiệu hóa đơn: C26TAA, K26DAA...)
        if (!await db.MstInvoiceNNTTypes.AnyAsync())
        {
            db.MstInvoiceNNTTypes.AddRange(
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "T", Desc = "Hóa đơn điện tử do các doanh nghiệp, tổ chức kinh tế, hộ, cá nhân kinh doanh đăng ký sử dụng với cơ quan thuế", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "D", Desc = "Hóa đơn bán tài sản công và hóa đơn bán hàng dự trữ quốc gia hoặc hóa đơn điện tử đặc thù", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "L", Desc = "Hóa đơn điện tử của cơ quan thuế cấp theo từng lần phát sinh", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "M", Desc = "Hóa đơn điện tử được khởi tạo từ máy tính tiền", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "N", Desc = "Phiếu xuất kho kiêm vận chuyển nội bộ điện tử", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "B", Desc = "Phiếu xuất kho hàng gửi bán đại lý điện tử", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "G", Desc = "Tem, vé, thẻ điện tử là hóa đơn giá trị gia tăng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceNNTType { InvoiceNNTTypeCode = "H", Desc = "Tem, vé, thẻ điện tử là hóa đơn bán hàng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 4. OSPrdCenterPrdProductIDs
        if (!await db.OSPrdCenterPrdProductIDs.AnyAsync())
        {
            db.OSPrdCenterPrdProductIDs.AddRange(
                new OSPrdCenterPrdProductID
                {
                    OrgID = "ORG001", ProductID = "PID-SP001-0001", SpecCode = "SP001",
                    ProductionDate = "2026-01-15", LOTNo = "LOT-2026-01", SecretNo = "SEC-889901",
                    WarrantyStartDate = "2026-02-01", WarrantyExpiredDate = "2027-02-01", WarrantyDuration = 12,
                    Buyer = "Công ty TNHH VTNN Phú Thọ", NetworkProductIDCode = "NET-PID-0001", ProductIDStatus = "ACTIVE",
                    ms_SpecCode = "SP001", ms_SpecName = "Phân bón NPK Lâm Thao 20kg", msp_UnitCode = "BAO", msp_UnitName = "Bao",
                    mb_BrandCode = "LAMTHAO", mb_BrandName = "Supe Lâm Thao", FlagExist = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OSPrdCenterPrdProductID
                {
                    OrgID = "ORG001", ProductID = "PID-SP003-0002", SpecCode = "SP003",
                    ProductionDate = "2026-02-10", LOTNo = "LOT-KR-2026", SecretNo = "SEC-772210",
                    WarrantyStartDate = "2026-03-01", WarrantyExpiredDate = "2028-03-01", WarrantyDuration = 24,
                    Buyer = "Nguyễn Minh Tuấn", NetworkProductIDCode = "NET-PID-0002", ProductIDStatus = "WARRANTY",
                    ms_SpecCode = "SP003", ms_SpecName = "Máy lọc nước Karofi KAQ-U95", msp_UnitCode = "CHI", msp_UnitName = "Chiếc",
                    mb_BrandCode = "KAROFI", mb_BrandName = "Karofi", FlagExist = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 8. NotificationSettings & NotificationSettingItems
        if (!await db.NotificationSettings.AnyAsync())
        {
            db.NotificationSettings.Add(new NotificationSetting
            {
                UserId = 1001, NetworkId = 10001, UserCode = "admin@lamthao.vn",
                Sound = true, Popup = true, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.NotificationSettingItems.AnyAsync())
        {
            db.NotificationSettingItems.AddRange(
                new NotificationSettingItem { NetworkId = 10001, UserCode = "admin@lamthao.vn", SolutionCode = "INBRAND", SolutionName = "InBrand Tem Chống Giả", TypeCode = "STAMP_VERIFY_DOUBT", Description = "Cảnh báo tem nghi ngờ làm giả", Enable = true },
                new NotificationSettingItem { NetworkId = 10001, UserCode = "admin@lamthao.vn", SolutionCode = "INVENTORY", SolutionName = "Quản lý Kho Thành phẩm", TypeCode = "INV_OUT_APPROVE", Description = "Thông báo duyệt phiếu xuất kho", Enable = true },
                new NotificationSettingItem { NetworkId = 10001, UserCode = "admin@lamthao.vn", SolutionCode = "EINVOICE", SolutionName = "Hóa đơn Điện tử", TypeCode = "INVOICE_ISSUED", Description = "Thông báo phát hành hóa đơn thành công", Enable = false },
                new NotificationSettingItem { NetworkId = 10001, UserCode = "admin@lamthao.vn", SolutionCode = "System", SolutionName = "Cảnh báo Hệ thống & Bảo mật", TypeCode = "SYS_LICENSE_EXPIRY", Description = "Nhắc nhở sắp hết hạn License", Enable = true },
                new NotificationSettingItem { NetworkId = 10001, UserCode = "admin@lamthao.vn", SolutionCode = "System", SolutionName = "Đổi mật khẩu & Tài khoản", TypeCode = "SYS_PASSWORD_RESET", Description = "Thông báo đặt lại mật khẩu tài khoản", Enable = true });
            await db.SaveChangesAsync();
        }

        // 9. RptInvFInventoryOutFGSums
        if (!await db.RptInvFInventoryOutFGSums.AnyAsync())
        {
            db.RptInvFInventoryOutFGSums.AddRange(
                new RptInvFInventoryOutFGSum { InvCode = "KHO-TP-01", DLCode = "ORG001", AgentCode = "0106881234", AgentName = "Đại lý VTNN Phú Thọ", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg", TotalQtyOut = 420, ApprDTimeUTC = today },
                new RptInvFInventoryOutFGSum { InvCode = "KHO-TP-02", DLCode = "ORG001", AgentCode = "0312456789", AgentName = "NPP Karofi Miền Bắc", PartCode = "SP003", PartName = "Máy lọc nước Karofi KAQ-U95", TotalQtyOut = 65, ApprDTimeUTC = today });
            await db.SaveChangesAsync();
        }

        // 10. RptInvFInventoryInFGSums
        if (!await db.RptInvFInventoryInFGSums.AnyAsync())
        {
            db.RptInvFInventoryInFGSums.AddRange(
                new RptInvFInventoryInFGSum { InvCode = "KHO-TP-01", DLCode = "ORG001", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg", TotalQtyIn = 1200, ApprDTimeUTC = today },
                new RptInvFInventoryInFGSum { InvCode = "KHO-TP-02", DLCode = "ORG001", PartCode = "SP003", PartName = "Máy lọc nước Karofi KAQ-U95", TotalQtyIn = 150, ApprDTimeUTC = today });
            await db.SaveChangesAsync();
        }

        // 11. DvpRptStampUserImportErrSums
        if (!await db.DvpRptStampUserImportErrSums.AnyAsync())
        {
            db.DvpRptStampUserImportErrSums.AddRange(
                new DvpRptStampUserImportErrSum { IF_SUIENo = "SUIE-2026-001", Qty = 12, TotalIDNo_User = 5000, ImportDTimeUTC = today, Remark = "Trùng Serial 12 tem cuối file CSV" },
                new DvpRptStampUserImportErrSum { IF_SUIENo = "SUIE-2026-002", Qty = 3, TotalIDNo_User = 2500, ImportDTimeUTC = today, Remark = "Sai định dạng mã GS1 3 dòng" });
            await db.SaveChangesAsync();
        }

        // 12a. ProductCustomFields
        if (!await db.ProductCustomFields.AnyAsync())
        {
            db.ProductCustomFields.AddRange(
                new ProductCustomField { OrgID = "ORG001", ProductCustomFieldCode = "CustomField1", NetworkID = "NET001", ProductCustomFieldName = "Số công bố hợp quy", DBPhysicalType = "TEXT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ProductCustomField { OrgID = "ORG001", ProductCustomFieldCode = "CustomField2", NetworkID = "NET001", ProductCustomFieldName = "Ngày kiểm định chất lượng", DBPhysicalType = "DATE", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new ProductCustomField { OrgID = "ORG001", ProductCustomFieldCode = "CustomField3", NetworkID = "NET001", ProductCustomFieldName = "Trọng lượng tịnh (kg)", DBPhysicalType = "NUMBER", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 12b. MstSSCCTypes
        if (!await db.MstSSCCTypes.AnyAsync())
        {
            db.MstSSCCTypes.AddRange(
                new MstSSCCType { SSCCType = "SSCC-PALLET", NetworkID = "NET001", SSCCTypeName = "Mã SSCC theo Pallet GS1-128", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstSSCCType { SSCCType = "SSCC-CARTON", NetworkID = "NET001", SSCCTypeName = "Mã SSCC theo Thùng carton", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
    }
}
