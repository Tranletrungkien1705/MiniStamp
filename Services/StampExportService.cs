using System.Globalization;
using System.Text.Json;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MiniStamp.Services;

public sealed record TableExportRequest(
    string? Title,
    string? Subtitle,
    string? FileName,
    List<string>? Headers,
    List<List<object?>>? Rows,
    List<double>? ColumnWidths);

public interface IStampExportService
{
    Task<byte[]> ExportStampExcelAsync();
    Task<byte[]> ExportStampPdfAsync();
    Task<byte[]> ExportFraudBiExcelAsync(string? areaCode = null);
    Task<byte[]> ExportFraudBiPdfAsync(string? areaCode = null);
    byte[] ExportTableExcel(TableExportRequest req);
    byte[] ExportTablePdf(TableExportRequest req);
}

public sealed class StampExportService(AppDbContext db, ITenantContext tenant) : IStampExportService
{
    private static readonly string PdfFont = OperatingSystem.IsLinux() ? "DejaVu Sans" : "Arial";

    static StampExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> ExportStampExcelAsync()
    {
        var batches = await db.Batches
            .Include(b => b.Product)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var stamps = await db.Stamps
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .OrderByDescending(s => s.Id)
            .Take(2000)
            .ToListAsync();

        var scanLogs = await db.ScanLogs
            .OrderByDescending(l => l.ScannedAt)
            .Take(2000)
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
        var batches = await db.Batches.Include(b => b.Product).OrderByDescending(b => b.CreatedAt).Take(60).ToListAsync();
        var totalStamps = await db.Stamps.CountAsync();
        var activatedCount = await db.Stamps.CountAsync(s => s.Status == StampStatus.Activated);
        var voidCount = await db.Stamps.CountAsync(s => s.Status == StampStatus.Void);
        var stamps = await db.Stamps
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .OrderByDescending(s => s.ActivatedAt ?? s.LastScanAt)
            .ThenByDescending(s => s.Id)
            .Take(80)
            .ToListAsync();
        var scanLogs = await db.ScanLogs.OrderByDescending(l => l.ScannedAt).Take(50).ToListAsync();
        var stampLookup = stamps.ToDictionary(s => s.Id, s => s);

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor("#1E293B"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("BÁO CÁO PHÁT HÀNH TEM QR CHỐNG GIẢ & KÍCH HOẠT BẢO HÀNH ĐIỆN TỬ").FontSize(13.5f).Bold().FontColor("#0F766E");
                            c.Item().Text($"Đơn vị: {orgName}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8.5f).FontColor("#475569");
                        });
                        row.ConstantItem(280).AlignRight().Column(c =>
                        {
                            c.Item().AlignRight().Text("MiniStamp QR Shield & Warranty").FontSize(9).Bold().FontColor("#0F766E");
                            c.Item().AlignRight().Text($"SP: {prodCount}  |  Lô: {batches.Count}  |  Tem: {totalStamps}  |  Kích hoạt: {activatedCount}  |  Thu hồi: {voidCount}").FontSize(8).FontColor("#64748B");
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1.2f).LineColor("#0F766E");
                });

