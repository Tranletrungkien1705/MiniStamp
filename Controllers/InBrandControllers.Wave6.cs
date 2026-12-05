using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 6 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: Map_UserInNotifyType/BindDataMap_UserInNotifyType.cshtml ──
public class Map_UserInNotifyTypeController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? email, int page = 0, int recordcount = 20)
        => BindDataMap_UserInNotifyType(email, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMap_UserInNotifyType(string? email, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var uq = db.MstManageNotifies.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(email))
        {
            var pat = $"%{email.Trim()}%";
            uq = uq.Where(x => EF.Functions.Like(x.UserCode, pat) || EF.Functions.Like(x.UserName, pat));
        }

        var itemCount = await uq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var users = await uq.OrderBy(x => x.UserCode).Skip(page * recordcount).Take(recordcount).ToListAsync();
        var notifyTypes = await db.MstNotifyTypes.AsNoTracking().OrderBy(x => x.NotifyType).ToListAsync();
        var mappings = await db.MapUserInNotifyTypes.AsNoTracking().ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.Email = email ?? "";
        ViewBag.NotifyTypes = notifyTypes;
        ViewBag.Mappings = mappings;
        return View("BindDataMap_UserInNotifyType", users);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMatrix(IFormCollection form)
    {
        var users = form["rowUserCodes"].ToArray();
        var types = form["colNotifyTypes"].ToArray();
        var pairs = new List<MapUserNotifyPair>();
        foreach (var u in users)
        {
            if (string.IsNullOrWhiteSpace(u)) continue;
            foreach (var t in types)
            {
                if (string.IsNullOrWhiteSpace(t)) continue;
                var key = $"chk_{u}__{t}";
                var on = form[key].Any(v => v is "1" or "true" or "on");
                pairs.Add(new MapUserNotifyPair(u, t, on ? "1" : "0"));
            }
        }
        var res = await biz.SaveUserNotifyMatrixAsync(pairs, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu {res.Data} ô phân quyền thông báo!"
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataMap_UserInNotifyType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNotifyType(MstNotifyType input)
    {
        input.DefaultActive = Request.Form["DefaultActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateNotifyTypeAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm loại thông báo {res.Data!.NotifyType}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataMap_UserInNotifyType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateManageNotify(MstManageNotify input)
    {
        var res = await biz.CreateManageNotifyAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm người dùng nhận thông báo {res.Data!.UserCode}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataMap_UserInNotifyType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNotifyType(int id)
    {
        var res = await biz.DeleteNotifyTypeAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa loại thông báo." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataMap_UserInNotifyType));
    }
}

// ── 2/12: InvF_FrmOut_GetViewWebsite/BindDataInvF_FrmOut_GetViewWebsite.cshtml ──
public class InvF_FrmOut_GetViewWebsiteController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? iffod_foutstatusdtl, string? productcodebase, string? periodtimetype, int page = 0, int recordcount = 20)
        => BindDataInvF_FrmOut_GetViewWebsite(q, iffod_foutstatusdtl, productcodebase, periodtimetype, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataInvF_FrmOut_GetViewWebsite(string? q, string? iffod_foutstatusdtl, string? productcodebase, string? periodtimetype, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFFrmOutGetViewWebsites.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_FONo, pat)
                                  || (x.IF_InvOutNoUser != null && EF.Functions.Like(x.IF_InvOutNoUser, pat))
                                  || (x.mc_CustomerName != null && EF.Functions.Like(x.mc_CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(iffod_foutstatusdtl))
            query = query.Where(x => x.iffod_FOutStatusDtl == iffod_foutstatusdtl.Trim());
        if (!string.IsNullOrWhiteSpace(productcodebase))
            query = query.Where(x => x.mp_ProductCodeBase == productcodebase.Trim());
        if (!string.IsNullOrWhiteSpace(periodtimetype))
        {
            var hours = periodtimetype.Trim().ToLowerInvariant() switch { "24h" => 24, "48h" => 48, "72h" => 72, _ => 0 };
            if (hours > 0)
            {
                var cutoff = DateTime.UtcNow.AddHours(-hours).ToString("yyyy-MM-dd HH:mm:ss");
                query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, cutoff) >= 0);
            }
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.Q = q ?? "";
        ViewBag.StatusDtl = iffod_foutstatusdtl ?? "";
        ViewBag.ProductCodeBase = productcodebase ?? "";
        ViewBag.PeriodTimeType = periodtimetype ?? "";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        return View("BindDataInvF_FrmOut_GetViewWebsite", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvFFrmOutGetViewWebsite input)
    {
        input.FlagExist = Request.Form["FlagExist"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateFrmOutWebsiteAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo phiếu xuất website {res.Data!.IF_FONo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataInvF_FrmOut_GetViewWebsite));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var res = await biz.ApproveFrmOutWebsiteAsync(id, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã duyệt phiếu xuất website {res.Data!.IF_FONo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataInvF_FrmOut_GetViewWebsite));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteFrmOutWebsiteAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa phiếu xuất website." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataInvF_FrmOut_GetViewWebsite));
    }
}

// ── 3/12 & 4/12: InvF_InvOut/BindDataInvF_InvOut.cshtml + InvF_InvOut_Info.cshtml ──
public partial class InvF_InvOutController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? ifinvoutno, string? formnouser, string? customercodesys, string? createdtimefrom, string? createdtimeto, int page = 0, int recordcount = 20)
        => BindDataInvF_InvOut(ifinvoutno, formnouser, customercodesys, createdtimefrom, createdtimeto, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataInvF_InvOut(string? ifinvoutno, string? formnouser, string? customercodesys, string? createdtimefrom, string? createdtimeto, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInvOuts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifinvoutno))
            query = query.Where(x => EF.Functions.Like(x.IF_InvOutNo, $"%{ifinvoutno.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(formnouser))
            query = query.Where(x => EF.Functions.Like(x.FormNoUser, $"%{formnouser.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(customercodesys))
            query = query.Where(x => x.CustomerCodeSys == customercodesys.Trim());
        if (!string.IsNullOrWhiteSpace(createdtimefrom))
        {
            var from = createdtimefrom.Trim() + " 00:00:00";
            query = query.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, from) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createdtimeto))
        {
            var to = createdtimeto.Trim() + " 23:59:59";
            query = query.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, to) <= 0);
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.IF_InvOutNo = ifinvoutno ?? "";
        ViewBag.FormNoUser = formnouser ?? "";
        ViewBag.CustomerCodeSys = customercodesys ?? "";
        ViewBag.CreatedTimeFrom = createdtimefrom ?? "";
        ViewBag.CreatedTimeTo = createdtimeto ?? "";
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(x => x.CustomerCode).ToListAsync();
        return View("BindDataInvF_InvOut", items);
    }

    [HttpGet]
    public Task<IActionResult> Create() => InvF_InvOut_Info(null, "create");

    [HttpGet]
    public Task<IActionResult> Update(int id) => InvF_InvOut_Info(id, "update");

    [HttpGet]
    public Task<IActionResult> Detail(int id) => InvF_InvOut_Info(id, "detail");

    [HttpGet]
    public async Task<IActionResult> InvF_InvOut_Info(int? id, string viewType = "create")
    {
        var master = id.HasValue && id.Value > 0
            ? await db.InvFInvOuts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id.Value)
            : null;
        if (id.HasValue && id.Value > 0 && master == null)
        {
            TempData["Error"] = "Không tìm thấy phiếu xuất thị trường.";
            return RedirectToAction(nameof(BindDataInvF_InvOut));
        }

        master ??= new InvFInvOut { IF_InvOutNo = $"IO-{DateTime.UtcNow:yyyyMMddHHmmss}", InvOutType = "XUATBAN", TransportType = "XE_TAI" };
        var dtls = string.IsNullOrWhiteSpace(master.IF_InvOutNo)
            ? []
            : await db.InvFInvOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == master.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();

        ViewBag.ViewType = viewType;
        ViewBag.Details = dtls;
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InvCode).ToListAsync();
        ViewBag.Customers = await db.Customers.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.CustomerCode).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        return View("InvF_InvOut_Info", master);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInfo(int? id, InvFInvOut master, string[]? dtlProductCode, string[]? dtlProductName, string[]? dtlUnitCode, decimal[]? dtlQty, decimal[]? dtlValConvert, string[]? dtlFlagProduct)
    {
        var details = new List<InvFInvOutDtl>();
        if (dtlProductCode != null)
        {
            for (var i = 0; i < dtlProductCode.Length; i++)
            {
                var pc = dtlProductCode[i]?.Trim();
                if (string.IsNullOrWhiteSpace(pc)) continue;
                var qty = dtlQty != null && i < dtlQty.Length ? dtlQty[i] : 0m;
                var conv = dtlValConvert != null && i < dtlValConvert.Length && dtlValConvert[i] > 0 ? dtlValConvert[i] : 1m;
                details.Add(new InvFInvOutDtl
                {
                    ProductCode = pc,
                    ProductCodeUser = pc,
                    ProductName = dtlProductName != null && i < dtlProductName.Length ? dtlProductName[i] : pc,
                    UnitCode = dtlUnitCode != null && i < dtlUnitCode.Length ? dtlUnitCode[i] : "TAN",
                    ValConvert = conv,
                    Qty = qty,
                    QtyConvert = Math.Round(qty / conv, 2),
                    FlagProduct = dtlFlagProduct != null && i < dtlFlagProduct.Length ? dtlFlagProduct[i] : "1"
                });
            }
        }

        var res = await biz.SaveInvOutFullAsync(new InvFInvOutFullRequest { Id = id, Master = master, Details = details }, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(InvF_InvOut_Info), new { id, viewType = id > 0 ? "update" : "create" });
        }
        TempData["Success"] = $"Đã lưu lệnh xuất kho {res.Data!.Master.IF_InvOutNo} ({res.Data.Details.Count} dòng hàng).";
        return RedirectToAction(nameof(InvF_InvOut_Info), new { id = res.Data.Master.Id, viewType = "update" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteInvOutAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa lệnh xuất kho." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataInvF_InvOut));
    }
}

// ── 5/12: InvF_InventoryOutFG/Approve.cshtml ──
public class InvF_InventoryOutFGController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(int? id, string? q, string? status, int page = 0, int recordcount = 20)
        => Approve(id, q, status, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> Approve(int? id, string? q, string? status, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInventoryOutFGs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => EF.Functions.Like(x.IF_InvOutFGNo, $"%{q.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.IF_InvOutFGStatus == status.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var list = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        var current = id.HasValue && id.Value > 0
            ? await db.InvFInventoryOutFGs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id.Value)
            : list.FirstOrDefault();
        var dtls = current == null
            ? []
            : await db.InvFInventoryOutFGDtls.AsNoTracking().Where(d => d.IF_InvOutFGNo == current.IF_InvOutFGNo).OrderBy(d => d.Id).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.Q = q ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.Current = current;
        ViewBag.Details = dtls;
        return View("Approve", list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvFInventoryOutFG input, string? partCode, decimal qty = 10)
    {
        var dtls = string.IsNullOrWhiteSpace(partCode)
            ? null
            : new[] { new InvFInventoryOutFGDtl { PartCode = partCode.Trim(), PartName = partCode.Trim(), Qty = qty > 0 ? qty : 10 } };
        var res = await biz.CreateInventoryOutFGAsync(input, dtls, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo phiếu xuất kho TP {res.Data!.IF_InvOutFGNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Approve), new { id = res.Data?.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApprovePost(int id, int[]? dtlIds, string? remark)
    {
        var res = await biz.ApproveInventoryOutFGAsync(id, dtlIds, remark, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã duyệt phiếu xuất kho TP {res.Data!.IF_InvOutFGNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Approve), new { id });
    }
}

// ── 6/12: InvF_InventoryInFG/ImportExcel.cshtml ──
public partial class InvF_InventoryInFGController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? ifInvInFgNo, int page = 0, int recordcount = 20)
        => ImportExcel(ifInvInFgNo, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> ImportExcel(string? ifInvInFgNo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var masters = await db.InvFInventoryInFGs.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var selectedNo = !string.IsNullOrWhiteSpace(ifInvInFgNo)
            ? ifInvInFgNo.Trim()
            : (masters.FirstOrDefault()?.IF_InvInFGNo ?? "PNKTP-001");

        var query = db.InvFInventoryInFGDtls.AsNoTracking().Where(x => x.IF_InvInFGNo == selectedNo);
        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var dtls = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.SelectedNo = selectedNo;
        ViewBag.Masters = masters;
        return View("ImportExcel", dtls);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportExcelPost(string ifInvInFgNo, string? csvLines, string[]? partCode, string[]? partName, decimal[]? qty, string[]? productionDate)
    {
        var rows = new List<InvFInventoryInFGDtl>();
        if (!string.IsNullOrWhiteSpace(csvLines))
        {
            foreach (var line in csvLines.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var parts = line.Split([',', ';', '\t']);
                if (parts.Length < 2) continue;
                if (!decimal.TryParse(parts[1].Trim(), out var qVal)) qVal = 0;
                rows.Add(new InvFInventoryInFGDtl
                {
                    PartCode = parts[0].Trim(),
                    PartName = parts.Length >= 4 && !string.IsNullOrWhiteSpace(parts[3]) ? parts[3].Trim() : parts[0].Trim(),
                    Qty = qVal,
                    ProductionDate = parts.Length >= 3 ? parts[2].Trim() : null
                });
            }
        }
        if (partCode != null)
        {
            for (var i = 0; i < partCode.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(partCode[i])) continue;
                rows.Add(new InvFInventoryInFGDtl
                {
                    PartCode = partCode[i].Trim(),
                    PartName = partName != null && i < partName.Length ? partName[i] : partCode[i].Trim(),
                    Qty = qty != null && i < qty.Length ? qty[i] : 0,
                    ProductionDate = productionDate != null && i < productionDate.Length ? productionDate[i] : null
                });
            }
        }

        var res = await biz.ImportInventoryInFGDtlsAsync(ifInvInFgNo, rows, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã import {res.Data!.Count} dòng thành phẩm vào phiếu {ifInvInFgNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ImportExcel), new { ifInvInFgNo });
    }
}

// ── 7/12 & 8/12: InventoryInController (Info_InvF_InventoryIn + Load_Table_InvF_InventoryInInstSerial) ──
public partial class InventoryInController
{
    [HttpGet("/InventoryIn/Info_InvF_InventoryIn/{id?}")]
    [HttpGet("/InvF_InventoryIn/Info_InvF_InventoryIn/{id?}")]
    public async Task<IActionResult> Info_InvF_InventoryIn(int? id, string viewType = "update")
    {
        var isCreate = string.Equals(viewType, "create", StringComparison.OrdinalIgnoreCase);
        InvFInventoryIn? model;
        if (isCreate)
        {
            model = new InvFInventoryIn { IF_InvInNo = $"PNK-{DateTime.UtcNow:yyyyMMddHHmmss}", InvInType = "NHAP_TP" };
        }
        else
        {
            model = id.HasValue && id.Value > 0
                ? await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id.Value)
                : await db.InventoryIns.AsNoTracking().OrderByDescending(x => x.Id).FirstOrDefaultAsync();
            model ??= new InvFInventoryIn { IF_InvInNo = $"PNK-{DateTime.UtcNow:yyyyMMddHHmmss}", InvInType = "NHAP_TP" };
        }

        ViewBag.ViewType = viewType;
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(x => x.InvCode).ToListAsync();
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(x => x.CustomerCode).ToListAsync();
        ViewBag.Masters = await db.InventoryIns.AsNoTracking().OrderByDescending(x => x.Id).Take(30).ToListAsync();
        return View("Info_InvF_InventoryIn", model);
    }

    [HttpPost("/InventoryIn/SaveInfo_InvF_InventoryIn")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveInfo_InvF_InventoryIn(int? id, InvFInventoryIn input)
    {
        var enableRefNo = Request.Form["EnableRefNo"].Any(v => v is "1" or "true" or "on");
        if (!enableRefNo && string.IsNullOrWhiteSpace(input.IF_InvInNo_User))
            input.IF_InvInNo_User = null;

        if (id.HasValue && id.Value > 0)
        {
            var patch = new InventoryInPatch
            {
                IF_InvInNo_User = enableRefNo ? input.IF_InvInNo_User : "",
                InvInType = input.InvInType,
                InvCodeIn = input.InvCodeIn,
                CustomerCode = input.CustomerCode,
                AreaCode = input.AreaCode,
                InvInDTime = input.InvInDTime,
                RefNo = input.RefNo,
                UserDeliver = input.UserDeliver,
                Remark = input.Remark,
                FlagQR = Request.Form["FlagQR"].Any(v => v is "1" or "true" or "on") ? "1" : "0"
            };
            var upd = await biz.UpdateInventoryInAsync(id.Value, patch, "web");
            TempData[upd.Ok ? "Success" : "Error"] = upd.Ok
                ? $"Đã cập nhật thông tin phiếu nhập kho {upd.Data!.IF_InvInNo}."
                : $"{upd.Error} ({upd.ErrorCode})";
            return RedirectToAction(nameof(Info_InvF_InventoryIn), new { id = id.Value, viewType = "update" });
        }

        input.FlagQR = Request.Form["FlagQR"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var created = await biz.CreateInventoryInAsync(input, "web");
        TempData[created.Ok ? "Success" : "Error"] = created.Ok
            ? $"Đã tạo phiếu nhập kho {created.Data!.IF_InvInNo}."
            : $"{created.Error} ({created.ErrorCode})";
        return RedirectToAction(nameof(Info_InvF_InventoryIn), new { id = created.Data?.Id, viewType = "update" });
    }

    [HttpGet("/InventoryIn/Load_Table_InvF_InventoryInInstSerial")]
    [HttpGet("/InvF_InventoryIn/Load_Table_InvF_InventoryInInstSerial")]
    public async Task<IActionResult> Load_Table_InvF_InventoryInInstSerial(string? ifInvInNo, string? productCode, string? serialNo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InvFInventoryInInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo)) q = q.Where(x => x.IF_InvInNo == ifInvInNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCode)) q = q.Where(x => x.ProductCode == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(serialNo)) q = q.Where(x => EF.Functions.Like(x.SerialNo, $"%{serialNo.Trim()}%"));

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.IF_InvInNo = ifInvInNo ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.SerialNo = serialNo ?? "";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(x => x.InvCode).ToListAsync();
        return View("Load_Table_InvF_InventoryInInstSerial", items);
    }

    [HttpPost("/InventoryIn/AddInstSerial")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddInstSerial(InvFInventoryInInstSerial input)
    {
        var res = await biz.CreateInventoryInSerialAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm Serial {res.Data!.SerialNo} vào phiếu {res.Data.IF_InvInNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInInstSerial), new { ifInvInNo = input.IF_InvInNo });
    }

    [HttpPost("/InventoryIn/DeleteInstSerial/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInstSerial(int id)
    {
        var res = await biz.DeleteInventoryInSerialAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa Serial." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInInstSerial));
    }
}

// ── 9/12 & 10/12: Inv_InventoryVerifiedIDController (CheckAreaByProductID + BindDataCheckAreaByProductID) ──
public partial class Inv_InventoryVerifiedIDController
{
    [HttpGet("/Inv_InventoryVerifiedID/CheckAreaByProductID")]
    public async Task<IActionResult> CheckAreaByProductID(string? productID, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var pid = (productID ?? "").Trim();
        var check = await biz.CheckAreaByProductIDAsync(pid);
        var allGps = string.IsNullOrWhiteSpace(pid)
            ? await db.SearchGPSSearches.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync()
            : check.GpsHistory;

        var itemCount = allGps.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = allGps.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.ProductID = pid;
        ViewBag.CheckResult = check;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("CheckAreaByProductID", paged);
    }

    [HttpGet("/Inv_InventoryVerifiedID/BindDataCheckAreaByProductID")]
    public async Task<IActionResult> BindDataCheckAreaByProductID(string? productID, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var pid = (productID ?? "").Trim();
        var check = await biz.CheckAreaByProductIDAsync(pid);
        var allGps = string.IsNullOrWhiteSpace(pid)
            ? await db.SearchGPSSearches.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync()
            : check.GpsHistory;

        var itemCount = allGps.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = allGps.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.ProductID = pid;
        ViewBag.CheckResult = check;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataCheckAreaByProductID", paged);
    }

    [HttpPost("/Inv_InventoryVerifiedID/AddGpsSearch")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGpsSearch(SearchGPSSearch input)
    {
        var res = await biz.CreateGpsSearchAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận lượt truy xuất GPS cho tem {res.Data!.ProductID}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(CheckAreaByProductID), new { productID = input.ProductID });
    }
}

// ── 11/12: OrderTempController (BindData_Ord_OrderTemp) ──
public partial class OrderTempController
{
    [HttpGet("/OrderTemp/BindData_Ord_OrderTemp")]
    [HttpGet("/Ord_OrderTemp/BindData_Ord_OrderTemp")]
    [HttpGet("/Ord_OrderTemp/Index")]
    public async Task<IActionResult> BindData_Ord_OrderTemp(string? q, string? orderStatus, string? createDTimeUTCFrom, string? createDTimeUTCTo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.OrdOrderTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.OrderNo, pat)
                                  || EF.Functions.Like(x.OrderSRNoSys, pat)
                                  || (x.CustomerName != null && EF.Functions.Like(x.CustomerName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(orderStatus))
            query = query.Where(x => x.OrderStatus == orderStatus.Trim());
        if (!string.IsNullOrWhiteSpace(createDTimeUTCFrom))
        {
            var from = createDTimeUTCFrom.Trim() + " 00:00:00";
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, from) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createDTimeUTCTo))
        {
            var to = createDTimeUTCTo.Trim() + " 23:59:59";
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, to) <= 0);
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.Q = q ?? "";
        ViewBag.OrderStatus = orderStatus ?? "";
        ViewBag.CreateDTimeUTCFrom = createDTimeUTCFrom ?? "";
        ViewBag.CreateDTimeUTCTo = createDTimeUTCTo ?? "";
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(x => x.CustomerCode).ToListAsync();
        return View("BindData_Ord_OrderTemp", items);
    }

    [HttpPost("/OrderTemp/CreateOrderTemp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrderTemp(OrdOrderTemp input)
    {
        input.FlagInvoice = Request.Form["FlagInvoice"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        input.FlagContract = Request.Form["FlagContract"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        input.FlagLQ = Request.Form["FlagLQ"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateOrderTempAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo đơn đặt tem {res.Data!.OrderNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindData_Ord_OrderTemp));
    }

    [HttpPost("/OrderTemp/ApproveOrderTemp/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveOrderTemp(int id, string? remark)
    {
        var res = await biz.ApproveOrderTempAsync(id, remark, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã duyệt đơn đặt tem {res.Data!.OrderNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindData_Ord_OrderTemp));
    }

    [HttpPost("/OrderTemp/BatchDeleteOrderTemp")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BatchDeleteOrderTemp(int[]? selectedIds)
    {
        var res = await biz.BatchDeleteOrderTempAsync(selectedIds ?? []);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã xóa {res.Data} đơn hàng tạm."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindData_Ord_OrderTemp));
    }
}

// ── 12/12: CustomerController/AdditionalInformation.cshtml ──
public partial class CustomerController
{
    [HttpGet("/Customer/AdditionalInformation/{id?}")]
    [HttpGet("/Mst_Customer/AdditionalInformation/{id?}")]
    public async Task<IActionResult> AdditionalInformation(int? id)
    {
        var customers = await db.Customers.AsNoTracking().OrderBy(x => x.CustomerCode).ToListAsync();
        var model = id.HasValue && id.Value > 0
            ? customers.FirstOrDefault(x => x.Id == id.Value)
            : customers.FirstOrDefault();
        model ??= new MstCustomer();
        ViewBag.Customers = customers;
        return View("AdditionalInformation", model);
    }

    [HttpPost("/Customer/SaveAdditionalInformation/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAdditionalInformation(int id, CustomerPatch input)
    {
        var res = await biz.ValidateAndUpdateCustomerAsync(id, input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật thông tin bổ sung & hóa đơn cho khách hàng {res.Data!.CustomerName}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(AdditionalInformation), new { id });
    }
}
