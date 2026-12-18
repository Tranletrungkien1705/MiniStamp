using System.Globalization;
using System.Text.Json;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record TableExportRequest(
    string? Title,
    string? Subtitle,
    string? FileName,
    List<string>? Headers,
    List<List<object?>>? Rows,
    List<double>? ColumnWidths);

public sealed record ThermalLabelPdfItem(string QrId, string Pin, string ProductName, string OrderNo, byte[] QrPng);

public interface IStampExportService
{
    Task<byte[]> ExportStampExcelAsync();
    Task<byte[]> ExportStampPdfAsync();
    Task<byte[]> ExportFraudBiExcelAsync(string? areaCode = null);
    Task<byte[]> ExportFraudBiPdfAsync(string? areaCode = null);
    byte[] ExportTableExcel(TableExportRequest req);
    byte[] ExportTablePdf(TableExportRequest req);
    byte[] ExportThermalLabelPdf(string orderNo, string productName, IReadOnlyList<ThermalLabelPdfItem> labels);
    byte[] ExportInventoryInDetailPdf(InventoryInDetailResult detail);
    byte[] ExportInventoryInDetailExcel(InventoryInDetailResult detail);
    byte[] ExportInventoryOutDetailPdf(InventoryOutDetailResult detail);
    byte[] ExportInventoryOutDetailExcel(InventoryOutDetailResult detail);
}

