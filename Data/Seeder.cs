using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MiniStamp.Models;

namespace MiniStamp.Data;

public static class Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await MigrateSqliteAutoAsync(db);
        await MigratePostgresAsync(db);

        if (!await db.Orgs.AnyAsync(o => o.Id == TenantContext.DefaultOrgId))
        {
            db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Demo Stamp", ApiKey = TenantContext.DefaultApiKey });
            await db.SaveChangesAsync();
        }

        if (!await db.Rewards.AnyAsync())
        {
            db.Rewards.AddRange(
                new LotteryReward { Name = "Chúc bạn may mắn lần sau", Weight = 60, IsLose = true, Stock = 0 },
                new LotteryReward { Name = "Voucher 20.000đ", Weight = 25, Stock = 500 },
                new LotteryReward { Name = "Voucher 50.000đ", Weight = 12, Stock = 100 },
                new LotteryReward { Name = "Nạp thẻ 100.000đ", Weight = 3, Stock = 20 });
            await db.SaveChangesAsync();
        }

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        if (!await db.Products.AnyAsync())
        {
            var p1 = new Product
            {
                Code = "SP001", Name = "Phân bón NPK Lâm Thao 20kg", Manufacturer = "Supe Lâm Thao", WarrantyMonths = 0,
                Description = "Phân bón tổng hợp NPK.",
                OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP001", ProductCodeBase = "PRD.SP001", ProductCodeRoot = "PRD.SP001",
                ProductLevelSys = "ROOTPRD", ProductCodeUser = "SP001", ProductType = "PRODUCT", mpt_ProductType = "PRODUCT", mpt_ProductTypeName = "Hàng hóa",
                ProductGrpCode = "GRP.PHANBON", mpg_ProductGrpName = "Phân bón nông nghiệp", BrandCode = "BR.LAMTHAO", mb_BrandName = "Supe Lâm Thao",
                ProductName = "Phân bón NPK Lâm Thao 20kg", ProductNameEN = "NPK Fertilizer Lam Thao 20kg", ProductBarCode = "8936012340011",
                UnitCode = "BAO", ValConvert = 1, VATRateCode = "VAT0", mvat_VATRate = 0, UPBuy = 210000, UPSell = 265000,
                QtyMinSt = 50, QtyEffSt = 200, QtyMaxSt = 1000, FlagSell = "1", FlagBuy = "1", FlagLot = "1", FlagSerial = "0", FlagFG = "1", FlagProduct = "1",
                FlagActive = "1", ProductStd = "TCVN 1078:2018", ProductExpiry = "24 tháng", ProductQuyCach = "Bao 20kg", ProductOrigin = "Việt Nam",
                GTIN = "08936012340011", SSCCType = "SSCC18", Remark = "Sản phẩm chủ lực dán tem QR chống giả.",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            };
            var p2 = new Product
            {
                Code = "SP002", Name = "Rượu vang Đà Lạt 750ml", Manufacturer = "Vang Đà Lạt", WarrantyMonths = 0,
                OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP002", ProductCodeBase = "PRD.SP002", ProductCodeRoot = "PRD.SP002",
                ProductLevelSys = "ROOTPRD", ProductCodeUser = "SP002", ProductType = "PRODUCT", mpt_ProductType = "PRODUCT", mpt_ProductTypeName = "Hàng hóa",
                ProductGrpCode = "GRP.DOUONG", mpg_ProductGrpName = "Đồ uống", BrandCode = "BR.LADOFOODS", mb_BrandName = "Vang Đà Lạt",
                ProductName = "Rượu vang Đà Lạt 750ml", ProductNameEN = "Dalat Red Wine 750ml", ProductBarCode = "8936012340028",
                UnitCode = "CHAI", ValConvert = 1, VATRateCode = "VAT10", mvat_VATRate = 10, UPBuy = 120000, UPSell = 185000,
                QtyMinSt = 20, QtyEffSt = 100, QtyMaxSt = 500, FlagSell = "1", FlagBuy = "1", FlagLot = "1", FlagSerial = "0", FlagFG = "1", FlagProduct = "1",
                FlagActive = "1", ProductStd = "QCVN 6-3:2010/BYT", ProductExpiry = "36 tháng", ProductQuyCach = "Chai thủy tinh 750ml", ProductOrigin = "Đà Lạt, Việt Nam",
                GTIN = "08936012340028", SSCCType = "SSCC18", Remark = "Tem xác thực nắp chai.",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            };
            var p3 = new Product
            {
                Code = "SP003", Name = "Máy lọc nước Karofi", Manufacturer = "Karofi", WarrantyMonths = 24,
                OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP003", ProductCodeBase = "PRD.SP003", ProductCodeRoot = "PRD.SP003",
                ProductLevelSys = "ROOTPRD", ProductCodeUser = "SP003", ProductType = "PRODUCT", mpt_ProductType = "PRODUCT", mpt_ProductTypeName = "Hàng hóa",
                ProductGrpCode = "GRP.GIADUNG", mpg_ProductGrpName = "Điện gia dụng", BrandCode = "BR.KAROFI", mb_BrandName = "Karofi",
                ProductName = "Máy lọc nước Karofi", ProductNameEN = "Karofi RO Water Purifier", ProductBarCode = "8936012340035",
                UnitCode = "CAI", ValConvert = 1, VATRateCode = "VAT10", mvat_VATRate = 10, UPBuy = 4200000, UPSell = 5890000,
                QtyMinSt = 5, QtyEffSt = 30, QtyMaxSt = 150, FlagSell = "1", FlagBuy = "1", FlagLot = "0", FlagSerial = "1", FlagFG = "1", FlagProduct = "1",
                FlagActive = "1", ProductStd = "QCVN 6-1:2010/BYT", ProductExpiry = "Không áp dụng", ProductQuyCach = "Thùng 1 máy", ProductOrigin = "Việt Nam",
                GTIN = "08936012340035", SSCCType = "SSCC18", Remark = "Kích hoạt bảo hành điện tử 24 tháng qua tem QR.",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            };
            db.Products.AddRange(p1, p2, p3);
            await db.SaveChangesAsync();

            // 1 lô tem mẫu 30 tem cho SP001 để demo quét
            var batch = new StampBatch { ProductId = p1.Id, LotNo = "L2026-001", MfgDate = DateTime.Today.AddDays(-10), CreatedBy = "seed", Code = "LOTSEED01", Quantity = 30 };
            for (int i = 0; i < 30; i++)
                batch.Stamps.Add(new Stamp
                {
                    ProductId = p1.Id,
                    QrId = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
                    Pin = Random.Shared.Next(100000, 999999).ToString(),
                    Status = StampStatus.Generated
                });
            db.Batches.Add(batch);
            await db.SaveChangesAsync();
        }
        else
        {
            // Bổ sung cột Mst_Product còn trống trên các bản ghi Product cũ
            var legacy = await db.Products.Where(p => p.ProductCode == null || p.ProductCode == "").ToListAsync();
            foreach (var p in legacy)
            {
                p.OrgID ??= "ORG001";
                p.NetworkID ??= "NET001";
                p.ProductCode = "PRD." + p.Code;
                p.ProductCodeBase ??= p.ProductCode;
                p.ProductCodeRoot ??= p.ProductCode;
                p.ProductCodeUser ??= p.Code;
                p.ProductLevelSys ??= "ROOTPRD";
                p.ProductType ??= "PRODUCT";
                p.ProductName ??= p.Name;
                p.FlagActive ??= "1";
                p.FlagSell ??= "1";
                p.FlagBuy ??= "1";
                p.ValConvert = p.ValConvert <= 0 ? 1 : p.ValConvert;
            }
            if (legacy.Count > 0) await db.SaveChangesAsync();
        }

        if (!await db.Customers.AnyAsync())
        {
            db.Customers.AddRange(
                new MstCustomer
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerCodeSys = "CTMSYS.KH001", CustomerCode = "KH001",
                    CustomerName = "Công ty TNHH Phân phối Minh Phát", CustomerNameEN = "Minh Phat Distribution Co., Ltd",
                    CustomerType = "TOCHUC", mct_CustomerTypeName = "Tổ chức",
                    CustomerGrpCode = "GRP.DAILY", mcg_CustomerGrpName = "Đại lý cấp 1",
                    CustomerSourceCode = "SRC.DIRECT", mcs_CustomerSourceName = "Kinh doanh trực tiếp",
                    CustomerGender = "other", CustomerPhoneNo = "02438551234", CustomerMobilePhone = "0912345678",
                    ProvinceCode = "01", mp_ProvinceName = "Hà Nội", DistrictCode = "005", md_DistrictName = "Cầu Giấy",
                    WardCode = "00166", mw_WardName = "Dịch Vọng", AreaCode = "MB", ma_AreaName = "Miền Bắc",
                    CustomerAddress = "Số 18 Trần Thái Tông, Cầu Giấy, Hà Nội", CustomerEmail = "info@minhphat.vn",
                    CustomerDateOfBirth = "2015-06-15", GovIDType = "GPKD", mg_GovIDTypeName = "Giấy phép KD", GovIDCardNo = "0106881234",
                    BankCode = "VCB", BankName = "Vietcombank Chi nhánh Thăng Long", BankAccountNo = "0491000123456",
                    RepresentName = "Nguyễn Văn Minh", RepresentPosition = "Giám đốc", UserCodeOwner = "kien",
                    ContactName = "Trần Thị Lan", ContactPhone = "0912345679", ContactEmail = "lan.tt@minhphat.vn",
                    Fax = "02438551235", Facebook = "fb.com/minhphatdist",
                    InvoiceCustomerName = "Nguyễn Văn Minh", InvoiceOrgName = "Công ty TNHH Phân phối Minh Phát",
                    MST = "0106881234", TaxCode = "0106881234", InvoiceCustomerAddress = "Số 18 Trần Thái Tông, Cầu Giấy, Hà Nội",
                    InvoiceEmailSend = "ketoan@minhphat.vn", FlagDealer = "1", FlagSupplier = "0", FlagEndUser = "0",
                    FlagShipper = "0", FlagBank = "0", FlagInsurrance = "0", FlagActive = "1", GLN = "8936012340001",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstCustomer
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerCodeSys = "CTMSYS.KH002", CustomerCode = "KH002",
                    CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình", CustomerNameEN = "Hoa Binh Agro Store",
                    CustomerType = "TOCHUC", mct_CustomerTypeName = "Tổ chức",
                    CustomerGrpCode = "GRP.DAILY", mcg_CustomerGrpName = "Đại lý cấp 2",
                    CustomerSourceCode = "SRC.REF", mcs_CustomerSourceName = "Giới thiệu",
                    CustomerGender = "male", CustomerPhoneNo = "02183851122", CustomerMobilePhone = "0988776655",
                    ProvinceCode = "17", mp_ProvinceName = "Hòa Bình", DistrictCode = "148", md_DistrictName = "TP Hòa Bình",
                    WardCode = "04894", mw_WardName = "Phương Lâm", AreaCode = "MB", ma_AreaName = "Miền Bắc",
                    CustomerAddress = "Số 45 Cù Chính Lan, TP Hòa Bình", CustomerEmail = "hoabinhagro@gmail.com",
                    CustomerDateOfBirth = "1982-09-20", GovIDType = "CCCD", mg_GovIDTypeName = "Căn cước công dân", GovIDCardNo = "017082001234",
                    BankCode = "AGR", BankName = "Agribank Hòa Bình", BankAccountNo = "3000205123456",
                    RepresentName = "Lê Đức Hòa", RepresentPosition = "Chủ hộ kinh doanh", UserCodeOwner = "kien",
                    ContactName = "Lê Đức Hòa", ContactPhone = "0988776655", ContactEmail = "hoabinhagro@gmail.com",
                    InvoiceCustomerName = "Lê Đức Hòa", InvoiceOrgName = "HKD Vật tư Nông nghiệp Hòa Bình",
                    MST = "5400456789", TaxCode = "5400456789", InvoiceCustomerAddress = "Số 45 Cù Chính Lan, TP Hòa Bình",
                    InvoiceEmailSend = "hoabinhagro@gmail.com", FlagDealer = "1", FlagSupplier = "1", FlagEndUser = "0",
                    FlagShipper = "0", FlagBank = "0", FlagInsurrance = "0", FlagActive = "1",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstCustomer
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerCodeSys = "CTMSYS.KH003", CustomerCode = "KH003",
                    CustomerName = "Phạm Thị Thu Hương", CustomerNameEN = "Pham Thi Thu Huong",
                    CustomerType = "CANHAN", mct_CustomerTypeName = "Cá nhân",
                    CustomerGrpCode = "GRP.LE", mcg_CustomerGrpName = "Khách lẻ VIP",
                    CustomerSourceCode = "SRC.WEB", mcs_CustomerSourceName = "Website / Quét QR",
                    CustomerGender = "female", CustomerPhoneNo = "", CustomerMobilePhone = "0903456789",
                    ProvinceCode = "79", mp_ProvinceName = "TP Hồ Chí Minh", DistrictCode = "760", md_DistrictName = "Quận 1",
                    WardCode = "26740", mw_WardName = "Bến Nghé", AreaCode = "MN", ma_AreaName = "Miền Nam",
                    CustomerAddress = "12 Lê Lợi, Quận 1, TP HCM", CustomerEmail = "huong.ptt@gmail.com",
                    CustomerDateOfBirth = "1990-03-10", GovIDType = "CCCD", mg_GovIDTypeName = "Căn cước công dân", GovIDCardNo = "079190009876",
                    UserCodeOwner = "admin", ContactName = "Phạm Thị Thu Hương", ContactPhone = "0903456789", ContactEmail = "huong.ptt@gmail.com",
                    FlagDealer = "0", FlagSupplier = "0", FlagEndUser = "1", FlagShipper = "0", FlagBank = "0", FlagInsurrance = "0", FlagActive = "1",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InventoryOutDtls.AnyAsync())
        {
            db.InventoryOutDtls.AddRange(
                new InvFInventoryOutDtl
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001", InvCodeOutActual = "KHO.HN.A01",
                    ListInvCodeOutActual = "KHO.HN.A01", mii_InvCode = "KHO.HN.A01", mii_InvName = "Kho Hà Nội - Kệ A01",
                    ProductCode = "PRD.SP001", ProductCodeRoot = "PRD.SP001", mp_ProductCodeBase = "PRD.SP001",
                    mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ProductType = "PRODUCT", UnitCode = "BAO", ValConvert = 1, QtyInv = 250, QtyTotalOK = 250,
                    Qty = 40, UPOut = 265000, UPOutDesc = 5000, ValOut = 10600000, ValOutDesc = 200000, ValOutAfterDesc = 10400000,
                    FlagLot = "1", FlagSerial = "0", ProductLotNo = "L2026-001", ProductionDate = "2026-03-01", ExpiredDate = "2028-03-01",
                    IF_InvOutStatusDtl = "APPROVE", Remark = "Xuất giao đại lý Minh Phát", LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryOutDtl
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001", InvCodeOutActual = "KHO.HN.B02",
                    ListInvCodeOutActual = "KHO.HN.B02", mii_InvCode = "KHO.HN.B02", mii_InvName = "Kho Hà Nội - Kệ B02",
                    ProductCode = "PRD.SP003", ProductCodeRoot = "PRD.SP003", mp_ProductCodeBase = "PRD.SP003",
                    mp_ProductCodeUser = "SP003", mp_ProductName = "Máy lọc nước Karofi",
                    ProductType = "PRODUCT", UnitCode = "CAI", ValConvert = 1, QtyInv = 30, QtyTotalOK = 30,
                    Qty = 5, UPOut = 5890000, UPOutDesc = 90000, ValOut = 29450000, ValOutDesc = 450000, ValOutAfterDesc = 29000000,
                    FlagLot = "0", FlagSerial = "1", SerialNo = "KRF-2026-0001..0005",
                    IF_InvOutStatusDtl = "APPROVE", Remark = "Kèm tem bảo hành điện tử 24 tháng", LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryOutDtl
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260002", InvCodeOutActual = "KHO.HCM.C01",
                    ListInvCodeOutActual = "KHO.HCM.C01", mii_InvCode = "KHO.HCM.C01", mii_InvName = "Kho TP.HCM - Kệ C01",
                    ProductCode = "PRD.SP002", ProductCodeRoot = "PRD.SP002", mp_ProductCodeBase = "PRD.SP002",
                    mp_ProductCodeUser = "SP002", mp_ProductName = "Rượu vang Đà Lạt 750ml",
                    ProductType = "PRODUCT", UnitCode = "CHAI", ValConvert = 1, QtyInv = 120, QtyTotalOK = 120,
                    Qty = 24, UPOut = 185000, UPOutDesc = 0, ValOut = 4440000, ValOutDesc = 0, ValOutAfterDesc = 4440000,
                    FlagLot = "1", FlagSerial = "0", ProductLotNo = "DL2026-02", ProductionDate = "2026-02-15", ExpiredDate = "2029-02-15",
                    IF_InvOutStatusDtl = "PENDING", Remark = "Xuất đơn hàng mẫu", LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Bẫy #28: EnsureCreatedAsync() là NO-OP khi file SQLite cũ đã tồn tại.
    /// Tự tạo bảng mới chưa có + tự ALTER TABLE ADD COLUMN idempotent cho mọi cột mới trong EF Model.
    /// </summary>
    public static async Task MigrateSqliteAutoAsync(AppDbContext db)
    {
        if (!db.Database.IsSqlite()) return;

        // 1) Tạo các bảng/index chưa tồn tại từ EF CreateScript (bỏ qua câu đã có)
        var script = db.Database.GenerateCreateScript();
        foreach (var raw in script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            var stmt = raw.Replace("CREATE TABLE \"", "CREATE TABLE IF NOT EXISTS \"", StringComparison.OrdinalIgnoreCase)
                          .Replace("CREATE UNIQUE INDEX \"", "CREATE UNIQUE INDEX IF NOT EXISTS \"", StringComparison.OrdinalIgnoreCase)
                          .Replace("CREATE INDEX \"", "CREATE INDEX IF NOT EXISTS \"", StringComparison.OrdinalIgnoreCase);
            try { await db.Database.ExecuteSqlRawAsync(stmt); } catch { }
        }

        // 2) Đồng bộ từng cột còn thiếu trên mọi bảng đang tồn tại (PRAGMA table_info)
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();

        foreach (var et in db.Model.GetEntityTypes())
        {
            var tableName = et.GetTableName();
            if (string.IsNullOrWhiteSpace(tableName)) continue;

            var existingCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"PRAGMA table_info(\"{tableName}\");";
                await using var rdr = await cmd.ExecuteReaderAsync();
                while (await rdr.ReadAsync())
                    existingCols.Add(rdr.GetString(1));
            }
            if (existingCols.Count == 0) continue;

            var storeId = StoreObjectIdentifier.Table(tableName, et.GetSchema());
            foreach (var prop in et.GetProperties())
            {
                var colName = prop.GetColumnName(storeId);
                if (string.IsNullOrWhiteSpace(colName) || existingCols.Contains(colName)) continue;

                var clr = Nullable.GetUnderlyingType(prop.ClrType) ?? prop.ClrType;
                var sqlType = clr == typeof(int) || clr == typeof(long) || clr == typeof(bool) || clr.IsEnum ? "INTEGER"
                    : clr == typeof(decimal) || clr == typeof(double) || clr == typeof(float) ? "TEXT"
                    : "TEXT";
                var defaultClause = prop.IsNullable ? ""
                    : sqlType == "INTEGER" ? " NOT NULL DEFAULT 0"
                    : clr == typeof(decimal) || clr == typeof(double) || clr == typeof(float) ? " NOT NULL DEFAULT '0'"
                    : " NOT NULL DEFAULT ''";
                var alterSql = $"ALTER TABLE \"{tableName}\" ADD COLUMN \"{colName}\" {sqlType}{defaultClause};";
                try { await db.Database.ExecuteSqlRawAsync(alterSql); } catch { }
            }
        }
    }

    private static async Task MigratePostgresAsync(AppDbContext db)
    {
        if (!db.Database.IsNpgsql()) return;
        var def = TenantContext.DefaultOrgId;
        var tables = new[] { "Products", "Batches", "Stamps", "ScanLogs", "Rewards" };
        var sql = new List<string>
        {
            "CREATE TABLE IF NOT EXISTS ministamp.\"Orgs\" (\"Id\" uuid PRIMARY KEY, \"Name\" text NOT NULL DEFAULT '', \"ApiKey\" text NOT NULL DEFAULT '', \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Orgs_ApiKey\" ON ministamp.\"Orgs\" (\"ApiKey\")",
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE ministamp.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");

        // Tạo bảng mới + thêm cột thiếu trên Postgres
        var script = db.Database.GenerateCreateScript();
        foreach (var raw in script.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (string.IsNullOrWhiteSpace(raw)) continue;
            sql.Add(raw);
        }
        foreach (var et in db.Model.GetEntityTypes())
        {
            var tableName = et.GetTableName();
            if (string.IsNullOrWhiteSpace(tableName)) continue;
            var storeId = StoreObjectIdentifier.Table(tableName, et.GetSchema());
            foreach (var prop in et.GetProperties())
            {
                var colName = prop.GetColumnName(storeId);
                if (string.IsNullOrWhiteSpace(colName)) continue;
                var clr = Nullable.GetUnderlyingType(prop.ClrType) ?? prop.ClrType;
                var pgType = clr == typeof(Guid) ? "uuid"
                    : clr == typeof(int) || clr.IsEnum ? "integer"
                    : clr == typeof(long) ? "bigint"
                    : clr == typeof(bool) ? "boolean"
                    : clr == typeof(decimal) ? "numeric"
                    : clr == typeof(DateTime) ? "timestamp without time zone"
                    : "text";
                var pgDefault = prop.IsNullable ? ""
                    : clr == typeof(Guid) ? $" NOT NULL DEFAULT '{def}'"
                    : clr == typeof(int) || clr == typeof(long) || clr == typeof(decimal) || clr.IsEnum ? " NOT NULL DEFAULT 0"
                    : clr == typeof(bool) ? " NOT NULL DEFAULT false"
                    : clr == typeof(DateTime) ? " NOT NULL DEFAULT now()"
                    : " NOT NULL DEFAULT ''";
                sql.Add($"ALTER TABLE ministamp.\"{tableName}\" ADD COLUMN IF NOT EXISTS \"{colName}\" {pgType}{pgDefault}");
            }
        }

        foreach (var s in sql)
            try { await db.Database.ExecuteSqlRawAsync(s); } catch { }
    }
}
