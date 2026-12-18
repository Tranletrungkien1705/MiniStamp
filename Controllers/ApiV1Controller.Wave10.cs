using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 10 API ENDPOINTS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════
[Authorize]
public partial class ApiV1Controller
{
    // ── 1/12: Import/MappingInfoData (DVP_Inv_StampUser + DVP_Inv_StampUserDtl) ──
    private static object ProjectStampUserMapping(DvpInvStampUser x) => new
    {
        x.Id, x.IF_SUINo, x.NetworkID, x.OrgID, x.ImportDTime,
        x.FlagActive, x.LogLUDTime, x.LogLUBy, x.Remark
    };

    private static object ProjectStampUserMappingDtl(DvpInvStampUserDtl d) => new
    {
        d.Id, d.IF_SUINo, d.IDNo_User, d.IDNo_UserRemark,
        d.NetworkID, d.OrgID, d.ImportDTime, d.FlagActive, d.LogLUDTime, d.LogLUBy
    };

    [HttpGet("mapping-info-data")]
    public async Task<IActionResult> MappingInfoDataList([FromQuery] string? ifSuiNo, [FromQuery] string? q)
    {
        var query = db.DvpInvStampUsers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifSuiNo))
        {
            var no = ifSuiNo.Trim();
            query = query.Where(x => x.IF_SUINo == no);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_SUINo, pat)
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectStampUserMapping));
    }

    [HttpGet("mapping-info-data/{id:int}")]
    public async Task<IActionResult> MappingInfoDataDetail(int id)
    {
        var m = await db.DvpInvStampUsers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null)
            return NotFound(new { errorCode = "ErridInBrand.Inv_StampUser_CheckDB_StampUserNoNotFound" });
        var dtls = await db.DvpInvStampUserDtls.AsNoTracking().Where(d => d.IF_SUINo == m.IF_SUINo).OrderBy(d => d.Id).ToListAsync();
        return Ok(new { master = ProjectStampUserMapping(m), details = dtls.Select(ProjectStampUserMappingDtl) });
    }

    [HttpPost("mapping-info-data")]
    public async Task<IActionResult> MappingInfoDataSave([FromBody] StampUserMappingSaveRequest req)
        => FromBiz(await biz.SaveStampUserMappingAsync(req, "api"), r => new
        {
            master = ProjectStampUserMapping(r.Master),
            details = r.Details.Select(ProjectStampUserMappingDtl)
        });

    [HttpPut("mapping-info-data/{id:int}")]
    public async Task<IActionResult> MappingInfoDataUpdate(int id, [FromBody] StampUserMappingPatch patch)
        => FromBiz(await biz.UpdateStampUserMappingAsync(id, patch, "api"), ProjectStampUserMapping);

    [HttpDelete("mapping-info-data/{id:int}")]
    public async Task<IActionResult> MappingInfoDataDelete(int id)
        => FromBiz(await biz.DeleteStampUserMappingAsync(id), ok => new { ok });

    // ── 2/12: InvF_InventoryOut/lstHangHoaXacThuc (InvF_InventoryOutQR) ──────
    private static object ProjectOutQr(InvFInventoryOutQR x) => new
    {
        x.Id, x.IF_InvOutNo, x.OrgID, x.IF_InvInNo, x.QRCode, x.NetworkID,
        x.ProductCode, x.BoxNo, x.CanNo, x.QRType, x.LogLUDTimeUTC, x.LogLUBy,
        x.mp_ProductCodeUser, x.mp_ProductName
    };

    [HttpGet("inv-out-qrs")]
    public async Task<IActionResult> InvOutQrs([FromQuery] string? ifInvOutNo, [FromQuery] string? productCode, [FromQuery] string? qrType, [FromQuery] string? q)
    {
        var query = db.InvFInventoryOutQRs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            query = query.Where(x => x.IF_InvOutNo == no);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            query = query.Where(x => x.ProductCode == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(qrType))
        {
            var qt = qrType.Trim().ToUpperInvariant();
            query = query.Where(x => x.QRType == qt);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.QRCode, pat)
                                  || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat))
                                  || (x.BoxNo != null && EF.Functions.Like(x.BoxNo, pat))
                                  || (x.CanNo != null && EF.Functions.Like(x.CanNo, pat)));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectOutQr));
    }

    [HttpPost("inv-out-qrs/save")]
    public async Task<IActionResult> SaveInvOutQrs([FromBody] InvOutQrBatchSaveRequest req)
        => FromBiz(await biz.SaveInventoryOutQRsAsync(req, "api"), rows => rows.Select(ProjectOutQr));

    [HttpPut("inv-out-qrs/{id:int}")]
    public async Task<IActionResult> UpdateInvOutQr(int id, [FromBody] InvOutQrPatch patch)
        => FromBiz(await biz.UpdateInventoryOutQRAsync(id, patch, "api"), ProjectOutQr);

    [HttpDelete("inv-out-qrs/{id:int}")]
    public async Task<IActionResult> DeleteInvOutQr(int id)
        => FromBiz(await biz.DeleteInventoryOutQRWave10Async(id), ok => new { ok });

    // ── 3/12: InvF_InventoryOut/showOptionProductInOrder ─────────────────────
    private static object ProjectOrderSummaryProduct(RptOrderSummaryTotalProductForInv x) => new
    {
        x.Id, x.OrderNoSys, x.OrderNo, x.OrderType, x.OrgID, x.ProductCode,
        x.QtyInvOutAvail, x.CustomerCodeSys, x.QtyAppr, x.ProductCodeUser,
        x.ProductName, x.ProductCodeBase, x.ProductCodeRoot,
        x.FlagLo, x.FlagCombo, x.FlagSerial, x.UnitCode, x.UPSell, x.ValConvert, x.QtyTotalOK
    };

    [HttpGet("order-summary-products")]
    public async Task<IActionResult> OrderSummaryProducts([FromQuery] string? orderNoSys, [FromQuery] string? customerCodeSys, [FromQuery] string? q)
    {
        var query = db.RptOrderSummaryTotalProductForInvs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderNoSys))
        {
            var no = orderNoSys.Trim();
            query = query.Where(x => x.OrderNoSys == no || x.OrderNo == no);
        }
        if (!string.IsNullOrWhiteSpace(customerCodeSys))
        {
            var c = customerCodeSys.Trim();
            query = query.Where(x => x.CustomerCodeSys == c);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCode, pat)
                                  || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat))
                                  || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat)));
        }
        var rows = await query.OrderBy(x => x.OrderNoSys).ThenBy(x => x.ProductCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectOrderSummaryProduct));
    }

    [HttpPost("order-summary-products")]
    public async Task<IActionResult> UpsertOrderSummaryProduct([FromBody] RptOrderSummaryTotalProductForInv input)
        => FromBiz(await biz.UpsertOrderSummaryProductAsync(input, "api"), ProjectOrderSummaryProduct);

    [HttpPut("order-summary-products/{id:int}")]
    public async Task<IActionResult> UpdateOrderSummaryProduct(int id, [FromBody] OrderSummaryProductPatch patch)
        => FromBiz(await biz.UpdateOrderSummaryProductAsync(id, patch, "api"), ProjectOrderSummaryProduct);

    [HttpDelete("order-summary-products/{id:int}")]
    public async Task<IActionResult> DeleteOrderSummaryProduct(int id)
        => FromBiz(await biz.DeleteOrderSummaryProductAsync(id), ok => new { ok });

    // ── 4/12: InvF_InventoryOut/ShowPopupProFile (InvF_InventoryOutAttachFile) ──
    private static object ProjectAttachFile(InvFInventoryOutAttachFile f) => new
    {
        f.Id, f.Idx, f.IF_InvOutNo, f.NetworkID, f.AttachFilePath, f.AttachFileSpec,
        f.FlagIsFilePath, f.AttachFileName, f.AttachFileDesc, f.FlagActive, f.LogLUDTimeUTC, f.LogLUBy
    };

    [HttpGet("inv-out-profiles")]
    public async Task<IActionResult> InvOutProfiles([FromQuery] string? ifInvOutNo)
    {
        var outNo = (ifInvOutNo ?? "").Trim();
        var fq = db.InvFInventoryOutAttachFiles.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(outNo)) fq = fq.Where(f => f.IF_InvOutNo == outNo);
        var files = await fq.OrderBy(f => f.IF_InvOutNo).ThenBy(f => f.Idx).ToListAsync();
        InvFInventoryOut? master = string.IsNullOrWhiteSpace(outNo)
            ? null
            : await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == outNo);
        return Ok(new
        {
            if_InvOutNo = master?.IF_InvOutNo ?? outNo,
            profileStatus = master?.ProfileStatus ?? "",
            remark = master?.Remark ?? "",
            files = files.Select(ProjectAttachFile)
        });
    }

    [HttpPost("inv-out-profiles/save")]
    public async Task<IActionResult> SaveInvOutProfile([FromBody] InvOutProfileSaveRequest req)
        => FromBiz(await biz.SaveOutProfileAsync(req, "api"), r => new
        {
            if_InvOutNo = r.Master.IF_InvOutNo,
            profileStatus = r.Master.ProfileStatus,
            remark = r.Master.Remark,
            files = r.Files.Select(ProjectAttachFile)
        });

    [HttpPut("inv-out-attach-files/{id:int}")]
    public async Task<IActionResult> UpdateAttachFile(int id, [FromBody] OutAttachFilePatch patch)
        => FromBiz(await biz.UpdateOutAttachFileAsync(id, patch, "api"), ProjectAttachFile);

    [HttpDelete("inv-out-attach-files/{id:int}")]
    public async Task<IActionResult> DeleteAttachFile(int id)
        => FromBiz(await biz.DeleteOutAttachFileAsync(id), ok => new { ok });

    // ── 5/12: InvF_InvOut/LoadMst_MarketArea (Mst_MarketArea) ────────────────
    private static object ProjectMarketArea(MstMarketArea x) => new
    {
        x.Id, x.MarketAreaCode, x.OrgID, x.NetworkID, x.MarketAreaName,
        x.MarketAreaType, x.MarketAreaDesc, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("market-areas")]
    public async Task<IActionResult> MarketAreas([FromQuery] string? q, [FromQuery] string? flagActive)
    {
        var query = db.MstMarketAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); query = query.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.MarketAreaCode, pat)
                                  || EF.Functions.Like(x.MarketAreaName, pat)
                                  || (x.MarketAreaDesc != null && EF.Functions.Like(x.MarketAreaDesc, pat)));
        }
        var rows = await query.OrderBy(x => x.MarketAreaCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectMarketArea));
    }

    [HttpPost("market-areas")]
    public async Task<IActionResult> CreateMarketArea([FromBody] MstMarketArea input)
        => FromBiz(await biz.CreateMarketAreaAsync(input, "api"), ProjectMarketArea);

    [HttpPut("market-areas/{id:int}")]
    public async Task<IActionResult> UpdateMarketArea(int id, [FromBody] MarketAreaPatch patch)
        => FromBiz(await biz.UpdateMarketAreaAsync(id, patch, "api"), ProjectMarketArea);

    [HttpDelete("market-areas/{id:int}")]
    public async Task<IActionResult> DeleteMarketArea(int id)
        => FromBiz(await biz.DeleteMarketAreaAsync(id), ok => new { ok });

    // ── 6/12 & 7/12: LoadMst_Province / Mst_District / LoadMst_Ward ──────────
    private static object ProjectProvince(MstProvince x) => new
    {
        x.Id, x.ProvinceCode, x.ProvinceName, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectDistrict(MstDistrict x) => new
    {
        x.Id, x.DistrictCode, x.ProvinceCode, x.DistrictName, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectWard(MstWard x) => new
    {
        x.Id, x.WardCode, x.NetworkID, x.ProvinceCode, x.DistrictCode, x.WardName,
        x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("provinces")]
    public async Task<IActionResult> Provinces([FromQuery] string? q, [FromQuery] string? flagActive)
    {
        var query = db.MstProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); query = query.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProvinceCode, pat) || EF.Functions.Like(x.ProvinceName, pat));
        }
        var rows = await query.OrderBy(x => x.ProvinceCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectProvince));
    }

    [HttpPost("provinces")]
    public async Task<IActionResult> CreateProvince([FromBody] MstProvince input)
        => FromBiz(await biz.CreateProvinceAsync(input, "api"), ProjectProvince);

    [HttpPut("provinces/{id:int}")]
    public async Task<IActionResult> UpdateProvince(int id, [FromBody] ProvincePatch patch)
        => FromBiz(await biz.UpdateProvinceAsync(id, patch, "api"), ProjectProvince);

    [HttpDelete("provinces/{id:int}")]
    public async Task<IActionResult> DeleteProvince(int id)
        => FromBiz(await biz.DeleteProvinceAsync(id), ok => new { ok });

    [HttpGet("districts")]
    public async Task<IActionResult> Districts([FromQuery] string? provinceCode, [FromQuery] string? q)
    {
        var query = db.MstDistricts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var pc = provinceCode.Trim(); query = query.Where(x => x.ProvinceCode == pc); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.DistrictCode, pat) || EF.Functions.Like(x.DistrictName, pat));
        }
        var rows = await query.OrderBy(x => x.ProvinceCode).ThenBy(x => x.DistrictCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectDistrict));
    }

    [HttpPost("districts")]
    public async Task<IActionResult> CreateDistrict([FromBody] MstDistrict input)
        => FromBiz(await biz.CreateDistrictAsync(input, "api"), ProjectDistrict);

    [HttpPut("districts/{id:int}")]
    public async Task<IActionResult> UpdateDistrict(int id, [FromBody] DistrictPatch patch)
        => FromBiz(await biz.UpdateDistrictAsync(id, patch, "api"), ProjectDistrict);

    [HttpDelete("districts/{id:int}")]
    public async Task<IActionResult> DeleteDistrict(int id)
        => FromBiz(await biz.DeleteDistrictAsync(id), ok => new { ok });

    [HttpGet("wards")]
    public async Task<IActionResult> Wards([FromQuery] string? provinceCode, [FromQuery] string? districtCode, [FromQuery] string? q, [FromQuery] string? flagActive)
    {
        var query = db.MstWards.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var pc = provinceCode.Trim(); query = query.Where(x => x.ProvinceCode == pc); }
        if (!string.IsNullOrWhiteSpace(districtCode)) { var dc = districtCode.Trim(); query = query.Where(x => x.DistrictCode == dc); }
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); query = query.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.WardCode, pat) || EF.Functions.Like(x.WardName, pat));
        }
        var rows = await query.OrderBy(x => x.ProvinceCode).ThenBy(x => x.DistrictCode).ThenBy(x => x.WardCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectWard));
    }

    [HttpPost("wards")]
    public async Task<IActionResult> CreateWard([FromBody] MstWard input)
        => FromBiz(await biz.CreateWardAsync(input, "api"), ProjectWard);

    [HttpPut("wards/{id:int}")]
    public async Task<IActionResult> UpdateWard(int id, [FromBody] WardPatch patch)
        => FromBiz(await biz.UpdateWardAsync(id, patch, "api"), ProjectWard);

    [HttpDelete("wards/{id:int}")]
    public async Task<IActionResult> DeleteWard(int id)
        => FromBiz(await biz.DeleteWardAsync(id), ok => new { ok });

    // ── 8/12: Mst_CTE/ShowPopupMappingCTE_KDE (CTE_KDE) ──────────────────────
    private static object ProjectCteKde(CteKde x) => new
    {
        x.Id, x.CTECode, x.KDECode, x.NetworkID, x.TplNWType, x.FlagOSOrgView, x.FlagKey,
        x.LogLUDTime, x.LogLUBy, x.ELTSCTEKDEId, x.FunctionActionType,
        x.KDEDesc, x.mkde_DataType, x.mkde_RefNoList, x.mkde_FlagList
    };

    [HttpGet("cte-kdes")]
    public async Task<IActionResult> CteKdes([FromQuery] string? cteCode, [FromQuery] string? q)
    {
        var query = db.CteKdes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(cteCode)) { var cc = cteCode.Trim(); query = query.Where(x => x.CTECode == cc); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.KDECode, pat) || (x.KDEDesc != null && EF.Functions.Like(x.KDEDesc, pat)));
        }
        var rows = await query.OrderBy(x => x.CTECode).ThenBy(x => x.KDECode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectCteKde));
    }

    [HttpPost("cte-kdes/save")]
    public async Task<IActionResult> SaveCteKdeMapping([FromBody] CteKdeMappingSaveRequest req)
        => FromBiz(await biz.SaveCteKdeMappingAsync(req, "api"), rows => rows.Select(ProjectCteKde));

    [HttpPut("cte-kdes/{id:int}")]
    public async Task<IActionResult> UpdateCteKde(int id, [FromBody] CteKdePatch patch)
        => FromBiz(await biz.UpdateCteKdeAsync(id, patch, "api"), ProjectCteKde);

    [HttpDelete("cte-kdes/{id:int}")]
    public async Task<IActionResult> DeleteCteKde(int id)
        => FromBiz(await biz.DeleteCteKdeAsync(id), ok => new { ok });

    // ── 9/12: Mst_Customer/MainInformation (Mst_Customer) ────────────────────
    private static object ProjectCustomerMain(MstCustomer x) => new
    {
        x.Id, x.OrgID, x.CustomerCodeSys, x.NetworkID, x.CustomerCode, x.CustomerType,
        x.mct_CustomerTypeName, x.CustomerGrpCode, x.mcg_CustomerGrpName,
        x.CustomerSourceCode, x.mcs_CustomerSourceName, x.CustomerName, x.CustomerGender,
        x.CustomerPhoneNo, x.CustomerMobilePhone, x.CustomerAddress,
        x.ProvinceCode, x.mp_ProvinceName, x.DistrictCode, x.md_DistrictName,
        x.WardCode, x.mw_WardName, x.AreaCode, x.ma_AreaName,
        x.FlagDealer, x.FlagSupplier, x.FlagShipper, x.FlagEndUser, x.FlagBank, x.FlagInsurrance,
        x.FlagActive, x.Remark, x.Network_NNTFullName, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("customer-main")]
    public async Task<IActionResult> CustomerMainList([FromQuery] string? customerCodeSys, [FromQuery] string? q)
    {
        var query = db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerCodeSys))
        {
            var sys = customerCodeSys.Trim();
            query = query.Where(x => x.CustomerCodeSys == sys || x.CustomerCode == sys);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.CustomerCode, pat) || EF.Functions.Like(x.CustomerName, pat));
        }
        var rows = await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectCustomerMain));
    }

    [HttpPost("customer-main")]
    public async Task<IActionResult> CustomerMainSave([FromBody] CustomerMainInfoRequest req)
        => FromBiz(await biz.SaveCustomerMainInfoAsync(req, "api"), ProjectCustomerMain);

    [HttpPut("customer-main/{id:int}")]
    public async Task<IActionResult> CustomerMainUpdate(int id, [FromBody] CustomerMainInfoPatch patch)
        => FromBiz(await biz.UpdateCustomerMainInfoAsync(id, patch, "api"), ProjectCustomerMain);

    // ── 10/12: Mst_Customer/Modals (Customer_DynamicField & CheckDuplicate) ──
    private static object ProjectCustomerDynamicField(CustomerDynamicField x) => new
    {
        x.Id, x.OrgID, x.NetworkID, x.Detail, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    [HttpGet("customer-dynamic-fields")]
    public async Task<IActionResult> CustomerDynamicFields()
    {
        var rows = await db.CustomerDynamicFields.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        return Ok(rows.Select(ProjectCustomerDynamicField));
    }

    [HttpPost("customer-dynamic-fields/save")]
    public async Task<IActionResult> CustomerDynamicFieldSave([FromBody] CustomerDynamicFieldSaveRequest req)
        => FromBiz(await biz.SaveCustomerDynamicFieldAsync(req, "api"), ProjectCustomerDynamicField);

    [HttpGet("customers/check-duplicate")]
    public async Task<IActionResult> CheckCustomerDuplicate([FromQuery] string? customerCode, [FromQuery] string? customerName, [FromQuery] string? phone)
    {
        var matches = await biz.CheckCustomerDuplicateAsync(customerCode, customerName, phone);
        return Ok(matches.Select(ProjectCustomerMain));
    }

    // ── 11/12: Mst_LoyaltyProgram/LoadTable_Mst_LoyaltyProgramDtl (reuses ProjectLoyaltyDtl in Wave 9) ──

    [HttpGet("loyalty-program-dtls")]
    public async Task<IActionResult> LoyaltyProgramDtls([FromQuery] string? programNoSys, [FromQuery] string? q)
    {
        var query = db.MstLoyaltyProgramDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(programNoSys)) { var p = programNoSys.Trim(); query = query.Where(x => x.ProgramNoSys == p); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCode, pat)
                                  || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat))
                                  || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat)));
        }
        var rows = await query.OrderBy(x => x.ProgramNoSys).ThenBy(x => x.ProductCode).AsNoTracking().ToListAsync();
        return Ok(rows.Select(ProjectLoyaltyDtl));
    }

    [HttpPost("loyalty-program-dtls")]
    public async Task<IActionResult> UpsertLoyaltyProgramDtl([FromBody] MstLoyaltyProgramDtl input)
        => FromBiz(await biz.UpsertLoyaltyProgramDtlAsync(input, "api"), ProjectLoyaltyDtl);

    [HttpPut("loyalty-program-dtls/{id:int}")]
    public async Task<IActionResult> UpdateLoyaltyProgramDtl(int id, [FromBody] LoyaltyProgramDtlPatch patch)
        => FromBiz(await biz.UpdateLoyaltyProgramDtlAsync(id, patch, "api"), ProjectLoyaltyDtl);

    [HttpDelete("loyalty-program-dtls/{id:int}")]
    public async Task<IActionResult> DeleteLoyaltyProgramDtl(int id)
        => FromBiz(await biz.DeleteLoyaltyProgramDtlAsync(id), ok => new { ok });

    // ── 12/12: Mst_Product/ProductIngredient (Prd_BOM + Mst_Product) ─────────
    private static object ProjectBomItem(PrdBom x) => new
    {
        x.Id, x.OrgID, x.ProductCode, x.NetworkID, x.OrgIDParent, x.ProductCodeParent,
        x.Qty, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy,
        x.mp_ProductCode, x.mp_ProductCodeUser, x.mp_ProductName, x.mp_UnitCode,
        x.mp_UPBuy, x.mp_UPSell,
        upBuyAmount = x.mp_UPBuy * x.Qty,
        upSellAmount = x.mp_UPSell * x.Qty
    };

    [HttpGet("product-ingredients")]
    public async Task<IActionResult> ProductIngredients([FromQuery] string? productCodeParent, [FromQuery] string? q)
    {
        var query = db.PrdBoms.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCodeParent))
        {
            var pp = productCodeParent.Trim();
            query = query.Where(x => x.ProductCodeParent == pp);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCode, pat)
                                  || (x.mp_ProductCodeUser != null && EF.Functions.Like(x.mp_ProductCodeUser, pat))
                                  || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }
        var rows = await query.OrderBy(x => x.Id).AsNoTracking().ToListAsync();
        var totalBuy = rows.Sum(r => r.mp_UPBuy * r.Qty);
        var totalSell = rows.Sum(r => r.mp_UPSell * r.Qty);
        return Ok(new { productCodeParent = productCodeParent ?? "", totalUPBuyAmount = totalBuy, totalUPSellAmount = totalSell, items = rows.Select(ProjectBomItem) });
    }

    [HttpPost("product-ingredients/save")]
    public async Task<IActionResult> SaveProductIngredients([FromBody] ProductIngredientsSaveRequest req)
        => FromBiz(await biz.SaveProductIngredientsAsync(req, "api"), r => new
        {
            r.ProductCodeParent, r.TotalUPBuyAmount, r.TotalUPSellAmount,
            items = r.Items.Select(ProjectBomItem)
        });

    [HttpPut("product-ingredients/{id:int}")]
    public async Task<IActionResult> UpdateProductIngredient(int id, [FromBody] ProductIngredientPatch patch)
        => FromBiz(await biz.UpdateProductIngredientAsync(id, patch, "api"), ProjectBomItem);
}
