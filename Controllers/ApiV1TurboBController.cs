using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 10 màn hình MiniStamp Turbo-B Wave 1 (tách file riêng tránh conflict master).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b")]
[Produces("application/json")]
public class ApiV1TurboBController(ITurboBService tb, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode == 404
            ? NotFound(new { errorCode = r.ErrorCode, error = r.Error })
            : BadRequest(new { errorCode = r.ErrorCode, error = r.Error });
    }

    // ── 1. Mst_Customer/AdditionalInformation (Mst_Customer + Mst_GovIDType + Customer_DynamicField) ──
    private static object ProjectCustomerAdditional(MstCustomer c) => new
    {
        c.Id, c.CustomerCodeSys, c.CustomerCode, c.CustomerName, c.CustomerType,
        c.RepresentName, c.RepresentPosition, c.GovIDCardNo, c.GovIDType, c.mg_GovIDTypeName,
        c.BankCode, c.BankName, c.BankAccountNo,
        c.ContactName, c.ContactPhone, c.ContactEmail, c.Fax,
        c.CustomerDateOfBirth, c.Facebook,
        c.InvoiceCustomerName, c.InvoiceOrgName, c.MST, c.InvoiceCustomerAddress, c.InvoiceEmailSend,
        c.ListOfCustDynamicFieldValue, c.LUDTimeUTC, c.LUBy
    };

    [HttpGet("customers/{id:int}/additional-info")]
    public async Task<IActionResult> GetCustomerAdditionalInfo(int id)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        return c == null
            ? NotFound(new { errorCode = "Mst_Customer_CheckDB_CustomerNotFound", error = "Không tìm thấy khách hàng." })
            : Ok(ProjectCustomerAdditional(c));
    }

    [HttpPut("customers/{id:int}/additional-info")]
    public async Task<IActionResult> UpdateCustomerAdditionalInfo(int id, [FromBody] CustomerAdditionalInfoInput input)
        => FromBiz(await tb.UpdateCustomerAdditionalInfoAsync(id, input, "api"), ProjectCustomerAdditional);

    [HttpGet("gov-id-types")]
    public async Task<IActionResult> ListGovIDTypes()
    {
        var rows = await db.MstGovIDTypes.AsNoTracking().OrderBy(x => x.GovIDType).ToListAsync();
        return Ok(rows.Select(x => new
        {
            x.Id, x.GovIDType, x.NetworkID, x.GovIDTypeName, x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
        }));
    }

    [HttpGet("customer-dynamic-fields")]
    public async Task<IActionResult> ListCustomerDynamicFields()
    {
        var rows = await db.CustomerDynamicFields.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        return Ok(rows.Select(x => new
        {
            x.Id, x.OrgID, x.NetworkID, x.Code, x.Title, x.DataType, x.ControlType, x.DefaultValue, x.Detail, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
        }));
    }

    [HttpPost("customer-dynamic-fields")]
    public async Task<IActionResult> CreateCustomerDynamicField([FromBody] CustomerDynamicField input)
        => FromBiz(await tb.CreateCustomerDynamicFieldAsync(input, "api"), x => new
        {
            x.Id, x.OrgID, x.NetworkID, x.Code, x.Title, x.DataType, x.ControlType, x.DefaultValue, x.Detail, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
        });

    // ── 2. Mst_TplViewEvent (17 cột) ─────────────────────────────────────────
    private static object ProjectTplViewEvent(MstTplViewEvent x) => new
    {
        x.Id, x.TplVECode, x.NetworkID, x.TplVEDesc, x.CTECode, x.TplVEDetail,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.Remark, x.FlagActive,
        x.FlagBG, x.LogLUDTimeUTC, x.LogLUBy, x.ELTSTplVEId, x.mcte_CTEDesc, x.FunctionActionType
    };

    [HttpGet("tpl-view-events")]
    public async Task<IActionResult> ListTplViewEvents([FromQuery] string? tplvecode)
    {
        var q = db.MstTplViewEvents.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tplvecode))
        {
            var pat = $"%{tplvecode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TplVECode, pat)
                          || EF.Functions.Like(x.TplVEDesc, pat)
                          || (x.CTECode != null && EF.Functions.Like(x.CTECode, pat)));
        }
        var rows = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectTplViewEvent));
    }

    [HttpGet("tpl-view-events/{id:int}")]
    public async Task<IActionResult> GetTplViewEvent(int id)
    {
        var x = await db.MstTplViewEvents.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "Mst_TplViewEvent_CheckDB_TplViewEventNotFound", error = "Không tìm thấy template." })
            : Ok(ProjectTplViewEvent(x));
    }

    [HttpPost("tpl-view-events")]
    public async Task<IActionResult> CreateTplViewEvent([FromBody] MstTplViewEvent input)
        => FromBiz(await tb.CreateTplViewEventAsync(input, "api"), ProjectTplViewEvent);

    [HttpPut("tpl-view-events/{id:int}")]
    public async Task<IActionResult> UpdateTplViewEvent(int id, [FromBody] TplViewEventPatch patch)
        => FromBiz(await tb.UpdateTplViewEventAsync(id, patch, "api"), ProjectTplViewEvent);

    [HttpDelete("tpl-view-events/{id:int}")]
    public async Task<IActionResult> DeleteTplViewEvent(int id)
        => FromBiz(await tb.DeleteTplViewEventAsync(id), _ => new { ok = true, deleted = true });

    // ── 3. Mst_UserMapInventory (Mst_Inventory 23 cột + Mst_UserMapInventory 6 cột) ──
    private static object ProjectInventory(MstInventory x) => new
    {
        x.Id, x.OrgID, x.InvCode, x.NetworkID, x.InvCodeParent, x.InvBUCode, x.InvBUPattern,
        x.InvLevel, x.InvLevelType, x.InvType, x.InvName, x.InvAddress, x.InvContactName,
        x.InvContactPhone, x.InvContactEmail, x.FlagIn_Out, x.FlagActive, x.Remark,
        x.LogLUDTimeUTC, x.LogLUBy, x.GLNCode, x.mgln_GLNName, x.mgln_GPSLat, x.mgln_GPSLong
    };

    [HttpGet("inventories")]
    public async Task<IActionResult> ListInventories([FromQuery] string? q)
    {
        var query = db.MstInventories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvCode, pat) || EF.Functions.Like(x.InvName, pat));
        }
        var rows = await query.OrderBy(x => x.InvCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInventory));
    }

    [HttpPost("inventories")]
    public async Task<IActionResult> CreateInventory([FromBody] MstInventory input)
        => FromBiz(await tb.CreateInventoryAsync(input, "api"), ProjectInventory);

    [HttpGet("user-map-inventory")]
    public async Task<IActionResult> ListUserMapInventory([FromQuery] string? invCode)
    {
        var q = db.MstUserMapInventories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var code = invCode.Trim();
            q = q.Where(x => x.InvCode == code);
        }
        var rows = await q.OrderBy(x => x.InvCode).ThenBy(x => x.UserCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(x => new { x.Id, x.OrgID, x.NetworkID, x.InvCode, x.UserCode, x.Remark, x.LogLUDTimeUTC, x.LogLUBy }));
    }

    public record SaveUserMapReq(string InvCode, List<string>? UserCodes, string? Remark);

    [HttpPost("user-map-inventory/save")]
    public async Task<IActionResult> SaveUserMapInventory([FromBody] SaveUserMapReq req)
        => FromBiz(await tb.SaveUserMapInventoryAsync(req.InvCode, req.UserCodes ?? [], req.Remark, "api"),
            list => list.Select(x => new { x.Id, x.OrgID, x.NetworkID, x.InvCode, x.UserCode, x.Remark, x.LogLUDTimeUTC, x.LogLUBy }));

    // ── 4. Mst_ColumnConfigGroup (9 cột) ─────────────────────────────────────
    private static object ProjectColumnConfigGroup(MstColumnConfigGroup x) => new
    {
        x.Id, x.ColumnConfigGrpCode, x.OrgID, x.NetworkID, x.ColumnGrpName,
        x.ColumnGrpFormat, x.ColumnGrpDesc, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("column-config-groups")]
    public async Task<IActionResult> ListColumnConfigGroups([FromQuery] string? q)
    {
        var query = db.MstColumnConfigGroups.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var code = q.Trim();
            var pat = $"%{code}%";
            query = query.Where(x => x.ColumnConfigGrpCode == code || EF.Functions.Like(x.ColumnGrpName, pat));
        }
        var rows = await query.OrderBy(x => x.ColumnConfigGrpCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectColumnConfigGroup));
    }

    [HttpGet("column-config-groups/{id:int}")]
    public async Task<IActionResult> GetColumnConfigGroup(int id)
    {
        var x = await db.MstColumnConfigGroups.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "Mst_ColumnConfigGroup_CheckDB_ColumnConfigGrpCodeNotFound", error = "Không tìm thấy nhóm cấu hình." })
            : Ok(ProjectColumnConfigGroup(x));
    }

    [HttpPost("column-config-groups")]
    public async Task<IActionResult> CreateColumnConfigGroup([FromBody] MstColumnConfigGroup input)
        => FromBiz(await tb.CreateColumnConfigGroupAsync(input, "api"), ProjectColumnConfigGroup);

    [HttpPut("column-config-groups/{id:int}")]
    public async Task<IActionResult> UpdateColumnConfigGroup(int id, [FromBody] ColumnConfigGroupPatch patch)
        => FromBiz(await tb.UpdateColumnConfigGroupAsync(id, patch, "api"), ProjectColumnConfigGroup);

    [HttpDelete("column-config-groups/{id:int}")]
    public async Task<IActionResult> DeleteColumnConfigGroup(int id)
        => FromBiz(await tb.DeleteColumnConfigGroupAsync(id), _ => new { ok = true, deleted = true });

    // ── 5. Mst_InvInType (8 cột) ─────────────────────────────────────────────
    private static object ProjectInvInType(MstInvInType x) => new
    {
        x.Id, x.OrgID, x.InvInType, x.NetworkID, x.InvInTypeName, x.FlagActive, x.FlagStatistic, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-in-types")]
    public async Task<IActionResult> ListInvInTypes([FromQuery] string? q)
    {
        var query = db.MstInvInTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvInType, pat) || EF.Functions.Like(x.InvInTypeName, pat));
        }
        var rows = await query.OrderBy(x => x.InvInType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInvInType));
    }

    [HttpGet("inv-in-types/{id:int}")]
    public async Task<IActionResult> GetInvInType(int id)
    {
        var x = await db.MstInvInTypes.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "Mst_InvInType_CheckDB_InvInTypeNotFound", error = "Không tìm thấy loại nhập kho." })
            : Ok(ProjectInvInType(x));
    }

    [HttpPost("inv-in-types")]
    public async Task<IActionResult> CreateInvInType([FromBody] MstInvInType input)
        => FromBiz(await tb.CreateInvInTypeAsync(input, "api"), ProjectInvInType);

    [HttpPut("inv-in-types/{id:int}")]
    public async Task<IActionResult> UpdateInvInType(int id, [FromBody] InvInTypePatch patch)
        => FromBiz(await tb.UpdateInvInTypeAsync(id, patch, "api"), ProjectInvInType);

    [HttpDelete("inv-in-types/{id:int}")]
    public async Task<IActionResult> DeleteInvInType(int id)
        => FromBiz(await tb.DeleteInvInTypeAsync(id), _ => new { ok = true, deleted = true });

    // ── 6. Mst_InvOutType (8 cột) ────────────────────────────────────────────
    private static object ProjectInvOutType(MstInvOutType x) => new
    {
        x.Id, x.OrgID, x.InvOutType, x.NetworkID, x.InvOutTypeName, x.FlagActive, x.FlagStatistic, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-out-types")]
    public async Task<IActionResult> ListInvOutTypes([FromQuery] string? q)
    {
        var query = db.MstInvOutTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvOutType, pat) || EF.Functions.Like(x.InvOutTypeName, pat));
        }
        var rows = await query.OrderBy(x => x.InvOutType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInvOutType));
    }

    [HttpGet("inv-out-types/{id:int}")]
    public async Task<IActionResult> GetInvOutType(int id)
    {
        var x = await db.MstInvOutTypes.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "Mst_InvOutType_CheckDB_InvOutTypeNotFound", error = "Không tìm thấy loại xuất kho." })
            : Ok(ProjectInvOutType(x));
    }

    [HttpPost("inv-out-types")]
    public async Task<IActionResult> CreateInvOutType([FromBody] MstInvOutType input)
        => FromBiz(await tb.CreateInvOutTypeAsync(input, "api"), ProjectInvOutType);

    [HttpPut("inv-out-types/{id:int}")]
    public async Task<IActionResult> UpdateInvOutType(int id, [FromBody] InvOutTypePatch patch)
        => FromBiz(await tb.UpdateInvOutTypeAsync(id, patch, "api"), ProjectInvOutType);

    [HttpDelete("inv-out-types/{id:int}")]
    public async Task<IActionResult> DeleteInvOutType(int id)
        => FromBiz(await tb.DeleteInvOutTypeAsync(id), _ => new { ok = true, deleted = true });

    // ── 7. Mst_TemplateNWType (11 cột) ───────────────────────────────────────
    private static object ProjectTemplateNWType(MstTemplateNWType x) => new
    {
        x.Id, x.TplNWType, x.NetworkID, x.TplNWTDesc, x.CreateDTimeUTC, x.CreateBy,
        x.LUDTimeUTC, x.LUBy, x.TplNWTStatus, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("template-nw-types")]
    public async Task<IActionResult> ListTemplateNWTypes([FromQuery] string? q)
    {
        var query = db.MstTemplateNWTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.TplNWType, pat) || EF.Functions.Like(x.TplNWTDesc, pat));
        }
        var rows = await query.OrderBy(x => x.TplNWType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectTemplateNWType));
    }

    [HttpGet("template-nw-types/{id:int}")]
    public async Task<IActionResult> GetTemplateNWType(int id)
    {
        var x = await db.MstTemplateNWTypes.FirstOrDefaultAsync(t => t.Id == id);
        return x == null
            ? NotFound(new { errorCode = "Mst_TemplateNWType_CheckDB_TemplateNWTypeNotFound", error = "Không tìm thấy loại tổ chức mẫu." })
            : Ok(ProjectTemplateNWType(x));
    }

    [HttpPost("template-nw-types")]
    public async Task<IActionResult> CreateTemplateNWType([FromBody] MstTemplateNWType input)
        => FromBiz(await tb.CreateTemplateNWTypeAsync(input, "api"), ProjectTemplateNWType);

    [HttpPut("template-nw-types/{id:int}")]
    public async Task<IActionResult> UpdateTemplateNWType(int id, [FromBody] TemplateNWTypePatch patch)
        => FromBiz(await tb.UpdateTemplateNWTypeAsync(id, patch, "api"), ProjectTemplateNWType);

    [HttpDelete("template-nw-types/{id:int}")]
    public async Task<IActionResult> DeleteTemplateNWType(int id)
        => FromBiz(await tb.DeleteTemplateNWTypeAsync(id), _ => new { ok = true, deleted = true });

    // ── 8. Reports/BindDataRpt_Inv_InventoryBalance ──────────────────────────
    [HttpGet("reports/inventory-balance")]
    public async Task<IActionResult> GetInventoryBalance([FromQuery] string? invCodes, [FromQuery] string? productCode, [FromQuery] string? reportDateUtc)
    {
        var listInv = string.IsNullOrWhiteSpace(invCodes)
            ? null
            : invCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return Ok(await tb.GetInventoryBalanceReportAsync(listInv, productCode, reportDateUtc));
    }

    [HttpPost("reports/inventory-balance")]
    public async Task<IActionResult> CreateInventoryBalance([FromBody] RptInvInventoryBalance input)
        => FromBiz(await tb.CreateInventoryBalanceAsync(input), x => new
        {
            x.Id, x.OrgID, x.InvCode, x.ProductCode, x.mp_ProductCodeBase, x.mp_ProductCodeRoot,
            x.mp_ProductCodeUser, x.mp_ProductName, x.mp_ProductNameEN, x.mp_FlagLot, x.mp_FlagSerial,
            x.mp_ProductType, x.mp_UnitCode, x.mp_ValConvert, x.Qty, x.ValMixBase, x.ValMixBaseDesc,
            x.ValMixBaseAfterDesc, x.TotalValMixBase, x.TotalValMixBaseDesc, x.TotalValMixBaseAfterDesc,
            x.QtyTotalOK, x.QtyAvailOK, x.QtyBlockOK, x.UPInv, x.TotalValInv, x.ReportDateUTC
        });

    [HttpGet("reports/inventory-balance-lot")]
    public async Task<IActionResult> GetInventoryBalanceLot([FromQuery] string productCode, [FromQuery] string? invCodes)
    {
        var listInv = string.IsNullOrWhiteSpace(invCodes)
            ? null
            : invCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var rows = await tb.GetInventoryBalanceLotAsync(productCode, listInv);
        return Ok(rows.Select(x => new
        {
            x.Id, x.OrgID, x.InvCode, x.ProductLotNo, x.ProductCode, x.ProductCodeBase, x.ProductCodeRoot,
            x.ProductCodeUser, x.ProductName, x.ProductNameEN, x.FlagLot, x.FlagSerial, x.ProductType,
            x.UnitCode, x.ValConvert, x.Qty
        }));
    }

    // ── 9 & 10. Reports/BindDataRpt_ProductionAndBroken_DAY & MONTH ──────────
    [HttpGet("reports/production-broken")]
    public async Task<IActionResult> GetProductionAndBroken(
        [FromQuery] string rptType = "DAY", [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null, [FromQuery] string? workShopCode = null)
    {
        if (string.Equals(rptType, "MONTH", StringComparison.OrdinalIgnoreCase))
            return Ok(await tb.GetProductionAndBrokenMonthAsync(fromDate, toDate, workShopCode));
        return Ok(await tb.GetProductionAndBrokenDayAsync(fromDate, toDate, workShopCode));
    }

    [HttpPost("reports/production-broken")]
    public async Task<IActionResult> CreateProductionAndBroken([FromBody] RptProductionAndBroken input)
        => FromBiz(await tb.CreateProductionAndBrokenAsync(input), x => new
        {
            x.Id, x.OrgID, x.WorkShopCode, x.ReportDate, x.ShiftCode,
            x.ToTalQtyProduction, x.ToTalQtyBrokenPrd, x.ToTalQtyBrokenNK, x.ToTalQtyBrokenInv, x.RptType
        });
}
