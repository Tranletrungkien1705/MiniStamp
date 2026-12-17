using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

[Authorize]
public partial class ApiV1Controller
{
    // ── 4/12 & 8/12: Prd_BOM (GetBOM & Combo) ───────────────────────────────
    private static object ProjectPrdBom(PrdBom b) => new
    {
        b.Id, b.OrgID, b.ProductCode, b.NetworkID, b.OrgIDParent, b.ProductCodeParent,
        b.Qty, b.FlagActive, b.LogLUDTimeUTC, b.LogLUBy,
        b.mp_ProductCode, b.mp_ProductName, b.mp_UPBuy, b.mp_UPSell, b.mp_ProductCodeUser, b.mp_UnitCode
    };

    [HttpGet("prd-boms")]
    public async Task<IActionResult> PrdBoms([FromQuery] string? productCodeParent, [FromQuery] string? prdid)
    {
        var q = db.PrdBoms.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCodeParent))
        {
            var pc = productCodeParent.Trim();
            q = q.Where(x => x.ProductCodeParent == pc);
        }
        if (!string.IsNullOrWhiteSpace(prdid))
        {
            var pat = $"%{prdid.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ProductCodeParent, pat)
                          || EF.Functions.Like(x.ProductCode, pat)
                          || (x.mp_ProductCodeUser != null && EF.Functions.Like(x.mp_ProductCodeUser, pat))
                          || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }
        var rows = await q.OrderBy(x => x.ProductCodeParent).ThenBy(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectPrdBom));
    }

    [HttpGet("prd-boms/{id:int}")]
    public async Task<IActionResult> GetPrdBom(int id)
    {
        var row = await db.PrdBoms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound" })
            : Ok(ProjectPrdBom(row));
    }

    [HttpPost("prd-boms")]
    public async Task<IActionResult> CreatePrdBom([FromBody] PrdBom input)
        => FromBiz(await biz.CreatePrdBomAsync(input, "api"), ProjectPrdBom);

    [HttpPut("prd-boms/{id:int}")]
    public async Task<IActionResult> UpdatePrdBom(int id, [FromBody] PrdBomPatch patch)
        => FromBiz(await biz.UpdatePrdBomAsync(id, patch, "api"), ProjectPrdBom);

    [HttpDelete("prd-boms/{id:int}")]
    public async Task<IActionResult> DeletePrdBom(int id)
        => FromBiz(await biz.DeletePrdBomAsync(id), ok => new { ok });

    // ── 3/12: Ord_Ord_OrderPO ───────────────────────────────────────────────
    private static object ProjectOrderPO(OrdOrdOrderPO o) => new
    {
        o.Id, o.OrderPONo, o.NetworkID, o.OrgID, o.AreaCode, o.AreaName,
        o.DealerCode, o.mdls_DealerSubName,
        o.TotalValOrdActual, o.TotalValDiscountActual, o.TotalPriceAfterDiscount,
        o.TotalValPaid, o.TotalValRemain, o.OrdStatus,
        o.CreateDTimeUTC, o.CreateBy, o.ApprDTimeUTC, o.ApprBy, o.CancelDTimeUTC, o.CancelBy,
        o.Remark, o.LogLUDTimeUTC, o.LogLUBy
    };

    [HttpGet("order-pos")]
    public async Task<IActionResult> OrderPOs([FromQuery] string? orderPONo, [FromQuery] string? ordStatus, [FromQuery] string? q)
    {
        var query = db.OrdOrdOrderPOs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderPONo))
        {
            var code = orderPONo.Trim();
            query = query.Where(x => x.OrderPONo == code);
        }
        if (!string.IsNullOrWhiteSpace(ordStatus))
        {
            var st = ordStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.OrdStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.OrderPONo, pat)
                                  || (x.AreaName != null && EF.Functions.Like(x.AreaName, pat))
                                  || (x.mdls_DealerSubName != null && EF.Functions.Like(x.mdls_DealerSubName, pat)));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectOrderPO));
    }

    [HttpGet("order-pos/{id:int}")]
    public async Task<IActionResult> GetOrderPO(int id)
    {
        var row = await db.OrdOrdOrderPOs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return row == null
            ? NotFound(new { errorCode = "ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound" })
            : Ok(ProjectOrderPO(row));
    }

    [HttpPost("order-pos")]
    public async Task<IActionResult> CreateOrderPO([FromBody] OrdOrdOrderPO input)
        => FromBiz(await biz.CreateOrderPOAsync(input, "api"), ProjectOrderPO);

    [HttpPut("order-pos/{id:int}")]
    public async Task<IActionResult> UpdateOrderPO(int id, [FromBody] OrderPOPatch patch)
        => FromBiz(await biz.UpdateOrderPOAsync(id, patch, "api"), ProjectOrderPO);

    [HttpPost("order-pos/{id:int}/approve")]
    public async Task<IActionResult> ApproveOrderPO(int id)
        => FromBiz(await biz.ApproveOrderPOAsync(id, "api"), ProjectOrderPO);

    [HttpPost("order-pos/{id:int}/cancel")]
    public async Task<IActionResult> CancelOrderPO(int id)
        => FromBiz(await biz.CancelOrderPOAsync(id, "api"), ProjectOrderPO);

    [HttpDelete("order-pos/{id:int}")]
    public async Task<IActionResult> DeleteOrderPO(int id)
        => FromBiz(await biz.DeleteOrderPOAsync(id), ok => new { ok });

    // ── 11/12: Mst_InvOutType ───────────────────────────────────────────────
    private static object ProjectInvOutType(MstInvOutType t) => new
    {
        t.Id, t.OrgID, t.InvOutType, t.NetworkID, t.InvOutTypeName,
        t.FlagActive, t.FlagStatistic, t.LogLUDTimeUTC, t.LogLUBy
    };

    [HttpGet("inv-out-types")]
    public async Task<IActionResult> InvOutTypes([FromQuery] string? keyword, [FromQuery] string? flagActive)
    {
        var q = db.MstInvOutTypes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            var pat = $"%{kw}%";
            q = q.Where(x => x.InvOutType == kw || EF.Functions.Like(x.InvOutTypeName, pat));
        }
        var rows = await q.OrderBy(x => x.InvOutType).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectInvOutType));
    }

    [HttpPost("inv-out-types")]
    public async Task<IActionResult> CreateInvOutType([FromBody] MstInvOutType input)
        => FromBiz(await biz.CreateInvOutTypeAsync(input, "api"), ProjectInvOutType);

    [HttpPut("inv-out-types/{id:int}")]
    public async Task<IActionResult> UpdateInvOutType(int id, [FromBody] InvOutTypePatch patch)
        => FromBiz(await biz.UpdateInvOutTypeAsync(id, patch, "api"), ProjectInvOutType);

    [HttpDelete("inv-out-types/{id:int}")]
    public async Task<IActionResult> DeleteInvOutType(int id)
        => FromBiz(await biz.DeleteInvOutTypeAsync(id), ok => new { ok });

    // ── 6/12: Event_Event & Event_EventSpec & Mst_GLN ───────────────────────
    private static object ProjectEvent(EventEvent e) => new
    {
        e.Id, e.EventNo, e.NetworkID, e.OrgID, e.CTECode, e.TplVECode, e.TplVEDetail,
        e.UIStyleCode, e.GLNOrgCode, e.GLNOrgName, e.GPSLat, e.GPSLong,
        e.CreateDTimeUTC, e.CreateBy, e.LUDTimeUTC, e.LUBy, e.EventStatus, e.Remark,
        e.LogLUDTimeUTC, e.LogLUBy, e.ELTSEventId, e.ELTSElementId, e.FunctionActionType,
        e.KDEDesc, e.CTEDesc, e.OrgName, e.NetworkName, e.mtpve_TplVEDesc, e.mtpve_TplVEDetail,
        e.BlockChainKeyEventIdCurr, e.BlockChainKeyEventIdInit
    };

    private static object ProjectEventSpec(EventEventSpec s) => new
    {
        s.Id, s.EventNo, s.CTECode, s.KDECode, s.NetworkID, s.KDEValue, s.KDEValueKeys,
        s.EventStatusSpec, s.LogLUDTimeUTC, s.LogLUBy, s.ELTSEventId, s.ELTSEventSpecId,
        s.KDEDesc, s.FlagOSOrgView, s.FlagQuery, s.mkde_DataType, s.mkde_RefNoList,
        s.mkde_FlagList, s.ctekde_FlagKey
    };

    [HttpGet("events")]
    public async Task<IActionResult> Events([FromQuery] string? eventNo, [FromQuery] string? cteCode)
    {
        var q = db.EventEvents.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(eventNo))
        {
            var en = eventNo.Trim();
            q = q.Where(x => x.EventNo == en);
        }
        if (!string.IsNullOrWhiteSpace(cteCode))
        {
            var cc = cteCode.Trim();
            q = q.Where(x => x.CTECode == cc);
        }
        var rows = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectEvent));
    }

    [HttpGet("events/{id:int}")]
    public async Task<IActionResult> GetEvent(int id)
    {
        var m = await db.EventEvents.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound(new { errorCode = "ErridInBrand.Event_Event_CheckDB_EventNotFound" });
        var specs = await db.EventEventSpecs.AsNoTracking().Where(s => s.EventNo == m.EventNo).OrderBy(s => s.Id).ToListAsync();
        return Ok(new { master = ProjectEvent(m), specs = specs.Select(ProjectEventSpec) });
    }

    [HttpPost("events")]
    public async Task<IActionResult> SaveEvent([FromBody] EventSaveRequest req)
        => FromBiz(await biz.SaveEventAsync(req, "api"), r => new { master = ProjectEvent(r.Master), specs = r.Specs.Select(ProjectEventSpec) });

    [HttpPut("events/{id:int}")]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventUpdatePatch patch)
        => FromBiz(await biz.UpdateEventAsync(id, patch, "api"), r => new { master = ProjectEvent(r.Master), specs = r.Specs.Select(ProjectEventSpec) });

    [HttpDelete("events/{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id)
        => FromBiz(await biz.DeleteEventAsync(id), ok => new { ok });

    [HttpGet("glns")]
    public async Task<IActionResult> Glns()
        => Ok(await db.MstGlns.AsNoTracking().OrderBy(x => x.GLNCode).ToListAsync());

    [HttpPost("glns")]
    public async Task<IActionResult> CreateGln([FromBody] MstGln input)
        => FromBiz(await biz.CreateGlnAsync(input, "api"), x => x);

    // ── 4/12 Reports & 7/12 FindtempType & 5,9,10,11,12 ModalCommon APIs ───
    [HttpGet("reports/inventory-balance")]
    public async Task<IActionResult> ReportInventoryBalance([FromQuery] string? productCode, [FromQuery] string? invCode)
    {
        var q = db.InvInventoryBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            q = q.Where(x => x.ProductCode == pc || x.mp_ProductCodeBase == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var ic = invCode.Trim();
            q = q.Where(x => x.InvCode == ic);
        }
        var balances = await q.AsNoTracking().ToListAsync();
        var products = await db.Products.AsNoTracking().ToListAsync();
        var grouped = balances
            .GroupBy(b => b.ProductCode)
            .Select(g =>
            {
                var first = g.First();
                var prd = products.FirstOrDefault(p => p.ProductCode == first.ProductCode || p.Code == first.ProductCode);
                var valConvert = first.mp_ValConvert > 0 ? first.mp_ValConvert : (prd?.ValConvert > 0 ? prd.ValConvert : 1m);
                var unitCode = first.mp_UnitCode ?? prd?.UnitCode ?? "CAI";
                var qtyTotal = g.Sum(x => x.QtyTotalOK);
                var qtyAvail = g.Sum(x => x.QtyAvailOK);
                var qtyBlock = g.Sum(x => x.QtyBlockOK);
                return new
                {
                    orgID = first.OrgID ?? "ORG001",
                    invCode = first.InvCode,
                    productCode = first.ProductCode,
                    mp_ProductCodeBase = first.mp_ProductCodeBase ?? prd?.ProductCodeBase ?? first.ProductCode,
                    mp_ProductCodeRoot = first.mp_ProductCodeRoot ?? prd?.ProductCodeRoot ?? first.ProductCode,
                    mp_ProductCodeUser = first.mp_ProductCodeUser ?? prd?.ProductCodeUser ?? prd?.Code,
                    mp_ProductName = first.mp_ProductName ?? prd?.ProductName ?? prd?.Name,
                    mp_ProductNameEN = first.mp_ProductNameEN ?? prd?.ProductNameEN,
                    mp_UnitCode = unitCode,
                    mp_FlagSerial = first.mp_FlagSerial ?? prd?.FlagSerial ?? "0",
                    mp_FlagLot = first.mp_FlagLot ?? prd?.FlagLot ?? "0",
                    mp_ProductType = first.mp_ProductType ?? prd?.ProductType,
                    mp_ValConvert = valConvert,
                    listInvCode = string.Join(",", g.Select(x => x.InvCode).Distinct()),
                    qty = g.Sum(x => x.Qty),
                    valMixBase = g.Sum(x => x.ValMixBase),
                    valMixBaseDesc = g.Sum(x => x.ValMixBaseDesc),
                    valMixBaseAfterDesc = g.Sum(x => x.ValMixBaseAfterDesc),
                    totalValMixBase = g.Sum(x => x.TotalValMixBase),
                    totalValMixBaseDesc = g.Sum(x => x.TotalValMixBaseDesc),
                    totalValMixBaseAfterDesc = g.Sum(x => x.TotalValMixBaseAfterDesc),
                    qtyTotalOK = qtyTotal,
                    qtyAvailOK = qtyAvail,
                    qtyBlockOK = qtyBlock,
                    upInv = first.UPInv,
                    totalValInv = g.Sum(x => x.TotalValInv)
                };
            })
            .OrderBy(x => x.mp_ProductCodeUser)
            .ToList();
        return Ok(grouped);
    }

    [HttpGet("trademark-protection/find-temp-type")]
    public async Task<IActionResult> FindTempTypeApi([FromQuery] string? temtype)
    {
        var q = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(temtype))
        {
            var tt = temtype.Trim();
            q = q.Where(x => x.TempType == tt);
        }
        var rows = await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectPrintTemp));
    }

    [HttpGet("modal/combo")]
    public async Task<IActionResult> ModalComboApi([FromQuery] string? productCode, [FromQuery] decimal qtyCombo = 1)
    {
        if (qtyCombo <= 0) qtyCombo = 1;
        var bq = db.PrdBoms.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            bq = bq.Where(x => x.ProductCodeParent == pc);
        }
        var boms = await bq.OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        var balances = await db.InvInventoryBalances.AsNoTracking().ToListAsync();
        var result = boms.Select(b =>
        {
            var stock = balances.Where(x => x.ProductCode == b.ProductCode).OrderByDescending(x => x.QtyTotalOK).ToList();
            var top = stock.FirstOrDefault();
            return new
            {
                b.Id, b.ProductCodeParent, b.ProductCode, b.mp_ProductCodeUser, b.mp_ProductName, b.mp_UnitCode,
                b.Qty, qtyInCombo = b.Qty * qtyCombo, b.mp_UPSell,
                qtyTotalOKMax = top?.QtyTotalOK ?? 0m,
                invCodeMax = top?.InvCode ?? "",
                locations = stock.Select(s => new { s.InvCode, s.QtyTotalOK, s.QtyAvailOK })
            };
        });
        return Ok(result);
    }

    [HttpGet("modal/customers")]
    public async Task<IActionResult> ModalCustomers([FromQuery] string? customerkey)
    {
        var q = db.Customers.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(customerkey))
        {
            var pat = $"%{customerkey.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerCode, pat) || EF.Functions.Like(x.CustomerName, pat));
        }
        var rows = await q.OrderBy(x => x.CustomerCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(c => new { c.Id, c.CustomerCodeSys, c.CustomerCode, c.CustomerName, c.CustomerAddress, c.ContactName, c.ContactPhone }));
    }

    [HttpGet("modal/inventories")]
    public async Task<IActionResult> ModalInventories([FromQuery] string? invoutSearch)
    {
        var q = db.MstInventories.AsNoTracking().Where(x => x.FlagActive == "1" && x.FlagIn_Out == "1");
        if (!string.IsNullOrWhiteSpace(invoutSearch))
        {
            var kw = invoutSearch.Trim();
            var pat = $"%{kw}%";
            q = q.Where(x => x.InvCode == kw || EF.Functions.Like(x.InvName, pat));
        }
        var rows = await q.OrderBy(x => x.InvCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(i => new { i.Id, i.InvCode, i.InvName, i.InvBUPattern, i.InvAddress }));
    }

    [HttpGet("modal/products")]
    public async Task<IActionResult> ModalProducts([FromQuery] string? productkey, [FromQuery] string? productcodeuser)
    {
        var q = db.Products.AsNoTracking().Where(x => x.FlagActive == "1" && x.FlagSell == "1" && (x.ProductType == "PRODUCT" || x.ProductType == "COMBO"));
        if (!string.IsNullOrWhiteSpace(productcodeuser))
        {
            var pcu = productcodeuser.Trim();
            q = q.Where(x => x.ProductCodeUser == pcu);
        }
        if (!string.IsNullOrWhiteSpace(productkey))
        {
            var pat = $"%{productkey.Trim()}%";
            q = q.Where(x => (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat))
                          || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat))
                          || EF.Functions.Like(x.Code, pat)
                          || EF.Functions.Like(x.Name, pat));
        }
        var rows = await q.OrderBy(x => x.Code).AsNoTracking().ToListAsync();
        return Ok(rows.Select(p => new
        {
            p.Id, p.ProductCode, p.ProductCodeBase, p.ProductCodeRoot, p.ValConvert,
            ProductCodeUser = p.ProductCodeUser ?? p.Code,
            ProductName = p.ProductName ?? p.Name,
            p.UnitCode, p.UPSell,
            FlagCombo = p.ProductType == "COMBO" ? "1" : "0",
            p.FlagSerial, p.FlagLot
        }));
    }
}
