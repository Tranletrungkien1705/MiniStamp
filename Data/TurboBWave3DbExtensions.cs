using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<MstProductGroup> MstProductGroups => Set<MstProductGroup>();
    public DbSet<RptSvNDStorePoint> RptSvNDStorePoints => Set<RptSvNDStorePoint>();
    public DbSet<RptSvNDStorePointDtl> RptSvNDStorePointDtls => Set<RptSvNDStorePointDtl>();
    public DbSet<OSInosPackage> OSInosPackages => Set<OSInosPackage>();
    public DbSet<InvoiceTempGroup> InvoiceTempGroups => Set<InvoiceTempGroup>();
    public DbSet<InvoiceTempGroupField> InvoiceTempGroupFields => Set<InvoiceTempGroupField>();
    public DbSet<InvoiceInvoice> InvoiceInvoices => Set<InvoiceInvoice>();
    public DbSet<InvoiceInvoiceDtl> InvoiceInvoiceDtls => Set<InvoiceInvoiceDtl>();
    public DbSet<VnPayTransaction> VnPayTransactions => Set<VnPayTransaction>();

    private void OnModelCreatingTurboBWave3(ModelBuilder b)
    {
        b.Entity<MstProductGroup>(e =>
        {
            e.ToTable("MstProductGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ProductGrpCode }).IsUnique();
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
        b.Entity<OSInosPackage>(e =>
        {
            e.ToTable("OSInosPackages");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PackageId }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceTempGroup>(e =>
        {
            e.ToTable("InvoiceTempGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceTGroupCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceTempGroupField>(e =>
        {
            e.ToTable("InvoiceTempGroupFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceTGroupCode, x.DBFieldName });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceInvoice>(e =>
        {
            e.ToTable("InvoiceInvoices");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceInvoiceDtl>(e =>
        {
            e.ToTable("InvoiceInvoiceDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<VnPayTransaction>(e =>
        {
            e.ToTable("VnPayTransactions");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.PaymentCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBWave3Seeder
{
    public static string HashPassword(string raw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return "SHA256:" + Convert.ToHexString(bytes)[..24];
    }

    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.Today.ToString("yyyy-MM-dd");

        // 1. MstProductGroups (phục vụ ShowPopupSearchProduct)
        if (!await db.MstProductGroups.AnyAsync())
        {
            db.MstProductGroups.AddRange(
                new MstProductGroup { OrgID = "ORG001", NetworkID = "NET001", ProductGrpCode = "GRP.PHANBON", ProductGrpName = "Phân bón nông nghiệp", ProductGrpDesc = "Nhóm phân bón NPK, hữu cơ", ProductGrpLevel = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProductGroup { OrgID = "ORG001", NetworkID = "NET001", ProductGrpCode = "GRP.DOUONG", ProductGrpName = "Đồ uống đóng chai", ProductGrpDesc = "Nhóm đồ uống tem nắp chai", ProductGrpLevel = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstProductGroup { OrgID = "ORG001", NetworkID = "NET001", ProductGrpCode = "GRP.GIADUNG", ProductGrpName = "Điện gia dụng", ProductGrpDesc = "Nhóm hàng điện tử gia dụng bảo hành QR", ProductGrpLevel = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 2. RptSvNDStorePoints + RptSvNDStorePointDtls (phục vụ ShowpopupStorePoint)
        if (!await db.RptSvNDStorePoints.AnyAsync())
        {
            db.RptSvNDStorePoints.AddRange(
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0903456789", ProgramNoSys = "LP.SYS.202601", ProgramNo = "LP2026-01",
                    OrgID = "ORG001", NetworkID = "NET001", UserID = "USR-DL-01",
                    TotalValPoint = 45, TotalValPointUsed = 10, TotalValPointExpired = 0, TotalValPointAvail = 35,
                    ExpiryDTime = $"{DateTime.Today.Year + 1}-03-31", FlagActive = "1", FlagGift = "1",
                    MST = "0106881234", NNTFullName = "Supe Lâm Thao",
                    Remark = "Đại lý Minh Phát tích điểm quét tem", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0988112233", ProgramNoSys = "LP.SYS.202602", ProgramNo = "LP2026-02",
                    OrgID = "ORG001", NetworkID = "NET001", UserID = "USR-DL-02",
                    TotalValPoint = 60, TotalValPointUsed = 0, TotalValPointExpired = 0, TotalValPointAvail = 60,
                    ExpiryDTime = $"{DateTime.Today.Year + 1}-06-30", FlagActive = "1", FlagGift = "1",
                    MST = "0106881234", NNTFullName = "Supe Lâm Thao",
                    Remark = "Cửa hàng Hòa Bình tích điểm Q4", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.RptSvNDStorePointDtls.AnyAsync())
        {
            db.RptSvNDStorePointDtls.AddRange(
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0903456789", ProgramNoSys = "LP.SYS.202601", OrgID = "ORG001", NetworkID = "NET001",
                    ProductID = "QR2026000101", WarrantyNo = "BH-2026-0001", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0903456789",
                    WarrantyGPSLat = "21.0285", WarrantyGPSLong = "105.8542", ValPoint = 15,
                    mlp_ProgramNo = "LP2026-01", mlpdl_ProductCodeUser = "SP001", mlpdl_ProductName = "Phân bón NPK Lâm Thao 20kg",
                    ContentType = "WARRANTY", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0903456789", ProgramNoSys = "LP.SYS.202601", OrgID = "ORG001", NetworkID = "NET001",
                    ProductID = "QR2026000102", WarrantyNo = "BH-2026-0002", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0903456789",
                    WarrantyGPSLat = "21.0301", WarrantyGPSLong = "105.8510", ValPoint = 30,
                    mlp_ProgramNo = "LP2026-01", mlpdl_ProductCodeUser = "SP002", mlpdl_ProductName = "Rượu vang Đà Lạt 750ml",
                    ContentType = "WARRANTY", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new RptSvNDStorePointDtl
                {
                    PhoneNumber = "0988112233", ProgramNoSys = "LP.SYS.202602", OrgID = "ORG001", NetworkID = "NET001",
                    ProductID = "QR2026000201", WarrantyNo = "BH-2026-0010", WarrantyDTimeUTC = nowUtc, WarrantyBy = "0988112233",
                    WarrantyGPSLat = "10.7769", WarrantyGPSLong = "106.7009", ValPoint = 60,
                    mlp_ProgramNo = "LP2026-02", mlpdl_ProductCodeUser = "SP003", mlpdl_ProductName = "Máy lọc nước Karofi",
                    ContentType = "WARRANTY", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 3. RptInvInventoryBalanceLots đã seed ở TurboBDbExtensions.cs

        // 4. OSInosPackages (phục vụ BuyPackage)
        if (!await db.OSInosPackages.AnyAsync())
        {
            db.OSInosPackages.AddRange(
                new OSInosPackage
                {
                    OrgID = "ORG001", PackageId = "PKG-STARTER", Name = "Gói Khởi tạo InBrand Starter",
                    LicenseType = "YEAR", Subscription = "12M", Price = 3000000,
                    Description = "50.000 tem QR xác thực + 100 hóa đơn điện tử/năm",
                    Detail = "Phù hợp hộ kinh doanh & doanh nghiệp khởi nghiệp", FlagActive = "1",
                    IsDiscountable = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OSInosPackage
                {
                    OrgID = "ORG001", PackageId = "PKG-PRO", Name = "Gói Chuyên nghiệp InBrand Pro",
                    LicenseType = "YEAR", Subscription = "12M", Price = 6000000,
                    Description = "250.000 tem QR + tích điểm Loyalty + xuất kho đại lý",
                    Detail = "Đầy đủ nghiệp vụ truy xuất nguồn gốc và bảo hành điện tử", FlagActive = "1",
                    IsDiscountable = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new OSInosPackage
                {
                    OrgID = "ORG001", PackageId = "PKG-ENTERPRISE", Name = "Gói Doanh nghiệp InBrand Enterprise",
                    LicenseType = "YEAR", Subscription = "12M", Price = 12000000,
                    Description = "1.000.000 tem QR + đa chi nhánh + API ERP/WMS",
                    Detail = "Không giới hạn người dùng và mẫu hóa đơn tùy chỉnh", FlagActive = "1",
                    IsDiscountable = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 5. Tài khoản demo có mật khẩu SHA256 xác định ("123456") cho Sys_User/ChangePassword
        if (!await db.SysUsers.AnyAsync(u => u.UserCode == "demo@inbrand.vn"))
        {
            db.SysUsers.Add(new SysUser
            {
                UserCode = "demo@inbrand.vn",
                NetworkID = "NET001",
                UserName = "Người dùng Demo Đổi MK",
                UserPassword = HashPassword("123456"),
                PhoneNo = "0912345678",
                EMail = "demo@inbrand.vn",
                MST = "0106881234",
                OrganCode = "ORG001",
                OrgID = "ORG001",
                DepartmentCode = "PB.KD",
                Position = "Nhân viên vận hành",
                UUID = "USR-DEMO-003",
                FlagDLAdmin = "0",
                FlagSysAdmin = "0",
                FlagNNTAdmin = "1",
                FlagActive = "1",
                ACId = "AC-DEMO",
                ACEmail = "demo@inbrand.vn",
                ACLanguage = "vi",
                ACName = "Người dùng Demo Đổi MK",
                ACPhone = "0912345678",
                ACTimeZone = "7",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // 6. InvoiceTempGroups + InvoiceTempGroupFields (phục vụ ViewCreate & ViewUpdate)
        if (!await db.InvoiceTempGroups.AnyAsync())
        {
            db.InvoiceTempGroups.AddRange(
                new InvoiceTempGroup
                {
                    InvoiceTGroupCode = "TGP.01GTKT",
                    MST = "0106881234",
                    VATType = "1VAT",
                    InvoiceTGroupName = "Mẫu hóa đơn GTGT tiêu chuẩn 1 thuế suất",
                    InvoiceTGroupBody = "<div id=\"divTempContent\" class=\"invoice-tpl\"><h3>HÓA ĐƠN GIÁ TRỊ GIA TĂNG</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Khách hàng: {{CustomerNNTName}}</p></div>",
                    FilePathThumbnail = "/images/logo-inbrand.png",
                    Spec_Prd_Type = "SPEC",
                    FlagActive = "1",
                    TTType = "TT78",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                },
                new InvoiceTempGroup
                {
                    InvoiceTGroupCode = "TGP.NVAT02",
                    MST = "0106881234",
                    VATType = "nVAT",
                    InvoiceTGroupName = "Mẫu hóa đơn nhiều thuế suất theo dòng hàng",
                    InvoiceTGroupBody = "<div id=\"divTempContent\" class=\"invoice-tpl\"><h3>HÓA ĐƠN BÁN HÀNG ĐA THUẾ SUẤT</h3><p>Đơn vị: {{NNTFullName}}</p></div>",
                    FilePathThumbnail = "/images/logo-nvat.png",
                    Spec_Prd_Type = "PROCDUCT_ID",
                    FlagActive = "1",
                    TTType = "TT78",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.InvoiceTempGroupFields.AnyAsync())
        {
            db.InvoiceTempGroupFields.AddRange(
                new InvoiceTempGroupField { InvoiceTGroupCode = "TGP.01GTKT", DBFieldName = "NNTFullName", NetworkID = "NET001", TCFType = "Master", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTempGroupField { InvoiceTGroupCode = "TGP.01GTKT", DBFieldName = "MST", NetworkID = "NET001", TCFType = "Master", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTempGroupField { InvoiceTGroupCode = "TGP.01GTKT", DBFieldName = "CustomerNNTName", NetworkID = "NET001", TCFType = "Master", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceTempGroupField { InvoiceTGroupCode = "TGP.01GTKT", DBFieldName = "CustomerMST", NetworkID = "NET001", TCFType = "Master", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 7. InvoiceInvoices + InvoiceInvoiceDtls (phục vụ Invoice_Invoice/CopyAndCreate)
        if (!await db.InvoiceInvoices.AnyAsync())
        {
            db.InvoiceInvoices.Add(new InvoiceInvoice
            {
                InvoiceCode = "INV20260001",
                MST = "0106881234",
                NetworkID = "NET001",
                FormNo = "1",
                Sign = "C26TLA",
                SourceInvoiceCode = "INVOICEROOT",
                PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodName = "Tiền mặt / Chuyển khoản",
                InvoiceDateUTC = today,
                CustomerNNTCode = "KH001",
                CustomerNNTName = "Công ty TNHH Phân phối Minh Phát",
                CustomerNNTAddress = "Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội",
                CustomerNNTPhone = "02437654321",
                CustomerNNTEmail = "ketoan@minhphat.vn",
                CustomerNNTBuyerName = "Nguyễn Văn Minh",
                CustomerMST = "0105556667",
                TInvoiceCode = "TPL.01GTKT.001",
                InvoiceNo = "0000001",
                iti_InvoiceTGroupCode = "TGP.01GTKT",
                iti_InvoiceType = "01GTKT",
                itg_InvoiceTGroupCode = "TGP.01GTKT",
                itg_Spec_Prd_Type = "SPEC",
                itg_VATType = "nVAT",
                TotalValInvoice = 5300000,
                TotalValVAT = 370000,
                TotalValPmt = 5670000,
                CurrencyCode = "VND",
                CurrencyRate = 1,
                NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                NNTFullAdress = "Thị trấn Lâm Thao, Huyện Lâm Thao, Phú Thọ",
                NNTPhone = "02103825131",
                InvoiceStatus = "ISSUED",
                FlagChange = "1",
                FlagConfirm = "1",
                Remark = "Hóa đơn mẫu gốc phục vụ CopyAndCreate",
                CreateDTimeUTC = nowUtc,
                CreateBy = "seed",
                LUDTimeUTC = nowUtc,
                LUBy = "seed",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });

            db.InvoiceInvoiceDtls.AddRange(
                new InvoiceInvoiceDtl
                {
                    InvoiceCode = "INV20260001",
                    Idx = 1,
                    NetworkID = "NET001",
                    SpecCode = "PRD.SP001",
                    SpecName = "Phân bón NPK Lâm Thao 20kg",
                    ProductID = "SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    VATRateCode = "VAT0",
                    VATRate = 0,
                    VATDesc = "0%",
                    UnitCode = "BAO",
                    UnitName = "Bao",
                    UnitPrice = 265000,
                    Qty = 6,
                    ValInvoice = 1590000,
                    ValTax = 0,
                    InvoiceDtlStatus = "ACTIVE",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                },
                new InvoiceInvoiceDtl
                {
                    InvoiceCode = "INV20260001",
                    Idx = 2,
                    NetworkID = "NET001",
                    SpecCode = "PRD.SP002",
                    SpecName = "Rượu vang Đà Lạt 750ml",
                    ProductID = "SP002",
                    ProductName = "Rượu vang Đà Lạt 750ml",
                    VATRateCode = "VAT10",
                    VATRate = 10,
                    VATDesc = "10%",
                    UnitCode = "CHAI",
                    UnitName = "Chai",
                    UnitPrice = 185500,
                    Qty = 20,
                    ValInvoice = 3710000,
                    ValTax = 371000,
                    InvoiceDtlStatus = "ACTIVE",
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }
    }
}
