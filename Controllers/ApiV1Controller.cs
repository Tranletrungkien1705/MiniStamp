using Microsoft.AspNetCore.Authorization;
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
[Authorize]
[Route("api/v1")]
[Produces("application/json")]
public partial class ApiV1Controller(IStampService svc, IInBrandBizService biz, AppDbContext db, ICache cache, ITenantContext tenant) : ControllerBase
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
    public async Task<IActionResult> Products(
        [FromQuery] string? q,
        [FromQuery] string? productCodeUserName,
        [FromQuery] string? productType,
        [FromQuery] string? productTypes,
        [FromQuery] string? productGrpCode,
        [FromQuery] string? flagActive)
    {
        var query = db.Products.AsQueryable();
        var kw = !string.IsNullOrWhiteSpace(productCodeUserName) ? productCodeUserName : q;
        if (!string.IsNullOrWhiteSpace(kw))
        {
            var pat = $"%{kw.Trim()}%";
            query = query.Where(p => EF.Functions.Like(p.Name, pat)
                                  || EF.Functions.Like(p.Code, pat)
                                  || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat))
                                  || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                                  || (p.ProductBarCode != null && EF.Functions.Like(p.ProductBarCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productTypes))
        {
            var list = productTypes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.ToUpperInvariant()).ToList();
            if (list.Count > 0)
                query = query.Where(p => p.ProductType != null && list.Contains(p.ProductType.ToUpper()));
        }
        else if (!string.IsNullOrWhiteSpace(productType))
            query = query.Where(p => p.ProductType != null && EF.Functions.Like(p.ProductType, productType.Trim()));
        if (!string.IsNullOrWhiteSpace(productGrpCode))
            query = query.Where(p => p.ProductGrpCode == productGrpCode.Trim());
        if (!string.IsNullOrWhiteSpace(flagActive))
            query = query.Where(p => p.FlagActive == flagActive.Trim());

        var rows = await query.OrderBy(p => p.Code).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectProduct));
    }

    [HttpPost("products/stop")]
    public async Task<IActionResult> StopProducts([FromBody] BatchIdsReq r)
        => FromBiz(await biz.BatchSetProductActiveAsync(r.Ids ?? Array.Empty<int>(), false, "api"), n => new { ok = true, updated = n, flagActive = "0" });

    [HttpPost("products/active")]
    public async Task<IActionResult> ActiveProducts([FromBody] BatchIdsReq r)
        => FromBiz(await biz.BatchSetProductActiveAsync(r.Ids ?? Array.Empty<int>(), true, "api"), n => new { ok = true, updated = n, flagActive = "1" });

    [HttpPost("products/batch-delete")]
    public async Task<IActionResult> BatchDeleteProducts([FromBody] BatchIdsReq r)
        => FromBiz(await biz.BatchDeleteProductsAsync(r.Ids ?? Array.Empty<int>()), n => new { ok = true, deleted = n });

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

    [HttpDelete("products/{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
        => FromBiz(await biz.BatchDeleteProductsAsync(new[] { id }), n => new { ok = true, deleted = n });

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
        [FromQuery] string? q,
        [FromQuery] string? customerName, [FromQuery] string? customerType,
        [FromQuery] string? customerGrpCode, [FromQuery] string? customerSourceCode,
        [FromQuery] string? customerMobilePhone, [FromQuery] string? contactEmail,
        [FromQuery] string? flagDealer, [FromQuery] string? flagSupplier,
        [FromQuery] string? flagShipper, [FromQuery] string? flagEndUser,
        [FromQuery] string? flagBank, [FromQuery] string? flagInsurrance)
    {
        var query = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerCode, pat)
                                  || EF.Functions.Like(x.CustomerName, pat)
                                  || (x.CustomerPhoneNo != null && EF.Functions.Like(x.CustomerPhoneNo, pat))
                                  || (x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, pat))
                                  || (x.CustomerEmail != null && EF.Functions.Like(x.CustomerEmail, pat))
                                  || (x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, pat))
                                  || (x.TaxCode != null && EF.Functions.Like(x.TaxCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerName, pat) || EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var types = customerType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            query = query.Where(x => x.CustomerType != null && types.Contains(x.CustomerType));
        }
        if (!string.IsNullOrWhiteSpace(customerGrpCode))
        {
            var grps = customerGrpCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            query = query.Where(x => x.CustomerGrpCode != null && grps.Contains(x.CustomerGrpCode));
        }
        if (!string.IsNullOrWhiteSpace(customerSourceCode))
        {
            var srcs = customerSourceCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            query = query.Where(x => x.CustomerSourceCode != null && srcs.Contains(x.CustomerSourceCode));
        }
        if (!string.IsNullOrWhiteSpace(customerMobilePhone))
            query = query.Where(x => x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, $"%{customerMobilePhone.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(contactEmail))
            query = query.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, $"%{contactEmail.Trim()}%"));

        bool fDealer = flagDealer == "1", fSupplier = flagSupplier == "1", fShipper = flagShipper == "1",
             fEndUser = flagEndUser == "1", fBank = flagBank == "1", fInsur = flagInsurrance == "1";
        if (fDealer || fSupplier || fShipper || fEndUser || fBank || fInsur)
        {
            query = query.Where(x => (fDealer && x.FlagDealer == "1")
                                  || (fSupplier && x.FlagSupplier == "1")
                                  || (fShipper && x.FlagShipper == "1")
                                  || (fEndUser && x.FlagEndUser == "1")
                                  || (fBank && x.FlagBank == "1")
                                  || (fInsur && x.FlagInsurrance == "1"));
        }

        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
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

        var list = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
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

        var list = await query.OrderBy(x => x.PRMCodeSys).ThenBy(x => x.Idx).ThenBy(x => x.Id).AsNoTracking().ToListAsync();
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
        t.t_mpf_UPSell, t.FlagUsed, t.ImageUrlName, t.DVSDNNTName, t.TemBody, t.FilePathLocal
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

        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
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
        [FromQuery] string? q,
        [FromQuery] string? ifInvOutNo, [FromQuery] string? refNo, [FromQuery] string? invCodeOut,
        [FromQuery] string? customerCode, [FromQuery] string? invOutType,
        [FromQuery] string? createdTimeFrom, [FromQuery] string? createdTimeTo,
        [FromQuery] string? apprTimeFrom, [FromQuery] string? apprTimeTo,
        [FromQuery] string? status)
    {
        var query = db.InventoryOuts.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_InvOutNo, pat)
                                  || (x.RefNo != null && EF.Functions.Like(x.RefNo, pat))
                                  || (x.OrderNo != null && EF.Functions.Like(x.OrderNo, pat))
                                  || (x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, pat))
                                  || (x.mct_CustomerName != null && EF.Functions.Like(x.mct_CustomerName, pat))
                                  || (x.InvCodeOut != null && EF.Functions.Like(x.InvCodeOut, pat))
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var key = ifInvOutNo.Trim();
            query = query.Where(x => x.IF_InvOutNo == key);
        }
        if (!string.IsNullOrWhiteSpace(invOutType))
        {
            var tKey = invOutType.Trim();
            query = query.Where(x => x.InvOutType != null && x.InvOutType == tKey);
        }
        if (!string.IsNullOrWhiteSpace(refNo))
            query = query.Where(x => x.RefNo != null && EF.Functions.Like(x.RefNo, refNo.Trim()));
        if (!string.IsNullOrWhiteSpace(invCodeOut))
            query = query.Where(x => x.InvCodeOut != null && EF.Functions.Like(x.InvCodeOut, invCodeOut.Trim()));
        if (!string.IsNullOrWhiteSpace(customerCode))
            query = query.Where(x => x.CustomerCode != null && EF.Functions.Like(x.CustomerCode, customerCode.Trim()));
        if (!string.IsNullOrWhiteSpace(createdTimeFrom))
        {
            var fromStr = createdTimeFrom.Trim() + " 00:00:00";
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(createdTimeTo))
        {
            var toStr = createdTimeTo.Trim() + " 23:59:59";
            query = query.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, toStr) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(apprTimeFrom))
        {
            var fromStr = apprTimeFrom.Trim() + " 00:00:00";
            query = query.Where(x => x.ApprDTimeUTC != null && string.Compare(x.ApprDTimeUTC, fromStr) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(apprTimeTo))
        {
            var toStr = apprTimeTo.Trim() + " 23:59:59";
            query = query.Where(x => x.ApprDTimeUTC != null && string.Compare(x.ApprDTimeUTC, toStr) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var sts = status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            query = query.Where(x => x.IF_InvOutStatus != null && sts.Contains(x.IF_InvOutStatus));
        }
        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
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

    [HttpGet("inventory-out/{id:int}/full")]
    public async Task<IActionResult> GetInventoryOutFull(int id)
    {
        var o = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (o == null)
            return NotFound(new { errorCode = "ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", error = "Không tìm thấy phiếu xuất kho." });
        var dtls = await db.InventoryOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == o.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();
        return Ok(new { master = ProjectInventoryOut(o), details = dtls });
    }

    [HttpPost("inventory-out/full")]
    public async Task<IActionResult> CreateInventoryOutFull([FromBody] InvOutFullRequest req)
    {
        var res = await biz.CreateInventoryOutFullAsync(req, "api");
        return FromBiz(res, r => new { id = r.Master.Id, master = ProjectInventoryOut(r.Master), details = r.Details });
    }

    [HttpPut("inventory-out/{id:int}/full")]
    public async Task<IActionResult> UpdateInventoryOutFull(int id, [FromBody] InvOutFullRequest req)
    {
        var res = await biz.UpdateInventoryOutFullAsync(id, req, "api");
        return FromBiz(res, r => new { master = ProjectInventoryOut(r.Master), details = r.Details });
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
        var list = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        var nos = list.Select(x => x.IF_InvInNo).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        var rawDtls = nos.Count > 0
            ? await db.InventoryInDtls.AsNoTracking()
                .Where(d => nos.Contains(d.IF_InvInNo))
                .Select(d => new { d.IF_InvInNo, d.UserQty, d.Qty, d.LotNo })
                .ToListAsync()
            : [];
        var dtlStats = rawDtls
            .GroupBy(d => d.IF_InvInNo, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    LineCount = g.Count(),
                    TotalQty = g.Sum(x => x.UserQty > 0 ? x.UserQty : x.Qty),
                    FirstLot = g.Select(x => x.LotNo).FirstOrDefault(l => !string.IsNullOrWhiteSpace(l))
                },
                StringComparer.OrdinalIgnoreCase);
        var qrStats = nos.Count > 0
            ? await db.InventoryVerifiedIDs.AsNoTracking()
                .Where(v => v.IF_InvInNo != null && nos.Contains(v.IF_InvInNo))
                .GroupBy(v => v.IF_InvInNo!)
                .Select(g => new { No = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.No, x => x.Count, StringComparer.OrdinalIgnoreCase)
            : [];

        return Ok(list.Select(i =>
        {
            dtlStats.TryGetValue(i.IF_InvInNo, out var ds);
            qrStats.TryGetValue(i.IF_InvInNo, out var qcnt);
            return new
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
                i.InvFCFInCode06, i.InvFCFInCode07, i.InvFCFInCode08, i.InvFCFInCode09, i.InvFCFInCode10,
                lineCount = ds?.LineCount ?? 0,
                totalQty = ds?.TotalQty ?? 0m,
                qrCount = qcnt,
                productionBatch = ds?.FirstLot ?? i.InvFCFInCode02
            };
        }));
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
    // WAVE 3 (1/6): TrademarkProtection — Inv_GenTimes (32 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectGenTimes(InvGenTimes g) => new
    {
        g.Id,
        g.GenTimesNo, g.NetworkID, g.OrgID, g.PrintTempCode, g.ConfigDomain, g.PrintTempBody,
        g.NNTName, g.LogoFilePath, g.BackgroundFilePath, g.ProductCode, g.ProductName,
        g.QRType, g.QRTemplate, g.FlagMap, g.FlagPIN, g.Qty, g.Remark,
        g.CreateDTimeUTC, g.CreateBy, g.PrintOrdNo, g.QtyPrintStart, g.QtyPrintEnd,
        g.LogLUDTimeUTC, g.LogLUBy, g.ProductionLotNo, g.ProductionDate, g.ShiftInCode,
        g.UserKCS, g.QtyPrintTotal, g.QtyPrintedTotal, g.QtyPrintRemain, g.OrderSRNoSys
    };

    [HttpGet("trademark-protection/summary")]
    public async Task<IActionResult> TrademarkSummary()
        => Ok(await biz.GetTrademarkLicenseSummaryAsync());

    [HttpGet("trademark-protection/gen-times")]
    public async Task<IActionResult> GenTimes([FromQuery] string? q, [FromQuery] string? qrType)
    {
        var query = db.GenTimes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.GenTimesNo, pat)
                                  || (x.ProductCode != null && EF.Functions.Like(x.ProductCode, pat))
                                  || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(qrType))
            query = query.Where(x => x.QRType != null && x.QRType == qrType.Trim().ToUpperInvariant());
        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(list.Select(ProjectGenTimes));
    }

    [HttpGet("trademark-protection/gen-times/{id:int}")]
    public async Task<IActionResult> GetGenTimes(int id)
    {
        var g = await db.GenTimes.FirstOrDefaultAsync(x => x.Id == id);
        return g == null
            ? NotFound(new { errorCode = "ErridInBrand.Inv_GenTimes_NotFound", error = "Không tìm thấy đợt sinh tem." })
            : Ok(ProjectGenTimes(g));
    }

    [HttpGet("trademark-protection/gen-times/{id:int}/detail")]
    public async Task<IActionResult> GetGenTimesDetail(int id)
    {
        var g = await db.GenTimes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (g == null)
            return NotFound(new { errorCode = "ErridInBrand.Inv_GenTimes_NotFound", error = "Không tìm thấy đợt sinh tem." });

        var vQuery = db.InventoryVerifiedIDs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(g.ProductCode))
            vQuery = vQuery.Where(x => x.ProductCode == g.ProductCode);
        if (!string.IsNullOrWhiteSpace(g.ProductionLotNo))
            vQuery = vQuery.Where(x => x.ProductionLotNo == g.ProductionLotNo);
        var verifiedIds = await vQuery.OrderByDescending(x => x.Id).Take(200).Select(x => new
        {
            x.Id, x.IDNo, x.PIN, x.ProductCode, x.mp_ProductName, x.ProductionLotNo,
            x.StampType, x.FlagMap, x.FlagPIN, x.CreateDTimeUTC
        }).ToListAsync();

        var secrets = await db.InvInventorySecrets.AsNoTracking()
            .Where(x => x.GenTimesNo == g.GenTimesNo)
            .OrderByDescending(x => x.Id).Take(200)
            .Select(x => new { x.Id, x.SerialNo, x.SecretNo, x.FlagUsed, x.GenTimesNo })
            .ToListAsync();

        var boxes = await db.InventoryBoxes.AsNoTracking()
            .Where(x => x.GenTimesBoxNo == g.GenTimesNo)
            .OrderByDescending(x => x.Id).Take(200)
            .Select(x => new { x.Id, x.BoxNo, x.QR_BoxNo, x.FlagMap, x.FlagUsed, genTimesNo = x.GenTimesBoxNo })
            .ToListAsync();

        return Ok(new { item = ProjectGenTimes(g), verifiedIds, secrets, boxes });
    }

    [HttpPost("trademark-protection/gen-times")]
    public async Task<IActionResult> CreateGenTimes([FromBody] InvGenTimes r)
    {
        var res = await biz.CreateGenTimesAsync(r, "api");
        return FromBiz(res, g => new { id = g.Id, item = ProjectGenTimes(g) });
    }

    [HttpDelete("trademark-protection/gen-times/{id:int}")]
    public async Task<IActionResult> DeleteGenTimes(int id)
    {
        var res = await biz.DeleteGenTimesAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (2/6): OS_PrdCenter_Mst_Spec — Mst_Spec (41 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectMstSpec(OSPrdCenterMstSpec s) => new
    {
        s.Id,
        s.OrgID, s.SpecCode, s.NetworkID, s.SpecName, s.SpecDesc, s.ModelCode,
        s.SpecType1, s.SpecType2, s.Color, s.FlagHasSerial, s.FlagHasLOT,
        s.DefaultUnitCode, s.StandardUnitCode, s.NetworkSpecCode, s.Remark,
        s.FlagActive, s.FlagExist,
        s.CustomField1, s.CustomField2, s.CustomField3, s.CustomField4, s.CustomField5,
        s.CustomField6, s.CustomField7, s.CustomField8, s.CustomField9, s.CustomField10,
        s.LogLUDTimeUTC, s.LogLUBy,
        s.mst1_SpecType1, s.mst1_SpecType1Name, s.mst2_SpecType2, s.mst2_SpecType2Name,
        s.msc_SpecCustomFieldCode, s.msc_SpecCustomFieldName, s.mm_ModelCode,
        s.mb_BrandCode, s.mb_BrandName, s.msp_UnitCode, s.msp_BuyPrice, s.msp_SellPrice, s.msp_UnitName
    };

    [HttpGet("mst-spec")]
    public async Task<IActionResult> MstSpecs(
        [FromQuery] string? orgId, [FromQuery] string? specCode, [FromQuery] string? specName,
        [FromQuery] string? specType1, [FromQuery] string? flagActive)
    {
        var q = db.MstSpecs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgId))
            q = q.Where(x => x.OrgID != null && x.OrgID == orgId.Trim());
        if (!string.IsNullOrWhiteSpace(specCode))
            q = q.Where(x => EF.Functions.Like(x.SpecCode, $"%{specCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(specName))
            q = q.Where(x => EF.Functions.Like(x.SpecName, $"%{specName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(specType1))
            q = q.Where(x => x.SpecType1 != null && x.SpecType1 == specType1.Trim());
        if (!string.IsNullOrWhiteSpace(flagActive))
            q = q.Where(x => x.FlagActive != null && x.FlagActive == flagActive.Trim());
        var list = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(list.Select(ProjectMstSpec));
    }

    [HttpGet("mst-spec/{id:int}")]
    public async Task<IActionResult> GetMstSpec(int id)
    {
        var s = await db.MstSpecs.FirstOrDefaultAsync(x => x.Id == id);
        return s == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_Spec_CheckDB_SpecNotFound", error = "Không tìm thấy hàng hóa thông số kỹ thuật." })
            : Ok(ProjectMstSpec(s));
    }

    [HttpPost("mst-spec")]
    public async Task<IActionResult> CreateMstSpec([FromBody] OSPrdCenterMstSpec r)
    {
        var res = await biz.CreateMstSpecAsync(r, "api");
        return FromBiz(res, s => new { id = s.Id, item = ProjectMstSpec(s) });
    }

    [HttpPut("mst-spec/{id:int}")]
    public async Task<IActionResult> UpdateMstSpec(int id, [FromBody] MstSpecPatch r)
    {
        var res = await biz.UpdateMstSpecAsync(id, r, "api");
        return FromBiz(res, ProjectMstSpec);
    }

    [HttpDelete("mst-spec/{id:int}")]
    public async Task<IActionResult> DeleteMstSpec(int id)
    {
        var res = await biz.DeleteMstSpecAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (3/6 & 5/6): Mst_NNT — Update & Detail (64 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectMstNNT(MstNNT n) => new
    {
        n.Id,
        n.MST, n.OrgID, n.NNTFullName, n.NetworkID, n.MSTParent, n.MSTBUCode, n.MSTBUPattern, n.MSTLevel,
        n.ProvinceCode, n.DistrictCode, n.DLCode, n.NNTAddress, n.NNTMobile, n.NNTPhone, n.NNTFax,
        n.PresentBy, n.BusinessRegNo, n.NNTPosition, n.PresentIDNo, n.PresentIDType, n.GovTaxID,
        n.ContactName, n.ContactPhone, n.ContactEmail, n.Website,
        n.CANumber, n.CAOrg, n.CAEffDTimeUTCStart, n.CAEffDTimeUTCEnd, n.PackageCode,
        n.CreatedDate, n.CreateDTime, n.CreateBy, n.AccNo, n.AccHolder, n.BankName,
        n.BizType, n.BizFieldCode, n.BizSizeCode, n.DealerType, n.RegisterStatus, n.TCTStatus,
        n.FlagActive, n.Remark, n.LogLUDTimeUTC, n.LogLUBy,
        n.mgt_GovTaxID, n.mgt_GovTaxName, n.DepartmentCode, n.DepartmentName,
        n.mp_ProvinceCode, n.mp_ProvinceName, n.md_DistrictCode, n.md_DistrictName,
        n.QtyLicense, n.LogoFilePath, n.LogoFilePathName, n.OrgIDSln, n.TplNWType,
        n.ELTSMSTId, n.GLN, n.ma_AreaName, n.SolutionCode, n.LogoFilePathFull,
        n.UserName, n.CTSPath,
        n.msio_OrderId, n.ipmio_Status, n.FunctionActionType
    };

    [HttpGet("mst-nnt")]
    public async Task<IActionResult> MstNNTs([FromQuery] string? mst, [FromQuery] string? q, [FromQuery] string? flagActive)
    {
        var query = db.MstNNTs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
            query = query.Where(x => x.MST == mst.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.MST, pat)
                                  || EF.Functions.Like(x.NNTFullName, pat)
                                  || (x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, pat)));
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
            query = query.Where(x => x.FlagActive != null && x.FlagActive == flagActive.Trim());
        var list = await query.OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(list.Select(ProjectMstNNT));
    }

    [HttpGet("mst-nnt/{id:int}")]
    public async Task<IActionResult> GetMstNNT(int id)
    {
        var n = await db.MstNNTs.FirstOrDefaultAsync(x => x.Id == id);
        return n == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_NNT_NotFound", error = "Không tìm thấy đơn vị / người nộp thuế." })
            : Ok(ProjectMstNNT(n));
    }

    [HttpGet("mst-nnt/by-mst/{mst}")]
    public async Task<IActionResult> GetMstNNTByMst(string mst)
    {
        var n = await db.MstNNTs.FirstOrDefaultAsync(x => x.MST == mst.Trim());
        return n == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_NNT_NotFound", error = "Không tìm thấy đơn vị theo MST." })
            : Ok(ProjectMstNNT(n));
    }

    [HttpPost("mst-nnt")]
    public async Task<IActionResult> CreateMstNNT([FromBody] MstNNT r)
    {
        var res = await biz.CreateMstNNTAsync(r, "api");
        return FromBiz(res, n => new { id = n.Id, item = ProjectMstNNT(n) });
    }

    [HttpPut("mst-nnt/{id:int}")]
    public async Task<IActionResult> UpdateMstNNT(int id, [FromBody] MstNNTPatch r)
    {
        var res = await biz.UpdateMstNNTAsync(id, r, "api");
        return FromBiz(res, ProjectMstNNT);
    }

    [HttpDelete("mst-nnt/{id:int}")]
    public async Task<IActionResult> DeleteMstNNT(int id)
    {
        var res = await biz.DeleteMstNNTAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (4/6): Ord_OrderTemp/LoadPromotion — Prm_Promotion (37 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectPromotion(PrmPromotion p) => new
    {
        p.Id,
        p.PRMCodeSys, p.NetworkID, p.OrgID, p.CustomerCodeSys, p.PRMCode,
        p.PRMMainType, p.PRMPrdType, p.PRMName, p.BudgetVal, p.EffDTimeStart, p.EffDTimeEnd,
        p.FlagParallel, p.FlagMulti, p.FlagAllOrg, p.FlagAllUserCode, p.FlagAllCustomerGrp,
        p.FlagAllMonth, p.FlagAllDay, p.FlagAllDayOfWeek, p.FlagAllTime, p.FlagAllBirthDay, p.BirthDayEffType,
        p.CreateDTimeUTC, p.CreateBy, p.LUDTimeUTC, p.LUBy, p.InActiveDTimeUTC, p.InActiveBy,
        p.PRMStatus, p.FlagShow, p.Remark, p.LogLUDTimeUTC, p.LogLUBy,
        p.mprmmt_PRMMainType, p.mprmmt_PRMMainTypeName, p.mprmpt_PRMPrmType, p.mprmpt_PRMPrmTypeName
    };

    [HttpGet("promotions")]
    public async Task<IActionResult> Promotions([FromQuery] string? q, [FromQuery] string? prmMainType, [FromQuery] string? prmStatus)
    {
        var query = db.Promotions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PRMCode, pat)
                                  || EF.Functions.Like(x.PRMCodeSys, pat)
                                  || EF.Functions.Like(x.PRMName, pat));
        }
        if (!string.IsNullOrWhiteSpace(prmMainType))
            query = query.Where(x => x.PRMMainType != null && x.PRMMainType == prmMainType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(prmStatus))
            query = query.Where(x => x.PRMStatus != null && x.PRMStatus == prmStatus.Trim().ToUpperInvariant());
        var list = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(list.Select(ProjectPromotion));
    }

    [HttpGet("promotions/{id:int}")]
    public async Task<IActionResult> GetPromotion(int id)
    {
        var p = await db.Promotions.FirstOrDefaultAsync(x => x.Id == id);
        return p == null
            ? NotFound(new { errorCode = "ErridInBrand.Prm_Promotion_NotFound", error = "Không tìm thấy chương trình khuyến mãi." })
            : Ok(ProjectPromotion(p));
    }

    [HttpPost("promotions")]
    public async Task<IActionResult> CreatePromotion([FromBody] PrmPromotion r)
    {
        var res = await biz.CreatePromotionAsync(r, "api");
        return FromBiz(res, p => new { id = p.Id, item = ProjectPromotion(p) });
    }

    [HttpPut("promotions/{id:int}")]
    public async Task<IActionResult> UpdatePromotion(int id, [FromBody] PromotionPatch r)
    {
        var res = await biz.UpdatePromotionAsync(id, r, "api");
        return FromBiz(res, ProjectPromotion);
    }

    [HttpDelete("promotions/{id:int}")]
    public async Task<IActionResult> DeletePromotion(int id)
    {
        var res = await biz.DeletePromotionAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    [HttpGet("order-temp/load-promotion")]
    public async Task<IActionResult> LoadOrderPromotions(
        [FromQuery] string? q, [FromQuery] string? prmMainType, [FromQuery] string? prmStatus, [FromQuery] int orderQty = 1)
    {
        var bundles = await biz.LoadOrderPromotionsAsync(q, prmMainType, prmStatus, orderQty);
        return Ok(bundles.Select(b => new
        {
            promotion = ProjectPromotion(b.Promotion),
            summaryLabel = b.SummaryLabel,
            lines = b.Lines.Select(l => new
            {
                l.Line.Id, l.Line.ProductCode, l.Line.ProductCodeUser, l.Line.ProductName,
                l.Line.RefType, l.Line.RefCode, l.Line.Qty, l.Line.ValPrice,
                l.Line.UPDc, l.Line.UPRateDc, l.Line.UPDcMax, l.Line.FlagOverwriteUPSell,
                l.NetUnitPrice, l.DiscountPerUnit, l.TotalDiscount
            })
        }));
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (6/6): Inv_InventoryVerifiedID (74 cột)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectVerifiedID(InvInventoryVerifiedID v) => new
    {
        v.Id,
        v.IDNo, v.PIN, v.NetworkID, v.OrgID, v.ProductCode,
        v.ProductionLotNo, v.ProductionDate, v.ShiftInCode, v.UserKCS,
        v.BoxNo, v.CanNo, v.CreateDTimeUTC, v.CreateBy, v.LUDTimeUTC, v.LUBy,
        v.MapIDDTimeUTC, v.MapIDBy, v.MapBoxDTimeUTC, v.MapBoxBy, v.MapCanDTimeUTC, v.MapCanBy,
        v.IF_InvInNo, v.InvInDTime, v.InvBy, v.IF_InvOutNo, v.InvOutDTime, v.InvOutBy,
        v.CustomerCode, v.CustomerCodeCurr, v.SecretNo, v.WarrantyDateStart, v.PackageDate, v.PrintDate,
        v.DealerNameUser, v.WarrantyNo, v.IVerifiedIDInOutNo, v.PhoneNoUser,
        v.FlagNG, v.FlagMap, v.FlagUI, v.FlagSales, v.FlagBox, v.FlagCan, v.FlagPIN,
        v.ProofImagePath, v.ProofImagePathName, v.OrgID_Inv, v.InvCode, v.InvName, v.FlagShow,
        v.LogLUDTimeUTC, v.LogLUBy,
        v.mg_AgentCode, v.mg_AgentName, v.mp_ProductCode, v.mp_ProductName, v.mp_ProductCodeUser,
        v.mg_MST, v.mg_NNTFullName, v.mc_CustomerCodeSys, v.mc_CustomerCode, v.mc_CustomerName,
        v.IDType, v.mma_AreaCode, v.mma_AreaName, v.IPAddress, v.MapLatitude, v.MapLongitude,
        v.StampCode, v.StampType, v.RefNoSys, v.CustomerName, v.AreaName,
        v.PlateNo, v.MoocNo, v.DriverName, v.DriverPhoneNo, v.QR_PIN
    };

    [HttpGet("inventory-verified-id")]
    public async Task<IActionResult> VerifiedIDs(
        [FromQuery] string? orgId, [FromQuery] string? productCode, [FromQuery] string? idNo, [FromQuery] string? canBoxNo,
        [FromQuery] string? mapiddtimeutcfrom, [FromQuery] string? mapiddtimeutcto)
    {
        var q = db.InventoryVerifiedIDs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgId))
            q = q.Where(x => x.OrgID != null && x.OrgID == orgId.Trim());
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pk = productCode.Trim();
            q = q.Where(x => (x.ProductCode != null && x.ProductCode == pk)
                          || (x.mp_ProductCodeUser != null && x.mp_ProductCodeUser == pk));
        }
        if (!string.IsNullOrWhiteSpace(idNo))
            q = q.Where(x => EF.Functions.Like(x.IDNo, $"%{idNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(canBoxNo))
        {
            var cb = $"%{canBoxNo.Trim()}%";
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
        var list = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(list.Select(ProjectVerifiedID));
    }

    [HttpGet("inventory-verified-id/{id:int}")]
    public async Task<IActionResult> GetVerifiedID(int id)
    {
        var v = await db.InventoryVerifiedIDs.FirstOrDefaultAsync(x => x.Id == id);
        return v == null
            ? NotFound(new { errorCode = "ErridInBrand.Inv_InventoryVerifiedID_NotFound", error = "Không tìm thấy mã xác thực kho." })
            : Ok(ProjectVerifiedID(v));
    }

    [HttpPost("inventory-verified-id")]
    public async Task<IActionResult> CreateVerifiedID([FromBody] InvInventoryVerifiedID r)
    {
        var res = await biz.CreateVerifiedIDAsync(r, "api");
        return FromBiz(res, v => new { id = v.Id, item = ProjectVerifiedID(v) });
    }

    [HttpPut("inventory-verified-id/{id:int}")]
    public async Task<IActionResult> UpdateVerifiedID(int id, [FromBody] InventoryVerifiedIDPatch r)
    {
        var res = await biz.UpdateVerifiedIDAsync(id, r, "api");
        return FromBiz(res, ProjectVerifiedID);
    }

    [HttpPost("inventory-verified-id/{id:int}/activate-warranty")]
    public async Task<IActionResult> ActivateWarrantyVerifiedID(int id, [FromBody] ActivateWarrantyReq r)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var res = await biz.ActivateWarrantyVerifiedIDAsync(id, r.PhoneNoUser, r.DealerNameUser, r.AreaName, ip, "api");
        return FromBiz(res, ProjectVerifiedID);
    }

    [HttpGet("inventory-verified-id/check-area")]
    public async Task<IActionResult> CheckAreaVerifiedID([FromQuery] string? idNo, [FromQuery] string? productCode)
        => Ok(await biz.CheckAreaByVerifiedIDAsync(idNo, productCode));

    [HttpDelete("inventory-verified-id/{id:int}")]
    public async Task<IActionResult> DeleteVerifiedID(int id)
    {
        var res = await biz.DeleteVerifiedIDAsync(id);
        return FromBiz(res, _ => new { ok = true, id });
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (2/6): InvF_InventoryInDtl (36 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectInDtl(InvFInventoryInDtl d) => new
    {
        d.Id,
        d.IF_InvInNo, d.InvCodeIn, d.InvCodeInActual, d.ProductCode, d.ProductCodeRoot, d.ProductCodeBase,
        d.UserProductCode, d.NetworkID, d.OrgID, d.Qty, d.UserQty, d.QtyReturn,
        d.UPIn, d.UPInDesc, d.ValInvIn, d.ValInDesc, d.ValInAfterDesc, d.Price, d.UserPrice,
        d.UnitCode, d.UserUnitCode, d.IF_InvInStatusDtl, d.LotNo, d.ProductionDate,
        d.ExpiredDate, d.SerialNo, d.Remark, d.LogLUDTime, d.LogLUDTimeUTC, d.LogLUBy,
        d.mp_ProductCode, d.mp_ProductName, d.mp_ProductCodeUser, d.mp_ProductCodeBase,
        d.mp_FlagLot, d.mp_FlagSerial, d.mp_ValConvert, d.mii_InvCode, d.mii_InvName
    };

    [HttpGet("inventory-in-dtl")]
    public async Task<IActionResult> InventoryInDtls(
        [FromQuery] string? ifInvInNo, [FromQuery] string? productCode,
        [FromQuery] string? invCodeInActual, [FromQuery] string? status)
    {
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

        var rows = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInDtl));
    }

    [HttpGet("inventory-in-dtl/{id:int}")]
    public async Task<IActionResult> GetInventoryInDtl(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "InvF_InventoryInDtl_NotFound", error = "Không tìm thấy dòng chi tiết phiếu nhập kho." })
            : Ok(ProjectInDtl(item));
    }

    [HttpPost("inventory-in-dtl")]
    public async Task<IActionResult> CreateInventoryInDtl([FromBody] InvFInventoryInDtl input)
        => FromBiz(await biz.CreateInDtlAsync(input, "api"), ProjectInDtl);

    [HttpPut("inventory-in-dtl/{id:int}")]
    public async Task<IActionResult> UpdateInventoryInDtl(int id, [FromBody] InvInDtlPatch patch)
        => FromBiz(await biz.UpdateInDtlAsync(id, patch, "api"), ProjectInDtl);

    [HttpPost("inventory-in-dtl/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryInDtl(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return NotFound(new { errorCode = "InvF_InventoryInDtl_NotFound", error = "Không tìm thấy dòng chi tiết phiếu nhập kho." });
        return FromBiz(await biz.ApproveVoucherInAsync(item.IF_InvInNo, "api"), rows => rows.Select(ProjectInDtl));
    }

    [HttpPost("inventory-in-dtl/voucher/{ifInvInNo}/approve")]
    public async Task<IActionResult> ApproveVoucherIn(string ifInvInNo)
        => FromBiz(await biz.ApproveVoucherInAsync(ifInvInNo, "api"), rows => rows.Select(ProjectInDtl));

    [HttpPost("inventory-in-dtl/{id:int}/cancel")]
    public async Task<IActionResult> CancelInventoryInDtl(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return NotFound(new { errorCode = "InvF_InventoryInDtl_NotFound", error = "Không tìm thấy dòng chi tiết phiếu nhập kho." });
        return FromBiz(await biz.CancelVoucherInAsync(item.IF_InvInNo, "api"), rows => rows.Select(ProjectInDtl));
    }

    [HttpDelete("inventory-in-dtl/{id:int}")]
    public async Task<IActionResult> DeleteInventoryInDtl(int id)
        => FromBiz(await biz.DeleteInDtlAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (3/6): Inv_InventoryBox (13 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectInventoryBox(InvInventoryBox b) => new
    {
        b.Id, b.BoxNo, b.NetworkID, b.OrgID, b.GenTimesBoxNo, b.SecretNo,
        b.QR_BoxNo, b.FlagMap, b.FlagUsed, b.Qty, b.Remark,
        b.CreateDTimeUTC, b.LogLUDTimeUTC, b.LogLUBy
    };

    [HttpGet("inventory-box")]
    public async Task<IActionResult> InventoryBoxes(
        [FromQuery] string? orgId, [FromQuery] string? qrBoxNo,
        [FromQuery] string? flagUsed, [FromQuery] string? flagMap,
        [FromQuery] string? fromDate, [FromQuery] string? toDate,
        [FromQuery] int qty = 100)
    {
        var q = db.InventoryBoxes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orgId))
            q = q.Where(x => x.OrgID == orgId.Trim());
        if (!string.IsNullOrWhiteSpace(qrBoxNo))
        {
            var code = qrBoxNo.Trim();
            q = q.Where(x => x.QR_BoxNo == code || x.BoxNo == code);
        }
        if (!string.IsNullOrWhiteSpace(flagUsed))
            q = q.Where(x => x.FlagUsed == flagUsed.Trim());
        if (!string.IsNullOrWhiteSpace(flagMap))
            q = q.Where(x => x.FlagMap == flagMap.Trim());
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var f = fromDate.Trim() + " 00:00:00";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var t = toDate.Trim() + " 23:59:59";
            q = q.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, t) <= 0);
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(qty > 0 ? qty : 100).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInventoryBox));
    }

    [HttpGet("inventory-box/{id:int}")]
    public async Task<IActionResult> GetInventoryBox(int id)
    {
        var b = await db.InventoryBoxes.FirstOrDefaultAsync(x => x.Id == id);
        return b == null
            ? NotFound(new { errorCode = "Inv_InventoryBox_NotFound", error = "Không tìm thấy mã hộp." })
            : Ok(ProjectInventoryBox(b));
    }

    [HttpPost("inventory-box")]
    public async Task<IActionResult> GenerateInventoryBoxes([FromBody] GenerateBoxReq r)
        => FromBiz(await biz.GenerateInventoryBoxesAsync(r.OrgID, r.NetworkID, r.Qty, r.Remark, "api"),
            list => list.Select(ProjectInventoryBox));

    [HttpPut("inventory-box/{id:int}")]
    public async Task<IActionResult> UpdateInventoryBox(int id, [FromBody] InventoryBoxPatch patch)
        => FromBiz(await biz.UpdateInventoryBoxAsync(id, patch, "api"), ProjectInventoryBox);

    [HttpDelete("inventory-box/{id:int}")]
    public async Task<IActionResult> DeleteInventoryBox(int id)
        => FromBiz(await biz.DeleteInventoryBoxAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (4/6, 5/6, 6/6): Register (Create, CreateNetwork, CreateNetworkNoCreateOrg)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectNetwork(MstNetwork n) => new
    {
        n.Id, n.NetworkID, n.NetworkName, n.GroupNetworkID, n.CoreAddr, n.PingAddr, n.XSysAddr,
        n.WSUrlAddr, n.WSUrlAddrNew, n.DBUrlAddr, n.FlagActive, n.LogLUDTimeUTC, n.LogLUBy,
        n.MST, n.OrgIDSln, n.MinVersion, n.SolutionCode, n.FunctionActionType
    };

    private static object ProjectSysUser(SysUser u) => new
    {
        u.Id, u.UserCode, u.NetworkID, u.UserName, u.Avatar,
        u.CustomerCodeSys, u.CustomerCode, u.CustomerName,
        u.PhoneNo, u.EMail, u.MST, u.OrganCode,
        u.DepartmentCode, u.Position, u.UUID, u.FlagDLAdmin, u.FlagSysAdmin,
        u.FlagNNTAdmin, u.OrgID, u.FlagActive, u.LogLUDTimeUTC, u.LogLUBy,
        u.ACId, u.ACEmail, u.ACLanguage, u.ACName, u.ACPhone, u.ACTimeZone, u.ACAvatar,
        u.mo_OrganCode, u.mo_OrganName, u.mdept_DepartmentCode, u.mdept_DepartmentName, u.mnnt_DealerType
    };

    private static object ProjectOrder(InosLicOrder o) => new
    {
        o.Id, o.OrderNo, o.PaymentCode, o.OrgIdRef, o.NetworkID, o.MST, o.PackageId, o.PackageName,
        o.PackagePrice, o.Qty, o.DLCode, o.DiscountCode, o.TotalAmount, o.DiscountAmount, o.TotalCost,
        o.PaymentMethod, o.PaymentStatus, o.PaymentStatusDesc, o.Status, o.AgreeTerms, o.Remark,
        o.CreateUserId, o.CreateDTime, o.CreateDTimeUTC, o.ApproveDTime, o.ApproveDTimeUTC
    };

    [HttpGet("register/discount-check")]
    public IActionResult CheckRegisterDiscount([FromQuery] string? discountCode, [FromQuery] decimal totalAmount = 6000000)
        => Ok(biz.EvaluateRegisterDiscount(discountCode, totalAmount));

    [HttpGet("register/networks")]
    public async Task<IActionResult> RegisterNetworks([FromQuery] string? networkId, [FromQuery] string? mst)
    {
        var q = db.MstNetworks.AsQueryable();
        if (!string.IsNullOrWhiteSpace(networkId)) q = q.Where(n => n.NetworkID == networkId.Trim());
        if (!string.IsNullOrWhiteSpace(mst)) q = q.Where(n => n.MST == mst.Trim());
        return Ok((await q.OrderByDescending(n => n.Id).ToListAsync()).Select(ProjectNetwork));
    }

    [HttpGet("register/users")]
    public async Task<IActionResult> RegisterUsers([FromQuery] string? userCode)
    {
        var q = db.SysUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(userCode)) q = q.Where(u => u.UserCode == userCode.Trim());
        return Ok((await q.OrderByDescending(u => u.Id).ToListAsync()).Select(ProjectSysUser));
    }

    [HttpGet("register/orders")]
    public async Task<IActionResult> RegisterOrders([FromQuery] string? orderNo, [FromQuery] string? mst)
    {
        var q = db.InosLicOrders.AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderNo)) q = q.Where(o => o.OrderNo == orderNo.Trim());
        if (!string.IsNullOrWhiteSpace(mst)) q = q.Where(o => o.MST == mst.Trim());
        return Ok((await q.OrderByDescending(o => o.Id).ToListAsync()).Select(ProjectOrder));
    }

    [HttpGet("register/orders/{id:int}")]
    public async Task<IActionResult> GetRegisterOrder(int id)
    {
        var o = await db.InosLicOrders.FirstOrDefaultAsync(x => x.Id == id);
        return o == null
            ? NotFound(new { errorCode = "Register_OrderNotFound", error = "Không tìm thấy đơn hàng đăng ký." })
            : Ok(ProjectOrder(o));
    }

    [HttpPost("register/create")]
    public async Task<IActionResult> ApiRegisterCreate([FromBody] RegisterCreateRequest req)
        => FromBiz(await biz.RegisterCreateAsync(req, "api"), r => new
        {
            nnt = ProjectMstNNT(r.Nnt),
            network = r.Network == null ? null : ProjectNetwork(r.Network),
            user = r.User == null ? null : ProjectSysUser(r.User),
            order = ProjectOrder(r.Order)
        });

    [HttpPost("register/create-network")]
    public async Task<IActionResult> ApiRegisterCreateNetwork([FromBody] RegisterCreateNetworkRequest req)
        => FromBiz(await biz.RegisterCreateNetworkAsync(req, "api"), r => new
        {
            nnt = ProjectMstNNT(r.Nnt),
            network = r.Network == null ? null : ProjectNetwork(r.Network),
            user = r.User == null ? null : ProjectSysUser(r.User),
            order = ProjectOrder(r.Order)
        });

    [HttpPost("register/create-network-no-create-org")]
    public async Task<IActionResult> ApiRegisterCreateNetworkNoOrg([FromBody] RegisterCreateNetworkNoOrgRequest req)
        => FromBiz(await biz.RegisterCreateNetworkNoCreateOrgAsync(req, "api"), r => new
        {
            nnt = ProjectMstNNT(r.Nnt),
            network = r.Network == null ? null : ProjectNetwork(r.Network),
            user = r.User == null ? null : ProjectSysUser(r.User),
            order = ProjectOrder(r.Order)
        });

    [HttpPost("register/orders/{id:int}/pay")]
    public async Task<IActionResult> PayRegisterOrder(int id, [FromBody] PayOrderReq req)
        => FromBiz(await biz.PayRegisterOrderAsync(id, req.PaymentMethod ?? "VNPAY", "api"), ProjectOrder);

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (2/6): Mst_Inventory (23 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectInventory(MstInventory x) => new
    {
        x.Id,
        x.OrgID, x.InvCode, x.NetworkID, x.InvCodeParent, x.InvBUCode, x.InvBUPattern,
        x.InvLevel, x.InvLevelType, x.InvType, x.InvName, x.InvAddress,
        x.InvContactName, x.InvContactPhone, x.InvContactEmail,
        x.FlagIn_Out, x.FlagActive, x.Remark, x.LogLUDTimeUTC, x.LogLUBy,
        x.GLNCode, x.mgln_GLNName, x.mgln_GPSLat, x.mgln_GPSLong
    };

    [HttpGet("inventories")]
    public async Task<IActionResult> Inventories(
        [FromQuery] string? q,
        [FromQuery] string? invCode, [FromQuery] string? invName,
        [FromQuery] string? invType, [FromQuery] string? flagActive, [FromQuery] string? flagInOut)
    {
        var query = db.MstInventories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvCode, pat)
                                  || EF.Functions.Like(x.InvName, pat)
                                  || (x.InvAddress != null && EF.Functions.Like(x.InvAddress, pat))
                                  || (x.InvContactName != null && EF.Functions.Like(x.InvContactName, pat))
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var code = invCode.Trim();
            query = query.Where(x => x.InvCode == code);
        }
        if (!string.IsNullOrWhiteSpace(invName))
            query = query.Where(x => EF.Functions.Like(x.InvName, $"%{invName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(invType))
        {
            var t = invType.Trim();
            query = query.Where(x => x.InvType == t);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            query = query.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(flagInOut))
        {
            var fio = flagInOut.Trim();
            query = query.Where(x => x.FlagIn_Out == fio);
        }
        var rows = await query.OrderBy(x => x.InvBUCode).ThenBy(x => x.InvCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInventory));
    }

    [HttpGet("inventories/{id:int}")]
    public async Task<IActionResult> GetInventory(int id)
    {
        var item = await db.MstInventories.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", error = "Không tìm thấy kho." })
            : Ok(ProjectInventory(item));
    }

    [HttpPost("inventories")]
    public async Task<IActionResult> CreateInventory([FromBody] MstInventory input)
        => FromBiz(await biz.CreateInventoryAsync(input, "api"), x => new { id = x.Id, item = ProjectInventory(x) });

    [HttpPut("inventories/{id:int}")]
    public async Task<IActionResult> UpdateInventory(int id, [FromBody] MstInventoryPatch patch)
        => FromBiz(await biz.UpdateInventoryAsync(id, patch, "api"), ProjectInventory);

    [HttpDelete("inventories/{id:int}")]
    public async Task<IActionResult> DeleteInventory(int id)
        => FromBiz(await biz.DeleteInventoryAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (3/6): Mst_KDE (16 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectKde(MstKde x) => new
    {
        x.Id,
        x.KDECode, x.NetworkID, x.KDEDesc, x.DataType, x.RefNoList, x.TplNWType,
        x.FlagList, x.FlagQuery, x.FlagActive, x.LogLUDTime, x.LogLUBy,
        x.ELTSKDEId, x.FunctionActionType, x.APIsLink, x.FlagOSOrgView, x.FlagKey
    };

    [HttpGet("kdes")]
    public async Task<IActionResult> Kdes(
        [FromQuery] string? kdeCode, [FromQuery] string? kdedesc,
        [FromQuery] string? dataType, [FromQuery] string? flagActive)
    {
        var q = db.MstKDEs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(kdeCode))
        {
            var c = kdeCode.Trim();
            q = q.Where(x => x.KDECode == c);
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
        var rows = await q.OrderBy(x => x.KDECode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectKde));
    }

    [HttpGet("kdes/{id:int}")]
    public async Task<IActionResult> GetKde(int id)
    {
        var item = await db.MstKDEs.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_KDE_CheckDB_MstKDENotFound", error = "Không tìm thấy KDE." })
            : Ok(ProjectKde(item));
    }

    [HttpPost("kdes")]
    public async Task<IActionResult> CreateKde([FromBody] MstKde input)
        => FromBiz(await biz.CreateKdeAsync(input, "api"), x => new { id = x.Id, item = ProjectKde(x) });

    [HttpPut("kdes/{id:int}")]
    public async Task<IActionResult> UpdateKde(int id, [FromBody] MstKdePatch patch)
        => FromBiz(await biz.UpdateKdeAsync(id, patch, "api"), ProjectKde);

    [HttpDelete("kdes/{id:int}")]
    public async Task<IActionResult> DeleteKde(int id)
        => FromBiz(await biz.DeleteKdeAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (4/6): Mst_CTE (12 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectCte(MstCte x) => new
    {
        x.Id,
        x.CTECode, x.NetworkID, x.CTEDesc, x.TplNWType, x.TplVECode, x.APIsLink,
        x.FlagActive, x.LogLUDTime, x.LogLUBy, x.ELTSCTEId, x.FunctionActionType, x.mtve_TplVEDetail
    };

    [HttpGet("ctes")]
    public async Task<IActionResult> Ctes(
        [FromQuery] string? cteCode, [FromQuery] string? ctedesc,
        [FromQuery] string? tplVECode, [FromQuery] string? flagActive)
    {
        var q = db.MstCTEs.AsQueryable();
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var c = cteCode.Trim();
            q = q.Where(x => x.CTECode == c);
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
        var rows = await q.OrderBy(x => x.CTECode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectCte));
    }

    [HttpGet("ctes/{id:int}")]
    public async Task<IActionResult> GetCte(int id)
    {
        var item = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", error = "Không tìm thấy CTE." })
            : Ok(ProjectCte(item));
    }

    [HttpPost("ctes")]
    public async Task<IActionResult> CreateCte([FromBody] MstCte input)
        => FromBiz(await biz.CreateCteAsync(input, "api"), x => new { id = x.Id, item = ProjectCte(x) });

    [HttpPut("ctes/{id:int}")]
    public async Task<IActionResult> UpdateCte(int id, [FromBody] MstCtePatch patch)
        => FromBiz(await biz.UpdateCteAsync(id, patch, "api"), ProjectCte);

    [HttpDelete("ctes/{id:int}")]
    public async Task<IActionResult> DeleteCte(int id)
        => FromBiz(await biz.DeleteCteAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (5/6): Mst_CustomerType (7 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════
    private static object ProjectCustomerType(MstCustomerType x) => new
    {
        x.Id,
        x.CustomerType, x.NetworkID, x.CustomerTypeName, x.CustomerTypeDesc,
        x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("customer-types")]
    public async Task<IActionResult> CustomerTypes(
        [FromQuery] string? customerType, [FromQuery] string? customerTypeName, [FromQuery] string? flagActive)
    {
        var q = db.MstCustomerTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var c = customerType.Trim();
            q = q.Where(x => x.CustomerType == c);
        }
        if (!string.IsNullOrWhiteSpace(customerTypeName))
            q = q.Where(x => EF.Functions.Like(x.CustomerTypeName, $"%{customerTypeName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        var rows = await q.OrderBy(x => x.CustomerType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectCustomerType));
    }

    [HttpGet("customer-types/{id:int}")]
    public async Task<IActionResult> GetCustomerType(int id)
    {
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.Id == id);
        return item == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_CustomerType_CheckDB_OrganNotFound", error = "Không tìm thấy loại khách hàng." })
            : Ok(ProjectCustomerType(item));
    }

    [HttpPost("customer-types")]
    public async Task<IActionResult> CreateCustomerType([FromBody] MstCustomerType input)
        => FromBiz(await biz.CreateCustomerTypeAsync(input, "api"), x => new { id = x.Id, item = ProjectCustomerType(x) });

    [HttpPut("customer-types/{id:int}")]
    public async Task<IActionResult> UpdateCustomerType(int id, [FromBody] MstCustomerTypePatch patch)
        => FromBiz(await biz.UpdateCustomerTypeAsync(id, patch, "api"), ProjectCustomerType);

    [HttpDelete("customer-types/{id:int}")]
    public async Task<IActionResult> DeleteCustomerType(int id)
        => FromBiz(await biz.DeleteCustomerTypeAsync(id), _ => new { ok = true, id });

    // ═════════════════════════════════════════════════════════════════════════
    // Existing Batches / Stamps / Rewards / Verify
    // ═════════════════════════════════════════════════════════════════════════
    [HttpGet("batches")]
    public async Task<IActionResult> Batches()
    {
        var list = await svc.BatchesAsync();
        var voidCounts = await db.Stamps.AsNoTracking()
            .Where(s => s.Status == StampStatus.Void)
            .GroupBy(s => s.BatchId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);
        var actCounts = await db.Stamps.AsNoTracking()
            .Where(s => s.Status == StampStatus.Activated)
            .GroupBy(s => s.BatchId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);
        return Ok(list.Select(b => new
        {
            b.Id, b.Code, b.ProductId, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity, b.CreatedAt,
            activated = actCounts.GetValueOrDefault(b.Id, 0),
            voided = voidCounts.GetValueOrDefault(b.Id, 0)
        }));
    }

    [HttpGet("batches/{id:int}")]
    public async Task<IActionResult> Batch(int id)
    {
        var b = await svc.GetBatchAsync(id);
        if (b == null) return NotFound(new { error = "Không tìm thấy lô." });
        return Ok(new
        {
            b.Id, b.Code, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity,
            activated = b.Stamps.Count(s => s.Status == StampStatus.Activated),
            voided = b.Stamps.Count(s => s.Status == StampStatus.Void),
            stamps = b.Stamps.Take(200).Select(s => new { s.Id, s.QrId, s.Pin, status = (int)s.Status, statusText = Ui.Status(s.Status).text, s.ScanCount })
        });
    }

    [HttpPost("batches/{id:int}/revoke")]
    public async Task<IActionResult> RevokeBatch(int id)
    {
        var cnt = await svc.RevokeBatchAsync(id);
        if (cnt < 0) return NotFound(new { error = "Không tìm thấy lô tem." });
        return Ok(new { ok = true, id, revokedCount = cnt });
    }

    [HttpGet("stamps/qr-svg")]
    public IActionResult StampQrSvg([FromQuery] string code, [FromQuery] int px = 4)
    {
        if (string.IsNullOrWhiteSpace(code)) return BadRequest(new { error = "Thiếu mã QR." });
        var trimmed = code.Trim();
        var url = trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
               || trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"{Request.Scheme}://{Request.Host}/#/public-verify?code={Uri.EscapeDataString(trimmed)}";
        return Content(QrService.Svg(url, Math.Clamp(px, 2, 10)), "image/svg+xml; charset=utf-8");
    }

    [HttpPost("batches")]
    public async Task<IActionResult> Generate([FromBody] BatchReq r)
    {
        if (r.ProductId <= 0) return BadRequest(new { error = "Cần chọn sản phẩm." });
        // The native ProductId FK alone does not enforce ownership of the generated batch.
        var orgId = tenant.OrgId;
        if (orgId == Guid.Empty || !await db.Products.AsNoTracking().AnyAsync(p =>
            p.Id == r.ProductId && p.OrgId == orgId && db.Orgs.Any(o => o.Id == orgId)))
            return BadRequest(new { error = "Không thể xác nhận sản phẩm thuộc tổ chức hiện tại." });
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

    [AllowAnonymous]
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
public class ActivateWarrantyReq { public string? PhoneNoUser { get; set; } public string? DealerNameUser { get; set; } public string? AreaName { get; set; } }
public class BatchIdsReq { public int[]? Ids { get; set; } }
public class GenerateBoxReq { public string? OrgID { get; set; } public string? NetworkID { get; set; } public int Qty { get; set; } = 10; public string? Remark { get; set; } }
public class PayOrderReq { public string? PaymentMethod { get; set; } }