public sealed class StampExportService(AppDbContext db, ITenantContext tenant) : IStampExportService
{
    public async Task<byte[]> ExportStampExcelAsync()
    {
        var batches = await db.Batches
            .Include(b => b.Product)
            .OrderByDescending(b => b.CreatedAt)
            .AsNoTracking().ToListAsync();

        var stamps = await db.Stamps
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .OrderByDescending(s => s.Id)
            .Take(2000)
            .AsNoTracking().ToListAsync();

        var scanLogs = await db.ScanLogs
            .OrderByDescending(l => l.ScannedAt)
            .Take(2000)
            .AsNoTracking()
            .ToListAsync();

        var stampById = stamps.ToDictionary(s => s.Id, s => s);

        using var wb = new XLWorkbook();

        // Sheet 1: Lô tem QR
        var wsBatch = wb.Worksheets.Add("LoTem_QR");
        string[] batchHeaders = { "Mã lô tem", "Mã SP", "Tên sản phẩm", "Số lô SX", "Ngày SX", "Số lượng tem", "Người tạo", "Ngày phát hành" };
        double[] batchWidths = { 20, 16, 30, 18, 13, 14, 18, 18 };
        WriteHeader(wsBatch, batchHeaders, batchWidths);
        for (int i = 0; i < batches.Count; i++)
        {
            var b = batches[i];
            int r = i + 2;
            wsBatch.Cell(r, 1).Value = b.Code;
            wsBatch.Cell(r, 2).Value = b.Product?.Code ?? "";
            wsBatch.Cell(r, 3).Value = b.Product?.Name ?? "—";
            wsBatch.Cell(r, 4).Value = b.LotNo;
            wsBatch.Cell(r, 5).Value = b.MfgDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            wsBatch.Cell(r, 6).Value = b.Quantity;
            wsBatch.Cell(r, 7).Value = b.CreatedBy;
            wsBatch.Cell(r, 8).Value = b.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            StyleDataRow(wsBatch, r, batchHeaders.Length, i % 2 == 1);
        }

        // Sheet 2: Tem QR & Kích hoạt bảo hành
        var wsStamps = wb.Worksheets.Add("Tem_KichHoat");
        string[] stampHeaders = { "QR ID", "Mã PIN", "Mã lô", "Sản phẩm", "Trạng thái", "Lượt quét", "SĐT kích hoạt", "Ngày kích hoạt", "Hạn bảo hành", "Trúng thưởng" };
        double[] stampWidths = { 22, 14, 18, 28, 16, 12, 16, 18, 14, 22 };
        WriteHeader(wsStamps, stampHeaders, stampWidths);
        for (int i = 0; i < stamps.Count; i++)
        {
            var s = stamps[i];
            int r = i + 2;
            wsStamps.Cell(r, 1).Value = s.QrId;
            wsStamps.Cell(r, 2).Value = s.Pin;
            wsStamps.Cell(r, 3).Value = s.Batch?.Code ?? "";
            wsStamps.Cell(r, 4).Value = s.Product?.Name ?? "—";
            wsStamps.Cell(r, 5).Value = Ui.Status(s.Status).text;
            wsStamps.Cell(r, 6).Value = s.ScanCount;
            wsStamps.Cell(r, 7).Value = s.ActivatedPhone ?? "";
            wsStamps.Cell(r, 8).Value = s.ActivatedAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? "";
            wsStamps.Cell(r, 9).Value = s.WarrantyEnd?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";
            wsStamps.Cell(r, 10).Value = s.PrizeWon ?? "";
            StyleDataRow(wsStamps, r, stampHeaders.Length, i % 2 == 1);
        }

        // Sheet 3: Nhật ký quét & Cảnh báo chống giả
        var wsAlerts = wb.Worksheets.Add("CanhBao_Quet");
        string[] alertHeaders = { "ID Log", "QR ID", "Sản phẩm", "Thời gian quét", "Địa chỉ IP", "Kết quả / Cảnh báo", "Lượt quét tem" };
        double[] alertWidths = { 10, 22, 28, 18, 18, 24, 14 };
        WriteHeader(wsAlerts, alertHeaders, alertWidths);
        for (int i = 0; i < scanLogs.Count; i++)
        {
            var log = scanLogs[i];
            int r = i + 2;
            stampById.TryGetValue(log.StampId, out var st);
            wsAlerts.Cell(r, 1).Value = log.Id;
            wsAlerts.Cell(r, 2).Value = st?.QrId ?? $"#{log.StampId}";
            wsAlerts.Cell(r, 3).Value = st?.Product?.Name ?? "—";
            wsAlerts.Cell(r, 4).Value = log.ScannedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            wsAlerts.Cell(r, 5).Value = log.Ip ?? "—";
            wsAlerts.Cell(r, 6).Value = log.Result;
            wsAlerts.Cell(r, 7).Value = st?.ScanCount ?? 0;
            StyleDataRow(wsAlerts, r, alertHeaders.Length, i % 2 == 1);
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public async Task<byte[]> ExportStampPdfAsync()
    {
        var orgName = await ResolveOrgNameAsync();
        var prodCount = await db.Products.CountAsync();
        var batches = await db.Batches.AsNoTracking().Include(b => b.Product).OrderByDescending(b => b.CreatedAt).Take(60).ToListAsync();
        var totalStamps = await db.Stamps.CountAsync();
        var activatedCount = await db.Stamps.CountAsync(s => s.Status == StampStatus.Activated);
        var voidCount = await db.Stamps.CountAsync(s => s.Status == StampStatus.Void);
        var stamps = await db.Stamps
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .OrderByDescending(s => s.ActivatedAt ?? s.LastScanAt)
            .ThenByDescending(s => s.Id)
            .Take(80)
            .AsNoTracking().ToListAsync();
        var scanLogs = await db.ScanLogs.AsNoTracking().OrderByDescending(l => l.ScannedAt).Take(50).ToListAsync();
        var stampLookup = stamps.ToDictionary(s => s.Id, s => s);

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP QR SHIELD · BÁO CÁO TỔNG HỢP",
            "BÁO CÁO PHÁT HÀNH TEM QR CHỐNG GIẢ & KÍCH HOẠT BẢO HÀNH ĐIỆN TỬ",
            $"Đơn vị: {orgName}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"SP: {prodCount} | Lô: {batches.Count} | Tem: {totalStamps} | KH: {activatedCount} | Thu hồi: {voidCount}",
            "Hệ thống Tem QR Chống giả & Bảo hành điện tử — MiniStamp",
            landscape: true);

        pdf.AddKpiRow(new (string, string)[]
        {
            ("Sản phẩm dán tem", prodCount.ToString("N0")),
            ("Lô tem phát hành", batches.Count.ToString("N0")),
            ("Tổng số tem QR", totalStamps.ToString("N0")),
            ("Đã kích hoạt BH ĐT", activatedCount.ToString("N0")),
            ("Tem thu hồi / vô hiệu", voidCount.ToString("N0"))
        });

        pdf.AddSectionHeading($"1. Danh sách Lô phát hành Tem QR ({batches.Count})");
        pdf.AddTable(
            ["Mã lô tem", "Sản phẩm", "Số lô SX", "Ngày SX", "SL tem", "Ngày phát hành"],
            [1.4, 2.5, 1.3, 1.0, 0.8, 1.2],
            batches.Select(b => (IReadOnlyList<string>)new[]
            {
                b.Code,
                b.Product?.Name ?? "—",
                b.LotNo,
                b.MfgDate.ToString("dd/MM/yyyy"),
                b.Quantity.ToString("N0"),
                b.CreatedAt.ToString("dd/MM/yyyy HH:mm")
            }).ToList());

        pdf.AddSectionHeading($"2. Danh sách Tem QR & Kích hoạt Bảo hành điện tử ({stamps.Count} gần nhất)");
        pdf.AddTable(
            ["QR ID", "PIN", "Sản phẩm", "Trạng thái", "Quét", "SĐT kích hoạt", "Hạn BH"],
            [1.4, 0.9, 2.2, 1.1, 0.6, 1.2, 1.0],
            stamps.Select(s => (IReadOnlyList<string>)new[]
            {
                s.QrId,
                s.Pin,
                s.Product?.Name ?? "—",
                Ui.Status(s.Status).text,
                s.ScanCount.ToString(),
                s.ActivatedPhone ?? "—",
                s.WarrantyEnd?.ToString("dd/MM/yyyy") ?? "—"
            }).ToList());

        if (scanLogs.Count > 0)
        {
            pdf.AddSectionHeading($"3. Nhật ký quét & Cảnh báo chống giả ({scanLogs.Count})");
            pdf.AddTable(
                ["QR ID", "Sản phẩm", "Thời gian quét", "Địa chỉ IP", "Kết quả xác thực"],
                [1.4, 2.2, 1.3, 1.2, 1.9],
                scanLogs.Select(l =>
                {
                    stampLookup.TryGetValue(l.StampId, out var st);
                    return (IReadOnlyList<string>)new[]
                    {
                        st?.QrId ?? $"#{l.StampId}",
                        st?.Product?.Name ?? "—",
                        l.ScannedAt.ToString("dd/MM/yyyy HH:mm"),
                        l.Ip ?? "—",
                        l.Result
                    };
                }).ToList());
        }

        return pdf.Finish();
    }

    public async Task<byte[]> ExportFraudBiExcelAsync(string? areaCode = null)
    {
        var ent = new StampEnterpriseService(db);
        var bi = await ent.GetFraudAnalyticsBiAsync(areaCode, 30);
        var alerts = await ent.ListFraudAlertsAsync(null, null, null, areaCode);
        var batches = await ent.ListBatchLifecyclesAsync(null, null);

        using var wb = new XLWorkbook();
        var wsSum = wb.Worksheets.Add("TongQuan_FraudBI");
        WriteHeader(wsSum, ["Chỉ tiêu An ninh Tem QR & Bảo hành", "Giá trị"], [42, 22]);
        var kpis = new (string Label, object Val)[]
        {
            ("Tổng Lô tem phát hành", bi.TotalBatches),
            ("Tổng số Tem QR", bi.TotalStamps),
            ("Đã kích hoạt bảo hành ĐT", bi.ActivatedCount),
            ("Tem vô hiệu / Thu hồi", bi.VoidOrRecalledCount),
            ("Lượt quét 24h gần nhất", bi.TotalScans24h),
            ("Cảnh báo gian lận đang mở", bi.OpenAlertsCount),
            ("Cảnh báo Mức HIGH / CRITICAL", bi.CriticalAlertsCount),
            ("Xác nhận Tem giả", bi.ConfirmedFakeCount),
            ("Bất thường Lấn vùng (GEO_ANOMALY)", bi.GeoAnomalyCount),
            ("Di chuyển bất khả thi (IMPOSSIBLE_TRAVEL)", bi.ImpossibleTravelCount),
        };
        for (int i = 0; i < kpis.Length; i++)
        {
            wsSum.Cell(i + 2, 1).Value = kpis[i].Label;
            SetCellValue(wsSum.Cell(i + 2, 2), kpis[i].Val);
            StyleDataRow(wsSum, i + 2, 2, i % 2 == 1);
        }

        var wsAlerts = wb.Worksheets.Add("CanhBao_ChongGia");
        string[] aHdrs = ["Mã CB", "QR ID", "Sản phẩm", "Mã lô", "Loại cảnh báo", "Mức độ", "Điểm RR", "Khoảng cách (km)", "Vận tốc (km/h)", "Vùng gán", "Vùng quét", "Trạng thái"];
        WriteHeader(wsAlerts, aHdrs, [18, 16, 26, 18, 20, 12, 10, 14, 14, 12, 14, 16]);
        for (int i = 0; i < alerts.Count; i++)
        {
            var a = alerts[i];
            int r = i + 2;
            wsAlerts.Cell(r, 1).Value = a.AlertNo;
            wsAlerts.Cell(r, 2).Value = a.QrId;
            wsAlerts.Cell(r, 3).Value = a.ProductName ?? "—";
            wsAlerts.Cell(r, 4).Value = a.BatchCode ?? "—";
            wsAlerts.Cell(r, 5).Value = a.AlertType;
            wsAlerts.Cell(r, 6).Value = a.Severity;
            wsAlerts.Cell(r, 7).Value = a.RiskScore;
            wsAlerts.Cell(r, 8).Value = a.DistanceKm != null ? $"{a.DistanceKm:0.##}" : "—";
            wsAlerts.Cell(r, 9).Value = a.TravelSpeedKmh != null ? $"{a.TravelSpeedKmh:0.#}" : "—";
            wsAlerts.Cell(r, 10).Value = a.AssignedAreaCode ?? "—";
            wsAlerts.Cell(r, 11).Value = a.DetectedArea ?? "—";
            wsAlerts.Cell(r, 12).Value = a.Status;
            StyleDataRow(wsAlerts, r, aHdrs.Length, i % 2 == 1);
        }

        var wsBat = wb.Worksheets.Add("VongDoi_LoTem");
        string[] bHdrs = ["Mã lô", "Sản phẩm", "Số lô SX", "Vòng đời", "SL Tem", "Đã KH", "Vô hiệu", "Phiếu xuất", "Đại lý", "Khu vực"];
        WriteHeader(wsBat, bHdrs, [18, 26, 16, 20, 10, 10, 10, 16, 16, 14]);
        for (int i = 0; i < batches.Count; i++)
        {
            var b = batches[i];
            int r = i + 2;
            wsBat.Cell(r, 1).Value = b.Code;
            wsBat.Cell(r, 2).Value = b.ProductName;
            wsBat.Cell(r, 3).Value = b.LotNo;
            wsBat.Cell(r, 4).Value = b.LifecycleStatus;
            wsBat.Cell(r, 5).Value = b.Quantity;
            wsBat.Cell(r, 6).Value = b.ActivatedCount;
            wsBat.Cell(r, 7).Value = b.VoidCount;
            wsBat.Cell(r, 8).Value = b.AssignedOutNo ?? "—";
            wsBat.Cell(r, 9).Value = b.AssignedDealerCode ?? "—";
            wsBat.Cell(r, 10).Value = b.AssignedAreaCode ?? "—";
            StyleDataRow(wsBat, r, bHdrs.Length, i % 2 == 1);
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public async Task<byte[]> ExportFraudBiPdfAsync(string? areaCode = null)
    {
        var orgName = await ResolveOrgNameAsync();
        var ent = new StampEnterpriseService(db);
        var bi = await ent.GetFraudAnalyticsBiAsync(areaCode, 30);
        var alerts = await ent.ListFraudAlertsAsync(null, null, null, areaCode);

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP QR SHIELD · FRAUD ANALYTICS BI",
            "BÁO CÁO PHÂN TÍCH CHỐNG GIẢ GPS, RỦI RO LẤN VÙNG & VÒNG ĐỜI TEM QR",
            $"Đơn vị: {orgName}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            $"Mở: {bi.OpenAlertsCount} | Nghiêm trọng: {bi.CriticalAlertsCount} | Giả: {bi.ConfirmedFakeCount}",
            "MiniStamp QR Shield · Fraud Analytics BI",
            landscape: true);

        pdf.AddKpiRow(new (string, string)[]
        {
            ("Cảnh báo đang mở", bi.OpenAlertsCount.ToString("N0")),
            ("HIGH / CRITICAL", bi.CriticalAlertsCount.ToString("N0")),
            ("Xác nhận tem giả", bi.ConfirmedFakeCount.ToString("N0")),
            ("Lấn vùng (GEO)", bi.GeoAnomalyCount.ToString("N0")),
            ("Impossible Travel", bi.ImpossibleTravelCount.ToString("N0"))
        });

        pdf.AddTable(
            ["Mã cảnh báo", "QR ID", "Sản phẩm", "Loại gian lận", "Mức độ", "Điểm RR", "Vùng gán/quét", "Vận tốc", "Trạng thái"],
            [1.2, 1.0, 1.8, 1.3, 0.9, 0.7, 1.1, 0.9, 1.0],
            alerts.Take(120).Select(a => (IReadOnlyList<string>)new[]
            {
                a.AlertNo,
                a.QrId,
                a.ProductName ?? "—",
                a.AlertType,
                a.Severity,
                a.RiskScore.ToString(),
                $"{a.AssignedAreaCode ?? "-"} -> {a.DetectedArea ?? "-"}",
                a.TravelSpeedKmh != null ? $"{a.TravelSpeedKmh:0} km/h" : "—",
                a.Status
            }).ToList(),
            headerHex: "brand");

        return pdf.Finish();
    }

    public byte[] ExportTableExcel(TableExportRequest req)
    {
        var headers = req.Headers ?? new List<string>();
        var rows = req.Rows ?? new List<List<object?>>();
        var sheetName = SanitizeSheetName(string.IsNullOrWhiteSpace(req.Title) ? "DuLieu" : req.Title);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        var widths = new double[headers.Count];
        for (int c = 0; c < headers.Count; c++)
        {
            widths[c] = req.ColumnWidths != null && c < req.ColumnWidths.Count && req.ColumnWidths[c] > 0
                ? req.ColumnWidths[c]
                : Math.Clamp((headers[c]?.Length ?? 10) + 8, 14, 40);
        }

        WriteHeader(ws, headers.ToArray(), widths);
        for (int r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            int excelRow = r + 2;
            for (int c = 0; c < headers.Count; c++)
                SetCellValue(ws.Cell(excelRow, c + 1), c < row.Count ? row[c] : null);
            StyleDataRow(ws, excelRow, headers.Count, r % 2 == 1);
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportTablePdf(TableExportRequest req)
    {
        var headers = req.Headers ?? new List<string>();
        var rows = req.Rows ?? new List<List<object?>>();
        var title = string.IsNullOrWhiteSpace(req.Title) ? "BÁO CÁO DỮ LIỆU MINISTAMP" : req.Title.Trim();
        var subtitle = string.IsNullOrWhiteSpace(req.Subtitle)
            ? $"Tổng số dòng: {rows.Count}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}"
            : req.Subtitle.Trim();

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP QR SHIELD · XUẤT DỮ LIỆU",
            title,
            subtitle,
            $"{rows.Count:N0} bản ghi",
            "Hệ thống Tem QR Chống giả & Bảo hành điện tử — MiniStamp",
            landscape: headers.Count > 6);

        var weights = new double[headers.Count];
        for (int i = 0; i < headers.Count; i++)
            weights[i] = req.ColumnWidths != null && i < req.ColumnWidths.Count && req.ColumnWidths[i] > 0 ? req.ColumnWidths[i] : 1.0;

        var strRows = rows.Select(row => (IReadOnlyList<string>)Enumerable.Range(0, headers.Count)
            .Select(c => Stringify(c < row.Count ? row[c] : null))
            .ToList()).ToList();

        pdf.AddTable(headers, weights, strRows);
        return pdf.Finish();
    }

    public byte[] ExportThermalLabelPdf(string orderNo, string productName, IReadOnlyList<ThermalLabelPdfItem> labels)
    {
        using var pdf = new LowMemPdfWriter(
            "MINISTAMP PRINTERMNG · IN TEM NHIỆT HONEYWELL",
            $"PHIẾU IN TEM QR CHỐNG GIẢ — LỆNH {orderNo}",
            $"Sản phẩm: {productName}  |  Số tem trên bảng in: {labels.Count}",
            $"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}",
            "MiniStamp PrinterMng & Honeywell QA Spooler",
            landscape: false);

        pdf.AddThermalQrLabelGrid(labels.Select(l => (l.QrId, l.Pin, l.ProductName, l.OrderNo, l.QrPng)).ToList());
        return pdf.Finish();
    }

    public byte[] ExportInventoryInDetailPdf(InventoryInDetailResult detail)
    {
        var h = detail.Header;
        var stLabel = h.IF_InvInStatus.ToUpperInvariant() switch
        {
            "APPROVE" => "Đã duyệt",
            "CANCEL" => "Đã hủy",
            _ => "Chờ duyệt"
        };

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP · VINACORE QR SHIELD · CHỨNG TỪ KHO TEM & HÀNG HÓA",
            $"PHIẾU NHẬP KHO TEM & HÀNG HÓA — {h.IF_InvInNo}",
            $"Kho nhập: {h.InvCodeIn} ({h.mii_InvName ?? "—"})  |  NCC/Nhà máy: {h.mct_CustomerName ?? h.CustomerCode ?? "—"}  |  Trạng thái: {stLabel}",
            $"Ngày lập: {h.InvInDTime ?? h.CreateDTimeUTC ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm")}",
            $"MiniStamp · Phiếu {h.IF_InvInNo}",
            landscape: false);

        pdf.AddKpiRow(new[]
        {
            ("Tổng dòng hàng", h.TotalLineCount.ToString("N0")),
            ("Tổng SL nhập", h.TotalProductQty.ToString("N0")),
            ("Tem QR đã gán", h.TotalQrCount.ToString("N0")),
            ("Tổng giá trị", $"{h.TotalAmount:N0} đ")
        });

        pdf.AddSectionHeading("1. Thông tin chứng từ & Lô sản xuất");
        pdf.AddParagraph($"Số phiếu: {h.IF_InvInNo}  |  Loại nhập: {h.miit_InvInTypeName ?? h.InvInType ?? "—"}  |  Số tham chiếu/HĐ: {h.InvoiceNo ?? h.RefNo ?? "—"}", false, 0, 2);
        pdf.AddParagraph($"Lô sản xuất: {h.ProductionBatch ?? "—"}  |  Người giao hàng: {h.UserDeliver ?? "—"}  |  Biển số xe: {h.PlateNo ?? "—"}", false, 0, 2);
        pdf.AddParagraph($"Người lập: {h.su_UserName_Create ?? h.CreateBy ?? "—"}  |  Người duyệt: {h.ApprBy ?? "Chưa duyệt"}  |  Ghi chú: {h.Remark ?? "—"}", false, 0, 6);

        pdf.AddSectionHeading($"2. Chi tiết Sản phẩm, Số lô SX & Hạn sử dụng ({detail.Lines.Count} dòng)");
        var lineHeaders = new[] { "STT", "Mã SP", "Tên sản phẩm", "ĐVT", "Số lô SX", "NSX", "HSD", "SL", "Đơn giá", "Thành tiền", "SL QR" };
        var lineWeights = new[] { 0.45, 1.0, 2.2, 0.55, 1.05, 0.9, 0.9, 0.65, 1.0, 1.15, 0.65 };
        var lineRows = detail.Lines.Select((l, idx) => (IReadOnlyList<string>)new[]
        {
            (idx + 1).ToString(),
            l.ProductCode,
            l.ProductName,
            l.Unit,
            l.LotNo ?? "—",
            l.ManufactureDate ?? "—",
            l.ExpiryDate ?? "—",
            l.UserQty.ToString("N0"),
            l.UnitPrice.ToString("N0"),
            l.Amount.ToString("N0"),
            l.QrCount.ToString("N0")
        }).ToList();
        pdf.AddTable(lineHeaders, lineWeights, lineRows);

        if (detail.QrItems.Count > 0)
        {
            pdf.AddSectionHeading($"3. Danh sách mã QR tiêu biểu gắn với phiếu (hiển thị {Math.Min(detail.QrItems.Count, 30)} / {detail.QrTotal} mã)");
            var qrHeaders = new[] { "STT", "Mã QR (IDNo)", "PIN", "Mã SP", "Số lô SX", "HSD", "Hộp", "Trạng thái" };
            var qrWeights = new[] { 0.45, 1.7, 0.9, 1.0, 1.1, 0.95, 1.1, 1.15 };
            var qrRows = detail.QrItems.Take(30).Select((q, idx) => (IReadOnlyList<string>)new[]
            {
                (idx + 1).ToString(),
                q.QrCode,
                q.SecretPin,
                q.ProductCode,
                q.LotNo ?? "—",
                q.ExpiryDate ?? "—",
                q.BoxNo ?? "—",
                q.StatusLabel
            }).ToList();
            pdf.AddTable(qrHeaders, qrWeights, qrRows);
        }

        pdf.AddSignatureRow(
            "NGƯỜI LẬP PHIẾU / THỦ KHO",
            "(Ký, ghi rõ họ tên)",
            "NGƯỜI PHÊ DUYỆT",
            "(Ký, đóng dấu xác nhận)",
            h.ApprBy);

        return pdf.Finish();
    }

