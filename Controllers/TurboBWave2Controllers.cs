using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 2 — MVC Controllers cho 12 màn hình 1:1
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Views/Mst_InventoryLevelType/BindDataMst_InventoryLevelType.cshtml ────
public class Mst_InventoryLevelTypeController(AppDbContext db, ITurboBWave2Service w2) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_InventoryLevelType(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_InventoryLevelType(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstInventoryLevelTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvLevelType, pat)
                                  || EF.Functions.Like(x.InvLevelTypeName, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.InvLevelType).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_InventoryLevelType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInventoryLevelType input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.CreateInventoryLevelTypeAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo cấp kho '{res.Data!.InvLevelType} — {res.Data.InvLevelTypeName}'.";
        return RedirectToAction(nameof(BindDataMst_InventoryLevelType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryLevelTypePatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.UpdateInventoryLevelTypeAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật cấp kho '{res.Data!.InvLevelType}'.";
        return RedirectToAction(nameof(BindDataMst_InventoryLevelType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await w2.DeleteInventoryLevelTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa cấp kho thành công.";
        return RedirectToAction(nameof(BindDataMst_InventoryLevelType));
    }
}

// ── 2. Views/Mst_InventoryType/BindDataMst_InventoryType.cshtml ──────────────
public class Mst_InventoryTypeController(AppDbContext db, ITurboBWave2Service w2) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, int page = 0, int recordcount = 20)
        => BindDataMst_InventoryType(q, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_InventoryType(string? q, int page = 0, int recordcount = 20)
    {
        var query = db.MstInventoryTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvType, pat)
                                  || EF.Functions.Like(x.InvTypeName, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.InvType).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        return View("BindDataMst_InventoryType", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInventoryType input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.CreateInventoryTypeAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo loại kho '{res.Data!.InvType} — {res.Data.InvTypeName}'.";
        return RedirectToAction(nameof(BindDataMst_InventoryType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryTypePatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.UpdateInventoryTypeAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật loại kho '{res.Data!.InvType}'.";
        return RedirectToAction(nameof(BindDataMst_InventoryType));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await w2.DeleteInventoryTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa loại kho thành công.";
        return RedirectToAction(nameof(BindDataMst_InventoryType));
    }
}

// ── 3. Views/Mst_Unit/Mst_Unit_Info.cshtml ───────────────────────────────────
public class Mst_UnitController(AppDbContext db, ITurboBWave2Service w2) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? unitname, string? flagactive, int page = 0, int recordcount = 20)
        => Mst_Unit_Info(unitname, flagactive, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> Mst_Unit_Info(string? unitname, string? flagactive, int page = 0, int recordcount = 20)
    {
        var query = db.MstUnits.AsQueryable();
        if (!string.IsNullOrWhiteSpace(unitname))
        {
            var pat = $"%{unitname.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.UnitName, pat)
                                  || EF.Functions.Like(x.UnitCode, pat)
                                  || (x.UnitCodeUser != null && EF.Functions.Like(x.UnitCodeUser, pat)));
        }
        if (flagactive is "0" or "1")
        {
            var fa = flagactive;
            query = query.Where(x => x.FlagActive == fa);
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderBy(x => x.UnitCode).Skip(p * rc).Take(rc).ToListAsync();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.UnitName = unitname ?? "";
        ViewBag.FlagActive = flagactive ?? "";
        return View("Mst_Unit_Info", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstUnit input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.CreateUnitAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Tạo đơn vị '{res.Data!.UnitCodeUser} — {res.Data.UnitName}' thành công.";
        return RedirectToAction(nameof(Mst_Unit_Info));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstUnitPatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.UpdateUnitAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Cập nhật đơn vị '{res.Data!.UnitCodeUser}' thành công.";
        return RedirectToAction(nameof(Mst_Unit_Info));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await w2.DeleteUnitAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa đơn vị thành công.";
        return RedirectToAction(nameof(Mst_Unit_Info));
    }
}

// ── 4. Views/Mst_LoyaltyProgram/Mst_LoyaltyProgramInfo.cshtml ────────────────
public partial class Mst_LoyaltyProgramController
{
    [HttpGet]
    public Task<IActionResult> Index(string? programno, int? selectedId, int page = 0, int recordcount = 20)
        => Mst_LoyaltyProgramInfo(programno, selectedId, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> Mst_LoyaltyProgramInfo(string? programno, int? selectedId, int page = 0, int recordcount = 20)
    {
        var query = db.MstLoyaltyPrograms.AsQueryable();
        if (!string.IsNullOrWhiteSpace(programno))
        {
            var pat = $"%{programno.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProgramNo, pat)
                                  || EF.Functions.Like(x.ProgramName, pat)
                                  || EF.Functions.Like(x.ProgramNoSys, pat));
        }
        var total = await query.CountAsync();
        var (p, rc, ic, pc) = TurboBPagination.Compute(total, page, recordcount);
        var items = await query.OrderByDescending(x => x.Id).Skip(p * rc).Take(rc).ToListAsync();

        var selected = selectedId.HasValue
            ? items.FirstOrDefault(x => x.Id == selectedId.Value) ?? await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == selectedId.Value)
            : items.FirstOrDefault();

        var details = selected != null
            ? await db.MstLoyaltyProgramDtls.Where(d => d.ProgramNoSys == selected.ProgramNoSys).OrderBy(d => d.Id).ToListAsync()
            : new List<MstLoyaltyProgramDtl>();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.ProgramNo = programno ?? "";
        ViewBag.Selected = selected;
        ViewBag.Details = details;
        ViewBag.Products = await db.Products.Where(x => x.FlagActive == "1").OrderBy(x => x.Code).ToListAsync();
        return View("Mst_LoyaltyProgramInfo", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromServices] ITurboBWave2Service w2, MstLoyaltyProgram input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.CreateLoyaltyProgramAsync(input, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo chương trình tích điểm '{res.Data.Program.ProgramNo}'.";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo), new { selectedId = res.Ok ? res.Data.Program.Id : (int?)null });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromServices] ITurboBWave2Service w2, int id, LoyaltyProgramPatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w2.UpdateLoyaltyProgramAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật chương trình '{res.Data.Program.ProgramNo}'.";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo), new { selectedId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromServices] ITurboBWave2Service w2, int id)
    {
        var res = await w2.DeleteLoyaltyProgramAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa chương trình tích điểm thành công.";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDetail([FromServices] ITurboBWave2Service w2, int programId, MstLoyaltyProgramDtl input)
    {
        var res = await w2.AddLoyaltyProgramDetailAsync(programId, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm sản phẩm '{res.Data!.ProductCode}' ({res.Data.ValPoint} điểm).";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo), new { selectedId = programId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDetail([FromServices] ITurboBWave2Service w2, int dtlId, int programId)
    {
        var res = await w2.DeleteLoyaltyProgramDetailAsync(dtlId);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa sản phẩm khỏi chương trình.";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo), new { selectedId = programId });
    }
}

// ── 5..12. ReportsController (partial mở rộng 8 báo cáo Wave 2) ───────────────
public partial class ReportsController
{
    private ITurboBWave2Service W2 => HttpContext.RequestServices.GetRequiredService<ITurboBWave2Service>();

    // 5. BindDataRpt_ProductionAndBroken_YEAR
    [HttpGet]
    public Task<IActionResult> Rpt_ProductionAndBroken_YEAR(string? yearfrom, string? yearto, string? workshopcode)
        => BindDataRpt_ProductionAndBroken_YEAR(yearfrom, yearto, workshopcode);

    [HttpGet]
    public async Task<IActionResult> BindDataRpt_ProductionAndBroken_YEAR(string? yearfrom, string? yearto, string? workshopcode)
    {
        var model = await W2.GetProductionAndBrokenYearAsync(yearfrom, yearto, workshopcode);
        ViewBag.WorkShopCode = workshopcode ?? "";
        ViewBag.YearFrom = yearfrom ?? "";
        ViewBag.YearTo = yearto ?? "";
        ViewBag.WorkShops = await db.RptProductionAndBrokens
            .Where(x => x.WorkShopCode != null && x.WorkShopCode != "")
            .Select(x => x.WorkShopCode!).Distinct().OrderBy(x => x).ToListAsync();
        return View("BindDataRpt_ProductionAndBroken_YEAR", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProductionAndBrokenYear([FromServices] ITurboBService tb, RptProductionAndBroken input)
    {
        input.RptType = "YEAR";
        input.ShiftCode = "ShiftAll";
        var res = await tb.CreateProductionAndBrokenAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận sản lượng năm {res.Data!.ReportDate}.";
        return RedirectToAction(nameof(BindDataRpt_ProductionAndBroken_YEAR));
    }

    // 6. Rpt_Inv_VerifiedIDInOut_ByPeriod
    [HttpGet]
    public async Task<IActionResult> Rpt_Inv_VerifiedIDInOut_ByPeriod(
        string? createddatefrom, string? createddateto, string? factory, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetVerifiedIDInOutAsync(createddatefrom, createddateto, factory);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.CreatedDateFrom = createddatefrom ?? "";
        ViewBag.CreatedDateTo = createddateto ?? "";
        ViewBag.Factory = factory ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("Rpt_Inv_VerifiedIDInOut_ByPeriod", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVerifiedIDInOut(RptInvVerifiedIDInOutByPeriod input)
    {
        var res = await W2.CreateVerifiedIDInOutAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận phiếu xuất '{res.Data!.RefNoSys}'.";
        return RedirectToAction(nameof(Rpt_Inv_VerifiedIDInOut_ByPeriod));
    }

    // 7. Rpt_Inv_VerifiedIDInOut_DoubtByPeriod
    [HttpGet]
    public async Task<IActionResult> Rpt_Inv_VerifiedIDInOut_DoubtByPeriod(
        string? createddatefrom, string? createddateto, string? factory, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetVerifiedIDInOutDoubtAsync(createddatefrom, createddateto, factory);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.CreatedDateFrom = createddatefrom ?? "";
        ViewBag.CreatedDateTo = createddateto ?? "";
        ViewBag.Factory = factory ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("Rpt_Inv_VerifiedIDInOut_DoubtByPeriod", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVerifiedIDInOutDoubt(RptInvVerifiedIDInOutDoubtByPeriod input)
    {
        var res = await W2.CreateVerifiedIDInOutDoubtAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận phiếu xuất nghi ngờ '{res.Data!.RefNoSys}'.";
        return RedirectToAction(nameof(Rpt_Inv_VerifiedIDInOut_DoubtByPeriod));
    }

    // 8. Rpt_InvIVID_LifeCircleIDNoByPeriod
    [HttpGet]
    public async Task<IActionResult> Rpt_InvIVID_LifeCircleIDNoByPeriod(
        string? monthfrom, string? monthto, string? invcode, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetLifeCircleIDNoAsync(monthfrom, monthto, invcode);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.MonthFrom = monthfrom ?? "";
        ViewBag.MonthTo = monthto ?? "";
        ViewBag.InvCode = invcode ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("Rpt_InvIVID_LifeCircleIDNoByPeriod", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLifeCircleIDNo(RptInvIVIDLifeCircleIDNoByPeriod input)
    {
        var res = await W2.CreateLifeCircleIDNoAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận vòng đời tem '{res.Data!.PeriodMonth} / {res.Data.InvCode}'.";
        return RedirectToAction(nameof(Rpt_InvIVID_LifeCircleIDNoByPeriod));
    }

    // 9. Rpt_Map_IDInBox_ByPeriod
    [HttpGet]
    public async Task<IActionResult> Rpt_Map_IDInBox_ByPeriod(
        string? createddatefrom, string? createddateto, string? factory, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetMapIDInBoxAsync(createddatefrom, createddateto, factory);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.CreatedDateFrom = createddatefrom ?? "";
        ViewBag.CreatedDateTo = createddateto ?? "";
        ViewBag.Factory = factory ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("Rpt_Map_IDInBox_ByPeriod", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMapIDInBox(RptMapIDInBoxByPeriod input)
    {
        var res = await W2.CreateMapIDInBoxAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận Block '{res.Data!.BoxNo}'.";
        return RedirectToAction(nameof(Rpt_Map_IDInBox_ByPeriod));
    }

    // 10. Rpt_VerifiedIDAndSales_ByPeriod
    [HttpGet]
    public async Task<IActionResult> Rpt_VerifiedIDAndSales_ByPeriod(
        string? factory, string? datefrom, string? dateto, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetVerifiedIDAndSalesAsync(factory, datefrom, dateto);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.Factory = factory ?? "";
        ViewBag.DateFrom = datefrom ?? "";
        ViewBag.DateTo = dateto ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("Rpt_VerifiedIDAndSales_ByPeriod", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVerifiedIDAndSales(RptVerifiedIDAndSalesByPeriod input)
    {
        var res = await W2.CreateVerifiedIDAndSalesAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận sử dụng tem '{res.Data!.Factory} ({res.Data.ReportDate})'.";
        return RedirectToAction(nameof(Rpt_VerifiedIDAndSales_ByPeriod));
    }

    // 11. RptInv_BalanceSerial
    [HttpGet]
    public async Task<IActionResult> RptInv_BalanceSerial(string? partcode, string? q, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetBalanceSerialAsync(partcode, q);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.PartCode = partcode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PartCodes = await db.InvInventoryBalances.Select(x => x.PartCode).Distinct().OrderBy(x => x).ToListAsync();
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("RptInv_BalanceSerial", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBalanceSerial(InvInventoryBalance input)
    {
        var res = await W2.CreateBalanceSerialAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận tồn kho Serial '{res.Data!.InvCode} / {res.Data.PartCode}'.";
        return RedirectToAction(nameof(RptInv_BalanceSerial));
    }

    // 12. RptInv_InventoryBalanceMonth
    [HttpGet]
    public async Task<IActionResult> RptInv_InventoryBalanceMonth(
        string? frommonth, string? tomonth, string? q, int page = 0, int recordcount = 20)
    {
        var all = await W2.GetInventoryBalanceMonthAsync(frommonth, tomonth, q);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        ViewBag.FromMonth = frommonth ?? "";
        ViewBag.ToMonth = tomonth ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        return View("RptInv_InventoryBalanceMonth", all.Skip(p * rc).Take(rc).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInventoryBalanceMonth(RptInvInventoryBalanceMonth input)
    {
        var res = await W2.CreateInventoryBalanceMonthAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận XNT tháng '{res.Data!.PeriodMonth} / {res.Data.PartCode}'.";
        return RedirectToAction(nameof(RptInv_InventoryBalanceMonth));
    }
}
