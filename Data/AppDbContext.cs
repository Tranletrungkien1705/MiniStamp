using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext : DbContext
{
    private readonly Guid _orgId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenant) : base(options)
        => _orgId = tenant.OrgId;

    public DbSet<Org> Orgs => Set<Org>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StampBatch> Batches => Set<StampBatch>();
    public DbSet<Stamp> Stamps => Set<Stamp>();
    public DbSet<ScanLog> ScanLogs => Set<ScanLog>();
    public DbSet<StampFraudAlert> StampFraudAlerts => Set<StampFraudAlert>();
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
    public DbSet<MstNotifyType> MstNotifyTypes => Set<MstNotifyType>();
    public DbSet<MstManageNotify> MstManageNotifies => Set<MstManageNotify>();
    public DbSet<MapUserInNotifyType> MapUserInNotifyTypes => Set<MapUserInNotifyType>();
    public DbSet<InvFFrmOutGetViewWebsite> InvFFrmOutGetViewWebsites => Set<InvFFrmOutGetViewWebsite>();
    public DbSet<InvFInvOut> InvFInvOuts => Set<InvFInvOut>();
    public DbSet<InvFInvOutDtl> InvFInvOutDtls => Set<InvFInvOutDtl>();
    public DbSet<InvFInventoryOutFG> InvFInventoryOutFGs => Set<InvFInventoryOutFG>();
    public DbSet<InvFInventoryOutFGDtl> InvFInventoryOutFGDtls => Set<InvFInventoryOutFGDtl>();
    public DbSet<InvFInventoryInFG> InvFInventoryInFGs => Set<InvFInventoryInFG>();
    public DbSet<InvFInventoryInFGDtl> InvFInventoryInFGDtls => Set<InvFInventoryInFGDtl>();
    public DbSet<InvFInventoryInInstSerial> InvFInventoryInInstSerials => Set<InvFInventoryInInstSerial>();
    public DbSet<SearchGPSSearch> SearchGPSSearches => Set<SearchGPSSearch>();
    public DbSet<OrdOrderTemp> OrdOrderTemps => Set<OrdOrderTemp>();
    // ── Wave 7 DbSets ──
    public DbSet<RptSvNDStorePoint> RptSvNDStorePoints => Set<RptSvNDStorePoint>();
    public DbSet<RptSvNDStorePointDtl> RptSvNDStorePointDtls => Set<RptSvNDStorePointDtl>();
    public DbSet<RptSvNDPlcExchangePolicy> RptSvNDPlcExchangePolicies => Set<RptSvNDPlcExchangePolicy>();
    public DbSet<RptSvNDPlcExchangePolicyDtl> RptSvNDPlcExchangePolicyDtls => Set<RptSvNDPlcExchangePolicyDtl>();
    public DbSet<RptSvNDExchangePoint> RptSvNDExchangePoints => Set<RptSvNDExchangePoint>();
    public DbSet<RptSvNDExchangePointInstProduct> RptSvNDExchangePointInstProducts => Set<RptSvNDExchangePointInstProduct>();
    public DbSet<RptSvNDExchangePointInstProgram> RptSvNDExchangePointInstPrograms => Set<RptSvNDExchangePointInstProgram>();
    public DbSet<InvFInventoryOutQR> InvFInventoryOutQRs => Set<InvFInventoryOutQR>();
    public DbSet<InvInventoryBalance> InvInventoryBalances => Set<InvInventoryBalance>();
    public DbSet<OrdOrderTempDtl> OrdOrderTempDtls => Set<OrdOrderTempDtl>();
    public DbSet<PmtPaymentOrder> PmtPaymentOrders => Set<PmtPaymentOrder>();
    public DbSet<InvFInventoryInFGInstSerial> InvFInventoryInFGInstSerials => Set<InvFInventoryInFGInstSerial>();
    // ── Wave 8 DbSets ──
    public DbSet<PrdBom> PrdBoms => Set<PrdBom>();
    public DbSet<OrdOrdOrderPO> OrdOrdOrderPOs => Set<OrdOrdOrderPO>();
    public DbSet<MstInvOutType> MstInvOutTypes => Set<MstInvOutType>();
    public DbSet<MstGln> MstGlns => Set<MstGln>();
    public DbSet<CteKde> CteKdes => Set<CteKde>();
    public DbSet<EventEvent> EventEvents => Set<EventEvent>();
    public DbSet<EventEventSpec> EventEventSpecs => Set<EventEventSpec>();
    // ── Wave 9 DbSets ──
    public DbSet<DvpInvStampUserImportErr> DvpInvStampUserImportErrs => Set<DvpInvStampUserImportErr>();
    public DbSet<DvpInvStampUserImportErrDtl> DvpInvStampUserImportErrDtls => Set<DvpInvStampUserImportErrDtl>();
    public DbSet<InvInventoryBalanceLot> InvInventoryBalanceLots => Set<InvInventoryBalanceLot>();
    public DbSet<InvFInventoryOutInstLot> InvFInventoryOutInstLots => Set<InvFInventoryOutInstLot>();
    public DbSet<InvFInventoryOutInstSerial> InvFInventoryOutInstSerials => Set<InvFInventoryOutInstSerial>();
    public DbSet<InvFInventoryOutCover> InvFInventoryOutCovers => Set<InvFInventoryOutCover>();
    public DbSet<MapCustomerAndArea> MapCustomerAndAreas => Set<MapCustomerAndArea>();
    public DbSet<PrdAttribute> PrdAttributes => Set<PrdAttribute>();
    public DbSet<MstLoyaltyProgram> MstLoyaltyPrograms => Set<MstLoyaltyProgram>();
    public DbSet<MstLoyaltyProgramDtl> MstLoyaltyProgramDtls => Set<MstLoyaltyProgramDtl>();
    public DbSet<MstArea> MstAreas => Set<MstArea>();
    public DbSet<MstCustomerInArea> MstCustomerInAreas => Set<MstCustomerInArea>();
    public DbSet<MstCustomerGroup> MstCustomerGroups => Set<MstCustomerGroup>();
    public DbSet<MstCustomerSource> MstCustomerSources => Set<MstCustomerSource>();
    // ── Wave 10 DbSets ──
    public DbSet<DvpInvStampUser> DvpInvStampUsers => Set<DvpInvStampUser>();
    public DbSet<DvpInvStampUserDtl> DvpInvStampUserDtls => Set<DvpInvStampUserDtl>();
    public DbSet<RptOrderSummaryTotalProductForInv> RptOrderSummaryTotalProductForInvs => Set<RptOrderSummaryTotalProductForInv>();
    public DbSet<InvFInventoryOutAttachFile> InvFInventoryOutAttachFiles => Set<InvFInventoryOutAttachFile>();
    public DbSet<MstMarketArea> MstMarketAreas => Set<MstMarketArea>();
    public DbSet<MstProvince> MstProvinces => Set<MstProvince>();
    public DbSet<MstDistrict> MstDistricts => Set<MstDistrict>();
    public DbSet<MstWard> MstWards => Set<MstWard>();
    public DbSet<CustomerDynamicField> CustomerDynamicFields => Set<CustomerDynamicField>();
    // ── Wave 11 DbSets ──
    public DbSet<InvInventorySecret> InvInventorySecrets => Set<InvInventorySecret>();
    public DbSet<InvFInventoryInInstLot> InvFInventoryInInstLots => Set<InvFInventoryInInstLot>();
    public DbSet<MstGovIDType> MstGovIDTypes => Set<MstGovIDType>();
    public DbSet<MstDataType> MstDataTypes => Set<MstDataType>();
    public DbSet<MstMasterData> MstMasterDatas => Set<MstMasterData>();
    public DbSet<MstTplViewEvent> MstTplViewEvents => Set<MstTplViewEvent>();
    // ── Wave 12 DbSets ──
    public DbSet<RptInvVerifiedIDInOutByPeriod> RptInvVerifiedIDInOutByPeriods => Set<RptInvVerifiedIDInOutByPeriod>();
    public DbSet<DvpInvStampGeneralBalance> DvpInvStampGeneralBalances => Set<DvpInvStampGeneralBalance>();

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
        b.Entity<StampFraudAlert>(e =>
        {
            e.ToTable("StampFraudAlerts");
            e.HasIndex(x => new { x.OrgId, x.AlertNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.Status, x.Severity });
            e.HasOne(x => x.Stamp).WithMany().HasForeignKey(x => x.StampId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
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
        b.Entity<MstNotifyType>(e =>
        {
            e.ToTable("MstNotifyTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.NotifyType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstManageNotify>(e =>
        {
            e.ToTable("MstManageNotifies");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapUserInNotifyType>(e =>
        {
            e.ToTable("MapUserInNotifyTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.UserCode, x.NotifyType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFFrmOutGetViewWebsite>(e =>
        {
            e.ToTable("InvFFrmOutGetViewWebsites");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_FONo, x.iffod_ProductCodeUser });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInvOut>(e =>
        {
            e.ToTable("InvFInvOuts");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInvOutDtl>(e =>
        {
            e.ToTable("InvFInvOutDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutFG>(e =>
        {
            e.ToTable("InvFInventoryOutFGs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutFGNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutFGDtl>(e =>
        {
            e.ToTable("InvFInventoryOutFGDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutFGNo, x.PartCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInFG>(e =>
        {
            e.ToTable("InvFInventoryInFGs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvInFGNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInFGDtl>(e =>
        {
            e.ToTable("InvFInventoryInFGDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvInFGNo, x.PartCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInInstSerial>(e =>
        {
            e.ToTable("InvFInventoryInInstSerials");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvInNo, x.SerialNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SearchGPSSearch>(e =>
        {
            e.ToTable("SearchGPSSearches");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductID });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderTemp>(e =>
        {
            e.ToTable("OrdOrderTemps");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId"); // giữ nguyên cột nguồn "OrgID"
            e.HasIndex(x => new { x.OrgId, x.OrderSRNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDStorePoint>(e =>
        {
            e.ToTable("RptSvNDStorePoints");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PhoneNumber, x.ProgramNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDStorePointDtl>(e =>
        {
            e.ToTable("RptSvNDStorePointDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PhoneNumber, x.ProgramNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDPlcExchangePolicy>(e =>
        {
            e.ToTable("RptSvNDPlcExchangePolicies");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PolicyNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDPlcExchangePolicyDtl>(e =>
        {
            e.ToTable("RptSvNDPlcExchangePolicyDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PolicyNo, x.ProductCode });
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
            e.HasIndex(x => new { x.OrgId, x.ExchangeNo, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptSvNDExchangePointInstProgram>(e =>
        {
            e.ToTable("RptSvNDExchangePointInstPrograms");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ExchangeNo, x.ProgramNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutQR>(e =>
        {
            e.ToTable("InvFInventoryOutQRs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.QRCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryBalance>(e =>
        {
            e.ToTable("InvInventoryBalances");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode, x.PartCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderTempDtl>(e =>
        {
            e.ToTable("OrdOrderTempDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderSRNoSys, x.ProductCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PmtPaymentOrder>(e =>
        {
            e.ToTable("PmtPaymentOrders");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PmtOrdNoSys }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.OrderNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInFGInstSerial>(e =>
        {
            e.ToTable("InvFInventoryInFGInstSerials");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvInFGNo, x.SerialNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrdBom>(e =>
        {
            e.ToTable("PrdBOMs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductCodeParent, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrdOrderPO>(e =>
        {
            e.ToTable("OrdOrdOrderPOs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderPONo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstInvOutType>(e =>
        {
            e.ToTable("MstInvOutTypes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvOutType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstGln>(e =>
        {
            e.ToTable("MstGlns");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GLNCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CteKde>(e =>
        {
            e.ToTable("CteKdes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CTECode, x.KDECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EventEvent>(e =>
        {
            e.ToTable("EventEvents");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.EventNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<EventEventSpec>(e =>
        {
            e.ToTable("EventEventSpecs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.EventNo, x.KDECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 9 entity configurations ──
        b.Entity<DvpInvStampUserImportErr>(e =>
        {
            e.ToTable("DvpInvStampUserImportErrs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_SUIENo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpInvStampUserImportErrDtl>(e =>
        {
            e.ToTable("DvpInvStampUserImportErrDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_SUIENo, x.IDNo_UserRemark }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryBalanceLot>(e =>
        {
            e.ToTable("InvInventoryBalanceLots");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvCode, x.ProductCode, x.ProductLotNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutInstLot>(e =>
        {
            e.ToTable("InvFInventoryOutInstLots");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.InvCodeOutActual, x.ProductCode, x.ProductLotNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutInstSerial>(e =>
        {
            e.ToTable("InvFInventoryOutInstSerials");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.ProductCode, x.SerialNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutCover>(e =>
        {
            e.ToTable("InvFInventoryOutCovers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.ProductCodeRoot }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MapCustomerAndArea>(e =>
        {
            e.ToTable("MapCustomerAndAreas");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.MarketAreaCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrdAttribute>(e =>
        {
            e.ToTable("PrdAttributes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductCode, x.AttributeCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstLoyaltyProgram>(e =>
        {
            e.ToTable("MstLoyaltyPrograms");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProgramNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstLoyaltyProgramDtl>(e =>
        {
            e.ToTable("MstLoyaltyProgramDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProgramNoSys, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstArea>(e =>
        {
            e.ToTable("MstAreas");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.AreaCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerInArea>(e =>
        {
            e.ToTable("MstCustomerInAreas");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CustomerCodeSys, x.AreaCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerGroup>(e =>
        {
            e.ToTable("MstCustomerGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CustomerGrpCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerSource>(e =>
        {
            e.ToTable("MstCustomerSources");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CustomerSourceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 10 entity configurations ──
        b.Entity<DvpInvStampUser>(e =>
        {
            e.ToTable("DvpInvStampUsers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_SUINo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpInvStampUserDtl>(e =>
        {
            e.ToTable("DvpInvStampUserDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IF_SUINo, x.IDNo_UserRemark }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<RptOrderSummaryTotalProductForInv>(e =>
        {
            e.ToTable("RptOrderSummaryTotalProductForInvs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderNoSys, x.ProductCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryOutAttachFile>(e =>
        {
            e.ToTable("InvFInventoryOutAttachFiles");
            e.HasIndex(x => new { x.OrgId, x.IF_InvOutNo, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstMarketArea>(e =>
        {
            e.ToTable("MstMarketAreas");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MarketAreaCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstProvince>(e =>
        {
            e.ToTable("MstProvinces");
            e.HasIndex(x => new { x.OrgId, x.ProvinceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDistrict>(e =>
        {
            e.ToTable("MstDistricts");
            e.HasIndex(x => new { x.OrgId, x.DistrictCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstWard>(e =>
        {
            e.ToTable("MstWards");
            e.HasIndex(x => new { x.OrgId, x.WardCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CustomerDynamicField>(e =>
        {
            e.ToTable("CustomerDynamicFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 11 entity configurations ──
        b.Entity<InvInventorySecret>(e =>
        {
            e.ToTable("InvInventorySecrets");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.SerialNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvFInventoryInInstLot>(e =>
        {
            e.ToTable("InvFInventoryInInstLots");
            e.HasIndex(x => new { x.OrgId, x.IF_InvInNo, x.InvCodeInActual, x.ProductCode, x.ProductLotNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstGovIDType>(e =>
        {
            e.ToTable("MstGovIDTypes");
            e.HasIndex(x => new { x.OrgId, x.GovIDType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDataType>(e =>
        {
            e.ToTable("MstDataTypes");
            e.HasIndex(x => new { x.OrgId, x.DataType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstMasterData>(e =>
        {
            e.ToTable("MstMasterDatas");
            e.HasIndex(x => new { x.OrgId, x.MDCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstTplViewEvent>(e =>
        {
            e.ToTable("MstTplViewEvents");
            e.HasIndex(x => new { x.OrgId, x.TplVECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        // ── Wave 12 entity configurations ──
        b.Entity<RptInvVerifiedIDInOutByPeriod>(e =>
        {
            e.ToTable("RptInvVerifiedIDInOutByPeriods");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.RefNoSys });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpInvStampGeneralBalance>(e =>
        {
            e.ToTable("DvpInvStampGeneralBalances");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductCode, x.InvCode, x.InvLocalCode, x.LotNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        OnModelCreatingTurboB(b);
        OnModelCreatingTurboBWave2(b);
        OnModelCreatingTurboBWave3(b);
        OnModelCreatingTurboBWave4(b);
        OnModelCreatingTurboBWave5(b);
        OnModelCreatingTurboBWave6(b);
        OnModelCreatingTurboBWave7(b);
        OnModelCreatingTurboBWave8(b);
        OnModelCreatingTurboBWave9(b);
        OnModelCreatingTurboBWave10(b);
        OnModelCreatingTurboBWave11(b);
        OnModelCreatingWave13(b);
        OnModelCreatingInBrandGap(b);
        OnModelCreatingEnterpriseTraceAudit(b);

        // Hai người cùng duyệt hay ghi sổ một chứng từ thì chỉ một lượt thắng: UPDATE kèm giá trị cũ, lệch thì DbUpdateConcurrencyException (API trả 409).
        foreach (var p in b.Model.GetEntityTypes().SelectMany(e => e.GetProperties()).Where(p => !p.IsPrimaryKey() && (p.Name.EndsWith("Status"))))
            p.IsConcurrencyToken = true;
    }

    public override int SaveChanges() { StampOrg(); return base.SaveChanges(); }
    public override Task<int> SaveChangesAsync(CancellationToken ct = default) { StampOrg(); return base.SaveChangesAsync(ct); }

    /// <summary>Tổ chức luôn lấy từ phiên: không nhận mã tổ chức trong thân yêu cầu khi thêm, không cho đổi tổ chức khi sửa.</summary>
    private void StampOrg()
    {
        foreach (var e in ChangeTracker.Entries<IOrgOwned>())
            if (e.State == EntityState.Added) e.Entity.OrgId = _orgId;
            else if (e.State == EntityState.Modified && e.Property(x => x.OrgId) is { IsModified: true } org)
            {
                org.CurrentValue = org.OriginalValue;
                org.IsModified = false;
            }
    }
}
