using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave3Tests
{
    private static (AppDbContext db, ITurboBWave3Service w3, IInBrandBizService core, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var core = new InBrandBizService(db);
        return (db, new TurboBWave3Service(db, core), core, conn);
    }

    // ── 1. Mst_LoyaltyProgram/ShowPopupSearchProduct + Mst_ProductGroup ──────
    [Fact]
    public async Task LoyaltySearchProduct_And_ProductGroup_CrudPartialPut()
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w3.CreateProductGroupAsync(new MstProductGroup { ProductGrpCode = "", ProductGrpName = "Nhóm A" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_ProductGroup_Create_InvalidProductGrpCode", bad.ErrorCode);

            var grp = await w3.CreateProductGroupAsync(new MstProductGroup
            {
                ProductGrpCode = "GRP.TEST", ProductGrpName = "Nhóm thử nghiệm", ProductGrpDesc = "Mô tả gốc", FlagActive = "1"
            });
            Assert.True(grp.Ok);

            // Partial PUT keeps ProductGrpDesc and FlagActive
            var upd = await w3.UpdateProductGroupAsync(grp.Data!.Id, new ProductGroupPatch { ProductGrpName = "Nhóm đã sửa" });
            Assert.True(upd.Ok);
            Assert.Equal("Mô tả gốc", upd.Data!.ProductGrpDesc);
            Assert.Equal("1", upd.Data.FlagActive);

            db.Products.AddRange(
                new Product { Code = "SP101", ProductCode = "PRD.SP101", ProductCodeUser = "SP101", Name = "Sản phẩm A", ProductName = "Sản phẩm A", ProductGrpCode = "GRP.TEST", FlagActive = "1" },
                new Product { Code = "SP102", ProductCode = "PRD.SP102", ProductCodeUser = "SP102", Name = "Sản phẩm B", ProductName = "Sản phẩm B", ProductGrpCode = "GRP.OTHER", FlagActive = "1" });
            await db.SaveChangesAsync();

            var found = await w3.SearchLoyaltyProductsAsync("GRP.TEST", "SP101");
            Assert.Single(found);
            Assert.Equal("SP101", found[0].Code);
            Assert.True((await w3.DeleteProductGroupAsync(grp.Data.Id)).Ok);
        }
    }

    // ── 2. RptSvND_StorePoint/ShowpopupStorePoint ────────────────────────────
    [Fact]
    public async Task StorePoint_CreateDetail_AggregatesMasterPoints()
    {
        var (_, w3, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w3.CreateStorePointDetailAsync(new RptSvNDStorePointDtl { PhoneNumber = "", ProductID = "QR1" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.RptSvND_StorePoint_Add", bad.ErrorCode);

            var r1 = await w3.CreateStorePointDetailAsync(new RptSvNDStorePointDtl { PhoneNumber = "0909111222", ProgramNoSys = "LP.SYS.1", ProductID = "QR01", ValPoint = 25 });
            Assert.True(r1.Ok);
            var r2 = await w3.CreateStorePointDetailAsync(new RptSvNDStorePointDtl { PhoneNumber = "0909111222", ProgramNoSys = "LP.SYS.1", ProductID = "QR02", ValPoint = 15 });
            Assert.True(r2.Ok);

            var (masters, dtls) = await w3.GetStorePointsAsync("0909111222", null);
            Assert.Single(masters);
            Assert.Equal(40m, masters[0].TotalValPoint);
            Assert.Equal(2, dtls.Count);
        }
    }

    // ── 3. Reports/ShowPopupTonKhoLot ────────────────────────────────────────
    [Fact]
    public async Task TonKhoLot_CrudPartialPutAndGuards()
    {
        var (_, w3, _, conn) = NewEnv(); using (conn)
        {
            var badInv = await w3.CreateTonKhoLotAsync(new RptInvInventoryBalanceLot { InvCode = "", ProductCode = "PRD.1", ProductLotNo = "L1", Qty = 10 });
            Assert.False(badInv.Ok);
            Assert.Equal("ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound", badInv.ErrorCode);

            var badQty = await w3.CreateTonKhoLotAsync(new RptInvInventoryBalanceLot { InvCode = "KHO.1", ProductCode = "PRD.1", ProductLotNo = "L1", Qty = -1 });
            Assert.False(badQty.Ok);
            Assert.Equal("ErridInBrand.Rpt_Inv_InventoryBalanceLot", badQty.ErrorCode);

            var created = await w3.CreateTonKhoLotAsync(new RptInvInventoryBalanceLot
            {
                InvCode = "KHO.HN", ProductCode = "PRD.SP001", ProductName = "NPK 20kg", ProductLotNo = "LT.W3", UnitCode = "BAO", Qty = 120
            });
            Assert.True(created.Ok);

            var upd = await w3.UpdateTonKhoLotAsync(created.Data!.Id, new InventoryBalanceLotPatch { Qty = 95 });
            Assert.True(upd.Ok);
            Assert.Equal("BAO", upd.Data!.UnitCode);
            Assert.Equal(95m, upd.Data.Qty);
            Assert.Single(await w3.GetTonKhoLotAsync("PRD.SP001", "KHO.HN", "LT.W3"));
            Assert.True((await w3.DeleteTonKhoLotAsync(created.Data.Id)).Ok);
        }
    }

    // ── 4, 11, 12. BuyPackage + VnPayReturn + VnPayReturnLiceseAdd ───────────
    [Fact]
    public async Task BuyPackage_And_VnPayReturn_And_LicenseAdd()
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            await w3.CreatePackageAsync(new OSInosPackage { PackageId = "PKG-PRO", Name = "InBrand Pro", Price = 6000000, FlagActive = "1" });
            var activePkgs = await w3.GetPackagesAsync(activeOnly: true);
            Assert.Single(activePkgs);
            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Supe Lâm Thao", NNTAddress = "Phú Thọ", PresentBy = "A", QtyLicense = 1000, FlagActive = "1" });
            await db.SaveChangesAsync();

            var emptyOrder = await w3.BuyPackageOrderAsync(new BuyPackageRequest { MST = "0106881234", Packages = new() });
            Assert.False(emptyOrder.Ok);
            Assert.Equal("ErridNTVAN.WAS_OS_Inos_OrderService_CreateOrder", emptyOrder.ErrorCode);

            var ord = await w3.BuyPackageOrderAsync(new BuyPackageRequest
            {
                MST = "0106881234",
                DiscountCode = "PROMO10",
                Packages = new() { new() { PackageId = "PKG-PRO", Qty = 1, FlagActive = "1" } }
            });
            Assert.True(ord.Ok);
            Assert.Equal(6000000m, ord.Data!.TotalAmount);
            Assert.Equal(600000m, ord.Data.DiscountAmount);
            Assert.Equal(5400000m, ord.Data.TotalCost);

            // VNPay fail code "24" keeps PENDING/FAILED
            var failRet = await w3.ProcessVnPayReturnAsync(VnPayTestSigner.Input(VnPayTestSigner.Query(ord.Data.PaymentCode!, 5400000m, "24"), ord.Data.OrderNo), "REGISTER");
            Assert.True(failRet.Ok);
            Assert.Equal("FAILED", failRet.Data.Tx.PaymentStatus);

            // VNPay LICENSE_ADD success "00" marks PAID and adds QtyLicense
            // Số LicenseQtyAdd do người gọi gửi không được VNPay ký nên phải lấy theo đơn
            var paid = VnPayTestSigner.Input(VnPayTestSigner.Query(ord.Data.PaymentCode!, 5400000m), ord.Data.OrderNo);
            paid.LicenseQtyAdd = 5000;
            var okRet = await w3.ProcessVnPayReturnAsync(paid, "LICENSE_ADD");
            Assert.True(okRet.Ok);
            Assert.Equal("PAID", okRet.Data.Tx.PaymentStatus);
            Assert.Equal(1000, okRet.Data.Tx.LicenseQtyAdded);

            // Gọi lặp không cộng thêm
            Assert.Equal(0, (await w3.ProcessVnPayReturnAsync(paid, "LICENSE_ADD")).Data.Tx.LicenseQtyAdded);

            var nntAfter = await db.MstNNTs.FirstAsync(n => n.MST == "0106881234");
            Assert.Equal(2000, nntAfter.QtyLicense);
        }
    }

    [Theory]
    [InlineData("sai chữ ký", "INVALID_SIG")]
    [InlineData("thiếu chữ ký", "INVALID_SIG")]
    [InlineData("sai mã website", "INVALID_SIG")]
    [InlineData("sai số tiền", "REJECTED")]
    [InlineData("đơn khác", "REJECTED")]
    public async Task VnPay_KetQuaKhongDangTin_KhongGhiGiVaoDon(string kind, string expected)
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            await w3.CreatePackageAsync(new OSInosPackage { PackageId = "PKG-PRO", Name = "InBrand Pro", Price = 6000000, FlagActive = "1" });
            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Supe Lâm Thao", NNTAddress = "Phú Thọ", PresentBy = "A", QtyLicense = 1000, FlagActive = "1" });
            await db.SaveChangesAsync();
            var ord = (await w3.BuyPackageOrderAsync(new BuyPackageRequest { MST = "0106881234", Packages = new() { new() { PackageId = "PKG-PRO", Qty = 1, FlagActive = "1" } } })).Data!;

            var q = VnPayTestSigner.Query(kind == "đơn khác" ? "PAY-DON-KHAC" : ord.PaymentCode!, kind == "sai số tiền" ? 1_000m : ord.TotalCost,
                tmnCode: kind == "sai mã website" ? "WEBKHAC1" : VnPayTestSigner.TmnCode);
            if (kind == "sai chữ ký") q["vnp_SecureHash"] = new string('0', 128);
            if (kind == "thiếu chữ ký") q.Remove("vnp_SecureHash");
            var ret = await w3.ProcessVnPayReturnAsync(VnPayTestSigner.Input(q, ord.OrderNo), "LICENSE_ADD");

            Assert.Equal(expected, ret.Data.Tx.PaymentStatus);
            var after = await db.InosLicOrders.AsNoTracking().FirstAsync(o => o.Id == ord.Id);
            Assert.Equal("PENDING", after.PaymentStatus);
            Assert.Null(after.ApproveDTimeUTC);
            Assert.Equal(1000, (await db.MstNNTs.AsNoTracking().FirstAsync(n => n.MST == "0106881234")).QtyLicense);
        }
    }

    [Theory]
    [InlineData(null, VnPayTestSigner.TmnCode)]
    [InlineData(VnPayTestSigner.Secret, null)]
    [InlineData("RAOEXHYVSDDIIENYWSLDIIZTANRPADBB", VnPayTestSigner.TmnCode)]
    public void VnPay_ThieuKhoaHoacDungKhoaCongKhai_ThiTuChoi(string? secret, string? tmnCode)
        => Assert.NotNull(VnPaySignature.Reject(VnPayTestSigner.Query("X", 1000m), n => n == "VNP_HASHSECRET" ? secret : tmnCode));

    // ── 5. Sys_User/ChangePassword ───────────────────────────────────────────
    [Fact]
    public async Task ChangePassword_ValidatesOldAndMinLength6()
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            db.SysUsers.Add(new SysUser
            {
                UserCode = "u@test.vn", UserName = "Test User",
                UserPassword = TurboBWave3Seeder.HashPassword("oldpass123"), FlagActive = "1"
            });
            await db.SaveChangesAsync();

            var notFound = await w3.ChangePasswordAsync(new ChangePasswordRequest { UserCode = "missing@test.vn", OldPassword = "oldpass123", NewPassword = "newpass1", ConfirmPassword = "newpass1" });
            Assert.False(notFound.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", notFound.ErrorCode);

            var wrongOld = await w3.ChangePasswordAsync(new ChangePasswordRequest { UserCode = "u@test.vn", OldPassword = "wrongold", NewPassword = "newpass1", ConfirmPassword = "newpass1" });
            Assert.False(wrongOld.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_CheckAuthentication_InvalidPassword", wrongOld.ErrorCode);

            var shortNew = await w3.ChangePasswordAsync(new ChangePasswordRequest { UserCode = "u@test.vn", OldPassword = "oldpass123", NewPassword = "123", ConfirmPassword = "123" });
            Assert.False(shortNew.Ok);
            Assert.Equal("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", shortNew.ErrorCode);

            var ok = await w3.ChangePasswordAsync(new ChangePasswordRequest { UserCode = "u@test.vn", OldPassword = "oldpass123", NewPassword = "NewPass@2026", ConfirmPassword = "NewPass@2026" });
            Assert.True(ok.Ok);
            Assert.True(StampPassword.IsCurrent(ok.Data!.UserPassword));
            Assert.True(StampPassword.Matches(ok.Data.UserPassword, "NewPass@2026"));
        }
    }

    // ── 6. Invoice_Invoice/CopyAndCreate ─────────────────────────────────────
    [Fact]
    public async Task InvoiceCopyAndCreate_TotalsAndGuards()
    {
        var (_, w3, _, conn) = NewEnv(); using (conn)
        {
            var dupPrd = await w3.CopyAndCreateInvoiceAsync(new InvoiceCopyCreateInput
            {
                Invoice = new InvoiceInvoice { InvoiceCode = "INV-BAD-DUP", InvoiceDateUTC = "2026-12-05" },
                Details = new()
                {
                    new() { SpecCode = "SP1", Qty = 1, UnitPrice = 100000, VATRate = 10 },
                    new() { SpecCode = "SP1", Qty = 2, UnitPrice = 100000, VATRate = 10 }
                }
            });
            Assert.False(dupPrd.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtl_SpecCodeDuplicate", dupPrd.ErrorCode);

            var created = await w3.CopyAndCreateInvoiceAsync(new InvoiceCopyCreateInput
            {
                SourceInvoiceCode = "INV20260001",
                Invoice = new InvoiceInvoice
                {
                    InvoiceCode = "INV-W3-001", InvoiceDateUTC = "2026-12-05",
                    CustomerNNTName = "Khách hàng W3", CustomerNNTAddress = "Hà Nội", FlagConfirm = "1"
                },
                Details = new()
                {
                    new() { SpecCode = "PRD.SP001", SpecName = "SP 1", Qty = 2, UnitPrice = 100000, VATRate = 10 },
                    new() { SpecCode = "PRD.SP002", SpecName = "SP 2", Qty = 1, UnitPrice = 50000, VATRate = 0 }
                }
            });
            Assert.True(created.Ok);
            Assert.Equal(250000m, created.Data.Invoice.TotalValInvoice);
            Assert.Equal(20000m, created.Data.Invoice.TotalValVAT);
            Assert.Equal(270000m, created.Data.Invoice.TotalValPmt);

            // Partial PUT keeps CustomerNNTAddress when omitted
            var upd = await w3.UpdateInvoiceAsync(created.Data.Invoice.Id, new InvoiceInvoicePatch { Remark = "Đã kiểm tra" });
            Assert.True(upd.Ok);
            Assert.Equal("Hà Nội", upd.Data.Invoice.CustomerNNTAddress);
            Assert.True((await w3.DeleteInvoiceAsync(created.Data.Invoice.Id)).Ok);
        }
    }

    // ── 7 & 8. Mst_NNT/StopService & UpdateidnAdmin ──────────────────────────
    [Fact]
    public async Task NNT_StopServiceReason4Guard_And_UpdateidnAdminPartialPut()
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            var nnt = new MstNNT
            {
                MST = "0109998881", NNTFullName = "Công ty A", NNTAddress = "Hà Nội",
                PresentBy = "Nguyễn Văn A", CANumber = "CA-KEEP-123", QtyLicense = 2000, FlagActive = "1"
            };
            db.MstNNTs.Add(nnt);
            await db.SaveChangesAsync();

            // Reason "4" with empty details MUST be blocked
            var emptyReason4 = await w3.StopServiceAsync(new StopServiceRequest { Id = nnt.Id, ServiceStopReason = "4", ServiceStopDetails = "   " });
            Assert.False(emptyReason4.Ok);
            Assert.Equal("ErridNTVAN.Mst_NNT_UpdServiceStop", emptyReason4.ErrorCode);

            var badReason = await w3.StopServiceAsync(new StopServiceRequest { Id = nnt.Id, ServiceStopReason = "9" });
            Assert.False(badReason.Ok);
            Assert.Equal("ErridNTVAN.Mst_NNT_UpdServiceStop_InvalidServiceStopStatus", badReason.ErrorCode);

            var stopOk = await w3.StopServiceAsync(new StopServiceRequest { Id = nnt.Id, ServiceStopReason = "4", ServiceStopDetails = "Chuyển đổi mô hình kinh doanh" });
            Assert.True(stopOk.Ok);
            Assert.Equal("PENDING", stopOk.Data!.ServiceStopStatus);

            // UpdateidnAdmin partial PUT must NOT wipe CANumber or ServiceStopDetails
            var admUpd = await w3.UpdateNNTAdminAsync(nnt.Id, new MstNNTAdminPatch { RegisterStatus = "APPROVE", Remark = "Admin duyệt" });
            Assert.True(admUpd.Ok);
            Assert.Equal("APPROVE", admUpd.Data!.RegisterStatus);
            Assert.Equal("CA-KEEP-123", admUpd.Data.CANumber);
            Assert.Equal("Chuyển đổi mô hình kinh doanh", admUpd.Data.ServiceStopDetails);
        }
    }

    // ── 9 & 10. InvoiceTempGroup/ViewCreate & ViewUpdate + MigrateSqliteAuto ─
    [Fact]
    public async Task InvoiceTempGroup_CreateUpdateFieldSync_And_MigrateAuto()
    {
        var (db, w3, _, conn) = NewEnv(); using (conn)
        {
            var bad = await w3.CreateInvoiceTempGroupAsync(new InvoiceTempGroup { InvoiceTGroupCode = "", InvoiceTGroupName = "X", Spec_Prd_Type = "SPEC", VATType = "1VAT" }, null);
            Assert.False(bad.Ok);
            Assert.Equal("ErridNTVAN.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode", bad.ErrorCode);

            var created = await w3.CreateInvoiceTempGroupAsync(
                new InvoiceTempGroup
                {
                    InvoiceTGroupCode = "TGP.W3", MST = "0106881234", VATType = "1VAT",
                    InvoiceTGroupName = "Mẫu W3", Spec_Prd_Type = "SPEC", InvoiceTGroupBody = "<div>Template</div>", FlagActive = "1"
                },
                new List<InvoiceTempGroupField> { new() { DBFieldName = "NNTFullName", TCFType = "Master" } });
            Assert.True(created.Ok);
            Assert.Single(created.Data.Fields);

            // Partial update preserves InvoiceTGroupBody when omitted
            var updated = await w3.UpdateInvoiceTempGroupAsync(created.Data.Group.Id, new InvoiceTempGroupPatch
            {
                InvoiceTGroupName = "Mẫu W3 Đã Sửa",
                Fields = new List<InvoiceTempGroupField>
                {
                    new() { DBFieldName = "NNTFullName", TCFType = "Master" },
                    new() { DBFieldName = "CustomerMST", TCFType = "Master" }
                }
            });
            Assert.True(updated.Ok);
            Assert.Equal("<div>Template</div>", updated.Data.Group.InvoiceTGroupBody);
            Assert.Equal(2, updated.Data.Fields.Count);
            Assert.True((await w3.DeleteInvoiceTempGroupAsync(created.Data.Group.Id)).Ok);

            // Idempotent SQLite migration check
            await Seeder.MigrateSqliteAutoAsync(db);
        }
    }
}
