using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public class Wave1FullPageTests
{
    private sealed class StubHttpFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    private static async Task<(AppDbContext db, IInBrandBizService biz, IStampExportService exportSvc, IStampService stampSvc, SqliteConnection conn)> NewSeededEnvAsync()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        await Seeder.SeedAsync(db);
        return (db, new InBrandBizService(db), new StampExportService(db, tenant), new StampService(db, new StubHttpFactory()), conn);
    }

    [Fact]
    public async Task InventoryOutDetail_ReturnsMasterDetailsQrsLotsAuditAndValidPdfExcelExports()
    {
        var (db, biz, exportSvc, _, conn) = await NewSeededEnvAsync();
        using (conn)
        {
            var firstOut = await db.InventoryOuts.AsNoTracking().OrderBy(x => x.Id).FirstOrDefaultAsync();
            if (firstOut == null)
            {
                var created = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
                {
                    Master = new InvFInventoryOut
                    {
                        IF_InvOutNo = "PXK-W1-TEST-01",
                        InvCodeOut = "KHO.HN",
                        InvOutType = "XUATBAN",
                        CustomerCode = "KH001",
                        AreaCode = "MB",
                        Remark = "Test Wave 1 full-page"
                    },
                    Details =
                    [
                        new InvFInventoryOutDtl
                        {
                            ProductCode = "PRD.SP001",
                            UnitCode = "BAO",
                            Qty = 10,
                            UPOut = 250000,
                            UPOutDesc = 10000
                        }
                    ]
                }, "tester");
                Assert.True(created.Ok);
                firstOut = created.Data!.Master;
            }

            var res = await biz.GetInventoryOutDetailAsync(firstOut.Id);
            Assert.True(res.Ok);
            Assert.NotNull(res.Data);
            var detail = res.Data!;
            Assert.Equal(firstOut.IF_InvOutNo, detail.Master.IF_InvOutNo);
            Assert.NotEmpty(detail.AuditLogs);

            var pdf = exportSvc.ExportInventoryOutDetailPdf(detail);
            Assert.NotNull(pdf);
            Assert.True(pdf.Length > 500);
            Assert.Equal("%PDF-", System.Text.Encoding.ASCII.GetString(pdf, 0, 5));

            var xlsx = exportSvc.ExportInventoryOutDetailExcel(detail);
            Assert.NotNull(xlsx);
            Assert.True(xlsx.Length > 1000);
            Assert.Equal((byte)'P', xlsx[0]);
            Assert.Equal((byte)'K', xlsx[1]);
        }
    }

    [Fact]
    public async Task BatchFullDetailEndpoint_ReturnsBatchStampsScanLogsAndFraudAlerts()
    {
        var (db, biz, _, stampSvc, conn) = await NewSeededEnvAsync();
        using (conn)
        {
            var firstBatch = await db.Batches.AsNoTracking().OrderBy(x => x.Id).FirstAsync();
            var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
            var ctrl = new ApiV1Controller(stampSvc, biz, db, null!, tenant);

            var actionRes = await ctrl.GetBatchFullDetail(firstBatch.Id);
            var ok = Assert.IsType<OkObjectResult>(actionRes);
            Assert.NotNull(ok.Value);

            var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);
            Assert.Contains(firstBatch.Code, json);
            Assert.Contains("\"stamps\"", json);
            Assert.Contains("\"scanLogs\"", json);
            Assert.Contains("\"fraudAlerts\"", json);
        }
    }

    [Fact]
    public async Task InventoryOutDetail_NotFound_Returns404Missing()
    {
        var (_, biz, _, _, conn) = await NewSeededEnvAsync();
        using (conn)
        {
            var res = await biz.GetInventoryOutDetailAsync(999999);
            Assert.False(res.Ok);
            Assert.Equal(404, res.StatusCode);
        }
    }
}
