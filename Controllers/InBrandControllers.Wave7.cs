using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 7 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: RptSvND_ExchangePoint/BindDataRptSvND_ExchangePoint.cshtml ──
public class RptSvND_ExchangePointController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/RptSvND_ExchangePoint")]
    [HttpGet("/RptSvND_ExchangePoint/Index")]
    [HttpGet("/RptSvND_ExchangePoint/BindDataRptSvND_ExchangePoint")]
    public async Task<IActionResult> BindDataRptSvND_ExchangePoint(string? phonenumber, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var phone = (phonenumber ?? "").Trim();
        var spQuery = db.RptSvNDStorePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phone)) spQuery = spQuery.Where(x => x.PhoneNumber == phone);

        var storePoints = await spQuery.OrderBy(x => x.ProgramNo).ToListAsync();
        var policyDtls = await db.RptSvNDPlcExchangePolicyDtls.AsNoTracking().OrderBy(x => x.ProductCode).ToListAsync();

        var exQuery = db.RptSvNDExchangePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phone)) exQuery = exQuery.Where(x => x.PhoneNumber == phone);
        var itemCount = await exQuery.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var exchanges = await exQuery.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.PhoneNumber = phone;
        ViewBag.StorePoints = storePoints;
        ViewBag.PolicyDtls = policyDtls;
        ViewBag.ExchangeNo = $"EX-{DateTime.UtcNow:yyyyMMddHHmmss}";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataRptSvND_ExchangePoint", exchanges);
    }

    [HttpPost("/RptSvND_ExchangePoint/Save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string phonenumber, string? customerName, string? customerAddress, string? exchangeNo, string? remark, string[]? productCode, decimal[]? qty)
    {
        var items = new List<ExchangePointSaveItem>();
        if (productCode != null)
        {
            for (var i = 0; i < productCode.Length; i++)
            {
                var q = qty != null && i < qty.Length ? qty[i] : 0;
                if (!string.IsNullOrWhiteSpace(productCode[i]) && q > 0)
                    items.Add(new ExchangePointSaveItem { ProductCode = productCode[i].Trim(), Qty = q });
            }
        }
        var res = await biz.SaveExchangePointAsync(new ExchangePointSaveRequest
        {
            ExchangeNo = exchangeNo,
            PhoneNumber = phonenumber ?? "",
            CustomerName = customerName,
            CustomerAddress = customerAddress,
            Remark = remark,
            Items = items
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Xác nhận đổi quà thành công! Phiếu {res.Data!.Master.ExchangeNo} (đã trừ {res.Data.Master.ValUsedPoint:N0} điểm)."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataRptSvND_ExchangePoint), new { phonenumber });
    }

    [HttpPost("/RptSvND_ExchangePoint/Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string? phonenumber)
    {
        var res = await biz.DeleteExchangePointAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa phiếu đổi điểm." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataRptSvND_ExchangePoint), new { phonenumber });
    }
}

// ── 2/12: RptSvND_StorePoint/BindDataStorePoint.cshtml ──
public class RptSvND_StorePointController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/RptSvND_StorePoint")]
    [HttpGet("/RptSvND_StorePoint/Index")]
    [HttpGet("/RptSvND_StorePoint/BindDataStorePoint")]
    public async Task<IActionResult> BindDataStorePoint(string? phonenumber, string? programno, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.RptSvNDStorePoints.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phonenumber))
            query = query.Where(x => x.PhoneNumber == phonenumber.Trim());
        if (!string.IsNullOrWhiteSpace(programno))
            query = query.Where(x => x.ProgramNo != null && EF.Functions.Like(x.ProgramNo, $"%{programno.Trim()}%"));

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        var details = await db.RptSvNDStorePointDtls.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();

        ViewBag.PhoneNumber = phonenumber ?? "";
        ViewBag.ProgramNo = programno ?? "";
        ViewBag.Details = details;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataStorePoint", items);
    }

    [HttpPost("/RptSvND_StorePoint/Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RptSvNDStorePoint input)
    {
        input.FlagActive = Request.Form["FlagActive"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.CreateStorePointAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận tích điểm cho SĐT {res.Data!.PhoneNumber}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(BindDataStorePoint), new { phonenumber = input.PhoneNumber });
    }
}

// ── 3/12: TrademarkProtection/BindDataTem.cshtml ──
public partial class TrademarkProtectionController
{
    [HttpGet("/TrademarkProtection/BindDataTem")]
    public async Task<IActionResult> BindDataTem(string? printtemptype, string? businesstype, string? temptype, string? q, int page = 0, int recordcount = 12)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 12;

        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(printtemptype)) query = query.Where(x => x.PrintTempType == printtemptype.Trim());
        if (!string.IsNullOrWhiteSpace(businesstype)) query = query.Where(x => x.BusinessType == businesstype.Trim());
        if (!string.IsNullOrWhiteSpace(temptype)) query = query.Where(x => x.TempType == temptype.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat))
                                  || (x.PrintTempDesc != null && EF.Functions.Like(x.PrintTempDesc, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.PrintTempType = printtemptype ?? "";
        ViewBag.BusinessType = businesstype ?? "";
        ViewBag.TempType = temptype ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("BindDataTem", items);
    }
}

// ── 4/12, 8/12, 10/12: InventoryOutController (ComboAppr, TabXacThuc, ShowTonKho) ──
public partial class InventoryOutController
{
    [HttpGet("/InventoryOut/ComboAppr")]
    [HttpGet("/InvF_InventoryOut/ComboAppr")]
    public async Task<IActionResult> ComboAppr(string? ifInvOutNo, string? productCodeRoot, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InventoryOutDtls.AsNoTracking().Where(x => x.ProductType == "COMBO" || (x.ProductCodeRoot != null && x.ProductCodeRoot != x.ProductCode));
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) query = query.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        if (!string.IsNullOrWhiteSpace(productCodeRoot)) query = query.Where(x => x.ProductCodeRoot == productCodeRoot.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.IF_InvOutNo = ifInvOutNo ?? "";
        ViewBag.ProductCodeRoot = productCodeRoot ?? "";
        ViewBag.Vouchers = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("ComboAppr", items);
    }

    [HttpGet("/InventoryOut/TabXacThuc")]
    [HttpGet("/InvF_InventoryOut/TabXacThuc")]
    public async Task<IActionResult> TabXacThuc(string? ifInvOutNo, string? qrCode, string? qrType, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInventoryOutQRs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) query = query.Where(x => x.IF_InvOutNo == ifInvOutNo.Trim());
        if (!string.IsNullOrWhiteSpace(qrCode)) query = query.Where(x => EF.Functions.Like(x.QRCode, $"%{qrCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(qrType)) query = query.Where(x => x.QRType == qrType.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.IF_InvOutNo = ifInvOutNo ?? "";
        ViewBag.QRCode = qrCode ?? "";
        ViewBag.QRType = qrType ?? "";
        ViewBag.Vouchers = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("TabXacThuc", items);
    }

    [HttpPost("/InventoryOut/AddOutQR"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddOutQR(InvFInventoryOutQR input)
    {
        var res = await biz.AddInventoryOutQRAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghép mã xác thực {res.Data!.QRCode} ({res.Data.QRType}) vào phiếu {res.Data.IF_InvOutNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(TabXacThuc), new { ifInvOutNo = input.IF_InvOutNo });
    }

    [HttpPost("/InventoryOut/DeleteOutQR/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOutQR(int id, string? ifInvOutNo)
    {
        var res = await biz.DeleteInventoryOutQRAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa mã xác thực xuất kho." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(TabXacThuc), new { ifInvOutNo });
    }

    [HttpGet("/InventoryOut/ShowTonKho")]
    [HttpGet("/InvF_InventoryOut/ShowTonKho")]
    public async Task<IActionResult> ShowTonKho(string? productCode, string? invCode, string? ifInvOutNo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvInventoryBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode)) query = query.Where(x => x.ProductCode == productCode.Trim() || x.mp_ProductCodeBase == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(invCode)) query = query.Where(x => x.InvCode == invCode.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvCode = invCode ?? "";
        ViewBag.IF_InvOutNo = ifInvOutNo ?? "PXK20260001";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(x => x.InvCode).ToListAsync();
        ViewBag.OutDetails = await db.InventoryOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == (ifInvOutNo ?? "PXK20260001")).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("ShowTonKho", items);
    }

    [HttpPost("/InventoryOut/SaveTonKho"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTonKho(InvInventoryBalance input)
    {
        var res = await biz.UpsertInventoryBalanceAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật tồn kho {res.Data!.ProductCode} tại {res.Data.InvCode}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowTonKho), new { productCode = input.ProductCode });
    }
}

// ── 6/12: PrintTempController (Tab_SelectTemp) ──
public partial class PrintTempController
{
    [HttpGet("/PrintTemp/Tab_SelectTemp")]
    [HttpGet("/Temp_PrintTemp/Tab_SelectTemp")]
    public async Task<IActionResult> Tab_SelectTemp(string? q, string? printTempType, string? flagPin, int page = 0, int recordcount = 8)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 8;

        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat))
                                  || (x.NNTName != null && EF.Functions.Like(x.NNTName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(printTempType)) query = query.Where(x => x.PrintTempType == printTempType.Trim());
        if (!string.IsNullOrWhiteSpace(flagPin)) query = query.Where(x => x.FlagPIN == flagPin.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        ViewBag.Q = q ?? "";
        ViewBag.PrintTempType = printTempType ?? "";
        ViewBag.FlagPIN = flagPin ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Tab_SelectTemp", items);
    }
}

// ── 5/12, 7/12, 9/12: OrderTempController (Tab_InfoOrderTemp, Tab_ThanhToan, Template_Ord_OrderTemp) ──
public partial class OrderTempController
{
    [HttpGet("/OrderTemp/Tab_InfoOrderTemp")]
    [HttpGet("/Ord_OrderTemp/Tab_InfoOrderTemp")]
    public async Task<IActionResult> Tab_InfoOrderTemp(string? orderSRNoSys, int page = 0, int recordcount = 10)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 10;

        var orders = await db.OrdOrderTemps.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var selectedNo = string.IsNullOrWhiteSpace(orderSRNoSys) ? (orders.FirstOrDefault()?.OrderSRNoSys ?? "ORD-SYS-001") : orderSRNoSys.Trim();
        var order = orders.FirstOrDefault(x => x.OrderSRNoSys == selectedNo) ?? new OrdOrderTemp { OrderSRNoSys = selectedNo };
        var dtls = await db.OrdOrderTempDtls.AsNoTracking().Where(d => d.OrderSRNoSys == selectedNo).OrderBy(d => d.Id).ToListAsync();

        var tplQuery = db.PrintTemps.AsNoTracking().Where(x => x.FlagActive == "1");
        var itemCount = await tplQuery.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var printTemps = await tplQuery.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Orders = orders;
        ViewBag.SelectedOrder = order;
        ViewBag.PrintTemps = printTemps;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Tab_InfoOrderTemp", dtls);
    }

    [HttpPost("/OrderTemp/SaveTabInfoOrderTemp"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTabInfoOrderTemp(string orderSRNoSys, string? estimatedDeliverDate, string? remark, string[]? productCode, string[]? productName, decimal[]? qtyOrd, decimal[]? upOrd, decimal[]? upDc)
    {
        var lines = new List<OrdOrderTempDtl>();
        if (productCode != null)
        {
            for (var i = 0; i < productCode.Length; i++)
            {
                var q = qtyOrd != null && i < qtyOrd.Length ? qtyOrd[i] : 0;
                if (string.IsNullOrWhiteSpace(productCode[i]) || q <= 0) continue;
                lines.Add(new OrdOrderTempDtl
                {
                    ProductCode = productCode[i].Trim(),
                    ProductName = productName != null && i < productName.Length ? productName[i] : productCode[i].Trim(),
                    QtyOrd = q,
                    UPOrd = upOrd != null && i < upOrd.Length ? upOrd[i] : 0,
                    UPDc = upDc != null && i < upDc.Length ? upDc[i] : 0
                });
            }
        }
        var res = await biz.SaveOrderTempDtlsAsync(orderSRNoSys, lines, estimatedDeliverDate, remark, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu {res.Data!.Details.Count} dòng mẫu tem cho đơn {res.Data.Master.OrderNo} (Tổng: {res.Data.Master.TotalValReceivables:N0})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Tab_InfoOrderTemp), new { orderSRNoSys });
    }

    [HttpGet("/OrderTemp/Tab_ThanhToan")]
    [HttpGet("/Ord_OrderTemp/Tab_ThanhToan")]
    public async Task<IActionResult> Tab_ThanhToan(string? orderSRNoSys, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var orders = await db.OrdOrderTemps.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var selectedNo = string.IsNullOrWhiteSpace(orderSRNoSys) ? (orders.FirstOrDefault()?.OrderSRNoSys ?? "ORD-SYS-001") : orderSRNoSys.Trim();
        var order = orders.FirstOrDefault(x => x.OrderSRNoSys == selectedNo) ?? new OrdOrderTemp { OrderSRNoSys = selectedNo };

        var pq = db.PmtPaymentOrders.AsNoTracking().Where(p => p.OrderNoSys == selectedNo);
        var itemCount = await pq.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var payments = await pq.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Orders = orders;
        ViewBag.SelectedOrder = order;
        ViewBag.PmtOrdNoSys = $"PMT-{DateTime.UtcNow:yyyyMMddHHmmss}";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Tab_ThanhToan", payments);
    }

    [HttpPost("/OrderTemp/SaveTabThanhToan"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTabThanhToan(PmtPaymentOrder input)
    {
        var res = await biz.CreatePaymentOrderAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã ghi nhận thanh toán {res.Data!.PmtOrdNoSys} ({res.Data.PmtMethodType}: {res.Data.PmtVal:N0})."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Tab_ThanhToan), new { orderSRNoSys = input.OrderNoSys });
    }

    [HttpGet("/OrderTemp/Template_Ord_OrderTemp")]
    [HttpGet("/Ord_OrderTemp/Template_Ord_OrderTemp")]
    public async Task<IActionResult> Template_Ord_OrderTemp(string? orderSRNoSys, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.OrdOrderTempDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderSRNoSys)) query = query.Where(x => x.OrderSRNoSys == orderSRNoSys.Trim());

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var dtls = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.OrderSRNoSys = orderSRNoSys ?? "";
        ViewBag.Orders = await db.OrdOrderTemps.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("Template_Ord_OrderTemp", dtls);
    }

    [HttpPost("/OrderTemp/SaveTTXT"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTTXT(int dtlId, string? orderSRNoSys, OrderTempTTXTPatch input)
    {
        input.FlagTTXT = Request.Form["FlagTTXT"].Any(v => v is "1" or "true" or "on") ? "1" : "0";
        var res = await biz.UpdateOrderTempTTXTAsync(dtlId, input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật thông tin xác thực (TTXT) cho mẫu {res.Data!.ProductCode}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Template_Ord_OrderTemp), new { orderSRNoSys });
    }
}

// ── 11/12: ModalCommonController (ShowTonKhoPhanBo) ──
public partial class ModalCommonController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/ModalCommon/ShowTonKhoPhanBo")]
    public async Task<IActionResult> ShowTonKhoPhanBo(string? productCode, string? invBUPattern, string? ifInvOutNo, decimal qty = 0, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvInventoryBalances.AsNoTracking().Where(x => x.QtyTotalOK > 0);
        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode == productCode.Trim() || x.mp_ProductCodeBase == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(invBUPattern))
            query = query.Where(x => EF.Functions.Like(x.InvCode, $"%{invBUPattern.Trim()}%"));

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.ProductCode = productCode ?? "";
        ViewBag.InvBUPattern = invBUPattern ?? "";
        ViewBag.IF_InvOutNo = ifInvOutNo ?? "PXK20260001";
        ViewBag.Qty = qty;
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.Vouchers = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("ShowTonKhoPhanBo", items);
    }

    [HttpPost("/ModalCommon/AllocateOutStock"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AllocateOutStock(string ifInvOutNo, string productCode, string[]? invCode, decimal[]? qtyOut)
    {
        var list = new List<LocationOutQtyReq>();
        if (invCode != null)
        {
            for (var i = 0; i < invCode.Length; i++)
            {
                var q = qtyOut != null && i < qtyOut.Length ? qtyOut[i] : 0;
                if (!string.IsNullOrWhiteSpace(invCode[i])) list.Add(new LocationOutQtyReq(invCode[i].Trim(), q));
            }
        }
        var res = await biz.AllocateOutStockByLocationsAsync(ifInvOutNo, productCode, list, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã phân bổ {res.Data:N0} sản phẩm {productCode} cho phiếu {ifInvOutNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowTonKhoPhanBo), new { productCode, ifInvOutNo });
    }
}

// ── 12/12: InvF_InventoryInFGController (ShowPopupSerial) ──
public partial class InvF_InventoryInFGController
{
    [HttpGet("/InvF_InventoryInFG/ShowPopupSerial")]
    public async Task<IActionResult> ShowPopupSerial(string? ifInvInFgNo, string? partCode, string? serialNo, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInventoryInFGInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvInFgNo)) query = query.Where(x => x.IF_InvInFGNo == ifInvInFgNo.Trim());
        if (!string.IsNullOrWhiteSpace(partCode)) query = query.Where(x => x.PartCode == partCode.Trim());
        if (!string.IsNullOrWhiteSpace(serialNo)) query = query.Where(x => EF.Functions.Like(x.SerialNo, $"%{serialNo.Trim()}%"));

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.IF_InvInFGNo = ifInvInFgNo ?? "";
        ViewBag.PartCode = partCode ?? "";
        ViewBag.SerialNo = serialNo ?? "";
        ViewBag.Masters = await db.InvFInventoryInFGs.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("ShowPopupSerial", items);
    }

    [HttpPost("/InvF_InventoryInFG/AddFGSerial"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddFGSerial(InvFInventoryInFGInstSerial input)
    {
        var res = await biz.CreateInFGSerialAsync(input, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã thêm Barcode {res.Data!.SerialNo} vào phiếu {res.Data.IF_InvInFGNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupSerial), new { ifInvInFgNo = input.IF_InvInFGNo, partCode = input.PartCode });
    }

    [HttpPost("/InvF_InventoryInFG/DeleteFGSerial/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFGSerial(int id, string? ifInvInFgNo)
    {
        var res = await biz.DeleteInFGSerialAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa Barcode nhập kho TP." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupSerial), new { ifInvInFgNo });
    }
}
