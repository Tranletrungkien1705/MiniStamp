using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Controllers;

/// <summary>
/// Port 1:1 Mst_CustomerController + Views/Mst_Customer/BindDataMst_Customer.cshtml (InBrandCloud V21).
/// Toán tử lọc khớp Mst_CustomerController.cs:345-429; validation khớp Mst_Customer.js:111-191 & Biz/Customer/Customer.cs:969-1053.
/// </summary>
public class CustomerController(AppDbContext db) : Controller
{
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRx = new(@"^[0-9+\-\s().]{7,18}$", RegexOptions.Compiled);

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

        // Mst_CustomerController.cs:384-394 — LIKE trên CustomerName OR CustomerCode
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat)
                          || EF.Functions.Like(x.CustomerCode, pat));
        }
        // Mst_CustomerController.cs:346-382 — khớp chính xác "=" (hỗ trợ multi-value OR)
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
        // Mst_CustomerController.cs:396-403 — LIKE trên ĐT di động & Email liên hệ
        if (!string.IsNullOrWhiteSpace(customerMobilePhone))
            q = q.Where(x => x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, $"%{customerMobilePhone.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(contactEmail))
            q = q.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, $"%{contactEmail.Trim()}%"));

        // Mst_CustomerController.cs:404-427 — 6 cờ vai trò nối bằng OR
        bool fDealer = flagDealer == "1" || flagDealer == "on";
        bool fSupplier = flagSupplier == "1" || flagSupplier == "on";
        bool fShipper = flagShipper == "1" || flagShipper == "on";
        bool fEndUser = flagEndUser == "1" || flagEndUser == "on";
        bool fBank = flagBank == "1" || flagBank == "on";
        bool fInsur = flagInsurrance == "1" || flagInsurrance == "on";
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
        if (string.IsNullOrWhiteSpace(input.CustomerCode))
        {
            TempData["Error"] = "Mã khách hàng không được trống!";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }
        if (string.IsNullOrWhiteSpace(input.CustomerName))
        {
            TempData["Error"] = "Tên khách hàng không được trống!";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }
        if (!string.IsNullOrWhiteSpace(input.ContactEmail) && !EmailRx.IsMatch(input.ContactEmail.Trim()))
        {
            TempData["Error"] = "Email liên hệ không hợp lệ!";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }
        if (!string.IsNullOrWhiteSpace(input.InvoiceEmailSend) && !EmailRx.IsMatch(input.InvoiceEmailSend.Trim()))
        {
            TempData["Error"] = "Email nhận HĐ không hợp lệ!";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }
        if (!string.IsNullOrWhiteSpace(input.CustomerMobilePhone) && !PhoneRx.IsMatch(input.CustomerMobilePhone.Trim()))
        {
            TempData["Error"] = "Số diện thoại di động không hợp lệ!";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }

        var code = input.CustomerCode.Trim();
        var codeSys = string.IsNullOrWhiteSpace(input.CustomerCodeSys) ? $"CTMSYS.{code}" : input.CustomerCodeSys.Trim();
        if (await db.Customers.AnyAsync(x => EF.Functions.Like(x.CustomerCode, code) || EF.Functions.Like(x.CustomerCodeSys, codeSys)))
        {
            TempData["Error"] = $"Mã khách hàng '{code}' đã tồn tại! (Mst_Customer_CheckDB_CustomerExist)";
            return RedirectToAction(nameof(BindDataMst_Customer));
        }

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.CustomerCode = code;
        input.CustomerCodeSys = codeSys;
        input.CustomerName = input.CustomerName.Trim();
        input.CustomerNameEN = string.IsNullOrWhiteSpace(input.CustomerNameEN) ? input.CustomerName : input.CustomerNameEN.Trim();
        if (string.IsNullOrWhiteSpace(input.InvoiceEmailSend) && !string.IsNullOrWhiteSpace(input.ContactEmail))
            input.InvoiceEmailSend = input.ContactEmail.Trim();
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.FlagDealer = input.FlagDealer == "1" || input.FlagDealer == "on" ? "1" : "0";
        input.FlagSupplier = input.FlagSupplier == "1" || input.FlagSupplier == "on" ? "1" : "0";
        input.FlagEndUser = input.FlagEndUser == "1" || input.FlagEndUser == "on" ? "1" : "0";
        input.FlagShipper = input.FlagShipper == "1" || input.FlagShipper == "on" ? "1" : "0";
        input.FlagBank = input.FlagBank == "1" || input.FlagBank == "on" ? "1" : "0";
        input.FlagInsurrance = input.FlagInsurrance == "1" || input.FlagInsurrance == "on" ? "1" : "0";
        input.CreateBy = "web";
        input.CreateDTimeUTC = nowUtc;
        input.LUBy = "web";
        input.LUDTimeUTC = nowUtc;
        input.LogLUBy = "web";
        input.LogLUDTimeUTC = nowUtc;

        db.Customers.Add(input);
        await db.SaveChangesAsync();
        TempData["Success"] = $"Tạo mới khách hàng thành công! ({input.CustomerCode} — {input.CustomerName})";
        return RedirectToAction(nameof(BindDataMst_Customer));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (item != null)
        {
            db.Customers.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa khách hàng '{item.CustomerCode}'.";
        }
        return RedirectToAction(nameof(BindDataMst_Customer));
    }
}

