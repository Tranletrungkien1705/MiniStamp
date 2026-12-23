using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MiniStamp.Models;

namespace MiniStamp.Data;

public static class Seeder
{
    private static string BuildProductThumb(string code, string label, string accentHex)
    {
        var safeCode = System.Security.SecurityElement.Escape(code) ?? "";
        var safeLabel = System.Security.SecurityElement.Escape(label) ?? "";
        var svg = $"<svg xmlns='http://www.w3.org/2000/svg' width='240' height='160' viewBox='0 0 240 160'><rect width='240' height='160' rx='14' fill='#f8fafc'/><rect x='8' y='8' width='224' height='144' rx='10' fill='{accentHex}' fill-opacity='0.10' stroke='{accentHex}' stroke-opacity='0.35' stroke-width='2'/><rect x='22' y='22' width='64' height='22' rx='6' fill='{accentHex}'/><text x='54' y='37' text-anchor='middle' font-family='Segoe UI,Arial,sans-serif' font-size='11' font-weight='800' fill='#ffffff'>{safeCode}</text><text x='120' y='92' text-anchor='middle' font-family='Segoe UI,Arial,sans-serif' font-size='14' font-weight='700' fill='#0f172a'>{safeLabel}</text><text x='120' y='118' text-anchor='middle' font-family='Segoe UI,Arial,sans-serif' font-size='11' fill='#475569'>VinaCore QR Shield</text></svg>";
        return "data:image/svg+xml;utf8," + Uri.EscapeDataString(svg);
    }

    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await VinaCore.Data.VinaEfSchemaHealer.EnsureSchemaAsync(db);
        await TurboBWave5Migration.EnsureSchemaAsync(db);
        await TurboBWave6Migration.EnsureSchemaAsync(db);
        await TurboBWave7Migration.EnsureSchemaAsync(db);
        await TurboBWave8Migration.EnsureSchemaAsync(db);
        await TurboBWave9Migration.EnsureSchemaAsync(db);
        await TurboBWave10Migration.EnsureSchemaAsync(db);
        await TurboBWave11Migration.EnsureSchemaAsync(db);
        await Wave13Migration.EnsureSchemaAsync(db);
        await InBrandGapMigration.EnsureSchemaAsync(db);
        await EnterpriseTraceAuditMigration.EnsureSchemaAsync(db);
        await MigrateSqliteAutoAsync(db);
        await MigratePostgresAsync(db);

