using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 3 (tách file riêng tránh conflict master, W1 & W2).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w3")]
[Produces("application/json")]
public class ApiV1TurboBWave3Controller(ITurboBWave3Service w3, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    // ── 1. Mst_LoyaltyProgram/ShowPopupSearchProduct + Mst_ProductGroup ──────
    private static object ProjectProductGroup(MstProductGroup g) => new
    {
        g.Id, g.OrgID, g.ProductGrpCode, g.NetworkID, g.ProductGrpCodeParent,
        g.ProductGrpBUCode, g.ProductGrpBUPattern, g.ProductGrpName, g.ProductGrpDesc,
        g.BrandCode, g.ProductGrpLevel, g.FlagActive, g.LogLUDTimeUTC, g.LogLUBy
    };

    [HttpGet("loyalty-search-products")]
    public async Task<IActionResult> SearchLoyaltyProducts([FromQuery] string? productGroupCode, [FromQuery] string? productCode)
    {
        var list = await w3.SearchLoyaltyProductsAsync(productGroupCode, productCode);
        return Ok(list.Select(p => new
        {
            p.Id, p.ProductCode, p.ProductCodeUser, p.Code,
            ProductName = p.ProductName ?? p.Name, p.ProductGrpCode, p.mpg_ProductGrpName,
            p.UnitCode, p.UPBuy, p.UPSell, p.FlagActive
        }));
    }

    [HttpGet("product-groups")]
    public async Task<IActionResult> ListProductGroups([FromQuery] string? q)
    {
        var query = db.MstProductGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductGrpCode, pat) || EF.Functions.Like(x.ProductGrpName, pat));
        }
        var rows = await query.OrderBy(x => x.ProductGrpCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectProductGroup));
    }

    [HttpGet("product-groups/{id:int}")]
    public async Task<IActionResult> GetProductGroup(int id)
    {
        var row = await db.MstProductGroups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_ProductGroup_CheckDB_ProductGroupNotFound", error = "Không tìm thấy nhóm hàng hóa." })
            : Ok(ProjectProductGroup(row));
    }

    [HttpPost("product-groups")]
    public async Task<IActionResult> CreateProductGroup([FromBody] MstProductGroup input)
        => FromBiz(await w3.CreateProductGroupAsync(input, "api"), ProjectProductGroup);

    [HttpPut("product-groups/{id:int}")]
    public async Task<IActionResult> UpdateProductGroup(int id, [FromBody] ProductGroupPatch patch)
        => FromBiz(await w3.UpdateProductGroupAsync(id, patch, "api"), ProjectProductGroup);

    [HttpDelete("product-groups/{id:int}")]
    public async Task<IActionResult> DeleteProductGroup(int id)
        => FromBiz(await w3.DeleteProductGroupAsync(id), _ => new { ok = true, deleted = true });

    // ── 2. RptSvND_StorePoint/ShowpopupStorePoint ────────────────────────────
    private static object ProjectStorePointMaster(RptSvNDStorePoint m) => new
    {
        m.Id, m.PhoneNumber, m.ProgramNoSys, m.OrgID, m.ProgramNo, m.NetworkID, m.UserID,
        m.TotalValPoint, m.TotalValPointUsed, m.TotalValPointExpired, m.TotalValPointAvail,
        m.ExpiryDTime, m.FlagActive, m.FlagGift, m.Remark, m.ProductID, m.ProductCode,
        m.WarrantyNo, m.WarrantyDTimeUTC, m.WarrantyBy, m.WarrantyGPSLat, m.WarrantyGPSLong,
        m.MST, m.NNTFullName, m.LogLUDTimeUTC, m.LogLUBy
    };

    private static object ProjectStorePointDtl(RptSvNDStorePointDtl d) => new
    {
        d.Id, d.PhoneNumber, d.ProgramNoSys, d.OrgID, d.ProductID, d.NetworkID,
        d.WarrantyNo, d.WarrantyDTimeUTC, d.WarrantyBy, d.WarrantyGPSLat, d.WarrantyGPSLong,
        d.ValPoint, d.LogLUDTimeUTC, d.LogLUBy, d.ContentType,
        d.mlp_ProgramNo, d.mlpdl_ProductCodeUser, d.mlpdl_ProductName
    };

    [HttpGet("store-points")]
    public async Task<IActionResult> GetStorePoints([FromQuery] string? phonenumber, [FromQuery] string? programno)
    {
        var (masters, details) = await w3.GetStorePointsAsync(phonenumber, programno);
        return Ok(new
        {
            masters = masters.Select(ProjectStorePointMaster),
            details = details.Select(ProjectStorePointDtl)
        });
    }

    [HttpPost("store-points")]
    public async Task<IActionResult> CreateStorePointDetail([FromBody] RptSvNDStorePointDtl input)
        => FromBiz(await w3.CreateStorePointDetailAsync(input, "api"), ProjectStorePointDtl);

    // ── 3. Reports/ShowPopupTonKhoLot ────────────────────────────────────────
    private static object ProjectTonKhoLot(RptInvInventoryBalanceLot x) => new
    {
        x.Id, x.OrgID, x.InvCode, x.ProductLotNo, x.ProductCode, x.ProductCodeBase,
        x.ProductCodeRoot, x.ProductCodeUser, x.ProductName, x.ProductNameEN,
        x.FlagLot, x.FlagSerial, x.ProductType, x.UnitCode, x.ValConvert, x.Qty
    };

    [HttpGet("ton-kho-lots")]
    public async Task<IActionResult> ListTonKhoLots([FromQuery] string? productcode, [FromQuery] string? listInvCode, [FromQuery] string? q)
    {
        var rows = await w3.GetTonKhoLotAsync(productcode, listInvCode, q);
        return Ok(rows.Select(ProjectTonKhoLot));
    }

    [HttpGet("ton-kho-lots/{id:int}")]
    public async Task<IActionResult> GetTonKhoLot(int id)
    {
        var row = await db.RptInvInventoryBalanceLots.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound", error = "Không tìm thấy tồn kho theo Lô." })
            : Ok(ProjectTonKhoLot(row));
    }

    [HttpPost("ton-kho-lots")]
    public async Task<IActionResult> CreateTonKhoLot([FromBody] RptInvInventoryBalanceLot input)
        => FromBiz(await w3.CreateTonKhoLotAsync(input), ProjectTonKhoLot);

    [HttpPut("ton-kho-lots/{id:int}")]
    public async Task<IActionResult> UpdateTonKhoLot(int id, [FromBody] InventoryBalanceLotPatch patch)
        => FromBiz(await w3.UpdateTonKhoLotAsync(id, patch), ProjectTonKhoLot);

    [HttpDelete("ton-kho-lots/{id:int}")]
    public async Task<IActionResult> DeleteTonKhoLot(int id)
        => FromBiz(await w3.DeleteTonKhoLotAsync(id), _ => new { ok = true, deleted = true });

    // ── 4. Register/BuyPackage ───────────────────────────────────────────────
    private static object ProjectPackage(OSInosPackage p) => new
    {
        p.Id, p.OrgID, p.PackageId, p.Name, p.LicenseType, p.Subscription,
        p.Price, p.ImageUrl, p.IntroUrl, p.Description, p.Detail,
        p.FlagActive, p.IsDiscountable, p.LogLUDTimeUTC, p.LogLUBy
    };

    private static object ProjectOrder(InosLicOrder o) => new
    {
        o.Id, o.OrderNo, o.PaymentCode, o.OrgIdRef, o.NetworkID, o.MST,
        o.PackageId, o.PackageName, o.PackagePrice, o.Qty, o.DLCode,
        o.DiscountCode, o.TotalAmount, o.DiscountAmount, o.TotalCost,
        o.PaymentMethod, o.PaymentStatus, o.AgreeTerms, o.Remark,
        o.CreateUserId, o.CreateDTimeUTC, o.ApproveDTimeUTC
    };

    [HttpGet("packages")]
    public async Task<IActionResult> ListPackages([FromQuery] bool activeOnly = true)
    {
        var rows = await w3.GetPackagesAsync(activeOnly);
        return Ok(rows.Select(ProjectPackage));
    }

    [HttpPost("packages")]
    public async Task<IActionResult> CreatePackage([FromBody] OSInosPackage input)
        => FromBiz(await w3.CreatePackageAsync(input, "api"), ProjectPackage);

    [HttpPut("packages/{id:int}")]
    public async Task<IActionResult> UpdatePackage(int id, [FromBody] OSInosPackagePatch patch)
        => FromBiz(await w3.UpdatePackageAsync(id, patch, "api"), ProjectPackage);

    [HttpPost("buy-package")]
    public async Task<IActionResult> BuyPackage([FromBody] BuyPackageRequest req)
        => FromBiz(await w3.BuyPackageOrderAsync(req, "api"), ProjectOrder);

    // ── 5. Sys_User/ChangePassword ───────────────────────────────────────────
    [HttpPost("users/change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
        => FromBiz(await w3.ChangePasswordAsync(req, "api"), u => new
        {
            u.Id, u.UserCode, u.UserName, u.EMail, u.MST, u.FlagActive, u.LogLUDTimeUTC, u.LogLUBy
        });

    // ── 6. Invoice_Invoice/CopyAndCreate ─────────────────────────────────────
    private static object ProjectInvoiceDtl(InvoiceInvoiceDtl d) => new
    {
        d.Id, d.InvoiceCode, d.Idx, d.NetworkID, d.SpecCode, d.SpecName, d.ProductID, d.ProductName,
        d.VATRateCode, d.VATRate, d.VATDesc, d.UnitCode, d.UnitName, d.UnitPrice, d.Qty,
        d.ValInvoice, d.ValTax, d.InventoryCode, d.DiscountRate, d.ValDiscount,
        d.InvoiceDtlStatus, d.Remark, d.InvoiceDCF1, d.InvoiceDCF2, d.InvoiceDCF3,
        d.InvoiceDCF4, d.InvoiceDCF5, d.LogLUDTimeUTC, d.LogLUBy
    };

    private static object ProjectInvoice(InvoiceInvoice inv, IEnumerable<InvoiceInvoiceDtl> dtls) => new
    {
        inv.Id, inv.InvoiceCode, inv.MST, inv.NetworkID, inv.RefNo, inv.FormNo, inv.Sign,
        inv.SourceInvoiceCode, inv.InvoiceAdjType, inv.PaymentMethodCode, inv.mpm_PaymentMethodName, inv.InvoiceType2,
        inv.InvoiceDateUTC, inv.CustomerNNTCode, inv.CustomerNNTName, inv.CustomerNNTAddress,
        inv.CustomerNNTPhone, inv.CustomerNNTBankName, inv.CustomerNNTEmail, inv.CustomerNNTAccNo,
        inv.CustomerNNTBuyerName, inv.CustomerMST, inv.TInvoiceCode, inv.InvoiceNo, inv.EmailSend,
        inv.InvoiceFileSpec, inv.InvoiceFilePath, inv.InvoicePDFFilePath,
        inv.TotalValInvoice, inv.TotalValVAT, inv.TotalValPmt, inv.CurrencyCode, inv.CurrencyRate,
        inv.ValGoodsNotTaxable, inv.ValGoodsNotChargeTax, inv.ValGoodsVAT5, inv.ValVAT5, inv.ValGoodsVAT10, inv.ValVAT10,
        inv.NNTFullName, inv.NNTFullAdress, inv.NNTPhone, inv.NNTFax, inv.NNTEmail, inv.NNTWebsite,
        inv.NNTAccNo, inv.NNTBankName, inv.InvoiceStatus, inv.FlagChange, inv.FlagConfirm,
        inv.FlagCheckCustomer, inv.FlagPushOutSite, inv.FlagDeleteOutSite,
        inv.CreateDTimeUTC, inv.CreateBy, inv.InvoiceNoDTimeUTC, inv.InvoiceNoBy, inv.SignDTimeUTC, inv.SignBy,
        inv.ApprDTimeUTC, inv.ApprBy, inv.CancelDTimeUTC, inv.CancelBy, inv.SendEmailDTimeUTC, inv.SendEmailBy,
        inv.IssuedDTimeUTC, inv.IssuedBy, inv.DeleteDTimeUTC, inv.DeleteBy,
        inv.AttachedDelFileSpec, inv.AttachedDelFilePath, inv.DeleteReason, inv.ChangeDTimeUTC, inv.ChangeBy,
        inv.InvoiceVerifyCQTCode, inv.SignedDate,
        inv.iti_InvoiceTGroupCode, inv.iti_InvoiceType,
        inv.itg_InvoiceTGroupCode, inv.itg_Spec_Prd_Type, inv.itg_VATType,
        inv.CopiedFromInvoiceCode, inv.Remark,
        inv.LUDTimeUTC, inv.LUBy, inv.LogLUDTimeUTC, inv.LogLUBy,
        details = dtls.Select(ProjectInvoiceDtl)
    };

    [HttpGet("invoices")]
    public async Task<IActionResult> ListInvoices([FromQuery] string? q)
    {
        var invs = await w3.ListInvoicesAsync(q);
        var codes = invs.Select(x => x.InvoiceCode).ToList();
        var dtls = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => codes.Contains(d.InvoiceCode)).ToListAsync();
        return Ok(invs.Select(inv => ProjectInvoice(inv, dtls.Where(d => d.InvoiceCode == inv.InvoiceCode))));
    }

    [HttpGet("invoices/{id:int}")]
    public async Task<IActionResult> GetInvoice(int id)
        => FromBiz(await w3.GetInvoiceAsync(id), x => ProjectInvoice(x.Invoice, x.Details));

    [HttpPost("invoices/copy-and-create")]
    public async Task<IActionResult> CopyAndCreateInvoice([FromBody] InvoiceCopyCreateInput input)
        => FromBiz(await w3.CopyAndCreateInvoiceAsync(input, "api"), x => ProjectInvoice(x.Invoice, x.Details));

    [HttpPut("invoices/{id:int}")]
    public async Task<IActionResult> UpdateInvoice(int id, [FromBody] InvoiceInvoicePatch patch)
        => FromBiz(await w3.UpdateInvoiceAsync(id, patch, "api"), x => ProjectInvoice(x.Invoice, x.Details));

    [HttpDelete("invoices/{id:int}")]
    public async Task<IActionResult> DeleteInvoice(int id)
        => FromBiz(await w3.DeleteInvoiceAsync(id), _ => new { ok = true, deleted = true });

    // ── 7 & 8. Mst_NNT/StopService & UpdateidnAdmin ──────────────────────────
    private static object ProjectNNTAdmin(MstNNT n) => new
    {
        n.Id, n.MST, n.OrgID, n.NNTFullName, n.NetworkID, n.MSTParent, n.ProvinceCode, n.DistrictCode,
        n.DLCode, n.NNTAddress, n.NNTMobile, n.NNTPhone, n.NNTFax, n.PresentBy, n.BusinessRegNo,
        n.NNTPosition, n.PresentIDNo, n.PresentIDType, n.GovTaxID, n.ContactName, n.ContactPhone,
        n.ContactEmail, n.Website, n.CANumber, n.CAOrg, n.CAEffDTimeUTCStart, n.CAEffDTimeUTCEnd,
        n.PackageCode, n.CreatedDate, n.AccNo, n.AccHolder, n.BankName, n.BizType, n.BizFieldCode,
        n.BizSizeCode, n.RegisterStatus, n.TCTStatus, n.FlagActive, n.Remark, n.QtyLicense,
        n.ServiceStopReason, n.ServiceStopDetails, n.ServiceStopStatus, n.ServiceStopDTimeUTC, n.ServiceStopBy,
        n.LogLUDTimeUTC, n.LogLUBy
    };

    [HttpPost("nnt/stop-service")]
    public async Task<IActionResult> StopService([FromBody] StopServiceRequest req)
        => FromBiz(await w3.StopServiceAsync(req, "api"), ProjectNNTAdmin);

    [HttpPut("nnt/update-admin/{id:int}")]
    public async Task<IActionResult> UpdateNNTAdmin(int id, [FromBody] MstNNTAdminPatch patch)
        => FromBiz(await w3.UpdateNNTAdminAsync(id, patch, "api"), ProjectNNTAdmin);

    // ── 9 & 10. InvoiceTempGroup/ViewCreate & ViewUpdate ─────────────────────
    private static object ProjectTempGroupField(InvoiceTempGroupField f) => new
    {
        f.Id, f.InvoiceTGroupCode, f.DBFieldName, f.NetworkID, f.TCFType,
        f.FlagActive, f.DBPhysicalType,
        f.icf_InvoiceCustomFieldCode, f.icf_InvoiceCustomFieldName,
        f.idcf_InvoiceDtlCustomFieldCode, f.idcf_InvoiceDtlCustomFieldName,
        f.LogLUDTimeUTC, f.LogLUBy
    };

    private static object ProjectTempGroup(InvoiceTempGroup g, IEnumerable<InvoiceTempGroupField> fields) => new
    {
        g.Id, g.InvoiceTGroupCode, g.MST, g.VATType, g.InvoiceTGroupName,
        g.InvoiceTGroupBody, g.FilePathThumbnail, g.Spec_Prd_Type, g.FlagActive,
        g.TTType, g.LogLUDTimeUTC, g.LogLUBy,
        fields = fields.Select(ProjectTempGroupField)
    };

    [HttpGet("invoice-temp-groups")]
    public async Task<IActionResult> ListInvoiceTempGroups([FromQuery] string? q)
    {
        var groups = await w3.ListInvoiceTempGroupsAsync(q);
        var codes = groups.Select(g => g.InvoiceTGroupCode).ToList();
        var fields = await db.InvoiceTempGroupFields.AsNoTracking().Where(f => codes.Contains(f.InvoiceTGroupCode)).ToListAsync();
        return Ok(groups.Select(g => ProjectTempGroup(g, fields.Where(f => f.InvoiceTGroupCode == g.InvoiceTGroupCode))));
    }

    [HttpGet("invoice-temp-groups/{id:int}")]
    public async Task<IActionResult> GetInvoiceTempGroup(int id)
        => FromBiz(await w3.GetInvoiceTempGroupAsync(id), x => ProjectTempGroup(x.Group, x.Fields));

    [HttpPost("invoice-temp-groups")]
    public async Task<IActionResult> CreateInvoiceTempGroup([FromBody] InvoiceTempGroupCreateInput input)
        => FromBiz(await w3.CreateInvoiceTempGroupAsync(input.Group, input.Fields, "api"), x => ProjectTempGroup(x.Group, x.Fields));

    [HttpPut("invoice-temp-groups/{id:int}")]
    public async Task<IActionResult> UpdateInvoiceTempGroup(int id, [FromBody] InvoiceTempGroupPatch patch)
        => FromBiz(await w3.UpdateInvoiceTempGroupAsync(id, patch, "api"), x => ProjectTempGroup(x.Group, x.Fields));

    [HttpDelete("invoice-temp-groups/{id:int}")]
    public async Task<IActionResult> DeleteInvoiceTempGroup(int id)
        => FromBiz(await w3.DeleteInvoiceTempGroupAsync(id), _ => new { ok = true, deleted = true });

    // ── 11 & 12. VnPayReturn & VnPayReturnLiceseAdd ──────────────────────────
    private static object ProjectVnPayTx(VnPayTransaction tx, InosLicOrder? order) => new
    {
        tx.Id, tx.OrderNo, tx.PaymentCode, tx.ReturnType, tx.NetworkID, tx.MST, tx.Amount,
        tx.vnp_ResponseCode, tx.vnp_TransactionNo, tx.vnp_BankCode, tx.vnp_PayDate,
        tx.vnp_OrderInfo, tx.SignatureValid, tx.PaymentStatus, tx.Message,
        tx.LicenseQtyAdded, tx.CreateDTimeUTC, tx.LogLUDTimeUTC, tx.LogLUBy,
        order = order == null ? null : ProjectOrder(order)
    };

    [HttpPost("vnpay/return")]
    public async Task<IActionResult> VnPayReturn([FromBody] VnPayReturnInput input)
        => FromBiz(await w3.ProcessVnPayReturnAsync(input, "REGISTER", "api"), x => ProjectVnPayTx(x.Tx, x.Order));

    [HttpPost("vnpay/license-return")]
    public async Task<IActionResult> VnPayReturnLicenseAdd([FromBody] VnPayReturnInput input)
        => FromBiz(await w3.ProcessVnPayReturnAsync(input, "LICENSE_ADD", "api"), x => ProjectVnPayTx(x.Tx, x.Order));
}
