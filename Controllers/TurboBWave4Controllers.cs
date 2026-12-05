using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 4 — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1 & 6. Views/Invoice_Invoice/1VAT.cshtml & AddCustomerNNT.cshtml ─────────
public partial class Invoice_InvoiceController
{
    [HttpGet]
    [ActionName("1VAT")]
    public async Task<IActionResult> OneVat(
        [FromServices] ITurboBWave4Service w4,
        string? invoiceCode, string? q)
    {
        var list = await w4.List1VatInvoicesAsync(q);
        var current = !string.IsNullOrWhiteSpace(invoiceCode)
            ? list.FirstOrDefault(x => x.InvoiceCode == invoiceCode.Trim())
            : list.FirstOrDefault();
        var dtls = current != null
            ? await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == current.InvoiceCode).OrderBy(d => d.Idx).ToListAsync()
            : new List<InvoiceInvoiceDtl>();

        ViewBag.All1VatInvoices = list;
        ViewBag.Details = dtls;
        ViewBag.CustomerNNTs = await db.MstCustomerNNTs.AsNoTracking().OrderBy(c => c.CustomerNNTCode).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Q = q ?? "";
        ViewBag.NewInvoiceCode = $"INV1VAT{DateTime.UtcNow:yyyyMMddHHmmss}";
        return View("1VAT", current ?? new InvoiceInvoice { itg_VATType = "1VAT", InvoiceDateUTC = DateTime.Today.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create1VAT(
        [FromServices] ITurboBWave4Service w4,
        InvoiceInvoice input, decimal vatRate,
        string[]? specCodes, string[]? specNames, string[]? unitCodes,
        decimal[]? qtys, decimal[]? unitPrices)
    {
        input.FlagChange = TurboBPagination.FormFlag(Request, "FlagChange");
        input.FlagConfirm = TurboBPagination.FormFlag(Request, "FlagConfirm");
        input.FlagCheckCustomer = TurboBPagination.FormFlag(Request, "FlagCheckCustomer");
        var details = new List<InvoiceInvoiceDtl>();
        if (specCodes != null)
        {
            for (int i = 0; i < specCodes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(specCodes[i])) continue;
                details.Add(new InvoiceInvoiceDtl
                {
                    SpecCode = specCodes[i].Trim(),
                    ProductID = specCodes[i].Trim(),
                    SpecName = (specNames != null && i < specNames.Length) ? specNames[i] : specCodes[i],
                    ProductName = (specNames != null && i < specNames.Length) ? specNames[i] : specCodes[i],
                    UnitCode = (unitCodes != null && i < unitCodes.Length) ? unitCodes[i] : "CAI",
                    UnitName = (unitCodes != null && i < unitCodes.Length) ? unitCodes[i] : "Cái",
                    Qty = (qtys != null && i < qtys.Length) ? qtys[i] : 1,
                    UnitPrice = (unitPrices != null && i < unitPrices.Length) ? unitPrices[i] : 0,
                    VATRate = vatRate
                });
            }
        }
        var res = await w4.Create1VatInvoiceAsync(input, details, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction("1VAT");
        }
        TempData["Success"] = $"Đã tạo hóa đơn 1VAT '{res.Data.Invoice.InvoiceCode}' (Tổng thanh toán: {res.Data.Invoice.TotalValPmt:N0} đ).";
        return RedirectToAction("1VAT", new { invoiceCode = res.Data.Invoice.InvoiceCode });
    }

    [HttpGet]
    public async Task<IActionResult> AddCustomerNNT(
        [FromServices] ITurboBWave4Service w4,
        string? q, string? mst)
    {
        var rows = await w4.ListCustomerNNTsAsync(q, mst);
        ViewBag.MST = string.IsNullOrWhiteSpace(mst) ? "0106881234" : mst.Trim();
        ViewBag.Q = q ?? "";
        ViewBag.GovIDTypes = await db.MstGovIDTypes.AsNoTracking().Where(g => g.FlagActive == "1").OrderBy(g => g.GovIDType).ToListAsync();
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        return View("AddCustomerNNT", rows);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCustomerNNT(
        [FromServices] ITurboBWave4Service w4,
        MstCustomerNNT input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w4.CreateCustomerNNTAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm khách hàng NNT '{res.Data!.CustomerNNTCode} — {res.Data.CustomerNNTName}'.";
        return RedirectToAction(nameof(AddCustomerNNT), new { mst = input.MST });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomerNNT(
        [FromServices] ITurboBWave4Service w4,
        int id)
    {
        var res = await w4.DeleteCustomerNNTAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa khách hàng NNT.";
        return RedirectToAction(nameof(AddCustomerNNT));
    }
}

// ── 2 & 3. Views/Home/About.cshtml & Home/Contact.cshtml ─────────────────────
public partial class HomeController
{
    [HttpGet]
    public async Task<IActionResult> About(
        [FromServices] AppDbContext db,
        [FromServices] ITurboBWave4Service w4,
        string? mst)
    {
        var rows = await w4.GetDashboardAboutAsync(mst);
        var activeMst = string.IsNullOrWhiteSpace(mst)
            ? (rows.FirstOrDefault()?.MST ?? "0106881234")
            : mst.Trim();
        ViewBag.Datetime = DateTime.Today.ToString("dd/MM/yyyy");
        ViewBag.MST = activeMst;
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(x => x.MST).ToListAsync();
        return View("About", rows);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpsertDashboardAbout(
        [FromServices] ITurboBWave4Service w4,
        RptInvoiceForDashboard input)
    {
        var res = await w4.UpsertDashboardRowAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật số liệu dashboard '{res.Data!.ReportType}' cho MST {res.Data.MST}.";
        return RedirectToAction(nameof(About), new { mst = input.MST });
    }

    [HttpGet]
    public async Task<IActionResult> Contact(
        [FromServices] ITurboBWave4Service w4,
        string? q)
    {
        var items = await w4.ListContactInquiriesAsync(q);
        ViewBag.Message = "Trang thông tin liên hệ & tiếp nhận hỗ trợ GenEngine / InBrand.";
        ViewBag.Q = q ?? "";
        return View("Contact", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(
        [FromServices] ITurboBWave4Service w4,
        ContactInquiry input)
    {
        var res = await w4.CreateContactInquiryAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã gửi yêu cầu liên hệ '{res.Data!.InquiryCode}' thành công.";
        return RedirectToAction(nameof(Contact));
    }
}

// ── 4 & 5. Views/Register/Active.cshtml & Register/ActiveAccount.cshtml ──────
public partial class RegisterController
{
    [HttpGet]
    public async Task<IActionResult> Active(
        [FromServices] ITurboBWave4Service w4,
        string? mst)
    {
        MstNNT? activated = null;
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var res = await w4.ActivateMstAsync(mst, "web");
            if (res.Ok)
            {
                activated = res.Data;
                ViewBag.Success = "1";
                ViewBag.Message = $"Đã kích hoạt thành công mã số thuế '{res.Data!.MST} — {res.Data.NNTFullName}'.";
            }
            else
            {
                ViewBag.Success = "0";
                ViewBag.DetailErr = $"{res.Error} ({res.ErrorCode})";
            }
        }
        else
        {
            ViewBag.Success = "1";
            ViewBag.Message = "Trang kích hoạt tài khoản doanh nghiệp theo Mã số thuế.";
        }
        ViewBag.MST = mst ?? "";
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(x => x.MST).ToListAsync();
        return View("Active", activated);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActiveMst(
        [FromServices] ITurboBWave4Service w4,
        string mst)
    {
        var res = await w4.ActivateMstAsync(mst, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Kích hoạt thành công MST '{res.Data!.MST}' (FlagActive=1, RegisterStatus=APPROVE).";
        return RedirectToAction(nameof(Active), new { mst });
    }

    [HttpGet]
    public async Task<IActionResult> ActiveAccount(
        [FromServices] ITurboBWave4Service w4,
        string? uuid, string? networkid)
    {
        if (!string.IsNullOrWhiteSpace(uuid))
        {
            var res = await w4.ActivateAccountAsync(uuid, networkid, "web");
            if (res.Ok)
            {
                ViewBag.Success = "1";
                ViewBag.ActivatedUser = res.Data;
                ViewBag.DetailErr = "";
            }
            else
            {
                ViewBag.Success = "0";
                ViewBag.DetailErr = $"{res.Error} ({res.ErrorCode})";
            }
        }
        else
        {
            ViewBag.Success = "0";
            ViewBag.DetailErr = "Vui lòng nhập hoặc chọn UUID tài khoản để kích hoạt.";
        }
        ViewBag.Domain = $"{Request.Scheme}://{Request.Host}/";
        ViewBag.Uuid = uuid ?? "";
        ViewBag.NetworkId = networkid ?? "NET001";
        ViewBag.Users = await db.SysUsers.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
        return View("ActiveAccount");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActiveAccountSubmit(
        [FromServices] ITurboBWave4Service w4,
        string uuid, string? networkid)
    {
        var res = await w4.ActivateAccountAsync(uuid, networkid, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã kích hoạt tài khoản '{res.Data!.UserCode}' (UUID: {res.Data.UUID}).";
        return RedirectToAction(nameof(ActiveAccount), new { uuid, networkid });
    }
}

// ── 7. Views/Mst_NNT/CKS.cshtml ──────────────────────────────────────────────
public partial class Mst_NNTController
{
    [HttpGet]
    public async Task<IActionResult> CKS(int? id, string? mst, string? serviceStopReason, string? serviceStopDetails)
    {
        var all = await db.MstNNTs.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        var current = !string.IsNullOrWhiteSpace(mst)
            ? all.FirstOrDefault(x => x.MST == mst.Trim())
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());

        ViewBag.AllNNTs = all;
        ViewBag.ServiceStopReason = string.IsNullOrWhiteSpace(serviceStopReason)
            ? (current?.ServiceStopReason ?? "1")
            : serviceStopReason.Trim();
        ViewBag.ServiceStopDetails = string.IsNullOrWhiteSpace(serviceStopDetails)
            ? (current?.ServiceStopDetails ?? "Ngừng sử dụng dịch vụ T-VAN theo đề nghị doanh nghiệp")
            : serviceStopDetails.Trim();
        return View("CKS", current ?? new MstNNT { FlagKKTDT = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SignAndSubmitCKS(
        [FromServices] ITurboBWave4Service w4,
        CksSignSubmitRequest req)
    {
        req.FlagKKTDT = TurboBPagination.FormFlag(Request, "FlagKKTDT");
        var res = await w4.SignAndSubmitCksStopServiceAsync(req, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ký số và nộp Mẫu 03-ĐK/T-VAN cho MST '{res.Data!.MST}' (Trạng thái: {res.Data.ServiceStopStatus}).";
        return RedirectToAction(nameof(CKS), new { id = res.Ok ? res.Data!.Id : req.Id, mst = req.MST });
    }

    [HttpPost]
    public async Task<IActionResult> GetContent_XMLStopService(
        [FromServices] ITurboBWave4Service w4,
        string mst, string? serviceStopReason, string? serviceStopDetails)
    {
        var res = await w4.BuildStopServiceXmlAsync(mst, serviceStopReason, serviceStopDetails);
        if (!res.Ok) return Json(new { Success = false, Detail = res.Error, ErrorCode = res.ErrorCode });
        return Json(new { Success = true, data = res.Data });
    }
}

// ── 8. Views/Ord_OrderTemp/BindData_SearchTemp.cshtml ────────────────────────
public partial class Ord_OrderTempController(AppDbContext db, ITurboBWave4Service w4) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? tempType, string? orderTempNo, int page = 0, int recordcount = 10)
        => BindData_SearchTemp(q, tempType, orderTempNo, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindData_SearchTemp(string? q, string? tempType, string? orderTempNo, int page = 0, int recordcount = 10)
    {
        var all = await w4.SearchOrderPrintTempsAsync(q, tempType);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        var items = all.Skip(p * rc).Take(rc).ToList();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        ViewBag.TempType = tempType ?? "";
        ViewBag.OrderTempNo = orderTempNo ?? "";
        ViewBag.OrderItems = await w4.ListOrderTempItemsAsync(orderTempNo);
        ViewBag.TempTypes = await db.PrintTemps.AsNoTracking()
            .Where(x => x.TempType != null && x.TempType != "")
            .Select(x => x.TempType!).Distinct().OrderBy(x => x).ToListAsync();
        return View("BindData_SearchTemp", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOrderTempItem(OrdOrderTempItem input)
    {
        var res = await w4.AddOrderTempItemAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm mẫu tem '{res.Data!.PrintTempCode}' vào đơn '{res.Data.OrderTempNo}' (Thành tiền: {res.Data.TPAppr:N0} đ).";
        return RedirectToAction(nameof(BindData_SearchTemp), new { orderTempNo = res.Ok ? res.Data!.OrderTempNo : input.OrderTempNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOrderTempItem(int id)
    {
        var res = await w4.DeleteOrderTempItemAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa dòng đặt mẫu tem.";
        return RedirectToAction(nameof(BindData_SearchTemp));
    }
}

// ── 9. Views/Temp_PrintTemp/BindData_Temp_PrintTemp.cshtml ───────────────────
public class Temp_PrintTempController(ITurboBWave4Service w4) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? flagActive, int page = 0, int recordcount = 10)
        => BindData_Temp_PrintTemp(q, flagActive, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindData_Temp_PrintTemp(string? q, string? flagActive, int page = 0, int recordcount = 10)
    {
        var all = await w4.ListPrintTempsAsync(q, flagActive);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        var items = all.Skip(p * rc).Take(rc).ToList();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        return View("BindData_Temp_PrintTemp", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMulti(string[]? printTempCodes)
    {
        var res = await w4.DeleteMultiPrintTempsAsync(printTempCodes ?? Array.Empty<string>());
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã xóa {res.Data} mẫu tem.";
        return RedirectToAction(nameof(BindData_Temp_PrintTemp));
    }
}

// ── 10 & 11. Views/Event_Event/BindDataCTE_KDE.cshtml & BindDataEvent_Event.cshtml
public class Event_EventController(AppDbContext db, ITurboBWave4Service w4) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? cteCode, int page = 0, int recordcount = 10)
        => BindDataEvent_Event(q, cteCode, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataEvent_Event(string? q, string? cteCode, int page = 0, int recordcount = 10)
    {
        var all = await w4.ListEventsAsync(q, cteCode);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        var items = all.Skip(p * rc).Take(rc).ToList();

        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        ViewBag.CTECode = cteCode ?? "";
        ViewBag.ListMst_CTE = await w4.ListMstCTEsAsync(null);
        return View("BindDataEvent_Event", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMulti(string[]? eventNos)
    {
        var res = await w4.DeleteMultiEventsAsync(eventNos ?? Array.Empty<string>());
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã xóa {res.Data} sự kiện truy xuất.";
        return RedirectToAction(nameof(BindDataEvent_Event));
    }

    [HttpGet]
    public async Task<IActionResult> BindDataCTE_KDE(string? cteCode, string? eventNo, string? viewType)
    {
        var ctes = await w4.ListMstCTEsAsync(null);
        EventEvent? ev = null;
        List<EventEventSpec> specs = new();
        if (!string.IsNullOrWhiteSpace(eventNo))
        {
            var found = await w4.GetEventAsync(eventNo);
            if (found.Ok)
            {
                ev = found.Data.Event;
                specs = found.Data.Specs;
            }
        }
        var targetCte = !string.IsNullOrWhiteSpace(cteCode)
            ? cteCode.Trim()
            : (ev?.CTECode ?? ctes.FirstOrDefault()?.CTECode ?? "");

        var mappings = string.IsNullOrWhiteSpace(targetCte)
            ? new List<CTEKDE>()
            : await w4.GetCteKdeMappingsAsync(targetCte);

        ViewBag.ViewType = string.IsNullOrWhiteSpace(viewType) ? (ev != null ? "update" : "create") : viewType.Trim().ToLowerInvariant();
        ViewBag.ListMst_CTE = ctes;
        ViewBag.SelectedCTECode = targetCte;
        ViewBag.ListCTE_KDE = mappings;
        ViewBag.ListEvent_EventSpec = specs;
        ViewBag.AllEvents = await w4.ListEventsAsync(null, null);
        ViewBag.NewEventNo = $"EVT{DateTime.UtcNow:yyyyMMddHHmmss}";
        ViewBag.ListNNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        return View("BindDataCTE_KDE", ev ?? new EventEvent { CTECode = targetCte });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveEvent(
        EventEvent ev, string[]? kdeCodes, string[]? kdeValues)
    {
        var specs = new List<EventEventSpec>();
        if (kdeCodes != null)
        {
            for (int i = 0; i < kdeCodes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(kdeCodes[i])) continue;
                specs.Add(new EventEventSpec
                {
                    KDECode = kdeCodes[i].Trim(),
                    KDEValue = (kdeValues != null && i < kdeValues.Length) ? kdeValues[i] : ""
                });
            }
        }
        if (ev.Id > 0)
        {
            var upd = await w4.UpdateEventAsync(ev.Id, new EventPatch
            {
                GLNOrgCode = ev.GLNOrgCode,
                GLNOrgName = ev.GLNOrgName,
                GPSLat = ev.GPSLat,
                GPSLong = ev.GPSLong,
                EventStatus = ev.EventStatus,
                Remark = ev.Remark,
                Specs = specs
            }, "web");
            if (!upd.Ok)
            {
                TempData["Error"] = $"{upd.Error} ({upd.ErrorCode})";
                return RedirectToAction(nameof(BindDataCTE_KDE), new { eventNo = ev.EventNo, cteCode = ev.CTECode });
            }
            TempData["Success"] = $"Đã cập nhật sự kiện '{upd.Data.Event.EventNo}' ({upd.Data.Specs.Count} KDE).";
            return RedirectToAction(nameof(BindDataCTE_KDE), new { eventNo = upd.Data.Event.EventNo });
        }
        var res = await w4.SaveEventAsync(new EventSaveInput { Event = ev, Specs = specs }, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(BindDataCTE_KDE), new { cteCode = ev.CTECode });
        }
        TempData["Success"] = $"Đã lưu sự kiện '{res.Data.Event.EventNo}' ({res.Data.Specs.Count} KDE).";
        return RedirectToAction(nameof(BindDataCTE_KDE), new { eventNo = res.Data.Event.EventNo });
    }
}

// ── 12. Views/Mst_CTE/BindDataMst_CTE.cshtml ─────────────────────────────────
public class Mst_CTEController(ITurboBWave4Service w4) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? mappingCteCode, int page = 0, int recordcount = 10)
        => BindDataMst_CTE(q, mappingCteCode, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_CTE(string? q, string? mappingCteCode, int page = 0, int recordcount = 10)
    {
        var all = await w4.ListMstCTEsAsync(q);
        var (p, rc, ic, pc) = TurboBPagination.Compute(all.Count, page, recordcount);
        var items = all.Skip(p * rc).Take(rc).ToList();

        var targetCte = !string.IsNullOrWhiteSpace(mappingCteCode)
            ? mappingCteCode.Trim()
            : (items.FirstOrDefault()?.CTECode ?? "");
        ViewBag.PageCur = p; ViewBag.RecordCount = rc; ViewBag.ItemCount = ic; ViewBag.PageCount = pc;
        ViewBag.Q = q ?? "";
        ViewBag.MappingCteCode = targetCte;
        ViewBag.AllKDEs = await w4.ListMstKDEsAsync(null);
        ViewBag.CurrentMappings = string.IsNullOrWhiteSpace(targetCte)
            ? new List<CTEKDE>()
            : await w4.GetCteKdeMappingsAsync(targetCte);
        return View("BindDataMst_CTE", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCTE input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w4.CreateMstCTEAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo mới CTE '{res.Data!.CTECode}'.";
        return RedirectToAction(nameof(BindDataMst_CTE), new { mappingCteCode = res.Ok ? res.Data!.CTECode : null });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstCTEPatch patch)
    {
        patch.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w4.UpdateMstCTEAsync(id, patch, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật CTE '{res.Data!.CTECode}'.";
        return RedirectToAction(nameof(BindDataMst_CTE));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await w4.DeleteMstCTEAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa CTE.";
        return RedirectToAction(nameof(BindDataMst_CTE));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMapping(
        string cteCode, string[]? selectedKdes, string[]? keyKdes, string[]? publicKdes)
    {
        var keys = new HashSet<string>(keyKdes ?? Array.Empty<string>(), StringComparer.Ordinal);
        var pubs = new HashSet<string>(publicKdes ?? Array.Empty<string>(), StringComparer.Ordinal);
        var items = (selectedKdes ?? Array.Empty<string>())
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct()
            .Select(k => new CteKdeMappingItem
            {
                KDECode = k.Trim(),
                FlagKey = keys.Contains(k.Trim()) ? "1" : "0",
                FlagOSOrgView = pubs.Contains(k.Trim()) ? "1" : "0"
            })
            .ToList();

        var res = await w4.SaveCteKdeMappingsAsync(cteCode, items, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã lưu {res.Data!.Count} mapping KDE cho CTE '{cteCode}'.";
        return RedirectToAction(nameof(BindDataMst_CTE), new { mappingCteCode = cteCode });
    }
}
