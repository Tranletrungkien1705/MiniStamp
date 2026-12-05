using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 8 (4/12 & 8/12): Prd_BOM ──
    Task<BizResult<PrdBom>> CreatePrdBomAsync(PrdBom input, string actor = "api");
    Task<BizResult<PrdBom>> UpdatePrdBomAsync(int id, PrdBomPatch patch, string actor = "api");
    Task<BizResult<bool>> DeletePrdBomAsync(int id);

    // ── Wave 8 (3/12): Ord_Ord_OrderPO ──
    Task<BizResult<OrdOrdOrderPO>> CreateOrderPOAsync(OrdOrdOrderPO input, string actor = "api");
    Task<BizResult<OrdOrdOrderPO>> UpdateOrderPOAsync(int id, OrderPOPatch patch, string actor = "api");
    Task<BizResult<OrdOrdOrderPO>> ApproveOrderPOAsync(int id, string actor = "api");
    Task<BizResult<OrdOrdOrderPO>> CancelOrderPOAsync(int id, string actor = "api");
    Task<BizResult<bool>> DeleteOrderPOAsync(int id);

    // ── Wave 8 (11/12): Mst_InvOutType ──
    Task<BizResult<MstInvOutType>> CreateInvOutTypeAsync(MstInvOutType input, string actor = "api");
    Task<BizResult<MstInvOutType>> UpdateInvOutTypeAsync(int id, InvOutTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvOutTypeAsync(int id);

    // ── Wave 8 (6/12): Event_Event + Event_EventSpec + Mst_GLN + CTE_KDE ──
    Task<BizResult<MstGln>> CreateGlnAsync(MstGln input, string actor = "api");
    Task<BizResult<EventEventFullResult>> SaveEventAsync(EventSaveRequest req, string actor = "api");
    Task<BizResult<EventEventFullResult>> UpdateEventAsync(int id, EventUpdatePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteEventAsync(int id);
}

// ── DTOs & Partial Patches Wave 8 (null = giữ nguyên, chống wipe cột khi partial PUT) ──
public class PrdBomPatch
{
    public decimal? Qty { get; set; }
    public string? FlagActive { get; set; }
    public string? mp_ProductName { get; set; }
    public string? mp_UnitCode { get; set; }
    public decimal? mp_UPBuy { get; set; }
    public decimal? mp_UPSell { get; set; }
}

public class OrderPOPatch
{
    public string? AreaCode { get; set; }
    public string? AreaName { get; set; }
    public string? DealerCode { get; set; }
    public string? mdls_DealerSubName { get; set; }
    public decimal? TotalValOrdActual { get; set; }
    public decimal? TotalValDiscountActual { get; set; }
    public decimal? TotalValPaid { get; set; }
    public string? OrdStatus { get; set; }
    public string? Remark { get; set; }
}

public class InvOutTypePatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? InvOutTypeName { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagStatistic { get; set; }
}

public class EventSpecLineReq
{
    public string KDECode { get; set; } = "";
    public string? KDEValue { get; set; }
    public string? KDEValueKeys { get; set; }
    public string? EventStatusSpec { get; set; }
}

public class EventSaveRequest
{
    public string? EventNo { get; set; }
    public string CTECode { get; set; } = "";
    public string? GLNOrgCode { get; set; }
    public string? UIStyleCode { get; set; }
    public string? EventStatus { get; set; }
    public string? Remark { get; set; }
    public List<EventSpecLineReq> Specs { get; set; } = [];
}

public class EventUpdatePatch
{
    public string? GLNOrgCode { get; set; }
    public string? UIStyleCode { get; set; }
    public string? EventStatus { get; set; }
    public string? Remark { get; set; }
    public List<EventSpecLineReq>? Specs { get; set; }
}

public record EventEventFullResult(EventEvent Master, List<EventEventSpec> Specs);

public partial class InBrandBizService
{
    // ── Wave 8 (4/12 & 8/12): Prd_BOM ──
    public async Task<BizResult<PrdBom>> CreatePrdBomAsync(PrdBom input, string actor = "api")
    {
        var parentCode = (input.ProductCodeParent ?? "").Trim();
        var childCode = (input.ProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(parentCode))
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", "Mã hàng hóa Combo cha (ProductCodeParent) không được để trống.");
        if (string.IsNullOrWhiteSpace(childCode))
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Mã hàng hóa thành phần (ProductCode) không được để trống.");
        if (string.Equals(parentCode, childCode, StringComparison.OrdinalIgnoreCase))
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_Save_InvalidCOMBO", "Hàng hóa thành phần không được trùng với hàng hóa cha.");
        if (input.Qty <= 0)
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_Save_InvalidCOMBO", "Số lượng thành phần BOM phải > 0.");

        var parent = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == parentCode || p.Code == parentCode);
        if (parent == null)
            return BizResult<PrdBom>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa cha '{parentCode}'.");
        var child = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == childCode || p.Code == childCode);
        if (child == null)
            return BizResult<PrdBom>.Missing("ErridInBrand.Mst_Product_CheckDB_MstProductTbl_ProductCodeNotFound", $"Không tìm thấy hàng hóa thành phần '{childCode}'.");

        var normParent = parent.ProductCode ?? parent.Code;
        var normChild = child.ProductCode ?? child.Code;
        if (await db.PrdBoms.AnyAsync(x => x.ProductCodeParent == normParent && x.ProductCode == normChild))
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_Save_InvalidProductCodeUK", $"Thành phần '{normChild}' đã có trong BOM của '{normParent}'.");

        var now = UtcNow();
        input.ProductCodeParent = normParent;
        input.ProductCode = normChild;
        input.OrgID ??= parent.OrgID ?? "ORG001";
        input.OrgIDParent ??= parent.OrgID ?? "ORG001";
        input.NetworkID ??= parent.NetworkID ?? "NET001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.mp_ProductCode ??= child.ProductCode ?? child.Code;
        input.mp_ProductCodeUser ??= child.ProductCodeUser ?? child.Code;
        input.mp_ProductName ??= child.ProductName ?? child.Name;
        input.mp_UnitCode ??= child.UnitCode ?? "CAI";
        if (input.mp_UPBuy <= 0) input.mp_UPBuy = child.UPBuy;
        if (input.mp_UPSell <= 0) input.mp_UPSell = child.UPSell;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;

        db.PrdBoms.Add(input);
        await db.SaveChangesAsync();
        return BizResult<PrdBom>.Success(input);
    }

    public async Task<BizResult<PrdBom>> UpdatePrdBomAsync(int id, PrdBomPatch patch, string actor = "api")
    {
        var existing = await db.PrdBoms.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<PrdBom>.Missing("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Không tìm thấy dòng thành phần BOM.");
        if (patch.Qty.HasValue && patch.Qty.Value <= 0)
            return BizResult<PrdBom>.Bad("ErridInBrand.Mst_Product_Save_InvalidCOMBO", "Số lượng thành phần BOM phải > 0.");

        if (patch.Qty.HasValue) existing.Qty = patch.Qty.Value;
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "1" or "true" ? "1" : "0";
        if (patch.mp_ProductName != null) existing.mp_ProductName = patch.mp_ProductName.Trim();
        if (patch.mp_UnitCode != null) existing.mp_UnitCode = patch.mp_UnitCode.Trim();
        if (patch.mp_UPBuy.HasValue && patch.mp_UPBuy.Value >= 0) existing.mp_UPBuy = patch.mp_UPBuy.Value;
        if (patch.mp_UPSell.HasValue && patch.mp_UPSell.Value >= 0) existing.mp_UPSell = patch.mp_UPSell.Value;

        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<PrdBom>.Success(existing);
    }

    public async Task<BizResult<bool>> DeletePrdBomAsync(int id)
    {
        var existing = await db.PrdBoms.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Product_Save_Input_Prd_BOMTblNotFound", "Không tìm thấy dòng thành phần BOM.");
        db.PrdBoms.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 8 (3/12): Ord_Ord_OrderPO ──
    public async Task<BizResult<OrdOrdOrderPO>> CreateOrderPOAsync(OrdOrdOrderPO input, string actor = "api")
    {
        var poNo = string.IsNullOrWhiteSpace(input.OrderPONo) ? $"PO-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : input.OrderPONo.Trim();
        if (input.TotalValOrdActual < 0 || input.TotalValDiscountActual < 0 || input.TotalValPaid < 0)
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Tổng tiền, tiền chiết khấu và tiền đã trả không được âm.");
        if (input.TotalValDiscountActual > input.TotalValOrdActual)
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Tiền chiết khấu không được vượt quá tổng tiền đơn hàng.");
        if (await db.OrdOrdOrderPOs.AnyAsync(x => x.OrderPONo == poNo))
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Temp_PrintTemp_VerifyIDInfor_CreateX_InvalidOrderSRNoSys", $"Số đơn hàng '{poNo}' đã tồn tại.");

        var afterDiscount = Math.Round(input.TotalValOrdActual - input.TotalValDiscountActual, 2);
        var remain = Math.Round(afterDiscount - input.TotalValPaid, 2);
        if (remain < 0)
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Số tiền đã trả không được vượt quá thành tiền sau chiết khấu.");

        var now = UtcNow();
        input.OrderPONo = poNo;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.TotalPriceAfterDiscount = afterDiscount;
        input.TotalValRemain = remain;
        input.OrdStatus = string.IsNullOrWhiteSpace(input.OrdStatus) ? "PENDING" : input.OrdStatus.Trim().ToUpperInvariant();
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;

        db.OrdOrdOrderPOs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<OrdOrdOrderPO>.Success(input);
    }

    public async Task<BizResult<OrdOrdOrderPO>> UpdateOrderPOAsync(int id, OrderPOPatch patch, string actor = "api")
    {
        var existing = await db.OrdOrdOrderPOs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<OrdOrdOrderPO>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng PO.");

        var ordActual = patch.TotalValOrdActual ?? existing.TotalValOrdActual;
        var disc = patch.TotalValDiscountActual ?? existing.TotalValDiscountActual;
        var paid = patch.TotalValPaid ?? existing.TotalValPaid;
        if (ordActual < 0 || disc < 0 || paid < 0 || disc > ordActual)
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Giá trị tổng tiền / chiết khấu / đã trả không hợp lệ.");

        var afterDiscount = Math.Round(ordActual - disc, 2);
        var remain = Math.Round(afterDiscount - paid, 2);
        if (remain < 0)
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Số tiền đã trả không được vượt quá thành tiền sau chiết khấu.");

        if (patch.AreaCode != null) existing.AreaCode = patch.AreaCode.Trim();
        if (patch.AreaName != null) existing.AreaName = patch.AreaName.Trim();
        if (patch.DealerCode != null) existing.DealerCode = patch.DealerCode.Trim();
        if (patch.mdls_DealerSubName != null) existing.mdls_DealerSubName = patch.mdls_DealerSubName.Trim();
        existing.TotalValOrdActual = ordActual;
        existing.TotalValDiscountActual = disc;
        existing.TotalPriceAfterDiscount = afterDiscount;
        existing.TotalValPaid = paid;
        existing.TotalValRemain = remain;
        if (patch.OrdStatus != null) existing.OrdStatus = patch.OrdStatus.Trim().ToUpperInvariant();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrdOrderPO>.Success(existing);
    }

    public async Task<BizResult<OrdOrdOrderPO>> ApproveOrderPOAsync(int id, string actor = "api")
    {
        var existing = await db.OrdOrdOrderPOs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<OrdOrdOrderPO>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng PO.");
        if (existing.OrdStatus is "APPROVE" or "CANCEL")
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Đơn '{existing.OrderPONo}' đang ở trạng thái {existing.OrdStatus}, không thể duyệt.");

        var now = UtcNow();
        existing.OrdStatus = "APPROVE";
        existing.ApprDTimeUTC = now;
        existing.ApprBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrdOrderPO>.Success(existing);
    }

    public async Task<BizResult<OrdOrdOrderPO>> CancelOrderPOAsync(int id, string actor = "api")
    {
        var existing = await db.OrdOrdOrderPOs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<OrdOrdOrderPO>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng PO.");
        if (existing.OrdStatus == "FINISH")
            return BizResult<OrdOrdOrderPO>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Đơn '{existing.OrderPONo}' đã hoàn thành, không thể hủy.");

        var now = UtcNow();
        existing.OrdStatus = "CANCEL";
        existing.CancelDTimeUTC = now;
        existing.CancelBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrdOrderPO>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteOrderPOAsync(int id)
    {
        var existing = await db.OrdOrdOrderPOs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng PO.");
        if (existing.OrdStatus is "APPROVE" or "DELIVERY" or "FINISH")
            return BizResult<bool>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Không được xóa đơn '{existing.OrderPONo}' ở trạng thái {existing.OrdStatus}.");
        db.OrdOrdOrderPOs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 8 (11/12): Mst_InvOutType ──
    public async Task<BizResult<MstInvOutType>> CreateInvOutTypeAsync(MstInvOutType input, string actor = "api")
    {
        var code = (input.InvOutType ?? "").Trim().ToUpperInvariant();
        var name = (input.InvOutTypeName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstInvOutType>.Bad("ErridInBrand.Mst_InvOutType_Create_InvalidInvOutType", "Mã loại xuất kho (InvOutType) không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstInvOutType>.Bad("ErridInBrand.Mst_InvOutType_Create_InvalidInvOutTypeName", "Tên loại xuất kho (InvOutTypeName) không được để trống.");
        if (await db.MstInvOutTypes.AnyAsync(x => x.InvOutType == code))
            return BizResult<MstInvOutType>.Bad("ErridInBrand.Mst_InvOutType_CheckDB_InvOutTypeExist", $"Loại xuất kho '{code}' đã tồn tại.");

        input.InvOutType = code;
        input.InvOutTypeName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.FlagStatistic = input.FlagStatistic is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstInvOutTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstInvOutType>.Success(input);
    }

    public async Task<BizResult<MstInvOutType>> UpdateInvOutTypeAsync(int id, InvOutTypePatch patch, string actor = "api")
    {
        var existing = await db.MstInvOutTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<MstInvOutType>.Missing("ErridInBrand.Mst_InvOutType_CheckDB_InvOutTypeNotFound", "Không tìm thấy loại xuất kho.");
        if (patch.InvOutTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.InvOutTypeName))
                return BizResult<MstInvOutType>.Bad("ErridInBrand.Mst_InvOutType_Update_InvalidInvOutTypeName", "Tên loại xuất kho không được để trống.");
            existing.InvOutTypeName = patch.InvOutTypeName.Trim();
        }
        if (patch.FlagActive != null) existing.FlagActive = patch.FlagActive is "1" or "true" ? "1" : "0";
        if (patch.FlagStatistic != null) existing.FlagStatistic = patch.FlagStatistic is "1" or "true" ? "1" : "0";
        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstInvOutType>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteInvOutTypeAsync(int id)
    {
        var existing = await db.MstInvOutTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_InvOutType_CheckDB_InvOutTypeNotFound", "Không tìm thấy loại xuất kho.");
        if (await db.InventoryOuts.AnyAsync(o => o.InvOutType == existing.InvOutType))
            return BizResult<bool>.Bad("ErridInBrand.Mst_InvOutType_Delete_InvOutTypeNotAllowDelete", $"Loại xuất kho '{existing.InvOutType}' đã phát sinh phiếu xuất, không được xóa.");
        db.MstInvOutTypes.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 8 (6/12): Event_Event + Event_EventSpec + Mst_GLN ──
    public async Task<BizResult<MstGln>> CreateGlnAsync(MstGln input, string actor = "api")
    {
        var code = (input.GLNCode ?? "").Trim();
        var name = (input.GLNName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return BizResult<MstGln>.Bad("ErridInBrand.Event_Event_Save_InvalidGLNOrgCode", "Mã GLN và tên địa điểm GLN không được để trống.");
        if (await db.MstGlns.AnyAsync(x => x.GLNCode == code))
            return BizResult<MstGln>.Bad("ErridInBrand.Mst_GLN_CheckDB_MstGLNExist", $"Mã địa điểm GLN '{code}' đã tồn tại.");

        input.GLNCode = code;
        input.GLNName = name;
        input.OrgID ??= "ORG001";
        input.FlagActive = input.FlagActive is "0" ? "0" : "1";
        input.LogLUDTimeUTC = UtcNow();
        input.LogLUBy = actor;
        db.MstGlns.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstGln>.Success(input);
    }

    public async Task<BizResult<EventEventFullResult>> SaveEventAsync(EventSaveRequest req, string actor = "api")
    {
        var cteCode = (req.CTECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(cteCode))
            return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidCTE", "Loại sự kiện (CTECode) không được để trống.");
        var cte = await db.MstCTEs.AsNoTracking().FirstOrDefaultAsync(x => x.CTECode == cteCode);
        if (cte == null)
            return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidCTE", $"Loại sự kiện '{cteCode}' không tồn tại.");

        MstGln? gln = null;
        if (!string.IsNullOrWhiteSpace(req.GLNOrgCode))
        {
            var gCode = req.GLNOrgCode.Trim();
            gln = await db.MstGlns.AsNoTracking().FirstOrDefaultAsync(x => x.GLNCode == gCode);
            if (gln == null)
                return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidGLNOrgCode", $"Mã địa điểm GLN '{gCode}' không tồn tại.");
        }

        var eventNo = string.IsNullOrWhiteSpace(req.EventNo) ? $"EVT-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : req.EventNo.Trim();
        if (await db.EventEvents.AnyAsync(x => x.EventNo == eventNo))
            return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_CheckDB_EventExist", $"Mã sự kiện '{eventNo}' đã tồn tại.");

        var cteKdes = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == cteCode).ToListAsync();
        var specsReq = req.Specs ?? [];

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            // Kiểm tra các KDE khóa bắt buộc của CTE
            foreach (var ck in cteKdes.Where(x => x.FlagKey == "1"))
            {
                var matched = specsReq.FirstOrDefault(s => s.KDECode != null && s.KDECode.Trim() == ck.KDECode);
                if (matched == null || (string.IsNullOrWhiteSpace(matched.KDEValue) && string.IsNullOrWhiteSpace(matched.KDEValueKeys)))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_EventNotEnoughKeyValues", $"Trường khóa bắt buộc '{ck.KDEDesc ?? ck.KDECode}' chưa được nhập giá trị.");
                }
            }

            var specEntities = new List<EventEventSpec>();
            foreach (var s in specsReq)
            {
                var kCode = (s.KDECode ?? "").Trim();
                if (string.IsNullOrWhiteSpace(kCode))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidKDECode", "Mã thành phần KDE không được để trống.");
                }
                var kde = await db.MstKDEs.AsNoTracking().FirstOrDefaultAsync(k => k.KDECode == kCode);
                if (kde == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidKDECode", $"Mã KDE '{kCode}' không tồn tại trong danh mục.");
                }
                var ck = cteKdes.FirstOrDefault(x => x.KDECode == kCode);
                specEntities.Add(new EventEventSpec
                {
                    EventNo = eventNo,
                    CTECode = cteCode,
                    KDECode = kCode,
                    NetworkID = "NET001",
                    KDEValue = s.KDEValue?.Trim(),
                    KDEValueKeys = s.KDEValueKeys?.Trim(),
                    EventStatusSpec = s.EventStatusSpec is "0" ? "0" : "1",
                    KDEDesc = kde.KDEDesc,
                    FlagOSOrgView = ck?.FlagOSOrgView ?? kde.FlagOSOrgView ?? "1",
                    FlagQuery = kde.FlagQuery,
                    mkde_DataType = kde.DataType,
                    mkde_RefNoList = kde.RefNoList,
                    mkde_FlagList = kde.FlagList,
                    ctekde_FlagKey = ck?.FlagKey ?? "0",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            var master = new EventEvent
            {
                EventNo = eventNo,
                NetworkID = "NET001",
                OrgID = "ORG001",
                CTECode = cteCode,
                CTEDesc = cte.CTEDesc,
                TplVECode = cte.TplVECode,
                UIStyleCode = string.IsNullOrWhiteSpace(req.UIStyleCode) ? "0" : req.UIStyleCode.Trim(),
                GLNOrgCode = gln?.GLNCode,
                GLNOrgName = gln?.GLNName,
                GPSLat = gln?.GPSLat,
                GPSLong = gln?.GPSLong,
                CreateDTimeUTC = now,
                CreateBy = actor,
                LUDTimeUTC = now,
                LUBy = actor,
                EventStatus = req.EventStatus is "0" ? "0" : "1",
                Remark = req.Remark?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };

            db.EventEvents.Add(master);
            if (specEntities.Count > 0) db.EventEventSpecs.AddRange(specEntities);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<EventEventFullResult>.Success(new EventEventFullResult(master, specEntities));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<EventEventFullResult>> UpdateEventAsync(int id, EventUpdatePatch patch, string actor = "api")
    {
        var master = await db.EventEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<EventEventFullResult>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Không tìm thấy sự kiện.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            if (patch.GLNOrgCode != null)
            {
                var gCode = patch.GLNOrgCode.Trim();
                if (string.IsNullOrEmpty(gCode))
                {
                    master.GLNOrgCode = null;
                    master.GLNOrgName = null;
                    master.GPSLat = null;
                    master.GPSLong = null;
                }
                else
                {
                    var gln = await db.MstGlns.AsNoTracking().FirstOrDefaultAsync(x => x.GLNCode == gCode);
                    if (gln == null)
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidGLNOrgCode", $"Mã địa điểm GLN '{gCode}' không tồn tại.");
                    }
                    master.GLNOrgCode = gln.GLNCode;
                    master.GLNOrgName = gln.GLNName;
                    master.GPSLat = gln.GPSLat;
                    master.GPSLong = gln.GPSLong;
                }
            }
            if (patch.UIStyleCode != null) master.UIStyleCode = patch.UIStyleCode.Trim();
            if (patch.EventStatus != null) master.EventStatus = patch.EventStatus is "1" or "true" ? "1" : "0";
            if (patch.Remark != null) master.Remark = patch.Remark.Trim();

            if (patch.Specs != null)
            {
                var cteKdes = await db.CteKdes.AsNoTracking().Where(x => x.CTECode == master.CTECode).ToListAsync();
                foreach (var ck in cteKdes.Where(x => x.FlagKey == "1"))
                {
                    var matched = patch.Specs.FirstOrDefault(s => s.KDECode != null && s.KDECode.Trim() == ck.KDECode);
                    if (matched == null || (string.IsNullOrWhiteSpace(matched.KDEValue) && string.IsNullOrWhiteSpace(matched.KDEValueKeys)))
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_EventNotEnoughKeyValues", $"Trường khóa bắt buộc '{ck.KDEDesc ?? ck.KDECode}' chưa được nhập giá trị.");
                    }
                }

                var oldSpecs = await db.EventEventSpecs.Where(x => x.EventNo == master.EventNo).ToListAsync();
                db.EventEventSpecs.RemoveRange(oldSpecs);
                foreach (var s in patch.Specs)
                {
                    var kCode = (s.KDECode ?? "").Trim();
                    var kde = await db.MstKDEs.AsNoTracking().FirstOrDefaultAsync(k => k.KDECode == kCode);
                    if (kde == null)
                    {
                        await tx.RollbackAsync();
                        db.ChangeTracker.Clear();
                        return BizResult<EventEventFullResult>.Bad("ErridInBrand.Event_Event_Save_InvalidKDECode", $"Mã KDE '{kCode}' không tồn tại.");
                    }
                    var ck = cteKdes.FirstOrDefault(x => x.KDECode == kCode);
                    db.EventEventSpecs.Add(new EventEventSpec
                    {
                        EventNo = master.EventNo,
                        CTECode = master.CTECode,
                        KDECode = kCode,
                        NetworkID = master.NetworkID ?? "NET001",
                        KDEValue = s.KDEValue?.Trim(),
                        KDEValueKeys = s.KDEValueKeys?.Trim(),
                        EventStatusSpec = s.EventStatusSpec is "0" ? "0" : "1",
                        KDEDesc = kde.KDEDesc,
                        FlagOSOrgView = ck?.FlagOSOrgView ?? kde.FlagOSOrgView ?? "1",
                        FlagQuery = kde.FlagQuery,
                        mkde_DataType = kde.DataType,
                        mkde_RefNoList = kde.RefNoList,
                        mkde_FlagList = kde.FlagList,
                        ctekde_FlagKey = ck?.FlagKey ?? "0",
                        LogLUDTimeUTC = now,
                        LogLUBy = actor
                    });
                }
            }

            master.LUDTimeUTC = now;
            master.LUBy = actor;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var specs = await db.EventEventSpecs.AsNoTracking().Where(x => x.EventNo == master.EventNo).ToListAsync();
            return BizResult<EventEventFullResult>.Success(new EventEventFullResult(master, specs));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<bool>> DeleteEventAsync(int id)
    {
        var master = await db.EventEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<bool>.Missing("ErridInBrand.Event_Event_CheckDB_EventNotFound", "Không tìm thấy sự kiện.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var specs = await db.EventEventSpecs.Where(x => x.EventNo == master.EventNo).ToListAsync();
            db.EventEventSpecs.RemoveRange(specs);
            db.EventEvents.Remove(master);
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
}
