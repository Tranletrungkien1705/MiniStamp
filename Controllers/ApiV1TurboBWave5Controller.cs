using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 5 (tách file riêng tránh conflict master &amp; W1-W4).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w5")]
[Produces("application/json")]
public class ApiV1TurboBWave5Controller(ITurboBWave5Service w5, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    // ── 1. Register/CreateOld ────────────────────────────────────────────────
    [HttpPost("register/create-old")]
    public async Task<IActionResult> RegisterCreateOld([FromBody] CreateOldRequest req)
        => FromBiz(await w5.RegisterCreateOldAsync(req, "api"), r => new
        {
            nnt = new
            {
                r.Nnt.Id, r.Nnt.MST, r.Nnt.OrgID, r.Nnt.NetworkID, r.Nnt.NNTFullName, r.Nnt.ShortName,
                r.Nnt.BusinessRegNo, r.Nnt.PresentBy, r.Nnt.NNTPosition, r.Nnt.PresentIDNo, r.Nnt.PresentIDType,
                r.Nnt.GovTaxID, r.Nnt.NNTFax, r.Nnt.NNTMobile, r.Nnt.NNTPhone, r.Nnt.NNTAddress,
                r.Nnt.ProvinceCode, r.Nnt.DistrictCode, r.Nnt.DLCode, r.Nnt.BizType, r.Nnt.BizFieldCode,
                r.Nnt.BizSizeCode, r.Nnt.ContactName, r.Nnt.ContactPhone, r.Nnt.ContactEmail, r.Nnt.Website,
                r.Nnt.RegisterStatus, r.Nnt.FlagActive
            },
            network = r.Network == null ? null : new { r.Network.Id, r.Network.NetworkID, r.Network.NetworkName },
            user = r.User == null ? null : new { r.User.Id, r.User.UserCode, r.User.UUID, r.User.MST },
            order = new { r.Order.Id, r.Order.OrderNo, r.Order.PaymentCode, r.Order.TotalCost, r.Order.PaymentMethod, r.Order.PaymentStatus }
        });

    // ── 2 & 10. CreateReportbro & InvoiceTempGroup/Import ────────────────────
    [HttpGet("reportbro/{code}")]
    public async Task<IActionResult> GetReportbroBody(string code)
        => FromBiz(await w5.LoadReportbroBodyAsync(code), body => new { invoiceTGroupCode = code, body });

    [HttpPost("reportbro")]
    public async Task<IActionResult> SaveReportbro([FromBody] ReportbroSaveRequest req)
        => FromBiz(await w5.SaveReportbroTemplateAsync(req, "api"), r => ProjectTempGroup(r.Group, r.Fields));

    [HttpPost("invoice-temp-groups/import")]
    public async Task<IActionResult> ImportTempGroup([FromBody] ReportbroSaveRequest req)
        => FromBiz(await w5.ImportTempGroupJsonAsync(req, "api"), r => ProjectTempGroup(r.Group, r.Fields));

    private static object ProjectTempGroup(InvoiceTempGroup g, IEnumerable<InvoiceTempGroupField> fields) => new
    {
        g.Id, g.InvoiceTGroupCode, g.MST, g.VATType, g.InvoiceTGroupName,
        g.InvoiceTGroupBody, g.FilePathThumbnail, g.Spec_Prd_Type, g.FlagActive, g.TTType,
        g.LogLUDTimeUTC, g.LogLUBy,
        fields = fields.Select(f => new
        {
            f.Id, f.InvoiceTGroupCode, f.DBFieldName, f.NetworkID, f.TCFType, f.FlagActive,
            f.icf_InvoiceCustomFieldCode, f.idcf_InvoiceDtlCustomFieldCode
        })
    };

    // ── 3. Register/CustomerX201VAT ──────────────────────────────────────────
    [HttpGet("customer-x20-1vat")]
    public async Task<IActionResult> GetCustomerX201Vat([FromQuery] string? invoiceCode)
    {
        var s = await w5.GetCustomerX201VatAsync(invoiceCode);
        return Ok(new
        {
            invoice = new
            {
                s.Invoice.Id, s.Invoice.InvoiceCode, s.Invoice.FormNo, s.Invoice.Sign, s.Invoice.InvoiceNo,
                s.Invoice.InvoiceDateUTC, s.Invoice.MST, s.Invoice.NNTFullName, s.Invoice.NNTFullAdress,
                s.Invoice.CustomerNNTName, s.Invoice.CustomerNNTBuyerName, s.Invoice.CustomerMST,
                s.Invoice.CustomerNNTAddress, s.Invoice.TotalValInvoice, s.Invoice.TotalValVAT, s.Invoice.TotalValPmt
            },
            s.TienHHKhongChiuThue, s.TienHHThueSuat0, s.TienHHThueSuat5, s.TienHHThueSuat10,
            s.TienThueKhongChiuThue, s.TienThueThueSuat0, s.TienThueThueSuat5, s.TienThueThueSuat10,
            s.TongTienChuaThue, s.TongTienThue, s.TongTienCoThue, s.SoTienBangChu, s.NguoiBanHang,
            details = s.Details.Select(d => new
            {
                d.Id, d.Idx, d.SpecCode, d.SpecName, d.UnitCode, d.UnitName, d.VATRate, d.Qty, d.UnitPrice, d.ValInvoice, d.ValTax
            })
        });
    }

    // ── 4 & 5. Account/Forget & Register/ForgetPassword ──────────────────────
    private static object ProjectResetLog(PasswordResetLog l) => new
    {
        l.Id, l.ResetCode, l.Email, l.MST, l.UserCode, l.SourceScreen, l.Status,
        l.CreatedDTimeUTC, l.ExpiresDTimeUTC, l.LogLUDTimeUTC, l.LogLUBy
    };

    [HttpGet("password-resets")]
    public async Task<IActionResult> ListPasswordResets([FromQuery] string? q)
        => Ok((await w5.ListPasswordResetLogsAsync(q)).Select(ProjectResetLog));

    [HttpPost("account/forget")]
    public async Task<IActionResult> AccountForget([FromBody] AccountForgetRequest req)
        => FromBiz(await w5.RequestAccountForgetAsync(req, "api"), ProjectResetLog);

    [HttpPost("register/forget-password")]
    public async Task<IActionResult> RegisterForgetPassword([FromBody] ForgetPasswordRequest req)
        => FromBiz(await w5.RequestForgetPasswordAsync(req, "api"), ProjectResetLog);

    [HttpPost("account/complete-reset")]
    public async Task<IActionResult> CompleteReset([FromBody] CompleteResetPasswordRequest req)
        => FromBiz(await w5.CompletePasswordResetAsync(req, "api"), ProjectResetLog);

    // ── 6. Register/GenerateQRCode ───────────────────────────────────────────
    public record GenerateQrDto(string QrContent, string? RefType, string? RefCode);

    private static object ProjectQr(GeneratedQrCode q) => new
    {
        q.Id, q.QrContent, q.QrCodeBase64, q.RefType, q.RefCode, q.CreatedDTimeUTC, q.CreatedBy
    };

    [HttpGet("qr-codes")]
    public async Task<IActionResult> ListQrCodes([FromQuery] string? q)
        => Ok((await w5.ListQrCodesAsync(q)).Select(ProjectQr));

    [HttpPost("qr-codes")]
    public async Task<IActionResult> GenerateQrCode([FromBody] GenerateQrDto dto)
        => FromBiz(await w5.GenerateQrCodeAsync(dto.QrContent, dto.RefType, dto.RefCode, "api"), ProjectQr);

    [HttpDelete("qr-codes/{id:int}")]
    public async Task<IActionResult> DeleteQrCode(int id)
        => FromBiz(await w5.DeleteQrCodeAsync(id), _ => new { ok = true, deleted = true });

    // ── 7. Sys_Access/GetFunction ────────────────────────────────────────────
    [HttpGet("sys-access/functions")]
    public async Task<IActionResult> GetFunctions([FromQuery] string? objectCode, [FromQuery] string? keyword)
    {
        var funcs = await w5.ListFuncObjectsAsync(keyword);
        var selected = string.IsNullOrWhiteSpace(objectCode)
            ? new List<string>()
            : await w5.GetMenuFuncCodesAsync(objectCode);
        return Ok(new
        {
            objectCode,
            selectedFuncCodes = selected,
            items = funcs.Select(o => new
            {
                o.Id, o.ObjectCode, o.ObjectName, o.ServiceCode, o.ObjectType, o.FlagExecModal, o.FlagActive
            })
        });
    }

    [HttpPost("sys-access/functions")]
    public async Task<IActionResult> SaveMenuFunctions([FromBody] SaveMenuFunctionsRequest req)
        => FromBiz(await w5.SaveMenuFunctionsAsync(req, "api"), list => new { menuCode = req.MenuCode, funcCodes = list });

    // ── 8 & 9. Sys_Group (Groups, GetSysObject, GetSysUser) ──────────────────
    private static object ProjectGroup(SysGroup g) => new
    {
        g.Id, g.GroupCode, g.GroupName, g.FlagActive, g.MST, g.LogLUDTimeUTC, g.LogLUBy
    };

    [HttpGet("sys-groups")]
    public async Task<IActionResult> ListGroups([FromQuery] string? q)
        => Ok((await w5.ListGroupsAsync(q)).Select(ProjectGroup));

    [HttpPost("sys-groups")]
    public async Task<IActionResult> CreateGroup([FromBody] SysGroup input)
        => FromBiz(await w5.CreateGroupAsync(input, "api"), ProjectGroup);

    [HttpPut("sys-groups/{id:int}")]
    public async Task<IActionResult> UpdateGroup(int id, [FromBody] SysGroupPatch patch)
        => FromBiz(await w5.UpdateGroupAsync(id, patch, "api"), ProjectGroup);

    [HttpGet("sys-groups/{groupCode}/objects")]
    public async Task<IActionResult> GetGroupSysObjects(string groupCode, [FromQuery] string? keyword)
    {
        var objects = await w5.ListNonFuncObjectsAsync(keyword);
        var accesses = await w5.GetGroupAccessesAsync(groupCode);
        return Ok(new
        {
            groupCode,
            assignableObjects = objects.Select(o => new { o.Id, o.ObjectCode, o.ObjectName, o.ObjectType, o.FlagActive }),
            accesses = accesses.Select(a => new
            {
                a.Id, a.GroupCode, a.ObjectCode, a.so_ObjectName, a.so_ObjectType, a.so_ServiceCode, a.LogLUDTimeUTC, a.LogLUBy
            })
        });
    }

    [HttpPost("sys-groups/objects")]
    public async Task<IActionResult> SaveGroupObjects([FromBody] SaveGroupObjectsRequest req)
        => FromBiz(await w5.SaveGroupObjectsAsync(req, "api"), rows => rows.Select(a => new
        {
            a.Id, a.GroupCode, a.ObjectCode, a.so_ObjectName, a.so_ObjectType, a.LogLUDTimeUTC, a.LogLUBy
        }));

    [HttpGet("sys-groups/{groupCode}/users")]
    public async Task<IActionResult> GetGroupUsers(string groupCode, [FromQuery] string? keyword)
    {
        var users = await w5.ListUsersForGroupAsync(keyword);
        var members = await w5.GetUsersInGroupAsync(groupCode);
        return Ok(new
        {
            groupCode,
            availableUsers = users.Select(u => new { u.Id, u.UserCode, u.UserName, u.EMail, u.MST, u.FlagActive }),
            members = members.Select(m => new { m.Id, m.GroupCode, m.UserCode, m.su_UserName, m.MST, m.LogLUDTimeUTC })
        });
    }

    [HttpPost("sys-groups/users")]
    public async Task<IActionResult> SaveGroupUsers([FromBody] SaveGroupUsersRequest req)
        => FromBiz(await w5.SaveGroupUsersAsync(req, "api"), rows => rows.Select(m => new
        {
            m.Id, m.GroupCode, m.UserCode, m.su_UserCode, m.su_UserName, m.MST, m.LogLUDTimeUTC
        }));

    // ── 11. Invoice_Invoice/InvoiceOut (Invoice_InvoiceInput) ────────────────
    private static object ProjectInvoiceInput(InvoiceInvoiceInput i, IEnumerable<InvoiceInvoiceInputDtl>? dtls = null) => new
    {
        i.Id, i.InvoiceCode, i.MST, i.NetworkID, i.FormNo, i.Sign, i.InvoiceNo, i.InvoiceDateUTC,
        i.CustomerMST, i.CustomerNNTCode, i.CustomerNNTName, i.CustomerNNTAddress, i.CustomerNNTBuyerName,
        i.NNTFullName, i.NNTFullAdress, i.NNTPhone, i.NNTEmail,
        i.PaymentMethodCode, i.mpm_PaymentMethodName,
        i.TotalValInvoice, i.TotalValVAT, i.TotalValPmt, i.ValGoodsVAT5, i.ValVAT5, i.ValGoodsVAT10, i.ValVAT10,
        i.CurrencyCode, i.CurrencyRate, i.InvoiceStatus, i.InvoicePDFFilePath, i.Remark,
        i.CreateDTimeUTC, i.CreateBy, i.LogLUDTimeUTC, i.LogLUBy,
        details = dtls?.Select(d => new
        {
            d.Id, d.InvoiceCode, d.Idx, d.SpecCode, d.SpecName, d.ProductID, d.ProductName,
            d.VATRateCode, d.VATRate, d.UnitCode, d.UnitName, d.UnitPrice, d.Qty, d.ValDiscount, d.ValInvoice, d.ValTax
        })
    };

    [HttpGet("invoice-inputs")]
    public async Task<IActionResult> ListInvoiceInputs([FromQuery] InvoiceInputSearchFilter filter)
    {
        var page = await w5.SearchInvoiceInputsAsync(filter);
        var codes = page.Items.Select(x => x.InvoiceCode).ToList();
        var dtls = await db.InvoiceInvoiceInputDtls.AsNoTracking().Where(d => codes.Contains(d.InvoiceCode)).ToListAsync();
        return Ok(new
        {
            page.PageIndex, page.PageSize, page.ItemCount, page.PageCount,
            items = page.Items.Select(i => ProjectInvoiceInput(i, dtls.Where(d => d.InvoiceCode == i.InvoiceCode)))
        });
    }

    [HttpGet("invoice-inputs/{id:int}")]
    public async Task<IActionResult> GetInvoiceInput(int id)
    {
        var row = await db.InvoiceInvoiceInputs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return NotFound(new { errorCode = "ErridNTVAN.Invoice_InvoiceInput_CheckDB_InvoiceNotFound", error = "Không tìm thấy hóa đơn đầu vào." });
        var dtls = await db.InvoiceInvoiceInputDtls.AsNoTracking().Where(d => d.InvoiceCode == row.InvoiceCode).OrderBy(d => d.Idx).ToListAsync();
        return Ok(ProjectInvoiceInput(row, dtls));
    }

    [HttpPost("invoice-inputs")]
    public async Task<IActionResult> CreateInvoiceInput([FromBody] InvoiceInputCreateDto dto)
        => FromBiz(await w5.CreateInvoiceInputAsync(dto, "api"), r => ProjectInvoiceInput(r.Invoice, r.Details));

    [HttpPut("invoice-inputs/{id:int}")]
    public async Task<IActionResult> UpdateInvoiceInput(int id, [FromBody] InvoiceInputPatch patch)
        => FromBiz(await w5.UpdateInvoiceInputAsync(id, patch, "api"), r => ProjectInvoiceInput(r));

    [HttpDelete("invoice-inputs/{id:int}")]
    public async Task<IActionResult> DeleteInvoiceInput(int id)
        => FromBiz(await w5.DeleteInvoiceInputAsync(id), _ => new { ok = true, deleted = true });

    // ── 12. Mst_NNT/ListNNT ──────────────────────────────────────────────────
    [HttpGet("nnts")]
    public async Task<IActionResult> ListNNTs([FromQuery] MstNntListFilter filter)
    {
        var page = await w5.SearchNNTsAdminAsync(filter);
        return Ok(new
        {
            page.PageIndex, page.PageSize, page.ItemCount, page.PageCount,
            items = page.Items.Select(n => new
            {
                n.Id, n.MST, n.OrgID, n.NetworkID, n.NNTFullName, n.ShortName, n.DLCode,
                n.NNTAddress, n.ProvinceCode, n.mp_ProvinceName, n.DistrictCode, n.md_DistrictName,
                n.ContactName, n.ContactEmail, n.ContactPhone, n.NNTMobile, n.FlagActive,
                n.RegisterStatus, n.TCTStatus, n.LogLUDTimeUTC, n.LogLUBy
            })
        });
    }
}