    public byte[] ExportInventoryInDetailExcel(InventoryInDetailResult detail)
    {
        var h = detail.Header;
        using var wb = new XLWorkbook();

        // Sheet 1: Thông tin chung phiếu nhập
        var wsInfo = wb.Worksheets.Add("ThongTinPhieu");
        WriteHeader(wsInfo, new[] { "Trường thông tin", "Giá trị" }, new[] { 28.0, 52.0 });
        var infoPairs = new (string K, object? V)[]
        {
            ("Số phiếu nhập", h.IF_InvInNo),
            ("Mã tham chiếu người dùng", h.IF_InvInNo_User ?? "—"),
            ("Ngày giờ nhập kho", h.InvInDTime ?? h.CreateDTimeUTC ?? "—"),
            ("Kho nhập", $"{h.InvCodeIn} - {h.mii_InvName ?? ""}".Trim(' ', '-')),
            ("Loại nhập kho", h.miit_InvInTypeName ?? h.InvInType ?? "—"),
            ("Nhà cung cấp / Nhà máy", $"{h.CustomerCode ?? ""} - {h.mct_CustomerName ?? ""}".Trim(' ', '-')),
            ("Lô sản xuất", h.ProductionBatch ?? "—"),
            ("Trạng thái", h.IF_InvInStatus),
            ("Tổng dòng hàng hóa", h.TotalLineCount),
            ("Tổng số lượng nhập", h.TotalProductQty),
            ("Tổng số mã QR đã gán", h.TotalQrCount),
            ("Tổng giá trị sau giảm (VNĐ)", h.TotalAmount),
            ("Người lập phiếu", h.su_UserName_Create ?? h.CreateBy ?? "—"),
            ("Người phê duyệt", h.ApprBy ?? "Chưa duyệt"),
            ("Thời điểm duyệt", h.ApprDTimeUTC ?? h.ApprDTime ?? "—"),
            ("Ghi chú", h.Remark ?? "—")
        };
        for (int i = 0; i < infoPairs.Length; i++)
        {
            int r = i + 2;
            wsInfo.Cell(r, 1).Value = infoPairs[i].K;
            wsInfo.Cell(r, 1).Style.Font.Bold = true;
            SetCellValue(wsInfo.Cell(r, 2), infoPairs[i].V);
            StyleDataRow(wsInfo, r, 2, i % 2 == 1);
        }

        // Sheet 2: Chi tiết Sản phẩm & Hạn sử dụng
        var wsLines = wb.Worksheets.Add("ChiTietSanPham_HSD");
        var lineHeaders = new[] { "STT", "Mã SP", "Tên sản phẩm", "ĐVT", "Số lô SX", "Ngày SX (NSX)", "Hạn SD (HSD)", "Cảnh báo HSD", "Số lượng", "Đơn giá", "Thành tiền", "Số tem QR", "Ghi chú" };
        var lineWidths = new[] { 7.0, 16.0, 32.0, 10.0, 18.0, 14.0, 14.0, 18.0, 12.0, 15.0, 17.0, 12.0, 26.0 };
        WriteHeader(wsLines, lineHeaders, lineWidths);
        for (int i = 0; i < detail.Lines.Count; i++)
        {
            var l = detail.Lines[i];
            int r = i + 2;
            wsLines.Cell(r, 1).Value = i + 1;
            wsLines.Cell(r, 2).Value = l.ProductCode;
            wsLines.Cell(r, 3).Value = l.ProductName;
            wsLines.Cell(r, 4).Value = l.Unit;
            wsLines.Cell(r, 5).Value = l.LotNo ?? "";
            wsLines.Cell(r, 6).Value = l.ManufactureDate ?? "";
            wsLines.Cell(r, 7).Value = l.ExpiryDate ?? "";
            wsLines.Cell(r, 8).Value = l.ExpiryStatus switch
            {
                "EXPIRED" => "Đã hết hạn",
                "EXPIRING_SOON" => $"Sắp hết hạn ({l.DaysUntilExpiry} ngày)",
                "OK" => $"Còn hạn ({l.DaysUntilExpiry} ngày)",
                _ => "Không áp dụng"
            };
            wsLines.Cell(r, 9).Value = l.UserQty;
            wsLines.Cell(r, 10).Value = l.UnitPrice;
            wsLines.Cell(r, 11).Value = l.Amount;
            wsLines.Cell(r, 12).Value = l.QrCount;
            wsLines.Cell(r, 13).Value = l.Remark ?? "";
            wsLines.Cell(r, 10).Style.NumberFormat.Format = "#,##0";
            wsLines.Cell(r, 11).Style.NumberFormat.Format = "#,##0";
            StyleDataRow(wsLines, r, lineHeaders.Length, i % 2 == 1);
        }

        // Sheet 3: Danh sách mã QR từng sản phẩm
        var wsQr = wb.Worksheets.Add("DanhSachMaQR");
        var qrHeaders = new[] { "STT", "Mã QR (IDNo)", "Mã PIN", "Mã SP", "Tên sản phẩm", "Số lô SX", "NSX", "HSD", "Mã hộp", "Trạng thái", "Link xác thực" };
        var qrWidths = new[] { 7.0, 24.0, 12.0, 15.0, 28.0, 16.0, 13.0, 13.0, 18.0, 18.0, 42.0 };
        WriteHeader(wsQr, qrHeaders, qrWidths);
        for (int i = 0; i < detail.QrItems.Count; i++)
        {
            var q = detail.QrItems[i];
            int r = i + 2;
            wsQr.Cell(r, 1).Value = i + 1;
            wsQr.Cell(r, 2).Value = q.QrCode;
            wsQr.Cell(r, 3).Value = q.SecretPin;
            wsQr.Cell(r, 4).Value = q.ProductCode;
            wsQr.Cell(r, 5).Value = q.ProductName;
            wsQr.Cell(r, 6).Value = q.LotNo ?? "";
            wsQr.Cell(r, 7).Value = q.ManufactureDate ?? "";
            wsQr.Cell(r, 8).Value = q.ExpiryDate ?? "";
            wsQr.Cell(r, 9).Value = q.BoxNo ?? "";
            wsQr.Cell(r, 10).Value = q.StatusLabel;
            wsQr.Cell(r, 11).Value = q.VerifyUrl;
            StyleDataRow(wsQr, r, qrHeaders.Length, i % 2 == 1);
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportInventoryOutDetailPdf(InventoryOutDetailResult detail)
    {
        var m = detail.Master;
        var stLabel = (m.IF_InvOutStatus ?? "").ToUpperInvariant() switch
        {
            "APPROVE" => "Đã duyệt",
            "CANCEL" => "Đã hủy",
            _ => "Chờ duyệt"
        };
        var totalQty = detail.Details.Sum(d => d.Qty);
        var totalAmount = m.TotalValOutAfterDesc > 0
            ? m.TotalValOutAfterDesc
            : detail.Details.Sum(d => d.ValOutAfterDesc > 0 ? d.ValOutAfterDesc : d.ValOut);

        using var pdf = new LowMemPdfWriter(
            "MINISTAMP · VINACORE QR SHIELD · CHỨNG TỪ XUẤT KHO & PHÂN PHỐI ĐẠI LÝ",
            $"PHIẾU XUẤT KHO TEM & HÀNG HÓA — {m.IF_InvOutNo}",
            $"Kho xuất: {m.InvCodeOut ?? "—"} ({m.mii_InvName ?? "—"})  |  Đại lý/KH: {m.mct_CustomerName ?? m.CustomerCode ?? "—"}  |  Trạng thái: {stLabel}",
            $"Ngày lập: {m.InvOutDTime ?? m.CreateDTimeUTC ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm")}",
            $"MiniStamp · Phiếu xuất {m.IF_InvOutNo}",
            landscape: false);

        pdf.AddKpiRow(new[]
        {
            ("Dòng hàng hóa", detail.Details.Count.ToString("N0")),
            ("Tổng SL xuất", totalQty.ToString("N0")),
            ("Tem QR đã gán", detail.Qrs.Count.ToString("N0")),
            ("Tổng thành tiền", $"{totalAmount:N0} đ")
        });

        pdf.AddSectionHeading("1. Thông tin chứng từ xuất kho");
        pdf.AddParagraph($"Số phiếu xuất: {m.IF_InvOutNo}  |  Loại xuất: {m.miot_InvOutTypeName ?? m.InvOutType ?? "—"}  |  Khu vực giao: {m.AreaCode ?? m.ShippingAreaCode ?? "—"}", false, 0, 2);
        pdf.AddParagraph($"Đại lý / KH: {m.CustomerCode ?? "—"} · {m.mct_CustomerName ?? "—"}  |  Số tham chiếu / Đơn hàng: {m.RefNo ?? m.OrderNo ?? "—"}", false, 0, 2);
        pdf.AddParagraph($"Người lập: {m.CreateBy ?? "—"}  |  Người phê duyệt: {m.ApprBy ?? "Chưa duyệt"}  |  Ghi chú: {m.Remark ?? "—"}", false, 0, 6);

        pdf.AddSectionHeading($"2. Chi tiết Dòng hàng hóa xuất kho ({detail.Details.Count} dòng)");
        var lineHeaders = new[] { "STT", "Mã SP", "Tên sản phẩm", "ĐVT", "SL", "Đơn giá", "Giảm giá", "Thành tiền", "Số lô SX", "HSD" };
        var lineWeights = new[] { 0.45, 1.0, 2.2, 0.55, 0.65, 1.0, 0.85, 1.15, 1.0, 0.9 };
        var lineRows = detail.Details.Select((d, idx) => (IReadOnlyList<string>)new[]
        {
            (idx + 1).ToString(),
            d.ProductCode,
            d.mp_ProductName ?? d.ProductCode,
            d.UnitCode ?? "—",
            d.Qty.ToString("N0"),
            d.UPOut.ToString("N0"),
            d.UPOutDesc.ToString("N0"),
            (d.ValOutAfterDesc > 0 ? d.ValOutAfterDesc : d.ValOut).ToString("N0"),
            d.ProductLotNo ?? "—",
            d.ExpiredDate ?? "—"
        }).ToList();
        pdf.AddTable(lineHeaders, lineWeights, lineRows);

        if (detail.Qrs.Count > 0)
        {
            pdf.AddSectionHeading($"3. Danh sách Mã QR / Thùng đã gán xuất kho (hiển thị {Math.Min(detail.Qrs.Count, 30)} / {detail.Qrs.Count} mã)");
            var qrHeaders = new[] { "STT", "Mã QR", "Loại", "Mã SP", "Tên sản phẩm", "Mã thùng / Hộp" };
            var qrWeights = new[] { 0.45, 1.8, 0.75, 1.1, 2.1, 1.2 };
            var qrRows = detail.Qrs.Take(30).Select((q, idx) => (IReadOnlyList<string>)new[]
            {
                (idx + 1).ToString(),
                q.QRCode,
                q.QRType ?? "TEM",
                q.ProductCode ?? "—",
                q.mp_ProductName ?? "—",
                q.BoxNo ?? q.CanNo ?? "—"
            }).ToList();
            pdf.AddTable(qrHeaders, qrWeights, qrRows);
        }

        pdf.AddSignatureRow(
            "NGƯỜI LẬP PHIẾU / THỦ KHO",
            "(Ký, ghi rõ họ tên)",
            "NGƯỜI PHÊ DUYỆT / ĐẠI LÝ NHẬN",
            "(Ký, đóng dấu xác nhận)",
            m.ApprBy);

        return pdf.Finish();
    }

