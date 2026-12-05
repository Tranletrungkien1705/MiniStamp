using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave10Tests
{
    private static (AppDbContext db, ITurboBWave10Service w10, SqliteConnection conn) NewEnv(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        var w7 = new TurboBWave7Service(db);
        return (db, new TurboBWave10Service(db, w7), conn);
    }

    // ── 1. OS_PrdCenter_Mst_Unit ─────────────────────────────────────────────
    [Fact]
    public async Task Unit_CRUD_AntiWipe_And_EscapeLike()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var bad = await w10.CreateUnitAsync(new OSPrdCenterMstUnit { UnitCode = "", UnitName = "X" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_Unit_Create", bad.ErrorCode);

            var ok = await w10.CreateUnitAsync(new OSPrdCenterMstUnit { UnitCode = "UNIT-1", UnitName = "Thùng 100% Giấy", Remark = "KeepRemark" }, "test");
            Assert.True(ok.Ok);

            var dup = await w10.CreateUnitAsync(new OSPrdCenterMstUnit { UnitCode = "UNIT-1", UnitName = "Dup" }, "test");
            Assert.Equal(409, dup.StatusCode);

            var patched = await w10.UpdateUnitAsync("UNIT-1", new OSPrdUnitPatch { FlagActive = "0" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("KeepRemark", patched.Data!.Remark);
            Assert.Equal("Thùng 100% Giấy", patched.Data.UnitName);

            await w10.CreateUnitAsync(new OSPrdCenterMstUnit { UnitCode = "UNIT-2", UnitName = "Chai Nhựa" }, "test");
            var (matched, total) = await w10.SearchUnitsAsync(null, "100%", null, 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("UNIT-1", matched[0].UnitCode);

            // Exact UnitCode: "UNIT-" không được khớp "UNIT-1"
            var (_, exactTotal) = await w10.SearchUnitsAsync("UNIT-", null, null, 0, 10);
            Assert.Equal(0, exactTotal);

            var missing = await w10.DeleteUnitAsync("NO-SUCH");
            Assert.Equal(404, missing.StatusCode);
        }
    }

    // ── 2. OS_PrdCenter_Mst_VATRate ──────────────────────────────────────────
    [Fact]
    public async Task VATRate_ValidatesRange_And_PartialPut()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var badRange = await w10.CreateVATRateAsync(new OSPrdCenterMstVATRate { VATRateCode = "VAT150", VATRate = 150m, VATDesc = "Sai" }, "test");
            Assert.Equal(400, badRange.StatusCode);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_VATRate_Create", badRange.ErrorCode);

            var ok = await w10.CreateVATRateAsync(new OSPrdCenterMstVATRate { VATRateCode = "VAT8", VATRate = 8m, VATDesc = "Thuế 8%" }, "test");
            Assert.True(ok.Ok);

            var patched = await w10.UpdateVATRateAsync("VAT8", new OSPrdVATRatePatch { FlagActive = "0" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal(8m, patched.Data!.VATRate);
            Assert.Equal("Thuế 8%", patched.Data.VATDesc);

            var notFound = await w10.UpdateVATRateAsync("NOPE", new OSPrdVATRatePatch { VATRate = 5m }, "test");
            Assert.Equal(404, notFound.StatusCode);
        }
    }

    // ── 3. OS_PrdCenter_Mst_SpecCustomField ──────────────────────────────────
    [Fact]
    public async Task SpecCustomField_BatchSave_ValidatesActiveName()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var bad = await w10.SaveSpecCustomFieldsAsync(new List<SpecCustomFieldSaveItem>
            {
                new() { SpecCustomFieldCode = "CustomField1", FlagActive = "1", SpecCustomFieldName = "" }
            }, "test");
            Assert.Equal(400, bad.StatusCode);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_SpecCustomField_Update", bad.ErrorCode);

            var saved = await w10.SaveSpecCustomFieldsAsync(new List<SpecCustomFieldSaveItem>
            {
                new() { SpecCustomFieldCode = "CustomField1", FlagActive = "1", SpecCustomFieldName = "Số công bố", DBPhysicalType = "text", Remark = "TCVN" }
            }, "test");
            Assert.True(saved.Ok);
            Assert.Single(saved.Data!);
            Assert.Equal("TEXT", saved.Data![0].DBPhysicalType);
        }
    }

    // ── 4. OS_PrdCenter_Prd_ProductID ────────────────────────────────────────
    [Fact]
    public async Task OSProductId_SearchExactAndLike_And_CRUD()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var bad = await w10.CreateOSProductIdAsync(new OSPrdCenterPrdProductID { ProductID = "", SpecCode = "SP1" }, "test");
            Assert.Equal(400, bad.StatusCode);

            var created = await w10.CreateOSProductIdAsync(new OSPrdCenterPrdProductID
            {
                OrgID = "ORG001", ProductID = "PID-W10-01", SpecCode = "SPEC-A", ms_SpecName = "Phân bón 100% NPK",
                Buyer = "Đại lý Minh Phát", mb_BrandCode = "BR01", mm_ModelCode = "MDL01", WarrantyDuration = 24
            }, "test");
            Assert.True(created.Ok);

            // LIKE cho ProductID, SpecCode, BrandCode, ModelCode; exact cho OrgID
            var (likeHit, likeTotal) = await w10.SearchOSProductIdsAsync(null, "PID-W10", "SPEC", null, null, "BR0", "MDL0", 0, 10);
            Assert.Equal(1, likeTotal);
            Assert.Equal("PID-W10-01", likeHit[0].ProductID);

            var (_, miss) = await w10.SearchOSProductIdsAsync(null, "NOPE-999", null, null, null, null, null, 0, 10);
            Assert.Equal(0, miss);

            var (found, total) = await w10.SearchOSProductIdsAsync("ORG001", null, "SPEC-A", "100%", "Minh Phát", "BR01", "MDL01", 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("PID-W10-01", found[0].ProductID);

            var patched = await w10.UpdateOSProductIdAsync("PID-W10-01", new ProductIdPatch { ProductIDStatus = "SOLD" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Đại lý Minh Phát", patched.Data!.Buyer);
        }
    }

    // ── 5 & 6. PrdIDCustomField & Product_CustomField ────────────────────────
    [Fact]
    public async Task CustomFields_PrdID_And_Product_Save()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var prdIdBad = await w10.SavePrdIDCustomFieldsAsync(new List<PrdIDCustomFieldSaveItem>
            {
                new() { PrdCustomFieldCode = "CustomField1", FlagActive = "1", PrdCustomFieldName = "" }
            }, "test");
            Assert.Equal(400, prdIdBad.StatusCode);

            var prdIdOk = await w10.SavePrdIDCustomFieldsAsync(new List<PrdIDCustomFieldSaveItem>
            {
                new() { PrdCustomFieldCode = "CustomField1", FlagActive = "1", PrdCustomFieldName = "Ca SX", DBPhysicalType = "TEXT" }
            }, "test");
            Assert.True(prdIdOk.Ok);

            var prodBad = await w10.SaveProductCustomFieldsAsync(new List<ProductCustomFieldSaveItem>
            {
                new() { ProductCustomFieldCode = "CustomField1", FlagActive = "1", ProductCustomFieldName = "Xuất xứ", DBPhysicalType = "" }
            }, "test");
            Assert.Equal("ErrProductCenter.Product_CustomField_Save", prodBad.ErrorCode);

            var prodOk = await w10.SaveProductCustomFieldsAsync(new List<ProductCustomFieldSaveItem>
            {
                new() { ProductCustomFieldCode = "CustomField1", FlagActive = "1", ProductCustomFieldName = "Xuất xứ", DBPhysicalType = "TEXT" }
            }, "test");
            Assert.True(prodOk.Ok);
        }
    }

    // ── 7. Invoice_CustomField ───────────────────────────────────────────────
    [Fact]
    public async Task InvoiceCustomField_BatchSave_MasterAndDetail()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var badOrg = await w10.SaveInvoiceCustomFieldsAsync(new InvoiceCustomFieldBatchRequest { OrgID = "" }, "test");
            Assert.Equal("ErridInBrand.Invoice_CustomField_Create_InvalidOrgID", badOrg.ErrorCode);

            var ok = await w10.SaveInvoiceCustomFieldsAsync(new InvoiceCustomFieldBatchRequest
            {
                OrgID = "ORG001", NetworkID = "NET001",
                MasterFields = new() { new() { InvoiceCustomFieldCode = "CustomField1", InvoiceCustomFieldName = "Số HĐ", DBPhysicalType = "TEXT", FlagActive = "1" } },
                DetailFields = new() { new() { InvoiceDtlCustomFieldCode = "DtlCustomField1", InvoiceDtlCustomFieldName = "Số lô", DBPhysicalType = "TEXT", FlagActive = "1" } }
            }, "test");
            Assert.True(ok.Ok);
            Assert.Single(ok.Data!.MasterFields);
            Assert.Single(ok.Data.DetailFields);
        }
    }

    // ── 8. Notification/Index ────────────────────────────────────────────────
    [Fact]
    public async Task Notification_Search_MarkRead_And_MarkAllRead()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var c1 = await w10.CreateNotificationAsync(new InosNotification { NotifyCode = "N-1", Title = "Đơn 50% giảm", Detail = "Chi tiết A" }, "test");
            var c2 = await w10.CreateNotificationAsync(new InosNotification { NotifyCode = "N-2", Title = "Thông báo khác", Detail = "Chi tiết B" }, "test");
            Assert.True(c1.Ok && c2.Ok);

            var (matched, total, unread) = await w10.SearchNotificationsAsync("UNREAD", "50%", 0, 10);
            Assert.Equal(1, total);
            Assert.Equal(2, unread);
            Assert.Equal("N-1", matched[0].NotifyCode);

            var rd = await w10.MarkNotificationReadAsync("N-1", "test");
            Assert.True(rd.Ok);
            Assert.Equal("READ", rd.Data!.Status);

            var miss = await w10.MarkNotificationReadAsync("N-999", "test");
            Assert.Equal(404, miss.StatusCode);

            var all = await w10.MarkAllNotificationsReadAsync("test");
            Assert.True(all.Ok);
            Assert.Equal(1, all.Data);
        }
    }

    // ── 9. Ord_OrderTemp/Index ───────────────────────────────────────────────
    [Fact]
    public async Task OrdOrderSR_Create_Approve_And_Delete()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var badEmpty = await w10.CreateOrderSRAsync(new OrdOrderSRCreateRequest { OrderNo = "ORD-1" }, "test");
            Assert.Equal(400, badEmpty.StatusCode);

            var ok = await w10.CreateOrderSRAsync(new OrdOrderSRCreateRequest
            {
                OrderNo = "ORD-W10-01", CustomerName = "KH Demo", TotalValPmt = 200000m,
                Details = new() { new() { ProductCode = "PT-01", QtyOrd = 1000m, UPOrd = 500m, UPDc = 50m } }
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal(450000m, ok.Data.Order.TotalValOrderApprAfterDiffer);
            Assert.Equal(250000m, ok.Data.Order.TotalValRemain);

            var dup = await w10.CreateOrderSRAsync(new OrdOrderSRCreateRequest
            {
                OrderNo = "ORD-W10-01",
                Details = new() { new() { ProductCode = "PT-01", QtyOrd = 10m, UPOrd = 100m } }
            }, "test");
            Assert.Equal(409, dup.StatusCode);

            var appr = await w10.ChangeOrderSRStatusAsync("ORD-W10-01", "APPROVE", "admin");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.OrderStatus);

            var reCancel = await w10.ChangeOrderSRStatusAsync("ORD-W10-01", "CANCEL", "admin");
            Assert.Equal(400, reCancel.StatusCode);

            var del = await w10.DeleteOrderSRsAsync(new[] { "ORD-W10-01" });
            Assert.True(del.Ok);
            Assert.Equal(1, del.Data);
        }
    }

    // ── 10 & 11. Temp_PrintTemp/Index & RenderPdfToImage/Index ───────────────
    [Fact]
    public async Task PrintTemp_And_RenderPdfJob_Workflow()
    {
        var (_, w10, conn) = NewEnv(); using (conn)
        {
            var pt = await w10.CreatePrintTempAsync(new TempPrintTemp
            {
                PrintTempCode = "PT-W10-01", PrintTempName = "Mẫu Tem W10", StampMaterial = "DECAL_VO", PrintTempType = "TEM"
            }, "test");
            Assert.True(pt.Ok);

            var patched = await w10.UpdatePrintTempAsync("PT-W10-01", new W10PrintTempPatch { Remark = "KeepNote" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("DECAL_VO", patched.Data!.StampMaterial);

            // Chỉ cho CANCEL từ APPROVE, chỉ cho APPROVE từ PENDING
            var badCancel = await w10.ChangePrintTempStatusAsync("PT-W10-01", "CANCEL", "admin");
            Assert.Equal(400, badCancel.StatusCode);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", badCancel.ErrorCode);

            var appr = await w10.ChangePrintTempStatusAsync("PT-W10-01", "APPROVE", "admin");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.PrintTempStatus);

            var reAppr = await w10.ChangePrintTempStatusAsync("PT-W10-01", "APPROVE", "admin");
            Assert.Equal(400, reAppr.StatusCode);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", reAppr.ErrorCode);

            var cancelOk = await w10.ChangePrintTempStatusAsync("PT-W10-01", "CANCEL", "admin");
            Assert.True(cancelOk.Ok);
            Assert.Equal("CANCEL", cancelOk.Data!.PrintTempStatus);

            var badPdf = await w10.RecordRenderPdfJobAsync(new RenderPdfJob { PdfUrl = "" }, "test");
            Assert.Equal(400, badPdf.StatusCode);

            var pdf = await w10.RecordRenderPdfJobAsync(new RenderPdfJob { PdfUrl = "/samples/a.pdf", PageNumber = 2, ImageWidth = 200 }, "test");
            Assert.True(pdf.Ok);
            Assert.Equal("RENDERED", pdf.Data!.Status);
        }
    }

    // ── 12 & 13. RptSvND_ExchangePoint & RptSvND_StorePoint ──────────────────
    [Fact]
    public async Task ExchangePoint_DeductsStorePointAndGiftQty_FEFO_And_RejectsExpired()
    {
        var (db, w10, conn) = NewEnv(); using (conn)
        {
            var expiredDay = DateTime.UtcNow.AddDays(-5).ToString("yyyy-MM-dd");
            var soonDay = DateTime.UtcNow.AddDays(5).ToString("yyyy-MM-dd");
            var laterDay = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd");
            db.RptSvNDStorePoints.AddRange(
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0909888777", ProgramNoSys = "PRG-EXP", ProgramNo = "LP0", ExpiryDTime = expiredDay,
                    TotalValPoint = 999m, TotalValPointAvail = 999m, FlagActive = "1"
                },
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0909111222", ProgramNoSys = "PRG-LATE", ProgramNo = "LP2", ExpiryDTime = laterDay,
                    TotalValPoint = 300m, TotalValPointUsed = 0m, TotalValPointExpired = 0m, TotalValPointAvail = 300m, FlagActive = "1"
                },
                new RptSvNDStorePoint
                {
                    PhoneNumber = "0909111222", ProgramNoSys = "PRG-SOON", ProgramNo = "LP1", ExpiryDTime = soonDay,
                    TotalValPoint = 250m, TotalValPointUsed = 0m, TotalValPointExpired = 0m, TotalValPointAvail = 250m, FlagActive = "1"
                });
            db.RptSvNDPlcExchangePolicyDtls.Add(new RptSvNDPlcExchangePolicyDtl
            {
                PolicyNo = "PLC-1", ProductCode = "GIFT-1", ProductName = "Áo mưa", ValExchangePoint = 200m, QtyRemain = 10m
            });
            await db.SaveChangesAsync();

            var expiredErr = await w10.SaveExchangePointAsync(new ExchangePointCreateRequest
            {
                PhoneNumber = "0909888777",
                Products = new() { new() { ProductCode = "GIFT-1", Qty = 1m } }
            }, "test");
            Assert.Equal(400, expiredErr.StatusCode);
            Assert.Equal("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", expiredErr.ErrorCode);

            var over = await w10.SaveExchangePointAsync(new ExchangePointCreateRequest
            {
                PhoneNumber = "0909111222",
                Products = new() { new() { ProductCode = "GIFT-1", Qty = 3m } } // 600 > 550
            }, "test");
            Assert.Equal(400, over.StatusCode);
            Assert.Equal("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", over.ErrorCode);

            var ok = await w10.SaveExchangePointAsync(new ExchangePointCreateRequest
            {
                ExchangeNo = "EXC-W10-01", PhoneNumber = "0909111222", Remark = "Hà Nội",
                Products = new() { new() { ProductCode = "GIFT-1", Qty = 2m } } // 400: trừ 250 từ PRG-SOON trước, 150 từ PRG-LATE
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal(400m, ok.Data!.ValUsedPoint);

            var spSoon = await db.RptSvNDStorePoints.AsNoTracking().FirstAsync(x => x.ProgramNoSys == "PRG-SOON");
            var spLate = await db.RptSvNDStorePoints.AsNoTracking().FirstAsync(x => x.ProgramNoSys == "PRG-LATE");
            Assert.Equal(0m, spSoon.TotalValPointAvail);
            Assert.Equal(250m, spSoon.TotalValPointUsed);
            Assert.Equal(150m, spLate.TotalValPointAvail);
            Assert.Equal(150m, spLate.TotalValPointUsed);

            var gift = await db.RptSvNDPlcExchangePolicyDtls.AsNoTracking().FirstAsync(g => g.ProductCode == "GIFT-1");
            Assert.Equal(8m, gift.QtyRemain);
        }
    }

    // ── Tenant Isolation ─────────────────────────────────────────────────────
    [Fact]
    public async Task TenantIsolation_AcrossOrgIds()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var orgA = Guid.NewGuid();
            var orgB = Guid.NewGuid();

            using (var dbA = new AppDbContext(opt, new TenantContext { OrgId = orgA }))
            {
                dbA.Database.EnsureCreated();
                var svcA = new TurboBWave10Service(dbA, new TurboBWave7Service(dbA));
                await svcA.CreateUnitAsync(new OSPrdCenterMstUnit { UnitCode = "ISO-U", UnitName = "Unit A" }, "a");
            }

            using (var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgB }))
            {
                var svcB = new TurboBWave10Service(dbB, new TurboBWave7Service(dbB));
                var (itemsB, totalB) = await svcB.SearchUnitsAsync(null, null, null, 0, 10);
                Assert.Equal(0, totalB);
                Assert.Empty(itemsB);
            }
        }
    }
}
