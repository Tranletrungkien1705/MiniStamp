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

public class ExportTests
{
    private static (AppDbContext db, StampExportService svc, ExportController ctrl, SqliteConnection conn) CreateHarness()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        db.Database.EnsureCreated();

        db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Test Stamp Org", ApiKey = "test-stamp" });
        var prod = new Product { OrgId = TenantContext.DefaultOrgId, Code = "ACCENT-2026", Name = "Hyundai Accent 2026", WarrantyMonths = 36 };
        db.Products.Add(prod);
        db.SaveChanges();

        var batch = new StampBatch
        {
            OrgId = TenantContext.DefaultOrgId,
            Code = "LOT261201",
            ProductId = prod.Id,
            LotNo = "L2026-01",
            Quantity = 1,
            CreatedBy = "admin"
        };
        db.Batches.Add(batch);
        db.SaveChanges();

        var stamp = new Stamp
        {
            OrgId = TenantContext.DefaultOrgId,
            QrId = "QR-TEST-0001",
            Pin = "889911",
            BatchId = batch.Id,
            ProductId = prod.Id,
            Status = StampStatus.Activated,
            ActivatedAt = DateTime.Now,
            ActivatedPhone = "0909123456",
            WarrantyEnd = DateTime.Today.AddMonths(36),
            ScanCount = 2
        };
        db.Stamps.Add(stamp);
        db.SaveChanges();

        db.ScanLogs.Add(new ScanLog
        {
            OrgId = TenantContext.DefaultOrgId,
            StampId = stamp.Id,
            Ip = "127.0.0.1",
            Result = "Genuine"
        });
        db.SaveChanges();

        var svc = new StampExportService(db, tenant);
        var ctrl = new ExportController(svc);
        return (db, svc, ctrl, conn);
    }

    private static void AssertValidPdf(byte[] bytes)
    {
        Assert.NotNull(bytes);
        Assert.True(bytes.Length > 100);
        Assert.Equal((byte)'%', bytes[0]);
        Assert.Equal((byte)'P', bytes[1]);
        Assert.Equal((byte)'D', bytes[2]);
        Assert.Equal((byte)'F', bytes[3]);
        Assert.Equal((byte)'-', bytes[4]);
    }

    private static XLWorkbook AssertValidXlsx(byte[] bytes)
    {
        Assert.NotNull(bytes);
        Assert.True(bytes.Length > 100);
        Assert.Equal((byte)'P', bytes[0]);
        Assert.Equal((byte)'K', bytes[1]);
        Assert.Equal(0x03, bytes[2]);
        Assert.Equal(0x04, bytes[3]);
        return new XLWorkbook(new MemoryStream(bytes));
    }

    [Fact]
    public async Task ExportStampExcel_ReturnsValidWorkbook()
    {
        var (_, svc, _, conn) = CreateHarness();
        using (conn)
        {
            var bytes = await svc.ExportStampExcelAsync();
            using var wb = AssertValidXlsx(bytes);
            Assert.Equal(3, wb.Worksheets.Count);
            Assert.Equal("LOT261201", wb.Worksheet(1).Cell(2, 1).GetString());
        }
    }

    [Fact]
    public async Task ExportStampPdf_ReturnsValidPdf()
    {
        var (_, svc, _, conn) = CreateHarness();
        using (conn)
        {
            var bytes = await svc.ExportStampPdfAsync();
            AssertValidPdf(bytes);
        }
    }

    [Fact]
    public void ExportUniversalTable_ReturnsValidXlsxAndPdf()
    {
        var (_, _, ctrl, conn) = CreateHarness();
        using (conn)
        {
            var req = new TableExportRequest(
                "Lo tem QR",
                "Bao cao phat hanh",
                "stamp-table",
                new List<string> { "Mã lô", "Sản phẩm", "Số lượng" },
                new List<List<object?>> { new() { "LOT261201", "Hyundai Accent", 100 } },
                null);

            var xlsxRes = Assert.IsType<FileContentResult>(ctrl.ExportTableExcel(req));
            using var wb = AssertValidXlsx(xlsxRes.FileContents);
            Assert.Equal("LOT261201", wb.Worksheet(1).Cell(2, 1).GetString());

            var pdfRes = Assert.IsType<FileContentResult>(ctrl.ExportTablePdf(req));
            AssertValidPdf(pdfRes.FileContents);
        }
    }
}
