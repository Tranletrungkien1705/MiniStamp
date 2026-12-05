using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class TurboBWave9Tests
{
    private static (AppDbContext db, ITurboBWave9Service w9, SqliteConnection conn) NewEnv(Guid? orgId = null)
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = orgId ?? TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, new TurboBWave9Service(db), conn);
    }

    // ── 1. OS_PrdCenter_Mst_Brand ────────────────────────────────────────────
    [Fact]
    public async Task Brand_CRUD_PartialPut_And_EscapeLike()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var bad = await w9.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "", BrandName = "X" }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_Brand_Create", bad.ErrorCode);

            var ok = await w9.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "BR-W9", BrandName = "Brand 100% Thật", Remark = "KeepMe" }, "test");
            Assert.True(ok.Ok);

            var dup = await w9.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "BR-W9", BrandName = "Dup" }, "test");
            Assert.Equal(409, dup.StatusCode);

            var patched = await w9.UpdateBrandAsync("BR-W9", new BrandPatch { FlagActive = "0" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("KeepMe", patched.Data!.Remark);
            Assert.Equal("Brand 100% Thật", patched.Data.BrandName);

            await w9.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "BR-W9-B", BrandName = "Brand Khác" }, "test");
            var (matched, total) = await w9.SearchBrandsAsync(null, "100%", null, 0, 10);
            Assert.Equal(1, total);
            Assert.Equal("BR-W9", matched[0].BrandCode);

            // Exact BrandCode: "BR-W" must not match "BR-W9"
            var (_, subTotal) = await w9.SearchBrandsAsync("BR-W", null, null, 0, 10);
            Assert.Equal(0, subTotal);
        }
    }

    // ── 2. OS_PrdCenter_Mst_Model ────────────────────────────────────────────
    [Fact]
    public async Task Model_CRUD_ResolvesBrand_And_AntiWipe()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badBrand = await w9.CreateModelAsync(new OSPrdCenterMstModel { ModelCode = "MDL-BAD", ModelName = "Bad", BrandCode = "NO-BRAND" }, "test");
            Assert.False(badBrand.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_Model_Create", badBrand.ErrorCode);

            await w9.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "BR-1", BrandName = "Thương hiệu Một" }, "test");
            var m = await w9.CreateModelAsync(new OSPrdCenterMstModel
            {
                ModelCode = "MDL-1", ModelName = "Model Một", OrgModelCode = "ORG-M1", BrandCode = "BR-1"
            }, "test");
            Assert.True(m.Ok);
            Assert.Equal("Thương hiệu Một", m.Data!.mb_BrandName);

            var patched = await w9.UpdateModelAsync("MDL-1", new ModelPatch { Remark = "Đã sửa" }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("ORG-M1", patched.Data!.OrgModelCode);
            Assert.Equal("Đã sửa", patched.Data.Remark);
        }
    }

    // ── 3. OS_PrdCenter_Mst_CurrencyEx ───────────────────────────────────────
    [Fact]
    public async Task CurrencyEx_ValidatesRates_And_PartialPut()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badRate = await w9.CreateCurrencyExAsync(new OSPrdCenterMstCurrencyEx { CurrencyCode = "USD", CurrencyName = "Dollar", BuyRate = 26000, SellRate = 25000 }, "test");
            Assert.False(badRate.Ok);
            Assert.Equal("ErridInBrand.OS_PrdCenter_Mst_CurrencyEx_Create", badRate.ErrorCode);

            var ok = await w9.CreateCurrencyExAsync(new OSPrdCenterMstCurrencyEx { CurrencyCode = "jpy", CurrencyName = "Yên Nhật", BuyRate = 165, SellRate = 172, InterEx = "VCB" }, "test");
            Assert.True(ok.Ok);
            Assert.Equal("JPY", ok.Data!.CurrencyCode);

            var patched = await w9.UpdateCurrencyExAsync("JPY", new CurrencyExPatch { SellRate = 175 }, "test");
            Assert.True(patched.Ok);
            Assert.Equal(165m, patched.Data!.BuyRate);
            Assert.Equal("VCB", patched.Data.InterEx);
        }
    }

    // ── 4. OS_PrdCenter_Mst_SpecPrice ────────────────────────────────────────
    [Fact]
    public async Task SpecPrice_ValidatesDates_And_AntiWipe()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badDate = await w9.CreateSpecPriceAsync(new OSPrdCenterMstSpecPrice
            {
                SpecCode = "SP-1", UnitCode = "CAI", BuyPrice = 100, SellPrice = 200,
                EffectDTimeStart = "2026-12-31", EffectDTimeEnd = "2026-01-01"
            }, "test");
            Assert.False(badDate.Ok);

            var ok = await w9.CreateSpecPriceAsync(new OSPrdCenterMstSpecPrice
            {
                SpecCode = "SP-1", UnitCode = "CAI", BuyPrice = 100000, SellPrice = 150000,
                EffectDTimeStart = "2026-01-01", EffectDTimeEnd = "2026-12-31", Remark = "Niêm yết"
            }, "test");
            Assert.True(ok.Ok);

            var patched = await w9.UpdateSpecPriceAsync("SP-1", "CAI", new SpecPricePatch { SellPrice = 160000 }, "test");
            Assert.True(patched.Ok);
            Assert.Equal(100000m, patched.Data!.BuyPrice);
            Assert.Equal("Niêm yết", patched.Data.Remark);
        }
    }

    // ── 5 & 6. OS_PrdCenter_Mst_SpecType1 & SpecType2 ────────────────────────
    [Fact]
    public async Task SpecType1_And_SpecType2_Work()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badT1 = await w9.CreateSpecType1Async(new OSPrdCenterMstSpecType1 { SpecType1 = "", SpecType1Name = "X" }, "test");
            Assert.Equal(400, badT1.StatusCode);
            var t1 = await w9.CreateSpecType1Async(new OSPrdCenterMstSpecType1 { SpecType1 = "T1-A", SpecType1Name = "Loại 1A", Remark = "R1" }, "test");
            Assert.True(t1.Ok);
            var u1 = await w9.UpdateSpecType1Async("T1-A", new SpecTypePatch { SpecTypeName = "Loại 1A Updated" }, "test");
            Assert.True(u1.Ok);
            Assert.Equal("R1", u1.Data!.Remark);

            var badT2 = await w9.CreateSpecType2Async(new OSPrdCenterMstSpecType2 { SpecType2 = "T2-X", SpecType2Name = "" }, "test");
            Assert.Equal(400, badT2.StatusCode);
            var t2 = await w9.CreateSpecType2Async(new OSPrdCenterMstSpecType2 { SpecType2 = "T2-A", SpecType2Name = "Loại 2A", Remark = "R2" }, "test");
            Assert.True(t2.Ok);
            var u2 = await w9.UpdateSpecType2Async("T2-A", new SpecTypePatch { FlagActive = "0" }, "test");
            Assert.True(u2.Ok);
            Assert.Equal("Loại 2A", u2.Data!.SpecType2Name);
        }
    }

    // ── 7. OS_PrdCenter_Mst_SpecUnit ─────────────────────────────────────────
    [Fact]
    public async Task SpecUnit_ValidatesQty_And_CalculatesVolume()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badQty = await w9.CreateSpecUnitAsync(new OSPrdCenterMstSpecUnit { SpecCode = "SP1", UnitCode = "HOP", Qty = 0 }, "test");
            Assert.False(badQty.Ok);

            var ok = await w9.CreateSpecUnitAsync(new OSPrdCenterMstSpecUnit
            {
                SpecCode = "SP1", UnitCode = "THUNG", StandardUnitCode = "HOP", Qty = 10, Length = 20, Width = 10, Height = 5, Weight = 4.5m
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal(1000m, ok.Data!.Volume);

            var patched = await w9.UpdateSpecUnitAsync("SP1", "THUNG", new SpecUnitPatch { Qty = 12 }, "test");
            Assert.True(patched.Ok);
            Assert.Equal(4.5m, patched.Data!.Weight);
        }
    }

    // ── 8. RptSvND_Notify ────────────────────────────────────────────────────
    [Fact]
    public async Task Notify_ValidatesWindow_Create_Update_Send()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var bad = await w9.CreateNotifyAsync(new RptSvNDNotify
            {
                NotifyTitle = "Bad", NotifyContent = "Body", NotifyDTimeFrom = "2099-12-31 00:00", NotifyDTimeTo = "2099-01-01 00:00"
            }, "test");
            Assert.False(bad.Ok);
            Assert.Equal("ErridInBrand.RptSvND_Notify_AddX_InvalidNotifyDTimeFromBeforeNotifyDTimeTo", bad.ErrorCode);

            var ok = await w9.CreateNotifyAsync(new RptSvNDNotify
            {
                NotifyID = "NTF-T1", NotifyTitle = "Chiến dịch Tết", NotifyContent = "Nội dung gốc",
                NotifyDTimeFrom = "2026-01-01 00:00", NotifyDTimeTo = "2099-12-31 23:59"
            }, "test");
            Assert.True(ok.Ok);
            Assert.Equal("PENDING", ok.Data!.NotifyStatus);

            var upd = await w9.UpdateNotifyAsync("NTF-T1", new NotifyPatch { NotifyTitle = "Chiến dịch Xuân" }, "test");
            Assert.True(upd.Ok);
            Assert.Equal("Nội dung gốc", upd.Data!.NotifyContent);

            var sent = await w9.SendNotifyAsync("NTF-T1", "test");
            Assert.True(sent.Ok);
            Assert.Equal("APPROVE", sent.Data!.NotifyStatus);
            Assert.True(sent.Data.QtyNotiSent > 0);

            var delApproved = await w9.DeleteNotifyAsync("NTF-T1");
            Assert.False(delApproved.Ok);
            Assert.Equal("ErridInBrand.RptSvND_Notify_Delete", delApproved.ErrorCode);
        }
    }

    // ── 9. RptSvND_Plc_ExchangePolicy ────────────────────────────────────────
    [Fact]
    public async Task ExchangePolicy_Transaction_And_PointValidation()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var badPts = await w9.SaveExchangePolicyAsync(new ExchangePolicySaveRequest
            {
                PolicyNo = "PLC-1",
                Items = [new ExchangePolicyDtlDto { ProductCode = "G1", ValExchangePoint = 0 }]
            }, "test");
            Assert.False(badPts.Ok);
            Assert.Equal("ErridInBrand.RptSvND_Plc_ExchangePolicy_SaveX_InvalidValExchangePoint", badPts.ErrorCode);

            var badDate = await w9.SaveExchangePolicyAsync(new ExchangePolicySaveRequest
            {
                PolicyNo = "PLC-PAST",
                EffDatePolicyFrom = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-dd"),
                Items = [new ExchangePolicyDtlDto { ProductCode = "G1", ValExchangePoint = 100, QtyRemain = 1 }]
            }, "test");
            Assert.False(badDate.Ok);
            Assert.Equal("ErridInBrand.RptSvND_Plc_ExchangePolicy_Save", badDate.ErrorCode);

            var saved = await w9.SaveExchangePolicyAsync(new ExchangePolicySaveRequest
            {
                PolicyNo = "PLC-1", ExchangeGuide = "Đổi tại quầy",
                Items = [
                    new ExchangePolicyDtlDto { ProductCode = "G1", ProductName = "Quà 1", ValExchangePoint = 100, QtyRemain = 10 },
                    new ExchangePolicyDtlDto { ProductCode = "G2", ProductName = "Quà 2", ValExchangePoint = 200, QtyRemain = 5 }
                ]
            }, "test");
            Assert.True(saved.Ok);
            Assert.Equal(2, saved.Data!.Details.Count);

            // Đổi điểm quy đổi trên chính sách cũ -> sinh PolicyNo mới, giữ nguyên chính sách cũ
            var v2 = await w9.SaveExchangePolicyAsync(new ExchangePolicySaveRequest
            {
                PolicyNo = "PLC-1", ExchangeGuide = "Phiên bản 2",
                Items = [
                    new ExchangePolicyDtlDto { ProductCode = "G1", ProductName = "Quà 1", ValExchangePoint = 120, QtyRemain = 10 },
                    new ExchangePolicyDtlDto { ProductCode = "G2", ProductName = "Quà 2", ValExchangePoint = 200, QtyRemain = 5 }
                ]
            }, "test");
            Assert.True(v2.Ok);
            Assert.NotEqual("PLC-1", v2.Data!.Policy!.PolicyNo);
            Assert.Equal(120m, v2.Data.Details.First(d => d.ProductCode == "G1").ValExchangePoint);
            var oldPolicy = await w9.GetExchangePolicyAsync("PLC-1");
            Assert.Equal("0", oldPolicy.Policy!.FlagActive);
            Assert.Equal(100m, oldPolicy.Details.First(d => d.ProductCode == "G1").ValExchangePoint);
        }
    }

    // ── 10. Sys_Modules ──────────────────────────────────────────────────────
    [Fact]
    public async Task SysModules_CRUD_And_AntiWipe()
    {
        var (_, w9, conn) = NewEnv(); using (conn)
        {
            var bad = await w9.CreateModuleAsync(new SysModule { ModuleCode = "", ModuleName = "X" }, "test");
            Assert.Equal("ErridNTVAN.Sys_Modules_Create_InvalidModuleCode", bad.ErrorCode);

            var ok = await w9.CreateModuleAsync(new SysModule
            {
                ModuleCode = "MOD-1", ModuleName = "HĐĐT Cơ bản", Description = "Mô tả giữ nguyên", QtyInvoice = 500, ValCapacity = 512
            }, "test");
            Assert.True(ok.Ok);

            var patched = await w9.UpdateModuleAsync("MOD-1", new SysModulePatch { QtyInvoice = 1000 }, "test");
            Assert.True(patched.Ok);
            Assert.Equal("Mô tả giữ nguyên", patched.Data!.Description);
            Assert.Equal(1000, patched.Data.QtyInvoice);
        }
    }

    // ── 11. View_ColumnInGroup ───────────────────────────────────────────────
    [Fact]
    public async Task ViewColumnInGroup_AssignsVisibleAndHiddenColumns()
    {
        var (db, w9, conn) = NewEnv(); using (conn)
        {
            db.ViewGroupViews.Add(new ViewGroupView { GroupViewCode = "ROLE_A", GroupViewName = "Nhóm A", FlagActive = "1" });
            db.ViewColumnViews.AddRange(
                new ViewColumnView { ColumnViewCode = "COL_1", ColumnViewName = "Cột 1", FlagActive = "1" },
                new ViewColumnView { ColumnViewCode = "COL_2", ColumnViewName = "Cột 2", FlagActive = "1" });
            await db.SaveChangesAsync();

            var badCol = await w9.SaveColumnInGroupAsync(new ColumnInGroupSaveRequest { GroupViewCode = "ROLE_A", VisibleColumnCodes = ["NOPE"] }, "test");
            Assert.False(badCol.Ok);
            Assert.Equal("ErridInBrand.View_ColumnInGroup_Create_InvalidColumnViewCode", badCol.ErrorCode);

            var saved = await w9.SaveColumnInGroupAsync(new ColumnInGroupSaveRequest { GroupViewCode = "ROLE_A", VisibleColumnCodes = ["COL_1"] }, "test");
            Assert.True(saved.Ok);
            Assert.Single(saved.Data!.VisibleColumns);
            Assert.Single(saved.Data.HiddenColumns);
            Assert.Equal("COL_1", saved.Data.VisibleColumns[0].ColumnViewCode);
            Assert.Equal("COL_2", saved.Data.HiddenColumns[0].ColumnViewCode);
        }
    }

    // ── 12. Invoice_SSE (60-day rule + transaction) ──────────────────────────
    [Fact]
    public async Task InvoiceSse_Validates60DayWindow_And_IssuesInvoice()
    {
        var (db, w9, conn) = NewEnv(); using (conn)
        {
            db.InvoiceInvoices.Add(new InvoiceInvoice { InvoiceCode = "INV-SSE-01", MST = "0106881234", InvoiceStatus = "PENDING", InvoiceNo = "0000101" });
            db.InvoiceInvoiceDtls.Add(new InvoiceInvoiceDtl { InvoiceCode = "INV-SSE-01", Idx = 1, SpecCode = "SP1", Qty = 1, UnitPrice = 100000, ValInvoice = 100000, InvoiceDtlStatus = "PENDING" });
            await db.SaveChangesAsync();

            var today = new DateTime(2026, 12, 5);
            var tooOld = await w9.ApproveAndIssueSseAsync(new InvoiceSseIssueRequest
            {
                InvoiceCode = "INV-SSE-01", SignDate = "2026-09-01"
            }, "test", today);
            Assert.False(tooOld.Ok);
            Assert.Equal("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceDateUTCBeforeLastInvoiceDateUTC", tooOld.ErrorCode);

            var missing = await w9.ApproveAndIssueSseAsync(new InvoiceSseIssueRequest
            {
                InvoiceCode = "INV-404", SignDate = "2026-12-05"
            }, "test", today);
            Assert.Equal(404, missing.StatusCode);

            var ok = await w9.ApproveAndIssueSseAsync(new InvoiceSseIssueRequest
            {
                InvoiceCode = "INV-SSE-01", SignDate = "2026-12-01", SerialNumberCA = "CA-999", FlagPrint = "1"
            }, "test", today);
            Assert.True(ok.Ok);
            Assert.Equal("ISSUED", ok.Data!.Status);
            Assert.Equal("1", ok.Data.FlagPrint);

            var inv = await db.InvoiceInvoices.AsNoTracking().FirstAsync(x => x.InvoiceCode == "INV-SSE-01");
            Assert.Equal("ISSUED", inv.InvoiceStatus);
            var invDtl = await db.InvoiceInvoiceDtls.AsNoTracking().FirstAsync(x => x.InvoiceCode == "INV-SSE-01");
            Assert.Equal("ISSUED", invDtl.InvoiceDtlStatus);

            var reissue = await w9.ApproveAndIssueSseAsync(new InvoiceSseIssueRequest
            {
                InvoiceCode = "INV-SSE-01", SignDate = "2026-12-05"
            }, "test", today);
            Assert.Equal(400, reissue.StatusCode);
        }
    }

    // ── Multi-Tenant Isolation Check ─────────────────────────────────────────
    [Fact]
    public async Task MultiTenant_Isolation_EnforcedOnWave9Entities()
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
                var w9A = new TurboBWave9Service(dbA);
                await w9A.CreateBrandAsync(new OSPrdCenterMstBrand { BrandCode = "BR-TENANT-A", BrandName = "Tenant A Brand" }, "test");
                await w9A.CreateModuleAsync(new SysModule { ModuleCode = "MOD-TENANT-A", ModuleName = "Tenant A Mod", SolutionCode = "idocNet.InBrand" }, "test");
                await w9A.CreateNotifyAsync(new RptSvNDNotify { NotifyID = "NTF-TENANT-A", NotifyTitle = "Tenant A Notify", NotifyContent = "Body", NotifyDTimeTo = "2099-12-31 23:59" }, "test");
            }

            using (var dbB = new AppDbContext(opt, new TenantContext { OrgId = orgB }))
            {
                var w9B = new TurboBWave9Service(dbB);
                var (_, brandCount) = await w9B.SearchBrandsAsync(null, null, null, 0, 10);
                var (_, modCount) = await w9B.SearchModulesAsync(null, null, null, null, 0, 10);
                var (_, ntfCount) = await w9B.SearchNotifiesAsync(null, null, null, null, null, 0, 10);
                Assert.Equal(0, brandCount);
                Assert.Equal(0, modCount);
                Assert.Equal(0, ntfCount);
            }
        }
    }
}
