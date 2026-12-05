using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 11 (1/12): Event_Event/Script ──
    Task<BizResult<int>> DeleteMultiEventsAsync(IEnumerable<int> ids);
    Task<List<CteKde>> LoadKdesByCteCodeAsync(string? cteCode);

    // ── Wave 11 (2/12): Inv_InventorySecret/RecordCount ──
    Task<BizResult<InvInventorySecret>> CreateInventorySecretAsync(InvInventorySecret input, string actor = "api");
    Task<BizResult<InvInventorySecret>> UpdateInventorySecretAsync(int id, InventorySecretPatch patch, string actor = "api");
    Task<BizResult<InvInventorySecret>> UpdateInventorySecretFlagUsedAsync(string serialNo, string flagUsed, string? remark, string actor = "api");
    Task<BizResult<bool>> DeleteInventorySecretAsync(int id);

    // ── Wave 11 (3/12 & 4/12): InvF_InventoryIn/Template & Template_Scripts ──
    Task<BizResult<InvFInventoryInInstLot>> SaveInvInInstLotAsync(InvFInventoryInInstLot input, string actor = "api");
    Task<BizResult<InvFInventoryInInstLot>> UpdateInvInInstLotAsync(int id, InvInInstLotPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvInInstLotAsync(int id);
    Task<BizResult<InvInTemplateBatchResult>> SaveInvInTemplateBatchAsync(InvInTemplateBatchRequest req, string actor = "api");

    // ── Wave 11 (5/12, 6/12, 7/12): ExportCross Calc & Batch ──
    Task<BizResult<ExportCrossCalcResult>> SaveExportCrossLinesAsync(ExportCrossLinesSaveRequest req, string actor = "api");

    // ── Wave 11 (8/12): InvF_InvOut/Templates ──
    Task<BizResult<InvFInvOutDtl>> SaveInvFInvOutDtlLineAsync(InvFInvOutDtlLineRequest req, string actor = "api");
    Task<BizResult<bool>> DeleteInvFInvOutDtlLineAsync(int id);

    // ── Wave 11 (9/12): LoadDataCustomer/LoadMst_GovIDType ──
    Task<BizResult<MstGovIDType>> CreateGovIDTypeAsync(MstGovIDType input, string actor = "api");
    Task<BizResult<MstGovIDType>> UpdateGovIDTypeAsync(int id, GovIDTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteGovIDTypeAsync(int id);

    // ── Wave 11 (11/12): Mst_KDE/Mst_KDE_Info (Mst_DataType & Mst_MasterData) ──
    Task<BizResult<MstDataType>> CreateDataTypeAsync(MstDataType input, string actor = "api");
    Task<BizResult<MstMasterData>> CreateMasterDataAsync(MstMasterData input, string actor = "api");

    // ── Wave 11 (12/12): Mst_TplViewEvent/Mst_TplViewEvent_Info ──
    Task<BizResult<MstTplViewEvent>> CreateTplViewEventAsync(MstTplViewEvent input, string actor = "api");
    Task<BizResult<MstTplViewEvent>> UpdateTplViewEventAsync(int id, TplViewEventPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteTplViewEventAsync(int id);
}

// ── DTOs & Partial Patches Wave 11 (null = giữ nguyên, chống wipe cột khi partial PUT) ──

public class InventorySecretPatch
{
    public string? NetworkID { get; set; }
    public string? MST { get; set; }
    public string? OrgID { get; set; }
    public string? GenTimesNo { get; set; }
    public string? SecretNo { get; set; }
    public string? QR_SerialNo { get; set; }
    public string? FlagMap { get; set; }
    public string? FlagUsed { get; set; }
    public string? Remark { get; set; }
}

public class InvInInstLotPatch
{
    public decimal? Qty { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? ValDateExpired { get; set; }
    public string? Remark { get; set; }
    public string? IF_InvInILStatus { get; set; }
}

public class InvInTemplateLineReq
{
    public string ProductCode { get; set; } = "";
    public string? UserUnitCode { get; set; }
    public decimal UserQty { get; set; }
    public decimal? ValConvert { get; set; }
    public string? InvCodeIn { get; set; }
    public string? InvCodeInActual { get; set; }
    public string? Remark { get; set; }
    public string? LotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? SerialNo { get; set; }
}

public class InvInTemplateBatchRequest
{
    public string IF_InvInNo { get; set; } = "";
    public List<InvInTemplateLineReq> Lines { get; set; } = [];
}

public record InvInTemplateBatchResult(InvFInventoryIn Master, List<InvFInventoryInDtl> Details, decimal TotalQty, decimal TotalUserQty);

public class ExportCrossLineInput
{
    public string ProductCodeRoot { get; set; } = "";
    public string? InvCodeOutActual { get; set; }
    public string? UnitCode { get; set; }
    public decimal Qty { get; set; }
    public decimal QtyOut { get; set; }
    public decimal UPOut { get; set; }
    public decimal UPOutDesc { get; set; }
    public string? Remark { get; set; }
}

public class ExportCrossLinesSaveRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public bool ReplaceAll { get; set; } = true;
    public List<ExportCrossLineInput> Lines { get; set; } = [];
}

public record ExportCrossCalcResult(
    InvFInventoryOut Master,
    List<InvFInventoryOutCover> Covers,
    decimal TotalValOut,
    decimal TotalValOutDesc,
    decimal TotalValOutAfterDesc,
    decimal TotalQtyOut);

public class InvFInvOutDtlLineRequest
{
    public string IF_InvOutNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public decimal Qty { get; set; }
    public string? UnitCode { get; set; }
    public decimal? ValConvert { get; set; }
    public string? FlagProduct { get; set; } = "1";
}

public class GovIDTypePatch
{
    public string? NetworkID { get; set; }
    public string? GovIDTypeName { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
}

public class TplViewEventPatch
{
    public string? NetworkID { get; set; }
    public string? TplVEDesc { get; set; }
    public string? CTECode { get; set; }
    public string? TplVEDetail { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagBG { get; set; }
    public string? ELTSTplVEId { get; set; }
    public string? mcte_CTEDesc { get; set; }
    public string? FunctionActionType { get; set; }
}

public partial class InBrandBizService
{
    // ── 1/12: Event_Event/Script ────────────────────────────────────────────
    public async Task<BizResult<int>> DeleteMultiEventsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
            return BizResult<int>.Bad("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Chưa chọn sự kiện để xóa.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var masters = await db.EventEvents.Where(x => idList.Contains(x.Id)).ToListAsync();
            if (masters.Count == 0)
                return BizResult<int>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Không tìm thấy sự kiện cần xóa.");

            var eventNos = masters.Select(m => m.EventNo).ToList();
            var specs = await db.EventEventSpecs.Where(s => eventNos.Contains(s.EventNo)).ToListAsync();
            db.EventEventSpecs.RemoveRange(specs);
            db.EventEvents.RemoveRange(masters);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<int>.Success(masters.Count);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<List<CteKde>> LoadKdesByCteCodeAsync(string? cteCode)
    {
        var code = (cteCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code)) return [];
        return await db.CteKdes.AsNoTracking()
            .Where(x => x.CTECode == code)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    // ── 2/12: Inv_InventorySecret/RecordCount ───────────────────────────────
    public async Task<BizResult<InvInventorySecret>> CreateInventorySecretAsync(InvInventorySecret input, string actor = "api")
    {
        var serial = (input.SerialNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(serial))
            return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidSerial", "Số Serial tem bí mật (SerialNo) không được trống!");

        var flagUsed = string.IsNullOrWhiteSpace(input.FlagUsed) ? "0" : input.FlagUsed.Trim();
        if (flagUsed is not ("0" or "1"))
            return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", "FlagUsed phải là '0' hoặc '1'!");

        if (await db.InvInventorySecrets.AnyAsync(x => x.SerialNo == serial))
            return BizResult<InvInventorySecret>.Conflict("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_Inv_InventorySecretInvalid", $"Số Serial '{serial}' đã tồn tại trong kho số bí mật!");

        input.SerialNo = serial;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.MST = string.IsNullOrWhiteSpace(input.MST) ? "0102030405" : input.MST.Trim();
        input.GenTimesNo = string.IsNullOrWhiteSpace(input.GenTimesNo) ? "GT2026001" : input.GenTimesNo.Trim();
        input.SecretNo = string.IsNullOrWhiteSpace(input.SecretNo) ? Random.Shared.Next(10000000, 99999999).ToString() : input.SecretNo.Trim();
        input.QR_SerialNo = string.IsNullOrWhiteSpace(input.QR_SerialNo) ? $"QR-{serial}" : input.QR_SerialNo.Trim();
        input.FlagMap = NormFlag(input.FlagMap, "0");
        input.FlagUsed = flagUsed;
        input.LogLUDTimeUTC = NowUtc();
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;

        db.InvInventorySecrets.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvInventorySecret>.Success(input);
    }

    public async Task<BizResult<InvInventorySecret>> UpdateInventorySecretAsync(int id, InventorySecretPatch patch, string actor = "api")
    {
        var item = await db.InvInventorySecrets.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvInventorySecret>.Missing("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_Inv_InventorySecretNotFound", "Không tìm thấy tem bí mật.");

        if (patch.FlagUsed != null)
        {
            var fu = patch.FlagUsed.Trim();
            if (fu is not ("0" or "1"))
                return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", "FlagUsed phải là '0' hoặc '1'!");
            item.FlagUsed = fu;
        }
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();
        if (patch.MST != null) item.MST = patch.MST.Trim();
        if (patch.OrgID != null) item.OrgID = patch.OrgID.Trim();
        if (patch.GenTimesNo != null) item.GenTimesNo = patch.GenTimesNo.Trim();
        if (patch.SecretNo != null) item.SecretNo = patch.SecretNo.Trim();
        if (patch.QR_SerialNo != null) item.QR_SerialNo = patch.QR_SerialNo.Trim();
        if (patch.FlagMap != null) item.FlagMap = NormFlag(patch.FlagMap, item.FlagMap ?? "0");
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();

        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventorySecret>.Success(item);
    }

    public async Task<BizResult<InvInventorySecret>> UpdateInventorySecretFlagUsedAsync(string serialNo, string flagUsed, string? remark, string actor = "api")
    {
        var serial = (serialNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(serial))
            return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidSerial", "Số Serial không được trống!");

        var fu = (flagUsed ?? "").Trim();
        if (fu is not ("0" or "1"))
            return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", "FlagUsed phải là '0' hoặc '1'!");

        var item = await db.InvInventorySecrets.FirstOrDefaultAsync(x => x.SerialNo == serial);
        if (item == null)
            return BizResult<InvInventorySecret>.Missing("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_Inv_InventorySecretNotFound", $"Không tìm thấy Serial '{serial}'.");
        if (item.FlagUsed == "1")
            return BizResult<InvInventorySecret>.Bad("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_InvalidFlagUsed", $"Serial '{serial}' đã được sử dụng (FlagUsed = 1), không thể cập nhật lại!");

        item.FlagUsed = fu;
        if (remark != null) item.Remark = remark.Trim();
        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventorySecret>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInventorySecretAsync(int id)
    {
        var item = await db.InvInventorySecrets.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Inv_InventorySecret_UpdateFlagUsed_Inv_InventorySecretNotFound", "Không tìm thấy tem bí mật.");

        db.InvInventorySecrets.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3/12 & 4/12: InvF_InventoryIn/Template & Template_Scripts ───────────
    public async Task<BizResult<InvFInventoryInInstLot>> SaveInvInInstLotAsync(InvFInventoryInInstLot input, string actor = "api")
    {
        var invInNo = (input.IF_InvInNo ?? "").Trim();
        var invCode = (input.InvCodeInActual ?? "").Trim();
        var prdCode = (input.ProductCode ?? "").Trim();
        var lotNo = (input.ProductLotNo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(invInNo))
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", "Số phiếu nhập kho (IF_InvInNo) không được trống!");
        if (string.IsNullOrWhiteSpace(prdCode))
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa (ProductCode) không được trống!");
        if (string.IsNullOrWhiteSpace(lotNo))
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstLotTbl_LotNoExistDtl", "Số lô nhập (ProductLotNo) không được trống!");
        if (input.Qty <= 0)
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng lô nhập phải > 0!");

        var master = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvInNo == invInNo);
        if (master == null)
            return BizResult<InvFInventoryInInstLot>.Missing("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", $"Không tìm thấy phiếu nhập '{invInNo}'.");
        if (!string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Phiếu nhập '{invInNo}' đang ở trạng thái '{master.IF_InvInStatus}', chỉ cho phép sửa khi PENDING.");

        var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prdCode || p.Code == prdCode);
        if (prod == null)
            return BizResult<InvFInventoryInInstLot>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{prdCode}'.");

        var canonPrdCode = string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode;
        var actualInv = string.IsNullOrWhiteSpace(invCode) ? (master.InvCodeIn ?? "KHO.HN") : invCode;

        var existing = await db.InvFInventoryInInstLots.FirstOrDefaultAsync(x =>
            x.IF_InvInNo == invInNo && x.InvCodeInActual == actualInv && x.ProductCode == canonPrdCode && x.ProductLotNo == lotNo);
        if (existing != null)
            return BizResult<InvFInventoryInInstLot>.Conflict("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstLotTbl_LotNoExistDtl", $"Số lô '{lotNo}' tại kho '{actualInv}' đã tồn tại trong phiếu '{invInNo}'.");

        input.IF_InvInNo = invInNo;
        input.InvCodeInActual = actualInv;
        input.ProductCode = canonPrdCode;
        input.ProductLotNo = lotNo;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.IF_InvInILStatus = master.IF_InvInStatus ?? "PENDING";
        input.mp_ProductCode = canonPrdCode;
        input.mp_ProductName = prod.ProductName ?? prod.Name;
        input.mp_ProductCodeUser = prod.ProductCodeUser ?? prod.Code;
        input.mp_ProductCodeBase = prod.ProductCodeBase ?? canonPrdCode;
        input.mp_FlagLot = prod.FlagLot ?? "1";
        input.mp_FlagSerial = prod.FlagSerial ?? "0";
        input.mp_ValConvert = prod.ValConvert > 0 ? prod.ValConvert : 1m;
        input.LogLUDTimeUTC = NowUtc();
        input.LogLUBy = actor;

        db.InvFInventoryInInstLots.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInInstLot>.Success(input);
    }

    public async Task<BizResult<InvFInventoryInInstLot>> UpdateInvInInstLotAsync(int id, InvInInstLotPatch patch, string actor = "api")
    {
        var item = await db.InvFInventoryInInstLots.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryInInstLot>.Missing("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", "Không tìm thấy chi tiết lô nhập kho.");

        var master = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvInNo == item.IF_InvInNo);
        if (master != null && !string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Phiếu nhập '{item.IF_InvInNo}' đang ở trạng thái '{master.IF_InvInStatus}', không thể sửa lô.");

        if (patch.Qty.HasValue)
        {
            if (patch.Qty.Value <= 0)
                return BizResult<InvFInventoryInInstLot>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", "Số lượng lô phải > 0!");
            item.Qty = patch.Qty.Value;
        }
        if (patch.ProductionDate != null) item.ProductionDate = patch.ProductionDate.Trim();
        if (patch.ExpiredDate != null) item.ExpiredDate = patch.ExpiredDate.Trim();
        if (patch.ValDateExpired != null) item.ValDateExpired = patch.ValDateExpired.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();
        if (patch.IF_InvInILStatus != null) item.IF_InvInILStatus = patch.IF_InvInILStatus.Trim();

        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInInstLot>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInvInInstLotAsync(int id)
    {
        var item = await db.InvFInventoryInInstLots.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", "Không tìm thấy chi tiết lô nhập kho.");

        var master = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvInNo == item.IF_InvInNo);
        if (master != null && !string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Phiếu nhập '{item.IF_InvInNo}' đang ở trạng thái '{master.IF_InvInStatus}', không thể xóa lô.");

        db.InvFInventoryInInstLots.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<BizResult<InvInTemplateBatchResult>> SaveInvInTemplateBatchAsync(InvInTemplateBatchRequest req, string actor = "api")
    {
        var invInNo = (req.IF_InvInNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invInNo))
            return BizResult<InvInTemplateBatchResult>.Bad("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", "Số phiếu nhập kho (IF_InvInNo) không được trống!");

        var master = await db.InventoryIns.FirstOrDefaultAsync(x => x.IF_InvInNo == invInNo);
        if (master == null)
            return BizResult<InvInTemplateBatchResult>.Missing("ErridInBrand.InvF_InventoryIn_CheckDB_InvInNoNotFound", $"Không tìm thấy phiếu nhập '{invInNo}'.");
        if (!string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvInTemplateBatchResult>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Phiếu nhập '{invInNo}' đang ở trạng thái '{master.IF_InvInStatus}'.");

        if (req.Lines == null || req.Lines.Count == 0)
            return BizResult<InvInTemplateBatchResult>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvFInventoryInDtlTblNotFound", "Danh sách hàng hóa nhập kho không được trống!");

        foreach (var line in req.Lines)
        {
            if (string.IsNullOrWhiteSpace(line.ProductCode))
                return BizResult<InvInTemplateBatchResult>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa không được trống!");
            if (line.UserQty <= 0)
                return BizResult<InvInTemplateBatchResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng nhập '{line.ProductCode}' phải > 0!");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var added = new List<InvFInventoryInDtl>();
            foreach (var line in req.Lines)
            {
                var pc = line.ProductCode.Trim();
                var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pc || p.Code == pc);
                if (prod == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<InvInTemplateBatchResult>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{pc}'.");
                }

                var canonCode = string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode;
                var valConvert = (line.ValConvert.HasValue && line.ValConvert.Value > 0) ? line.ValConvert.Value : (prod.ValConvert > 0 ? prod.ValConvert : 1m);
                var qty = line.UserQty * valConvert;
                var upIn = prod.UPBuy;
                var valInvIn = qty * upIn;

                var dtl = new InvFInventoryInDtl
                {
                    IF_InvInNo = invInNo,
                    InvCodeIn = string.IsNullOrWhiteSpace(line.InvCodeIn) ? (master.InvCodeIn ?? "KHO.HN") : line.InvCodeIn.Trim(),
                    InvCodeInActual = string.IsNullOrWhiteSpace(line.InvCodeInActual) ? (master.InvCodeIn ?? "KHO.HN") : line.InvCodeInActual.Trim(),
                    ProductCode = canonCode,
                    ProductCodeRoot = prod.ProductCodeRoot ?? canonCode,
                    ProductCodeBase = prod.ProductCodeBase ?? canonCode,
                    UserProductCode = prod.ProductCodeUser ?? prod.Code,
                    NetworkID = "NET001",
                    OrgID = "ORG001",
                    Qty = qty,
                    UserQty = line.UserQty,
                    UPIn = upIn,
                    UPInDesc = 0m,
                    ValInvIn = valInvIn,
                    ValInDesc = 0m,
                    ValInAfterDesc = valInvIn,
                    Price = prod.UPSell,
                    UserPrice = upIn,
                    UnitCode = prod.UnitCode ?? "CAI",
                    UserUnitCode = string.IsNullOrWhiteSpace(line.UserUnitCode) ? (prod.UnitCode ?? "CAI") : line.UserUnitCode.Trim(),
                    IF_InvInStatusDtl = master.IF_InvInStatus ?? "PENDING",
                    LotNo = line.LotNo?.Trim(),
                    ProductionDate = line.ProductionDate?.Trim(),
                    ExpiredDate = line.ExpiredDate?.Trim(),
                    SerialNo = line.SerialNo?.Trim(),
                    Remark = line.Remark?.Trim(),
                    mp_ProductCode = canonCode,
                    mp_ProductName = prod.ProductName ?? prod.Name,
                    mp_ProductCodeUser = prod.ProductCodeUser ?? prod.Code,
                    mp_ProductCodeBase = prod.ProductCodeBase ?? canonCode,
                    mp_FlagLot = prod.FlagLot ?? "0",
                    mp_FlagSerial = prod.FlagSerial ?? "0",
                    mp_ValConvert = valConvert,
                    mii_InvCode = string.IsNullOrWhiteSpace(line.InvCodeInActual) ? (master.InvCodeIn ?? "KHO.HN") : line.InvCodeInActual.Trim(),
                    LogLUDTime = now,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InventoryInDtls.Add(dtl);
                added.Add(dtl);
            }

            await db.SaveChangesAsync();

            var allDtls = await db.InventoryInDtls.AsNoTracking().Where(d => d.IF_InvInNo == invInNo).ToListAsync();
            var totalQty = allDtls.Sum(d => d.Qty);
            var totalUserQty = allDtls.Sum(d => d.UserQty);
            master.TotalValIn = allDtls.Sum(d => d.ValInvIn);
            master.TotalValInDesc = allDtls.Sum(d => d.ValInDesc);
            master.TotalValInAfterDesc = allDtls.Sum(d => d.ValInAfterDesc);
            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvInTemplateBatchResult>.Success(new InvInTemplateBatchResult(master, added, totalQty, totalUserQty));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 5/12, 6/12, 7/12: ExportCross Calc & Batch (Template_ScriptsExportCross.cshtml) ──
    public async Task<BizResult<ExportCrossCalcResult>> SaveExportCrossLinesAsync(ExportCrossLinesSaveRequest req, string actor = "api")
    {
        var invOutNo = (req.IF_InvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invOutNo))
            return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", "Số phiếu xuất kho (IF_InvOutNo) không được trống!");

        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => x.IF_InvOutNo == invOutNo);
        if (master == null)
            return BizResult<ExportCrossCalcResult>.Missing("ErridInBrand.InvF_InventoryOut_CheckDB_InvOutNoNotFound", $"Không tìm thấy phiếu xuất '{invOutNo}'.");
        if (master.IF_InvOutStatus is "APPROVE" or "CANCEL")
            return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất '{invOutNo}' đã ở trạng thái '{master.IF_InvOutStatus}', không thể chỉnh sửa.");

        if (req.Lines == null || req.Lines.Count == 0)
            return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutCoverTblInvalid", "Danh sách hàng hóa xuất chéo không được trống!");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in req.Lines)
        {
            var root = (line.ProductCodeRoot ?? "").Trim();
            if (string.IsNullOrWhiteSpace(root))
                return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa gốc không được trống!");
            if (!seen.Add(root))
                return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutCoverTblInvalid", $"Mã hàng hóa gốc '{root}' bị trùng trong danh sách xuất chéo.");
            if (line.Qty <= 0 || line.QtyOut <= 0)
                return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng ban đầu/xuất của '{root}' phải > 0.");
            if (line.QtyOut > line.Qty)
                return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.Inv_InventoryTransaction_Perform_InvalidQtyProduct", $"Số lượng xuất ({line.QtyOut}) không được lớn hơn số lượng ban đầu ({line.Qty}).");
            if (line.UPOut < 0 || line.UPOutDesc < 0 || line.UPOut < line.UPOutDesc)
                return BizResult<ExportCrossCalcResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutCoverTblInvalid", $"Giá bán ({line.UPOut}) phải >= giảm giá ({line.UPOutDesc}) >= 0.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var oldCovers = await db.InvFInventoryOutCovers.Where(x => x.IF_InvOutNo == invOutNo).ToListAsync();
            if (req.ReplaceAll)
            {
                db.InvFInventoryOutCovers.RemoveRange(oldCovers);
                await db.SaveChangesAsync();
            }

            foreach (var line in req.Lines)
            {
                var pc = line.ProductCodeRoot.Trim();
                var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == pc || p.ProductCodeRoot == pc || p.Code == pc);
                if (prod == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<ExportCrossCalcResult>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{pc}'.");
                }

                var valOut = line.QtyOut * line.UPOut;
                var valDesc = line.QtyOut * line.UPOutDesc;
                var valAfter = (line.UPOut - line.UPOutDesc) * line.QtyOut;
                var qtyRemain = line.Qty - line.QtyOut;
                var canonRoot = string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode;
                var unitCode = string.IsNullOrWhiteSpace(line.UnitCode) ? (prod.UnitCode ?? "CAI") : line.UnitCode.Trim();
                var invActual = string.IsNullOrWhiteSpace(line.InvCodeOutActual) ? (master.InvCodeOut ?? "KHO.HN") : line.InvCodeOutActual.Trim();

                var existingCov = req.ReplaceAll ? null : oldCovers.FirstOrDefault(x => x.ProductCodeRoot == canonRoot);
                if (existingCov != null)
                {
                    existingCov.InvCodeOutActual = invActual;
                    existingCov.Qty = line.Qty;
                    existingCov.QtyOut = line.QtyOut;
                    existingCov.QtyRemain = qtyRemain;
                    existingCov.UPOut = line.UPOut;
                    existingCov.UPOutDesc = line.UPOutDesc;
                    existingCov.ValOut = valOut;
                    existingCov.ValOutDesc = valDesc;
                    existingCov.ValOutAfterDesc = valAfter;
                    existingCov.UnitCode = unitCode;
                    existingCov.Remark = line.Remark?.Trim();
                    existingCov.LogLUDTimeUTC = now;
                    existingCov.LogLUBy = actor;
                }
                else
                {
                    var cov = new InvFInventoryOutCover
                    {
                        OrgID = "ORG001",
                        NetworkID = "NET001",
                        IF_InvOutNo = invOutNo,
                        InvCodeOutActual = invActual,
                        ProductCodeRoot = canonRoot,
                        Qty = line.Qty,
                        QtyOut = line.QtyOut,
                        QtyRemain = qtyRemain,
                        UPOut = line.UPOut,
                        UPOutDesc = line.UPOutDesc,
                        ValOut = valOut,
                        ValOutDesc = valDesc,
                        ValOutAfterDesc = valAfter,
                        UnitCode = unitCode,
                        IF_InvOutStatusDtl = master.IF_InvOutStatus ?? "PENDING",
                        Remark = line.Remark?.Trim(),
                        FlagLot = prod.FlagLot ?? "0",
                        FlagSerial = prod.FlagSerial ?? "0",
                        ValConvert = prod.ValConvert > 0 ? prod.ValConvert : 1m,
                        ProductType = prod.ProductType ?? "PRODUCT",
                        mp_root_ProductCodeBase = prod.ProductCodeBase ?? prod.ProductCode ?? prod.Code,
                        mp_root_ProductName = prod.ProductName ?? prod.Name,
                        mp_root_ProductCodeUser = prod.ProductCodeUser ?? prod.Code,
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    };
                    db.InvFInventoryOutCovers.Add(cov);
                }
            }

            await db.SaveChangesAsync();

            var covers = await db.InvFInventoryOutCovers.AsNoTracking()
                .Where(x => x.IF_InvOutNo == invOutNo)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
            var totalValOut = covers.Sum(c => c.ValOut);
            var totalValDesc = covers.Sum(c => c.ValOutDesc);
            var totalValAfter = covers.Sum(c => c.ValOutAfterDesc);
            var totalQtyOut = covers.Sum(c => c.QtyOut);

            master.TotalValOut = totalValOut;
            master.TotalValOutDesc = totalValDesc;
            master.TotalValOutAfterDesc = totalValAfter;
            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return BizResult<ExportCrossCalcResult>.Success(new ExportCrossCalcResult(
                master, covers, totalValOut, totalValDesc, totalValAfter, totalQtyOut));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    // ── 8/12: InvF_InvOut/Templates ─────────────────────────────────────────
    public async Task<BizResult<InvFInvOutDtl>> SaveInvFInvOutDtlLineAsync(InvFInvOutDtlLineRequest req, string actor = "api")
    {
        var invOutNo = (req.IF_InvOutNo ?? "").Trim();
        var prdCode = (req.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invOutNo))
            return BizResult<InvFInvOutDtl>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidIF_InvOutNoNullOrEmpty", "Số phiếu xuất thị trường (IF_InvOutNo) không được trống!");
        if (string.IsNullOrWhiteSpace(prdCode))
            return BizResult<InvFInvOutDtl>.Bad("ErridInBrand.InvF_InvOut_Save_InvFInvOutDtlTblNotFound", "Mã hàng hóa (ProductCode) không được trống!");
        if (req.Qty <= 0)
            return BizResult<InvFInvOutDtl>.Bad("ErridInBrand.InvF_InvOut_Save_InvFInvOutDtlTblInvalid", "Số lượng xuất (Qty) phải > 0!");

        var master = await db.InvFInvOuts.AsNoTracking().FirstOrDefaultAsync(x => x.IF_InvOutNo == invOutNo);
        if (master == null)
            return BizResult<InvFInvOutDtl>.Missing("ErridInBrand.InvF_InvOut_CheckDB_IF_InvOutNoNotFound", $"Không tìm thấy lệnh xuất '{invOutNo}'.");

        var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prdCode || p.Code == prdCode);
        if (prod == null)
            return BizResult<InvFInvOutDtl>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa '{prdCode}'.");

        var valConvert = req.ValConvert ?? (prod.ValConvert > 0 ? prod.ValConvert : 1m);
        if (valConvert <= 0)
            return BizResult<InvFInvOutDtl>.Bad("ErridInBrand.InvF_InvOut_Save_ProductCodeInvalidValConvertEqualZero", "Hệ số quy đổi (ValConvert) phải > 0!");

        var qtyConvert = Math.Round(req.Qty / valConvert, 4);
        if (qtyConvert <= 0)
            return BizResult<InvFInvOutDtl>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidQtyConvert", "Số lượng quy đổi (QtyConvert) không hợp lệ!");

        var canonCode = string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode;
        var entity = new InvFInvOutDtl
        {
            IF_InvOutNo = invOutNo,
            ProductCode = canonCode,
            ProductCodeUser = prod.ProductCodeUser ?? prod.Code,
            ProductName = prod.ProductName ?? prod.Name,
            UnitCode = string.IsNullOrWhiteSpace(req.UnitCode) ? (prod.UnitCode ?? "CAI") : req.UnitCode.Trim(),
            UnitCodeParent = prod.UnitCode ?? "CAI",
            ValConvert = valConvert,
            Qty = req.Qty,
            QtyConvert = qtyConvert,
            FlagProduct = req.FlagProduct is "0" ? "0" : "1",
            LogLUDTime = NowUtc(),
            LogLUBy = actor
        };

        db.InvFInvOutDtls.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<InvFInvOutDtl>.Success(entity);
    }

    public async Task<BizResult<bool>> DeleteInvFInvOutDtlLineAsync(int id)
    {
        var item = await db.InvFInvOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InvOut_Save_InvFInvOutDtlTblNotFound", "Không tìm thấy dòng chi tiết xuất thị trường.");

        db.InvFInvOutDtls.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 9/12: LoadDataCustomer/LoadMst_GovIDType ────────────────────────────
    public async Task<BizResult<MstGovIDType>> CreateGovIDTypeAsync(MstGovIDType input, string actor = "api")
    {
        var code = (input.GovIDType ?? "").Trim().ToUpperInvariant();
        var name = (input.GovIDTypeName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return BizResult<MstGovIDType>.Bad("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeNotFound", "Mã và tên loại giấy tờ (GovIDType, GovIDTypeName) không được trống!");

        if (await db.MstGovIDTypes.AnyAsync(x => x.GovIDType == code))
            return BizResult<MstGovIDType>.Conflict("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeExist", $"Loại giấy tờ '{code}' đã tồn tại!");

        input.GovIDType = code;
        input.GovIDTypeName = name;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.LogLUDTimeUTC = NowUtc();
        input.LogLUBy = actor;

        db.MstGovIDTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstGovIDType>.Success(input);
    }

    public async Task<BizResult<MstGovIDType>> UpdateGovIDTypeAsync(int id, GovIDTypePatch patch, string actor = "api")
    {
        var item = await db.MstGovIDTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstGovIDType>.Missing("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeNotFound", "Không tìm thấy loại giấy tờ.");

        if (patch.GovIDTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.GovIDTypeName))
                return BizResult<MstGovIDType>.Bad("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeNotFound", "Tên loại giấy tờ không được trống!");
            item.GovIDTypeName = patch.GovIDTypeName.Trim();
        }
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) item.FlagActive = NormFlag(patch.FlagActive, item.FlagActive ?? "1");

        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstGovIDType>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteGovIDTypeAsync(int id)
    {
        var item = await db.MstGovIDTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_GovIDType_CheckDB_GovIDTypeNotFound", "Không tìm thấy loại giấy tờ.");

        db.MstGovIDTypes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 11/12: Mst_DataType & Mst_MasterData cho Mst_KDE_Info ───────────────
    public async Task<BizResult<MstDataType>> CreateDataTypeAsync(MstDataType input, string actor = "api")
    {
        var code = (input.DataType ?? "").Trim().ToUpperInvariant();
        var desc = (input.DataTypeDesc ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(desc))
            return BizResult<MstDataType>.Bad("ErridInBrand.Mst_KDE_Create", "Mã và mô tả kiểu dữ liệu không được trống!");
        if (await db.MstDataTypes.AnyAsync(x => x.DataType == code))
            return BizResult<MstDataType>.Conflict("ErridInBrand.Mst_KDE_Create", $"Kiểu dữ liệu '{code}' đã tồn tại!");

        input.DataType = code;
        input.DataTypeDesc = desc;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.LogLUDTime = NowUtc();
        input.LogLUBy = actor;
        db.MstDataTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstDataType>.Success(input);
    }

    public async Task<BizResult<MstMasterData>> CreateMasterDataAsync(MstMasterData input, string actor = "api")
    {
        var code = (input.MDCode ?? "").Trim().ToUpperInvariant();
        var tableName = (input.TableName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(tableName))
            return BizResult<MstMasterData>.Bad("ErridInBrand.Mst_KDE_Create", "Mã và tên bảng MasterData không được trống!");
        if (await db.MstMasterDatas.AnyAsync(x => x.MDCode == code))
            return BizResult<MstMasterData>.Conflict("ErridInBrand.Mst_KDE_Create", $"MasterData '{code}' đã tồn tại!");

        input.MDCode = code;
        input.TableName = tableName;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.LogLUDTime = NowUtc();
        input.LogLUBy = actor;
        db.MstMasterDatas.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstMasterData>.Success(input);
    }

    // ── 12/12: Mst_TplViewEvent/Mst_TplViewEvent_Info ───────────────────────
    public async Task<BizResult<MstTplViewEvent>> CreateTplViewEventAsync(MstTplViewEvent input, string actor = "api")
    {
        var code = (input.TplVECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstTplViewEvent>.Bad("ErridInBrand.Mst_TplViewEvent_Create_InvalidTplVECode", "Mã template (TplVECode) không được trống!");

        var desc = (input.TplVEDesc ?? "").Trim();
        if (string.IsNullOrWhiteSpace(desc))
            return BizResult<MstTplViewEvent>.Bad("ErridInBrand.Mst_TplViewEvent_Create_InvalidTplVEDesc", "Mô tả template (TplVEDesc) không được trống!");

        var detail = (input.TplVEDetail ?? "").Trim();
        if (string.IsNullOrWhiteSpace(detail))
            return BizResult<MstTplViewEvent>.Bad("ErridInBrand.Mst_TplViewEvent_Create_InvalidTplVEDetail", "Chi tiết template (TplVEDetail) không được trống!");

        if (await db.MstTplViewEvents.AnyAsync(x => x.TplVECode == code))
            return BizResult<MstTplViewEvent>.Conflict("ErridInBrand.Mst_TplViewEvent_CheckDB_TplViewEventExist", $"Mã template '{code}' đã tồn tại!");

        string? cteDesc = null;
        if (!string.IsNullOrWhiteSpace(input.CTECode))
        {
            var cte = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.CTECode == input.CTECode.Trim());
            cteDesc = cte?.CTEDesc;
        }

        var now = NowUtc();
        input.TplVECode = code;
        input.TplVEDesc = desc;
        input.TplVEDetail = detail;
        input.CTECode = input.CTECode?.Trim();
        input.mcte_CTEDesc = cteDesc ?? input.mcte_CTEDesc;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagBG = NormFlag(input.FlagBG, "0");
        input.CreateDTimeUTC = now;
        input.CreateBy = actor;
        input.LUDTimeUTC = now;
        input.LUBy = actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        input.ELTSTplVEId = string.IsNullOrWhiteSpace(input.ELTSTplVEId) ? $"ELTS-TPL-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}" : input.ELTSTplVEId.Trim();
        input.FunctionActionType = "CREATE";

        db.MstTplViewEvents.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstTplViewEvent>.Success(input);
    }

    public async Task<BizResult<MstTplViewEvent>> UpdateTplViewEventAsync(int id, TplViewEventPatch patch, string actor = "api")
    {
        var item = await db.MstTplViewEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstTplViewEvent>.Missing("ErridInBrand.Mst_TplViewEvent_CheckDB_TplViewEventNotFound", "Không tìm thấy template hiển thị sự kiện.");
        if (item.FlagBG == "1")
            return BizResult<MstTplViewEvent>.Conflict("ErridInBrand.Mst_TplViewEvent_CheckDB_FlagBGNotMatched", "Template nền mặc định (FlagBG = 1) không được phép cập nhật!");

        if (patch.TplVEDesc != null)
        {
            if (string.IsNullOrWhiteSpace(patch.TplVEDesc))
                return BizResult<MstTplViewEvent>.Bad("ErridInBrand.Mst_TplViewEvent_Update_InvalidTplVEDesc", "Mô tả template (TplVEDesc) không được trống!");
            item.TplVEDesc = patch.TplVEDesc.Trim();
        }
        if (patch.TplVEDetail != null)
        {
            if (string.IsNullOrWhiteSpace(patch.TplVEDetail))
                return BizResult<MstTplViewEvent>.Bad("ErridInBrand.Mst_TplViewEvent_Update_InvalidTplVEDetail", "Chi tiết template (TplVEDetail) không được trống!");
            item.TplVEDetail = patch.TplVEDetail.Trim();
        }
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();
        // V21 MstTemplate.cs:5310-5313: không cho phép đổi CTECode khi update
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();
        if (patch.FlagActive != null) item.FlagActive = NormFlag(patch.FlagActive, item.FlagActive ?? "1");
        if (patch.FlagBG != null) item.FlagBG = NormFlag(patch.FlagBG, item.FlagBG ?? "0");
        if (patch.ELTSTplVEId != null) item.ELTSTplVEId = patch.ELTSTplVEId.Trim();

        var now = NowUtc();
        item.LUDTimeUTC = now;
        item.LUBy = actor;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = actor;
        item.FunctionActionType = "UPDATE";

        await db.SaveChangesAsync();
        return BizResult<MstTplViewEvent>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteTplViewEventAsync(int id)
    {
        var item = await db.MstTplViewEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_TplViewEvent_CheckDB_TplViewEventNotFound", "Không tìm thấy template hiển thị sự kiện.");
        if (item.FlagBG == "1")
            return BizResult<bool>.Conflict("ErridInBrand.Mst_TplViewEvent_CheckDB_FlagBGNotMatched", "Template nền mặc định (FlagBG = 1) không được phép xóa!");

        var usedByCte = await db.MstCTEs.AsNoTracking().AnyAsync(x => x.TplVECode == item.TplVECode);
        if (usedByCte)
            return BizResult<bool>.Conflict("ErridInBrand.Mst_TplViewEvent_Delete_TplVECodeIsUsed", $"Template '{item.TplVECode}' đang được sự kiện CTE sử dụng, không thể xóa!");

        db.MstTplViewEvents.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }
}
