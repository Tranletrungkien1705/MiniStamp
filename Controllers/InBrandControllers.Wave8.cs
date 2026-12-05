using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 8 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: Mst_KDE/BindDataMst_KDE.cshtml ──
public partial class Mst_KDEController
{
    [HttpGet("/Mst_KDE/BindDataMst_KDE")]
    public async Task<IActionResult> BindDataMst_KDE(
        string? kdeCode, string? kdedesc, string? dataType, string? flagActive,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.MstKDEs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(kdeCode))
        {
            var code = kdeCode.Trim();
            q = q.Where(x => x.KDECode == code);
        }
        if (!string.IsNullOrWhiteSpace(kdedesc))
        {
            var pat = $"%{kdedesc.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.KDECode, pat) || EF.Functions.Like(x.KDEDesc, pat));
        }
        if (!string.IsNullOrWhiteSpace(dataType))
        {
            var dt = dataType.Trim().ToUpperInvariant();
            q = q.Where(x => x.DataType == dt);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.KDECode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.KDECode = kdeCode ?? "";
        ViewBag.KDEDesc = kdedesc ?? "";
        ViewBag.DataType = dataType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        return View("BindDataMst_KDE", items);
    }
}

// ── 2/12, 3/12, 8/12: Mst_ProductController (BindDataMst_Product, BindDataOrd_Ord_OrderPO, GetBOM) ──
public partial class Mst_ProductController
{
    [HttpGet("/Mst_Product/BindDataMst_Product")]
    public async Task<IActionResult> BindDataMst_Product(
        string? productCodeUserName,
        string? productGrpCode,
        string? ckbproduct,
        string? ckbservices,
        string? ckbcombo,
        string? flagactive,
        int page = 0,
        int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCodeUserName))
        {
            var pat = $"%{productCodeUserName.Trim()}%";
            q = q.Where(p => EF.Functions.Like(p.Name, pat)
                          || EF.Functions.Like(p.Code, pat)
                          || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat))
                          || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                          || (p.ProductCode != null && EF.Functions.Like(p.ProductCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productGrpCode))
        {
            var grp = productGrpCode.Trim();
            q = q.Where(p => p.ProductGrpCode == grp);
        }

        var types = new List<string>();
        if (ckbproduct is "1" or "true" or "on") types.Add("PRODUCT");
        if (ckbservices is "1" or "true" or "on") types.Add("SERVICE");
        if (ckbcombo is "1" or "true" or "on") types.Add("COMBO");
        if (types.Count > 0)
            q = q.Where(p => p.ProductType != null && types.Contains(p.ProductType));

        if (!string.IsNullOrWhiteSpace(flagactive))
        {
            var fa = flagactive.Trim();
            q = q.Where(p => p.FlagActive == fa);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(p => p.Code).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var groups = await db.Products.AsNoTracking()
            .Where(p => p.ProductGrpCode != null && p.ProductGrpCode != "")
            .Select(p => new { Code = p.ProductGrpCode!, Name = p.mpg_ProductGrpName ?? p.ProductGrpCode! })
            .Distinct().OrderBy(g => g.Code).ToListAsync();

        ViewBag.ProductGroups = groups.ToDictionary(g => g.Code, g => g.Name);
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.ProductCodeUserName = productCodeUserName ?? "";
        ViewBag.ProductGrpCode = productGrpCode ?? "";
        ViewBag.CkbProduct = ckbproduct is "1" or "true" or "on" ? "1" : "";
        ViewBag.CkbServices = ckbservices is "1" or "true" or "on" ? "1" : "";
        ViewBag.CkbCombo = ckbcombo is "1" or "true" or "on" ? "1" : "";
        ViewBag.FlagActive = flagactive ?? "";
        return View("BindDataMst_Product", items);
    }

    [HttpGet("/Mst_Product/BindDataOrd_Ord_OrderPO")]
    public async Task<IActionResult> BindDataOrd_Ord_OrderPO(string? orderPONo, string? ordStatus, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.OrdOrdOrderPOs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderPONo))
        {
            var code = orderPONo.Trim();
            query = query.Where(x => x.OrderPONo == code);
        }
        if (!string.IsNullOrWhiteSpace(ordStatus))
        {
            var st = ordStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.OrdStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.OrderPONo, pat)
                                  || (x.AreaName != null && EF.Functions.Like(x.AreaName, pat))
                                  || (x.mdls_DealerSubName != null && EF.Functions.Like(x.mdls_DealerSubName, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.OrderPONo = orderPONo ?? "";
        ViewBag.OrdStatus = ordStatus ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataOrd_Ord_OrderPO", items);
    }

    [HttpPost("/Mst_Product/CreateOrderPO"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrderPO(OrdOrdOrderPO input)
    {
        var res = await biz.CreateOrderPOAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo đơn hàng đại lý '{res.Data!.OrderPONo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataOrd_Ord_OrderPO));
    }

    [HttpPost("/Mst_Product/ApproveOrderPO/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveOrderPO(int id)
    {
        var res = await biz.ApproveOrderPOAsync(id, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã duyệt đơn '{res.Data!.OrderPONo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataOrd_Ord_OrderPO));
    }

    [HttpPost("/Mst_Product/CancelOrderPO/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrderPO(int id)
    {
        var res = await biz.CancelOrderPOAsync(id, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã hủy đơn '{res.Data!.OrderPONo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataOrd_Ord_OrderPO));
    }

    [HttpPost("/Mst_Product/DeleteOrderPO/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrderPO(int id)
    {
        var res = await biz.DeleteOrderPOAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa đơn PO." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataOrd_Ord_OrderPO));
    }

    [HttpGet("/Mst_Product/GetBOM")]
    public async Task<IActionResult> GetBOM(string? prdid, string? productCodeParent, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.PrdBoms.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCodeParent))
        {
            var pc = productCodeParent.Trim();
            query = query.Where(x => x.ProductCodeParent == pc);
        }
        if (!string.IsNullOrWhiteSpace(prdid))
        {
            var pat = $"%{prdid.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCodeParent, pat)
                                  || EF.Functions.Like(x.ProductCode, pat)
                                  || (x.mp_ProductCodeUser != null && EF.Functions.Like(x.mp_ProductCodeUser, pat))
                                  || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.ProductCodeParent).ThenBy(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PrdId = prdid ?? "";
        ViewBag.ProductCodeParent = productCodeParent ?? "";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("GetBOM", items);
    }

    [HttpPost("/Mst_Product/SaveBOM"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBOM(PrdBom input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreatePrdBomAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm thành phần BOM '{res.Data!.mp_ProductCodeUser ?? res.Data.ProductCode}' vào '{res.Data.ProductCodeParent}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(GetBOM), new { productCodeParent = input.ProductCodeParent });
    }

    [HttpPost("/Mst_Product/DeleteBOM/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBOM(int id, string? productCodeParent)
    {
        var res = await biz.DeletePrdBomAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa thành phần BOM." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(GetBOM), new { productCodeParent });
    }
}

// ── 4/12: Reports/BindDataRptInv_InventoryBalance.cshtml ──
public class RptInvBalanceRowVm
{
    public string ProductCode { get; set; } = "";
    public string ProductCodeUser { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string UnitCode { get; set; } = "CAI";
    public string FlagSerial { get; set; } = "0";
    public string FlagLot { get; set; } = "0";
    public decimal ValConvert { get; set; } = 1;
    public string ListInvCode { get; set; } = "";
    public decimal QtyTotalOK { get; set; }
    public decimal QtyAvailOK { get; set; }
    public decimal QtyBlockOK { get; set; }
}

public partial class ReportsController(AppDbContext db) : Controller
{
    [HttpGet("/Reports")]
    [HttpGet("/Reports/BindDataRptInv_InventoryBalance")]
    public async Task<IActionResult> BindDataRptInv_InventoryBalance(
        string? productCode, string? invCode, string? reportdateutc, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InvInventoryBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.ProductCode == pc || x.mp_ProductCodeBase == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var ic = invCode.Trim();
            q = q.Where(x => x.InvCode == ic);
        }

        var balances = await q.ToListAsync();
        var products = await db.Products.AsNoTracking().ToListAsync();
        var allRows = balances
            .GroupBy(b => b.ProductCode)
            .Select(g =>
            {
                var first = g.First();
                var prd = products.FirstOrDefault(p => p.ProductCode == first.ProductCode || p.Code == first.ProductCode);
                var valConv = first.mp_ValConvert > 0 ? first.mp_ValConvert : (prd?.ValConvert > 0 ? prd.ValConvert : 1m);
                return new RptInvBalanceRowVm
                {
                    ProductCode = first.ProductCode,
                    ProductCodeUser = first.mp_ProductCodeUser ?? prd?.ProductCodeUser ?? prd?.Code ?? first.ProductCode,
                    ProductName = first.mp_ProductName ?? prd?.ProductName ?? prd?.Name ?? "",
                    UnitCode = first.mp_UnitCode ?? prd?.UnitCode ?? "CAI",
                    FlagSerial = first.mp_FlagSerial ?? prd?.FlagSerial ?? "0",
                    FlagLot = first.mp_FlagLot ?? prd?.FlagLot ?? "0",
                    ValConvert = valConv,
                    ListInvCode = string.Join(",", g.Select(x => x.InvCode).Distinct()),
                    QtyTotalOK = g.Sum(x => x.QtyTotalOK),
                    QtyAvailOK = g.Sum(x => x.QtyAvailOK),
                    QtyBlockOK = g.Sum(x => x.QtyBlockOK)
                };
            })
            .OrderBy(x => x.ProductCodeUser)
            .ToList();

        var itemCount = allRows.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = allRows.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvCode = invCode ?? "";
        ViewBag.ReportDateUTC = string.IsNullOrWhiteSpace(reportdateutc) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : reportdateutc.Trim();
        ViewBag.FlagShowPopup = ViewBag.ReportDateUTC == DateTime.UtcNow.ToString("yyyy-MM-dd") ? "1" : "";
        ViewBag.Products = products;
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(i => i.InvCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataRptInv_InventoryBalance", paged);
    }
}

// ── 6/12: Event_Event/Event_Event_Info.cshtml ──
public partial class Event_EventController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Event_Event")]
    [HttpGet("/Event_Event/Index")]
    [HttpGet("/Event_Event/Event_Event_Info")]
    public async Task<IActionResult> Event_Event_Info(string? eventNo, string? cteCode, string? viewtype)
    {
        var ctes = await db.MstCTEs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CTECode).ToListAsync();
        var glns = await db.MstGlns.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.GLNCode).ToListAsync();
        var events = await db.EventEvents.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();

        EventEvent model;
        List<EventEventSpec> specs;
        if (!string.IsNullOrWhiteSpace(eventNo))
        {
            var en = eventNo.Trim();
            model = events.FirstOrDefault(x => x.EventNo == en) ?? new EventEvent { EventStatus = "1", UIStyleCode = "0" };
            specs = await db.EventEventSpecs.AsNoTracking().Where(x => x.EventNo == model.EventNo).OrderBy(x => x.Id).ToListAsync();
        }
        else if (string.Equals(viewtype, "create", StringComparison.OrdinalIgnoreCase))
        {
            var selCte = !string.IsNullOrWhiteSpace(cteCode) ? cteCode.Trim() : (ctes.FirstOrDefault()?.CTECode ?? "");
            model = new EventEvent { CTECode = selCte, EventStatus = "1", UIStyleCode = "0" };
            specs = [];
        }
        else
        {
            model = events.FirstOrDefault() ?? new EventEvent { CTECode = ctes.FirstOrDefault()?.CTECode ?? "", EventStatus = "1", UIStyleCode = "0" };
            specs = string.IsNullOrWhiteSpace(model.EventNo)
                ? []
                : await db.EventEventSpecs.AsNoTracking().Where(x => x.EventNo == model.EventNo).OrderBy(x => x.Id).ToListAsync();
        }

        var activeCte = !string.IsNullOrWhiteSpace(cteCode) ? cteCode.Trim() : model.CTECode;
        var cteKdes = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == activeCte).OrderBy(x => x.Id).ToListAsync();
        if (cteKdes.Count == 0)
        {
            var allKdes = await db.MstKDEs.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.KDECode).Take(6).ToListAsync();
            cteKdes = allKdes.Select((k, idx) => new CteKde
            {
                CTECode = activeCte, KDECode = k.KDECode, KDEDesc = k.KDEDesc,
                mkde_DataType = k.DataType, mkde_RefNoList = k.RefNoList, mkde_FlagList = k.FlagList,
                FlagKey = idx == 0 ? "1" : "0", FlagOSOrgView = "1"
            }).ToList();
        }

        ViewBag.ViewType = string.IsNullOrWhiteSpace(viewtype) ? (string.IsNullOrWhiteSpace(model.EventNo) ? "create" : "update") : viewtype;
        ViewBag.ListMst_CTE = ctes;
        ViewBag.ListMst_GLN = glns;
        ViewBag.ListCTE_KDE = cteKdes;
        ViewBag.Specs = specs;
        ViewBag.Events = events;
        return View("Event_Event_Info", model);
    }

    [HttpPost("/Event_Event/SaveEvent"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvent(
        string? eventNo, string cteCode, string? glnOrgCode, string? uiStyleCode, string? remark,
        string[]? kdeCode, string[]? kdeValue)
    {
        var eventStatus = Request.Form["EventStatus"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var specs = new List<EventSpecLineReq>();
        if (kdeCode != null)
        {
            for (var i = 0; i < kdeCode.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(kdeCode[i])) continue;
                specs.Add(new EventSpecLineReq
                {
                    KDECode = kdeCode[i].Trim(),
                    KDEValue = kdeValue != null && i < kdeValue.Length ? kdeValue[i] : ""
                });
            }
        }
        var normEventNo = (eventNo ?? "").Trim();
        var existing = !string.IsNullOrWhiteSpace(normEventNo)
            ? await db.EventEvents.AsNoTracking().FirstOrDefaultAsync(x => x.EventNo == normEventNo)
            : null;
        BizResult<EventEventFullResult> res;
        if (existing != null)
        {
            res = await biz.UpdateEventAsync(existing.Id, new EventUpdatePatch
            {
                GLNOrgCode = glnOrgCode ?? "",
                UIStyleCode = uiStyleCode,
                EventStatus = eventStatus,
                Remark = remark,
                Specs = specs
            }, "web");
        }
        else
        {
            res = await biz.SaveEventAsync(new EventSaveRequest
            {
                EventNo = eventNo,
                CTECode = cteCode ?? "",
                GLNOrgCode = glnOrgCode,
                UIStyleCode = uiStyleCode,
                EventStatus = eventStatus,
                Remark = remark,
                Specs = specs
            }, "web");
        }
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu sự kiện '{res.Data!.Master.EventNo}' ({res.Data.Specs.Count} chỉ tiêu KDE)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Event_Event_Info), new { eventNo = res.Ok ? res.Data!.Master.EventNo : eventNo, cteCode });
    }

    [HttpPost("/Event_Event/DeleteEvent/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var res = await biz.DeleteEventAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa sự kiện truy xuất." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Event_Event_Info));
    }
}

// ── 7/12: TrademarkProtection/FindtempType.cshtml ──
public partial class TrademarkProtectionController
{
    [HttpGet("/TrademarkProtection/FindtempType")]
    public async Task<IActionResult> FindtempType(string? temtype, string? q, int page = 0, int recordcount = 12)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 12;

        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(temtype))
        {
            var tt = temtype.Trim();
            query = query.Where(x => x.TempType == tt);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempDesc != null && EF.Functions.Like(x.PrintTempDesc, pat))
                                  || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.TempType = temtype ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.TempTypes = await db.PrintTemps.AsNoTracking()
            .Where(x => x.TempType != null && x.TempType != "")
            .Select(x => x.TempType!).Distinct().OrderBy(x => x).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("FindtempType", items);
    }
}

// ── 5/12, 9/12, 10/12, 11/12, 12/12: ModalCommonController ──
public class ModalComboRowVm
{
    public int BomId { get; set; }
    public string ProductCode { get; set; } = "";
    public string ProductCodeUser { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string UnitCode { get; set; } = "";
    public decimal QtyInit { get; set; }
    public decimal QtyInCombo { get; set; }
    public decimal QtyTotalOKMax { get; set; }
    public string InvCodeMax { get; set; } = "";
    public decimal UPSell { get; set; }
    public List<InvInventoryBalance> Locations { get; set; } = [];
}

public partial class ModalCommonController
{
    [HttpGet("/ModalCommon/Combo")]
    public async Task<IActionResult> Combo(string? productCode, decimal qtyCombo = 1)
    {
        if (qtyCombo <= 0) qtyCombo = 1;
        var combos = await db.Products.AsNoTracking().Where(p => p.ProductType == "COMBO").OrderBy(p => p.Code).ToListAsync();
        var selectedCode = string.IsNullOrWhiteSpace(productCode)
            ? (combos.FirstOrDefault()?.ProductCode ?? "PRD.COMBO.01")
            : productCode.Trim();
        var selectedPrd = combos.FirstOrDefault(p => p.ProductCode == selectedCode || p.Code == selectedCode);

        var boms = await db.PrdBoms.AsNoTracking()
            .Where(b => b.ProductCodeParent == selectedCode && b.FlagActive == "1")
            .OrderBy(b => b.Id)
            .ToListAsync();
        var balances = await db.InvInventoryBalances.AsNoTracking().ToListAsync();

        var rows = boms.Select(b =>
        {
            var locs = balances.Where(x => x.ProductCode == b.ProductCode).OrderByDescending(x => x.QtyTotalOK).ToList();
            var top = locs.FirstOrDefault();
            return new ModalComboRowVm
            {
                BomId = b.Id,
                ProductCode = b.ProductCode,
                ProductCodeUser = b.mp_ProductCodeUser ?? b.ProductCode,
                ProductName = b.mp_ProductName ?? b.ProductCode,
                UnitCode = b.mp_UnitCode ?? "CAI",
                QtyInit = b.Qty,
                QtyInCombo = b.Qty * qtyCombo,
                QtyTotalOKMax = top?.QtyTotalOK ?? 0m,
                InvCodeMax = top?.InvCode ?? "",
                UPSell = b.mp_UPSell,
                Locations = locs
            };
        }).ToList();

        ViewBag.Combos = combos;
        ViewBag.ProductCode = selectedCode;
        ViewBag.ProductCodeUser = selectedPrd?.ProductCodeUser ?? selectedPrd?.Code ?? selectedCode;
        ViewBag.ProductName = selectedPrd?.ProductName ?? selectedPrd?.Name ?? "";
        ViewBag.QtyCombo = qtyCombo;
        return View("Combo", rows);
    }

    [HttpGet("/ModalCommon/GetCustomerSearch")]
    public async Task<IActionResult> GetCustomerSearch(string? customerkey, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.Customers.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(customerkey))
        {
            var pat = $"%{customerkey.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerCode, pat) || EF.Functions.Like(x.CustomerName, pat));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.CustomerCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.CustomerKey = customerkey ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("GetCustomerSearch", items);
    }

    [HttpGet("/ModalCommon/GetInvOutSearch")]
    public async Task<IActionResult> GetInvOutSearch(string? invoutSearch, string? selectid, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1" && x.FlagIn_Out == "1");
        if (!string.IsNullOrWhiteSpace(invoutSearch))
        {
            var kw = invoutSearch.Trim();
            var pat = $"%{kw}%";
            q = q.Where(x => x.InvCode == kw || EF.Functions.Like(x.InvName, pat));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.InvCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.InvOutSearch = invoutSearch ?? "";
        ViewBag.SelectId = selectid ?? "InvCodeOut";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("GetInvOutSearch", items);
    }

    [HttpGet("/ModalCommon/GetInvOutTypeSearch")]
    public async Task<IActionResult> GetInvOutTypeSearch(string? keyword, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.MstInvOutTypes.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            var pat = $"%{kw}%";
            q = q.Where(x => x.InvOutType == kw || EF.Functions.Like(x.InvOutTypeName, pat));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.InvOutType).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Keyword = keyword ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("GetInvOutTypeSearch", items);
    }

    [HttpPost("/ModalCommon/CreateInvOutType"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvOutType(MstInvOutType input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        input.FlagStatistic = Request.Form["FlagStatistic"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateInvOutTypeAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm loại xuất kho '{res.Data!.InvOutType}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(GetInvOutTypeSearch));
    }

    [HttpPost("/ModalCommon/DeleteInvOutType/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInvOutType(int id)
    {
        var res = await biz.DeleteInvOutTypeAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa loại xuất kho." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(GetInvOutTypeSearch));
    }

    [HttpGet("/ModalCommon/GetProductSearch")]
    public async Task<IActionResult> GetProductSearch(string? productkey, string? productcodeuser, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.Products.AsNoTracking()
            .Where(x => x.FlagActive == "1" && x.FlagSell == "1" && (x.ProductType == "PRODUCT" || x.ProductType == "COMBO"));
        if (!string.IsNullOrWhiteSpace(productcodeuser))
        {
            var pcu = productcodeuser.Trim();
            q = q.Where(x => x.ProductCodeUser == pcu);
        }
        if (!string.IsNullOrWhiteSpace(productkey))
        {
            var pat = $"%{productkey.Trim()}%";
            q = q.Where(x => (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat))
                          || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat))
                          || EF.Functions.Like(x.Code, pat)
                          || EF.Functions.Like(x.Name, pat));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.Code).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.ProductKey = productkey ?? "";
        ViewBag.ProductCodeUser = productcodeuser ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("GetProductSearch", items);
    }
}
