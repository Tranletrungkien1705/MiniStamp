using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 12 màn hình MiniStamp Turbo-B Wave 9 (FINAL-B).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w9")]
[Produces("application/json")]
public class ApiV1TurboBWave9Controller(ITurboBWave9Service w9) : ControllerBase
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

    private static object ProjectBrand(OSPrdCenterMstBrand x) => new
    {
        x.Id, x.OrgID, x.BrandCode, x.NetworkID, x.BrandName, x.NetworkBrandCode,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectModel(OSPrdCenterMstModel x) => new
    {
        x.Id, x.OrgID, x.ModelCode, x.NetworkID, x.ModelName, x.OrgModelCode, x.BrandCode,
        x.NetworkModelCode, x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy,
        x.mb_BrandCode, x.mb_BrandName
    };

    private static object ProjectCurrencyEx(OSPrdCenterMstCurrencyEx x) => new
    {
        x.Id, x.CurrencyCode, x.NetworkID, x.CurrencyName, x.BaseCurrencyCode,
        x.BuyRate, x.SellRate, x.UpdatedTime, x.InterEx, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectSpecPrice(OSPrdCenterMstSpecPrice x) => new
    {
        x.Id, x.OrgID, x.SpecCode, x.UnitCode, x.NetworkID, x.BuyPrice, x.SellPrice,
        x.CurrencyCode, x.DiscountVND, x.VATRateCode, x.EffectDTimeStart, x.EffectDTimeEnd,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectSpecType1(OSPrdCenterMstSpecType1 x) => new
    {
        x.Id, x.OrgID, x.SpecType1, x.NetworkID, x.SpecType1Name,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectSpecType2(OSPrdCenterMstSpecType2 x) => new
    {
        x.Id, x.OrgID, x.SpecType2, x.NetworkID, x.SpecType2Name,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectSpecUnit(OSPrdCenterMstSpecUnit x) => new
    {
        x.Id, x.OrgID, x.SpecCode, x.UnitCode, x.NetworkID, x.StandardUnitCode, x.SpecUnitDesc,
        x.Qty, x.Length, x.Width, x.Height, x.Volume, x.Weight,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectNotify(RptSvNDNotify x) => new
    {
        x.Id, x.NotifyID, x.NetworkID, x.OrgID, x.TopicID, x.NotifyType, x.NotifyChannelID,
        x.NotifyDTimeFrom, x.NotifyDTimeTo, x.NotifyTitle, x.NotifyContent,
        x.QtyNotiSent, x.QtyUserRead, x.QtyTotalRead, x.NotifyStatus, x.NNTName,
        x.LogoFilePath, x.FirebaseTimeStamp, x.CreateDTimeUTC, x.CreateBy,
        x.LUDTimeUTC, x.LUBy, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectExchangePolicy(ExchangePolicyVm vm) => new
    {
        policy = vm.Policy == null ? null : new
        {
            vm.Policy.Id, vm.Policy.PolicyNo, vm.Policy.OrgID, vm.Policy.NetworkID,
            vm.Policy.EffDatePolicyFrom, vm.Policy.EffDatePolicyTo, vm.Policy.ExchangeGuide,
            vm.Policy.MST, vm.Policy.NNTFullName, vm.Policy.CreateDTimeUTC, vm.Policy.CreateBy,
            vm.Policy.LUDTimeUTC, vm.Policy.LUBy, vm.Policy.FlagActive, vm.Policy.Remark,
            vm.Policy.LogLUDTimeUTC, vm.Policy.LogLUBy
        },
        details = vm.Details.Select(d => new
        {
            d.Id, d.PolicyNo, d.OrgID, d.ProductCode, d.OrgID_PD, d.NetworkID,
            d.ProductCodeUser, d.ProductName, d.ValExchangePoint, d.QtyRemain,
            d.ProductImagePath, d.LogLUDTimeUTC, d.LogLUBy
        })
    };

    private static object ProjectModule(SysModule x) => new
    {
        x.Id, x.ModuleCode, x.NetworkID, x.SolutionCode, x.ModuleName, x.Description,
        x.QtyInvoice, x.ValCapacity, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy,
        x.ss_SolutionCode, x.ss_SolutionName
    };

    private static object ProjectColumnInGroup(ColumnInGroupVm vm) => new
    {
        role = vm.Role,
        groups = vm.Groups.Select(g => new { g.GroupViewCode, g.GroupViewName, g.NetworkID, g.Remark, g.FlagActive, g.LogLUDTimeUTC, g.LogLUBy }),
        visibleColumns = vm.VisibleColumns.Select(c => new { c.ColumnViewCode, c.ColumnViewName, c.NetworkID, c.Remark, c.FlagActive, c.LogLUDTimeUTC, c.LogLUBy }),
        hiddenColumns = vm.HiddenColumns.Select(c => new { c.ColumnViewCode, c.ColumnViewName, c.NetworkID, c.Remark, c.FlagActive, c.LogLUDTimeUTC, c.LogLUBy })
    };

    private static object ProjectSseLog(InvoiceSseLog x) => new
    {
        x.Id, x.InvoiceCode, x.NetworkID, x.MST, x.SignDate, x.SerialNumberCA,
        x.FlagPrint, x.XmlHash, x.Status, x.LogLUDTimeUTC, x.LogLUBy
    };

    // ── 1. Brands ────────────────────────────────────────────────────────────
    [HttpGet("brands")]
    public async Task<IActionResult> SearchBrands([FromQuery] string? brandCode, [FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchBrandsAsync(brandCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectBrand) });
    }

    [HttpPost("brands")]
    public async Task<IActionResult> CreateBrand([FromBody] OSPrdCenterMstBrand item)
        => FromBiz(await w9.CreateBrandAsync(item, "api"), ProjectBrand);

    [HttpPut("brands/{brandCode}")]
    public async Task<IActionResult> UpdateBrand(string brandCode, [FromBody] BrandPatch patch)
        => FromBiz(await w9.UpdateBrandAsync(brandCode, patch, "api"), ProjectBrand);

    [HttpDelete("brands/{brandCode}")]
    public async Task<IActionResult> DeleteBrand(string brandCode)
        => FromBiz(await w9.DeleteBrandAsync(brandCode), ok => new { deleted = ok });

    // ── 2. Models ────────────────────────────────────────────────────────────
    [HttpGet("models")]
    public async Task<IActionResult> SearchModels([FromQuery] string? modelCode, [FromQuery] string? brandCode, [FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchModelsAsync(modelCode, brandCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectModel) });
    }

    [HttpPost("models")]
    public async Task<IActionResult> CreateModel([FromBody] OSPrdCenterMstModel item)
        => FromBiz(await w9.CreateModelAsync(item, "api"), ProjectModel);

    [HttpPut("models/{modelCode}")]
    public async Task<IActionResult> UpdateModel(string modelCode, [FromBody] ModelPatch patch)
        => FromBiz(await w9.UpdateModelAsync(modelCode, patch, "api"), ProjectModel);

    [HttpDelete("models/{modelCode}")]
    public async Task<IActionResult> DeleteModel(string modelCode)
        => FromBiz(await w9.DeleteModelAsync(modelCode), ok => new { deleted = ok });

    // ── 3. CurrencyEx ────────────────────────────────────────────────────────
    [HttpGet("currencies")]
    public async Task<IActionResult> SearchCurrencies([FromQuery] string? currencyCode, [FromQuery] string? keyword, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchCurrencyExsAsync(currencyCode, keyword, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectCurrencyEx) });
    }

    [HttpPost("currencies")]
    public async Task<IActionResult> CreateCurrency([FromBody] OSPrdCenterMstCurrencyEx item)
        => FromBiz(await w9.CreateCurrencyExAsync(item, "api"), ProjectCurrencyEx);

    [HttpPut("currencies/{currencyCode}")]
    public async Task<IActionResult> UpdateCurrency(string currencyCode, [FromBody] CurrencyExPatch patch)
        => FromBiz(await w9.UpdateCurrencyExAsync(currencyCode, patch, "api"), ProjectCurrencyEx);

    [HttpDelete("currencies/{currencyCode}")]
    public async Task<IActionResult> DeleteCurrency(string currencyCode)
        => FromBiz(await w9.DeleteCurrencyExAsync(currencyCode), ok => new { deleted = ok });

    // ── 4. SpecPrices ────────────────────────────────────────────────────────
    [HttpGet("spec-prices")]
    public async Task<IActionResult> SearchSpecPrices([FromQuery] string? specCode, [FromQuery] string? unitCode, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchSpecPricesAsync(specCode, unitCode, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSpecPrice) });
    }

    [HttpPost("spec-prices")]
    public async Task<IActionResult> CreateSpecPrice([FromBody] OSPrdCenterMstSpecPrice item)
        => FromBiz(await w9.CreateSpecPriceAsync(item, "api"), ProjectSpecPrice);

    [HttpPut("spec-prices/{specCode}/{unitCode}")]
    public async Task<IActionResult> UpdateSpecPrice(string specCode, string unitCode, [FromBody] SpecPricePatch patch)
        => FromBiz(await w9.UpdateSpecPriceAsync(specCode, unitCode, patch, "api"), ProjectSpecPrice);

    [HttpDelete("spec-prices/{specCode}/{unitCode}")]
    public async Task<IActionResult> DeleteSpecPrice(string specCode, string unitCode)
        => FromBiz(await w9.DeleteSpecPriceAsync(specCode, unitCode), ok => new { deleted = ok });

    // ── 5. SpecType1 ─────────────────────────────────────────────────────────
    [HttpGet("spec-types-1")]
    public async Task<IActionResult> SearchSpecType1([FromQuery] string? code, [FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchSpecType1sAsync(code, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSpecType1) });
    }

    [HttpPost("spec-types-1")]
    public async Task<IActionResult> CreateSpecType1([FromBody] OSPrdCenterMstSpecType1 item)
        => FromBiz(await w9.CreateSpecType1Async(item, "api"), ProjectSpecType1);

    [HttpPut("spec-types-1/{code}")]
    public async Task<IActionResult> UpdateSpecType1(string code, [FromBody] SpecTypePatch patch)
        => FromBiz(await w9.UpdateSpecType1Async(code, patch, "api"), ProjectSpecType1);

    [HttpDelete("spec-types-1/{code}")]
    public async Task<IActionResult> DeleteSpecType1(string code)
        => FromBiz(await w9.DeleteSpecType1Async(code), ok => new { deleted = ok });

    // ── 6. SpecType2 ─────────────────────────────────────────────────────────
    [HttpGet("spec-types-2")]
    public async Task<IActionResult> SearchSpecType2([FromQuery] string? code, [FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchSpecType2sAsync(code, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSpecType2) });
    }

    [HttpPost("spec-types-2")]
    public async Task<IActionResult> CreateSpecType2([FromBody] OSPrdCenterMstSpecType2 item)
        => FromBiz(await w9.CreateSpecType2Async(item, "api"), ProjectSpecType2);

    [HttpPut("spec-types-2/{code}")]
    public async Task<IActionResult> UpdateSpecType2(string code, [FromBody] SpecTypePatch patch)
        => FromBiz(await w9.UpdateSpecType2Async(code, patch, "api"), ProjectSpecType2);

    [HttpDelete("spec-types-2/{code}")]
    public async Task<IActionResult> DeleteSpecType2(string code)
        => FromBiz(await w9.DeleteSpecType2Async(code), ok => new { deleted = ok });

    // ── 7. SpecUnits ─────────────────────────────────────────────────────────
    [HttpGet("spec-units")]
    public async Task<IActionResult> SearchSpecUnits([FromQuery] string? specCode, [FromQuery] string? unitCode, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchSpecUnitsAsync(specCode, unitCode, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectSpecUnit) });
    }

    [HttpPost("spec-units")]
    public async Task<IActionResult> CreateSpecUnit([FromBody] OSPrdCenterMstSpecUnit item)
        => FromBiz(await w9.CreateSpecUnitAsync(item, "api"), ProjectSpecUnit);

    [HttpPut("spec-units/{specCode}/{unitCode}")]
    public async Task<IActionResult> UpdateSpecUnit(string specCode, string unitCode, [FromBody] SpecUnitPatch patch)
        => FromBiz(await w9.UpdateSpecUnitAsync(specCode, unitCode, patch, "api"), ProjectSpecUnit);

    [HttpDelete("spec-units/{specCode}/{unitCode}")]
    public async Task<IActionResult> DeleteSpecUnit(string specCode, string unitCode)
        => FromBiz(await w9.DeleteSpecUnitAsync(specCode, unitCode), ok => new { deleted = ok });

    // ── 8. RptSvND_Notify ────────────────────────────────────────────────────
    [HttpGet("notifies")]
    public async Task<IActionResult> SearchNotifies([FromQuery] string? notifyId, [FromQuery] string? notifyTitle, [FromQuery] string? notifyStatus, [FromQuery] string? dTimeFrom, [FromQuery] string? dTimeTo, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchNotifiesAsync(notifyId, notifyTitle, notifyStatus, dTimeFrom, dTimeTo, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectNotify) });
    }

    [HttpPost("notifies")]
    public async Task<IActionResult> CreateNotify([FromBody] RptSvNDNotify item)
        => FromBiz(await w9.CreateNotifyAsync(item, "api"), ProjectNotify);

    [HttpPut("notifies/{notifyId}")]
    public async Task<IActionResult> UpdateNotify(string notifyId, [FromBody] NotifyPatch patch)
        => FromBiz(await w9.UpdateNotifyAsync(notifyId, patch, "api"), ProjectNotify);

    [HttpPost("notifies/{notifyId}/send")]
    public async Task<IActionResult> SendNotify(string notifyId)
        => FromBiz(await w9.SendNotifyAsync(notifyId, "api"), ProjectNotify);

    [HttpDelete("notifies/{notifyId}")]
    public async Task<IActionResult> DeleteNotify(string notifyId)
        => FromBiz(await w9.DeleteNotifyAsync(notifyId), ok => new { deleted = ok });

    // ── 9. RptSvND_Plc_ExchangePolicy ────────────────────────────────────────
    [HttpGet("exchange-policies")]
    public async Task<IActionResult> GetExchangePolicy([FromQuery] string? policyNo)
        => Ok(ProjectExchangePolicy(await w9.GetExchangePolicyAsync(policyNo)));

    [HttpPost("exchange-policies")]
    public async Task<IActionResult> SaveExchangePolicy([FromBody] ExchangePolicySaveRequest req)
        => FromBiz(await w9.SaveExchangePolicyAsync(req, "api"), ProjectExchangePolicy);

    // ── 10. Sys_Modules ──────────────────────────────────────────────────────
    [HttpGet("modules")]
    public async Task<IActionResult> SearchModules([FromQuery] string? solutionCode, [FromQuery] string? moduleCode, [FromQuery] string? keyword, [FromQuery] string? flagActive, [FromQuery] int page = 0, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await w9.SearchModulesAsync(solutionCode, moduleCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, page, pageSize, items = items.Select(ProjectModule) });
    }

    [HttpPost("modules")]
    public async Task<IActionResult> CreateModule([FromBody] SysModule item)
        => FromBiz(await w9.CreateModuleAsync(item, "api"), ProjectModule);

    [HttpPut("modules/{moduleCode}")]
    public async Task<IActionResult> UpdateModule(string moduleCode, [FromBody] SysModulePatch patch)
        => FromBiz(await w9.UpdateModuleAsync(moduleCode, patch, "api"), ProjectModule);

    [HttpDelete("modules/{moduleCode}")]
    public async Task<IActionResult> DeleteModule(string moduleCode)
        => FromBiz(await w9.DeleteModuleAsync(moduleCode), ok => new { deleted = ok });

    // ── 11. View_ColumnInGroup ───────────────────────────────────────────────
    [HttpGet("column-in-group")]
    public async Task<IActionResult> GetColumnInGroup([FromQuery] string? role)
        => Ok(ProjectColumnInGroup(await w9.GetColumnInGroupAsync(role)));

    [HttpPost("column-in-group")]
    public async Task<IActionResult> SaveColumnInGroup([FromBody] ColumnInGroupSaveRequest req)
        => FromBiz(await w9.SaveColumnInGroupAsync(req, "api"), ProjectColumnInGroup);

    // ── 12. Invoice_SSE ──────────────────────────────────────────────────────
    [HttpGet("invoice-sse")]
    public async Task<IActionResult> GetInvoiceSse([FromQuery] string? invoiceCode)
    {
        var vm = await w9.GetInvoiceSseAsync(invoiceCode);
        return Ok(new
        {
            today = vm.Today,
            invoice = vm.Invoice == null ? null : new
            {
                vm.Invoice.InvoiceCode, vm.Invoice.InvoiceStatus, vm.Invoice.MST, vm.Invoice.NetworkID, vm.Invoice.TotalValPmt
            },
            logs = vm.Logs.Select(ProjectSseLog)
        });
    }

    [HttpPost("invoice-sse/issue")]
    public async Task<IActionResult> IssueInvoiceSse([FromBody] InvoiceSseIssueRequest req)
        => FromBiz(await w9.ApproveAndIssueSseAsync(req, "api"), ProjectSseLog);
}
