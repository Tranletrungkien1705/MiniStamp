using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<SysObject> SysObjects => Set<SysObject>();
    public DbSet<SysGroup> SysGroups => Set<SysGroup>();
    public DbSet<SysUserInGroup> SysUserInGroups => Set<SysUserInGroup>();
    public DbSet<SysAccess> SysAccesses => Set<SysAccess>();
    public DbSet<SysObjectFunction> SysObjectFunctions => Set<SysObjectFunction>();
    public DbSet<InvoiceInvoiceInput> InvoiceInvoiceInputs => Set<InvoiceInvoiceInput>();
    public DbSet<InvoiceInvoiceInputDtl> InvoiceInvoiceInputDtls => Set<InvoiceInvoiceInputDtl>();
    public DbSet<InvoiceCustomField> InvoiceCustomFields => Set<InvoiceCustomField>();
    public DbSet<InvoiceDtlCustomField> InvoiceDtlCustomFields => Set<InvoiceDtlCustomField>();
    public DbSet<MstDealer> MstDealers => Set<MstDealer>();
    public DbSet<PasswordResetLog> PasswordResetLogs => Set<PasswordResetLog>();
    public DbSet<GeneratedQrCode> GeneratedQrCodes => Set<GeneratedQrCode>();

    private void OnModelCreatingTurboBWave5(ModelBuilder b)
    {
        b.Entity<SysObject>(e =>
        {
            e.ToTable("SysObjects");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ObjectCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysGroup>(e =>
        {
            e.ToTable("SysGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysUserInGroup>(e =>
        {
            e.ToTable("SysUserInGroups");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.UserCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysAccess>(e =>
        {
            e.ToTable("SysAccesses");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.GroupCode, x.ObjectCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<SysObjectFunction>(e =>
        {
            e.ToTable("SysObjectFunctions");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.MenuCode, x.FuncCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceInvoiceInput>(e =>
        {
            e.ToTable("InvoiceInvoiceInputs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceInvoiceInputDtl>(e =>
        {
            e.ToTable("InvoiceInvoiceInputDtls");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCode, x.Idx });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceCustomField>(e =>
        {
            e.ToTable("InvoiceCustomFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceCustomFieldCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvoiceDtlCustomField>(e =>
        {
            e.ToTable("InvoiceDtlCustomFields");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.InvoiceDtlCustomFieldCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstDealer>(e =>
        {
            e.ToTable("MstDealers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.DLCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PasswordResetLog>(e =>
        {
            e.ToTable("PasswordResetLogs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.ResetCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<GeneratedQrCode>(e =>
        {
            e.ToTable("GeneratedQrCodes");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.QrContent });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Migration idempotent cho Turbo-B Wave 5 (hỗ trợ cả SQLite &amp; Postgres khi DB cũ đã tồn tại).
/// </summary>
public static class TurboBWave5Migration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        if (db.Database.IsSqlite())
        {
            var statements = new[]
            {
                "ALTER TABLE \"MstNNTs\" ADD COLUMN \"ShortName\" TEXT;"
            };
            foreach (var sql in statements)
            {
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W5 DDL: " + ex.Message); }
            }
        }
        else if (db.Database.IsNpgsql())
        {
            var statements = new[]
            {
                "ALTER TABLE ministamp.\"MstNNTs\" ADD COLUMN IF NOT EXISTS \"ShortName\" text;"
            };
            foreach (var sql in statements)
            {
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("W5 DDL: " + ex.Message); }
            }
        }
    }
}

public static class TurboBWave5Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // Bổ sung ShortName cho MstNNTs mẫu nếu còn trống
        var nntsWithoutShort = await db.MstNNTs.Where(n => n.ShortName == null || n.ShortName == "").ToListAsync();
        foreach (var n in nntsWithoutShort)
        {
            n.ShortName = n.MST == "0106881234" ? "LAMTHAO"
                : n.MST == "0312456789" ? "KAROFI"
                : $"NNT-{n.MST}";
        }
        if (nntsWithoutShort.Count > 0) await db.SaveChangesAsync();

        // 1. MstDealers (phục vụ Mst_NNT/ListNNT.cshtml)
        if (!await db.MstDealers.AnyAsync())
        {
            db.MstDealers.AddRange(
                new MstDealer
                {
                    DLCode = "DL-VN-01", NetworkID = "NET001", DLName = "Công ty CP Giải pháp Doanh nghiệp VN",
                    DLType = "DIRECT", DLAddress = "Tầng 19, 27 Huỳnh Thúc Kháng, Đống Đa, Hà Nội",
                    DLPresentBy = "Nguyễn Văn Tùng", DLEmail = "sales@vinacore.vn", DLPhoneNo = "02437761188",
                    ProvinceCode = "01", mp_ProvinceCode = "01", mp_ProvinceName = "Hà Nội",
                    FlagActive = "1", count_MST = 2, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new MstDealer
                {
                    DLCode = "DL_HCM_01", DLCodeParent = "DL-VN-01", NetworkID = "NET001",
                    DLName = "Đại lý Phân phối Giải pháp Miền Nam", DLType = "AGENT",
                    DLAddress = "Số 120 Nguyễn Đình Chiểu, Quận 1, TP HCM",
                    DLPresentBy = "Trần Minh Quân", DLEmail = "hcm@vinacore.vn", DLPhoneNo = "02838221199",
                    ProvinceCode = "79", mp_ProvinceCode = "79", mp_ProvinceName = "TP Hồ Chí Minh",
                    FlagActive = "1", count_MST = 1, LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 2. SysObjects (MENU, BUTTON, FUNC — phục vụ Sys_Access/GetFunction & Sys_Group/GetSysObject)
        if (!await db.SysObjects.AnyAsync())
        {
            db.SysObjects.AddRange(
                new SysObject { ObjectCode = "MNU_INVOICE_MNG", ObjectName = "Quản lý hóa đơn điện tử", ServiceCode = "GENENGINE", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "MNU_INVOICE_IN", ObjectName = "Quản lý hóa đơn đầu vào", ServiceCode = "GENENGINE", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "MNU_TEMPGROUP", ObjectName = "Loại mẫu hóa đơn & ReportBro", ServiceCode = "GENENGINE", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "MNU_SYS_GROUP", ObjectName = "Quản lý nhóm người dùng & Phân quyền", ServiceCode = "GENENGINE", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "MNU_MST_NNT", ObjectName = "Danh sách khách hàng NNT", ServiceCode = "GENENGINE", ObjectType = "MENU", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "BTN_HOADON_TAO", ObjectName = "Nút tạo hóa đơn mới", ServiceCode = "GENENGINE", ObjectType = "BUTTON", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "BTN_HOADON_PHATHANH", ObjectName = "Nút phát hành hóa đơn", ServiceCode = "GENENGINE", ObjectType = "BUTTON", FlagExecModal = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "BTN_NHOM_ND_GAN_ND_CAP_NHAT", ObjectName = "Nút gán người dùng vào nhóm", ServiceCode = "GENENGINE", ObjectType = "BUTTON", FlagExecModal = "1", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_INVOICE_SEARCH", ObjectName = "API tra cứu & lọc danh sách hóa đơn", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_INVOICE_CREATE", ObjectName = "API lưu & phát hành hóa đơn", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_INVOICEIN_READ", ObjectName = "API đọc hóa đơn đầu vào", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_TEMPGROUP_IMPORT", ObjectName = "API import mẫu ReportBro JSON", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_SYS_GROUP_ASSIGN", ObjectName = "API lưu phân quyền nhóm người dùng", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObject { ObjectCode = "FUNC_MST_NNT_LIST", ObjectName = "API tra cứu danh sách NNT quản trị", ServiceCode = "GENENGINE", ObjectType = "FUNC", FlagExecModal = "0", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 3. SysGroups
        if (!await db.SysGroups.AnyAsync())
        {
            db.SysGroups.AddRange(
                new SysGroup { GroupCode = "GRP_ADMIN", GroupName = "Nhóm Quản trị hệ thống", FlagActive = "1", MST = "0106881234", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysGroup { GroupCode = "GRP_KETOAN", GroupName = "Nhóm Kế toán hóa đơn", FlagActive = "1", MST = "0106881234", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 4. SysObjectFunctions (Menu -> Func mapping)
        if (!await db.SysObjectFunctions.AnyAsync())
        {
            db.SysObjectFunctions.AddRange(
                new SysObjectFunction { MenuCode = "MNU_INVOICE_MNG", FuncCode = "FUNC_INVOICE_SEARCH", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObjectFunction { MenuCode = "MNU_INVOICE_MNG", FuncCode = "FUNC_INVOICE_CREATE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObjectFunction { MenuCode = "MNU_INVOICE_IN", FuncCode = "FUNC_INVOICEIN_READ", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObjectFunction { MenuCode = "MNU_TEMPGROUP", FuncCode = "FUNC_TEMPGROUP_IMPORT", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObjectFunction { MenuCode = "MNU_SYS_GROUP", FuncCode = "FUNC_SYS_GROUP_ASSIGN", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysObjectFunction { MenuCode = "MNU_MST_NNT", FuncCode = "FUNC_MST_NNT_LIST", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 5. SysAccesses (union MENU + BUTTON + FUNC cho GRP_ADMIN & GRP_KETOAN)
        if (!await db.SysAccesses.AnyAsync())
        {
            var objects = await db.SysObjects.AsNoTracking().ToDictionaryAsync(x => x.ObjectCode);
            void AddAccess(string grp, string objCode)
            {
                if (!objects.TryGetValue(objCode, out var o)) return;
                db.SysAccesses.Add(new SysAccess
                {
                    GroupCode = grp,
                    ObjectCode = o.ObjectCode,
                    so_ObjectCode = o.ObjectCode,
                    so_ObjectName = o.ObjectName,
                    so_ServiceCode = o.ServiceCode,
                    so_ObjectType = o.ObjectType,
                    so_FlagExecModal = o.FlagExecModal,
                    so_FlagActive = o.FlagActive,
                    LogLUDTimeUTC = nowUtc,
                    LogLUBy = "seed"
                });
            }
            foreach (var code in new[] { "MNU_INVOICE_MNG", "MNU_INVOICE_IN", "MNU_TEMPGROUP", "MNU_SYS_GROUP", "MNU_MST_NNT", "BTN_HOADON_TAO", "BTN_HOADON_PHATHANH", "BTN_NHOM_ND_GAN_ND_CAP_NHAT", "FUNC_INVOICE_SEARCH", "FUNC_INVOICE_CREATE", "FUNC_INVOICEIN_READ", "FUNC_TEMPGROUP_IMPORT", "FUNC_SYS_GROUP_ASSIGN", "FUNC_MST_NNT_LIST" })
                AddAccess("GRP_ADMIN", code);
            foreach (var code in new[] { "MNU_INVOICE_MNG", "MNU_INVOICE_IN", "BTN_HOADON_TAO", "FUNC_INVOICE_SEARCH", "FUNC_INVOICE_CREATE", "FUNC_INVOICEIN_READ" })
                AddAccess("GRP_KETOAN", code);
            await db.SaveChangesAsync();
        }

        // 6. SysUserInGroups
        if (!await db.SysUserInGroups.AnyAsync())
        {
            db.SysUserInGroups.AddRange(
                new SysUserInGroup { GroupCode = "GRP_ADMIN", UserCode = "admin@lamthao.vn", MST = "0106881234", su_UserCode = "admin@lamthao.vn", su_UserName = "Quản trị Lâm Thao", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new SysUserInGroup { GroupCode = "GRP_KETOAN", UserCode = "mn@karofi.vn", MST = "0312456789", su_UserCode = "mn@karofi.vn", su_UserName = "Lê Minh Anh", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 7. InvoiceCustomFields & InvoiceDtlCustomFields (phục vụ InvoiceTempGroup/Import.cshtml)
        if (!await db.InvoiceCustomFields.AnyAsync())
        {
            db.InvoiceCustomFields.AddRange(
                new InvoiceCustomField { InvoiceCustomFieldCode = "InvoiceCF1", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Số hợp đồng kinh tế", DBPhysicalType = "NVARCHAR", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceCustomField { InvoiceCustomFieldCode = "InvoiceCF2", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Số đơn đặt hàng (PO)", DBPhysicalType = "NVARCHAR", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceCustomField { InvoiceCustomFieldCode = "InvoiceCF3", OrgID = "ORG001", NetworkID = "NET001", InvoiceCustomFieldName = "Kho xuất hàng", DBPhysicalType = "NVARCHAR", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }
        if (!await db.InvoiceDtlCustomFields.AnyAsync())
        {
            db.InvoiceDtlCustomFields.AddRange(
                new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "InvoiceDCF1", OrgID = "ORG001", NetworkID = "NET001", InvoiceDtlCustomFieldName = "Số lô sản xuất (LotNo)", DBPhysicalType = "NVARCHAR", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvoiceDtlCustomField { InvoiceDtlCustomFieldCode = "InvoiceDCF2", OrgID = "ORG001", NetworkID = "NET001", InvoiceDtlCustomFieldName = "Hạn sử dụng", DBPhysicalType = "NVARCHAR", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        // 8. InvoiceInvoiceInputs & InvoiceInvoiceInputDtls (phục vụ Invoice_Invoice/InvoiceOut.cshtml)
        if (!await db.InvoiceInvoiceInputs.AnyAsync())
        {
            var inv1 = new InvoiceInvoiceInput
            {
                InvoiceCode = "INVIN20260001",
                MST = "0106717566",
                NetworkID = "NET001",
                FormNo = "01GTKT0/001",
                Sign = "ID/26E",
                SourceInvoiceCode = "INVOICEIN",
                PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodName = "Tiền mặt / Chuyển khoản",
                InvoiceDateUTC = DateTime.Today.AddDays(-3).ToString("yyyy-MM-dd"),
                CustomerNNTCode = "KH001",
                CustomerNNTName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                CustomerNNTAddress = "Số 27 Huỳnh Thúc Kháng, Đống Đa, Hà Nội",
                CustomerNNTBuyerName = "Nguyễn Văn Minh",
                CustomerMST = "0106881234",
                TInvoiceCode = "TPL.INPUT.01",
                InvoiceNo = "0000158",
                NNTFullName = "Công ty Cổ phần Giải pháp Số Doanh nghiệp",
                NNTFullAdress = "Phòng 1904, 27 Huỳnh Thúc Kháng, Hà Nội",
                NNTPhone = "02437761188",
                NNTEmail = "ketoan@vinacore.vn",
                ValGoodsVAT10 = 12000000,
                ValVAT10 = 1200000,
                TotalValInvoice = 12000000,
                TotalValVAT = 1200000,
                TotalValPmt = 13200000,
                CurrencyCode = "VND",
                CurrencyRate = 1,
                InvoiceStatus = "ISSUED",
                InvoicePDFFilePath = "/files/invoices/in/INVIN20260001.pdf",
                Remark = "Hóa đơn đầu vào dịch vụ bản quyền phần mềm InBrand",
                CreateDTimeUTC = nowUtc,
                CreateBy = "seed",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            };
            var inv2 = new InvoiceInvoiceInput
            {
                InvoiceCode = "INVIN20260002",
                MST = "0105556667",
                NetworkID = "NET001",
                FormNo = "01GTKT0/002",
                Sign = "MP/26E",
                SourceInvoiceCode = "INVOICEIN",
                PaymentMethodCode = "CK",
                mpm_PaymentMethodCode = "CK",
                mpm_PaymentMethodName = "Chuyển khoản",
                InvoiceDateUTC = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"),
                CustomerNNTCode = "KH002",
                CustomerNNTName = "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
                CustomerNNTAddress = "Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội",
                CustomerNNTBuyerName = "Phạm Thị Lan",
                CustomerMST = "0106881234",
                TInvoiceCode = "TPL.INPUT.02",
                InvoiceNo = "0000204",
                NNTFullName = "Công ty TNHH Phân phối Minh Phát",
                NNTFullAdress = "Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội",
                NNTPhone = "02437654321",
                NNTEmail = "ketoan@minhphat.vn",
                ValGoodsVAT5 = 4000000,
                ValVAT5 = 200000,
                TotalValInvoice = 4000000,
                TotalValVAT = 200000,
                TotalValPmt = 4200000,
                CurrencyCode = "VND",
                CurrencyRate = 1,
                InvoiceStatus = "APPROVED",
                InvoicePDFFilePath = "/files/invoices/in/INVIN20260002.pdf",
                Remark = "Hóa đơn đầu vào vật tư bao bì tem cuộn",
                CreateDTimeUTC = nowUtc,
                CreateBy = "seed",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            };
            db.InvoiceInvoiceInputs.AddRange(inv1, inv2);
            db.InvoiceInvoiceInputDtls.AddRange(
                new InvoiceInvoiceInputDtl
                {
                    InvoiceCode = "INVIN20260001", Idx = 1, NetworkID = "NET001",
                    SpecCode = "SVC.INBRAND.ENT", SpecName = "Gói bản quyền phần mềm InBrand Enterprise",
                    ProductID = "SVC01", ProductName = "Gói bản quyền phần mềm InBrand Enterprise",
                    VATRateCode = "VAT10", VATRate = 10, UnitCode = "GOI", UnitName = "Gói",
                    UnitPrice = 12000000, Qty = 1, ValInvoice = 12000000, ValTax = 1200000,
                    InvoiceDtlStatus = "ACTIVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                },
                new InvoiceInvoiceInputDtl
                {
                    InvoiceCode = "INVIN20260002", Idx = 1, NetworkID = "NET001",
                    SpecCode = "VT.BAOBI.01", SpecName = "Cuộn decal tem vỡ QR 40x30mm",
                    ProductID = "VT01", ProductName = "Cuộn decal tem vỡ QR 40x30mm",
                    VATRateCode = "VAT5", VATRate = 5, UnitCode = "CUON", UnitName = "Cuộn",
                    UnitPrice = 400000, Qty = 10, ValInvoice = 4000000, ValTax = 200000,
                    InvoiceDtlStatus = "ACTIVE", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
                });
            await db.SaveChangesAsync();
        }

        // 9. GeneratedQrCodes (phục vụ Register/GenerateQRCode.cshtml)
        const string sampleContent = "https://minitrace-pfb4.onrender.com/trace?code=INV1VAT202601";
        // Tên miền cũ không còn máy chủ nên người khác đăng ký được: chỉ đổi dòng còn đúng giá trị đã nạp.
        foreach (var old in await db.GeneratedQrCodes.IgnoreQueryFilters().Where(x => x.QrContent == "https://minitrace.onrender.com/trace?code=INV1VAT202601").ToListAsync())
        {
            old.QrContent = sampleContent;
            old.QrCodeBase64 = QrService.DataUri(sampleContent, 5);
        }
        if (!await db.GeneratedQrCodes.AnyAsync())
        {
            db.GeneratedQrCodes.Add(new GeneratedQrCode
            {
                QrContent = sampleContent,
                QrCodeBase64 = QrService.DataUri(sampleContent, 5),
                RefType = "INVOICE",
                RefCode = "INV1VAT202601",
                CreatedDTimeUTC = nowUtc,
                CreatedBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // 10. PasswordResetLogs (phục vụ Account/Forget.cshtml & Register/ForgetPassword.cshtml)
        if (!await db.PasswordResetLogs.AnyAsync())
        {
            db.PasswordResetLogs.Add(new PasswordResetLog
            {
                ResetCode = "RST-SEED-202601",
                Email = "admin@lamthao.vn",
                MST = "0106881234",
                UserCode = "admin@lamthao.vn",
                SourceScreen = "Account/Forget",
                Status = "PENDING",
                CreatedDTimeUTC = nowUtc,
                ExpiresDTimeUTC = DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-dd HH:mm:ss"),
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
    }
}
