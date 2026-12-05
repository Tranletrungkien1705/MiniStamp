using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Unit Tests Wave 8 (12 màn port 1:1 từ 2019.6.InBrandCloud/Dev/V21) & Wave 7 Audit Fixes:
/// 1. Wave 7 Audit Fixes: PrintTemp TemBody/FilePathLocal, Tab_InfoOrderTemp skip qtyOrd<=0 & 11 cols, Tab_ThanhToan recalc OrdOrderTemp + NG qty guard
/// 2. Wave 8 BizService: Prd_BOM, Ord_Ord_OrderPO, Mst_InvOutType, Event_Event + Event_EventSpec (kèm rollback + ChangeTracker.Clear + partial PUT anti-wipe)
/// 3. Wave 8 MVC Controllers: đầy đủ 12 màn CHUA_CO
/// </summary>
public class Wave8Tests
{
    private static (AppDbContext db, IInBrandBizService biz, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new InBrandBizService(db), conn);
    }

    private static DefaultHttpContext MakeFormContext(Dictionary<string, StringValues> form)
    {
        var ctx = new DefaultHttpContext();
        ctx.Request.ContentType = "application/x-www-form-urlencoded";
        ctx.Request.Form = new FormCollection(form);
        return ctx;
    }

    // ── Wave 7 Audit Fix Tests ──────────────────────────────────────────────
    [Fact]
    public async Task W7Fix_PrintTemp_TemBody_And_FilePathLocal_PartialUpdate()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.CreatePrintTempAsync(new TempPrintTemp
            {
                PrintTempCode = "TMP.W7.01", PrintTempName = "Mẫu W7", FlagPIN = "1",
                TemBody = "https://cdn.example/tem1.pdf#toolbar=0", FilePathLocal = "/temp/tem1.pdf"
            });
            Assert.True(created.Ok);

            var patched = await biz.UpdatePrintTempAsync(created.Data!.Id, new PrintTempPatch { PrintTempDesc = "Updated desc" });
            Assert.True(patched.Ok);
            Assert.Equal("https://cdn.example/tem1.pdf#toolbar=0", patched.Data!.TemBody);
            Assert.Equal("/temp/tem1.pdf", patched.Data.FilePathLocal);

            var patched2 = await biz.UpdatePrintTempAsync(created.Data.Id, new PrintTempPatch
            {
                TemBody = "https://cdn.example/tem2.pdf#toolbar=0", FilePathLocal = "/temp/tem2.pdf"
            });
            Assert.True(patched2.Ok);
            Assert.Equal("https://cdn.example/tem2.pdf#toolbar=0", patched2.Data!.TemBody);
            Assert.Equal("/temp/tem2.pdf", patched2.Data.FilePathLocal);
        }
    }

    [Fact]
    public async Task W7Fix_TabInfoOrderTemp_SkipsZeroQty_And_Maps11Columns()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateOrderTempAsync(new OrdOrderTemp { OrderSRNoSys = "ORD-W7FIX-1", OrderNo = "DH-W7FIX-1" });

            // MVC SaveTabInfoOrderTemp với 2 mẫu: mẫu 1 qty=100, mẫu 2 qty=0 (không chọn) -> phải thành công
            var ctrl = new OrderTempController(db, biz)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
            };
            var redir = await ctrl.SaveTabInfoOrderTemp("ORD-W7FIX-1", "2026-12-31", "Test",
                ["TMP.A", "TMP.B"], ["Mẫu A", "Mẫu B"], [100m, 0m], [500m, 600m], [0m, 0m]);
            Assert.IsType<RedirectToActionResult>(redir);
            Assert.True(ctrl.TempData.ContainsKey("Success"));
            Assert.Single(await db.OrdOrderTempDtls.Where(x => x.OrderSRNoSys == "ORD-W7FIX-1").ToListAsync());

            // BizService SaveOrderTempDtlsAsync map đủ 11 cột
            var full = await biz.SaveOrderTempDtlsAsync("ORD-W7FIX-1",
                [new OrdOrderTempDtl
                {
                    ProductCode = "TMP.A", QtyOrd = 10, UPOrd = 1000,
                    VATRateCode = "VAT10", VATRate = 10m, UPDiffer = 50m, TaxDiffer = 5m,
                    ValReceipt = 200m, TPDifferReturn = 10m, TPCalcCommision = 9000m,
                    CommissionRate = 5m, ValCommission = 450m, UPInvoice = 1050m,
                    ProductImagePath = "/img/a.png"
                }], null, null);
            Assert.True(full.Ok);
            var d = full.Data!.Details[0];
            Assert.Equal("VAT10", d.VATRateCode);
            Assert.Equal(10m, d.VATRate);
            Assert.Equal(50m, d.UPDiffer);
            Assert.Equal(5m, d.TaxDiffer);
            Assert.Equal(200m, d.ValReceipt);
            Assert.Equal(10m, d.TPDifferReturn);
            Assert.Equal(9000m, d.TPCalcCommision);
            Assert.Equal(5m, d.CommissionRate);
            Assert.Equal(450m, d.ValCommission);
            Assert.Equal(1050m, d.UPInvoice);
            Assert.Equal("/img/a.png", d.ProductImagePath);
        }
    }

    [Fact]
    public async Task W7Fix_PaymentOrderUpdate_RecalculatesOrderTotals_And_BalanceNGGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateOrderTempAsync(new OrdOrderTemp { OrderSRNoSys = "ORD-PMT-W7", OrderNo = "DH-PMT-W7" });
            await biz.SaveOrderTempDtlsAsync("ORD-PMT-W7", [new OrdOrderTempDtl { ProductCode = "TMP.1", QtyOrd = 10, UPOrd = 1000 }], null, null);
            var pmt = await biz.CreatePaymentOrderAsync(new PmtPaymentOrder { OrderNoSys = "ORD-PMT-W7", PmtMethodType = "BANK", PmtVal = 4000m });
            Assert.True(pmt.Ok);

            var upd = await biz.UpdatePaymentOrderAsync(pmt.Data!.Id, new PaymentOrderPatch { PmtVal = 10000m });
            Assert.True(upd.Ok);
            var ord = await db.OrdOrderTemps.FirstAsync(x => x.OrderSRNoSys == "ORD-PMT-W7");
            Assert.Equal(10000m, ord.TotalValPmt);
            Assert.Equal(0m, ord.TotalValRemain);
            Assert.Equal("PAID", ord.PaymentStatus);

            var badNg = await biz.UpsertInventoryBalanceAsync(new InvInventoryBalance { InvCode = "KHO.A", ProductCode = "SP1", QtyTotalNG = -1m });
            Assert.False(badNg.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", badNg.ErrorCode);
        }
    }

    // ── Wave 8 Biz Tests ────────────────────────────────────────────────────
    [Fact]
    public async Task W8_PrdBom_CreateGuards_PartialUpdate_AndDelete()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.AddRange(
                new Product { Code = "COMBO.T1", Name = "Combo T1", ProductCode = "PRD.COMBO.T1", ProductType = "COMBO" },
                new Product { Code = "SP.T1", Name = "SP T1", ProductCode = "PRD.SP.T1", ProductType = "PRODUCT", UnitCode = "BAO", UPSell = 200000m }
            );
            await db.SaveChangesAsync();

            var selfRef = await biz.CreatePrdBomAsync(new PrdBom { ProductCodeParent = "PRD.COMBO.T1", ProductCode = "PRD.COMBO.T1", Qty = 1 });
            Assert.False(selfRef.Ok);
            Assert.Equal("ErridInBrand.Mst_Product_Save_InvalidCOMBO", selfRef.ErrorCode);

            var ok = await biz.CreatePrdBomAsync(new PrdBom { ProductCodeParent = "PRD.COMBO.T1", ProductCode = "PRD.SP.T1", Qty = 3 });
            Assert.True(ok.Ok);
            Assert.Equal("BAO", ok.Data!.mp_UnitCode);

            var dup = await biz.CreatePrdBomAsync(new PrdBom { ProductCodeParent = "PRD.COMBO.T1", ProductCode = "PRD.SP.T1", Qty = 2 });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_Product_Save_InvalidProductCodeUK", dup.ErrorCode);

            // Partial PUT anti-wipe: chỉ sửa Qty, giữ nguyên mp_ProductName & mp_UnitCode
            var patched = await biz.UpdatePrdBomAsync(ok.Data.Id, new PrdBomPatch { Qty = 5m });
            Assert.True(patched.Ok);
            Assert.Equal(5m, patched.Data!.Qty);
            Assert.Equal("BAO", patched.Data.mp_UnitCode);

            var del = await biz.DeletePrdBomAsync(ok.Data.Id);
            Assert.True(del.Ok);
        }
    }

    [Fact]
    public async Task W8_OrderPO_CreateGuards_PartialPut_Approve_Cancel()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var bad = await biz.CreateOrderPOAsync(new OrdOrdOrderPO
            {
                OrderPONo = "PO-BAD", TotalValOrdActual = 1000m, TotalValDiscountActual = 1500m
            });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.Mst_PaymentType_Create_InvalidValue", bad.ErrorCode);

            var ok = await biz.CreateOrderPOAsync(new OrdOrdOrderPO
            {
                OrderPONo = "PO-W8-01", AreaName = "Miền Bắc", mdls_DealerSubName = "Đại lý A",
                TotalValOrdActual = 1000000m, TotalValDiscountActual = 100000m, TotalValPaid = 400000m
            });
            Assert.True(ok.Ok);
            Assert.Equal(900000m, ok.Data!.TotalPriceAfterDiscount);
            Assert.Equal(500000m, ok.Data.TotalValRemain);

            // Partial PUT anti-wipe
            var upd = await biz.UpdateOrderPOAsync(ok.Data.Id, new OrderPOPatch { Remark = "Ghi chú mới" });
            Assert.True(upd.Ok);
            Assert.Equal("Đại lý A", upd.Data!.mdls_DealerSubName);
            Assert.Equal(500000m, upd.Data.TotalValRemain);

            var appr = await biz.ApproveOrderPOAsync(ok.Data.Id);
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.OrdStatus);

            var delAppr = await biz.DeleteOrderPOAsync(ok.Data.Id);
            Assert.False(delAppr.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", delAppr.ErrorCode);
        }
    }

    [Fact]
    public async Task W8_InvOutType_Create_Duplicate_DeleteInUseGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.CreateInvOutTypeAsync(new MstInvOutType { InvOutType = "XUATTANG", InvOutTypeName = "Xuất tặng KM" });
            Assert.True(created.Ok);

            var dup = await biz.CreateInvOutTypeAsync(new MstInvOutType { InvOutType = "XUATTANG", InvOutTypeName = "Trùng" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_InvOutType_CheckDB_InvOutTypeExist", dup.ErrorCode);

            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK-IOT-1", InvOutType = "XUATTANG", InvCodeOut = "KHO.A" });
            await db.SaveChangesAsync();

            var delBlocked = await biz.DeleteInvOutTypeAsync(created.Data!.Id);
            Assert.False(delBlocked.Ok);
            Assert.Equal("ErridInBrand.Mst_InvOutType_Delete_InvOutTypeNotAllowDelete", delBlocked.ErrorCode);
        }
    }

    [Fact]
    public async Task W8_EventEvent_Save_RequiredKeyGuard_Rollback_And_Update()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstCTEs.Add(new MstCte { CTECode = "CTE.SX", CTEDesc = "Sản xuất", FlagActive = "1" });
            db.MstKDEs.AddRange(
                new MstKde { KDECode = "SO_LO", KDEDesc = "Số lô", DataType = "STRING", FlagActive = "1" },
                new MstKde { KDECode = "NGAY_SX", KDEDesc = "Ngày SX", DataType = "DATE", FlagActive = "1" }
            );
            db.CteKdes.AddRange(
                new CteKde { CTECode = "CTE.SX", KDECode = "SO_LO", FlagKey = "1", KDEDesc = "Số lô" },
                new CteKde { CTECode = "CTE.SX", KDECode = "NGAY_SX", FlagKey = "0", KDEDesc = "Ngày SX" }
            );
            db.MstGlns.Add(new MstGln { GLNCode = "8930001000011", GLNName = "Nhà máy A", GPSLat = "21.3", GPSLong = "105.2", FlagActive = "1" });
            await db.SaveChangesAsync();

            // Thiếu trường khóa SO_LO -> rollback, không tạo EventEvent
            var missingKey = await biz.SaveEventAsync(new EventSaveRequest
            {
                EventNo = "EVT-FAIL-1", CTECode = "CTE.SX", GLNOrgCode = "8930001000011",
                Specs = [new EventSpecLineReq { KDECode = "NGAY_SX", KDEValue = "2026-12-01" }]
            });
            Assert.False(missingKey.Ok);
            Assert.Equal("ErridInBrand.Event_Event_Save_EventNotEnoughKeyValues", missingKey.ErrorCode);
            Assert.Empty(await db.EventEvents.ToListAsync());

            // Hợp lệ -> lưu Master + Specs
            var ok = await biz.SaveEventAsync(new EventSaveRequest
            {
                EventNo = "EVT-OK-1", CTECode = "CTE.SX", GLNOrgCode = "8930001000011", Remark = "Lô chuẩn",
                Specs =
                [
                    new EventSpecLineReq { KDECode = "SO_LO", KDEValue = "L001" },
                    new EventSpecLineReq { KDECode = "NGAY_SX", KDEValue = "2026-12-01" }
                ]
            });
            Assert.True(ok.Ok);
            Assert.Equal(2, ok.Data!.Specs.Count);

            // Partial update anti-wipe
            var upd = await biz.UpdateEventAsync(ok.Data.Master.Id, new EventUpdatePatch { Remark = "Đã sửa mô tả" });
            Assert.True(upd.Ok);
            Assert.Equal("8930001000011", upd.Data!.Master.GLNOrgCode);
            Assert.Equal(2, upd.Data.Specs.Count);
        }
    }

    // ── Wave 8 MVC 12 Screens Render Tests ──────────────────────────────────
    [Fact]
    public async Task W8_All12MvcViews_ReturnExpectedViewsAndModels()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await Seeder.SeedAsync(db);

            var kdeCtrl = new Mst_KDEController(db, biz);
            var r1 = await kdeCtrl.BindDataMst_KDE(null, null, null, null) as ViewResult;
            Assert.Equal("BindDataMst_KDE", r1?.ViewName);

            var prdCtrl = new Mst_ProductController(db, biz);
            var r2 = await prdCtrl.BindDataMst_Product(null, null, null, null, null, null) as ViewResult;
            Assert.Equal("BindDataMst_Product", r2?.ViewName);

            var r3 = await prdCtrl.BindDataOrd_Ord_OrderPO(null, null, null) as ViewResult;
            Assert.Equal("BindDataOrd_Ord_OrderPO", r3?.ViewName);

            var r8 = await prdCtrl.GetBOM(null, null) as ViewResult;
            Assert.Equal("GetBOM", r8?.ViewName);

            var rptCtrl = new ReportsController(db);
            var r4 = await rptCtrl.BindDataRptInv_InventoryBalance(null, null, null) as ViewResult;
            Assert.Equal("BindDataRptInv_InventoryBalance", r4?.ViewName);

            var mcCtrl = new ModalCommonController(db, biz);
            var r5 = await mcCtrl.Combo("PRD.COMBO.01", 2) as ViewResult;
            Assert.Equal("Combo", r5?.ViewName);
            var r9 = await mcCtrl.GetCustomerSearch(null) as ViewResult;
            Assert.Equal("GetCustomerSearch", r9?.ViewName);
            var r10 = await mcCtrl.GetInvOutSearch(null, null) as ViewResult;
            Assert.Equal("GetInvOutSearch", r10?.ViewName);
            var r11 = await mcCtrl.GetInvOutTypeSearch(null) as ViewResult;
            Assert.Equal("GetInvOutTypeSearch", r11?.ViewName);
            var r12 = await mcCtrl.GetProductSearch(null, null) as ViewResult;
            Assert.Equal("GetProductSearch", r12?.ViewName);

            var evtCtrl = new Event_EventController(db, biz);
            var r6 = await evtCtrl.Event_Event_Info(null, null, null) as ViewResult;
            Assert.Equal("Event_Event_Info", r6?.ViewName);

            var tpCtrl = new TrademarkProtectionController(db, biz);
            var r7 = await tpCtrl.FindtempType(null, null) as ViewResult;
            Assert.Equal("FindtempType", r7?.ViewName);
        }
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
