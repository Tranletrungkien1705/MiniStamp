using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 6 — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1, 8, 9. Invoice_Invoice: ViewInvoice, SearchCustomer, Search ────────────
public partial class Invoice_InvoiceController
{
    // 1. Views/Invoice_Invoice/ViewInvoice.cshtml
    [HttpGet]
    public async Task<IActionResult> ViewInvoice([FromServices] ITurboBWave6Service w6, string? invoiceCode)
    {
        var res = await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: false);
        ViewBag.AllInvoices = await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).Take(20).ToListAsync();
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View("ViewInvoice", new InvoiceViewData());
        }
        return View("ViewInvoice", res.Data!);
    }

    // 8. Views/Invoice_Invoice/SearchCustomer.cshtml
    [HttpGet]
    public async Task<IActionResult> SearchCustomer(
        [FromServices] ITurboBWave6Service w6,
        string? Customer_MST, string? CustomerNNT_Phone, string? CustomerNNT_Code, string? CustomerNNT_Name, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w6.SearchCustomerNntsAsync(Customer_MST, CustomerNNT_Phone, CustomerNNT_Code, CustomerNNT_Name, page, recordCount);
        ViewBag.Customer_MST = Customer_MST;
        ViewBag.CustomerNNT_Phone = CustomerNNT_Phone;
        ViewBag.CustomerNNT_Code = CustomerNNT_Code;
        ViewBag.CustomerNNT_Name = CustomerNNT_Name;
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("SearchCustomer", items);
    }

    // 9. Views/Invoice_Invoice/Search.cshtml
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromServices] ITurboBWave6Service w6,
        string? invoiceCode, string? mst, string? customerName, string? status, string? fromDate, string? toDate, int page = 0, int recordCount = 10)
    {
        var (items, total) = await w6.SearchInvoicesAsync(invoiceCode, mst, customerName, status, fromDate, toDate, page, recordCount);
        ViewBag.InvoiceCode = invoiceCode;
        ViewBag.MST = mst;
        ViewBag.CustomerName = customerName;
        ViewBag.Status = status;
        ViewBag.FromDate = fromDate;
        ViewBag.ToDate = toDate;
        ViewBag.Page = page;
        ViewBag.RecordCount = recordCount;
        ViewBag.Total = total;
        ViewBag.PageCount = Math.Max(1, (total + recordCount - 1) / recordCount);
        return View("Search", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IssueInvoice([FromServices] ITurboBWave6Service w6, string invoiceCode, string? serialNumberCA)
    {
        var res = await w6.IssueInvoiceAsync(invoiceCode, serialNumberCa: serialNumberCA, actor: "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã phát hành hóa đơn '{res.Data!.InvoiceCode}' — Số HĐ: {res.Data.InvoiceNo}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Search), new { invoiceCode });
    }
}

// ── 2, 3, 4. Register: ViewInvoice1VAT, ViewInvoiceMultiPage, ShowPopupGenNetwork ──
public partial class RegisterController
{
    // 2. Views/Register/ViewInvoice1VAT.cshtml
    [HttpGet]
    public async Task<IActionResult> ViewInvoice1VAT([FromServices] ITurboBWave6Service w6, string? invoiceCode)
    {
        var res = await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: false);
        ViewBag.AllInvoices = await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).Take(20).ToListAsync();
        return View("ViewInvoice1VAT", res.Ok ? res.Data! : new InvoiceViewData());
    }

    // 3. Views/Register/ViewInvoiceMultiPage.cshtml
    [HttpGet]
    public async Task<IActionResult> ViewInvoiceMultiPage([FromServices] ITurboBWave6Service w6, string? invoiceCode)
    {
        var res = await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: false);
        ViewBag.AllInvoices = await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).Take(20).ToListAsync();
        return View("ViewInvoiceMultiPage", res.Ok ? res.Data! : new InvoiceViewData());
    }

    // 4. Views/Register/ShowPopupGenNetwork.cshtml
    [HttpGet]
    public async Task<IActionResult> ShowPopupGenNetwork(string? orderNo, string? mst)
    {
        var orders = await db.InosLicOrders.AsNoTracking().OrderByDescending(o => o.Id).Take(20).ToListAsync();
        var networks = await db.MstNetworks.AsNoTracking().OrderByDescending(n => n.Id).Take(20).ToListAsync();
        ViewBag.Orders = orders;
        ViewBag.Networks = networks;
        ViewBag.SelectedOrderNo = orderNo ?? orders.FirstOrDefault()?.OrderNo ?? "";
        ViewBag.SelectedMST = mst ?? orders.FirstOrDefault()?.MST ?? "";
        return View("ShowPopupGenNetwork");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOrderStatusGenNetwork([FromServices] ITurboBWave6Service w6, string? orderNo, string? mst)
    {
        var res = await w6.CheckOrderStatusAndGenNetworkAsync(new CheckOrderStatusRequest { OrderNo = orderNo, MST = mst }, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(ShowPopupGenNetwork), new { orderNo, mst });
        }
        var d = res.Data!;
        TempData["Success"] = d.Network != null
            ? $"Đơn '{d.Order.OrderNo}' trạng thái {d.Order.PaymentStatus} — Network '{d.Network.NetworkID}' đã sẵn sàng ({(d.NetworkGenerated ? "Khởi tạo mới" : "Đã kích hoạt")})."
            : $"Đơn '{d.Order.OrderNo}' hiện có trạng thái {d.Order.PaymentStatus} (chờ APPROVED/PAID để khởi tạo Network).";
        return RedirectToAction(nameof(ShowPopupGenNetwork), new { orderNo = d.Order.OrderNo, mst = d.Order.MST });
    }
}