    public byte[] ExportInventoryOutDetailExcel(InventoryOutDetailResult detail)
    {
        var m = detail.Master;
        using var wb = new XLWorkbook();

        // Sheet 1: Thông tin chung
        var wsInfo = wb.Worksheets.Add("ThongTinPhieuXuat");
        WriteHeader(wsInfo, new[] { "Trường thông tin", "Giá trị" }, new[] { 28.0, 52.0 });
        var totalQty = detail.Details.Sum(d => d.Qty);
        var totalAmount = m.TotalValOutAfterDesc > 0
            ? m.TotalValOutAfterDesc
            : detail.Details.Sum(d => d.ValOutAfterDesc > 0 ? d.ValOutAfterDesc : d.ValOut);
        var infoPairs = new (string K, object? V)[]
        {
            ("Số phiếu xuất", m.IF_InvOutNo),
            ("Kho xuất", $"{m.InvCodeOut} - {m.mii_InvName ?? ""}".Trim(' ', '-')),
            ("Loại xuất kho", m.miot_InvOutTypeName ?? m.InvOutType ?? "—"),
            ("Đại lý / Khách hàng", $"{m.CustomerCode ?? ""} - {m.mct_CustomerName ?? ""}".Trim(' ', '-')),
            ("Khu vực giao hàng", m.AreaCode ?? m.ShippingAreaCode ?? "—"),
            ("Số tham chiếu / Đơn hàng", m.RefNo ?? m.OrderNo ?? "—"),
            ("Trạng thái", m.IF_InvOutStatus),
            ("Số dòng hàng hóa", detail.Details.Count),
            ("Tổng SL xuất", totalQty),
            ("Số mã QR đã gán", detail.Qrs.Count),
            ("Tổng tiền trước CK", m.TotalValOut),
            ("Tổng chiết khấu", m.TotalValOutDesc),
            ("Tổng thành tiền sau CK", totalAmount),
            ("Người lập phiếu", m.CreateBy ?? "—"),
            ("Người phê duyệt", m.ApprBy ?? "Chưa duyệt"),
            ("Ngày phê duyệt", m.ApprDTimeUTC ?? m.ApprDTime ?? "—"),
            ("Ghi chú", m.Remark ?? "—")
        };
        for (int i = 0; i < infoPairs.Length; i++)
        {
            int r = i + 2;
            wsInfo.Cell(r, 1).Value = infoPairs[i].K;
            wsInfo.Cell(r, 1).Style.Font.Bold = true;
            SetCellValue(wsInfo.Cell(r, 2), infoPairs[i].V);
            StyleDataRow(wsInfo, r, 2, i % 2 == 1);
        }

        // Sheet 2: Chi tiết hàng hóa
        var wsLines = wb.Worksheets.Add("ChiTietHangHoa");
        var lineHeaders = new[] { "STT", "Mã SP", "Tên sản phẩm", "Kho xuất TT", "ĐVT", "Số lượng", "Đơn giá", "Giảm giá/ĐV", "Thành tiền", "Số lô SX", "NSX", "HSD", "Serial", "Trạng thái" };
        var lineWidths = new[] { 7.0, 16.0, 30.0, 15.0, 10.0, 12.0, 14.0, 14.0, 16.0, 16.0, 13.0, 13.0, 16.0, 14.0 };
        WriteHeader(wsLines, lineHeaders, lineWidths);
        for (int i = 0; i < detail.Details.Count; i++)
        {
            var d = detail.Details[i];
            int r = i + 2;
            wsLines.Cell(r, 1).Value = i + 1;
            wsLines.Cell(r, 2).Value = d.ProductCode;
            wsLines.Cell(r, 3).Value = d.mp_ProductName ?? "";
            wsLines.Cell(r, 4).Value = d.InvCodeOutActual ?? m.InvCodeOut ?? "";
            wsLines.Cell(r, 5).Value = d.UnitCode ?? "";
            wsLines.Cell(r, 6).Value = d.Qty;
            wsLines.Cell(r, 7).Value = d.UPOut;
            wsLines.Cell(r, 8).Value = d.UPOutDesc;
            wsLines.Cell(r, 9).Value = d.ValOutAfterDesc > 0 ? d.ValOutAfterDesc : d.ValOut;
            wsLines.Cell(r, 10).Value = d.ProductLotNo ?? "";
            wsLines.Cell(r, 11).Value = d.ProductionDate ?? "";
            wsLines.Cell(r, 12).Value = d.ExpiredDate ?? "";
            wsLines.Cell(r, 13).Value = d.SerialNo ?? "";
            wsLines.Cell(r, 14).Value = d.IF_InvOutStatusDtl ?? m.IF_InvOutStatus ?? "";
            wsLines.Cell(r, 7).Style.NumberFormat.Format = "#,##0";
            wsLines.Cell(r, 8).Style.NumberFormat.Format = "#,##0";
            wsLines.Cell(r, 9).Style.NumberFormat.Format = "#,##0";
            StyleDataRow(wsLines, r, lineHeaders.Length, i % 2 == 1);
        }

        // Sheet 3: Mã QR đã gán
        var wsQr = wb.Worksheets.Add("MaQR_DaGan");
        var qrHeaders = new[] { "STT", "Mã QR", "Loại QR", "Mã SP", "Tên sản phẩm", "Mã thùng", "Mã hộp", "Người cập nhật", "Thời gian" };
        var qrWidths = new[] { 7.0, 24.0, 12.0, 16.0, 28.0, 18.0, 18.0, 16.0, 20.0 };
        WriteHeader(wsQr, qrHeaders, qrWidths);
        for (int i = 0; i < detail.Qrs.Count; i++)
        {
            var q = detail.Qrs[i];
            int r = i + 2;
            wsQr.Cell(r, 1).Value = i + 1;
            wsQr.Cell(r, 2).Value = q.QRCode;
            wsQr.Cell(r, 3).Value = q.QRType ?? "TEM";
            wsQr.Cell(r, 4).Value = q.ProductCode ?? "";
            wsQr.Cell(r, 5).Value = q.mp_ProductName ?? "";
            wsQr.Cell(r, 6).Value = q.BoxNo ?? "";
            wsQr.Cell(r, 7).Value = q.CanNo ?? "";
            wsQr.Cell(r, 8).Value = q.LogLUBy ?? "";
            wsQr.Cell(r, 9).Value = q.LogLUDTimeUTC ?? "";
            StyleDataRow(wsQr, r, qrHeaders.Length, i % 2 == 1);
        }

        // Sheet 4: Xuất chéo & Lô SX
        var wsCross = wb.Worksheets.Add("XuatCheo_LoSX");
        var crossHeaders = new[] { "Phân loại", "Mã SP", "Kho thực tế", "Số lô / Serial", "SL đặt", "SL xuất", "Thành tiền sau CK", "Trạng thái" };
        var crossWidths = new[] { 16.0, 16.0, 16.0, 20.0, 12.0, 12.0, 16.0, 14.0 };
        WriteHeader(wsCross, crossHeaders, crossWidths);
        int rowCursor = 2;
        foreach (var c in detail.Covers)
        {
            wsCross.Cell(rowCursor, 1).Value = "Xuất chéo / Vỏ";
            wsCross.Cell(rowCursor, 2).Value = c.ProductCodeRoot;
            wsCross.Cell(rowCursor, 3).Value = c.InvCodeOutActual ?? c.ListInvCodeOutActual ?? "";
            wsCross.Cell(rowCursor, 4).Value = "—";
            wsCross.Cell(rowCursor, 5).Value = c.Qty;
            wsCross.Cell(rowCursor, 6).Value = c.QtyOut;
            wsCross.Cell(rowCursor, 7).Value = c.ValOutAfterDesc;
            wsCross.Cell(rowCursor, 8).Value = c.IF_InvOutStatusDtl ?? "";
            StyleDataRow(wsCross, rowCursor, crossHeaders.Length, rowCursor % 2 == 1);
            rowCursor++;
        }
        foreach (var l in detail.Lots)
        {
            wsCross.Cell(rowCursor, 1).Value = "Lô SX (InstLot)";
            wsCross.Cell(rowCursor, 2).Value = l.ProductCode;
            wsCross.Cell(rowCursor, 3).Value = l.InvCodeOutActual ?? "";
            wsCross.Cell(rowCursor, 4).Value = l.ProductLotNo;
            wsCross.Cell(rowCursor, 5).Value = l.Qty;
            wsCross.Cell(rowCursor, 6).Value = l.Qty;
            wsCross.Cell(rowCursor, 7).Value = 0;
            wsCross.Cell(rowCursor, 8).Value = l.IF_InvOutILStatus ?? "";
            StyleDataRow(wsCross, rowCursor, crossHeaders.Length, rowCursor % 2 == 1);
            rowCursor++;
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private async Task<string> ResolveOrgNameAsync()
    {
        var org = await db.Orgs.FirstOrDefaultAsync(o => o.Id == tenant.OrgId);
        return org?.Name ?? "MiniStamp QR Shield";
    }

    private static void WriteHeader(IXLWorksheet ws, string[] headers, double[] widths)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Column(i + 1).Width = i < widths.Length ? widths[i] : 18;
        }
        var range = ws.Range(1, 1, 1, headers.Length);
        range.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F766E");
        range.Style.Font.FontColor = XLColor.White;
        range.Style.Font.Bold = true;
        range.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        ws.Row(1).Height = 24;
        ws.SheetView.FreezeRows(1);
    }

