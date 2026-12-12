using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record InventoryOutAuditLogDto(
    string Action,
    string Title,
    string Detail,
    string Actor,
    string Timestamp,
    string Tone);

public sealed record InventoryOutDetailResult(
    InvFInventoryOut Master,
    List<InvFInventoryOutDtl> Details,
    List<InvFInventoryOutQR> Qrs,
    List<InvFInventoryOutInstLot> Lots,
    List<InvFInventoryOutInstSerial> Serials,
    List<InvFInventoryOutCover> Covers,
    List<InvFInventoryOutAttachFile> AttachFiles,
    List<InventoryOutAuditLogDto> AuditLogs);

public partial interface IInBrandBizService
{
    Task<BizResult<InventoryOutDetailResult>> GetInventoryOutDetailAsync(int id);
}

public partial class InBrandBizService
{
    public async Task<BizResult<InventoryOutDetailResult>> GetInventoryOutDetailAsync(int id)
    {
        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<InventoryOutDetailResult>.Missing(
                "ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo",
                "Không tìm thấy phiếu xuất kho.");

        var outNo = master.IF_InvOutNo;

        var details = await db.InventoryOutDtls.AsNoTracking()
            .Where(d => d.IF_InvOutNo == outNo)
            .OrderBy(d => d.Id)
            .ToListAsync();

        var qrs = await db.InvFInventoryOutQRs.AsNoTracking()
            .Where(q => q.IF_InvOutNo == outNo)
            .OrderByDescending(q => q.Id)
            .ToListAsync();

        var lots = await db.InvFInventoryOutInstLots.AsNoTracking()
            .Where(l => l.IF_InvOutNo == outNo)
            .OrderBy(l => l.Id)
            .ToListAsync();

        var serials = await db.InvFInventoryOutInstSerials.AsNoTracking()
            .Where(s => s.IF_InvOutNo == outNo)
            .OrderBy(s => s.Id)
            .ToListAsync();

        var covers = await db.InvFInventoryOutCovers.AsNoTracking()
            .Where(c => c.IF_InvOutNo == outNo)
            .OrderBy(c => c.Id)
            .ToListAsync();

        var attachFiles = await db.InvFInventoryOutAttachFiles.AsNoTracking()
            .Where(f => f.IF_InvOutNo == outNo)
            .OrderBy(f => f.Idx)
            .ThenBy(f => f.Id)
            .ToListAsync();

        // Enrich missing product names on details and QRs
        var codes = details.Select(d => d.ProductCode)
            .Concat(qrs.Select(q => q.ProductCode ?? ""))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (codes.Count > 0)
        {
            var prods = await db.Products.AsNoTracking()
                .Where(p => (p.ProductCode != null && codes.Contains(p.ProductCode)) || codes.Contains(p.Code))
                .ToListAsync();
            var prodMap = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in prods)
            {
                if (!string.IsNullOrWhiteSpace(p.ProductCode)) prodMap[p.ProductCode] = p;
                if (!string.IsNullOrWhiteSpace(p.Code)) prodMap[p.Code] = p;
            }

            foreach (var d in details)
            {
                if (string.IsNullOrWhiteSpace(d.mp_ProductName) && prodMap.TryGetValue(d.ProductCode, out var p))
                    d.mp_ProductName = p.ProductName ?? p.Name;
            }
            foreach (var q in qrs)
            {
                if (string.IsNullOrWhiteSpace(q.mp_ProductName) && !string.IsNullOrWhiteSpace(q.ProductCode) && prodMap.TryGetValue(q.ProductCode, out var p))
                    q.mp_ProductName = p.ProductName ?? p.Name;
            }
        }

        var logs = BuildInventoryOutAuditLogs(master, details, qrs, covers);