/// <summary>
/// Port 1:1 InvF_InventoryOutController + Views/InvF_InventoryOut/Load_Table_InvF_InventoryOutDtl.cshtml (InBrandCloud V21).
/// Vòng đời trạng thái chuẩn nguồn: PENDING → APPROVE / CANCEL (Biz/DVP/Inventory.cs:8197-8205, InvF_InventoryOut.js:143,268,402).
/// </summary>
public class InventoryOutController(AppDbContext db) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? ifInvOutNo, string? productCode, string? invCodeOutActual, string? status)
        => Load_Table_InvF_InventoryOutDtl(ifInvOutNo, productCode, invCodeOutActual, status);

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
        if (string.IsNullOrWhiteSpace(input.IF_InvOutNo))
        {
            TempData["Error"] = "Số phiếu xuất không được trống! (InvF_InventoryOut_SaveX_InvalidIF_InvOutNo)";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        }
        if (string.IsNullOrWhiteSpace(input.ProductCode))
        {
            TempData["Error"] = "Mã hàng hóa không được trống! (InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblInvalid)";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        }
        if (input.Qty < 0 || input.UPOut < 0 || input.UPOutDesc < 0)
        {
            TempData["Error"] = "Số lượng và đơn giá xuất không được âm! (InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct)";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        }

        var invNo = input.IF_InvOutNo.Trim();
        var nonPending = await db.InventoryOutDtls.FirstOrDefaultAsync(x =>
            EF.Functions.Like(x.IF_InvOutNo, invNo) &&
            x.IF_InvOutStatusDtl != null && x.IF_InvOutStatusDtl != "PENDING");
        if (nonPending != null)
        {
            TempData["Error"] = $"Trạng thái phiếu xuất {invNo} không hợp lệ.! (đang ở {nonPending.IF_InvOutStatusDtl})";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = invNo });
        }

        // Bổ sung thông tin SP từ bảng Products nếu người dùng chọn theo mã
        var prod = await db.Products.FirstOrDefaultAsync(p =>
            EF.Functions.Like(p.ProductCode ?? "", input.ProductCode.Trim()) ||
            EF.Functions.Like(p.Code, input.ProductCode.Trim()));
        if (prod != null)
        {
            input.ProductCode = prod.ProductCode ?? prod.Code;
            input.ProductCodeRoot ??= prod.ProductCodeRoot ?? prod.ProductCode ?? prod.Code;
            input.mp_ProductCodeBase ??= prod.ProductCodeBase ?? prod.ProductCode ?? prod.Code;
            input.mp_ProductCodeUser ??= prod.ProductCodeUser ?? prod.Code;
            input.mp_ProductName = string.IsNullOrWhiteSpace(input.mp_ProductName) ? (prod.ProductName ?? prod.Name) : input.mp_ProductName;
            input.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? prod.UnitCode : input.UnitCode;
            input.ProductType ??= prod.ProductType ?? "PRODUCT";
            if (input.UPOut == 0) input.UPOut = prod.UPSell;
        }

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.IF_InvOutNo = invNo;
        input.ProductCode = input.ProductCode.Trim();
        input.ProductCodeRoot ??= input.ProductCode;
        input.ValConvert = input.ValConvert <= 0 ? 1 : input.ValConvert;
        // Công thức 1:1 InvF_InventoryOut.js:949,1022,1096,1148
        input.ValOut = input.Qty * input.UPOut;
        input.ValOutDesc = input.Qty * input.UPOutDesc;
        input.ValOutAfterDesc = input.Qty * (input.UPOut - input.UPOutDesc);
        input.ListInvCodeOutActual = string.IsNullOrWhiteSpace(input.ListInvCodeOutActual) ? input.InvCodeOutActual : input.ListInvCodeOutActual;
        input.mii_InvCode ??= input.InvCodeOutActual;
        input.QtyTotalOK = input.QtyTotalOK == 0 ? input.QtyInv : input.QtyTotalOK;
        input.FlagLot = input.FlagLot == "1" || input.FlagLot == "on" || !string.IsNullOrWhiteSpace(input.ProductLotNo) ? "1" : "0";
        input.FlagSerial = input.FlagSerial == "1" || input.FlagSerial == "on" || !string.IsNullOrWhiteSpace(input.SerialNo) ? "1" : "0";
        input.IF_InvOutStatusDtl = "PENDING";
        input.LogLUBy = "web";
        input.LogLUDTimeUTC = nowUtc;

        db.InventoryOutDtls.Add(input);
        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã thêm dòng xuất kho '{input.ProductCode}' vào phiếu '{input.IF_InvOutNo}'.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl), new { ifInvOutNo = input.IF_InvOutNo });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDtl(int id)
    {
        var item = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        if (!string.Equals(item.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = $"Trạng thái phiếu xuất {item.IF_InvOutNo} không hợp lệ.!";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        }
        item.IF_InvOutStatusDtl = "APPROVE";
        item.LogLUBy = "web";
        item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã duyệt dòng xuất kho '{item.ProductCode}' ({item.IF_InvOutNo}) → APPROVE.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelDtl(int id)
    {
        var item = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        if (!string.Equals(item.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = $"Trạng thái phiếu xuất {item.IF_InvOutNo} không hợp lệ.!";
            return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
        }
        item.IF_InvOutStatusDtl = "CANCEL";
        item.LogLUBy = "web";
        item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã hủy dòng xuất kho '{item.ProductCode}' ({item.IF_InvOutNo}) → CANCEL.";
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDtl(int id)
    {
        var item = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item != null)
        {
            if (!string.Equals(item.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = $"Trạng thái phiếu xuất {item.IF_InvOutNo} không hợp lệ.!";
                return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
            }
            db.InventoryOutDtls.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa dòng '{item.ProductCode}' khỏi phiếu '{item.IF_InvOutNo}'.";
        }
        return RedirectToAction(nameof(Load_Table_InvF_InventoryOutDtl));
    }
}
