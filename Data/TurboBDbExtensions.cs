using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<MstGovIDType> MstGovIDTypes => Set<MstGovIDType>();
    public DbSet<CustomerDynamicField> CustomerDynamicFields => Set<CustomerDynamicField>();
    public DbSet<MstTplViewEvent> MstTplViewEvents => Set<MstTplViewEvent>();
    public DbSet<MstInventory> MstInventories => Set<MstInventory>();
    public DbSet<MstUserMapInventory> MstUserMapInventories => Set<MstUserMapInventory>();
    public DbSet<MstColumnConfigGroup> MstColumnConfigGroups => Set<MstColumnConfigGroup>();
    public DbSet<MstInvInType> MstInvInTypes => Set<MstInvInType>();
    public DbSet<MstInvOutType> MstInvOutTypes => Set<MstInvOutType>();
    public DbSet<MstTemplateNWType> MstTemplateNWTypes => Set<MstTemplateNWType>();
    public DbSet<RptInvInventoryBalance> RptInvInventoryBalances => Set<RptInvInventoryBalance>();
    public DbSet<RptInvInventoryBalanceLot> RptInvInventoryBalanceLots => Set<RptInvInventoryBalanceLot>();
    public DbSet<RptProductionAndBroken> RptProductionAndBrokens => Set<RptProductionAndBroken>();

    private void OnModelCreatingTurboB(ModelBuilder b)
    {
        b.Entity<MstGovIDType>(e =>
        {
            e.ToTable("MstGovIDTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GovIDType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CustomerDynamicField>(e =>
        {
            e.ToTable("CustomerDynamicFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTplViewEvent>(e =>
        {
            e.ToTable("MstTplViewEvents");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.TplVECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInventory>(e =>
        {
            e.ToTable("MstInventories");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstUserMapInventory>(e =>
        {
            e.ToTable("MstUserMapInventories");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstColumnConfigGroup>(e =>
        {
            e.ToTable("MstColumnConfigGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ColumnConfigGrpCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInvInType>(e =>
        {
            e.ToTable("MstInvInTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvInType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInvOutType>(e =>
        {
            e.ToTable("MstInvOutTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvOutType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTemplateNWType>(e =>
        {
            e.ToTable("MstTemplateNWTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.TplNWType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvInventoryBalance>(e =>
        {
            e.ToTable("RptInvInventoryBalances");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvInventoryBalanceLot>(e =>
        {
            e.ToTable("RptInvInventoryBalanceLots");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode, x.ProductLotNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptProductionAndBroken>(e =>
        {
            e.ToTable("RptProductionAndBrokens");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.RptType, x.ReportDate, x.ShiftCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var month = DateTime.Today.ToString("yyyy-MM");

        if (!await db.MstGovIDTypes.AnyAsync())
        {
            db.MstGovIDTypes.AddRange(
                new MstGovIDType { NetworkID = "NET001", GovIDType = "CCCD", GovIDTypeName = "Căn cước công dân", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstGovIDType { NetworkID = "NET001", GovIDType = "CMND", GovIDTypeName = "Chứng minh nhân dân", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstGovIDType { NetworkID = "NET001", GovIDType = "GPKD", GovIDTypeName = "Giấy phép kinh doanh", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstGovIDType { NetworkID = "NET001", GovIDType = "PASSPORT", GovIDTypeName = "Hộ chiếu", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.CustomerDynamicFields.AnyAsync())
        {
            db.CustomerDynamicFields.AddRange(
                new CustomerDynamicField { OrgID = "ORG001", NetworkID = "NET001", Code = "CHANNEL", Title = "Kênh phân phối", DataType = 1, ControlType = 1, DefaultValue = "Đại lý cấp 1", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new CustomerDynamicField { OrgID = "ORG001", NetworkID = "NET001", Code = "PAYMENT_TERM", Title = "Hạn mức công nợ (ngày)", DataType = 2, ControlType = 1, DefaultValue = "30", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new CustomerDynamicField { OrgID = "ORG001", NetworkID = "NET001", Code = "REGION_NOTE", Title = "Ghi chú tuyến giao hàng", DataType = 1, ControlType = 1, DefaultValue = "Nội thành", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstTplViewEvents.AnyAsync())
        {
            db.MstTplViewEvents.AddRange(
                new MstTplViewEvent
                {
                    TplVECode = "TPL.VE.SX01", NetworkID = "NET001", CTECode = "CTE.SX",
                    TplVEDesc = "Mẫu hiển thị sự kiện sản xuất & đóng gói",
                    TplVEDetail = "{\"fields\":[\"ProductionDate\",\"LotNo\",\"FactoryName\",\"KCS\"]}",
                    Remark = "Mẫu mặc định hệ thống cho dây chuyền đóng gói", FlagActive = "1", FlagBG = "1",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstTplViewEvent
                {
                    TplVECode = "TPL.VE.XK01", NetworkID = "NET001", CTECode = "CTE.XK",
                    TplVEDesc = "Mẫu hiển thị sự kiện xuất kho đại lý",
                    TplVEDetail = "{\"fields\":[\"IF_InvOutNo\",\"InvCodeOut\",\"CustomerName\",\"ApprDTimeUTC\"]}",
                    Remark = "Áp dụng cho phiếu xuất kho thành phẩm", FlagActive = "1", FlagBG = "0",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstTplViewEvent
                {
                    TplVECode = "TPL.VE.BH01", NetworkID = "NET001", CTECode = "CTE.BH",
                    TplVEDesc = "Mẫu hiển thị kích hoạt bảo hành QR",
                    TplVEDetail = "{\"fields\":[\"IDNo\",\"WarrantyDateStart\",\"DealerNameUser\",\"AreaName\"]}",
                    Remark = "Hiển thị trên trang tra cứu công khai", FlagActive = "1", FlagBG = "0",
                    CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstInventories.AnyAsync())
        {
            db.MstInventories.AddRange(
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HN.A01", InvName = "Kho Hà Nội - Kệ A01",
                    InvCodeParent = "KHO.HN", InvBUCode = "ORG001", InvLevel = "2", InvLevelType = "BIN", InvType = "THANHPHAM",
                    InvAddress = "KCN Bắc Thăng Long, Đông Anh, Hà Nội", InvContactName = "Nguyễn Văn Hùng",
                    InvContactPhone = "0912345601", InvContactEmail = "kho.hn@ministamp.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340101", Remark = "Kho thành phẩm miền Bắc",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HCM.C01", InvName = "Kho TP.HCM - Kệ C01",
                    InvCodeParent = "KHO.HCM", InvBUCode = "ORG001", InvLevel = "2", InvLevelType = "BIN", InvType = "THANHPHAM",
                    InvAddress = "KCN Tân Bình, TP Hồ Chí Minh", InvContactName = "Trần Minh Tuấn",
                    InvContactPhone = "0903456702", InvContactEmail = "kho.hcm@ministamp.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340202", Remark = "Kho thành phẩm miền Nam",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                },
                new MstInventory
                {
                    OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.DN.B01", InvName = "Kho Đà Nẵng - Trung chuyển",
                    InvCodeParent = "KHO.DN", InvBUCode = "ORG001", InvLevel = "1", InvLevelType = "WAREHOUSE", InvType = "TRUNGCHUYEN",
                    InvAddress = "KCN Hòa Khánh, Liên Chiểu, Đà Nẵng", InvContactName = "Lê Thị Mai",
                    InvContactPhone = "0905123456", InvContactEmail = "kho.dn@ministamp.vn",
                    FlagIn_Out = "1", FlagActive = "1", GLNCode = "8936012340303", Remark = "Kho trung chuyển miền Trung",
                    LogLUBy = "seed", LogLUDTimeUTC = nowUtc
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstUserMapInventories.AnyAsync())
        {
            db.MstUserMapInventories.AddRange(
                new MstUserMapInventory { OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HN.A01", UserCode = "admin@lamthao.vn", Remark = "Quản trị toàn kho HN", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstUserMapInventory { OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.HCM.C01", UserCode = "mn@karofi.vn", Remark = "Thủ kho miền Nam", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstColumnConfigGroups.AnyAsync())
        {
            db.MstColumnConfigGroups.AddRange(
                new MstColumnConfigGroup { ColumnConfigGrpCode = "QTY", OrgID = "ORG001", NetworkID = "NET001", ColumnGrpName = "Số lượng hàng hóa", ColumnGrpFormat = 2, ColumnGrpDesc = "Hiển thị 2 chữ số thập phân cho số lượng", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstColumnConfigGroup { ColumnConfigGrpCode = "PRICE", OrgID = "ORG001", NetworkID = "NET001", ColumnGrpName = "Đơn giá / Thành tiền VND", ColumnGrpFormat = 0, ColumnGrpDesc = "Làm tròn số nguyên VND", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstColumnConfigGroup { ColumnConfigGrpCode = "PERCENT", OrgID = "ORG001", NetworkID = "NET001", ColumnGrpName = "Tỷ lệ phần trăm (%)", ColumnGrpFormat = 2, ColumnGrpDesc = "Tỷ lệ chiết khấu & thuế VAT", FlagActive = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstInvInTypes.AnyAsync())
        {
            db.MstInvInTypes.AddRange(
                new MstInvInType { OrgID = "ORG001", NetworkID = "NET001", InvInType = "NHAPMUA", InvInTypeName = "Nhập mua nhà cung cấp", FlagActive = "1", FlagStatistic = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstInvInType { OrgID = "ORG001", NetworkID = "NET001", InvInType = "NHAPTP", InvInTypeName = "Nhập kho thành phẩm sản xuất", FlagActive = "1", FlagStatistic = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstInvInType { OrgID = "ORG001", NetworkID = "NET001", InvInType = "NHAPTRALAI", InvInTypeName = "Nhập hàng đại lý trả lại", FlagActive = "1", FlagStatistic = "0", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstInvOutTypes.AnyAsync())
        {
            db.MstInvOutTypes.AddRange(
                new MstInvOutType { OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATBAN", InvOutTypeName = "Xuất bán đại lý / khách hàng", FlagActive = "1", FlagStatistic = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstInvOutType { OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATCHUYENKHO", InvOutTypeName = "Xuất chuyển kho nội bộ", FlagActive = "1", FlagStatistic = "0", LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstInvOutType { OrgID = "ORG001", NetworkID = "NET001", InvOutType = "XUATKM", InvOutTypeName = "Xuất hàng khuyến mại / mẫu thử", FlagActive = "1", FlagStatistic = "1", LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.MstTemplateNWTypes.AnyAsync())
        {
            db.MstTemplateNWTypes.AddRange(
                new MstTemplateNWType { TplNWType = "AGRO", NetworkID = "NET001", TplNWTDesc = "Nông nghiệp - Phân bón - Vật tư", TplNWTStatus = "PENDING", Remark = "Áp dụng cho ngành phân bón, thuốc BVTV", CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstTemplateNWType { TplNWType = "BEVERAGE", NetworkID = "NET001", TplNWTDesc = "Đồ uống - Thực phẩm đóng chai", TplNWTStatus = "PENDING", Remark = "Truy xuất nguồn gốc đồ uống", CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc },
                new MstTemplateNWType { TplNWType = "ELECTRONICS", NetworkID = "NET001", TplNWTDesc = "Điện gia dụng - Bảo hành điện tử", TplNWTStatus = "APPROVE", Remark = "Quản lý Serial & kích hoạt bảo hành", CreateBy = "seed", CreateDTimeUTC = nowUtc, LUBy = "seed", LUDTimeUTC = nowUtc, LogLUBy = "seed", LogLUDTimeUTC = nowUtc }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvInventoryBalances.AnyAsync())
        {
            db.RptInvInventoryBalances.AddRange(
                new RptInvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HN.A01", ProductCode = "PRD.SP001", mp_ProductCodeBase = "PRD.SP001",
                    mp_ProductCodeRoot = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductNameEN = "NPK Fertilizer Lam Thao 20kg", mp_FlagLot = "1", mp_FlagSerial = "0", mp_ProductType = "PRODUCT",
                    mp_UnitCode = "BAO", mp_ValConvert = 1, Qty = 250, QtyTotalOK = 250, QtyAvailOK = 230, QtyBlockOK = 20,
                    UPInv = 210000, TotalValInv = 52500000, ReportDateUTC = today
                },
                new RptInvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HCM.C01", ProductCode = "PRD.SP001", mp_ProductCodeBase = "PRD.SP001",
                    mp_ProductCodeRoot = "PRD.SP001", mp_ProductCodeUser = "SP001", mp_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    mp_ProductNameEN = "NPK Fertilizer Lam Thao 20kg", mp_FlagLot = "1", mp_FlagSerial = "0", mp_ProductType = "PRODUCT",
                    mp_UnitCode = "BAO", mp_ValConvert = 1, Qty = 140, QtyTotalOK = 140, QtyAvailOK = 140, QtyBlockOK = 0,
                    UPInv = 210000, TotalValInv = 29400000, ReportDateUTC = today
                },
                new RptInvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HCM.C01", ProductCode = "PRD.SP002", mp_ProductCodeBase = "PRD.SP002",
                    mp_ProductCodeRoot = "PRD.SP002", mp_ProductCodeUser = "SP002", mp_ProductName = "Rượu vang Đà Lạt 750ml",
                    mp_ProductNameEN = "Dalat Red Wine 750ml", mp_FlagLot = "1", mp_FlagSerial = "0", mp_ProductType = "PRODUCT",
                    mp_UnitCode = "CHAI", mp_ValConvert = 1, Qty = 120, QtyTotalOK = 120, QtyAvailOK = 110, QtyBlockOK = 10,
                    UPInv = 120000, TotalValInv = 14400000, ReportDateUTC = today
                },
                new RptInvInventoryBalance
                {
                    OrgID = "ORG001", InvCode = "KHO.HN.A01", ProductCode = "PRD.SP003", mp_ProductCodeBase = "PRD.SP003",
                    mp_ProductCodeRoot = "PRD.SP003", mp_ProductCodeUser = "SP003", mp_ProductName = "Máy lọc nước Karofi",
                    mp_ProductNameEN = "Karofi RO Water Purifier", mp_FlagLot = "0", mp_FlagSerial = "1", mp_ProductType = "PRODUCT",
                    mp_UnitCode = "CAI", mp_ValConvert = 1, Qty = 30, QtyTotalOK = 30, QtyAvailOK = 28, QtyBlockOK = 2,
                    UPInv = 4200000, TotalValInv = 126000000, ReportDateUTC = today
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvInventoryBalanceLots.AnyAsync())
        {
            db.RptInvInventoryBalanceLots.AddRange(
                new RptInvInventoryBalanceLot
                {
                    OrgID = "ORG001", InvCode = "KHO.HN.A01", ProductLotNo = "L2026-001", ProductCode = "PRD.SP001",
                    ProductCodeBase = "PRD.SP001", ProductCodeRoot = "PRD.SP001", ProductCodeUser = "SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg", FlagLot = "1", FlagSerial = "0", ProductType = "PRODUCT",
                    UnitCode = "BAO", ValConvert = 1, Qty = 250
                },
                new RptInvInventoryBalanceLot
                {
                    OrgID = "ORG001", InvCode = "KHO.HCM.C01", ProductLotNo = "L2026-002", ProductCode = "PRD.SP001",
                    ProductCodeBase = "PRD.SP001", ProductCodeRoot = "PRD.SP001", ProductCodeUser = "SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg", FlagLot = "1", FlagSerial = "0", ProductType = "PRODUCT",
                    UnitCode = "BAO", ValConvert = 1, Qty = 140
                },
                new RptInvInventoryBalanceLot
                {
                    OrgID = "ORG001", InvCode = "KHO.HCM.C01", ProductLotNo = "DL2026-02", ProductCode = "PRD.SP002",
                    ProductCodeBase = "PRD.SP002", ProductCodeRoot = "PRD.SP002", ProductCodeUser = "SP002",
                    ProductName = "Rượu vang Đà Lạt 750ml", FlagLot = "1", FlagSerial = "0", ProductType = "PRODUCT",
                    UnitCode = "CHAI", ValConvert = 1, Qty = 120
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.RptProductionAndBrokens.AnyAsync())
        {
            var prevDay = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
            var prevMonth = DateTime.Today.AddMonths(-1).ToString("yyyy-MM");
            db.RptProductionAndBrokens.AddRange(
                // DAY data - prevDay
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = prevDay, ShiftCode = "Shift3", ToTalQtyProduction = 420, ToTalQtyBrokenPrd = 3, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = prevDay, ShiftCode = "Shift1", ToTalQtyProduction = 650, ToTalQtyBrokenPrd = 5, ToTalQtyBrokenNK = 2, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = prevDay, ShiftCode = "Shift2", ToTalQtyProduction = 580, ToTalQtyBrokenPrd = 4, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = prevDay, ShiftCode = "ShiftAll", ToTalQtyProduction = 1650, ToTalQtyBrokenPrd = 12, ToTalQtyBrokenNK = 4, ToTalQtyBrokenInv = 2, RptType = "DAY" },
                // DAY data - today
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = today, ShiftCode = "Shift3", ToTalQtyProduction = 400, ToTalQtyBrokenPrd = 2, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = today, ShiftCode = "Shift1", ToTalQtyProduction = 700, ToTalQtyBrokenPrd = 6, ToTalQtyBrokenNK = 2, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = today, ShiftCode = "Shift2", ToTalQtyProduction = 610, ToTalQtyBrokenPrd = 3, ToTalQtyBrokenNK = 1, ToTalQtyBrokenInv = 0, RptType = "DAY" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = today, ShiftCode = "ShiftAll", ToTalQtyProduction = 1710, ToTalQtyBrokenPrd = 11, ToTalQtyBrokenNK = 4, ToTalQtyBrokenInv = 1, RptType = "DAY" },
                // MONTH data
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = prevMonth, ShiftCode = "ShiftAll", ToTalQtyProduction = 42500, ToTalQtyBrokenPrd = 210, ToTalQtyBrokenNK = 65, ToTalQtyBrokenInv = 18, RptType = "MONTH" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE02", ReportDate = prevMonth, ShiftCode = "ShiftAll", ToTalQtyProduction = 31200, ToTalQtyBrokenPrd = 140, ToTalQtyBrokenNK = 42, ToTalQtyBrokenInv = 11, RptType = "MONTH" },
                new RptProductionAndBroken { OrgID = "ORG001", WorkShopCode = "LINE01", ReportDate = month, ShiftCode = "ShiftAll", ToTalQtyProduction = 18900, ToTalQtyBrokenPrd = 88, ToTalQtyBrokenNK = 27, ToTalQtyBrokenInv = 9, RptType = "MONTH" }
            );
            await db.SaveChangesAsync();
        }
    }
}
