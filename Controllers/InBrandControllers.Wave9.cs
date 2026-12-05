using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 9 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: EmailContent/DatHangThanhCong.cshtml ──
public class EmailContentController(AppDbContext db) : Controller
{
    [HttpGet("/EmailContent")]
    [HttpGet("/EmailContent/DatHangThanhCong")]
    public async Task<IActionResult> DatHangThanhCong(string? orderSRNoSys)
    {
        var orders = await db.OrdOrderTemps.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        OrdOrderTemp? order = null;
        if (!string.IsNullOrWhiteSpace(orderSRNoSys))
        {
            var code = orderSRNoSys.Trim();
            order = orders.FirstOrDefault(x => x.OrderSRNoSys == code);
        }
        order ??= orders.FirstOrDefault() ?? new OrdOrderTemp
        {
            OrderSRNoSys = "ORD-SYS-001",
            OrderNo = "DH-TEM-2026-001",
            CustomerName = "Quý khách hàng"
        };

        var details = await db.OrdOrderTempDtls.AsNoTracking()
            .Where(d => d.OrderSRNoSys == order.OrderSRNoSys)
            .OrderBy(d => d.Id)
            .ToListAsync();
        var cust = !string.IsNullOrWhiteSpace(order.CustomerCodeSys)
            ? await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerCodeSys == order.CustomerCodeSys)
            : null;
        var nnt = await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync();

        ViewBag.Orders = orders;
        ViewBag.Order = order;
        ViewBag.Customer = cust;
        ViewBag.MstNNT = nnt;
        return View("DatHangThanhCong", details);
    }
}

