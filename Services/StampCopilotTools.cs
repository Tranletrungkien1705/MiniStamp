using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using VinaCore.Core.Copilot;

namespace MiniStamp.Services;

public sealed class CheckStampSerialTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "check_stamp_serial";
    public string DisplayName => "Kiểm tra Trạng thái Serial / Tem QR";
    public string Description => "Tra cứu trạng thái phát hành, kích hoạt bảo hành và số lượt quét của mã tem QR / Serial thật trong DB MiniStamp.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Production", "PrinterOps", "Operator", "Warehouse", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("query", "string", "Mã tem QR, PIN, Serial hoặc từ khóa lô tem", false),
        new("code", "string", "Mã serial/QR cụ thể", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "serial", "kich hoat", "tem qr", "trang thai tem", "kiem tra tem", "check stamp", "qr id", "bao hanh tem"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var rawCode = GetString(arguments, "code");
        var rawQuery = GetString(arguments, "query");
        var term = ExtractSearchToken(rawCode, rawQuery);

        var baseQuery = db.Stamps.IgnoreQueryFilters()
            .AsNoTracking()
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var pat = $"%{term}%";
            baseQuery = baseQuery.Where(s =>
                EF.Functions.Like(s.QrId, pat)
                || EF.Functions.Like(s.Pin, pat)
                || (s.ActivatedPhone != null && EF.Functions.Like(s.ActivatedPhone, pat))
                || (s.Batch != null && EF.Functions.Like(s.Batch.Code, pat))
                || (s.Product != null && (EF.Functions.Like(s.Product.Code, pat) || EF.Functions.Like(s.Product.Name, pat))));
        }

        var stamps = await baseQuery.OrderByDescending(s => s.Id).Take(8).AsNoTracking().ToListAsync(ct);
        var totalStamps = await db.Stamps.IgnoreQueryFilters().CountAsync(ct);
        var activatedCount = await db.Stamps.IgnoreQueryFilters().CountAsync(s => s.Status == StampStatus.Activated, ct);
        var voidCount = await db.Stamps.IgnoreQueryFilters().CountAsync(s => s.Status == StampStatus.Void, ct);

        var rows = stamps.Select(s => (IReadOnlyList<string>)
        [
            s.QrId,
            s.Product?.Code ?? "—",
            s.Batch?.Code ?? "—",
            FormatStatus(s.Status),
            s.ScanCount.ToString(),
            s.ActivatedPhone ?? "Chưa kích hoạt"
        ]).ToList();

        var summary = string.IsNullOrWhiteSpace(term)
            ? $"Hệ thống đang quản lý {totalStamps:N0} tem QR ({activatedCount:N0} đã kích hoạt, {voidCount:N0} đã thu hồi). Hiển thị {stamps.Count} mã mới nhất."
            : (stamps.Count == 0
                ? $"Không tìm thấy tem QR khớp '{term}'. Toàn hệ thống hiện có {totalStamps:N0} tem ({activatedCount:N0} đã kích hoạt)."
                : $"Tìm thấy {stamps.Count} tem khớp '{term}' (tổng hệ thống: {totalStamps:N0} tem, {activatedCount:N0} đã kích hoạt).");

        return new CopilotToolResult(
            Summary: summary,
            Table: new CopilotTableData("Trạng thái Serial & Tem QR", ["Mã QR", "Sản phẩm", "Mã lô", "Trạng thái", "Lượt quét", "SĐT kích hoạt"], rows),
            ExportLinks:
            [
                new("Xuất Excel (.xlsx)", "xlsx", "/api/v1/export/stamp.xlsx"),
                new("In / Tải PDF", "pdf", "/api/v1/export/stamp.pdf")
            ]);
    }

    private static string FormatStatus(StampStatus s) => s switch
    {
        StampStatus.Generated => "Mới phát hành",
        StampStatus.Activated => "Đã kích hoạt",
        StampStatus.Void => "Đã thu hồi",
        _ => s.ToString()
    };

    private static string? GetString(IReadOnlyDictionary<string, object?> args, string key)
        => args.TryGetValue(key, out var val) ? val?.ToString()?.Trim() : null;

    private static string? ExtractSearchToken(string? code, string? query)
    {
        if (!string.IsNullOrWhiteSpace(code) && !IsGenericToken(code)) return code.Trim();
        if (string.IsNullOrWhiteSpace(query)) return null;
        var m = Regex.Match(query, @"\b([A-Z]{2,5}[-_]?[A-Z0-9]{2,16}|0[35789]\d{8})\b");
        if (m.Success && !IsGenericToken(m.Value)) return m.Value;
        return null;
    }

    private static bool IsGenericToken(string token)
        => token.Equals("QR", StringComparison.OrdinalIgnoreCase)
        || token.Equals("ID", StringComparison.OrdinalIgnoreCase);
}

public sealed class ListPrinterSpoolQueueTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "list_printer_spool_queue";
    public string DisplayName => "Xem Hàng đợi Máy in Honeywell (PrinterMng)";
    public string Description => "Đọc danh sách lệnh in tem nhiệt Honeywell Spooler đang chờ / đang in và lỗi kẹt giấy trong PrinterMng.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Production", "PrinterOps", "Operator", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("status", "string", "Lọc trạng thái lệnh in (READY, PRINTING, COMPLETED)", false),
        new("query", "string", "Từ khóa sản phẩm hoặc mã lệnh in", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "may in", "spool", "spooler", "honeywell", "hang doi in", "hang doi may in", "xem lenh in", "danh sach lenh in", "printer", "printermng"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = scopeFactory.CreateScope();
        var printerSvc = scope.ServiceProvider.GetRequiredService<IPrinterMngService>();
        var status = arguments.TryGetValue("status", out var st) ? st?.ToString() : null;

        var orders = await printerSvc.ListOrdersAsync(null, status);
        var errors = await printerSvc.ListErrorsAsync(null);
        var openErrors = errors.Count(e => e.ResolvedFlag != "1");
        var remainTotal = orders.Sum(o => o.PrintRemainQty);

        var rows = orders.Take(8).Select(o => (IReadOnlyList<string>)
        [
            o.PrintOrdNo,
            o.ProductCodeUser ?? o.ProductCode,
            o.PrinterName,
            o.PrintQty.ToString("N0"),
            o.PrintedQty.ToString("N0"),
            o.PrintRemainQty.ToString("N0"),
            o.Status
        ]).ToList();

        return new CopilotToolResult(
            Summary: $"Hàng đợi PrinterMng hiện có {orders.Count} lệnh in (tổng còn lại {remainTotal:N0} tem, {openErrors} cảnh báo lỗi chưa xử lý).",
            Table: new CopilotTableData("Hàng đợi Máy in Nhiệt Honeywell", ["Mã lệnh in", "Mã SP", "Máy in", "SL đặt", "Đã in", "Còn lại", "Trạng thái"], rows),
            ExportLinks: [new("Xuất Excel PrinterMng", "xlsx", "/api/v1/printer-mng/export.xlsx")]);
    }
}

public sealed class CreatePrintOrderDraftTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "create_print_order_draft";
    public string DisplayName => "Tạo Lệnh in Tem Nháp (PrinterMng)";
    public string Description => "Khởi tạo lệnh in tem nhiệt Honeywell mới ở trạng thái READY (yêu cầu xác nhận trên Thẻ Xác Nhận trước khi ghi DB).";
    public CopilotAccessMode AccessMode => CopilotAccessMode.Mutating;
    public IReadOnlyList<string> AllowedRoles => ["Production", "PrinterOps", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("productCode", "string", "Mã sản phẩm cần in tem (VD: SP001)", false),
        new("quantity", "integer", "Số lượng tem cần in", false),
        new("printerName", "string", "Tên máy in Honeywell", false),
        new("query", "string", "Mô tả yêu cầu tạo lệnh in", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "tao lenh in", "lap lenh in", "lenh in", "lenh in nhap", "tao lenh", "in tem", "create print order", "dat lenh in"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var printerSvc = scope.ServiceProvider.GetRequiredService<IPrinterMngService>();

        var query = arguments.TryGetValue("query", out var qv) ? qv?.ToString() ?? "" : "";
        var prodCode = arguments.TryGetValue("productCode", out var pc) ? pc?.ToString()?.Trim() : null;
        if (string.IsNullOrWhiteSpace(prodCode))
        {
            var codeMatch = Regex.Match(query, @"\b(SP\d{2,6}|PRD\.[A-Z0-9._-]+)\b", RegexOptions.IgnoreCase);
            if (codeMatch.Success) prodCode = codeMatch.Value.ToUpperInvariant();
        }

        var product = !string.IsNullOrWhiteSpace(prodCode)
            ? await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Code == prodCode || p.ProductCode == prodCode, ct)
            : await db.Products.AsNoTracking().OrderBy(p => p.Id).FirstOrDefaultAsync(ct);

        var qty = 70;
        if (arguments.TryGetValue("quantity", out var qObj) && qObj is not null && int.TryParse(qObj.ToString(), out var parsedQty) && parsedQty > 0)
        {
            qty = parsedQty;
        }
        else
        {
            var numMatch = Regex.Match(query, @"\b(\d{1,5})\s*(?:tem|cai|con|nhan|label)?\b", RegexOptions.IgnoreCase);
            if (numMatch.Success && int.TryParse(numMatch.Groups[1].Value, out var q2) && q2 > 0)
                qty = q2;
        }

        var printerName = arguments.TryGetValue("printerName", out var pn) ? pn?.ToString() : null;
        var created = await printerSvc.CreateOrderAsync(
            new PrintOrderCreateReq(
                PrintOrdNo: null,
                OrderPDNo: null,
                ProductCode: product?.Code ?? prodCode ?? "SP001",
                ProductName: product?.Name ?? "Sản phẩm Tem QR",
                SupplierCode: null,
                PrintQty: Math.Clamp(qty, 1, 5000),
                KeyPerJob: 7,
                FlagOffset: "0",
                PrinterName: printerName),
            actor.UserId);

        if (!created.Ok || created.Data is null)
        {
            return new CopilotToolResult($"Không thể tạo lệnh in nháp: {created.Error}");
        }

        var ord = created.Data;
        return new CopilotToolResult(
            Summary: $"Đã tạo lệnh in tem nháp {ord.PrintOrdNo} cho sản phẩm {ord.ProductName} ({ord.ProductCodeUser}), số lượng {ord.PrintQty:N0} tem trên máy in {ord.PrinterName}.",
            Table: new CopilotTableData(
                "Lệnh in Tem Mới Tạo",
                ["Mã lệnh in", "Sản phẩm", "Số lượng", "Máy in", "Dải số", "Trạng thái"],
                [[ord.PrintOrdNo, ord.ProductName, ord.PrintQty.ToString("N0"), ord.PrinterName, $"{ord.SeqStart}..{ord.SeqEnd}", ord.Status]]),
            ExportLinks:
            [
                new("Tải nhãn PDF", "pdf", $"/api/v1/printer-mng/orders/{ord.Id}/labels.pdf"),
                new("Xuất Excel PrinterMng", "xlsx", "/api/v1/printer-mng/export.xlsx")
            ],
            EntityCode: ord.PrintOrdNo);
    }
}

public sealed class CheckJobSyncStatusTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "check_jobsync_status";
    public string DisplayName => "Kiểm tra Hàng đợi Đồng bộ Blockchain & ELTS";
    public string Description => "Đọc trạng thái 3 Worker JobSync, hàng đợi Blockchain (FlagSyncBL=0) và Elasticsearch (FlagSync=0).";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Production", "PrinterOps", "Operator", "Manager", "Admin"];
    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("query", "string", "Tên worker hoặc hệ thống cần kiểm tra", false)
    ];
    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "jobsync", "blockchain", "elts", "elasticsearch", "dong bo", "hang doi dong bo", "worker"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var jobSvc = scope.ServiceProvider.GetRequiredService<IJobSyncService>();

        var workers = await jobSvc.ListWorkersAsync();
        var logs = await jobSvc.ListLogsAsync(null);
        var pendingBl = await db.MstSvQueSyncs.IgnoreQueryFilters().CountAsync(q => q.FlagSyncBL == "0", ct);
        var pendingElts = await db.MstSvQueSyncs.IgnoreQueryFilters().CountAsync(q => q.FlagSync == "0", ct);

        var rows = workers.Select(w => (IReadOnlyList<string>)
        [
            w.WorkerCode,
            w.IsEnabled ? "Bật" : "Tạm dừng",
            w.Status,
            w.TotalRecordsSynced.ToString("N0"),
            w.LastRunDTimeUTC ?? "Chưa chạy"
        ]).ToList();

        var lastLog = logs.FirstOrDefault();
        var extra = lastLog is null ? "" : $" Phiên gần nhất: {lastLog.RunNo} ({lastLog.Summary}).";
        return new CopilotToolResult(
            Summary: $"JobSync có {workers.Count} worker; hàng đợi chờ Blockchain: {pendingBl} bản ghi, chờ ELTS: {pendingElts} bản ghi.{extra}",
            Table: new CopilotTableData("Trạng thái Worker JobSync", ["Mã Worker", "Kích hoạt", "Trạng thái", "Đã xử lý", "Lần chạy cuối"], rows),
            ExportLinks:
            [
                new("Xuất Excel JobSync", "xlsx", "/api/v1/job-sync/export.xlsx"),
                new("In / Tải PDF JobSync", "pdf", "/api/v1/job-sync/export.pdf")
            ]);
    }
}
