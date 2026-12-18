using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 9 (2/12): Import/ImportErrorData ──
    Task<BizResult<StampImportErrFullResult>> SaveStampUserImportErrAsync(StampImportErrSaveRequest req, string actor = "api");
    Task<BizResult<DvpInvStampUserImportErr>> UpdateStampUserImportErrAsync(int id, StampImportErrPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteStampUserImportErrAsync(int id);

    // ── Wave 9 (4/12): InvF_InventoryOut/Lo ──
    Task<BizResult<InvInventoryBalanceLot>> UpsertBalanceLotAsync(InvInventoryBalanceLot input, string actor = "api");
    Task<BizResult<InvInventoryBalanceLot>> UpdateBalanceLotAsync(int id, InvBalanceLotPatch patch, string actor = "api");
    Task<BizResult<List<InvFInventoryOutInstLot>>> SaveInventoryOutInstLotsAsync(InvOutInstLotSaveRequest req, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryOutInstLotAsync(int id);

    // ── Wave 9 (5/12): InvF_InventoryOut/Load_Table_InvF_InventoryOutDtlExportCross ──
    Task<BizResult<InvOutExportCrossFullResult>> SaveExportCrossAsync(InvOutExportCrossSaveRequest req, string actor = "api");
    Task<BizResult<InvFInventoryOutCover>> UpdateOutCoverAsync(int id, InvOutCoverPatch patch, string actor = "api");

    // ── Wave 9 (6/12): Inv_InventoryVerifiedID_ActivateByTBH/LoadAreaByCustomer ──
    Task<BizResult<MapCustomerAndArea>> UpsertMapCustomerAndAreaAsync(MapCustomerAndArea input, string actor = "api");
    Task<BizResult<MapCustomerAndArea>> UpdateMapCustomerAndAreaAsync(int id, MapCustomerAreaPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteMapCustomerAndAreaAsync(int id);

    // ── Wave 9 (8/12): Mst_LoyaltyProgram/LoadDataMst_Product ──
    Task<BizResult<LoyaltyProgramFullResult>> SaveLoyaltyProgramAsync(LoyaltyProgramSaveRequest req, string actor = "api");
    Task<BizResult<MstLoyaltyProgram>> UpdateLoyaltyProgramAsync(int id, LoyaltyProgramPatch patch, string actor = "api");

    // ── Wave 9 (9/12, 11/12, 12/12): Mst_Area, Mst_CustomerGroup, Mst_CustomerSource (chống self-cycle parent) ──
    Task<BizResult<MstArea>> CreateAreaAsync(MstArea input, string actor = "api");
    Task<BizResult<MstArea>> UpdateAreaAsync(int id, MstAreaPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteAreaAsync(int id);

    Task<BizResult<MstCustomerGroup>> CreateCustomerGroupAsync(MstCustomerGroup input, string actor = "api");
    Task<BizResult<MstCustomerGroup>> UpdateCustomerGroupAsync(int id, MstCustomerGroupPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCustomerGroupAsync(int id);

    Task<BizResult<MstCustomerSource>> CreateCustomerSourceAsync(MstCustomerSource input, string actor = "api");
    Task<BizResult<MstCustomerSource>> UpdateCustomerSourceAsync(int id, MstCustomerSourcePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCustomerSourceAsync(int id);
}

// ── DTOs & Partial Patches Wave 9 (null = giữ nguyên, chống wipe cột khi partial PUT) ──
public class StampImportErrSaveRequest
{
    public string? IF_SUIENo { get; set; }
    public string? ImportDTime { get; set; }
    public int Qty { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public List<string> IDNoUserRemarks { get; set; } = [];
}

public class StampImportErrPatch
{
    public string? ImportDTime { get; set; }
    public int? Qty { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public record StampImportErrFullResult(DvpInvStampUserImportErr Master, List<DvpInvStampUserImportErrDtl> Details);

public class InvBalanceLotPatch
{
    public decimal? QtyTotalOK { get; set; }
    public decimal? QtyBlockOK { get; set; }
    public decimal? QtyTotalNG { get; set; }
    public decimal? QtyBlockNG { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public decimal? ValDateExpired { get; set; }
}

public class InvOutInstLotLineReq
{
    public string InvCodeOutActual { get; set; } = "";
    public string ProductLotNo { get; set; } = "";
    public decimal Qty { get; set; }
}

public class InvOutInstLotSaveRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string? ProductCodeRoot { get; set; }
    public decimal ValConvert { get; set; } = 1;
    public bool UpsertSingle { get; set; } = false;
    public List<InvOutInstLotLineReq> Lots { get; set; } = [];
}

public class InvOutExportCrossCoverReq
{
    public string ProductCodeRoot { get; set; } = "";
    public string? InvCodeOutActual { get; set; }
    public decimal Qty { get; set; }
    public decimal UPOut { get; set; }
    public decimal UPOutDesc { get; set; }
    public string? UnitCode { get; set; }
    public string? Remark { get; set; }
}

public class InvOutExportCrossSaveRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public List<InvOutExportCrossCoverReq> Covers { get; set; } = [];
    public List<InvOutInstLotLineReq> Lots { get; set; } = [];
    public List<string> SerialNos { get; set; } = [];
}

public record InvOutExportCrossFullResult(
    InvFInventoryOut Master,
    List<InvFInventoryOutCover> Covers,
    List<InvFInventoryOutInstLot> Lots,
    List<InvFInventoryOutInstSerial> Serials);

public class InvOutCoverPatch
{
    public string? InvCodeOutActual { get; set; }
    public decimal? Qty { get; set; }
    public decimal? UPOut { get; set; }
    public decimal? UPOutDesc { get; set; }
    public string? UnitCode { get; set; }
    public string? IF_InvOutStatusDtl { get; set; }
    public string? Remark { get; set; }
}

public class MapCustomerAreaPatch
{
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? mma_MarketAreaName { get; set; }
}

public class LoyaltyProgramDtlReq
{
    public string ProductCode { get; set; } = "";
    public decimal ValPoint { get; set; }
    public decimal? ValeTEMCoin { get; set; }
    public string? Remark { get; set; }
}

public class LoyaltyProgramSaveRequest
{
    public string? ProgramNoSys { get; set; }
    public string ProgramNo { get; set; } = "";
    public string ProgramName { get; set; } = "";
    public string? EffDateProgramStart { get; set; }
    public string? EffDateProgramEnd { get; set; }
    public string? EffDatePointStart { get; set; }
    public string? EffDatePointEnd { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public List<LoyaltyProgramDtlReq> Details { get; set; } = [];
}

public class LoyaltyProgramPatch
{
    public string? NetworkID { get; set; }
    public string? OrgID { get; set; }
    public string? ProgramNo { get; set; }
    public string? ProgramName { get; set; }
    public string? EffDateProgramStart { get; set; }
    public string? EffDateProgramEnd { get; set; }
    public string? EffDatePointStart { get; set; }
    public string? EffDatePointEnd { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public List<MstLoyaltyProgramDtl>? Details { get; set; }
}

public record LoyaltyProgramFullResult(MstLoyaltyProgram Master, List<MstLoyaltyProgramDtl> Details);

public class MstAreaPatch
{
    public string? AreaCodeUser { get; set; }
    public string? AreaCodeParent { get; set; }
    public int? AreaLevel { get; set; }
    public string? AreaName { get; set; }
    public string? AreaDesc { get; set; }
    public string? FlagActive { get; set; }
}

public class MstCustomerGroupPatch
{
    public string? CustomerGrpCodeParent { get; set; }
    public int? CustomerGrpLevel { get; set; }
    public string? CustomerGrpName { get; set; }
    public string? CustomerGrpDesc { get; set; }
    public string? FlagActive { get; set; }
}

public class MstCustomerSourcePatch
{
    public string? CustomerSourceCodeParent { get; set; }
    public int? CustomerSourceLevel { get; set; }
    public string? CustomerSourceName { get; set; }
    public string? CustomerSourceDesc { get; set; }
    public string? FlagActive { get; set; }
}

public record HierarchyItemVm<T>(T Item, int HLevel, string HlevelTitle);

public partial class InBrandBizService
{
    // ── Wave 9 (2/12): Import/ImportErrorData ──
    public async Task<BizResult<StampImportErrFullResult>> SaveStampUserImportErrAsync(StampImportErrSaveRequest req, string actor = "api")
    {
        var suieNo = (req.IF_SUIENo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(suieNo))
            return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_InvalidIF_SUIENo", "Mã đợt sản xuất (IF_SUIENo) không được để trống.");
        if (req.Qty <= 0)
            return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_InvalidValue", "Số lượng tem lỗi phải > 0.");

        var rawLines = req.IDNoUserRemarks ?? [];
        if (rawLines.Count == 0)
            return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblNotFound", "Danh sách nội dung tem lỗi không được trống.");

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var cleanLines = new List<string>();
        foreach (var raw in rawLines)
        {
            var val = (raw ?? "").Trim();
            if (string.IsNullOrWhiteSpace(val))
                return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblInvalid", "Nội dung tem không được trống.");
            if (!seen.Add(val))
                return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_StampUserImportErrDtlTblInvalid", $"Nội dung tem '{val}' bị lặp trong dữ liệu import.");
            cleanLines.Add(val);
        }

        if (await db.DvpInvStampUserImportErrs.AnyAsync(x => x.IF_SUIENo == suieNo))
            return BizResult<StampImportErrFullResult>.Bad("ErridInBrand.Inv_StampUserImportErr_CheckDB_StampUserErrorNoExist", $"Mã đợt sản xuất '{suieNo}' đã tồn tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var master = new DvpInvStampUserImportErr
            {
                IF_SUIENo = suieNo,
                NetworkID = "NET001",
                OrgID = "ORG001",
                ImportDTime = string.IsNullOrWhiteSpace(req.ImportDTime) ? now[..10] : req.ImportDTime.Trim(),
                Qty = req.Qty,
                FlagActive = req.FlagActive is "0" ? "0" : "1",
                Remark = req.Remark?.Trim(),
                LogLUDTime = now,
                LogLUBy = actor
            };
            db.DvpInvStampUserImportErrs.Add(master);

            var details = new List<DvpInvStampUserImportErrDtl>();
            foreach (var line in cleanLines)
            {
                var shortId = line.Length > 12 ? line[..12] : line;
                var dtl = new DvpInvStampUserImportErrDtl
                {
                    IF_SUIENo = suieNo,
                    IDNo_User = shortId,
                    IDNo_UserRemark = line,
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    FlagActive = "1",
                    LogLUDTime = now,
                    LogLUBy = actor
                };
                db.DvpInvStampUserImportErrDtls.Add(dtl);
                details.Add(dtl);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<StampImportErrFullResult>.Success(new StampImportErrFullResult(master, details));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<DvpInvStampUserImportErr>> UpdateStampUserImportErrAsync(int id, StampImportErrPatch patch, string actor = "api")
    {
        var existing = await db.DvpInvStampUserImportErrs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<DvpInvStampUserImportErr>.Missing("ErridInBrand.Inv_StampUserImportErr_CheckDB_StampUserErrorNoNotFound", "Không tìm thấy đợt import tem lỗi.");
        if (patch.Qty.HasValue && patch.Qty.Value <= 0)
            return BizResult<DvpInvStampUserImportErr>.Bad("ErridInBrand.Inv_StampUserImportErr_Save_InvalidValue", "Số lượng tem lỗi phải > 0.");

        if (patch.ImportDTime != null) existing.ImportDTime = patch.ImportDTime.Trim();
        if (patch.Qty.HasValue) existing.Qty = patch.Qty.Value;
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        existing.LogLUDTime = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<DvpInvStampUserImportErr>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteStampUserImportErrAsync(int id)
    {
        var master = await db.DvpInvStampUserImportErrs.FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<bool>.Missing("ErridInBrand.Inv_StampUserImportErr_CheckDB_StampUserErrorNoNotFound", "Không tìm thấy đợt import tem lỗi.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var dtls = await db.DvpInvStampUserImportErrDtls.Where(x => x.IF_SUIENo == master.IF_SUIENo).ToListAsync();
            db.DvpInvStampUserImportErrDtls.RemoveRange(dtls);
            db.DvpInvStampUserImportErrs.Remove(master);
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

    // ── Wave 9 (4/12): InvF_InventoryOut/Lo ──
    public async Task<BizResult<InvInventoryBalanceLot>> UpsertBalanceLotAsync(InvInventoryBalanceLot input, string actor = "api")
    {
        var invCode = (input.InvCode ?? "").Trim();
        var prodCode = (input.ProductCode ?? "").Trim();
        var lotNo = (input.ProductLotNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<InvInventoryBalanceLot>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", "Mã kho không được để trống.");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<InvInventoryBalanceLot>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa không được để trống.");
        if (string.IsNullOrWhiteSpace(lotNo))
            return BizResult<InvInventoryBalanceLot>.Bad("ErridInBrand.Inv_InventoryBalanceLot_Get", "Số lô (ProductLotNo) không được để trống.");
        if (input.QtyTotalOK < 0 || input.QtyBlockOK < 0 || input.QtyTotalNG < 0 || input.QtyBlockNG < 0)
            return BizResult<InvInventoryBalanceLot>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng tồn kho theo lô không được âm.");

        var now = UtcNow();
        var existing = await db.InvInventoryBalanceLots.FirstOrDefaultAsync(x => x.InvCode == invCode && x.ProductCode == prodCode && x.ProductLotNo == lotNo);
        if (existing != null)
        {
            existing.QtyTotalOK = input.QtyTotalOK;
            existing.QtyBlockOK = input.QtyBlockOK;
            existing.QtyAvailOK = Math.Max(0, input.QtyTotalOK - input.QtyBlockOK);
            existing.QtyTotalNG = input.QtyTotalNG;
            existing.QtyBlockNG = input.QtyBlockNG;
            existing.QtyAvailNG = Math.Max(0, input.QtyTotalNG - input.QtyBlockNG);
            if (!string.IsNullOrWhiteSpace(input.ProductionDate)) existing.ProductionDate = input.ProductionDate.Trim();
            if (!string.IsNullOrWhiteSpace(input.ExpiredDate)) existing.ExpiredDate = input.ExpiredDate.Trim();
            if (input.ValDateExpired.HasValue) existing.ValDateExpired = input.ValDateExpired;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<InvInventoryBalanceLot>.Success(existing);
        }

        input.InvCode = invCode;
        input.ProductCode = prodCode;
        input.ProductLotNo = lotNo;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.QtyAvailOK = Math.Max(0, input.QtyTotalOK - input.QtyBlockOK);
        input.QtyAvailNG = Math.Max(0, input.QtyTotalNG - input.QtyBlockNG);
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.InvInventoryBalanceLots.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalanceLot>.Success(input);
    }

    public async Task<BizResult<InvInventoryBalanceLot>> UpdateBalanceLotAsync(int id, InvBalanceLotPatch patch, string actor = "api")
    {
        var existing = await db.InvInventoryBalanceLots.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvInventoryBalanceLot>.Missing("ErridInBrand.Inv_InventoryBalanceLot_Get", "Không tìm thấy tồn kho theo lô.");
        if ((patch.QtyTotalOK.HasValue && patch.QtyTotalOK.Value < 0)
            || (patch.QtyBlockOK.HasValue && patch.QtyBlockOK.Value < 0)
            || (patch.QtyTotalNG.HasValue && patch.QtyTotalNG.Value < 0)
            || (patch.QtyBlockNG.HasValue && patch.QtyBlockNG.Value < 0))
            return BizResult<InvInventoryBalanceLot>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng tồn kho theo lô không được âm.");

        if (patch.QtyTotalOK.HasValue) existing.QtyTotalOK = patch.QtyTotalOK.Value;
        if (patch.QtyBlockOK.HasValue) existing.QtyBlockOK = patch.QtyBlockOK.Value;
        if (patch.QtyTotalNG.HasValue) existing.QtyTotalNG = patch.QtyTotalNG.Value;
        if (patch.QtyBlockNG.HasValue) existing.QtyBlockNG = patch.QtyBlockNG.Value;
        if (patch.ProductionDate != null) existing.ProductionDate = patch.ProductionDate.Trim();
        if (patch.ExpiredDate != null) existing.ExpiredDate = patch.ExpiredDate.Trim();
        if (patch.ValDateExpired.HasValue) existing.ValDateExpired = patch.ValDateExpired;

        existing.QtyAvailOK = Math.Max(0, existing.QtyTotalOK - existing.QtyBlockOK);
        existing.QtyAvailNG = Math.Max(0, existing.QtyTotalNG - existing.QtyBlockNG);
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalanceLot>.Success(existing);
    }

    public async Task<BizResult<List<InvFInventoryOutInstLot>>> SaveInventoryOutInstLotsAsync(InvOutInstLotSaveRequest req, string actor = "api")
    {
        var outNo = (req.IF_InvOutNo ?? "").Trim();
        var prodCode = (req.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(outNo))
            return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa không được để trống.");

        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == outNo);
        if (master == null)
            return BizResult<List<InvFInventoryOutInstLot>>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{outNo}'.");
        if (master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất kho '{outNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không được phép sửa lô.");

        var validLots = req.Lots?.Where(l => !string.IsNullOrWhiteSpace(l.ProductLotNo) && l.Qty > 0).ToList() ?? [];
        if (validLots.Count == 0)
            return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstLotNotFound", "Cần ít nhất 1 lô xuất kho với số lượng > 0.");

        var lotKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var l in validLots)
        {
            var invKey = string.IsNullOrWhiteSpace(l.InvCodeOutActual) ? (master.InvCodeOut ?? "KHO.HN") : l.InvCodeOutActual.Trim();
            var k = $"{invKey}|{l.ProductLotNo.Trim()}";
            if (!lotKeys.Add(k))
                return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutInstLotTbl_LotNoExistDtl", $"Số lô '{l.ProductLotNo.Trim()}' tại kho '{invKey}' bị trùng trong danh sách.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var valConvert = req.ValConvert > 0 ? req.ValConvert : 1m;
            if (!req.UpsertSingle)
            {
                var old = await db.InvFInventoryOutInstLots
                    .Where(x => x.IF_InvOutNo == outNo && x.ProductCode == prodCode)
                    .ToListAsync();
                if (old.Count > 0) db.InvFInventoryOutInstLots.RemoveRange(old);
            }

            var saved = new List<InvFInventoryOutInstLot>();
            foreach (var l in validLots)
            {
                var lotNo = l.ProductLotNo.Trim();
                var invCode = string.IsNullOrWhiteSpace(l.InvCodeOutActual) ? (master.InvCodeOut ?? "KHO.HN") : l.InvCodeOutActual.Trim();
                var balLot = await db.InvInventoryBalanceLots.AsNoTracking()
                    .FirstOrDefaultAsync(b => b.InvCode == invCode && b.ProductCode == prodCode && b.ProductLotNo == lotNo);
                if (balLot == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<List<InvFInventoryOutInstLot>>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstLotNotFound", $"Không tìm thấy tồn lô '{lotNo}' tại kho '{invCode}'.");
                }
                var availConverted = Math.Round(balLot.QtyTotalOK / valConvert, 2);
                if (l.Qty > availConverted)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<List<InvFInventoryOutInstLot>>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng xuất lô '{lotNo}' ({l.Qty}) vượt quá tồn kho ({availConverted}).");
                }
                InvFInventoryOutInstLot? row = null;
                if (req.UpsertSingle)
                {
                    row = await db.InvFInventoryOutInstLots.FirstOrDefaultAsync(x =>
                        x.IF_InvOutNo == outNo && x.InvCodeOutActual == invCode && x.ProductCode == prodCode && x.ProductLotNo == lotNo);
                }
                if (row != null)
                {
                    row.ProductCodeRoot = string.IsNullOrWhiteSpace(req.ProductCodeRoot) ? prodCode : req.ProductCodeRoot.Trim();
                    row.Qty = l.Qty;
                    row.QtyInv = availConverted;
                    row.ValConvert = valConvert;
                    row.ProductionDate = balLot.ProductionDate;
                    row.ExpiredDate = balLot.ExpiredDate;
                    row.IF_InvOutILStatus = master.IF_InvOutStatus ?? "PENDING";
                    row.LogLUDTimeUTC = now;
                    row.LogLUBy = actor;
                }
                else
                {
                    row = new InvFInventoryOutInstLot
                    {
                        OrgID = master.OrgID ?? "ORG001",
                        NetworkID = master.NetworkID ?? "NET001",
                        IF_InvOutNo = outNo,
                        InvCodeOutActual = invCode,
                        ProductCodeRoot = string.IsNullOrWhiteSpace(req.ProductCodeRoot) ? prodCode : req.ProductCodeRoot.Trim(),
                        ProductCode = prodCode,
                        ProductLotNo = lotNo,
                        Qty = l.Qty,
                        QtyInv = availConverted,
                        ValConvert = valConvert,
                        ProductionDate = balLot.ProductionDate,
                        ExpiredDate = balLot.ExpiredDate,
                        IF_InvOutILStatus = master.IF_InvOutStatus ?? "PENDING",
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    };
                    db.InvFInventoryOutInstLots.Add(row);
                }
                saved.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<InvFInventoryOutInstLot>>.Success(saved);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<bool>> DeleteInventoryOutInstLotAsync(int id)
    {
        var row = await db.InvFInventoryOutInstLots.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstLotNotFound", "Không tìm thấy chi tiết xuất kho theo lô.");
        var master = await db.InventoryOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == row.IF_InvOutNo);
        if (master != null && master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất kho '{row.IF_InvOutNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không được phép xóa lô.");
        db.InvFInventoryOutInstLots.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 9 (5/12): Load_Table_InvF_InventoryOutDtlExportCross ──
    public async Task<BizResult<InvOutExportCrossFullResult>> SaveExportCrossAsync(InvOutExportCrossSaveRequest req, string actor = "api")
    {
        var outNo = (req.IF_InvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(outNo))
            return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho không được để trống.");
        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => x.IF_InvOutNo == outNo);
        if (master == null)
            return BizResult<InvOutExportCrossFullResult>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất kho '{outNo}'.");
        if (master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất kho '{outNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không được phép sửa xuất chéo.");

        var coverReqs = req.Covers?.Where(c => !string.IsNullOrWhiteSpace(c.ProductCodeRoot)).ToList() ?? [];
        if (coverReqs.Count == 0)
            return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", "Phiếu xuất chéo phải có ít nhất 1 dòng hàng hóa.");
        var coverRoots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in coverReqs)
        {
            var rootKey = c.ProductCodeRoot.Trim();
            if (!coverRoots.Add(rootKey))
                return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutCoverTblInvalid", $"Mã hàng hóa gốc '{rootKey}' bị trùng trong danh sách Cover xuất chéo.");
            if (c.Qty <= 0 || c.UPOut < 0 || c.UPOutDesc < 0)
                return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng/đơn giá xuất chéo của '{c.ProductCodeRoot}' không hợp lệ.");
        }

        var lotReqs = req.Lots?.Where(l => !string.IsNullOrWhiteSpace(l.ProductLotNo) && l.Qty > 0).ToList() ?? [];
        var lotSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var l in lotReqs)
        {
            var invKey = string.IsNullOrWhiteSpace(l.InvCodeOutActual) ? (master.InvCodeOut ?? "KHO.HN") : l.InvCodeOutActual.Trim();
            if (!lotSeen.Add($"{invKey}|{l.ProductLotNo.Trim()}"))
                return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutInstLotTbl_LotNoExistDtl", $"Số lô '{l.ProductLotNo.Trim()}' tại kho '{invKey}' bị trùng.");
        }

        var serialReqs = req.SerialNos?.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList() ?? [];
        var serialSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var s in serialReqs)
        {
            if (!serialSeen.Add(s))
                return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstSerialInvalid", $"Số Serial '{s}' bị trùng trong danh sách xuất chéo.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var oldCovers = await db.InvFInventoryOutCovers.Where(x => x.IF_InvOutNo == outNo).ToListAsync();
            if (oldCovers.Count > 0) db.InvFInventoryOutCovers.RemoveRange(oldCovers);

            var covers = new List<InvFInventoryOutCover>();
            decimal sumOut = 0, sumDesc = 0, sumAfter = 0;
            foreach (var c in coverReqs)
            {
                var pCode = c.ProductCodeRoot.Trim();
                var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pCode || p.Code == pCode);
                if (prd == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<InvOutExportCrossFullResult>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{pCode}'.");
                }
                var valOut = c.Qty * c.UPOut;
                var valDesc = c.Qty * c.UPOutDesc;
                var valAfter = Math.Max(0, valOut - valDesc);
                var invActual = string.IsNullOrWhiteSpace(c.InvCodeOutActual) ? (master.InvCodeOut ?? "KHO.HN") : c.InvCodeOutActual.Trim();
                var cover = new InvFInventoryOutCover
                {
                    OrgID = master.OrgID ?? "ORG001",
                    NetworkID = master.NetworkID ?? "NET001",
                    IF_InvOutNo = outNo,
                    InvCodeOutActual = invActual,
                    ListInvCodeOutActual = invActual,
                    ProductCodeRoot = prd.ProductCode ?? prd.Code,
                    mp_root_ProductCodeBase = prd.ProductCodeBase ?? prd.ProductCode ?? prd.Code,
                    mp_root_ProductCodeUser = prd.ProductCodeUser ?? prd.Code,
                    mp_root_ProductName = prd.ProductName ?? prd.Name,
                    ProductType = prd.ProductType ?? "PRODUCT",
                    UnitCode = string.IsNullOrWhiteSpace(c.UnitCode) ? (prd.UnitCode ?? "CAI") : c.UnitCode.Trim(),
                    ValConvert = prd.ValConvert > 0 ? prd.ValConvert : 1m,
                    Qty = c.Qty,
                    UPOut = c.UPOut,
                    UPOutDesc = c.UPOutDesc,
                    ValOut = valOut,
                    ValOutDesc = valDesc,
                    ValOutAfterDesc = valAfter,
                    FlagLot = prd.FlagLot ?? "0",
                    FlagSerial = prd.FlagSerial ?? "0",
                    IF_InvOutStatusDtl = master.IF_InvOutStatus ?? "PENDING",
                    Remark = c.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InvFInventoryOutCovers.Add(cover);
                covers.Add(cover);
                sumOut += valOut;
                sumDesc += valDesc;
                sumAfter += valAfter;
            }

            var primaryCover = covers[0];
            if (lotReqs.Count > 0)
            {
                var oldLots = await db.InvFInventoryOutInstLots.Where(x => x.IF_InvOutNo == outNo).ToListAsync();
                if (oldLots.Count > 0) db.InvFInventoryOutInstLots.RemoveRange(oldLots);
                foreach (var l in lotReqs)
                {
                    var lotNo = l.ProductLotNo.Trim();
                    var invCode = string.IsNullOrWhiteSpace(l.InvCodeOutActual) ? primaryCover.InvCodeOutActual : l.InvCodeOutActual.Trim();
                    var balLot = await db.InvInventoryBalanceLots.AsNoTracking()
                        .FirstOrDefaultAsync(b => b.InvCode == invCode && b.ProductCode == primaryCover.ProductCodeRoot && b.ProductLotNo == lotNo);
                    if (balLot == null)
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return BizResult<InvOutExportCrossFullResult>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InventoryOutInstLotNotFound", $"Không tìm thấy tồn lô '{lotNo}' tại kho '{invCode}'.");
                    }
                    if (l.Qty > balLot.QtyTotalOK)
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return BizResult<InvOutExportCrossFullResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng xuất lô '{lotNo}' ({l.Qty}) vượt quá tồn kho ({balLot.QtyTotalOK}).");
                    }
                    db.InvFInventoryOutInstLots.Add(new InvFInventoryOutInstLot
                    {
                        OrgID = master.OrgID ?? "ORG001",
                        NetworkID = master.NetworkID ?? "NET001",
                        IF_InvOutNo = outNo,
                        InvCodeOutActual = invCode,
                        ProductCodeRoot = primaryCover.ProductCodeRoot,
                        ProductCode = primaryCover.ProductCodeRoot,
                        ProductLotNo = lotNo,
                        Qty = l.Qty,
                        QtyInv = balLot.QtyTotalOK,
                        ValConvert = primaryCover.ValConvert > 0 ? primaryCover.ValConvert : 1m,
                        ProductionDate = balLot.ProductionDate,
                        ExpiredDate = balLot.ExpiredDate,
                        IF_InvOutILStatus = master.IF_InvOutStatus ?? "PENDING",
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
            }

            if (serialReqs.Count > 0)
            {
                var oldSerials = await db.InvFInventoryOutInstSerials.Where(x => x.IF_InvOutNo == outNo).ToListAsync();
                if (oldSerials.Count > 0) db.InvFInventoryOutInstSerials.RemoveRange(oldSerials);
                foreach (var s in serialReqs)
                {
                    db.InvFInventoryOutInstSerials.Add(new InvFInventoryOutInstSerial
                    {
                        OrgID = master.OrgID ?? "ORG001",
                        NetworkID = master.NetworkID ?? "NET001",
                        IF_InvOutNo = outNo,
                        InvCodeOutActual = primaryCover.InvCodeOutActual,
                        ProductCodeRoot = primaryCover.ProductCodeRoot,
                        ProductCode = primaryCover.ProductCodeRoot,
                        SerialNo = s,
                        IF_InvOutISStatus = master.IF_InvOutStatus ?? "PENDING",
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
            }

            master.TotalValOut = sumOut;
            master.TotalValOutDesc = sumDesc;
            master.TotalValOutAfterDesc = sumAfter;
            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var lots = await db.InvFInventoryOutInstLots.AsNoTracking().Where(x => x.IF_InvOutNo == outNo).ToListAsync();
            var serials = await db.InvFInventoryOutInstSerials.AsNoTracking().Where(x => x.IF_InvOutNo == outNo).ToListAsync();
            return BizResult<InvOutExportCrossFullResult>.Success(new InvOutExportCrossFullResult(master, covers, lots, serials));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvFInventoryOutCover>> UpdateOutCoverAsync(int id, InvOutCoverPatch patch, string actor = "api")
    {
        var existing = await db.InvFInventoryOutCovers.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryOutCover>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", "Không tìm thấy dòng Cover xuất chéo.");
        if ((patch.Qty.HasValue && patch.Qty.Value <= 0) || (patch.UPOut.HasValue && patch.UPOut.Value < 0) || (patch.UPOutDesc.HasValue && patch.UPOutDesc.Value < 0))
            return BizResult<InvFInventoryOutCover>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng / đơn giá xuất chéo không hợp lệ.");

        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => x.IF_InvOutNo == existing.IF_InvOutNo);
        if (master != null && master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<InvFInventoryOutCover>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất kho '{existing.IF_InvOutNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không được phép sửa Cover.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (patch.InvCodeOutActual != null)
            {
                existing.InvCodeOutActual = patch.InvCodeOutActual.Trim();
                existing.ListInvCodeOutActual = existing.InvCodeOutActual;
            }
            if (patch.Qty.HasValue) existing.Qty = patch.Qty.Value;
            if (patch.UPOut.HasValue) existing.UPOut = patch.UPOut.Value;
            if (patch.UPOutDesc.HasValue) existing.UPOutDesc = patch.UPOutDesc.Value;
            if (patch.UnitCode != null) existing.UnitCode = patch.UnitCode.Trim();
            if (patch.IF_InvOutStatusDtl != null) existing.IF_InvOutStatusDtl = patch.IF_InvOutStatusDtl.Trim();
            if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

            var now = UtcNow();
            existing.ValOut = existing.Qty * existing.UPOut;
            existing.ValOutDesc = existing.Qty * existing.UPOutDesc;
            existing.ValOutAfterDesc = Math.Max(0, existing.ValOut - existing.ValOutDesc);
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;

            if (master != null)
            {
                var allCovers = await db.InvFInventoryOutCovers.AsNoTracking().Where(x => x.IF_InvOutNo == existing.IF_InvOutNo).ToListAsync();
                master.TotalValOut = allCovers.Sum(x => x.Id == existing.Id ? existing.ValOut : x.ValOut);
                master.TotalValOutDesc = allCovers.Sum(x => x.Id == existing.Id ? existing.ValOutDesc : x.ValOutDesc);
                master.TotalValOutAfterDesc = allCovers.Sum(x => x.Id == existing.Id ? existing.ValOutAfterDesc : x.ValOutAfterDesc);
                master.LUDTimeUTC = now;
                master.LUBy = actor;
                master.LogLUDTimeUTC = now;
                master.LogLUBy = actor;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvFInventoryOutCover>.Success(existing);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── Wave 9 (6/12): Inv_InventoryVerifiedID_ActivateByTBH/LoadAreaByCustomer ──
    public async Task<BizResult<MapCustomerAndArea>> UpsertMapCustomerAndAreaAsync(MapCustomerAndArea input, string actor = "api")
    {
        var custSys = (input.CustomerCodeSys ?? "").Trim();
        var areaCode = (input.MarketAreaCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(custSys))
            return BizResult<MapCustomerAndArea>.Bad("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Mã khách hàng hệ thống (CustomerCodeSys) không được để trống.");
        if (string.IsNullOrWhiteSpace(areaCode))
            return BizResult<MapCustomerAndArea>.Bad("ErridInBrand.Mst_AreaMarket_Create_InvalidAreaCode", "Mã vùng thị trường (MarketAreaCode) không được để trống.");

        var cust = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerCodeSys == custSys || c.CustomerCode == custSys);
        if (cust == null)
            return BizResult<MapCustomerAndArea>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", $"Không tìm thấy khách hàng '{custSys}'.");

        var area = await db.MstAreas.AsNoTracking().FirstOrDefaultAsync(a => a.AreaCode == areaCode);
        if (area == null)
            return BizResult<MapCustomerAndArea>.Missing("ErridnDMS.Mst_Area_CheckDB_AreaNotFound", $"Không tìm thấy vùng thị trường '{areaCode}'.");

        var now = UtcNow();
        var existing = await db.MapCustomerAndAreas.FirstOrDefaultAsync(x => x.CustomerCodeSys == cust.CustomerCodeSys && x.MarketAreaCode == area.AreaCode);
        if (existing != null)
        {
            existing.FlagActive = input.FlagActive is "0" ? "0" : "1";
            if (!string.IsNullOrWhiteSpace(input.Remark)) existing.Remark = input.Remark.Trim();
            existing.mma_MarketAreaCode = area.AreaCode;
            existing.mma_MarketAreaName = area.AreaName;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<MapCustomerAndArea>.Success(existing);
        }

        input.CustomerCodeSys = cust.CustomerCodeSys;
        input.MarketAreaCode = area.AreaCode;
        input.mma_MarketAreaCode = area.AreaCode;
        input.mma_MarketAreaName = area.AreaName;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.MapCustomerAndAreas.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MapCustomerAndArea>.Success(input);
    }

    public async Task<BizResult<MapCustomerAndArea>> UpdateMapCustomerAndAreaAsync(int id, MapCustomerAreaPatch patch, string actor = "api")
    {
        var existing = await db.MapCustomerAndAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MapCustomerAndArea>.Missing("ErridInBrand.Mst_AreaMarket_CheckDB_AreaMarketNotFound", "Không tìm thấy phân vùng khách hàng.");
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.mma_MarketAreaName != null) existing.mma_MarketAreaName = patch.mma_MarketAreaName.Trim();
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MapCustomerAndArea>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteMapCustomerAndAreaAsync(int id)
    {
        var row = await db.MapCustomerAndAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_AreaMarket_CheckDB_AreaMarketNotFound", "Không tìm thấy phân vùng khách hàng.");
        db.MapCustomerAndAreas.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 9 (8/12): Mst_LoyaltyProgram ──
    public async Task<BizResult<LoyaltyProgramFullResult>> SaveLoyaltyProgramAsync(LoyaltyProgramSaveRequest req, string actor = "api")
    {
        var progNo = (req.ProgramNo ?? "").Trim();
        var progName = (req.ProgramName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(progNo) || string.IsNullOrWhiteSpace(progName))
            return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProgramNo", "Mã và tên chương trình tích điểm không được để trống.");

        if (!string.IsNullOrWhiteSpace(req.EffDateProgramStart) && !string.IsNullOrWhiteSpace(req.EffDateProgramEnd)
            && string.CompareOrdinal(req.EffDateProgramStart.Trim(), req.EffDateProgramEnd.Trim()) > 0)
            return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDateProgramStart_EffDateProgramEnd", "Ngày bắt đầu chương trình không được lớn hơn ngày kết thúc.");
        if (!string.IsNullOrWhiteSpace(req.EffDatePointStart) && !string.IsNullOrWhiteSpace(req.EffDatePointEnd)
            && string.CompareOrdinal(req.EffDatePointStart.Trim(), req.EffDatePointEnd.Trim()) > 0)
            return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDatePointStart_EffDatePointEnd", "Ngày bắt đầu dùng điểm không được lớn hơn ngày kết thúc dùng điểm.");

        var progSys = string.IsNullOrWhiteSpace(req.ProgramNoSys) ? $"LPT.{DateTime.UtcNow:yyyyMMddHHmmssfff}" : req.ProgramNoSys.Trim();
        if (await db.MstLoyaltyPrograms.AnyAsync(x => x.ProgramNoSys == progSys))
            return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramExist", $"Mã chương trình '{progSys}' đã tồn tại.");

        var dtlReqs = req.Details?.Where(d => !string.IsNullOrWhiteSpace(d.ProductCode)).ToList() ?? [];
        var loyaltyProdSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in dtlReqs)
        {
            if (d.ValPoint < 0)
                return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", $"Số điểm sản phẩm '{d.ProductCode}' không được âm.");
            if (!loyaltyProdSeen.Add(d.ProductCode.Trim()))
                return BizResult<LoyaltyProgramFullResult>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValues", $"Sản phẩm '{d.ProductCode.Trim()}' bị trùng trong chi tiết chương trình tích điểm.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            var master = new MstLoyaltyProgram
            {
                ProgramNoSys = progSys,
                NetworkID = "NET001",
                OrgID = "ORG001",
                ProgramNo = progNo,
                ProgramName = progName,
                EffDateProgramStart = req.EffDateProgramStart?.Trim(),
                EffDateProgramEnd = req.EffDateProgramEnd?.Trim(),
                EffDatePointStart = req.EffDatePointStart?.Trim(),
                EffDatePointEnd = req.EffDatePointEnd?.Trim(),
                CreateDTimeUTC = now,
                CreateBy = actor,
                LUDTimeUTC = now,
                LUBy = actor,
                FlagActive = req.FlagActive is "0" ? "0" : "1",
                Remark = req.Remark?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            db.MstLoyaltyPrograms.Add(master);

            var details = new List<MstLoyaltyProgramDtl>();
            foreach (var d in dtlReqs)
            {
                var pCode = d.ProductCode.Trim();
                var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pCode || p.Code == pCode);
                if (prd == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<LoyaltyProgramFullResult>.Missing("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProductCode", $"Không tìm thấy sản phẩm '{pCode}'.");
                }
                var row = new MstLoyaltyProgramDtl
                {
                    OrgID = "ORG001",
                    ProgramNoSys = progSys,
                    NetworkID = "NET001",
                    ProductGrpCode = prd.ProductGrpCode,
                    ProductCode = prd.ProductCode ?? prd.Code,
                    ProductCodeUser = prd.ProductCodeUser ?? prd.Code,
                    ProductName = prd.ProductName ?? prd.Name,
                    md_ProductCodeUser = prd.ProductCodeUser ?? prd.Code,
                    md_ProductName = prd.ProductName ?? prd.Name,
                    ValPoint = d.ValPoint,
                    ValeTEMCoin = d.ValeTEMCoin,
                    FlagActive = "1",
                    Remark = d.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.MstLoyaltyProgramDtls.Add(row);
                details.Add(row);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<LoyaltyProgramFullResult>.Success(new LoyaltyProgramFullResult(master, details));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<MstLoyaltyProgram>> UpdateLoyaltyProgramAsync(int id, LoyaltyProgramPatch patch, string actor = "api")
    {
        var existing = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstLoyaltyProgram>.Missing("ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", "Không tìm thấy chương trình tích điểm.");

        if (patch.ProgramName != null) existing.ProgramName = patch.ProgramName.Trim();
        if (patch.EffDateProgramStart != null) existing.EffDateProgramStart = patch.EffDateProgramStart.Trim();
        if (patch.EffDateProgramEnd != null) existing.EffDateProgramEnd = patch.EffDateProgramEnd.Trim();
        if (patch.EffDatePointStart != null) existing.EffDatePointStart = patch.EffDatePointStart.Trim();
        if (patch.EffDatePointEnd != null) existing.EffDatePointEnd = patch.EffDatePointEnd.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

        if (!string.IsNullOrWhiteSpace(existing.EffDateProgramStart) && !string.IsNullOrWhiteSpace(existing.EffDateProgramEnd)
            && string.CompareOrdinal(existing.EffDateProgramStart, existing.EffDateProgramEnd) > 0)
            return BizResult<MstLoyaltyProgram>.Bad("ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidEffDateProgramStart_EffDateProgramEnd", "Ngày bắt đầu chương trình không được lớn hơn ngày kết thúc.");

        var now = UtcNow();
        existing.LUDTimeUTC = now;
        existing.LUBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstLoyaltyProgram>.Success(existing);
    }

    // ── Chống self-cycle & ancestor-cycle dùng chung cho Area / CustomerGroup / CustomerSource ──
    private static bool HasParentCycle(string code, string? parentCode, IReadOnlyDictionary<string, string?> parentMap)
    {
        var p = (parentCode ?? "").Trim();
        if (string.IsNullOrEmpty(p) || string.Equals(p, "ALL", StringComparison.OrdinalIgnoreCase)) return false;
        if (string.Equals(p, code, StringComparison.OrdinalIgnoreCase)) return true;

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { code };
        var cur = p;
        while (!string.IsNullOrEmpty(cur) && !string.Equals(cur, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            if (!visited.Add(cur)) return true;
            if (!parentMap.TryGetValue(cur, out var next) || string.IsNullOrWhiteSpace(next)) break;
            cur = next.Trim();
        }
        return false;
    }

    // ── Wave 9 (9/12): Mst_Area ──
    public async Task<BizResult<MstArea>> CreateAreaAsync(MstArea input, string actor = "api")
    {
        var code = string.IsNullOrWhiteSpace(input.AreaCode) ? $"KV.{DateTime.UtcNow:HHmmssfff}" : input.AreaCode.Trim();
        var name = (input.AreaName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstArea>.Bad("ErridnDMS.Mst_Area_Create_InvalidAreaName", "Tên khu vực không được để trống.");
        if (await db.MstAreas.AnyAsync(x => x.AreaCode == code))
            return BizResult<MstArea>.Bad("ErridnDMS.Mst_Area_CheckDB_AreaExist", $"Mã khu vực '{code}' đã tồn tại.");

        var parent = (input.AreaCodeParent ?? "").Trim();
        if (string.Equals(parent, code, StringComparison.OrdinalIgnoreCase))
            return BizResult<MstArea>.Bad("ErridInBrand.Mst_AreaMarket_Create_InvalidAreaCodeParent", "Mã khu vực cha không được trùng chính khu vực này.");
        if (!string.IsNullOrEmpty(parent) && !string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            if (!await db.MstAreas.AnyAsync(x => x.AreaCode == parent))
                return BizResult<MstArea>.Bad("ErridInBrand.Mst_AreaMarket_Create_InvalidAreaCodeParent", $"Không tìm thấy khu vực cha '{parent}'.");
        }

        input.AreaCode = code;
        input.AreaCodeUser ??= code;
        input.AreaCodeParent = string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase) ? "" : parent;
        input.AreaName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.AreaBUCode ??= code;
        input.AreaBUPattern ??= string.IsNullOrEmpty(input.AreaCodeParent) ? code : $"{input.AreaCodeParent}/{code}";
        input.AreaLevel = input.AreaLevel > 0 ? input.AreaLevel : (string.IsNullOrEmpty(input.AreaCodeParent) ? 1 : 2);
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstAreas.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstArea>.Success(input);
    }

    public async Task<BizResult<MstArea>> UpdateAreaAsync(int id, MstAreaPatch patch, string actor = "api")
    {
        var existing = await db.MstAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstArea>.Missing("ErridnDMS.Mst_Area_CheckDB_AreaNotFound", "Không tìm thấy khu vực.");

        if (patch.AreaCodeParent != null)
        {
            var nextParent = patch.AreaCodeParent.Trim();
            if (string.Equals(nextParent, "ALL", StringComparison.OrdinalIgnoreCase)) nextParent = "";
            if (!string.IsNullOrEmpty(nextParent))
            {
                if (!await db.MstAreas.AnyAsync(x => x.AreaCode == nextParent))
                    return BizResult<MstArea>.Bad("ErridInBrand.Mst_AreaMarket_Update_InvalidAreaCodeParent", $"Không tìm thấy khu vực cha '{nextParent}'.");
                var all = await db.MstAreas.AsNoTracking().ToListAsync();
                var map = all.ToDictionary(a => a.AreaCode, a => a.AreaCodeParent, StringComparer.OrdinalIgnoreCase);
                if (HasParentCycle(existing.AreaCode, nextParent, map))
                    return BizResult<MstArea>.Bad("ErridInBrand.Mst_AreaMarket_Update_InvalidAreaCodeParent", $"Không thể chọn '{nextParent}' làm khu vực cha vì tạo vòng lặp phân cấp (self-cycle).");
            }
            existing.AreaCodeParent = nextParent;
        }
        if (patch.AreaCodeUser != null) existing.AreaCodeUser = patch.AreaCodeUser.Trim();
        if (patch.AreaLevel.HasValue && patch.AreaLevel.Value > 0) existing.AreaLevel = patch.AreaLevel.Value;
        if (patch.AreaName != null)
        {
            var nm = patch.AreaName.Trim();
            if (string.IsNullOrEmpty(nm))
                return BizResult<MstArea>.Bad("ErridnDMS.Mst_Area_UpdateX_InvalidAreaName", "Tên khu vực không được để trống.");
            existing.AreaName = nm;
        }
        if (patch.AreaDesc != null) existing.AreaDesc = patch.AreaDesc.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstArea>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteAreaAsync(int id)
    {
        var row = await db.MstAreas.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridnDMS.Mst_Area_CheckDB_AreaNotFound", "Không tìm thấy khu vực.");
        db.MstAreas.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 9 (11/12): Mst_CustomerGroup ──
    public async Task<BizResult<MstCustomerGroup>> CreateCustomerGroupAsync(MstCustomerGroup input, string actor = "api")
    {
        var code = string.IsNullOrWhiteSpace(input.CustomerGrpCode) ? $"NKH.{DateTime.UtcNow:HHmmssfff}" : input.CustomerGrpCode.Trim();
        var name = (input.CustomerGrpName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_Create_InvalidOrganName", "Tên nhóm khách hàng không được để trống.");
        if (await db.MstCustomerGroups.AnyAsync(x => x.CustomerGrpCode == code))
            return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_CheckDB_OrganExist", $"Mã nhóm khách hàng '{code}' đã tồn tại.");

        var parent = (input.CustomerGrpCodeParent ?? "").Trim();
        if (string.Equals(parent, code, StringComparison.OrdinalIgnoreCase))
            return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_Create", "Mã nhóm khách hàng cha không được trùng chính nhóm này.");
        if (!string.IsNullOrEmpty(parent) && !string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            if (!await db.MstCustomerGroups.AnyAsync(x => x.CustomerGrpCode == parent))
                return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_Create", $"Không tìm thấy nhóm khách hàng cha '{parent}'.");
        }

        input.CustomerGrpCode = code;
        input.CustomerGrpCodeParent = string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase) ? "" : parent;
        input.CustomerGrpName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.CustomerGrpBUCode ??= code;
        input.CustomerGrpBUPattern ??= string.IsNullOrEmpty(input.CustomerGrpCodeParent) ? code : $"{input.CustomerGrpCodeParent}/{code}";
        input.CustomerGrpLevel = input.CustomerGrpLevel > 0 ? input.CustomerGrpLevel : (string.IsNullOrEmpty(input.CustomerGrpCodeParent) ? 1 : 2);
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstCustomerGroups.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstCustomerGroup>.Success(input);
    }

    public async Task<BizResult<MstCustomerGroup>> UpdateCustomerGroupAsync(int id, MstCustomerGroupPatch patch, string actor = "api")
    {
        var existing = await db.MstCustomerGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstCustomerGroup>.Missing("ErrProductCenter.Mst_CustomerGroup_CheckDB_OrganNotFound", "Không tìm thấy nhóm khách hàng.");

        if (patch.CustomerGrpCodeParent != null)
        {
            var nextParent = patch.CustomerGrpCodeParent.Trim();
            if (string.Equals(nextParent, "ALL", StringComparison.OrdinalIgnoreCase)) nextParent = "";
            if (!string.IsNullOrEmpty(nextParent))
            {
                if (!await db.MstCustomerGroups.AnyAsync(x => x.CustomerGrpCode == nextParent))
                    return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_Update", $"Không tìm thấy nhóm khách hàng cha '{nextParent}'.");
                var all = await db.MstCustomerGroups.AsNoTracking().ToListAsync();
                var map = all.ToDictionary(g => g.CustomerGrpCode, g => g.CustomerGrpCodeParent, StringComparer.OrdinalIgnoreCase);
                if (HasParentCycle(existing.CustomerGrpCode, nextParent, map))
                    return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_Update", $"Không thể chọn '{nextParent}' làm nhóm cha vì tạo vòng lặp phân cấp (self-cycle).");
            }
            existing.CustomerGrpCodeParent = nextParent;
        }
        if (patch.CustomerGrpLevel.HasValue && patch.CustomerGrpLevel.Value > 0) existing.CustomerGrpLevel = patch.CustomerGrpLevel.Value;
        if (patch.CustomerGrpName != null)
        {
            var nm = patch.CustomerGrpName.Trim();
            if (string.IsNullOrEmpty(nm))
                return BizResult<MstCustomerGroup>.Bad("ErrProductCenter.Mst_CustomerGroup_UpdateX_InvalidOrganName", "Tên nhóm khách hàng không được để trống.");
            existing.CustomerGrpName = nm;
        }
        if (patch.CustomerGrpDesc != null) existing.CustomerGrpDesc = patch.CustomerGrpDesc.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstCustomerGroup>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteCustomerGroupAsync(int id)
    {
        var row = await db.MstCustomerGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErrProductCenter.Mst_CustomerGroup_CheckDB_OrganNotFound", "Không tìm thấy nhóm khách hàng.");
        db.MstCustomerGroups.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 9 (12/12): Mst_CustomerSource ──
    public async Task<BizResult<MstCustomerSource>> CreateCustomerSourceAsync(MstCustomerSource input, string actor = "api")
    {
        var code = string.IsNullOrWhiteSpace(input.CustomerSourceCode) ? $"NGUON.{DateTime.UtcNow:HHmmssfff}" : input.CustomerSourceCode.Trim();
        var name = (input.CustomerSourceName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_Create_InvalidOrganName", "Tên nguồn khách hàng không được để trống.");
        if (await db.MstCustomerSources.AnyAsync(x => x.CustomerSourceCode == code))
            return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_CheckDB_OrganExist", $"Mã nguồn khách hàng '{code}' đã tồn tại.");

        var parent = (input.CustomerSourceCodeParent ?? "").Trim();
        if (string.Equals(parent, code, StringComparison.OrdinalIgnoreCase))
            return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_Create", "Mã nguồn khách hàng cha không được trùng chính nguồn này.");
        if (!string.IsNullOrEmpty(parent) && !string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            if (!await db.MstCustomerSources.AnyAsync(x => x.CustomerSourceCode == parent))
                return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_Create", $"Không tìm thấy nguồn khách hàng cha '{parent}'.");
        }

        input.CustomerSourceCode = code;
        input.CustomerSourceCodeParent = string.Equals(parent, "ALL", StringComparison.OrdinalIgnoreCase) ? "" : parent;
        input.CustomerSourceName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.CustomerSourceBUCode ??= code;
        input.CustomerSourceBUPattern ??= string.IsNullOrEmpty(input.CustomerSourceCodeParent) ? code : $"{input.CustomerSourceCodeParent}/{code}";
        input.CustomerSourceLevel = input.CustomerSourceLevel > 0 ? input.CustomerSourceLevel : (string.IsNullOrEmpty(input.CustomerSourceCodeParent) ? 1 : 2);
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstCustomerSources.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstCustomerSource>.Success(input);
    }

    public async Task<BizResult<MstCustomerSource>> UpdateCustomerSourceAsync(int id, MstCustomerSourcePatch patch, string actor = "api")
    {
        var existing = await db.MstCustomerSources.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstCustomerSource>.Missing("ErrProductCenter.Mst_CustomerSource_CheckDB_OrganNotFound", "Không tìm thấy nguồn khách hàng.");

        if (patch.CustomerSourceCodeParent != null)
        {
            var nextParent = patch.CustomerSourceCodeParent.Trim();
            if (string.Equals(nextParent, "ALL", StringComparison.OrdinalIgnoreCase)) nextParent = "";
            if (!string.IsNullOrEmpty(nextParent))
            {
                if (!await db.MstCustomerSources.AnyAsync(x => x.CustomerSourceCode == nextParent))
                    return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_Update", $"Không tìm thấy nguồn khách hàng cha '{nextParent}'.");
                var all = await db.MstCustomerSources.AsNoTracking().ToListAsync();
                var map = all.ToDictionary(s => s.CustomerSourceCode, s => s.CustomerSourceCodeParent, StringComparer.OrdinalIgnoreCase);
                if (HasParentCycle(existing.CustomerSourceCode, nextParent, map))
                    return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_Update", $"Không thể chọn '{nextParent}' làm nguồn cha vì tạo vòng lặp phân cấp (self-cycle).");
            }
            existing.CustomerSourceCodeParent = nextParent;
        }
        if (patch.CustomerSourceLevel.HasValue && patch.CustomerSourceLevel.Value > 0) existing.CustomerSourceLevel = patch.CustomerSourceLevel.Value;
        if (patch.CustomerSourceName != null)
        {
            var nm = patch.CustomerSourceName.Trim();
            if (string.IsNullOrEmpty(nm))
                return BizResult<MstCustomerSource>.Bad("ErrProductCenter.Mst_CustomerSource_UpdateX_InvalidOrganName", "Tên nguồn khách hàng không được để trống.");
            existing.CustomerSourceName = nm;
        }
        if (patch.CustomerSourceDesc != null) existing.CustomerSourceDesc = patch.CustomerSourceDesc.Trim();
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "0" ? "0" : "1";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstCustomerSource>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteCustomerSourceAsync(int id)
    {
        var row = await db.MstCustomerSources.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErrProductCenter.Mst_CustomerSource_CheckDB_OrganNotFound", "Không tìm thấy nguồn khách hàng.");
        db.MstCustomerSources.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Helper dựng cây phân cấp an toàn (chống vòng lặp) cho Area / Group / Source ──
    public static List<HierarchyItemVm<T>> BuildSafeTree<T>(
        List<T> items,
        Func<T, string> getCode,
        Func<T, string?> getParent,
        Func<T, string> getName)
    {
        var byCode = items
            .GroupBy(getCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var result = new List<HierarchyItemVm<T>>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void Visit(T item, int level)
        {
            var code = getCode(item);
            if (!visited.Add(code)) return;
            var indent = level == 0 ? "" : new string('—', level * 2) + " ";
            result.Add(new HierarchyItemVm<T>(item, level, indent + getName(item)));
            foreach (var child in items.Where(x => string.Equals((getParent(x) ?? "").Trim(), code, StringComparison.OrdinalIgnoreCase)))
                Visit(child, level + 1);
        }

        foreach (var root in items.Where(x =>
        {
            var p = (getParent(x) ?? "").Trim();
            return string.IsNullOrEmpty(p) || string.Equals(p, "ALL", StringComparison.OrdinalIgnoreCase) || !byCode.ContainsKey(p);
        }))
        {
            Visit(root, 0);
        }
        foreach (var orphan in items.Where(x => !visited.Contains(getCode(x))))
            Visit(orphan, 0);
        return result;
    }
}
