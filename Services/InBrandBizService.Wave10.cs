using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 10 (1/12): Import/MappingInfoData ──
    Task<BizResult<StampUserMappingFullResult>> SaveStampUserMappingAsync(StampUserMappingSaveRequest req, string actor = "api");
    Task<BizResult<DvpInvStampUser>> UpdateStampUserMappingAsync(int id, StampUserMappingPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteStampUserMappingAsync(int id);

    // ── Wave 10 (2/12): InvF_InventoryOut/lstHangHoaXacThuc ──
    Task<BizResult<List<InvFInventoryOutQR>>> SaveInventoryOutQRsAsync(InvOutQrBatchSaveRequest req, string actor = "api");
    Task<BizResult<InvFInventoryOutQR>> UpdateInventoryOutQRAsync(int id, InvOutQrPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryOutQRWave10Async(int id);

    // ── Wave 10 (3/12): InvF_InventoryOut/showOptionProductInOrder ──
    Task<BizResult<RptOrderSummaryTotalProductForInv>> UpsertOrderSummaryProductAsync(RptOrderSummaryTotalProductForInv input, string actor = "api");
    Task<BizResult<RptOrderSummaryTotalProductForInv>> UpdateOrderSummaryProductAsync(int id, OrderSummaryProductPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteOrderSummaryProductAsync(int id);

    // ── Wave 10 (4/12): InvF_InventoryOut/ShowPopupProFile ──
    Task<BizResult<InvOutProfileFullResult>> SaveOutProfileAsync(InvOutProfileSaveRequest req, string actor = "api");
    Task<BizResult<InvFInventoryOutAttachFile>> UpdateOutAttachFileAsync(int id, OutAttachFilePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteOutAttachFileAsync(int id);

    // ── Wave 10 (5/12): InvF_InvOut/LoadMst_MarketArea ──
    Task<BizResult<MstMarketArea>> CreateMarketAreaAsync(MstMarketArea input, string actor = "api");
    Task<BizResult<MstMarketArea>> UpdateMarketAreaAsync(int id, MarketAreaPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteMarketAreaAsync(int id);

    // ── Wave 10 (6/12): LoadData/LoadMst_Ward & Mst_District ──
    Task<BizResult<MstDistrict>> CreateDistrictAsync(MstDistrict input, string actor = "api");
    Task<BizResult<MstDistrict>> UpdateDistrictAsync(int id, DistrictPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteDistrictAsync(int id);
    Task<BizResult<MstWard>> CreateWardAsync(MstWard input, string actor = "api");
    Task<BizResult<MstWard>> UpdateWardAsync(int id, WardPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteWardAsync(int id);

    // ── Wave 10 (7/12): LoadDataCustomer/LoadMst_Province ──
    Task<BizResult<MstProvince>> CreateProvinceAsync(MstProvince input, string actor = "api");
    Task<BizResult<MstProvince>> UpdateProvinceAsync(int id, ProvincePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteProvinceAsync(int id);

    // ── Wave 10 (8/12): Mst_CTE/ShowPopupMappingCTE_KDE ──
    Task<BizResult<List<CteKde>>> SaveCteKdeMappingAsync(CteKdeMappingSaveRequest req, string actor = "api");
    Task<BizResult<CteKde>> UpdateCteKdeAsync(int id, CteKdePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCteKdeAsync(int id);

    // ── Wave 10 (9/12): Mst_Customer/MainInformation ──
    Task<BizResult<MstCustomer>> SaveCustomerMainInfoAsync(CustomerMainInfoRequest req, string actor = "api");
    Task<BizResult<MstCustomer>> UpdateCustomerMainInfoAsync(int id, CustomerMainInfoPatch patch, string actor = "api");

    // ── Wave 10 (10/12): Mst_Customer/Modals ──
    Task<BizResult<CustomerDynamicField>> SaveCustomerDynamicFieldAsync(CustomerDynamicFieldSaveRequest req, string actor = "api");
    Task<List<MstCustomer>> CheckCustomerDuplicateAsync(string? customerCode, string? customerName, string? phone);

    // ── Wave 10 (11/12): Mst_LoyaltyProgram/LoadTable_Mst_LoyaltyProgramDtl ──
    Task<BizResult<MstLoyaltyProgramDtl>> UpsertLoyaltyProgramDtlAsync(MstLoyaltyProgramDtl input, string actor = "api");
    Task<BizResult<MstLoyaltyProgramDtl>> UpdateLoyaltyProgramDtlAsync(int id, LoyaltyProgramDtlPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteLoyaltyProgramDtlAsync(int id);

    // ── Wave 10 (12/12): Mst_Product/ProductIngredient ──
    Task<BizResult<ProductIngredientsSaveResult>> SaveProductIngredientsAsync(ProductIngredientsSaveRequest req, string actor = "api");
    Task<BizResult<PrdBom>> UpdateProductIngredientAsync(int id, ProductIngredientPatch patch, string actor = "api");
}

// ── DTOs & Partial Patches Wave 10 ──
public class StampUserMappingSaveRequest
{
    public string IF_SUINo { get; set; } = "";
    public string? ImportDTime { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public bool AllowOverwrite { get; set; }
    public List<string> IDNoUserRemarks { get; set; } = [];
}

public class StampUserMappingPatch
{
    public string? ImportDTime { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public record StampUserMappingFullResult(DvpInvStampUser Master, List<DvpInvStampUserDtl> Details);

public class InvOutQrItemReq
{
    public string ProductCode { get; set; } = "";
    public string QRCode { get; set; } = "";
    public string? QRType { get; set; } = "TEM";
    public string? BoxNo { get; set; }
    public string? CanNo { get; set; }
    public string? IF_InvInNo { get; set; }
}

public class InvOutQrBatchSaveRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public string? ScopeProductCode { get; set; }
    public bool Scoped { get; set; } = true;
    public List<InvOutQrItemReq> Items { get; set; } = [];
}

public class InvOutQrPatch
{
    public string? QRType { get; set; }
    public string? BoxNo { get; set; }
    public string? CanNo { get; set; }
    public string? IF_InvInNo { get; set; }
}

public class OrderSummaryProductPatch
{
    public string? OrderNo { get; set; }
    public string? OrderType { get; set; }
    public string? CustomerCodeSys { get; set; }
    public decimal? QtyAppr { get; set; }
    public decimal? QtyInvOutAvail { get; set; }
    public decimal? QtyTotalOK { get; set; }
    public decimal? UPSell { get; set; }
    public decimal? ValConvert { get; set; }
    public string? UnitCode { get; set; }
    public string? FlagLo { get; set; }
    public string? FlagCombo { get; set; }
    public string? FlagSerial { get; set; }
}

public class InvOutAttachFileReq
{
    public string AttachFileName { get; set; } = "";
    public string? AttachFilePath { get; set; }
    public string? AttachFileSpec { get; set; }
    public string? AttachFileDesc { get; set; }
    public string? FlagIsFilePath { get; set; } = "1";
    public string? FlagActive { get; set; } = "1";
}

public class InvOutProfileSaveRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public string? ProfileStatus { get; set; }
    public string? Remark { get; set; }
    public bool ReplaceFiles { get; set; } = true;
    public List<InvOutAttachFileReq> Files { get; set; } = [];
}

public class OutAttachFilePatch
{
    public string? AttachFileName { get; set; }
    public string? AttachFilePath { get; set; }
    public string? AttachFileSpec { get; set; }
    public string? AttachFileDesc { get; set; }
    public string? FlagIsFilePath { get; set; }
    public string? FlagActive { get; set; }
}

public record InvOutProfileFullResult(InvFInventoryOut Master, List<InvFInventoryOutAttachFile> Files);

public class MarketAreaPatch
{
    public string? MarketAreaName { get; set; }
    public string? MarketAreaType { get; set; }
    public string? MarketAreaDesc { get; set; }
    public string? FlagActive { get; set; }
}

public class WardPatch
{
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardName { get; set; }
    public string? FlagActive { get; set; }
}

public class ProvincePatch
{
    public string? ProvinceName { get; set; }
    public string? FlagActive { get; set; }
}

public class CteKdeMappingItemReq
{
    public string KDECode { get; set; } = "";
    public string? FlagOSOrgView { get; set; } = "1";
    public string? FlagKey { get; set; } = "0";
    public string? TplNWType { get; set; }
}

public class CteKdeMappingSaveRequest
{
    public string CTECode { get; set; } = "";
    public bool Scoped { get; set; } = false;
    public List<string>? ScopeKDECodes { get; set; }
    public List<CteKdeMappingItemReq> Items { get; set; } = [];
}

public class CteKdePatch
{
    public string? FlagOSOrgView { get; set; }
    public string? FlagKey { get; set; }
    public string? TplNWType { get; set; }
}

public class CustomerMainInfoRequest
{
    public string? CustomerCodeSys { get; set; }
    public string CustomerCode { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string? CustomerType { get; set; } = "CANHAN";
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? CustomerGender { get; set; } = "MALE";
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerMobilePhone { get; set; }
    public string? CustomerAddress { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? CustomerAvatarName { get; set; }
    public string? CustomerAvatarSpec { get; set; }
    public string? FlagDealer { get; set; }
    public string? FlagSupplier { get; set; }
    public string? FlagShipper { get; set; }
    public string? FlagEndUser { get; set; }
    public string? FlagBank { get; set; }
    public string? FlagInsurrance { get; set; }
    public string? FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
}

public class CustomerMainInfoPatch
{
    public string? CustomerName { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? CustomerGender { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerMobilePhone { get; set; }
    public string? CustomerAddress { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? FlagDealer { get; set; }
    public string? FlagSupplier { get; set; }
    public string? FlagShipper { get; set; }
    public string? FlagEndUser { get; set; }
    public string? FlagBank { get; set; }
    public string? FlagInsurrance { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public class CustomerDynamicFieldParamDto
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int DataType { get; set; } = 1;
    public int ControlType { get; set; } = 1;
    public string? DefaultValue { get; set; }
}

public class CustomerDynamicFieldSaveRequest
{
    public string Action { get; set; } = "upsert"; // upsert / delete
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int DataType { get; set; } = 1;
    public int ControlType { get; set; } = 1;
    public string? DefaultValue { get; set; }
}

public class LoyaltyProgramDtlPatch
{
    public decimal? ValPoint { get; set; }
    public decimal? ValeTEMCoin { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public class ProductIngredientLineReq
{
    public string ProductCode { get; set; } = "";
    public decimal Qty { get; set; } = 1;
    public string? FlagActive { get; set; } = "1";
}

public class ProductIngredientsSaveRequest
{
    public string ProductCodeParent { get; set; } = "";
    public bool Scoped { get; set; } = false;
    public List<ProductIngredientLineReq> Items { get; set; } = [];
}

public class ProductIngredientPatch
{
    public decimal? Qty { get; set; }
    public string? FlagActive { get; set; }
}

public record ProductIngredientsSaveResult(
    string ProductCodeParent,
    decimal TotalUPBuyAmount,
    decimal TotalUPSellAmount,
    List<PrdBom> Items);

public partial class InBrandBizService
{
    // ── 1/12: Import/MappingInfoData ──
    public async Task<BizResult<StampUserMappingFullResult>> SaveStampUserMappingAsync(StampUserMappingSaveRequest req, string actor = "api")
    {
        var suiNo = (req.IF_SUINo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(suiNo))
            return BizResult<StampUserMappingFullResult>.Bad("ErridInBrand.Inv_StampUser_Add_InvalidValue", "Mã đợt sản xuất (IF_SUINo) không được để trống.");

        var rawLines = req.IDNoUserRemarks ?? [];
        if (rawLines.Count == 0)
            return BizResult<StampUserMappingFullResult>.Bad("ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblNotFound", "Danh sách nội dung tem import không được để trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var cleanLines = new List<string>();
        foreach (var raw in rawLines)
        {
            var trimmed = (raw ?? "").Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                return BizResult<StampUserMappingFullResult>.Bad("ErridInBrand.Inv_StampUser_Add_StampUserDtlInputTblInvalid", "Nội dung tem không được để trống.");
            if (!seen.Add(trimmed))
                return BizResult<StampUserMappingFullResult>.Bad("ErridInBrand.Inv_StampUser_Add_StampUserIDNo_UserExist", $"Nội dung tem '{trimmed}' bị lặp trong dữ liệu import.");
            cleanLines.Add(trimmed);
        }

        var existsMaster = await db.DvpInvStampUsers.FirstOrDefaultAsync(x => x.IF_SUINo == suiNo);
        if (existsMaster != null && !req.AllowOverwrite)
            return BizResult<StampUserMappingFullResult>.Conflict("ErridInBrand.Inv_StampUser_CheckDB_StampUserNoExist", $"Mã đợt sản xuất '{suiNo}' đã tồn tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var impTime = string.IsNullOrWhiteSpace(req.ImportDTime) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : req.ImportDTime.Trim();
            if (existsMaster == null)
            {
                existsMaster = new DvpInvStampUser
                {
                    IF_SUINo = suiNo,
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    ImportDTime = impTime,
                    FlagActive = req.FlagActive is "0" ? "0" : "1",
                    Remark = req.Remark?.Trim(),
                    LogLUDTime = now,
                    LogLUBy = actor
                };
                db.DvpInvStampUsers.Add(existsMaster);
            }
            else
            {
                existsMaster.ImportDTime = impTime;
                if (req.FlagActive != null) existsMaster.FlagActive = req.FlagActive is "0" ? "0" : "1";
                if (req.Remark != null) existsMaster.Remark = req.Remark.Trim();
                existsMaster.LogLUDTime = now;
                existsMaster.LogLUBy = actor;
                var oldDtls = await db.DvpInvStampUserDtls.Where(d => d.IF_SUINo == suiNo).ToListAsync();
                if (oldDtls.Count > 0) db.DvpInvStampUserDtls.RemoveRange(oldDtls);
            }

            var details = new List<DvpInvStampUserDtl>();
            foreach (var line in cleanLines)
            {
                var idShort = line.Length > 10 ? line[..10] : line;
                var dtl = new DvpInvStampUserDtl
                {
                    IF_SUINo = suiNo,
                    IDNo_User = idShort,
                    IDNo_UserRemark = line,
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    ImportDTime = impTime,
                    FlagActive = "1",
                    LogLUDTime = now,
                    LogLUBy = actor
                };
                db.DvpInvStampUserDtls.Add(dtl);
                details.Add(dtl);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<StampUserMappingFullResult>.Success(new StampUserMappingFullResult(existsMaster, details));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<DvpInvStampUser>> UpdateStampUserMappingAsync(int id, StampUserMappingPatch patch, string actor = "api")
    {
        var existing = await db.DvpInvStampUsers.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<DvpInvStampUser>.Missing("ErridInBrand.Inv_StampUser_CheckDB_StampUserNoNotFound", "Không tìm thấy đợt import mapping tem.");

        if (patch.ImportDTime != null) existing.ImportDTime = patch.ImportDTime.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        existing.LogLUDTime = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<DvpInvStampUser>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteStampUserMappingAsync(int id)
    {
        var existing = await db.DvpInvStampUsers.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Inv_StampUser_CheckDB_StampUserNoNotFound", "Không tìm thấy đợt import mapping tem.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var dtls = await db.DvpInvStampUserDtls.Where(d => d.IF_SUINo == existing.IF_SUINo).ToListAsync();
            if (dtls.Count > 0) db.DvpInvStampUserDtls.RemoveRange(dtls);
            db.DvpInvStampUsers.Remove(existing);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 2/12: InvF_InventoryOut/lstHangHoaXacThuc ──
    public async Task<BizResult<List<InvFInventoryOutQR>>> SaveInventoryOutQRsAsync(InvOutQrBatchSaveRequest req, string actor = "api")
    {
        var outNo = (req.IF_InvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(outNo))
            return BizResult<List<InvFInventoryOutQR>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");

        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == outNo);
        if (master == null)
            return BizResult<List<InvFInventoryOutQR>>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{outNo}'.");
        if (master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<List<InvFInventoryOutQR>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất kho '{outNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không được sửa danh sách xác thực.");

        var items = req.Items?.Where(i => !string.IsNullOrWhiteSpace(i.QRCode) && !string.IsNullOrWhiteSpace(i.ProductCode)).ToList() ?? [];
        if (items.Count == 0 && !req.Scoped)
            return BizResult<List<InvFInventoryOutQR>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRNotFound", "Danh sách mã xác thực không được để trống.");

        var qrSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            var qr = it.QRCode.Trim();
            if (!qrSeen.Add(qr))
                return BizResult<List<InvFInventoryOutQR>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", $"Mã xác thực '{qr}' bị trùng lặp trong danh sách.");
            var qt = (it.QRType ?? "TEM").Trim().ToUpperInvariant();
            if (qt is not ("TEM" or "CARTON" or "BOX"))
                return BizResult<List<InvFInventoryOutQR>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRTbl_InvalidQRType", $"Loại mã xác thực '{qt}' phải là TEM, CARTON hoặc BOX.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var scopeProd = (req.ScopeProductCode ?? "").Trim();
            if (req.Scoped)
            {
                if (!string.IsNullOrWhiteSpace(scopeProd))
                {
                    var oldScoped = await db.InvFInventoryOutQRs.Where(x => x.IF_InvOutNo == outNo && x.ProductCode == scopeProd).ToListAsync();
                    if (oldScoped.Count > 0) db.InvFInventoryOutQRs.RemoveRange(oldScoped);
                }
                else
                {
                    // Upsert theo từng QRCode trong scope hiện tại, không wipe QR khác
                    var reqCodes = items.Select(i => i.QRCode.Trim()).ToList();
                    var existingQrs = await db.InvFInventoryOutQRs.Where(x => x.IF_InvOutNo == outNo && reqCodes.Contains(x.QRCode)).ToListAsync();
                    if (existingQrs.Count > 0) db.InvFInventoryOutQRs.RemoveRange(existingQrs);
                }
            }
            else
            {
                var oldAll = await db.InvFInventoryOutQRs.Where(x => x.IF_InvOutNo == outNo).ToListAsync();
                if (oldAll.Count > 0) db.InvFInventoryOutQRs.RemoveRange(oldAll);
            }

            var saved = new List<InvFInventoryOutQR>();
            foreach (var it in items)
            {
                var pCode = it.ProductCode.Trim();
                var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pCode || p.Code == pCode);
                if (prd == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<List<InvFInventoryOutQR>>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{pCode}'.");
                }
                var qt = (it.QRType ?? "TEM").Trim().ToUpperInvariant();
                var qr = it.QRCode.Trim();
                var row = new InvFInventoryOutQR
                {
                    IF_InvOutNo = outNo,
                    OrgID = master.OrgID ?? "ORG001",
                    NetworkID = master.NetworkID ?? "NET001",
                    IF_InvInNo = it.IF_InvInNo?.Trim(),
                    QRCode = qr,
                    ProductCode = prd.ProductCode ?? prd.Code,
                    BoxNo = string.IsNullOrWhiteSpace(it.BoxNo) ? (qt == "BOX" ? qr : null) : it.BoxNo.Trim(),
                    CanNo = string.IsNullOrWhiteSpace(it.CanNo) ? (qt == "CARTON" ? qr : null) : it.CanNo.Trim(),
                    QRType = qt,
                    mp_ProductCodeUser = prd.ProductCodeUser ?? prd.Code,
                    mp_ProductName = prd.ProductName ?? prd.Name,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InvFInventoryOutQRs.Add(row);
                saved.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<InvFInventoryOutQR>>.Success(saved);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvFInventoryOutQR>> UpdateInventoryOutQRAsync(int id, InvOutQrPatch patch, string actor = "api")
    {
        var existing = await db.InvFInventoryOutQRs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryOutQR>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRNotFound", "Không tìm thấy dòng mã xác thực xuất kho.");
        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == existing.IF_InvOutNo);
        if (master != null && master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu '{existing.IF_InvOutNo}' đã ở trạng thái '{master.IF_InvOutStatus}'.");

        if (patch.QRType != null)
        {
            var qt = patch.QRType.Trim().ToUpperInvariant();
            if (qt is not ("TEM" or "CARTON" or "BOX"))
                return BizResult<InvFInventoryOutQR>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRTbl_InvalidQRType", "QRType phải là TEM, CARTON hoặc BOX.");
            existing.QRType = qt;
        }
        if (patch.BoxNo != null) existing.BoxNo = patch.BoxNo.Trim();
        if (patch.CanNo != null) existing.CanNo = patch.CanNo.Trim();
        if (patch.IF_InvInNo != null) existing.IF_InvInNo = patch.IF_InvInNo.Trim();
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOutQR>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteInventoryOutQRWave10Async(int id)
    {
        var existing = await db.InvFInventoryOutQRs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutQRNotFound", "Không tìm thấy dòng mã xác thực xuất kho.");
        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == existing.IF_InvOutNo);
        if (master != null && master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu '{existing.IF_InvOutNo}' đã ở trạng thái '{master.IF_InvOutStatus}'.");
        db.InvFInventoryOutQRs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3/12: InvF_InventoryOut/showOptionProductInOrder ──
    public async Task<BizResult<RptOrderSummaryTotalProductForInv>> UpsertOrderSummaryProductAsync(RptOrderSummaryTotalProductForInv input, string actor = "api")
    {
        var ordSys = (input.OrderNoSys ?? "").Trim();
        var prodCode = (input.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(ordSys))
            return BizResult<RptOrderSummaryTotalProductForInv>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidRefNoSys", "Số đơn hàng hệ thống (OrderNoSys) không được để trống.");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<RptOrderSummaryTotalProductForInv>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa (ProductCode) không được để trống.");
        if (input.QtyAppr < 0 || input.QtyInvOutAvail < 0 || input.QtyTotalOK < 0 || input.UPSell < 0)
            return BizResult<RptOrderSummaryTotalProductForInv>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", "Số lượng và đơn giá không được âm.");

        var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prodCode || p.Code == prodCode);
        if (prd == null)
            return BizResult<RptOrderSummaryTotalProductForInv>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{prodCode}'.");

        var pKey = prd.ProductCode ?? prd.Code;
        var existing = await db.RptOrderSummaryTotalProductForInvs.FirstOrDefaultAsync(x => x.OrderNoSys == ordSys && x.ProductCode == pKey);
        if (existing != null)
        {
            if (!string.IsNullOrWhiteSpace(input.OrderNo)) existing.OrderNo = input.OrderNo.Trim();
            if (!string.IsNullOrWhiteSpace(input.OrderType)) existing.OrderType = input.OrderType.Trim();
            if (!string.IsNullOrWhiteSpace(input.CustomerCodeSys)) existing.CustomerCodeSys = input.CustomerCodeSys.Trim();
            existing.QtyAppr = input.QtyAppr;
            existing.QtyInvOutAvail = input.QtyInvOutAvail;
            existing.QtyTotalOK = input.QtyTotalOK;
            existing.UPSell = input.UPSell > 0 ? input.UPSell : prd.UPSell;
            existing.ValConvert = input.ValConvert > 0 ? input.ValConvert : (prd.ValConvert > 0 ? prd.ValConvert : 1m);
            existing.FlagLo = prd.FlagLot ?? "0";
            existing.FlagSerial = prd.FlagSerial ?? "0";
            existing.FlagCombo = string.Equals(prd.ProductType, "COMBO", StringComparison.OrdinalIgnoreCase) ? "1" : (input.FlagCombo ?? "0");
            existing.ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
            existing.ProductName = prd.ProductName ?? prd.Name;
            existing.ProductCodeBase = prd.ProductCodeBase ?? pKey;
            existing.ProductCodeRoot = prd.ProductCodeRoot ?? pKey;
            existing.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? (prd.UnitCode ?? "CAI") : input.UnitCode.Trim();
            await db.SaveChangesAsync();
            return BizResult<RptOrderSummaryTotalProductForInv>.Success(existing);
        }

        input.OrderNoSys = ordSys;
        input.OrgID ??= "ORG001";
        input.ProductCode = pKey;
        input.ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
        input.ProductName = prd.ProductName ?? prd.Name;
        input.ProductCodeBase = prd.ProductCodeBase ?? pKey;
        input.ProductCodeRoot = prd.ProductCodeRoot ?? pKey;
        input.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? (prd.UnitCode ?? "CAI") : input.UnitCode.Trim();
        input.UPSell = input.UPSell > 0 ? input.UPSell : prd.UPSell;
        input.ValConvert = input.ValConvert > 0 ? input.ValConvert : (prd.ValConvert > 0 ? prd.ValConvert : 1m);
        input.FlagLo = prd.FlagLot ?? "0";
        input.FlagSerial = prd.FlagSerial ?? "0";
        input.FlagCombo = string.Equals(prd.ProductType, "COMBO", StringComparison.OrdinalIgnoreCase) ? "1" : (input.FlagCombo ?? "0");
        db.RptOrderSummaryTotalProductForInvs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<RptOrderSummaryTotalProductForInv>.Success(input);
    }

    public async Task<BizResult<RptOrderSummaryTotalProductForInv>> UpdateOrderSummaryProductAsync(int id, OrderSummaryProductPatch patch, string actor = "api")
    {
        var existing = await db.RptOrderSummaryTotalProductForInvs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<RptOrderSummaryTotalProductForInv>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidRefNoSys", "Không tìm thấy dòng sản phẩm tổng hợp đơn hàng.");
        if ((patch.QtyAppr.HasValue && patch.QtyAppr.Value < 0) || (patch.QtyInvOutAvail.HasValue && patch.QtyInvOutAvail.Value < 0)
            || (patch.QtyTotalOK.HasValue && patch.QtyTotalOK.Value < 0) || (patch.UPSell.HasValue && patch.UPSell.Value < 0))
            return BizResult<RptOrderSummaryTotalProductForInv>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", "Số lượng / đơn giá không được âm.");

        if (patch.OrderNo != null) existing.OrderNo = patch.OrderNo.Trim();
        if (patch.OrderType != null) existing.OrderType = patch.OrderType.Trim();
        if (patch.CustomerCodeSys != null) existing.CustomerCodeSys = patch.CustomerCodeSys.Trim();
        if (patch.QtyAppr.HasValue) existing.QtyAppr = patch.QtyAppr.Value;
        if (patch.QtyInvOutAvail.HasValue) existing.QtyInvOutAvail = patch.QtyInvOutAvail.Value;
        if (patch.QtyTotalOK.HasValue) existing.QtyTotalOK = patch.QtyTotalOK.Value;
        if (patch.UPSell.HasValue) existing.UPSell = patch.UPSell.Value;
        if (patch.ValConvert.HasValue && patch.ValConvert.Value > 0) existing.ValConvert = patch.ValConvert.Value;
        if (patch.UnitCode != null) existing.UnitCode = patch.UnitCode.Trim();
        if (patch.FlagLo != null) existing.FlagLo = patch.FlagLo is "1" ? "1" : "0";
        if (patch.FlagCombo != null) existing.FlagCombo = patch.FlagCombo is "1" ? "1" : "0";
        if (patch.FlagSerial != null) existing.FlagSerial = patch.FlagSerial is "1" ? "1" : "0";
        await db.SaveChangesAsync();
        return BizResult<RptOrderSummaryTotalProductForInv>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteOrderSummaryProductAsync(int id)
    {
        var existing = await db.RptOrderSummaryTotalProductForInvs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidRefNoSys", "Không tìm thấy dòng sản phẩm tổng hợp đơn hàng.");
        db.RptOrderSummaryTotalProductForInvs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 4/12: InvF_InventoryOut/ShowPopupProFile ──
    public async Task<BizResult<InvOutProfileFullResult>> SaveOutProfileAsync(InvOutProfileSaveRequest req, string actor = "api")
    {
        var outNo = (req.IF_InvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(outNo))
            return BizResult<InvOutProfileFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");

        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => x.IF_InvOutNo == outNo);
        if (master == null)
            return BizResult<InvOutProfileFullResult>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{outNo}'.");

        if (req.ProfileStatus != null)
        {
            var ps = req.ProfileStatus.Trim();
            if (ps is not ("" or "0" or "1"))
                return BizResult<InvOutProfileFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", "Trạng thái hồ sơ (ProfileStatus) phải là '' hoặc '0' (Chưa nhận) hoặc '1' (Đã nhận đủ).");
        }

        var files = req.Files ?? [];
        foreach (var f in files)
        {
            if (string.IsNullOrWhiteSpace(f.AttachFileName))
                return BizResult<InvOutProfileFullResult>.Bad("ErridInBrand.InvF_InventoryOut_UpdProfileX_InvF_InventoryOutAttachFileTblNotFound", "Tên tệp đính kèm (AttachFileName) không được để trống.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            if (req.ProfileStatus != null) master.ProfileStatus = req.ProfileStatus.Trim();
            if (req.Remark != null) master.Remark = req.Remark.Trim();
            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;

            var existingFiles = await db.InvFInventoryOutAttachFiles.Where(f => f.IF_InvOutNo == outNo).OrderBy(f => f.Idx).ToListAsync();
            int nextIdx = 1;
            if (req.ReplaceFiles)
            {
                if (existingFiles.Count > 0) db.InvFInventoryOutAttachFiles.RemoveRange(existingFiles);
            }
            else if (existingFiles.Count > 0)
            {
                nextIdx = existingFiles.Max(f => f.Idx) + 1;
            }

            foreach (var f in files)
            {
                db.InvFInventoryOutAttachFiles.Add(new InvFInventoryOutAttachFile
                {
                    Idx = nextIdx++,
                    IF_InvOutNo = outNo,
                    NetworkID = master.NetworkID ?? "NET001",
                    AttachFileName = f.AttachFileName.Trim(),
                    AttachFilePath = string.IsNullOrWhiteSpace(f.AttachFilePath) ? $"/uploads/{outNo}/{f.AttachFileName.Trim()}" : f.AttachFilePath.Trim(),
                    AttachFileSpec = string.IsNullOrWhiteSpace(f.AttachFileSpec) ? "application/octet-stream" : f.AttachFileSpec.Trim(),
                    AttachFileDesc = f.AttachFileDesc?.Trim(),
                    FlagIsFilePath = f.FlagIsFilePath is "0" ? "0" : "1",
                    FlagActive = f.FlagActive is "0" ? "0" : "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var finalFiles = await db.InvFInventoryOutAttachFiles.AsNoTracking().Where(f => f.IF_InvOutNo == outNo).OrderBy(f => f.Idx).ToListAsync();
            return BizResult<InvOutProfileFullResult>.Success(new InvOutProfileFullResult(master, finalFiles));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvFInventoryOutAttachFile>> UpdateOutAttachFileAsync(int id, OutAttachFilePatch patch, string actor = "api")
    {
        var existing = await db.InvFInventoryOutAttachFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryOutAttachFile>.Missing("ErridInBrand.InvF_InventoryOut_UpdProfileX_InvF_InventoryOutAttachFileTblNotFound", "Không tìm thấy tệp đính kèm phiếu xuất kho.");

        if (patch.AttachFileName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.AttachFileName))
                return BizResult<InvFInventoryOutAttachFile>.Bad("ErridInBrand.InvF_InventoryOut_UpdProfileX_InvF_InventoryOutAttachFileTblNotFound", "Tên tệp đính kèm không được để trống.");
            existing.AttachFileName = patch.AttachFileName.Trim();
        }
        if (patch.AttachFilePath != null) existing.AttachFilePath = patch.AttachFilePath.Trim();
        if (patch.AttachFileSpec != null) existing.AttachFileSpec = patch.AttachFileSpec.Trim();
        if (patch.AttachFileDesc != null) existing.AttachFileDesc = patch.AttachFileDesc.Trim();
        if (patch.FlagIsFilePath != null) existing.FlagIsFilePath = patch.FlagIsFilePath is "0" ? "0" : "1";
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOutAttachFile>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteOutAttachFileAsync(int id)
    {
        var existing = await db.InvFInventoryOutAttachFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_UpdProfileX_InvF_InventoryOutAttachFileTblNotFound", "Không tìm thấy tệp đính kèm phiếu xuất kho.");
        db.InvFInventoryOutAttachFiles.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 5/12: InvF_InvOut/LoadMst_MarketArea ──
    public async Task<BizResult<MstMarketArea>> CreateMarketAreaAsync(MstMarketArea input, string actor = "api")
    {
        var code = (input.MarketAreaCode ?? "").Trim();
        var name = (input.MarketAreaName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return BizResult<MstMarketArea>.Bad("ErrInBrand.Mst_MarketArea_Save_InvalidMarketAreaCode", "Mã và tên vùng thị trường không được để trống.");
        if (await db.MstMarketAreas.AnyAsync(x => x.MarketAreaCode == code))
            return BizResult<MstMarketArea>.Conflict("Mst_MarketArea_CheckDB_MarketAreaExist", $"Mã vùng thị trường '{code}' đã tồn tại.");

        input.MarketAreaCode = code;
        input.MarketAreaName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstMarketAreas.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstMarketArea>.Success(input);
    }

    public async Task<BizResult<MstMarketArea>> UpdateMarketAreaAsync(int id, MarketAreaPatch patch, string actor = "api")
    {
        var existing = await db.MstMarketAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstMarketArea>.Missing("Mst_MarketArea_CheckDB_MarketAreaNotFound", "Không tìm thấy vùng thị trường.");

        if (patch.MarketAreaName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.MarketAreaName))
                return BizResult<MstMarketArea>.Bad("ErrInBrand.Mst_MarketArea_Save_InvalidMarketAreaCode", "Tên vùng thị trường không được để trống.");
            existing.MarketAreaName = patch.MarketAreaName.Trim();
        }
        if (patch.MarketAreaType != null) existing.MarketAreaType = patch.MarketAreaType.Trim();
        if (patch.MarketAreaDesc != null) existing.MarketAreaDesc = patch.MarketAreaDesc.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstMarketArea>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteMarketAreaAsync(int id)
    {
        var existing = await db.MstMarketAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("Mst_MarketArea_CheckDB_MarketAreaNotFound", "Không tìm thấy vùng thị trường.");
        db.MstMarketAreas.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 6/12 & 7/12: LoadMst_Province / Mst_District / LoadMst_Ward ──
    public async Task<BizResult<MstProvince>> CreateProvinceAsync(MstProvince input, string actor = "api")
    {
        var code = (input.ProvinceCode ?? "").Trim();
        var name = (input.ProvinceName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstProvince>.Bad("ErridInBrand.Mst_Province_Create_InvalidProvinceCode", "Mã tỉnh/thành phố không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstProvince>.Bad("ErridInBrand.Mst_Province_Create_InvalidProvinceName", "Tên tỉnh/thành phố không được để trống.");
        if (await db.MstProvinces.AnyAsync(x => x.ProvinceCode == code))
            return BizResult<MstProvince>.Conflict("ErridInBrand.Mst_Province_CheckDB_ProvinceExist", $"Mã tỉnh/thành '{code}' đã tồn tại.");

        input.ProvinceCode = code;
        input.ProvinceName = name;
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstProvinces.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstProvince>.Success(input);
    }

    public async Task<BizResult<MstProvince>> UpdateProvinceAsync(int id, ProvincePatch patch, string actor = "api")
    {
        var existing = await db.MstProvinces.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstProvince>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", "Không tìm thấy tỉnh/thành phố.");
        if (patch.ProvinceName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.ProvinceName))
                return BizResult<MstProvince>.Bad("ErridInBrand.Mst_Province_Update_InvalidProvinceName", "Tên tỉnh/thành phố không được để trống.");
            existing.ProvinceName = patch.ProvinceName.Trim();
        }
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstProvince>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteProvinceAsync(int id)
    {
        var existing = await db.MstProvinces.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", "Không tìm thấy tỉnh/thành phố.");
        db.MstProvinces.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<BizResult<MstDistrict>> CreateDistrictAsync(MstDistrict input, string actor = "api")
    {
        var code = (input.DistrictCode ?? "").Trim();
        var prov = (input.ProvinceCode ?? "").Trim();
        var name = (input.DistrictName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstDistrict>.Bad("ErridInBrand.Mst_District_Create_InvalidDistrictCode", "Mã quận/huyện không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstDistrict>.Bad("ErridInBrand.Mst_District_Create_InvalidDistrictName", "Tên quận/huyện không được để trống.");
        if (!await db.MstProvinces.AsNoTracking().AnyAsync(p => p.ProvinceCode == prov))
            return BizResult<MstDistrict>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{prov}'.");
        if (await db.MstDistricts.AnyAsync(x => x.DistrictCode == code))
            return BizResult<MstDistrict>.Conflict("ErridInBrand.Mst_District_CheckDB_DistrictExist", $"Mã quận/huyện '{code}' đã tồn tại.");

        input.DistrictCode = code;
        input.ProvinceCode = prov;
        input.DistrictName = name;
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstDistricts.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstDistrict>.Success(input);
    }

    public async Task<BizResult<MstDistrict>> UpdateDistrictAsync(int id, DistrictPatch patch, string actor = "api")
    {
        var existing = await db.MstDistricts.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstDistrict>.Missing("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", "Không tìm thấy quận/huyện.");
        if (patch.ProvinceCode != null)
        {
            var prov = patch.ProvinceCode.Trim();
            if (!await db.MstProvinces.AsNoTracking().AnyAsync(p => p.ProvinceCode == prov))
                return BizResult<MstDistrict>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{prov}'.");
            existing.ProvinceCode = prov;
        }
        if (patch.DistrictName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.DistrictName))
                return BizResult<MstDistrict>.Bad("ErridInBrand.Mst_District_Update_InvalidDistrictName", "Tên quận/huyện không được để trống.");
            existing.DistrictName = patch.DistrictName.Trim();
        }
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstDistrict>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteDistrictAsync(int id)
    {
        var existing = await db.MstDistricts.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", "Không tìm thấy quận/huyện.");
        db.MstDistricts.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<BizResult<MstWard>> CreateWardAsync(MstWard input, string actor = "api")
    {
        var code = (input.WardCode ?? "").Trim();
        var prov = (input.ProvinceCode ?? "").Trim();
        var dist = (input.DistrictCode ?? "").Trim();
        var name = (input.WardName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return BizResult<MstWard>.Bad("ErridInBrand.Mst_Ward_CheckDB_WardNotFound", "Mã và tên phường/xã không được để trống.");
        if (!await db.MstProvinces.AsNoTracking().AnyAsync(p => p.ProvinceCode == prov))
            return BizResult<MstWard>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{prov}'.");
        if (!await db.MstDistricts.AsNoTracking().AnyAsync(d => d.DistrictCode == dist && d.ProvinceCode == prov))
            return BizResult<MstWard>.Missing("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy quận/huyện '{dist}' thuộc tỉnh '{prov}'.");
        if (await db.MstWards.AnyAsync(w => w.WardCode == code))
            return BizResult<MstWard>.Conflict("ErridInBrand.Mst_Ward_CheckDB_WardExist", $"Mã phường/xã '{code}' đã tồn tại.");

        input.WardCode = code;
        input.ProvinceCode = prov;
        input.DistrictCode = dist;
        input.WardName = name;
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstWards.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstWard>.Success(input);
    }

    public async Task<BizResult<MstWard>> UpdateWardAsync(int id, WardPatch patch, string actor = "api")
    {
        var existing = await db.MstWards.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstWard>.Missing("ErridInBrand.Mst_Ward_CheckDB_WardNotFound", "Không tìm thấy phường/xã.");

        var nextProv = patch.ProvinceCode != null ? patch.ProvinceCode.Trim() : existing.ProvinceCode;
        var nextDist = patch.DistrictCode != null ? patch.DistrictCode.Trim() : existing.DistrictCode;
        if (patch.ProvinceCode != null && !await db.MstProvinces.AsNoTracking().AnyAsync(p => p.ProvinceCode == nextProv))
            return BizResult<MstWard>.Missing("ErridInBrand.Mst_Province_CheckDB_ProvinceNotFound", $"Không tìm thấy tỉnh/thành '{nextProv}'.");
        if ((patch.DistrictCode != null || patch.ProvinceCode != null) && !await db.MstDistricts.AsNoTracking().AnyAsync(d => d.DistrictCode == nextDist && d.ProvinceCode == nextProv))
            return BizResult<MstWard>.Missing("ErridInBrand.Mst_District_CheckDB_DistrictNotFound", $"Không tìm thấy quận/huyện '{nextDist}' thuộc tỉnh '{nextProv}'.");

        existing.ProvinceCode = nextProv;
        existing.DistrictCode = nextDist;
        if (patch.WardName != null) existing.WardName = patch.WardName.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstWard>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteWardAsync(int id)
    {
        var existing = await db.MstWards.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Ward_CheckDB_WardNotFound", "Không tìm thấy phường/xã.");
        db.MstWards.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 8/12: Mst_CTE/ShowPopupMappingCTE_KDE ──
    public async Task<BizResult<List<CteKde>>> SaveCteKdeMappingAsync(CteKdeMappingSaveRequest req, string actor = "api")
    {
        var cteCode = (req.CTECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(cteCode))
            return BizResult<List<CteKde>>.Bad("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", "Mã sự kiện CTE không được để trống.");

        var cte = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.CTECode == cteCode);
        if (cte == null)
            return BizResult<List<CteKde>>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", $"Không tìm thấy sự kiện CTE '{cteCode}'.");

        var items = req.Items?.Where(i => !string.IsNullOrWhiteSpace(i.KDECode)).ToList() ?? [];
        if (items.Count == 0)
            return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_Save_InputCTE_KDENotFound", "Phải chọn ít nhất 1 KDE để mapping với CTE.");

        foreach (var it in items)
        {
            var fView = string.IsNullOrWhiteSpace(it.FlagOSOrgView) ? "1" : it.FlagOSOrgView.Trim();
            var fKey = string.IsNullOrWhiteSpace(it.FlagKey) ? "0" : it.FlagKey.Trim();
            if (fView is not ("0" or "1"))
                return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_Save_InvalidFlagOSOrgView", $"FlagOSOrgView '{fView}' của KDE '{it.KDECode}' phải là 0 hoặc 1.");
            if (fKey is not ("0" or "1"))
                return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_Save_InvalidFlagKey", $"FlagKey '{fKey}' của KDE '{it.KDECode}' phải là 0 hoặc 1.");
        }

        if (!items.Any(i => (i.FlagKey ?? "0").Trim() == "1"))
            return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_Save_MustHasAtLeastOneKeyPerCTE", $"Sự kiện '{cteCode}' phải có ít nhất 1 KDE đánh dấu FlagKey = 1.");

        var kdeList = await db.MstKDEs.AsNoTracking().ToListAsync();
        var kdeMap = kdeList.ToDictionary(k => k.KDECode, StringComparer.OrdinalIgnoreCase);
        int listCount = 0;
        var seenKde = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            var kc = it.KDECode.Trim();
            if (!seenKde.Add(kc))
                return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_CheckDB_CTEKDEExist", $"KDE '{kc}' bị trùng trong danh sách mapping.");
            if (!kdeMap.TryGetValue(kc, out var kdeObj))
                return BizResult<List<CteKde>>.Missing("ErridInBrand.CTE_KDE_Save_Mst_KDENotFound", $"Không tìm thấy KDE '{kc}'.");
            if (kdeObj.FlagList == "1") listCount++;
        }
        if (listCount > 1)
            return BizResult<List<CteKde>>.Bad("ErridInBrand.CTE_KDE_Save_AllowOnlyOneListPerCTE", $"Mỗi sự kiện CTE chỉ cho phép tối đa 1 KDE dạng danh sách (FlagList = 1).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            if (req.Scoped && req.ScopeKDECodes is { Count: > 0 })
            {
                var scopeSet = req.ScopeKDECodes.Select(s => s.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var oldScoped = await db.CteKdes.Where(x => x.CTECode == cteCode).ToListAsync();
                var toRemove = oldScoped.Where(x => scopeSet.Contains(x.KDECode) || seenKde.Contains(x.KDECode)).ToList();
                if (toRemove.Count > 0) db.CteKdes.RemoveRange(toRemove);
            }
            else
            {
                var oldAll = await db.CteKdes.Where(x => x.CTECode == cteCode).ToListAsync();
                if (oldAll.Count > 0) db.CteKdes.RemoveRange(oldAll);
            }

            var saved = new List<CteKde>();
            foreach (var it in items)
            {
                var kdeObj = kdeMap[it.KDECode.Trim()];
                var row = new CteKde
                {
                    CTECode = cteCode,
                    KDECode = kdeObj.KDECode,
                    NetworkID = "NET001",
                    TplNWType = string.IsNullOrWhiteSpace(it.TplNWType) ? cte.TplNWType : it.TplNWType.Trim(),
                    FlagOSOrgView = string.IsNullOrWhiteSpace(it.FlagOSOrgView) ? "1" : it.FlagOSOrgView.Trim(),
                    FlagKey = string.IsNullOrWhiteSpace(it.FlagKey) ? "0" : it.FlagKey.Trim(),
                    LogLUDTime = now,
                    LogLUBy = actor,
                    KDEDesc = kdeObj.KDEDesc,
                    mkde_DataType = kdeObj.DataType,
                    mkde_RefNoList = kdeObj.RefNoList,
                    mkde_FlagList = kdeObj.FlagList
                };
                db.CteKdes.Add(row);
                saved.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<CteKde>>.Success(saved);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<CteKde>> UpdateCteKdeAsync(int id, CteKdePatch patch, string actor = "api")
    {
        var existing = await db.CteKdes.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<CteKde>.Missing("ErridInBrand.CTE_KDE_CheckDB_CTEKDENotFound", "Không tìm thấy cấu hình mapping CTE-KDE.");
        if (patch.FlagOSOrgView != null)
        {
            var fv = patch.FlagOSOrgView.Trim();
            if (fv is not ("0" or "1"))
                return BizResult<CteKde>.Bad("ErridInBrand.CTE_KDE_Save_InvalidFlagOSOrgView", "FlagOSOrgView phải là 0 hoặc 1.");
            existing.FlagOSOrgView = fv;
        }
        if (patch.FlagKey != null)
        {
            var fk = patch.FlagKey.Trim();
            if (fk is not ("0" or "1"))
                return BizResult<CteKde>.Bad("ErridInBrand.CTE_KDE_Save_InvalidFlagKey", "FlagKey phải là 0 hoặc 1.");
            existing.FlagKey = fk;
        }
        if (patch.TplNWType != null) existing.TplNWType = patch.TplNWType.Trim();
        existing.LogLUDTime = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<CteKde>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteCteKdeAsync(int id)
    {
        var existing = await db.CteKdes.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.CTE_KDE_CheckDB_CTEKDENotFound", "Không tìm thấy cấu hình mapping CTE-KDE.");
        db.CteKdes.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 9/12: Mst_Customer/MainInformation ──
    public async Task<BizResult<MstCustomer>> SaveCustomerMainInfoAsync(CustomerMainInfoRequest req, string actor = "api")
    {
        var code = (req.CustomerCode ?? "").Trim();
        var name = (req.CustomerName ?? "").Trim();
        var ctype = string.IsNullOrWhiteSpace(req.CustomerType) ? "CANHAN" : req.CustomerType.Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstCustomer>.Bad("ErridInBrand.Mst_Customer_Create_InvalidCtmCode", "Mã khách hàng không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstCustomer>.Bad("ErridInBrand.Mst_Customer_Create_InvalidCtmName", "Tên khách hàng không được để trống.");

        var typeObj = await db.MstCustomerTypes.AsNoTracking().FirstOrDefaultAsync(t => t.CustomerType == ctype);
        if (typeObj == null)
            return BizResult<MstCustomer>.Bad("ErridInBrand.Mst_Customer_Create_InvalidCtmType", $"Loại khách hàng '{ctype}' không hợp lệ.");

        var sys = string.IsNullOrWhiteSpace(req.CustomerCodeSys) ? $"CTMSYS.{code}" : req.CustomerCodeSys.Trim();
        var existing = await db.Customers.FirstOrDefaultAsync(c => c.CustomerCodeSys == sys || c.CustomerCode == code);
        var now = UtcNow();
        if (existing != null && string.IsNullOrWhiteSpace(req.CustomerCodeSys))
            return BizResult<MstCustomer>.Conflict("ErridInBrand.Mst_Customer_CheckDB_CustomerExist", $"Mã khách hàng '{code}' đã tồn tại.");

        var prov = !string.IsNullOrWhiteSpace(req.ProvinceCode) ? await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(p => p.ProvinceCode == req.ProvinceCode.Trim()) : null;
        var dist = !string.IsNullOrWhiteSpace(req.DistrictCode) ? await db.MstDistricts.AsNoTracking().FirstOrDefaultAsync(d => d.DistrictCode == req.DistrictCode.Trim()) : null;
        var ward = !string.IsNullOrWhiteSpace(req.WardCode) ? await db.MstWards.AsNoTracking().FirstOrDefaultAsync(w => w.WardCode == req.WardCode.Trim()) : null;
        var grp = !string.IsNullOrWhiteSpace(req.CustomerGrpCode) ? await db.MstCustomerGroups.AsNoTracking().FirstOrDefaultAsync(g => g.CustomerGrpCode == req.CustomerGrpCode.Trim()) : null;
        var src = !string.IsNullOrWhiteSpace(req.CustomerSourceCode) ? await db.MstCustomerSources.AsNoTracking().FirstOrDefaultAsync(s => s.CustomerSourceCode == req.CustomerSourceCode.Trim()) : null;
        var area = !string.IsNullOrWhiteSpace(req.AreaCode) ? await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaCode == req.AreaCode.Trim()) : null;

        if (existing == null)
        {
            existing = new MstCustomer
            {
                OrgID = "ORG001",
                NetworkID = "NET001",
                CustomerCodeSys = sys,
                CustomerCode = code,
                CustomerName = name,
                CustomerType = typeObj.CustomerType,
                mct_CustomerTypeName = typeObj.CustomerTypeName,
                CustomerGrpCode = req.CustomerGrpCode?.Trim(),
                mcg_CustomerGrpName = grp?.CustomerGrpName,
                CustomerSourceCode = req.CustomerSourceCode?.Trim(),
                mcs_CustomerSourceName = src?.CustomerSourceName,
                CustomerGender = string.IsNullOrWhiteSpace(req.CustomerGender) ? "MALE" : req.CustomerGender.Trim().ToUpperInvariant(),
                CustomerPhoneNo = req.CustomerPhoneNo?.Trim(),
                CustomerMobilePhone = req.CustomerMobilePhone?.Trim(),
                CustomerAddress = req.CustomerAddress?.Trim(),
                ProvinceCode = req.ProvinceCode?.Trim(),
                mp_ProvinceName = prov?.ProvinceName,
                DistrictCode = req.DistrictCode?.Trim(),
                md_DistrictName = dist?.DistrictName,
                WardCode = req.WardCode?.Trim(),
                mw_WardName = ward?.WardName,
                AreaCode = req.AreaCode?.Trim(),
                ma_AreaName = area?.AreaName,
                CustomerAvatarName = req.CustomerAvatarName?.Trim(),
                CustomerAvatarSpec = req.CustomerAvatarSpec?.Trim(),
                FlagDealer = req.FlagDealer is "1" ? "1" : "0",
                FlagSupplier = req.FlagSupplier is "1" ? "1" : "0",
                FlagShipper = req.FlagShipper is "1" ? "1" : "0",
                FlagEndUser = req.FlagEndUser is "0" ? "0" : "1",
                FlagBank = req.FlagBank is "1" ? "1" : "0",
                FlagInsurrance = req.FlagInsurrance is "1" ? "1" : "0",
                FlagActive = req.FlagActive is "0" ? "0" : "1",
                Remark = req.Remark?.Trim(),
                Network_NNTFullName = "Công ty CP Giải pháp InBrand",
                CreateDTimeUTC = now,
                CreateBy = actor,
                LUDTimeUTC = now,
                LUBy = actor,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            db.Customers.Add(existing);
        }
        else
        {
            existing.CustomerName = name;
            existing.CustomerType = typeObj.CustomerType;
            existing.mct_CustomerTypeName = typeObj.CustomerTypeName;
            existing.CustomerGrpCode = req.CustomerGrpCode?.Trim();
            existing.mcg_CustomerGrpName = grp?.CustomerGrpName;
            existing.CustomerSourceCode = req.CustomerSourceCode?.Trim();
            existing.mcs_CustomerSourceName = src?.CustomerSourceName;
            if (!string.IsNullOrWhiteSpace(req.CustomerGender)) existing.CustomerGender = req.CustomerGender.Trim().ToUpperInvariant();
            existing.CustomerPhoneNo = req.CustomerPhoneNo?.Trim();
            existing.CustomerMobilePhone = req.CustomerMobilePhone?.Trim();
            existing.CustomerAddress = req.CustomerAddress?.Trim();
            existing.ProvinceCode = req.ProvinceCode?.Trim();
            existing.mp_ProvinceName = prov?.ProvinceName;
            existing.DistrictCode = req.DistrictCode?.Trim();
            existing.md_DistrictName = dist?.DistrictName;
            existing.WardCode = req.WardCode?.Trim();
            existing.mw_WardName = ward?.WardName;
            existing.AreaCode = req.AreaCode?.Trim();
            existing.ma_AreaName = area?.AreaName;
            if (req.FlagDealer != null) existing.FlagDealer = req.FlagDealer is "1" ? "1" : "0";
            if (req.FlagSupplier != null) existing.FlagSupplier = req.FlagSupplier is "1" ? "1" : "0";
            if (req.FlagShipper != null) existing.FlagShipper = req.FlagShipper is "1" ? "1" : "0";
            if (req.FlagEndUser != null) existing.FlagEndUser = req.FlagEndUser is "1" ? "1" : "0";
            if (req.FlagBank != null) existing.FlagBank = req.FlagBank is "1" ? "1" : "0";
            if (req.FlagInsurrance != null) existing.FlagInsurrance = req.FlagInsurrance is "1" ? "1" : "0";
            if (req.FlagActive != null) existing.FlagActive = req.FlagActive is "0" ? "0" : "1";
            if (req.Remark != null) existing.Remark = req.Remark.Trim();
            existing.LUDTimeUTC = now;
            existing.LUBy = actor;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
        }

        await db.SaveChangesAsync();
        return BizResult<MstCustomer>.Success(existing);
    }

    public async Task<BizResult<MstCustomer>> UpdateCustomerMainInfoAsync(int id, CustomerMainInfoPatch patch, string actor = "api")
    {
        var existing = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstCustomer>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy khách hàng.");

        if (patch.CustomerName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.CustomerName))
                return BizResult<MstCustomer>.Bad("ErridInBrand.Mst_Customer_Update_InvalidCtmName", "Tên khách hàng không được để trống.");
            existing.CustomerName = patch.CustomerName.Trim();
        }
        if (patch.CustomerType != null)
        {
            var typeObj = await db.MstCustomerTypes.AsNoTracking().FirstOrDefaultAsync(t => t.CustomerType == patch.CustomerType.Trim());
            if (typeObj == null)
                return BizResult<MstCustomer>.Bad("ErridInBrand.Mst_Customer_Create_InvalidCtmType", $"Loại khách hàng '{patch.CustomerType}' không hợp lệ.");
            existing.CustomerType = typeObj.CustomerType;
            existing.mct_CustomerTypeName = typeObj.CustomerTypeName;
        }
        if (patch.CustomerGrpCode != null)
        {
            existing.CustomerGrpCode = patch.CustomerGrpCode.Trim();
            var grp = await db.MstCustomerGroups.AsNoTracking().FirstOrDefaultAsync(g => g.CustomerGrpCode == existing.CustomerGrpCode);
            existing.mcg_CustomerGrpName = grp?.CustomerGrpName;
        }
        if (patch.CustomerSourceCode != null)
        {
            existing.CustomerSourceCode = patch.CustomerSourceCode.Trim();
            var src = await db.MstCustomerSources.AsNoTracking().FirstOrDefaultAsync(s => s.CustomerSourceCode == existing.CustomerSourceCode);
            existing.mcs_CustomerSourceName = src?.CustomerSourceName;
        }
        if (patch.CustomerGender != null) existing.CustomerGender = patch.CustomerGender.Trim().ToUpperInvariant();
        if (patch.CustomerPhoneNo != null) existing.CustomerPhoneNo = patch.CustomerPhoneNo.Trim();
        if (patch.CustomerMobilePhone != null) existing.CustomerMobilePhone = patch.CustomerMobilePhone.Trim();
        if (patch.CustomerAddress != null) existing.CustomerAddress = patch.CustomerAddress.Trim();
        if (patch.ProvinceCode != null)
        {
            existing.ProvinceCode = patch.ProvinceCode.Trim();
            existing.mp_ProvinceName = (await db.MstProvinces.AsNoTracking().FirstOrDefaultAsync(p => p.ProvinceCode == existing.ProvinceCode))?.ProvinceName;
        }
        if (patch.DistrictCode != null)
        {
            existing.DistrictCode = patch.DistrictCode.Trim();
            existing.md_DistrictName = (await db.MstDistricts.AsNoTracking().FirstOrDefaultAsync(d => d.DistrictCode == existing.DistrictCode))?.DistrictName;
        }
        if (patch.WardCode != null)
        {
            existing.WardCode = patch.WardCode.Trim();
            existing.mw_WardName = (await db.MstWards.AsNoTracking().FirstOrDefaultAsync(w => w.WardCode == existing.WardCode))?.WardName;
        }
        if (patch.AreaCode != null)
        {
            existing.AreaCode = patch.AreaCode.Trim();
            existing.ma_AreaName = (await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaCode == existing.AreaCode))?.AreaName;
        }
        if (patch.FlagDealer != null) existing.FlagDealer = patch.FlagDealer is "1" ? "1" : "0";
        if (patch.FlagSupplier != null) existing.FlagSupplier = patch.FlagSupplier is "1" ? "1" : "0";
        if (patch.FlagShipper != null) existing.FlagShipper = patch.FlagShipper is "1" ? "1" : "0";
        if (patch.FlagEndUser != null) existing.FlagEndUser = patch.FlagEndUser is "1" ? "1" : "0";
        if (patch.FlagBank != null) existing.FlagBank = patch.FlagBank is "1" ? "1" : "0";
        if (patch.FlagInsurrance != null) existing.FlagInsurrance = patch.FlagInsurrance is "1" ? "1" : "0";
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

        var now = UtcNow();
        existing.LUDTimeUTC = now;
        existing.LUBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstCustomer>.Success(existing);
    }

    // ── 10/12: Mst_Customer/Modals (Customer_DynamicField & CheckDuplicate) ──
    public async Task<BizResult<CustomerDynamicField>> SaveCustomerDynamicFieldAsync(CustomerDynamicFieldSaveRequest req, string actor = "api")
    {
        var code = (req.Code ?? "").Trim();
        var title = (req.Title ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<CustomerDynamicField>.Bad("ErridnDMS.Customer_DynamicField_SaveX_Input_TblInvalid", "Mã trường động (Code) không được để trống.");
        if (!string.Equals(req.Action, "delete", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(title))
            return BizResult<CustomerDynamicField>.Bad("ErridnDMS.Customer_DynamicField_SaveX_Input_TblInvalid", "Tên trường động (Title) không được để trống.");

        var row = await db.CustomerDynamicFields.FirstOrDefaultAsync();
        var now = UtcNow();
        if (row == null)
        {
            if (string.Equals(req.Action, "delete", StringComparison.OrdinalIgnoreCase))
                return BizResult<CustomerDynamicField>.Missing("ErridnDMS.Customer_DynamicField_CheckDB_OrganNotFound", "Chưa có cấu hình trường động khách hàng.");
            row = new CustomerDynamicField { OrgID = "ORG001", NetworkID = "NET001", Detail = "[]", FlagActive = "1", LogLUDTimeUTC = now, LogLUBy = actor };
            db.CustomerDynamicFields.Add(row);
        }

        List<CustomerDynamicFieldParamDto> items;
        try
        {
            items = JsonSerializer.Deserialize<List<CustomerDynamicFieldParamDto>>(row.Detail ?? "[]") ?? [];
        }
        catch
        {
            items = [];
        }

        if (string.Equals(req.Action, "delete", StringComparison.OrdinalIgnoreCase))
        {
            var removed = items.RemoveAll(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
            if (removed == 0)
                return BizResult<CustomerDynamicField>.Missing("ErridnDMS.Customer_DynamicField_SaveX_Input_TblNotFound", $"Không tìm thấy trường động '{code}'.");
        }
        else
        {
            var existingItem = items.FirstOrDefault(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase));
            if (existingItem != null)
            {
                existingItem.Title = title;
                existingItem.DataType = req.DataType;
                existingItem.ControlType = req.ControlType;
                if (req.DefaultValue != null) existingItem.DefaultValue = req.DefaultValue.Trim();
            }
            else
            {
                items.Add(new CustomerDynamicFieldParamDto
                {
                    Code = code,
                    Title = title,
                    DataType = req.DataType > 0 ? req.DataType : 1,
                    ControlType = req.ControlType,
                    DefaultValue = req.DefaultValue?.Trim()
                });
            }
        }

        row.Detail = JsonSerializer.Serialize(items);
        row.LogLUDTimeUTC = now;
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<CustomerDynamicField>.Success(row);
    }

    public async Task<List<MstCustomer>> CheckCustomerDuplicateAsync(string? customerCode, string? customerName, string? phone)
    {
        var q = db.Customers.AsNoTracking().AsQueryable();
        var hasFilter = false;
        if (!string.IsNullOrWhiteSpace(customerCode))
        {
            var pat = $"%{customerCode.Trim()}%";
            q = q.Where(c => EF.Functions.Like(c.CustomerCode, pat) || EF.Functions.Like(c.CustomerCodeSys, pat));
            hasFilter = true;
        }
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            q = q.Where(c => EF.Functions.Like(c.CustomerName, pat));
            hasFilter = true;
        }
        if (!string.IsNullOrWhiteSpace(phone))
        {
            var pat = $"%{phone.Trim()}%";
            q = q.Where(c => (c.CustomerPhoneNo != null && EF.Functions.Like(c.CustomerPhoneNo, pat))
                          || (c.CustomerMobilePhone != null && EF.Functions.Like(c.CustomerMobilePhone, pat)));
            hasFilter = true;
        }
        return hasFilter ? await q.OrderBy(c => c.CustomerCode).Take(20).AsNoTracking().ToListAsync() : [];
    }

    // ── 11/12: Mst_LoyaltyProgram/LoadTable_Mst_LoyaltyProgramDtl ──
    public async Task<BizResult<MstLoyaltyProgramDtl>> UpsertLoyaltyProgramDtlAsync(MstLoyaltyProgramDtl input, string actor = "api")
    {
        var progSys = (input.ProgramNoSys ?? "").Trim();
        var prodCode = (input.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(progSys))
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidProgramNoSys", "Mã chương trình (ProgramNoSys) không được để trống.");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProductCode", "Mã sản phẩm không được để trống.");
        if (input.ValPoint < 0 || (input.ValeTEMCoin.HasValue && input.ValeTEMCoin.Value < 0))
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", "Điểm tích lũy và eTEM coin không được âm.");

        var prog = await db.MstLoyaltyPrograms.AsNoTracking().FirstOrDefaultAsync(x => x.ProgramNoSys == progSys || x.ProgramNo == progSys);
        if (prog == null)
            return BizResult<MstLoyaltyProgramDtl>.Missing("ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", $"Không tìm thấy chương trình tích điểm '{progSys}'.");

        var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prodCode || p.Code == prodCode);
        if (prd == null)
            return BizResult<MstLoyaltyProgramDtl>.Missing("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProductCode", $"Không tìm thấy sản phẩm '{prodCode}'.");

        var pKey = prd.ProductCode ?? prd.Code;
        var now = UtcNow();
        var existing = await db.MstLoyaltyProgramDtls.FirstOrDefaultAsync(d => d.ProgramNoSys == prog.ProgramNoSys && d.ProductCode == pKey);
        if (existing != null)
        {
            existing.ValPoint = input.ValPoint;
            existing.ValeTEMCoin = input.ValeTEMCoin;
            if (!string.IsNullOrWhiteSpace(input.FlagActive)) existing.FlagActive = input.FlagActive is "0" ? "0" : "1";
            if (!string.IsNullOrWhiteSpace(input.Remark)) existing.Remark = input.Remark.Trim();
            existing.ProductGrpCode = prd.ProductGrpCode ?? existing.ProductGrpCode;
            existing.ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
            existing.ProductName = prd.ProductName ?? prd.Name;
            existing.md_ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
            existing.md_ProductName = prd.ProductName ?? prd.Name;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<MstLoyaltyProgramDtl>.Success(existing);
        }

        input.OrgID ??= prog.OrgID ?? "ORG001";
        input.NetworkID ??= prog.NetworkID ?? "NET001";
        input.ProgramNoSys = prog.ProgramNoSys;
        input.ProductGrpCode = prd.ProductGrpCode ?? input.ProductGrpCode;
        input.ProductCode = pKey;
        input.ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
        input.ProductName = prd.ProductName ?? prd.Name;
        input.md_ProductCodeUser = prd.ProductCodeUser ?? prd.Code;
        input.md_ProductName = prd.ProductName ?? prd.Name;
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.MstLoyaltyProgramDtls.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstLoyaltyProgramDtl>.Success(input);
    }

    public async Task<BizResult<MstLoyaltyProgramDtl>> UpdateLoyaltyProgramDtlAsync(int id, LoyaltyProgramDtlPatch patch, string actor = "api")
    {
        var existing = await db.MstLoyaltyProgramDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstLoyaltyProgramDtl>.Missing("ErridInBrand.Mst_LoyaltyProgram_CreateX_Input_Mst_LoyaltyProgramDtlTblNotFound", "Không tìm thấy dòng chi tiết chương trình tích điểm.");
        if ((patch.ValPoint.HasValue && patch.ValPoint.Value < 0) || (patch.ValeTEMCoin.HasValue && patch.ValeTEMCoin.Value < 0))
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", "Điểm tích lũy và eTEM coin không được âm.");

        if (patch.ValPoint.HasValue) existing.ValPoint = patch.ValPoint.Value;
        if (patch.ValeTEMCoin.HasValue) existing.ValeTEMCoin = patch.ValeTEMCoin.Value;
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstLoyaltyProgramDtl>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteLoyaltyProgramDtlAsync(int id)
    {
        var existing = await db.MstLoyaltyProgramDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_LoyaltyProgram_CreateX_Input_Mst_LoyaltyProgramDtlTblNotFound", "Không tìm thấy dòng chi tiết chương trình tích điểm.");
        db.MstLoyaltyProgramDtls.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 12/12: Mst_Product/ProductIngredient ──
    public async Task<BizResult<ProductIngredientsSaveResult>> SaveProductIngredientsAsync(ProductIngredientsSaveRequest req, string actor = "api")
    {
        var parentCode = (req.ProductCodeParent ?? "").Trim();
        if (string.IsNullOrWhiteSpace(parentCode))
            return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Mã hàng hóa cha (ProductCodeParent) không được để trống.");

        var parentPrd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == parentCode || p.Code == parentCode);
        if (parentPrd == null)
            return BizResult<ProductIngredientsSaveResult>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{parentCode}'.");
        var parentKey = parentPrd.ProductCode ?? parentPrd.Code;

        var items = req.Items?.Where(i => !string.IsNullOrWhiteSpace(i.ProductCode)).ToList() ?? [];
        if (items.Count == 0)
            return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Danh sách thành phần nguyên liệu không được để trống.");

        var seenChild = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            if (it.Qty <= 0)
                return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng thành phần '{it.ProductCode}' phải > 0.");
            var cKey = it.ProductCode.Trim();
            if (string.Equals(cKey, parentKey, StringComparison.OrdinalIgnoreCase))
                return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Không thể chọn chính hàng hóa cha làm thành phần BOM của chính nó.");
            if (!seenChild.Add(cKey))
                return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", $"Thành phần '{cKey}' bị trùng trong danh sách.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            if (!req.Scoped)
            {
                var oldAll = await db.PrdBoms.Where(b => b.ProductCodeParent == parentKey).ToListAsync();
                if (oldAll.Count > 0) db.PrdBoms.RemoveRange(oldAll);
            }
            else
            {
                var oldScoped = await db.PrdBoms.Where(b => b.ProductCodeParent == parentKey && seenChild.Contains(b.ProductCode)).ToListAsync();
                if (oldScoped.Count > 0) db.PrdBoms.RemoveRange(oldScoped);
            }

            foreach (var it in items)
            {
                var cCode = it.ProductCode.Trim();
                var child = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == cCode || p.Code == cCode);
                if (child == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<ProductIngredientsSaveResult>.Missing("ErridInBrand.Mst_Product_CheckDB_ProductNotFound", $"Không tìm thấy hàng hóa thành phần '{cCode}'.");
                }
                var childKey = child.ProductCode ?? child.Code;
                if (string.Equals(childKey, parentKey, StringComparison.OrdinalIgnoreCase))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<ProductIngredientsSaveResult>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Không thể chọn chính hàng hóa cha làm thành phần BOM.");
                }
                db.PrdBoms.Add(new PrdBom
                {
                    OrgID = parentPrd.OrgID ?? "ORG001",
                    OrgIDParent = parentPrd.OrgID ?? "ORG001",
                    NetworkID = parentPrd.NetworkID ?? "NET001",
                    ProductCodeParent = parentKey,
                    ProductCode = childKey,
                    Qty = it.Qty,
                    FlagActive = it.FlagActive is "0" ? "0" : "1",
                    mp_ProductCode = childKey,
                    mp_ProductCodeUser = child.ProductCodeUser ?? child.Code,
                    mp_ProductName = child.ProductName ?? child.Name,
                    mp_UPBuy = child.UPBuy,
                    mp_UPSell = child.UPSell,
                    mp_UnitCode = child.UnitCode,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var finalRows = await db.PrdBoms.AsNoTracking().Where(b => b.ProductCodeParent == parentKey).OrderBy(b => b.Id).ToListAsync();
            decimal totalBuy = finalRows.Sum(r => r.mp_UPBuy * r.Qty);
            decimal totalSell = finalRows.Sum(r => r.mp_UPSell * r.Qty);
            return BizResult<ProductIngredientsSaveResult>.Success(new ProductIngredientsSaveResult(parentKey, totalBuy, totalSell, finalRows));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<PrdBom>> UpdateProductIngredientAsync(int id, ProductIngredientPatch patch, string actor = "api")
    {
        var existing = await db.PrdBoms.FirstOrDefaultAsync(b => b.Id == id);
        if (existing == null)
            return BizResult<PrdBom>.Missing("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Không tìm thấy dòng thành phần BOM.");
        if (patch.Qty.HasValue && patch.Qty.Value <= 0)
            return BizResult<PrdBom>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng thành phần BOM phải > 0.");

        if (patch.Qty.HasValue) existing.Qty = patch.Qty.Value;
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<PrdBom>.Success(existing);
    }
}
