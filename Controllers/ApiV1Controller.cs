using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// API JSON cho SPA React (admin) và toàn bộ màn hình port 1:1 từ InBrandCloud V21:
/// - Wave 1 (đã vá Audit Fix Queue): Mst_Product (68+6 cột), Mst_Customer (76 cột), InvF_InventoryOutDtl (33 cột).
/// - Wave 2: Prm_Promotion_Product_PrdPrice (32 cột), Temp_PrintTemp (61 cột), InvF_InventoryOut (52 cột), InvF_InventoryIn (58 cột).
/// </summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public class ApiV1Controller(IStampService svc, IInBrandBizService biz, AppDbContext db, ICache cache, ITenantContext tenant) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var key = $"stamp:dash:{tenant.OrgId}";
        var hit = await cache.GetAsync<DashDto>(key);
        if (hit != null) { Response.Headers["X-Cache"] = "HIT"; return Ok(hit); }
        var d = await svc.DashboardAsync();
        var dto = new DashDto(d.Products, d.Batches, d.Stamps, d.Activated, d.Scans,
            d.ByProduct.Select(x => new ByProductDto(x.Product, x.Count)).ToList());
        await cache.SetAsync(key, dto, TimeSpan.FromSeconds(30));
        Response.Headers["X-Cache"] = "MISS";
        return Ok(dto);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 1 (AUDIT FIXED): Mst_Product (68 cột nguồn + 6 cột MiniStamp gốc)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectProduct(Product p) => new
    {
        p.Id, p.Code, p.Name, p.Manufacturer, p.Description, p.WarrantyMonths,
        p.OrgID, p.ProductCode, p.NetworkID, p.ProductLevelSys, p.ProductCodeUser,
        p.BrandCode, p.ProductType, p.ProductGrpCode, p.ProductName, p.ProductNameEN,
        p.ProductBarCode, p.ProductCodeNetwork, p.ProductCodeBase, p.ProductCodeRoot,
        p.ProductImagePathList, p.ProductFilePathList, p.FlagSerial, p.FlagLot,
        p.ValConvert, p.VATRateCode, p.UnitCode, p.FlagSell, p.FlagBuy,
        p.UPBuy, p.UPSell, p.QtyMaxSt, p.QtyMinSt, p.QtyEffSt,
        p.ListOfPrdDynamicFieldValue, p.ProductStd, p.ProductExpiry, p.ProductQuyCach,
        p.ProductMnfUrl, p.ProductIntro, p.ProductUserGuide, p.ProductDrawing, p.ProductOrigin,
        p.FlagFG, p.CreateDTimeUTC, p.CreateBy, p.LUDTimeUTC, p.LUBy,
        p.FlagActive, p.Remark, p.LogLUDTimeUTC, p.LogLUBy,
        p.ListAttribute, p.ListBOM, p.ProductDelType,
        p.mb_BrandName, p.mpg_ProductGrpName, p.mpt_ProductType, p.mpt_ProductTypeName, p.mvat_VATRate,
        p.DTimeUsed, p.CustomField1, p.CustomField2, p.CustomField3, p.CustomField4, p.CustomField5,
        p.SolutionCode, p.CodeGuid, p.GTIN, p.SSCCType, p.FlagProduct, p.ppdtl_ValPrice,
        p.ELTSMSTId, p.FunctionActionType
    };

    [HttpGet("products")]
    public async Task<IActionResult> Products([FromQuery] string? q, [FromQuery] string? productType, [FromQuery] string? flagActive)
    {
        var query = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(p => EF.Functions.Like(p.Name, pat)
                                  || EF.Functions.Like(p.Code, pat)
                                  || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat))
                                  || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                                  || (p.ProductBarCode != null && EF.Functions.Like(p.ProductBarCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productType))
            query = query.Where(p => p.ProductType != null && EF.Functions.Like(p.ProductType, productType.Trim()));
        if (!string.IsNullOrWhiteSpace(flagActive))
            query = query.Where(p => p.FlagActive == flagActive.Trim());

        var rows = await query.OrderBy(p => p.Code).ToListAsync();
        return Ok(rows.Select(ProjectProduct));
    }

    [HttpGet("products/{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
        return p == null
            ? NotFound(new { errorCode = "Mst_Product_CheckDB_ProductCodeNotFound", error = "Không tìm thấy sản phẩm." })
            : Ok(ProjectProduct(p));
    }

    [HttpPost("products/import-pim")]
    public async Task<IActionResult> ImportFromPim()
    {
        try
        {
            var (added, updated, total) = await svc.ImportFromPimAsync();
            return Ok(new { ok = true, added, updated, total, msg = $"Đồng bộ từ PIM: +{added} mới, {updated} cập nhật ({total} SP)." });
        }
        catch (Exception ex) { return BadRequest(new { ok = false, error = "Không kết nối được MiniPIM: " + ex.Message }); }
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] ProductPatch r)
    {
        var entity = new Product
        {
            Code = r.Code ?? r.ProductCodeUser ?? "",
            Name = r.Name ?? r.ProductName ?? "",
            Manufacturer = r.Manufacturer,
            Description = r.Description,
            WarrantyMonths = r.WarrantyMonths ?? 12,
            OrgID = r.OrgID,
            ProductCode = r.ProductCode,
            NetworkID = r.NetworkID,
            ProductLevelSys = r.ProductLevelSys,
            ProductCodeUser = r.ProductCodeUser ?? r.Code,
            BrandCode = r.BrandCode,
            ProductType = r.ProductType ?? "PRODUCT",
            ProductGrpCode = r.ProductGrpCode,
            ProductName = r.ProductName ?? r.Name,
            ProductNameEN = r.ProductNameEN,
            ProductBarCode = r.ProductBarCode,
            ProductCodeNetwork = r.ProductCodeNetwork,
            ProductCodeBase = r.ProductCodeBase,
            ProductCodeRoot = r.ProductCodeRoot,
            ProductImagePathList = r.ProductImagePathList,
            ProductFilePathList = r.ProductFilePathList,
            FlagSerial = r.FlagSerial ?? "0",
            FlagLot = r.FlagLot ?? "0",
            ValConvert = r.ValConvert ?? 1,
            VATRateCode = r.VATRateCode,
            UnitCode = r.UnitCode,
            FlagSell = r.FlagSell ?? "1",
            FlagBuy = r.FlagBuy ?? "1",
            UPBuy = r.UPBuy ?? 0,
            UPSell = r.UPSell ?? 0,
            QtyMaxSt = r.QtyMaxSt ?? 0,
            QtyMinSt = r.QtyMinSt ?? 0,
            QtyEffSt = r.QtyEffSt ?? 0,
            ListOfPrdDynamicFieldValue = r.ListOfPrdDynamicFieldValue,
            ProductStd = r.ProductStd,
            ProductExpiry = r.ProductExpiry,
            ProductQuyCach = r.ProductQuyCach,
            ProductMnfUrl = r.ProductMnfUrl,
            ProductIntro = r.ProductIntro,
            ProductUserGuide = r.ProductUserGuide,
            ProductDrawing = r.ProductDrawing,
            ProductOrigin = r.ProductOrigin,
            FlagFG = r.FlagFG ?? "0",
            FlagActive = r.FlagActive ?? "1",
            Remark = r.Remark,
            ListAttribute = r.ListAttribute,
            ListBOM = r.ListBOM,
            ProductDelType = r.ProductDelType,
            mb_BrandName = r.mb_BrandName,
            mpg_ProductGrpName = r.mpg_ProductGrpName,
            mpt_ProductType = r.mpt_ProductType,
            mpt_ProductTypeName = r.mpt_ProductTypeName,
            mvat_VATRate = r.mvat_VATRate,
            DTimeUsed = r.DTimeUsed,
            CustomField1 = r.CustomField1,
            CustomField2 = r.CustomField2,
            CustomField3 = r.CustomField3,
            CustomField4 = r.CustomField4,
            CustomField5 = r.CustomField5,
            SolutionCode = r.SolutionCode,
            CodeGuid = r.CodeGuid,
            GTIN = r.GTIN,
            SSCCType = r.SSCCType,
            FlagProduct = r.FlagProduct ?? "1",
            ppdtl_ValPrice = r.ppdtl_ValPrice,
            ELTSMSTId = r.ELTSMSTId,
            FunctionActionType = r.FunctionActionType ?? "CREATE"
        };
        var res = await biz.ValidateAndCreateProductAsync(entity, "api");
        return FromBiz(res, p => new { id = p.Id, product = ProjectProduct(p) });
    }

    [HttpPut("products/{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductPatch r)
    {
        var res = await biz.ValidateAndUpdateProductAsync(id, r, "api");
        return FromBiz(res, ProjectProduct);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 1 (AUDIT FIXED): Mst_Customer (76 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectCustomer(MstCustomer c) => new
    {
        c.Id,
        c.OrgID, c.CustomerCodeSys, c.NetworkID, c.CustomerCode, c.CustomerType,
        c.CustomerGrpCode, c.CustomerSourceCode, c.CustomerName, c.CustomerNameEN,
        c.CustomerGender, c.CustomerPhoneNo, c.CustomerMobilePhone,
        c.ProvinceCode, c.DistrictCode, c.WardCode, c.AreaCode,
        c.CustomerAvatarName, c.CustomerAvatarSpec, c.FlagCustomerAvatarPath, c.CustomerAvatarPath,
        c.CustomerAddress, c.CustomerEmail, c.CustomerDateOfBirth,
        c.GovIDType, c.GovIDCardNo, c.GovIDCardDate, c.GovIDCardPlace,
        c.TaxCode, c.BankCode, c.BankName, c.BankAccountNo,
        c.RepresentName, c.RepresentPosition, c.UserCodeOwner,
        c.ContactName, c.ContactPhone, c.ContactEmail, c.Fax, c.Facebook,
        c.InvoiceCustomerName, c.InvoiceCustomerAddress, c.InvoiceOrgName, c.InvoiceEmailSend,
        c.MST, c.ListOfCustDynamicFieldValue,
        c.FlagDealer, c.FlagSupplier, c.FlagEndUser, c.FlagShipper, c.FlagBank, c.FlagInsurrance,
        c.DTimeUsed, c.CreateDTimeUTC, c.CreateBy, c.LUDTimeUTC, c.LUBy,
        c.FlagActive, c.GLN, c.Remark, c.Coordinates, c.LogLUDTimeUTC, c.LogLUBy,
        c.Org_NNTFullName, c.Network_NNTFullName,
        c.mct_CustomerTypeName, c.mcg_CustomerGrpName, c.mcs_CustomerSourceName,
        c.mp_ProvinceName, c.md_DistrictName, c.mw_WardName, c.ma_AreaName, c.mg_GovIDTypeName,
        c.SolutionCode, c.FunctionActionType, c.OrgIDCTMInvoice, c.CTMCodeSysInvoice
    };

    [HttpGet("customers")]
    public async Task<IActionResult> Customers(
        [FromQuery] string? customerName, [FromQuery] string? customerType,
        [FromQuery] string? customerGrpCode, [FromQuery] string? customerSourceCode,
        [FromQuery] string? customerMobilePhone, [FromQuery] string? contactEmail,
        [FromQuery] string? flagDealer, [FromQuery] string? flagSupplier,
        [FromQuery] string? flagShipper, [FromQuery] string? flagEndUser,
        [FromQuery] string? flagBank, [FromQuery] string? flagInsurrance)
    {
        var q = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat) || EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var types = customerType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerType != null && types.Contains(x.CustomerType));
        }
        if (!string.IsNullOrWhiteSpace(customerGrpCode))
        {
            var grps = customerGrpCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerGrpCode != null && grps.Contains(x.CustomerGrpCode));
        }
        if (!string.IsNullOrWhiteSpace(customerSourceCode))
        {
            var srcs = customerSourceCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerSourceCode != null && srcs.Contains(x.CustomerSourceCode));
        }
        if (!string.IsNullOrWhiteSpace(customerMobilePhone))
            q = q.Where(x => x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, $"%{customerMobilePhone.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(contactEmail))
            q = q.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, $"%{contactEmail.Trim()}%"));

        bool fDealer = flagDealer == "1", fSupplier = flagSupplier == "1", fShipper = flagShipper == "1",
             fEndUser = flagEndUser == "1", fBank = flagBank == "1", fInsur = flagInsurrance == "1";
        if (fDealer || fSupplier || fShipper || fEndUser || fBank || fInsur)
        {
            q = q.Where(x => (fDealer && x.FlagDealer == "1")
                          || (fSupplier && x.FlagSupplier == "1")
                          || (fShipper && x.FlagShipper == "1")
                          || (fEndUser && x.FlagEndUser == "1")
                          || (fBank && x.FlagBank == "1")
                          || (fInsur && x.FlagInsurrance == "1"));
        }

        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectCustomer));
    }

    [HttpGet("customers/{id:int}")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        return c == null
            ? NotFound(new { errorCode = "Mst_Customer_CheckDB_CustomerNotFound", error = "Không tìm thấy khách hàng." })
            : Ok(ProjectCustomer(c));
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer([FromBody] MstCustomer r)
    {
        var res = await biz.ValidateAndCreateCustomerAsync(r, "api");
        return FromBiz(res, c => new { id = c.Id, message = "Tạo mới khách hàng thành công!", customer = ProjectCustomer(c) });
    }

    [HttpPut("customers/{id:int}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerPatch r)
    {
        var res = await biz.ValidateAndUpdateCustomerAsync(id, r, "api");
        return FromBiz(res, ProjectCustomer);
    }

    [HttpDelete("customers/{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var res = await biz.DeleteCustomerAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 1 (AUDIT FIXED): InvF_InventoryOutDtl (33 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectOutDtl(InvFInventoryOutDtl d) => new
    {
        d.Id,
        d.IF_InvOutNo, d.InvCodeOutActual, d.ProductCodeRoot, d.ProductCode, d.NetworkID,
        d.Qty, d.UPOut, d.UPOutDesc, d.ValOut, d.ValOutDesc, d.ValOutAfterDesc,
        d.UnitCode, d.IF_InvOutStatusDtl, d.Remark, d.LogLUDTimeUTC, d.LogLUBy,
        d.FlagLot, d.FlagSerial, d.ProductType,
        d.mp_ProductCodeUser, d.mp_ProductCodeBase, d.mp_ProductName,
        d.ValConvert, d.QtyInv, d.mii_InvCode, d.mii_InvName,
        d.OrgID, d.ListInvCodeOutActual, d.QtyTotalOK,
        d.ProductLotNo, d.ProductionDate, d.ExpiredDate, d.SerialNo
    };

    [HttpGet("inventory-out-dtl")]
    public async Task<IActionResult> InventoryOutDtls(
        [FromQuery] string? ifInvOutNo, [FromQuery] string? productCode, [FromQuery] string? invCodeOutActual, [FromQuery] string? status)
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

        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectOutDtl));
    }

    [HttpGet("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> GetInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        return d == null
            ? NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." })
            : Ok(ProjectOutDtl(d));
    }

    [HttpPost("inventory-out-dtl")]
    public async Task<IActionResult> CreateInventoryOutDtl([FromBody] InvFInventoryOutDtl r)
    {
        var res = await biz.ValidateAndCreateOutDtlAsync(r, "api");
        return FromBiz(res, d => new { id = d.Id, item = ProjectOutDtl(d) });
    }

    [HttpPut("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> UpdateInventoryOutDtl(int id, [FromBody] InvOutDtlPatch r)
    {
        var res = await biz.ValidateAndUpdateOutDtlAsync(id, r, "api");
        return FromBiz(res, ProjectOutDtl);
    }

    // Duyệt đồng bộ TOÀN BỘ dòng cùng số phiếu IF_InvOutNo + trừ tồn QtyInv/QtyTotalOK
    [HttpPost("inventory-out-dtl/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        var res = await biz.ApproveVoucherOutAsync(d.IF_InvOutNo, "api");
        return FromBiz(res, rows => new { ifInvOutNo = d.IF_InvOutNo, approvedCount = rows.Count, items = rows.Select(ProjectOutDtl) });
    }

    [HttpPost("inventory-out-dtl/voucher/{ifInvOutNo}/approve")]
    public async Task<IActionResult> ApproveVoucherOut(string ifInvOutNo)
    {
        var res = await biz.ApproveVoucherOutAsync(ifInvOutNo, "api");
        return FromBiz(res, rows => new { ifInvOutNo, approvedCount = rows.Count, items = rows.Select(ProjectOutDtl) });
    }

    [HttpPost("inventory-out-dtl/{id:int}/cancel")]
    public async Task<IActionResult> CancelInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        var res = await biz.CancelVoucherOutAsync(d.IF_InvOutNo, "api");
        return FromBiz(res, rows => new { ifInvOutNo = d.IF_InvOutNo, canceledCount = rows.Count, items = rows.Select(ProjectOutDtl) });
    }

    [HttpDelete("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> DeleteInventoryOutDtl(int id)
    {
        var res = await biz.DeleteOutDtlAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (1/4): Prm_Promotion_Product_PrdPrice (32 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private object ProjectPromotionProduct(PrmPromotionProductPrdPrice p) => new
    {
        p.Id, p.OrgID, p.PRMCodeSys, p.PRMCode, p.PRMMainType, p.PRMPrdType,
        p.ProductCode, p.ProductCodeUser, p.ProductName, p.UnitCode,
        p.VATRateCode, p.VATRate, p.Idx, p.MapIdx, p.RefCode, p.RefType,
        p.Qty, p.UPDc, p.UPRateDc, p.UPDcMax,
        p.ValOrdDc, p.ValOrdRateDc, p.ValOrdDcMax,
        p.CurrencyCode, p.ExchangeRate, p.FlagOverwriteUPSell, p.FlagActive,
        p.ValPrice, p.CommissionRate, p.ProductImagePath, p.ProductImagePathList,
        p.PrdPriceCode, p.CmsPolicyCodeSys,
        netUnitPrice = biz.CalcPromotionNetUnitPrice(p)
    };

    [HttpGet("promotion-products")]
    public async Task<IActionResult> PromotionProducts([FromQuery] string? q, [FromQuery] string? prmCodeSys, [FromQuery] string? refType)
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

        var list = await query.OrderBy(x => x.PRMCodeSys).ThenBy(x => x.Idx).ThenBy(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectPromotionProduct));
    }

    [HttpGet("promotion-products/{id:int}")]
    public async Task<IActionResult> GetPromotionProduct(int id)
    {
        var item = await db.PromotionProducts.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "Prm_Promotion_CheckDB_NotFound", error = "Không tìm thấy hàng hóa khuyến mại." })
            : Ok(ProjectPromotionProduct(item));
    }

    [HttpPost("promotion-products")]
    public async Task<IActionResult> CreatePromotionProduct([FromBody] PrmPromotionProductPrdPrice r)
    {
        var res = await biz.CreatePromotionProductAsync(r);
        return FromBiz(res, p => new { id = p.Id, item = ProjectPromotionProduct(p) });
    }

    [HttpPut("promotion-products/{id:int}")]
    public async Task<IActionResult> UpdatePromotionProduct(int id, [FromBody] PromotionProductPatch r)
    {
        var res = await biz.UpdatePromotionProductAsync(id, r);
        return FromBiz(res, ProjectPromotionProduct);
    }

    [HttpPost("promotion-products/expand-group")]
    public async Task<IActionResult> ExpandPromotionGroup([FromBody] ExpandGroupReq r)
    {
        var res = await biz.ExpandPromotionProductGroupAsync(r.PRMCodeSys ?? "", r.ProductGrpCode ?? "");
        return FromBiz(res, added => new { addedCount = added.Count, items = added.Select(ProjectPromotionProduct) });
    }

    [HttpDelete("promotion-products/{id:int}")]
    public async Task<IActionResult> DeletePromotionProduct(int id)
    {
        var res = await biz.DeletePromotionProductAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (2/4): Temp_PrintTemp (61 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectPrintTemp(TempPrintTemp t) => new
    {
        t.Id,
        t.PrintTempCode, t.NetworkID, t.PrintTempDesc, t.OrgID, t.PrintTempBody,
        t.PrintTempType, t.BusinessType, t.LogoFilePath, t.LogoFilePathBase64, t.NNTName,
        t.BackgroundFilePath, t.BackgroundFilePathBase64, t.ImageUrl, t.TempType,
        t.CreateDTimeUTC, t.CreateBy, t.LUDTimeUTC, t.LUBy,
        t.ApprDTimeUTC, t.ApprBy, t.CancelDTimeUTC, t.CancelBy, t.PrintTempStatus,
        t.FlagActive, t.Remark, t.LogLUDTimeUTC, t.LogLUBy,
        t.mptt_PrintTempType, t.mptt_PrintTempTypeName, t.mbt_BusinessType, t.mbt_BusinessTypeName,
        t.mttp_TempType, t.mttp_TempTypeName,
        t.LogoFilePathName, t.FlagUploadLogoFilePathBase64, t.BackgroundFilePathName, t.FlagUploadBackgroundFilePathBase64,
        t.PrintTempCodeUser, t.LQRefNo, t.LQRefNoSys, t.LQOrgID,
        t.PrintTempParent, t.PrintTempBUCode, t.PrintTempBUPattern, t.PrintTempLevel,
        t.LastUsedDTimeUTC, t.PrintTempName, t.FlagPIN,
        t.TempFilePath, t.TempFileName, t.StampMaterial, t.GlueType, t.ManufactureType, t.StampType, t.PrintInkType,
        t.FlagUploadImageUrlBase64, t.FlagUploadTempFilePathBase64,
        t.t_mpf_UPSell, t.FlagUsed, t.ImageUrlName, t.DVSDNNTName
    };

    [HttpGet("print-temps")]
    public async Task<IActionResult> PrintTemps([FromQuery] string? q, [FromQuery] string? status, [FromQuery] string? flagActive)
    {
        var query = db.PrintTemps.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat)
                                  || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat))
                                  || (x.NNTName != null && EF.Functions.Like(x.NNTName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.PrintTempStatus != null && EF.Functions.Like(x.PrintTempStatus, status.Trim()));
        if (!string.IsNullOrWhiteSpace(flagActive))
            query = query.Where(x => x.FlagActive == flagActive.Trim());

        var list = await query.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectPrintTemp));
    }

    [HttpGet("print-temps/{id:int}")]
    public async Task<IActionResult> GetPrintTemp(int id)
    {
        var t = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        return t == null
            ? NotFound(new { errorCode = "ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", error = "Không tìm thấy mẫu tem." })
            : Ok(ProjectPrintTemp(t));
    }

    [HttpPost("print-temps")]
    public async Task<IActionResult> CreatePrintTemp([FromBody] TempPrintTemp r)
    {
        var res = await biz.CreatePrintTempAsync(r, "api");
        return FromBiz(res, t => new { id = t.Id, item = ProjectPrintTemp(t) });
    }

    [HttpPut("print-temps/{id:int}")]
    public async Task<IActionResult> UpdatePrintTemp(int id, [FromBody] PrintTempPatch r)
    {
        var res = await biz.UpdatePrintTempAsync(id, r, "api");
        return FromBiz(res, ProjectPrintTemp);
    }

    [HttpPost("print-temps/{id:int}/approve")]
    public async Task<IActionResult> ApprovePrintTemp(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.ApprovePrintTempAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectPrintTemp);
    }

    [HttpPost("print-temps/{id:int}/cancel")]
    public async Task<IActionResult> CancelPrintTemp(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.CancelPrintTempAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectPrintTemp);
    }

    [HttpDelete("print-temps/{id:int}")]
    public async Task<IActionResult> DeletePrintTemp(int id)
    {
        var res = await biz.DeletePrintTempAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (3/4): InvF_InventoryOut Master (52 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectInventoryOut(InvFInventoryOut o) => new
    {
        o.Id,
        o.IF_InvOutNo, o.NetworkID, o.OrgID, o.InvOutType, o.InvCodeOut, o.IF_InvAudNo,
        o.CustomerCode, o.OrderNoSys, o.OrderNo, o.OrderType, o.RefNoSys, o.RefNo, o.RefType,
        o.UseReceive, o.TotalValOut, o.TotalValOutDesc, o.TotalValOutAfterDesc,
        o.CreateDTimeUTC, o.CreateBy, o.LUDTimeUTC, o.LUBy, o.ApprDTimeUTC, o.ApprBy,
        o.ProfileStatus, o.IF_InvOutStatus, o.Remark, o.LogLUDTimeUTC, o.LogLUBy,
        o.InvFCFOutCode01, o.InvFCFOutCode02, o.InvFCFOutCode03, o.InvFCFOutCode04, o.InvFCFOutCode05,
        o.InvFCFOutCode06, o.InvFCFOutCode07, o.InvFCFOutCode08, o.InvFCFOutCode09, o.InvFCFOutCode10,
        o.mct_CustomerCode, o.mct_CustomerCodeSys, o.mct_CustomerName,
        o.miot_InvOutType, o.miot_InvOutTypeName, o.mii_InvCode, o.mii_InvName,
        o.IF_InvOutNo_Root, o.FlagCallInBrand, o.FlagNotify,
        o.ShippingCustomerCode, o.ShippingAreaCode, o.AreaCode
    };

    [HttpGet("inventory-out")]
    public async Task<IActionResult> InventoryOuts(
        [FromQuery] string? ifInvOutNo, [FromQuery] string? refNo, [FromQuery] string? invCodeOut,
        [FromQuery] string? customerCode, [FromQuery] string? status)
    {
        var q = db.InventoryOuts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
            q = q.Where(x => EF.Functions.Like(x.IF_InvOutNo, $"%{ifInvOutNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(refNo))
            q = q.Where(x => x.RefNo != null && EF.Functions.Like(x.RefNo, refNo.Trim()));
        if (!string.IsNullOrWhiteSpace(invCodeOut))
            q = q.Where(x => x.InvCodeOut != null && EF.Functions.Like(x.InvCodeOut, invCodeOut.Trim()));
        if (!string.IsNullOrWhiteSpace(customerCode))
            q = q.Where(x => x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, customerCode.Trim()));
        if (!string.IsNullOrWhiteSpace(status))
        {
            var sts = status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.IF_InvOutStatus != null && sts.Contains(x.IF_InvOutStatus));
        }
        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectInventoryOut));
    }

    [HttpGet("inventory-out/{id:int}")]
    public async Task<IActionResult> GetInventoryOut(int id)
    {
        var o = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        return o == null
            ? NotFound(new { errorCode = "ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", error = "Không tìm thấy phiếu xuất kho." })
            : Ok(ProjectInventoryOut(o));
    }

    [HttpPost("inventory-out")]
    public async Task<IActionResult> CreateInventoryOut([FromBody] InvFInventoryOut r)
    {
        var res = await biz.CreateInventoryOutAsync(r, "api");
        return FromBiz(res, o => new { id = o.Id, item = ProjectInventoryOut(o) });
    }

    [HttpPut("inventory-out/{id:int}")]
    public async Task<IActionResult> UpdateInventoryOut(int id, [FromBody] InventoryOutPatch r)
    {
        var res = await biz.UpdateInventoryOutAsync(id, r, "api");
        return FromBiz(res, ProjectInventoryOut);
    }

    [HttpPost("inventory-out/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryOut(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.ApproveInventoryOutAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectInventoryOut);
    }

    [HttpPost("inventory-out/{id:int}/cancel")]
    public async Task<IActionResult> CancelInventoryOut(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.CancelInventoryOutAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectInventoryOut);
    }

    [HttpDelete("inventory-out/{id:int}")]
    public async Task<IActionResult> DeleteInventoryOut(int id)
    {
        var res = await biz.DeleteInventoryOutAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (4/4): InvF_InventoryIn Master (58 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectInventoryIn(InvFInventoryIn i) => new
    {
        i.Id,
        i.IF_InvInNo, i.IF_InvInNo_User, i.NetworkID, i.OrgID, i.InvCodeIn, i.InvInDTime,
        i.CustomerCode, i.AreaCode, i.IF_InvInStatus, i.Remark, i.InfoJson,
        i.CreateDTime, i.CreateBy, i.LUDTime, i.LUBy, i.ApprDTime, i.ApprBy,
        i.CancelDTime, i.CancelBy, i.LogLUDTime, i.LogLUBy,
        i.mct_CustomerCode, i.mct_CustomerCodeSys, i.mct_CustomerName,
        i.InvInType, i.IF_InvAudNo, i.InvoiceNo, i.OrderNoSys, i.OrderNo, i.OrderType,
        i.RefNoSys, i.RefNo, i.RefType, i.UserDeliver,
        i.TotalValIn, i.TotalValInDesc, i.TotalValInAfterDesc,
        i.CreateDTimeUTC, i.LUDTimeUTC, i.ApprDTimeUTC, i.FlagQR, i.LogLUDTimeUTC,
        i.miit_InvInType, i.miit_InvInTypeName, i.mii_InvCode, i.mii_InvName,
        i.su_UserCode_Create, i.su_UserName_Create,
        i.InvFCFInCode01, i.InvFCFInCode02, i.InvFCFInCode03, i.InvFCFInCode04, i.InvFCFInCode05,
        i.InvFCFInCode06, i.InvFCFInCode07, i.InvFCFInCode08, i.InvFCFInCode09, i.InvFCFInCode10
    };

    [HttpGet("inventory-in")]
    public async Task<IActionResult> InventoryIns(
        [FromQuery] string? ifInvInNo, [FromQuery] string? refNo, [FromQuery] string? invCodeIn,
        [FromQuery] string? customerCode, [FromQuery] string? status)
    {
        var q = db.InventoryIns.AsQueryable();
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
            q = q.Where(x => x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, customerCode.Trim()));
        if (!string.IsNullOrWhiteSpace(status))
        {
            var sts = status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.IF_InvInStatus != null && sts.Contains(x.IF_InvInStatus));
        }
        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectInventoryIn));
    }

    [HttpGet("inventory-in/{id:int}")]
    public async Task<IActionResult> GetInventoryIn(int id)
    {
        var item = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound", error = "Không tìm thấy phiếu nhập kho." })
            : Ok(ProjectInventoryIn(item));
    }

    [HttpPost("inventory-in")]
    public async Task<IActionResult> CreateInventoryIn([FromBody] InvFInventoryIn r)
    {
        var res = await biz.CreateInventoryInAsync(r, "api");
        return FromBiz(res, i => new { id = i.Id, item = ProjectInventoryIn(i) });
    }

    [HttpPut("inventory-in/{id:int}")]
    public async Task<IActionResult> UpdateInventoryIn(int id, [FromBody] InventoryInPatch r)
    {
        var res = await biz.UpdateInventoryInAsync(id, r, "api");
        return FromBiz(res, ProjectInventoryIn);
    }

    [HttpPost("inventory-in/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryIn(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.ApproveInventoryInAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectInventoryIn);
    }

    [HttpPost("inventory-in/{id:int}/cancel")]
    public async Task<IActionResult> CancelInventoryIn(int id, [FromBody] RemarkReq? r = null)
    {
        var res = await biz.CancelInventoryInAsync(id, r?.Remark, "api");
        return FromBiz(res, ProjectInventoryIn);
    }

    [HttpDelete("inventory-in/{id:int}")]
    public async Task<IActionResult> DeleteInventoryIn(int id)
    {
        var res = await biz.DeleteInventoryInAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // Existing Batches / Stamps / Rewards / Verify
    // ═════════════════════════════════════════════════════════════════════════
    [HttpGet("batches")]
    public async Task<IActionResult> Batches()
        => Ok((await svc.BatchesAsync()).Select(b => new { b.Id, b.Code, b.ProductId, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity, b.CreatedAt }));

    [HttpGet("batches/{id:int}")]
    public async Task<IActionResult> Batch(int id)
    {
        var b = await svc.GetBatchAsync(id);
        if (b == null) return NotFound(new { error = "Không tìm thấy lô." });
        return Ok(new
        {
            b.Id, b.Code, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity,
            activated = b.Stamps.Count(s => s.Status == StampStatus.Activated),
            stamps = b.Stamps.Take(200).Select(s => new { s.Id, s.QrId, s.Pin, status = (int)s.Status, statusText = Ui.Status(s.Status).text, s.ScanCount })
        });
    }

    [HttpPost("batches")]
    public async Task<IActionResult> Generate([FromBody] BatchReq r)
    {
        if (r.ProductId <= 0) return BadRequest(new { error = "Cần chọn sản phẩm." });
        var id = await svc.GenerateBatchAsync(new StampBatch { ProductId = r.ProductId, LotNo = r.LotNo ?? "", MfgDate = r.MfgDate == default ? DateTime.Today : r.MfgDate, CreatedBy = "api" }, r.Quantity);
        return Ok(new { id });
    }

    [HttpGet("stamps")]
    public async Task<IActionResult> Stamps([FromQuery] string? q, [FromQuery] int? batchId)
        => Ok((await svc.StampsAsync(q, batchId)).Select(s => new
        {
            s.Id, s.QrId, s.Pin, product = s.Product?.Name, batch = s.Batch?.Code,
            status = (int)s.Status, statusText = Ui.Status(s.Status).text, s.ScanCount, s.ActivatedPhone, s.WarrantyEnd, s.PrizeWon
        }));

    [HttpGet("rewards")]
    public async Task<IActionResult> Rewards()
        => Ok((await svc.RewardsAsync()).Select(r => new { r.Id, r.Name, r.Weight, r.Stock, r.IsLose }));

    [HttpGet("verify/{code}")]
    public async Task<IActionResult> Verify(string code)
    {
        var v = await svc.VerifyAsync(code, HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(new
        {
            v.Found, v.Genuine, v.Title, v.Message, v.Warnings,
            product = v.Product == null ? null : new { v.Product.Name, v.Product.Manufacturer, v.Product.WarrantyMonths },
            batch = v.Batch == null ? null : new { v.Batch.LotNo, v.Batch.MfgDate },
            stamp = v.Stamp == null ? null : new { v.Stamp.ScanCount, v.Stamp.Status, activated = v.Stamp.ActivatedAt, warrantyEnd = v.Stamp.WarrantyEnd, hasSpun = v.Stamp.HasSpun, prize = v.Stamp.PrizeWon }
        });
    }

    [HttpPost("verify/{code}/activate")]
    public async Task<IActionResult> Activate(string code, [FromBody] ActivateReq r)
    {
        var (ok, msg) = await svc.ActivateAsync(code, r.Phone ?? "");
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok, error = msg });
    }

    [HttpPost("verify/{code}/spin")]
    public async Task<IActionResult> Spin(string code)
    {
        var (ok, prize) = await svc.SpinAsync(code);
        return ok ? Ok(new { ok, prize }) : BadRequest(new { ok, error = prize });
    }
}

public record DashDto(int Products, int Batches, int Stamps, int Activated, int Scans, List<ByProductDto> ByProduct);
public record ByProductDto(string Product, int Count);
public class BatchReq { public int ProductId { get; set; } public string? LotNo { get; set; } public DateTime MfgDate { get; set; } public int Quantity { get; set; } = 100; }
public class ActivateReq { public string? Phone { get; set; } }
public class ExpandGroupReq { public string? PRMCodeSys { get; set; } public string? ProductGrpCode { get; set; } }
public class RemarkReq { public string? Remark { get; set; } }
