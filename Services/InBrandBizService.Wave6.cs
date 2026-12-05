using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public partial interface IInBrandBizService
{
    // ── Wave 6 (1/12): Map_UserInNotifyType ──
    Task<BizResult<MstNotifyType>> CreateNotifyTypeAsync(MstNotifyType input, string actor = "api");
    Task<BizResult<MstManageNotify>> CreateManageNotifyAsync(MstManageNotify input, string actor = "api");
    Task<BizResult<int>> SaveUserNotifyMatrixAsync(IEnumerable<MapUserNotifyPair> pairs, string actor = "api");
    Task<BizResult<bool>> DeleteNotifyTypeAsync(int id);

    // ── Wave 6 (2/12): InvF_FrmOut_GetViewWebsite ──
    Task<BizResult<InvFFrmOutGetViewWebsite>> CreateFrmOutWebsiteAsync(InvFFrmOutGetViewWebsite input, string actor = "api");
    Task<BizResult<InvFFrmOutGetViewWebsite>> UpdateFrmOutWebsiteAsync(int id, FrmOutWebsitePatch patch, string actor = "api");
    Task<BizResult<InvFFrmOutGetViewWebsite>> ApproveFrmOutWebsiteAsync(int id, string actor = "api");
    Task<BizResult<bool>> DeleteFrmOutWebsiteAsync(int id);

    // ── Wave 6 (3/12 & 4/12): InvF_InvOut + InvF_InvOut_Info ──
    Task<BizResult<InvFInvOutFullResult>> SaveInvOutFullAsync(InvFInvOutFullRequest req, string actor = "api");
    Task<BizResult<InvFInvOut>> UpdateInvOutAsync(int id, InvFInvOutPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvOutAsync(int id);

    // ── Wave 6 (5/12): InvF_InventoryOutFG/Approve ──
    Task<BizResult<InvFInventoryOutFG>> CreateInventoryOutFGAsync(InvFInventoryOutFG input, IEnumerable<InvFInventoryOutFGDtl>? dtls = null, string actor = "api");
    Task<BizResult<InvFInventoryOutFG>> UpdateInventoryOutFGAsync(int id, InvFInventoryOutFGPatch patch, string actor = "api");
    Task<BizResult<InvFInventoryOutFG>> ApproveInventoryOutFGAsync(int id, IEnumerable<int>? approvedDtlIds, string? remark, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryOutFGAsync(int id);

    // ── Wave 6 (6/12): InvF_InventoryInFG/ImportExcel ──
    Task<BizResult<InvFInventoryInFG>> CreateInventoryInFGAsync(InvFInventoryInFG input, IEnumerable<InvFInventoryInFGDtl>? dtls = null, string actor = "api");
    Task<BizResult<InvFInventoryInFG>> UpdateInventoryInFGAsync(int id, InvFInventoryInFGPatch patch, string actor = "api");
    Task<BizResult<List<InvFInventoryInFGDtl>>> ImportInventoryInFGDtlsAsync(string ifInvInFgNo, IEnumerable<InvFInventoryInFGDtl> rows, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryInFGAsync(int id);

    // ── Wave 6 (8/12): InvF_InventoryInInstSerial ──
    Task<BizResult<InvFInventoryInInstSerial>> CreateInventoryInSerialAsync(InvFInventoryInInstSerial input, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryInSerialAsync(int id);

    // ── Wave 6 (9/12 & 10/12): CheckAreaByProductID (Search_GPSSearch) ──
    Task<BizResult<SearchGPSSearch>> CreateGpsSearchAsync(SearchGPSSearch input, string actor = "api");
    Task<CheckAreaByProductIdResult> CheckAreaByProductIDAsync(string? productId);

    // ── Wave 6 (11/12): Ord_OrderTemp ──
    Task<BizResult<OrdOrderTemp>> CreateOrderTempAsync(OrdOrderTemp input, string actor = "api");
    Task<BizResult<OrdOrderTemp>> UpdateOrderTempAsync(int id, OrdOrderTempPatch patch, string actor = "api");
    Task<BizResult<OrdOrderTemp>> ApproveOrderTempAsync(int id, string? remark, string actor = "api");
    Task<BizResult<int>> BatchDeleteOrderTempAsync(IEnumerable<int> ids);
}

// ── DTOs & Patches Wave 6 (null = giữ nguyên, chống wipe cột khi partial PUT) ──
public record MapUserNotifyPair(string UserCode, string NotifyType, string FlagNotify);

public class FrmOutWebsitePatch
{
    public string? IF_InvOutNoUser { get; set; }
    public string? InvOutDateUser { get; set; }
    public string? CustomerCode { get; set; }
    public string? mc_CustomerCodeSys { get; set; }
    public string? mc_CustomerName { get; set; }
    public string? MarketAreaCode { get; set; }
    public string? mma_MarketAreaName { get; set; }
    public string? InvCode { get; set; }
    public string? TransportType { get; set; }
    public string? LicensePlates { get; set; }
    public string? ExInfo { get; set; }
    public string? QRCode { get; set; }
    public string? QRCodeVersion { get; set; }
    public string? Remark { get; set; }
    public string? FOutStatus { get; set; }
    public string? iffod_ProductCodeUser { get; set; }
    public string? iffod_UnitCode { get; set; }
    public decimal? iffod_Qty { get; set; }
    public string? iffod_FOutStatusDtl { get; set; }
    public string? mp_ProductCodeBase { get; set; }
    public string? mp_ProductCode { get; set; }
    public string? mp_ProductName { get; set; }
    public string? mp_ProductnameEN { get; set; }
    public string? mp_UnitCode { get; set; }
    public decimal? mp_ValConvert { get; set; }
    public string? FlagExist { get; set; }
}

public class InvFInvOutPatch
{
    public string? FormNoUser { get; set; }
    public string? RefNo { get; set; }
    public string? InvOutType { get; set; }
    public string? InvOutTypeName { get; set; }
    public string? InvCode { get; set; }
    public string? InvName { get; set; }
    public string? TransportType { get; set; }
    public string? PlateNo { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? MarketAreaCode { get; set; }
    public string? MarketAreaName { get; set; }
}

public class InvFInvOutFullRequest
{
    public int? Id { get; set; }
    public InvFInvOut Master { get; set; } = new();
    public List<InvFInvOutDtl> Details { get; set; } = [];
}
public record InvFInvOutFullResult(InvFInvOut Master, List<InvFInvOutDtl> Details);

public class InvFInventoryOutFGPatch
{
    public string? MST { get; set; }
    public string? FormOutType { get; set; }
    public string? InvOutType { get; set; }
    public string? InvCode { get; set; }
    public string? PMType { get; set; }
    public string? Remark { get; set; }
    public string? InvFOutType { get; set; }
    public string? PlateNo { get; set; }
    public string? MoocNo { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhoneNo { get; set; }
    public string? AgentCode { get; set; }
    public string? CustomerName { get; set; }
}

public class InvFInventoryInFGPatch
{
    public string? FormInType { get; set; }
    public string? InvInType { get; set; }
    public string? DLCode { get; set; }
    public string? MST { get; set; }
    public string? InvCode { get; set; }
    public string? PMType { get; set; }
    public string? IF_InvInFGStatus { get; set; }
    public string? Remark { get; set; }
}

public class OrdOrderTempPatch
{
    public string? OrderNo { get; set; }
    public string? OrderType { get; set; }
    public string? UserCodeSM { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerContactName { get; set; }
    public string? CustomerContactPhone { get; set; }
    public string? CustomerAreaCode { get; set; }
    public string? CustomerAreaName { get; set; }
    public string? PrdPriceCode { get; set; }
    public string? CmsPolicyCodeSys { get; set; }
    public string? RemarkDL { get; set; }
    public string? RemarkOrg { get; set; }
    public string? FlagInvoice { get; set; }
    public string? FlagContract { get; set; }
    public string? FlagLQ { get; set; }
    public decimal? TotalValOrderAppr { get; set; }
    public decimal? TotalValOrderApprAfterDiffer { get; set; }
    public decimal? TotalValOrderDc { get; set; }
    public decimal? TotalValDifferReturn { get; set; }
    public decimal? TotalValPmt { get; set; }
    public decimal? ValLQReceive { get; set; }
    public decimal? ValPartnerReceive { get; set; }
    public string? InvoiceNo { get; set; }
    public string? ContractNo { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? EstimatedDeliverDate { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal? ExchangeRate { get; set; }
    public string? OrderStatus { get; set; }
    public string? DeliverStatus { get; set; }
    public string? InvoiceStatus { get; set; }
    public string? PaymentStatus { get; set; }
    public string? GenerateStatus { get; set; }
    public string? Remark { get; set; }
    public string? ct_MST { get; set; }
}

public record CheckAreaByProductIdResult(
    string ProductID,
    InvInventoryVerifiedID? VerifiedInfo,
    List<SearchGPSSearch> GpsHistory,
    bool HasAreaMismatch,
    string? MismatchDetail);

public partial class InBrandBizService
{
    private static string UtcNow() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    // ── Wave 6 (1/12): Map_UserInNotifyType ──
    public async Task<BizResult<MstNotifyType>> CreateNotifyTypeAsync(MstNotifyType input, string actor = "api")
    {
        var code = (input.NotifyType ?? "").Trim().ToUpperInvariant();
        var desc = (input.NotifyDesc ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstNotifyType>.Bad("ErridInBrand.Mst_NotifyType_Create_InvalidNotifyType", "Mã loại thông báo không được để trống.");
        if (string.IsNullOrWhiteSpace(desc))
            return BizResult<MstNotifyType>.Bad("ErridInBrand.Mst_NotifyType_Create_InvalidNotifyTypeDesc", "Mô tả loại thông báo không được để trống.");
        if (await db.MstNotifyTypes.AnyAsync(x => x.NotifyType == code))
            return BizResult<MstNotifyType>.Bad("ErridInBrand.Mst_NotifyType_CheckDB_NotifyTypeExist", $"Loại thông báo '{code}' đã tồn tại.");

        var entity = new MstNotifyType
        {
            NotifyType = code,
            NotifyDesc = desc,
            DefaultActive = input.DefaultActive is "1" or "true" ? "1" : "0",
            LogLUDTimeUTC = UtcNow(),
            LogLUBy = actor
        };
        db.MstNotifyTypes.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<MstNotifyType>.Success(entity);
    }

    public async Task<BizResult<MstManageNotify>> CreateManageNotifyAsync(MstManageNotify input, string actor = "api")
    {
        var userCode = (input.UserCode ?? "").Trim();
        var userName = (input.UserName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(userCode))
            return BizResult<MstManageNotify>.Bad("ErridInBrand.Mst_ManageNotify_Create_InvalidUserCode", "Mã người dùng / Email không được để trống.");
        if (await db.MstManageNotifies.AnyAsync(x => x.UserCode == userCode))
            return BizResult<MstManageNotify>.Bad("ErridInBrand.Mst_ManageNotify_CheckDB_OrganExist", $"Người dùng '{userCode}' đã có trong danh sách quản lý.");

        var entity = new MstManageNotify
        {
            UserCode = userCode,
            UserName = string.IsNullOrWhiteSpace(userName) ? userCode : userName,
            LogLUDTimeUTC = UtcNow(),
            LogLUBy = actor
        };
        db.MstManageNotifies.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<MstManageNotify>.Success(entity);
    }

    public async Task<BizResult<int>> SaveUserNotifyMatrixAsync(IEnumerable<MapUserNotifyPair> pairs, string actor = "api")
    {
        var list = pairs?.ToList() ?? [];
        if (list.Count == 0)
            return BizResult<int>.Bad("ErridInBrand.Map_UserInNotifyType_SaveX_Input_InvoiceTblInvalid", "Không có phân quyền nào để cập nhật.");

        var now = UtcNow();
        var updated = 0;
        foreach (var p in list)
        {
            var u = (p.UserCode ?? "").Trim();
            var nt = (p.NotifyType ?? "").Trim();
            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(nt)) continue;

            var flag = p.FlagNotify is "1" or "true" or "on" ? "1" : "0";
            var existing = await db.MapUserInNotifyTypes.FirstOrDefaultAsync(x => x.UserCode == u && x.NotifyType == nt);
            if (existing == null)
            {
                db.MapUserInNotifyTypes.Add(new MapUserInNotifyType
                {
                    UserCode = u,
                    NotifyType = nt,
                    FlagNotify = flag,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            else
            {
                existing.FlagNotify = flag;
                existing.LogLUDTimeUTC = now;
                existing.LogLUBy = actor;
            }
            updated++;
        }
        await db.SaveChangesAsync();
        return BizResult<int>.Success(updated);
    }

    public async Task<BizResult<bool>> DeleteNotifyTypeAsync(int id)
    {
        var existing = await db.MstNotifyTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_NotifyType_CheckDB_NotifyTypeFound", "Không tìm thấy loại thông báo.");

        var mappings = await db.MapUserInNotifyTypes.Where(x => x.NotifyType == existing.NotifyType).ToListAsync();
        if (mappings.Count > 0) db.MapUserInNotifyTypes.RemoveRange(mappings);
        db.MstNotifyTypes.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (2/12): InvF_FrmOut_GetViewWebsite ──
    public async Task<BizResult<InvFFrmOutGetViewWebsite>> CreateFrmOutWebsiteAsync(InvFFrmOutGetViewWebsite input, string actor = "api")
    {
        var foNo = string.IsNullOrWhiteSpace(input.IF_FONo) ? $"FO-WEB-{DateTime.UtcNow:yyyyMMddHHmmss}" : input.IF_FONo.Trim();
        if (input.iffod_Qty <= 0)
            return BizResult<InvFFrmOutGetViewWebsite>.Bad("ErridInBrand.InvF_FrmOut_Save_InvFInventoryOutFGDtlTblInvalid", "Số lượng xuất phải lớn hơn 0.");
        if (input.mp_ValConvert <= 0) input.mp_ValConvert = 1m;

        var now = UtcNow();
        input.IF_FONo = foNo;
        input.NetworkID ??= "NET001";
        input.OrgID ??= "ORG001";
        input.QRCodeVersion ??= "V2";
        input.FOutStatus = string.IsNullOrWhiteSpace(input.FOutStatus) ? "PENDING" : input.FOutStatus.Trim().ToUpperInvariant();
        input.iffod_FOutStatusDtl = string.IsNullOrWhiteSpace(input.iffod_FOutStatusDtl) ? "NOTPROCESSED" : input.iffod_FOutStatusDtl.Trim().ToUpperInvariant();
        input.FlagExist = input.FlagExist is "0" ? "0" : "1";
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;

        db.InvFFrmOutGetViewWebsites.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFFrmOutGetViewWebsite>.Success(input);
    }

    public async Task<BizResult<InvFFrmOutGetViewWebsite>> UpdateFrmOutWebsiteAsync(int id, FrmOutWebsitePatch patch, string actor = "api")
    {
        var existing = await db.InvFFrmOutGetViewWebsites.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFFrmOutGetViewWebsite>.Missing("ErridInBrand.InvF_FrmOut_CheckDB_IF_InvOutNoUserNotFound", "Không tìm thấy phiếu xuất website.");

        if (patch.iffod_Qty.HasValue && patch.iffod_Qty.Value <= 0)
            return BizResult<InvFFrmOutGetViewWebsite>.Bad("ErridInBrand.InvF_FrmOut_Save_InvFInventoryOutFGDtlTblInvalid", "Số lượng xuất phải lớn hơn 0.");

        if (patch.IF_InvOutNoUser != null) existing.IF_InvOutNoUser = patch.IF_InvOutNoUser.Trim();
        if (patch.InvOutDateUser != null) existing.InvOutDateUser = patch.InvOutDateUser.Trim();
        if (patch.CustomerCode != null) existing.CustomerCode = patch.CustomerCode.Trim();
        if (patch.mc_CustomerCodeSys != null) existing.mc_CustomerCodeSys = patch.mc_CustomerCodeSys.Trim();
        if (patch.mc_CustomerName != null) existing.mc_CustomerName = patch.mc_CustomerName.Trim();
        if (patch.MarketAreaCode != null) existing.MarketAreaCode = patch.MarketAreaCode.Trim();
        if (patch.mma_MarketAreaName != null) existing.mma_MarketAreaName = patch.mma_MarketAreaName.Trim();
        if (patch.InvCode != null) existing.InvCode = patch.InvCode.Trim();
        if (patch.TransportType != null) existing.TransportType = patch.TransportType.Trim();
        if (patch.LicensePlates != null) existing.LicensePlates = patch.LicensePlates.Trim();
        if (patch.ExInfo != null) existing.ExInfo = patch.ExInfo.Trim();
        if (patch.QRCode != null) existing.QRCode = patch.QRCode.Trim();
        if (patch.QRCodeVersion != null) existing.QRCodeVersion = patch.QRCodeVersion.Trim();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        if (patch.FOutStatus != null) existing.FOutStatus = patch.FOutStatus.Trim().ToUpperInvariant();
        if (patch.iffod_ProductCodeUser != null) existing.iffod_ProductCodeUser = patch.iffod_ProductCodeUser.Trim();
        if (patch.iffod_UnitCode != null) existing.iffod_UnitCode = patch.iffod_UnitCode.Trim();
        if (patch.iffod_Qty.HasValue) existing.iffod_Qty = patch.iffod_Qty.Value;
        if (patch.iffod_FOutStatusDtl != null) existing.iffod_FOutStatusDtl = patch.iffod_FOutStatusDtl.Trim().ToUpperInvariant();
        if (patch.mp_ProductCodeBase != null) existing.mp_ProductCodeBase = patch.mp_ProductCodeBase.Trim();
        if (patch.mp_ProductCode != null) existing.mp_ProductCode = patch.mp_ProductCode.Trim();
        if (patch.mp_ProductName != null) existing.mp_ProductName = patch.mp_ProductName.Trim();
        if (patch.mp_ProductnameEN != null) existing.mp_ProductnameEN = patch.mp_ProductnameEN.Trim();
        if (patch.mp_UnitCode != null) existing.mp_UnitCode = patch.mp_UnitCode.Trim();
        if (patch.mp_ValConvert.HasValue && patch.mp_ValConvert.Value > 0) existing.mp_ValConvert = patch.mp_ValConvert.Value;
        if (patch.FlagExist != null) existing.FlagExist = patch.FlagExist is "0" ? "0" : "1";

        existing.LogLUDTimeUTC = UtcNow();
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFFrmOutGetViewWebsite>.Success(existing);
    }

    public async Task<BizResult<InvFFrmOutGetViewWebsite>> ApproveFrmOutWebsiteAsync(int id, string actor = "api")
    {
        var existing = await db.InvFFrmOutGetViewWebsites.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFFrmOutGetViewWebsite>.Missing("ErridInBrand.InvF_FrmOut_CheckDB_IF_InvOutNoUserNotFound", "Không tìm thấy phiếu xuất website.");
        if (string.Equals(existing.FOutStatus, "APPROVE", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFFrmOutGetViewWebsite>.Bad("ErridInBrand.InvF_FrmOut_CheckDB_StatusNotMatched", "Phiếu xuất website đã được duyệt trước đó.");

        var now = UtcNow();
        existing.FOutStatus = "APPROVE";
        existing.iffod_FOutStatusDtl = "PROCESSED";
        existing.FlagExist = "1";
        existing.ApprDTimeUTC = now;
        existing.ApprBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFFrmOutGetViewWebsite>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteFrmOutWebsiteAsync(int id)
    {
        var existing = await db.InvFFrmOutGetViewWebsites.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_FrmOut_CheckDB_IF_InvOutNoUserNotFound", "Không tìm thấy phiếu xuất website.");
        db.InvFFrmOutGetViewWebsites.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (3/12 & 4/12): InvF_InvOut + InvF_InvOut_Info ──
    public async Task<BizResult<InvFInvOutFullResult>> SaveInvOutFullAsync(InvFInvOutFullRequest req, string actor = "api")
    {
        var m = req.Master;
        if (string.IsNullOrWhiteSpace(m.FormNoUser))
            return BizResult<InvFInvOutFullResult>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidFormNoUserNullOrEmpty", "Số phiếu xuất người dùng không được để trống.");
        if (string.IsNullOrWhiteSpace(m.InvCode))
            return BizResult<InvFInvOutFullResult>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidInvCodeNullOrEmpty", "Kho xuất không được để trống.");
        if (string.IsNullOrWhiteSpace(m.CustomerCodeSys))
            return BizResult<InvFInvOutFullResult>.Bad("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Đại lý nhận hàng không được để trống.");

        // Validate chi tiết trước khi mở transaction xóa/ghi để tránh mất dữ liệu khi lỗi
        var validDetails = new List<InvFInvOutDtl>();
        foreach (var d in req.Details)
        {
            if (string.IsNullOrWhiteSpace(d.ProductCode)) continue;
            if (d.Qty <= 0)
                return BizResult<InvFInvOutFullResult>.Bad("ErridInBrand.InvF_InvOut_Save_InvFInvOutDtlTblInvalid", $"Số lượng sản phẩm '{d.ProductCode}' phải > 0.");
            validDetails.Add(d);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = UtcNow();
            InvFInvOut master;
            if (req.Id.HasValue && req.Id.Value > 0)
            {
                var found = await db.InvFInvOuts.FirstOrDefaultAsync(x => x.Id == req.Id.Value);
                if (found == null)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<InvFInvOutFullResult>.Missing("ErridInBrand.InvF_InvOut_CheckDB_IF_InvOutNoNotFound", "Không tìm thấy lệnh xuất kho.");
                }
                master = found;
                master.FormNoUser = m.FormNoUser.Trim();
                master.RefNo = m.RefNo?.Trim();
                master.InvOutType = m.InvOutType?.Trim();
                master.InvOutTypeName = m.InvOutTypeName?.Trim();
                master.InvCode = m.InvCode.Trim();
                master.InvName = m.InvName?.Trim();
                master.TransportType = m.TransportType?.Trim();
                master.PlateNo = m.PlateNo?.Trim();
                master.CustomerCodeSys = m.CustomerCodeSys.Trim();
                master.CustomerCode = m.CustomerCode?.Trim();
                master.CustomerName = m.CustomerName?.Trim();
                master.MarketAreaCode = m.MarketAreaCode?.Trim();
                master.MarketAreaName = m.MarketAreaName?.Trim();
                master.LogLUDTime = now;
                master.LogLUBy = actor;
            }
            else
            {
                var no = string.IsNullOrWhiteSpace(m.IF_InvOutNo) ? $"IO-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : m.IF_InvOutNo.Trim();
                if (await db.InvFInvOuts.AnyAsync(x => x.IF_InvOutNo == no))
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return BizResult<InvFInvOutFullResult>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidIF_InvOutNoExist", $"Số phiếu xuất HT '{no}' đã tồn tại.");
                }

                master = new InvFInvOut
                {
                    IF_InvOutNo = no,
                    NetWorkID = m.NetWorkID ?? "NET001",
                    OrgID = m.OrgID ?? "ORG001",
                    FormNoUser = m.FormNoUser.Trim(),
                    RefNo = m.RefNo?.Trim(),
                    InvOutType = m.InvOutType?.Trim(),
                    InvOutTypeName = m.InvOutTypeName?.Trim(),
                    InvCode = m.InvCode.Trim(),
                    InvName = m.InvName?.Trim(),
                    TransportType = m.TransportType?.Trim(),
                    PlateNo = m.PlateNo?.Trim(),
                    CustomerCodeSys = m.CustomerCodeSys.Trim(),
                    CustomerCode = m.CustomerCode?.Trim(),
                    CustomerName = m.CustomerName?.Trim(),
                    MarketAreaCode = m.MarketAreaCode?.Trim(),
                    MarketAreaName = m.MarketAreaName?.Trim(),
                    CreateDTime = now,
                    CreateBy = actor,
                    LogLUDTime = now,
                    LogLUBy = actor
                };
                db.InvFInvOuts.Add(master);
            }

            // Lookup cache names if missing
            if (string.IsNullOrWhiteSpace(master.InvName))
            {
                var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == master.InvCode);
                if (inv != null) master.InvName = inv.InvName;
            }
            if (string.IsNullOrWhiteSpace(master.CustomerName))
            {
                var cus = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerCodeSys == master.CustomerCodeSys || x.CustomerCode == master.CustomerCodeSys);
                if (cus != null)
                {
                    master.CustomerCodeSys = cus.CustomerCodeSys;
                    master.CustomerCode ??= cus.CustomerCode;
                    master.CustomerName = cus.CustomerName;
                }
            }

            await db.SaveChangesAsync();

            var oldDtls = await db.InvFInvOutDtls.Where(d => d.IF_InvOutNo == master.IF_InvOutNo).ToListAsync();
            if (oldDtls.Count > 0)
            {
                db.InvFInvOutDtls.RemoveRange(oldDtls);
                await db.SaveChangesAsync();
            }

            var savedDtls = new List<InvFInvOutDtl>();
            foreach (var d in validDetails)
            {
                var valConv = d.ValConvert > 0 ? d.ValConvert : 1m;
                var dtl = new InvFInvOutDtl
                {
                    IF_InvOutNo = master.IF_InvOutNo,
                    ProductCode = d.ProductCode.Trim(),
                    ProductCodeUser = d.ProductCodeUser ?? d.ProductCode.Trim(),
                    ProductName = d.ProductName,
                    UnitCode = d.UnitCode,
                    UnitCodeParent = d.UnitCodeParent,
                    ValConvert = valConv,
                    Qty = d.Qty,
                    QtyConvert = d.QtyConvert > 0 ? d.QtyConvert : Math.Round(d.Qty / valConv, 2),
                    FlagProduct = d.FlagProduct is "0" ? "0" : "1",
                    LogLUDTime = now,
                    LogLUBy = actor
                };
                db.InvFInvOutDtls.Add(dtl);
                savedDtls.Add(dtl);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvFInvOutFullResult>.Success(new InvFInvOutFullResult(master, savedDtls));
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<InvFInvOut>> UpdateInvOutAsync(int id, InvFInvOutPatch patch, string actor = "api")
    {
        var existing = await db.InvFInvOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInvOut>.Missing("ErridInBrand.InvF_InvOut_CheckDB_IF_InvOutNoNotFound", "Không tìm thấy lệnh xuất kho.");

        if (patch.FormNoUser != null) existing.FormNoUser = patch.FormNoUser.Trim();
        if (patch.RefNo != null) existing.RefNo = patch.RefNo.Trim();
        if (patch.InvOutType != null) existing.InvOutType = patch.InvOutType.Trim();
        if (patch.InvOutTypeName != null) existing.InvOutTypeName = patch.InvOutTypeName.Trim();
        if (patch.InvCode != null) existing.InvCode = patch.InvCode.Trim();
        if (patch.InvName != null) existing.InvName = patch.InvName.Trim();
        if (patch.TransportType != null) existing.TransportType = patch.TransportType.Trim();
        if (patch.PlateNo != null) existing.PlateNo = patch.PlateNo.Trim();
        if (patch.CustomerCodeSys != null) existing.CustomerCodeSys = patch.CustomerCodeSys.Trim();
        if (patch.CustomerCode != null) existing.CustomerCode = patch.CustomerCode.Trim();
        if (patch.CustomerName != null) existing.CustomerName = patch.CustomerName.Trim();
        if (patch.MarketAreaCode != null) existing.MarketAreaCode = patch.MarketAreaCode.Trim();
        if (patch.MarketAreaName != null) existing.MarketAreaName = patch.MarketAreaName.Trim();
        existing.LogLUDTime = UtcNow();
        existing.LogLUBy = actor;

        await db.SaveChangesAsync();
        return BizResult<InvFInvOut>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteInvOutAsync(int id)
    {
        var existing = await db.InvFInvOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InvOut_CheckDB_IF_InvOutNoNotFound", "Không tìm thấy lệnh xuất kho.");
        if (DateTime.TryParse(existing.CreateDTime, out var createdAt) && (DateTime.UtcNow - createdAt).TotalDays > 60)
            return BizResult<bool>.Bad("ErridInBrand.InvF_InvOut_Save_InvalidOver60DaysToDelete", $"Lệnh xuất kho '{existing.IF_InvOutNo}' đã tạo quá 60 ngày, không thể xóa.");
        var dtls = await db.InvFInvOutDtls.Where(d => d.IF_InvOutNo == existing.IF_InvOutNo).ToListAsync();
        if (dtls.Count > 0) db.InvFInvOutDtls.RemoveRange(dtls);
        db.InvFInvOuts.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (5/12): InvF_InventoryOutFG/Approve ──
    public async Task<BizResult<InvFInventoryOutFG>> CreateInventoryOutFGAsync(InvFInventoryOutFG input, IEnumerable<InvFInventoryOutFGDtl>? dtls = null, string actor = "api")
    {
        var no = string.IsNullOrWhiteSpace(input.IF_InvOutFGNo) ? $"PXKTP-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : input.IF_InvOutFGNo.Trim();
        if (await db.InvFInventoryOutFGs.AnyAsync(x => x.IF_InvOutFGNo == no))
            return BizResult<InvFInventoryOutFG>.Bad("ErridInBrand.InvF_InventoryOutFG_CheckDB_InvInFGNoExist", $"Số phiếu xuất TP '{no}' đã tồn tại.");

        var now = UtcNow();
        input.IF_InvOutFGNo = no;
        input.IF_InvOutFGStatus = "PENDING";
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LUDTimeUTC = now;
        input.LUBy = actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.InvFInventoryOutFGs.Add(input);
        await db.SaveChangesAsync();

        if (dtls != null)
        {
            foreach (var d in dtls)
            {
                if (string.IsNullOrWhiteSpace(d.PartCode) || d.Qty <= 0) continue;
                d.IF_InvOutFGNo = no;
                d.IF_InvOutFGStatusDtl ??= "PENDING";
                d.LogLUDTimeUTC = now;
                d.LogLUBy = actor;
                db.InvFInventoryOutFGDtls.Add(d);
            }
            await db.SaveChangesAsync();
        }
        return BizResult<InvFInventoryOutFG>.Success(input);
    }

    public async Task<BizResult<InvFInventoryOutFG>> UpdateInventoryOutFGAsync(int id, InvFInventoryOutFGPatch patch, string actor = "api")
    {
        var existing = await db.InvFInventoryOutFGs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryOutFG>.Missing("ErridInBrand.InvF_InventoryOutFG_CheckDB_InvInFGNoNotFound", "Không tìm thấy phiếu xuất kho thành phẩm.");
        if (!string.Equals(existing.IF_InvOutFGStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutFG>.Bad("ErridInBrand.InvF_InventoryOutFG_CheckDB_StatusNotMatched", "Chỉ được sửa phiếu xuất TP đang ở trạng thái PENDING.");

        if (patch.MST != null) existing.MST = patch.MST.Trim();
        if (patch.FormOutType != null) existing.FormOutType = patch.FormOutType.Trim();
        if (patch.InvOutType != null) existing.InvOutType = patch.InvOutType.Trim();
        if (patch.InvCode != null) existing.InvCode = patch.InvCode.Trim();
        if (patch.PMType != null) existing.PMType = patch.PMType.Trim();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        if (patch.InvFOutType != null) existing.InvFOutType = patch.InvFOutType.Trim();
        if (patch.PlateNo != null) existing.PlateNo = patch.PlateNo.Trim();
        if (patch.MoocNo != null) existing.MoocNo = patch.MoocNo.Trim();
        if (patch.DriverName != null) existing.DriverName = patch.DriverName.Trim();
        if (patch.DriverPhoneNo != null) existing.DriverPhoneNo = patch.DriverPhoneNo.Trim();
        if (patch.AgentCode != null) existing.AgentCode = patch.AgentCode.Trim();
        if (patch.CustomerName != null) existing.CustomerName = patch.CustomerName.Trim();

        var now = UtcNow();
        existing.LUDTimeUTC = now;
        existing.LUBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOutFG>.Success(existing);
    }

    public async Task<BizResult<InvFInventoryOutFG>> ApproveInventoryOutFGAsync(int id, IEnumerable<int>? approvedDtlIds, string? remark, string actor = "api")
    {
        var existing = await db.InvFInventoryOutFGs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryOutFG>.Missing("ErridInBrand.InvF_InventoryOutFG_CheckDB_InvInFGNoNotFound", "Không tìm thấy phiếu xuất kho thành phẩm.");
        if (!string.Equals(existing.IF_InvOutFGStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutFG>.Bad("ErridInBrand.InvF_InventoryOutFG_CheckDB_StatusNotMatched", $"Phiếu '{existing.IF_InvOutFGNo}' đang ở trạng thái {existing.IF_InvOutFGStatus}, không thể duyệt.");

        var dtls = await db.InvFInventoryOutFGDtls.Where(d => d.IF_InvOutFGNo == existing.IF_InvOutFGNo).ToListAsync();
        var selected = approvedDtlIds?.ToHashSet() ?? [];
        var now = UtcNow();
        foreach (var d in dtls)
        {
            if (selected.Count == 0 || selected.Contains(d.Id))
            {
                d.IF_InvOutFGStatusDtl = "APPROVE";
                d.LogLUDTimeUTC = now;
                d.LogLUBy = actor;
            }
        }

        existing.IF_InvOutFGStatus = "APPROVE";
        existing.ApprDTimeUTC = now;
        existing.ApprBy = actor;
        if (!string.IsNullOrWhiteSpace(remark)) existing.Remark = remark.Trim();
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOutFG>.Success(existing);
    }

    public async Task<BizResult<bool>> DeleteInventoryOutFGAsync(int id)
    {
        var existing = await db.InvFInventoryOutFGs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOutFG_CheckDB_InvInFGNoNotFound", "Không tìm thấy phiếu xuất kho thành phẩm.");
        if (string.Equals(existing.IF_InvOutFGStatus, "APPROVE", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryOutFG_CheckDB_StatusNotMatched", "Không thể xóa phiếu xuất TP đã duyệt.");
        var dtls = await db.InvFInventoryOutFGDtls.Where(d => d.IF_InvOutFGNo == existing.IF_InvOutFGNo).ToListAsync();
        if (dtls.Count > 0) db.InvFInventoryOutFGDtls.RemoveRange(dtls);
        db.InvFInventoryOutFGs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (6/12): InvF_InventoryInFG/ImportExcel ──
    public async Task<BizResult<InvFInventoryInFG>> CreateInventoryInFGAsync(InvFInventoryInFG input, IEnumerable<InvFInventoryInFGDtl>? dtls = null, string actor = "api")
    {
        var no = string.IsNullOrWhiteSpace(input.IF_InvInFGNo) ? $"PNKTP-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : input.IF_InvInFGNo.Trim();
        if (await db.InvFInventoryInFGs.AnyAsync(x => x.IF_InvInFGNo == no))
            return BizResult<InvFInventoryInFG>.Bad("ErridInBrand.InvF_InventoryInFG_CheckDB_InvInFGNoExist", $"Mã phiếu nhập TP '{no}' đã tồn tại.");

        var now = UtcNow();
        input.IF_InvInFGNo = no;
        input.IF_InvInFGStatus ??= "PENDING";
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LUDTimeUTC = now;
        input.LUBy = actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.InvFInventoryInFGs.Add(input);
        await db.SaveChangesAsync();

        if (dtls != null)
        {
            foreach (var d in dtls)
            {
                if (string.IsNullOrWhiteSpace(d.PartCode) || d.Qty <= 0) continue;
                d.IF_InvInFGNo = no;
                d.IF_InvInFGStatusDtl ??= "PENDING";
                d.LogLUDTimeUTC = now;
                d.LogLUBy = actor;
                db.InvFInventoryInFGDtls.Add(d);
            }
            await db.SaveChangesAsync();
        }
        return BizResult<InvFInventoryInFG>.Success(input);
    }

    public async Task<BizResult<InvFInventoryInFG>> UpdateInventoryInFGAsync(int id, InvFInventoryInFGPatch patch, string actor = "api")
    {
        var existing = await db.InvFInventoryInFGs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvFInventoryInFG>.Missing("ErridInBrand.InvF_InventoryInFG_CheckDB_InvInFGNoNotFound", "Không tìm thấy phiếu nhập kho thành phẩm.");

        if (patch.FormInType != null) existing.FormInType = patch.FormInType.Trim();
        if (patch.InvInType != null) existing.InvInType = patch.InvInType.Trim();
        if (patch.DLCode != null) existing.DLCode = patch.DLCode.Trim();
        if (patch.MST != null) existing.MST = patch.MST.Trim();
        if (patch.InvCode != null) existing.InvCode = patch.InvCode.Trim();
        if (patch.PMType != null) existing.PMType = patch.PMType.Trim();
        if (patch.IF_InvInFGStatus != null) existing.IF_InvInFGStatus = patch.IF_InvInFGStatus.Trim().ToUpperInvariant();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();

        var now = UtcNow();
        existing.LUDTimeUTC = now;
        existing.LUBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInFG>.Success(existing);
    }

    public async Task<BizResult<List<InvFInventoryInFGDtl>>> ImportInventoryInFGDtlsAsync(string ifInvInFgNo, IEnumerable<InvFInventoryInFGDtl> rows, string actor = "api")
    {
        var no = (ifInvInFgNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(no))
            return BizResult<List<InvFInventoryInFGDtl>>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvalidIF_InvInFGNo", "Mã phiếu nhập TP không được để trống.");

        var list = rows?.ToList() ?? [];
        if (list.Count == 0)
            return BizResult<List<InvFInventoryInFGDtl>>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvFInventoryInFGDtlTblNotFound", "Danh sách dòng import Excel trống.");

        // Validate mọi dòng TRƯỚC khi tạo/lưu master để không để lại master mồ côi khi lỗi
        foreach (var r in list)
        {
            var partCode = (r.PartCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(partCode))
                return BizResult<List<InvFInventoryInFGDtl>>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvFInventoryInFGDtlTblInvalid", "Mã sản phẩm (PartCode) không được để trống.");
            if (r.Qty <= 0)
                return BizResult<List<InvFInventoryInFGDtl>>.Bad("ErridInBrand.InvF_InventoryInFG_Save_InvFInventoryInFGDtlTblInvalid", $"Số lượng sản phẩm '{partCode}' phải > 0.");
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var master = await db.InvFInventoryInFGs.FirstOrDefaultAsync(x => x.IF_InvInFGNo == no);
            var now = UtcNow();
            if (master == null)
            {
                master = new InvFInventoryInFG
                {
                    IF_InvInFGNo = no, FormInType = "MAVACH", InvInType = "NHAP_TP", InvCode = "KHO.TONG",
                    IF_InvInFGStatus = "PENDING", CreateDTimeUTC = now, CreateBy = actor, LogLUDTimeUTC = now, LogLUBy = actor
                };
                db.InvFInventoryInFGs.Add(master);
                await db.SaveChangesAsync();
            }

            var added = new List<InvFInventoryInFGDtl>();
            foreach (var r in list)
            {
                var partCode = r.PartCode!.Trim();
                var dtl = new InvFInventoryInFGDtl
                {
                    IF_InvInFGNo = no,
                    PartCode = partCode,
                    PartName = string.IsNullOrWhiteSpace(r.PartName) ? partCode : r.PartName.Trim(),
                    Qty = r.Qty,
                    ProductionDate = string.IsNullOrWhiteSpace(r.ProductionDate) ? now[..10] : r.ProductionDate.Trim(),
                    IF_InvInFGStatusDtl = "PENDING",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InvFInventoryInFGDtls.Add(dtl);
                added.Add(dtl);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<List<InvFInventoryInFGDtl>>.Success(added);
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<BizResult<bool>> DeleteInventoryInFGAsync(int id)
    {
        var existing = await db.InvFInventoryInFGs.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryInFG_CheckDB_InvInFGNoNotFound", "Không tìm thấy phiếu nhập kho thành phẩm.");
        var dtls = await db.InvFInventoryInFGDtls.Where(d => d.IF_InvInFGNo == existing.IF_InvInFGNo).ToListAsync();
        if (dtls.Count > 0) db.InvFInventoryInFGDtls.RemoveRange(dtls);
        db.InvFInventoryInFGs.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (8/12): InvF_InventoryInInstSerial ──
    public async Task<BizResult<InvFInventoryInInstSerial>> CreateInventoryInSerialAsync(InvFInventoryInInstSerial input, string actor = "api")
    {
        var invNo = (input.IF_InvInNo ?? "").Trim();
        var prod = (input.ProductCode ?? "").Trim();
        var serial = (input.SerialNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<InvFInventoryInInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InventoryInInstSerialNotFound", "Mã phiếu nhập kho không được để trống.");
        if (string.IsNullOrWhiteSpace(prod))
            return BizResult<InvFInventoryInInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InventoryInInstSerialNotFound", "Mã hàng hóa không được để trống.");
        if (string.IsNullOrWhiteSpace(serial))
            return BizResult<InvFInventoryInInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InventoryInInstSerialNotFound", "Mã tem / Serial không được để trống.");

        if (await db.InvFInventoryInInstSerials.AnyAsync(x => x.IF_InvInNo == invNo && x.SerialNo == serial))
            return BizResult<InvFInventoryInInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstSerialTbl_SerialNoExistDtl", $"Serial '{serial}' đã tồn tại trong phiếu '{invNo}'.");
        if (await db.InvFInventoryInInstSerials.AnyAsync(x => x.SerialNo == serial && x.IF_InvInNo != invNo))
            return BizResult<InvFInventoryInInstSerial>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInInstSerialTbl_SerialExistInInv", $"Serial '{serial}' đã tồn tại trong kho ở phiếu nhập khác.");

        var now = UtcNow();
        var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.ProductCode == prod || x.Code == prod || x.ProductCodeUser == prod);
        input.IF_InvInNo = invNo;
        input.ProductCode = prod;
        input.SerialNo = serial;
        input.NetworkID ??= "NET001";
        input.IF_InvInISStatus ??= "PENDING";
        input.LogLUDTime = now;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        if (p != null)
        {
            input.mp_ProductCode ??= p.ProductCode;
            input.mp_ProductName ??= p.ProductName ?? p.Name;
            input.mp_ProductCodeUser ??= p.ProductCodeUser ?? p.Code;
            input.mp_ProductCodeBase ??= p.ProductCodeBase;
            input.mp_FlagLot ??= p.FlagLot;
            input.mp_FlagSerial ??= p.FlagSerial;
            if (input.mp_ValConvert <= 0) input.mp_ValConvert = p.ValConvert > 0 ? p.ValConvert : 1m;
        }
        db.InvFInventoryInInstSerials.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInInstSerial>.Success(input);
    }

    public async Task<BizResult<bool>> DeleteInventoryInSerialAsync(int id)
    {
        var existing = await db.InvFInventoryInInstSerials.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryIn_SaveX_InventoryInInstSerialNotFound", "Không tìm thấy dòng Serial nhập kho.");
        db.InvFInventoryInInstSerials.Remove(existing);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── Wave 6 (9/12 & 10/12): CheckAreaByProductID ──
    public async Task<BizResult<SearchGPSSearch>> CreateGpsSearchAsync(SearchGPSSearch input, string actor = "api")
    {
        var pid = (input.ProductID ?? "").Trim();
        if (string.IsNullOrWhiteSpace(pid))
            return BizResult<SearchGPSSearch>.Bad("ErridInBrand.Inv_InvVerifiedID_CheckAreaByProductID", "Bạn chưa nhập mã sản phẩm / mã tem.");

        var now = UtcNow();
        input.AutoID ??= $"GPS-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        input.NetworkID ??= "NET001";
        input.ProductID = pid;
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.SearchGPSSearches.Add(input);
        await db.SaveChangesAsync();
        return BizResult<SearchGPSSearch>.Success(input);
    }

    public async Task<CheckAreaByProductIdResult> CheckAreaByProductIDAsync(string? productId)
    {
        var pid = (productId ?? "").Trim();
        if (string.IsNullOrWhiteSpace(pid))
            return new CheckAreaByProductIdResult("", null, [], false, null);

        var verified = await db.InventoryVerifiedIDs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IDNo == pid || x.ProductCode == pid || x.StampCode == pid);

        var gps = await db.SearchGPSSearches.AsNoTracking()
            .Where(x => x.ProductID == pid)
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        var mismatch = false;
        string? detail = null;
        if (verified != null && !string.IsNullOrWhiteSpace(verified.mma_AreaName))
        {
            var allocated = verified.mma_AreaName.Trim();
            var foreign = gps.FirstOrDefault(g => !string.IsNullOrWhiteSpace(g.IPLocation)
                && !g.IPLocation.Contains(allocated, StringComparison.OrdinalIgnoreCase));
            if (foreign != null)
            {
                mismatch = true;
                detail = $"Phân bổ vùng '{allocated}', nhưng phát hiện lượt quét tại '{foreign.IPLocation}' ({foreign.PhoneNumber}).";
            }
        }
        return new CheckAreaByProductIdResult(pid, verified, gps, mismatch, detail);
    }

    // ── Wave 6 (11/12): Ord_OrderTemp ──
    public async Task<BizResult<OrdOrderTemp>> CreateOrderTempAsync(OrdOrderTemp input, string actor = "api")
    {
        var sysNo = string.IsNullOrWhiteSpace(input.OrderSRNoSys) ? $"ORD-SYS-{DateTime.UtcNow:yyyyMMddHHmmssfff}" : input.OrderSRNoSys.Trim();
        var ordNo = string.IsNullOrWhiteSpace(input.OrderNo) ? $"DH-TEM-{DateTime.UtcNow:yyMMddHHmmss}" : input.OrderNo.Trim();
        if (await db.OrdOrderTemps.AnyAsync(x => x.OrderSRNoSys == sysNo))
            return BizResult<OrdOrderTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_PrintTempCode_Used_ForOrderSR", $"Số đơn hàng hệ thống '{sysNo}' đã tồn tại.");
        if (input.TotalValOrderApprAfterDiffer < 0 || input.TotalValOrderDc < 0 || input.TotalValPmt < 0)
            return BizResult<OrdOrderTemp>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Giá trị đơn hàng / giảm giá / thanh toán không được âm.");

        if (!string.IsNullOrWhiteSpace(input.CustomerCodeSys))
        {
            var csys = input.CustomerCodeSys.Trim();
            var cus = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerCodeSys == csys);
            if (cus != null)
            {
                input.CustomerCodeSys = cus.CustomerCodeSys;
                input.CustomerCode ??= cus.CustomerCode;
                input.CustomerName ??= cus.CustomerName;
                input.ct_MST ??= cus.MST;
            }
        }

        var now = UtcNow();
        input.OrderSRNoSys = sysNo;
        input.OrderNo = ordNo;
        input.NetworkID ??= "NET001";
        input.OrgID ??= "ORG001";
        input.OrderType ??= "ORDERTEMP";
        input.TotalValOrderAppr = input.TotalValOrderAppr > 0 ? input.TotalValOrderAppr : input.TotalValOrderApprAfterDiffer;
        input.TotalValReceivables = Math.Max(0, input.TotalValOrderApprAfterDiffer - input.TotalValOrderDc);
        input.TotalValRemain = Math.Max(0, input.TotalValReceivables - input.TotalValPmt);
        input.OrderStatus ??= "PENDING";
        input.PaymentStatus ??= input.TotalValRemain <= 0 && input.TotalValReceivables > 0 ? "PAID" : (input.TotalValPmt > 0 ? "PARTIAL" : "PENDING");
        input.CreateDTimeUTC ??= now;
        input.CreateBy ??= actor;
        input.LogLUDTimeUTC = now;
        input.LogLUBy = actor;
        db.OrdOrderTemps.Add(input);
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTemp>.Success(input);
    }

    public async Task<BizResult<OrdOrderTemp>> UpdateOrderTempAsync(int id, OrdOrderTempPatch patch, string actor = "api")
    {
        var existing = await db.OrdOrderTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<OrdOrderTemp>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng tạm.");

        if (patch.TotalValOrderApprAfterDiffer.HasValue && patch.TotalValOrderApprAfterDiffer.Value < 0)
            return BizResult<OrdOrderTemp>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Tổng tiền đơn hàng không được âm.");
        if (patch.TotalValPmt.HasValue && patch.TotalValPmt.Value < 0)
            return BizResult<OrdOrderTemp>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Số tiền thanh toán không được âm.");

        if (patch.OrderNo != null) existing.OrderNo = patch.OrderNo.Trim();
        if (patch.OrderType != null) existing.OrderType = patch.OrderType.Trim();
        if (patch.UserCodeSM != null) existing.UserCodeSM = patch.UserCodeSM.Trim();
        if (patch.CustomerCodeSys != null) existing.CustomerCodeSys = patch.CustomerCodeSys.Trim();
        if (patch.CustomerCode != null) existing.CustomerCode = patch.CustomerCode.Trim();
        if (patch.CustomerName != null) existing.CustomerName = patch.CustomerName.Trim();
        if (patch.CustomerContactName != null) existing.CustomerContactName = patch.CustomerContactName.Trim();
        if (patch.CustomerContactPhone != null) existing.CustomerContactPhone = patch.CustomerContactPhone.Trim();
        if (patch.CustomerAreaCode != null) existing.CustomerAreaCode = patch.CustomerAreaCode.Trim();
        if (patch.CustomerAreaName != null) existing.CustomerAreaName = patch.CustomerAreaName.Trim();
        if (patch.PrdPriceCode != null) existing.PrdPriceCode = patch.PrdPriceCode.Trim();
        if (patch.CmsPolicyCodeSys != null) existing.CmsPolicyCodeSys = patch.CmsPolicyCodeSys.Trim();
        if (patch.RemarkDL != null) existing.RemarkDL = patch.RemarkDL.Trim();
        if (patch.RemarkOrg != null) existing.RemarkOrg = patch.RemarkOrg.Trim();
        if (patch.FlagInvoice != null) existing.FlagInvoice = patch.FlagInvoice is "1" ? "1" : "0";
        if (patch.FlagContract != null) existing.FlagContract = patch.FlagContract is "1" ? "1" : "0";
        if (patch.FlagLQ != null) existing.FlagLQ = patch.FlagLQ is "1" ? "1" : "0";
        if (patch.TotalValOrderAppr.HasValue) existing.TotalValOrderAppr = patch.TotalValOrderAppr.Value;
        if (patch.TotalValOrderApprAfterDiffer.HasValue) existing.TotalValOrderApprAfterDiffer = patch.TotalValOrderApprAfterDiffer.Value;
        if (patch.TotalValOrderDc.HasValue) existing.TotalValOrderDc = patch.TotalValOrderDc.Value;
        if (patch.TotalValDifferReturn.HasValue) existing.TotalValDifferReturn = patch.TotalValDifferReturn.Value;
        if (patch.TotalValPmt.HasValue) existing.TotalValPmt = patch.TotalValPmt.Value;
        if (patch.ValLQReceive.HasValue) existing.ValLQReceive = patch.ValLQReceive.Value;
        if (patch.ValPartnerReceive.HasValue) existing.ValPartnerReceive = patch.ValPartnerReceive.Value;
        if (patch.InvoiceNo != null) existing.InvoiceNo = patch.InvoiceNo.Trim();
        if (patch.ContractNo != null) existing.ContractNo = patch.ContractNo.Trim();
        if (patch.PaymentMethodCode != null) existing.PaymentMethodCode = patch.PaymentMethodCode.Trim();
        if (patch.EstimatedDeliverDate != null) existing.EstimatedDeliverDate = patch.EstimatedDeliverDate.Trim();
        if (patch.CurrencyCode != null) existing.CurrencyCode = patch.CurrencyCode.Trim();
        if (patch.ExchangeRate.HasValue && patch.ExchangeRate.Value > 0) existing.ExchangeRate = patch.ExchangeRate.Value;
        if (patch.OrderStatus != null) existing.OrderStatus = patch.OrderStatus.Trim().ToUpperInvariant();
        if (patch.DeliverStatus != null) existing.DeliverStatus = patch.DeliverStatus.Trim().ToUpperInvariant();
        if (patch.InvoiceStatus != null) existing.InvoiceStatus = patch.InvoiceStatus.Trim().ToUpperInvariant();
        if (patch.PaymentStatus != null) existing.PaymentStatus = patch.PaymentStatus.Trim().ToUpperInvariant();
        if (patch.GenerateStatus != null) existing.GenerateStatus = patch.GenerateStatus.Trim().ToUpperInvariant();
        if (patch.Remark != null) existing.Remark = patch.Remark.Trim();
        if (patch.ct_MST != null) existing.ct_MST = patch.ct_MST.Trim();

        existing.TotalValReceivables = Math.Max(0, existing.TotalValOrderApprAfterDiffer - existing.TotalValOrderDc);
        existing.TotalValRemain = Math.Max(0, existing.TotalValReceivables - existing.TotalValPmt);

        var now = UtcNow();
        existing.LUDTimeUTC = now;
        existing.LUBy = actor;
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTemp>.Success(existing);
    }

    public async Task<BizResult<OrdOrderTemp>> ApproveOrderTempAsync(int id, string? remark, string actor = "api")
    {
        var existing = await db.OrdOrderTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<OrdOrderTemp>.Missing("ErridInBrand.Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy đơn hàng tạm.");
        if (!string.Equals(existing.OrderStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<OrdOrderTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Đơn hàng '{existing.OrderNo}' đang ở trạng thái {existing.OrderStatus}.");

        var now = UtcNow();
        existing.OrderStatus = "APPROVE";
        existing.ApprDTimeUTC = now;
        existing.ApprBy = actor;
        if (!string.IsNullOrWhiteSpace(remark)) existing.Remark = remark.Trim();
        existing.LogLUDTimeUTC = now;
        existing.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OrdOrderTemp>.Success(existing);
    }

    public async Task<BizResult<int>> BatchDeleteOrderTempAsync(IEnumerable<int> ids)
    {
        var idList = ids?.Distinct().ToList() ?? [];
        if (idList.Count == 0)
            return BizResult<int>.Bad("ErridInBrand.Mst_PaymentType_Create_InvalidValue", "Vui lòng chọn ít nhất một đơn hàng để xóa.");

        var rows = await db.OrdOrderTemps.Where(x => idList.Contains(x.Id)).ToListAsync();
        if (rows.Any(r => string.Equals(r.OrderStatus, "APPROVE", StringComparison.OrdinalIgnoreCase)))
            return BizResult<int>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", "Không thể xóa đơn hàng đã được duyệt.");

        db.OrdOrderTemps.RemoveRange(rows);
        await db.SaveChangesAsync();
        return BizResult<int>.Success(rows.Count);
    }
}
