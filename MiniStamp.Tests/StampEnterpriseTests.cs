using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class StampEnterpriseTests
{
    private static (AppDbContext db, StampEnterpriseService ent, StampExportService exp, SqliteConnection conn) NewEnv()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        db.Database.EnsureCreated();
        return (db, new StampEnterpriseService(db), new StampExportService(db, tenant), conn);
    }

    private static async Task<(Product prod, StampBatch batch, Stamp stamp)> SeedSampleAsync(AppDbContext db, string lifecycle = "AssignedToOutbound", string areaCode = "MB")
    {
        var org = new Org { Id = TenantContext.DefaultOrgId, Name = "Supe Lâm Thao QR", ApiKey = "stp_test" };
        if (!await db.Orgs.AnyAsync(o => o.Id == org.Id)) db.Orgs.Add(org);

        var prod = new Product { OrgId = TenantContext.DefaultOrgId, Code = $"NPK-{Guid.NewGuid():N}"[..12], Name = "Phân bón NPK Lâm Thao 16-16-8", Manufacturer = "Supe Lâm Thao", WarrantyMonths = 24 };
        db.Products.Add(prod);
        await db.SaveChangesAsync();

        var batch = new StampBatch
        {
            OrgId = TenantContext.DefaultOrgId,
            ProductId = prod.Id,
            Code = $"LOT-{Guid.NewGuid():N}"[..14].ToUpperInvariant(),
            LotNo = "SX-2026-01",
            MfgDate = DateTime.Today.AddDays(-10),
            Quantity = 10,
            LifecycleStatus = lifecycle,
            AssignedAreaCode = areaCode,
            AssignedDealerCode = "DL-HN-01",
            AssignedOutNo = "PX-2026-001",
            CreatedBy = "test"
        };
        db.Batches.Add(batch);
        await db.SaveChangesAsync();

        var stamp = new Stamp
        {
            OrgId = TenantContext.DefaultOrgId,
            BatchId = batch.Id,
            ProductId = prod.Id,
            QrId = $"QR{Guid.NewGuid():N}"[..12].ToUpperInvariant(),
            Pin = "654321",
            Status = StampStatus.Generated
        };
        db.Stamps.Add(stamp);
        await db.SaveChangesAsync();
        return (prod, batch, stamp);
    }

    [Fact]
    public async Task FraudEngine_DetectsImpossibleTravel_GeoAnomaly_UnreleasedScan_And_PinLockout()
    {
        var (db, ent, _, conn) = NewEnv();
        using (conn)
        {
            var (_, batch, stamp) = await SeedSampleAsync(db, lifecycle: "AssignedToOutbound", areaCode: "MB");

            // 1. Scan tại Hà Nội (đúng vùng MB)
            var s1 = await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq
            {
                QrId = stamp.QrId,
                Latitude = 21.0285,
                Longitude = 105.8542,
                DetectedArea = "MB"
            }, "1.2.3.4");
            Assert.True(s1.Found);
            Assert.True(s1.Genuine);
            Assert.DoesNotContain("GEO_ANOMALY", s1.FraudSignals);
            Assert.DoesNotContain("IMPOSSIBLE_TRAVEL", s1.FraudSignals);

            // 2. Scan lại ngay tại TP.HCM (>1,100 km trong vài giây -> Impossible Travel + Geo Anomaly)
            var s2 = await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq
            {
                QrId = stamp.QrId,
                Latitude = 10.8231,
                Longitude = 106.6297,
                DetectedArea = "MN"
            }, "5.6.7.8");
            Assert.Contains("IMPOSSIBLE_TRAVEL", s2.FraudSignals);
            Assert.Contains("GEO_ANOMALY", s2.FraudSignals);
            Assert.True(s2.RiskScore >= 75);
            Assert.Equal("CRITICAL", s2.RiskLevel);

            var alerts = await ent.ListFraudAlertsAsync("OPEN", null, stamp.QrId);
            Assert.Single(alerts);
            Assert.Equal("IMPOSSIBLE_TRAVEL", alerts[0].AlertType);

            // 3. Nhập sai PIN 5 lần -> khóa 15 phút
            for (int i = 0; i < 5; i++)
            {
                await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq { QrId = stamp.QrId, Pin = "000000" }, "9.9.9.9");
            }
            var lockedRes = await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq { QrId = stamp.QrId, Pin = "654321" }, "9.9.9.9");
            Assert.True(lockedRes.PinLocked);
            Assert.Contains("PIN_LOCKOUT", lockedRes.FraudSignals);

            // 4. Lô chưa xuất kho ("Generated") -> cảnh báo UNRELEASED_SCAN
            var (_, _, unreleasedStamp) = await SeedSampleAsync(db, lifecycle: "Generated", areaCode: "MB");
            var uRes = await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq { QrId = unreleasedStamp.QrId }, "2.2.2.2");
            Assert.Contains("UNRELEASED_SCAN", uRes.FraudSignals);
            Assert.True(uRes.RiskScore >= 45);
        }
    }

    [Fact]
    public async Task FraudAlertResolution_ConfirmedFake_VoidsStamp()
    {
        var (db, ent, _, conn) = NewEnv();
        using (conn)
        {
            var (_, _, stamp) = await SeedSampleAsync(db, lifecycle: "Generated");
            await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq { QrId = stamp.QrId, DetectedArea = "MT" }, "10.0.0.1");

            var alerts = await ent.ListFraudAlertsAsync(null, null, stamp.QrId);
            Assert.NotEmpty(alerts);

            var res = await ent.ResolveFraudAlertAsync(alerts[0].Id, new ResolveFraudAlertReq
            {
                Status = "CONFIRMED_FAKE",
                Note = "Tem in lậu tại khu vực MT"
            }, "auditor");
            Assert.True(res.ok);

            var reloaded = await db.Stamps.AsNoTracking().FirstAsync(x => x.Id == stamp.Id);
            Assert.Equal(StampStatus.Void, reloaded.Status);
        }
    }

    [Fact]
    public async Task BatchLifecycle_EndToEnd_And_PublicWarrantyActivation_And_BiExports()
    {
        var (db, ent, exp, conn) = NewEnv();
        using (conn)
        {
            var (_, batch, stamp) = await SeedSampleAsync(db, lifecycle: "Generated", areaCode: "");

            // Generated -> Printed
            var pr = await ent.MarkBatchPrintedAsync(batch.Id, "printer1");
            Assert.True(pr.ok);

            // Printed -> AssignedToOutbound
            var asg = await ent.AssignBatchToOutboundAsync(batch.Id, new AssignBatchOutboundReq
            {
                InvOutNo = "PXK-PRO-99",
                DealerCode = "DL-MN-02",
                AreaCode = "MN"
            }, "wh1");
            Assert.True(asg.ok);

            // Public Warranty Activation requires PDPL consent & transitions batch to ActivatedByCustomer
            var badConsent = await ent.ActivateWarrantyPublicAsync(new PublicWarrantyActivateReq
            {
                QrId = stamp.QrId, Pin = "654321", Phone = "0988776655", PdplConsent = false
            }, "1.1.1.1");
            Assert.False(badConsent.ok);

            var act = await ent.ActivateWarrantyPublicAsync(new PublicWarrantyActivateReq
            {
                QrId = stamp.QrId, Pin = "654321", Phone = "0988776655",
                CustomerName = "Nguyễn Văn An", VinOrSerial = "SN-2026-888",
                DetectedArea = "MN", PdplConsent = true
            }, "1.1.1.1");
            Assert.True(act.ok);

            var reloadedBatch = await db.Batches.AsNoTracking().FirstAsync(x => x.Id == batch.Id);
            Assert.Equal("ActivatedByCustomer", reloadedBatch.LifecycleStatus);

            var warranties = await ent.ListWarrantyActivationsAsync("0988776655", batch.Id);
            Assert.Single(warranties);

            // Create an open fraud alert for BI & export check
            var (_, _, stamp2) = await SeedSampleAsync(db, lifecycle: "Generated");
            await ent.VerifyPublicWithGpsAsync(new PublicVerifyReq { QrId = stamp2.QrId }, "2.2.2.2");

            var bi = await ent.GetFraudAnalyticsBiAsync(null, 30);
            Assert.True(bi.TotalBatches >= 2);
            Assert.True(bi.ActivatedCount >= 1);
            Assert.True(bi.OpenAlertsCount >= 1);

            // Excel (.xlsx) PK magic bytes + 3 sheets
            var xlsxBytes = await exp.ExportFraudBiExcelAsync(null);
            Assert.True(xlsxBytes.Length > 200);
            Assert.Equal((byte)'P', xlsxBytes[0]);
            Assert.Equal((byte)'K', xlsxBytes[1]);
            using (var wb = new XLWorkbook(new MemoryStream(xlsxBytes)))
            {
                Assert.Equal(3, wb.Worksheets.Count);
            }

            // PDF (%PDF-) magic bytes
            var pdfBytes = await exp.ExportFraudBiPdfAsync(null);
            Assert.True(pdfBytes.Length > 500);
            Assert.Equal((byte)'%', pdfBytes[0]);
            Assert.Equal((byte)'P', pdfBytes[1]);
            Assert.Equal((byte)'D', pdfBytes[2]);
            Assert.Equal((byte)'F', pdfBytes[3]);

            // Recall batch voids remaining genuine stamps
            var rec = await ent.RecallBatchAsync(batch.Id, new RecallBatchReq { Reason = "Thu hồi kiểm tra" }, "qa");
            Assert.True(rec.ok);
            Assert.Equal("Recalled", (await db.Batches.AsNoTracking().FirstAsync(x => x.Id == batch.Id)).LifecycleStatus);
        }
    }
}
