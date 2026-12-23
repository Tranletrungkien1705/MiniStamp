using System.Text;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record PrintOrderCreateReq(
    string? PrintOrdNo,
    string? OrderPDNo,
    string? ProductCode,
    string? ProductName,
    string? SupplierCode,
    int PrintQty = 70,
    int KeyPerJob = 7,
    string? FlagOffset = "0",
    string? PrinterName = null,
    string? TemplateCode = null,
    string? BatchCode = null,
    string? LabelTemplate = null,
    int? Quantity = null);

public sealed record PrintBatchExecuteReq(int BatchQty = 14);

public sealed record PrintJobErrorReq(
    string? ErrorCode,
    string? ErrorDetail,
    string? ActionTaken = "REPRINT",
    int ReprintFromSeq = 1,
    int ReprintToSeq = 7);

public sealed record PrintJobZplPayload(
    int Id,
    string PrintOrdNo,
    string OrderPDNo,
    string ProductCode,
    string ProductName,
    string PrinterName,
    string TemplateCode,
    int Count,
    string Zpl,
    string Tspl,
    object WebSerial);

public sealed record PrintErrorAddReq(
    string PrintOrdNo,
    string ErrorCode,
    string ErrorDetail,
    string? ActionTaken = "REPRINT",
    int ReprintFromSeq = 1,
    int ReprintToSeq = 7);

public sealed record ScannerQcCheckReq(
    string PrintOrdNo,
    string QrId,
    string? Pin,
    string? ScannerPort1 = "COM3 · Honeywell 1950g",
    string? ScannerPort2 = "COM4 · Honeywell HF600");

public interface IPrinterMngService
{
    Task<List<MstPrintOrderJob>> ListOrdersAsync(string? q, string? status);
    Task<BizResult<MstPrintOrderJob>> CreateOrderAsync(PrintOrderCreateReq req, string actor = "api");
    Task<BizResult<object>> ExecutePrintBatchAsync(int id, int batchQty, string actor = "api");
    Task<BizResult<object>> ReprintJobAsync(int id, int count = 12, string actor = "api");
    Task<BizResult<PrintSpoolErrorLog>> AddJobErrorAsync(int id, PrintJobErrorReq req, string actor = "api");
    Task<BizResult<string>> BuildZplForOrderAsync(int id, int count = 12);
    Task<BizResult<PrintJobZplPayload>> BuildZplAndTsplForOrderAsync(int id, int count = 12);
    Task<BizResult<byte[]>> BuildThermalLabelsPdfAsync(int id, int count = 12);
    Task<byte[]> ExportOrdersExcelAsync();
    Task<List<PrintSpoolErrorLog>> ListErrorsAsync(string? printOrdNo);
    Task<BizResult<PrintSpoolErrorLog>> AddErrorAndReprintAsync(PrintErrorAddReq req, string actor = "api");
    Task<BizResult<PrintSpoolErrorLog>> ResolveErrorAsync(int id, string actor = "api");
    Task<List<HoneywellScannerQcLog>> ListScannerQcLogsAsync(string? printOrdNo);
    Task<BizResult<HoneywellScannerQcLog>> VerifyScannerQcAsync(ScannerQcCheckReq req);
}