// ── 5. Sys_User: ShowPopupChangePasswordCheckOld ─────────────────────────────
public partial class Sys_UserController
{
    [HttpGet]
    public async Task<IActionResult> ShowPopupChangePasswordCheckOld(string? usercode)
    {
        var users = await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.Users = users;
        ViewBag.UserCode = string.IsNullOrWhiteSpace(usercode) ? (users.FirstOrDefault()?.UserCode ?? "") : usercode.Trim();
        return View("ShowPopupChangePasswordCheckOld");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePasswordCheckOld(
        [FromServices] ITurboBWave6Service w6,
        string usercode, string passold, string passnew, string confpass)
    {
        var res = await w6.ChangePasswordCheckOldAsync(new ChangePasswordCheckOldRequest
        {
            UserCode = usercode,
            OldPassword = passold,
            NewPassword = passnew,
            ConfirmPassword = confpass
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đổi mật khẩu thành công cho '{res.Data!.UserCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupChangePasswordCheckOld), new { usercode });
    }
}

// ── 6. Sys_Access: ShowDetailData ────────────────────────────────────────────
public partial class Sys_AccessController
{
    [HttpGet]
    public async Task<IActionResult> ShowDetailData([FromServices] ITurboBWave6Service w6, [FromServices] AppDbContext db, string? objectcode)
    {
        var allObjects = await db.SysObjects.AsNoTracking().OrderBy(o => o.ObjectCode).ToListAsync();
        var code = string.IsNullOrWhiteSpace(objectcode) ? (allObjects.FirstOrDefault()?.ObjectCode ?? "") : objectcode.Trim();
        ViewBag.AllObjects = allObjects;
        ViewBag.ObjectCode = code;

        if (string.IsNullOrWhiteSpace(code))
        {
            ViewBag.AllGroups = new List<SysGroup>();
            return View("ShowDetailData", new List<SysAccess>());
        }

        var res = await w6.GetAccessDetailDataAsync(code);
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.AllGroups = new List<SysGroup>();
            return View("ShowDetailData", new List<SysAccess>());
        }
        ViewBag.SelectedObject = res.Data.Obj;
        ViewBag.AllGroups = res.Data.AllGroups;
        return View("ShowDetailData", res.Data.Accesses);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveDetailData(
        [FromServices] ITurboBWave6Service w6,
        string objectcode, List<string>? groupCodes, List<string>? visibleGroupCodes, bool scoped = false)
    {
        var res = await w6.SaveAccessGroupsForObjectAsync(new SaveObjectGroupsRequest
        {
            ObjectCode = objectcode ?? "",
            GroupCodes = groupCodes ?? new List<string>(),
            VisibleGroupCodes = visibleGroupCodes,
            Scoped = scoped
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu {res.Data!.Count} nhóm quyền cho đối tượng '{objectcode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowDetailData), new { objectcode });
    }
}

// ── 7. InvoiceTempGroup: ShowAllInvoiceTempGroup ─────────────────────────────
public partial class InvoiceTempGroupController
{
    [HttpGet]
    public async Task<IActionResult> ShowAllInvoiceTempGroup([FromServices] ITurboBWave6Service w6, string? keyword, string? vatType)
    {
        var list = await w6.ListAllTempGroupsAsync(keyword, vatType);
        ViewBag.Keyword = keyword;
        ViewBag.VatType = vatType;
        return View("ShowAllInvoiceTempGroup", list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTempGroup([FromServices] ITurboBWave6Service w6, string invoiceTGroupCode)
    {
        var res = await w6.DeleteTempGroupAsync(invoiceTGroupCode);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã xóa loại mẫu hóa đơn '{invoiceTGroupCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowAllInvoiceTempGroup));
    }
}

// ── 10 & 11. Report: RptSv_Rpt_InvoiceSummary_01 & Rpt_InvoiceInvoice_ResultUsed ──
public class ReportController(AppDbContext db, ITurboBWave6Service w6) : Controller
{
    // 10. Views/Report/RptSv_Rpt_InvoiceSummary_01.cshtml
    [HttpGet]
    public async Task<IActionResult> RptSv_Rpt_InvoiceSummary_01(string? fromdate, string? todate, string? mst, string? init)
    {
        var items = await w6.GetInvoiceSummary01Async(fromdate, todate, mst);
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.MST = mst ?? "";
        ViewBag.Init = init ?? "search";
        return View("RptSv_Rpt_InvoiceSummary_01", items);
    }

    // 11. Views/Report/Rpt_InvoiceInvoice_ResultUsed.cshtml
    [HttpGet]
    public async Task<IActionResult> Rpt_InvoiceInvoice_ResultUsed(
        string? mst, string? invoicetype, string? formno, string? sign,
        string? year, string? Quarter, string? Month, string? fromdate, string? todate)
    {
        // Tính fromdate / todate tự động theo Năm / Quý / Tháng nếu chưa truyền trực tiếp
        var effYear = string.IsNullOrWhiteSpace(year) ? DateTime.UtcNow.Year.ToString() : year.Trim();
        if (string.IsNullOrWhiteSpace(fromdate) && string.IsNullOrWhiteSpace(todate))
        {
            if (!string.IsNullOrWhiteSpace(Month) && int.TryParse(Month, out var m) && m is >= 1 and <= 12)
            {
                var y = int.TryParse(effYear, out var yi) ? yi : DateTime.UtcNow.Year;
                fromdate = new DateTime(y, m, 1).ToString("yyyy-MM-dd");
                todate = new DateTime(y, m, DateTime.DaysInMonth(y, m)).ToString("yyyy-MM-dd");
            }
            else if (!string.IsNullOrWhiteSpace(Quarter) && int.TryParse(Quarter, out var q) && q is >= 1 and <= 4)
            {
                var y = int.TryParse(effYear, out var yi) ? yi : DateTime.UtcNow.Year;
                var sm = (q - 1) * 3 + 1;
                var em = sm + 2;
                fromdate = new DateTime(y, sm, 1).ToString("yyyy-MM-dd");
                todate = new DateTime(y, em, DateTime.DaysInMonth(y, em)).ToString("yyyy-MM-dd");
            }
        }

        var items = await w6.GetResultUsedAsync(mst, invoicetype, formno, sign, fromdate, todate);
        ViewBag.ListMst_NNTCur = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.Mst_InvoiceType = await db.MstInvoiceTypes.AsNoTracking().OrderBy(t => t.InvoiceType).ToListAsync();
        ViewBag.MST = mst ?? "";
        ViewBag.InvoiceType = invoicetype ?? "";
        ViewBag.FormNo = formno ?? "";
        ViewBag.Sign = sign ?? "";
        ViewBag.Year = effYear;
        ViewBag.Quarter = Quarter ?? "";
        ViewBag.Month = Month ?? "";
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        return View("Rpt_InvoiceInvoice_ResultUsed", items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ExportInvoiceResultUsedXml(
        string? mst, string? invoicetype, string? formno, string? sign, string? fromdate, string? todate,
        string kieuky = "Q", string kykk = "1/2026")
    {
        var xml = await w6.ExportResultUsedXmlAsync(mst, invoicetype, formno, sign, fromdate, todate, kieuky, kykk);
        if (string.IsNullOrEmpty(xml))
        {
            TempData["Error"] = "Không có dữ liệu báo cáo để kết xuất XML BC26/AC.";
            return RedirectToAction(nameof(Rpt_InvoiceInvoice_ResultUsed), new { mst, invoicetype, formno, sign, fromdate, todate });
        }
        return File(System.Text.Encoding.UTF8.GetBytes(xml), "application/xml", $"BC26_AC_{mst ?? "ALL"}.xml");
    }
}

// ── 12. Home: License ────────────────────────────────────────────────────────
public partial class HomeController
{
    [HttpGet]
    public async Task<IActionResult> License(
        [FromServices] ITurboBWave6Service w6,
        string? mst, string? fromdate, string? todate, int page = 0, int recordCount = 10)
    {
        var dash = await w6.GetLicenseDashboardAsync(mst, fromdate, todate, page, recordCount);
        ViewBag.MST = mst ?? "";
        ViewBag.FromDate = fromdate ?? "";
        ViewBag.ToDate = todate ?? "";
        ViewBag.RecordCount = recordCount;
        return View("License", dash);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyLicense(
        [FromServices] ITurboBWave6Service w6,
        string mst, int qtyQ200 = 0, int qtyQ500 = 0, int qtyQ1000 = 0)
    {
        var items = new List<BuyLicenseItem>();
        if (qtyQ200 > 0) items.Add(new BuyLicenseItem { PackageCode = "Q-200", PackageName = "Gói 200 hóa đơn", UnitPrice = 200000, QtyLicensePerUnit = 200, Qty = qtyQ200 });
        if (qtyQ500 > 0) items.Add(new BuyLicenseItem { PackageCode = "Q-500", PackageName = "Gói 500 hóa đơn", UnitPrice = 425000, QtyLicensePerUnit = 500, Qty = qtyQ500 });
        if (qtyQ1000 > 0) items.Add(new BuyLicenseItem { PackageCode = "Q-1000", PackageName = "Gói 1000 hóa đơn", UnitPrice = 650000, QtyLicensePerUnit = 1000, Qty = qtyQ1000 });

        var res = await w6.BuyLicensePackageAsync(new BuyLicenseRequest { MST = mst, Items = items }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Mua License thành công cho MST '{res.Data.License.MST}' — Đơn '{res.Data.Order.OrderNo}', Tổng hạn mức: {res.Data.License.TotalQty}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(License), new { mst });
    }
}
