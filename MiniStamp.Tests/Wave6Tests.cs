using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>
/// Unit Tests Wave 6 (12 màn port 1:1 từ 2019.6.InBrandCloud/Dev/V21):
/// Map_UserInNotifyType, InvF_FrmOut_GetViewWebsite, InvF_InvOut, InvF_InvOut_Info,
/// InvF_InventoryOutFG/Approve, InvF_InventoryInFG/ImportExcel, InventoryIn Info + InstSerial,
/// Inv_InventoryVerifiedID CheckAreaByProductID + BindData, Ord_OrderTemp, Mst_Customer AdditionalInformation.
/// </summary>
public class Wave6Tests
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

    [Fact]
    public async Task MapUserInNotifyType_UpsertMatrix_AndCascadeDelete()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var nt = await biz.CreateNotifyTypeAsync(new MstNotifyType { NotifyType = "WARRANTY_ALERT", NotifyDesc = "Cảnh báo BH", DefaultActive = "1" });
            Assert.True(nt.Ok);
            var u = await biz.CreateManageNotifyAsync(new MstManageNotify { UserCode = "kien@ministamp.vn", UserName = "Kiên" });
            Assert.True(u.Ok);

            var save1 = await biz.SaveUserNotifyMatrixAsync([new MapUserNotifyPair("kien@ministamp.vn", "WARRANTY_ALERT", "1")], "test");
            Assert.True(save1.Ok);
            Assert.Equal(1, save1.Data);
            Assert.Equal("1", (await db.MapUserInNotifyTypes.FirstAsync()).FlagNotify);

            var save2 = await biz.SaveUserNotifyMatrixAsync([new MapUserNotifyPair("kien@ministamp.vn", "WARRANTY_ALERT", "0")], "test");
            Assert.True(save2.Ok);
            Assert.Equal("0", (await db.MapUserInNotifyTypes.FirstAsync()).FlagNotify);

            var del = await biz.DeleteNotifyTypeAsync(nt.Data!.Id);
            Assert.True(del.Ok);
            Assert.Empty(await db.MapUserInNotifyTypes.ToListAsync());
        }
    }

    [Fact]
    public async Task FrmOutWebsite_PartialUpdate_PreservesColumns_AndApprove()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var c = await biz.CreateFrmOutWebsiteAsync(new InvFFrmOutGetViewWebsite
            {
                IF_FONo = "FO-001", IF_InvOutNoUser = "PX-001", iffod_ProductCodeUser = "SP001",
                iffod_Qty = 10, mp_ValConvert = 0.02m, LicensePlates = "29C-889.12",
                mc_CustomerName = "Minh Phát", MarketAreaCode = "MB", FlagExist = "1"
            });
            Assert.True(c.Ok);

            var bad = await biz.CreateFrmOutWebsiteAsync(new InvFFrmOutGetViewWebsite { iffod_Qty = 0 });
            Assert.False(bad.Ok);

            var upd = await biz.UpdateFrmOutWebsiteAsync(c.Data!.Id, new FrmOutWebsitePatch { Remark = "Đã kiểm tra" });
            Assert.True(upd.Ok);
            Assert.Equal("29C-889.12", upd.Data!.LicensePlates);
            Assert.Equal("Minh Phát", upd.Data.mc_CustomerName);

            var appr = await biz.ApproveFrmOutWebsiteAsync(c.Data.Id);
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.FOutStatus);
            Assert.Equal("PROCESSED", appr.Data.iffod_FOutStatusDtl);
        }
    }

    [Fact]
    public async Task InvFInvOut_FullSave_ComputesQtyConvert_AndPartialPatch()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var res = await biz.SaveInvOutFullAsync(new InvFInvOutFullRequest
            {
                Master = new InvFInvOut
                {
                    IF_InvOutNo = "IO-TEST-01", FormNoUser = "PXTT-100",
                    InvCode = "KHO.TONG", CustomerCodeSys = "CTMSYS.KH001", PlateNo = "19C-999.01"
                },
                Details =
                [
                    new InvFInvOutDtl { ProductCode = "PRD.SP001", ProductName = "NPK", UnitCode = "TAN", Qty = 4m, ValConvert = 0.02m, FlagProduct = "1" }
                ]
            });
            Assert.True(res.Ok);
            Assert.Single(res.Data!.Details);
            Assert.Equal(200m, res.Data.Details[0].QtyConvert);

            var upd = await biz.UpdateInvOutAsync(res.Data.Master.Id, new InvFInvOutPatch { RefNo = "LSX-999" });
            Assert.True(upd.Ok);
            Assert.Equal("19C-999.01", upd.Data!.PlateNo);
            Assert.Equal("LSX-999", upd.Data.RefNo);
        }
    }

    [Fact]
    public async Task InventoryOutFG_Approve_GuardsAlreadyApprovedAndUpdatesDetails()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var created = await biz.CreateInventoryOutFGAsync(
                new InvFInventoryOutFG { IF_InvOutFGNo = "PXKTP-T1", InvCode = "KHO.TONG", FormOutType = "MAVACH" },
                [new InvFInventoryOutFGDtl { PartCode = "SP001", Qty = 50 }]);
            Assert.True(created.Ok);

            var appr = await biz.ApproveInventoryOutFGAsync(created.Data!.Id, null, "Duyệt test");
            Assert.True(appr.Ok);
            Assert.Equal("APPROVE", appr.Data!.IF_InvOutFGStatus);

            var dtl = await db.InvFInventoryOutFGDtls.FirstAsync(d => d.IF_InvOutFGNo == "PXKTP-T1");
            Assert.Equal("APPROVE", dtl.IF_InvOutFGStatusDtl);

            var reAppr = await biz.ApproveInventoryOutFGAsync(created.Data.Id, null, "Duyệt lại");
            Assert.False(reAppr.Ok);
        }
    }

    [Fact]
    public async Task InventoryInFG_ImportExcel_ValidatesRowsAndPersists()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var bad = await biz.ImportInventoryInFGDtlsAsync("PNKTP-T1", [new InvFInventoryInFGDtl { PartCode = "SP001", Qty = 0 }]);
            Assert.False(bad.Ok);

            var ok = await biz.ImportInventoryInFGDtlsAsync("PNKTP-T1",
            [
                new InvFInventoryInFGDtl { PartCode = "SP001", PartName = "NPK", Qty = 100, ProductionDate = "2026-12-01" },
                new InvFInventoryInFGDtl { PartCode = "SP002", PartName = "Vang", Qty = 40, ProductionDate = "2026-12-02" }
            ]);
            Assert.True(ok.Ok);
            Assert.Equal(2, ok.Data!.Count);
            Assert.True(await db.InvFInventoryInFGs.AnyAsync(x => x.IF_InvInFGNo == "PNKTP-T1"));
        }
    }

    [Fact]
    public async Task InventoryInInstSerial_PreventsDuplicate_AndLinksProduct()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.Products.Add(new Product { Code = "SP003", Name = "Karofi", ProductCode = "PRD.SP003", ProductName = "Máy lọc nước Karofi", FlagSerial = "1" });
            await db.SaveChangesAsync();

            var s1 = await biz.CreateInventoryInSerialAsync(new InvFInventoryInInstSerial
            {
                IF_InvInNo = "PNK-01", ProductCode = "PRD.SP003", SerialNo = "SER-001", BoxNo = "BOX-01"
            });
            Assert.True(s1.Ok);
            Assert.Equal("Máy lọc nước Karofi", s1.Data!.mp_ProductName);

            var dup = await biz.CreateInventoryInSerialAsync(new InvFInventoryInInstSerial
            {
                IF_InvInNo = "PNK-01", ProductCode = "PRD.SP003", SerialNo = "SER-001"
            });
            Assert.False(dup.Ok);
        }
    }

    [Fact]
    public async Task CheckAreaByProductID_DetectsAreaMismatch()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            db.InventoryVerifiedIDs.Add(new InvInventoryVerifiedID
            {
                IDNo = "ID-AREA-01", ProductCode = "PRD.SP001", CustomerName = "Minh Phát",
                mma_AreaCode = "MB", mma_AreaName = "Miền Bắc", InvOutDTime = "2026-12-01 08:00:00"
            });
            await db.SaveChangesAsync();

            await biz.CreateGpsSearchAsync(new SearchGPSSearch
            {
                ProductID = "ID-AREA-01", PhoneNumber = "0909111222", IPLocation = "Quận 1, TP. Hồ Chí Minh"
            });

            var chk = await biz.CheckAreaByProductIDAsync("ID-AREA-01");
            Assert.True(chk.HasAreaMismatch);
            Assert.Single(chk.GpsHistory);
            Assert.Contains("Miền Bắc", chk.MismatchDetail);
        }
    }

    [Fact]
    public async Task OrdOrderTemp_CalculatesReceivablesAndRemain_AndPartialPatch()
    {
        var (_, biz, conn) = NewEnv(); using (conn)
        {
            var c = await biz.CreateOrderTempAsync(new OrdOrderTemp
            {
                OrderSRNoSys = "ORD-T1", OrderNo = "DH-001", CustomerName = "Minh Phát",
                TotalValOrderApprAfterDiffer = 10_000_000m, TotalValOrderDc = 1_000_000m, TotalValPmt = 3_000_000m,
                FlagInvoice = "1"
            });
            Assert.True(c.Ok);
            Assert.Equal(9_000_000m, c.Data!.TotalValReceivables);
            Assert.Equal(6_000_000m, c.Data.TotalValRemain);

            var upd = await biz.UpdateOrderTempAsync(c.Data.Id, new OrdOrderTempPatch { TotalValPmt = 5_000_000m });
            Assert.True(upd.Ok);
            Assert.Equal(4_000_000m, upd.Data!.TotalValRemain);
            Assert.Equal("1", upd.Data.FlagInvoice);

            var appr = await biz.ApproveOrderTempAsync(c.Data.Id, "Duyệt đơn");
            Assert.True(appr.Ok);
            var delBlocked = await biz.BatchDeleteOrderTempAsync([c.Data.Id]);
            Assert.False(delBlocked.Ok);
        }
    }

    [Fact]
    public async Task Customer_AdditionalInformation_PartialUpdatePreservesCoreFields()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            var c = await biz.ValidateAndCreateCustomerAsync(new MstCustomer
            {
                CustomerCodeSys = "CTMSYS.W6", CustomerCode = "KH.W6", CustomerName = "Đại lý Wave 6",
                CustomerType = "TOCHUC", CustomerMobilePhone = "0912345678", CustomerEmail = "w6@test.vn"
            });
            Assert.True(c.Ok);

            var upd = await biz.ValidateAndUpdateCustomerAsync(c.Data!.Id, new CustomerPatch
            {
                RepresentName = "Nguyễn Văn A", BankName = "Vietcombank", BankAccountNo = "00110022",
                InvoiceOrgName = "Công ty Wave 6", MST = "0101234567", InvoiceEmailSend = "hd@test.vn"
            });
            Assert.True(upd.Ok);
            Assert.Equal("Đại lý Wave 6", upd.Data!.CustomerName);
            Assert.Equal("0912345678", upd.Data.CustomerMobilePhone);
            Assert.Equal("Vietcombank", upd.Data.BankName);
            Assert.Equal("0101234567", upd.Data.MST);
        }
    }

    [Fact]
    public async Task MigrateSqliteAuto_CreatesWave6TablesOnLegacyDatabase()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        using (conn)
        {
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "CREATE TABLE \"Orgs\" (\"Id\" TEXT PRIMARY KEY, \"Name\" TEXT NOT NULL, \"ApiKey\" TEXT NOT NULL, \"CreatedAt\" TEXT NOT NULL);";
                await cmd.ExecuteNonQueryAsync();
            }
            var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
            var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
            await Seeder.MigrateSqliteAutoAsync(db);

            Assert.Equal(0, await db.MapUserInNotifyTypes.CountAsync());
            Assert.Equal(0, await db.InvFFrmOutGetViewWebsites.CountAsync());
            Assert.Equal(0, await db.InvFInvOuts.CountAsync());
            Assert.Equal(0, await db.InvFInventoryOutFGs.CountAsync());
            Assert.Equal(0, await db.InvFInventoryInFGs.CountAsync());
            Assert.Equal(0, await db.InvFInventoryInInstSerials.CountAsync());
            Assert.Equal(0, await db.SearchGPSSearches.CountAsync());
            Assert.Equal(0, await db.OrdOrderTemps.CountAsync());
        }
    }

    [Fact]
    public async Task Wave5AuditFixes_InventoryOutFullTransactionAndProductQtySync()
    {
        var (db, biz, conn) = NewEnv(); using (conn)
        {
            await biz.CreateInventoryAsync(new MstInventory { InvCode = "KHO.OK", InvName = "Kho OK", FlagActive = "1", FlagIn_Out = "1" });
            var prdRes = await biz.ValidateAndCreateProductAsync(new Product
            {
                ProductType = "PRODUCT", ProductCode = "PRD.SP.A", ProductCodeUser = "SP.A",
                ProductName = "SP A", ProductGrpCode = "GRP.A", UnitCode = "BAO", QtyEffSt = 100
            });
            Assert.True(prdRes.Ok);

            // 1. InvCodeOut không tồn tại -> ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound
            var badInv = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PX-BAD-INV", InvCodeOut = "KHO.MISSING" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.SP.A", Qty = 5, QtyInv = 50 }]
            });
            Assert.False(badInv.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", badInv.ErrorCode);

            // 2. Rollback transaction khi ApproveNow thất bại (vượt tồn kho) -> không để lại master/detail mồ côi
            var failAppr = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PX-FAIL-TX", InvCodeOut = "KHO.OK" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.SP.A", Qty = 80, QtyInv = 50 }],
                ApproveNow = true
            });
            Assert.False(failAppr.Ok);
            Assert.False(await db.InventoryOuts.AnyAsync(x => x.IF_InvOutNo == "PX-FAIL-TX"));
            Assert.False(await db.InventoryOutDtls.AnyAsync(x => x.IF_InvOutNo == "PX-FAIL-TX"));

            // 3. Approve thành công -> đồng bộ trừ Product.QtyEffSt
            var okOut = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
            {
                Master = new InvFInventoryOut { IF_InvOutNo = "PX-OK-TX", InvCodeOut = "KHO.OK" },
                Details = [new InvFInventoryOutDtl { ProductCode = "PRD.SP.A", Qty = 15, QtyInv = 50 }],
                ApproveNow = true
            });
            Assert.True(okOut.Ok);
            Assert.Equal(85m, (await db.Products.AsNoTracking().FirstAsync(p => p.Code == "SP.A")).QtyEffSt);

            // 4. UpdateInventoryAsync với InvName rỗng -> Mst_Inventory_Update_InvalidInvName
            var invId = (await db.MstInventories.FirstAsync(x => x.InvCode == "KHO.OK")).Id;
            var badUpd = await biz.UpdateInventoryAsync(invId, new MstInventoryPatch { InvName = "" });
            Assert.False(badUpd.Ok);
            Assert.Equal("ErridInBrand.Mst_Inventory_Update_InvalidInvName", badUpd.ErrorCode);
        }
    }
}
