using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<MstInventoryLevelType> MstInventoryLevelTypes => Set<MstInventoryLevelType>();
    public DbSet<MstInventoryType> MstInventoryTypes => Set<MstInventoryType>();
    public DbSet<MstUnit> MstUnits => Set<MstUnit>();
    public DbSet<MstLoyaltyProgram> MstLoyaltyPrograms => Set<MstLoyaltyProgram>();
    public DbSet<MstLoyaltyProgramDtl> MstLoyaltyProgramDtls => Set<MstLoyaltyProgramDtl>();
    public DbSet<RptInvVerifiedIDInOutByPeriod> RptInvVerifiedIDInOutByPeriods => Set<RptInvVerifiedIDInOutByPeriod>();
    public DbSet<RptInvVerifiedIDInOutDoubtByPeriod> RptInvVerifiedIDInOutDoubtByPeriods => Set<RptInvVerifiedIDInOutDoubtByPeriod>();
    public DbSet<RptInvIVIDLifeCircleIDNoByPeriod> RptInvIVIDLifeCircleIDNoByPeriods => Set<RptInvIVIDLifeCircleIDNoByPeriod>();
    public DbSet<RptMapIDInBoxByPeriod> RptMapIDInBoxByPeriods => Set<RptMapIDInBoxByPeriod>();
    public DbSet<RptVerifiedIDAndSalesByPeriod> RptVerifiedIDAndSalesByPeriods => Set<RptVerifiedIDAndSalesByPeriod>();
    public DbSet<InvInventoryBalance> InvInventoryBalances => Set<InvInventoryBalance>();
    public DbSet<RptInvInventoryBalanceMonth> RptInvInventoryBalanceMonths => Set<RptInvInventoryBalanceMonth>();

    private void OnModelCreatingTurboBWave2(ModelBuilder b)
    {
        b.Entity<MstInventoryLevelType>(e =>
        {
            e.ToTable("MstInventoryLevelTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvLevelType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInventoryType>(e =>
        {
            e.ToTable("MstInventoryTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstUnit>(e =>
        {
            e.ToTable("MstUnits");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UnitCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstLoyaltyProgram>(e =>
        {
            e.ToTable("MstLoyaltyPrograms");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProgramNoSys }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ProgramNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstLoyaltyProgramDtl>(e =>
        {
            e.ToTable("MstLoyaltyProgramDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProgramNoSys, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvVerifiedIDInOutByPeriod>(e =>
        {
            e.ToTable("RptInvVerifiedIDInOutByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.RefNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvVerifiedIDInOutDoubtByPeriod>(e =>
        {
            e.ToTable("RptInvVerifiedIDInOutDoubtByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.RefNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvIVIDLifeCircleIDNoByPeriod>(e =>
        {
            e.ToTable("RptInvIVIDLifeCircleIDNoByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PeriodMonth, x.InvCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptMapIDInBoxByPeriod>(e =>
        {
            e.ToTable("RptMapIDInBoxByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.BoxNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptVerifiedIDAndSalesByPeriod>(e =>
        {
            e.ToTable("RptVerifiedIDAndSalesByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.Factory, x.ReportDate });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryBalance>(e =>
        {
            e.ToTable("InvInventoryBalances");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.PartCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptInvInventoryBalanceMonth>(e =>
        {
            e.ToTable("RptInvInventoryBalanceMonths");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PeriodMonth, x.InvCode, x.PartCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBWave2Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var month = DateTime.Today.ToString("yyyy-MM");
        var prevMonth = DateTime.Today.AddMonths(-1).ToString("yyyy-MM");
        var year = DateTime.Today.Year.ToString();

        if (!await db.MstInventoryLevelTypes.AnyAsync())
        {
            db.MstInventoryLevelTypes.AddRange(
                new MstInventoryLevelType { OrgID = "ORG001", InvLevelType = "CAP1", InvLevelTypeName = "Kho trung tâm (Cấp 1)", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInventoryLevelType { OrgID = "ORG001", InvLevelType = "CAP2", InvLevelTypeName = "Kho chi nhánh (Cấp 2)", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInventoryLevelType { OrgID = "ORG001", InvLevelType = "CAP3", InvLevelTypeName = "Kho đại lý (Cấp 3)", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstInventoryTypes.AnyAsync())
        {
            db.MstInventoryTypes.AddRange(
                new MstInventoryType { OrgID = "ORG001", InvType = "KHO_SX", InvTypeName = "Kho sản xuất", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInventoryType { OrgID = "ORG001", InvType = "KHO_TP", InvTypeName = "Kho thành phẩm", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstInventoryType { OrgID = "ORG001", InvType = "KHO_DL", InvTypeName = "Kho đại lý phân phối", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstUnits.AnyAsync())
        {
            db.MstUnits.AddRange(
                new MstUnit { UnitCode = "UNIT.BAO", UnitCodeUser = "BAO", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Bao (20kg)", Remark = "Đơn vị bao thành phẩm", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstUnit { UnitCode = "UNIT.CHAI", UnitCodeUser = "CHAI", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Chai (750ml)", Remark = "Đơn vị chai đóng gói", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstUnit { UnitCode = "UNIT.THUNG", UnitCodeUser = "THUNG", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Thùng carton", Remark = "Đơn vị đóng thùng", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstLoyaltyPrograms.AnyAsync())
        {
            db.MstLoyaltyPrograms.AddRange(
                new MstLoyaltyProgram
                {
                    ProgramNoSys = "LP.SYS.202601", NetworkID = "NET001", OrgID = "ORG001", ProgramNo = "LP2026-01",
                    ProgramName = "Tích điểm mùa vụ 2026",
                    EffDateProgramStart = $"{year}-01-01", EffDateProgramEnd = $"{year}-12-31",
                    EffDatePointStart = $"{year}-01-01", EffDatePointEnd = $"{DateTime.Today.Year + 1}-03-31",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    FlagActive = "1", Remark = "Chương trình tích điểm quét tem QR đại lý", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstLoyaltyProgram
                {
                    ProgramNoSys = "LP.SYS.202602", NetworkID = "NET001", OrgID = "ORG001", ProgramNo = "LP2026-02",
                    ProgramName = "Ưu đãi khách hàng thân thiết Q4",
                    EffDateProgramStart = $"{year}-10-01", EffDateProgramEnd = $"{year}-12-31",
                    EffDatePointStart = $"{year}-10-01", EffDatePointEnd = $"{DateTime.Today.Year + 1}-06-30",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    FlagActive = "1", Remark = "Đổi eTEM coin khi quét tem chính hãng", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstLoyaltyProgramDtls.AnyAsync())
        {
            db.MstLoyaltyProgramDtls.AddRange(
                new MstLoyaltyProgramDtl
                {
                    ProgramNoSys = "LP.SYS.202601", NetworkID = "NET001", OrgID_PDG = "ORG001", ProductGrpCode = "GRP.PHANBON",
                    OrgID_PD = "ORG001", ProductCode = "PRD.SP001", ProductCodeUser = "SP001", md_ProductCodeUser = "SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg", md_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ValPoint = 15, ValeTEMCoin = 1500, FlagActive = "1", Remark = "15 điểm/bao", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstLoyaltyProgramDtl
                {
                    ProgramNoSys = "LP.SYS.202601", NetworkID = "NET001", OrgID_PDG = "ORG001", ProductGrpCode = "GRP.DOUONG",
                    OrgID_PD = "ORG001", ProductCode = "PRD.SP002", ProductCodeUser = "SP002", md_ProductCodeUser = "SP002",
                    ProductName = "Rượu vang Đà Lạt 750ml", md_ProductName = "Rượu vang Đà Lạt 750ml",
                    ValPoint = 20, ValeTEMCoin = 2000, FlagActive = "1", Remark = "20 điểm/chai", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // Seed thêm dữ liệu YEAR cho RptProductionAndBroken (dùng chung bảng W1)
        if (!await db.RptProductionAndBrokens.AnyAsync(x => x.RptType == "YEAR"))
        {
            db.RptProductionAndBrokens.AddRange(
                new RptProductionAndBroken { OrgID = "ORG001", RptType = "YEAR", ReportDate = (DateTime.Today.Year - 1).ToString(), ShiftCode = "ShiftAll", WorkShopCode = "LINE01", ToTalQtyProduction = 985000, ToTalQtyBrokenPrd = 1240, ToTalQtyBrokenNK = 520, ToTalQtyBrokenInv = 210 },
                new RptProductionAndBroken { OrgID = "ORG001", RptType = "YEAR", ReportDate = year, ShiftCode = "ShiftAll", WorkShopCode = "LINE01", ToTalQtyProduction = 1120000, ToTalQtyBrokenPrd = 980, ToTalQtyBrokenNK = 410, ToTalQtyBrokenInv = 165 });
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvVerifiedIDInOutByPeriods.AnyAsync())
        {
            db.RptInvVerifiedIDInOutByPeriods.AddRange(
                new RptInvVerifiedIDInOutByPeriod { Factory = "Xưởng NPK 1", CreateDTime = today, RefNoSys = "PXK.2026.001", CustomerName = "Đại lý Minh Phát", AreaName = "Miền Bắc", ProductName = "Phân bón NPK Lâm Thao 20kg", QtyInit = 500, QtyVerified = 495, QtyRemain = 5 },
                new RptInvVerifiedIDInOutByPeriod { Factory = "Xưởng Đóng Chai", CreateDTime = today, RefNoSys = "PXK.2026.002", CustomerName = "Nhà phân phối Hòa Bình", AreaName = "Miền Trung", ProductName = "Rượu vang Đà Lạt 750ml", QtyInit = 300, QtyVerified = 300, QtyRemain = 0 });
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvVerifiedIDInOutDoubtByPeriods.AnyAsync())
        {
            db.RptInvVerifiedIDInOutDoubtByPeriods.AddRange(
                new RptInvVerifiedIDInOutDoubtByPeriod { RefNoSys = "PXK.2026.001", Factory = "Xưởng NPK 1", CreateDTimeUTC = today, ProductName = "Phân bón NPK Lâm Thao 20kg", CustomerName = "Đại lý Minh Phát", AreaName = "Miền Bắc", QtySaves = 3, QtyPlan = 500, QtyVerified = 495, QtyRemain = 5 },
                new RptInvVerifiedIDInOutDoubtByPeriod { RefNoSys = "PXK.2026.009", Factory = "Xưởng NPK 2", CreateDTimeUTC = today, ProductName = "Phân bón NPK Lâm Thao 20kg", CustomerName = "Đại lý An Phú", AreaName = "Miền Nam", QtySaves = 4, QtyPlan = 250, QtyVerified = 220, QtyRemain = 30 });
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvIVIDLifeCircleIDNoByPeriods.AnyAsync())
        {
            db.RptInvIVIDLifeCircleIDNoByPeriods.AddRange(
                new RptInvIVIDLifeCircleIDNoByPeriod { PeriodMonth = prevMonth, OrgID = "ORG001", InvCode = "KHO.SX1", InvName = "Xưởng NPK 1", QtyVerifiedID = 12000, DeltaVerifiedID = 500, QtySales = 9500, DeltaSales = 300, QtySearch = 4200, DeltaSearch = 150, QtyWarranty = 210, DeltaWarranty = 12 },
                new RptInvIVIDLifeCircleIDNoByPeriod { PeriodMonth = month, OrgID = "ORG001", InvCode = "KHO.SX1", InvName = "Xưởng NPK 1", QtyVerifiedID = 13500, DeltaVerifiedID = 1500, QtySales = 10800, DeltaSales = 1300, QtySearch = 5100, DeltaSearch = 900, QtyWarranty = 260, DeltaWarranty = 50 });
            await db.SaveChangesAsync();
        }

        if (!await db.RptMapIDInBoxByPeriods.AnyAsync())
        {
            db.RptMapIDInBoxByPeriods.AddRange(
                new RptMapIDInBoxByPeriod { Factory = "Xưởng NPK 1", InvCode = "KHO.TP1", BoxNo = "BLK.2026.0001", QtyPlan = 100, QtyBlock = 100, QtyRemain = 0, CreateDTime = today },
                new RptMapIDInBoxByPeriod { Factory = "Xưởng NPK 1", InvCode = "KHO.TP1", BoxNo = "BLK.2026.0002", QtyPlan = 100, QtyBlock = 96, QtyRemain = 4, CreateDTime = today });
            await db.SaveChangesAsync();
        }

        if (!await db.RptVerifiedIDAndSalesByPeriods.AnyAsync())
        {
            db.RptVerifiedIDAndSalesByPeriods.AddRange(
                new RptVerifiedIDAndSalesByPeriod { Factory = "Xưởng NPK 1", ReportDate = today, QtyProduced = 15000, QtySales = 11200 },
                new RptVerifiedIDAndSalesByPeriod { Factory = "Xưởng Đóng Chai", ReportDate = today, QtyProduced = 8500, QtySales = 6400 });
            await db.SaveChangesAsync();
        }

        if (!await db.InvInventoryBalances.AnyAsync())
        {
            db.InvInventoryBalances.AddRange(
                new InvInventoryBalance { InvCode = "KHO.TP1", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg", NetworkID = "NET001", MST = "0106881234", QtyTotalOK = 250, QtyBlockOK = 20, QtyAvailOK = 230, QtyTotalNG = 5, QtyBlockNG = 0, QtyAvailNG = 5, QtyPlanTotal = 250, QtyPlanBlock = 20, QtyPlanAvail = 230, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvInventoryBalance { InvCode = "KHO.TP2", PartCode = "SP002", PartName = "Rượu vang Đà Lạt 750ml", NetworkID = "NET001", MST = "0106881234", QtyTotalOK = 140, QtyBlockOK = 10, QtyAvailOK = 130, QtyTotalNG = 0, QtyBlockNG = 0, QtyAvailNG = 0, QtyPlanTotal = 140, QtyPlanBlock = 10, QtyPlanAvail = 130, LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.RptInvInventoryBalanceMonths.AnyAsync())
        {
            db.RptInvInventoryBalanceMonths.AddRange(
                new RptInvInventoryBalanceMonth { InvCode = "KHO.TP1", PartCode = "SP001", PartName = "Phân bón NPK Lâm Thao 20kg", PartType = "TP", PartTypeName = "Thành phẩm", PeriodMonth = month, TotalQtyInvBegin = 180, TotalQtyIn = 320, TotalQtyOut = 250, TotalQtyInvEnd = 250 },
                new RptInvInventoryBalanceMonth { InvCode = "KHO.TP2", PartCode = "SP002", PartName = "Rượu vang Đà Lạt 750ml", PartType = "TP", PartTypeName = "Thành phẩm", PeriodMonth = month, TotalQtyInvBegin = 90, TotalQtyIn = 150, TotalQtyOut = 100, TotalQtyInvEnd = 140 });
            await db.SaveChangesAsync();
        }
    }
}