// ── 2/12: Import/ImportErrorData.cshtml ──
public partial class ImportController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Import")]
    [HttpGet("/Import/ImportErrorData")]
    public async Task<IActionResult> ImportErrorData(string? ifSuieNo, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.DvpInvStampUserImportErrs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifSuieNo))
        {
            var code = ifSuieNo.Trim();
            query = query.Where(x => x.IF_SUIENo == code);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_SUIENo, pat)
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        var selectedNo = !string.IsNullOrWhiteSpace(ifSuieNo) ? ifSuieNo.Trim() : items.FirstOrDefault()?.IF_SUIENo ?? "";
        var dtls = string.IsNullOrWhiteSpace(selectedNo)
            ? []
            : await db.DvpInvStampUserImportErrDtls.AsNoTracking().Where(d => d.IF_SUIENo == selectedNo).OrderBy(d => d.Id).ToListAsync();

        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        ViewBag.IfSuieNo = ifSuieNo ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.SelectedNo = selectedNo;
        ViewBag.Details = dtls;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("ImportErrorData", items);
    }

    [HttpPost("/Import/ImportErrorData"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportErrorDataPost(
        string? ifSuieNo, string? importDTime, int qty, string? remark, string? idNoUserRemarks, IFormFile? file)
    {
        var lines = new List<string>();
        if (file is { Length: > 0 })
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext is not (".csv" or ".txt"))
            {
                TempData["Error"] = "Định dạng file import hỗ trợ .csv / .txt (cột IDNo_UserRemark).";
                return RedirectToAction(nameof(ImportErrorData));
            }
            using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
            var isFirst = true;
            while (!reader.EndOfStream)
            {
                var raw = (await reader.ReadLineAsync() ?? "").Trim();
                if (string.IsNullOrWhiteSpace(raw)) continue;
                if (isFirst && raw.Contains("IDNo_UserRemark", StringComparison.OrdinalIgnoreCase))
                {
                    isFirst = false;
                    continue;
                }
                isFirst = false;
                lines.Add(raw.Split(',')[0].Trim('"', ' '));
            }
        }
        if (!string.IsNullOrWhiteSpace(idNoUserRemarks))
        {
            foreach (var l in idNoUserRemarks.Split(['\r', '\n', ';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                lines.Add(l);
        }

        var flagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.SaveStampUserImportErrAsync(new StampImportErrSaveRequest
        {
            IF_SUIENo = ifSuieNo,
            ImportDTime = importDTime,
            Qty = qty > 0 ? qty : lines.Count,
            FlagActive = flagActive,
            Remark = remark,
            IDNoUserRemarks = lines
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã nhập thành công đợt lỗi '{res.Data!.Master.IF_SUIENo}' ({res.Data.Details.Count} tem)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ImportErrorData), new { ifSuieNo = res.Ok ? res.Data!.Master.IF_SUIENo : ifSuieNo });
    }

    [HttpGet("/Import/ExportTemplateImportErrorData")]
    public IActionResult ExportTemplateImportErrorData()
    {
        var csv = "IDNo_UserRemark\r\nID-ERR-SAMPLE-001\r\nID-ERR-SAMPLE-002\r\n";
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray(),
            "text/csv; charset=utf-8", "Template_ImportErrorData.csv");
    }

    [HttpPost("/Import/DeleteImportErrorData/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImportErrorData(int id)
    {
        var res = await biz.DeleteStampUserImportErrAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa đợt import tem lỗi." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ImportErrorData));
    }
}

// ── 3/12, 4/12, 5/12: InvF_InventoryOutController (Info_InvF_InventoryOut, Lo, ExportCross) ──
public partial class InvF_InventoryOutController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/InvF_InventoryOut/Info_InvF_InventoryOut")]
    public async Task<IActionResult> Info_InvF_InventoryOut(string? ifInvOutNo)
    {
        var list = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        InvFInventoryOut? model = null;
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            model = list.FirstOrDefault(x => x.IF_InvOutNo == no);
        }
        model ??= list.FirstOrDefault() ?? new InvFInventoryOut();

        ViewBag.InventoryOuts = list;
        ViewBag.ListMst_InvOutType = await db.MstInvOutTypes.AsNoTracking().Where(x => x.FlagActive == "1").ToListAsync();
        ViewBag.ListMst_Inventory = await db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1").ToListAsync();
        return View("Info_InvF_InventoryOut", model);
    }

    [HttpGet("/InvF_InventoryOut/Lo")]
    public async Task<IActionResult> Lo(
        string? ifInvOutNo, string? productCode, string? productLotNo, string? viewonly, string? viewType,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var bq = db.InvInventoryBalanceLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            bq = bq.Where(x => x.ProductCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(productLotNo))
        {
            var pat = $"%{productLotNo.Trim()}%";
            bq = bq.Where(x => EF.Functions.Like(x.ProductLotNo, pat) || EF.Functions.Like(x.InvCode, pat));
        }

        var itemCount = await bq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var balanceLots = await bq.OrderBy(x => x.InvCode).ThenBy(x => x.ProductLotNo)
            .Skip(page * recordcount).Take(recordcount).ToListAsync();

        var oq = db.InvFInventoryOutInstLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            oq = oq.Where(x => x.IF_InvOutNo == no);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            oq = oq.Where(x => x.ProductCode == pc || x.ProductCodeRoot == pc);
        }
        var outLots = await oq.OrderByDescending(x => x.Id).ToListAsync();

        var invOut = !string.IsNullOrWhiteSpace(ifInvOutNo)
            ? await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == ifInvOutNo.Trim())
            : await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).FirstOrDefaultAsync();

        ViewBag.IfInvOutNo = ifInvOutNo ?? invOut?.IF_InvOutNo ?? "";
        ViewBag.IF_InvOutStatus = invOut?.IF_InvOutStatus ?? "PENDING";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.ProductLotNo = productLotNo ?? "";
        ViewBag.ViewOnly = viewonly ?? "0";
        ViewBag.ViewType = viewType ?? "";
        ViewBag.BalanceLots = balanceLots;
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.InventoryOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Lo", outLots);
    }

    [HttpPost("/InvF_InventoryOut/SaveLo"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveLo(
        string ifInvOutNo, string productCode, string invCodeOutActual, string productLotNo, decimal qty, decimal valConvert = 1)
    {
        var res = await biz.SaveInventoryOutInstLotsAsync(new InvOutInstLotSaveRequest
        {
            IF_InvOutNo = ifInvOutNo,
            ProductCode = productCode,
            ProductCodeRoot = productCode,
            ValConvert = valConvert > 0 ? valConvert : 1m,
            UpsertSingle = true,
            Lots = [new InvOutInstLotLineReq { InvCodeOutActual = invCodeOutActual, ProductLotNo = productLotNo, Qty = qty }]
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu lô '{productLotNo}' ({qty}) vào phiếu '{ifInvOutNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Lo), new { ifInvOutNo, productCode });
    }

    [HttpPost("/InvF_InventoryOut/DeleteLo/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLo(int id, string? ifInvOutNo, string? productCode)
    {
        var res = await biz.DeleteInventoryOutInstLotAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa dòng xuất lô." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Lo), new { ifInvOutNo, productCode });
    }

    [HttpGet("/InvF_InventoryOut/Load_Table_InvF_InventoryOutDtlExportCross")]
    public async Task<IActionResult> Load_Table_InvF_InventoryOutDtlExportCross(
        string? ifInvOutNo, string? productCode, string? q, string? viewType, int page = 0, int recordcount = 20)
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
            var pat = $"%{q.Trim()}%";
            cq = cq.Where(x => EF.Functions.Like(x.IF_InvOutNo, pat)
                             || EF.Functions.Like(x.ProductCodeRoot, pat)
                             || (x.mp_root_ProductName != null && EF.Functions.Like(x.mp_root_ProductName, pat)));
        }

        var itemCount = await cq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var covers = await cq.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var lq = db.InvFInventoryOutInstLots.AsNoTracking().AsQueryable();
        var sq = db.InvFInventoryOutInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            lq = lq.Where(x => x.IF_InvOutNo == no);
            sq = sq.Where(x => x.IF_InvOutNo == no);
        }
        var lots = await lq.OrderBy(x => x.Id).ToListAsync();
        var serials = await sq.OrderBy(x => x.Id).ToListAsync();

        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.ViewType = viewType ?? "";
        ViewBag.Lots = lots;
        ViewBag.Serials = serials;
        ViewBag.InventoryOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Load_Table_InvF_InventoryOutDtlExportCross", covers);
    }

    [HttpPost("/InvF_InventoryOut/SaveExportCross"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveExportCross(
        string ifInvOutNo, string productCodeRoot, string? invCodeOutActual, decimal qty, decimal upOut, decimal upOutDesc, string? remark)
    {
        var res = await biz.SaveExportCrossAsync(new InvOutExportCrossSaveRequest
        {
            IF_InvOutNo = ifInvOutNo,
            Covers = [new InvOutExportCrossCoverReq
            {
                ProductCodeRoot = productCodeRoot,
                InvCodeOutActual = invCodeOutActual,
                Qty = qty,
                UPOut = upOut,
                UPOutDesc = upOutDesc,
                Remark = remark
            }]
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu xuất chéo phiếu '{ifInvOutNo}' ({res.Data!.Covers.Count} dòng)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtlExportCross), new { ifInvOutNo });
    }
}

// ── 6/12: Inv_InventoryVerifiedID_ActivateByTBH/LoadAreaByCustomer.cshtml ──
public class Inv_InventoryVerifiedID_ActivateByTBHController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Inv_InventoryVerifiedID_ActivateByTBH/LoadAreaByCustomer")]
    public async Task<IActionResult> LoadAreaByCustomer(string? customercodesys, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var mq = db.MapCustomerAndAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customercodesys))
        {
            var cust = customercodesys.Trim();
            mq = mq.Where(x => x.CustomerCodeSys == cust);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            mq = mq.Where(x => EF.Functions.Like(x.CustomerCodeSys, pat)
                             || EF.Functions.Like(x.MarketAreaCode, pat)
                             || (x.mma_MarketAreaName != null && EF.Functions.Like(x.mma_MarketAreaName, pat)));
        }

        var itemCount = await mq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await mq.OrderBy(x => x.CustomerCodeSys).ThenBy(x => x.MarketAreaCode)
            .Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.CustomerCodeSys = customercodesys ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Customers = await db.Customers.AsNoTracking().Where(c => c.FlagActive == "1").OrderBy(c => c.CustomerCode).ToListAsync();
        ViewBag.Areas = await db.MstAreas.AsNoTracking().Where(a => a.FlagActive == "1").OrderBy(a => a.AreaCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadAreaByCustomer", items);
    }

    [HttpPost("/Inv_InventoryVerifiedID_ActivateByTBH/SaveMapping"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMapping(string customerCodeSys, string marketAreaCode, string? remark)
    {
        var flagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpsertMapCustomerAndAreaAsync(new MapCustomerAndArea
        {
            CustomerCodeSys = customerCodeSys,
            MarketAreaCode = marketAreaCode,
            FlagActive = flagActive,
            Remark = remark
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã gán vùng '{res.Data!.mma_MarketAreaName}' cho khách hàng '{res.Data.CustomerCodeSys}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadAreaByCustomer), new { customercodesys = customerCodeSys });
    }

    [HttpPost("/Inv_InventoryVerifiedID_ActivateByTBH/DeleteMapping/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMapping(int id, string? customercodesys)
    {
        var res = await biz.DeleteMapCustomerAndAreaAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa phân vùng khách hàng." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadAreaByCustomer), new { customercodesys });
    }
}

// ── 7/12: Mst_Product/LoadData.cshtml ──
public partial class Mst_ProductController
{
    [HttpGet("/Mst_Product/LoadData")]
    [HttpPost("/Mst_Product/LoadData")]
    public async Task<IActionResult> LoadData(string? prcode, string? q, string? idx, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var pq = db.Products.AsNoTracking().Where(p => p.ProductLevelSys != "L2PRD");
        if (!string.IsNullOrWhiteSpace(prcode))
        {
            var code = prcode.Trim();
            pq = pq.Where(p => p.ProductCode == code || p.ProductCodeBase == code || p.Code == code);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            pq = pq.Where(p => EF.Functions.Like(p.Code, pat)
                             || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                             || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat)));
        }

        var itemCount = await pq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var baseProducts = await pq.OrderBy(p => p.Code).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var baseCodes = baseProducts.Select(p => p.ProductCodeBase ?? p.ProductCode ?? p.Code).Distinct().ToList();
        var level2 = await db.Products.AsNoTracking()
            .Where(p => p.ProductLevelSys == "L2PRD" && p.ProductCodeBase != null && baseCodes.Contains(p.ProductCodeBase))
            .OrderBy(p => p.UnitCode)
            .ToListAsync();
        var attrs = await db.PrdAttributes.AsNoTracking().Where(a => a.FlagActive == "1").ToListAsync();

        ViewBag.Idx = idx ?? "0";
        ViewBag.PrCode = prcode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Level2Products = level2;
        ViewBag.Attributes = attrs;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadData", baseProducts);
    }
}

// ── 8/12: Mst_LoyaltyProgram/LoadDataMst_Product.cshtml ──
public partial class Mst_LoyaltyProgramController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Mst_LoyaltyProgram")]
    [HttpGet("/Mst_LoyaltyProgram/LoadDataMst_Product")]
    public async Task<IActionResult> LoadDataMst_Product(
        string? programNoSys, string? productcodePU, string? productgroupcodePU, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var pq = db.Products.AsNoTracking().Where(p => p.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(productcodePU))
        {
            var pat = $"%{productcodePU.Trim()}%";
            pq = pq.Where(p => EF.Functions.Like(p.Code, pat)
                             || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                             || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productgroupcodePU))
        {
            var grp = productgroupcodePU.Trim();
            pq = pq.Where(p => p.ProductGrpCode == grp);
        }

        var itemCount = await pq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var products = await pq.OrderBy(p => p.Code).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var programs = await db.MstLoyaltyPrograms.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var activeProg = !string.IsNullOrWhiteSpace(programNoSys)
            ? programs.FirstOrDefault(p => p.ProgramNoSys == programNoSys.Trim())
            : programs.FirstOrDefault();
        var progDtls = activeProg != null
            ? await db.MstLoyaltyProgramDtls.AsNoTracking().Where(d => d.ProgramNoSys == activeProg.ProgramNoSys).ToListAsync()
            : [];
        var groups = await db.Products.AsNoTracking()
            .Where(p => p.ProductGrpCode != null && p.ProductGrpCode != "")
            .Select(p => new { Code = p.ProductGrpCode!, Name = p.mpg_ProductGrpName ?? p.ProductGrpCode! })
            .Distinct().OrderBy(g => g.Code).ToListAsync();

        ViewBag.ProgramNoSys = activeProg?.ProgramNoSys ?? "";
        ViewBag.ProductCodePU = productcodePU ?? "";
        ViewBag.ProductGroupCodePU = productgroupcodePU ?? "";
        ViewBag.Programs = programs;
        ViewBag.ProgramDetails = progDtls;
        ViewBag.ProductGroups = groups.ToDictionary(g => g.Code, g => g.Name);
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadDataMst_Product", products);
    }

    [HttpPost("/Mst_LoyaltyProgram/SaveLoyaltyProgram"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveLoyaltyProgram(
        string? programNoSys, string programNo, string programName,
        string? effDateProgramStart, string? effDateProgramEnd,
        string[]? selectedProductCodes, decimal valPoint = 10)
    {
        var flagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var dtls = (selectedProductCodes ?? [])
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(c => new LoyaltyProgramDtlReq { ProductCode = c.Trim(), ValPoint = valPoint })
            .ToList();

        var res = await biz.SaveLoyaltyProgramAsync(new LoyaltyProgramSaveRequest
        {
            ProgramNoSys = programNoSys,
            ProgramNo = programNo,
            ProgramName = programName,
            EffDateProgramStart = effDateProgramStart,
            EffDateProgramEnd = effDateProgramEnd,
            FlagActive = flagActive,
            Details = dtls
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu chương trình '{res.Data!.Master.ProgramNo}' ({res.Data.Details.Count} sản phẩm)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadDataMst_Product), new { programNoSys = res.Ok ? res.Data!.Master.ProgramNoSys : programNoSys });
    }
}

// ── 9/12..12/12: LoadDataCustomerController (LoadMst_Area, LoadMst_Customer, LoadMst_CustomerGroup, LoadMst_CustomerSource) ──
public partial class LoadDataCustomerController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/LoadDataCustomer/LoadMst_Area")]
    public async Task<IActionResult> LoadMst_Area(string? areaCode, string? customerCodeSys, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var aq = db.MstAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            aq = aq.Where(x => EF.Functions.Like(x.AreaCode, pat) || EF.Functions.Like(x.AreaName, pat));
        }
        var all = await aq.OrderBy(x => x.AreaLevel).ThenBy(x => x.AreaCode).ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(all, x => x.AreaCode, x => x.AreaCodeParent, x => x.AreaName);

        var itemCount = tree.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = tree.Skip(page * recordcount).Take(recordcount).ToList();

        var selectedAreas = !string.IsNullOrWhiteSpace(customerCodeSys)
            ? await db.MstCustomerInAreas.AsNoTracking().Where(x => x.CustomerCodeSys == customerCodeSys.Trim()).Select(x => x.AreaCode).ToListAsync()
            : [];

        ViewBag.AreaCode = areaCode ?? "";
        ViewBag.CustomerCodeSys = customerCodeSys ?? "";
        ViewBag.SelectedAreaCodes = selectedAreas.ToHashSet(StringComparer.OrdinalIgnoreCase);
        ViewBag.AllAreas = all;
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_Area", paged);
    }

    [HttpPost("/LoadDataCustomer/AddArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddArea(MstArea input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateAreaAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo khu vực '{res.Data!.AreaName}' ({res.Data.AreaCode})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Area), new { areaCode = res.Ok ? res.Data!.AreaCode : input.AreaCode });
    }

    [HttpPost("/LoadDataCustomer/UpdateArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateArea(int id, MstAreaPatch patch)
    {
        patch.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpdateAreaAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật khu vực '{res.Data!.AreaName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Area));
    }

    [HttpPost("/LoadDataCustomer/DeleteArea/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteArea(int id)
    {
        var res = await biz.DeleteAreaAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa khu vực." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Area));
    }

    [HttpGet("/LoadDataCustomer/LoadMst_Customer")]
    public async Task<IActionResult> LoadMst_Customer(string? customerCodeSys, string? customerCode, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var cq = db.Customers.AsNoTracking().Where(c => c.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(customerCode))
        {
            var cc = customerCode.Trim();
            cq = cq.Where(c => c.CustomerCode == cc);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            cq = cq.Where(c => EF.Functions.Like(c.CustomerCode, pat)
                             || EF.Functions.Like(c.CustomerName, pat)
                             || (c.CustomerPhoneNo != null && EF.Functions.Like(c.CustomerPhoneNo, pat)));
        }

        var itemCount = await cq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await cq.OrderBy(c => c.CustomerCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.CustomerCodeSys = customerCodeSys ?? "";
        ViewBag.CustomerCode = customerCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_Customer", items);
    }

    [HttpGet("/LoadDataCustomer/LoadMst_CustomerGroup")]
    public async Task<IActionResult> LoadMst_CustomerGroup(string? customerGrpCode, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var gq = db.MstCustomerGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            gq = gq.Where(x => EF.Functions.Like(x.CustomerGrpCode, pat) || EF.Functions.Like(x.CustomerGrpName, pat));
        }
        var all = await gq.OrderBy(x => x.CustomerGrpLevel).ThenBy(x => x.CustomerGrpCode).ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(all, x => x.CustomerGrpCode, x => x.CustomerGrpCodeParent, x => x.CustomerGrpName);

        var itemCount = tree.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = tree.Skip(page * recordcount).Take(recordcount).ToList();

        var selectedCodes = (customerGrpCode ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        ViewBag.CustomerGrpCode = customerGrpCode ?? "";
        ViewBag.SelectedCodes = selectedCodes;
        ViewBag.AllGroups = all;
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_CustomerGroup", paged);
    }

    [HttpPost("/LoadDataCustomer/AddCustomerGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCustomerGroup(MstCustomerGroup input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateCustomerGroupAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo nhóm KH '{res.Data!.CustomerGrpName}' ({res.Data.CustomerGrpCode})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerGroup), new { customerGrpCode = res.Ok ? res.Data!.CustomerGrpCode : input.CustomerGrpCode });
    }

    [HttpPost("/LoadDataCustomer/UpdateCustomerGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCustomerGroup(int id, MstCustomerGroupPatch patch)
    {
        patch.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpdateCustomerGroupAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật nhóm KH '{res.Data!.CustomerGrpName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerGroup));
    }

    [HttpPost("/LoadDataCustomer/DeleteCustomerGroup/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomerGroup(int id)
    {
        var res = await biz.DeleteCustomerGroupAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa nhóm khách hàng." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerGroup));
    }

    [HttpGet("/LoadDataCustomer/LoadMst_CustomerSource")]
    public async Task<IActionResult> LoadMst_CustomerSource(string? customerSourceCode, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var sq = db.MstCustomerSources.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            sq = sq.Where(x => EF.Functions.Like(x.CustomerSourceCode, pat) || EF.Functions.Like(x.CustomerSourceName, pat));
        }
        var all = await sq.OrderBy(x => x.CustomerSourceLevel).ThenBy(x => x.CustomerSourceCode).ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(all, x => x.CustomerSourceCode, x => x.CustomerSourceCodeParent, x => x.CustomerSourceName);

        var itemCount = tree.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var paged = tree.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.CustomerSourceCode = customerSourceCode ?? "";
        ViewBag.AllSources = all;
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_CustomerSource", paged);
    }

    [HttpPost("/LoadDataCustomer/AddCustomerSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCustomerSource(MstCustomerSource input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateCustomerSourceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã tạo nguồn KH '{res.Data!.CustomerSourceName}' ({res.Data.CustomerSourceCode})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerSource), new { customerSourceCode = res.Ok ? res.Data!.CustomerSourceCode : input.CustomerSourceCode });
    }

    [HttpPost("/LoadDataCustomer/UpdateCustomerSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCustomerSource(int id, MstCustomerSourcePatch patch)
    {
        patch.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpdateCustomerSourceAsync(id, patch, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật nguồn KH '{res.Data!.CustomerSourceName}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerSource));
    }

    [HttpPost("/LoadDataCustomer/DeleteCustomerSource/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomerSource(int id)
    {
        var res = await biz.DeleteCustomerSourceAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa nguồn khách hàng." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_CustomerSource));
    }
}
