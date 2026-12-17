using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

[Authorize]
public partial class ApiV1Controller
{
    // ── 1/12: EmailContent/DatHangThanhCong ─────────────────────────────────
    [HttpGet("email-content/dat-hang-thanh-cong")]
    public async Task<IActionResult> EmailDatHangThanhCong([FromQuery] string? orderSRNoSys)
    {
        var q = db.OrdOrderTemps.AsNoTracking().AsQueryable();
        OrdOrderTemp? order;
        if (!string.IsNullOrWhiteSpace(orderSRNoSys))
        {
            var code = orderSRNoSys.Trim();
            order = await q.FirstOrDefaultAsync(x => x.OrderSRNoSys == code);
        }
        else
        {
            order = await q.OrderByDescending(x => x.Id).FirstOrDefaultAsync();
        }
        if (order == null)
            return NotFound(new { errorCode = "ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound" });

        var details = await db.OrdOrderTempDtls.AsNoTracking()
            .Where(d => d.OrderSRNoSys == order.OrderSRNoSys)
            .OrderBy(d => d.Id)
            .ToListAsync();
        var cust = !string.IsNullOrWhiteSpace(order.CustomerCodeSys)
            ? await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerCodeSys == order.CustomerCodeSys)
            : null;
        return Ok(new
        {
            orderSRNoSys = order.OrderSRNoSys,
            orderNo = order.OrderNo,
            customerName = cust?.Org_NNTFullName ?? order.CustomerName,
            orgName = cust?.Network_NNTFullName ?? order.CustomerName,
            address = cust?.CustomerAddress ?? "",
            mst = cust?.MST ?? order.ct_MST ?? "",
            contactName = order.CustomerContactName ?? cust?.ContactName ?? "",
            contactPhone = order.CustomerContactPhone ?? cust?.ContactPhone ?? "",
            contactEmail = cust?.ContactEmail ?? cust?.InvoiceEmailSend ?? "",
            totalValOrderApprAfterDiffer = order.TotalValOrderApprAfterDiffer,
            details = details.Select(d => new
            {
                d.Id, d.ProductCode, d.ProductName, d.UnitCode, d.UnitName,
                d.QtyOrd, d.QtyAppr, d.UPActual, d.TPApprAfterDiffer
            })
        });
    }

    // ── 2/12: Import/ImportErrorData ────────────────────────────────────────
    private static object ProjectImportErr(DvpInvStampUserImportErr x) => new
    {
        x.Id, x.IF_SUIENo, x.NetworkID, x.OrgID, x.ImportDTime,
        x.Qty, x.FlagActive, x.LogLUDTime, x.LogLUBy, x.Remark
    };

    private static object ProjectImportErrDtl(DvpInvStampUserImportErrDtl d) => new
    {
        d.Id, d.IF_SUIENo, d.IDNo_User, d.IDNo_UserRemark,
        d.NetworkID, d.OrgID, d.FlagActive, d.LogLUDTime, d.LogLUBy
    };

    [HttpGet("import-error-data")]
    public async Task<IActionResult> ImportErrorDataList([FromQuery] string? ifSuieNo, [FromQuery] string? q)
    {
        var query = db.DvpInvStampUserImportErrs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifSuieNo))
        {
            var code = ifSuieNo.Trim();
            query = query.Where(x => x.IF_SUIENo == code);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_SUIENo, pat)
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectImportErr));
    }

    [HttpGet("import-error-data/{id:int}")]
    public async Task<IActionResult> GetImportErrorData(int id)
    {
        var row = await db.DvpInvStampUserImportErrs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return NotFound(new { errorCode = "ErridInBrand.Inv_StampUserImportErr_CheckDB_StampUserErrorNoNotFound" });
        var dtls = await db.DvpInvStampUserImportErrDtls.AsNoTracking()
            .Where(d => d.IF_SUIENo == row.IF_SUIENo)
            .OrderBy(d => d.Id)
            .ToListAsync();
        return Ok(new { master = ProjectImportErr(row), details = dtls.Select(ProjectImportErrDtl) });
    }

    [HttpPost("import-error-data")]
    public async Task<IActionResult> CreateImportErrorData([FromBody] StampImportErrSaveRequest req)
        => FromBiz(await biz.SaveStampUserImportErrAsync(req, "api"), r => new
        {
            master = ProjectImportErr(r.Master),
            details = r.Details.Select(ProjectImportErrDtl)
        });

    [HttpPut("import-error-data/{id:int}")]
    public async Task<IActionResult> UpdateImportErrorData(int id, [FromBody] StampImportErrPatch patch)
        => FromBiz(await biz.UpdateStampUserImportErrAsync(id, patch, "api"), ProjectImportErr);

    [HttpDelete("import-error-data/{id:int}")]
    public async Task<IActionResult> DeleteImportErrorData(int id)
        => FromBiz(await biz.DeleteStampUserImportErrAsync(id), ok => new { ok });

    // ── 3/12: InvF_InventoryOut/Info_InvF_InventoryOut ──────────────────────
    [HttpGet("invf-inventory-out/{ifInvOutNo}/info")]
    public async Task<IActionResult> InfoInvFInventoryOut(string ifInvOutNo)
    {
        var code = (ifInvOutNo ?? "").Trim();
        var row = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == code);
        if (row == null)
            return NotFound(new { errorCode = "ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound" });
        return Ok(new
        {
            row.Id, row.IF_InvOutNo, row.IF_InvOutNo_User, row.NetworkID, row.OrgID,
            row.InvOutType, row.miot_InvOutTypeName, row.InvCodeOut, row.mii_InvName,
            row.InvOutDTime, row.CustomerCode, row.mct_CustomerCode, row.mct_CustomerCodeSys,
            row.mct_CustomerName, row.AreaCode, row.InfoJson,
            row.CreateDTime, row.CreateDTimeUTC, row.CreateBy,
            row.LUDTime, row.LUDTimeUTC, row.LUBy,
            row.ApprDTime, row.ApprDTimeUTC, row.ApprBy,
            row.CancelDTime, row.CancelBy,
            row.IF_InvOutStatus, row.Remark, row.LogLUDTime, row.LogLUDTimeUTC, row.LogLUBy
        });
    }

    // ── 4/12: InvF_InventoryOut/Lo (BalanceLot + OutInstLot) ────────────────
    private static object ProjectBalanceLot(InvInventoryBalanceLot x) => new
    {
        x.Id, x.OrgID, x.InvCode, x.ProductCode, x.ProductLotNo, x.NetworkID,
        x.QtyTotalOK, x.QtyBlockOK, x.QtyAvailOK,
        x.QtyTotalNG, x.QtyBlockNG, x.QtyAvailNG,
        x.ProductionDate, x.ExpiredDate, x.ValDateExpired,
        x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectOutInstLot(InvFInventoryOutInstLot x) => new
    {
        x.Id, x.OrgID, x.IF_InvOutNo, x.InvCodeOutActual, x.ProductCodeRoot,
        x.ProductCode, x.ProductLotNo, x.NetworkID,
        x.Qty, x.ExpiredDate, x.ProductionDate, x.IF_InvOutILStatus,
        x.LogLUDTimeUTC, x.LogLUBy, x.QtyInv, x.ValConvert
    };

    [HttpGet("inv-balance-lots")]
    public async Task<IActionResult> BalanceLots([FromQuery] string? productCode, [FromQuery] string? invCode, [FromQuery] string? productLotNo)
    {
        var q = db.InvInventoryBalanceLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode)) { var pc = productCode.Trim(); q = q.Where(x => x.ProductCode == pc); }
        if (!string.IsNullOrWhiteSpace(invCode)) { var ic = invCode.Trim(); q = q.Where(x => x.InvCode == ic); }
        if (!string.IsNullOrWhiteSpace(productLotNo)) { var pat = $"%{productLotNo.Trim()}%"; q = q.Where(x => EF.Functions.Like(x.ProductLotNo, pat)); }
        var rows = await q.OrderBy(x => x.InvCode).ThenBy(x => x.ProductLotNo).ToListAsync();
        return Ok(rows.Select(ProjectBalanceLot));
    }

    [HttpPost("inv-balance-lots")]
    public async Task<IActionResult> UpsertBalanceLot([FromBody] InvInventoryBalanceLot input)
        => FromBiz(await biz.UpsertBalanceLotAsync(input, "api"), ProjectBalanceLot);

    [HttpPut("inv-balance-lots/{id:int}")]
    public async Task<IActionResult> UpdateBalanceLot(int id, [FromBody] InvBalanceLotPatch patch)
        => FromBiz(await biz.UpdateBalanceLotAsync(id, patch, "api"), ProjectBalanceLot);

    [HttpGet("inv-out-lots")]
    public async Task<IActionResult> OutInstLots([FromQuery] string? ifInvOutNo, [FromQuery] string? productCode)
    {
        var q = db.InvFInventoryOutInstLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo)) { var no = ifInvOutNo.Trim(); q = q.Where(x => x.IF_InvOutNo == no); }
        if (!string.IsNullOrWhiteSpace(productCode)) { var pc = productCode.Trim(); q = q.Where(x => x.ProductCode == pc || x.ProductCodeRoot == pc); }
        var rows = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectOutInstLot));
    }

    [HttpPost("inv-out-lots/save")]
    public async Task<IActionResult> SaveOutInstLots([FromBody] InvOutInstLotSaveRequest req)
        => FromBiz(await biz.SaveInventoryOutInstLotsAsync(req, "api"), rows => rows.Select(ProjectOutInstLot));

    [HttpDelete("inv-out-lots/{id:int}")]
    public async Task<IActionResult> DeleteOutInstLot(int id)
        => FromBiz(await biz.DeleteInventoryOutInstLotAsync(id), ok => new { ok });

    // ── 5/12: Load_Table_InvF_InventoryOutDtlExportCross ────────────────────
    private static object ProjectOutCover(InvFInventoryOutCover x) => new
    {
        x.Id, x.OrgID, x.IF_InvOutNo, x.InvCodeOutActual, x.ProductCodeRoot, x.NetworkID,
        x.Qty, x.UPOut, x.UPOutDesc, x.ValOut, x.ValOutDesc, x.ValOutAfterDesc,
        x.UnitCode, x.IF_InvOutStatusDtl, x.Remark, x.LogLUDTimeUTC, x.LogLUBy,
        x.FlagLot, x.FlagSerial, x.ValConvert, x.ProductType,
        x.mp_root_ProductCodeBase, x.mp_root_ProductName, x.mp_root_ProductCodeUser,
        x.ListInvCodeOutActual, x.ListInvNameOutActual, x.QtyInv, x.QtyTotolOK
    };

    private static object ProjectOutSerial(InvFInventoryOutInstSerial x) => new
    {
        x.Id, x.OrgID, x.IF_InvOutNo, x.InvCodeOutActual, x.ProductCodeRoot,
        x.ProductCode, x.SerialNo, x.NetworkID, x.ProductLotNo,
        x.IF_InvOutISStatus, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("inv-out-export-cross")]
    public async Task<IActionResult> ExportCrossGet([FromQuery] string? ifInvOutNo)
    {
        var cq = db.InvFInventoryOutCovers.AsNoTracking().AsQueryable();
        var lq = db.InvFInventoryOutInstLots.AsNoTracking().AsQueryable();
        var sq = db.InvFInventoryOutInstSerials.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            cq = cq.Where(x => x.IF_InvOutNo == no);
            lq = lq.Where(x => x.IF_InvOutNo == no);
            sq = sq.Where(x => x.IF_InvOutNo == no);
        }
        var covers = await cq.OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        var lots = await lq.OrderBy(x => x.Id).ToListAsync();
        var serials = await sq.OrderBy(x => x.Id).ToListAsync();
        return Ok(new
        {
            covers = covers.Select(ProjectOutCover),
            lots = lots.Select(ProjectOutInstLot),
            serials = serials.Select(ProjectOutSerial)
        });
    }

    [HttpPost("inv-out-export-cross/save")]
    public async Task<IActionResult> ExportCrossSave([FromBody] InvOutExportCrossSaveRequest req)
        => FromBiz(await biz.SaveExportCrossAsync(req, "api"), r => new
        {
            if_InvOutNo = r.Master.IF_InvOutNo,
            totalValOut = r.Master.TotalValOut,
            totalValOutAfterDesc = r.Master.TotalValOutAfterDesc,
            covers = r.Covers.Select(ProjectOutCover),
            lots = r.Lots.Select(ProjectOutInstLot),
            serials = r.Serials.Select(ProjectOutSerial)
        });

    [HttpPut("inv-out-covers/{id:int}")]
    public async Task<IActionResult> UpdateOutCover(int id, [FromBody] InvOutCoverPatch patch)
        => FromBiz(await biz.UpdateOutCoverAsync(id, patch, "api"), ProjectOutCover);

    // ── 6/12: LoadAreaByCustomer (Map_CustomerAndArea) ──────────────────────
    private static object ProjectMapCustomerArea(MapCustomerAndArea x) => new
    {
        x.Id, x.CustomerCodeSys, x.OrgID, x.MarketAreaCode, x.NetworkID,
        x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy,
        x.mma_MarketAreaCode, x.mma_MarketAreaName
    };

    [HttpGet("map-customer-areas")]
    public async Task<IActionResult> MapCustomerAreas([FromQuery] string? customerCodeSys)
    {
        var q = db.MapCustomerAndAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerCodeSys))
        {
            var c = customerCodeSys.Trim();
            q = q.Where(x => x.CustomerCodeSys == c);
        }
        var rows = await q.OrderBy(x => x.CustomerCodeSys).ThenBy(x => x.MarketAreaCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectMapCustomerArea));
    }

    [HttpPost("map-customer-areas")]
    public async Task<IActionResult> UpsertMapCustomerArea([FromBody] MapCustomerAndArea input)
        => FromBiz(await biz.UpsertMapCustomerAndAreaAsync(input, "api"), ProjectMapCustomerArea);

    [HttpPut("map-customer-areas/{id:int}")]
    public async Task<IActionResult> UpdateMapCustomerArea(int id, [FromBody] MapCustomerAreaPatch patch)
        => FromBiz(await biz.UpdateMapCustomerAndAreaAsync(id, patch, "api"), ProjectMapCustomerArea);

    [HttpDelete("map-customer-areas/{id:int}")]
    public async Task<IActionResult> DeleteMapCustomerArea(int id)
        => FromBiz(await biz.DeleteMapCustomerAndAreaAsync(id), ok => new { ok });

    // ── 7/12: Mst_Product/LoadData ──────────────────────────────────────────
    [HttpGet("products/load-data")]
    public async Task<IActionResult> LoadDataProductApi([FromQuery] string? prcode)
    {
        var pq = db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(prcode))
        {
            var code = prcode.Trim();
            pq = pq.Where(p => p.ProductCode == code || p.ProductCodeBase == code || p.Code == code);
        }
        var all = await pq.OrderBy(p => p.Code).AsNoTracking().ToListAsync();
        var bases = all.Where(p => p.ProductLevelSys != "L2PRD").ToList();
        var level2 = all.Where(p => p.ProductLevelSys == "L2PRD").ToList();
        var attrs = await db.PrdAttributes.AsNoTracking().Where(a => a.FlagActive == "1").ToListAsync();
        return Ok(new
        {
            lstPrdBase = bases.Select(ProjectProduct),
            lstPrdLevel2 = level2.Select(ProjectProduct),
            lstAttributeBase = attrs.Select(a => new
            {
                a.Id, a.OrgID, a.ProductCode, a.AttributeCode, a.NetworkID, a.AttributeValue, a.FlagActive, a.LogLUDTimeUTC, a.LogLUBy
            })
        });
    }

    // ── 8/12: Mst_LoyaltyProgram/LoadDataMst_Product ────────────────────────
    private static object ProjectLoyaltyProgram(MstLoyaltyProgram x) => new
    {
        x.Id, x.ProgramNoSys, x.NetworkID, x.OrgID, x.ProgramNo, x.ProgramName,
        x.EffDateProgramStart, x.EffDateProgramEnd, x.EffDatePointStart, x.EffDatePointEnd,
        x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy, x.FlagActive, x.Remark,
        x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectLoyaltyDtl(MstLoyaltyProgramDtl x) => new
    {
        x.Id, x.OrgID, x.ProgramNoSys, x.NetworkID, x.OrgID_PDG, x.ProductGrpCode,
        x.OrgID_PD, x.ProductCode, x.ValPoint, x.ValeTEMCoin, x.FlagActive, x.Remark,
        x.LogLUDTimeUTC, x.LogLUBy, x.md_ProductName, x.md_ProductCodeUser, x.ProductCodeUser, x.ProductName
    };

    [HttpGet("loyalty-programs")]
    public async Task<IActionResult> LoyaltyPrograms([FromQuery] string? programNoSys, [FromQuery] string? q)
    {
        var query = db.MstLoyaltyPrograms.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(programNoSys))
        {
            var code = programNoSys.Trim();
            query = query.Where(x => x.ProgramNoSys == code);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProgramNo, pat) || EF.Functions.Like(x.ProgramName, pat));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectLoyaltyProgram));
    }

    [HttpGet("loyalty-programs/{id:int}")]
    public async Task<IActionResult> GetLoyaltyProgram(int id)
    {
        var row = await db.MstLoyaltyPrograms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return NotFound(new { errorCode = "ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound" });
        var dtls = await db.MstLoyaltyProgramDtls.AsNoTracking()
            .Where(d => d.ProgramNoSys == row.ProgramNoSys)
            .OrderBy(d => d.Id)
            .ToListAsync();
        return Ok(new { master = ProjectLoyaltyProgram(row), details = dtls.Select(ProjectLoyaltyDtl) });
    }

    [HttpPost("loyalty-programs")]
    public async Task<IActionResult> SaveLoyaltyProgram([FromBody] LoyaltyProgramSaveRequest req)
        => FromBiz(await biz.SaveLoyaltyProgramAsync(req, "api"), r => new
        {
            master = ProjectLoyaltyProgram(r.Master),
            details = r.Details.Select(ProjectLoyaltyDtl)
        });

    [HttpPut("loyalty-programs/{id:int}")]
    public async Task<IActionResult> UpdateLoyaltyProgram(int id, [FromBody] LoyaltyProgramPatch patch)
        => FromBiz(await biz.UpdateLoyaltyProgramAsync(id, patch, "api"), ProjectLoyaltyProgram);

    [HttpGet("loyalty-programs/products")]
    public async Task<IActionResult> LoyaltyProgramProducts([FromQuery] string? productcodePU, [FromQuery] string? productgroupcodePU)
    {
        var q = db.Products.AsNoTracking().Where(p => p.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(productcodePU))
        {
            var pat = $"%{productcodePU.Trim()}%";
            q = q.Where(p => EF.Functions.Like(p.Code, pat)
                          || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                          || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productgroupcodePU))
        {
            var grp = productgroupcodePU.Trim();
            q = q.Where(p => p.ProductGrpCode == grp);
        }
        var rows = await q.OrderBy(p => p.Code).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectProduct));
    }

    // ── 9/12..12/12: Mst_Area, Mst_Customer, Mst_CustomerGroup, Mst_CustomerSource ──
    private static object ProjectArea(MstArea x) => new
    {
        x.Id, x.OrgID, x.AreaCode, x.NetworkID, x.AreaCodeUser, x.AreaCodeParent,
        x.AreaBUCode, x.AreaBUPattern, x.AreaLevel, x.AreaName, x.AreaDesc,
        x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectCustomerGroup(MstCustomerGroup x) => new
    {
        x.Id, x.OrgID, x.CustomerGrpCode, x.NetworkID, x.CustomerGrpCodeParent,
        x.CustomerGrpBUCode, x.CustomerGrpBUPattern, x.CustomerGrpLevel,
        x.CustomerGrpName, x.CustomerGrpDesc, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectCustomerSource(MstCustomerSource x) => new
    {
        x.Id, x.OrgID, x.CustomerSourceCode, x.NetworkID, x.CustomerSourceCodeParent,
        x.CustomerSourceBUCode, x.CustomerSourceBUPattern, x.CustomerSourceLevel,
        x.CustomerSourceName, x.CustomerSourceDesc, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("areas")]
    public async Task<IActionResult> Areas([FromQuery] string? areaCode, [FromQuery] string? q)
    {
        var query = db.MstAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(areaCode)) { var c = areaCode.Trim(); query = query.Where(x => x.AreaCode == c); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.AreaCode, pat) || EF.Functions.Like(x.AreaName, pat));
        }
        var list = await query.OrderBy(x => x.AreaLevel).ThenBy(x => x.AreaCode).AsNoTracking().ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(list, x => x.AreaCode, x => x.AreaCodeParent, x => x.AreaName);
        return Ok(tree.Select(n => new { item = ProjectArea(n.Item), hLevel = n.HLevel, hlevelTitle = n.HlevelTitle }));
    }

    [HttpPost("areas")]
    public async Task<IActionResult> CreateAreaApi([FromBody] MstArea input)
        => FromBiz(await biz.CreateAreaAsync(input, "api"), ProjectArea);

    [HttpPut("areas/{id:int}")]
    public async Task<IActionResult> UpdateAreaApi(int id, [FromBody] MstAreaPatch patch)
        => FromBiz(await biz.UpdateAreaAsync(id, patch, "api"), ProjectArea);

    [HttpDelete("areas/{id:int}")]
    public async Task<IActionResult> DeleteAreaApi(int id)
        => FromBiz(await biz.DeleteAreaAsync(id), ok => new { ok });

    [HttpGet("customer-groups")]
    public async Task<IActionResult> CustomerGroups([FromQuery] string? customerGrpCode, [FromQuery] string? q)
    {
        var query = db.MstCustomerGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerGrpCode)) { var c = customerGrpCode.Trim(); query = query.Where(x => x.CustomerGrpCode == c); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerGrpCode, pat) || EF.Functions.Like(x.CustomerGrpName, pat));
        }
        var list = await query.OrderBy(x => x.CustomerGrpLevel).ThenBy(x => x.CustomerGrpCode).AsNoTracking().ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(list, x => x.CustomerGrpCode, x => x.CustomerGrpCodeParent, x => x.CustomerGrpName);
        return Ok(tree.Select(n => new { item = ProjectCustomerGroup(n.Item), hLevel = n.HLevel, hlevelTitle = n.HlevelTitle }));
    }

    [HttpPost("customer-groups")]
    public async Task<IActionResult> CreateCustomerGroupApi([FromBody] MstCustomerGroup input)
        => FromBiz(await biz.CreateCustomerGroupAsync(input, "api"), ProjectCustomerGroup);

    [HttpPut("customer-groups/{id:int}")]
    public async Task<IActionResult> UpdateCustomerGroupApi(int id, [FromBody] MstCustomerGroupPatch patch)
        => FromBiz(await biz.UpdateCustomerGroupAsync(id, patch, "api"), ProjectCustomerGroup);

    [HttpDelete("customer-groups/{id:int}")]
    public async Task<IActionResult> DeleteCustomerGroupApi(int id)
        => FromBiz(await biz.DeleteCustomerGroupAsync(id), ok => new { ok });

    [HttpGet("customer-sources")]
    public async Task<IActionResult> CustomerSources([FromQuery] string? customerSourceCode, [FromQuery] string? q)
    {
        var query = db.MstCustomerSources.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerSourceCode)) { var c = customerSourceCode.Trim(); query = query.Where(x => x.CustomerSourceCode == c); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerSourceCode, pat) || EF.Functions.Like(x.CustomerSourceName, pat));
        }
        var list = await query.OrderBy(x => x.CustomerSourceLevel).ThenBy(x => x.CustomerSourceCode).AsNoTracking().ToListAsync();
        var tree = InBrandBizService.BuildSafeTree(list, x => x.CustomerSourceCode, x => x.CustomerSourceCodeParent, x => x.CustomerSourceName);
        return Ok(tree.Select(n => new { item = ProjectCustomerSource(n.Item), hLevel = n.HLevel, hlevelTitle = n.HlevelTitle }));
    }

    [HttpPost("customer-sources")]
    public async Task<IActionResult> CreateCustomerSourceApi([FromBody] MstCustomerSource input)
        => FromBiz(await biz.CreateCustomerSourceAsync(input, "api"), ProjectCustomerSource);

    [HttpPut("customer-sources/{id:int}")]
    public async Task<IActionResult> UpdateCustomerSourceApi(int id, [FromBody] MstCustomerSourcePatch patch)
        => FromBiz(await biz.UpdateCustomerSourceAsync(id, patch, "api"), ProjectCustomerSource);

    [HttpDelete("customer-sources/{id:int}")]
    public async Task<IActionResult> DeleteCustomerSourceApi(int id)
        => FromBiz(await biz.DeleteCustomerSourceAsync(id), ok => new { ok });
}
