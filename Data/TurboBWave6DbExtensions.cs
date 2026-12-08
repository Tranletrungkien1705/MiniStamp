using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<InvoiceTempInvoice> InvoiceTempInvoices => Set<InvoiceTempInvoice>();
    public DbSet<InvoiceLicense> InvoiceLicenses => Set<InvoiceLicense>();
    public DbSet<MstInvoiceType> MstInvoiceTypes => Set<MstInvoiceType>();
    public DbSet<RptInvoiceInvoiceResultUsed> RptInvoiceInvoiceResultUseds => Set<RptInvoiceInvoiceResultUsed>();
    public DbSet<RptSvRptInvoiceSummary01> RptSvRptInvoiceSummary01s => Set<RptSvRptInvoiceSummary01>();

    private void OnModelCreatingTurboBWave6(ModelBuilder b)
    {
        b.Entity<InvoiceTempInvoice>(e =>
        {
            e.ToTable("InvoiceTempInvoices");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.TInvoiceCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.MST, x.FormNo, x.Sign });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceLicense>(e =>
        {
            e.ToTable("InvoiceLicenses");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MST }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInvoiceType>(e =>
        {
            e.ToTable("MstInvoiceTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvoiceInvoiceResultUsed>(e =>
        {
            e.ToTable("RptInvoiceInvoiceResultUseds");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MST, x.TInvoiceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvRptInvoiceSummary01>(e =>
        {
            e.ToTable("RptSvRptInvoiceSummary01s");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.Month, x.MST, x.FormNo, x.Sign });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Migration idempotent cho Turbo-B Wave 6 (tạo bảng mới nếu DB cũ đã tồn tại).
/// Các cột thiếu được bổ sung tự động bởi Seeder.MigrateSqliteAutoAsync / MigratePostgresAsync.
/// </summary>
public static class TurboBWave6Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""InvoiceTempInvoices"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""TInvoiceCode"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL,
                    ""MST"" TEXT NOT NULL DEFAULT '',
                    ""PaymentMethodCode"" TEXT NULL,
                    ""InvoiceType"" TEXT NOT NULL DEFAULT '01GTKT',
                    ""TInvoiceName"" TEXT NOT NULL DEFAULT '',
                    ""FormNo"" TEXT NOT NULL DEFAULT '',
                    ""Sign"" TEXT NOT NULL DEFAULT '',
                    ""EffDateStart"" TEXT NULL,
                    ""EffDateEnd"" TEXT NULL,
                    ""InvoiceCode"" TEXT NULL,
                    ""NNTName"" TEXT NULL,
                    ""NNTAddress"" TEXT NULL,
                    ""NNTPhone"" TEXT NULL,
                    ""NNTFax"" TEXT NULL,
                    ""NNTEmail"" TEXT NULL,
                    ""NNTWebsite"" TEXT NULL,
                    ""NNTAccNo"" TEXT NULL,
                    ""NNTBankName"" TEXT NULL,
                    ""LogoFilePath"" TEXT NULL,
                    ""TInvoiceBody"" TEXT NULL,
                    ""WatermarkFilePath"" TEXT NULL,
                    ""InvoiceTGroupCode"" TEXT NULL,
                    ""StartInvoiceNo"" TEXT NULL,
                    ""EndInvoiceNo"" TEXT NULL,
                    ""QtyUsed"" TEXT NOT NULL DEFAULT '0',
                    ""LastInvoiceNo"" TEXT NULL,
                    ""LastInvoiceDateUTC"" TEXT NULL,
                    ""CreateDTimeUTC"" TEXT NULL,
                    ""CreateBy"" TEXT NULL,
                    ""LUDTimeUTC"" TEXT NULL,
                    ""LUBy"" TEXT NULL,
                    ""Remark"" TEXT NULL,
                    ""TInvoiceStatus"" TEXT NULL,
                    ""FlagActive"" TEXT NULL,
                    ""UpdQtyInvoiceNoDTimeUTC"" TEXT NULL,
                    ""UpdQtyInvoiceBy"" TEXT NULL,
                    ""IssuedDTimeUTC"" TEXT NULL,
                    ""Issuedby"" TEXT NULL,
                    ""InActiveDTimeUTC"" TEXT NULL,
                    ""InActiveBy"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL,
                    ""LogLUBy"" TEXT NULL,
                    ""TInvoiceFilePathXML"" TEXT NULL,
                    ""mgtid_GovTaxID"" TEXT NULL,
                    ""mgtid_GovTaxName"" TEXT NULL,
                    ""mit_InvoiceType"" TEXT NULL,
                    ""mit_InvoiceTypeName"" TEXT NULL,
                    ""itg_InvoiceTGroupCode"" TEXT NULL,
                    ""itg_Spec_Prd_Type"" TEXT NULL,
                    ""itg_InvoiceTGroupName"" TEXT NULL,
                    ""itg_VATType"" TEXT NULL,
                    ""itg_TTType"" TEXT NULL
                );",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_InvoiceTempInvoices_TenantOrgId_TInvoiceCode\" ON \"InvoiceTempInvoices\" (\"TenantOrgId\", \"TInvoiceCode\");",
                @"CREATE TABLE IF NOT EXISTS ""InvoiceLicenses"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""MST"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL,
                    ""TotalQty"" TEXT NOT NULL DEFAULT '0',
                    ""TotalQtyIssued"" TEXT NOT NULL DEFAULT '0',
                    ""TotalQtyUsed"" TEXT NOT NULL DEFAULT '0',
                    ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL,
                    ""LogLUBy"" TEXT NULL,
                    ""Qty"" TEXT NOT NULL DEFAULT '0'
                );",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_InvoiceLicenses_TenantOrgId_MST\" ON \"InvoiceLicenses\" (\"TenantOrgId\", \"MST\");",
                @"CREATE TABLE IF NOT EXISTS ""MstInvoiceTypes"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""InvoiceType"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL,
                    ""InvoiceTypeName"" TEXT NOT NULL DEFAULT '',
                    ""Remark"" TEXT NULL,
                    ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL,
                    ""LogLUBy"" TEXT NULL,
                    ""TTType"" TEXT NULL
                );",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstInvoiceTypes_TenantOrgId_InvoiceType\" ON \"MstInvoiceTypes\" (\"TenantOrgId\", \"InvoiceType\");",
                @"CREATE TABLE IF NOT EXISTS ""RptInvoiceInvoiceResultUseds"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""MST"" TEXT NOT NULL DEFAULT '',
                    ""ReportDTimeFrom"" TEXT NULL,
                    ""ReportDTimeTo"" TEXT NULL,
                    ""TInvoiceCode"" TEXT NOT NULL DEFAULT '',
                    ""InvoiceType"" TEXT NOT NULL DEFAULT '',
                    ""InvoiceTypeName"" TEXT NULL,
                    ""FormNo"" TEXT NOT NULL DEFAULT '',
                    ""Sign"" TEXT NOT NULL DEFAULT '',
                    ""K1_TongSo"" TEXT NOT NULL DEFAULT '0',
                    ""K1_BeginPeriod_Start"" TEXT NULL,
                    ""K1_BeginPeriod_End"" TEXT NULL,
                    ""K1_InPeriod_Start"" TEXT NULL,
                    ""K1_InPeriod_End"" TEXT NULL,
                    ""K2_TongSo_Start"" TEXT NULL,
                    ""K2_TongSo_End"" TEXT NULL,
                    ""K2_Total"" TEXT NOT NULL DEFAULT '0',
                    ""K2_TotalUsed"" TEXT NOT NULL DEFAULT '0',
                    ""K2_TotalDel"" TEXT NOT NULL DEFAULT '0',
                    ""K2_ListInvoiceNoDel"" TEXT NULL,
                    ""K3_EndPeriod_Start"" TEXT NULL,
                    ""K3_EndPeriod_End"" TEXT NULL,
                    ""K3_EndPeriod_Remain"" TEXT NOT NULL DEFAULT '0'
                );",
                @"CREATE TABLE IF NOT EXISTS ""RptSvRptInvoiceSummary01s"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""Month"" TEXT NOT NULL DEFAULT '',
                    ""MST"" TEXT NOT NULL DEFAULT '',
                    ""FormNo"" TEXT NOT NULL DEFAULT '',
                    ""Sign"" TEXT NOT NULL DEFAULT '',
                    ""InvoiceType"" TEXT NOT NULL DEFAULT '',
                    ""NNTFullName"" TEXT NULL,
                    ""NNTAddress"" TEXT NULL,
                    ""StartInvoiceNo"" TEXT NULL,
                    ""EndInvoiceNo"" TEXT NULL,
                    ""TotalIssued"" TEXT NOT NULL DEFAULT '0',
                    ""InvoiceNoFrom"" TEXT NULL,
                    ""InvoiceNoTo"" TEXT NULL,
                    ""InvoiceTotal"" TEXT NOT NULL DEFAULT '0',
                    ""TotalUsed"" TEXT NOT NULL DEFAULT '0',
                    ""TotalDel"" TEXT NOT NULL DEFAULT '0',
                    ""ListInvoiceNoDel"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL,
                    ""LogLUBy"" TEXT NULL
                );"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W6 DDL: " + ex.Message); }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ministamp.""InvoiceTempInvoices"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""TenantOrgId"" uuid NOT NULL,
                    ""TInvoiceCode"" text NOT NULL DEFAULT '',
                    ""NetworkID"" text NULL,
                    ""MST"" text NOT NULL DEFAULT '',
                    ""PaymentMethodCode"" text NULL,
                    ""InvoiceType"" text NOT NULL DEFAULT '01GTKT',
                    ""TInvoiceName"" text NOT NULL DEFAULT '',
                    ""FormNo"" text NOT NULL DEFAULT '',
                    ""Sign"" text NOT NULL DEFAULT '',
                    ""EffDateStart"" text NULL,
                    ""EffDateEnd"" text NULL,
                    ""InvoiceCode"" text NULL,
                    ""NNTName"" text NULL,
                    ""NNTAddress"" text NULL,
                    ""NNTPhone"" text NULL,
                    ""NNTFax"" text NULL,
                    ""NNTEmail"" text NULL,
                    ""NNTWebsite"" text NULL,
                    ""NNTAccNo"" text NULL,
                    ""NNTBankName"" text NULL,
                    ""LogoFilePath"" text NULL,
                    ""TInvoiceBody"" text NULL,
                    ""WatermarkFilePath"" text NULL,
                    ""InvoiceTGroupCode"" text NULL,
                    ""StartInvoiceNo"" text NULL,
                    ""EndInvoiceNo"" text NULL,
                    ""QtyUsed"" numeric NOT NULL DEFAULT 0,
                    ""LastInvoiceNo"" text NULL,
                    ""LastInvoiceDateUTC"" text NULL,
                    ""CreateDTimeUTC"" text NULL,
                    ""CreateBy"" text NULL,
                    ""LUDTimeUTC"" text NULL,
                    ""LUBy"" text NULL,
                    ""Remark"" text NULL,
                    ""TInvoiceStatus"" text NULL,
                    ""FlagActive"" text NULL,
                    ""UpdQtyInvoiceNoDTimeUTC"" text NULL,
                    ""UpdQtyInvoiceBy"" text NULL,
                    ""IssuedDTimeUTC"" text NULL,
                    ""Issuedby"" text NULL,
                    ""InActiveDTimeUTC"" text NULL,
                    ""InActiveBy"" text NULL,
                    ""LogLUDTimeUTC"" text NULL,
                    ""LogLUBy"" text NULL,
                    ""TInvoiceFilePathXML"" text NULL,
                    ""mgtid_GovTaxID"" text NULL,
                    ""mgtid_GovTaxName"" text NULL,
                    ""mit_InvoiceType"" text NULL,
                    ""mit_InvoiceTypeName"" text NULL,
                    ""itg_InvoiceTGroupCode"" text NULL,
                    ""itg_Spec_Prd_Type"" text NULL,
                    ""itg_InvoiceTGroupName"" text NULL,
                    ""itg_VATType"" text NULL,
                    ""itg_TTType"" text NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvoiceTempInvoices_TenantOrgId_TInvoiceCode"" ON ministamp.""InvoiceTempInvoices"" (""TenantOrgId"", ""TInvoiceCode"");",
                @"ALTER TABLE ministamp.""InvoiceTempInvoices"" ADD COLUMN IF NOT EXISTS ""LastInvoiceNo"" text NULL;",
                @"ALTER TABLE ministamp.""InvoiceTempInvoices"" ADD COLUMN IF NOT EXISTS ""LastInvoiceDateUTC"" text NULL;",
                @"CREATE TABLE IF NOT EXISTS ministamp.""InvoiceLicenses"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""TenantOrgId"" uuid NOT NULL,
                    ""MST"" text NOT NULL DEFAULT '',
                    ""NetworkID"" text NULL,
                    ""TotalQty"" numeric NOT NULL DEFAULT 0,
                    ""TotalQtyIssued"" numeric NOT NULL DEFAULT 0,
                    ""TotalQtyUsed"" numeric NOT NULL DEFAULT 0,
                    ""FlagActive"" text NULL,
                    ""LogLUDTimeUTC"" text NULL,
                    ""LogLUBy"" text NULL,
                    ""Qty"" numeric NOT NULL DEFAULT 0
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvoiceLicenses_TenantOrgId_MST"" ON ministamp.""InvoiceLicenses"" (""TenantOrgId"", ""MST"");",
                @"CREATE TABLE IF NOT EXISTS ministamp.""MstInvoiceTypes"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""TenantOrgId"" uuid NOT NULL,
                    ""InvoiceType"" text NOT NULL DEFAULT '',
                    ""NetworkID"" text NULL,
                    ""InvoiceTypeName"" text NOT NULL DEFAULT '',
                    ""Remark"" text NULL,
                    ""FlagActive"" text NULL,
                    ""LogLUDTimeUTC"" text NULL,
                    ""LogLUBy"" text NULL,
                    ""TTType"" text NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstInvoiceTypes_TenantOrgId_InvoiceType"" ON ministamp.""MstInvoiceTypes"" (""TenantOrgId"", ""InvoiceType"");",
                @"CREATE TABLE IF NOT EXISTS ministamp.""RptInvoiceInvoiceResultUseds"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""TenantOrgId"" uuid NOT NULL,
                    ""MST"" text NOT NULL DEFAULT '',
                    ""ReportDTimeFrom"" text NULL,
                    ""ReportDTimeTo"" text NULL,
                    ""TInvoiceCode"" text NOT NULL DEFAULT '',
                    ""InvoiceType"" text NOT NULL DEFAULT '',
                    ""InvoiceTypeName"" text NULL,
                    ""FormNo"" text NOT NULL DEFAULT '',
                    ""Sign"" text NOT NULL DEFAULT '',
                    ""K1_TongSo"" numeric NOT NULL DEFAULT 0,
                    ""K1_BeginPeriod_Start"" text NULL,
                    ""K1_BeginPeriod_End"" text NULL,
                    ""K1_InPeriod_Start"" text NULL,
                    ""K1_InPeriod_End"" text NULL,
                    ""K2_TongSo_Start"" text NULL,
                    ""K2_TongSo_End"" text NULL,
                    ""K2_Total"" numeric NOT NULL DEFAULT 0,
                    ""K2_TotalUsed"" numeric NOT NULL DEFAULT 0,
                    ""K2_TotalDel"" numeric NOT NULL DEFAULT 0,
                    ""K2_ListInvoiceNoDel"" text NULL,
                    ""K3_EndPeriod_Start"" text NULL,
                    ""K3_EndPeriod_End"" text NULL,
                    ""K3_EndPeriod_Remain"" numeric NOT NULL DEFAULT 0
                );",
                @"CREATE TABLE IF NOT EXISTS ministamp.""RptSvRptInvoiceSummary01s"" (
                    ""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
                    ""TenantOrgId"" uuid NOT NULL,
                    ""Month"" text NOT NULL DEFAULT '',
                    ""MST"" text NOT NULL DEFAULT '',
                    ""FormNo"" text NOT NULL DEFAULT '',
                    ""Sign"" text NOT NULL DEFAULT '',
                    ""InvoiceType"" text NOT NULL DEFAULT '',
                    ""NNTFullName"" text NULL,
                    ""NNTAddress"" text NULL,
                    ""StartInvoiceNo"" text NULL,
                    ""EndInvoiceNo"" text NULL,
                    ""TotalIssued"" numeric NOT NULL DEFAULT 0,
                    ""InvoiceNoFrom"" text NULL,
                    ""InvoiceNoTo"" text NULL,
                    ""InvoiceTotal"" numeric NOT NULL DEFAULT 0,
                    ""TotalUsed"" numeric NOT NULL DEFAULT 0,
                    ""TotalDel"" numeric NOT NULL DEFAULT 0,
                    ""ListInvoiceNoDel"" text NULL,
                    ""LogLUDTimeUTC"" text NULL,
                    ""LogLUBy"" text NULL
                );"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W6 DDL: " + ex.Message); }
        }
    }
}