                page.Content().PaddingTop(8).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text($"1. Danh sách Lô phát hành Tem QR ({batches.Count})").FontSize(10).Bold().FontColor("#0F766E");
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(110);
                            cols.RelativeColumn(2.2f);
                            cols.ConstantColumn(105);
                            cols.ConstantColumn(72);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(90);
                        });
                        table.Header(h =>
                        {
                            foreach (var t in new[] { "Mã lô tem", "Sản phẩm", "Số lô SX", "Ngày SX", "SL tem", "Ngày phát hành" })
                                h.Cell().Background("#0F766E").Padding(5).Text(t).FontColor("#FFFFFF").Bold().FontSize(8);
                        });
                        for (int i = 0; i < batches.Count; i++)
                        {
                            var b = batches[i];
                            var bg = i % 2 == 1 ? "#F8FAFC" : "#FFFFFF";
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(b.Code).Bold();
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(b.Product?.Name ?? "—");
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(b.LotNo);
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(b.MfgDate.ToString("dd/MM/yyyy"));
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).AlignRight().Text(b.Quantity.ToString("N0"));
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(b.CreatedAt.ToString("dd/MM/yyyy HH:mm"));
                        }
                    });

                    col.Item().Text($"2. Danh sách Tem QR & Kích hoạt Bảo hành điện tử ({stamps.Count} gần nhất)").FontSize(10).Bold().FontColor("#0F766E");
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(110);
                            cols.ConstantColumn(65);
                            cols.RelativeColumn(1.8f);
                            cols.ConstantColumn(80);
                            cols.ConstantColumn(45);
                            cols.ConstantColumn(82);
                            cols.ConstantColumn(75);
                        });
                        table.Header(h =>
                        {
                            foreach (var t in new[] { "QR ID", "PIN", "Sản phẩm", "Trạng thái", "Quét", "SĐT kích hoạt", "Hạn BH" })
                                h.Cell().Background("#0F766E").Padding(5).Text(t).FontColor("#FFFFFF").Bold().FontSize(8);
                        });
                        for (int i = 0; i < stamps.Count; i++)
                        {
                            var s = stamps[i];
                            var bg = i % 2 == 1 ? "#F8FAFC" : "#FFFFFF";
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(s.QrId).Bold();
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(s.Pin);
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(s.Product?.Name ?? "—");
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(Ui.Status(s.Status).text);
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).AlignRight().Text(s.ScanCount.ToString());
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(s.ActivatedPhone ?? "—");
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(s.WarrantyEnd?.ToString("dd/MM/yyyy") ?? "—");
                        }
                    });

                    if (scanLogs.Count > 0)
                    {
                        col.Item().Text($"3. Nhật ký quét & Cảnh báo chống giả ({scanLogs.Count})").FontSize(10).Bold().FontColor("#0F766E");
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(120);
                                cols.RelativeColumn(1.8f);
                                cols.ConstantColumn(95);
                                cols.ConstantColumn(95);
                                cols.RelativeColumn(1.4f);
                            });
                            table.Header(h =>
                            {
                                foreach (var t in new[] { "QR ID", "Sản phẩm", "Thời gian quét", "Địa chỉ IP", "Kết quả xác thực" })
                                    h.Cell().Background("#0F766E").Padding(5).Text(t).FontColor("#FFFFFF").Bold().FontSize(8);
                            });
                            for (int i = 0; i < scanLogs.Count; i++)
                            {
                                var l = scanLogs[i];
                                var bg = i % 2 == 1 ? "#F8FAFC" : "#FFFFFF";
                                stampLookup.TryGetValue(l.StampId, out var st);
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(st?.QrId ?? $"#{l.StampId}");
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(st?.Product?.Name ?? "—");
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(l.ScannedAt.ToString("dd/MM/yyyy HH:mm"));
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(l.Ip ?? "—");
                                table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(l.Result).Bold();
                            }
                        });
                    }
                });

                page.Footer().Row(r =>
                {
                    r.RelativeItem().Text("Hệ thống Tem QR Chống giả & Bảo hành điện tử — MiniStamp").FontSize(7.5f).FontColor("#64748B");
                    r.ConstantItem(120).AlignRight().Text(x =>
                    {
                        x.Span("Trang ").FontSize(7.5f).FontColor("#64748B");
                        x.CurrentPageNumber().FontSize(7.5f).FontColor("#64748B");
                        x.Span(" / ").FontSize(7.5f).FontColor("#64748B");
                        x.TotalPages().FontSize(7.5f).FontColor("#64748B");
                    });
                });
            });
        });

        return doc.GeneratePdf();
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

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor("#1E293B"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("BÁO CÁO PHÂN TÍCH CHỐNG GIẢ GPS, RỦI RO LẤN VÙNG & VÒNG ĐỜI TEM QR").FontSize(13).Bold().FontColor("#0F766E");
                            c.Item().Text($"Đơn vị: {orgName}  |  Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8.5f).FontColor("#475569");
                        });
                        row.ConstantItem(310).AlignRight().Text(
                            $"Cảnh báo mở: {bi.OpenAlertsCount} | Nghiêm trọng: {bi.CriticalAlertsCount} | Giả mạo: {bi.ConfirmedFakeCount} | Lấn vùng: {bi.GeoAnomalyCount} | Impossible Travel: {bi.ImpossibleTravelCount}")
                            .FontSize(8).FontColor("#B91C1C").Bold();
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1.2f).LineColor("#0F766E");
                });

                page.Content().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.ConstantColumn(95);
                        cols.ConstantColumn(80);
                        cols.RelativeColumn(1.6f);
                        cols.ConstantColumn(90);
                        cols.ConstantColumn(60);
                        cols.ConstantColumn(45);
                        cols.ConstantColumn(75);
                        cols.ConstantColumn(70);
                        cols.ConstantColumn(75);
                    });
                    table.Header(h =>
                    {
                        foreach (var t in new[] { "Mã cảnh báo", "QR ID", "Sản phẩm", "Loại gian lận", "Mức độ", "Điểm RR", "Vùng gán/quét", "Vận tốc", "Trạng thái" })
                            h.Cell().Background("#0F766E").Padding(5).Text(t).FontColor("#FFFFFF").Bold().FontSize(8);
                    });

                    for (int i = 0; i < Math.Min(alerts.Count, 120); i++)
                    {
                        var a = alerts[i];
                        var bg = (a.Severity is "CRITICAL" or "HIGH") ? "#FEF2F2" : (i % 2 == 1 ? "#F8FAFC" : "#FFFFFF");
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.AlertNo).Bold();
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.QrId);
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.ProductName ?? "—");
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.AlertType);
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.Severity).Bold();
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).AlignRight().Text(a.RiskScore.ToString());
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text($"{a.AssignedAreaCode ?? "-"} -> {a.DetectedArea ?? "-"}");
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).AlignRight().Text(a.TravelSpeedKmh != null ? $"{a.TravelSpeedKmh:0} km/h" : "—");
                        table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(a.Status);
                    }
                });

                page.Footer().Row(r =>
                {
                    r.RelativeItem().Text("MiniStamp QR Shield · Fraud Analytics BI").FontSize(7.5f).FontColor("#64748B");
                    r.ConstantItem(120).AlignRight().Text(x =>
                    {
                        x.Span("Trang ").FontSize(7.5f).FontColor("#64748B");
                        x.CurrentPageNumber().FontSize(7.5f).FontColor("#64748B");
                        x.Span(" / ").FontSize(7.5f).FontColor("#64748B");
                        x.TotalPages().FontSize(7.5f).FontColor("#64748B");
                    });
                });
            });
        });
        return doc.GeneratePdf();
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

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(headers.Count > 6 ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor("#1E293B"));

                page.Header().Column(col =>
                {
                    col.Item().Text(title).FontSize(13).Bold().FontColor("#0F766E");
                    col.Item().Text(subtitle).FontSize(8).FontColor("#64748B");
                    col.Item().PaddingTop(5).LineHorizontal(1.2f).LineColor("#0F766E");
                });

                page.Content().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        for (int i = 0; i < headers.Count; i++)
                        {
                            if (req.ColumnWidths != null && i < req.ColumnWidths.Count && req.ColumnWidths[i] > 0)
                                cols.RelativeColumn((float)req.ColumnWidths[i]);
                            else
                                cols.RelativeColumn();
                        }
                    });
                    table.Header(h =>
                    {
                        foreach (var hdr in headers)
                            h.Cell().Background("#0F766E").Padding(5).Text(hdr).FontColor("#FFFFFF").Bold().FontSize(8);
                    });
                    for (int r = 0; r < rows.Count; r++)
                    {
                        var row = rows[r];
                        var bg = r % 2 == 1 ? "#F8FAFC" : "#FFFFFF";
                        for (int c = 0; c < headers.Count; c++)
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#E2E8F0").Padding(4).Text(Stringify(c < row.Count ? row[c] : null));
                    }
                });

                page.Footer().Row(r =>
                {
                    r.RelativeItem().Text("Hệ thống Tem QR Chống giả & Bảo hành điện tử — MiniStamp").FontSize(7.5f).FontColor("#64748B");
                    r.ConstantItem(120).AlignRight().Text(x =>
                    {
                        x.Span("Trang ").FontSize(7.5f).FontColor("#64748B");
                        x.CurrentPageNumber().FontSize(7.5f).FontColor("#64748B");
                        x.Span(" / ").FontSize(7.5f).FontColor("#64748B");
                        x.TotalPages().FontSize(7.5f).FontColor("#64748B");
                    });
                });
            });
        });

        return doc.GeneratePdf();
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
