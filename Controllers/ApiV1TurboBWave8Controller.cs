using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 8.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w8")]
[Produces("application/json")]
public class ApiV1TurboBWave8Controller(ITurboBWave8Service w8) : ControllerBase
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

    private static object ProjectBalanceSerial(InvInventoryBalanceSerial s) => new
    {
        s.Id, s.OrgID, s.InvCode, s.ProductCode, s.SerialNo, s.NetworkID, s.ProductLotNo,
        s.RefNo_Type, s.RefNo_PK, s.BlockStatus, s.FlagNG, s.LogLUDTimeUTC, s.LogLUBy
    };

    private static object ProjectWorkShop(MstWorkShop w) => new
    {
        w.Id, w.WorkShopCode, w.OrgID, w.WorkShopName, w.NetworkID,
        w.FlagActive, w.FlagInventory, w.LogLUDTimeUTC, w.LogLUBy
    };

    private static object ProjectStampBalance(DvpInvStampGeneralBalance b) => new
    {
        b.Id, b.NetworkID, b.OrgID, b.ProductCode, b.InvCode, b.InvLocalCode, b.LotNo,
        b.CreateDTime, b.CreateBy, b.LUDTime, b.LUBy, b.LogLUDTime, b.LogLUBy, b.QtyID,
        b.mp_ProductCode, b.mp_ProductName, b.mp_ProductCodeBase, b.mp_ProductCodeUser,
        b.mp_UnitCode, b.mp_ValConvert, b.mii_InvCode, b.mii_InvName, b.mp_FlagSerial
    };

    private static object ProjectPromoTier(PrmPromotionPrm t) => new
    {
        t.Id, t.PRMCodeSys, t.Idx, t.NetworkID, t.Qty, t.UPDc, t.UPRateDc, t.UPDcMax,
        t.ValOrdDc, t.ValOrdRateDc, t.ValOrdDcMax, t.CurrencyCode, t.ExchangeRate,
        t.FlagOverwriteUPSell, t.FlagActive, t.LogLUDTimeUTC, t.LogLUBy, t.FlagMulti, t.SetCountOrd, t.MapIdx
    };

    private static object ProjectTempGroup(InvoiceTempGroup g) => new
    {
        g.Id, g.InvoiceTGroupCode, g.MST, g.VATType, g.InvoiceTGroupName,
        g.InvoiceTGroupBody, g.FilePathThumbnail, g.Spec_Prd_Type, g.FlagActive,
        g.TTType, g.LogLUDTimeUTC, g.LogLUBy
    };

    private static object ProjectInvoiceType(MstInvoiceType t) => new
    {
        t.Id, t.InvoiceType, t.NetworkID, t.InvoiceTypeName, t.Remark,
        t.FlagActive, t.LogLUDTimeUTC, t.LogLUBy, t.TTType
    };

    private static object ProjectVATRate(MstVATRate v) => new
    {
        v.Id, v.VATRateCode, v.NetworkID, v.VATRate, v.VATDesc,
        v.Remark, v.FlagActive, v.LogLUDTimeUTC, v.LogLUBy
    };

    private static object ProjectProvince(MstProvince p) => new
    {
        p.Id, p.ProvinceCode, p.ProvinceName, p.FlagActive, p.LogLUDTimeUTC, p.LogLUBy
    };

    private static object ProjectDistrict(MstDistrict d) => new
    {
        d.Id, d.DistrictCode, d.ProvinceCode, d.DistrictName, d.FlagActive, d.LogLUDTimeUTC, d.LogLUBy
    };

    // ── 1. ModalCommon/Serial ────────────────────────────────────────────────
    [HttpGet("balance-serials")]
    public async Task<IActionResult> SearchBalanceSerials(
        [FromQuery] string? productCode, [FromQuery] string? invCode, [FromQuery] string? serialNo,
        [FromQuery] string? blockStatus, [FromQuery] string? flagNG,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchBalanceSerialsAsync(productCode, invCode, serialNo, blockStatus, flagNG, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectBalanceSerial) });
    }

    [HttpPost("balance-serials")]
    public async Task<IActionResult> CreateBalanceSerial([FromBody] InvInventoryBalanceSerial item)
        => FromBiz(await w8.CreateBalanceSerialAsync(item, "api"), ProjectBalanceSerial);

    [HttpPut("balance-serials/{id:int}")]
    public async Task<IActionResult> UpdateBalanceSerial(int id, [FromBody] BalanceSerialPatch patch)
        => FromBiz(await w8.UpdateBalanceSerialAsync(id, patch, "api"), ProjectBalanceSerial);

    [HttpDelete("balance-serials/{id:int}")]
    public async Task<IActionResult> DeleteBalanceSerial(int id)
        => FromBiz(await w8.DeleteBalanceSerialAsync(id), deleted => new { deleted, id });

    // ── 2. Reports/Rpt_ProductionAndBroken ───────────────────────────────────
    [HttpGet("reports/production-broken")]
    public async Task<IActionResult> GetProductionAndBroken(
        [FromQuery] string? rptType, [FromQuery] string? workShopCode,
        [FromQuery] string? createDTimeFrom, [FromQuery] string? createDTimeTo)
    {
        var vm = await w8.GetProductionAndBrokenAsync(rptType, workShopCode, createDTimeFrom, createDTimeTo);
        return Ok(new
        {
            vm.RptType, vm.WorkShopCode, vm.CreateDTimeFrom, vm.CreateDTimeTo,
            vm.SumOfToTalQtyProduction, vm.SumOfToTalQtyBrokenPrd,
            vm.SumOfToTalQtyBrokenNK, vm.SumOfToTalQtyBrokenInv,
            workShops = vm.WorkShops.Select(ProjectWorkShop),
            rows = vm.Rows.Select(r => new
            {
                r.Id, r.RptType, r.WorkShopCode, r.ReportDate, r.ShiftCode,
                r.ToTalQtyProduction, r.ToTalQtyBrokenPrd, r.ToTalQtyBrokenNK, r.ToTalQtyBrokenInv
            })
        });
    }

    [HttpPost("workshops")]
    public async Task<IActionResult> CreateWorkShop([FromBody] MstWorkShop ws)
        => FromBiz(await w8.CreateWorkShopAsync(ws, "api"), ProjectWorkShop);

    [HttpPut("workshops/{workShopCode}")]
    public async Task<IActionResult> UpdateWorkShop(string workShopCode, [FromBody] WorkShopPatch patch)
        => FromBiz(await w8.UpdateWorkShopAsync(workShopCode, patch, "api"), ProjectWorkShop);

    // ── 3. Reports/Rpt_Inv_InventoryBalance ──────────────────────────────────
    [HttpGet("reports/stamp-balance")]
    public async Task<IActionResult> GetStampGeneralBalance(
        [FromQuery] string? invCode, [FromQuery] string? productCode, [FromQuery] string? lotNo, [FromQuery] string? reportDateUTC)
    {
        var vm = await w8.GetStampGeneralBalanceAsync(invCode, productCode, lotNo, reportDateUTC);
        return Ok(new
        {
            vm.InvCode, vm.ProductCode, vm.LotNo, vm.ReportDateUTC, vm.TotalQtyID,
            rows = vm.Rows.Select(ProjectStampBalance)
        });
    }

    [HttpPost("reports/stamp-balance")]
    public async Task<IActionResult> CreateStampGeneralBalance([FromBody] DvpInvStampGeneralBalance item)
        => FromBiz(await w8.CreateStampGeneralBalanceAsync(item, "api"), ProjectStampBalance);

    // ── 4. Ord_OrderTemp/LoadProductOfPromotion ──────────────────────────────
    [HttpGet("promotions/products")]
    public async Task<IActionResult> GetPromotionProducts(
        [FromQuery] string? prmCodeSys, [FromQuery] decimal qty = 10, [FromQuery] decimal unitPrice = 280000)
    {
        var vm = await w8.GetPromotionProductsAsync(prmCodeSys, qty, unitPrice);
        return Ok(new
        {
            vm.PRMCodeSys, vm.Qty, vm.UnitPrice,
            vm.MatchedUnitDiscount, vm.MatchedOrderDiscount, vm.EstimatedFinalTotal,
            tiers = vm.Tiers.Select(ProjectPromoTier),
            specs = vm.Specs.Select(s => new
            {
                s.Id, s.PRMCodeSys, s.Idx, s.OrgID, s.RefCode, s.RefType, s.FlagActive,
                s.U_RefCode, s.U_RefName, s.U_UnitCode, s.U_VATRateCode, s.U_VATRate, s.MapIdx
            })
        });
    }

    [HttpPost("promotions/tiers")]
    public async Task<IActionResult> SavePromotionTier([FromBody] PromotionTierSaveRequest req)
        => FromBiz(await w8.SavePromotionTierAndSpecAsync(req, "api"), ProjectPromoTier);

    // ── 5. Mst_Product/SearchProduct ─────────────────────────────────────────
    [HttpGet("products/search")]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string? prdId, [FromQuery] string? productGrpCode,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchProductsByIdOrKeywordAsync(prdId, productGrpCode, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(p => new
            {
                p.Id, p.Code, p.ProductCode, p.ProductCodeUser, p.Name,
                p.ProductType, p.ProductGrpCode, p.BrandCode, p.UnitCode,
                p.FlagBuy, p.FlagSell, p.UPBuy, p.UPSell, p.FlagActive
            })
        });
    }

    // ── 6. Account/Login ─────────────────────────────────────────────────────
    [AllowAnonymous]
    [HttpPost("account/login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestW8 req)
    {
        req.IpAddress ??= HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        if (LoginThrottle.IsLocked(HttpContext, req.UserCodeLogin)) return StatusCode(429, LoginThrottle.LockedBody);
        var res = await w8.LoginAsync(req);
        if (res.Ok) LoginThrottle.Success(HttpContext, req.UserCodeLogin); else LoginThrottle.Fail(HttpContext, req.UserCodeLogin);
        if (res.Ok && res.Data is not null)
        {
            var cookieSvc = HttpContext?.RequestServices.GetService<IStampCookieAuthService>();
            if (cookieSvc is not null)
            {
                var cookieVal = await cookieSvc.IssueCookieValueAsync(
                    res.Data.UserCode, res.Data.UserName, res.Data.NetworkID, HttpContext!.RequestAborted);
                Response.Cookies.Append(StampCookieAuthService.CookieName, cookieVal, new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
            }
        }
        return FromBiz(res, r => new
        {
            r.UserCode, r.UserName, r.MST, r.NetworkID, r.RememberMe, r.RedirectUrl, r.LoginDTimeUTC
        });
    }

    [HttpGet("account/login-logs")]
    public async Task<IActionResult> GetLoginLogs([FromQuery] string? userCode, [FromQuery] int take = 20)
    {
        var logs = await w8.GetRecentLoginLogsAsync(userCode, take);
        return Ok(new
        {
            total = logs.Count,
            items = logs.Select(l => new
            {
                l.Id, l.UserCode, l.MST, l.NetworkID, l.IpAddress,
                l.RememberMe, l.LoginStatus, l.RedirectUrl, l.LoginDTimeUTC
            })
        });
    }

    // ── 7. Invoice_TempInvoice/InvoiceTemGroup_Selected ──────────────────────
    [HttpGet("temp-groups")]
    public async Task<IActionResult> SearchTempGroups(
        [FromQuery] string? ttType, [FromQuery] string? vatType, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchTempGroupsAsync(ttType, vatType, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectTempGroup) });
    }

    [HttpPost("temp-groups")]
    public async Task<IActionResult> CreateTempGroup([FromBody] InvoiceTempGroup item)
        => FromBiz(await w8.CreateOrSelectTempGroupAsync(item, "api"), ProjectTempGroup);

    [HttpPut("temp-groups/{code}")]
    public async Task<IActionResult> UpdateTempGroup(string code, [FromBody] TempGroupPatch patch)
        => FromBiz(await w8.UpdateTempGroupAsync(code, patch, "api"), ProjectTempGroup);

    // ── 8. Invoice_TempInvoice/LoadInvoiceType ───────────────────────────────
    [HttpGet("invoice-types")]
    public async Task<IActionResult> SearchInvoiceTypes(
        [FromQuery] string? ttType, [FromQuery] string? flagActive, [FromQuery] string? keyword,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchInvoiceTypesAsync(ttType, flagActive, keyword, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectInvoiceType) });
    }

    [HttpPost("invoice-types")]
    public async Task<IActionResult> CreateInvoiceType([FromBody] MstInvoiceType item)
        => FromBiz(await w8.CreateInvoiceTypeAsync(item, "api"), ProjectInvoiceType);

    [HttpPut("invoice-types/{invoiceType}")]
    public async Task<IActionResult> UpdateInvoiceType(string invoiceType, [FromBody] InvoiceTypePatch patch)
        => FromBiz(await w8.UpdateInvoiceTypeAsync(invoiceType, patch, "api"), ProjectInvoiceType);

    [HttpDelete("invoice-types/{invoiceType}")]
    public async Task<IActionResult> DeleteInvoiceType(string invoiceType)
        => FromBiz(await w8.DeleteInvoiceTypeAsync(invoiceType), deleted => new { deleted, invoiceType });

    // ── 9. Invoice_Invoice/LoadTableHangHoa & Mst_VATRate ────────────────────
    [HttpGet("invoice/table-hang-hoa")]
    public async Task<IActionResult> GetTableHangHoa(
        [FromQuery] string? tgroupCode, [FromQuery] string? type, [FromQuery] string? tInvoiceCode, [FromQuery] string? invoiceCode)
    {
        var vm = await w8.GetTableHangHoaAsync(tgroupCode, type, tInvoiceCode, invoiceCode);
        return Ok(new
        {
            vm.TGroupCode, vm.Type, vm.TInvoiceCode, vm.VATType,
            vm.ValGoodsNotTaxable, vm.ValGoodsNotChargeTax, vm.ValGoodsVAT5, vm.ValGoodsVAT10,
            vm.ValVAT5, vm.ValVAT10,
            vatRates = vm.VATRates.Select(ProjectVATRate),
            lines = vm.Lines.Select(l => new
            {
                l.Id, l.InvoiceCode, l.SpecCode, l.SpecName, l.UnitCode, l.UnitName,
                l.Qty, l.UnitPrice, l.VATRateCode, l.VATRate, l.ValInvoice, l.ValTax
            })
        });
    }

    [HttpPost("vat-rates")]
    public async Task<IActionResult> CreateVATRate([FromBody] MstVATRate item)
        => FromBiz(await w8.CreateVATRateAsync(item, "api"), ProjectVATRate);

    [HttpPut("vat-rates/{vatRateCode}")]
    public async Task<IActionResult> UpdateVATRate(string vatRateCode, [FromBody] VATRatePatch patch)
        => FromBiz(await w8.UpdateVATRateAsync(vatRateCode, patch, "api"), ProjectVATRate);

    [HttpDelete("vat-rates/{vatRateCode}")]
    public async Task<IActionResult> DeleteVATRate(string vatRateCode)
        => FromBiz(await w8.DeleteVATRateAsync(vatRateCode), deleted => new { deleted, vatRateCode });

    // ── 10. Invoice_Invoice/LoadMauHD ────────────────────────────────────────
    [HttpGet("invoice/mau-hd")]
    public async Task<IActionResult> LoadMauHD(
        [FromQuery] string? invoiceType, [FromQuery] string? ttType, [FromQuery] string? flagActive,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.LoadMauHDAsync(invoiceType, ttType, flagActive, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(t => new
            {
                t.Id, t.TInvoiceCode, t.TInvoiceName, t.MST, t.FormNo, t.Sign, t.InvoiceType,
                t.InvoiceTGroupCode, t.itg_VATType, t.itg_Spec_Prd_Type, t.itg_TTType,
                t.EffDateStart, t.TInvoiceStatus, t.FlagActive
            })
        });
    }

    // ── 11. LoadData/LoadMst_District ────────────────────────────────────────
    [HttpGet("provinces")]
    public async Task<IActionResult> GetProvinces([FromQuery] string? flagActive)
    {
        var list = await w8.GetProvincesAsync(flagActive);
        return Ok(new { total = list.Count, items = list.Select(ProjectProvince) });
    }

    [HttpPost("provinces")]
    public async Task<IActionResult> CreateProvince([FromBody] MstProvince item)
        => FromBiz(await w8.CreateProvinceAsync(item, "api"), ProjectProvince);

    [HttpPut("provinces/{provinceCode}")]
    public async Task<IActionResult> UpdateProvince(string provinceCode, [FromBody] ProvincePatch patch)
        => FromBiz(await w8.UpdateProvinceAsync(provinceCode, patch, "api"), ProjectProvince);

    [HttpGet("districts")]
    public async Task<IActionResult> SearchDistricts(
        [FromQuery] string? provinceCode, [FromQuery] string? flagActive, [FromQuery] string? keyword,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchDistrictsAsync(provinceCode, flagActive, keyword, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectDistrict) });
    }

    [HttpPost("districts")]
    public async Task<IActionResult> CreateDistrict([FromBody] MstDistrict item)
        => FromBiz(await w8.CreateDistrictAsync(item, "api"), ProjectDistrict);

    [HttpPut("districts/{districtCode}")]
    public async Task<IActionResult> UpdateDistrict(string districtCode, [FromBody] DistrictPatch patch)
        => FromBiz(await w8.UpdateDistrictAsync(districtCode, patch, "api"), ProjectDistrict);

    [HttpDelete("districts/{districtCode}")]
    public async Task<IActionResult> DeleteDistrict(string districtCode)
        => FromBiz(await w8.DeleteDistrictAsync(districtCode), deleted => new { deleted, districtCode });

    // ── 12. AdminBase/LoadMst_GovTaxIDInSolution ─────────────────────────────
    [HttpGet("admin-base/gov-tax-ids")]
    public async Task<IActionResult> SearchGovTaxIdInSolution(
        [FromQuery] string? districtCode, [FromQuery] string? provinceCode, [FromQuery] string? flagActive, [FromQuery] string? keyword,
        [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w8.SearchGovTaxIdInSolutionAsync(districtCode, provinceCode, flagActive, keyword, page, pageSize);
        return Ok(new
        {
            total, page, pageSize,
            items = items.Select(g => new
            {
                g.Id, g.GovTaxID, g.GovTaxName, g.ProvinceCode, g.DistrictCode,
                g.Level, g.GovTaxIDParent, g.Address, g.ContactPhone, g.FlagActive
            })
        });
    }
}