/// <summary>
/// Nghiệp vụ quản lý Lệnh in tem nhiệt Honeywell, sinh ZPL/PDF, kiểm tra 2 đầu quét QC và bù lỗi in lại
/// (chuyển đổi 1:1 từ 2019.6.InBrandCloud/Dev/PrinterMng).
/// </summary>
public sealed class PrinterMngService(AppDbContext db, IStampExportService exportSvc) : IPrinterMngService
{
    public async Task<List<MstPrintOrderJob>> ListOrdersAsync(string? q, string? status)
    {
        var query = db.MstPrintOrderJobs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.PrintOrdNo.Contains(kw) || x.ProductName.Contains(kw) || x.ProductCode.Contains(kw));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstPrintOrderJob>> CreateOrderAsync(PrintOrderCreateReq req, string actor = "api")
    {
        var effectiveQty = req.Quantity.HasValue && req.Quantity.Value > 0 ? req.Quantity.Value : req.PrintQty;
        if (effectiveQty <= 0)
            return BizResult<MstPrintOrderJob>.Bad("PrinterMng_InvalidQty", "Số lượng tem cần in phải > 0.");

        var prodCode = string.IsNullOrWhiteSpace(req.ProductCode) ? "PRD.SP001" : req.ProductCode.Trim();
        var prod = await db.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductCode == prodCode || p.Code == prodCode);
        var prodName = !string.IsNullOrWhiteSpace(req.ProductName)
            ? req.ProductName.Trim()
            : prod?.Name ?? "Sản phẩm dán tem QR";

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var code = string.IsNullOrWhiteSpace(req.PrintOrdNo)
            ? $"LENH-IN-{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(100, 1000)}"
            : req.PrintOrdNo.Trim().ToUpperInvariant();
        var sysNo = $"PIN.SYS.{DateTime.UtcNow:yyyyMMddHHmmssfff}{Random.Shared.Next(100, 1000)}";
        var seqStart = (await db.MstPrintOrderJobs.MaxAsync(x => (int?)x.SeqEnd) ?? 0) + 1;
        var effectiveOrderPd = !string.IsNullOrWhiteSpace(req.BatchCode)
            ? req.BatchCode.Trim()
            : !string.IsNullOrWhiteSpace(req.OrderPDNo)
                ? req.OrderPDNo.Trim()
                : $"SX-{DateTime.UtcNow:yyyy-MMdd}";
        var effectiveTemplate = !string.IsNullOrWhiteSpace(req.LabelTemplate)
            ? req.LabelTemplate.Trim()
            : !string.IsNullOrWhiteSpace(req.TemplateCode)
                ? req.TemplateCode.Trim()
                : "TEM40X30.ZPL";

