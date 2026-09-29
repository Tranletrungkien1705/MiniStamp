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

    // ── Port 1:1 2019.6.InBrandCloud (V21) ───────────────────────────────────
    public DbSet<GenTimes> GenTimes => Set<GenTimes>();                             // Inv_GenTimes
    public DbSet<InventoryBox> InventoryBoxes => Set<InventoryBox>();                // Inv_InventoryBox
    public DbSet<InventoryVerifiedId> VerifiedIds => Set<InventoryVerifiedId>();     // Inv_InventoryVerifiedID

    // ── Port 1:1 đợt 2 (vòng đời tem: cấp phát → xuất kho → tra cứu lịch sử) ─
    public DbSet<InventorySecret> InventorySecrets => Set<InventorySecret>();                      // Inv_InventorySecret
    public DbSet<InvoiceLicense> InvoiceLicenses => Set<InvoiceLicense>();                         // Invoice_license
    public DbSet<InventoryOutHist> OutHists => Set<InventoryOutHist>();                            // InvF_InventoryOutHist
    public DbSet<InventoryOutHistDtl> OutHistDtls => Set<InventoryOutHistDtl>();                   // InvF_InventoryOutHistDtl
    public DbSet<InventoryOutHistInstSerial> OutHistSerials => Set<InventoryOutHistInstSerial>();  // InvF_InventoryOutHistInstSerial
    public DbSet<VerifiedIdInOut> VerifiedIdInOuts => Set<VerifiedIdInOut>();                      // Inv_VerifiedIDInOut
    public DbSet<InventoryVerifiedIdHist> VerifiedIdHists => Set<InventoryVerifiedIdHist>();       // Inv_InventoryVerifiedIDHist

    protected override void OnModelCreating(ModelBuilder b)
    {
        if (Database.IsNpgsql()) b.HasDefaultSchema("ministamp");
        b.Entity<Org>().HasIndex(x => x.ApiKey).IsUnique();

        b.Entity<Product>(e =>
        {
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
        // ── Port 1:1 2019.6.InBrandCloud: khoá nghiệp vụ unique theo tổ chức ──
        // Nguồn: Inv_GenTimes.GenTimesNo / Inv_InventoryBox.BoxNo / Inv_InventoryVerifiedID.IDNo
        // đều là khoá chính trong phạm vi NetworkID+OrgID (Const.Main.cs:1906,2082,2249).
        // Bẫy đã sập: SQLite/Postgres KHÔNG phân biệt hoa-thường tên cột, nên khoá multi-tenant
        // "OrgId" của app đích đụng cột nguồn "OrgID" (SQLite Error 1: duplicate column name: OrgID).
        // Giữ NGUYÊN tên cột nguồn OrgID, đổi tên cột của khoá tenant thành TenantOrgId.
        b.Entity<GenTimes>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GenTimesNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryBox>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.BoxNo }).IsUnique();
            e.HasIndex(x => x.QR_BoxNo);                 // ô tìm "Mã QR Hộp" (Index.cshtml:134)
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryVerifiedId>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IDNo }).IsUnique();
            e.HasIndex(x => x.BoxNo);                    // ô tìm "Mã QR thùng/hộp" (Index.cshtml:102)
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        // ── Port 1:1 đợt 2 ─────────────────────────────────────────────────────
        // Ba bảng có cột nguồn "OrgID" (Inv_InventorySecret / Inv_VerifiedIDInOut /
        // Inv_InventoryVerifiedIDHist) phải map khoá tenant sang "TenantOrgId" — nếu không,
        // SQLite báo "duplicate column name: OrgID" (bẫy đã sập ở đợt 1, vá lại y hệt).
        b.Entity<InventorySecret>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            // Khoá nghiệp vụ nguồn: SerialNo (Const.Main.cs:1919 — cột đầu của TblInv_InventorySecret).
            e.HasIndex(x => new { x.OrgId, x.SerialNo }).IsUnique();
            e.HasIndex(x => x.FlagUsed);                 // bộ lọc CỐ ĐỊNH của màn (Controller:69)
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceLicense>(e =>
        {
            // Bảng Invoice_license KHÔNG có cột OrgID ở nguồn ⇒ giữ tên cột tenant là "OrgId".
            e.HasIndex(x => new { x.OrgId, x.MST }).IsUnique();   // nguồn lọc theo MST (BaseController.cs:3045)
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryOutHist>(e =>
        {
            // InvF_InventoryOutHist cũng KHÔNG có cột OrgID (định danh doanh nghiệp là MST).
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutHistNo }).IsUnique();
            e.HasIndex(x => x.MST);                      // RBAC nguồn join Mst_NNT_ViewAbility theo MST
            e.HasMany(x => x.Dtl).WithOne().HasForeignKey("InventoryOutHistId");
            e.HasMany(x => x.InstSerial).WithOne().HasForeignKey("InventoryOutHistId");
            e.Ignore(x => x.IF_InvOutFGStatus);          // bí danh chỉ đọc theo tên model nguồn
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryOutHistDtl>(e =>
        {
            // Khoá kép nguồn (IF_InvOutHistNo, PartCode) — InventoryForm.cs:12771-12772.
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutHistNo, x.PartCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryOutHistInstSerial>(e =>
        {
            // Khoá ba nguồn (IF_InvOutHistNo, PartCode, SerialNo) — InventoryForm.cs:12797-12799.
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutHistNo, x.PartCode, x.SerialNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<VerifiedIdInOut>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IVerifiedIDInOutNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InventoryVerifiedIdHist>(e =>
        {
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IInvVIDHistNo }).IsUnique();
            e.HasIndex(x => x.IDNo);                     // điều kiện lọc duy nhất của màn tra cứu (XuatGhep.cs:2112)
            e.HasIndex(x => x.IVerifiedIDInOutNo);       // khoá nhóm phiếu (XuatGhep.cs:2110)
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        b.Entity<ScanLog>().HasQueryFilter(x => x.OrgId == _orgId);
        b.Entity<LotteryReward>().HasQueryFilter(x => x.OrgId == _orgId);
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
