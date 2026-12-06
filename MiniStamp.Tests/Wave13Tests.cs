using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Kiểm thử đơn vị Wave 13 (đóng 100% 26 màn hình còn lại của 2019.6.InBrandCloud):
/// CKFinder Media, ShowPopupLicense, UserMapInventory, BindDataMst_Inventory,
/// Cascading Lookups, Temp_PrintTemp *_BK, Invoice Template Presets, Email Templates &amp; Dispatch,
/// và dữ liệu mẫu phong phú idempotent.
/// </summary>
public class Wave13Tests
{
    private static (AppDbContext db, IWave13InBrandService w13, SqliteConnection conn) NewEnv(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new Wave13InBrandService(db), conn);
    }

    [Fact]
    public async Task W13_CkFinder_Connector_QuickUpload_GetFiles_Delete()
    {
        var (_, w13, conn) = NewEnv(); using (conn)
        {
            var badExt = await w13.ExecuteCkFinderCommandAsync("QuickUpload", "/StampTemplates", "virus.exe", null, 100, null);
            Assert.False(badExt.Ok);
            Assert.Equal("ErridInBrand.CKFinder_InvalidExtension", badExt.ErrorCode);

            var up = await w13.ExecuteCkFinderCommandAsync("QuickUpload", "/StampTemplates", "tem-2026.png", null, 20480, "Mẫu tem 2026");
            Assert.True(up.Ok);
            Assert.NotNull(up.Data!.AffectedFile);
            Assert.Single(up.Data.Files);

            var list = await w13.GetMediaFilesAsync("/StampTemplates", "tem-2026");
            Assert.Single(list);

            var del = await w13.ExecuteCkFinderCommandAsync("DeleteFile", "/StampTemplates", "tem-2026.png", null, 0, null);
            Assert.True(del.Ok);
            Assert.Empty(del.Data!.Files);
        }
    }

    [Fact]
    public async Task W13_ShowPopupLicense_Calculate_And_Purchase_UpdatesQuotas()
    {
        var (db, w13, conn) = NewEnv(); using (conn)
        {
            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Supe Lâm Thao", QtyLicense = 1000, FlagActive = "1" });
            db.OSInosPackages.AddRange(
                new OSInosPackage { PackageId = "PKG-PRO", Name = "Gói Pro", Price = 6000000m, IsDiscountable = "1", FlagActive = "1" },
                new OSInosPackage { PackageId = "PKG-STARTER", Name = "Gói Starter", Price = 3000000m, IsDiscountable = "1", FlagActive = "1" });
            await db.SaveChangesAsync();

            var badDisc = await w13.CalculateLicenseOrderAsync(new LicensePurchaseRequest
            {
                MST = "0106881234",
                DiscountCode = "INVALID",
                Items = [new LicenseCartItem { PackageId = "PKG-PRO", Qty = 1 }]
            });
            Assert.False(badDisc.Ok);
            Assert.Equal("Register_InvalidDiscountCode", badDisc.ErrorCode);

            var buy = await w13.PurchaseLicenseBundleAsync(new LicensePurchaseRequest
            {
                MST = "0106881234",
                DiscountCode = "INBRAND10",
                PaymentMethod = "VNPAY",
                Items = [new LicenseCartItem { PackageId = "PKG-PRO", Qty = 2 }]
            });
            Assert.True(buy.Ok);
            Assert.Equal(12000000m, buy.Data!.Summary.TotalAmount);
            Assert.Equal(1200000m, buy.Data.Summary.DiscountAmount);
            Assert.Equal(10800000m, buy.Data.Summary.TotalCost);
            Assert.Equal("PAID", buy.Data.Order.PaymentStatus);
            Assert.Equal(2000m, buy.Data.NewInvoiceQuota);
            Assert.Equal(31000, buy.Data.NewStampQuota);
        }
    }

    [Fact]
    public async Task W13_UserMapInventory_And_BindDataMstInventory()
    {
        var (db, w13, conn) = NewEnv(); using (conn)
        {
            db.MstInventories.Add(new MstInventory { InvCode = "KHO.01", InvName = "Kho Trung Tâm", FlagIn_Out = "1", FlagActive = "1" });
            db.SysUsers.AddRange(
                new SysUser { UserCode = "u1", UserName = "Nguyễn Văn A", FlagActive = "1" },
                new SysUser { UserCode = "u2", UserName = "Trần Thị B", FlagActive = "1" });
            await db.SaveChangesAsync();

            var save = await w13.SaveUserMapInventoryAsync("KHO.01", ["u1"], "tester");
            Assert.True(save.Ok);
            Assert.Single(save.Data!);

            var vm = await w13.GetUserMapInventoryAsync("KHO.01");
            Assert.True(vm.Ok);
            Assert.True(vm.Data!.Users.First(x => x.UserCode == "u1").Assigned);
            Assert.False(vm.Data.Users.First(x => x.UserCode == "u2").Assigned);

            var (items, total) = await w13.SearchInventoriesPagedAsync("Trung Tâm", null, "1", 0, 10);
            Assert.Equal(1, total);
            Assert.Single(items);
        }
    }

    [Fact]
    public async Task W13_PrintTempBK_InvoicePresets_EmailDispatch_And_RichSeeder()
    {
        var (db, w13, conn) = NewEnv(); using (conn)
        {
            await Seeder.SeedAsync(db);
            await Seeder.SeedAsync(db); // idempotent check

            Assert.True(await db.Products.CountAsync() >= 12);
            Assert.True(await db.Customers.CountAsync() >= 10);
            Assert.True(await db.Batches.CountAsync() >= 8);
            Assert.True(await db.InventoryIns.CountAsync() >= 8);
            Assert.True(await db.InventoryOuts.CountAsync() >= 8);
            Assert.True(await db.OrdOrderSRs.CountAsync() >= 6);
            Assert.True(await db.SearchGPSSearches.CountAsync() >= 10);

            var pt = await w13.CreatePrintTempBkAsync(new PrintTempBkCreateRequest
            {
                PrintTempCode = "TMP.BK.W13",
                PrintTempName = "Mẫu tem QR W13",
                TempType = "TEM40X30",
                FlagPIN = "1"
            });
            Assert.True(pt.Ok);

            var updPt = await w13.UpdatePrintTempBkAsync(pt.Data!.Id, new PrintTempPatch { PrintTempName = "Mẫu tem QR W13 Sửa" });
            Assert.True(updPt.Ok);
            Assert.Equal("Mẫu tem QR W13 Sửa", updPt.Data!.PrintTempName);

            var prev = await w13.RenderInvoiceTemplatePreviewAsync("MAUKHX20", "0106881234");
            Assert.True(prev.Ok);
            Assert.Contains("0106881234", prev.Data!.RenderedHtml);

            var applied = await w13.ApplyInvoiceTemplatePresetAsync("MAUKHX20", "0106881234", "01GTKT4/099", "X20/26E");
            Assert.True(applied.Ok);
            Assert.Equal("01GTKT4/099", applied.Data!.FormNo);

            var mail = await w13.SendEmailNotificationAsync(new SendEmailRequest
            {
                TemplateCode = "SEND_MAIL_REGISTER",
                MST = "0106881234",
                RecipientEmail = "khachhang@lamthao.vn",
                RecipientName = "Supe Lâm Thao",
                RefNo = "ORD-W13"
            });
            Assert.True(mail.Ok);
            Assert.Equal("SENT", mail.Data!.Status);

            var mvc = new Wave13MvcController(w13, db);
            Assert.IsType<ViewResult>(await mvc.Connector(null, null));
            Assert.IsType<ViewResult>(await mvc.Popup(null));
            Assert.IsType<ViewResult>(await mvc.Popups(null));
            Assert.IsType<ViewResult>(await mvc.Standalone(null, null));
            Assert.IsType<ViewResult>(await mvc.Template1Vat(null));
            Assert.IsType<ViewResult>(await mvc.TemplateNVat(null));
            Assert.IsType<ViewResult>(await mvc.Mau1VAT(null));
            Assert.IsType<ViewResult>(await mvc.MauBasic(null));
            Assert.IsType<ViewResult>(await mvc.MauKHX20(null));
            Assert.IsType<ViewResult>(await mvc.MauNVAT(null));
            Assert.IsType<ViewResult>(await mvc.LoadProvince(null));
            Assert.IsType<ViewResult>(await mvc.LoadDistrict("01", null));
            Assert.IsType<ViewResult>(await mvc.LoadMst_DistrictInSolution("01", null));
            Assert.IsType<ViewResult>(await mvc.LoadMst_NNT(null, null));
            Assert.IsType<ViewResult>(await mvc.BindDataMst_Inventory(null, null));
            Assert.IsType<ViewResult>(await mvc.GetUserMapInventory("KHO.TONG"));
            Assert.IsType<ViewResult>(await mvc.Index_BK(null, null));
            Assert.IsType<ViewResult>(mvc.Create_BK());
            Assert.IsType<ViewResult>(await mvc.Detail_BK(null));
            Assert.IsType<ViewResult>(await mvc.Update_BK(null));
            Assert.IsType<ViewResult>(await mvc.ExportCross(null));
            Assert.IsType<ViewResult>(await mvc.ShowPopupLicense(null));
            Assert.IsType<ViewResult>(await mvc.SendMail(null));
            Assert.IsType<ViewResult>(await mvc.SendMailActive(null));
            Assert.IsType<ViewResult>(await mvc.SendMailIsDelete(null));
            Assert.IsType<ViewResult>(await mvc.SendMailRegister(null));
        }
    }
}
