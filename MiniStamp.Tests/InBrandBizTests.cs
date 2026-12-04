using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Bộ Unit Tests phủ toàn bộ Wave 1 Audit Fix Queue (Mst_Product, Mst_Customer, InvF_InventoryOutDtl)
/// và Wave 2 (Prm_Promotion_Product_PrdPrice, Temp_PrintTemp, InvF_InventoryOut, InvF_InventoryIn + MigrateSqliteAutoAsync).
/// </summary>
public class InBrandBizTests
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

    // ── Wave 1 Audit Fix #1 & #2: Mst_Product ────────────────────────────────

    [Fact]
    public async Task Product_PartialUpdate_Preserves10HiddenColsAndDecimals()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "SP100", ProductName = "Bình xịt",
                ProductGrpCode = "GRP.NN", UnitCode = "CAI",
                UPBuy = 150000, UPSell = 220000, QtyMinSt = 10, QtyEffSt = 50, QtyMaxSt = 200,
                ProductImagePathList = "/img/a.png", ProductFilePathList = "/file/a.pdf",
                ProductCodeNetwork = "NET-SP100", mpt_ProductTypeName = "Hàng hóa",
                mvat_VATRate = 10, ProductDelType = "SOFT", DTimeUsed = null,
                SolutionCode = "INBRAND", ppdtl_ValPrice = 215000, ELTSMSTId = "EL-100"
            });
            Assert.True(created.Ok);

            // Partial PUT chỉ đổi ProductName -> KHÔNG xóa trắng 10 cột ẩn và KHÔNG reset decimal về 0
            var upd = await biz.ValidateAndUpdateProductAsync(created.Data!.Id, new ProductPatch
            {
                ProductName = "Bình xịt cải tiến"
            });
            Assert.True(upd.Ok);
            var p = await db.Products.AsNoTracking().FirstAsync(x => x.Id == created.Data.Id);
            Assert.Equal("Bình xịt cải tiến", p.ProductName);
            Assert.Equal(150000, p.UPBuy);
            Assert.Equal(220000, p.UPSell);
            Assert.Equal(10, p.QtyMinSt);
            Assert.Equal(50, p.QtyEffSt);
            Assert.Equal(200, p.QtyMaxSt);
            Assert.Equal("/img/a.png", p.ProductImagePathList);
            Assert.Equal("/file/a.pdf", p.ProductFilePathList);
            Assert.Equal("NET-SP100", p.ProductCodeNetwork);
            Assert.Equal("Hàng hóa", p.mpt_ProductTypeName);
            Assert.Equal(10, p.mvat_VATRate);
            Assert.Equal("SOFT", p.ProductDelType);
            Assert.Equal("INBRAND", p.SolutionCode);
            Assert.Equal(215000, p.ppdtl_ValPrice);
            Assert.Equal("EL-100", p.ELTSMSTId);
        }
    }

    [Fact]
    public async Task Product_L2PRD_ServerLock_BlocksChangingTypeGroupUnit()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductLevelSys = "L2PRD", ProductType = "PRODUCT", ProductCodeUser = "SP-L2",
                ProductName = "SP cấp 2", ProductGrpCode = "GRP.A", UnitCode = "THUNG"
            });
            Assert.True(created.Ok);

            var r1 = await biz.ValidateAndUpdateProductAsync(created.Data!.Id, new ProductPatch { ProductType = "SERVICE" });
            Assert.False(r1.Ok);
            Assert.Equal("Mst_Product_Update_L2PRDLockedField", r1.ErrorCode);

            var r2 = await biz.ValidateAndUpdateProductAsync(created.Data.Id, new ProductPatch { ProductGrpCode = "GRP.B" });
            Assert.False(r2.Ok);
            Assert.Equal("Mst_Product_Update_L2PRDLockedField", r2.ErrorCode);

            var r3 = await biz.ValidateAndUpdateProductAsync(created.Data.Id, new ProductPatch { UnitCode = "HOP" });
            Assert.False(r3.Ok);
            Assert.Equal("Mst_Product_Update_L2PRDLockedField", r3.ErrorCode);

            // Đổi tên vẫn cho phép
            var ok = await biz.ValidateAndUpdateProductAsync(created.Data.Id, new ProductPatch { ProductName = "SP cấp 2 mới" });
            Assert.True(ok.Ok);
        }
    }

    [Fact]
    public async Task Product_Guards_GtinNumericUnique_ComboBom_DTimeUsed_DuplicateCode()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            // GTIN không phải số
            var badGtin = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "G1", ProductName = "SP", ProductGrpCode = "G", GTIN = "ABC123"
            });
            Assert.False(badGtin.Ok);
            Assert.Equal("Mst_Product_Create_IsNotNumberGTIN", badGtin.ErrorCode);

            // COMBO thiếu BOM
            var badCombo = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "COMBO", ProductCodeUser = "CB1", ProductName = "Combo 1", ProductGrpCode = "G"
            });
            Assert.False(badCombo.Ok);
            Assert.Equal("Mst_Product_Create_InvalidCOMBO", badCombo.ErrorCode);

            // Tạo SP hợp lệ có GTIN & DTimeUsed
            var p1 = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "P01", ProductName = "SP 1", ProductGrpCode = "G",
                GTIN = "8936012349999", FlagSerial = "0", FlagLot = "1", DTimeUsed = "2026-04-01 10:00:00"
            });
            Assert.True(p1.Ok);

            // Trùng GTIN
            var dupGtin = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "P02", ProductName = "SP 2", ProductGrpCode = "G",
                GTIN = "8936012349999"
            });
            Assert.False(dupGtin.Ok);
            Assert.Equal("Mst_Product_Create_InvalidGTIN", dupGtin.ErrorCode);

            // DTimeUsed != null khóa FlagSerial & FlagLot
            var lockSerial = await biz.ValidateAndUpdateProductAsync(p1.Data!.Id, new ProductPatch { FlagSerial = "1" });
            Assert.False(lockSerial.Ok);
            Assert.Equal("Mst_Product_Update_FlagSerialLockedAfterUsed", lockSerial.ErrorCode);

            var lockLot = await biz.ValidateAndUpdateProductAsync(p1.Data.Id, new ProductPatch { FlagLot = "0" });
            Assert.False(lockLot.Ok);
            Assert.Equal("Mst_Product_Update_FlagLotLockedAfterUsed", lockLot.ErrorCode);

            // Đổi trùng ProductCodeUser trên Update trả 400 (không crash 500)
            var p2 = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "P03", ProductName = "SP 3", ProductGrpCode = "G"
            });
            Assert.True(p2.Ok);
            var dupUpd = await biz.ValidateAndUpdateProductAsync(p2.Data!.Id, new ProductPatch { ProductCodeUser = "P01" });
            Assert.False(dupUpd.Ok);
            Assert.Equal("Mst_Product_CheckDB_ProductCodeUserExist", dupUpd.ErrorCode);
            Assert.Equal(2, await db.Products.CountAsync());
        }
    }

    // ── Wave 1 Audit Fix #3: Mst_Customer ────────────────────────────────────

    [Fact]
    public async Task Customer_InvoiceAutoFill_PhoneValidation_And_DTimeUsedDeleteGuard()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            // Phone sai định dạng -> 400
            var badPhone = await biz.ValidateAndCreateCustomerAsync(new MstCustomer
            {
                CustomerCode = "KH-ERR", CustomerName = "Test", CustomerPhoneNo = "abc"
            });
            Assert.False(badPhone.Ok);

            // 4 auto-fill hóa đơn
            var created = await biz.ValidateAndCreateCustomerAsync(new MstCustomer
            {
                CustomerCode = "KH-AUTO", CustomerName = "Công ty ABC",
                ContactName = "Nguyễn A", ContactEmail = "a@abc.vn",
                CustomerAddress = "100 Láng Hạ, Hà Nội", ContactPhone = "0912345678",
                DTimeUsed = "2026-04-01 09:00:00"
            });
            Assert.True(created.Ok);
            Assert.Equal("Nguyễn A", created.Data!.InvoiceCustomerName);
            Assert.Equal("Công ty ABC", created.Data.InvoiceOrgName);
            Assert.Equal("100 Láng Hạ, Hà Nội", created.Data.InvoiceCustomerAddress);
            Assert.Equal("a@abc.vn", created.Data.InvoiceEmailSend);

            // Cấm xóa KH có DTimeUsed != null
            var del = await biz.DeleteCustomerAsync(created.Data.Id);
            Assert.False(del.Ok);
            Assert.Equal("Mst_Customer_Delete_InvalidDtimeUsedNotNull", del.ErrorCode);
        }
    }

    // ── Wave 1 Audit Fix #4: InvF_InventoryOutDtl ────────────────────────────

    [Fact]
    public async Task InventoryOutDtl_Guards_PartialPut_And_WholeVoucherApproveDeductsStock()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductCode = "PRD.A", ProductCodeUser = "A", ProductName = "SP A",
                ProductType = "PRODUCT", ProductGrpCode = "G1", UnitCode = "BAO", UPSell = 100000
            });
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductCode = "PRD.SVC", ProductCodeUser = "SVC", ProductName = "Dịch vụ",
                ProductType = "SERVICE", ProductGrpCode = "G1", UnitCode = "GOI"
            });
            await biz.CreateInventoryOutAsync(new InvFInventoryOut
            {
                IF_InvOutNo = "PXK-TEST-01", InvCodeOut = "KHO.HN"
            });

            // Guard: Qty <= 0
            var r0 = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", Qty = 0, UPOut = 100000 });
            Assert.False(r0.Ok);
            // Guard: Qty > QtyInv
            var rOver = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", Qty = 50, QtyInv = 20, UPOut = 100000 });
            Assert.False(rOver.Ok);
            // Guard: UPOutDesc > UPOut
            var rDesc = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", Qty = 5, QtyInv = 20, UPOut = 100000, UPOutDesc = 120000 });
            Assert.False(rDesc.Ok);
            // Guard: ProductType != PRODUCT
            var rSvc = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.SVC", Qty = 1, UPOut = 50000 });
            Assert.False(rSvc.Ok);
            Assert.Equal("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvalidProductType", rSvc.ErrorCode);
            // Guard: UnitCode mismatch
            var rUnit = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", UnitCode = "THUNG", Qty = 2, QtyInv = 20, UPOut = 100000 });
            Assert.False(rUnit.Ok);
            Assert.Equal("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", rUnit.ErrorCode);

            // Tạo 2 dòng hợp lệ cho cùng phiếu PXK-TEST-01
            var d1 = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl
            {
                IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", UnitCode = "BAO", Qty = 10, QtyInv = 100, QtyTotalOK = 100, UPOut = 100000, UPOutDesc = 5000,
                ProductLotNo = "L01", ProductionDate = "2026-01-01", ExpiredDate = "2028-01-01"
            });
            var d2 = await biz.ValidateAndCreateOutDtlAsync(new InvFInventoryOutDtl
            {
                IF_InvOutNo = "PXK-TEST-01", ProductCode = "PRD.A", UnitCode = "BAO", Qty = 5, QtyInv = 80, QtyTotalOK = 80, UPOut = 100000, UPOutDesc = 0
            });
            Assert.True(d1.Ok && d2.Ok);

            // Partial PUT chỉ sửa Remark không reset Qty/UPOut về 0
            var pUpd = await biz.ValidateAndUpdateOutDtlAsync(d1.Data!.Id, new InvOutDtlPatch { Remark = "Ghi chú mới" });
            Assert.True(pUpd.Ok);
            Assert.Equal(10, pUpd.Data!.Qty);
            Assert.Equal(100000, pUpd.Data.UPOut);

            // Duyệt cả phiếu -> CẢ 2 dòng APPROVE + trừ tồn QtyInv/QtyTotalOK + Master APPROVE
            var appr = await biz.ApproveVoucherOutAsync("PXK-TEST-01", "tester");
            Assert.True(appr.Ok);
            Assert.Equal(2, appr.Data!.Count);
            Assert.All(appr.Data, row => Assert.Equal("APPROVE", row.IF_InvOutStatusDtl));
            var row1 = await db.InventoryOutDtls.FirstAsync(x => x.Id == d1.Data.Id);
            Assert.Equal(90, row1.QtyInv);
            Assert.Equal(90, row1.QtyTotalOK);
            var master = await db.InventoryOuts.FirstAsync(x => x.IF_InvOutNo == "PXK-TEST-01");
            Assert.Equal("APPROVE", master.IF_InvOutStatus);
            Assert.Equal(1450000, master.TotalValOutAfterDesc);
        }
    }

    // ── Wave 2 (1/4): Prm_Promotion_Product_PrdPrice ─────────────────────────

    [Fact]
    public async Task PromotionProduct_Guards_NetPriceFormula_And_ExpandGroup()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductCode = "PRD.K1", ProductCodeUser = "K1", ProductName = "Máy lọc 1",
                ProductType = "PRODUCT", ProductGrpCode = "GRP.RO", UnitCode = "CAI", UPSell = 5000000
            });
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductCode = "PRD.K2", ProductCodeUser = "K2", ProductName = "Máy lọc 2",
                ProductType = "PRODUCT", ProductGrpCode = "GRP.RO", UnitCode = "CAI", UPSell = 6000000
            });

            // Guard RefType không hợp lệ
            var badRef = await biz.CreatePromotionProductAsync(new PrmPromotionProductPrdPrice
            {
                PRMCodeSys = "PRM.01", ProductCode = "PRD.K1", RefType = "INVALID"
            });
            Assert.False(badRef.Ok);
            Assert.Equal("Prm_Promotion_InvalidRefType", badRef.ErrorCode);

            // Guard UPRateDc > 100
            var badRate = await biz.CreatePromotionProductAsync(new PrmPromotionProductPrdPrice
            {
                PRMCodeSys = "PRM.01", ProductCode = "PRD.K1", RefType = "PRODUCT", UPRateDc = 150
            });
            Assert.False(badRate.Ok);
            Assert.Equal("Prm_Promotion_InvalidNumericValue", badRate.ErrorCode);

            // Tạo rule nhóm PRODUCTGROUP với giảm 10% tối đa 300k
            var grp = await biz.CreatePromotionProductAsync(new PrmPromotionProductPrdPrice
            {
                PRMCodeSys = "PRM.01", PRMCode = "KM-RO", ProductCode = "GRP.RO",
                RefType = "PRODUCTGROUP", ValPrice = 5000000, UPRateDc = 10, UPDcMax = 300000
            });
            Assert.True(grp.Ok);
            // 10% của 5.000.000 = 500.000 > max 300.000 => giá net = 4.700.000
            Assert.Equal(4700000, biz.CalcPromotionNetUnitPrice(grp.Data!));

            // Mở rộng nhóm PRODUCTGROUP -> sinh 2 dòng PRODUCT; chạy lại lần 2 thêm 0 (chống trùng)
            var exp1 = await biz.ExpandPromotionProductGroupAsync("PRM.01", "GRP.RO");
            Assert.True(exp1.Ok);
            Assert.Equal(2, exp1.Data!.Count);
            Assert.All(exp1.Data, x => Assert.Equal("PRODUCT", x.RefType));

            var exp2 = await biz.ExpandPromotionProductGroupAsync("PRM.01", "GRP.RO");
            Assert.True(exp2.Ok);
            Assert.Empty(exp2.Data!);
        }
    }

    // ── Wave 2 (2/4): Temp_PrintTemp ─────────────────────────────────────────

    [Fact]
    public async Task PrintTemp_Guards_LifecycleApproveCancel_And_FlagUsedDeleteGuard()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            // Thiếu mã -> ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode
            var badCode = await biz.CreatePrintTempAsync(new TempPrintTemp { PrintTempCode = "", FlagPIN = "1" });
            Assert.False(badCode.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", badCode.ErrorCode);

            // FlagPIN sai -> ErridInBrand.Temp_PrintTemp_SaveX_InvalidFlagPIN
            var badPin = await biz.CreatePrintTempAsync(new TempPrintTemp { PrintTempCode = "TMP.01", FlagPIN = "X" });
            Assert.False(badPin.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_InvalidFlagPIN", badPin.ErrorCode);

            // File không phải PDF -> 400
            var badFile = await biz.CreatePrintTempAsync(new TempPrintTemp { PrintTempCode = "TMP.01", FlagPIN = "1", TempFileName = "mau.docx" });
            Assert.False(badFile.Ok);
            Assert.Equal("Temp_PrintTemp_InvalidTempFileType", badFile.ErrorCode);

            // Tạo hợp lệ -> PENDING
            var created = await biz.CreatePrintTempAsync(new TempPrintTemp
            {
                PrintTempCode = "TMP.01", PrintTempName = "Mẫu 40x30", FlagPIN = "1",
                TempFileName = "mau-40x30.pdf", FlagUsed = "0"
            });
            Assert.True(created.Ok);
            Assert.Equal("PENDING", created.Data!.PrintTempStatus);

            // Cancel khi chưa APPROVE -> bị chặn (Biz/Temp.cs:3623 yêu cầu trạng thái APPROVE)
            var badCancel = await biz.CancelPrintTempAsync(created.Data.Id, "test");
            Assert.False(badCancel.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", badCancel.ErrorCode);

            // PENDING -> APPROVE -> CANCEL
            var appr = await biz.ApprovePrintTempAsync(created.Data.Id, "Duyệt in");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.PrintTempStatus);
            Assert.NotNull(appr.Data.ApprDTimeUTC);

            var canc = await biz.CancelPrintTempAsync(created.Data.Id, "Hủy bản cũ");
            Assert.True(canc.Ok);
            Assert.Equal("CANCEL", canc.Data!.PrintTempStatus);
            Assert.NotNull(canc.Data.CancelDTimeUTC);

            // Mẫu đã sinh tem (FlagUsed=="1") không được xóa
            var used = await biz.CreatePrintTempAsync(new TempPrintTemp
            {
                PrintTempCode = "TMP.USED", PrintTempName = "Đã dùng", FlagPIN = "0", FlagUsed = "1"
            });
            Assert.True(used.Ok);
            var delUsed = await biz.DeletePrintTempAsync(used.Data!.Id);
            Assert.False(delUsed.Ok);
            Assert.Equal("ErridInBrand.Temp_PrintTemp_SaveX_PrintTempCode_ExistInv_GenTimesTbl", delUsed.ErrorCode);
        }
    }

    // ── Wave 2 (3/4 & 4/4): InvF_InventoryOut Master & InvF_InventoryIn Master ──

    [Fact]
    public async Task InventoryIn_And_InventoryOut_Master_Lifecycle_And_Guards()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            // InvF_InventoryIn: negative / desc > total -> 400
            var badIn = await biz.CreateInventoryInAsync(new InvFInventoryIn
            {
                IF_InvInNo = "PNK-01", InvCodeIn = "KHO.HN", TotalValIn = 100, TotalValInDesc = 200
            });
            Assert.False(badIn.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvalidValues", badIn.ErrorCode);

            var createdIn = await biz.CreateInventoryInAsync(new InvFInventoryIn
            {
                IF_InvInNo = "PNK-01", InvCodeIn = "KHO.HN", TotalValIn = 1000000, TotalValInDesc = 50000, FlagQR = "1"
            });
            Assert.True(createdIn.Ok);
            Assert.Equal(950000, createdIn.Data!.TotalValInAfterDesc);
            Assert.Equal("PENDING", createdIn.Data.IF_InvInStatus);

            var apprIn = await biz.ApproveInventoryInAsync(createdIn.Data.Id, "Đã kiểm QR");
            Assert.True(apprIn.Ok);
            Assert.Equal("APPROVE", apprIn.Data!.IF_InvInStatus);
            Assert.NotNull(apprIn.Data.ApprDTime);

            // Không cho sửa/xóa sau APPROVE
            var updAfter = await biz.UpdateInventoryInAsync(createdIn.Data.Id, new InventoryInPatch { Remark = "Sửa lậu" });
            Assert.False(updAfter.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", updAfter.ErrorCode);

            var delAfter = await biz.DeleteInventoryInAsync(createdIn.Data.Id);
            Assert.False(delAfter.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", delAfter.ErrorCode);

            // InvF_InventoryOut Master: tạo -> hủy -> chặn duyệt lại
            var createdOut = await biz.CreateInventoryOutAsync(new InvFInventoryOut
            {
                IF_InvOutNo = "PXK-M-01", InvCodeOut = "KHO.HN", TotalValOut = 500000, TotalValOutDesc = 10000
            });
            Assert.True(createdOut.Ok);
            Assert.Equal(490000, createdOut.Data!.TotalValOutAfterDesc);

            var cancelOut = await biz.CancelInventoryOutAsync(createdOut.Data.Id, "Khách hủy đơn");
            Assert.True(cancelOut.Ok);
            Assert.Equal("CANCEL", cancelOut.Data!.IF_InvOutStatus);

            var apprCanceled = await biz.ApproveInventoryOutAsync(createdOut.Data.Id, null);
            Assert.False(apprCanceled.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", apprCanceled.ErrorCode);
        }
    }

    // ── Bẫy #28: MigrateSqliteAutoAsync idempotent trên DB cũ ────────────────

    [Fact]
    public async Task Seeder_MigrateSqliteAuto_IsIdempotent_AndSeedsAllWave2Tables()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
            await Seeder.SeedAsync(db);
            // Chạy lại lần 2 (giả lập restart app trên DB đã tồn tại)
            await Seeder.SeedAsync(db);

            Assert.True(await db.Products.AnyAsync());
            Assert.True(await db.Customers.AnyAsync());
            Assert.True(await db.InventoryOutDtls.AnyAsync());
            Assert.True(await db.PromotionProducts.AnyAsync());
            Assert.True(await db.PrintTemps.AnyAsync());
            Assert.True(await db.InventoryOuts.AnyAsync());
            Assert.True(await db.InventoryIns.AnyAsync());
            Assert.True(await db.GenTimes.AnyAsync());
            Assert.True(await db.MstSpecs.AnyAsync());
            Assert.True(await db.MstNNTs.AnyAsync());
            Assert.True(await db.Promotions.AnyAsync());
            Assert.True(await db.InventoryVerifiedIDs.AnyAsync());
        }
    }

    // ── Wave 2 Audit Fix: PrintTempPatch 11 cột + PrintTempCodeUser ────────

    [Fact]
    public async Task PrintTemp_PartialUpdate_PreservesAndUpdates11LogoBgBuCols()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.CreatePrintTempAsync(new TempPrintTemp
            {
                PrintTempCode = "TMP.W2.FIX", PrintTempCodeUser = "USER-01",
                PrintTempName = "Mẫu tem W2", FlagPIN = "1",
                LogoFilePath = "/img/logo.png", LogoFilePathName = "logo.png",
                BackgroundFilePath = "/img/bg.png", BackgroundFilePathName = "bg.png",
                PrintTempBUCode = "BU01", PrintTempBUPattern = "BU01.*", PrintTempLevel = 2
            });
            Assert.True(created.Ok);

            // Partial update chỉ sửa PrintTempName -> không wipe 11 cột
            var upd = await biz.UpdatePrintTempAsync(created.Data!.Id, new PrintTempPatch
            {
                PrintTempName = "Mẫu tem W2 đã sửa"
            });
            Assert.True(upd.Ok);
            var t = await db.PrintTemps.AsNoTracking().FirstAsync(x => x.Id == created.Data.Id);
            Assert.Equal("USER-01", t.PrintTempCodeUser);
            Assert.Equal("/img/logo.png", t.LogoFilePath);
            Assert.Equal("/img/bg.png", t.BackgroundFilePath);
            Assert.Equal("BU01", t.PrintTempBUCode);
            Assert.Equal(2, t.PrintTempLevel);

            // Update PrintTempCodeUser & PrintTempLevel
            var upd2 = await biz.UpdatePrintTempAsync(created.Data.Id, new PrintTempPatch
            {
                PrintTempCodeUser = "USER-02", PrintTempLevel = 3
            });
            Assert.True(upd2.Ok);
            Assert.Equal("USER-02", upd2.Data!.PrintTempCodeUser);
            Assert.Equal(3, upd2.Data.PrintTempLevel);
        }
    }

    // ── Wave 3 (1/6): TrademarkProtection (Inv_GenTimes) ─────────────────────

    [Fact]
    public async Task TrademarkProtection_GenTimes_QuotaGuard_And_AutoMapVerifiedID()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.MstNNTs.Add(new MstNNT { MST = "0106881234", NNTFullName = "Supe Lâm Thao", QtyLicense = 100 });
            db.Products.Add(new Product { Code = "SP01", ProductCode = "PRD.SP01", ProductCodeUser = "SP01", Name = "Phân bón A", ProductName = "Phân bón A" });
            await db.SaveChangesAsync();

            var badQty = await biz.CreateGenTimesAsync(new InvGenTimes { Qty = 0 });
            Assert.False(badQty.Ok);
            Assert.Equal("ErridInBrand.Inv_GenTimes_InvalidQty", badQty.ErrorCode);

            var overQuota = await biz.CreateGenTimesAsync(new InvGenTimes { Qty = 150 });
            Assert.False(overQuota.Ok);
            Assert.Equal("ErridInBrand.Inv_GenTimes_ExceedLicenseQuota", overQuota.ErrorCode);

            var missingPrd = await biz.CreateGenTimesAsync(new InvGenTimes { Qty = 5, FlagMap = "1", ProductCode = "UNKNOWN" });
            Assert.False(missingPrd.Ok);
            Assert.Equal("ErridInBrand.Inv_GenTimes_ProductNotFound", missingPrd.ErrorCode);

            var ok = await biz.CreateGenTimesAsync(new InvGenTimes
            {
                Qty = 5, QRType = "PRODID", FlagMap = "1", FlagPIN = "1",
                ProductCode = "SP01", ProductionLotNo = "LOT-W3"
            });
            Assert.True(ok.Ok);
            Assert.Equal(5, await db.InventoryVerifiedIDs.CountAsync(x => x.ProductionLotNo == "LOT-W3"));
            var sum = await biz.GetTrademarkLicenseSummaryAsync();
            Assert.Equal(95, sum.RemainingQty);
        }
    }

    // ── Wave 3 (2/6): OS_PrdCenter_Mst_Spec ──────────────────────────────────

    [Fact]
    public async Task MstSpec_Guards_Duplicate_And_PartialUpdate_AntiWipe()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var bad = await biz.CreateMstSpecAsync(new OSPrdCenterMstSpec { SpecCode = "", SpecName = "X" });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_Spec_SpecCodeRequired", bad.ErrorCode);

            var c1 = await biz.CreateMstSpecAsync(new OSPrdCenterMstSpec
            {
                SpecCode = "SPEC-W3", SpecName = "Máy lọc nước W3",
                msp_BuyPrice = 3000000, msp_SellPrice = 4500000, Color = "Đen", DefaultUnitCode = "CAI"
            });
            Assert.True(c1.Ok);

            var dup = await biz.CreateMstSpecAsync(new OSPrdCenterMstSpec { SpecCode = "SPEC-W3", SpecName = "Trùng" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_Spec_Add_DuplicateSpecCode", dup.ErrorCode);

            // Partial update chỉ đổi SpecName -> không wipe msp_BuyPrice / msp_SellPrice / Color
            var upd = await biz.UpdateMstSpecAsync(c1.Data!.Id, new MstSpecPatch { SpecName = "Máy lọc nước W3 Pro" });
            Assert.True(upd.Ok);
            var s = await db.MstSpecs.AsNoTracking().FirstAsync(x => x.Id == c1.Data.Id);
            Assert.Equal("Máy lọc nước W3 Pro", s.SpecName);
            Assert.Equal(3000000, s.msp_BuyPrice);
            Assert.Equal(4500000, s.msp_SellPrice);
            Assert.Equal("Đen", s.Color);
        }
    }

    // ── Wave 3 (3/6 & 5/6): Mst_NNT Update & Detail ──────────────────────────

    [Fact]
    public async Task MstNNT_Validation_And_PartialUpdate_PreservesHiddenCols()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var badMst = await biz.CreateMstNNTAsync(new MstNNT { MST = "ABC", NNTFullName = "Test" });
            Assert.False(badMst.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_InvalidMST", badMst.ErrorCode);

            var badEmail = await biz.CreateMstNNTAsync(new MstNNT { MST = "0109998888", NNTFullName = "Test", ContactEmail = "bad" });
            Assert.False(badEmail.Ok);
            Assert.Equal("ErridInBrand.Mst_NNT_InvalidEmail", badEmail.ErrorCode);

            var created = await biz.CreateMstNNTAsync(new MstNNT
            {
                MST = "0109998888", NNTFullName = "Công ty W3",
                CANumber = "CA-999", CAOrg = "VNPT-CA", QtyLicense = 2500, LogoFilePath = "/img/w3.png"
            });
            Assert.True(created.Ok);

            // Partial update chỉ đổi NNTAddress -> KHÔNG wipe CANumber, CAOrg, QtyLicense, LogoFilePath
            var upd = await biz.UpdateMstNNTAsync(created.Data!.Id, new MstNNTPatch { NNTAddress = "Hà Nội mới" });
            Assert.True(upd.Ok);
            var n = await db.MstNNTs.AsNoTracking().FirstAsync(x => x.Id == created.Data.Id);
            Assert.Equal("Hà Nội mới", n.NNTAddress);
            Assert.Equal("CA-999", n.CANumber);
            Assert.Equal("VNPT-CA", n.CAOrg);
            Assert.Equal(2500, n.QtyLicense);
            Assert.Equal("/img/w3.png", n.LogoFilePath);
        }
    }

    // ── Wave 3 (4/6): Ord_OrderTemp/LoadPromotion ────────────────────────────

    [Fact]
    public async Task LoadPromotion_DateGuard_And_FlagMultiCalculation()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var badDate = await biz.CreatePromotionAsync(new PrmPromotion
            {
                PRMCode = "KM-BAD", PRMName = "Sai ngày",
                EffDTimeStart = "2026-12-31", EffDTimeEnd = "2026-01-01"
            });
            Assert.False(badDate.Ok);
            Assert.Equal("ErridInBrand.Prm_Promotion_InvalidDateRange", badDate.ErrorCode);

            var prm = await biz.CreatePromotionAsync(new PrmPromotion
            {
                PRMCodeSys = "PRMSYS.W3", PRMCode = "KM-W3", PRMName = "KM Wave 3",
                FlagMulti = "1", EffDTimeStart = "2026-01-01", EffDTimeEnd = "2026-12-31"
            });
            Assert.True(prm.Ok);

            var line = await biz.CreatePromotionProductAsync(new PrmPromotionProductPrdPrice
            {
                PRMCodeSys = "PRMSYS.W3", PRMCode = "KM-W3", ProductCode = "SP-W3",
                ProductName = "SP W3", RefType = "PRODUCT", RefCode = "SP-W3",
                Qty = 2, ValPrice = 100000, UPDc = 10000
            });
            Assert.True(line.Ok);

            var bundles = await biz.LoadOrderPromotionsAsync("KM-W3", null, "ACTIVE", orderQty: 5);
            Assert.Single(bundles);
            Assert.Single(bundles[0].Lines);
            // orderQty = 5, line.Qty = 2, FlagMulti = 1 => floor(5/2) = 2 lần giảm * 10,000 = 20,000
            Assert.Equal(20000m, bundles[0].Lines[0].TotalDiscount);
        }
    }

    // ── Wave 3 (6/6): Inv_InventoryVerifiedID ────────────────────────────────

    [Fact]
    public async Task VerifiedID_WarrantyActivation_And_OutOfAreaDetection()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.CreateVerifiedIDAsync(new InvInventoryVerifiedID
            {
                IDNo = "ID-W3-001", PIN = "654321", ProductCode = "PRD.W3",
                mma_AreaCode = "MB", mma_AreaName = "Miền Bắc"
            });
            Assert.True(created.Ok);

            var act = await biz.ActivateWarrantyVerifiedIDAsync(
                created.Data!.Id, "0912345678", "DL.MN", "Miền Nam", "1.2.3.4");
            Assert.True(act.Ok);
            Assert.NotNull(act.Data!.WarrantyDateStart);

            // Chặn kích hoạt lần 2
            var act2 = await biz.ActivateWarrantyVerifiedIDAsync(created.Data.Id, "0912345678", null, null, null);
            Assert.False(act2.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryVerifiedID_AlreadyActivated", act2.ErrorCode);

            // Kiểm tra cảnh báo lấn vùng
            var area = await biz.CheckAreaByVerifiedIDAsync("ID-W3-001", null);
            Assert.Single(area);
            Assert.True(area[0].IsOutOfArea);
        }
    }

    // ── Wave 4 (1/6): Mst_Product/Index Batch Stop/Active/Delete ─────────────

    [Fact]
    public async Task MstProduct_BatchStopActiveDelete_PreservesFieldsAndBlocksUsed()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var p1 = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "W4-SP1", ProductName = "SP Wave 4 Free",
                ProductGrpCode = "GRP.A", UnitCode = "CAI", UPSell = 99000, ProductImagePathList = "/img/w4.png"
            });
            var p2 = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "SERVICE", ProductCodeUser = "W4-DV1", ProductName = "DV Wave 4 Used",
                ProductGrpCode = "GRP.B", UnitCode = "GOI", UPSell = 500000, DTimeUsed = "2026-12-01 00:00:00"
            });
            Assert.True(p1.Ok && p2.Ok);

            var stop = await biz.BatchSetProductActiveAsync(new[] { p1.Data!.Id, p2.Data!.Id }, false, "test");
            Assert.True(stop.Ok);
            Assert.Equal(2, stop.Data);
            var check1 = await db.Products.AsNoTracking().FirstAsync(x => x.Id == p1.Data.Id);
            Assert.Equal("0", check1.FlagActive);
            Assert.Equal(99000m, check1.UPSell);
            Assert.Equal("/img/w4.png", check1.ProductImagePathList);

            var act = await biz.BatchSetProductActiveAsync(new[] { p1.Data.Id }, true, "test");
            Assert.True(act.Ok);
            Assert.Equal("1", (await db.Products.AsNoTracking().FirstAsync(x => x.Id == p1.Data.Id)).FlagActive);

            // Chặn xóa SP đã có DTimeUsed
            var delUsed = await biz.BatchDeleteProductsAsync(new[] { p2.Data.Id });
            Assert.False(delUsed.Ok);
            Assert.Equal("Mst_Product_Delete_AlreadyUsed", delUsed.ErrorCode);

            // Xóa SP chưa phát sinh giao dịch thành công
            var delFree = await biz.BatchDeleteProductsAsync(new[] { p1.Data.Id });
            Assert.True(delFree.Ok);
            Assert.Equal(1, delFree.Data);
        }
    }

    // ── Wave 4 (2/6): InvF_InventoryInDtl ────────────────────────────────────

    [Fact]
    public async Task InvFInventoryInDtl_Guards_PartialUpdate_ApproveIncrementsStock()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var prod = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "IN-SP1", ProductName = "SP Nhập Lô",
                ProductGrpCode = "GRP.A", UnitCode = "HOP", FlagLot = "1", QtyEffSt = 10
            });
            Assert.True(prod.Ok);

            // Guard bắt buộc LotNo khi FlagLot = 1
            var noLot = await biz.CreateInDtlAsync(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK-W4-001", ProductCode = prod.Data!.ProductCode!, Qty = 5, UPIn = 100000
            });
            Assert.False(noLot.Ok);
            Assert.Equal("InvF_InventoryInDtl_LotRequired", noLot.ErrorCode);

            var created = await biz.CreateInDtlAsync(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK-W4-001", ProductCode = prod.Data.ProductCode!,
                Qty = 5, UPIn = 100000, UPInDesc = 5000, LotNo = "LOT-2026-W4"
            });
            Assert.True(created.Ok);
            Assert.Equal(500000m, created.Data!.ValInvIn);
            Assert.Equal(25000m, created.Data.ValInDesc);
            Assert.Equal(475000m, created.Data.ValInAfterDesc);

            // Partial update chỉ đổi Qty -> giữ nguyên UPIn=100000 & UPInDesc=5000
            var upd = await biz.UpdateInDtlAsync(created.Data.Id, new InvInDtlPatch { Qty = 8 });
            Assert.True(upd.Ok);
            Assert.Equal(100000m, upd.Data!.UPIn);
            Assert.Equal(5000m, upd.Data.UPInDesc);
            Assert.Equal(760000m, upd.Data.ValInAfterDesc);

            // Duyệt phiếu nhập -> cộng tồn kho QtyEffSt (10 + 8 = 18)
            var appr = await biz.ApproveVoucherInAsync("PNK-W4-001");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data![0].IF_InvInStatusDtl);
            var prodAfter = await db.Products.AsNoTracking().FirstAsync(x => x.Id == prod.Data.Id);
            Assert.Equal(18m, prodAfter.QtyEffSt);
        }
    }

    // ── Wave 4 (3/6): Inv_InventoryBox ───────────────────────────────────────

    [Fact]
    public async Task InvInventoryBox_GenerateGuards_UpdateFlags_DeleteMappedBlocked()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var badZero = await biz.GenerateInventoryBoxesAsync("ORG001", "NET001", 0, null);
            Assert.False(badZero.Ok);
            Assert.Equal("Inv_InventoryBox_InvalidQty", badZero.ErrorCode);

            var badMax = await biz.GenerateInventoryBoxesAsync("ORG001", "NET001", 100001, null);
            Assert.False(badMax.Ok);
            Assert.Equal("ErroriNOSInBrand.Inv_GenTimesBox_AddX_InvalidQty", badMax.ErrorCode);

            var gen = await biz.GenerateInventoryBoxesAsync("ORG001", "NET001", 3, "Đợt W4");
            Assert.True(gen.Ok);
            Assert.Equal(3, gen.Data!.Count);

            var box1 = gen.Data[0];
            var upd = await biz.UpdateInventoryBoxAsync(box1.Id, new InventoryBoxPatch { FlagUsed = "1", FlagMap = "1" });
            Assert.True(upd.Ok);
            Assert.Equal("1", upd.Data!.FlagUsed);
            Assert.Equal("1", upd.Data.FlagMap);

            var delMapped = await biz.DeleteInventoryBoxAsync(box1.Id);
            Assert.False(delMapped.Ok);
            Assert.Equal("Inv_InventoryBox_AlreadyMapped", delMapped.ErrorCode);

            var delFree = await biz.DeleteInventoryBoxAsync(gen.Data[1].Id);
            Assert.True(delFree.Ok);
        }
    }

    // ── Wave 4 (4/6, 5/6, 6/6): Register (Create, CreateNetwork, CreateNetworkNoCreateOrg) ──

    [Fact]
    public async Task RegisterCreate_ValidatesAndCreatesNntNetworkUserOrder_AndPay()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var noTerms = await biz.RegisterCreateAsync(new RegisterCreateRequest
            {
                MST = "0109991112", NNTFullName = "Cty A", ContactName = "An", ContactEmail = "an@a.vn",
                Password = "password123", Repassword = "password123", AgreeTerms = false
            });
            Assert.False(noTerms.Ok);
            Assert.Equal("Register_MustAgreeTerms", noTerms.ErrorCode);

            var badDisc = await biz.RegisterCreateAsync(new RegisterCreateRequest
            {
                MST = "0109991112", NNTFullName = "Cty A", ContactName = "An", ContactEmail = "an@a.vn",
                Password = "password123", Repassword = "password123", DiscountCode = "FAKE99", AgreeTerms = true
            });
            Assert.False(badDisc.Ok);
            Assert.Equal("Register_InvalidDiscountCode", badDisc.ErrorCode);

            var ok = await biz.RegisterCreateAsync(new RegisterCreateRequest
            {
                MST = "0109991112", NNTFullName = "Cty CP Wave 4", ContactName = "Nguyễn An",
                ContactEmail = "an@wave4.vn", NNTMobile = "0912345678",
                PackageId = "PKG-PRO", PackagePrice = 6000000, Qty = 1,
                DLCode = "idocNet", DiscountCode = "IDOCNET10",
                Password = "password123", Repassword = "password123", AgreeTerms = true
            });
            Assert.True(ok.Ok);
            Assert.Equal(600000m, ok.Data!.Order.DiscountAmount);
            Assert.Equal(5400000m, ok.Data.Order.TotalCost);
            Assert.Equal("PENDING", ok.Data.Order.PaymentStatus);

            var paid = await biz.PayRegisterOrderAsync(ok.Data.Order.Id, "CASH");
            Assert.True(paid.Ok);
            Assert.Equal("PAID", paid.Data!.PaymentStatus);
            var nntAfter = await db.MstNNTs.AsNoTracking().FirstAsync(n => n.MST == "0109991112");
            Assert.Equal("APPROVE", nntAfter.RegisterStatus);
        }
    }

    [Fact]
    public async Task RegisterCreateNetwork_And_NoCreateOrg_EnforceUserAndNetworkGuards()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var seedReg = await biz.RegisterCreateAsync(new RegisterCreateRequest
            {
                MST = "0108887771", NNTFullName = "Cty Gốc", ContactName = "Bình",
                ContactEmail = "binh@goc.vn", Password = "password123", Repassword = "password123", AgreeTerms = true
            });
            Assert.True(seedReg.Ok);
            var existingNetId = seedReg.Data!.Network!.NetworkID;

            // User không tồn tại -> 404
            var missingUser = await biz.RegisterCreateNetworkAsync(new RegisterCreateNetworkRequest
            {
                UserCodeLogin = "ghost@nowhere.vn", MST = "0108887772", NNTFullName = "Cty 2",
                ContactName = "B", AgreeTerms = true
            });
            Assert.False(missingUser.Ok);
            Assert.Equal("Register_UserNotFound", missingUser.ErrorCode);

            // CreateNetwork hợp lệ -> sinh thêm MstNetwork mới
            var netBefore = await db.MstNetworks.CountAsync();
            var cn = await biz.RegisterCreateNetworkAsync(new RegisterCreateNetworkRequest
            {
                UserCodeLogin = "binh@goc.vn", MST = "0108887772", NNTFullName = "Cty Mạng Mới",
                ContactName = "Bình", NetworkName = "Mạng lưới 2", AgreeTerms = true
            });
            Assert.True(cn.Ok);
            Assert.Equal(netBefore + 1, await db.MstNetworks.CountAsync());

            // CreateNetworkNoCreateOrg với InosNetwork không tồn tại -> 404
            var missingNet = await biz.RegisterCreateNetworkNoCreateOrgAsync(new RegisterCreateNetworkNoOrgRequest
            {
                UserCodeLogin = "binh@goc.vn", InosNetwork = "NET_NOT_EXIST",
                MST = "0108887773", NNTFullName = "CN 3", ContactName = "Bình", AgreeTerms = true
            });
            Assert.False(missingNet.Ok);
            Assert.Equal("Register_NetworkNotFound", missingNet.ErrorCode);

            // CreateNetworkNoCreateOrg hợp lệ -> KHÔNG tạo thêm MstNetwork, chỉ tạo MstNNT + Order
            var netCountBeforeNoOrg = await db.MstNetworks.CountAsync();
            var noOrg = await biz.RegisterCreateNetworkNoCreateOrgAsync(new RegisterCreateNetworkNoOrgRequest
            {
                UserCodeLogin = "binh@goc.vn", InosNetwork = existingNetId,
                MST = "0108887773", NNTFullName = "Chi nhánh gắn mạng cũ", ContactName = "Bình", AgreeTerms = true
            });
            Assert.True(noOrg.Ok);
            Assert.Equal(netCountBeforeNoOrg, await db.MstNetworks.CountAsync());
            Assert.Equal(existingNetId, noOrg.Data!.Nnt.NetworkID);
        }
    }

    // ── Wave 3 Audit Fixes: Mst_NNT 72 cols + VerifiedID QR_PIN + MigrateSqliteAuto ──

    [Fact]
    public async Task Wave3AuditFixes_MstNNT72Cols_And_VerifiedID_QRPin_PreservedOnPartialUpdate()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var nnt = await biz.CreateMstNNTAsync(new MstNNT
            {
                MST = "0107778889", NNTFullName = "Cty Audit W3", MSTParent = "0100100001",
                DLCode = "DL.01", DealerType = "NPP", CANumber = "CA-999", CAOrg = "VNPT-CA",
                UserName = "admin@w3.vn", CTSPath = "/certs/w3.pfx", msio_OrderId = "ORD-99",
                ipmio_Status = "PAID", FunctionActionType = "UPDATE"
            });
            Assert.True(nnt.Ok);

            var upd = await biz.UpdateMstNNTAsync(nnt.Data!.Id, new MstNNTPatch { NNTAddress = "Số 1 Hà Nội" });
            Assert.True(upd.Ok);
            Assert.Equal("0100100001", upd.Data!.MSTParent);
            Assert.Equal("DL.01", upd.Data.DLCode);
            Assert.Equal("admin@w3.vn", upd.Data.UserName);
            Assert.Equal("/certs/w3.pfx", upd.Data.CTSPath);
            Assert.Equal("ORD-99", upd.Data.msio_OrderId);
            Assert.Equal("PAID", upd.Data.ipmio_Status);
            Assert.Equal("UPDATE", upd.Data.FunctionActionType);

            var vid = await biz.CreateVerifiedIDAsync(new InvInventoryVerifiedID
            {
                IDNo = "ID-QRPIN-01", PIN = "112233", QR_PIN = "https://inbrand.vn/v?id=ID-QRPIN-01&pin=112233"
            });
            Assert.True(vid.Ok);
            var vidUpd = await biz.UpdateVerifiedIDAsync(vid.Data!.Id, new InventoryVerifiedIDPatch { UserKCS = "KCS-01" });
            Assert.True(vidUpd.Ok);
            Assert.Equal("https://inbrand.vn/v?id=ID-QRPIN-01&pin=112233", vidUpd.Data!.QR_PIN);
        }
    }

    [Fact]
    public async Task MigrateSqliteAuto_Wave4_CreatesNewTablesAndWave3MissingColumns()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = """
                    CREATE TABLE "MstNNTs" ("Id" INTEGER PRIMARY KEY AUTOINCREMENT, "TenantOrgId" TEXT NOT NULL DEFAULT '', "MST" TEXT NOT NULL DEFAULT '', "NNTFullName" TEXT NOT NULL DEFAULT '');
                    CREATE TABLE "InvInventoryVerifiedIDs" ("Id" INTEGER PRIMARY KEY AUTOINCREMENT, "TenantOrgId" TEXT NOT NULL DEFAULT '', "IDNo" TEXT NOT NULL DEFAULT '');
                """;
                await cmd.ExecuteNonQueryAsync();
            }

            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
            await Seeder.MigrateSqliteAutoAsync(db);

            // Kiểm tra 5 bảng mới Wave 4 + cột mới Wave 3 trên bảng cũ
            db.InventoryInDtls.Add(new InvFInventoryInDtl { IF_InvInNo = "PNK-MIG", ProductCode = "SP1", Qty = 2 });
            db.InventoryBoxes.Add(new InvInventoryBox { BoxNo = "BOX-MIG", QR_BoxNo = "QR-MIG" });
            db.MstNetworks.Add(new MstNetwork { NetworkID = "NET-MIG", NetworkName = "Net Mig" });
            db.SysUsers.Add(new SysUser { UserCode = "mig@test.vn", UserName = "Mig User" });
            db.InosLicOrders.Add(new InosLicOrder { OrderNo = "ORD-MIG", MST = "0100000001" });
            db.MstNNTs.Add(new MstNNT { MST = "0100000001", NNTFullName = "Mig NNT", UserName = "u", CTSPath = "/c", msio_OrderId = "o", ipmio_Status = "s", FunctionActionType = "f" });
            db.InventoryVerifiedIDs.Add(new InvInventoryVerifiedID { IDNo = "ID-MIG", QR_PIN = "QRPIN-MIG" });
            await db.SaveChangesAsync();

            Assert.Equal(1, await db.InventoryInDtls.CountAsync());
            Assert.Equal(1, await db.InventoryBoxes.CountAsync());
            Assert.Equal(1, await db.MstNetworks.CountAsync());
            Assert.Equal(1, await db.SysUsers.CountAsync());
            Assert.Equal(1, await db.InosLicOrders.CountAsync());
        }
    }

    // ── Wave 4 Audit Queue Fixes: InDtl UnitCode, InvBox FlagUsed, MstNNT/Register MVC POST ──

    [Fact]
    public async Task Wave4AuditFixes_InDtlUnitGuard_BoxFlagUsedGuard_And_MvcCheckboxFormPost()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCodeUser = "AU-SP1", ProductName = "SP Audit W4",
                ProductGrpCode = "GRP.A", UnitCode = "THUNG", QtyEffSt = 50
            });

            // Guard UserQty < 0 / UserPrice < 0 & UnitCode mismatch
            var badUserPrice = await biz.CreateInDtlAsync(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK-AU1", ProductCode = "AU-SP1", Qty = 2, UPIn = 1000, UserPrice = -5
            });
            Assert.False(badUserPrice.Ok);
            Assert.Equal("InvF_InventoryInDtl_InvalidQty", badUserPrice.ErrorCode);

            var badUnit = await biz.CreateInDtlAsync(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK-AU1", ProductCode = "AU-SP1", UnitCode = "CAI", Qty = 2, UPIn = 1000
            });
            Assert.False(badUnit.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", badUnit.ErrorCode);

            var okIn = await biz.CreateInDtlAsync(new InvFInventoryInDtl
            {
                IF_InvInNo = "PNK-AU1", ProductCode = "AU-SP1", UnitCode = "THUNG", Qty = 2, UPIn = 1000, InvCodeIn = "KHO.HN", Price = 1200
            });
            Assert.True(okIn.Ok);
            Assert.Equal("KHO.HN", okIn.Data!.InvCodeIn);
            Assert.Equal(1200m, okIn.Data.Price);
            Assert.False(string.IsNullOrWhiteSpace(okIn.Data.LogLUDTime));

            // Guard Inv_InventoryBox_UpdateFlagUsed_InvalidFlagUsed khi đã in (FlagUsed=1)
            var boxes = await biz.GenerateInventoryBoxesAsync("ORG001", "NET001", 1, "Audit");
            Assert.True(boxes.Ok);
            var b1 = await biz.UpdateInventoryBoxAsync(boxes.Data![0].Id, new InventoryBoxPatch { FlagUsed = "1" });
            Assert.True(b1.Ok);
            var rePrint = await biz.UpdateInventoryBoxAsync(boxes.Data[0].Id, new InventoryBoxPatch { FlagUsed = "1" });
            Assert.False(rePrint.Ok);
            Assert.Equal("Inv_InventoryBox_UpdateFlagUsed_InvalidFlagUsed", rePrint.ErrorCode);

            // MVC Form POST Mst_NNT/Update bỏ tick FlagActive (hidden "0" gửi lên) -> lưu FlagActive = "0"
            var nnt = await biz.CreateMstNNTAsync(new MstNNT { MST = "0105556667", NNTFullName = "Cty Checkbox", FlagActive = "1" });
            Assert.True(nnt.Ok);
            var nntCtrl = new MiniStamp.Controllers.Mst_NNTController(db, biz)
            {
                TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
                    new Microsoft.AspNetCore.Http.DefaultHttpContext(),
                    new FakeTempDataProvider()),
                ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext
                {
                    HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                    {
                        Request = { Form = new Microsoft.AspNetCore.Http.FormCollection(new Dictionary<string, Microsoft.Extensions.Primitives.StringValues> { ["FlagActive"] = "0" }) }
                    }
                }
            };
            await nntCtrl.Update(nnt.Data!.Id, new MstNNTPatch { NNTFullName = "Cty Checkbox Updated" });
            var nntDb = await db.MstNNTs.AsNoTracking().FirstAsync(x => x.Id == nnt.Data.Id);
            Assert.Equal("0", nntDb.FlagActive);
            Assert.Equal("Cty Checkbox Updated", nntDb.NNTFullName);

            // MVC POST RegisterController.Create với AgreeTerms = true
            var regCtrl = new MiniStamp.Controllers.RegisterController(db, biz)
            {
                TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
                    new Microsoft.AspNetCore.Http.DefaultHttpContext(),
                    new FakeTempDataProvider())
            };
            await regCtrl.Create(new RegisterCreateRequest
            {
                MST = "0105556668", NNTFullName = "Cty Reg MVC", ContactName = "Hải",
                ContactEmail = "hai@regmvc.vn", Password = "password123", Repassword = "password123",
                DLCode = "idocNet", AgreeTerms = true
            });
            Assert.True(await db.MstNNTs.AnyAsync(x => x.MST == "0105556668"));
            var ord = await db.InosLicOrders.FirstAsync(o => o.MST == "0105556668");
            Assert.Equal("Chờ thanh toán", ord.PaymentStatusDesc);
            Assert.Equal("PENDING", ord.Status);
        }
    }

    // ── Wave 5 (2/6): Mst_Inventory ──────────────────────────────────────────

    [Fact]
    public async Task MstInventory_Guards_Hierarchy_PartialUpdate_And_DeleteGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var emptyCode = await biz.CreateInventoryAsync(new MstInventory { InvCode = "", InvName = "Kho" });
            Assert.False(emptyCode.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_Create_InvalidInvCode", emptyCode.ErrorCode);

            var emptyName = await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.1", InvName = "" });
            Assert.False(emptyName.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_Create_InvalidInvName", emptyName.ErrorCode);

            var missingParent = await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.1", InvName = "Kho 1", InvCodeParent = "NOPE" });
            Assert.False(missingParent.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", missingParent.ErrorCode);

            var parent = await biz.CreateInventoryAsync(new MstInventory
            {
                InvCode = "KHO.TW", InvName = "Kho Tổng", InvType = "KHOTP", InvLevelType = "TW",
                InvAddress = "Hà Nội", GLNCode = "8930001", FlagIn_Out = "1", FlagActive = "1"
            });
            Assert.True(parent.Ok);
            Assert.Equal("001", parent.Data!.InvBUCode);

            var child = await biz.CreateInventoryAsync(new MstInventory
            {
                InvCode = "KHO.CN1", InvName = "Kho Chi nhánh 1", InvCodeParent = "KHO.TW", InvType = "KHOBAN", InvLevelType = "CN"
            });
            Assert.True(child.Ok);
            Assert.Equal(2, child.Data!.InvLevel);
            Assert.Equal("001.001", child.Data.InvBUCode);

            var dup = await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.CN1", InvName = "Trùng" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_CheckDB_InventoryExist", dup.ErrorCode);

            // Partial update chỉ đổi InvContactName -> KHÔNG wipe InvAddress / GLNCode / FlagIn_Out
            var upd = await biz.UpdateInventoryAsync(parent.Data.Id, new MstInventoryPatch { InvContactName = "Nguyễn A" });
            Assert.True(upd.Ok);
            Assert.Equal("Hà Nội", upd.Data!.InvAddress);
            Assert.Equal("8930001", upd.Data.GLNCode);
            Assert.Equal("1", upd.Data.FlagIn_Out);

            // Kho cha còn kho con -> không cho xóa
            var delParent = await biz.DeleteInventoryAsync(parent.Data.Id);
            Assert.False(delParent.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_Delete", delParent.ErrorCode);
        }
    }

    // ── Wave 5 (3/6): Mst_KDE ────────────────────────────────────────────────

    [Fact]
    public async Task MstKde_Guards_SelectListRefNo_Duplicate_And_PartialUpdate()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var badCode = await biz.CreateKdeAsync(new MstKde { KDECode = "", KDEDesc = "Mô tả" });
            Assert.False(badCode.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_Create_InvalidKDECode", badCode.ErrorCode);

            var badDesc = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE1", KDEDesc = "" });
            Assert.False(badDesc.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_Create_InvalidKDEDesc", badDesc.ErrorCode);

            var badSelect = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE1", KDEDesc = "Chọn", DataType = "SELECTLIST", RefNoList = "" });
            Assert.False(badSelect.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_Create", badSelect.ErrorCode);

            var badFlag = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE1", KDEDesc = "Test", FlagList = "X" });
            Assert.False(badFlag.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_Create_InvalidFlagList", badFlag.ErrorCode);

            var created = await biz.CreateKdeAsync(new MstKde
            {
                KDECode = "KDE_LO", KDEDesc = "Số lô", DataType = "SELECTLIST", RefNoList = "A;B;C",
                FlagList = "1", FlagQuery = "1", APIsLink = "/api/v1/kdes"
            });
            Assert.True(created.Ok);

            var dup = await biz.CreateKdeAsync(new MstKde { KDECode = "KDE_LO", KDEDesc = "Trùng" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_KDE_CheckDB_MstKDEExist", dup.ErrorCode);

            var upd = await biz.UpdateKdeAsync(created.Data!.Id, new MstKdePatch { KDEDesc = "Số lô cập nhật" });
            Assert.True(upd.Ok);
            Assert.Equal("A;B;C", upd.Data!.RefNoList);
            Assert.Equal("/api/v1/kdes", upd.Data.APIsLink);
            Assert.Equal("1", upd.Data.FlagList);
        }
    }

    // ── Wave 5 (4/6): Mst_CTE ────────────────────────────────────────────────

    [Fact]
    public async Task MstCte_Guards_TemplateRequired_Duplicate_And_PartialUpdate()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var badCode = await biz.CreateCteAsync(new MstCte { CTECode = "", CTEDesc = "D" });
            Assert.False(badCode.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_Create_InvalidCTECode", badCode.ErrorCode);

            var badTpl = await biz.CreateCteAsync(new MstCte { CTECode = "CTE.1", CTEDesc = "Mô tả", TplVECode = "" });
            Assert.False(badTpl.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_Create_InvalidTplVECode", badTpl.ErrorCode);

            var created = await biz.CreateCteAsync(new MstCte
            {
                CTECode = "CTE.TEST", CTEDesc = "Sự kiện kiểm định", TplVECode = "TPLVE01",
                APIsLink = "/api/v1/trace", mtve_TplVEDetail = "Chi tiết mẫu"
            });
            Assert.True(created.Ok);

            var dup = await biz.CreateCteAsync(new MstCte { CTECode = "CTE.TEST", CTEDesc = "Trùng", TplVECode = "TPLVE01" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_CTE_CheckDB_MstCTEExist", dup.ErrorCode);

            var upd = await biz.UpdateCteAsync(created.Data!.Id, new MstCtePatch { CTEDesc = "Sự kiện KCS mới" });
            Assert.True(upd.Ok);
            Assert.Equal("TPLVE01", upd.Data!.TplVECode);
            Assert.Equal("/api/v1/trace", upd.Data.APIsLink);
            Assert.Equal("Chi tiết mẫu", upd.Data.mtve_TplVEDetail);
        }
    }

    // ── Wave 5 (5/6): Mst_CustomerType ───────────────────────────────────────

    [Fact]
    public async Task MstCustomerType_Guards_Duplicate_PartialUpdate_And_DeleteInUseBlocked()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var badCode = await biz.CreateCustomerTypeAsync(new MstCustomerType { CustomerType = "", CustomerTypeName = "A" });
            Assert.False(badCode.Ok);
            Assert.Equal("ErrProductCenter.Mst_CustomerType_Create_InvalidCustomerType", badCode.ErrorCode);

            var badName = await biz.CreateCustomerTypeAsync(new MstCustomerType { CustomerType = "VIP", CustomerTypeName = "" });
            Assert.False(badName.Ok);
            Assert.Equal("ErrProductCenter.Mst_CustomerType_Create_InvalidOrganName", badName.ErrorCode);

            var created = await biz.CreateCustomerTypeAsync(new MstCustomerType
            {
                CustomerType = "VIP", CustomerTypeName = "Khách hàng VIP", CustomerTypeDesc = "Ưu tiên"
            });
            Assert.True(created.Ok);

            var dup = await biz.CreateCustomerTypeAsync(new MstCustomerType { CustomerType = "VIP", CustomerTypeName = "Trùng" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.Mst_CustomerType_CheckDB_OrganExist", dup.ErrorCode);

            var upd = await biz.UpdateCustomerTypeAsync(created.Data!.Id, new MstCustomerTypePatch { CustomerTypeName = "Khách hàng VIP Pro" });
            Assert.True(upd.Ok);
            Assert.Equal("Ưu tiên", upd.Data!.CustomerTypeDesc);

            // Gán Customer dùng CustomerType=VIP -> chặn xóa
            await biz.ValidateAndCreateCustomerAsync(new MstCustomer
            {
                CustomerCode = "KH-VIP1", CustomerName = "Nguyễn VIP", CustomerType = "VIP"
            });
            var delInUse = await biz.DeleteCustomerTypeAsync(created.Data.Id);
            Assert.False(delInUse.Ok);
            Assert.Equal("ErrProductCenter.Mst_CustomerType_Delete", delInUse.ErrorCode);
        }
    }

    // ── Wave 5 (1/6 & 6/6): Mst_Product Create/Update/Detail & InvF_InventoryOut Full ──

    [Fact]
    public async Task InvOutFull_WarehouseGuard_RollbackOnBadDetail_And_ApproveDeductsStock()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCode = "PRD.W5", ProductCodeUser = "W5SP",
                ProductName = "Phân bón W5", ProductGrpCode = "GRP.A", UnitCode = "BAO", UPSell = 200000
            });
            await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.OK", InvName = "Kho Bán", FlagActive = "1", FlagIn_Out = "1" });
            await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.LOCK", InvName = "Kho Lỗi", FlagActive = "1", FlagIn_Out = "0" });

            // Kho không cho phép nhập/xuất (FlagIn_Out = 0) -> 400
            var badWh = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PXK-W5-BAD", InvCodeOut = "KHO.LOCK" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.W5", UnitCode = "BAO", Qty = 2, QtyInv = 10, UPOut = 200000 }]
            });
            Assert.False(badWh.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvCodeActualNotFound", badWh.ErrorCode);

            // Rollback master nếu detail bị lỗi (vượt tồn)
            var badDtl = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PXK-W5-RB", InvCodeOut = "KHO.OK" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.W5", UnitCode = "BAO", Qty = 50, QtyInv = 10, UPOut = 200000 }]
            });
            Assert.False(badDtl.Ok);
            Assert.False(await db.InventoryOuts.AnyAsync(x => x.IF_InvOutNo == "PXK-W5-RB"));

            // Tạo & duyệt xuất kho ngay -> APPROVE + trừ tồn QtyInv (100 - 15 = 85)
            var fullOk = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PXK-W5-01", InvCodeOut = "KHO.OK", InvOutType = "XUATBAN" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.W5", UnitCode = "BAO", Qty = 15, QtyInv = 100, QtyTotalOK = 100, UPOut = 200000, UPOutDesc = 10000 }],
                ApproveNow = true
            });
            Assert.True(fullOk.Ok);
            Assert.Equal("APPROVE", fullOk.Data!.Master.IF_InvOutStatus);
            Assert.Equal(2850000m, fullOk.Data.Master.TotalValOutAfterDesc);
            Assert.Equal(85m, fullOk.Data.Details[0].QtyInv);
            Assert.Equal(85m, fullOk.Data.Details[0].QtyTotalOK);
        }
    }

    [Fact]
    public async Task MigrateSqliteAuto_Wave5_CreatesNewTablesAndW4AuditColumns()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = """
                    CREATE TABLE "InvFInventoryInDtls" ("Id" INTEGER PRIMARY KEY AUTOINCREMENT, "TenantOrgId" TEXT NOT NULL DEFAULT '', "IF_InvInNo" TEXT NOT NULL DEFAULT '', "ProductCode" TEXT NOT NULL DEFAULT '');
                    CREATE TABLE "SysUsers" ("Id" INTEGER PRIMARY KEY AUTOINCREMENT, "TenantOrgId" TEXT NOT NULL DEFAULT '', "UserCode" TEXT NOT NULL DEFAULT '', "UserName" TEXT NOT NULL DEFAULT '');
                    CREATE TABLE "InosLicOrders" ("Id" INTEGER PRIMARY KEY AUTOINCREMENT, "TenantOrgId" TEXT NOT NULL DEFAULT '', "OrderNo" TEXT NOT NULL DEFAULT '');
                """;
                await cmd.ExecuteNonQueryAsync();
            }

            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
            await Seeder.MigrateSqliteAutoAsync(db);

            db.MstInventories.Add(new MstInventory { InvCode = "KHO.MIG", InvName = "Kho Migration" });
            db.MstKDEs.Add(new MstKde { KDECode = "KDE_MIG", KDEDesc = "KDE Migration" });
            db.MstCTEs.Add(new MstCte { CTECode = "CTE.MIG", CTEDesc = "CTE Migration", TplVECode = "TPLVE01" });
            db.MstCustomerTypes.Add(new MstCustomerType { CustomerType = "CT_MIG", CustomerTypeName = "KH Migration" });
            db.InventoryInDtls.Add(new InvFInventoryInDtl { IF_InvInNo = "PNK-MIG2", ProductCode = "SP1", InvCodeIn = "KHO.MIG", Price = 500, LogLUDTime = "2026-01-01" });
            db.SysUsers.Add(new SysUser { UserCode = "u@mig.vn", UserName = "U", Avatar = "/a.png", CustomerCode = "KH01", mo_OrganCode = "ORG1" });
            db.InosLicOrders.Add(new InosLicOrder { OrderNo = "ORD-MIG2", PaymentStatusDesc = "Chờ", Status = "PENDING", CreateDTime = "2026-01-01" });
            await db.SaveChangesAsync();

            Assert.Equal(1, await db.MstInventories.CountAsync());
            Assert.Equal(1, await db.MstKDEs.CountAsync());
            Assert.Equal(1, await db.MstCTEs.CountAsync());
            Assert.Equal(1, await db.MstCustomerTypes.CountAsync());
        }
    }
}

internal sealed class FakeTempDataProvider : Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(Microsoft.AspNetCore.Http.HttpContext context) => new Dictionary<string, object>();
    public void SaveTempData(Microsoft.AspNetCore.Http.HttpContext context, IDictionary<string, object> values) { }
}
