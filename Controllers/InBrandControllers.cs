using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// Port 1:1 Mst_CustomerController + Views/Mst_Customer/BindDataMst_Customer.cshtml (InBrandCloud V21).
/// Audit Fix Wave 1: phân trang thật, luồng Sửa (Edit), guard DTimeUsed khi xóa, regex 3 SĐT + 2 Email, 4 auto-fill hóa đơn.
/// </summary>
public partial class CustomerController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(
        string? customerName, string? customerType, string? customerGrpCode, string? customerSourceCode,
        string? customerMobilePhone, string? contactEmail,
        string? flagDealer, string? flagSupplier, string? flagShipper, string? flagEndUser, string? flagBank, string? flagInsurrance,
        int page = 0, int recordcount = 20)
        => BindDataMst_Customer(customerName, customerType, customerGrpCode, customerSourceCode,
            customerMobilePhone, contactEmail, flagDealer, flagSupplier, flagShipper, flagEndUser, flagBank, flagInsurrance,
            page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataMst_Customer(
        string? customerName, string? customerType, string? customerGrpCode, string? customerSourceCode,
        string? customerMobilePhone, string? contactEmail,
        string? flagDealer, string? flagSupplier, string? flagShipper, string? flagEndUser, string? flagBank, string? flagInsurrance,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat) || EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var vals = customerType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerType != null && vals.Contains(x.CustomerType));
        }
        if (!string.IsNullOrWhiteSpace(customerGrpCode))
        {
            var vals = customerGrpCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerGrpCode != null && vals.Contains(x.CustomerGrpCode));
        }
        if (!string.IsNullOrWhiteSpace(customerSourceCode))
        {
            var vals = customerSourceCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerSourceCode != null && vals.Contains(x.CustomerSourceCode));
        }
        if (!string.IsNullOrWhiteSpace(customerMobilePhone))
            q = q.Where(x => x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, $"%{customerMobilePhone.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(contactEmail))
            q = q.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, $"%{contactEmail.Trim()}%"));

        bool fDealer = flagDealer is "1" or "on";
        bool fSupplier = flagSupplier is "1" or "on";
        bool fShipper = flagShipper is "1" or "on";
        bool fEndUser = flagEndUser is "1" or "on";
        bool fBank = flagBank is "1" or "on";
        bool fInsur = flagInsurrance is "1" or "on";
        if (fDealer || fSupplier || fShipper || fEndUser || fBank || fInsur)
        {
            q = q.Where(x => (fDealer && x.FlagDealer == "1")
                          || (fSupplier && x.FlagSupplier == "1")
                          || (fShipper && x.FlagShipper == "1")
                          || (fEndUser && x.FlagEndUser == "1")
                          || (fBank && x.FlagBank == "1")
                          || (fInsur && x.FlagInsurrance == "1"));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.CustomerName = customerName ?? "";
        ViewBag.CustomerType = customerType ?? "";
        ViewBag.CustomerGrpCode = customerGrpCode ?? "";
        ViewBag.CustomerSourceCode = customerSourceCode ?? "";
        ViewBag.CustomerMobilePhone = customerMobilePhone ?? "";
        ViewBag.ContactEmail = contactEmail ?? "";
        ViewBag.FlagDealer = fDealer ? "1" : "";
        ViewBag.FlagSupplier = fSupplier ? "1" : "";
        ViewBag.FlagShipper = fShipper ? "1" : "";
        ViewBag.FlagEndUser = fEndUser ? "1" : "";
        ViewBag.FlagBank = fBank ? "1" : "";
        ViewBag.FlagInsurrance = fInsur ? "1" : "";

        return View("BindDataMst_Customer", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCustomer input)
    {
        var res = await biz.ValidateAndCreateCustomerAsync(input, "web");
        if (!res.Ok)
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else
            TempData["Success"] = $"Tạo mới khách hàng thành công! ({res.Data!.CustomerCode} — {res.Data.CustomerName})";
        return RedirectToAction(nameof(BindDataMst_Customer));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerPatch input)
    {
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        input.FlagDealer = Request.Form.ContainsKey("FlagDealer") ? "1" : "0";
        input.FlagSupplier = Request.Form.ContainsKey("FlagSupplier") ? "1" : "0";
        input.FlagShipper = Request.Form.ContainsKey("FlagShipper") ? "1" : "0";
        input.FlagEndUser = Request.Form.ContainsKey("FlagEndUser") ? "1" : "0";
        input.FlagBank = Request.Form.ContainsKey("FlagBank") ? "1" : "0";
        input.FlagInsurrance = Request.Form.ContainsKey("FlagInsurrance") ? "1" : "0";

        var res = await biz.ValidateAndUpdateCustomerAsync(id, input, "web");
        if (!res.Ok)
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else
            TempData["Success"] = $"Đã cập nhật khách hàng '{res.Data!.CustomerCode} — {res.Data.CustomerName}'.";
        return RedirectToAction(nameof(BindDataMst_Customer));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteCustomerAsync(id);
        if (!res.Ok)
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else
            TempData["Success"] = "Đã xóa khách hàng thành công.";
        return RedirectToAction(nameof(BindDataMst_Customer));
    }
}