public static class TurboBWave6Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var monthCur = DateTime.UtcNow.ToString("yyyy-MM");

        // 1. MstInvoiceTypes (phục vụ Rpt_InvoiceInvoice_ResultUsed & LoadInvoiceTypeByTTType)
        if (!await db.MstInvoiceTypes.AnyAsync())
        {
            db.MstInvoiceTypes.AddRange(
                new MstInvoiceType { InvoiceType = "01GTKT", NetworkID = "NET001", InvoiceTypeName = "Hóa đơn giá trị gia tăng", TTType = "TT32", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceType { InvoiceType = "02GTTT", NetworkID = "NET001", InvoiceTypeName = "Hóa đơn bán hàng", TTType = "TT32", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInvoiceType { InvoiceType = "03XKNB", NetworkID = "NET001", InvoiceTypeName = "Phiếu xuất kho kiêm vận chuyển nội bộ", TTType = "TT68", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. InvoiceLicenses (phục vụ Home/License.cshtml)
        if (!await db.InvoiceLicenses.AnyAsync())
        {
            db.InvoiceLicenses.AddRange(
                new InvoiceLicense
                {
                    MST = "0106881234", NetworkID = "NET001",
                    TotalQty = 1000, TotalQtyIssued = 500, TotalQtyUsed = 128, Qty = 872,
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvoiceLicense
                {
                    MST = "0312456789", NetworkID = "NET001",
                    TotalQty = 500, TotalQtyIssued = 200, TotalQtyUsed = 42, Qty = 458,
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 3. InvoiceTempInvoices (phục vụ Home/License, ViewInvoice, ViewInvoice1VAT, ViewInvoiceMultiPage)
        if (!await db.InvoiceTempInvoices.AnyAsync())
        {
            db.InvoiceTempInvoices.AddRange(
                new InvoiceTempInvoice
                {
                    TInvoiceCode = "TINV-01GTKT-2026", NetworkID = "NET001", MST = "0106881234",
                    PaymentMethodCode = "TM/CK", InvoiceType = "01GTKT",
                    TInvoiceName = "Hóa đơn GTGT 1VAT Chuẩn Lâm Thao",
                    FormNo = "01GTKT0/001", Sign = "LT/26E",
                    EffDateStart = "2026-01-01", EffDateEnd = "2026-12-31",
                    NNTName = "CÔNG TY CỔ PHẦN SUPE PHỐT PHÁT VÀ HÓA CHẤT LÂM THAO",
                    NNTAddress = "Khu 9, Thị trấn Lâm Thao, Huyện Lâm Thao, Tỉnh Phú Thọ",
                    NNTPhone = "02103825139", NNTEmail = "admin@lamthao.vn", NNTAccNo = "12010000123456", NNTBankName = "BIDV Phú Thọ",
                    InvoiceTGroupCode = "TGP.1VAT.01", StartInvoiceNo = "1", EndInvoiceNo = "500", QtyUsed = 128,
                    TInvoiceStatus = "ISSUED", FlagActive = "1",
                    mgtid_GovTaxID = "10100", mgtid_GovTaxName = "Cục Thuế Tỉnh Phú Thọ",
                    mit_InvoiceType = "01GTKT", mit_InvoiceTypeName = "Hóa đơn giá trị gia tăng",
                    itg_InvoiceTGroupCode = "TGP.1VAT.01", itg_InvoiceTGroupName = "Mẫu 1VAT Chuẩn",
                    itg_Spec_Prd_Type = "SPEC", itg_VATType = "1VAT", itg_TTType = "TT32",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", IssuedDTimeUTC = nowUtc, Issuedby = "seed",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvoiceTempInvoice
                {
                    TInvoiceCode = "TINV-02GTTT-2026", NetworkID = "NET001", MST = "0312456789",
                    PaymentMethodCode = "CK", InvoiceType = "02GTTT",
                    TInvoiceName = "Hóa đơn Bán hàng Nhiều Trang Karofi",
                    FormNo = "02GTTT0/001", Sign = "KR/26E",
                    EffDateStart = "2026-01-01", EffDateEnd = "2026-12-31",
                    NNTName = "CÔNG TY CỔ PHẦN TẬP ĐOÀN KAROFI",
                    NNTAddress = "Tòa nhà Karofi, Quốc lộ 5, Văn Lâm, Hưng Yên",
                    NNTPhone = "02435558899", NNTEmail = "mn@karofi.vn", NNTAccNo = "19020000998877", NNTBankName = "Techcombank",
                    InvoiceTGroupCode = "TGP.NVAT.01", StartInvoiceNo = "1", EndInvoiceNo = "200", QtyUsed = 42,
                    TInvoiceStatus = "ISSUED", FlagActive = "1",
                    mgtid_GovTaxID = "10700", mgtid_GovTaxName = "Cục Thuế Tỉnh Hưng Yên",
                    mit_InvoiceType = "02GTTT", mit_InvoiceTypeName = "Hóa đơn bán hàng",
                    itg_InvoiceTGroupCode = "TGP.NVAT.01", itg_InvoiceTGroupName = "Mẫu nhiều trang",
                    itg_Spec_Prd_Type = "SPEC", itg_VATType = "NVAT", itg_TTType = "TT68",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", IssuedDTimeUTC = nowUtc, Issuedby = "seed",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 4. RptInvoiceInvoiceResultUseds (phục vụ Report/Rpt_InvoiceInvoice_ResultUsed.cshtml)
        if (!await db.RptInvoiceInvoiceResultUseds.AnyAsync())
        {
            db.RptInvoiceInvoiceResultUseds.AddRange(
                new RptInvoiceInvoiceResultUsed
                {
                    MST = "0106881234",
                    ReportDTimeFrom = $"{DateTime.UtcNow.Year}-01-01",
                    ReportDTimeTo = $"{DateTime.UtcNow.Year}-12-31",
                    TInvoiceCode = "TINV-01GTKT-2026",
                    InvoiceType = "01GTKT",
                    InvoiceTypeName = "Hóa đơn giá trị gia tăng",
                    FormNo = "01GTKT0/001",
                    Sign = "LT/26E",
                    K1_TongSo = 500,
                    K1_BeginPeriod_Start = "0000001",
                    K1_BeginPeriod_End = "0000300",
                    K1_InPeriod_Start = "0000301",
                    K1_InPeriod_End = "0000500",
                    K2_TongSo_Start = "0000001",
                    K2_TongSo_End = "0000128",
                    K2_Total = 128,
                    K2_TotalUsed = 125,
                    K2_TotalDel = 3,
                    K2_ListInvoiceNoDel = "0000045; 0000089; 0000112",
                    K3_EndPeriod_Start = "0000129",
                    K3_EndPeriod_End = "0000500",
                    K3_EndPeriod_Remain = 372
                },
                new RptInvoiceInvoiceResultUsed
                {
                    MST = "0312456789",
                    ReportDTimeFrom = $"{DateTime.UtcNow.Year}-01-01",
                    ReportDTimeTo = $"{DateTime.UtcNow.Year}-12-31",
                    TInvoiceCode = "TINV-02GTTT-2026",
                    InvoiceType = "02GTTT",
                    InvoiceTypeName = "Hóa đơn bán hàng",
                    FormNo = "02GTTT0/001",
                    Sign = "KR/26E",
                    K1_TongSo = 200,
                    K1_BeginPeriod_Start = "0000001",
                    K1_BeginPeriod_End = "0000200",
                    K1_InPeriod_Start = "",
                    K1_InPeriod_End = "",
                    K2_TongSo_Start = "0000001",
                    K2_TongSo_End = "0000042",
                    K2_Total = 42,
                    K2_TotalUsed = 40,
                    K2_TotalDel = 2,
                    K2_ListInvoiceNoDel = "0000014; 0000033",
                    K3_EndPeriod_Start = "0000043",
                    K3_EndPeriod_End = "0000200",
                    K3_EndPeriod_Remain = 158
                });
            await db.SaveChangesAsync();
        }

        // 5. RptSvRptInvoiceSummary01s (phục vụ WebAdmin Report/RptSv_Rpt_InvoiceSummary_01.cshtml)
        if (!await db.RptSvRptInvoiceSummary01s.AnyAsync())
        {
            db.RptSvRptInvoiceSummary01s.AddRange(
                new RptSvRptInvoiceSummary01
                {
                    Month = monthCur,
                    MST = "0106881234",
                    FormNo = "01GTKT0/001",
                    Sign = "LT/26E",
                    InvoiceType = "01GTKT",
                    NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                    NNTAddress = "Thị trấn Lâm Thao, Phú Thọ",
                    StartInvoiceNo = "0000001",
                    EndInvoiceNo = "0000500",
                    TotalIssued = 500,
                    InvoiceNoFrom = "0000001",
                    InvoiceNoTo = "0000128",
                    InvoiceTotal = 128,
                    TotalUsed = 125,
                    TotalDel = 3,
                    ListInvoiceNoDel = "0000045; 0000089; 0000112",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                },
                new RptSvRptInvoiceSummary01
                {
                    Month = monthCur,
                    MST = "0312456789",
                    FormNo = "02GTTT0/001",
                    Sign = "KR/26E",
                    InvoiceType = "02GTTT",
                    NNTFullName = "Công ty Cổ phần Tập đoàn Karofi",
                    NNTAddress = "Quốc lộ 5, Văn Lâm, Hưng Yên",
                    StartInvoiceNo = "0000001",
                    EndInvoiceNo = "0000200",
                    TotalIssued = 200,
                    InvoiceNoFrom = "0000001",
                    InvoiceNoTo = "0000042",
                    InvoiceTotal = 42,
                    TotalUsed = 40,
                    TotalDel = 2,
                    ListInvoiceNoDel = "0000014; 0000033",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }
    }
}