        if (!await db.Orgs.AnyAsync(o => o.Id == TenantContext.DefaultOrgId))
        {
            db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Demo Stamp", ApiKey = TenantContext.SeedKey(TenantContext.DefaultApiKey) });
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
                ProductImagePathList = BuildProductThumb("SP001", "NPK Lam Thao 20kg", "#00703c"),
                ProductIntro = "Phân bón NPK Lâm Thao tổng hợp chất lượng cao, hỗ trợ truy xuất & chống giả tem QR.",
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
                ProductImagePathList = BuildProductThumb("SP002", "Vang Da Lat 750ml", "#7c2d12"),
                ProductIntro = "Rượu vang Đà Lạt 750ml chính hãng — tích hợp tem xác thực nắp chai.",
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
                ProductImagePathList = BuildProductThumb("SP003", "Karofi RO", "#0369a1"),
                ProductIntro = "Máy lọc nước Karofi chính hãng — bảo hành điện tử 24 tháng qua tem QR.",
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

        // ── Wave 2 Seed: PrmPromotionProductPrdPrices ──
        if (!await db.PromotionProducts.AnyAsync())
        {
            db.PromotionProducts.AddRange(
                new PrmPromotionProductPrdPrice
                {
                    OrgID = "ORG001", PRMCodeSys = "PRMSYS.2026.01", PRMCode = "KM-MUAXUAN-2026",
                    PRMMainType = "GIAMGIA_SP", PRMPrdType = "TANGKEM",
                    ProductCode = "PRD.SP001", ProductCodeUser = "SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                    UnitCode = "BAO", VATRateCode = "VAT0", VATRate = 0, Idx = 1, MapIdx = 1,
                    RefCode = "PRD.SP001", RefType = "PRODUCT", Qty = 1,
                    UPDc = 15000, UPRateDc = 0, UPDcMax = 15000,
                    ValOrdDc = 0, ValOrdRateDc = 0, ValOrdDcMax = 0,
                    CurrencyCode = "VND", ExchangeRate = 1, FlagOverwriteUPSell = "0", FlagActive = "1",
                    ValPrice = 265000, CommissionRate = 3.5m,
                    ProductImagePath = "/images/npk-20kg.png", ProductImagePathList = "/images/npk-20kg.png",
                    PrdPriceCode = "BG.DAILY.2026", CmsPolicyCodeSys = "CMS.2026.01"
                },
                new PrmPromotionProductPrdPrice
                {
                    OrgID = "ORG001", PRMCodeSys = "PRMSYS.2026.01", PRMCode = "KM-MUAXUAN-2026",
                    PRMMainType = "GIAMGIA_SP", PRMPrdType = "GIAMGIA",
                    ProductCode = "PRD.SP002", ProductCodeUser = "SP002", ProductName = "Rượu vang Đà Lạt 750ml",
                    UnitCode = "CHAI", VATRateCode = "VAT10", VATRate = 10, Idx = 2, MapIdx = 1,
                    RefCode = "PRD.SP002", RefType = "PRODUCT", Qty = 2,
                    UPDc = 0, UPRateDc = 10, UPDcMax = 25000,
                    ValOrdDc = 50000, ValOrdRateDc = 5, ValOrdDcMax = 200000,
                    CurrencyCode = "VND", ExchangeRate = 1, FlagOverwriteUPSell = "0", FlagActive = "1",
                    ValPrice = 185000, CommissionRate = 5m,
                    ProductImagePath = "/images/vang-dalat.png", ProductImagePathList = "/images/vang-dalat.png",
                    PrdPriceCode = "BG.DAILY.2026", CmsPolicyCodeSys = "CMS.2026.01"
                },
                new PrmPromotionProductPrdPrice
                {
                    OrgID = "ORG001", PRMCodeSys = "PRMSYS.2026.02", PRMCode = "KM-BAOHANH-QR",
                    PRMMainType = "TANG_SP", PRMPrdType = "TANGKEM",
                    ProductCode = "GRP.GIADUNG", ProductCodeUser = "GRP.GIADUNG", ProductName = "Nhóm Điện gia dụng (mở rộng theo nhóm)",
                    UnitCode = "CAI", VATRateCode = "VAT10", VATRate = 10, Idx = 1, MapIdx = 1,
                    RefCode = "GRP.GIADUNG", RefType = "PRODUCTGROUP", Qty = 1,
                    UPDc = 0, UPRateDc = 8, UPDcMax = 500000,
                    ValOrdDc = 0, ValOrdRateDc = 0, ValOrdDcMax = 0,
                    CurrencyCode = "VND", ExchangeRate = 1, FlagOverwriteUPSell = "1", FlagActive = "1",
                    ValPrice = 5890000, CommissionRate = 4m,
                    ProductImagePath = "/images/karofi.png", ProductImagePathList = "/images/karofi.png",
                    PrdPriceCode = "BG.LE.2026", CmsPolicyCodeSys = "CMS.2026.02"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 2 Seed: TempPrintTemps ──
        if (!await db.PrintTemps.AnyAsync())
        {
            db.PrintTemps.AddRange(
                new TempPrintTemp
                {
                    PrintTempCode = "TMP.QR40X30.001", PrintTempCodeUser = "TMP-NPK-40X30",
                    NetworkID = "NET001", OrgID = "ORG001", DVSDNNTName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                    PrintTempName = "Mẫu tem QR chống giả NPK 40x30mm", PrintTempDesc = "Tem phủ cào mã PIN dán miệng bao NPK 20kg",
                    PrintTempType = "TEM", mptt_PrintTempType = "TEM", mptt_PrintTempTypeName = "Tem dán trực tiếp sản phẩm",
                    BusinessType = "NONGNGHIEP", mbt_BusinessType = "NONGNGHIEP", mbt_BusinessTypeName = "Nông nghiệp - Phân bón",
                    TempType = "TEM40X30", mttp_TempType = "TEM40X30", mttp_TempTypeName = "Tem chữ nhật 40x30 mm",
                    NNTName = "Supe Lâm Thao", FlagPIN = "1", StampMaterial = "Decal vỡ chống bóc",
                    GlueType = "Keo acrylic chịu ẩm", ManufactureType = "Cán màng + Phủ cào bạc",
                    StampType = "Cuộn 5.000 tem", PrintInkType = "Mực UV chống phai",
                    ImageUrl = "/images/tem-npk-40x30.png", ImageUrlName = "tem-npk-40x30.png",
                    TempFilePath = "/files/tem-npk-40x30.pdf", TempFileName = "tem-npk-40x30.pdf",
                    PrintTempParent = "GRP.TEM.QR", PrintTempBUCode = "X", PrintTempBUPattern = "X", PrintTempLevel = 1,
                    LQRefNo = "SP001", LQRefNoSys = "PRD.SP001", LQOrgID = "ORG001",
                    t_mpf_UPSell = 450, FlagUsed = "1", FlagActive = "1", PrintTempStatus = "APPROVE",
                    Remark = "Mẫu tem chuẩn vụ Đông Xuân 2026",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    ApprBy = "seed", ApprDTimeUTC = nowUtc, LastUsedDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new TempPrintTemp
                {
                    PrintTempCode = "TMP.QR25X25.002", PrintTempCodeUser = "TMP-KAROFI-25X25",
                    NetworkID = "NET001", OrgID = "ORG001", DVSDNNTName = "Công ty CP Tập đoàn Karofi",
                    PrintTempName = "Mẫu tem bảo hành điện tử 25x25mm", PrintTempDesc = "Tem QR kích hoạt bảo hành 24 tháng",
                    PrintTempType = "TEM", mptt_PrintTempType = "TEM", mptt_PrintTempTypeName = "Tem dán trực tiếp sản phẩm",
                    BusinessType = "GIADUNG", mbt_BusinessType = "GIADUNG", mbt_BusinessTypeName = "Điện gia dụng",
                    TempType = "TEM25X25", mttp_TempType = "TEM25X25", mttp_TempTypeName = "Tem vuông 25x25 mm",
                    NNTName = "Karofi", FlagPIN = "0", StampMaterial = "Decal xi bạc chống nước",
                    GlueType = "Keo bám kim loại", ManufactureType = "Bế vuông góc bo tròn",
                    StampType = "Tờ A4 48 tem", PrintInkType = "Mực nhiệt Resin",
                    ImageUrl = "/images/tem-karofi-25x25.png", ImageUrlName = "tem-karofi-25x25.png",
                    TempFilePath = "/files/tem-karofi-25x25.pdf", TempFileName = "tem-karofi-25x25.pdf",
                    PrintTempParent = "GRP.TEM.BH", PrintTempBUCode = "X", PrintTempBUPattern = "X", PrintTempLevel = 1,
                    LQRefNo = "SP003", LQRefNoSys = "PRD.SP003", LQOrgID = "ORG001",
                    t_mpf_UPSell = 380, FlagUsed = "0", FlagActive = "1", PrintTempStatus = "PENDING",
                    Remark = "Chờ duyệt in đợt 2",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 2 Seed: InvFInventoryOuts (Master phiếu xuất kho ghép nối Wave 1 InvFInventoryOutDtls) ──
        if (!await db.InventoryOuts.AnyAsync())
        {
            db.InventoryOuts.AddRange(
                new InvFInventoryOut
                {
                    IF_InvOutNo = "PXK20260001", NetworkID = "NET001", OrgID = "ORG001",
                    InvOutType = "XUATBAN", miot_InvOutType = "XUATBAN", miot_InvOutTypeName = "Xuất bán đại lý",
                    InvCodeOut = "KHO.HN", mii_InvCode = "KHO.HN", mii_InvName = "Kho tổng Hà Nội",
                    CustomerCode = "KH001", mct_CustomerCode = "KH001", mct_CustomerCodeSys = "CTMSYS.KH001",
                    mct_CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    RefNo = "SO-2026-0001", RefNoSys = "SYS.SO.20260001", RefType = "ORDERSO",
                    OrderNo = "SO-2026-0001", OrderNoSys = "SYS.SO.20260001", OrderType = "ORDERSO",
                    UseReceive = "Nguyễn Văn Minh",
                    TotalValOut = 40050000, TotalValOutDesc = 650000, TotalValOutAfterDesc = 39400000,
                    ProfileStatus = "DONE", IF_InvOutStatus = "APPROVE",
                    Remark = "Xuất giao đại lý Minh Phát đợt 1",
                    InvFCFOutCode01 = "EXP-VN-001", InvFCFOutCode02 = "CONT-HN-8821", InvFCFOutCode03 = "29C-556.78",
                    ShippingCustomerCode = "VANTAI.MB01", ShippingAreaCode = "MB", AreaCode = "MB",
                    FlagCallInBrand = "1", FlagNotify = "1",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    ApprBy = "seed", ApprDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryOut
                {
                    IF_InvOutNo = "PXK20260002", NetworkID = "NET001", OrgID = "ORG001",
                    InvOutType = "XUATMAU", miot_InvOutType = "XUATMAU", miot_InvOutTypeName = "Xuất đơn hàng mẫu",
                    InvCodeOut = "KHO.HCM", mii_InvCode = "KHO.HCM", mii_InvName = "Kho miền Nam TP.HCM",
                    CustomerCode = "KH003", mct_CustomerCode = "KH003", mct_CustomerCodeSys = "CTMSYS.KH003",
                    mct_CustomerName = "Phạm Thị Thu Hương",
                    RefNo = "SO-2026-0002", RefNoSys = "SYS.SO.20260002", RefType = "ORDERSO",
                    UseReceive = "Phạm Thị Thu Hương",
                    TotalValOut = 4440000, TotalValOutDesc = 0, TotalValOutAfterDesc = 4440000,
                    ProfileStatus = "NEW", IF_InvOutStatus = "PENDING",
                    Remark = "Xuất đơn hàng mẫu — chờ duyệt",
                    InvFCFOutCode03 = "51D-234.56",
                    ShippingCustomerCode = "VANTAI.MN02", ShippingAreaCode = "MN", AreaCode = "MN",
                    FlagCallInBrand = "0", FlagNotify = "1",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 2 Seed: InvFInventoryIns (Master phiếu nhập kho) ──
        if (!await db.InventoryIns.AnyAsync())
        {
            db.InventoryIns.AddRange(
                new InvFInventoryIn
                {
                    IF_InvInNo = "PNK20260001", IF_InvInNo_User = "NK-LAMTHAO-001",
                    NetworkID = "NET001", OrgID = "ORG001",
                    InvInType = "NHAPSX", miit_InvInType = "NHAPSX", miit_InvInTypeName = "Nhập kho thành phẩm sản xuất",
                    InvCodeIn = "KHO.HN", mii_InvCode = "KHO.HN", mii_InvName = "Kho tổng Hà Nội",
                    InvInDTime = nowUtc, CustomerCode = "KH002",
                    mct_CustomerCode = "KH002", mct_CustomerCodeSys = "CTMSYS.KH002", mct_CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    AreaCode = "MB", RefNo = "PO-2026-0001", RefNoSys = "SYS.PO.20260001", RefType = "ORDERPO",
                    InvoiceNo = "HD0001234", UserDeliver = "Lê Đức Hòa",
                    TotalValIn = 52500000, TotalValInDesc = 500000, TotalValInAfterDesc = 52000000,
                    FlagQR = "1", IF_InvInStatus = "APPROVE",
                    Remark = "Nhập lô phân bón NPK Lâm Thao đã dán tem QR",
                    InvFCFInCode01 = "HDKT-2026-01", InvFCFInCode02 = "CONT-LT-009", InvFCFInCode03 = "19C-112.23",
                    su_UserCode_Create = "seed", su_UserName_Create = "Hệ thống Seed",
                    CreateBy = "seed", CreateDTime = nowUtc, CreateDTimeUTC = nowUtc,
                    LUBy = "seed", LUDTime = nowUtc, LUDTimeUTC = nowUtc,
                    ApprBy = "seed", ApprDTime = nowUtc, ApprDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTime = nowUtc, LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryIn
                {
                    IF_InvInNo = "PNK20260002", IF_InvInNo_User = "NK-KAROFI-002",
                    NetworkID = "NET001", OrgID = "ORG001",
                    InvInType = "NHAPMUA", miit_InvInType = "NHAPMUA", miit_InvInTypeName = "Nhập mua hàng hóa",
                    InvCodeIn = "KHO.HCM", mii_InvCode = "KHO.HCM", mii_InvName = "Kho miền Nam TP.HCM",
                    InvInDTime = nowUtc, CustomerCode = "KH001",
                    mct_CustomerCode = "KH001", mct_CustomerCodeSys = "CTMSYS.KH001", mct_CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    AreaCode = "MN", RefNo = "PO-2026-0002", RefNoSys = "SYS.PO.20260002", RefType = "ORDERPO",
                    UserDeliver = "Trần Thị Lan",
                    TotalValIn = 126000000, TotalValInDesc = 1000000, TotalValInAfterDesc = 125000000,
                    FlagQR = "1", IF_InvInStatus = "PENDING",
                    Remark = "Nhập máy lọc nước Karofi chờ kiểm tra Serial + duyệt",
                    InvFCFInCode01 = "HDKT-2026-02", InvFCFInCode03 = "51C-778.90",
                    su_UserCode_Create = "seed", su_UserName_Create = "Hệ thống Seed",
                    CreateBy = "seed", CreateDTime = nowUtc, CreateDTimeUTC = nowUtc,
                    LUBy = "seed", LUDTime = nowUtc, LUDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTime = nowUtc, LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 3 Seed: MstNNTs (Đơn vị / NNT) ──
        if (!await db.MstNNTs.AnyAsync())
        {
            db.MstNNTs.AddRange(
                new MstNNT
                {
                    MST = "0106881234", OrgID = "ORG001", NetworkID = "NET001",
                    NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                    MSTParent = "0100100001", MSTBUCode = "X", MSTBUPattern = "X", MSTLevel = "1",
                    ProvinceCode = "25", mp_ProvinceCode = "25", mp_ProvinceName = "Phú Thọ",
                    DistrictCode = "237", md_DistrictCode = "237", md_DistrictName = "Huyện Lâm Thao",
                    DLCode = "DL.MB.01", DealerType = "NCC",
                    NNTAddress = "Khu Phương Lai, Thị trấn Lâm Thao, Phú Thọ",
                    NNTMobile = "0912345678", NNTPhone = "02103825139", NNTFax = "02103825125",
                    PresentBy = "Phạm Thanh Tùng", NNTPosition = "Tổng Giám đốc",
                    BusinessRegNo = "2600108456", PresentIDNo = "025075001234", PresentIDType = "CCCD",
                    GovTaxID = "2500", mgt_GovTaxID = "2500", mgt_GovTaxName = "Cục Thuế tỉnh Phú Thọ",
                    ContactName = "Nguyễn Thu Hà", ContactPhone = "0988112233", ContactEmail = "contact@lamthao.vn",
                    Website = "https://lamthao.vn",
                    CANumber = "5401001122334455", CAOrg = "VNPT-CA",
                    CAEffDTimeUTCStart = "2025-01-01 00:00:00", CAEffDTimeUTCEnd = "2028-01-01 00:00:00",
                    PackageCode = "PKG-ENTERPRISE", CreatedDate = "2026-01-01", CreateDTime = nowUtc, CreateBy = "seed",
                    AccNo = "12010000123456", AccHolder = "Cong ty CP Supe Phot phat Lam Thao", BankName = "BIDV Phú Thọ",
                    BizType = "CTCP", BizFieldCode = "HOA_CHAT", BizSizeCode = "LON",
                    RegisterStatus = "APPROVE", TCTStatus = "ACTIVE", FlagActive = "1",
                    DepartmentCode = "PB.CNTT", DepartmentName = "Phòng Công nghệ thông tin",
                    QtyLicense = 10000, LogoFilePath = "/images/logo-lamthao.png", LogoFilePathName = "logo-lamthao.png",
                    OrgIDSln = "SLN.ORG001", TplNWType = "ETEM_V2", ELTSMSTId = "ELT-0106881234",
                    GLN = "8936012340000", ma_AreaName = "Miền Bắc", SolutionCode = "VINACORE",
                    Remark = "Đơn vị chủ quản phát hành tem chống giả",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstNNT
                {
                    MST = "0312456789", OrgID = "ORG002", NetworkID = "NET001",
                    NNTFullName = "Chi nhánh Miền Nam - Công ty CP Tập đoàn Karofi",
                    MSTParent = "0106881234", MSTBUCode = "X", MSTBUPattern = "X", MSTLevel = "2",
                    ProvinceCode = "79", mp_ProvinceCode = "79", mp_ProvinceName = "TP Hồ Chí Minh",
                    DistrictCode = "760", md_DistrictCode = "760", md_DistrictName = "Quận 1",
                    DLCode = "DL.MN.01", DealerType = "NPP",
                    NNTAddress = "Số 88 Nguyễn Du, Quận 1, TP Hồ Chí Minh",
                    NNTMobile = "0903456789", NNTPhone = "02838221234",
                    PresentBy = "Trần Quốc Bảo", NNTPosition = "Giám đốc chi nhánh",
                    BusinessRegNo = "0312456789-001", PresentIDNo = "079082004567", PresentIDType = "CCCD",
                    GovTaxID = "7901", mgt_GovTaxID = "7901", mgt_GovTaxName = "Chi cục Thuế Quận 1",
                    ContactName = "Lê Minh Anh", ContactPhone = "0903456780", ContactEmail = "mn@karofi.vn",
                    Website = "https://karofi.com",
                    CANumber = "5402009988776655", CAOrg = "Viettel-CA",
                    CAEffDTimeUTCStart = "2025-06-01 00:00:00", CAEffDTimeUTCEnd = "2027-06-01 00:00:00",
                    PackageCode = "PKG-PRO", CreatedDate = "2026-02-01", CreateDTime = nowUtc, CreateBy = "seed",
                    AccNo = "0071000998877", AccHolder = "CN Mien Nam Karofi", BankName = "Vietcombank TP HCM",
                    BizType = "CTCP", BizFieldCode = "GIA_DUNG", BizSizeCode = "VUA",
                    RegisterStatus = "APPROVE", TCTStatus = "ACTIVE", FlagActive = "1",
                    QtyLicense = 5000, GLN = "8936056780001", ma_AreaName = "Miền Nam", SolutionCode = "VINACORE",
                    Remark = "Chi nhánh phân phối khu vực phía Nam",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 3 Seed: OSPrdCenterMstSpecs (Danh mục hàng hóa / thông số kỹ thuật) ──
        if (!await db.MstSpecs.AnyAsync())
        {
            db.MstSpecs.AddRange(
                new OSPrdCenterMstSpec
                {
                    OrgID = "ORG001", NetworkID = "NET001", SpecCode = "SPEC.NPK.20KG", NetworkSpecCode = "NET.NPK.20KG",
                    SpecName = "Phân bón NPK 16-16-8 Lâm Thao 20kg", SpecDesc = "Bao PP dệt chống ẩm, có lớp lót PE, dán tem QR chống giả",
                    ModelCode = "MDL.NPK20", mm_ModelCode = "MDL.NPK20",
                    SpecType1 = "PHANBON", mst1_SpecType1 = "PHANBON", mst1_SpecType1Name = "Phân bón vô cơ",
                    SpecType2 = "NPK", mst2_SpecType2 = "NPK", mst2_SpecType2Name = "Phân bón NPK hỗn hợp",
                    Color = "Xanh lá - Trắng", FlagHasSerial = "0", FlagHasLOT = "1",
                    DefaultUnitCode = "BAO", StandardUnitCode = "KG",
                    mb_BrandCode = "BR.LAMTHAO", mb_BrandName = "Supe Lâm Thao",
                    msp_UnitCode = "BAO", msp_UnitName = "Bao 20kg", msp_BuyPrice = 210000, msp_SellPrice = 265000,
                    CustomField1 = "N 16% - P2O5 16% - K2O 8%", CustomField2 = "TCVN 1078:2018",
                    FlagActive = "1", FlagExist = "1", Remark = "Chuẩn sản phẩm xuất kho kèm tem PIN",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new OSPrdCenterMstSpec
                {
                    OrgID = "ORG001", NetworkID = "NET001", SpecCode = "SPEC.KRF.RO10", NetworkSpecCode = "NET.KRF.RO10",
                    SpecName = "Máy lọc nước Karofi Optimus Plus 10 lõi", SpecDesc = "Tủ kính cường lực, kích hoạt bảo hành điện tử bằng mã QR",
                    ModelCode = "MDL.KRF10", mm_ModelCode = "MDL.KRF10",
                    SpecType1 = "GIADUNG", mst1_SpecType1 = "GIADUNG", mst1_SpecType1Name = "Thiết bị lọc nước",
                    SpecType2 = "RO", mst2_SpecType2 = "RO", mst2_SpecType2Name = "Máy lọc nước RO",
                    Color = "Đen - Xám titan", FlagHasSerial = "1", FlagHasLOT = "0",
                    DefaultUnitCode = "CAI", StandardUnitCode = "CAI",
                    mb_BrandCode = "BR.KAROFI", mb_BrandName = "Karofi",
                    msp_UnitCode = "CAI", msp_UnitName = "Cái", msp_BuyPrice = 4200000, msp_SellPrice = 5890000,
                    CustomField1 = "10 lõi Smax", CustomField2 = "Bảo hành 36 tháng",
                    FlagActive = "1", FlagExist = "1", Remark = "Quản lý theo Serial + QR bảo hành",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 3 Seed: PrmPromotions (Chương trình khuyến mãi) ──
        if (!await db.Promotions.AnyAsync())
        {
            db.Promotions.AddRange(
                new PrmPromotion
                {
                    PRMCodeSys = "PRMSYS.2026.01", PRMCode = "KM-MUAXUAN-2026",
                    OrgID = "ORG001", NetworkID = "NET001",
                    PRMMainType = "PRODUCT", mprmmt_PRMMainType = "PRODUCT", mprmmt_PRMMainTypeName = "Khuyến mãi theo sản phẩm",
                    PRMPrdType = "PRODUCTUPDCBYQTY", mprmpt_PRMPrmType = "PRODUCTUPDCBYQTY", mprmpt_PRMPrmTypeName = "Giảm đơn giá theo số lượng mua",
                    PRMName = "Ưu đãi đại lý Vụ Xuân 2026", BudgetVal = 500000000,
                    EffDTimeStart = "2026-01-01", EffDTimeEnd = "2026-12-31",
                    FlagParallel = "1", FlagMulti = "1", FlagAllOrg = "1", FlagAllUserCode = "1", FlagAllCustomerGrp = "1",
                    PRMStatus = "ACTIVE", FlagShow = "1", Remark = "Áp dụng cho NPK Lâm Thao & Vang Đà Lạt",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new PrmPromotion
                {
                    PRMCodeSys = "PRMSYS.2026.02", PRMCode = "KM-BAOHANH-QR",
                    OrgID = "ORG001", NetworkID = "NET001",
                    PRMMainType = "PRODUCT", mprmmt_PRMMainType = "PRODUCT", mprmmt_PRMMainTypeName = "Khuyến mãi theo nhóm hàng",
                    PRMPrdType = "PRODUCTUPDCBYQTY", mprmpt_PRMPrmType = "PRODUCTUPDCBYQTY", mprmpt_PRMPrmTypeName = "Chiết khấu nhóm Điện gia dụng",
                    PRMName = "Combo bảo hành QR điện gia dụng 2026", BudgetVal = 300000000,
                    EffDTimeStart = "2026-02-01", EffDTimeEnd = "2026-12-31",
                    FlagParallel = "0", FlagMulti = "1", FlagAllOrg = "1", FlagAllUserCode = "1", FlagAllCustomerGrp = "1",
                    PRMStatus = "ACTIVE", FlagShow = "1", Remark = "Mở rộng nhóm hàng gia dụng",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 3 Seed: InvGenTimes (Đợt sinh tem bảo vệ thương hiệu) ──
        if (!await db.GenTimes.AnyAsync())
        {
            db.GenTimes.Add(new InvGenTimes
            {
                GenTimesNo = "GT20260001", NetworkID = "NET001", OrgID = "ORG001",
                PrintTempCode = "TMP.QR40X30.001", ConfigDomain = "https://verify.ministamp.vn/q/",
                NNTName = "Supe Lâm Thao", LogoFilePath = "/images/tem-npk-40x30.png",
                ProductCode = "PRD.SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                QRType = "PRODID", QRTemplate = "QR_PIN_V2", FlagMap = "1", FlagPIN = "1",
                Qty = 500, QtyPrintStart = 1, QtyPrintEnd = 500, QtyPrintTotal = 500, QtyPrintedTotal = 500, QtyPrintRemain = 0,
                ProductionLotNo = "L2026-001", ProductionDate = "2026-03-01", ShiftInCode = "CA1", UserKCS = "Nguyễn Văn KCS",
                PrintOrdNo = "PO-IN-2026001", OrderSRNoSys = "ORD-2026-001",
                Remark = "Đợt phát hành tem QR phủ cào vụ Đông Xuân",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }

        // ── Wave 3 Seed: InvInventoryVerifiedIDs (Quản lý thông tin xác thực kho) ──
        if (!await db.InventoryVerifiedIDs.AnyAsync())
        {
            db.InventoryVerifiedIDs.AddRange(
                new InvInventoryVerifiedID
                {
                    IDNo = "ID2026000001", PIN = "849201", NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP001", mp_ProductCode = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ProductionLotNo = "L2026-001", ProductionDate = "2026-03-01", ShiftInCode = "CA1", UserKCS = "Nguyễn Văn KCS",
                    BoxNo = "BOX2026001", CanNo = "CAN2026001",
                    IF_InvInNo = "PNK20260001", InvInDTime = nowUtc, InvBy = "seed",
                    IF_InvOutNo = "PXK20260001", InvOutDTime = nowUtc, InvOutBy = "seed",
                    CustomerCode = "KH001", CustomerCodeCurr = "KH001", mc_CustomerCode = "KH001", mc_CustomerCodeSys = "CTMSYS.KH001", mc_CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    mg_MST = "0106881234", mg_NNTFullName = "Supe Lâm Thao",
                    InvCode = "KHO.HN.A01", InvName = "Kho Hà Nội - Kệ A01", OrgID_Inv = "ORG001",
                    mma_AreaCode = "MB", mma_AreaName = "Miền Bắc", AreaName = "Miền Bắc",
                    FlagMap = "1", FlagPIN = "1", FlagBox = "1", FlagCan = "1", FlagSales = "1", FlagNG = "0", FlagUI = "1", FlagShow = "1",
                    IDType = "NORMAL", StampCode = "ID2026000001", StampType = "ID",
                    MapIDDTimeUTC = nowUtc, MapIDBy = "seed", MapBoxDTimeUTC = nowUtc, MapBoxBy = "seed", MapCanDTimeUTC = nowUtc, MapCanBy = "seed",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvInventoryVerifiedID
                {
                    IDNo = "ID2026000002", PIN = "391045", NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP003", mp_ProductCode = "PRD.SP003", mp_ProductCodeUser = "SP003", mp_ProductName = "Máy lọc nước Karofi",
                    ProductionLotNo = "KRF2026-02", ProductionDate = "2026-03-10", ShiftInCode = "CA2", UserKCS = "Trần KCS",
                    BoxNo = "BOX2026002", CanNo = "CAN2026002",
                    IF_InvInNo = "PNK20260002", InvInDTime = nowUtc, InvBy = "seed",
                    IF_InvOutNo = "PXK20260001", InvOutDTime = nowUtc, InvOutBy = "seed",
                    CustomerCode = "KH002", CustomerCodeCurr = "KH002", mc_CustomerCode = "KH002", mc_CustomerCodeSys = "CTMSYS.KH002", mc_CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    mg_MST = "0106881234", mg_NNTFullName = "Supe Lâm Thao",
                    InvCode = "KHO.HN.B02", InvName = "Kho Hà Nội - Kệ B02", OrgID_Inv = "ORG001",
                    mma_AreaCode = "MB", mma_AreaName = "Miền Bắc", AreaName = "Miền Nam",
                    WarrantyDateStart = nowUtc, WarrantyNo = "BH-2026-0001", PhoneNoUser = "0903456789", DealerNameUser = "DL.MN.01",
                    IPAddress = "14.161.22.10", MapLatitude = "10.7769", MapLongitude = "106.7009",
                    FlagMap = "1", FlagPIN = "1", FlagBox = "1", FlagCan = "1", FlagSales = "1", FlagNG = "0", FlagUI = "1", FlagShow = "1",
                    IDType = "NORMAL", StampCode = "ID2026000002", StampType = "ID",
                    MapIDDTimeUTC = nowUtc, MapIDBy = "seed",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 4 Seed: InvFInventoryInDtls (Chi tiết phiếu nhập kho) ──
        if (!await db.InventoryInDtls.AnyAsync())
        {
            db.InventoryInDtls.AddRange(
                new InvFInventoryInDtl
                {
                    IF_InvInNo = "PNK20260001", InvCodeInActual = "KHO.HN", mii_InvCode = "KHO.HN", mii_InvName = "Kho tổng Hà Nội",
                    ProductCode = "PRD.SP001", ProductCodeRoot = "PRD.SP001", ProductCodeBase = "PRD.SP001", UserProductCode = "SP001",
                    mp_ProductCode = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductCodeBase = "PRD.SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    NetworkID = "NET001", OrgID = "ORG001",
                    Qty = 250, UserQty = 250, QtyReturn = 0, UPIn = 210000, UPInDesc = 2000, UserPrice = 210000,
                    ValInvIn = 52500000, ValInDesc = 500000, ValInAfterDesc = 52000000,
                    UnitCode = "BAO", UserUnitCode = "BAO", mp_ValConvert = 1,
                    mp_FlagLot = "1", mp_FlagSerial = "0", LotNo = "LT2026-01", ProductionDate = "2026-02-01", ExpiredDate = "2028-02-01",
                    IF_InvInStatusDtl = "APPROVE", Remark = "Lô phân bón NPK nhập kho đầu kỳ",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryInDtl
                {
                    IF_InvInNo = "PNK20260002", InvCodeInActual = "KHO.HCM", mii_InvCode = "KHO.HCM", mii_InvName = "Kho miền Nam TP.HCM",
                    ProductCode = "PRD.SP003", ProductCodeRoot = "PRD.SP003", ProductCodeBase = "PRD.SP003", UserProductCode = "SP003",
                    mp_ProductCode = "PRD.SP003", mp_ProductCodeUser = "SP003", mp_ProductCodeBase = "PRD.SP003", mp_ProductName = "Máy lọc nước Karofi",
                    NetworkID = "NET001", OrgID = "ORG001",
                    Qty = 30, UserQty = 30, QtyReturn = 0, UPIn = 4200000, UPInDesc = 0, UserPrice = 4200000,
                    ValInvIn = 126000000, ValInDesc = 0, ValInAfterDesc = 126000000,
                    UnitCode = "CAI", UserUnitCode = "CAI", mp_ValConvert = 1,
                    mp_FlagLot = "0", mp_FlagSerial = "1", SerialNo = "KRF-SN-2026001..030",
                    IF_InvInStatusDtl = "PENDING", Remark = "Chờ kiểm tra Serial nhập kho HCM",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 4 Seed: InvInventoryBoxes (Quản lý mã hộp) ──
        if (!await db.InventoryBoxes.AnyAsync())
        {
            db.InventoryBoxes.AddRange(
                new InvInventoryBox
                {
                    BoxNo = "BOX20260001", NetworkID = "NET001", OrgID = "ORG001", GenTimesBoxNo = "GTB20260001",
                    SecretNo = "SEC-8811", QR_BoxNo = "https://ministamp-adcz.onrender.com/box/BOX20260001",
                    FlagMap = "1", FlagUsed = "1", Qty = 1, Remark = "Hộp đã in và nhập kho lô SP001",
                    CreateDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventoryBox
                {
                    BoxNo = "BOX20260002", NetworkID = "NET001", OrgID = "ORG001", GenTimesBoxNo = "GTB20260001",
                    SecretNo = "SEC-8812", QR_BoxNo = "https://ministamp-adcz.onrender.com/box/BOX20260002",
                    FlagMap = "0", FlagUsed = "0", Qty = 1, Remark = "Hộp chưa in, chờ đóng gói SP003",
                    CreateDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 4 Seed: MstNetworks (Mạng lưới InBrand) ──
        if (!await db.MstNetworks.AnyAsync())
        {
            db.MstNetworks.AddRange(
                new MstNetwork
                {
                    NetworkID = "NET001", NetworkName = "Mạng lưới Tem Chống Giả Supe Lâm Thao",
                    GroupNetworkID = "GRP.VINACORE", CoreAddr = "https://core.vinacore.vn",
                    PingAddr = "https://ping.vinacore.vn", XSysAddr = "https://xsys.vinacore.vn",
                    WSUrlAddr = "https://ws.vinacore.vn", WSUrlAddrNew = "https://ws2.vinacore.vn",
                    DBUrlAddr = "db://vinacore-net001", FlagActive = "1", MST = "0106881234",
                    OrgIDSln = "SLN.ORG001", MinVersion = "2.1.0", SolutionCode = "VINACORE",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstNetwork
                {
                    NetworkID = "NET002", NetworkName = "Mạng lưới Phân Phối Karofi Miền Nam",
                    GroupNetworkID = "GRP.VINACORE", CoreAddr = "https://core.vinacore.vn",
                    WSUrlAddr = "https://ws.vinacore.vn", FlagActive = "1", MST = "0312456789",
                    OrgIDSln = "SLN.ORG002", MinVersion = "2.1.0", SolutionCode = "VINACORE",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 4 Seed: SysUsers (Tài khoản người dùng hệ thống) ──
        if (!await db.SysUsers.AnyAsync())
        {
            // Hash thật, mật khẩu ngẫu nhiên không lưu lại (đăng nhập qua MiniSSO).
            var seedUserHash = VinaCore.Core.Security.VinaPasswordHash.HashPassword(
                Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)));
            db.SysUsers.AddRange(
                new SysUser
                {
                    UserCode = "admin@lamthao.vn", NetworkID = "NET001", UserName = "Quản trị Lâm Thao",
                    UserPassword = seedUserHash, PhoneNo = "0988112233", EMail = "admin@lamthao.vn",
                    MST = "0106881234", OrganCode = "ORG001", DepartmentCode = "PB.CNTT", Position = "Quản trị viên",
                    UUID = "USR-SEED-001", FlagDLAdmin = "0", FlagSysAdmin = "1", FlagNNTAdmin = "1",
                    OrgID = "ORG001", FlagActive = "1", ACId = "AC-001", ACEmail = "admin@lamthao.vn",
                    ACLanguage = "vi", ACName = "Quản trị Lâm Thao", ACPhone = "0988112233", ACTimeZone = "7",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new SysUser
                {
                    UserCode = "mn@karofi.vn", NetworkID = "NET002", UserName = "Lê Minh Anh",
                    UserPassword = seedUserHash, PhoneNo = "0903456780", EMail = "mn@karofi.vn",
                    MST = "0312456789", OrganCode = "ORG002", Position = "Quản lý chi nhánh",
                    UUID = "USR-SEED-002", FlagDLAdmin = "0", FlagSysAdmin = "0", FlagNNTAdmin = "1",
                    OrgID = "ORG002", FlagActive = "1", ACId = "AC-002", ACEmail = "mn@karofi.vn",
                    ACLanguage = "vi", ACName = "Lê Minh Anh", ACPhone = "0903456780", ACTimeZone = "7",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Idempotent Global Admin Accounts Upsert ──
        const string GlobalAdminPasswordHash = "226119ECC24DA14E9F7FA5D7F47DE5763048B7B05D13F4AC3E4DE6F925150F53";
        var globalAdmins = new (string Email, string FullName, string Uuid, string AcId)[]
        {
            ("kientlt59@mmail.com", "Kien Admin", "USR-ADMIN-KIENTLT59", "AC-ADMIN-KIENTLT59"),
            ("kientlt59@gmail.com", "Kien Admin", "USR-ADMIN-KIENTLT59-GMAIL", "AC-ADMIN-KIENTLT59-GMAIL"),
            ("tltkien1705@gmail.com", "Kien TLT Admin", "USR-ADMIN-TLTKIEN1705", "AC-ADMIN-TLTKIEN1705"),
            ("vun75584@gmail.com", "Vu Admin", "USR-ADMIN-VUN75584", "AC-ADMIN-VUN75584")
        };
        foreach (var (email, fullName, uuid, acId) in globalAdmins)
        {
            var existingUser = await db.SysUsers.FirstOrDefaultAsync(
                u => u.UserCode.ToLower() == email || (u.EMail != null && u.EMail.ToLower() == email));
            if (existingUser is null)
            {
                db.SysUsers.Add(new SysUser
                {
                    UserCode = email, NetworkID = "NET001", UserName = fullName,
                    UserPassword = GlobalAdminPasswordHash, PhoneNo = "0901000000", EMail = email,
                    MST = "0106881234", OrganCode = "ORG001", DepartmentCode = "PB.CNTT", Position = "Quản trị viên",
                    UUID = uuid, FlagDLAdmin = "0", FlagSysAdmin = "1", FlagNNTAdmin = "1",
                    OrgID = "ORG001", FlagActive = "1", ACId = acId, ACEmail = email,
                    ACLanguage = "vi", ACName = fullName, ACPhone = "0901000000", ACTimeZone = "7",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            }
            else
            {
                existingUser.UserName = string.IsNullOrWhiteSpace(existingUser.UserName) ? fullName : existingUser.UserName;
                existingUser.EMail = string.IsNullOrWhiteSpace(existingUser.EMail) ? email : existingUser.EMail;
                existingUser.FlagSysAdmin = "1";
                existingUser.FlagNNTAdmin = "1";
                existingUser.FlagActive = "1";
                existingUser.UserPassword = GlobalAdminPasswordHash;
                existingUser.LogLUDTimeUTC = nowUtc;
                existingUser.LogLUBy = "seed";
            }
        }
        await db.SaveChangesAsync();

        // ── Wave 4 Seed: ScanLogs mẫu để BI Chống giả & Nhật ký quét có số liệu ngay ──
        if (!await db.ScanLogs.AnyAsync())
        {
            var sampleStamps = await db.Stamps.OrderBy(s => s.Id).Take(6).ToListAsync();
            if (sampleStamps.Count > 0)
            {
                var locs = new[]
                {
                    (21.0285, 105.8542, "Hà Nội", "Genuine", 5),
                    (10.7769, 106.7009, "TP. Hồ Chí Minh", "Genuine", 8),
                    (21.1861, 106.0763, "Bắc Ninh", "Genuine", 12),
                    (20.8449, 106.6881, "Hải Phòng", "Genuine", 10),
                    (16.0544, 108.2022, "Đà Nẵng", "Suspicious", 78),
                    (10.0452, 105.7469, "Cần Thơ", "Genuine", 15),
                };
                for (int i = 0; i < sampleStamps.Count; i++)
                {
                    var (lat, lng, area, res, risk) = locs[i % locs.Length];
                    db.ScanLogs.Add(new ScanLog
                    {
                        OrgId = sampleStamps[i].OrgId,
                        StampId = sampleStamps[i].Id,
                        ScannedAt = DateTime.Now.AddHours(-(i + 1) * 3),
                        Ip = $"113.160.20.{40 + i}",
                        Result = res,
                        Latitude = lat,
                        Longitude = lng,
                        DetectedArea = area,
                        DeviceFingerprint = $"VN-MOBILE-SEED-0{i + 1}",
                        RiskScore = risk
                    });
                }
                await db.SaveChangesAsync();
            }
        }

        // ── Wave 4 Seed: InosLicOrders (Đơn hàng đăng ký gói giải pháp) ──
        if (!await db.InosLicOrders.AnyAsync())
        {
            db.InosLicOrders.AddRange(
                new InosLicOrder
                {
                    OrderNo = "REG20260001", PaymentCode = "PAY20260001", OrgIdRef = "ORG001",
                    NetworkID = "NET001", MST = "0106881234",
                    PackageId = "PKG-ENTERPRISE", PackageName = "Gói Doanh nghiệp InBrand Enterprise",
                    PackagePrice = 12000000, Qty = 1, DLCode = "DL-VN-01", DiscountCode = "PROMO10",
                    TotalAmount = 12000000, DiscountAmount = 1200000, TotalCost = 10800000,
                    PaymentMethod = "VNPAY", PaymentStatus = "PAID", AgreeTerms = true,
                    Remark = "Đơn đăng ký gói Enterprise cho Supe Lâm Thao",
                    CreateUserId = "admin@lamthao.vn", CreateDTimeUTC = nowUtc, ApproveDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 5 Seed: Mst_Inventory (23 cột), Mst_KDE (16 cột), Mst_CTE (12 cột), Mst_CustomerType (7 cột) ──
        if (!await db.MstInventories.AnyAsync())
        {
            db.MstInventories.AddRange(
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.TONG", InvCodeParent = "",
                    InvBUCode = "001", InvBUPattern = "001.%", InvLevel = 1, InvLevelType = "TW", InvType = "KHOTP",
                    InvName = "Kho tổng Trung ương", InvAddress = "KCN Lâm Thao, Phú Thọ",
                    InvContactName = "Nguyễn Văn Hùng", InvContactPhone = "0912000111", InvContactEmail = "khotong@lamthao.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340000", mgln_GLNName = "Trung tâm Logistics TW",
                    mgln_GPSLat = "21.3189", mgln_GPSLong = "105.2912", Remark = "Kho tổng phân phối toàn quốc",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HN", InvCodeParent = "KHO.TONG",
                    InvBUCode = "001.001", InvBUPattern = "001.001.%", InvLevel = 2, InvLevelType = "CN", InvType = "KHOBAN",
                    InvName = "Kho tổng Hà Nội", InvAddress = "Số 18 Trần Thái Tông, Cầu Giấy, Hà Nội",
                    InvContactName = "Trần Minh Tuấn", InvContactPhone = "0912345001", InvContactEmail = "khohn@lamthao.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340001", mgln_GLNName = "Chi nhánh Hà Nội",
                    mgln_GPSLat = "21.0313", mgln_GPSLong = "105.7885", Remark = "Kho xuất bán miền Bắc",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HCM", InvCodeParent = "KHO.TONG",
                    InvBUCode = "001.002", InvBUPattern = "001.002.%", InvLevel = 2, InvLevelType = "CN", InvType = "KHOBAN",
                    InvName = "Kho miền Nam TP.HCM", InvAddress = "KCN Tân Bình, TP. Hồ Chí Minh",
                    InvContactName = "Lê Thị Mai", InvContactPhone = "0903456002", InvContactEmail = "khohcm@lamthao.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340002", mgln_GLNName = "Chi nhánh TP.HCM",
                    mgln_GPSLat = "10.8169", mgln_GPSLong = "106.6286", Remark = "Kho xuất bán miền Nam",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.LOI", InvCodeParent = "KHO.TONG",
                    InvBUCode = "001.003", InvBUPattern = "001.003.%", InvLevel = 2, InvLevelType = "CN", InvType = "KHONL",
                    InvName = "Kho hàng lỗi / chờ hủy", InvAddress = "KCN Lâm Thao, Phú Thọ",
                    InvContactName = "Phạm Văn Kiên", InvContactPhone = "0912000999", InvContactEmail = "kcs@lamthao.vn",
                    FlagIn_Out = "0", FlagActive = "1", Remark = "Kho cách ly không cho xuất bán",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstKDEs.AnyAsync())
        {
            db.MstKDEs.AddRange(
                new MstKde
                {
                    KDECode = "NGAY_SX", NetworkID = "NET001", KDEDesc = "Ngày sản xuất lô hàng",
                    DataType = "DATE", RefNoList = "", TplNWType = "SX", FlagList = "1", FlagQuery = "1", FlagActive = "1",
                    ELTSKDEId = "ELTS-KDE-001", FunctionActionType = "CREATE", APIsLink = "/api/v1/kdes",
                    FlagOSOrgView = "1", FlagKey = "0", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstKde
                {
                    KDECode = "SO_LO", NetworkID = "NET001", KDEDesc = "Số lô sản xuất (LotNo)",
                    DataType = "STRING", RefNoList = "", TplNWType = "SX", FlagList = "1", FlagQuery = "1", FlagActive = "1",
                    ELTSKDEId = "ELTS-KDE-002", FunctionActionType = "CREATE", APIsLink = "/api/v1/kdes",
                    FlagOSOrgView = "1", FlagKey = "1", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstKde
                {
                    KDECode = "KHO_XUAT", NetworkID = "NET001", KDEDesc = "Kho xuất hàng phân phối",
                    DataType = "MASTER", RefNoList = "Mst_Inventory", TplNWType = "PP", FlagList = "1", FlagQuery = "1", FlagActive = "1",
                    ELTSKDEId = "ELTS-KDE-003", FunctionActionType = "CREATE", APIsLink = "/api/v1/inventories",
                    FlagOSOrgView = "1", FlagKey = "0", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstKde
                {
                    KDECode = "TRANG_THAI_KCS", NetworkID = "NET001", KDEDesc = "Kết quả kiểm định chất lượng",
                    DataType = "SELECTLIST", RefNoList = "Đạt chuẩn;Chờ kiểm;Không đạt", TplNWType = "SX", FlagList = "1", FlagQuery = "0", FlagActive = "1",
                    ELTSKDEId = "ELTS-KDE-004", FunctionActionType = "CREATE",
                    FlagOSOrgView = "1", FlagKey = "0", LogLUDTime = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCTEs.AnyAsync())
        {
            db.MstCTEs.AddRange(
                new MstCte
                {
                    CTECode = "CTE.SX", NetworkID = "NET001", CTEDesc = "Sản xuất & đóng gói tại nhà máy",
                    TplNWType = "SX", TplVECode = "TPLVE01", APIsLink = "/api/v1/trace/sx", FlagActive = "1",
                    ELTSCTEId = "ELTS-CTE-001", FunctionActionType = "CREATE",
                    mtve_TplVEDetail = "Mẫu hiển thị thông tin lô sản xuất", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstCte
                {
                    CTECode = "CTE.NHAPKHO", NetworkID = "NET001", CTEDesc = "Nhập kho thành phẩm",
                    TplNWType = "KHO", TplVECode = "TPLVE02", APIsLink = "/api/v1/inventory-in", FlagActive = "1",
                    ELTSCTEId = "ELTS-CTE-002", FunctionActionType = "CREATE",
                    mtve_TplVEDetail = "Mẫu hiển thị sự kiện nhập kho", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstCte
                {
                    CTECode = "CTE.XUATKHO", NetworkID = "NET001", CTEDesc = "Xuất kho giao đại lý phân phối",
                    TplNWType = "PP", TplVECode = "TPLVE03", APIsLink = "/api/v1/inventory-out", FlagActive = "1",
                    ELTSCTEId = "ELTS-CTE-003", FunctionActionType = "CREATE",
                    mtve_TplVEDetail = "Mẫu hiển thị sự kiện xuất kho", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstCte
                {
                    CTECode = "CTE.KICHHOAT", NetworkID = "NET001", CTEDesc = "Kích hoạt tem chống giả & bảo hành",
                    TplNWType = "TD", TplVECode = "TPLVE04", APIsLink = "/api/verify", FlagActive = "1",
                    ELTSCTEId = "ELTS-CTE-004", FunctionActionType = "CREATE",
                    mtve_TplVEDetail = "Mẫu hiển thị xác thực tiêu dùng", LogLUDTime = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCustomerTypes.AnyAsync())
        {
            db.MstCustomerTypes.AddRange(
                new MstCustomerType
                {
                    CustomerType = "TOCHUC", NetworkID = "NET001", CustomerTypeName = "Tổ chức / Doanh nghiệp",
                    CustomerTypeDesc = "Khách hàng doanh nghiệp, hợp tác xã có MST", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerType
                {
                    CustomerType = "CANHAN", NetworkID = "NET001", CustomerTypeName = "Cá nhân / Hộ kinh doanh",
                    CustomerTypeDesc = "Khách hàng cá nhân hoặc hộ kinh doanh cá thể", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerType
                {
                    CustomerType = "DAILY", NetworkID = "NET001", CustomerTypeName = "Đại lý phân phối",
                    CustomerTypeDesc = "Đại lý cấp 1, cấp 2 phân phối sản phẩm", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerType
                {
                    CustomerType = "NHACUNGCAP", NetworkID = "NET001", CustomerTypeName = "Nhà cung cấp",
                    CustomerTypeDesc = "Đối tác cung cấp nguyên vật liệu & bao bì", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 6 Seed Data ──────────────────────────────────────────────
        if (!await db.MstNotifyTypes.AnyAsync())
        {
            db.MstNotifyTypes.AddRange(
                new MstNotifyType { NotifyType = "WARRANTY_ALERT", NotifyDesc = "Cảnh báo kích hoạt bảo hành", DefaultActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstNotifyType { NotifyType = "AREA_OVERFLOW", NotifyDesc = "Cảnh báo quét lấn vùng", DefaultActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstNotifyType { NotifyType = "INV_OUT_APPROVE", NotifyDesc = "Thông báo duyệt xuất kho", DefaultActive = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstNotifyType { NotifyType = "ORDER_TEMP_PAID", NotifyDesc = "Xác nhận thanh toán đơn tem", DefaultActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstManageNotifies.AnyAsync())
        {
            db.MstManageNotifies.AddRange(
                new MstManageNotify { UserCode = "kien@minhphat.vn", UserName = "Phạm Văn Kiên", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstManageNotify { UserCode = "lan.tt@minhphat.vn", UserName = "Trần Thị Lan", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstManageNotify { UserCode = "kcs@lamthao.vn", UserName = "Nguyễn Hoàng KCS", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MapUserInNotifyTypes.AnyAsync())
        {
            db.MapUserInNotifyTypes.AddRange(
                new MapUserInNotifyType { UserCode = "kien@minhphat.vn", NotifyType = "WARRANTY_ALERT", FlagNotify = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MapUserInNotifyType { UserCode = "kien@minhphat.vn", NotifyType = "AREA_OVERFLOW", FlagNotify = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MapUserInNotifyType { UserCode = "kien@minhphat.vn", NotifyType = "INV_OUT_APPROVE", FlagNotify = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MapUserInNotifyType { UserCode = "lan.tt@minhphat.vn", NotifyType = "AREA_OVERFLOW", FlagNotify = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MapUserInNotifyType { UserCode = "kcs@lamthao.vn", NotifyType = "WARRANTY_ALERT", FlagNotify = "0", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFFrmOutGetViewWebsites.AnyAsync())
        {
            db.InvFFrmOutGetViewWebsites.AddRange(
                new InvFFrmOutGetViewWebsite
                {
                    IF_FONo = "FO-WEB-001", NetworkID = "NET001", OrgID = "ORG001", QRCodeVersion = "V2",
                    IF_InvOutNoUser = "PX-WEB-2026-01", InvOutDateUser = nowUtc[..10],
                    CustomerCode = "KH001", MarketAreaCode = "MB", InvCode = "KHO.TONG",
                    TransportType = "XE_TAI", LicensePlates = "29C-889.12", ExInfo = "Giao hàng đại lý cấp 1",
                    QRCode = "QR-FO-001", Remark = "Đơn xuất website chuẩn", FOutStatus = "APPROVE",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", ApprDTimeUTC = nowUtc, ApprBy = "seed",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed",
                    iffod_ProductCodeUser = "SP001", iffod_UnitCode = "TAN", iffod_Qty = 10, iffod_FOutStatusDtl = "PROCESSED",
                    mp_ProductCodeBase = "PRD.SP001", mp_ProductCode = "PRD.SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductnameEN = "NPK Fertilizer Lam Thao 20kg", mp_UnitCode = "BAO", mp_ValConvert = 0.02m,
                    FlagExist = "1", mc_CustomerCodeSys = "CTMSYS.KH001", mc_CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    mma_MarketAreaName = "Miền Bắc"
                },
                new InvFFrmOutGetViewWebsite
                {
                    IF_FONo = "FO-WEB-002", NetworkID = "NET001", OrgID = "ORG001", QRCodeVersion = "V2",
                    IF_InvOutNoUser = "PX-WEB-2026-02", InvOutDateUser = nowUtc[..10],
                    CustomerCode = "KH002", MarketAreaCode = "MB", InvCode = "KHO.HCM",
                    TransportType = "CONTAINER", LicensePlates = "51D-456.78", ExInfo = "Chờ xác nhận",
                    QRCode = "QR-FO-002", Remark = "Mã hàng chưa đồng bộ", FOutStatus = "PENDING",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed",
                    iffod_ProductCodeUser = "SP002", iffod_UnitCode = "THUNG", iffod_Qty = 24, iffod_FOutStatusDtl = "NOTPROCESSED",
                    mp_ProductCodeBase = "PRD.SP002", mp_ProductCode = "PRD.SP002", mp_ProductName = "Rượu vang Đà Lạt 750ml",
                    mp_ProductnameEN = "Dalat Red Wine 750ml", mp_UnitCode = "CHAI", mp_ValConvert = 1m,
                    FlagExist = "0", mc_CustomerCodeSys = "CTMSYS.KH002", mc_CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    mma_MarketAreaName = "Miền Bắc"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInvOuts.AnyAsync())
        {
            db.InvFInvOuts.Add(new InvFInvOut
            {
                IF_InvOutNo = "IO-2026-001", NetWorkID = "NET001", OrgID = "ORG001", FormNoUser = "PXTT-001",
                RefNo = "LSX-2026-01", InvOutType = "XUATBAN", InvOutTypeName = "Xuất bán đại lý",
                InvCode = "KHO.TONG", InvName = "Kho tổng Lâm Thao Phú Thọ", TransportType = "XE_TAI",
                PlateNo = "19C-123.45", CustomerCodeSys = "CTMSYS.KH001", MarketAreaCode = "MB",
                CreateDTime = nowUtc, CreateBy = "seed", LogLUDTime = nowUtc, LogLUBy = "seed",
                CustomerName = "Công ty TNHH Phân phối Minh Phát", CustomerCode = "KH001", MarketAreaName = "Miền Bắc"
            });
            db.InvFInvOutDtls.Add(new InvFInvOutDtl
            {
                IF_InvOutNo = "IO-2026-001", ProductCode = "PRD.SP001", Qty = 5m, QtyConvert = 250m,
                LogLUDTime = nowUtc, LogLUBy = "seed", ProductName = "Phân bón NPK Lâm Thao 20kg",
                UnitCode = "TAN", ValConvert = 0.02m, ProductCodeUser = "SP001", UnitCodeParent = "BAO", FlagProduct = "1"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryOutFGs.AnyAsync())
        {
            db.InvFInventoryOutFGs.Add(new InvFInventoryOutFG
            {
                IF_InvOutFGNo = "PXKTP-001", MST = "0106881234", FormOutType = "MAVACH", InvOutType = "XUATBAN",
                InvCode = "KHO.TONG", PMType = "PHANBON", CreateDTimeUTC = nowUtc, CreateBy = "seed",
                IF_InvOutFGStatus = "PENDING", Remark = "Phiếu xuất kho thành phẩm chờ duyệt",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed", InvFOutType = "XUAT_TP", PlateNo = "29C-555.66",
                DriverName = "Lê Văn Tài", DriverPhoneNo = "0904111222", AgentCode = "KH001", CustomerName = "Công ty TNHH Phân phối Minh Phát"
            });
            db.InvFInventoryOutFGDtls.Add(new InvFInventoryOutFGDtl
            {
                IF_InvOutFGNo = "PXKTP-001", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg",
                Qty = 120, IF_InvOutFGStatusDtl = "PENDING", Remark = "Lô xuất TP 01", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryInFGs.AnyAsync())
        {
            db.InvFInventoryInFGs.Add(new InvFInventoryInFG
            {
                IF_InvInFGNo = "PNKTP-001", FormInType = "MAVACH", InvInType = "NHAP_TP", DLCode = "KH001",
                MST = "0106881234", InvCode = "KHO.TONG", PMType = "PHANBON", CreateDTimeUTC = nowUtc, CreateBy = "seed",
                IF_InvInFGStatus = "PENDING", Remark = "Nhập kho thành phẩm từ dây chuyền 1",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.InvFInventoryInFGDtls.Add(new InvFInventoryInFGDtl
            {
                IF_InvInFGNo = "PNKTP-001", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg",
                Qty = 500, ProductionDate = nowUtc[..10], IF_InvInFGStatusDtl = "PENDING",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryInInstSerials.AnyAsync())
        {
            db.InvFInventoryInInstSerials.AddRange(
                new InvFInventoryInInstSerial
                {
                    IF_InvInNo = "PNK-SEED-01", InvCodeIn = "KHO.TONG", InvCodeInActual = "KHO.TONG",
                    ProductCode = "PRD.SP003", SerialNo = "SER-KAROFI-0001", NetworkID = "NET001",
                    LotNo = "L2026-003", BoxNo = "BOX-0001", IF_InvInISStatus = "PENDING",
                    LogLUDTime = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed",
                    mp_ProductCode = "PRD.SP003", mp_ProductName = "Máy lọc nước Karofi",
                    mp_ProductCodeUser = "SP003", mp_ProductCodeBase = "PRD.SP003",
                    mp_FlagLot = "0", mp_FlagSerial = "1", mp_ValConvert = 1m,
                    mii_InvCode = "KHO.TONG", mii_InvName = "Kho tổng Lâm Thao Phú Thọ"
                },
                new InvFInventoryInInstSerial
                {
                    IF_InvInNo = "PNK-SEED-01", InvCodeIn = "KHO.TONG", InvCodeInActual = "KHO.TONG",
                    ProductCode = "PRD.SP003", SerialNo = "SER-KAROFI-0002", NetworkID = "NET001",
                    LotNo = "L2026-003", BoxNo = "BOX-0001", IF_InvInISStatus = "APPROVE",
                    LogLUDTime = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed",
                    mp_ProductCode = "PRD.SP003", mp_ProductName = "Máy lọc nước Karofi",
                    mp_ProductCodeUser = "SP003", mp_ProductCodeBase = "PRD.SP003",
                    mp_FlagLot = "0", mp_FlagSerial = "1", mp_ValConvert = 1m,
                    mii_InvCode = "KHO.TONG", mii_InvName = "Kho tổng Lâm Thao Phú Thọ"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.SearchGPSSearches.AnyAsync())
        {
            db.SearchGPSSearches.AddRange(
                new SearchGPSSearch
                {
                    AutoID = "GPS-001", NetworkID = "NET001", ACCCode = "ACC01", PhoneNumber = "0912345678",
                    ProductID = "ID-SEED-0001", CreateDTimeUTC = nowUtc, CreateBy = "consumer",
                    LocationX = "21.0285", LocationY = "105.8542", IPAdress = "113.190.232.10",
                    IPLocation = "Cầu Giấy, Hà Nội (Miền Bắc)", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new SearchGPSSearch
                {
                    AutoID = "GPS-002", NetworkID = "NET001", ACCCode = "ACC02", PhoneNumber = "0909888777",
                    ProductID = "ID-SEED-0001", CreateDTimeUTC = nowUtc, CreateBy = "consumer",
                    LocationX = "10.7769", LocationY = "106.7009", IPAdress = "14.161.22.5",
                    IPLocation = "Quận 1, TP. Hồ Chí Minh (Cảnh báo lấn vùng!)", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdOrderTemps.AnyAsync())
        {
            db.OrdOrderTemps.AddRange(
                new OrdOrderTemp
                {
                    OrderSRNoSys = "ORD-SYS-001", NetworkID = "NET001", OrgID = "ORG001",
                    UserCodeSM = "kien", OrderType = "ORDERTEMP", OrderNo = "DH-TEM-2026-001",
                    CustomerCodeSys = "CTMSYS.KH001", CustomerCode = "KH001", CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    CustomerContactName = "Trần Thị Lan", CustomerContactPhone = "0912345679",
                    CustomerAreaCode = "MB", CustomerAreaName = "Miền Bắc",
                    FlagInvoice = "1", FlagContract = "0", FlagLQ = "1",
                    TotalValOrderAppr = 15000000m, TotalValOrderApprAfterDiffer = 15000000m,
                    TotalValOrderDc = 500000m, TotalValReceivables = 14500000m,
                    TotalValPmt = 5000000m, TotalValRemain = 9500000m,
                    PaymentMethodCode = "TTSAU", EstimatedDeliverDate = DateTime.UtcNow.AddDays(5).ToString("yyyy-MM-dd"),
                    CurrencyCode = "VND", ExchangeRate = 1,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed",
                    OrderStatus = "PENDING", DeliverStatus = "PENDING", InvoiceStatus = "PENDING",
                    PaymentStatus = "PARTIAL", GenerateStatus = "PENDING",
                    Remark = "Đơn đặt tem chống giả đợt 1/2026", LogLUDTimeUTC = nowUtc, LogLUBy = "seed", ct_MST = "0106881234"
                },
                new OrdOrderTemp
                {
                    OrderSRNoSys = "ORD-SYS-002", NetworkID = "NET001", OrgID = "ORG001",
                    UserCodeSM = "kien", OrderType = "ORDERTEMP", OrderNo = "DH-TEM-2026-002",
                    CustomerCodeSys = "CTMSYS.KH002", CustomerCode = "KH002", CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    CustomerContactName = "Nguyễn Văn Nam", CustomerContactPhone = "0988776655",
                    CustomerAreaCode = "MB", CustomerAreaName = "Miền Bắc",
                    FlagInvoice = "0", FlagContract = "0", FlagLQ = "0",
                    TotalValOrderAppr = 8000000m, TotalValOrderApprAfterDiffer = 8000000m,
                    TotalValOrderDc = 0m, TotalValReceivables = 8000000m,
                    TotalValPmt = 8000000m, TotalValRemain = 0m,
                    PaymentMethodCode = "BANK", EstimatedDeliverDate = DateTime.UtcNow.AddDays(2).ToString("yyyy-MM-dd"),
                    CurrencyCode = "VND", ExchangeRate = 1,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", ApprDTimeUTC = nowUtc, ApprBy = "seed",
                    OrderStatus = "APPROVE", DeliverStatus = "DONE", InvoiceStatus = "DONE",
                    PaymentStatus = "PAID", GenerateStatus = "DONE",
                    Remark = "Đơn đặt tem đã thanh toán đủ", LogLUDTimeUTC = nowUtc, LogLUBy = "seed", ct_MST = "017082001234"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Tích điểm & Đổi điểm (RptSvND_StorePoint & RptSvND_ExchangePoint) ──
        if (!await db.RptSvNDStorePoints.AnyAsync())
        {
            db.RptSvNDStorePoints.AddRange(
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0912345678", ProgramNoSys = "PGSYS.2026.01", OrgID = "ORG001", ProgramNo = "CTTD-LAMTHAO-2026",
                    NetworkID = "NET001", UserID = "USR-0912345678", TotalValPoint = 500, TotalValPointUsed = 100, TotalValPointExpired = 0,
                    TotalValPointAvail = 400, ExpiryDTime = "2027-12-31", FlagActive = "1", FlagGift = "1",
                    ProductID = "ID-SEED-0001", ProductCode = "PRD.SP001", OrgID_PD = "ORG001", WarrantyNo = "1",
                    WarrantyDTimeUTC = nowUtc, WarrantyBy = "0912345678", WarrantyGPSLat = "21.0285", WarrantyGPSLong = "105.8542",
                    MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                    Remark = "Khách hàng thân thiết tích điểm NPK 2026", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0987654321", ProgramNoSys = "PGSYS.2026.02", OrgID = "ORG001", ProgramNo = "CTTD-KAROFI-2026",
                    NetworkID = "NET001", UserID = "USR-0987654321", TotalValPoint = 350, TotalValPointUsed = 0, TotalValPointExpired = 50,
                    TotalValPointAvail = 300, ExpiryDTime = "2027-06-30", FlagActive = "1", FlagGift = "1",
                    ProductID = "ID-SEED-0002", ProductCode = "PRD.SP003", OrgID_PD = "ORG001", WarrantyNo = "2",
                    WarrantyDTimeUTC = nowUtc, WarrantyBy = "0987654321", WarrantyGPSLat = "10.7769", WarrantyGPSLong = "106.7009",
                    MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                    Remark = "Tích điểm kích hoạt bảo hành Karofi", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvNDStorePointDtls.AnyAsync())
        {
            db.RptSvNDStorePointDtls.AddRange(
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0912345678", ProgramNoSys = "PGSYS.2026.01", OrgID = "ORG001", ProductID = "ID-SEED-0001",
                    NetworkID = "NET001", WarrantyNo = "1", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0912345678",
                    WarrantyGPSLat = "21.0285", WarrantyGPSLong = "105.8542", ValPoint = 300, ContentType = "WARRANTY",
                    mlp_ProgramNo = "CTTD-LAMTHAO-2026", mlpdl_ProductCodeUser = "SP001", mlpdl_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0912345678", ProgramNoSys = "PGSYS.2026.01", OrgID = "ORG001", ProductID = "ID-SEED-0003",
                    NetworkID = "NET001", WarrantyNo = "2", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0912345678",
                    WarrantyGPSLat = "21.0310", WarrantyGPSLong = "105.8490", ValPoint = 200, ContentType = "WARRANTY",
                    mlp_ProgramNo = "CTTD-LAMTHAO-2026", mlpdl_ProductCodeUser = "SP001", mlpdl_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0987654321", ProgramNoSys = "PGSYS.2026.02", OrgID = "ORG001", ProductID = "ID-SEED-0002",
                    NetworkID = "NET001", WarrantyNo = "1", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0987654321",
                    WarrantyGPSLat = "10.7769", WarrantyGPSLong = "106.7009", ValPoint = 350, ContentType = "WARRANTY",
                    mlp_ProgramNo = "CTTD-KAROFI-2026", mlpdl_ProductCodeUser = "SP003", mlpdl_ProductName = "Máy lọc nước Karofi",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvNDPlcExchangePolicies.AnyAsync())
        {
            db.RptSvNDPlcExchangePolicies.Add(new RptSvNDPlcExchangePolicy
            {
                PolicyNo = "CSDQ-2026-01", OrgID = "ORG001", NetworkID = "NET001",
                EffDatePolicyFrom = "2026-01-01", EffDatePolicyTo = "2027-12-31",
                ExchangeGuide = "Khách hàng tích đủ điểm có thể quy đổi trực tiếp tại đại lý hoặc qua cổng InBrand.",
                MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                FlagActive = "1", CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                Remark = "Chính sách đổi quà tri ân 2026", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.RptSvNDPlcExchangePolicyDtls.AddRange(
                new RptSvNDPlcExchangePolicyDtl
                {
                    PolicyNo = "CSDQ-2026-01", OrgID = "ORG001", ProductCode = "PRD.GIFT01", OrgID_PD = "ORG001", NetworkID = "NET001",
                    ProductCodeUser = "GIFT-AOMUA", ProductName = "Áo mưa cao cấp Lâm Thao", ValExchangePoint = 150, QtyRemain = 120,
                    ProductImagePath = "/images/gift-aomua.png", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDPlcExchangePolicyDtl
                {
                    PolicyNo = "CSDQ-2026-01", OrgID = "ORG001", ProductCode = "PRD.GIFT02", OrgID_PD = "ORG001", NetworkID = "NET001",
                    ProductCodeUser = "GIFT-MBH", ProductName = "Mũ bảo hiểm chính hãng", ValExchangePoint = 250, QtyRemain = 80,
                    ProductImagePath = "/images/gift-mbh.png", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvNDExchangePoints.AnyAsync())
        {
            db.RptSvNDExchangePoints.Add(new RptSvNDExchangePoint
            {
                ExchangeNo = "EX-2026-0001", OrgID = "ORG001", NetworkID = "NET001", PhoneNumber = "0912345678",
                UserID = "USR-0912345678", CustomerName = "Nguyễn Văn An", CustomerAddress = "Lâm Thao, Phú Thọ",
                ValUsedPoint = 100, MST = "0106881234", NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed", FlagActive = "1",
                Remark = "Đổi quà đợt 1", ContentType = "WEB", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.RptSvNDExchangePointInstProducts.Add(new RptSvNDExchangePointInstProduct
            {
                ExchangeNo = "EX-2026-0001", ProductCode = "PRD.GIFT01", OrgID_PD = "ORG001", NetworkID = "NET001",
                Qty = 1, ValPoint = 100, peppdt_ProductCodeUser = "GIFT-AOMUA", peppdt_ProductName = "Áo mưa cao cấp Lâm Thao",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            db.RptSvNDExchangePointInstPrograms.Add(new RptSvNDExchangePointInstProgram
            {
                ExchangeNo = "EX-2026-0001", ProgramNoSys = "PGSYS.2026.01", OrgID_PG = "ORG001", NetworkID = "NET001",
                ValPoint = 100, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Tồn kho theo vị trí (Inv_InventoryBalance) ──
        if (!await db.InvInventoryBalances.AnyAsync())
        {
            db.InvInventoryBalances.AddRange(
                new InvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HN.A01", ProductCode = "PRD.SP001", NetworkID = "NET001",
                    QtyTotalOK = 250, QtyBlockOK = 20, QtyAvailOK = 230, QtyTotalNG = 0, QtyBlockNG = 0, QtyAvailNG = 0,
                    mp_ProductCodeBase = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.TONG", ProductCode = "PRD.SP001", NetworkID = "NET001",
                    QtyTotalOK = 800, QtyBlockOK = 0, QtyAvailOK = 800, QtyTotalNG = 0, QtyBlockNG = 0, QtyAvailNG = 0,
                    mp_ProductCodeBase = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HCM.C01", ProductCode = "PRD.SP002", NetworkID = "NET001",
                    QtyTotalOK = 120, QtyBlockOK = 0, QtyAvailOK = 120, QtyTotalNG = 0, QtyBlockNG = 0, QtyAvailNG = 0,
                    mp_ProductCodeBase = "PRD.SP002", mp_ProductCodeUser = "SP002", mp_ProductName = "Rượu vang Đà Lạt 750ml",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HN.B02", ProductCode = "PRD.SP003", NetworkID = "NET001",
                    QtyTotalOK = 30, QtyBlockOK = 5, QtyAvailOK = 25, QtyTotalNG = 0, QtyBlockNG = 0, QtyAvailNG = 0,
                    mp_ProductCodeBase = "PRD.SP003", mp_ProductCodeUser = "SP003", mp_ProductName = "Máy lọc nước Karofi",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Thành phần Combo xuất kho (ComboAppr) ──
        if (!await db.InventoryOutDtls.AnyAsync(x => x.ProductType == "COMBO"))
        {
            db.InventoryOutDtls.AddRange(
                new InvFInventoryOutDtl
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001", InvCodeOutActual = "KHO.HN.A01",
                    ListInvCodeOutActual = "KHO.HN.A01", mii_InvCode = "KHO.HN.A01", mii_InvName = "Kho Hà Nội - Kệ A01",
                    ProductCode = "PRD.SP001", ProductCodeRoot = "PRD.COMBO.01", mp_ProductCodeBase = "PRD.SP001",
                    mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg (TP Combo)",
                    ProductType = "COMBO", UnitCode = "BAO", ValConvert = 1, QtyInv = 250, QtyTotalOK = 250,
                    Qty = 10, UPOut = 265000, UPOutDesc = 0, ValOut = 2650000, ValOutDesc = 0, ValOutAfterDesc = 2650000,
                    IF_InvOutStatusDtl = "APPROVE", Remark = "Thành phần combo mùa vụ", LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new InvFInventoryOutDtl
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001", InvCodeOutActual = "KHO.HN.B02",
                    ListInvCodeOutActual = "KHO.HN.B02", mii_InvCode = "KHO.HN.B02", mii_InvName = "Kho Hà Nội - Kệ B02",
                    ProductCode = "PRD.SP003", ProductCodeRoot = "PRD.COMBO.01", mp_ProductCodeBase = "PRD.SP003",
                    mp_ProductCodeUser = "SP003", mp_ProductName = "Máy lọc nước Karofi (TP Combo)",
                    ProductType = "COMBO", UnitCode = "CAI", ValConvert = 1, QtyInv = 30, QtyTotalOK = 30,
                    Qty = 2, UPOut = 5890000, UPOutDesc = 0, ValOut = 11780000, ValOutDesc = 0, ValOutAfterDesc = 11780000,
                    IF_InvOutStatusDtl = "APPROVE", Remark = "Thành phần combo mùa vụ", LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Mã xác thực QR xuất kho (TabXacThuc) ──
        if (!await db.InvFInventoryOutQRs.AnyAsync())
        {
            db.InvFInventoryOutQRs.AddRange(
                new InvFInventoryOutQR
                {
                    IF_InvOutNo = "PXK20260001", OrgID = "ORG001", IF_InvInNo = "PNK20260001", NetworkID = "NET001",
                    QRCode = "ID-SEED-0001", ProductCode = "PRD.SP001", BoxNo = "BOX-0001", CanNo = "CAN-0001",
                    QRType = "TEM", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvFInventoryOutQR
                {
                    IF_InvOutNo = "PXK20260001", OrgID = "ORG001", IF_InvInNo = "PNK20260001", NetworkID = "NET001",
                    QRCode = "BOX-SEED-0001", ProductCode = "PRD.SP001", BoxNo = "BOX-SEED-0001", CanNo = "CAN-0001",
                    QRType = "BOX", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Chi tiết đơn đặt tem & Phiếu thanh toán (Ord_OrderTempDtl & Pmt_PaymentOrder) ──
        if (!await db.OrdOrderTempDtls.AnyAsync())
        {
            db.OrdOrderTempDtls.AddRange(
                new OrdOrderTempDtl
                {
                    OrderSRNoSys = "ORD-SYS-001", OrgID = "ORG001", ProductCode = "TMP.QR40X30.001", NetworkID = "NET001",
                    ProductName = "Mẫu tem QR chống giả NPK 40x30mm", UnitCode = "TEM", UnitName = "Tem",
                    QtyOrd = 30000, QtyAppr = 30000, UPPrdPrice = 450, UPOrd = 450, UPAppr = 450, UPDc = 0, UPRateDc = 0,
                    TPOrd = 13500000, TPAppr = 13500000, TPDc = 0, VATRateCode = "VAT10", VATRate = 10,
                    TPApprAfterDiffer = 15000000, UPActual = 500, CurrencyCode = "VND", ExchangeRate = 1,
                    OrderStatusDtl = "PENDING", PrintTempCode = "TMP.QR40X30.001", FlagTTXT = "1",
                    ProductCodeEtem = "SP001", ProductionLotNo = "L2026-001", ProductionDate = nowUtc[..10],
                    ShiftInCode = "CA1", KCS = "Nguyễn Thị Mai", ProductImagePath = "/images/tem-npk-40x30.png",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.PmtPaymentOrders.AnyAsync())
        {
            db.PmtPaymentOrders.AddRange(
                new PmtPaymentOrder
                {
                    PmtOrdNoSys = "PMT-SYS-001", NetworkID = "NET001", OrgID = "ORG001",
                    CustomerCodeSysUser = "CTMSYS.KH001", CustomerCodeUser = "KH001", CustomerNameUser = "Công ty TNHH Phân phối Minh Phát",
                    PmtOrdType = "THANHTOAN_DH", PmtMethodType = "TTSAU", OrderNoSys = "ORD-SYS-001", OrderNo = "DH-TEM-2026-001",
                    OrderSysType = "ORDERTEMP", UserCodeOwner = "kien", PmtVal = 5000000, CurrencyCode = "VND", ExchangeRate = 1,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", PmtStatus = "PARTIAL",
                    mc_CustomerCodeSys = "CTMSYS.KH001", mc_CustomerCode = "KH001", mc_CustomerName = "Công ty TNHH Phân phối Minh Phát", mc_MST = "0106881234",
                    Remark = "Thanh toán tạm ứng đợt 1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new PmtPaymentOrder
                {
                    PmtOrdNoSys = "PMT-SYS-002", NetworkID = "NET001", OrgID = "ORG001",
                    CustomerCodeSysUser = "CTMSYS.KH002", CustomerCodeUser = "KH002", CustomerNameUser = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    PmtOrdType = "THANHTOAN_DH", PmtPayGateOSCode = "vpbank", PmtOrdNoPayGate = "VPB-2026-8891", PmtMethodType = "BANK",
                    OrderNoSys = "ORD-SYS-002", OrderNo = "DH-TEM-2026-002",
                    OrderSysType = "ORDERTEMP", UserCodeOwner = "kien", PmtVal = 8000000, CurrencyCode = "VND", ExchangeRate = 1,
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", ApprDTimeUTC = nowUtc, ApprBy = "seed", PmtStatus = "APPROVE",
                    mc_CustomerCodeSys = "CTMSYS.KH002", mc_CustomerCode = "KH002", mc_CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình", mc_MST = "5400456789",
                    Remark = "Thanh toán chuyển khoản VPBank đủ 100%", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 7 Seed: Danh sách Serial/Barcode nhập kho TP (InvF_InventoryInFGInstSerial) ──
        if (!await db.InvFInventoryInFGInstSerials.AnyAsync())
        {
            db.InvFInventoryInFGInstSerials.AddRange(
                new InvFInventoryInFGInstSerial
                {
                    IF_InvInFGNo = "PNKTP-001", PartCode = "SP001", SerialNo = "ETEM-2026-00001",
                    IF_InvInFGISStatus = "PENDING", OrgID = "ORG001", NetworkID = "NET001",
                    mp_PartName = "Phân bón NPK Lâm Thao 20kg", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvFInventoryInFGInstSerial
                {
                    IF_InvInFGNo = "PNKTP-001", PartCode = "SP001", SerialNo = "ETEM-2026-00002",
                    IF_InvInFGISStatus = "PENDING", OrgID = "ORG001", NetworkID = "NET001",
                    mp_PartName = "Phân bón NPK Lâm Thao 20kg", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 8 Seed: Combo Product + PrdBoms + OrdOrdOrderPOs + MstInvOutTypes + MstGlns + CteKdes + EventEvents ──
        if (!await db.Products.AnyAsync(p => p.ProductCode == "PRD.COMBO.01"))
        {
            db.Products.Add(new Product
            {
                Code = "COMBO.01", Name = "Combo Nông Nghiệp & Lọc Nước Mùa Vụ",
                Manufacturer = "Supe Lâm Thao & Karofi", Description = "Combo gồm Phân bón NPK và Máy lọc nước",
                WarrantyMonths = 12, OrgID = "ORG001", NetworkID = "NET001",
                ProductCode = "PRD.COMBO.01", ProductCodeUser = "COMBO.01",
                ProductCodeBase = "PRD.COMBO.01", ProductCodeRoot = "PRD.COMBO.01",
                ProductLevelSys = "ROOTPRD", ProductType = "COMBO", mpt_ProductType = "COMBO", mpt_ProductTypeName = "Combo",
                ProductGrpCode = "GRP.COMBO", mpg_ProductGrpName = "Bộ sản phẩm Combo",
                BrandCode = "LAMTHAO", mb_BrandName = "Lâm Thao",
                UnitCode = "BO", ValConvert = 1, VATRateCode = "VAT10", mvat_VATRate = 10,
                FlagSell = "1", FlagBuy = "0", FlagActive = "1", FlagProduct = "1",
                UPBuy = 0, UPSell = 8500000, CreateDTimeUTC = nowUtc, CreateBy = "seed",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.PrdBoms.AnyAsync())
        {
            db.PrdBoms.AddRange(
                new PrdBom
                {
                    OrgID = "ORG001", OrgIDParent = "ORG001", NetworkID = "NET001",
                    ProductCodeParent = "PRD.COMBO.01", ProductCode = "PRD.SP001",
                    Qty = 5, FlagActive = "1",
                    mp_ProductCode = "PRD.SP001", mp_ProductCodeUser = "SP001",
                    mp_ProductName = "Phân bón NPK Lâm Thao 20kg", mp_UnitCode = "BAO",
                    mp_UPBuy = 210000, mp_UPSell = 265000,
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new PrdBom
                {
                    OrgID = "ORG001", OrgIDParent = "ORG001", NetworkID = "NET001",
                    ProductCodeParent = "PRD.COMBO.01", ProductCode = "PRD.SP003",
                    Qty = 1, FlagActive = "1",
                    mp_ProductCode = "PRD.SP003", mp_ProductCodeUser = "SP003",
                    mp_ProductName = "Máy lọc nước Karofi", mp_UnitCode = "CAI",
                    mp_UPBuy = 4900000, mp_UPSell = 5890000,
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdOrdOrderPOs.AnyAsync())
        {
            db.OrdOrdOrderPOs.AddRange(
                new OrdOrdOrderPO
                {
                    OrderPONo = "PO-2026-0001", OrgID = "ORG001", NetworkID = "NET001",
                    AreaCode = "MB", AreaName = "Miền Bắc",
                    DealerCode = "DL.MB.01", mdls_DealerSubName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    TotalValOrdActual = 52500000, TotalValDiscountActual = 2500000,
                    TotalPriceAfterDiscount = 50000000, TotalValPaid = 30000000, TotalValRemain = 20000000,
                    OrdStatus = "PENDING", CreateDTimeUTC = nowUtc, CreateBy = "seed",
                    Remark = "Đơn đặt hàng đại lý đợt 1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OrdOrdOrderPO
                {
                    OrderPONo = "PO-2026-0002", OrgID = "ORG001", NetworkID = "NET001",
                    AreaCode = "MN", AreaName = "Miền Nam",
                    DealerCode = "DL.MN.02", mdls_DealerSubName = "Công ty TNHH Phân phối Minh Phát",
                    TotalValOrdActual = 85000000, TotalValDiscountActual = 5000000,
                    TotalPriceAfterDiscount = 80000000, TotalValPaid = 80000000, TotalValRemain = 0,
                    OrdStatus = "APPROVE", CreateDTimeUTC = nowUtc, CreateBy = "seed",
                    ApprDTimeUTC = nowUtc, ApprBy = "seed",
                    Remark = "Đơn đặt hàng đã duyệt đủ thanh toán", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstInvOutTypes.AnyAsync())
        {
            db.MstInvOutTypes.AddRange(
                new MstInvOutType
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATBAN",
                    InvOutTypeName = "Xuất bán hàng hóa", FlagActive = "1", FlagStatistic = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstInvOutType
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATMAU",
                    InvOutTypeName = "Xuất đơn hàng mẫu", FlagActive = "1", FlagStatistic = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstInvOutType
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATNOIBO",
                    InvOutTypeName = "Xuất điều chuyển nội bộ", FlagActive = "1", FlagStatistic = "0",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstGlns.AnyAsync())
        {
            db.MstGlns.AddRange(
                new MstGln
                {
                    GLNCode = "8930001000011", GLNName = "Nhà máy Supe Lâm Thao - Phú Thọ",
                    GPSLat = "21.3215", GPSLong = "105.2912", OrgID = "ORG001",
                    FlagActive = "1", Remark = "Cơ sở sản xuất chính",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstGln
                {
                    GLNCode = "8930001000028", GLNName = "Kho trung chuyển Hà Nội",
                    GPSLat = "21.0285", GPSLong = "105.8542", OrgID = "ORG001",
                    FlagActive = "1", Remark = "Kho phân phối miền Bắc",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.CteKdes.AnyAsync())
        {
            var kdes = await db.MstKDEs.AsNoTracking().ToListAsync();
            var ctes = await db.MstCTEs.AsNoTracking().ToListAsync();
            var firstCte = ctes.FirstOrDefault()?.CTECode ?? "CTE.SX";
            if (kdes.Count > 0)
            {
                var idx = 0;
                foreach (var k in kdes.Take(4))
                {
                    db.CteKdes.Add(new CteKde
                    {
                        CTECode = firstCte, KDECode = k.KDECode, NetworkID = "NET001",
                        FlagOSOrgView = "1", FlagKey = idx == 0 ? "1" : "0",
                        KDEDesc = k.KDEDesc, mkde_DataType = k.DataType,
                        mkde_RefNoList = k.RefNoList, mkde_FlagList = k.FlagList,
                        LogLUDTime = nowUtc, LogLUBy = "seed"
                    });
                    idx++;
                }
                await db.SaveChangesAsync();
            }
        }

        if (!await db.EventEvents.AnyAsync())
        {
            var firstCte = (await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync())?.CTECode ?? "CTE.SX";
            db.EventEvents.Add(new EventEvent
            {
                EventNo = "EVT-2026-0001", NetworkID = "NET001", OrgID = "ORG001",
                CTECode = firstCte, CTEDesc = "Sự kiện sản xuất & đóng gói",
                UIStyleCode = "0", GLNOrgCode = "8930001000011", GLNOrgName = "Nhà máy Supe Lâm Thao - Phú Thọ",
                GPSLat = "21.3215", GPSLong = "105.2912",
                CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                EventStatus = "1", Remark = "Sự kiện đóng gói lô L2026-001",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.EventEventSpecs.AnyAsync())
        {
            var firstEvt = await db.EventEvents.AsNoTracking().FirstOrDefaultAsync();
            if (firstEvt != null)
            {
                var cteKdes = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == firstEvt.CTECode).ToListAsync();
                foreach (var ck in cteKdes)
                {
                    db.EventEventSpecs.Add(new EventEventSpec
                    {
                        EventNo = firstEvt.EventNo, CTECode = firstEvt.CTECode, KDECode = ck.KDECode,
                        NetworkID = "NET001", KDEValue = ck.FlagKey == "1" ? "L2026-001" : "Đạt chuẩn QC",
                        EventStatusSpec = "1", KDEDesc = ck.KDEDesc,
                        FlagOSOrgView = ck.FlagOSOrgView, mkde_DataType = ck.mkde_DataType,
                        mkde_RefNoList = ck.mkde_RefNoList, mkde_FlagList = ck.mkde_FlagList,
                        ctekde_FlagKey = ck.FlagKey, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                    });
                }
                await db.SaveChangesAsync();
            }
        }

        // ── Wave 9 Seed: 12 màn CHUA_CO cụm V21 ──
        if (!await db.DvpInvStampUserImportErrs.AnyAsync())
        {
            db.DvpInvStampUserImportErrs.Add(new DvpInvStampUserImportErr
            {
                IF_SUIENo = "SUIE-2026-0001", NetworkID = "NET001", OrgID = "ORG001",
                ImportDTime = nowUtc[..10], Qty = 2, FlagActive = "1",
                Remark = "Đợt tem in lỗi mực nhòe ca sáng", LogLUDTime = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.DvpInvStampUserImportErrDtls.AnyAsync())
        {
            db.DvpInvStampUserImportErrDtls.AddRange(
                new DvpInvStampUserImportErrDtl
                {
                    IF_SUIENo = "SUIE-2026-0001", IDNo_User = "ID-ERR-0001",
                    IDNo_UserRemark = "ID-ERR-0001-IN-MO", NetworkID = "NET001", OrgID = "ORG001",
                    FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new DvpInvStampUserImportErrDtl
                {
                    IF_SUIENo = "SUIE-2026-0001", IDNo_User = "ID-ERR-0002",
                    IDNo_UserRemark = "ID-ERR-0002-RACH-TEM", NetworkID = "NET001", OrgID = "ORG001",
                    FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvInventoryBalanceLots.AnyAsync())
        {
            db.InvInventoryBalanceLots.AddRange(
                new InvInventoryBalanceLot
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HN.A01",
                    ProductCode = "PRD.SP001", ProductLotNo = "L2026-001",
                    QtyTotalOK = 250m, QtyBlockOK = 40m, QtyAvailOK = 210m,
                    QtyTotalNG = 2m, QtyBlockNG = 0m, QtyAvailNG = 2m,
                    ProductionDate = "2026-03-01", ExpiredDate = "2028-03-01", ValDateExpired = 730m,
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventoryBalanceLot
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HCM.C01",
                    ProductCode = "PRD.SP002", ProductLotNo = "DL2026-02",
                    QtyTotalOK = 120m, QtyBlockOK = 24m, QtyAvailOK = 96m,
                    QtyTotalNG = 0m, QtyBlockNG = 0m, QtyAvailNG = 0m,
                    ProductionDate = "2026-02-15", ExpiredDate = "2029-02-15", ValDateExpired = 1095m,
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryOutInstLots.AnyAsync())
        {
            db.InvFInventoryOutInstLots.AddRange(
                new InvFInventoryOutInstLot
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001",
                    InvCodeOutActual = "KHO.HN.A01", ProductCodeRoot = "PRD.SP001", ProductCode = "PRD.SP001",
                    ProductLotNo = "L2026-001", Qty = 40m, QtyInv = 250m, ValConvert = 1m,
                    ProductionDate = "2026-03-01", ExpiredDate = "2028-03-01",
                    IF_InvOutILStatus = "APPROVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvFInventoryOutInstLot
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260002",
                    InvCodeOutActual = "KHO.HCM.C01", ProductCodeRoot = "PRD.SP002", ProductCode = "PRD.SP002",
                    ProductLotNo = "DL2026-02", Qty = 24m, QtyInv = 120m, ValConvert = 1m,
                    ProductionDate = "2026-02-15", ExpiredDate = "2029-02-15",
                    IF_InvOutILStatus = "PENDING", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryOutInstSerials.AnyAsync())
        {
            db.InvFInventoryOutInstSerials.AddRange(
                new InvFInventoryOutInstSerial
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001",
                    InvCodeOutActual = "KHO.HN.B02", ProductCodeRoot = "PRD.SP003", ProductCode = "PRD.SP003",
                    SerialNo = "KRF-2026-0001", ProductLotNo = "L2026-003",
                    IF_InvOutISStatus = "APPROVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvFInventoryOutInstSerial
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001",
                    InvCodeOutActual = "KHO.HN.B02", ProductCodeRoot = "PRD.SP003", ProductCode = "PRD.SP003",
                    SerialNo = "KRF-2026-0002", ProductLotNo = "L2026-003",
                    IF_InvOutISStatus = "APPROVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryOutCovers.AnyAsync())
        {
            db.InvFInventoryOutCovers.AddRange(
                new InvFInventoryOutCover
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260001",
                    InvCodeOutActual = "KHO.HN.A01", ListInvCodeOutActual = "KHO.HN.A01", ListInvNameOutActual = "Kho Hà Nội - Kệ A01",
                    ProductCodeRoot = "PRD.SP001", mp_root_ProductCodeBase = "PRD.SP001",
                    mp_root_ProductCodeUser = "SP001", mp_root_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ProductType = "PRODUCT", UnitCode = "BAO", ValConvert = 1m,
                    Qty = 40m, QtyInv = 250m, QtyTotolOK = 250m, UPOut = 265000m, UPOutDesc = 5000m,
                    ValOut = 10600000m, ValOutDesc = 200000m, ValOutAfterDesc = 10400000m,
                    FlagLot = "1", FlagSerial = "0", IF_InvOutStatusDtl = "APPROVE",
                    Remark = "Xuất giao đại lý Minh Phát", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvFInventoryOutCover
                {
                    OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = "PXK20260002",
                    InvCodeOutActual = "KHO.HCM.C01", ListInvCodeOutActual = "KHO.HCM.C01", ListInvNameOutActual = "Kho TP.HCM - Kệ C01",
                    ProductCodeRoot = "PRD.SP002", mp_root_ProductCodeBase = "PRD.SP002",
                    mp_root_ProductCodeUser = "SP002", mp_root_ProductName = "Rượu vang Đà Lạt 750ml",
                    ProductType = "PRODUCT", UnitCode = "CHAI", ValConvert = 1m,
                    Qty = 24m, QtyInv = 120m, QtyTotolOK = 120m, UPOut = 185000m, UPOutDesc = 0m,
                    ValOut = 4440000m, ValOutDesc = 0m, ValOutAfterDesc = 4440000m,
                    FlagLot = "1", FlagSerial = "0", IF_InvOutStatusDtl = "PENDING",
                    Remark = "Xuất chéo đơn hàng mẫu", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstAreas.AnyAsync())
        {
            db.MstAreas.AddRange(
                new MstArea
                {
                    OrgID = "ORG001", NetworkID = "NET001", AreaCode = "KV.BAC", AreaCodeUser = "MB",
                    AreaCodeParent = "", AreaBUCode = "KV.BAC", AreaBUPattern = "KV.BAC", AreaLevel = 1,
                    AreaName = "Miền Bắc", AreaDesc = "Vùng thị trường miền Bắc", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstArea
                {
                    OrgID = "ORG001", NetworkID = "NET001", AreaCode = "KV.HN", AreaCodeUser = "HN",
                    AreaCodeParent = "KV.BAC", AreaBUCode = "KV.HN", AreaBUPattern = "KV.BAC/KV.HN", AreaLevel = 2,
                    AreaName = "Hà Nội", AreaDesc = "Thị trường Hà Nội", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstArea
                {
                    OrgID = "ORG001", NetworkID = "NET001", AreaCode = "KV.NAM", AreaCodeUser = "MN",
                    AreaCodeParent = "", AreaBUCode = "KV.NAM", AreaBUPattern = "KV.NAM", AreaLevel = 1,
                    AreaName = "Miền Nam", AreaDesc = "Vùng thị trường miền Nam", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCustomerInAreas.AnyAsync())
        {
            db.MstCustomerInAreas.AddRange(
                new MstCustomerInArea
                {
                    CustomerCodeSys = "CTMSYS.KH001", OrgID = "ORG001", NetworkID = "NET001",
                    AreaCode = "KV.HN", ma_AreaName = "Hà Nội", ma_AreaCodeParent = "KV.BAC",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerInArea
                {
                    CustomerCodeSys = "CTMSYS.KH002", OrgID = "ORG001", NetworkID = "NET001",
                    AreaCode = "KV.BAC", ma_AreaName = "Miền Bắc", ma_AreaCodeParent = "",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MapCustomerAndAreas.AnyAsync())
        {
            db.MapCustomerAndAreas.AddRange(
                new MapCustomerAndArea
                {
                    CustomerCodeSys = "CTMSYS.KH001", OrgID = "ORG001", NetworkID = "NET001",
                    MarketAreaCode = "KV.HN", mma_MarketAreaCode = "KV.HN", mma_MarketAreaName = "Hà Nội",
                    FlagActive = "1", Remark = "Khu vực chính thức đại lý Minh Phát",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MapCustomerAndArea
                {
                    CustomerCodeSys = "CTMSYS.KH002", OrgID = "ORG001", NetworkID = "NET001",
                    MarketAreaCode = "KV.BAC", mma_MarketAreaCode = "KV.BAC", mma_MarketAreaName = "Miền Bắc",
                    FlagActive = "1", Remark = "Khu vực phân phối Hòa Bình",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCustomerGroups.AnyAsync())
        {
            db.MstCustomerGroups.AddRange(
                new MstCustomerGroup
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerGrpCode = "NKH.DL",
                    CustomerGrpCodeParent = "", CustomerGrpBUCode = "NKH.DL", CustomerGrpBUPattern = "NKH.DL",
                    CustomerGrpLevel = 1, CustomerGrpName = "Đại lý phân phối", CustomerGrpDesc = "Hệ thống đại lý cấp 1 & 2",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerGroup
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerGrpCode = "NKH.DL.VIP",
                    CustomerGrpCodeParent = "NKH.DL", CustomerGrpBUCode = "NKH.DL.VIP", CustomerGrpBUPattern = "NKH.DL/NKH.DL.VIP",
                    CustomerGrpLevel = 2, CustomerGrpName = "Đại lý VIP", CustomerGrpDesc = "Đại lý doanh số > 1 tỷ/năm",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerGroup
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerGrpCode = "NKH.LE",
                    CustomerGrpCodeParent = "", CustomerGrpBUCode = "NKH.LE", CustomerGrpBUPattern = "NKH.LE",
                    CustomerGrpLevel = 1, CustomerGrpName = "Khách hàng lẻ", CustomerGrpDesc = "Người tiêu dùng cuối",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstCustomerSources.AnyAsync())
        {
            db.MstCustomerSources.AddRange(
                new MstCustomerSource
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerSourceCode = "NGUON.TRUCTIEP",
                    CustomerSourceCodeParent = "", CustomerSourceBUCode = "NGUON.TRUCTIEP", CustomerSourceBUPattern = "NGUON.TRUCTIEP",
                    CustomerSourceLevel = 1, CustomerSourceName = "Kinh doanh trực tiếp", CustomerSourceDesc = "Salesman khai thác thị trường",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerSource
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerSourceCode = "NGUON.ONLINE",
                    CustomerSourceCodeParent = "", CustomerSourceBUCode = "NGUON.ONLINE", CustomerSourceBUPattern = "NGUON.ONLINE",
                    CustomerSourceLevel = 1, CustomerSourceName = "Kênh trực tuyến", CustomerSourceDesc = "Nguồn khách hàng Online",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerSource
                {
                    OrgID = "ORG001", NetworkID = "NET001", CustomerSourceCode = "NGUON.WEB",
                    CustomerSourceCodeParent = "NGUON.ONLINE", CustomerSourceBUCode = "NGUON.WEB", CustomerSourceBUPattern = "NGUON.ONLINE/NGUON.WEB",
                    CustomerSourceLevel = 2, CustomerSourceName = "Website InBrand", CustomerSourceDesc = "Đăng ký qua cổng web",
                    FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.PrdAttributes.AnyAsync())
        {
            db.PrdAttributes.AddRange(
                new PrdAttribute
                {
                    OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP001",
                    AttributeCode = "HAM_LUONG", AttributeValue = "16-16-8+TE", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new PrdAttribute
                {
                    OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP003",
                    AttributeCode = "CONG_SUAT", AttributeValue = "10 Lõi RO", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync(p => p.ProductLevelSys == "L2PRD"))
        {
            db.Products.Add(new Product
            {
                Code = "SP001-TAN", Name = "Phân bón NPK Lâm Thao (Quy đổi Tấn)", Manufacturer = "Supe Lâm Thao", WarrantyMonths = 0,
                OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD.SP001.TAN", ProductCodeBase = "PRD.SP001", ProductCodeRoot = "PRD.SP001",
                ProductLevelSys = "L2PRD", ProductCodeUser = "SP001-TAN", ProductType = "PRODUCT", mpt_ProductType = "PRODUCT", mpt_ProductTypeName = "Hàng hóa",
                ProductGrpCode = "GRP.PHANBON", mpg_ProductGrpName = "Phân bón nông nghiệp", BrandCode = "BR.LAMTHAO", mb_BrandName = "Supe Lâm Thao",
                ProductName = "Phân bón NPK Lâm Thao (Quy đổi Tấn)", UnitCode = "TAN", ValConvert = 50m,
                VATRateCode = "VAT0", mvat_VATRate = 0, UPBuy = 10200000m, UPSell = 12800000m,
                FlagSell = "1", FlagBuy = "1", FlagLot = "1", FlagSerial = "0", FlagFG = "1", FlagProduct = "1",
                FlagActive = "1", CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MstLoyaltyPrograms.AnyAsync())
        {
            db.MstLoyaltyPrograms.Add(new MstLoyaltyProgram
            {
                ProgramNoSys = "LPT.2026.001", NetworkID = "NET001", OrgID = "ORG001",
                ProgramNo = "CT-TICHDiem-2026", ProgramName = "Tích điểm đổi quà Nông nghiệp 2026",
                EffDateProgramStart = "2026-01-01", EffDateProgramEnd = "2026-12-31",
                EffDatePointStart = "2026-01-01", EffDatePointEnd = "2027-01-31",
                FlagActive = "1", Remark = "Tích điểm khi quét tem xác thực",
                CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc,
                LogLUBy = "seed", LogLUDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MstLoyaltyProgramDtls.AnyAsync())
        {
            db.MstLoyaltyProgramDtls.AddRange(
                new MstLoyaltyProgramDtl
                {
                    OrgID = "ORG001", ProgramNoSys = "LPT.2026.001", NetworkID = "NET001",
                    ProductGrpCode = "GRP.PHANBON", ProductCode = "PRD.SP001",
                    ProductCodeUser = "SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                    md_ProductCodeUser = "SP001", md_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ValPoint = 10m, ValeTEMCoin = 1000m, FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstLoyaltyProgramDtl
                {
                    OrgID = "ORG001", ProgramNoSys = "LPT.2026.001", NetworkID = "NET001",
                    ProductGrpCode = "GRP.GIADUNG", ProductCode = "PRD.SP003",
                    ProductCodeUser = "SP003", ProductName = "Máy lọc nước Karofi",
                    md_ProductCodeUser = "SP003", md_ProductName = "Máy lọc nước Karofi",
                    ValPoint = 50m, ValeTEMCoin = 5000m, FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 10 seed data ──
        if (!await db.DvpInvStampUsers.AnyAsync())
        {
            db.DvpInvStampUsers.Add(new DvpInvStampUser
            {
                IF_SUINo = "SUI-2026-001", NetworkID = "NET001", OrgID = "ORG001",
                ImportDTime = DateTime.UtcNow.ToString("yyyy-MM-dd"), FlagActive = "1",
                Remark = "Đợt mapping tem xuất khẩu Uzbekistan mẫu",
                LogLUDTime = nowUtc, LogLUBy = "seed"
            });
            db.DvpInvStampUserDtls.AddRange(
                new DvpInvStampUserDtl
                {
                    IF_SUINo = "SUI-2026-001", IDNo_User = "UZ89360123", IDNo_UserRemark = "UZ8936012340011-0001",
                    NetworkID = "NET001", OrgID = "ORG001", ImportDTime = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new DvpInvStampUserDtl
                {
                    IF_SUINo = "SUI-2026-001", IDNo_User = "UZ89360123", IDNo_UserRemark = "UZ8936012340011-0002",
                    NetworkID = "NET001", OrgID = "ORG001", ImportDTime = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.RptOrderSummaryTotalProductForInvs.AnyAsync())
        {
            db.RptOrderSummaryTotalProductForInvs.AddRange(
                new RptOrderSummaryTotalProductForInv
                {
                    OrderNoSys = "ORD-SYS-001", OrderNo = "DH-TEM-2026-001", OrderType = "ORDERTEMP", OrgID = "ORG001",
                    ProductCode = "PRD.SP001", ProductCodeUser = "SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ProductCodeBase = "PRD.SP001", ProductCodeRoot = "PRD.SP001", CustomerCodeSys = "CTMSYS.KH001",
                    UnitCode = "BAO", QtyAppr = 500m, QtyInvOutAvail = 350m, QtyTotalOK = 200m, UPSell = 265000m,
                    ValConvert = 1m, FlagLo = "1", FlagCombo = "0", FlagSerial = "0"
                },
                new RptOrderSummaryTotalProductForInv
                {
                    OrderNoSys = "ORD-SYS-001", OrderNo = "DH-TEM-2026-001", OrderType = "ORDERTEMP", OrgID = "ORG001",
                    ProductCode = "PRD.SP003", ProductCodeUser = "SP003", ProductName = "Máy lọc nước Karofi",
                    ProductCodeBase = "PRD.SP003", ProductCodeRoot = "PRD.SP003", CustomerCodeSys = "CTMSYS.KH001",
                    UnitCode = "CAI", QtyAppr = 30m, QtyInvOutAvail = 25m, QtyTotalOK = 30m, UPSell = 5890000m,
                    ValConvert = 1m, FlagLo = "0", FlagCombo = "0", FlagSerial = "1"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryOutAttachFiles.AnyAsync())
        {
            db.InvFInventoryOutAttachFiles.Add(new InvFInventoryOutAttachFile
            {
                Idx = 1, IF_InvOutNo = "PXK20260001", NetworkID = "NET001",
                AttachFilePath = "/uploads/pxk20260001-bienban.pdf",
                AttachFileSpec = "application/pdf", FlagIsFilePath = "1",
                AttachFileName = "BienBanGiaoHang_PXK20260001.pdf",
                AttachFileDesc = "Biên bản bàn giao hàng hóa xuất kho",
                FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.MstMarketAreas.AnyAsync())
        {
            db.MstMarketAreas.AddRange(
                new MstMarketArea
                {
                    MarketAreaCode = "VTT.MIENBAC", OrgID = "ORG001", NetworkID = "NET001",
                    MarketAreaName = "Thị trường Miền Bắc", MarketAreaType = "REGION",
                    MarketAreaDesc = "Phân phối khu vực đồng bằng sông Hồng & trung du", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstMarketArea
                {
                    MarketAreaCode = "VTT.MIENNAM", OrgID = "ORG001", NetworkID = "NET001",
                    MarketAreaName = "Thị trường Miền Nam", MarketAreaType = "REGION",
                    MarketAreaDesc = "Phân phối khu vực Đông Nam Bộ & ĐBSCL", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstProvinces.AnyAsync())
        {
            db.MstProvinces.AddRange(
                new MstProvince { ProvinceCode = "01", ProvinceName = "Thành phố Hà Nội", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProvince { ProvinceCode = "79", ProvinceName = "Thành phố Hồ Chí Minh", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProvince { ProvinceCode = "25", ProvinceName = "Tỉnh Phú Thọ", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstDistricts.AnyAsync())
        {
            db.MstDistricts.AddRange(
                new MstDistrict { DistrictCode = "001", ProvinceCode = "01", DistrictName = "Quận Ba Đình", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "005", ProvinceCode = "01", DistrictName = "Quận Cầu Giấy", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "760", ProvinceCode = "79", DistrictName = "Quận 1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstDistrict { DistrictCode = "227", ProvinceCode = "25", DistrictName = "Thành phố Việt Trì", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstWards.AnyAsync())
        {
            db.MstWards.AddRange(
                new MstWard { WardCode = "00001", NetworkID = "NET001", ProvinceCode = "01", DistrictCode = "001", WardName = "Phường Phúc Xá", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstWard { WardCode = "00166", NetworkID = "NET001", ProvinceCode = "01", DistrictCode = "005", WardName = "Phường Dịch Vọng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstWard { WardCode = "26734", NetworkID = "NET001", ProvinceCode = "79", DistrictCode = "760", WardName = "Phường Bến Nghé", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstWard { WardCode = "07924", NetworkID = "NET001", ProvinceCode = "25", DistrictCode = "227", WardName = "Phường Gia Cẩm", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.CustomerDynamicFields.AnyAsync())
        {
            db.CustomerDynamicFields.Add(new CustomerDynamicField
            {
                OrgID = "ORG001", NetworkID = "NET001",
                Detail = "[{\"Code\":\"HAN_MUC_CONG_NO\",\"Title\":\"Hạn mức công nợ (VND)\",\"DataType\":3,\"ControlType\":1,\"DefaultValue\":\"100000000\"},{\"Code\":\"KENH_PHAN_PHOI\",\"Title\":\"Kênh phân phối\",\"DataType\":1,\"ControlType\":3,\"DefaultValue\":\"Cấp 1\"}]",
                FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // ── Wave 11 Seeders ──
        if (!await db.InvInventorySecrets.AnyAsync())
        {
            db.InvInventorySecrets.AddRange(
                new InvInventorySecret
                {
                    SerialNo = "SEC-2026-0001", NetworkID = "NET001", MST = "0102030405", OrgID = "ORG001",
                    GenTimesNo = "GT2026001", SecretNo = "88912345", QR_SerialNo = "QR-SEC-2026-0001",
                    FlagMap = "1", FlagUsed = "0", Remark = "Tem bí mật lô 01 chưa kích hoạt",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventorySecret
                {
                    SerialNo = "SEC-2026-0002", NetworkID = "NET001", MST = "0102030405", OrgID = "ORG001",
                    GenTimesNo = "GT2026001", SecretNo = "88912346", QR_SerialNo = "QR-SEC-2026-0002",
                    FlagMap = "1", FlagUsed = "1", Remark = "Tem bí mật đã cấp phát",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvInventorySecret
                {
                    SerialNo = "SEC-2026-0003", NetworkID = "NET001", MST = "0102030405", OrgID = "ORG001",
                    GenTimesNo = "GT2026002", SecretNo = "88912347", QR_SerialNo = "QR-SEC-2026-0003",
                    FlagMap = "0", FlagUsed = "0", Remark = "Tem dự phòng đợt 2",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvFInventoryInInstLots.AnyAsync())
        {
            var invIn = await db.InventoryIns.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync();
            var invInNo = invIn?.IF_InvInNo ?? "PNK.SEED01";
            db.InvFInventoryInInstLots.AddRange(
                new InvFInventoryInInstLot
                {
                    IF_InvInNo = invInNo, InvCodeInActual = "KHO.HN", ProductCode = "PRD.SP001",
                    ProductLotNo = "LOT-IN-2026-01", NetworkID = "NET001", Qty = 100m,
                    ProductionDate = "2026-01-15", ExpiredDate = "2028-01-15", ValDateExpired = "730",
                    Remark = "Lô nhập phân bón NPK đầu năm", IF_InvInILStatus = "PENDING",
                    mp_ProductCode = "PRD.SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductCodeUser = "SP001", mp_ProductCodeBase = "PRD.SP001",
                    mp_FlagLot = "1", mp_FlagSerial = "0", mp_ValConvert = 1m,
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstGovIDTypes.AnyAsync())
        {
            db.MstGovIDTypes.AddRange(
                new MstGovIDType { GovIDType = "CCCD", NetworkID = "NET001", GovIDTypeName = "Căn cước công dân", Remark = "Thẻ CCCD gắn chip", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstGovIDType { GovIDType = "CMND", NetworkID = "NET001", GovIDTypeName = "Chứng minh nhân dân", Remark = "CMND 9/12 số", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstGovIDType { GovIDType = "HOCHIEU", NetworkID = "NET001", GovIDTypeName = "Hộ chiếu (Passport)", Remark = "Hộ chiếu phổ thông", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstDataTypes.AnyAsync())
        {
            db.MstDataTypes.AddRange(
                new MstDataType { DataType = "STRING", NetworkID = "NET001", DataTypeDesc = "Chuỗi ký tự (STRING)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstDataType { DataType = "NUMBER", NetworkID = "NET001", DataTypeDesc = "Số thực / nguyên (NUMBER)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstDataType { DataType = "DATE", NetworkID = "NET001", DataTypeDesc = "Ngày tháng (DATE)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstDataType { DataType = "DATETIME", NetworkID = "NET001", DataTypeDesc = "Ngày giờ (DATETIME)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstDataType { DataType = "SELECTLIST", NetworkID = "NET001", DataTypeDesc = "Danh sách chọn tĩnh (SELECTLIST)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstDataType { DataType = "MASTER", NetworkID = "NET001", DataTypeDesc = "Danh mục tham chiếu (MASTER)", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstMasterDatas.AnyAsync())
        {
            db.MstMasterDatas.AddRange(
                new MstMasterData { MDCode = "MD.PRODUCT", NetworkID = "NET001", TableName = "Mst_Product — Hàng hóa", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstMasterData { MDCode = "MD.CUSTOMER", NetworkID = "NET001", TableName = "Mst_Customer — Khách hàng / Đối tác", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstMasterData { MDCode = "MD.INVENTORY", NetworkID = "NET001", TableName = "Mst_Inventory — Kho hàng", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstMasterData { MDCode = "MD.GLN", NetworkID = "NET001", TableName = "Mst_GLN — Địa điểm truy xuất", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstTplViewEvents.AnyAsync())
        {
            db.MstTplViewEvents.AddRange(
                new MstTplViewEvent
                {
                    TplVECode = "TPLVE01", NetworkID = "NET001", TplVEDesc = "Mẫu chuẩn sự kiện truy xuất nông nghiệp",
                    CTECode = "CTE.SX", mcte_CTEDesc = "Sản xuất / Đóng gói",
                    TplVEDetail = "<div class=\"tpl-event\"><h4>{{CTEDesc}}</h4><p>Mã sự kiện: {{EventNo}} · Địa điểm: {{GLNOrgName}}</p></div>",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    Remark = "Mẫu mặc định áp dụng cho các sự kiện truy xuất", FlagActive = "1", FlagBG = "0",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed", ELTSTplVEId = "ELTS-TPL-001", FunctionActionType = "CREATE"
                },
                new MstTplViewEvent
                {
                    TplVECode = "TPLVE02", NetworkID = "NET001", TplVEDesc = "Mẫu vận chuyển & phân phối đại lý",
                    CTECode = "CTE.VC", mcte_CTEDesc = "Vận chuyển xuất kho",
                    TplVEDetail = "<div class=\"tpl-event-ship\"><h4>{{CTEDesc}}</h4><p>GPS: {{GPSLat}}, {{GPSLong}}</p></div>",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    Remark = "Mẫu dùng cho bước vận chuyển", FlagActive = "1", FlagBG = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed", ELTSTplVEId = "ELTS-TPL-002", FunctionActionType = "CREATE"
                });
            await db.SaveChangesAsync();
        }

        // ── Wave 12 Seeders ──
        if (!await db.RptInvVerifiedIDInOutByPeriods.AnyAsync())
        {
            var todayDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            db.RptInvVerifiedIDInOutByPeriods.AddRange(
                new RptInvVerifiedIDInOutByPeriod
                {
                    Factory = "Xưởng Đóng Gói Số 1 - Lâm Thao",
                    CreateDTime = $"{todayDate} 08:15:00",
                    RefNoSys = "PXK20260001",
                    CustomerName = "Công ty TNHH Phân phối Minh Phát",
                    AreaName = "Miền Bắc",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    QtyInit = 500m,
                    QtyVerified = 485m,
                    QtyRemain = 15m,
                    UnitCode = "BOX",
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                },
                new RptInvVerifiedIDInOutByPeriod
                {
                    Factory = "Xưởng Đóng Gói Số 2 - Việt Trì",
                    CreateDTime = $"{todayDate} 09:30:00",
                    RefNoSys = "PXK20260002",
                    CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    AreaName = "Tây Bắc",
                    ProductName = "Rượu vang Đà Lạt 750ml",
                    QtyInit = 300m,
                    QtyVerified = 300m,
                    QtyRemain = 0m,
                    UnitCode = "BOX",
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                },
                new RptInvVerifiedIDInOutByPeriod
                {
                    Factory = "Xưởng Lắp Ráp Hà Nội",
                    CreateDTime = $"{todayDate} 10:45:00",
                    RefNoSys = "PXK20260003",
                    CustomerName = "Siêu thị Điện máy Xanh Miền Trung",
                    AreaName = "Miền Trung",
                    ProductName = "Máy lọc nước Karofi",
                    QtyInit = 1200m,
                    QtyVerified = 1180m,
                    QtyRemain = 20m,
                    UnitCode = "DONVI",
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.DvpInvStampGeneralBalances.AnyAsync())
        {
            db.DvpInvStampGeneralBalances.AddRange(
                new DvpInvStampGeneralBalance
                {
                    NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP001", InvCode = "KHO.HN.A01", InvLocalCode = "KE-A01-T1",
                    LotNo = "LOT-IN-2026-01",
                    CreateDTime = nowUtc, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed",
                    LogLUDTime = nowUtc, LogLUBy = "seed",
                    QtyID = 250m,
                    mp_ProductCode = "PRD.SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductCodeBase = "PRD.SP001", mp_ProductCodeUser = "SP001",
                    mp_UnitCode = "BAO", mp_ValConvert = 1m,
                    mii_InvCode = "KHO.HN.A01", mii_InvName = "Kho Hà Nội - Kệ A01", mp_FlagSerial = "0"
                },
                new DvpInvStampGeneralBalance
                {
                    NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP001", InvCode = "KHO.TONG", InvLocalCode = "KE-TONG-01",
                    LotNo = "LOT-IN-2026-02",
                    CreateDTime = nowUtc, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed",
                    LogLUDTime = nowUtc, LogLUBy = "seed",
                    QtyID = 800m,
                    mp_ProductCode = "PRD.SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductCodeBase = "PRD.SP001", mp_ProductCodeUser = "SP001",
                    mp_UnitCode = "BAO", mp_ValConvert = 1m,
                    mii_InvCode = "KHO.TONG", mii_InvName = "Kho Tổng Công Ty", mp_FlagSerial = "0"
                },
                new DvpInvStampGeneralBalance
                {
                    NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP002", InvCode = "KHO.HCM.C01", InvLocalCode = "KE-C01-02",
                    LotNo = "LOT-VANG-2026-01",
                    CreateDTime = nowUtc, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed",
                    LogLUDTime = nowUtc, LogLUBy = "seed",
                    QtyID = 120m,
                    mp_ProductCode = "PRD.SP002", mp_ProductName = "Rượu vang Đà Lạt 750ml",
                    mp_ProductCodeBase = "PRD.SP002", mp_ProductCodeUser = "SP002",
                    mp_UnitCode = "THUNG", mp_ValConvert = 6m,
                    mii_InvCode = "KHO.HCM.C01", mii_InvName = "Kho TP.HCM - Kệ C01", mp_FlagSerial = "1"
                },
                new DvpInvStampGeneralBalance
                {
                    NetworkID = "NET001", OrgID = "ORG001",
                    ProductCode = "PRD.SP003", InvCode = "KHO.HN.B02", InvLocalCode = "KE-B02-01",
                    LotNo = "LOT-KAROFI-2026",
                    CreateDTime = nowUtc, CreateBy = "seed", LUDTime = nowUtc, LUBy = "seed",
                    LogLUDTime = nowUtc, LogLUBy = "seed",
                    QtyID = 30m,
                    mp_ProductCode = "PRD.SP003", mp_ProductName = "Máy lọc nước Karofi",
                    mp_ProductCodeBase = "PRD.SP003", mp_ProductCodeUser = "SP003",
                    mp_UnitCode = "CAI", mp_ValConvert = 1m,
                    mii_InvCode = "KHO.HN.B02", mii_InvName = "Kho Hà Nội - Kệ B02", mp_FlagSerial = "1"
                });
            await db.SaveChangesAsync();
        }
        await TurboBSeeder.SeedAsync(db);
        await TurboBWave2Seeder.SeedAsync(db);
        await TurboBWave3Seeder.SeedAsync(db);
        await TurboBWave4Seeder.SeedAsync(db);
        await TurboBWave5Seeder.SeedAsync(db);
        await TurboBWave6Seeder.SeedAsync(db);
        await TurboBWave7Seeder.SeedAsync(db);
        await TurboBWave8Seeder.SeedAsync(db);
        await TurboBWave9Seeder.SeedAsync(db);
        await TurboBWave10Seeder.SeedAsync(db);
        await TurboBWave11Seeder.SeedAsync(db);
        await Wave13RichSeeder.SeedAsync(db);
        await MiniStamp.Endpoints.MasterCatalogSeeder.SeedAsync(db);
        await InBrandGapSeeder.SeedAsync(db);
        await EnterpriseTraceAuditSeeder.SeedAsync(db);

        // ── Enterprise Lifecycle & Fraud Alert Seeding ──
        var seedBatches = await db.Batches.OrderBy(b => b.Id).ToListAsync();
        var dirtyBatch = false;
        foreach (var b in seedBatches)
        {
            if (string.IsNullOrWhiteSpace(b.LifecycleStatus))
            {
                b.LifecycleStatus = "AssignedToOutbound";
                b.AssignedAreaCode ??= "MB";
                dirtyBatch = true;
            }
            if (b.LifecycleStatus == "Generated" && await db.Stamps.AnyAsync(s => s.BatchId == b.Id && s.Status == StampStatus.Activated))
            {
                b.LifecycleStatus = "ActivatedByCustomer";
                b.AssignedAreaCode ??= "MB";
                dirtyBatch = true;
            }
        }
        if (dirtyBatch) await db.SaveChangesAsync();

        if (!await db.StampFraudAlerts.AnyAsync())
        {
            var firstStamp = await db.Stamps.Include(s => s.Product).Include(s => s.Batch).OrderBy(s => s.Id).FirstOrDefaultAsync();
            if (firstStamp != null)
            {
                db.StampFraudAlerts.AddRange(
                    new StampFraudAlert
                    {
                        AlertNo = "FRD-260801-0001",
                        StampId = firstStamp.Id,
                        QrId = firstStamp.QrId,
                        ProductId = firstStamp.ProductId,
                        ProductName = firstStamp.Product?.Name,
                        BatchId = firstStamp.BatchId,
                        BatchCode = firstStamp.Batch?.Code,
                        AlertType = "IMPOSSIBLE_TRAVEL",
                        Severity = "CRITICAL",
                        RiskScore = 92,
                        PreviousLat = 21.0285,
                        PreviousLng = 105.8542,
                        CurrentLat = 10.8231,
                        CurrentLng = 106.6297,
                        DistanceKm = 1138.5,
                        TravelSpeedKmh = 2277.0,
                        AssignedAreaCode = "MB",
                        DetectedArea = "MN",
                        IpAddress = "118.70.12.45",
                        Status = "OPEN",
                        DetectedAtUtc = DateTime.UtcNow.AddHours(-6)
                    },
                    new StampFraudAlert
                    {
                        AlertNo = "FRD-260801-0002",
                        StampId = firstStamp.Id,
                        QrId = firstStamp.QrId,
                        ProductId = firstStamp.ProductId,
                        ProductName = firstStamp.Product?.Name,
                        BatchId = firstStamp.BatchId,
                        BatchCode = firstStamp.Batch?.Code,
                        AlertType = "GEO_ANOMALY",
                        Severity = "HIGH",
                        RiskScore = 60,
                        AssignedAreaCode = "MB",
                        DetectedArea = "MT",
                        IpAddress = "14.161.22.91",
                        Status = "INVESTIGATING",
                        ResolutionNote = "Đang xác minh với đại lý khu vực miền Trung",
                        DetectedAtUtc = DateTime.UtcNow.AddDays(-1)
                    });
                await db.SaveChangesAsync();
            }
        }

        // Làm giàu dữ liệu chi tiết Phiếu nhập kho đa dòng (NSX/HSD) + mã QR định danh từng sản phẩm (idempotent)
        await EnrichInventoryInDetailDataAsync(db);

        // Luôn chạy bộ làm sạch dữ liệu thương hiệu cũ (idempotent) trên cả PostgreSQL và SQLite ở mỗi lần khởi động
        await SanitizeLegacyBrandDataAsync(db);
    }

    /// <summary>
    /// Bổ sung tự động (idempotent) các dòng hàng hóa (có đủ Số lô SX, NSX, HSD, đơn giá)
    /// và danh sách mã QR định danh từng sản phẩm cho các phiếu nhập kho mẫu đang còn thưa dữ liệu.
    /// </summary>
    public static async Task EnrichInventoryInDetailDataAsync(AppDbContext db)
    {
        var invIns = await db.InventoryIns.OrderBy(x => x.Id).ToListAsync();
        if (invIns.Count == 0) return;

        var products = await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
        if (products.Count == 0) return;

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.UtcNow.Date;
        var allDtls = await db.InventoryInDtls.ToListAsync();
        var allVids = await db.InventoryVerifiedIDs.AsNoTracking()
            .Select(v => new { v.IF_InvInNo, v.IDNo })
            .ToListAsync();
        var existingIdNos = allVids.Select(v => v.IDNo).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var qrCountByInv = allVids
            .Where(v => !string.IsNullOrWhiteSpace(v.IF_InvInNo))
            .GroupBy(v => v.IF_InvInNo!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        var existingStampQrIds = (await db.Stamps.AsNoTracking().Select(s => s.QrId).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var existingBatches = (await db.Batches.ToListAsync())
            .ToDictionary(b => b.Code, StringComparer.OrdinalIgnoreCase);

        var dirty = false;

        for (int idx = 0; idx < invIns.Count; idx++)
        {
            var inv = invIns[idx];
            var isSeedReceipt = string.Equals(inv.CreateBy, "seed", StringComparison.OrdinalIgnoreCase)
                                || inv.IF_InvInNo.StartsWith("PNK2026", StringComparison.OrdinalIgnoreCase);
            if (!isSeedReceipt) continue;

            var invDtls = allDtls.Where(d => string.Equals(d.IF_InvInNo, inv.IF_InvInNo, StringComparison.OrdinalIgnoreCase)).ToList();

            // Đảm bảo dòng cũ cũng có đủ NSX / HSD / Số lô
            foreach (var d in invDtls)
            {
                if (string.IsNullOrWhiteSpace(d.LotNo))
                {
                    d.LotNo = $"LOT-{inv.IF_InvInNo[^4..]}-{d.Id:D2}";
                    dirty = true;
                }
                if (string.IsNullOrWhiteSpace(d.ProductionDate))
                {
                    d.ProductionDate = today.AddDays(-(45 + idx * 10)).ToString("yyyy-MM-dd");
                    dirty = true;
                }
                if (string.IsNullOrWhiteSpace(d.ExpiredDate))
                {
                    d.ExpiredDate = today.AddMonths(18 + idx * 2).ToString("yyyy-MM-dd");
                    dirty = true;
                }
            }

            // Đảm bảo mỗi phiếu mẫu có ít nhất 3 dòng hàng hóa đa dạng (có cả dòng sắp hết hạn để hiển thị cảnh báo HSD)
            if (invDtls.Count < 3)
            {
                var usedCodes = invDtls.Select(d => d.ProductCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var candidates = products
                    .OrderBy(p => (p.Id + idx) % Math.Max(1, products.Count))
                    .Where(p => !usedCodes.Contains(p.ProductCode ?? p.Code))
                    .Take(3 - invDtls.Count)
                    .ToList();

                int slot = invDtls.Count;
                foreach (var prod in candidates)
                {
                    slot++;
                    var canonCode = string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode!;
                    var unitQty = prod.UPBuy >= 1_000_000m ? (12 + (idx + slot) * 4) : (60 + (idx + slot) * 25);
                    var upIn = prod.UPBuy > 0 ? prod.UPBuy : 185000m;
                    var valInv = unitQty * upIn;
                    var desc = slot == 1 ? 250000m : 0m;
                    var mfgDt = today.AddDays(-(30 + idx * 12 + slot * 14));
                    // Dòng thứ 2 của phiếu chẵn/lẻ: một số lô có HSD trong 45-65 ngày để bật cảnh báo "Sắp hết hạn"
                    var expDt = slot == 2
                        ? today.AddDays(42 + idx * 5)
                        : today.AddMonths(slot == 3 ? 24 : 14);
                    var lotNo = $"L{DateTime.UtcNow:yyyyMM}-{inv.IF_InvInNo[^4..]}-{slot:D2}";

                    var dtl = new InvFInventoryInDtl
                    {
                        IF_InvInNo = inv.IF_InvInNo,
                        InvCodeIn = inv.InvCodeIn ?? "KHO.HN",
                        InvCodeInActual = inv.InvCodeIn ?? "KHO.HN",
                        mii_InvCode = inv.InvCodeIn ?? "KHO.HN",
                        mii_InvName = inv.mii_InvName ?? "Kho tổng Hà Nội",
                        ProductCode = canonCode,
                        ProductCodeRoot = prod.ProductCodeRoot ?? canonCode,
                        ProductCodeBase = prod.ProductCodeBase ?? canonCode,
                        UserProductCode = prod.ProductCodeUser ?? prod.Code,
                        mp_ProductCode = canonCode,
                        mp_ProductCodeUser = prod.ProductCodeUser ?? prod.Code,
                        mp_ProductCodeBase = prod.ProductCodeBase ?? canonCode,
                        mp_ProductName = prod.ProductName ?? prod.Name,
                        NetworkID = inv.NetworkID ?? "NET001",
                        OrgID = inv.OrgID ?? "ORG001",
                        Qty = unitQty,
                        UserQty = unitQty,
                        QtyReturn = 0,
                        UPIn = upIn,
                        UPInDesc = unitQty > 0 ? desc / unitQty : 0m,
                        UserPrice = upIn,
                        Price = prod.UPSell > 0 ? prod.UPSell : upIn,
                        ValInvIn = valInv,
                        ValInDesc = desc,
                        ValInAfterDesc = valInv - desc,
                        UnitCode = prod.UnitCode ?? "CAI",
                        UserUnitCode = prod.UnitCode ?? "CAI",
                        mp_ValConvert = prod.ValConvert > 0 ? prod.ValConvert : 1m,
                        mp_FlagLot = "1",
                        mp_FlagSerial = prod.FlagSerial ?? "0",
                        LotNo = lotNo,
                        ProductionDate = mfgDt.ToString("yyyy-MM-dd"),
                        ExpiredDate = expDt.ToString("yyyy-MM-dd"),
                        SerialNo = prod.FlagSerial == "1" ? $"{prod.Code}-SN-{inv.IF_InvInNo[^4..]}01..{unitQty:D2}" : null,
                        IF_InvInStatusDtl = inv.IF_InvInStatus ?? "PENDING",
                        Remark = slot == 2 ? "Lô cận hạn ưu tiên xuất FEFO & dán tem QR kiểm soát" : $"Lô {lotNo} đã kiểm định KCS & gắn tem QR",
                        LogLUBy = "seed",
                        LogLUDTime = nowUtc,
                        LogLUDTimeUTC = nowUtc
                    };
                    db.InventoryInDtls.Add(dtl);
                    invDtls.Add(dtl);
                    allDtls.Add(dtl);
                    dirty = true;
                }

                // Đồng bộ lại tổng giá trị trên header phiếu
                inv.TotalValIn = invDtls.Sum(x => x.ValInvIn);
                inv.TotalValInDesc = invDtls.Sum(x => x.ValInDesc);
                inv.TotalValInAfterDesc = invDtls.Sum(x => x.ValInAfterDesc);
                inv.FlagQR = "1";
                if (string.Equals(inv.IF_InvInStatus, "APPROVE", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(inv.ApprBy))
                {
                    inv.ApprBy = "Trần Minh Quản (Thủ kho trưởng)";
                    inv.ApprDTime = nowUtc;
                    inv.ApprDTimeUTC = nowUtc;
                }
                if (string.IsNullOrWhiteSpace(inv.UserDeliver)) inv.UserDeliver = "Nguyễn Hoàng Nam";
                if (string.IsNullOrWhiteSpace(inv.InvoiceNo)) inv.InvoiceNo = $"HD-2026-{inv.Id:D4}";
                dirty = true;
            }

            // Đảm bảo mỗi phiếu mẫu có ít nhất 12 mã QR định danh từng sản phẩm gắn chặt vào các dòng hàng hóa
            var currentQrCount = qrCountByInv.GetValueOrDefault(inv.IF_InvInNo, 0);
            if (currentQrCount < 12 && invDtls.Count > 0)
            {
                var invShort = new string(inv.IF_InvInNo.Where(char.IsLetterOrDigit).ToArray());
                var needed = 12 - currentQrCount;
                for (int qIdx = 1; qIdx <= needed; qIdx++)
                {
                    var line = invDtls[(qIdx - 1) % invDtls.Count];
                    var qrCode = $"QR-{invShort[^Math.Min(8, invShort.Length)..]}-{currentQrCount + qIdx:D3}";
                    if (existingIdNos.Contains(qrCode)) continue;

                    var pin = $"{(100000 + ((inv.Id * 7919 + qIdx * 104729) % 899999)):D6}";
                    var isActivated = string.Equals(inv.IF_InvInStatus, "APPROVE", StringComparison.OrdinalIgnoreCase) && qIdx == 1;
                    var isSold = string.Equals(inv.IF_InvInStatus, "APPROVE", StringComparison.OrdinalIgnoreCase) && qIdx is 2 or 3;

                    var vid = new InvInventoryVerifiedID
                    {
                        IDNo = qrCode,
                        PIN = pin,
                        QR_PIN = $"{qrCode}|{pin}",
                        NetworkID = inv.NetworkID ?? "NET001",
                        OrgID = inv.OrgID ?? "ORG001",
                        ProductCode = line.ProductCode,
                        mp_ProductCode = line.ProductCode,
                        mp_ProductCodeUser = line.UserProductCode ?? line.mp_ProductCodeUser,
                        mp_ProductName = line.mp_ProductName ?? line.ProductCode,
                        ProductionLotNo = line.LotNo,
                        ProductionDate = line.ProductionDate,
                        ShiftInCode = qIdx % 2 == 0 ? "CA2" : "CA1",
                        UserKCS = "Nguyễn Văn KCS",
                        BoxNo = $"BOX-{invShort[^Math.Min(6, invShort.Length)..]}-{(qIdx - 1) / 6 + 1:D2}",
                        CanNo = $"CAN-{invShort[^Math.Min(6, invShort.Length)..]}-01",
                        IF_InvInNo = inv.IF_InvInNo,
                        InvInDTime = inv.InvInDTime ?? nowUtc,
                        InvBy = inv.CreateBy ?? "seed",
                        CustomerCode = inv.CustomerCode,
                        mc_CustomerName = inv.mct_CustomerName,
                        InvCode = inv.InvCodeIn,
                        InvName = inv.mii_InvName,
                        OrgID_Inv = inv.OrgID ?? "ORG001",
                        mma_AreaCode = inv.AreaCode ?? "MB",
                        FlagMap = "1",
                        FlagPIN = "1",
                        FlagBox = "1",
                        FlagCan = "1",
                        FlagSales = isSold || isActivated ? "1" : "0",
                        FlagNG = "0",
                        FlagUI = "1",
                        FlagShow = "1",
                        WarrantyDateStart = isActivated ? nowUtc : null,
                        WarrantyNo = isActivated ? $"BH-{invShort[^4..]}-{qIdx:D3}" : null,
                        PhoneNoUser = isActivated ? "0912345678" : null,
                        IDType = "NORMAL",
                        StampCode = qrCode,
                        StampType = "ID",
                        MapIDDTimeUTC = nowUtc,
                        MapIDBy = "seed",
                        CreateBy = "seed",
                        CreateDTimeUTC = nowUtc,
                        LUBy = "seed",
                        LUDTimeUTC = nowUtc,
                        LogLUBy = "seed",
                        LogLUDTimeUTC = nowUtc
                    };
                    db.InventoryVerifiedIDs.Add(vid);
                    existingIdNos.Add(qrCode);
                    dirty = true;

                    // Đồng bộ sang bảng Stamps để quét thử trên Cổng Xác Thực Công Khai trả kết quả chính hãng 100%
                    var prod = products.FirstOrDefault(p =>
                        string.Equals(p.ProductCode, line.ProductCode, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(p.Code, line.ProductCode, StringComparison.OrdinalIgnoreCase));
                    if (prod != null && !existingStampQrIds.Contains(qrCode))
                    {
                        var batchCode = $"IN-{invShort[^Math.Min(8, invShort.Length)..]}-{prod.Code}";
                        if (!existingBatches.TryGetValue(batchCode, out var batch))
                        {
                            batch = new StampBatch
                            {
                                Code = batchCode,
                                ProductId = prod.Id,
                                LotNo = line.LotNo ?? "L2026-001",
                                MfgDate = DateTime.TryParse(line.ProductionDate, out var mDt) ? mDt : today.AddDays(-20),
                                Quantity = 0,
                                CreatedBy = "seed",
                                LifecycleStatus = string.Equals(inv.IF_InvInStatus, "APPROVE", StringComparison.OrdinalIgnoreCase) ? "Printed" : "Generated",
                                AssignedAreaCode = inv.AreaCode ?? "MB"
                            };
                            db.Batches.Add(batch);
                            await db.SaveChangesAsync();
                            existingBatches[batchCode] = batch;
                        }
                        db.Stamps.Add(new Stamp
                        {
                            QrId = qrCode,
                            Pin = pin,
                            BatchId = batch.Id,
                            ProductId = prod.Id,
                            Status = isActivated ? StampStatus.Activated : StampStatus.Generated,
                            ActivatedAt = isActivated ? DateTime.UtcNow.AddDays(-2) : null,
                            ActivatedPhone = isActivated ? "0912345678" : null
                        });
                        batch.Quantity++;
                        existingStampQrIds.Add(qrCode);
                    }
                }
            }
        }

        if (dirty) await db.SaveChangesAsync();
    }

    private const string LiveMiniStampBaseUrl = "https://ministamp-adcz.onrender.com";

    private static string? ReplaceBoxOrPublicUrl(string? input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var s = input;
        s = s.Replace("https://inbrand.vn/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://ministamp.onrender.com/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://ministamp.onrender.com/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://inbrand.vn/", $"{LiveMiniStampBaseUrl}/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn/", $"{LiveMiniStampBaseUrl}/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://inbrand.vn", LiveMiniStampBaseUrl, StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn", LiveMiniStampBaseUrl, StringComparison.OrdinalIgnoreCase);
        s = s.Replace("inbrand.vn", "ministamp-adcz.onrender.com", StringComparison.OrdinalIgnoreCase);
        return s;
    }

    private static string? ReplaceLegacyBrandValue(string? input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var s = input;
        s = s.Replace("@inbrand.vn", "@vinacore.vn", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://inbrand.vn/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn/box/", $"{LiveMiniStampBaseUrl}/box/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://inbrand.vn/", $"{LiveMiniStampBaseUrl}/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn/", $"{LiveMiniStampBaseUrl}/", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("https://inbrand.vn", LiveMiniStampBaseUrl, StringComparison.OrdinalIgnoreCase);
        s = s.Replace("http://inbrand.vn", LiveMiniStampBaseUrl, StringComparison.OrdinalIgnoreCase);
        s = s.Replace("inbrand.vn", "vinacore.vn", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("GRP.INBRAND", "GRP.VINACORE", StringComparison.OrdinalIgnoreCase);
        s = s.Replace("db://inbrand-", "db://vinacore-", StringComparison.OrdinalIgnoreCase);
        return s;
    }

    private static bool TryApply(string? current, Func<string?, string?> transform, Action<string?> setter)
    {
        if (string.IsNullOrEmpty(current)) return false;
        var next = transform(current);
        if (string.Equals(current, next, StringComparison.Ordinal)) return false;
        setter(next);
        return true;
    }

    /// <summary>
    /// Làm sạch dữ liệu thương hiệu cũ (inbrand.vn, GRP.INBRAND, db://inbrand-, SolutionCode=INBRAND, host cũ)
    /// theo cơ chế idempotent trên mọi bản ghi đang tồn tại (cả PostgreSQL live lẫn SQLite).
    /// </summary>
    public static async Task<int> SanitizeLegacyBrandDataAsync(AppDbContext db)
    {
        int updated = 0;

        // 1. InventoryBoxes: https://inbrand.vn/box/... & host cũ -> https://ministamp-adcz.onrender.com/box/...
        var boxes = await db.InventoryBoxes.IgnoreQueryFilters()
            .Where(x =>
                (x.QR_BoxNo != null && (x.QR_BoxNo.ToLower().Contains("inbrand.vn") || x.QR_BoxNo.ToLower().Contains("ministamp.onrender.com"))) ||
                (x.Remark != null && x.Remark.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var b in boxes)
        {
            var dirty = false;
            dirty |= TryApply(b.QR_BoxNo, ReplaceBoxOrPublicUrl, v => b.QR_BoxNo = v);
            dirty |= TryApply(b.Remark, ReplaceLegacyBrandValue, v => b.Remark = v);
            dirty |= TryApply(b.LogLUBy, ReplaceLegacyBrandValue, v => b.LogLUBy = v);
            if (dirty) updated++;
        }

        // 2. MstNetworks: inbrand.vn -> vinacore.vn, GRP.INBRAND -> GRP.VINACORE, db://inbrand- -> db://vinacore-, SolutionCode=INBRAND -> VINACORE
        var networks = await db.MstNetworks.IgnoreQueryFilters().ToListAsync();
        foreach (var n in networks)
        {
            var dirty = false;
            dirty |= TryApply(n.GroupNetworkID, ReplaceLegacyBrandValue, v => n.GroupNetworkID = v);
            dirty |= TryApply(n.CoreAddr, ReplaceLegacyBrandValue, v => n.CoreAddr = v);
            dirty |= TryApply(n.PingAddr, ReplaceLegacyBrandValue, v => n.PingAddr = v);
            dirty |= TryApply(n.XSysAddr, ReplaceLegacyBrandValue, v => n.XSysAddr = v);
            dirty |= TryApply(n.WSUrlAddr, ReplaceLegacyBrandValue, v => n.WSUrlAddr = v);
            dirty |= TryApply(n.WSUrlAddrNew, ReplaceLegacyBrandValue, v => n.WSUrlAddrNew = v);
            dirty |= TryApply(n.DBUrlAddr, ReplaceLegacyBrandValue, v => n.DBUrlAddr = v);
            dirty |= TryApply(n.NetworkName, ReplaceLegacyBrandValue, v => n.NetworkName = v ?? n.NetworkName);
            dirty |= TryApply(n.LogLUBy, ReplaceLegacyBrandValue, v => n.LogLUBy = v);
            if (string.Equals(n.SolutionCode, "INBRAND", StringComparison.OrdinalIgnoreCase))
            {
                n.SolutionCode = "VINACORE";
                dirty = true;
            }
            if (dirty) updated++;
        }

        // 3. SysUsers: @inbrand.vn -> @vinacore.vn (tránh trùng unique index OrgId+UserCode)
        var sysUsers = await db.SysUsers.IgnoreQueryFilters().ToListAsync();
        var existingUserKeys = new HashSet<string>(
            sysUsers.Select(u => $"{u.OrgId:N}|{(u.UserCode ?? "").ToLowerInvariant()}"),
            StringComparer.Ordinal);
        foreach (var u in sysUsers)
        {
            var dirty = false;
            if (!string.IsNullOrEmpty(u.UserCode) && u.UserCode.Contains("inbrand.vn", StringComparison.OrdinalIgnoreCase))
            {
                var nextCode = ReplaceLegacyBrandValue(u.UserCode)!;
                var nextKey = $"{u.OrgId:N}|{nextCode.ToLowerInvariant()}";
                if (!existingUserKeys.Contains(nextKey))
                {
                    existingUserKeys.Remove($"{u.OrgId:N}|{u.UserCode.ToLowerInvariant()}");
                    u.UserCode = nextCode;
                    existingUserKeys.Add(nextKey);
                    dirty = true;
                }
            }
            dirty |= TryApply(u.EMail, ReplaceLegacyBrandValue, v => u.EMail = v);
            dirty |= TryApply(u.ACEmail, ReplaceLegacyBrandValue, v => u.ACEmail = v);
            dirty |= TryApply(u.LogLUBy, ReplaceLegacyBrandValue, v => u.LogLUBy = v);
            if (dirty) updated++;
        }

        // 4. MstDealers
        var dealers = await db.MstDealers.IgnoreQueryFilters()
            .Where(x =>
                (x.DLEmail != null && x.DLEmail.ToLower().Contains("inbrand.vn")) ||
                (x.DLAddress != null && x.DLAddress.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var d in dealers)
        {
            var dirty = false;
            dirty |= TryApply(d.DLEmail, ReplaceLegacyBrandValue, v => d.DLEmail = v);
            dirty |= TryApply(d.DLAddress, ReplaceLegacyBrandValue, v => d.DLAddress = v);
            dirty |= TryApply(d.LogLUBy, ReplaceLegacyBrandValue, v => d.LogLUBy = v);
            if (dirty) updated++;
        }

        // 5. MstNNTs
        var nnts = await db.MstNNTs.IgnoreQueryFilters().ToListAsync();
        foreach (var nnt in nnts)
        {
            var dirty = false;
            dirty |= TryApply(nnt.ContactEmail, ReplaceLegacyBrandValue, v => nnt.ContactEmail = v);
            dirty |= TryApply(nnt.Website, ReplaceLegacyBrandValue, v => nnt.Website = v);
            dirty |= TryApply(nnt.LogoFilePathFull, ReplaceLegacyBrandValue, v => nnt.LogoFilePathFull = v);
            dirty |= TryApply(nnt.Remark, ReplaceLegacyBrandValue, v => nnt.Remark = v);
            dirty |= TryApply(nnt.LogLUBy, ReplaceLegacyBrandValue, v => nnt.LogLUBy = v);
            if (string.Equals(nnt.SolutionCode, "INBRAND", StringComparison.OrdinalIgnoreCase))
            {
                nnt.SolutionCode = "VINACORE";
                dirty = true;
            }
            if (dirty) updated++;
        }

        // 6. MstCTEs
        var ctes = await db.MstCTEs.IgnoreQueryFilters()
            .Where(x =>
                (x.APIsLink != null && x.APIsLink.ToLower().Contains("inbrand.vn")) ||
                (x.CTEDesc != null && x.CTEDesc.ToLower().Contains("inbrand.vn")) ||
                (x.mtve_TplVEDetail != null && x.mtve_TplVEDetail.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var c in ctes)
        {
            var dirty = false;
            dirty |= TryApply(c.APIsLink, ReplaceLegacyBrandValue, v => c.APIsLink = v);
            dirty |= TryApply(c.CTEDesc, ReplaceLegacyBrandValue, v => c.CTEDesc = v ?? c.CTEDesc);
            dirty |= TryApply(c.mtve_TplVEDetail, ReplaceLegacyBrandValue, v => c.mtve_TplVEDetail = v);
            dirty |= TryApply(c.LogLUBy, ReplaceLegacyBrandValue, v => c.LogLUBy = v);
            if (dirty) updated++;
        }

        // 7. InventoryVerifiedIDs
        var verifiedIds = await db.InventoryVerifiedIDs.IgnoreQueryFilters()
            .Where(x =>
                (x.QR_PIN != null && (x.QR_PIN.ToLower().Contains("inbrand.vn") || x.QR_PIN.ToLower().Contains("ministamp.onrender.com"))) ||
                (x.ProofImagePath != null && x.ProofImagePath.ToLower().Contains("inbrand.vn")) ||
                (x.BoxNo != null && x.BoxNo.ToLower().Contains("inbrand.vn")) ||
                (x.CanNo != null && x.CanNo.ToLower().Contains("inbrand.vn")) ||
                (x.StampCode != null && x.StampCode.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var v in verifiedIds)
        {
            var dirty = false;
            dirty |= TryApply(v.QR_PIN, ReplaceBoxOrPublicUrl, s => v.QR_PIN = s);
            dirty |= TryApply(v.ProofImagePath, ReplaceBoxOrPublicUrl, s => v.ProofImagePath = s);
            dirty |= TryApply(v.BoxNo, ReplaceBoxOrPublicUrl, s => v.BoxNo = s);
            dirty |= TryApply(v.CanNo, ReplaceBoxOrPublicUrl, s => v.CanNo = s);
            dirty |= TryApply(v.StampCode, ReplaceBoxOrPublicUrl, s => v.StampCode = s);
            dirty |= TryApply(v.LogLUBy, ReplaceLegacyBrandValue, s => v.LogLUBy = s);
            if (dirty) updated++;
        }

        // 8. RptSvSysUsers
        var rptUsers = await db.RptSvSysUsers.IgnoreQueryFilters().ToListAsync();
        var existingRptKeys = new HashSet<string>(
            rptUsers.Select(u => $"{u.OrgId:N}|{(u.UserCode ?? "").ToLowerInvariant()}"),
            StringComparer.Ordinal);
        foreach (var u in rptUsers)
        {
            var dirty = false;
            if (!string.IsNullOrEmpty(u.UserCode) && u.UserCode.Contains("inbrand.vn", StringComparison.OrdinalIgnoreCase))
            {
                var nextCode = ReplaceLegacyBrandValue(u.UserCode)!;
                var nextKey = $"{u.OrgId:N}|{nextCode.ToLowerInvariant()}";
                if (!existingRptKeys.Contains(nextKey))
                {
                    existingRptKeys.Remove($"{u.OrgId:N}|{u.UserCode.ToLowerInvariant()}");
                    u.UserCode = nextCode;
                    existingRptKeys.Add(nextKey);
                    dirty = true;
                }
            }
            dirty |= TryApply(u.UserName, ReplaceLegacyBrandValue, v => u.UserName = v ?? u.UserName);
            dirty |= TryApply(u.LogLUBy, ReplaceLegacyBrandValue, v => u.LogLUBy = v);
            if (dirty) updated++;
        }

        // 9. RptSvSysUserInGroups
        var rptUserGroups = await db.RptSvSysUserInGroups.IgnoreQueryFilters()
            .Where(x =>
                x.UserCode.ToLower().Contains("inbrand.vn") ||
                (x.su_UserCode != null && x.su_UserCode.ToLower().Contains("inbrand.vn")) ||
                (x.su_UserName != null && x.su_UserName.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var ug in rptUserGroups)
        {
            var dirty = false;
            dirty |= TryApply(ug.UserCode, ReplaceLegacyBrandValue, v => ug.UserCode = v ?? ug.UserCode);
            dirty |= TryApply(ug.su_UserCode, ReplaceLegacyBrandValue, v => ug.su_UserCode = v);
            dirty |= TryApply(ug.su_UserName, ReplaceLegacyBrandValue, v => ug.su_UserName = v);
            dirty |= TryApply(ug.LogLUBy, ReplaceLegacyBrandValue, v => ug.LogLUBy = v);
            if (dirty) updated++;
        }

        // 10. GeneratedQrCodes
        var genQrs = await db.GeneratedQrCodes.IgnoreQueryFilters()
            .Where(x =>
                x.QrContent.ToLower().Contains("inbrand.vn") ||
                x.QrContent.ToLower().Contains("ministamp.onrender.com") ||
                (x.CreatedBy != null && x.CreatedBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var qr in genQrs)
        {
            var dirty = false;
            dirty |= TryApply(qr.QrContent, ReplaceBoxOrPublicUrl, v => qr.QrContent = v ?? qr.QrContent);
            dirty |= TryApply(qr.CreatedBy, ReplaceLegacyBrandValue, v => qr.CreatedBy = v);
            if (dirty) updated++;
        }

        // 11. InvInventorySecrets
        var secrets = await db.InvInventorySecrets.IgnoreQueryFilters()
            .Where(x =>
                (x.QR_SerialNo != null && (x.QR_SerialNo.ToLower().Contains("inbrand.vn") || x.QR_SerialNo.ToLower().Contains("ministamp.onrender.com"))) ||
                (x.Remark != null && x.Remark.ToLower().Contains("inbrand.vn")) ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var sec in secrets)
        {
            var dirty = false;
            dirty |= TryApply(sec.QR_SerialNo, ReplaceBoxOrPublicUrl, v => sec.QR_SerialNo = v);
            dirty |= TryApply(sec.Remark, ReplaceLegacyBrandValue, v => sec.Remark = v);
            dirty |= TryApply(sec.LogLUBy, ReplaceLegacyBrandValue, v => sec.LogLUBy = v);
            if (dirty) updated++;
        }

        // 12. InvFInventoryOutQRs
        var outQrs = await db.InvFInventoryOutQRs.IgnoreQueryFilters()
            .Where(x =>
                x.QRCode.ToLower().Contains("inbrand.vn") ||
                x.QRCode.ToLower().Contains("ministamp.onrender.com") ||
                (x.LogLUBy != null && x.LogLUBy.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var oq in outQrs)
        {
            var dirty = false;
            dirty |= TryApply(oq.QRCode, ReplaceBoxOrPublicUrl, v => oq.QRCode = v ?? oq.QRCode);
            dirty |= TryApply(oq.LogLUBy, ReplaceLegacyBrandValue, v => oq.LogLUBy = v);
            if (dirty) updated++;
        }

        // 13. GenTimes & MstParamConfigs
        var genTimes = await db.GenTimes.IgnoreQueryFilters()
            .Where(x =>
                (x.ConfigDomain != null && (x.ConfigDomain.ToLower().Contains("inbrand.vn") || x.ConfigDomain.ToLower().Contains("ministamp.onrender.com"))) ||
                (x.Remark != null && x.Remark.ToLower().Contains("inbrand.vn")))
            .ToListAsync();
        foreach (var gt in genTimes)
        {
            var dirty = false;
            dirty |= TryApply(gt.ConfigDomain, ReplaceBoxOrPublicUrl, v => gt.ConfigDomain = v);
            dirty |= TryApply(gt.Remark, ReplaceLegacyBrandValue, v => gt.Remark = v);
            if (dirty) updated++;
        }

        var paramConfigs = await db.MstParamConfigs.IgnoreQueryFilters()
            .Where(x => x.ParamValue != null && (x.ParamValue.ToLower().Contains("inbrand.vn") || x.ParamValue.ToLower().Contains("ministamp.onrender.com")))
            .ToListAsync();
        foreach (var pc in paramConfigs)
        {
            var dirty = false;
            dirty |= TryApply(pc.ParamValue, s => ReplaceBoxOrPublicUrl(s)?.Replace("https://ministamp.onrender.com", LiveMiniStampBaseUrl, StringComparison.OrdinalIgnoreCase), v => pc.ParamValue = v ?? pc.ParamValue);
            if (dirty) updated++;
        }

        if (updated > 0)
            await db.SaveChangesAsync();

        return updated;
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
            try { await db.Database.ExecuteSqlRawAsync(stmt); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("SQLite DDL warning: {0}", ex.Message); }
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
                try { await db.Database.ExecuteSqlRawAsync(alterSql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("SQLite column warning: {0}", ex.Message); }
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

        // Tạo bảng mới + thêm cột thiếu trên Postgres (khối DO tạo schema chứa dấu ; nên bỏ, schema đã có từ bước trước)
        var script = System.Text.RegularExpressions.Regex.Replace(
            db.Database.GenerateCreateScript(), @"DO \$EF\$.*?\$EF\$;", "", System.Text.RegularExpressions.RegexOptions.Singleline)
            .Replace("CREATE TABLE ", "CREATE TABLE IF NOT EXISTS ")
            .Replace("CREATE UNIQUE INDEX ", "CREATE UNIQUE INDEX IF NOT EXISTS ")
            .Replace("CREATE INDEX ", "CREATE INDEX IF NOT EXISTS ");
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

        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();
        foreach (var s in sql)
        {
            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = s;
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("Postgres DDL warning: {0}", ex.Message); }
        }
    }
}
