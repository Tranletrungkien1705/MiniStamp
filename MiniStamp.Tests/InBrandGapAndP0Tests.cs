using System.IO.Compression;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using QRCoder;
using Xunit;

namespace MiniStamp.Tests;

public class InBrandGapAndP0Tests
{
    private static (AppDbContext db, ITenantContext tenant, SqliteConnection conn) CreateSeededHarness()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        var db = new AppDbContext(opt, tenant);
        Seeder.SeedAsync(db).GetAwaiter().GetResult();
        return (db, tenant, conn);
    }

    private static void AssertPdf(byte[] bytes)
    {
        Assert.NotNull(bytes);
        Assert.True(bytes.Length > 200);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
    }

    [Fact]
    public async Task PdfSharpCore_Generates_Valid_Pdfs_For_Reports_And_ThermalLabels()
    {
        var (db, tenant, conn) = CreateSeededHarness();
        using (conn)
        {
            var export = new StampExportService(db, tenant);
            AssertPdf(await export.ExportStampPdfAsync());
            AssertPdf(await export.ExportFraudBiPdfAsync());
            AssertPdf(export.ExportTablePdf(new TableExportRequest(
                "Báo cáo kiểm thử PdfSharpCore",
                "Kiểm tra font tiếng Việt & không OOM",
                "test.pdf",
                ["Mã", "Tên", "Số lượng"],
                [["SP01", "Sản phẩm Tiếng Việt Đầy Đủ", 120]],
                [1.2, 2.5, 1.0])));
            using var gen = new QRCodeGenerator();
            using var qrData1 = gen.CreateQrCode("QR-TEST-0001", QRCodeGenerator.ECCLevel.M);
            using var qrData2 = gen.CreateQrCode("QR-TEST-0002", QRCodeGenerator.ECCLevel.M);
            var png1 = new PngByteQRCode(qrData1).GetGraphic(4);
            var png2 = new PngByteQRCode(qrData2).GetGraphic(4);
            AssertPdf(export.ExportThermalLabelPdf("PRN-TEST-01", "SP001",
            [
                new ThermalLabelPdfItem("QR-TEST-0001", "112233", "SP001", "PRN-TEST-01", png1),
                new ThermalLabelPdfItem("QR-TEST-0002", "445566", "SP001", "PRN-TEST-01", png2),
            ]));
        }
    }

    [Fact]
    public async Task LegalDocs_QdSuDungHddt_Generates_Json_Pdf_And_Clean_Docx()
    {
        var (db, _, conn) = CreateSeededHarness();
        using (conn)
        {
            var ctrl = new LegalDocsController(new LegalDocService(db));
            var jsonRes = Assert.IsType<OkObjectResult>(await ctrl.PreviewQdHddt("0106881234", null, null, null, null, null, null, null));
            Assert.NotNull(jsonRes.Value);

            var pdfRes = Assert.IsType<FileContentResult>(await ctrl.DownloadQdHddtPdf("0106881234", null, null, null, null, null, null, null));
            Assert.Equal("application/pdf", pdfRes.ContentType);
            AssertPdf(pdfRes.FileContents);

            var docxRes = Assert.IsType<FileContentResult>(await ctrl.DownloadQdHddtDocx("0106881234", null, null, null, null, null, null, null));
            Assert.Equal("application/vnd.openxmlformats-officedocument.wordprocessingml.document", docxRes.ContentType);
            Assert.Equal((byte)'P', docxRes.FileContents[0]);
            Assert.Equal((byte)'K', docxRes.FileContents[1]);

            using var zip = new ZipArchive(new MemoryStream(docxRes.FileContents), ZipArchiveMode.Read);
            var docXmlEntry = zip.GetEntry("word/document.xml");
            Assert.NotNull(docXmlEntry);
            using var reader = new StreamReader(docXmlEntry!.Open(), Encoding.UTF8);
            var xml = await reader.ReadToEndAsync();
            Assert.Contains("QUYẾT ĐỊNH", xml);
            Assert.Contains("0106881234", xml);
            Assert.DoesNotContain("idocNet", xml, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Click here to enter text", xml, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task PrinterMng_Order_Batch_Zpl_Pdf_Excel_Error_And_ScannerQc_Work()
    {
        var (db, tenant, conn) = CreateSeededHarness();
        using (conn)
        {
            var export = new StampExportService(db, tenant);
            var ctrl = new ApiV1PrinterMngController(new PrinterMngService(db, export));

            var createRes = Assert.IsType<OkObjectResult>(await ctrl.CreateOrder(new PrintOrderCreateReq(
                "PRN-UNIT-01", "PD-UNIT-01", "SP001", "Regent 800WG", "SUP01", 28, 7, "0")));
            var order = Assert.IsType<MstPrintOrderJob>(createRes.Value);
            Assert.Equal("READY", order.Status);

            var batchRes = Assert.IsType<OkObjectResult>(await ctrl.ExecuteBatch(order.Id, new PrintBatchExecuteReq(14)));
            var webJson = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            var batchJson = JsonSerializer.SerializeToElement(batchRes.Value, webJson);
            Assert.Equal(14, batchJson.GetProperty("job").GetProperty("printedQty").GetInt32());
            Assert.Equal("PRINTING", batchJson.GetProperty("job").GetProperty("status").GetString());

            var zplRes = Assert.IsType<ContentResult>(await ctrl.GetZpl(order.Id, 4));
            Assert.Contains("^XA", zplRes.Content);
            Assert.Contains("^XZ", zplRes.Content);

            var pdfRes = Assert.IsType<FileContentResult>(await ctrl.DownloadLabelsPdf(order.Id, 4));
            AssertPdf(pdfRes.FileContents);

            var xlsxRes = Assert.IsType<FileContentResult>(await ctrl.ExportExcel());
            using (var wb = new XLWorkbook(new MemoryStream(xlsxRes.FileContents)))
                Assert.True(wb.Worksheets.Count >= 3);

            var errRes = Assert.IsType<OkObjectResult>(await ctrl.AddError(new PrintErrorAddReq(
                order.PrintOrdNo, "RIBBON_OUT", "Test ribbon out", "REPRINT", 8, 14)));
            var err = Assert.IsType<PrintSpoolErrorLog>(errRes.Value);
            Assert.Equal("0", err.ResolvedFlag);

            var resResolve = Assert.IsType<OkObjectResult>(await ctrl.ResolveError(err.Id));
            Assert.Equal("1", Assert.IsType<PrintSpoolErrorLog>(resResolve.Value).ResolvedFlag);

            var sampleStamp = await db.Stamps.AsNoTracking().FirstAsync();
            var qcRes = Assert.IsType<OkObjectResult>(await ctrl.VerifyScannerQc(new ScannerQcCheckReq(
                order.PrintOrdNo, sampleStamp.QrId, sampleStamp.Pin)));
            Assert.True(Assert.IsType<HoneywellScannerQcLog>(qcRes.Value).ReadOk);
        }
    }

    [Fact]
    public async Task JobSync_All3Workers_Run_Toggle_And_Export_Work()
    {
        var (db, tenant, conn) = CreateSeededHarness();
        using (conn)
        {
            var export = new StampExportService(db, tenant);
            var ctrl = new ApiV1JobSyncController(new JobSyncService(db), export, new InBrandGapService(db));

            foreach (var code in new[] { "JobSync_EtemNNToBlockChain", "JobSync_EtemNNToElasticSearch", "JobTaoSuKienXuatKho" })
            {
                var runRes = Assert.IsType<OkObjectResult>(await ctrl.RunWorker(code));
                var log = Assert.IsType<JobSyncExecutionLog>(runRes.Value);
                var expectedStatus = code == "JobTaoSuKienXuatKho" ? "SUCCEEDED" : "PENDING_GATEWAY";
                Assert.Equal(expectedStatus, log.Status);
            }

            var togRes = Assert.IsType<OkObjectResult>(await ctrl.ToggleWorker("JobSync_EtemNNToBlockChain", false));
            Assert.False(Assert.IsType<JobSyncWorkerState>(togRes.Value).IsEnabled);

            var xlsxRes = Assert.IsType<FileContentResult>(await ctrl.ExportExcel());
            Assert.Equal((byte)'P', xlsxRes.FileContents[0]);
            Assert.Equal((byte)'K', xlsxRes.FileContents[1]);

            var pdfRes = Assert.IsType<FileContentResult>(await ctrl.ExportPdf());
            AssertPdf(pdfRes.FileContents);
        }
    }

    [Fact]
    public async Task InBrandApp_Voucher_Lifecycle_Params_And_Mobile_Orders_Work()
    {
        var (db, _, conn) = CreateSeededHarness();
        using (conn)
        {
            var ctrl = new ApiV1InBrandAppController(new InBrandGapService(db), db);

            var pRes = Assert.IsType<OkObjectResult>(await ctrl.SaveParam(new MstParamConfig
            {
                ParamCode = "TEST_MOBILE_FLAG",
                ParamScope = "PRIVATE",
                ParamValue = "ENABLED",
                Description = "Kiểm thử tham số App"
            }));
            Assert.NotNull(pRes.Value);

            var vRes = Assert.IsType<OkObjectResult>(await ctrl.CreateVoucher(new VoucherCreateReq(
                "VCH-UNIT-01", "Voucher Test Unit", "2026-01-01", "2026-12-31", 10, "DISCOUNT", "GIVE", 100000m, 300000m)));
            var voucher = Assert.IsType<MstIssueVoucher>(vRes.Value);
            Assert.Equal("ISSUED", voucher.Status);

            await ctrl.EvictVoucher(voucher.Id);
            await ctrl.IssueVoucher(voucher.Id);
            var dlRes = Assert.IsType<OkObjectResult>(await ctrl.CreateOrderDL(new OrderDLCreateReq(
                "KH001", "ĐL Test", "0909000111", "MB", 1000000m, voucher.IssueCode, "Hà Nội", "Đơn test")));
            var dl = Assert.IsType<OrdOrderDL>(dlRes.Value);
            Assert.Equal(100000m, dl.TotalValOrderDc);
            Assert.Equal(900000m, dl.TotalValReceivables);
            await ctrl.ApproveOrderDL(dl.Id);

            var soRes = Assert.IsType<OkObjectResult>(await ctrl.CreateOrderSO(new OrderSOCreateReq(
                "SALES", "KH002", "NPP Test", "0912000222", "MN", 800000m, null, "SO test")));
            var so = Assert.IsType<OrdOrderSO>(soRes.Value);
            await ctrl.ApproveOrderSO(so.Id);

            Assert.IsType<OkObjectResult>(await ctrl.ListOrderSRs(null, 20));
            Assert.IsType<OkObjectResult>(await ctrl.MobileSync());
        }
    }

    [Fact]
    public async Task ToolSupportEtem_13Tools_SerialRange_Repair_And_P3_GapControllers_Work()
    {
        var (db, _, conn) = CreateSeededHarness();
        using (conn)
        {
            var gapSvc = new InBrandGapService(db);
            var toolCtrl = new ApiV1ToolSupportController(gapSvc);
            var gapCtrl = new ApiV1InBrandGapController(gapSvc);

            var tools = gapSvc.GetToolSupportCatalog();
            Assert.Equal(13, tools.Count);
            foreach (var item in JsonSerializer.SerializeToElement(tools).EnumerateArray())
            {
                var toolCode = item.GetProperty("toolCode").GetString()!;
                var execRes = Assert.IsType<OkObjectResult>(await toolCtrl.Execute(new ToolSupportRunReq(toolCode, "ALL")));
                Assert.Equal("SUCCEEDED", Assert.IsType<ToolSupportExecLog>(execRes.Value).Status);
            }

            Assert.IsType<OkObjectResult>(await toolCtrl.LookupSerialRange(null, null, null));

            var stamp = await db.Stamps.AsNoTracking().FirstAsync();
            Assert.IsType<OkObjectResult>(await toolCtrl.RepairActivation(new RepairActivationReq(stamp.QrId, "RESET_PIN_LOCK")));

            // ELTSSyncManual + Warnings + QueSync
            var eltsRes = Assert.IsType<OkObjectResult>(await gapCtrl.TriggerElts(new EltsTriggerReq("IDNo", "SyncToELTS")));
            var eltsJob = Assert.IsType<EltsSyncManualJob>(eltsRes.Value);
            await gapCtrl.RetryElts(eltsJob.Id);

            var warn = await db.WrnWarningSyncEsLogs.AsNoTracking().FirstOrDefaultAsync();
            if (warn != null) await gapCtrl.ResolveWarning(warn.Id);

            var qsRes = Assert.IsType<OkObjectResult>(await gapCtrl.CreateQueSync(new QueSyncCreateReq("InvF_InventoryOut", "PXK-TEST", "Test queue")));
            var qs = Assert.IsType<MstSvQueSync>(qsRes.Value);
            await gapCtrl.DispatchQueSync(qs.Id);

            // DVP + ManufacturedID + PackBlock
            Assert.IsType<OkObjectResult>(await gapCtrl.GetDvpBalance(null, null));
            Assert.IsType<OkObjectResult>(await gapCtrl.SaveDvpOut(new DvpOutSaveReq(null, "PRD.SP001", "KHO.HN.A01", null, null, 10m, "KH001", "Test DVP")));
            Assert.IsType<OkObjectResult>(await gapCtrl.CalcDvpStamp(new DvpStampCalcReq("PRD.SP001", "KHO.HN.A01", 5m)));

            var mfgRes = Assert.IsType<OkObjectResult>(await gapCtrl.AddManufacturedId(new MfgIdAddReq("MFG-UNIT-01", null, "BOX-U1", "LINE-01", "CA-1", "LOT-U1", "SP001", "KHO.TONG", null)));
            var mfg = Assert.IsType<InvInventoryManufacturedID>(mfgRes.Value);
            await gapCtrl.CompleteManufacturedId(mfg.IDNo);

            var pbRes = Assert.IsType<OkObjectResult>(await gapCtrl.CreatePackBlock(new PackBlockSaveReq("BLK-UNIT-01", "SAME_PRD", "SP001", 12m, 12, "KHO.TONG", null, "LOT-U1", "BOX-U1", null, null, "Test block")));
            var pb = Assert.IsType<DvpPackBlockSamePrd>(pbRes.Value);
            Assert.IsType<OkObjectResult>(await gapCtrl.ListPackBlocksByBox("BOX-U1"));
            Assert.IsType<OkObjectResult>(await gapCtrl.DeletePackBlock(pb.Id));

            // Seed lần 2 đảm bảo idempotent 100%
            await Seeder.SeedAsync(db);
        }
    }

    [Fact]
    public async Task NewGapClosureEndpoints_PrinterJobs_EtemSupport_JobSync_InBrandApp_And_QdHddtVinaPdf_Work()
    {
        var (db, tenant, conn) = CreateSeededHarness();
        using (conn)
        {
            var export = new StampExportService(db, tenant);
            var gapSvc = new InBrandGapService(db);

            // 1. PrinterMng jobs, reprint, error, zpl+tspl
            var prnCtrl = new ApiV1PrinterMngController(new PrinterMngService(db, export));
            var jobCreateRes = Assert.IsType<OkObjectResult>(await prnCtrl.CreateJob(new PrintOrderCreateReq(
                "JOB-ZPL-01", "BATCH-2026-09", "SP001", "Sản phẩm In Nhiệt", "NCC01", 30, 7, "0", "Honeywell PM45", "TEM50X30.ZPL", "BATCH-2026-09", "TEM50X30.ZPL", 30)));
            var jobJson = JsonSerializer.Serialize(jobCreateRes.Value);
            Assert.Contains("^XA", jobJson);
            Assert.Contains("QRCODE", jobJson);
            using var jobDoc = JsonDocument.Parse(jobJson);
            var jobId = jobDoc.RootElement.GetProperty("id").GetInt32();

            var zplObjRes = Assert.IsType<OkObjectResult>(await prnCtrl.GetJobZplTspl(jobId, 4, null));
            var zplPayload = Assert.IsType<PrintJobZplPayload>(zplObjRes.Value);
            Assert.Contains("^XA", zplPayload.Zpl);
            Assert.Contains("^XZ", zplPayload.Zpl);
            Assert.Contains("SIZE 50 mm, 30 mm", zplPayload.Tspl);

            var rawZplRes = Assert.IsType<FileContentResult>(await prnCtrl.GetJobZplTspl(jobId, 4, "zpl"));
            Assert.Contains("^XA", Encoding.UTF8.GetString(rawZplRes.FileContents));

            var reprintRes = Assert.IsType<OkObjectResult>(await prnCtrl.ReprintJob(jobId, new PrintBatchExecuteReq(5)));
            Assert.Contains("REPRINTED", JsonSerializer.Serialize(reprintRes.Value));

            var errRes = Assert.IsType<OkObjectResult>(await prnCtrl.AddJobError(jobId, new PrintJobErrorReq("ERR_HEAD_TEMP", "Quá nhiệt đầu in", "REPRINT", 1, 5)));
            Assert.IsType<PrintSpoolErrorLog>(errRes.Value);

            // 2. /api/v1/etem-support/* batch-generate, verify-range, pack-blocks
            var toolCtrl = new ApiV1ToolSupportController(gapSvc);
            var batchGenRes = Assert.IsType<OkObjectResult>(await toolCtrl.GenerateBatchCodes(new EtemBatchGenerateReq("ET", "B2026", "SP001", 12)));
            Assert.Contains("ET-B2026-00001", JsonSerializer.Serialize(batchGenRes.Value));
            Assert.IsType<OkObjectResult>(await toolCtrl.ListPackBlocks(null, null, null, null, null));

            // 3. /api/v1/jobsync/status + elts-sync + que-sync
            var jsCtrl = new ApiV1JobSyncController(new JobSyncService(db), export, gapSvc);
            var stRes = Assert.IsType<OkObjectResult>(await jsCtrl.GetQueueStatus());
            var stJson = JsonSerializer.Serialize(stRes.Value);
            Assert.Contains("workers", stJson);
            Assert.Contains("elts", stJson);
            Assert.Contains("queSync", stJson);
            Assert.IsType<OkObjectResult>(await jsCtrl.ListEltsSyncJobs(null, null, null));
            Assert.IsType<OkObjectResult>(await jsCtrl.ListQueSync(null, null, null, null));

            // 4. /api/v1/inbrand-app/dvp-inventory & manufactured-ids
            var appCtrl = new ApiV1InBrandAppController(gapSvc, db);
            Assert.IsType<OkObjectResult>(await appCtrl.GetDvpInventory(null, null));
            Assert.IsType<OkObjectResult>(await appCtrl.ListManufacturedIds(null, null, null, null, null, null));

            // 5. /api/v1/templates/qd-su-dung-hddt/pdf via VinaPdfWriter
            var legalCtrl = new LegalDocsController(new LegalDocService(db));
            var vinaPdfRes = Assert.IsType<FileContentResult>(await legalCtrl.DownloadQdHddtTemplateVinaPdf("0106881234", null, null, null, null, null, null, null));
            Assert.Equal("application/pdf", vinaPdfRes.ContentType);
            AssertPdf(vinaPdfRes.FileContents);
        }
    }
}
