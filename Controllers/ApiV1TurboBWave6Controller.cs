using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 6 (tách file riêng tránh conflict master &amp; W1-W5).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w6")]
[Produces("application/json")]
public class ApiV1TurboBWave6Controller(ITurboBWave6Service w6, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode switch
        {
            404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
            409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
            _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
        };
    }

    private static object ProjectInvoiceView(InvoiceViewData v) => new
    {
        invoice = new
        {
            v.Invoice.Id, v.Invoice.InvoiceCode, v.Invoice.MST, v.Invoice.FormNo, v.Invoice.Sign,
            v.Invoice.InvoiceNo, v.Invoice.InvoiceDateUTC, v.Invoice.PaymentMethodCode, v.Invoice.mpm_PaymentMethodName,
            v.Invoice.NNTFullName, v.Invoice.NNTFullAdress, v.Invoice.NNTPhone, v.Invoice.NNTEmail, v.Invoice.NNTAccNo,
            v.Invoice.CustomerNNTCode, v.Invoice.CustomerNNTName, v.Invoice.CustomerNNTBuyerName,
            v.Invoice.CustomerMST, v.Invoice.CustomerNNTAddress, v.Invoice.CustomerNNTAccNo,
            v.Invoice.TInvoiceCode, v.Invoice.InvoiceStatus, v.Invoice.InvoicePDFFilePath, v.Invoice.SignDTimeUTC, v.Invoice.SignBy,
            v.Invoice.TotalValInvoice, v.Invoice.TotalValVAT, v.Invoice.TotalValPmt
        },
        tempInvoice = v.TempInvoice == null ? null : ProjectTempInvoice(v.TempInvoice),
        v.TienHHKhongChiuThue, v.TienHHThueSuat0, v.TienHHThueSuat5, v.TienHHThueSuat10,
        v.TienThueKhongChiuThue, v.TienThueThueSuat0, v.TienThueThueSuat5, v.TienThueThueSuat10,
        v.TongTienChuaThue, v.TongTienThue, v.TongTienCoThue, v.SoTienBangChu,
        pageCount = v.Pages.Count,
        details = v.Details.Select(d => new
        {
            d.Id, d.Idx, d.SpecCode, d.SpecName, d.ProductID, d.ProductName, d.UnitCode, d.UnitName,
            d.VATRateCode, d.VATRate, d.Qty, d.UnitPrice, d.ValInvoice, d.ValTax, d.DiscountRate, d.ValDiscount
        })
    };

    private static object ProjectTempInvoice(InvoiceTempInvoice t) => new
    {
        t.Id, t.TInvoiceCode, t.NetworkID, t.MST, t.PaymentMethodCode, t.InvoiceType,
        t.TInvoiceName, t.FormNo, t.Sign, t.EffDateStart, t.EffDateEnd, t.InvoiceCode,
        t.NNTName, t.NNTAddress, t.NNTPhone, t.NNTFax, t.NNTEmail, t.NNTWebsite, t.NNTAccNo, t.NNTBankName,
        t.LogoFilePath, t.TInvoiceBody, t.WatermarkFilePath, t.InvoiceTGroupCode,
        t.StartInvoiceNo, t.EndInvoiceNo, t.QtyUsed, t.LastInvoiceNo, t.LastInvoiceDateUTC, t.TInvoiceStatus, t.FlagActive,
        t.Remark, t.CreateDTimeUTC, t.CreateBy, t.LUDTimeUTC, t.LUBy,
        t.UpdQtyInvoiceNoDTimeUTC, t.UpdQtyInvoiceBy, t.IssuedDTimeUTC, t.Issuedby,
        t.InActiveDTimeUTC, t.InActiveBy, t.LogLUDTimeUTC, t.LogLUBy, t.TInvoiceFilePathXML,
        t.mgtid_GovTaxID, t.mgtid_GovTaxName, t.mit_InvoiceType, t.mit_InvoiceTypeName,
        t.itg_InvoiceTGroupCode, t.itg_Spec_Prd_Type, t.itg_InvoiceTGroupName, t.itg_VATType, t.itg_TTType
    };

    // ── 1, 2, 3. ViewInvoice, ViewInvoice1VAT, ViewInvoiceMultiPage ──────────
    [HttpGet("invoices/{invoiceCode}/view")]
    public async Task<IActionResult> ViewInvoice(string invoiceCode)
        => FromBiz(await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: true), ProjectInvoiceView);

    [HttpGet("register/view-invoice-1vat")]
    public async Task<IActionResult> ViewInvoice1Vat([FromQuery] string? invoiceCode)
        => FromBiz(await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: !string.IsNullOrWhiteSpace(invoiceCode)), ProjectInvoiceView);

    [HttpGet("register/view-invoice-multipage")]
    public async Task<IActionResult> ViewInvoiceMultiPage([FromQuery] string? invoiceCode)
        => FromBiz(await w6.GetInvoiceViewAsync(invoiceCode, requireIfSpecified: !string.IsNullOrWhiteSpace(invoiceCode)), ProjectInvoiceView);

    // ── 4. Register/ShowPopupGenNetwork & CheckOrderStatus ───────────────────
    [HttpPost("register/check-order-status")]
    public async Task<IActionResult> CheckOrderStatus([FromBody] CheckOrderStatusRequest req)
        => FromBiz(await w6.CheckOrderStatusAndGenNetworkAsync(req, "api"), r => new
        {
            order = new { r.Order.Id, r.Order.OrderNo, r.Order.MST, r.Order.NetworkID, r.Order.PaymentStatus, r.Order.TotalCost },
            network = r.Network == null ? null : new { r.Network.Id, r.Network.NetworkID, r.Network.NetworkName, r.Network.MST, r.Network.FlagActive },
            r.NetworkGenerated,
            r.RedirectUrl
        });

    // ── 5. Sys_User/ShowPopupChangePasswordCheckOld ──────────────────────────
    [HttpPost("sys-users/change-password-check-old")]
    public async Task<IActionResult> ChangePasswordCheckOld([FromBody] ChangePasswordCheckOldRequest req)
    {
        if (LoginThrottle.IsLocked(HttpContext, req.UserCode)) return StatusCode(429, LoginThrottle.LockedBody);
        var res = await w6.ChangePasswordCheckOldAsync(req, "api");
        if (!res.Ok) LoginThrottle.Fail(HttpContext, req.UserCode);
        return FromBiz(res, u => new
        {
            u.Id, u.UserCode, u.UserName, u.EMail, u.MST, u.FlagActive, u.LogLUDTimeUTC, u.LogLUBy,
            changed = true
        });
    }

    // ── 6. Sys_Access/ShowDetailData ─────────────────────────────────────────
    [HttpGet("sys-access/detail/{objectCode}")]
    public async Task<IActionResult> GetAccessDetail(string objectCode)
        => FromBiz(await w6.GetAccessDetailDataAsync(objectCode), r => new
        {
            obj = new { r.Obj.Id, r.Obj.ObjectCode, r.Obj.ObjectName, r.Obj.ObjectType, r.Obj.ServiceCode },
            accesses = r.Accesses.Select(a => new { a.Id, a.GroupCode, a.ObjectCode, a.so_ObjectName, a.so_ObjectType, a.LogLUDTimeUTC, a.LogLUBy }),
            groups = r.AllGroups.Select(g => new { g.Id, g.GroupCode, g.GroupName, g.FlagActive })
        });

    [HttpPost("sys-access/detail")]
    public async Task<IActionResult> SaveAccessDetail([FromBody] SaveObjectGroupsRequest req)
        => FromBiz(await w6.SaveAccessGroupsForObjectAsync(req, "api"), list => new
        {
            objectCode = req.ObjectCode,
            count = list.Count,
            accesses = list.Select(a => new { a.Id, a.GroupCode, a.ObjectCode, a.so_ObjectName, a.so_ObjectType, a.LogLUDTimeUTC })
        });

    // ── 7. InvoiceTempGroup/ShowAllInvoiceTempGroup ──────────────────────────
    [HttpGet("invoice-temp-groups")]
    public async Task<IActionResult> ListTempGroups([FromQuery] string? keyword, [FromQuery] string? vatType)
    {
        var list = await w6.ListAllTempGroupsAsync(keyword, vatType);
        return Ok(new
        {
            count = list.Count,
            items = list.Select(g => new
            {
                g.Id, g.InvoiceTGroupCode, g.MST, g.VATType, g.InvoiceTGroupName,
                g.FilePathThumbnail, g.Spec_Prd_Type, g.FlagActive, g.TTType, g.LogLUDTimeUTC, g.LogLUBy
            })
        });
    }

    [HttpDelete("invoice-temp-groups/{code}")]
    public async Task<IActionResult> DeleteTempGroup(string code)
        => FromBiz(await w6.DeleteTempGroupAsync(code), ok => new { deleted = ok, invoiceTGroupCode = code });

    // ── 8. Invoice_Invoice/SearchCustomer ────────────────────────────────────
    [HttpGet("customers-nnt")]
    public async Task<IActionResult> SearchCustomers(
        [FromQuery] string? customerMst, [FromQuery] string? phone, [FromQuery] string? code,
        [FromQuery] string? name, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w6.SearchCustomerNntsAsync(customerMst, phone, code, name, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(c => new
            {
                c.Id, c.CustomerNNTCode, c.MST, c.NetworkID, c.CustomerNNTName, c.CustomerNNTType,
                c.CustomerNNTAddress, c.CustomerNNTEmail, c.CustomerNNTPhone, c.CustomerNNTFax,
                c.ContactName, c.ContactPhone, c.ContactEmail, c.CustomerMST, c.AccNo, c.BankName,
                c.ProvinceCode, c.DistrictCode, c.FlagActive
            })
        });
    }

    // ── 9. Invoice_Invoice/Search ────────────────────────────────────────────
    public record IssueInvoiceDto(string? SerialNumberCA);

    [HttpGet("invoices/search")]
    public async Task<IActionResult> SearchInvoices(
        [FromQuery] string? invoiceCode, [FromQuery] string? mst, [FromQuery] string? customerName,
        [FromQuery] string? status, [FromQuery] string? fromDate, [FromQuery] string? toDate,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w6.SearchInvoicesAsync(invoiceCode, mst, customerName, status, fromDate, toDate, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(x => new
            {
                x.Id, x.InvoiceCode, x.MST, x.FormNo, x.Sign, x.InvoiceNo, x.InvoiceDateUTC,
                x.CustomerNNTCode, x.CustomerNNTName, x.CustomerMST, x.TotalValInvoice, x.TotalValVAT,
                x.TotalValPmt, x.InvoiceStatus, x.InvoicePDFFilePath, x.SignDTimeUTC, x.SignBy, x.IssuedDTimeUTC
            })
        });
    }

    [HttpPost("invoices/{invoiceCode}/issue")]
    public async Task<IActionResult> IssueInvoice(string invoiceCode, [FromBody] IssueInvoiceDto? dto)
        => FromBiz(await w6.IssueInvoiceAsync(invoiceCode, dto?.SerialNumberCA, "api"), x => new
        {
            x.Id, x.InvoiceCode, x.InvoiceNo, x.InvoiceStatus, x.SignDTimeUTC, x.SignBy, x.IssuedDTimeUTC, x.InvoicePDFFilePath
        });

    // ── 10. Report/RptSv_Rpt_InvoiceSummary_01 ───────────────────────────────
    private static object ProjectSummary01(RptSvRptInvoiceSummary01 r) => new
    {
        r.Id, r.Month, r.MST, r.FormNo, r.Sign, r.InvoiceType, r.NNTFullName, r.NNTAddress,
        r.StartInvoiceNo, r.EndInvoiceNo, r.TotalIssued, r.InvoiceNoFrom, r.InvoiceNoTo,
        r.InvoiceTotal, r.TotalUsed, r.TotalDel, r.ListInvoiceNoDel, r.LogLUDTimeUTC, r.LogLUBy
    };

    [HttpGet("reports/invoice-summary-01")]
    public async Task<IActionResult> GetSummary01([FromQuery] string? fromDate, [FromQuery] string? toDate, [FromQuery] string? mst)
    {
        var list = await w6.GetInvoiceSummary01Async(fromDate, toDate, mst);
        return Ok(new { count = list.Count, items = list.Select(ProjectSummary01) });
    }

    [HttpPost("reports/invoice-summary-01")]
    public async Task<IActionResult> CreateSummary01([FromBody] RptSvRptInvoiceSummary01 item)
        => FromBiz(await w6.CreateInvoiceSummary01Async(item, "api"), ProjectSummary01);

    [HttpPut("reports/invoice-summary-01/{id:int}")]
    public async Task<IActionResult> UpdateSummary01(int id, [FromBody] RptSvInvoiceSummary01Patch patch)
        => FromBiz(await w6.UpdateInvoiceSummary01Async(id, patch, "api"), ProjectSummary01);

    // ── 11. Report/Rpt_InvoiceInvoice_ResultUsed ─────────────────────────────
    private static object ProjectResultUsed(RptInvoiceInvoiceResultUsed r) => new
    {
        r.Id, r.MST, r.ReportDTimeFrom, r.ReportDTimeTo, r.TInvoiceCode, r.InvoiceType, r.InvoiceTypeName,
        r.FormNo, r.Sign, r.K1_TongSo, r.K1_BeginPeriod_Start, r.K1_BeginPeriod_End,
        r.K1_InPeriod_Start, r.K1_InPeriod_End, r.K2_TongSo_Start, r.K2_TongSo_End,
        r.K2_Total, r.K2_TotalUsed, r.K2_TotalDel, r.K2_ListInvoiceNoDel,
        r.K3_EndPeriod_Start, r.K3_EndPeriod_End, r.K3_EndPeriod_Remain
    };

    [HttpGet("reports/result-used")]
    public async Task<IActionResult> GetResultUsed(
        [FromQuery] string? mst, [FromQuery] string? invoiceType, [FromQuery] string? formNo,
        [FromQuery] string? sign, [FromQuery] string? fromDate, [FromQuery] string? toDate)
    {
        var list = await w6.GetResultUsedAsync(mst, invoiceType, formNo, sign, fromDate, toDate);
        return Ok(new { count = list.Count, items = list.Select(ProjectResultUsed) });
    }

    [HttpPost("reports/result-used")]
    public async Task<IActionResult> CreateResultUsed([FromBody] RptInvoiceInvoiceResultUsed item)
        => FromBiz(await w6.CreateResultUsedAsync(item, "api"), ProjectResultUsed);

    [HttpGet("reports/result-used/export-xml")]
    public async Task<IActionResult> ExportResultUsedXml(
        [FromQuery] string? mst, [FromQuery] string? invoiceType, [FromQuery] string? formNo,
        [FromQuery] string? sign, [FromQuery] string? fromDate, [FromQuery] string? toDate,
        [FromQuery] string kieuKy = "Q", [FromQuery] string kyKk = "1/2026")
    {
        var xml = await w6.ExportResultUsedXmlAsync(mst, invoiceType, formNo, sign, fromDate, toDate, kieuKy, kyKk);
        return Ok(new { success = !string.IsNullOrEmpty(xml), xml });
    }

    // ── 12. Home/License ─────────────────────────────────────────────────────
    [HttpGet("license")]
    public async Task<IActionResult> GetLicenseDashboard(
        [FromQuery] string? mst, [FromQuery] string? fromDate, [FromQuery] string? toDate,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var d = await w6.GetLicenseDashboardAsync(mst, fromDate, toDate, page, pageSize);
        return Ok(new
        {
            d.TotalQty, d.TotalQtyIssued, d.TotalQtyUsed, d.TotalQtyRemain,
            d.ItemCount, d.PageIndex, d.PageSize, d.PageCount,
            licenses = d.Licenses.Select(l => new { l.Id, l.MST, l.NetworkID, l.TotalQty, l.TotalQtyIssued, l.TotalQtyUsed, l.Qty, l.FlagActive, l.LogLUDTimeUTC, l.LogLUBy }),
            tempInvoices = d.TempInvoices.Select(ProjectTempInvoice)
        });
    }

    [HttpPost("license/buy")]
    public async Task<IActionResult> BuyLicense([FromBody] BuyLicenseRequest req)
        => FromBiz(await w6.BuyLicensePackageAsync(req, "api"), r => new
        {
            order = new { r.Order.Id, r.Order.OrderNo, r.Order.MST, r.Order.PackageId, r.Order.PackageName, r.Order.TotalCost, r.Order.PaymentStatus },
            license = new { r.License.Id, r.License.MST, r.License.TotalQty, r.License.TotalQtyIssued, r.License.TotalQtyUsed, r.License.Qty }
        });

    [HttpPost("temp-invoices")]
    public async Task<IActionResult> CreateTempInvoice([FromBody] InvoiceTempInvoice item)
        => FromBiz(await w6.CreateTempInvoiceAsync(item, "api"), ProjectTempInvoice);

    [HttpPut("temp-invoices/{tInvoiceCode}")]
    public async Task<IActionResult> UpdateTempInvoice(string tInvoiceCode, [FromBody] TempInvoicePatch patch)
        => FromBiz(await w6.UpdateTempInvoiceAsync(tInvoiceCode, patch, "api"), ProjectTempInvoice);
}
