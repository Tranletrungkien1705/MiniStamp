using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 7.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w7")]
[Produces("application/json")]
public class ApiV1TurboBWave7Controller(ITurboBWave7Service w7) : ControllerBase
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

    private static object ProjectImportRow(InvoiceImportExcel x) => new
    {
        x.Id, x.InvoiceCode, x.InvoiceNo, x.FormNo, x.Sign, x.InvoiceStatus, x.MailSentDateTime,
        x.CustomerNNTBankName, x.Idx, x.InvoiceDateUTC, x.CustomerNNTCode, x.CustomerNNTName,
        x.CustomerNNTAddress, x.CustomerNNTBuyerName, x.CustomerMST, x.CustomerNNTPhone, x.CustomerNNTAccNo,
        x.EmailSend, x.PaymentMethodCode, x.Remark,
        x.InvoiceCF1, x.InvoiceCF2, x.InvoiceCF3, x.InvoiceCF4, x.InvoiceCF5,
        x.InvoiceCF6, x.InvoiceCF7, x.InvoiceCF8, x.InvoiceCF9, x.InvoiceCF10,
        x.SpecCode, x.SpecName, x.VATRateCode, x.VATRate, x.UnitCode, x.UnitName,
        x.UnitPrice, x.Qty, x.ValInvoice, x.ValTax, x.InventoryCode, x.DiscountRate, x.ValDiscount, x.RemarkDtl,
        x.InvoiceDCF1, x.InvoiceDCF2, x.InvoiceDCF3, x.InvoiceDCF4, x.InvoiceDCF5,
        x.ImportResult, x.FlagResult
    };

    private static object ProjectGovTaxId(MstGovTaxID g) => new
    {
        g.Id, g.GovTaxID, g.NetworkID, g.GovTaxIDParent, g.GovTaxIDBUCode, g.GovTaxIDBUPattern,
        g.ProvinceCode, g.DistrictCode, g.GovTaxIDLevel, g.GovTaxName, g.Level,
        g.Address, g.ContactEmail, g.ContactPhone, g.FlagActive, g.LogLUDTimeUTC, g.LogLUBy
    };

    private static object ProjectProductId(OSPrdCenterPrdProductID p) => new
    {
        p.Id, p.OrgID, p.ProductID, p.SpecCode, p.PrdCustomFieldCode, p.ProductionDate, p.LOTNo, p.BuyDate, p.SecretNo,
        p.WarrantyStartDate, p.WarrantyExpiredDate, p.WarrantyDuration,
        p.RefNo1, p.RefBiz1, p.RefNo2, p.RefBiz2, p.RefNo3, p.RefBiz3, p.Buyer, p.NetworkProductIDCode, p.ProductIDStatus,
        p.CustomField1, p.CustomField2, p.CustomField3, p.CustomField4, p.CustomField5,
        p.LogLUDTimeUTC, p.LogLUBy, p.FlagExist,
        p.ms_SpecCode, p.ms_SpecName, p.ms_SpecDesc, p.ppidc_PrdCustomFieldCode, p.ppidc_PrdCustomFieldName,
        p.mm_ModelCode, p.mb_BrandCode, p.mb_BrandName, p.msp_UnitCode, p.msp_UnitName, p.ms_CustomField1
    };

    private static object ProjectNotification(NotificationSettingViewModel vm) => new
    {
        setting = new
        {
            vm.Setting.Id, vm.Setting.UserId, vm.Setting.NetworkId, vm.Setting.UserCode,
            vm.Setting.Sound, vm.Setting.Popup, vm.Setting.LogLUDTimeUTC, vm.Setting.LogLUBy
        },
        items = vm.AllItems.Select(i => new
        {
            i.Id, i.NetworkId, i.UserCode, i.SolutionCode, i.SolutionName, i.TypeCode, i.Description, i.Enable
        })
    };

    // ── 1. Invoice_ImportExcel ───────────────────────────────────────────────
    [HttpGet("invoice-import-excel")]
    public async Task<IActionResult> SearchImportExcel(
        [FromQuery] string? keyword, [FromQuery] string? status, [FromQuery] string? formNo, [FromQuery] string? sign,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w7.SearchImportExcelAsync(keyword, status, formNo, sign, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectImportRow) });
    }

    [HttpPost("invoice-import-excel")]
    public async Task<IActionResult> CreateImportExcel([FromBody] InvoiceImportExcel item)
        => FromBiz(await w7.CreateImportExcelAsync(item, "api"), ProjectImportRow);

    [HttpPut("invoice-import-excel/{id:int}")]
    public async Task<IActionResult> UpdateImportExcel(int id, [FromBody] InvoiceImportExcelPatch patch)
        => FromBiz(await w7.UpdateImportExcelAsync(id, patch, "api"), ProjectImportRow);

    [HttpDelete("invoice-import-excel/{id:int}")]
    public async Task<IActionResult> DeleteImportExcel(int id)
        => FromBiz(await w7.DeleteImportExcelAsync(id), deleted => new { deleted, id });

    // ── 2. Mst_GovTaxID ──────────────────────────────────────────────────────
    [HttpGet("gov-tax-ids")]
    public async Task<IActionResult> SearchGovTaxIds(
        [FromQuery] string? govTaxId, [FromQuery] string? provinceCode, [FromQuery] string? districtCode, [FromQuery] string? keyword, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w7.SearchGovTaxIdsAsync(govTaxId, provinceCode, districtCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectGovTaxId) });
    }

    [HttpPost("gov-tax-ids")]
    public async Task<IActionResult> CreateGovTaxId([FromBody] MstGovTaxID item)
        => FromBiz(await w7.CreateGovTaxIdAsync(item, "api"), ProjectGovTaxId);

    [HttpPut("gov-tax-ids/{govTaxId}")]
    public async Task<IActionResult> UpdateGovTaxId(string govTaxId, [FromBody] MstGovTaxIdPatch patch)
        => FromBiz(await w7.UpdateGovTaxIdAsync(govTaxId, patch, "api"), ProjectGovTaxId);

    [HttpDelete("gov-tax-ids/{govTaxId}")]
    public async Task<IActionResult> DeleteGovTaxId(string govTaxId)
        => FromBiz(await w7.DeleteGovTaxIdAsync(govTaxId), deleted => new { deleted, govTaxId });

    // ── 3. Invoice_TempInvoice/LoadInvoiceTypeByTTType ───────────────────────
    [HttpGet("temp-invoice/by-tttype")]
    public async Task<IActionResult> GetInvoiceTypeByTTType(
        [FromQuery] string? ttType, [FromQuery] string? tInvoiceCode, [FromQuery] string? invoiceNNTTypeCode)
    {
        var vm = await w7.GetInvoiceTypeByTTTypeAsync(ttType, tInvoiceCode, invoiceNNTTypeCode);
        return Ok(new
        {
            vm.TTType, vm.FormNo, vm.Sign, vm.InvoiceNNTTypeCode, vm.KTTC, vm.HasCQTCode,
            nntTypes = vm.NntTypes.Select(n => new { n.Id, n.InvoiceNNTTypeCode, n.Desc, n.FlagActive, n.LogLUDTimeUTC, n.LogLUBy }),
            tempGroups = vm.TempGroups.Select(g => new { g.InvoiceTGroupCode, g.InvoiceTGroupName, g.VATType, g.TTType })
        });
    }

    [HttpPost("temp-invoice/by-tttype")]
    public async Task<IActionResult> SaveTempInvoiceTTType([FromBody] SaveTempInvoiceTTTypeRequest req)
        => FromBiz(await w7.SaveTempInvoiceTTTypeAsync(req, "api"), t => new
        {
            t.Id, t.TInvoiceCode, t.TInvoiceName, t.MST, t.FormNo, t.Sign, t.InvoiceType,
            t.InvoiceTGroupCode, t.itg_TTType, t.TInvoiceStatus, t.FlagActive
        });

    // ── 4. OS_PrdCenter_Prd_ProductID ────────────────────────────────────────
    [HttpGet("product-ids")]
    public async Task<IActionResult> SearchProductIds(
        [FromQuery] string? specCode, [FromQuery] string? productId, [FromQuery] string? lotNo, [FromQuery] string? status,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w7.SearchProductIdsAsync(specCode, productId, lotNo, status, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectProductId) });
    }

    [HttpPost("product-ids")]
    public async Task<IActionResult> CreateProductId([FromBody] OSPrdCenterPrdProductID item)
        => FromBiz(await w7.CreateProductIdAsync(item, "api"), ProjectProductId);

    [HttpPut("product-ids/{productId}")]
    public async Task<IActionResult> UpdateProductId(string productId, [FromBody] ProductIdPatch patch)
        => FromBiz(await w7.UpdateProductIdAsync(productId, patch, "api"), ProjectProductId);

    [HttpDelete("product-ids/{productId}")]
    public async Task<IActionResult> DeleteProductId(string productId)
        => FromBiz(await w7.DeleteProductIdAsync(productId), deleted => new { deleted, productId });

    // ── 5, 6, 7. Password Reset & Admin Change Password ──────────────────────
    [HttpPost("account/reset")]
    public async Task<IActionResult> AccountReset([FromBody] ResetPasswordRequest req)
        => FromBiz(await w7.ResetPasswordByEmailOrCodeAsync(req, "Account/Reset", "api"), u => new
        {
            u.Id, u.UserCode, u.UserName, u.EMail, u.LogLUDTimeUTC, u.LogLUBy, reset = true
        });

    [HttpPost("register/reset-password")]
    public async Task<IActionResult> RegisterResetPassword([FromBody] ResetPasswordRequest req)
        => FromBiz(await w7.ResetPasswordByEmailOrCodeAsync(req, "Register/ResetPassword", "api"), u => new
        {
            u.Id, u.UserCode, u.UserName, u.EMail, u.LogLUDTimeUTC, u.LogLUBy, reset = true
        });

    [HttpPost("sys-users/change-password")]
    public async Task<IActionResult> AdminChangePassword([FromBody] AdminChangePasswordRequest req)
        => FromBiz(await w7.AdminChangePasswordAsync(req, "api"), u => new
        {
            u.Id, u.UserCode, u.UserName, u.EMail, u.LogLUDTimeUTC, u.LogLUBy, changed = true
        });

    // ── 8. Notification/Setting ──────────────────────────────────────────────
    [HttpGet("notification/setting")]
    public async Task<IActionResult> GetNotificationSetting([FromQuery] string? userCode)
        => Ok(ProjectNotification(await w7.GetNotificationSettingAsync(userCode)));

    [HttpPut("notification/setting")]
    public async Task<IActionResult> SaveNotificationSetting([FromBody] NotificationSettingSaveRequest req)
        => FromBiz(await w7.SaveNotificationSettingAsync(req, "api"), ProjectNotification);

    // ── 9, 10, 11. Reports ───────────────────────────────────────────────────
    [HttpGet("reports/inv-out-fg-sum")]
    public async Task<IActionResult> GetRptOutFgSum(
        [FromQuery] string? mst, [FromQuery] string? partCode, [FromQuery] string? fromDate, [FromQuery] string? toDate)
    {
        var (items, totalQtyOut) = await w7.GetRptOutFgSumAsync(mst, partCode, fromDate, toDate);
        return Ok(new
        {
            count = items.Count, totalQtyOut,
            items = items.Select(x => new { x.Id, x.InvCode, x.DLCode, x.AgentCode, x.AgentName, x.PartCode, x.PartName, x.TotalQtyOut, x.ApprDTimeUTC })
        });
    }

    [HttpPost("reports/inv-out-fg-sum")]
    public async Task<IActionResult> CreateRptOutFgSum([FromBody] RptInvFInventoryOutFGSum item)
        => FromBiz(await w7.CreateRptOutFgSumAsync(item), x => new { x.Id, x.InvCode, x.DLCode, x.AgentCode, x.AgentName, x.PartCode, x.PartName, x.TotalQtyOut, x.ApprDTimeUTC });

    [HttpGet("reports/inv-in-fg-sum")]
    public async Task<IActionResult> GetRptInFgSum([FromQuery] string? partCode, [FromQuery] string? fromDate, [FromQuery] string? toDate)
    {
        var (items, totalQtyIn) = await w7.GetRptInFgSumAsync(partCode, fromDate, toDate);
        return Ok(new
        {
            count = items.Count, totalQtyIn,
            items = items.Select(x => new { x.Id, x.InvCode, x.DLCode, x.PartCode, x.PartName, x.TotalQtyIn, x.ApprDTimeUTC })
        });
    }

    [HttpPost("reports/inv-in-fg-sum")]
    public async Task<IActionResult> CreateRptInFgSum([FromBody] RptInvFInventoryInFGSum item)
        => FromBiz(await w7.CreateRptInFgSumAsync(item), x => new { x.Id, x.InvCode, x.DLCode, x.PartCode, x.PartName, x.TotalQtyIn, x.ApprDTimeUTC });

    [HttpGet("reports/import-error")]
    public async Task<IActionResult> GetRptImportError([FromQuery] string? maDotSx, [FromQuery] string? fromDate, [FromQuery] string? toDate)
    {
        var (items, totalQtyErr, totalSerial) = await w7.GetRptImportErrorAsync(maDotSx, fromDate, toDate);
        return Ok(new
        {
            count = items.Count, totalQtyErr, totalSerial,
            items = items.Select(x => new { x.Id, x.IF_SUIENo, x.Qty, x.TotalIDNo_User, x.ImportDTimeUTC, x.Remark })
        });
    }

    [HttpPost("reports/import-error")]
    public async Task<IActionResult> CreateRptImportError([FromBody] DvpRptStampUserImportErrSum item)
        => FromBiz(await w7.CreateRptImportErrorAsync(item), x => new { x.Id, x.IF_SUIENo, x.Qty, x.TotalIDNo_User, x.ImportDTimeUTC, x.Remark });

    // ── 12. ProductOtherInformation ──────────────────────────────────────────
    [HttpGet("products/{productCode}/other-info")]
    public async Task<IActionResult> GetProductOtherInfo(string productCode)
        => FromBiz(await w7.GetProductOtherInfoAsync(productCode), vm => new
        {
            product = new
            {
                vm.Product.Id, vm.Product.Code, vm.Product.ProductCode, vm.Product.Name,
                vm.Product.ProductNameEN, vm.Product.ProductStd, vm.Product.GTIN,
                vm.Product.FlagSerial, vm.Product.FlagLot, vm.Product.ProductOrigin,
                vm.Product.SSCCType, vm.Product.ProductQuyCach, vm.Product.ProductMnfUrl,
                vm.Product.ProductIntro, vm.Product.ProductUserGuide, vm.Product.ProductDrawing,
                vm.Product.CustomField1, vm.Product.CustomField2, vm.Product.CustomField3,
                vm.Product.CustomField4, vm.Product.CustomField5
            },
            customFields = vm.CustomFields.Select(c => new
            {
                c.Id, c.OrgID, c.ProductCustomFieldCode, c.NetworkID, c.ProductCustomFieldName,
                c.DBPhysicalType, c.FlagActive, c.LogLUDTimeUTC, c.LogLUBy
            }),
            ssccTypes = vm.SSCCTypes.Select(s => new
            {
                s.Id, s.SSCCType, s.NetworkID, s.SSCCTypeName, s.FlagActive, s.LogLUDTimeUTC, s.LogLUBy
            })
        });

    [HttpPut("products/{productCode}/other-info")]
    public async Task<IActionResult> UpdateProductOtherInfo(string productCode, [FromBody] ProductOtherInfoPatch patch)
        => FromBiz(await w7.UpdateProductOtherInfoAsync(productCode, patch, "api"), p => new
        {
            p.Id, p.Code, p.ProductCode, p.ProductNameEN, p.ProductStd, p.GTIN,
            p.FlagSerial, p.FlagLot, p.ProductOrigin, p.SSCCType, p.ProductQuyCach, p.ProductMnfUrl,
            p.ProductIntro, p.ProductUserGuide, p.ProductDrawing,
            p.CustomField1, p.CustomField2, p.CustomField3, p.CustomField4, p.CustomField5,
            p.LogLUDTimeUTC, p.LogLUBy
        });

    [HttpPost("product-custom-fields")]
    public async Task<IActionResult> UpsertCustomField([FromBody] ProductCustomField cf)
        => FromBiz(await w7.UpsertProductCustomFieldAsync(cf, "api"), c => new
        {
            c.Id, c.OrgID, c.ProductCustomFieldCode, c.NetworkID, c.ProductCustomFieldName, c.DBPhysicalType, c.FlagActive
        });

    [HttpPost("sscc-types")]
    public async Task<IActionResult> UpsertSSCCType([FromBody] MstSSCCType sscc)
        => FromBiz(await w7.UpsertSSCCTypeAsync(sscc, "api"), s => new
        {
            s.Id, s.SSCCType, s.NetworkID, s.SSCCTypeName, s.FlagActive
        });
}
