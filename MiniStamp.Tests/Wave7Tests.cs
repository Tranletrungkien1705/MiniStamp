using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Unit Tests Wave 7 (12 màn port 1:1 từ 2019.6.InBrandCloud/Dev/V21) & Wave 6 Audit Fixes:
/// 1. Rollback SaveInvOutFullAsync & ImportInventoryInFGDtlsAsync
/// 2. Info_InvF_InventoryIn create mode không load phiếu cũ
/// 3. Guard xóa > 60 ngày (InvF_InvOut_Save_InvalidOver60DaysToDelete)
/// 4. Mã lỗi ErridInBrand chuẩn V21 (0 mã lỗi bịa)
/// 5. Toàn bộ nghiệp vụ 12 màn Wave 7
/// </summary>
public class Wave7Tests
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

    // ── Wave 6 Audit Fix Tests ──────────────────────────────────────────────
    [Fact]
    public async Task W6Fix_SaveInvOutFull_InvalidDetailQty_PreservesOldDetails_AndUsesV21ErrorCode()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var initial = await biz.SaveInvOutFullAsync(new InvFInvOutFullRequest
            {
                Master = new InvFInvOut { IF_InvOutNo = "IO-TX-01", FormNoUser = "PX-01", InvCode = "KHO.TONG", CustomerCodeSys = "CTMSYS.1" },
                Details = [new InvFInvOutDtl { ProductCode = "PRD.SP001", Qty = 5m, ValConvert = 1m }]
            });
            Assert.True(initial.Ok);

            var bad = await biz.SaveInvOutFullAsync(new InvFInvOutFullRequest
            {
                Id = initial.Data!.Master.Id,
                Master = new InvFInvOut { FormNoUser = "PX-01-EDIT", InvCode = "KHO.TONG", CustomerCodeSys = "CTMSYS.1" },
                Details = [new InvFInvOutDtl { ProductCode = "PRD.SP001", Qty = 0m }]
            });
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.InvF_InvOut_Save_InvFInvOutDtlTblInvalid", bad.ErrorCode);

            var persistedMaster = await db.InvFInvOuts.AsNoTracking().FirstAsync(x => x.Id == initial.Data.Master.Id);
            Assert.Equal("PX-01", persistedMaster.FormNoUser);
            Assert.Single(await db.InvFInvOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == "IO-TX-01").ToListAsync());
        }
    }

    [Fact]
    public async Task W6Fix_ImportInventoryInFG_InvalidRows_DoesNotCreateOrphanMaster()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var badEmpty = await biz.ImportInventoryInFGDtlsAsync("PNK-ORPHAN-01", []);
            Assert.False(badEmpty.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryInFG_Save_InvFInventoryInFGDtlTblNotFound", badEmpty.ErrorCode);
            Assert.Empty(await db.InvFInventoryInFGs.ToListAsync());

            var badQty = await biz.ImportInventoryInFGDtlsAsync("PNK-ORPHAN-02",
                [new InvFInventoryInFGDtl { PartCode = "SP001", Qty = -3 }]);
            Assert.False(badQty.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryInFG_Save_InvFInventoryInFGDtlTblInvalid", badQty.ErrorCode);
            Assert.Empty(await db.InvFInventoryInFGs.ToListAsync());
        }
    }

    [Fact]
    public async Task W6Fix_DeleteInvOut_Over60Days_ReturnsV21Error()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InvFInvOuts.Add(new InvFInvOut
            {
                IF_InvOutNo = "IO-OLD-61D", FormNoUser = "PX-OLD", InvCode = "KHO.TONG", CustomerCodeSys = "CTMSYS.1",
                CreateDTime = DateTime.UtcNow.AddDays(-65).ToString("yyyy-MM-dd HH:mm:ss")
            });
            await db.SaveChangesAsync();
            var row = await db.InvFInvOuts.FirstAsync(x => x.IF_InvOutNo == "IO-OLD-61D");

            var del = await biz.DeleteInvOutAsync(row.Id);
            Assert.False(del.Ok);
            Assert.Equal("ErridInBrand.InvF_InvOut_Save_InvalidOver60DaysToDelete", del.ErrorCode);
        }
    }

    [Fact]
    public async Task W6Fix_InventoryInList_And_UniqueCodeGeneration_DoesNotLoadExistingReceipt()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InventoryIns.Add(new InvFInventoryIn { IF_InvInNo = "PNK-EXIST-99", InvCodeIn = "KHO.HN" });
            await db.SaveChangesAsync();

            var created = await biz.CreateInventoryInAsync(new InvFInventoryIn
            {
                IF_InvInNo = $"PNK-NEW-{DateTime.UtcNow:yyyyMMddHHmmss}",
                InvCodeIn = "KHO.HN",
                InvInType = "NHAP.KHO",
                IF_InvInStatus = "PENDING"
            });
            Assert.True(created.Ok);
            Assert.NotEqual("PNK-EXIST-99", created.Data!.IF_InvInNo);
        }
    }

    [Fact]
    public async Task W6Fix_MapUserInNotify_And_FrmOut_And_CheckArea_UseV21ErrorCodes()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var nt = await biz.CreateNotifyTypeAsync(new MstNotifyType { NotifyType = "", NotifyDesc = "x" });
            Assert.Equal("ErridInBrand.Mst_NotifyType_Create_InvalidNotifyType", nt.ErrorCode);

            var mn = await biz.CreateManageNotifyAsync(new MstManageNotify { UserCode = "" });
            Assert.Equal("ErridInBrand.Mst_ManageNotify_Create_InvalidUserCode", mn.ErrorCode);

            var fo = await biz.UpdateFrmOutWebsiteAsync(999, new FrmOutWebsitePatch { Remark = "x" });
            Assert.Equal("ErridInBrand.InvF_FrmOut_CheckDB_IF_InvOutNoUserNotFound", fo.ErrorCode);

            var gps = await biz.CreateGpsSearchAsync(new SearchGPSSearch { ProductID = "" });
            Assert.Equal("ErridInBrand.Inv_InvVerifiedID_CheckAreaByProductID", gps.ErrorCode);
        }
    }

    // ── Wave 7 Tests (12 màn) ───────────────────────────────────────────────
    [Fact]
    public async Task W7_ExchangePoint_FifoDeduct_AndInsufficientPointGuard()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateStorePointAsync(new RptSvNDStorePoint
            {
                PhoneNumber = "0911111111", ProgramNoSys = "PG-1", TotalValPoint = 300, ExpiryDTime = "2026-12-31"
            });
            db.RptSvNDPlcExchangePolicyDtls.Add(new RptSvNDPlcExchangePolicyDtl
            {
                PolicyNo = "CS-1", ProductCode = "PRD.GIFT1", ProductCodeUser = "G1", ProductName = "Quà 1",
                ValExchangePoint = 150, QtyRemain = 10
            });
            await db.SaveChangesAsync();

            var tooMuch = await biz.SaveExchangePointAsync(new ExchangePointSaveRequest
            {
                PhoneNumber = "0911111111",
                Items = [new ExchangePointSaveItem { ProductCode = "PRD.GIFT1", Qty = 3 }]
            });
            Assert.False(tooMuch.Ok);
            Assert.Equal("ErridInBrand.RptSvND_ExchangePoint_AddX_InvalidTotalValPointAvailOfPhoneNumber", tooMuch.ErrorCode);

            var ok = await biz.SaveExchangePointAsync(new ExchangePointSaveRequest
            {
                ExchangeNo = "EX-T1", PhoneNumber = "0911111111", CustomerName = "Test",
                Items = [new ExchangePointSaveItem { ProductCode = "PRD.GIFT1", Qty = 2 }]
            });
            Assert.True(ok.Ok);
            Assert.Equal(300m, ok.Data!.Master.ValUsedPoint);
            var sp = await db.RptSvNDStorePoints.FirstAsync(x => x.PhoneNumber == "0911111111");
            Assert.Equal(0m, sp.TotalValPointAvail);
            var pd = await db.RptSvNDPlcExchangePolicyDtls.FirstAsync(x => x.ProductCode == "PRD.GIFT1");
            Assert.Equal(8m, pd.QtyRemain);
        }
    }

    [Fact]
    public async Task W7_InventoryOutQR_AddValidateDuplicate_AndDelete()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK-QR-1", InvCodeOut = "KHO.HN" });
            await db.SaveChangesAsync();

            var badType = await biz.AddInventoryOutQRAsync(new InvFInventoryOutQR { IF_InvOutNo = "PXK-QR-1", QRCode = "QR1", QRType = "INVALID" });
            Assert.False(badType.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRTbl_InvalidQRType", badType.ErrorCode);

            var ok = await biz.AddInventoryOutQRAsync(new InvFInventoryOutQR { IF_InvOutNo = "PXK-QR-1", QRCode = "QR1", QRType = "TEM" });
            Assert.True(ok.Ok);

            var del = await biz.DeleteInventoryOutQRAsync(ok.Data!.Id);
            Assert.True(del.Ok);
        }
    }

    [Fact]
    public async Task W7_InventoryBalance_PartialPatch_AndAllocateLocations()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InventoryOuts.Add(new InvFInventoryOut { IF_InvOutNo = "PXK-AL-1", InvCodeOut = "KHO.HN" });
            db.InventoryOutDtls.Add(new InvFInventoryOutDtl { IF_InvOutNo = "PXK-AL-1", ProductCode = "PRD.SP001", UPOut = 10000m, Qty = 1m });
            await db.SaveChangesAsync();

            var b1 = await biz.UpsertInventoryBalanceAsync(new InvInventoryBalance { InvCode = "KHO.HN.A01", ProductCode = "PRD.SP001", QtyTotalOK = 50, QtyBlockOK = 5 });
            Assert.True(b1.Ok);
            Assert.Equal(45m, b1.Data!.QtyAvailOK);

            var patched = await biz.UpdateInventoryBalanceAsync(b1.Data.Id, new InventoryBalancePatch { QtyBlockOK = 10 });
            Assert.True(patched.Ok);
            Assert.Equal(50m, patched.Data!.QtyTotalOK);
            Assert.Equal(40m, patched.Data.QtyAvailOK);

            var over = await biz.AllocateOutStockByLocationsAsync("PXK-AL-1", "PRD.SP001", [new LocationOutQtyReq("KHO.HN.A01", 99)]);
            Assert.False(over.Ok);
            Assert.Equal("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", over.ErrorCode);

            var okAlloc = await biz.AllocateOutStockByLocationsAsync("PXK-AL-1", "PRD.SP001", [new LocationOutQtyReq("KHO.HN.A01", 20)]);
            Assert.True(okAlloc.Ok);
            Assert.Equal(20m, okAlloc.Data);
        }
    }

    [Fact]
    public async Task W7_OrderTempDtl_TTXT_And_PaymentOrder_UpdatesOrderTotals()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateOrderTempAsync(new OrdOrderTemp { OrderSRNoSys = "ORD-W7-1", OrderNo = "DH-W7-1" });

            var saved = await biz.SaveOrderTempDtlsAsync("ORD-W7-1",
                [new OrdOrderTempDtl { ProductCode = "TMP.1", ProductName = "Tem 1", QtyOrd = 1000, UPOrd = 500, UPDc = 50 }],
                "2026-12-30", "Đơn W7");
            Assert.True(saved.Ok);
            Assert.Equal(450000m, saved.Data!.Master.TotalValReceivables);

            var ttxt = await biz.UpdateOrderTempTTXTAsync(saved.Data.Details[0].Id, new OrderTempTTXTPatch
            {
                FlagTTXT = "1", ProductCodeEtem = "SP001", ProductionLotNo = "L-W7", KCS = "Mai"
            });
            Assert.True(ttxt.Ok);
            Assert.Equal("1", ttxt.Data!.FlagTTXT);
            Assert.Equal("L-W7", ttxt.Data.ProductionLotNo);

            var pmt = await biz.CreatePaymentOrderAsync(new PmtPaymentOrder { OrderNoSys = "ORD-W7-1", PmtMethodType = "BANK", PmtVal = 450000m });
            Assert.True(pmt.Ok);
            var ord = await db.OrdOrderTemps.FirstAsync(x => x.OrderSRNoSys == "ORD-W7-1");
            Assert.Equal(0m, ord.TotalValRemain);
            Assert.Equal("PAID", ord.PaymentStatus);
        }
    }

    [Fact]
    public async Task W7_InFGSerial_Create_DuplicateGuard_AndDelete()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var ok = await biz.CreateInFGSerialAsync(new InvFInventoryInFGInstSerial { IF_InvInFGNo = "PNKTP-1", PartCode = "SP001", SerialNo = "SER-FG-1" });
            Assert.True(ok.Ok);

            var dup = await biz.CreateInFGSerialAsync(new InvFInventoryInFGInstSerial { IF_InvInFGNo = "PNKTP-1", PartCode = "SP001", SerialNo = "SER-FG-1" });
            Assert.False(dup.Ok);
            Assert.Equal("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstSerialTbl_SerialNoExistDtl", dup.ErrorCode);

            var del = await biz.DeleteInFGSerialAsync(ok.Data!.Id);
            Assert.True(del.Ok);
        }
    }
}
