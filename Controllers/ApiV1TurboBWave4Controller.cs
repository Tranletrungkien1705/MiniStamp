using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 4 (tách file riêng tránh conflict master, W1, W2 & W3).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w4")]
[Produces("application/json")]
public class ApiV1TurboBWave4Controller(ITurboBWave4Service w4, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    // ── 1. Invoice_Invoice/1VAT ──────────────────────────────────────────────
    private static object ProjectInvoice1Vat(InvoiceInvoice inv, IEnumerable<InvoiceInvoiceDtl> dtls) => new
    {
        inv.Id, inv.InvoiceCode, inv.MST, inv.NetworkID, inv.FormNo, inv.Sign,
        inv.SourceInvoiceCode, inv.PaymentMethodCode, inv.InvoiceDateUTC,
        inv.CustomerNNTCode, inv.CustomerNNTName, inv.CustomerNNTAddress,
        inv.CustomerNNTPhone, inv.CustomerNNTEmail, inv.CustomerNNTBuyerName, inv.CustomerMST,
        inv.TInvoiceCode, inv.InvoiceNo, inv.TotalValInvoice, inv.TotalValVAT, inv.TotalValPmt,
        inv.ValGoodsVAT5, inv.ValVAT5, inv.ValGoodsVAT10, inv.ValVAT10,
        inv.CurrencyCode, inv.CurrencyRate, inv.NNTFullName, inv.NNTFullAdress,
        inv.InvoiceStatus, inv.FlagChange, inv.FlagConfirm, inv.FlagCheckCustomer,
        inv.itg_VATType, inv.Remark, inv.CreateDTimeUTC, inv.CreateBy,
        details = dtls.Select(d => new
        {
            d.Id, d.InvoiceCode, d.Idx, d.SpecCode, d.SpecName, d.ProductID, d.ProductName,
            d.VATRateCode, d.VATRate, d.VATDesc, d.UnitCode, d.UnitName,
            d.UnitPrice, d.Qty, d.ValDiscount, d.ValInvoice, d.ValTax
        })
    };

    [HttpGet("invoices-1vat")]
    public async Task<IActionResult> List1Vat([FromQuery] string? q)
    {
        var invs = await w4.List1VatInvoicesAsync(q);
        var codes = invs.Select(x => x.InvoiceCode).ToList();
        var dtls = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => codes.Contains(d.InvoiceCode)).ToListAsync();
        return Ok(invs.Select(i => ProjectInvoice1Vat(i, dtls.Where(d => d.InvoiceCode == i.InvoiceCode))));
    }

    public record Invoice1VatCreateDto(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details);

    [HttpPost("invoices-1vat")]
    public async Task<IActionResult> Create1Vat([FromBody] Invoice1VatCreateDto dto)
        => FromBiz(await w4.Create1VatInvoiceAsync(dto.Invoice, dto.Details, "api"), x => ProjectInvoice1Vat(x.Invoice, x.Details));

    // ── 2. Home/About (RptInvoiceForDashboard) ───────────────────────────────
    private static object ProjectDashboard(RptInvoiceForDashboard r) => new
    {
        r.Id, r.MST, r.ReportType, r.TotalAmontAfterVAT, r.TotalQtyInvoice,
        r.TotalQty, r.TotalQtyIssued, r.TotalQtyUsed, r.QtyRemain
    };

    [HttpGet("dashboard-about")]
    public async Task<IActionResult> GetDashboardAbout([FromQuery] string? mst)
        => Ok((await w4.GetDashboardAboutAsync(mst)).Select(ProjectDashboard));

    [HttpPost("dashboard-about")]
    public async Task<IActionResult> UpsertDashboardAbout([FromBody] RptInvoiceForDashboard input)
        => FromBiz(await w4.UpsertDashboardRowAsync(input), ProjectDashboard);

    // ── 3. Home/Contact (ContactInquiry) ─────────────────────────────────────
    private static object ProjectContact(ContactInquiry c) => new
    {
        c.Id, c.InquiryCode, c.FullName, c.Email, c.Phone, c.MST,
        c.Subject, c.Message, c.Status, c.CreatedDTimeUTC, c.LogLUDTimeUTC, c.LogLUBy
    };

    [HttpGet("contact-inquiries")]
    public async Task<IActionResult> ListContacts([FromQuery] string? q)
        => Ok((await w4.ListContactInquiriesAsync(q)).Select(ProjectContact));

    [HttpGet("contact-inquiries/{id:int}")]
    public async Task<IActionResult> GetContact(int id)
    {
        var row = await db.ContactInquiries.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", error = "Không tìm thấy yêu cầu liên hệ." })
            : Ok(ProjectContact(row));
    }

    [HttpPost("contact-inquiries")]
    public async Task<IActionResult> CreateContact([FromBody] ContactInquiry input)
        => FromBiz(await w4.CreateContactInquiryAsync(input, "api"), ProjectContact);

    [HttpPut("contact-inquiries/{id:int}")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] ContactInquiryPatch patch)
        => FromBiz(await w4.UpdateContactInquiryAsync(id, patch, "api"), ProjectContact);

    [HttpDelete("contact-inquiries/{id:int}")]
    public async Task<IActionResult> DeleteContact(int id)
        => FromBiz(await w4.DeleteContactInquiryAsync(id), _ => new { ok = true, deleted = true });

    // ── 4 & 5. Register/Active & Register/ActiveAccount ──────────────────────
    public record ActivateMstDto(string MST);
    public record ActivateAccountDto(string UUID, string? NetworkID);

    [HttpPost("register/active")]
    public async Task<IActionResult> ActivateMst([FromBody] ActivateMstDto dto)
        => FromBiz(await w4.ActivateMstAsync(dto.MST, "api"), n => new
        {
            n.Id, n.MST, n.NNTFullName, n.RegisterStatus, n.TCTStatus, n.FlagActive, n.LogLUDTimeUTC, n.LogLUBy
        });

    [HttpPost("register/active-account")]
    public async Task<IActionResult> ActivateAccount([FromBody] ActivateAccountDto dto)
        => FromBiz(await w4.ActivateAccountAsync(dto.UUID, dto.NetworkID, "api"), u => new
        {
            u.Id, u.UserCode, u.UserName, u.UUID, u.NetworkID, u.MST, u.FlagActive, u.LogLUDTimeUTC, u.LogLUBy
        });

    // ── 6. Invoice_Invoice/AddCustomerNNT (MstCustomerNNT) ───────────────────
    private static object ProjectCustomerNNT(MstCustomerNNT c) => new
    {
        c.Id, c.CustomerNNTCode, c.MST, c.NetworkID, c.AccCenterCode,
        c.CustomerNNTName, c.CustomerNNTType, c.CustomerNNTAddress, c.CustomerNNTEmail,
        c.CustomerNNTPhone, c.CustomerNNTFax, c.ContactName, c.ContactPhone, c.ContactEmail,
        c.CustomerNNTDOB, c.CustomerMST, c.ProvinceCode, c.DistrictCode,
        c.AccNo, c.BankName, c.GovIDType, c.GovID, c.Remark, c.FlagActive,
        c.mp_ProvinceCode, c.mp_ProvinceName, c.md_DistrictCode, c.md_DistrictName,
        c.LogLUDTimeUTC, c.LogLUBy
    };

    [HttpGet("customer-nnts")]
    public async Task<IActionResult> ListCustomerNNTs([FromQuery] string? q, [FromQuery] string? mst)
        => Ok((await w4.ListCustomerNNTsAsync(q, mst)).Select(ProjectCustomerNNT));

    [HttpGet("customer-nnts/{id:int}")]
    public async Task<IActionResult> GetCustomerNNT(int id)
    {
        var row = await db.MstCustomerNNTs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridNTVAN.Mst_CustomerNNT_CheckDB_CustomerNNTNotFound", error = "Không tìm thấy khách hàng NNT." })
            : Ok(ProjectCustomerNNT(row));
    }

    [HttpPost("customer-nnts")]
    public async Task<IActionResult> CreateCustomerNNT([FromBody] MstCustomerNNT input)
        => FromBiz(await w4.CreateCustomerNNTAsync(input, "api"), ProjectCustomerNNT);

    [HttpPut("customer-nnts/{id:int}")]
    public async Task<IActionResult> UpdateCustomerNNT(int id, [FromBody] MstCustomerNNTPatch patch)
        => FromBiz(await w4.UpdateCustomerNNTAsync(id, patch, "api"), ProjectCustomerNNT);

    [HttpDelete("customer-nnts/{id:int}")]
    public async Task<IActionResult> DeleteCustomerNNT(int id)
        => FromBiz(await w4.DeleteCustomerNNTAsync(id), _ => new { ok = true, deleted = true });

    // ── 7. Mst_NNT/CKS ───────────────────────────────────────────────────────
    [HttpGet("nnt/cks-xml")]
    public async Task<IActionResult> GetCksXml([FromQuery] string mst, [FromQuery] string? reason, [FromQuery] string? details)
        => FromBiz(await w4.BuildStopServiceXmlAsync(mst, reason, details), xml => new { xml });

    [HttpPost("nnt/cks-submit")]
    public async Task<IActionResult> SubmitCks([FromBody] CksSignSubmitRequest req)
        => FromBiz(await w4.SignAndSubmitCksStopServiceAsync(req, "api"), n => new
        {
            n.Id, n.MST, n.NNTFullName, n.ServiceStopReason, n.ServiceStopDetails,
            n.ReqStopDate, n.FlagKKTDT, n.StopServiceSignedXml,
            n.ServiceStopStatus, n.ServiceStopDTimeUTC, n.ServiceStopBy
        });

    // ── 8. Ord_OrderTemp/BindData_SearchTemp ─────────────────────────────────
    private static object ProjectOrderTempItem(OrdOrderTempItem x) => new
    {
        x.Id, x.OrderTempNo, x.PrintTempCode, x.PrintTempCodeUser, x.PrintTempName,
        x.LQRefNo, x.LQRefNoSys, x.LQOrgID, x.t_mpf_UPSell,
        x.QtyInit, x.QtyOrd, x.QtyAppr, x.UPAppr, x.UPDc, x.UPActual, x.TPAppr,
        x.Remark, x.Status, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("order-temp/search")]
    public async Task<IActionResult> SearchOrderTemps([FromQuery] string? q, [FromQuery] string? tempType)
    {
        var list = await w4.SearchOrderPrintTempsAsync(q, tempType);
        return Ok(list.Select(t => new
        {
            t.Id, t.PrintTempCode, t.PrintTempCodeUser, t.PrintTempName, t.TempType,
            t.mttp_TempTypeName, t.t_mpf_UPSell, t.LQRefNo, t.LQRefNoSys, t.LQOrgID,
            t.ImageUrl, t.FlagActive, t.PrintTempStatus
        }));
    }

    [HttpGet("order-temp/items")]
    public async Task<IActionResult> ListOrderTempItems([FromQuery] string? orderTempNo)
        => Ok((await w4.ListOrderTempItemsAsync(orderTempNo)).Select(ProjectOrderTempItem));

    [HttpPost("order-temp/items")]
    public async Task<IActionResult> AddOrderTempItem([FromBody] OrdOrderTempItem input)
        => FromBiz(await w4.AddOrderTempItemAsync(input, "api"), ProjectOrderTempItem);

    [HttpPut("order-temp/items/{id:int}")]
    public async Task<IActionResult> UpdateOrderTempItem(int id, [FromBody] OrdOrderTempItemPatch patch)
        => FromBiz(await w4.UpdateOrderTempItemAsync(id, patch, "api"), ProjectOrderTempItem);

    [HttpDelete("order-temp/items/{id:int}")]
    public async Task<IActionResult> DeleteOrderTempItem(int id)
        => FromBiz(await w4.DeleteOrderTempItemAsync(id), _ => new { ok = true, deleted = true });

    // ── 9. Temp_PrintTemp/BindData_Temp_PrintTemp ────────────────────────────
    [HttpGet("print-temps")]
    public async Task<IActionResult> ListPrintTemps([FromQuery] string? q, [FromQuery] string? flagActive)
    {
        var list = await w4.ListPrintTempsAsync(q, flagActive);
        return Ok(list.Select(t => new
        {
            t.Id, t.PrintTempCode, t.PrintTempCodeUser, t.PrintTempName,
            t.mttp_TempTypeName, t.StampMaterial, t.Remark, t.CreateDTimeUTC,
            t.FlagActive, t.FlagPIN, t.ImageUrl, t.NNTName, t.OrgID,
            t.LQRefNo, t.PrintTempParent, t.mptt_PrintTempTypeName,
            t.CreateBy, t.LUDTimeUTC, t.LUBy, t.PrintTempStatus
        }));
    }

    [HttpPost("print-temps/delete-multi")]
    public async Task<IActionResult> DeleteMultiPrintTemps([FromBody] string[] codes)
        => FromBiz(await w4.DeleteMultiPrintTempsAsync(codes), count => new { deletedCount = count });

    // ── 10, 11, 12. Mst_CTE, Mst_KDE, CTE_KDE, Event_Event ───────────────────
    private static object ProjectMstCTE(MstCTE c) => new
    {
        c.Id, c.CTECode, c.NetworkID, c.CTEDesc, c.TplNWType, c.TplVECode,
        c.APIsLink, c.FlagActive, c.mtve_TplVEDetail, c.ELTSCTEId, c.LogLUDTime, c.LogLUBy
    };

    private static object ProjectMstKDE(MstKDE k) => new
    {
        k.Id, k.KDECode, k.NetworkID, k.KDEDesc, k.DataType, k.RefNoList,
        k.TplNWType, k.FlagList, k.FlagQuery, k.FlagActive, k.ELTSKDEId, k.LogLUDTime, k.LogLUBy
    };

    private static object ProjectCteKde(CTEKDE m) => new
    {
        m.Id, m.CTECode, m.KDECode, m.NetworkID, m.TplNWType,
        m.FlagOSOrgView, m.FlagKey, m.KDEDesc, m.mkde_DataType, m.mkde_RefNoList, m.mkde_FlagList,
        m.LogLUDTime, m.LogLUBy
    };

    private static object ProjectEvent(EventEvent ev, IEnumerable<EventEventSpec> specs) => new
    {
        ev.Id, ev.EventNo, ev.NetworkID, ev.OrgID, ev.CTECode, ev.CTEDesc,
        ev.TplVECode, ev.TplVEDetail, ev.UIStyleCode, ev.GLNOrgCode, ev.GLNOrgName,
        ev.GPSLat, ev.GPSLong, ev.EventStatus, ev.Remark,
        ev.OrgName, ev.NetworkName, ev.BlockChainKeyEventIdInit, ev.BlockChainKeyEventIdCurr,
        ev.CreateDTimeUTC, ev.CreateBy, ev.LUDTimeUTC, ev.LUBy, ev.LogLUDTimeUTC, ev.LogLUBy,
        specs = specs.Select(s => new
        {
            s.Id, s.EventNo, s.CTECode, s.KDECode, s.NetworkID, s.KDEValue, s.KDEValueKeys,
            s.EventStatusSpec, s.KDEDesc, s.FlagOSOrgView, s.FlagQuery,
            s.mkde_DataType, s.mkde_RefNoList, s.mkde_FlagList, s.ctekde_FlagKey,
            s.LogLUDTimeUTC, s.LogLUBy
        })
    };

    [HttpGet("mst-ctes")]
    public async Task<IActionResult> ListMstCTEs([FromQuery] string? q)
        => Ok((await w4.ListMstCTEsAsync(q)).Select(ProjectMstCTE));

    [HttpGet("mst-ctes/{id:int}")]
    public async Task<IActionResult> GetMstCTE(int id)
    {
        var row = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", error = "Không tìm thấy CTE." })
            : Ok(ProjectMstCTE(row));
    }

    [HttpPost("mst-ctes")]
    public async Task<IActionResult> CreateMstCTE([FromBody] MstCTE input)
        => FromBiz(await w4.CreateMstCTEAsync(input, "api"), ProjectMstCTE);

    [HttpPut("mst-ctes/{id:int}")]
    public async Task<IActionResult> UpdateMstCTE(int id, [FromBody] MstCTEPatch patch)
        => FromBiz(await w4.UpdateMstCTEAsync(id, patch, "api"), ProjectMstCTE);

    [HttpDelete("mst-ctes/{id:int}")]
    public async Task<IActionResult> DeleteMstCTE(int id)
        => FromBiz(await w4.DeleteMstCTEAsync(id), _ => new { ok = true, deleted = true });

    [HttpGet("mst-kdes")]
    public async Task<IActionResult> ListMstKDEs([FromQuery] string? q)
        => Ok((await w4.ListMstKDEsAsync(q)).Select(ProjectMstKDE));

    [HttpPost("mst-kdes")]
    public async Task<IActionResult> CreateMstKDE([FromBody] MstKDE input)
        => FromBiz(await w4.CreateMstKDEAsync(input, "api"), ProjectMstKDE);

    [HttpPut("mst-kdes/{id:int}")]
    public async Task<IActionResult> UpdateMstKDE(int id, [FromBody] MstKDEPatch patch)
        => FromBiz(await w4.UpdateMstKDEAsync(id, patch, "api"), ProjectMstKDE);

    [HttpGet("cte-kde/{cteCode}")]
    public async Task<IActionResult> GetCteKde(string cteCode)
        => Ok((await w4.GetCteKdeMappingsAsync(cteCode)).Select(ProjectCteKde));

    [HttpPut("cte-kde/{cteCode}")]
    public async Task<IActionResult> SaveCteKde(string cteCode, [FromBody] List<CteKdeMappingItem> items)
        => FromBiz(await w4.SaveCteKdeMappingsAsync(cteCode, items, "api"), list => list.Select(ProjectCteKde));

    [HttpGet("events")]
    public async Task<IActionResult> ListEvents([FromQuery] string? q, [FromQuery] string? cteCode)
    {
        var evs = await w4.ListEventsAsync(q, cteCode);
        var nos = evs.Select(x => x.EventNo).ToList();
        var specs = await db.EventEventSpecs.AsNoTracking().Where(s => nos.Contains(s.EventNo)).ToListAsync();
        return Ok(evs.Select(ev => ProjectEvent(ev, specs.Where(s => s.EventNo == ev.EventNo))));
    }

    [HttpGet("events/{eventNo}")]
    public async Task<IActionResult> GetEvent(string eventNo)
        => FromBiz(await w4.GetEventAsync(eventNo), x => ProjectEvent(x.Event, x.Specs));

    [HttpPost("events")]
    public async Task<IActionResult> SaveEvent([FromBody] EventSaveInput input)
        => FromBiz(await w4.SaveEventAsync(input, "api"), x => ProjectEvent(x.Event, x.Specs));

    [HttpPut("events/{id:int}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventPatch patch)
        => FromBiz(await w4.UpdateEventAsync(id, patch, "api"), x => ProjectEvent(x.Event, x.Specs));

    [HttpPost("events/delete-multi")]
    public async Task<IActionResult> DeleteMultiEvents([FromBody] string[] eventNos)
        => FromBiz(await w4.DeleteMultiEventsAsync(eventNos), count => new { deletedCount = count });
}