/// <summary>
/// Port 1:1 InvF_InventoryOutController:
/// - Wave 1 (Audit Fix): Load_Table_InvF_InventoryOutDtl (guard Qty/Tồn/Product/UnitCode, Sửa dòng PENDING, Duyệt/Hủy đồng bộ cả phiếu + trừ tồn).
/// - Wave 2 (3/4): BindDataInFInventoryOut (Master phiếu xuất kho InvF_InventoryOut, 52 cột, lọc WhereClauseInvF_InventoryOut + Approve/Cancel cascade).
/// </summary>
public partial class InventoryOutController(AppDbContext db, IInBrandBizService biz) : Controller
{
    // ── Wave 2 (3/4): Master phiếu xuất kho (BindDataInFInventoryOut.cshtml — InvF_InventoryOut) ──
    [HttpGet]
    public Task<IActionResult> Index(
        string? ifInvOutNo, string? refNo, string? invCodeOut, string? customerCode, string? invOutType,
        string? createdTimeFrom, string? createdTimeTo, string? apprTimeFrom, string? apprTimeTo,
        string? pending, string? approved, string? canceled, int page = 0, int recordcount = 20)
        => BindDataInFInventoryOut(ifInvOutNo, refNo, invCodeOut, customerCode, invOutType,
            createdTimeFrom, createdTimeTo, apprTimeFrom, apprTimeTo,
            pending, approved, canceled, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataInFInventoryOut(
        string? ifInvOutNo, string? refNo, string? invCodeOut, string? customerCode, string? invOutType,
        string? createdTimeFrom, string? createdTimeTo, string? apprTimeFrom, string? apprTimeTo,
        string? pending, string? approved, string? canceled, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InventoryOuts.AsQueryable();
        // Toán tử 1:1 WhereClauseInvF_InventoryOut (InvF_InventoryOutController.cs:4974-5087) — IF_InvOutNo exact match (=)
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var key = ifInvOutNo.Trim();
            q = q.Where(x => x.IF_InvOutNo == key);
        }
        if (!string.IsNullOrWhiteSpace(invOutType))
        {
            var tKey = invOutType.Trim();
            q = q.Where(x => x.InvOutType != null && x.InvOutType == tKey);
        }
        if (!string.IsNullOrWhiteSpace(refNo))
            q = q.Where(x => x.RefNo != null && EF.Functions.Like(x.RefNo, refNo.Trim()));
        if (!string.IsNullOrWhiteSpace(invCodeOut))
            q = q.Where(x => x.InvCodeOut != null && EF.Functions.Like(x.InvCodeOut, invCodeOut.Trim()));
        if (!string.IsNullOrWhiteSpace(customerCode))
            q = q.Where(x => (x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, customerCode.Trim()))
                          || (x.mct_CustomerName != null && EF.Functions.Like(x.mct_CustomerName, $"%{customerCode.Trim()}%")));
        if (!string.IsNullOrWhiteSpace(createdTimeFrom))
        {
            var fromStr = createdTimeFrom.Trim() + " 00:00:00";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createdTimeTo))
        {
            var toStr = createdTimeTo.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, toStr) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(apprTimeFrom))
        {
            var fromStr = apprTimeFrom.Trim() + " 00:00:00";
            q = q.Where(x => x.ApprDTimeUTC != null && string.Compare(x.ApprDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(apprTimeTo))
        {
            var toStr = apprTimeTo.Trim() + " 23:59:59";
            q = q.Where(x => x.ApprDTimeUTC != null && string.Compare(x.ApprDTimeUTC, toStr) <= 0);
        }

        var statuses = new List<string>();
        if (pending is "1" or "on") statuses.Add("PENDING");
        if (approved is "1" or "on") statuses.Add("APPROVE");
        if (canceled is "1" or "on") statuses.Add("CANCEL");
        if (statuses.Count > 0)
            q = q.Where(x => x.IF_InvOutStatus != null && statuses.Contains(x.IF_InvOutStatus));

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Customers = await db.Customers.OrderBy(c => c.CustomerCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.InvOutType = invOutType ?? "";
        ViewBag.RefNo = refNo ?? "";
        ViewBag.InvCodeOut = invCodeOut ?? "";
        ViewBag.CustomerCode = customerCode ?? "";
        ViewBag.CreatedTimeFrom = createdTimeFrom ?? "";
        ViewBag.CreatedTimeTo = createdTimeTo ?? "";
        ViewBag.ApprTimeFrom = apprTimeFrom ?? "";
        ViewBag.ApprTimeTo = apprTimeTo ?? "";
        ViewBag.Pending = pending is "1" or "on" ? "1" : "";
        ViewBag.Approved = approved is "1" or "on" ? "1" : "";
        ViewBag.Canceled = canceled is "1" or "on" ? "1" : "";

        return View("BindDataInFInventoryOut", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateMaster(InvFInventoryOut input)
    {
        var res = await biz.CreateInventoryOutAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo phiếu xuất kho '{res.Data!.IF_InvOutNo}' (PENDING).";
        return RedirectToAction(nameof(BindDataInFInventoryOut));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMaster(int id, InventoryOutPatch input)
    {
        var res = await biz.UpdateInventoryOutAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Sửa phiếu xuất kho '{res.Data!.IF_InvOutNo}' thành công!";
        return RedirectToAction(nameof(BindDataInFInventoryOut));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveMaster(int id)
    {
        var res = await biz.ApproveInventoryOutAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Duyệt phiếu xuất kho '{res.Data!.IF_InvOutNo}' thành công! (đồng bộ chi tiết & trừ tồn)";
        return RedirectToAction(nameof(BindDataInFInventoryOut));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelMaster(int id)
    {
        var res = await biz.CancelInventoryOutAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Hủy phiếu xuất kho '{res.Data!.IF_InvOutNo}' thành công!";
        return RedirectToAction(nameof(BindDataInFInventoryOut));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMaster(int id)
    {
        var res = await biz.DeleteInventoryOutAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa phiếu xuất kho thành công.";
        return RedirectToAction(nameof(BindDataInFInventoryOut));
    }

    // ── Wave 5 (6/6): InvF_InventoryOut Create / Update / Detail (Master + Details + Trừ tồn kho) ──
    private async Task PopulateInvOutLookupsAsync()
    {
        ViewBag.Inventories = await db.MstInventories.AsNoTracking()
            .Where(i => i.FlagActive == "1" && i.FlagIn_Out == "1")
            .OrderBy(i => i.InvCode).ToListAsync();
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(c => c.CustomerCode).ToListAsync();
        var products = await db.Products.AsNoTracking()
            .Where(p => p.FlagActive == "1" && p.ProductType != "SERVICE")
            .OrderBy(p => p.Code).ToListAsync();
        ViewBag.Products = products;

        var inRows = await db.InventoryInDtls.AsNoTracking()
            .Where(d => d.IF_InvInStatusDtl == "APPROVE")
            .Select(d => new { d.ProductCode, d.Qty })
            .ToListAsync();
        var outRows = await db.InventoryOutDtls.AsNoTracking()
            .Where(d => d.IF_InvOutStatusDtl == "APPROVE")
            .Select(d => new { d.ProductCode, d.Qty })
            .ToListAsync();
        var inMap = inRows.GroupBy(x => x.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty), StringComparer.OrdinalIgnoreCase);
        var outMap = outRows.GroupBy(x => x.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty), StringComparer.OrdinalIgnoreCase);
        var stockMap = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in products)
        {
            var pc = p.ProductCode ?? p.Code;
            var net = (inMap.TryGetValue(pc, out var iq) ? iq : 0m) - (outMap.TryGetValue(pc, out var oq) ? oq : 0m);
            stockMap[pc] = net > 0 ? net : (p.QtyEffSt > 0 ? p.QtyEffSt : 100m);
        }
        ViewBag.StockMap = stockMap;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateInvOutLookupsAsync();
        var nextNo = await db.InventoryOuts.CountAsync() + 1;
        return View("Create", new InvFInventoryOut
        {
            IF_InvOutNo = $"PXK{DateTime.UtcNow:yyyy}{nextNo:D4}",
            InvOutType = "XUATBAN",
            miot_InvOutTypeName = "Xuất bán đại lý",
            InvCodeOut = "KHO.HN"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        InvFInventoryOut master,
        [FromForm] string[]? dtlProductCode,
        [FromForm] string[]? dtlUnitCode,
        [FromForm] decimal[]? dtlQty,
        [FromForm] decimal[]? dtlQtyInv,
        [FromForm] decimal[]? dtlUPOut,
        [FromForm] decimal[]? dtlUPOutDesc,
        [FromForm] string[]? dtlProductLotNo,
        [FromForm] string[]? dtlSerialNo,
        [FromForm] string[]? dtlRemark,
        bool approveNow = false)
    {
        var details = BuildOutDetailsFromForm(master.InvCodeOut, dtlProductCode, dtlUnitCode, dtlQty, dtlQtyInv, dtlUPOut, dtlUPOutDesc, dtlProductLotNo, dtlSerialNo, dtlRemark);
        var res = await biz.CreateInventoryOutFullAsync(new InvOutFullRequest
        {
            Master = master,
            Details = details,
            ApproveNow = approveNow
        }, "web");

        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateInvOutLookupsAsync();
            ViewBag.SubmittedDetails = details;
            return View("Create", master);
        }

        TempData["Success"] = approveNow
            ? $"Đã tạo và duyệt xuất kho '{res.Data!.Master.IF_InvOutNo}' (đã trừ tồn kho)."
            : $"Đã tạo phiếu xuất kho '{res.Data!.Master.IF_InvOutNo}' ({res.Data.Details.Count} dòng, PENDING).";
        return RedirectToAction(nameof(Detail), new { id = res.Data.Master.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (master == null) return NotFound();
        await PopulateInvOutLookupsAsync();
        ViewBag.Details = await db.InventoryOutDtls.Where(d => d.IF_InvOutNo == master.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();
        return View("Update", master);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        InvFInventoryOut master,
        [FromForm] string[]? dtlProductCode,
        [FromForm] string[]? dtlUnitCode,
        [FromForm] decimal[]? dtlQty,
        [FromForm] decimal[]? dtlQtyInv,
        [FromForm] decimal[]? dtlUPOut,
        [FromForm] decimal[]? dtlUPOutDesc,
        [FromForm] string[]? dtlProductLotNo,
        [FromForm] string[]? dtlSerialNo,
        [FromForm] string[]? dtlRemark,
        bool approveNow = false)
    {
        var details = BuildOutDetailsFromForm(master.InvCodeOut, dtlProductCode, dtlUnitCode, dtlQty, dtlQtyInv, dtlUPOut, dtlUPOutDesc, dtlProductLotNo, dtlSerialNo, dtlRemark);
        var res = await biz.UpdateInventoryOutFullAsync(id, new InvOutFullRequest
        {
            Master = master,
            Details = details,
            ApproveNow = approveNow
        }, "web");

        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update), new { id });
        }

        TempData["Success"] = approveNow
            ? $"Đã cập nhật và duyệt xuất kho '{res.Data!.Master.IF_InvOutNo}' (đã trừ tồn kho)."
            : $"Đã cập nhật phiếu xuất kho '{res.Data!.Master.IF_InvOutNo}'.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (master == null) return NotFound();
        ViewBag.Details = await db.InventoryOutDtls.AsNoTracking()
            .Where(d => d.IF_InvOutNo == master.IF_InvOutNo)
            .OrderBy(d => d.Id).ToListAsync();
        return View("Detail", master);
    }

    private static List<InvFInventoryOutDtl> BuildOutDetailsFromForm(
        string? invCodeOut,
        string[]? productCodes,
        string[]? unitCodes,
        decimal[]? qtys,
        decimal[]? qtyInvs,
        decimal[]? upOuts,
        decimal[]? upOutDescs,
        string[]? lotNos,
        string[]? serialNos,
        string[]? remarks)
    {
        var list = new List<InvFInventoryOutDtl>();
        if (productCodes == null) return list;
        for (int i = 0; i < productCodes.Length; i++)
        {
            var pc = (productCodes[i] ?? "").Trim();
            if (string.IsNullOrWhiteSpace(pc)) continue;
            var qty = qtys != null && i < qtys.Length ? qtys[i] : 0m;
            var qInv = qtyInvs != null && i < qtyInvs.Length ? qtyInvs[i] : 0m;
            list.Add(new InvFInventoryOutDtl
            {
                InvCodeOutActual = invCodeOut,
                ProductCode = pc,
                UnitCode = unitCodes != null && i < unitCodes.Length ? unitCodes[i] : null,
                Qty = qty,
                QtyInv = qInv,
                QtyTotalOK = qInv,
                UPOut = upOuts != null && i < upOuts.Length ? upOuts[i] : 0m,
                UPOutDesc = upOutDescs != null && i < upOutDescs.Length ? upOutDescs[i] : 0m,
                ProductLotNo = lotNos != null && i < lotNos.Length ? lotNos[i] : null,
                SerialNo = serialNos != null && i < serialNos.Length ? serialNos[i] : null,
                Remark = remarks != null && i < remarks.Length ? remarks[i] : null
            });
        }
        return list;
    }

    // ── Wave 1 (Audit Fixed): Chi tiết phiếu xuất kho (Load_Table_InvF_InventoryOutDtl.cshtml) ──
    [HttpGet]
    public async Task<IActionResult> Load_Table_InvF_InventoryOutDtl(string? ifInvOutNo, string? productCode, string? invCodeOutActual, string? status)
    {
        var q = db.InventoryOutDtls.AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
            q = q.Where(x => EF.Functions.Like(x.IF_InvOutNo, $"%{ifInvOutNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pat = $"%{productCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ProductCode, pat)
                          || (x.mp_ProductCodeUser != null && EF.Functions.Like(x.mp_ProductCodeUser, pat))
                          || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(invCodeOutActual))
            q = q.Where(x => x.InvCodeOutActual != null && EF.Functions.Like(x.InvCodeOutActual, $"%{invCodeOutActual.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(x => x.IF_InvOutStatusDtl != null && EF.Functions.Like(x.IF_InvOutStatusDtl, status.Trim()));

        var items = await q.OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.IfInvOutNo = ifInvOutNo ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvCodeOutActual = invCodeOutActual ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.TotalQty = items.Sum(x => x.Qty);
        ViewBag.TotalValOut = items.Sum(x => x.ValOut);
        ViewBag.TotalValDesc = items.Sum(x => x.ValOutDesc);
        ViewBag.TotalValAfterDesc = items.Sum(x => x.ValOutAfterDesc);
        return View("Load_Table_InvF_InventoryOutDtl", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDtl(InvFInventoryOutDtl input)
    {
        var res = await biz.ValidateAndCreateOutDtlAsync(input, "web");
        if (!res.Ok)
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else
            TempData["Success"] = $"Đã thêm dòng xuất kho '{res.Data!.ProductCode}' vào phiếu '{res.Data.IF_InvOutNo}'.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = input.IF_InvOutNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDtl(int id, InvOutDtlPatch input)
    {
        var res = await biz.ValidateAndUpdateOutDtlAsync(id, input, "web");
        if (!res.Ok)
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else
            TempData["Success"] = $"Đã cập nhật dòng xuất kho #{id} ({res.Data!.IF_InvOutNo}).";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = res.Data?.IF_InvOutNo ?? input.IF_InvOutNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDtl(int id)
    {
        var item = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        // Audit fix #4: duyệt đồng bộ cả phiếu IF_InvOutNo + trừ tồn
        var res = await biz.ApproveVoucherOutAsync(item.IF_InvOutNo, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã duyệt đồng bộ toàn bộ {res.Data!.Count} dòng của phiếu '{item.IF_InvOutNo}' → APPROVE (đã trừ tồn kho).";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = item.IF_InvOutNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtl(int id)
    {
        var item = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        var res = await biz.CancelVoucherOutAsync(item.IF_InvOutNo, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã hủy đồng bộ toàn bộ {res.Data!.Count} dòng của phiếu '{item.IF_InvOutNo}' → CANCEL.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = item.IF_InvOutNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id)
    {
        var res = await biz.DeleteOutDtlAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa dòng chi tiết xuất kho.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
    }
}

/// <summary>
/// Wave 2 (1/4): Port 1:1 Ord_OrderTempController + Views/Ord_OrderTemp/ShowPopupSelectPromotionProduct.cshtml.
/// Bảng: Prm_Promotion_Product_PrdPrice (32 cột).
/// </summary>
public partial class OrderTempController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q, string? prmCodeSys, string? refType)
        => ShowPopupSelectPromotionProduct(q, prmCodeSys, refType);

    [HttpGet]
    public async Task<IActionResult> ShowPopupSelectPromotionProduct(string? q, string? prmCodeSys, string? refType)
    {
        var query = db.PromotionProducts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => (x.ProductName != null && EF.Functions.Like(x.ProductName, pat))
                                  || EF.Functions.Like(x.ProductCode, pat)
                                  || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat))
                                  || (x.PRMCode != null && EF.Functions.Like(x.PRMCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(prmCodeSys))
            query = query.Where(x => EF.Functions.Like(x.PRMCodeSys, prmCodeSys.Trim()));
        if (!string.IsNullOrWhiteSpace(refType))
            query = query.Where(x => x.RefType != null && EF.Functions.Like(x.RefType, refType.Trim()));

        var items = await query.OrderBy(x => x.PRMCodeSys).ThenBy(x => x.Idx).ThenBy(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.Q = q ?? "";
        ViewBag.PrmCodeSys = prmCodeSys ?? "";
        ViewBag.RefType = refType ?? "";
        ViewBag.NetPrices = items.ToDictionary(x => x.Id, x => biz.CalcPromotionNetUnitPrice(x));
        return View("ShowPopupSelectPromotionProduct", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrmPromotionProductPrdPrice input)
    {
        var res = await biz.CreatePromotionProductAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm hàng hóa khuyến mại '{res.Data!.ProductCode}' vào CTKM '{res.Data.PRMCodeSys}'.";
        return RedirectToAction(nameof(ShowPopupSelectPromotionProduct));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ExpandGroup(string prmCodeSys, string productGrpCode)
    {
        var res = await biz.ExpandPromotionProductGroupAsync(prmCodeSys, productGrpCode);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã mở rộng nhóm hàng '{productGrpCode}' → thêm {res.Data!.Count} sản phẩm vào CTKM '{prmCodeSys}'.";
        return RedirectToAction(nameof(ShowPopupSelectPromotionProduct), new { prmCodeSys });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeletePromotionProductAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa hàng hóa khuyến mại.";
        return RedirectToAction(nameof(ShowPopupSelectPromotionProduct));
    }

    // ── Wave 3 (4/6): Port 1:1 Views/Ord_OrderTemp/LoadPromotion.cshtml ──
    [HttpGet]
    [Route("/OrderTemp/LoadPromotion")]
    [Route("/Ord_OrderTemp/LoadPromotion")]
    public async Task<IActionResult> LoadPromotion(string? q, string? prmMainType, string? prmStatus, int orderQty = 1)
    {
        var bundles = await biz.LoadOrderPromotionsAsync(q, prmMainType, prmStatus, orderQty);
        ViewBag.Q = q ?? "";
        ViewBag.PrmMainType = prmMainType ?? "";
        ViewBag.PrmStatus = prmStatus ?? "";
        ViewBag.OrderQty = orderQty <= 0 ? 1 : orderQty;
        return View("LoadPromotion", bundles);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePromotion(PrmPromotion input)
    {
        input.FlagMulti = Request.Form.ContainsKey("FlagMulti") ? "1" : "0";
        input.FlagParallel = Request.Form.ContainsKey("FlagParallel") ? "1" : "0";
        var res = await biz.CreatePromotionAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo chương trình khuyến mãi '{res.Data!.PRMCode}' ({res.Data.PRMCodeSys}).";
        return RedirectToAction(nameof(LoadPromotion));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePromotionStatus(int id, string nextStatus)
    {
        var res = await biz.UpdatePromotionAsync(id, new PromotionPatch { PRMStatus = nextStatus }, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã chuyển trạng thái CTKM '{res.Data!.PRMCode}' sang {res.Data.PRMStatus}.";
        return RedirectToAction(nameof(LoadPromotion));
    }
}

/// <summary>
/// Wave 2 (2/4): Port 1:1 Temp_PrintTempController + Views/Temp_PrintTemp/Tab_InfoTemp.cshtml.
/// Bảng: Temp_PrintTemp (61 cột, Biz/Temp.cs guards + Approve/Cancel lifecycle).
/// </summary>
public partial class PrintTempController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(int? id, string? viewType) => Tab_InfoTemp(id, viewType);

    [HttpGet]
    public async Task<IActionResult> Tab_InfoTemp(int? id, string? viewType)
    {
        var all = await db.PrintTemps.OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.AllTemps = all;
        var mode = string.IsNullOrWhiteSpace(viewType) ? "update" : viewType.Trim().ToLowerInvariant();
        ViewBag.ViewType = mode;

        TempPrintTemp model;
        if (mode == "create")
        {
            var next = all.Count + 1;
            model = new TempPrintTemp
            {
                OrgID = "ORG001", NetworkID = "NET001",
                PrintTempCode = $"TMP.QR40X30.{next:D3}",
                PrintTempCodeUser = $"TMP-USER-{next:D3}",
                PrintTempType = "TEM", mptt_PrintTempTypeName = "Tem dán trực tiếp sản phẩm",
                TempType = "TEM40X30", mttp_TempTypeName = "Tem chữ nhật 40x30 mm",
                StampMaterial = "Decal vỡ chống bóc", StampType = "Cuộn 5.000 tem",
                FlagPIN = "1", FlagActive = "1", PrintTempStatus = "PENDING"
            };
        }
        else
        {
            model = (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault())
                ?? new TempPrintTemp { OrgID = "ORG001", NetworkID = "NET001", FlagPIN = "0", FlagActive = "1", PrintTempStatus = "PENDING" };
        }
        return View("Tab_InfoTemp", model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TempPrintTemp input)
    {
        input.FlagPIN = Request.Form.ContainsKey("FlagPIN") ? "1" : "0";
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        var res = await biz.CreatePrintTempAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Tab_InfoTemp), new { viewType = "create" });
        }
        TempData["Success"] = $"Tạo mới mẫu tem thành công! ({res.Data!.PrintTempCode})";
        return RedirectToAction(nameof(Tab_InfoTemp), new { id = res.Data.Id, viewType = "update" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PrintTempPatch input)
    {
        input.FlagPIN = Request.Form["FlagPIN"].Contains("1") ? "1" : "0";
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        var res = await biz.UpdatePrintTempAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Sửa mẫu tem '{res.Data!.PrintTempCode}' thành công!";
        return RedirectToAction(nameof(Tab_InfoTemp), new { id, viewType = "update" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var res = await biz.ApprovePrintTempAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Duyệt mẫu tem '{res.Data!.PrintTempCode}' thành công! (APPROVE)";
        return RedirectToAction(nameof(Tab_InfoTemp), new { id, viewType = "detail" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var res = await biz.CancelPrintTempAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Hủy mẫu tem '{res.Data!.PrintTempCode}' thành công! (CANCEL)";
        return RedirectToAction(nameof(Tab_InfoTemp), new { id, viewType = "detail" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeletePrintTempAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa mẫu tem thành công.";
        return RedirectToAction(nameof(Tab_InfoTemp));
    }
}

/// <summary>
/// Wave 2 (4/4): Port 1:1 InvF_InventoryInController + Views/InvF_InventoryIn/BindDataInvF_InventoryIn.cshtml.
/// Bảng: InvF_InventoryIn / DVP_InvF_InventoryIn (58 cột, lọc strWhereClause_InvF_InventoryIn + Approve/Cancel/Delete).
/// </summary>
public partial class InventoryInController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(
        string? ifInvInNo, string? refNo, string? invCodeIn, string? customerCode,
        string? createdTimeFrom, string? createdTimeTo,
        string? chkpending, string? chkapproved, string? chkcanceled,
        int page = 0, int recordcount = 20)
        => BindDataInvF_InventoryIn(ifInvInNo, refNo, invCodeIn, customerCode,
            createdTimeFrom, createdTimeTo, chkpending, chkapproved, chkcanceled, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> BindDataInvF_InventoryIn(
        string? ifInvInNo, string? refNo, string? invCodeIn, string? customerCode,
        string? createdTimeFrom, string? createdTimeTo,
        string? chkpending, string? chkapproved, string? chkcanceled,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InventoryIns.AsQueryable();
        // Toán tử 1:1 strWhereClause_InvF_InventoryIn (InvF_InventoryInController.cs:2005-2100)
        if (!string.IsNullOrWhiteSpace(ifInvInNo))
            q = q.Where(x => EF.Functions.Like(x.IF_InvInNo, $"%{ifInvInNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(refNo))
        {
            var pat = $"%{refNo.Trim()}%";
            q = q.Where(x => (x.IF_InvInNo_User != null && EF.Functions.Like(x.IF_InvInNo_User, pat))
                          || (x.RefNo != null && EF.Functions.Like(x.RefNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(invCodeIn))
            q = q.Where(x => x.InvCodeIn != null && EF.Functions.Like(x.InvCodeIn, invCodeIn.Trim()));
        if (!string.IsNullOrWhiteSpace(customerCode))
            q = q.Where(x => (x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, customerCode.Trim()))
                          || (x.mct_CustomerName != null && EF.Functions.Like(x.mct_CustomerName, $"%{customerCode.Trim()}%")));
        if (!string.IsNullOrWhiteSpace(createdTimeFrom))
        {
            var fromStr = createdTimeFrom.Trim() + " 00:00:00";
            q = q.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createdTimeTo))
        {
            var toStr = createdTimeTo.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTime != null && string.Compare(x.CreateDTime, toStr) <= 0);
        }

        var statuses = new List<string>();
        if (chkpending is "1" or "on") statuses.Add("PENDING");
        if (chkapproved is "1" or "on") statuses.Add("APPROVE");
        if (chkcanceled is "1" or "on") statuses.Add("CANCEL");
        if (statuses.Count > 0)
            q = q.Where(x => x.IF_InvInStatus != null && statuses.Contains(x.IF_InvInStatus));

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Customers = await db.Customers.OrderBy(c => c.CustomerCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.IfInvInNo = ifInvInNo ?? "";
        ViewBag.RefNo = refNo ?? "";
        ViewBag.InvCodeIn = invCodeIn ?? "";
        ViewBag.CustomerCode = customerCode ?? "";
        ViewBag.CreatedTimeFrom = createdTimeFrom ?? "";
        ViewBag.CreatedTimeTo = createdTimeTo ?? "";
        ViewBag.ChkPending = chkpending is "1" or "on" ? "1" : "";
        ViewBag.ChkApproved = chkapproved is "1" or "on" ? "1" : "";
        ViewBag.ChkCanceled = chkcanceled is "1" or "on" ? "1" : "";

        return View("BindDataInvF_InventoryIn", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvFInventoryIn input)
    {
        input.FlagQR = Request.Form.ContainsKey("FlagQR") ? "1" : "0";
        var res = await biz.CreateInventoryInAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo phiếu nhập kho '{res.Data!.IF_InvInNo}' (PENDING).";
        return RedirectToAction(nameof(BindDataInvF_InventoryIn));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryInPatch input)
    {
        input.FlagQR = Request.Form.ContainsKey("FlagQR") ? "1" : "0";
        var res = await biz.UpdateInventoryInAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Sửa phiếu nhập kho '{res.Data!.IF_InvInNo}' thành công!";
        return RedirectToAction(nameof(BindDataInvF_InventoryIn));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var res = await biz.ApproveInventoryInAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Duyệt phiếu nhập kho '{res.Data!.IF_InvInNo}' thành công! (APPROVE)";
        return RedirectToAction(nameof(BindDataInvF_InventoryIn));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var res = await biz.CancelInventoryInAsync(id, null, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Hủy phiếu nhập kho '{res.Data!.IF_InvInNo}' thành công! (CANCEL)";
        return RedirectToAction(nameof(BindDataInvF_InventoryIn));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteInventoryInAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa phiếu nhập kho thành công.";
        return RedirectToAction(nameof(BindDataInvF_InventoryIn));
    }

    // ── Wave 4 (2/6): Chi tiết phiếu nhập kho Load_Table_InvF_InventoryInDtl ──
    [HttpGet("/InvF_InventoryIn/Load_Table_InvF_InventoryInDtl")]
    public Task<IActionResult> Load_Table_InvF_InventoryInDtlAlias(string? ifInvInNo, string? productCode, string? invCodeInActual, string? status, int page = 0, int recordcount = 20)
        => Load_Table_InvF_InventoryInDtl(ifInvInNo, productCode, invCodeInActual, status, page, recordcount);

    [HttpGet]
    public async Task<IActionResult> Load_Table_InvF_InventoryInDtl(string? ifInvInNo, string? productCode, string? invCodeInActual, string? status, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InventoryInDtls.AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInNo))
            q = q.Where(x => x.IF_InvInNo == ifInvInNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pat = $"%{productCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ProductCode, pat)
                          || (x.UserProductCode != null && EF.Functions.Like(x.UserProductCode, pat))
                          || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(invCodeInActual))
            q = q.Where(x => x.InvCodeInActual != null && EF.Functions.Like(x.InvCodeInActual, $"%{invCodeInActual.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(x => x.IF_InvInStatusDtl == status.Trim());

        var allFiltered = await q.OrderByDescending(x => x.Id).ToListAsync();
        var itemCount = allFiltered.Count;
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = allFiltered.Skip(page * recordcount).Take(recordcount).ToList();

        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.IfInvInNo = ifInvInNo ?? "";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvCodeInActual = invCodeInActual ?? "";
        ViewBag.Status = status ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.TotalQty = allFiltered.Sum(x => x.Qty);
        ViewBag.TotalValInvIn = allFiltered.Sum(x => x.ValInvIn);
        ViewBag.TotalValInDesc = allFiltered.Sum(x => x.ValInDesc);
        ViewBag.TotalValInAfterDesc = allFiltered.Sum(x => x.ValInAfterDesc);
        return View("Load_Table_InvF_InventoryInDtl", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDtl(InvFInventoryInDtl input)
    {
        var res = await biz.CreateInDtlAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã thêm dòng nhập kho '{res.Data!.ProductCode}' vào phiếu '{res.Data.IF_InvInNo}'.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl), new { ifInvInNo = input.IF_InvInNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDtl(int id, InvInDtlPatch input)
    {
        var res = await biz.UpdateInDtlAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật dòng nhập kho #{id} ({res.Data!.IF_InvInNo}).";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl), new { ifInvInNo = res.Data?.IF_InvInNo ?? input.IF_InvInNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDtl(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl));
        var res = await biz.ApproveVoucherInAsync(item.IF_InvInNo, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã duyệt đồng bộ {res.Data!.Count} dòng phiếu nhập '{item.IF_InvInNo}' → APPROVE (đã cộng tồn kho).";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl), new { ifInvInNo = item.IF_InvInNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtl(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl));
        var res = await biz.CancelVoucherInAsync(item.IF_InvInNo, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã hủy đồng bộ {res.Data!.Count} dòng phiếu nhập '{item.IF_InvInNo}' → CANCEL.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl), new { ifInvInNo = item.IF_InvInNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id)
    {
        var res = await biz.DeleteInDtlAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa dòng chi tiết phiếu nhập kho.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryInDtl));
    }
}

/// <summary>
/// Wave 3 (1/6): Port 1:1 TrademarkProtectionController + Views/TrademarkProtection/Index.cshtml.
/// Bảng: Inv_GenTimes (32 cột) + tái sử dụng Temp_PrintTemp + sinh Inv_InventoryVerifiedID.
/// </summary>
public partial class TrademarkProtectionController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? qrType)
    {
        var summary = await biz.GetTrademarkLicenseSummaryAsync();
        var gq = db.GenTimes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            gq = gq.Where(x => EF.Functions.Like(x.GenTimesNo, pat)
                            || (x.ProductCode != null && EF.Functions.Like(x.ProductCode, pat))
                            || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat))
                            || (x.PrintTempCode != null && EF.Functions.Like(x.PrintTempCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(qrType))
            gq = gq.Where(x => x.QRType != null && x.QRType == qrType.Trim().ToUpperInvariant());

        ViewBag.Summary = summary;
        ViewBag.PrintTemps = await db.PrintTemps.OrderByDescending(t => t.Id).ToListAsync();
        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.Q = q ?? "";
        ViewBag.QrType = qrType ?? "";
        return View(await gq.OrderByDescending(x => x.Id).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvGenTimes(InvGenTimes input)
    {
        input.FlagPIN = Request.Form.ContainsKey("FlagPIN") ? "1" : "0";
        input.FlagMap = Request.Form.ContainsKey("FlagMap") ? "1" : "0";
        var res = await biz.CreateGenTimesAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã phát hành đợt tem '{res.Data!.GenTimesNo}' ({res.Data.Qty} tem {res.Data.QRType}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteGenTimesAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa đợt sinh tem.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 3 (2/6): Port 1:1 OS_PrdCenter_Mst_SpecController + Views/OS_PrdCenter_Mst_Spec/Index.cshtml.
/// Bảng: Mst_Spec (41 cột).
/// </summary>
public class OS_PrdCenter_Mst_SpecController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? orgid, string? speccode, string? specname, string? spectype1, string? flagactive,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.MstSpecs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgid))
            q = q.Where(x => x.OrgID != null && x.OrgID == orgid.Trim());
        if (!string.IsNullOrWhiteSpace(speccode))
            q = q.Where(x => EF.Functions.Like(x.SpecCode, $"%{speccode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(specname))
            q = q.Where(x => EF.Functions.Like(x.SpecName, $"%{specname.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(spectype1))
            q = q.Where(x => x.SpecType1 != null && x.SpecType1 == spectype1.Trim());
        if (!string.IsNullOrWhiteSpace(flagactive))
            q = q.Where(x => x.FlagActive != null && x.FlagActive == flagactive.Trim());

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.NNTs = await db.MstNNTs.OrderBy(n => n.MST).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.OrgID = orgid ?? "";
        ViewBag.SpecCode = speccode ?? "";
        ViewBag.SpecName = specname ?? "";
        ViewBag.SpecType1 = spectype1 ?? "";
        ViewBag.FlagActive = flagactive ?? "";
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OSPrdCenterMstSpec input)
    {
        input.FlagHasSerial = Request.Form.ContainsKey("FlagHasSerial") ? "1" : "0";
        input.FlagHasLOT = Request.Form.ContainsKey("FlagHasLOT") ? "1" : "0";
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        var res = await biz.CreateMstSpecAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo thông số hàng hóa '{res.Data!.SpecCode}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSpecPatch input)
    {
        input.FlagHasSerial = Request.Form.ContainsKey("FlagHasSerial") ? "1" : "0";
        input.FlagHasLOT = Request.Form.ContainsKey("FlagHasLOT") ? "1" : "0";
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        var res = await biz.UpdateMstSpecAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật thông số hàng hóa '{res.Data!.SpecCode}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteMstSpecAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa hàng hóa thông số kỹ thuật.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 3 (3/6 & 5/6): Port 1:1 Mst_NNTController + Views/Mst_NNT/Update.cshtml + Detail.cshtml.
/// Bảng: Mst_NNT (64 cột). Dùng MstNNTPatch khi submit Update để KHÔNG wipe cột ẩn (CA, QtyLicense, LogoFilePath...).
/// </summary>
public partial class Mst_NNTController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(int? id, string? mst) => Update(id, mst);

    [HttpGet]
    public async Task<IActionResult> Update(int? id, string? mst)
    {
        var all = await db.MstNNTs.OrderBy(x => x.Id).ToListAsync();
        ViewBag.AllNNTs = all;
        var model = !string.IsNullOrWhiteSpace(mst)
            ? all.FirstOrDefault(x => string.Equals(x.MST, mst.Trim(), StringComparison.OrdinalIgnoreCase))
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());
        return View("Update", model ?? new MstNNT { FlagActive = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, MstNNTPatch input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpdateMstNNTAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Sửa chi nhánh / NNT '{res.Data!.MST}' thành công!";
        return RedirectToAction(nameof(Update), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int? id, string? mst)
    {
        var all = await db.MstNNTs.OrderBy(x => x.Id).ToListAsync();
        ViewBag.AllNNTs = all;
        var model = !string.IsNullOrWhiteSpace(mst)
            ? all.FirstOrDefault(x => string.Equals(x.MST, mst.Trim(), StringComparison.OrdinalIgnoreCase))
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());
        return View("Detail", model ?? new MstNNT { FlagActive = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstNNT input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateMstNNTAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update));
        }
        TempData["Success"] = $"Đã thêm đơn vị / NNT '{res.Data!.MST}'.";
        return RedirectToAction(nameof(Update), new { id = res.Data.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteMstNNTAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa đơn vị / NNT.";
        return RedirectToAction(nameof(Update));
    }
}

/// <summary>
/// Wave 3 (6/6): Port 1:1 Inv_InventoryVerifiedIDController + Views/Inv_InventoryVerifiedID/Index.cshtml.
/// Bảng: Inv_InventoryVerifiedID (74 cột).
/// </summary>
public partial class Inv_InventoryVerifiedIDController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? orgid, string? productcode, string? idno, string? canboxno,
        string? mapiddtimeutcfrom, string? mapiddtimeutcto,
        int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var q = db.InventoryVerifiedIDs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgid))
            q = q.Where(x => x.OrgID != null && x.OrgID == orgid.Trim());
        if (!string.IsNullOrWhiteSpace(productcode))
        {
            var pk = productcode.Trim();
            q = q.Where(x => (x.ProductCode != null && x.ProductCode == pk)
                          || (x.mp_ProductCodeUser != null && x.mp_ProductCodeUser == pk));
        }
        if (!string.IsNullOrWhiteSpace(idno))
            q = q.Where(x => EF.Functions.Like(x.IDNo, $"%{idno.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(canboxno))
        {
            var cb = $"%{canboxno.Trim()}%";
            q = q.Where(x => (x.CanNo != null && EF.Functions.Like(x.CanNo, cb))
                          || (x.BoxNo != null && EF.Functions.Like(x.BoxNo, cb)));
        }
        if (!string.IsNullOrWhiteSpace(mapiddtimeutcfrom))
        {
            var f = mapiddtimeutcfrom.Trim() + " 00:00:00";
            q = q.Where(x => x.MapIDDTimeUTC != null && string.Compare(x.MapIDDTimeUTC, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(mapiddtimeutcto))
        {
            var t = mapiddtimeutcto.Trim() + " 23:59:59";
            q = q.Where(x => x.MapIDDTimeUTC != null && string.Compare(x.MapIDDTimeUTC, t) <= 0);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.AreaCheck = await biz.CheckAreaByVerifiedIDAsync(idno, productcode);
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.OrgID = orgid ?? "";
        ViewBag.ProductCode = productcode ?? "";
        ViewBag.IDNo = idno ?? "";
        ViewBag.CanBoxNo = canboxno ?? "";
        ViewBag.MapIDDTimeUTCFrom = mapiddtimeutcfrom ?? "";
        ViewBag.MapIDDTimeUTCTo = mapiddtimeutcto ?? "";
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvInventoryVerifiedID input)
    {
        input.FlagPIN = Request.Form.ContainsKey("FlagPIN") ? "1" : "0";
        input.FlagNG = Request.Form.ContainsKey("FlagNG") ? "1" : "0";
        var res = await biz.CreateVerifiedIDAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo mã xác thực '{res.Data!.IDNo}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateWarranty(int id, string? phoneNoUser, string? dealerNameUser, string? areaName)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var res = await biz.ActivateWarrantyVerifiedIDAsync(id, phoneNoUser, dealerNameUser, areaName, ip, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã kích hoạt bảo hành mã '{res.Data!.IDNo}' (Số BH: {res.Data.WarrantyNo}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteVerifiedIDAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa mã xác thực kho.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 4 (1/6): Port 1:1 Mst_ProductController + Views/Mst_Product/Index.cshtml.
/// Bảng: Mst_Product (68 cột, lọc ProductCodeUserName/ProductGrpCode/ProductType/FlagActive + batch Stop/Active/Delete).
/// </summary>
public partial class Mst_ProductController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? productCodeUserName,
        string? productGrpCode,
        string? ckbproduct,
        string? ckbservices,
        string? ckbcombo,
        string? flagactive,
        string? attrKeyword,
        int page = 0,
        int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.Products.AsQueryable();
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
            q = q.Where(p => p.ProductGrpCode == productGrpCode.Trim());

        var types = new List<string>();
        if (ckbproduct is "1" or "true" or "on") types.Add("PRODUCT");
        if (ckbservices is "1" or "true" or "on") types.Add("SERVICE");
        if (ckbcombo is "1" or "true" or "on") types.Add("COMBO");
        if (types.Count > 0)
            q = q.Where(p => p.ProductType != null && types.Contains(p.ProductType));

        if (!string.IsNullOrWhiteSpace(flagactive))
            q = q.Where(p => p.FlagActive == flagactive.Trim());

        if (!string.IsNullOrWhiteSpace(attrKeyword))
        {
            var pat = $"%{attrKeyword.Trim()}%";
            q = q.Where(p => (p.ListAttribute != null && EF.Functions.Like(p.ListAttribute, pat))
                          || (p.ProductStd != null && EF.Functions.Like(p.ProductStd, pat))
                          || (p.ProductOrigin != null && EF.Functions.Like(p.ProductOrigin, pat)));
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(p => p.Code).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var groups = await db.Products.AsNoTracking()
            .Where(p => p.ProductGrpCode != null && p.ProductGrpCode != "")
            .Select(p => new { Code = p.ProductGrpCode!, Name = p.mpg_ProductGrpName ?? p.ProductGrpCode! })
            .Distinct()
            .OrderBy(g => g.Code)
            .ToListAsync();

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
        ViewBag.AttrKeyword = attrKeyword ?? "";
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> StopProducts([FromForm] int[] ids)
    {
        var res = await biz.BatchSetProductActiveAsync(ids ?? Array.Empty<int>(), false, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ngừng kinh doanh {res.Data} hàng hóa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ActiveProducts([FromForm] int[] ids)
    {
        var res = await biz.BatchSetProductActiveAsync(ids ?? Array.Empty<int>(), true, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã kích hoạt kinh doanh {res.Data} hàng hóa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProducts([FromForm] int[] ids)
    {
        var res = await biz.BatchDeleteProductsAsync(ids ?? Array.Empty<int>());
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã xóa {res.Data} hàng hóa.";
        return RedirectToAction(nameof(Index));
    }

    // ── Wave 5 (1/6): Mst_Product Create / Update / Detail (3 tabs V21 + chống mất dữ liệu ẩn) ──
    private string FormFlag(string key, string fallback = "0")
    {
        if (!Request.Form.ContainsKey(key)) return fallback;
        return Request.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var nextNo = await db.Products.CountAsync() + 1;
        ViewBag.AllProducts = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        return View(new Product
        {
            OrgID = "ORG001",
            NetworkID = "NET001",
            ProductCode = $"PRD.SP{nextNo:D3}",
            ProductCodeBase = $"PRD.SP{nextNo:D3}",
            ProductCodeRoot = $"PRD.SP{nextNo:D3}",
            ProductLevelSys = "ROOTPRD",
            ProductType = "PRODUCT",
            ValConvert = 1,
            FlagSell = "1",
            FlagBuy = "1",
            FlagActive = "1",
            FlagProduct = "1",
            WarrantyMonths = 12
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product input)
    {
        input.FlagActive = FormFlag("FlagActive", "1");
        input.FlagSell = FormFlag("FlagSell", "1");
        input.FlagBuy = FormFlag("FlagBuy", "1");
        input.FlagFG = FormFlag("FlagFG", "0");
        input.FlagSerial = FormFlag("FlagSerial", "0");
        input.FlagLot = FormFlag("FlagLot", "0");
        var res = await biz.ValidateAndCreateProductAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.AllProducts = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
            return View(input);
        }
        TempData["Success"] = $"Đã tạo mới hàng hóa '{res.Data!.ProductCodeUser} — {res.Data.ProductName}'.";
        return RedirectToAction(nameof(Detail), new { id = res.Data.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Update(int? id)
    {
        var all = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.AllProducts = all;
        var item = (id.HasValue && id.Value > 0 ? all.FirstOrDefault(p => p.Id == id.Value) : null) ?? all.FirstOrDefault();
        if (item == null)
        {
            TempData["Error"] = "Chưa có hàng hóa nào để cập nhật.";
            return RedirectToAction(nameof(Create));
        }
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ProductPatch input)
    {
        var existing = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (existing == null) return NotFound();

        var isL2 = string.Equals(existing.ProductLevelSys, "L2PRD", StringComparison.OrdinalIgnoreCase);
        var hasUsed = !string.IsNullOrWhiteSpace(existing.DTimeUsed);

        input.FlagActive = FormFlag("FlagActive", existing.FlagActive ?? "1");
        input.FlagSell = FormFlag("FlagSell", existing.FlagSell ?? "1");
        input.FlagBuy = FormFlag("FlagBuy", existing.FlagBuy ?? "1");
        input.FlagFG = FormFlag("FlagFG", existing.FlagFG ?? "0");
        if (!hasUsed)
        {
            input.FlagSerial = FormFlag("FlagSerial", existing.FlagSerial ?? "0");
            input.FlagLot = FormFlag("FlagLot", existing.FlagLot ?? "0");
        }
        else
        {
            input.FlagSerial = null;
            input.FlagLot = null;
        }
        if (isL2)
        {
            if (!Request.Form.ContainsKey("ProductType")) input.ProductType = null;
            if (!Request.Form.ContainsKey("ProductGrpCode")) input.ProductGrpCode = null;
            if (!Request.Form.ContainsKey("UnitCode")) input.UnitCode = null;
        }

        if (!Request.Form.ContainsKey("ProductImagePathList")) input.ProductImagePathList = null;
        if (!Request.Form.ContainsKey("ProductFilePathList")) input.ProductFilePathList = null;
        if (!Request.Form.ContainsKey("ProductCodeNetwork")) input.ProductCodeNetwork = null;
        if (!Request.Form.ContainsKey("mpt_ProductTypeName")) input.mpt_ProductTypeName = null;
        if (!Request.Form.ContainsKey("mvat_VATRate")) input.mvat_VATRate = null;
        if (!Request.Form.ContainsKey("ProductDelType")) input.ProductDelType = null;
        if (!Request.Form.ContainsKey("DTimeUsed")) input.DTimeUsed = null;
        if (!Request.Form.ContainsKey("SolutionCode")) input.SolutionCode = null;
        if (!Request.Form.ContainsKey("ppdtl_ValPrice")) input.ppdtl_ValPrice = null;
        if (!Request.Form.ContainsKey("ELTSMSTId")) input.ELTSMSTId = null;

        var res = await biz.ValidateAndUpdateProductAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.AllProducts = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
            return View(existing);
        }
        TempData["Success"] = $"Đã cập nhật hàng hóa '{res.Data!.ProductCodeUser} — {res.Data.ProductName}'.";
        return RedirectToAction(nameof(Detail), new { id = res.Data.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }
}

/// <summary>
/// Wave 4 (3/6): Port 1:1 Inv_InventoryBoxController + Views/Inv_InventoryBox/Index.cshtml.
/// Bảng: Inv_InventoryBox (13 cột, lọc exact QR_BoxNo/FlagUsed/FlagMap + fromdate/todate + sinh lô mã hộp).
/// </summary>
public class Inv_InventoryBoxController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        string? orgid, int qty = 100, string? fromdate = null, string? todate = null,
        string? tt = null, string? ttnk = null, string? qr_hop = null,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.InventoryBoxes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgid))
            q = q.Where(x => x.OrgID == orgid.Trim());
        if (!string.IsNullOrWhiteSpace(tt))
            q = q.Where(x => x.FlagUsed == tt.Trim());
        if (!string.IsNullOrWhiteSpace(ttnk))
            q = q.Where(x => x.FlagMap == ttnk.Trim());
        if (!string.IsNullOrWhiteSpace(qr_hop))
        {
            var code = qr_hop.Trim();
            q = q.Where(x => x.QR_BoxNo == code || x.BoxNo == code);
        }
        if (!string.IsNullOrWhiteSpace(fromdate))
        {
            var fromStr = fromdate.Trim() + " 00:00:00";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(todate))
        {
            var toStr = todate.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, toStr) <= 0);
        }

        if (qty <= 0) qty = 100;
        var baseQuery = q.OrderByDescending(x => x.Id).Take(qty);
        var itemCount = await baseQuery.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await baseQuery.Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.OrgID = orgid ?? "ORG001";
        ViewBag.Qty = qty;
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.FlagUsed = tt ?? "";
        ViewBag.FlagMap = ttnk ?? "";
        ViewBag.QR_BoxNo = qr_hop ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? orgId, string? networkId, int qty, string? remark)
    {
        var res = await biz.GenerateInventoryBoxesAsync(orgId, networkId, qty, remark, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã sinh {res.Data!.Count} mã hộp (đợt {res.Data[0].GenTimesBoxNo}).";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUsed(int id, string nextVal)
    {
        var res = await biz.UpdateInventoryBoxAsync(id, new InventoryBoxPatch { FlagUsed = nextVal }, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật trạng thái in mã hộp '{res.Data!.BoxNo}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMap(int id, string nextVal)
    {
        var res = await biz.UpdateInventoryBoxAsync(id, new InventoryBoxPatch { FlagMap = nextVal }, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật trạng thái nhập kho mã hộp '{res.Data!.BoxNo}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteInventoryBoxAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa mã hộp.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 4 (4/6, 5/6, 6/6): Port 1:1 RegisterController (Create, CreateNetwork, CreateNetworkNoCreateOrg).
/// Bảng: Mst_NNT + Sys_User + Mst_Network + Inos_LicOrder.
/// </summary>
public partial class RegisterController(AppDbContext db, IInBrandBizService biz) : Controller
{
    private async Task PopulateRegisterLookupsAsync()
    {
        ViewBag.Networks = await db.MstNetworks.AsNoTracking().OrderBy(n => n.NetworkID).ToListAsync();
        ViewBag.Users = await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.RecentOrders = await db.InosLicOrders.AsNoTracking().OrderByDescending(o => o.Id).Take(10).ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Create(string? promote)
    {
        await PopulateRegisterLookupsAsync();
        return View(new RegisterCreateRequest { DiscountCode = promote, DLCode = "idocNet", PackageId = "PKG-PRO", PackageName = "Gói Chuyên nghiệp InBrand Pro", PackagePrice = 6000000, Qty = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegisterCreateRequest req)
    {
        var res = await biz.RegisterCreateAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateRegisterLookupsAsync();
            return View(req);
        }
        TempData["Success"] = $"Đăng ký thành công! Tổ chức '{res.Data!.Nnt.NNTFullName}' — Network '{res.Data.Network!.NetworkID}' — Đơn hàng '{res.Data.Order.OrderNo}' (Tổng: {res.Data.Order.TotalCost:N0} đ).";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public async Task<IActionResult> CreateNetwork(string? promote, string? userCodeLogin)
    {
        await PopulateRegisterLookupsAsync();
        var defaultUser = !string.IsNullOrWhiteSpace(userCodeLogin)
            ? userCodeLogin
            : await db.SysUsers.AsNoTracking().OrderBy(u => u.Id).Select(u => u.UserCode).FirstOrDefaultAsync();
        return View(new RegisterCreateNetworkRequest { UserCodeLogin = defaultUser, DiscountCode = promote, DLCode = "idocNet", PackageId = "PKG-PRO", PackageName = "Gói Chuyên nghiệp InBrand Pro", PackagePrice = 6000000, Qty = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNetwork(RegisterCreateNetworkRequest req)
    {
        var res = await biz.RegisterCreateNetworkAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateRegisterLookupsAsync();
            return View(req);
        }
        TempData["Success"] = $"Đã tạo mạng lưới mới '{res.Data!.Network!.NetworkID}' & tổ chức '{res.Data.Nnt.NNTFullName}' — Đơn '{res.Data.Order.OrderNo}'.";
        return RedirectToAction(nameof(CreateNetwork), new { userCodeLogin = req.UserCodeLogin });
    }

    [HttpGet]
    public async Task<IActionResult> CreateNetworkNoCreateOrg(string? inosNetwork, string? promote, string? userCodeLogin)
    {
        await PopulateRegisterLookupsAsync();
        var defaultUser = !string.IsNullOrWhiteSpace(userCodeLogin)
            ? userCodeLogin
            : await db.SysUsers.AsNoTracking().OrderBy(u => u.Id).Select(u => u.UserCode).FirstOrDefaultAsync();
        var defaultNet = !string.IsNullOrWhiteSpace(inosNetwork)
            ? inosNetwork
            : await db.MstNetworks.AsNoTracking().OrderBy(n => n.Id).Select(n => n.NetworkID).FirstOrDefaultAsync();
        return View(new RegisterCreateNetworkNoOrgRequest { UserCodeLogin = defaultUser, InosNetwork = defaultNet, DiscountCode = promote, DLCode = "idocNet", PackageId = "PKG-PRO", PackageName = "Gói Chuyên nghiệp InBrand Pro", PackagePrice = 6000000, Qty = 1 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNetworkNoCreateOrg(RegisterCreateNetworkNoOrgRequest req)
    {
        var res = await biz.RegisterCreateNetworkNoCreateOrgAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateRegisterLookupsAsync();
            return View(req);
        }
        TempData["Success"] = $"Đã gắn đơn vị '{res.Data!.Nnt.NNTFullName}' vào mạng lưới có sẵn '{res.Data.Network!.NetworkID}' (không tạo Org mới) — Đơn '{res.Data.Order.OrderNo}'.";
        return RedirectToAction(nameof(CreateNetworkNoCreateOrg), new { inosNetwork = req.InosNetwork, userCodeLogin = req.UserCodeLogin });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PayOrder(int orderId, string paymentMethod, string? returnAction)
    {
        var res = await biz.PayRegisterOrderAsync(orderId, paymentMethod, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã xác nhận thanh toán đơn '{res.Data!.OrderNo}' ({res.Data.PaymentMethod} → PAID).";
        return RedirectToAction(returnAction is "CreateNetwork" or "CreateNetworkNoCreateOrg" ? returnAction : nameof(Create));
    }
}

/// <summary>
/// Wave 5 (2/6): Port 1:1 Mst_InventoryController (23 cột nguồn).
/// </summary>
public class Mst_InventoryController(AppDbContext db, IInBrandBizService biz) : Controller
{
    private string FormFlag(string key)
        => Request.Form.ContainsKey(key) && Request.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";

    [HttpGet]
    public async Task<IActionResult> Index(
        string? invCode, string? invName, string? invType, string? flagActive, string? flagInOut,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.MstInventories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var code = invCode.Trim();
            q = q.Where(x => x.InvCode == code);
        }
        if (!string.IsNullOrWhiteSpace(invName))
            q = q.Where(x => EF.Functions.Like(x.InvName, $"%{invName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(invType))
        {
            var t = invType.Trim();
            q = q.Where(x => x.InvType == t);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(flagInOut))
        {
            var fio = flagInOut.Trim();
            q = q.Where(x => x.FlagIn_Out == fio);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.InvBUCode).ThenBy(x => x.InvCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.InvCode = invCode ?? "";
        ViewBag.InvName = invName ?? "";
        ViewBag.InvType = invType ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.FlagInOut = flagInOut ?? "";
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Parents = await db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InvCode).ToListAsync();
        return View(new MstInventory { OrgID = "ORG001", NetworkID = "NET001", InvType = "KHOBAN", InvLevelType = "CN", FlagActive = "1", FlagIn_Out = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstInventory input)
    {
        input.FlagActive = FormFlag("FlagActive");
        input.FlagIn_Out = FormFlag("FlagIn_Out");
        var res = await biz.CreateInventoryAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.Parents = await db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InvCode).ToListAsync();
            return View(input);
        }
        TempData["Success"] = $"Đã tạo mới kho '{res.Data!.InvCode} — {res.Data.InvName}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var item = await db.MstInventories.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        ViewBag.Parents = await db.MstInventories.AsNoTracking().Where(x => x.Id != id && x.FlagActive == "1").OrderBy(x => x.InvCode).ToListAsync();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, MstInventoryPatch input)
    {
        input.FlagActive = FormFlag("FlagActive");
        input.FlagIn_Out = FormFlag("FlagIn_Out");
        var res = await biz.UpdateInventoryAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update), new { id });
        }
        TempData["Success"] = $"Đã cập nhật kho '{res.Data!.InvCode}'.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteInventoryAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa kho thành công.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 5 (3/6): Port 1:1 Mst_KDEController (16 cột nguồn).
/// </summary>
public partial class Mst_KDEController(AppDbContext db, IInBrandBizService biz) : Controller
{
    private string FormFlag(string key)
        => Request.Form.ContainsKey(key) && Request.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";

    [HttpGet]
    public async Task<IActionResult> Index(
        string? kdeCode, string? kdedesc, string? dataType, string? flagActive,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.MstKDEs.AsQueryable();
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
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MstKde { NetworkID = "NET001", DataType = "STRING", FlagList = "1", FlagQuery = "1", FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstKde input)
    {
        input.FlagList = FormFlag("FlagList");
        input.FlagQuery = FormFlag("FlagQuery");
        input.FlagActive = FormFlag("FlagActive");
        input.FlagOSOrgView = FormFlag("FlagOSOrgView");
        input.FlagKey = FormFlag("FlagKey");
        var res = await biz.CreateKdeAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View(input);
        }
        TempData["Success"] = $"Đã tạo mới KDE '{res.Data!.KDECode}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var item = await db.MstKDEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, MstKdePatch input)
    {
        input.FlagList = FormFlag("FlagList");
        input.FlagQuery = FormFlag("FlagQuery");
        input.FlagActive = FormFlag("FlagActive");
        input.FlagOSOrgView = FormFlag("FlagOSOrgView");
        input.FlagKey = FormFlag("FlagKey");
        var res = await biz.UpdateKdeAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update), new { id });
        }
        TempData["Success"] = $"Đã cập nhật KDE '{res.Data!.KDECode}'.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await db.MstKDEs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteKdeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa KDE thành công.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 5 (4/6): Port 1:1 Mst_CTEController (12 cột nguồn).
/// </summary>
public partial class Mst_CTEController(AppDbContext db, IInBrandBizService biz) : Controller
{
    private string FormFlag(string key)
        => Request.Form.ContainsKey(key) && Request.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";

    [HttpGet]
    public async Task<IActionResult> Index(
        string? cteCode, string? ctedesc, string? tplVECode, string? flagActive,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.MstCTEs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var code = cteCode.Trim();
            q = q.Where(x => x.CTECode == code);
        }
        if (!string.IsNullOrWhiteSpace(ctedesc))
        {
            var pat = $"%{ctedesc.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CTECode, pat) || EF.Functions.Like(x.CTEDesc, pat));
        }
        if (!string.IsNullOrWhiteSpace(tplVECode))
        {
            var tv = tplVECode.Trim();
            q = q.Where(x => x.TplVECode == tv);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.CTECode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.CTECode = cteCode ?? "";
        ViewBag.CTEDesc = ctedesc ?? "";
        ViewBag.TplVECode = tplVECode ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MstCte { NetworkID = "NET001", TplVECode = "TPLVE01", FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCte input)
    {
        input.FlagActive = FormFlag("FlagActive");
        var res = await biz.CreateCteAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View(input);
        }
        TempData["Success"] = $"Đã tạo mới CTE '{res.Data!.CTECode}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var item = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, MstCtePatch input)
    {
        input.FlagActive = FormFlag("FlagActive");
        var res = await biz.UpdateCteAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update), new { id });
        }
        TempData["Success"] = $"Đã cập nhật CTE '{res.Data!.CTECode}'.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteCteAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa CTE thành công.";
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>
/// Wave 5 (5/6): Port 1:1 Mst_CustomerTypeController (7 cột nguồn).
/// </summary>
public class Mst_CustomerTypeController(AppDbContext db, IInBrandBizService biz) : Controller
{
    private string FormFlag(string key)
        => Request.Form.ContainsKey(key) && Request.Form[key].Any(v => v is "1" or "true" or "on") ? "1" : "0";

    [HttpGet]
    public async Task<IActionResult> Index(
        string? customerType, string? customerTypeName, string? flagActive,
        int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var q = db.MstCustomerTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var code = customerType.Trim();
            q = q.Where(x => x.CustomerType == code);
        }
        if (!string.IsNullOrWhiteSpace(customerTypeName))
            q = q.Where(x => EF.Functions.Like(x.CustomerTypeName, $"%{customerTypeName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var itemCount = await q.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await q.OrderBy(x => x.CustomerType).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        ViewBag.CustomerType = customerType ?? "";
        ViewBag.CustomerTypeName = customerTypeName ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        return View(items);
    }

    [HttpGet]
    public IActionResult Create()
        => View(new MstCustomerType { NetworkID = "NET001", FlagActive = "1" });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstCustomerType input)
    {
        input.FlagActive = FormFlag("FlagActive");
        var res = await biz.CreateCustomerTypeAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View(input);
        }
        TempData["Success"] = $"Đã tạo mới loại khách hàng '{res.Data!.CustomerType}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, MstCustomerTypePatch input)
    {
        input.FlagActive = FormFlag("FlagActive");
        var res = await biz.UpdateCustomerTypeAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Update), new { id });
        }
        TempData["Success"] = $"Đã cập nhật loại khách hàng '{res.Data!.CustomerType}'.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var item = await db.MstCustomerTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await biz.DeleteCustomerTypeAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa loại khách hàng thành công.";
        return RedirectToAction(nameof(Index));
    }
}