        var entity = new MstPrintOrderJob
        {
            PrintOrdNoSys = sysNo,
            PrintOrdNo = code,
            OrderPDNo = effectiveOrderPd,
            ProductCode = prod?.ProductCode ?? prodCode,
            ProductCodeUser = prod?.Code ?? prodCode,
            ProductName = prodName,
            SupplierCode = string.IsNullOrWhiteSpace(req.SupplierCode) ? "NCC.TEMQR.01" : req.SupplierCode.Trim(),
            PrintQty = effectiveQty,
            PrintedQty = 0,
            PrintRemainQty = effectiveQty,
            FlagOffset = req.FlagOffset == "1" ? "1" : "0",
            PrinterName = string.IsNullOrWhiteSpace(req.PrinterName) ? "Honeywell PX940 (203dpi)" : req.PrinterName.Trim(),
            TemplateCode = effectiveTemplate,
            SeqStart = seqStart,
            SeqEnd = seqStart + effectiveQty - 1,
            KeyPerJob = Math.Clamp(req.KeyPerJob, 1, 50),
            Status = "READY",
            CreatedBy = actor,
            CreatedDTimeUTC = nowUtc,
            LogLUDTimeUTC = nowUtc
        };
        db.MstPrintOrderJobs.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<MstPrintOrderJob>.Success(entity);
    }

    public async Task<BizResult<object>> ExecutePrintBatchAsync(int id, int batchQty, string actor = "api")
    {
        var job = await db.MstPrintOrderJobs.FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<object>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem.");
        if (job.PrintRemainQty <= 0)
            return BizResult<object>.Bad("PrinterMng_AlreadyCompleted", "Lệnh in đã hoàn tất 100% số lượng.");

        var qty = Math.Clamp(batchQty <= 0 ? job.KeyPerJob : batchQty, 1, job.PrintRemainQty);
        job.PrintedQty += qty;
        job.PrintRemainQty = Math.Max(0, job.PrintQty - job.PrintedQty);
        job.Status = job.PrintRemainQty == 0 ? "COMPLETED" : "PRINTING";
        job.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();

        var stamps = await PickStampsForOrderAsync(job, Math.Min(qty, 20));
        var zpl = BuildZpl(job, stamps);
        return BizResult<object>.Success(new
        {
            job,
            batchPrinted = qty,
            spoolWindow = $"{job.SeqStart + job.PrintedQty - qty}..{job.SeqStart + job.PrintedQty - 1}",
            stampsCount = stamps.Count,
            zplPreview = zpl
        });
    }

    public async Task<BizResult<string>> BuildZplForOrderAsync(int id, int count = 12)
    {
        var job = await db.MstPrintOrderJobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<string>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem.");

        var stamps = await PickStampsForOrderAsync(job, Math.Clamp(count, 1, 60));
        return BizResult<string>.Success(BuildZpl(job, stamps));
    }

    public async Task<BizResult<PrintJobZplPayload>> BuildZplAndTsplForOrderAsync(int id, int count = 12)
    {
        var job = await db.MstPrintOrderJobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<PrintJobZplPayload>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem.");

        var take = Math.Clamp(count, 1, 60);
        var stamps = await PickStampsForOrderAsync(job, take);
        var zpl = BuildZpl(job, stamps);
        var tspl = BuildTspl(job, stamps);
        return BizResult<PrintJobZplPayload>.Success(new PrintJobZplPayload(
            job.Id,
            job.PrintOrdNo,
            job.OrderPDNo,
            job.ProductCodeUser ?? job.ProductCode,
            job.ProductName,
            job.PrinterName,
            job.TemplateCode,
            stamps.Count,
            zpl,
            tspl,
            new { baudRate = 9600, dataBits = 8, stopBits = 1, parity = "none", protocol = "ZPL-II / TSPL" }));
    }

    public async Task<BizResult<object>> ReprintJobAsync(int id, int count = 12, string actor = "api")
    {
        var job = await db.MstPrintOrderJobs.FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<object>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem để in lại.");

        var take = Math.Clamp(count <= 0 ? job.KeyPerJob : count, 1, 60);
        job.FlagOffset = "1";
        job.Status = "REPRINTED";
        job.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();

        var stamps = await PickStampsForOrderAsync(job, take);
        return BizResult<object>.Success(new
        {
            job,
            reprintCount = stamps.Count,
            reprintedBy = actor,
            zpl = BuildZpl(job, stamps),
            tspl = BuildTspl(job, stamps)
        });
    }

    public async Task<BizResult<PrintSpoolErrorLog>> AddJobErrorAsync(int id, PrintJobErrorReq req, string actor = "api")
    {
        var job = await db.MstPrintOrderJobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<PrintSpoolErrorLog>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem để ghi nhận lỗi.");

        return await AddErrorAndReprintAsync(new PrintErrorAddReq(
            job.PrintOrdNo,
            string.IsNullOrWhiteSpace(req.ErrorCode) ? "ERR_THERMAL_FEED" : req.ErrorCode,
            string.IsNullOrWhiteSpace(req.ErrorDetail) ? $"Lỗi in nhiệt tại lệnh {job.PrintOrdNo}" : req.ErrorDetail,
            string.IsNullOrWhiteSpace(req.ActionTaken) ? "REPRINT" : req.ActionTaken,
            req.ReprintFromSeq > 0 ? req.ReprintFromSeq : job.SeqStart,
            req.ReprintToSeq >= req.ReprintFromSeq ? req.ReprintToSeq : job.SeqStart + Math.Max(0, job.KeyPerJob - 1)), actor);
    }

    public async Task<BizResult<byte[]>> BuildThermalLabelsPdfAsync(int id, int count = 12)
    {
        var job = await db.MstPrintOrderJobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (job is null)
            return BizResult<byte[]>.Missing("PrinterMng_OrderNotFound", "Không tìm thấy lệnh in tem.");

        var stamps = await PickStampsForOrderAsync(job, Math.Clamp(count, 1, 30));
        var verifyBase = (Environment.GetEnvironmentVariable("PUBLIC_VERIFY_BASE_URL") ?? "https://vinacore-ministamp.vercel.app").TrimEnd('/');
        var items = stamps.Select(s => new ThermalLabelPdfItem(
            s.QrId,
            s.Pin,
            job.ProductName,
            job.PrintOrdNo,
            QrService.PngBytes($"{verifyBase}/#/public-verify?code={s.QrId}&pin={s.Pin}", 4))).ToList();

        return BizResult<byte[]>.Success(exportSvc.ExportThermalLabelPdf(job.PrintOrdNo, job.ProductName, items));
    }

    public async Task<byte[]> ExportOrdersExcelAsync()
    {
        var orders = await db.MstPrintOrderJobs.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var errors = await db.PrintSpoolErrorLogs.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var qcs = await db.HoneywellScannerQcLogs.AsNoTracking().OrderByDescending(x => x.Id).Take(200).ToListAsync();

        using var wb = new XLWorkbook();
        var ws1 = wb.Worksheets.Add("LenhInTem");
        string[] h1 = ["Mã lệnh in", "Mã SP", "Sản phẩm", "Máy in Honeywell", "Tổng SL", "Đã in", "Còn lại", "Loại lệnh", "Trạng thái"];
        for (int i = 0; i < h1.Length; i++) { ws1.Cell(1, i + 1).Value = h1[i]; ws1.Cell(1, i + 1).Style.Font.Bold = true; }
        for (int r = 0; r < orders.Count; r++)
        {
            var o = orders[r];
            ws1.Cell(r + 2, 1).Value = o.PrintOrdNo;
            ws1.Cell(r + 2, 2).Value = o.ProductCodeUser ?? o.ProductCode;
            ws1.Cell(r + 2, 3).Value = o.ProductName;
            ws1.Cell(r + 2, 4).Value = o.PrinterName;
            ws1.Cell(r + 2, 5).Value = o.PrintQty;
            ws1.Cell(r + 2, 6).Value = o.PrintedQty;
            ws1.Cell(r + 2, 7).Value = o.PrintRemainQty;
            ws1.Cell(r + 2, 8).Value = o.FlagOffset == "1" ? "Bù lỗi" : "Thường";
            ws1.Cell(r + 2, 9).Value = o.Status;
        }
        ws1.Columns().AdjustToContents();

        var ws2 = wb.Worksheets.Add("Loi_InBu");
        string[] h2 = ["Lệnh in", "Mã lỗi", "Chi tiết lỗi", "Hành động", "Dải in lại", "Đã xử lý", "Thời gian"];
        for (int i = 0; i < h2.Length; i++) { ws2.Cell(1, i + 1).Value = h2[i]; ws2.Cell(1, i + 1).Style.Font.Bold = true; }
        for (int r = 0; r < errors.Count; r++)
        {
            var e = errors[r];
            ws2.Cell(r + 2, 1).Value = e.PrintOrdNo;
            ws2.Cell(r + 2, 2).Value = e.ErrorCode;
            ws2.Cell(r + 2, 3).Value = e.ErrorDetail;
            ws2.Cell(r + 2, 4).Value = e.ActionTaken;
            ws2.Cell(r + 2, 5).Value = $"{e.ReprintFromSeq}..{e.ReprintToSeq}";
            ws2.Cell(r + 2, 6).Value = e.ResolvedFlag == "1" ? "Đã xử lý" : "Đang mở";
            ws2.Cell(r + 2, 7).Value = e.CreatedDTimeUTC ?? "";
        }
        ws2.Columns().AdjustToContents();

        var ws3 = wb.Worksheets.Add("Honeywell_QC");
        string[] h3 = ["Lệnh in", "Scanner 1", "Scanner 2", "QR ID", "PIN", "Đạt QC", "Thông báo", "Thời gian"];
        for (int i = 0; i < h3.Length; i++) { ws3.Cell(1, i + 1).Value = h3[i]; ws3.Cell(1, i + 1).Style.Font.Bold = true; }
        for (int r = 0; r < qcs.Count; r++)
        {
            var q = qcs[r];
            ws3.Cell(r + 2, 1).Value = q.PrintOrdNo;
            ws3.Cell(r + 2, 2).Value = q.ScannerPort1;
            ws3.Cell(r + 2, 3).Value = q.ScannerPort2;
            ws3.Cell(r + 2, 4).Value = q.QrIdScanned;
            ws3.Cell(r + 2, 5).Value = q.PinScanned ?? "";
            ws3.Cell(r + 2, 6).Value = q.ReadOk ? "OK" : "FAIL";
            ws3.Cell(r + 2, 7).Value = q.QcMessage;
            ws3.Cell(r + 2, 8).Value = q.ScannedDTimeUTC ?? "";
        }
        ws3.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public async Task<List<PrintSpoolErrorLog>> ListErrorsAsync(string? printOrdNo)
    {
        var q = db.PrintSpoolErrorLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(printOrdNo))
            q = q.Where(x => x.PrintOrdNo == printOrdNo.Trim());
        return await q.OrderByDescending(x => x.Id).ToListAsync();
    }

    public async Task<BizResult<PrintSpoolErrorLog>> AddErrorAndReprintAsync(PrintErrorAddReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.PrintOrdNo) || string.IsNullOrWhiteSpace(req.ErrorCode))
            return BizResult<PrintSpoolErrorLog>.Bad("PrinterMng_InvalidError", "Cần mã lệnh in và mã lỗi.");

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var err = new PrintSpoolErrorLog
        {
            PrintOrdNo = req.PrintOrdNo.Trim(),
            ErrorCode = req.ErrorCode.Trim().ToUpperInvariant(),
            ErrorDetail = string.IsNullOrWhiteSpace(req.ErrorDetail) ? "Lỗi in tem cần kiểm tra" : req.ErrorDetail.Trim(),
            ActionTaken = string.IsNullOrWhiteSpace(req.ActionTaken) ? "REPRINT" : req.ActionTaken.Trim().ToUpperInvariant(),
            ReprintFromSeq = req.ReprintFromSeq,
            ReprintToSeq = Math.Max(req.ReprintFromSeq, req.ReprintToSeq),
            ResolvedFlag = "0",
            CreatedDTimeUTC = nowUtc,
            CreatedBy = actor
        };
        db.PrintSpoolErrorLogs.Add(err);
        if (err.ActionTaken == "PAUSE_SPOOLER")
        {
            var job = await db.MstPrintOrderJobs.FirstOrDefaultAsync(x => x.PrintOrdNo == err.PrintOrdNo);
            if (job != null) job.Status = "PAUSED";
        }
        await db.SaveChangesAsync();
        return BizResult<PrintSpoolErrorLog>.Success(err);
    }

    public async Task<BizResult<PrintSpoolErrorLog>> ResolveErrorAsync(int id, string actor = "api")
    {
        var err = await db.PrintSpoolErrorLogs.FirstOrDefaultAsync(x => x.Id == id);
        if (err is null)
            return BizResult<PrintSpoolErrorLog>.Missing("PrinterMng_ErrorNotFound", "Không tìm thấy nhật ký lỗi.");
        err.ResolvedFlag = "1";
        err.ActionTaken = "REPRINT_DONE";
        var job = await db.MstPrintOrderJobs.FirstOrDefaultAsync(x => x.PrintOrdNo == err.PrintOrdNo && x.Status == "PAUSED");
        if (job != null) job.Status = "READY";
        await db.SaveChangesAsync();
        return BizResult<PrintSpoolErrorLog>.Success(err);
    }

    public async Task<List<HoneywellScannerQcLog>> ListScannerQcLogsAsync(string? printOrdNo)
    {
        var q = db.HoneywellScannerQcLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(printOrdNo))
            q = q.Where(x => x.PrintOrdNo == printOrdNo.Trim());
        return await q.OrderByDescending(x => x.Id).Take(200).ToListAsync();
    }

    public async Task<BizResult<HoneywellScannerQcLog>> VerifyScannerQcAsync(ScannerQcCheckReq req)
    {
        if (string.IsNullOrWhiteSpace(req.QrId))
            return BizResult<HoneywellScannerQcLog>.Bad("PrinterMng_QrRequired", "Cần mã QR cần quét QC.");

        var qr = req.QrId.Trim();
        var stamp = await db.Stamps.AsNoTracking().FirstOrDefaultAsync(s => s.QrId == qr);
        bool pinOk = stamp != null && (string.IsNullOrWhiteSpace(req.Pin) || string.Equals(stamp.Pin, req.Pin.Trim(), StringComparison.Ordinal));
        bool ok = stamp != null && pinOk;

        var qc = new HoneywellScannerQcLog
        {
            PrintOrdNo = string.IsNullOrWhiteSpace(req.PrintOrdNo) ? "LENH-IN-2601" : req.PrintOrdNo.Trim(),
            ScannerPort1 = string.IsNullOrWhiteSpace(req.ScannerPort1) ? "COM3 · Honeywell 1950g" : req.ScannerPort1.Trim(),
            ScannerPort2 = string.IsNullOrWhiteSpace(req.ScannerPort2) ? "COM4 · Honeywell HF600" : req.ScannerPort2.Trim(),
            QrIdScanned = qr,
            PinScanned = req.Pin?.Trim(),
            ReadOk = ok,
            AlarmTriggered = !ok,
            QcMessage = ok
                ? $"QC PASS: 2 đầu đọc khớp QR {qr} & PIN {stamp!.Pin}"
                : stamp == null
                    ? $"QC FAIL: Không tìm thấy mã QR '{qr}' trong CSDL phát hành — kích hoạt còi cảnh báo"
                    : $"QC FAIL: Sai mã PIN phủ cào đối chiếu trên tem '{qr}' — kích hoạt còi dừng cuộn",
            ScannedDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        };
        db.HoneywellScannerQcLogs.Add(qc);
        await db.SaveChangesAsync();
        return BizResult<HoneywellScannerQcLog>.Success(qc);
    }

    private async Task<List<(string QrId, string Pin)>> PickStampsForOrderAsync(MstPrintOrderJob job, int count)
    {
        var dbStamps = await db.Stamps.AsNoTracking()
            .Include(s => s.Product)
            .OrderByDescending(s => s.Product != null && s.Product.ProductCode == job.ProductCode)
            .ThenBy(s => s.Id)
            .Take(count)
            .Select(s => new { s.QrId, s.Pin })
            .ToListAsync();

        var list = dbStamps.Select(x => (x.QrId, x.Pin)).ToList();
        for (int i = list.Count; i < count; i++)
            list.Add(($"{job.PrintOrdNo}-{(job.SeqStart + i):D5}", $"{(100000 + (i * 7919) % 899999):D6}"));
        return list;
    }

    private static string BuildZpl(MstPrintOrderJob job, List<(string QrId, string Pin)> stamps)
    {
        var verifyBase = (Environment.GetEnvironmentVariable("PUBLIC_VERIFY_BASE_URL") ?? "https://vinacore-ministamp.vercel.app").TrimEnd('/');
        var sb = new StringBuilder();
        int idx = 0;
        foreach (var (qrId, pin) in stamps)
        {
            idx++;
            sb.AppendLine("^XA");
            sb.AppendLine("^CI28");
            sb.AppendLine("^FO24,18^A0N,22,22^FDMINISTAMP QR SHIELD^FS");
            sb.AppendLine($"^FO24,44^BQN,2,5^FDQA,{verifyBase}/#/public-verify?code={qrId}&PIN={pin}^FS");
            sb.AppendLine($"^FO175,48^A0N,22,22^FDID: {qrId}^FS");
            sb.AppendLine($"^FO175,78^A0N,22,22^FDPIN: {pin}^FS");
            sb.AppendLine($"^FO175,108^A0N,18,18^FDSP: {job.ProductCodeUser ?? job.ProductCode}^FS");
            sb.AppendLine($"^FO175,134^A0N,18,18^FDLenh: {job.PrintOrdNo} #{job.SeqStart + idx - 1}^FS");
            sb.AppendLine("^XZ");
        }
        return sb.ToString();
    }

    private static string BuildTspl(MstPrintOrderJob job, List<(string QrId, string Pin)> stamps)
    {
        var verifyBase = (Environment.GetEnvironmentVariable("PUBLIC_VERIFY_BASE_URL") ?? "https://vinacore-ministamp.vercel.app").TrimEnd('/');
        var sb = new StringBuilder();
        sb.AppendLine("SIZE 50 mm, 30 mm");
        sb.AppendLine("GAP 2 mm, 0 mm");
        sb.AppendLine("SPEED 4");
        sb.AppendLine("DENSITY 10");
        sb.AppendLine("DIRECTION 1");
        int idx = 0;
        foreach (var (qrId, pin) in stamps)
        {
            idx++;
            sb.AppendLine("CLS");
            sb.AppendLine("TEXT 24,14,\"3\",0,1,1,\"MINISTAMP QR SHIELD\"");
            sb.AppendLine($"QRCODE 24,42,M,4,A,0,\"{verifyBase}/#/public-verify?code={qrId}&PIN={pin}\"");
            sb.AppendLine($"TEXT 175,46,\"2\",0,1,1,\"ID: {qrId}\"");
            sb.AppendLine($"TEXT 175,76,\"2\",0,1,1,\"PIN: {pin}\"");
            sb.AppendLine($"TEXT 175,106,\"2\",0,1,1,\"SP: {job.ProductCodeUser ?? job.ProductCode}\"");
            sb.AppendLine($"TEXT 175,134,\"1\",0,1,1,\"Lenh: {job.PrintOrdNo} #{job.SeqStart + idx - 1}\"");
            sb.AppendLine("PRINT 1,1");
        }
        return sb.ToString();
    }
}
