using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class InventoryInDetailTests
{
    private static async Task<(AppDbContext db, IInBrandBizService biz, IStampExportService exportSvc, SqliteConnection conn)> NewSeededEnvAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        await Seeder.SeedAsync(db);
        return (db, new InBrandBizService(db), new StampExportService(db, tenant), conn);
    }

    [Fact]
    public async Task SeededInventoryInDetail_ReturnsMultiLineWithExpiryAndLinkedQrItems_Idempotently()
    {
        var (db, biz, _, conn) = await NewSeededEnvAsync();
        using (conn)
        {
            var firstReceipt = await db.InventoryIns.AsNoTracking().OrderBy(x => x.Id).FirstAsync();
            var res = await biz.GetInventoryInDetailAsync(firstReceipt.Id, qrPage: 1, qrPageSize: 20, verifyBaseUrl: "https://ministamp-adcz.onrender.com");

            Assert.True(res.Ok);
            Assert.NotNull(res.Data);
            var detail = res.Data!;

            // Header completeness
            Assert.Equal(firstReceipt.IF_InvInNo, detail.Header.IF_InvInNo);
            Assert.True(detail.Header.TotalLineCount >= 3);
            Assert.True(detail.Header.TotalProductQty > 0);
            Assert.True(detail.Header.TotalQrCount >= 12);
            Assert.True(detail.Header.TotalAmount > 0);

            // Multi-line products with NSX (manufactureDate) & HSD (expiryDate)
            Assert.True(detail.Lines.Count >= 3);
            Assert.All(detail.Lines, line =>
            {
                Assert.False(string.IsNullOrWhiteSpace(line.ProductCode));
                Assert.False(string.IsNullOrWhiteSpace(line.ProductName));
                Assert.False(string.IsNullOrWhiteSpace(line.LotNo));
                Assert.False(string.IsNullOrWhiteSpace(line.ManufactureDate));
                Assert.False(string.IsNullOrWhiteSpace(line.ExpiryDate));
                Assert.NotEqual("NONE", line.ExpiryStatus);
            });

            // Per-item QR codes linked to this receipt
            Assert.True(detail.QrTotal >= 12);
            Assert.True(detail.QrItems.Count >= 12);
            Assert.All(detail.QrItems, qr =>
            {
                Assert.False(string.IsNullOrWhiteSpace(qr.QrCode));
                Assert.False(string.IsNullOrWhiteSpace(qr.SecretPin));
                Assert.False(string.IsNullOrWhiteSpace(qr.ProductCode));
                Assert.Contains("/#/public-verify?code=", qr.VerifyUrl);
                Assert.Contains("/api/v1/stamps/qr-svg?code=", qr.QrSvgUrl);
            });

            // Audit trail
            Assert.NotEmpty(detail.AuditLogs);

            // Idempotency check: re-running boot enrichment does not duplicate lines or QRs
            var linesBefore = detail.Lines.Count;
            var qrsBefore = detail.Header.TotalQrCount;
            await Seeder.EnrichInventoryInDetailDataAsync(db);
            var after = await biz.GetInventoryInDetailAsync(firstReceipt.Id, qrPage: 1, qrPageSize: 50);
            Assert.Equal(linesBefore, after.Data!.Lines.Count);
            Assert.Equal(qrsBefore, after.Data!.Header.TotalQrCount);
        }
    }

    [Fact]
    public async Task CreateFullAndGenerateQrs_PersistsLinesExpiryQrsAuditAndExports()
    {
        var (db, biz, exportSvc, conn) = await NewSeededEnvAsync();
        using (conn)
        {
            var createRes = await biz.CreateInventoryInFullAsync(new InventoryInFullCreateRequest
            {
                IF_InvInNo = "PNK-FULL-TEST-01",
                InvCodeIn = "KHO.HN",
                mii_InvName = "Kho tổng Hà Nội",
                InvInType = "NHAPSX",
                CustomerCode = "KH001",
                mct_CustomerName = "Nhà máy Sản xuất Miền Bắc",
                UserDeliver = "Nguyễn Văn Giao",
                Remark = "Kiểm thử lập phiếu nhập kho full-page",
                AutoGenerateQrs = true,
                QrsPerLine = 4,
                ApproveNow = false,
                Lines =
                [
                    new InventoryInFullLineRequest
                    {
                        ProductCode = "PRD.SP001",
                        UserUnitCode = "BAO",
                        UserQty = 40,
                        UnitPrice = 210000,
                        LotNo = "LOT-TEST-01",
                        ProductionDate = DateTime.UtcNow.AddDays(-10).ToString("yyyy-MM-dd"),
                        ExpiredDate = DateTime.UtcNow.AddDays(400).ToString("yyyy-MM-dd"),
                    },
                    new InventoryInFullLineRequest
                    {
                        ProductCode = "PRD.SP002",
                        UserUnitCode = "CHAI",
                        UserQty = 25,
                        UnitPrice = 120000,
                        LotNo = "LOT-TEST-02",
                        ProductionDate = DateTime.UtcNow.AddDays(-300).ToString("yyyy-MM-dd"),
                        ExpiredDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                    }
                ]
            }, actor: "tester@vinacore.vn", verifyBaseUrl: "https://ministamp-adcz.onrender.com");

            Assert.True(createRes.Ok);
            var detail = createRes.Data!;
            Assert.Equal("PNK-FULL-TEST-01", detail.Header.IF_InvInNo);
            Assert.Equal(2, detail.Lines.Count);
            Assert.Equal(65m, detail.Header.TotalProductQty);
            Assert.Equal(8, detail.Header.TotalQrCount);
            Assert.Contains(detail.Lines, l => l.ExpiryStatus == "EXPIRING_SOON");
            Assert.Contains(detail.Lines, l => l.ExpiryStatus == "OK");
            Assert.Contains(detail.AuditLogs, a => a.Action == "CREATED");
            Assert.Contains(detail.AuditLogs, a => a.Action == "GENERATE_QR");

            // 1-click generate more QRs for a single SKU
            var genRes = await biz.GenerateInventoryInQrsAsync(detail.Header.Id, new InventoryInGenerateQrRequest
            {
                ProductCode = "PRD.SP001",
                QtyPerLine = 5
            }, actor: "tester@vinacore.vn");
            Assert.True(genRes.Ok);
            Assert.Equal(5, genRes.Data!.GeneratedCount);
            Assert.Equal(13, genRes.Data!.TotalQrCount);

            // Filter by SKU on detail endpoint
            var filtered = await biz.GetInventoryInDetailAsync(detail.Header.Id, qrProductCode: "PRD.SP001", qrPage: 1, qrPageSize: 20);
            Assert.True(filtered.Ok);
            Assert.Equal(9, filtered.Data!.QrTotal);
            Assert.All(filtered.Data!.QrItems, q => Assert.Equal("PRD.SP001", q.ProductCode));

            // PDF & Excel exports produce valid binary magic bytes
            var pdfBytes = exportSvc.ExportInventoryInDetailPdf(filtered.Data!);
            Assert.True(pdfBytes.Length > 1000);
            Assert.Equal((byte)'%', pdfBytes[0]);
            Assert.Equal((byte)'P', pdfBytes[1]);
            Assert.Equal((byte)'D', pdfBytes[2]);
            Assert.Equal((byte)'F', pdfBytes[3]);

            var xlsxBytes = exportSvc.ExportInventoryInDetailExcel(filtered.Data!);
            Assert.True(xlsxBytes.Length > 1000);
            Assert.Equal((byte)'P', xlsxBytes[0]);
            Assert.Equal((byte)'K', xlsxBytes[1]);
        }
    }
}