    private static void StyleDataRow(IXLWorksheet ws, int rowIdx, int colCount, bool striped)
    {
        var r = ws.Range(rowIdx, 1, rowIdx, colCount);
        if (striped) r.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
        r.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        r.Style.Border.BottomBorderColor = XLColor.FromHtml("#E2E8F0");
        r.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
    }

    private static string SanitizeSheetName(string name)
    {
        foreach (var ch in new[] { ':', '\\', '/', '?', '*', '[', ']' })
            name = name.Replace(ch, '_');
        return name.Length > 31 ? name[..31] : name;
    }

    private static void SetCellValue(IXLCell cell, object? raw)
    {
        if (raw is null) { cell.Value = ""; return; }
        if (raw is JsonElement je)
        {
            switch (je.ValueKind)
            {
                case JsonValueKind.Number when je.TryGetDecimal(out var dec):
                    cell.Value = dec;
                    return;
                case JsonValueKind.True:
                    cell.Value = true;
                    return;
                case JsonValueKind.False:
                    cell.Value = false;
                    return;
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    cell.Value = "";
                    return;
                default:
                    cell.Value = je.ToString();
                    return;
            }
        }
        switch (raw)
        {
            case decimal d: cell.Value = d; break;
            case double dbl: cell.Value = dbl; break;
            case int i: cell.Value = i; break;
            case long l: cell.Value = l; break;
            case bool b: cell.Value = b; break;
            default: cell.Value = raw.ToString() ?? ""; break;
        }
    }

    private static string Stringify(object? raw)
    {
        if (raw is null) return "";
        if (raw is JsonElement je)
        {
            return je.ValueKind switch
            {
                JsonValueKind.Null or JsonValueKind.Undefined => "",
                JsonValueKind.True => "Có",
                JsonValueKind.False => "Không",
                _ => je.ToString()
            };
        }
        return raw.ToString() ?? "";
    }
}
