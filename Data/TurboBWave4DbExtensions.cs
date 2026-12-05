using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<RptInvoiceForDashboard> RptInvoiceForDashboards => Set<RptInvoiceForDashboard>();
    public DbSet<ContactInquiry> ContactInquiries => Set<ContactInquiry>();
    public DbSet<MstCustomerNNT> MstCustomerNNTs => Set<MstCustomerNNT>();
    public DbSet<MstCTE> MstCTEs => Set<MstCTE>();
    public DbSet<MstKDE> MstKDEs => Set<MstKDE>();
    public DbSet<CTEKDE> CTEKDEs => Set<CTEKDE>();
    public DbSet<EventEvent> EventEvents => Set<EventEvent>();
    public DbSet<EventEventSpec> EventEventSpecs => Set<EventEventSpec>();
    public DbSet<OrdOrderTempItem> OrdOrderTempItems => Set<OrdOrderTempItem>();

    private void OnModelCreatingTurboBWave4(ModelBuilder b)
    {
        b.Entity<RptInvoiceForDashboard>(e =>
        {
            e.ToTable("RptInvoiceForDashboards");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MST, x.ReportType }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ContactInquiry>(e =>
        {
            e.ToTable("ContactInquiries");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InquiryCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCustomerNNT>(e =>
        {
            e.ToTable("MstCustomerNNTs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MST, x.CustomerNNTCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstCTE>(e =>
        {
            e.ToTable("MstCTEs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.CTECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstKDE>(e =>
        {
            e.ToTable("MstKDEs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.KDECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<CTEKDE>(e =>
        {
            e.ToTable("CTEKDEs");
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
            e.HasIndex(x => new { x.OrgId, x.EventNo, x.CTECode, x.KDECode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderTempItem>(e =>
        {
            e.ToTable("OrdOrderTempItems");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderTempNo, x.PrintTempCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class TurboBWave4Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // 1. RptInvoiceForDashboards (phục vụ Home/About.cshtml)
        if (!await db.RptInvoiceForDashboards.AnyAsync())
        {
            db.RptInvoiceForDashboards.AddRange(
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceInvoiceDate", TotalAmontAfterVAT = 5670000, TotalQtyInvoice = 1 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceInvoiceMonth", TotalAmontAfterVAT = 28500000, TotalQtyInvoice = 5 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceInvoiceQuarter", TotalAmontAfterVAT = 84200000, TotalQtyInvoice = 14 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceInvoiceYear", TotalAmontAfterVAT = 312500000, TotalQtyInvoice = 52 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceCreateDate", TotalAmontAfterVAT = 0, TotalQtyInvoice = 2 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoicePending", TotalAmontAfterVAT = 0, TotalQtyInvoice = 1 },
                new RptInvoiceForDashboard { MST = "0106881234", ReportType = "InvoiceLicense", TotalQty = 10000, TotalQtyIssued = 5000, TotalQtyUsed = 52, QtyRemain = 9948 });
            await db.SaveChangesAsync();
        }

        // 2. ContactInquiries (phục vụ Home/Contact.cshtml)
        if (!await db.ContactInquiries.AnyAsync())
        {
            db.ContactInquiries.AddRange(
                new ContactInquiry
                {
                    InquiryCode = "CT20260001", FullName = "Nguyễn Văn Minh", Email = "ketoan@minhphat.vn",
                    Phone = "0912345678", MST = "0106881234", Subject = "Hỗ trợ tích hợp chữ ký số USB Token",
                    Message = "Đề nghị hướng dẫn cấu hình chứng thư số VNPT-CA cho ký hóa đơn 1VAT.",
                    Status = "RESOLVED", CreatedDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new ContactInquiry
                {
                    InquiryCode = "CT20260002", FullName = "Lê Minh Anh", Email = "mn@karofi.vn",
                    Phone = "0903456780", MST = "0312456789", Subject = "Tư vấn nâng cấp gói tem QR truy xuất",
                    Message = "Cần mở rộng thêm 100.000 mã tem QR bảo hành điện tử chi nhánh Miền Nam.",
                    Status = "NEW", CreatedDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 3. MstCustomerNNTs (phục vụ Invoice_Invoice/AddCustomerNNT.cshtml)
        if (!await db.MstCustomerNNTs.AnyAsync())
        {
            db.MstCustomerNNTs.AddRange(
                new MstCustomerNNT
                {
                    CustomerNNTCode = "KHNNT001", MST = "0106881234", NetworkID = "NET001",
                    CustomerNNTName = "Công ty TNHH Phân phối Minh Phát", CustomerNNTType = "TOCHUC",
                    CustomerMST = "0105556667", CustomerNNTAddress = "Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội",
                    ProvinceCode = "01", mp_ProvinceCode = "01", mp_ProvinceName = "Hà Nội",
                    DistrictCode = "005", md_DistrictCode = "005", md_DistrictName = "Cầu Giấy",
                    CustomerNNTEmail = "ketoan@minhphat.vn", ContactName = "Nguyễn Văn Minh",
                    ContactEmail = "ketoan@minhphat.vn", ContactPhone = "0912345678",
                    CustomerNNTPhone = "02437654321", AccNo = "0491000123456", BankName = "Vietcombank Thăng Long",
                    GovIDType = "GPKD", GovID = "0105556667", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstCustomerNNT
                {
                    CustomerNNTCode = "KHNNT002", MST = "0106881234", NetworkID = "NET001",
                    CustomerNNTName = "Đại lý Vật tư Nông nghiệp Hòa Bình", CustomerNNTType = "TOCHUC",
                    CustomerMST = "5400456789", CustomerNNTAddress = "Số 45 Cù Chính Lan, TP Hòa Bình",
                    ProvinceCode = "17", mp_ProvinceCode = "17", mp_ProvinceName = "Hòa Bình",
                    DistrictCode = "148", md_DistrictCode = "148", md_DistrictName = "TP Hòa Bình",
                    CustomerNNTEmail = "hoabinhagro@gmail.com", ContactName = "Lê Đức Hòa",
                    ContactEmail = "hoabinhagro@gmail.com", ContactPhone = "0988776655",
                    CustomerNNTPhone = "02183851122", AccNo = "3000205123456", BankName = "Agribank Hòa Bình",
                    GovIDType = "CCCD", GovID = "017082001234", FlagActive = "1",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 4. Hóa đơn mẫu 1VAT (phục vụ Invoice_Invoice/1VAT.cshtml)
        if (!await db.InvoiceInvoices.AnyAsync(i => i.InvoiceCode == "INV1VAT202601"))
        {
            db.InvoiceInvoices.Add(new InvoiceInvoice
            {
                InvoiceCode = "INV1VAT202601",
                MST = "0106881234",
                NetworkID = "NET001",
                FormNo = "1",
                Sign = "C26T1V",
                SourceInvoiceCode = "INVOICEROOT",
                PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodName = "Tiền mặt / Chuyển khoản",
                InvoiceDateUTC = DateTime.Today.ToString("yyyy-MM-dd"),
                CustomerNNTCode = "KHNNT001",
                CustomerNNTName = "Công ty TNHH Phân phối Minh Phát",
                CustomerNNTAddress = "Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội",
                CustomerNNTPhone = "02437654321",
                CustomerNNTEmail = "ketoan@minhphat.vn",
                CustomerNNTBuyerName = "Nguyễn Văn Minh",
                CustomerMST = "0105556667",
                TInvoiceCode = "TPL.1VAT.001",
                InvoiceNo = "0000101",
                iti_InvoiceTGroupCode = "TGP.01GTKT",
                iti_InvoiceType = "01GTKT",
                itg_InvoiceTGroupCode = "TGP.01GTKT",
                itg_Spec_Prd_Type = "SPEC",
                itg_VATType = "1VAT",
                ValGoodsVAT10 = 5890000,
                ValVAT10 = 589000,
                TotalValInvoice = 5890000,
                TotalValVAT = 589000,
                TotalValPmt = 6479000,
                CurrencyCode = "VND",
                CurrencyRate = 1,
                NNTFullName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                NNTFullAdress = "Thị trấn Lâm Thao, Huyện Lâm Thao, Phú Thọ",
                NNTPhone = "02103825139",
                InvoiceStatus = "ISSUED",
                FlagChange = "1",
                FlagConfirm = "1",
                FlagCheckCustomer = "1",
                Remark = "Hóa đơn GTGT 1 thuế suất (10%) mẫu 1VAT",
                CreateDTimeUTC = nowUtc,
                CreateBy = "seed",
                LUDTimeUTC = nowUtc,
                LUBy = "seed",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            db.InvoiceInvoiceDtls.Add(new InvoiceInvoiceDtl
            {
                InvoiceCode = "INV1VAT202601",
                Idx = 1,
                NetworkID = "NET001",
                SpecCode = "PRD.SP003",
                SpecName = "Máy lọc nước Karofi",
                ProductID = "SP003",
                ProductName = "Máy lọc nước Karofi",
                VATRateCode = "VAT10",
                VATRate = 10,
                VATDesc = "10%",
                UnitCode = "CAI",
                UnitName = "Cái",
                UnitPrice = 5890000,
                Qty = 1,
                ValInvoice = 5890000,
                ValTax = 589000,
                InvoiceDtlStatus = "ACTIVE",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // 5. Tài khoản chờ kích hoạt phục vụ Register/ActiveAccount.cshtml & MstNNT chờ kích hoạt cho Register/Active.cshtml
        if (!await db.SysUsers.AnyAsync(u => u.UUID == "USR-PENDING-W4"))
        {
            db.SysUsers.Add(new SysUser
            {
                UserCode = "pending.w4@inbrand.vn",
                NetworkID = "NET001",
                UserName = "Tài khoản chờ kích hoạt Wave 4",
                UserPassword = TurboBWave3Seeder.HashPassword("123456"),
                PhoneNo = "0909888777",
                EMail = "pending.w4@inbrand.vn",
                MST = "0109998887",
                OrganCode = "ORG001",
                OrgID = "ORG001",
                UUID = "USR-PENDING-W4",
                FlagActive = "0",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
        if (!await db.MstNNTs.AnyAsync(n => n.MST == "0109998887"))
        {
            db.MstNNTs.Add(new MstNNT
            {
                MST = "0109998887",
                OrgID = "ORG_W4_PENDING",
                NetworkID = "NET001",
                NNTFullName = "Công ty TNHH Nông Sản Sạch Tây Bắc",
                NNTAddress = "Số 12 Trường Chinh, TP Sơn La",
                PresentBy = "Trần Văn Hùng",
                ContactName = "Trần Văn Hùng",
                ContactEmail = "hung.tv@taybacagro.vn",
                ContactPhone = "0909888777",
                GovTaxID = "1400",
                mgt_GovTaxID = "1400",
                mgt_GovTaxName = "Cục Thuế tỉnh Sơn La",
                RegisterStatus = "PENDING",
                TCTStatus = "PENDING",
                FlagActive = "0",
                FlagKKTDT = "1",
                QtyLicense = 2000,
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // 6. MstCTEs, MstKDEs, CTEKDEs (phục vụ Mst_CTE/BindDataMst_CTE & Event_Event/BindDataCTE_KDE)
        if (!await db.MstCTEs.AnyAsync())
        {
            db.MstCTEs.AddRange(
                new MstCTE
                {
                    CTECode = "CTE.SX.DONGGOI", NetworkID = "NET001",
                    CTEDesc = "Sự kiện sản xuất & đóng gói lô hàng dán tem QR",
                    TplNWType = "ETEM_V2", TplVECode = "TPL.EVENT.SX",
                    APIsLink = "/api/v1/turbo-b/w4/events", FlagActive = "1",
                    mtve_TplVEDetail = "Hiển thị ngày sản xuất, số lô, nhân viên KCS và định lượng",
                    LogLUDTime = nowUtc, LogLUBy = "seed"
                },
                new MstCTE
                {
                    CTECode = "CTE.VC.XUATKHO", NetworkID = "NET001",
                    CTEDesc = "Sự kiện vận chuyển & xuất kho giao đại lý",
                    TplNWType = "ETEM_V2", TplVECode = "TPL.EVENT.VC",
                    APIsLink = "/api/v1/turbo-b/w4/events", FlagActive = "1",
                    mtve_TplVEDetail = "Hiển thị phương tiện vận chuyển, kho xuất, đại lý nhận",
                    LogLUDTime = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstKDEs.AnyAsync())
        {
            db.MstKDEs.AddRange(
                new MstKDE { KDECode = "KDE.LOTNO", NetworkID = "NET001", KDEDesc = "Số lô sản xuất", DataType = "TEXT", TplNWType = "ETEM_V2", FlagList = "0", FlagQuery = "1", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstKDE { KDECode = "KDE.MFGDATE", NetworkID = "NET001", KDEDesc = "Ngày sản xuất", DataType = "DATE", TplNWType = "ETEM_V2", FlagList = "0", FlagQuery = "1", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstKDE { KDECode = "KDE.QTY", NetworkID = "NET001", KDEDesc = "Số lượng đóng gói", DataType = "NUMBER", TplNWType = "ETEM_V2", FlagList = "0", FlagQuery = "0", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstKDE { KDECode = "KDE.SHIFT", NetworkID = "NET001", KDEDesc = "Ca sản xuất", DataType = "SELECTLIST", RefNoList = "CA1;CA2;CA3", TplNWType = "ETEM_V2", FlagList = "0", FlagQuery = "0", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstKDE { KDECode = "KDE.NOTE", NetworkID = "NET001", KDEDesc = "Ghi chú kiểm tra KCS", DataType = "TEXT", TplNWType = "ETEM_V2", FlagList = "1", FlagQuery = "0", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new MstKDE { KDECode = "KDE.VEHICLE", NetworkID = "NET001", KDEDesc = "Biển số xe vận chuyển", DataType = "TEXT", TplNWType = "ETEM_V2", FlagList = "0", FlagQuery = "1", FlagActive = "1", LogLUDTime = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.CTEKDEs.AnyAsync())
        {
            db.CTEKDEs.AddRange(
                new CTEKDE { CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.LOTNO", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "1", KDEDesc = "Số lô sản xuất", mkde_DataType = "TEXT", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.MFGDATE", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "0", KDEDesc = "Ngày sản xuất", mkde_DataType = "DATE", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.QTY", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "0", KDEDesc = "Số lượng đóng gói", mkde_DataType = "NUMBER", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.SHIFT", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "0", KDEDesc = "Ca sản xuất", mkde_DataType = "SELECTLIST", mkde_RefNoList = "CA1;CA2;CA3", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.NOTE", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "0", KDEDesc = "Ghi chú kiểm tra KCS", mkde_DataType = "TEXT", mkde_FlagList = "1", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.VC.XUATKHO", KDECode = "KDE.VEHICLE", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "1", KDEDesc = "Biển số xe vận chuyển", mkde_DataType = "TEXT", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new CTEKDE { CTECode = "CTE.VC.XUATKHO", KDECode = "KDE.LOTNO", NetworkID = "NET001", TplNWType = "ETEM_V2", FlagOSOrgView = "1", FlagKey = "0", KDEDesc = "Số lô sản xuất", mkde_DataType = "TEXT", mkde_FlagList = "0", LogLUDTime = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 7. EventEvents & EventEventSpecs (phục vụ Event_Event/BindDataEvent_Event & BindDataCTE_KDE)
        if (!await db.EventEvents.AnyAsync())
        {
            db.EventEvents.AddRange(
                new EventEvent
                {
                    EventNo = "EVT20260001", NetworkID = "NET001", OrgID = "ORG001",
                    CTECode = "CTE.SX.DONGGOI", CTEDesc = "Sự kiện sản xuất & đóng gói lô hàng dán tem QR",
                    TplVECode = "TPL.EVENT.SX", GLNOrgCode = "8936012340000",
                    GLNOrgName = "Nhà máy Supe Lâm Thao - Phân xưởng 1", GPSLat = "21.3210", GPSLong = "105.2915",
                    OrgName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao", NetworkName = "Mạng lưới Tem Chống Giả Supe Lâm Thao",
                    EventStatus = "ACTIVE", Remark = "Đóng gói 500 bao NPK 20kg lô L2026-001",
                    BlockChainKeyEventIdInit = "BC-EVT-0001", BlockChainKeyEventIdCurr = "BC-EVT-0001",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new EventEvent
                {
                    EventNo = "EVT20260002", NetworkID = "NET001", OrgID = "ORG001",
                    CTECode = "CTE.VC.XUATKHO", CTEDesc = "Sự kiện vận chuyển & xuất kho giao đại lý",
                    TplVECode = "TPL.EVENT.VC", GLNOrgCode = "8936012340001",
                    GLNOrgName = "Kho phân phối Minh Phát Hà Nội", GPSLat = "21.0285", GPSLong = "105.8542",
                    OrgName = "Công ty TNHH Phân phối Minh Phát", NetworkName = "Mạng lưới Tem Chống Giả Supe Lâm Thao",
                    EventStatus = "ACTIVE", Remark = "Xuất xe 29C-556.78 giao lô L2026-001",
                    BlockChainKeyEventIdInit = "BC-EVT-0001", BlockChainKeyEventIdCurr = "BC-EVT-0002",
                    CreateDTimeUTC = nowUtc, CreateBy = "seed", LUDTimeUTC = nowUtc, LUBy = "seed",
                    LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.EventEventSpecs.AnyAsync())
        {
            db.EventEventSpecs.AddRange(
                new EventEventSpec { EventNo = "EVT20260001", CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.LOTNO", NetworkID = "NET001", KDEValue = "L2026-001", KDEDesc = "Số lô sản xuất", mkde_DataType = "TEXT", mkde_FlagList = "0", ctekde_FlagKey = "1", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260001", CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.MFGDATE", NetworkID = "NET001", KDEValue = "2026-03-01", KDEDesc = "Ngày sản xuất", mkde_DataType = "DATE", mkde_FlagList = "0", ctekde_FlagKey = "0", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260001", CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.QTY", NetworkID = "NET001", KDEValue = "500", KDEDesc = "Số lượng đóng gói", mkde_DataType = "NUMBER", mkde_FlagList = "0", ctekde_FlagKey = "0", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260001", CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.SHIFT", NetworkID = "NET001", KDEValue = "CA1", KDEDesc = "Ca sản xuất", mkde_DataType = "SELECTLIST", mkde_RefNoList = "CA1;CA2;CA3", mkde_FlagList = "0", ctekde_FlagKey = "0", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260001", CTECode = "CTE.SX.DONGGOI", KDECode = "KDE.NOTE", NetworkID = "NET001", KDEValue = "Đạt chuẩn KCS bao 20kg, đã dán tem PIN", KDEDesc = "Ghi chú kiểm tra KCS", mkde_DataType = "TEXT", mkde_FlagList = "1", ctekde_FlagKey = "0", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260002", CTECode = "CTE.VC.XUATKHO", KDECode = "KDE.VEHICLE", NetworkID = "NET001", KDEValue = "29C-556.78", KDEDesc = "Biển số xe vận chuyển", mkde_DataType = "TEXT", mkde_FlagList = "0", ctekde_FlagKey = "1", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new EventEventSpec { EventNo = "EVT20260002", CTECode = "CTE.VC.XUATKHO", KDECode = "KDE.LOTNO", NetworkID = "NET001", KDEValue = "L2026-001", KDEDesc = "Số lô sản xuất", mkde_DataType = "TEXT", mkde_FlagList = "0", ctekde_FlagKey = "0", FlagOSOrgView = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 8. OrdOrderTempItems (phục vụ Ord_OrderTemp/BindData_SearchTemp.cshtml)
        if (!await db.OrdOrderTempItems.AnyAsync())
        {
            db.OrdOrderTempItems.Add(new OrdOrderTempItem
            {
                OrderTempNo = "OT20260001",
                PrintTempCode = "TMP.QR40X30.001",
                PrintTempCodeUser = "TMP-NPK-40X30",
                PrintTempName = "Mẫu tem QR chống giả NPK 40x30mm",
                LQRefNo = "SP001",
                LQRefNoSys = "PRD.SP001",
                LQOrgID = "ORG001",
                t_mpf_UPSell = 450,
                QtyInit = 5000,
                QtyOrd = 5000,
                QtyAppr = 5000,
                UPAppr = 450,
                UPDc = 0,
                UPActual = 450,
                TPAppr = 2250000,
                Remark = "Đặt in tem cuộn NPK vụ Đông Xuân",
                Status = "CONFIRMED",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
    }
}
