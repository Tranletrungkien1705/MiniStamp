using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<InvInventoryBalanceSerial> InvInventoryBalanceSerials => Set<InvInventoryBalanceSerial>();
    public DbSet<MstWorkShop> MstWorkShops => Set<MstWorkShop>();
    public DbSet<DvpInvStampGeneralBalance> DvpInvStampGeneralBalances => Set<DvpInvStampGeneralBalance>();
    public DbSet<PrmPromotionPrm> PrmPromotionPrms => Set<PrmPromotionPrm>();
    public DbSet<PrmPromotionPrmSpec> PrmPromotionPrmSpecs => Set<PrmPromotionPrmSpec>();
    public DbSet<SysUserLoginLog> SysUserLoginLogs => Set<SysUserLoginLog>();
    public DbSet<MstVATRate> MstVATRates => Set<MstVATRate>();
    public DbSet<MstProvince> MstProvinces => Set<MstProvince>();
    public DbSet<MstDistrict> MstDistricts => Set<MstDistrict>();

    private void OnModelCreatingTurboBWave8(ModelBuilder b)
    {
        b.Entity<InvInventoryBalanceSerial>(e =>
        {
            e.ToTable("InvInventoryBalanceSerials");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode, x.SerialNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstWorkShop>(e =>
        {
            e.ToTable("MstWorkShops");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.WorkShopCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpInvStampGeneralBalance>(e =>
        {
            e.ToTable("DvpInvStampGeneralBalances");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode, x.LotNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrmPromotionPrm>(e =>
        {
            e.ToTable("PrmPromotionPrms");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PRMCodeSys, x.Idx }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrmPromotionPrmSpec>(e =>
        {
            e.ToTable("PrmPromotionPrmSpecs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PRMCodeSys, x.Idx, x.RefCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserLoginLog>(e =>
        {
            e.ToTable("SysUserLoginLogs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.LoginDTimeUTC });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstVATRate>(e =>
        {
            e.ToTable("MstVATRates");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.VATRateCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProvince>(e =>
        {
            e.ToTable("MstProvinces");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDistrict>(e =>
        {
            e.ToTable("MstDistricts");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.DistrictCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Migration idempotent cho Turbo-B Wave 8 (SQLite + PostgreSQL — đủ 100% cột & index).
/// </summary>
public static class TurboBWave8Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                @"CREATE TABLE IF NOT EXISTS ""InvInventoryBalanceSerials"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""OrgID"" TEXT NULL, ""InvCode"" TEXT NOT NULL DEFAULT '',
                    ""ProductCode"" TEXT NOT NULL DEFAULT '', ""SerialNo"" TEXT NOT NULL DEFAULT '',
                    ""NetworkID"" TEXT NULL, ""ProductLotNo"" TEXT NULL,
                    ""RefNo_Type"" TEXT NULL, ""RefNo_PK"" TEXT NULL,
                    ""BlockStatus"" TEXT NULL, ""FlagNG"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvInventoryBalanceSerials_TenantOrgId_InvCode_ProductCode_SerialNo"" ON ""InvInventoryBalanceSerials"" (""TenantOrgId"", ""InvCode"", ""ProductCode"", ""SerialNo"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_InvInventoryBalanceSerials_TenantOrgId_ProductCode"" ON ""InvInventoryBalanceSerials"" (""TenantOrgId"", ""ProductCode"");",

                @"CREATE TABLE IF NOT EXISTS ""MstWorkShops"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""WorkShopCode"" TEXT NOT NULL DEFAULT '', ""OrgID"" TEXT NULL,
                    ""WorkShopName"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""FlagActive"" TEXT NULL, ""FlagInventory"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstWorkShops_TenantOrgId_WorkShopCode"" ON ""MstWorkShops"" (""TenantOrgId"", ""WorkShopCode"");",

                @"CREATE TABLE IF NOT EXISTS ""DvpInvStampGeneralBalances"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""NetworkID"" TEXT NULL, ""OrgID"" TEXT NULL,
                    ""ProductCode"" TEXT NOT NULL DEFAULT '', ""InvCode"" TEXT NOT NULL DEFAULT '',
                    ""InvLocalCode"" TEXT NULL, ""LotNo"" TEXT NULL,
                    ""CreateDTime"" TEXT NULL, ""CreateBy"" TEXT NULL,
                    ""LUDTime"" TEXT NULL, ""LUBy"" TEXT NULL,
                    ""LogLUDTime"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""QtyID"" TEXT NOT NULL DEFAULT '0',
                    ""mp_ProductCode"" TEXT NULL, ""mp_ProductName"" TEXT NULL,
                    ""mp_ProductCodeBase"" TEXT NULL, ""mp_ProductCodeUser"" TEXT NULL,
                    ""mp_UnitCode"" TEXT NULL, ""mp_ValConvert"" TEXT NOT NULL DEFAULT '1',
                    ""mii_InvCode"" TEXT NULL, ""mii_InvName"" TEXT NULL, ""mp_FlagSerial"" TEXT NULL
                );",
                @"CREATE INDEX IF NOT EXISTS ""IX_DvpInvStampGeneralBalances_TenantOrgId_InvCode_ProductCode_LotNo"" ON ""DvpInvStampGeneralBalances"" (""TenantOrgId"", ""InvCode"", ""ProductCode"", ""LotNo"");",

                @"CREATE TABLE IF NOT EXISTS ""PrmPromotionPrms"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""PRMCodeSys"" TEXT NOT NULL DEFAULT '', ""Idx"" INTEGER NOT NULL DEFAULT 1,
                    ""NetworkID"" TEXT NULL, ""Qty"" TEXT NOT NULL DEFAULT '1',
                    ""UPDc"" TEXT NOT NULL DEFAULT '0', ""UPRateDc"" TEXT NOT NULL DEFAULT '0', ""UPDcMax"" TEXT NOT NULL DEFAULT '0',
                    ""ValOrdDc"" TEXT NOT NULL DEFAULT '0', ""ValOrdRateDc"" TEXT NOT NULL DEFAULT '0', ""ValOrdDcMax"" TEXT NOT NULL DEFAULT '0',
                    ""CurrencyCode"" TEXT NULL, ""ExchangeRate"" TEXT NOT NULL DEFAULT '1',
                    ""FlagOverwriteUPSell"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""FlagMulti"" TEXT NULL, ""SetCountOrd"" TEXT NOT NULL DEFAULT '0', ""MapIdx"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_PrmPromotionPrms_TenantOrgId_PRMCodeSys_Idx"" ON ""PrmPromotionPrms"" (""TenantOrgId"", ""PRMCodeSys"", ""Idx"");",

                @"CREATE TABLE IF NOT EXISTS ""PrmPromotionPrmSpecs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""PRMCodeSys"" TEXT NOT NULL DEFAULT '', ""Idx"" INTEGER NOT NULL DEFAULT 1,
                    ""OrgID"" TEXT NULL, ""RefCode"" TEXT NOT NULL DEFAULT '',
                    ""RefType"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL,
                    ""U_RefCode"" TEXT NULL, ""U_RefName"" TEXT NULL,
                    ""U_UnitCode"" TEXT NULL, ""U_VATRateCode"" TEXT NULL, ""U_VATRate"" TEXT NULL,
                    ""MapIdx"" TEXT NULL, ""ProductImagePath"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_PrmPromotionPrmSpecs_TenantOrgId_PRMCodeSys_Idx_RefCode"" ON ""PrmPromotionPrmSpecs"" (""TenantOrgId"", ""PRMCodeSys"", ""Idx"", ""RefCode"");",

                @"CREATE TABLE IF NOT EXISTS ""SysUserLoginLogs"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""UserCode"" TEXT NOT NULL DEFAULT '', ""MST"" TEXT NULL, ""NetworkID"" TEXT NULL,
                    ""IpAddress"" TEXT NULL, ""RememberMe"" INTEGER NOT NULL DEFAULT 0,
                    ""LoginStatus"" TEXT NOT NULL DEFAULT 'SUCCESS',
                    ""RedirectUrl"" TEXT NULL, ""LoginDTimeUTC"" TEXT NULL
                );",
                @"CREATE INDEX IF NOT EXISTS ""IX_SysUserLoginLogs_TenantOrgId_UserCode_LoginDTimeUTC"" ON ""SysUserLoginLogs"" (""TenantOrgId"", ""UserCode"", ""LoginDTimeUTC"");",

                @"CREATE TABLE IF NOT EXISTS ""MstVATRates"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""VATRateCode"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL,
                    ""VATRate"" TEXT NOT NULL DEFAULT '0', ""VATDesc"" TEXT NOT NULL DEFAULT '',
                    ""Remark"" TEXT NULL, ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstVATRates_TenantOrgId_VATRateCode"" ON ""MstVATRates"" (""TenantOrgId"", ""VATRateCode"");",

                @"CREATE TABLE IF NOT EXISTS ""MstProvinces"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""ProvinceCode"" TEXT NOT NULL DEFAULT '', ""ProvinceName"" TEXT NOT NULL DEFAULT '',
                    ""FlagActive"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstProvinces_TenantOrgId_ProvinceCode"" ON ""MstProvinces"" (""TenantOrgId"", ""ProvinceCode"");",

                @"CREATE TABLE IF NOT EXISTS ""MstDistricts"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""TenantOrgId"" TEXT NOT NULL,
                    ""DistrictCode"" TEXT NOT NULL DEFAULT '', ""ProvinceCode"" TEXT NOT NULL DEFAULT '',
                    ""DistrictName"" TEXT NOT NULL DEFAULT '', ""FlagActive"" TEXT NULL,
                    ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL
                );",
                @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstDistricts_TenantOrgId_DistrictCode"" ON ""MstDistricts"" (""TenantOrgId"", ""DistrictCode"");",
                @"CREATE INDEX IF NOT EXISTS ""IX_MstDistricts_TenantOrgId_ProvinceCode"" ON ""MstDistricts"" (""TenantOrgId"", ""ProvinceCode"");"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "CREATE TABLE IF NOT EXISTS ministamp.\"InvInventoryBalanceSerials\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"OrgID\" text NULL, \"InvCode\" text NOT NULL DEFAULT '', \"ProductCode\" text NOT NULL DEFAULT '', \"SerialNo\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"ProductLotNo\" text NULL, \"RefNo_Type\" text NULL, \"RefNo_PK\" text NULL, \"BlockStatus\" text NULL, \"FlagNG\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_InvInventoryBalanceSerials_TenantOrgId_InvCode_ProductCode_SerialNo\" ON ministamp.\"InvInventoryBalanceSerials\" (\"TenantOrgId\", \"InvCode\", \"ProductCode\", \"SerialNo\")",
                "CREATE INDEX IF NOT EXISTS \"IX_InvInventoryBalanceSerials_TenantOrgId_ProductCode\" ON ministamp.\"InvInventoryBalanceSerials\" (\"TenantOrgId\", \"ProductCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstWorkShops\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"WorkShopCode\" text NOT NULL DEFAULT '', \"OrgID\" text NULL, \"WorkShopName\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"FlagActive\" text NULL, \"FlagInventory\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstWorkShops_TenantOrgId_WorkShopCode\" ON ministamp.\"MstWorkShops\" (\"TenantOrgId\", \"WorkShopCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"DvpInvStampGeneralBalances\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"NetworkID\" text NULL, \"OrgID\" text NULL, \"ProductCode\" text NOT NULL DEFAULT '', \"InvCode\" text NOT NULL DEFAULT '', \"InvLocalCode\" text NULL, \"LotNo\" text NULL, \"CreateDTime\" text NULL, \"CreateBy\" text NULL, \"LUDTime\" text NULL, \"LUBy\" text NULL, \"LogLUDTime\" text NULL, \"LogLUBy\" text NULL, \"QtyID\" numeric NOT NULL DEFAULT 0, \"mp_ProductCode\" text NULL, \"mp_ProductName\" text NULL, \"mp_ProductCodeBase\" text NULL, \"mp_ProductCodeUser\" text NULL, \"mp_UnitCode\" text NULL, \"mp_ValConvert\" numeric NOT NULL DEFAULT 1, \"mii_InvCode\" text NULL, \"mii_InvName\" text NULL, \"mp_FlagSerial\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_DvpInvStampGeneralBalances_TenantOrgId_InvCode_ProductCode_LotNo\" ON ministamp.\"DvpInvStampGeneralBalances\" (\"TenantOrgId\", \"InvCode\", \"ProductCode\", \"LotNo\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"PrmPromotionPrms\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"PRMCodeSys\" text NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 1, \"NetworkID\" text NULL, \"Qty\" numeric NOT NULL DEFAULT 1, \"UPDc\" numeric NOT NULL DEFAULT 0, \"UPRateDc\" numeric NOT NULL DEFAULT 0, \"UPDcMax\" numeric NOT NULL DEFAULT 0, \"ValOrdDc\" numeric NOT NULL DEFAULT 0, \"ValOrdRateDc\" numeric NOT NULL DEFAULT 0, \"ValOrdDcMax\" numeric NOT NULL DEFAULT 0, \"CurrencyCode\" text NULL, \"ExchangeRate\" numeric NOT NULL DEFAULT 1, \"FlagOverwriteUPSell\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"FlagMulti\" text NULL, \"SetCountOrd\" numeric NOT NULL DEFAULT 0, \"MapIdx\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_PrmPromotionPrms_TenantOrgId_PRMCodeSys_Idx\" ON ministamp.\"PrmPromotionPrms\" (\"TenantOrgId\", \"PRMCodeSys\", \"Idx\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"PrmPromotionPrmSpecs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"PRMCodeSys\" text NOT NULL DEFAULT '', \"Idx\" integer NOT NULL DEFAULT 1, \"OrgID\" text NULL, \"RefCode\" text NOT NULL DEFAULT '', \"RefType\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL, \"U_RefCode\" text NULL, \"U_RefName\" text NULL, \"U_UnitCode\" text NULL, \"U_VATRateCode\" text NULL, \"U_VATRate\" numeric NULL, \"MapIdx\" text NULL, \"ProductImagePath\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_PrmPromotionPrmSpecs_TenantOrgId_PRMCodeSys_Idx_RefCode\" ON ministamp.\"PrmPromotionPrmSpecs\" (\"TenantOrgId\", \"PRMCodeSys\", \"Idx\", \"RefCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"SysUserLoginLogs\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"UserCode\" text NOT NULL DEFAULT '', \"MST\" text NULL, \"NetworkID\" text NULL, \"IpAddress\" text NULL, \"RememberMe\" boolean NOT NULL DEFAULT false, \"LoginStatus\" text NOT NULL DEFAULT 'SUCCESS', \"RedirectUrl\" text NULL, \"LoginDTimeUTC\" text NULL)",
                "CREATE INDEX IF NOT EXISTS \"IX_SysUserLoginLogs_TenantOrgId_UserCode_LoginDTimeUTC\" ON ministamp.\"SysUserLoginLogs\" (\"TenantOrgId\", \"UserCode\", \"LoginDTimeUTC\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstVATRates\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"VATRateCode\" text NOT NULL DEFAULT '', \"NetworkID\" text NULL, \"VATRate\" numeric NOT NULL DEFAULT 0, \"VATDesc\" text NOT NULL DEFAULT '', \"Remark\" text NULL, \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstVATRates_TenantOrgId_VATRateCode\" ON ministamp.\"MstVATRates\" (\"TenantOrgId\", \"VATRateCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstProvinces\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"ProvinceCode\" text NOT NULL DEFAULT '', \"ProvinceName\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstProvinces_TenantOrgId_ProvinceCode\" ON ministamp.\"MstProvinces\" (\"TenantOrgId\", \"ProvinceCode\")",

                "CREATE TABLE IF NOT EXISTS ministamp.\"MstDistricts\" (\"Id\" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, \"TenantOrgId\" uuid NOT NULL, \"DistrictCode\" text NOT NULL DEFAULT '', \"ProvinceCode\" text NOT NULL DEFAULT '', \"DistrictName\" text NOT NULL DEFAULT '', \"FlagActive\" text NULL, \"LogLUDTimeUTC\" text NULL, \"LogLUBy\" text NULL)",
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_MstDistricts_TenantOrgId_DistrictCode\" ON ministamp.\"MstDistricts\" (\"TenantOrgId\", \"DistrictCode\")",
                "CREATE INDEX IF NOT EXISTS \"IX_MstDistricts_TenantOrgId_ProvinceCode\" ON ministamp.\"MstDistricts\" (\"TenantOrgId\", \"ProvinceCode\")"
            };
            foreach (var sql in statements)
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
    }
}

public static class TurboBWave8Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        // 1. InvInventoryBalanceSerials
        if (!await db.InvInventoryBalanceSerials.AnyAsync())
        {
            db.InvInventoryBalanceSerials.AddRange(
                new InvInventoryBalanceSerial { OrgID = "ORG001", InvCode = "KHO-TP-01", ProductCode = "SP001", SerialNo = "SER-SP001-0001", NetworkID = "NET001", ProductLotNo = "LOT-2026-01", RefNo_Type = "INV_IN", RefNo_PK = "PNK-2026-001", BlockStatus = "0", FlagNG = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvInventoryBalanceSerial { OrgID = "ORG001", InvCode = "KHO-TP-01", ProductCode = "SP001", SerialNo = "SER-SP001-0002", NetworkID = "NET001", ProductLotNo = "LOT-2026-01", RefNo_Type = "INV_IN", RefNo_PK = "PNK-2026-001", BlockStatus = "0", FlagNG = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvInventoryBalanceSerial { OrgID = "ORG001", InvCode = "KHO-TP-02", ProductCode = "SP003", SerialNo = "SER-SP003-0101", NetworkID = "NET001", ProductLotNo = "LOT-KR-2026", RefNo_Type = "INV_IN", RefNo_PK = "PNK-2026-002", BlockStatus = "0", FlagNG = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. MstWorkShops
        if (!await db.MstWorkShops.AnyAsync())
        {
            db.MstWorkShops.AddRange(
                new MstWorkShop { WorkShopCode = "WS-DC01", OrgID = "ORG001", WorkShopName = "Dây chuyền Đóng gói NPK Số 1", NetworkID = "NET001", FlagActive = "1", FlagInventory = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstWorkShop { WorkShopCode = "WS-DC02", OrgID = "ORG001", WorkShopName = "Dây chuyền Chiết chai Vang Đà Lạt", NetworkID = "NET001", FlagActive = "1", FlagInventory = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 3. DvpInvStampGeneralBalances
        if (!await db.DvpInvStampGeneralBalances.AnyAsync())
        {
            db.DvpInvStampGeneralBalances.AddRange(
                new DvpInvStampGeneralBalance { NetworkID = "NET001", OrgID = "ORG001", ProductCode = "SP001", InvCode = "KHO-TP-01", InvLocalCode = "A1-01", LotNo = "LOT-2026-01", CreateDTime = today, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed", LogLUDTime = nowUtc, LogLUBy = "seed", QtyID = 12500, mp_ProductCode = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg", mp_ProductCodeBase = "SP001", mp_ProductCodeUser = "SP001", mp_UnitCode = "BAO", mp_ValConvert = 1, mii_InvCode = "KHO-TP-01", mii_InvName = "Kho Thành Phẩm 01", mp_FlagSerial = "1" },
                new DvpInvStampGeneralBalance { NetworkID = "NET001", OrgID = "ORG001", ProductCode = "SP003", InvCode = "KHO-TP-02", InvLocalCode = "B2-03", LotNo = "LOT-KR-2026", CreateDTime = today, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed", LogLUDTime = nowUtc, LogLUBy = "seed", QtyID = 3400, mp_ProductCode = "SP003", mp_ProductName = "Máy lọc nước Karofi KAQ-U95", mp_ProductCodeBase = "SP003", mp_ProductCodeUser = "SP003", mp_UnitCode = "CHI", mp_ValConvert = 1, mii_InvCode = "KHO-TP-02", mii_InvName = "Kho Thành Phẩm 02", mp_FlagSerial = "1" });
            await db.SaveChangesAsync();
        }

        // 4. PrmPromotionPrms & PrmPromotionPrmSpecs
        var prmCode = await db.Promotions.AsNoTracking().Select(p => p.PRMCodeSys).FirstOrDefaultAsync() ?? "PRM-2026-001";
        if (!await db.PrmPromotionPrms.AnyAsync())
        {
            db.PrmPromotionPrms.AddRange(
                new PrmPromotionPrm { PRMCodeSys = prmCode, Idx = 1, NetworkID = "NET001", Qty = 5, UPDc = 10000, UPRateDc = 0, UPDcMax = 0, ValOrdDc = 0, ValOrdRateDc = 0, ValOrdDcMax = 0, CurrencyCode = "VND", ExchangeRate = 1, FlagOverwriteUPSell = "0", FlagActive = "1", FlagMulti = "0", SetCountOrd = 1, MapIdx = "M1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new PrmPromotionPrm { PRMCodeSys = prmCode, Idx = 2, NetworkID = "NET001", Qty = 10, UPDc = 0, UPRateDc = 5, UPDcMax = 25000, ValOrdDc = 50000, ValOrdRateDc = 0, ValOrdDcMax = 50000, CurrencyCode = "VND", ExchangeRate = 1, FlagOverwriteUPSell = "0", FlagActive = "1", FlagMulti = "1", SetCountOrd = 2, MapIdx = "M2", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.PrmPromotionPrmSpecs.AnyAsync())
        {
            db.PrmPromotionPrmSpecs.AddRange(
                new PrmPromotionPrmSpec { PRMCodeSys = prmCode, Idx = 1, OrgID = "ORG001", RefCode = "SP001", RefType = "PRODUCT", FlagActive = "1", U_RefCode = "SP001", U_RefName = "Phân bón NPK Lâm Thao 20kg", U_UnitCode = "BAO", U_VATRateCode = "VAT0", U_VATRate = 0, MapIdx = "M1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new PrmPromotionPrmSpec { PRMCodeSys = prmCode, Idx = 2, OrgID = "ORG001", RefCode = "SP002", RefType = "PRODUCT", FlagActive = "1", U_RefCode = "SP002", U_RefName = "Rượu vang Đà Lạt 750ml", U_UnitCode = "CHAI", U_VATRateCode = "VAT10", U_VATRate = 10, MapIdx = "M2", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 9. MstVATRates
        if (!await db.MstVATRates.AnyAsync())
        {
            db.MstVATRates.AddRange(
                new MstVATRate { VATRateCode = "KCT", NetworkID = "NET001", VATRate = -1, VATDesc = "Không chịu thuế GTGT", Remark = "KCT", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstVATRate { VATRateCode = "VAT0", NetworkID = "NET001", VATRate = 0, VATDesc = "Thuế suất 0%", Remark = "0%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstVATRate { VATRateCode = "VAT5", NetworkID = "NET001", VATRate = 5, VATDesc = "Thuế suất 5%", Remark = "5%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstVATRate { VATRateCode = "VAT8", NetworkID = "NET001", VATRate = 8, VATDesc = "Thuế suất 8% (Nghị quyết giảm VAT)", Remark = "8%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstVATRate { VATRateCode = "VAT10", NetworkID = "NET001", VATRate = 10, VATDesc = "Thuế suất 10%", Remark = "10%", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 11. MstProvinces & MstDistricts
        if (!await db.MstProvinces.AnyAsync())
        {
            db.MstProvinces.AddRange(
                new MstProvince { ProvinceCode = "01", ProvinceName = "Thành phố Hà Nội", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProvince { ProvinceCode = "25", ProvinceName = "Tỉnh Phú Thọ", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProvince { ProvinceCode = "79", ProvinceName = "Thành phố Hồ Chí Minh", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.MstDistricts.AnyAsync())
        {
            db.MstDistricts.AddRange(
                new MstDistrict { DistrictCode = "001", ProvinceCode = "01", DistrictName = "Quận Ba Đình", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "006", ProvinceCode = "01", DistrictName = "Quận Đống Đa", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "230", ProvinceCode = "25", DistrictName = "Thành phố Việt Trì", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "760", ProvinceCode = "79", DistrictName = "Quận 1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
    }
}
