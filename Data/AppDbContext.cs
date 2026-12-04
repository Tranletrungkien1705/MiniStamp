using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public class AppDbContext : DbContext
{
    private readonly Guid _orgId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : base(options)
        => _orgId = tenant.OrgId;

    public DbSet<Org> Orgs => Set<Org>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StampBatch> Batches => Set<StampBatch>();
    public DbSet<Stamp> Stamps => Set<Stamp>();
    public DbSet<ScanLog> ScanLogs => Set<ScanLog>();
    public DbSet<LotteryReward> Rewards => Set<LotteryReward>();
    public DbSet<MstCustomer> Customers => Set<MstCustomer>();
    public DbSet<InvFInventoryOutDtl> InventoryOutDtls => Set<InvFInventoryOutDtl>();
    public DbSet<PrmPromotionProductPrdPrice> PromotionProducts => Set<PrmPromotionProductPrdPrice>();
    public DbSet<TempPrintTemp> PrintTemps => Set<TempPrintTemp>();
    public DbSet<InvFInventoryOut> InventoryOuts => Set<InvFInventoryOut>();
    public DbSet<InvFInventoryIn> InventoryIns => Set<InvFInventoryIn>();
    public DbSet<InvGenTimes> GenTimes => Set<InvGenTimes>();
    public DbSet<OSPrdCenterMstSpec> MstSpecs => Set<OSPrdCenterMstSpec>();
    public DbSet<MstNNT> MstNNTs => Set<MstNNT>();
    public DbSet<PrmPromotion> Promotions => Set<PrmPromotion>();
    public DbSet<InvInventoryVerifiedID> InventoryVerifiedIDs => Set<InvInventoryVerifiedID>();
    public DbSet<InvFInventoryInDtl> InventoryInDtls => Set<InvFInventoryInDtl>();
    public DbSet<InvInventoryBox> InventoryBoxes => Set<InvInventoryBox>();
    public DbSet<MstNetwork> MstNetworks => Set<MstNetwork>();
    public DbSet<SysUser> SysUsers => Set<SysUser>();
    public DbSet<InosLicOrder> InosLicOrders => Set<InosLicOrder>();
    public DbSet<MstInventory> MstInventories => Set<MstInventory>();
    public DbSet<MstKde> MstKDEs => Set<MstKde>();
    public DbSet<MstCte> MstCTEs => Set<MstCte>();
    public DbSet<MstCustomerType> MstCustomerTypes => Set<MstCustomerType>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        if (Database.IsNpgsql()) b.HasDefaultSchema("ministamp");
        b.Entity<Org>().HasIndex(x => x.ApiKey).IsUnique();

        b.Entity<Product>(e =>
        {
            e.Property(x => x.OrgID).HasColumnName("MstOrgID");   // tránh đụng cột tenant "OrgId" (SQLite/Postgres không phân biệt hoa-thường)
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<StampBatch>(e =>
        {
            e.HasIndex(x => new { x.OrgId, x.Code }).IsUnique();
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<Stamp>(e =>
        {
            e.HasIndex(x => x.QrId).IsUnique();          // QR duy nhất TOÀN CỤC (tra cứu công khai theo QrId)
            e.HasOne(x => x.Batch).WithMany(x => x.Stamps).HasForeignKey(x => x.BatchId);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ScanLog>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<LotteryReward>().HasQueryFilter(x => x.OrgId == _orgId);

        b.Entity<MstCustomer>(e =>
        {
            e.ToTable("MstCustomers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.CustomerCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutDtl>(e =>
        {
            e.ToTable("InvFInventoryOutDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrmPromotionProductPrdPrice>(e =>
        {
            e.ToTable("PrmPromotionProductPrdPrices");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.PRMCodeSys, x.ProductCode, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<TempPrintTemp>(e =>
        {
            e.ToTable("TempPrintTemps");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.PrintTempCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOut>(e =>
        {
            e.ToTable("InvFInventoryOuts");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryIn>(e =>
        {
            e.ToTable("InvFInventoryIns");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_InvInNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvGenTimes>(e =>
        {
            e.ToTable("InvGenTimes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.GenTimesNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OSPrdCenterMstSpec>(e =>
        {
            e.ToTable("OSPrdCenterMstSpecs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.SpecCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstNNT>(e =>
        {
            e.ToTable("MstNNTs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.MST }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrmPromotion>(e =>
        {
            e.ToTable("PrmPromotions");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.PRMCodeSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryVerifiedID>(e =>
        {
            e.ToTable("InvInventoryVerifiedIDs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IDNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInDtl>(e =>
        {
            e.ToTable("InvFInventoryInDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_InvInNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryBox>(e =>
        {
            e.ToTable("InvInventoryBoxes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.BoxNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.QR_BoxNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstNetwork>(e =>
        {
            e.ToTable("MstNetworks");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.NetworkID }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUser>(e =>
        {
            e.ToTable("SysUsers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InosLicOrder>(e =>
        {
            e.ToTable("InosLicOrders");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInventory>(e =>
        {
            e.ToTable("MstInventories");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.InvCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstKde>(e =>
        {
            e.ToTable("MstKDEs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.KDECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCte>(e =>
        {
            e.ToTable("MstCTEs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CTECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerType>(e =>
        {
            e.ToTable("MstCustomerTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CustomerType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    private void StampOrg()
    {
        foreach (var entry in ChangeTracker.Entries<IOrgOwned>())
            if (entry.State == EntityState.Added && entry.Entity.OrgId == Guid.Empty)
                entry.Entity.OrgId = _orgId;
    }
}