        return BizResult<InventoryOutDetailResult>.Success(new InventoryOutDetailResult(
            Master: master,
            Details: details,
            Qrs: qrs,
            Lots: lots,
            Serials: serials,
            Covers: covers,
            AttachFiles: attachFiles,
            AuditLogs: logs));
    }

    private static List<InventoryOutAuditLogDto> BuildInventoryOutAuditLogs(
        InvFInventoryOut m,
        List<InvFInventoryOutDtl> dtls,
        List<InvFInventoryOutQR> qrs,
        List<InvFInventoryOutCover> covers)
    {
        var list = new List<InventoryOutAuditLogDto>();

        list.Add(new InventoryOutAuditLogDto(
            Action: "CREATED",
            Title: "Khởi tạo phiếu xuất kho",
            Detail: $"Lập phiếu {m.IF_InvOutNo} từ kho {m.InvCodeOut ?? "—"} cho đại lý/KH {m.mct_CustomerName ?? m.CustomerCode ?? "—"} ({dtls.Count} dòng SP, tổng SL {dtls.Sum(x => x.Qty):N0}).",
            Actor: m.CreateBy ?? "system",
            Timestamp: m.CreateDTimeUTC ?? m.CreateDTime ?? "",
            Tone: "primary"));

        if (qrs.Count > 0)
        {
            var latestQr = qrs.First();
            list.Add(new InventoryOutAuditLogDto(
                Action: "ASSIGN_QR",
                Title: $"Gán {qrs.Count} mã QR / Thùng xuất kho",
                Detail: $"Đã gán {qrs.Count} tem/thùng QR cho {qrs.Select(x => x.ProductCode).Distinct().Count()} mã sản phẩm trên phiếu {m.IF_InvOutNo}.",
                Actor: latestQr.LogLUBy ?? m.LUBy ?? "api",
                Timestamp: latestQr.LogLUDTimeUTC ?? m.LUDTimeUTC ?? "",
                Tone: "info"));
        }

        if (covers.Count > 0)
        {
            list.Add(new InventoryOutAuditLogDto(
                Action: "EXPORT_CROSS",
                Title: $"Phân bổ xuất chéo đa kho ({covers.Count} dòng)",
                Detail: $"Đã cấu hình {covers.Count} dòng phân bổ xuất chéo từ các kho {string.Join(", ", covers.Select(c => c.InvCodeOutActual ?? c.ListInvCodeOutActual).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().Take(4))}.",
                Actor: covers[0].LogLUBy ?? m.LUBy ?? "api",
                Timestamp: covers[0].LogLUDTimeUTC ?? m.LUDTimeUTC ?? "",
                Tone: "info"));
        }

        var st = (m.IF_InvOutStatus ?? "").ToUpperInvariant();
        if (st == "APPROVE")
        {
            list.Add(new InventoryOutAuditLogDto(
                Action: "APPROVED",
                Title: "Phê duyệt xuất kho chính thức",
                Detail: $"Phiếu xuất {m.IF_InvOutNo} đã được phê duyệt và ghi nhận xuất kho.{(!string.IsNullOrWhiteSpace(m.Remark) ? " Ghi chú: " + m.Remark : "")}",
                Actor: m.ApprBy ?? m.LUBy ?? "admin",
                Timestamp: m.ApprDTimeUTC ?? m.ApprDTime ?? m.LUDTimeUTC ?? "",
                Tone: "success"));
        }
        else if (st == "CANCEL")
        {
            list.Add(new InventoryOutAuditLogDto(
                Action: "CANCELLED",
                Title: "Hủy phiếu xuất kho",
                Detail: $"Phiếu xuất {m.IF_InvOutNo} đã bị hủy.{(!string.IsNullOrWhiteSpace(m.Remark) ? " Lý do: " + m.Remark : "")}",
                Actor: m.CancelBy ?? m.LUBy ?? "admin",
                Timestamp: m.CancelDTime ?? m.LUDTimeUTC ?? "",
                Tone: "danger"));
        }
        else if (!string.IsNullOrWhiteSpace(m.LUDTimeUTC) && m.LUDTimeUTC != m.CreateDTimeUTC)
        {
            list.Add(new InventoryOutAuditLogDto(
                Action: "UPDATED",
                Title: "Cập nhật thông tin phiếu xuất",
                Detail: $"Cập nhật chứng từ phiếu {m.IF_InvOutNo} (trạng thái hiện tại: Chờ duyệt).",
                Actor: m.LUBy ?? "api",
                Timestamp: m.LUDTimeUTC!,
                Tone: "warning"));
        }

        return list;
    }
}
