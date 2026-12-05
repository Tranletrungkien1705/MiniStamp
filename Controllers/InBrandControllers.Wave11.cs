using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 11 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21 A→M)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: Event_Event/Script.cshtml ──
public partial class Event_EventController
{
    private static string EscapeLikeW11(string raw)
        => raw.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    [HttpGet("/Event_Event/Script")]
    public async Task<IActionResult> Script(string? eventNo, string? cteCode, string? glnOrgCode, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.EventEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(eventNo))
        {
            var en = eventNo.Trim();
            query = query.Where(x => x.EventNo == en);
        }
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var cc = cteCode.Trim();
            query = query.Where(x => x.CTECode == cc);
        }
        if (!string.IsNullOrWhiteSpace(glnOrgCode))
        {
            var gln = glnOrgCode.Trim();
            query = query.Where(x => x.GLNOrgCode == gln);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLikeW11(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.EventNo, pat, "\\")
                                  || (x.CTEDesc != null && EF.Functions.Like(x.CTEDesc, pat, "\\"))
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\")));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var activeCte = !string.IsNullOrWhiteSpace(cteCode) ? cteCode.Trim() : (items.FirstOrDefault()?.CTECode ?? "");
        ViewBag.EventNo = eventNo ?? "";
        ViewBag.CTECode = cteCode ?? "";
        ViewBag.GLNOrgCode = glnOrgCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.ListMst_CTE = await db.MstCTEs.AsNoTracking().OrderBy(x => x.CTECode).ToListAsync();
        ViewBag.ListMst_GLN = await db.MstGlns.AsNoTracking().OrderBy(x => x.GLNCode).ToListAsync();
        ViewBag.ListCTE_KDE = await biz.LoadKdesByCteCodeAsync(activeCte);
        return View("Script", items);
    }

    [HttpPost("/Event_Event/DeleteMulti"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMulti(int[]? ids)
    {
        var res = await biz.DeleteMultiEventsAsync(ids ?? []);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã xóa {res.Data} sự kiện truy xuất."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Script));
    }
}

// ── 2/12: Inv_InventorySecret/RecordCount.cshtml ──
public class Inv_InventorySecretController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Inv_InventorySecret")]
    [HttpGet("/Inv_InventorySecret/Index")]
    [HttpGet("/Inv_InventorySecret/RecordCount")]
    public async Task<IActionResult> RecordCount(string? qty, string? flagUsed, string? genTimesNo, string? q, int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var query = db.InvInventorySecrets.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagUsed))
        {
            var fu = flagUsed.Trim();
            query = query.Where(x => x.FlagUsed == fu);
        }
        if (!string.IsNullOrWhiteSpace(genTimesNo))
        {
            var gt = genTimesNo.Trim();
            query = query.Where(x => x.GenTimesNo == gt);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(x => EF.Functions.Like(x.SerialNo, pat, "\\")
                                  || (x.SecretNo != null && EF.Functions.Like(x.SecretNo, pat, "\\"))
                                  || (x.QR_SerialNo != null && EF.Functions.Like(x.QR_SerialNo, pat, "\\"))
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\")));
        }

        var itemCount = await query.CountAsync();
        var hasQtyLimit = int.TryParse(qty, out var qtyLimit) && qtyLimit > 0;
        if (hasQtyLimit && itemCount > qtyLimit)
            itemCount = qtyLimit;

        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var takeCount = hasQtyLimit ? Math.Min(recordcount, Math.Max(0, qtyLimit - page * recordcount)) : recordcount;
        var items = takeCount == 0
            ? new List<InvInventorySecret>()
            : await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(takeCount).ToListAsync();

        var allSecrets = await db.InvInventorySecrets.AsNoTracking().ToListAsync();
        ViewBag.TotalQty = allSecrets.Count;
        ViewBag.TotalQtyUsed = allSecrets.Count(x => x.FlagUsed == "1");
        ViewBag.TotalQtyRemain = allSecrets.Count(x => x.FlagUsed != "1");
        ViewBag.Qty = qty ?? "";
        ViewBag.FlagUsed = flagUsed ?? "";
        ViewBag.GenTimesNo = genTimesNo ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("RecordCount", items);
    }

    [HttpPost("/Inv_InventorySecret/SaveSecret"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSecret(InvInventorySecret input)
    {
        input.FlagMap = Request.Form["FlagMap"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        input.FlagUsed = Request.Form["FlagUsed"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateInventorySecretAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cấp số tem bí mật '{res.Data!.SerialNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(RecordCount));
    }

    [HttpPost("/Inv_InventorySecret/ToggleUsed/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUsed(int id, string flagUsed)
    {
        var res = await biz.UpdateInventorySecretAsync(id, new InventorySecretPatch { FlagUsed = flagUsed }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật trạng thái sử dụng Serial '{res.Data!.SerialNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(RecordCount));
    }

    [HttpPost("/Inv_InventorySecret/DeleteSecret/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSecret(int id)
    {
        var res = await biz.DeleteInventorySecretAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa tem bí mật." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(RecordCount));
    }

    [HttpGet("/Inv_InventorySecret/ExportCsv")]
    public async Task<IActionResult> ExportCsv(string? flagUsed, string? genTimesNo)
    {
        var query = db.InvInventorySecrets.AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagUsed)) query = query.Where(x => x.FlagUsed == flagUsed.Trim());
        if (!string.IsNullOrWhiteSpace(genTimesNo)) query = query.Where(x => x.GenTimesNo == genTimesNo.Trim());
        var rows = await query.OrderBy(x => x.Id).ToListAsync();
        var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        foreach (var r in rows)
        {
            if (r.FlagUsed != "1")
            {
                r.FlagUsed = "1";
                r.LogLUDTimeUTC = now;
                r.LogLUBy = "export";
            }
        }
        await db.SaveChangesAsync();
        var sb = new StringBuilder("SerialNo,SecretNo,QR_SerialNo,GenTimesNo,FlagMap,FlagUsed,Remark\r\n");
        foreach (var r in rows)
            sb.AppendLine($"\"{r.SerialNo}\",\"{r.SecretNo}\",\"{r.QR_SerialNo}\",\"{r.GenTimesNo}\",\"{r.FlagMap}\",\"{r.FlagUsed}\",\"{r.Remark?.Replace("\"", "\"\"")}\"");
        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv; charset=utf-8", "Inv_InventorySecret.csv");
    }
}

// ── 3/12 & 4/12: InvF_InventoryIn/Template.cshtml & Template_Scripts.cshtml ──
public partial class InventoryInController
{
    [HttpGet("/InvF_InventoryIn/Template")]
    [HttpGet("/InventoryIn/Template")]
    public async Task<IActionResult> Template(string? ifInvInNo, string? viewType, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var dtlQuery = db.InventoryInDtls.AsNoTracking().AsQueryable();
        var lotQuery = db.InvFInventoryInInstLots.AsNoTracking().AsQueryable();
        var serQuery = db.InvFInventoryInInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo))
        {
            var no = ifInvInNo.Trim();
            dtlQuery = dtlQuery.Where(x => x.IF_InvInNo == no);
            lotQuery = lotQuery.Where(x => x.IF_InvInNo == no);
            serQuery = serQuery.Where(x => x.IF_InvInNo == no);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            dtlQuery = dtlQuery.Where(x => EF.Functions.Like(x.ProductCode, pat, "\\")
                                        || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat, "\\"))
                                        || (x.LotNo != null && EF.Functions.Like(x.LotNo, pat, "\\")));
        }

        var itemCount = await dtlQuery.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var dtls = await dtlQuery.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.IfInvInNo = ifInvInNo ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.Lots = await lotQuery.OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Serials = await serQuery.OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.InventoryIns = await db.InventoryIns.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        return View("~/Views/InvF_InventoryIn/Template.cshtml", dtls);
    }

    [HttpGet("/InvF_InventoryIn/Template_Scripts")]
    [HttpGet("/InventoryIn/Template_Scripts")]
    public async Task<IActionResult> Template_Scripts(string? ifInvInNo, string? viewType)
    {
        var dtlQuery = db.InventoryInDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo))
        {
            var no = ifInvInNo.Trim();
            dtlQuery = dtlQuery.Where(x => x.IF_InvInNo == no);
        }
        var dtls = await dtlQuery.OrderByDescending(x => x.Id).Take(50).ToListAsync();
        ViewBag.IfInvInNo = ifInvInNo ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.InventoryIns = await db.InventoryIns.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Serials = await db.InvFInventoryInInstSerials.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();
        return View("~/Views/InvF_InventoryIn/Template_Scripts.cshtml", dtls);
    }

    [HttpPost("/InvF_InventoryIn/SaveInstLot"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInstLot(InvFInventoryInInstLot input)
    {
        var res = await biz.SaveInvInInstLotAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu lô nhập '{res.Data!.ProductLotNo}' vào phiếu '{res.Data.IF_InvInNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Template), new { ifInvInNo = input.IF_InvInNo });
    }

    [HttpPost("/InvF_InventoryIn/UpdateInstLot"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateInstLot(int id, string? ifInvInNo, InvInInstLotPatch patch)
    {
        var res = await biz.UpdateInvInInstLotAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật lô '{res.Data!.ProductLotNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Template), new { ifInvInNo = res.Data?.IF_InvInNo ?? ifInvInNo });
    }

    [HttpPost("/InvF_InventoryIn/DeleteInstLot/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInstLot(int id, string? ifInvInNo)
    {
        var res = await biz.DeleteInvInInstLotAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa lô nhập kho." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Template), new { ifInvInNo });
    }

    [HttpPost("/InvF_InventoryIn/SaveTemplateBatch"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTemplateBatch(
        string ifInvInNo, string productCode, string? userUnitCode, decimal userQty, decimal? valConvert, string? invCodeInActual, string? lotNo, string? remark)
    {
        var res = await biz.SaveInvInTemplateBatchAsync(new InvInTemplateBatchRequest
        {
            IF_InvInNo = ifInvInNo,
            Lines = [new InvInTemplateLineReq
            {
                ProductCode = productCode, UserUnitCode = userUnitCode, UserQty = userQty,
                ValConvert = valConvert, InvCodeInActual = invCodeInActual, LotNo = lotNo, Remark = remark
            }]
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận {res.Data!.Details.Count} dòng nhập kho (Tổng SL quy đổi: {res.Data.TotalQty:N2})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Template_Scripts), new { ifInvInNo });
    }
}

// ── 5/12, 6/12, 7/12: InvF_InventoryOut ExportCross (lst + Template + Template_Scripts) ──
public partial class InvF_InventoryOutController
{
    private async Task<(List<InvFInventoryOutCover> covers, int itemCount, int pageCount, int page, int recordcount)> QueryExportCrossCoversAsync(
        string? ifInvOutNo, string? productCode, string? q, int page, int recordcount)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var cq = db.InvFInventoryOutCovers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            cq = cq.Where(x => x.IF_InvOutNo == no);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            cq = cq.Where(x => x.ProductCodeRoot == pc || x.mp_root_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            cq = cq.Where(x => EF.Functions.Like(x.IF_InvOutNo, pat, "\\")
                             || EF.Functions.Like(x.ProductCodeRoot, pat, "\\")
                             || (x.mp_root_ProductName != null && EF.Functions.Like(x.mp_root_ProductName, pat, "\\")));
        }

        var itemCount = await cq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var covers = await cq.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        return (covers, itemCount, pageCount, page, recordcount);
    }

    [HttpGet("/InvF_InventoryOut/lstInvF_InventoryOutDtlExportCross")]
    public async Task<IActionResult> lstInvF_InventoryOutDtlExportCross(
        string? ifInvOutNo, string? productCode, string? q, string? viewType, int page = 0, int recordcount = 20)
    {
        var (covers, itemCount, pageCount, curPage, curRec) = await QueryExportCrossCoversAsync(ifInvOutNo, productCode, q, page, recordcount);
        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.PageCur = curPage;
        ViewBag.RecordCount = curRec;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.InventoryOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        return View("lstInvF_InventoryOutDtlExportCross", covers);
    }

    [HttpGet("/InvF_InventoryOut/TemplateExportCross")]
    public async Task<IActionResult> TemplateExportCross(string? ifInvOutNo, string? viewType, int page = 0, int recordcount = 20)
    {
        var (covers, itemCount, pageCount, curPage, curRec) = await QueryExportCrossCoversAsync(ifInvOutNo, null, null, page, recordcount);
        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.PageCur = curPage;
        ViewBag.RecordCount = curRec;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.InventoryOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.AttachFiles = await db.InvFInventoryOutAttachFiles.AsNoTracking().OrderByDescending(x => x.Id).Take(20).ToListAsync();
        return View("TemplateExportCross", covers);
    }

    [HttpGet("/InvF_InventoryOut/Template_ScriptsExportCross")]
    public async Task<IActionResult> Template_ScriptsExportCross(string? ifInvOutNo, string? viewType, int page = 0, int recordcount = 20)
    {
        var (covers, itemCount, pageCount, curPage, curRec) = await QueryExportCrossCoversAsync(ifInvOutNo, null, null, page, recordcount);
        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.PageCur = curPage;
        ViewBag.RecordCount = curRec;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.InventoryOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        return View("Template_ScriptsExportCross", covers);
    }

    [HttpPost("/InvF_InventoryOut/SaveExportCrossLines"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveExportCrossLines(
        string ifInvOutNo, string productCodeRoot, string? invCodeOutActual, decimal qty, decimal qtyOut, decimal upOut, decimal upOutDesc, string? remark)
    {
        var res = await biz.SaveExportCrossLinesAsync(new ExportCrossLinesSaveRequest
        {
            IF_InvOutNo = ifInvOutNo,
            ReplaceAll = false,
            Lines = [new ExportCrossLineInput
            {
                ProductCodeRoot = productCodeRoot, InvCodeOutActual = invCodeOutActual,
                Qty = qty, QtyOut = qtyOut, UPOut = upOut, UPOutDesc = upOutDesc, Remark = remark
            }]
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu & tính lại tổng xuất chéo phiếu '{ifInvOutNo}': Thành tiền {res.Data!.TotalValOutAfterDesc:N0} đ."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(lstInvF_InventoryOutDtlExportCross), new { ifInvOutNo });
    }
}

// ── 8/12: InvF_InvOut/Templates.cshtml ──
public partial class InvF_InvOutController
{
    [HttpGet("/InvF_InvOut/Templates")]
    public async Task<IActionResult> Templates(string? ifInvOutNo, string? viewType, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInvOutDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            query = query.Where(x => x.IF_InvOutNo == no);
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var dtls = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ViewType = viewType ?? "update";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.InvOuts = await db.InvFInvOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        return View("Templates", dtls);
    }

    [HttpPost("/InvF_InvOut/SaveTemplateLine"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTemplateLine(InvFInvOutDtlLineRequest req)
    {
        var res = await biz.SaveInvFInvOutDtlLineAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm dòng '{res.Data!.ProductCode}' (SL quy đổi: {res.Data.QtyConvert:N2})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Templates), new { ifInvOutNo = req.IF_InvOutNo });
    }

    [HttpPost("/InvF_InvOut/DeleteTemplateLine/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTemplateLine(int id, string? ifInvOutNo)
    {
        var res = await biz.DeleteInvFInvOutDtlLineAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa dòng xuất thị trường." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Templates), new { ifInvOutNo });
    }
}

// ── 9/12: LoadDataCustomer/LoadMst_GovIDType.cshtml ──
public partial class LoadDataCustomerController
{
    [HttpGet("/LoadDataCustomer/LoadMst_GovIDType")]
    public async Task<IActionResult> LoadMst_GovIDType(string? govIDType, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.MstGovIDTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(x => EF.Functions.Like(x.GovIDType, pat, "\\")
                                  || EF.Functions.Like(x.GovIDTypeName, pat, "\\"));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.GovIDType).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.GovIDType = govIDType ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_GovIDType", items);
    }

    [HttpPost("/LoadDataCustomer/SaveGovIDType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGovIDType(MstGovIDType input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateGovIDTypeAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm loại giấy tờ '{res.Data!.GovIDType}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_GovIDType), new { govIDType = res.Ok ? res.Data!.GovIDType : "" });
    }

    [HttpPost("/LoadDataCustomer/DeleteGovIDType/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGovIDType(int id)
    {
        var res = await biz.DeleteGovIDTypeAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa loại giấy tờ." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_GovIDType));
    }
}

// ── 10/12: Mst_CTE/Mst_CTE_Info.cshtml ──
public partial class Mst_CTEController
{
    [HttpGet("/Mst_CTE/Mst_CTE_Info")]
    public async Task<IActionResult> Mst_CTE_Info(string? cteCode, string? viewType)
    {
        var list = await db.MstCTEs.AsNoTracking().OrderBy(x => x.CTECode).ToListAsync();
        MstCte model;
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var cc = cteCode.Trim();
            model = list.FirstOrDefault(x => x.CTECode == cc) ?? new MstCte { CTECode = cc, NetworkID = "NET001", FlagActive = "1" };
        }
        else if (string.Equals(viewType, "create", StringComparison.OrdinalIgnoreCase))
        {
            model = new MstCte { NetworkID = "NET001", FlagActive = "1" };
        }
        else
        {
            model = list.FirstOrDefault() ?? new MstCte { NetworkID = "NET001", FlagActive = "1" };
        }

        ViewBag.ViewType = string.IsNullOrWhiteSpace(viewType) ? (model.Id > 0 ? "update" : "create") : viewType;
        ViewBag.ListMst_TplViewEvent = await db.MstTplViewEvents.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.TplVECode).ToListAsync();
        ViewBag.AllCtes = list;
        return View("Mst_CTE_Info", model);
    }

    [HttpPost("/Mst_CTE/SaveInfo"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInfo(int id, string? cteCode, string? tplVECode, string? apIsLink, string? cteDesc, string? networkID, string? tplNWType)
    {
        var flagActive = FormFlag("FlagActive");
        BizResult<MstCte> res;
        if (id > 0)
        {
            res = await biz.UpdateCteAsync(id, new MstCtePatch
            {
                NetworkID = networkID, TplNWType = tplNWType, TplVECode = tplVECode,
                APIsLink = apIsLink, CTEDesc = cteDesc, FlagActive = flagActive
            }, "web");
        }
        else
        {
            res = await biz.CreateCteAsync(new MstCte
            {
                CTECode = cteCode ?? "", NetworkID = networkID, TplNWType = tplNWType,
                TplVECode = tplVECode, APIsLink = apIsLink, CTEDesc = cteDesc ?? "", FlagActive = flagActive
            }, "web");
        }
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu thông tin CTE '{res.Data!.CTECode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Mst_CTE_Info), new { cteCode = res.Ok ? res.Data!.CTECode : cteCode });
    }
}

// ── 11/12: Mst_KDE/Mst_KDE_Info.cshtml ──
public partial class Mst_KDEController
{
    [HttpGet("/Mst_KDE/Mst_KDE_Info")]
    public async Task<IActionResult> Mst_KDE_Info(string? kdeCode, string? viewType)
    {
        var list = await db.MstKDEs.AsNoTracking().OrderBy(x => x.KDECode).ToListAsync();
        MstKde model;
        if (!string.IsNullOrWhiteSpace(kdeCode))
        {
            var kc = kdeCode.Trim();
            model = list.FirstOrDefault(x => x.KDECode == kc) ?? new MstKde { KDECode = kc, NetworkID = "NET001", DataType = "STRING", FlagActive = "1" };
        }
        else if (string.Equals(viewType, "create", StringComparison.OrdinalIgnoreCase))
        {
            model = new MstKde { NetworkID = "NET001", DataType = "STRING", FlagActive = "1" };
        }
        else
        {
            model = list.FirstOrDefault() ?? new MstKde { NetworkID = "NET001", DataType = "STRING", FlagActive = "1" };
        }

        ViewBag.ViewType = string.IsNullOrWhiteSpace(viewType) ? (model.Id > 0 ? "update" : "create") : viewType;
        ViewBag.ListMst_DataType = await db.MstDataTypes.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.DataType).ToListAsync();
        ViewBag.ListMst_MasterData = await db.MstMasterDatas.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.MDCode).ToListAsync();
        ViewBag.AllKdes = list;
        return View("Mst_KDE_Info", model);
    }

    [HttpPost("/Mst_KDE/SaveInfo"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInfo(int id, string? kdeCode, string? kdeDesc, string? dataType, string? refNoList, string? networkID, string? tplNWType)
    {
        var flagList = FormFlag("FlagList");
        var flagQuery = FormFlag("FlagQuery");
        var flagActive = FormFlag("FlagActive");
        BizResult<MstKde> res;
        if (id > 0)
        {
            res = await biz.UpdateKdeAsync(id, new MstKdePatch
            {
                NetworkID = networkID, TplNWType = tplNWType, KDEDesc = kdeDesc, DataType = dataType,
                RefNoList = refNoList ?? "", FlagList = flagList, FlagQuery = flagQuery, FlagActive = flagActive
            }, "web");
        }
        else
        {
            res = await biz.CreateKdeAsync(new MstKde
            {
                KDECode = kdeCode ?? "", NetworkID = networkID, TplNWType = tplNWType,
                KDEDesc = kdeDesc ?? "", DataType = dataType, RefNoList = refNoList,
                FlagList = flagList, FlagQuery = flagQuery, FlagActive = flagActive
            }, "web");
        }
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu thông tin KDE '{res.Data!.KDECode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Mst_KDE_Info), new { kdeCode = res.Ok ? res.Data!.KDECode : kdeCode });
    }
}

// ── 12/12: Mst_TplViewEvent/Mst_TplViewEvent_Info.cshtml ──
public partial class Mst_TplViewEventController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Mst_TplViewEvent")]
    [HttpGet("/Mst_TplViewEvent/Index")]
    [HttpGet("/Mst_TplViewEvent/Mst_TplViewEvent_Info")]
    public async Task<IActionResult> Mst_TplViewEvent_Info(string? tplVECode, string? viewType, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.MstTplViewEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            query = query.Where(x => EF.Functions.Like(x.TplVECode, pat, "\\")
                                  || EF.Functions.Like(x.TplVEDesc, pat, "\\")
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\")));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var list = await query.OrderBy(x => x.TplVECode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        MstTplViewEvent model;
        if (!string.IsNullOrWhiteSpace(tplVECode))
        {
            var tc = tplVECode.Trim();
            model = await db.MstTplViewEvents.AsNoTracking().FirstOrDefaultAsync(x => x.TplVECode == tc)
                 ?? new MstTplViewEvent { TplVECode = tc, NetworkID = "NET001", FlagActive = "1" };
        }
        else if (string.Equals(viewType, "create", StringComparison.OrdinalIgnoreCase))
        {
            model = new MstTplViewEvent { NetworkID = "NET001", FlagActive = "1" };
        }
        else
        {
            model = list.FirstOrDefault() ?? new MstTplViewEvent { NetworkID = "NET001", FlagActive = "1" };
        }

        ViewBag.ViewType = string.IsNullOrWhiteSpace(viewType) ? (model.Id > 0 ? "update" : "create") : viewType;
        ViewBag.TplVECode = tplVECode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.ListMst_CTE = await db.MstCTEs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CTECode).ToListAsync();
        ViewBag.Items = list;
        return View("Mst_TplViewEvent_Info", model);
    }

    [HttpPost("/Mst_TplViewEvent/SaveInfo"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInfo(int id, string? tplVECode, string? tplVEDesc, string? cteCode, string? tplVEDetail, string? remark, string? networkID)
    {
        var flagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var flagBG = Request.Form["FlagBG"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        BizResult<MstTplViewEvent> res;
        if (id > 0)
        {
            res = await biz.UpdateTplViewEventAsync(id, new TplViewEventPatch
            {
                NetworkID = networkID, TplVEDesc = tplVEDesc, CTECode = cteCode,
                TplVEDetail = tplVEDetail, Remark = remark, FlagActive = flagActive, FlagBG = flagBG
            }, "web");
        }
        else
        {
            res = await biz.CreateTplViewEventAsync(new MstTplViewEvent
            {
                TplVECode = tplVECode ?? "", NetworkID = networkID, TplVEDesc = tplVEDesc ?? "",
                CTECode = cteCode, TplVEDetail = tplVEDetail ?? "", Remark = remark,
                FlagActive = flagActive, FlagBG = flagBG
            }, "web");
        }
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu Template '{res.Data!.TplVECode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Mst_TplViewEvent_Info), new { tplVECode = res.Ok ? res.Data!.TplVECode : tplVECode });
    }

    [HttpPost("/Mst_TplViewEvent/Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteTplViewEventAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa template hiển thị." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Mst_TplViewEvent_Info));
    }
}
