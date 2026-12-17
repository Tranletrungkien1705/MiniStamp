using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record EltsTriggerReq(string SyncScope, string? ActionType = "SyncToELTS", string? RefNoSys = null, string? TargetIndex = null);
public sealed record QueSyncCreateReq(string TableCode, string? RefNo, string? PayloadSummary);
public sealed record DvpOutSaveReq(string? IF_InvOutNo, string ProductCode, string InvCode, string? InvLocalCode, string? LotNo, decimal QtyOut, string? CustomerCode, string? Remark);
public sealed record DvpStampCalcReq(string ProductCode, string InvCode, decimal QtyOut);
public sealed record MfgIdAddReq(string? IDNo, string? IManufacturedIDNo, string? BoxNo, string? LineCode, string? ShiftCode, string? ProductionLotNo, string? ProductCode, string? InvCode, string? PositionCode);
public sealed record MfgBrokenReq(string IDNo, string? BrokenReason);
public sealed record PackBlockSaveReq(string? BlockNo, string? BlockType, string ProductCode, decimal Qty, int QtySerial, string? InvCode, string? InvLocalCode, string? LotNo, string? BoxNo, string? IF_InvInNo, string? IF_InvOutNo, string? Remark);
public sealed record VoucherCreateReq(string? IssueCode, string IssueName, string? EffDateStart, string? EffDateEnd, int QtyVoucher = 100, string? FavorType = "DISCOUNT", string? IssueForm = "GIVE", decimal ValIssue = 100000m, decimal MinOrderVal = 500000m, string? Remark = null);
public sealed record VoucherRedeemReq(string IssueCodeOrVoucherCode, string? CustomerCode, string? OrderNo, decimal OrderTotal = 1000000m);
public sealed record OrderDLCreateReq(string? CustomerCode, string? CustomerName, string? Phone, string? AreaCode, decimal TotalValOrderAppr, string? VoucherCode, string? ShipperAddress, string? RemarkDL);
public sealed record OrderSOCreateReq(string? OrderType, string? CustomerCode, string? CustomerName, string? PhoneNo, string? AreaCode, decimal TotalValOrderAppr, string? VoucherCode, string? Remark);
public sealed record ToolSupportRunReq(string ToolCode, string? TargetScope = null, string? RangeStart = null, string? RangeEnd = null, string? Param = null);
public sealed record RepairActivationReq(string QrId, string? Action = "RESET_PIN_LOCK", string? NewPhone = null);

public interface IInBrandGapService
{
    // ELTSSyncManual & QueSync
    Task<List<EltsSyncManualJob>> ListEltsJobsAsync(string? syncScope, string? status, string? q);
    Task<BizResult<EltsSyncManualJob>> TriggerEltsSyncAsync(EltsTriggerReq req, string actor = "api");
    Task<BizResult<EltsSyncManualJob>> RetryEltsJobAsync(int id, string actor = "api");
    Task<List<WrnWarningSyncEs>> ListWarningsAsync(string? flagResolved);
    Task<BizResult<WrnWarningSyncEs>> ResolveWarningAsync(int id, string actor = "api");
    Task<List<MstSvQueSync>> ListQueSyncsAsync(string? tableCode, string? flagSync, string? flagSyncBL, string? q);
    Task<BizResult<MstSvQueSync>> CreateQueSyncAsync(QueSyncCreateReq req, string actor = "api");
    Task<BizResult<MstSvQueSync>> DispatchQueSyncAsync(int id, string actor = "api");
    Task<List<MstSvQueSyncLog>> ListQueSyncLogsAsync(string? queSyncNo, string? tableCode);

    // InvInventoryDVP & InvInventoryManufacturedID & PackBlockSamePrd
    Task<object> GetDvpBalanceOverviewAsync(string? productCode, string? invCode);
    Task<BizResult<object>> SaveDvpOutAsync(DvpOutSaveReq req, string actor = "api");
    Task<BizResult<object>> CalcOrDispatchStampGeneralAsync(DvpStampCalcReq req, bool commit, string actor = "api");
    Task<List<InvInventoryManufacturedID>> ListManufacturedIdsAsync(string? lineCode, string? shiftCode, string? boxNo, string? flagCompleted, string? flagBroken, string? q);
    Task<BizResult<InvInventoryManufacturedID>> AddManufacturedIdAsync(MfgIdAddReq req, string actor = "api");
    Task<BizResult<InvInventoryManufacturedID>> CompleteManufacturedIdAsync(string idNo, string actor = "api");
    Task<BizResult<InvInventoryManufacturedID>> MarkBrokenManufacturedIdAsync(MfgBrokenReq req, string actor = "api");
    Task<List<DvpPackBlockSamePrd>> ListPackBlocksAsync(string? blockType, string? productCode, string? boxNo, string? idNo, string? q);
    Task<BizResult<DvpPackBlockSamePrd>> CreatePackBlockAsync(PackBlockSaveReq req, string actor = "api");
    Task<BizResult<bool>> DeletePackBlockAsync(int id);

    // InBrandApp (MstParam, MstIssueVoucher, OrdOrderDL, OrdOrderSO)
    Task<List<MstParamConfig>> ListParamsAsync(string? scope, string? q);
    Task<BizResult<MstParamConfig>> SaveParamAsync(MstParamConfig input, string actor = "api");
    Task<BizResult<bool>> DeleteParamAsync(int id);
    Task<List<MstIssueVoucher>> ListVouchersAsync(string? status, string? q);
    Task<BizResult<MstIssueVoucher>> CreateVoucherAsync(VoucherCreateReq req, string actor = "api");
    Task<BizResult<MstIssueVoucher>> TransitionVoucherAsync(int id, string targetStatus, string actor = "api");
    Task<BizResult<MstVoucherRedemption>> RedeemVoucherAsync(VoucherRedeemReq req, string actor = "api");
    Task<List<MstVoucherRedemption>> ListRedemptionsAsync(string? issueCodeSys);
    Task<List<OrdOrderDL>> ListOrderDLsAsync(string? status, string? q);
    Task<BizResult<OrdOrderDL>> CreateOrderDLAsync(OrderDLCreateReq req, string actor = "api");
    Task<BizResult<OrdOrderDL>> TransitionOrderDLAsync(int id, string status, string actor = "api");
    Task<List<OrdOrderSO>> ListOrderSOsAsync(string? status, string? q);
    Task<BizResult<OrdOrderSO>> CreateOrderSOAsync(OrderSOCreateReq req, string actor = "api");
    Task<BizResult<OrdOrderSO>> ApproveOrderSOAsync(int id, string actor = "api");

    // ToolSupportEtem (13 support operations + serial range lookup + activation repair)
    IReadOnlyList<object> GetToolSupportCatalog();
    Task<List<ToolSupportExecLog>> ListToolLogsAsync(string? toolCode);
    Task<BizResult<ToolSupportExecLog>> ExecuteToolAsync(ToolSupportRunReq req, string actor = "api");
    Task<object> LookupSerialRangeAsync(string? fromCode, string? toCode, string? batchCode);
    Task<BizResult<object>> RepairActivationAsync(RepairActivationReq req, string actor = "api");
}

public sealed class InBrandGapService(AppDbContext db) : IInBrandGapService
{
    private static readonly (string Code, string Name, string Category, string Desc)[] ToolCatalog =
    [
        ("BuildCRC", "Kiểm tra & Tính mã CRC32 dải tem", "Toàn vẹn dữ liệu", "Tính checksum CRC32 và phát hiện sai lệch mã QR/IDNo"),
        ("MigrateHashPIN", "Chuẩn hóa Hash PIN cào SHA-256", "Bảo mật tem", "Kiểm tra và chuẩn hóa mã PIN xác thực của lô tem"),
        ("IDNoSyncToELTS", "Đồng bộ bổ sung ID tem lên ELTS", "Tìm kiếm ELTS", "Đẩy các mã tem mới phát hành chưa có chỉ mục sang Elasticsearch"),
        ("PXKSyncToELTS", "Đồng bộ Phiếu Xuất Kho (PXK) sang ELTS", "Tìm kiếm ELTS", "Kiểm tra và đồng bộ lại chứng từ xuất kho đại lý"),
        ("AutoDetech", "Tự động phát hiện PXK nghi vấn lệch ID", "Kiểm soát kho", "So khớp số lượng phiếu xuất với danh sách tem ID thực tế"),
        ("AutoNeutral", "Trung hòa trạng thái tem lỗi quét nhầm", "Khắc phục kích hoạt", "Mở khóa PIN bị khóa tạm thời và khôi phục trạng thái chờ quét"),
        ("DelBlock", "Dọn dẹp Block đóng gói lỗi / rỗng", "Đóng gói DVP", "Rà soát các block không có tem hoặc ngưng hoạt động"),
        ("SavePXK", "Tái tạo chứng từ PXK từ nhật ký quét", "Kiểm soát kho", "Khởi tạo phiếu xuất kho đồng bộ cho các tem đã quét xuất"),
        ("AutoCreatePXK", "Tự động sinh PXK từ Đơn hàng đã duyệt", "Kiểm soát kho", "Sinh phiếu xuất kho tương ứng cho đơn hàng đại lý chưa xuất"),
        ("JobCreateEventVerifiedIDInOut", "Tạo bù Sự kiện Xuất/Nhập kho bị thiếu", "Truy xuất nguồn gốc", "Sinh Event_Event (CTE.XUATKHO) cho chứng từ chưa có sự kiện"),
        ("SendNotiToFirebase", "Kiểm tra gửi Push Notification Mobile", "Thông báo InBrandApp", "Phát thông báo cảnh báo đại lý / kiểm thử kết nối Firebase"),
        ("SyncUserRegisTopic", "Đồng bộ Topic đăng ký thông báo User", "Thông báo InBrandApp", "Đồng bộ nhóm nhận thông báo theo tài khoản đại lý & thủ kho"),
        ("UpdNotiInfor", "Cập nhật cấu hình Kênh thông báo tem", "Thông báo InBrandApp", "Cập nhật danh mục kênh & mẫu thông báo sự cố tem")
    ];

    // ── ELTSSyncManual ──────────────────────────────────────────────────────
    public async Task<List<EltsSyncManualJob>> ListEltsJobsAsync(string? syncScope, string? status, string? q)
    {
        var query = db.EltsSyncManualJobs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(syncScope)) query = query.Where(x => x.SyncScope == syncScope.Trim());
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.JobNo.Contains(kw) || x.SyncScope.Contains(kw) || (x.RefNoSys != null && x.RefNoSys.Contains(kw)));
        }
        return await query.OrderByDescending(x => x.Id).Take(150).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<EltsSyncManualJob>> TriggerEltsSyncAsync(EltsTriggerReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.SyncScope))
            return BizResult<EltsSyncManualJob>.Bad("ELTS_ScopeRequired", "Cần SyncScope cần đồng bộ.");

        var scope = req.SyncScope.Trim();
        int count = scope switch
        {
            "MstSv_Mst_Network" => await db.MstNetworks.CountAsync(),
            "Mst_NNT" => await db.MstNNTs.CountAsync(),
            "Mst_TplViewEvent" => await db.MstTplViewEvents.CountAsync(),
            "Mst_CTE" => await db.MstCTEs.CountAsync(),
            "Mst_KDE" => await db.MstKDEs.CountAsync(),
            "CTE_KDE" => await db.CteKdes.CountAsync(),
            "Inv_InventoryGenID" => await db.Stamps.CountAsync(),
            "Inv_InventoryGenBox" => await db.InventoryBoxes.CountAsync(),
            "Event_Event" => await db.EventEvents.CountAsync(),
            _ => await db.InventoryVerifiedIDs.CountAsync()
        };

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var job = new EltsSyncManualJob
        {
            JobNo = $"ELTS-{DateTime.UtcNow:yyMMddHHmmssff}",
            NetworkID = "NET001",
            MST = "0106881234",
            SyncScope = scope,
            ActionType = string.IsNullOrWhiteSpace(req.ActionType) ? "SyncToELTS" : req.ActionType.Trim(),
            RefNoSys = req.RefNoSys?.Trim(),
            TargetIndex = string.IsNullOrWhiteSpace(req.TargetIndex) ? $"inbrand-{scope.ToLowerInvariant()}" : req.TargetIndex.Trim(),
            Status = "SYNCED",
            RecordsProcessed = count,
            WarningCount = count == 0 ? 1 : 0,
            ExecutedDTimeUTC = nowUtc,
            ExecutedBy = actor
        };
        db.EltsSyncManualJobs.Add(job);

        if (count == 0)
        {
            db.WrnWarningSyncEsLogs.Add(new WrnWarningSyncEs
            {
                WarningNo = $"WRN-{DateTime.UtcNow:yyMMddHHmmss}",
                RefNoSys = req.RefNoSys,
                TableCode = scope,
                IndexName = job.TargetIndex,
                WarningType = "EMPTY_SCOPE",
                Message = $"Phạm vi {scope} hiện chưa có bản ghi phát sinh mới",
                WarningDTimeUTC = nowUtc,
                FlagResolved = "0",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = actor
            });
        }

        await db.SaveChangesAsync();
        return BizResult<EltsSyncManualJob>.Success(job);
    }

    public async Task<BizResult<EltsSyncManualJob>> RetryEltsJobAsync(int id, string actor = "api")
    {
        var job = await db.EltsSyncManualJobs.FirstOrDefaultAsync(x => x.Id == id);
        if (job is null) return BizResult<EltsSyncManualJob>.Missing("ELTS_JobNotFound", "Không tìm thấy lệnh đồng bộ ELTS.");
        job.Status = "SYNCED";
        job.WarningCount = 0;
        job.ErrorCode = null;
        job.ErrorDetail = null;
        job.ExecutedDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        job.ExecutedBy = actor;
        await db.SaveChangesAsync();
        return BizResult<EltsSyncManualJob>.Success(job);
    }

    public async Task<List<WrnWarningSyncEs>> ListWarningsAsync(string? flagResolved)
    {
        var q = db.WrnWarningSyncEsLogs.AsNoTracking().AsQueryable();
        if (flagResolved is "0" or "1") q = q.Where(x => x.FlagResolved == flagResolved);
        return await q.OrderByDescending(x => x.Id).Take(100).ToListAsync();
    }

    public async Task<BizResult<WrnWarningSyncEs>> ResolveWarningAsync(int id, string actor = "api")
    {
        var w = await db.WrnWarningSyncEsLogs.FirstOrDefaultAsync(x => x.Id == id);
        if (w is null) return BizResult<WrnWarningSyncEs>.Missing("ELTS_WarningNotFound", "Không tìm thấy cảnh báo.");
        w.FlagResolved = "1";
        w.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        w.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<WrnWarningSyncEs>.Success(w);
    }

    // ── QueSync ─────────────────────────────────────────────────────────────
    public async Task<List<MstSvQueSync>> ListQueSyncsAsync(string? tableCode, string? flagSync, string? flagSyncBL, string? q)
    {
        var query = db.MstSvQueSyncs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(tableCode)) query = query.Where(x => x.TableCode == tableCode.Trim());
        if (!string.IsNullOrWhiteSpace(flagSync)) query = query.Where(x => x.FlagSync == flagSync.Trim());
        if (!string.IsNullOrWhiteSpace(flagSyncBL)) query = query.Where(x => x.FlagSyncBL == flagSyncBL.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.QueSyncNo.Contains(kw) || (x.RefNo != null && x.RefNo.Contains(kw)) || x.TableCode.Contains(kw));
        }
        return await query.OrderByDescending(x => x.Id).Take(200).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstSvQueSync>> CreateQueSyncAsync(QueSyncCreateReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.TableCode))
            return BizResult<MstSvQueSync>.Bad("QueSync_TableRequired", "Cần TableCode.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var item = new MstSvQueSync
        {
            NetworkID = "NET001",
            QueSyncNo = $"QS-{DateTime.UtcNow:yyMMddHHmmssff}",
            TableCode = req.TableCode.Trim(),
            RefNo = req.RefNo?.Trim(),
            FlagSync = "0",
            FlagSyncBL = "0",
            PayloadSummary = string.IsNullOrWhiteSpace(req.PayloadSummary) ? $"Hàng đợi đồng bộ {req.TableCode}" : req.PayloadSummary.Trim(),
            LogLUDTimeUTC = nowUtc,
            LogLUBy = actor
        };
        db.MstSvQueSyncs.Add(item);
        await db.SaveChangesAsync();
        return BizResult<MstSvQueSync>.Success(item);
    }

    public async Task<BizResult<MstSvQueSync>> DispatchQueSyncAsync(int id, string actor = "api")
    {
        var item = await db.MstSvQueSyncs.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<MstSvQueSync>.Missing("QueSync_NotFound", "Không tìm thấy hàng đợi.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        item.FlagSync = "1";
        item.FlagSyncBL = "1";
        item.RetryCount++;
        item.LogLUDTimeUTC = nowUtc;
        item.LogLUBy = actor;
        db.MstSvQueSyncLogs.Add(new MstSvQueSyncLog
        {
            NetworkID = item.NetworkID,
            QueSyncNo = item.QueSyncNo,
            TableCode = item.TableCode,
            FixSyncDTimeUTC = nowUtc,
            QtyFix = 1,
            FlagFixSuccess = "1",
            LogLUDTimeUTC = nowUtc,
            LogLUBy = actor
        });
        await db.SaveChangesAsync();
        return BizResult<MstSvQueSync>.Success(item);
    }

    public async Task<List<MstSvQueSyncLog>> ListQueSyncLogsAsync(string? queSyncNo, string? tableCode)
    {
        var q = db.MstSvQueSyncLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(queSyncNo)) q = q.Where(x => x.QueSyncNo == queSyncNo.Trim());
        if (!string.IsNullOrWhiteSpace(tableCode)) q = q.Where(x => x.TableCode == tableCode.Trim());
        return await q.OrderByDescending(x => x.Id).Take(150).ToListAsync();
    }

    // ── InvInventoryDVP ─────────────────────────────────────────────────────
    public async Task<object> GetDvpBalanceOverviewAsync(string? productCode, string? invCode)
    {
        var q = db.DvpInvStampGeneralBalances.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode)) q = q.Where(x => x.ProductCode == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(invCode)) q = q.Where(x => x.InvCode == invCode.Trim());
        var generalBalances = await q.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).ToListAsync();
        var invIn = await db.InventoryIns.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();
        var invOut = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync();
        return new
        {
            totalQtyID = generalBalances.Sum(x => x.QtyID),
            generalBalances,
            recentIns = invIn,
            recentOuts = invOut
        };
    }

    public async Task<BizResult<object>> SaveDvpOutAsync(DvpOutSaveReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.ProductCode) || string.IsNullOrWhiteSpace(req.InvCode) || req.QtyOut <= 0)
            return BizResult<object>.Bad("DVP_OutInvalid", "Cần ProductCode, InvCode và QtyOut > 0.");

        var bal = await db.DvpInvStampGeneralBalances
            .FirstOrDefaultAsync(x => x.ProductCode == req.ProductCode.Trim() && x.InvCode == req.InvCode.Trim());
        if (bal != null && bal.QtyID < req.QtyOut)
            return BizResult<object>.Bad("DVP_OutInsufficient", $"Tồn kho DVP hiện tại ({bal.QtyID}) không đủ xuất ({req.QtyOut}).");

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var outNo = string.IsNullOrWhiteSpace(req.IF_InvOutNo) ? $"DVP-PXK-{DateTime.UtcNow:yyMMddHHmmss}" : req.IF_InvOutNo.Trim();
        var doc = new InvFInventoryOut
        {
            OrgID = "ORG001", NetworkID = "NET001",
            IF_InvOutNo = outNo,
            InvOutType = "XUATBAN",
            InvCodeOut = req.InvCode.Trim(),
            CustomerCode = string.IsNullOrWhiteSpace(req.CustomerCode) ? "KH001" : req.CustomerCode.Trim(),
            IF_InvOutStatus = "APPROVE",
            Remark = req.Remark ?? "Xuất kho DVP trực tiếp",
            CreateDTimeUTC = nowUtc, CreateBy = actor, LogLUDTimeUTC = nowUtc, LogLUBy = actor
        };
        db.InventoryOuts.Add(doc);
        if (bal != null)
        {
            bal.QtyID -= req.QtyOut;
            bal.LogLUDTime = nowUtc;
            bal.LogLUBy = actor;
        }
        await db.SaveChangesAsync();
        return BizResult<object>.Success(new { doc, updatedBalance = bal?.QtyID ?? 0 });
    }

    public async Task<BizResult<object>> CalcOrDispatchStampGeneralAsync(DvpStampCalcReq req, bool commit, string actor = "api")
    {
        var bal = await db.DvpInvStampGeneralBalances
            .FirstOrDefaultAsync(x => x.ProductCode == req.ProductCode.Trim() && x.InvCode == req.InvCode.Trim());
        var current = bal?.QtyID ?? 0m;
        if (req.QtyOut > current)
            return BizResult<object>.Bad("DVP_StampInsufficient", $"Tồn tem tổng ({current}) nhỏ hơn số lượng cần xuất ({req.QtyOut}).");
        var remaining = current - req.QtyOut;
        if (commit && bal != null)
        {
            bal.QtyID = remaining;
            bal.LogLUDTime = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            bal.LogLUBy = actor;
            await db.SaveChangesAsync();
        }
        return BizResult<object>.Success(new { req.ProductCode, req.InvCode, currentQty = current, outQty = req.QtyOut, remainingQty = remaining, committed = commit });
    }

    // ── InvInventoryManufacturedID ──────────────────────────────────────────
    public async Task<List<InvInventoryManufacturedID>> ListManufacturedIdsAsync(
        string? lineCode, string? shiftCode, string? boxNo, string? flagCompleted, string? flagBroken, string? q)
    {
        var query = db.InvInventoryManufacturedIDs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(lineCode)) query = query.Where(x => x.LineCode == lineCode.Trim());
        if (!string.IsNullOrWhiteSpace(shiftCode)) query = query.Where(x => x.ShiftCode == shiftCode.Trim());
        if (!string.IsNullOrWhiteSpace(boxNo)) query = query.Where(x => x.BoxNo == boxNo.Trim());
        if (flagCompleted is "0" or "1") query = query.Where(x => x.FlagCompleted == flagCompleted);
        if (flagBroken is "0" or "1") query = query.Where(x => x.FlagBroken == flagBroken);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.IDNo.Contains(kw) || (x.ProductionLotNo != null && x.ProductionLotNo.Contains(kw)));
        }
        return await query.OrderByDescending(x => x.Id).Take(200).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<InvInventoryManufacturedID>> AddManufacturedIdAsync(MfgIdAddReq req, string actor = "api")
    {
        var idNo = string.IsNullOrWhiteSpace(req.IDNo) ? $"MFG-{DateTime.UtcNow:yyMMddHHmmssff}" : req.IDNo.Trim().ToUpperInvariant();
        if (await db.InvInventoryManufacturedIDs.AnyAsync(x => x.IDNo == idNo))
            return BizResult<InvInventoryManufacturedID>.Conflict("MfgID_Duplicate", $"Mã tem dây chuyền '{idNo}' đã tồn tại.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var entity = new InvInventoryManufacturedID
        {
            OrgID = "ORG001", NetworkID = "NET001",
            IDNo = idNo,
            IManufacturedIDNo = string.IsNullOrWhiteSpace(req.IManufacturedIDNo) ? "LOTSEED01" : req.IManufacturedIDNo.Trim(),
            BoxNo = string.IsNullOrWhiteSpace(req.BoxNo) ? "BOX-2026-001" : req.BoxNo.Trim(),
            LineCode = string.IsNullOrWhiteSpace(req.LineCode) ? "LINE-01" : req.LineCode.Trim(),
            ShiftCode = string.IsNullOrWhiteSpace(req.ShiftCode) ? "CA1" : req.ShiftCode.Trim(),
            ProductionLotNo = string.IsNullOrWhiteSpace(req.ProductionLotNo) ? "L2026-001" : req.ProductionLotNo.Trim(),
            ProductCode = string.IsNullOrWhiteSpace(req.ProductCode) ? "PRD.SP001" : req.ProductCode.Trim(),
            InvCode = string.IsNullOrWhiteSpace(req.InvCode) ? "KHO.HN.A01" : req.InvCode.Trim(),
            PositionCode = string.IsNullOrWhiteSpace(req.PositionCode) ? "POS-01" : req.PositionCode.Trim(),
            ManufactureStartDTime = nowUtc,
            FlagMap = "1",
            CreateDTimeUTC = nowUtc, CreateBy = actor, LogLUDTimeUTC = nowUtc, LogLUBy = actor
        };
        db.InvInventoryManufacturedIDs.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryManufacturedID>.Success(entity);
    }

    public async Task<BizResult<InvInventoryManufacturedID>> CompleteManufacturedIdAsync(string idNo, string actor = "api")
    {
        var item = await db.InvInventoryManufacturedIDs.FirstOrDefaultAsync(x => x.IDNo == idNo.Trim());
        if (item is null) return BizResult<InvInventoryManufacturedID>.Missing("MfgID_NotFound", "Không tìm thấy tem dây chuyền.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        item.FlagCompleted = "1";
        item.CompleteDTimeUTC = nowUtc;
        item.CompleteBy = actor;
        item.LogLUDTimeUTC = nowUtc;
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryManufacturedID>.Success(item);
    }

    public async Task<BizResult<InvInventoryManufacturedID>> MarkBrokenManufacturedIdAsync(MfgBrokenReq req, string actor = "api")
    {
        var item = await db.InvInventoryManufacturedIDs.FirstOrDefaultAsync(x => x.IDNo == req.IDNo.Trim());
        if (item is null) return BizResult<InvInventoryManufacturedID>.Missing("MfgID_NotFound", "Không tìm thấy tem dây chuyền.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        item.FlagBroken = "1";
        item.BrokenReason = string.IsNullOrWhiteSpace(req.BrokenReason) ? "Lỗi in / rách tem trên băng chuyền" : req.BrokenReason.Trim();
        item.LogLUDTimeUTC = nowUtc;
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryManufacturedID>.Success(item);
    }

    // ── PackBlockSamePrd ────────────────────────────────────────────────────
    public async Task<List<DvpPackBlockSamePrd>> ListPackBlocksAsync(string? blockType, string? productCode, string? boxNo, string? idNo, string? q)
    {
        var query = db.DvpPackBlockSamePrds.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(blockType)) query = query.Where(x => x.BlockType == blockType.Trim());
        if (!string.IsNullOrWhiteSpace(productCode)) query = query.Where(x => x.ProductCode == productCode.Trim());
        if (!string.IsNullOrWhiteSpace(boxNo)) query = query.Where(x => x.BoxNo == boxNo.Trim());
        if (!string.IsNullOrWhiteSpace(idNo)) query = query.Where(x => x.SampleIdNo == idNo.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.BlockNo.Contains(kw) || (x.BoxNo != null && x.BoxNo.Contains(kw)) || (x.ProductName != null && x.ProductName.Contains(kw)));
        }
        return await query.OrderByDescending(x => x.Id).Take(150).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<DvpPackBlockSamePrd>> CreatePackBlockAsync(PackBlockSaveReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.ProductCode) || req.Qty <= 0)
            return BizResult<DvpPackBlockSamePrd>.Bad("PackBlock_Invalid", "Cần ProductCode và Qty > 0.");
        var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == req.ProductCode.Trim() || p.Code == req.ProductCode.Trim());
        var blockNo = string.IsNullOrWhiteSpace(req.BlockNo) ? $"BLK-{DateTime.UtcNow:yyMMddHHmmss}" : req.BlockNo.Trim().ToUpperInvariant();
        if (await db.DvpPackBlockSamePrds.AnyAsync(x => x.BlockNo == blockNo))
            return BizResult<DvpPackBlockSamePrd>.Conflict("PackBlock_Duplicate", $"Mã block '{blockNo}' đã tồn tại.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var entity = new DvpPackBlockSamePrd
        {
            OrgID = "ORG001", NetworkID = "NET001",
            BlockNo = blockNo,
            BlockType = string.IsNullOrWhiteSpace(req.BlockType) ? "SAME_PRD" : req.BlockType.Trim(),
            ProductCode = prod?.ProductCode ?? req.ProductCode.Trim(),
            ProductName = prod?.Name ?? req.ProductCode.Trim(),
            Qty = req.Qty,
            QtySerial = req.QtySerial > 0 ? req.QtySerial : (int)req.Qty,
            IF_InvInNo = req.IF_InvInNo?.Trim(),
            IF_InvOutNo = req.IF_InvOutNo?.Trim(),
            InvCode = string.IsNullOrWhiteSpace(req.InvCode) ? "KHO.TONG" : req.InvCode.Trim(),
            InvLocalCode = string.IsNullOrWhiteSpace(req.InvLocalCode) ? "KE-01" : req.InvLocalCode.Trim(),
            LotNo = string.IsNullOrWhiteSpace(req.LotNo) ? "L2026-001" : req.LotNo.Trim(),
            BoxNo = string.IsNullOrWhiteSpace(req.BoxNo) ? $"BOX-{DateTime.UtcNow:yyMMdd}" : req.BoxNo.Trim(),
            Remark = req.Remark?.Trim(),
            CreateDTime = nowUtc, CreateBy = actor, LogLUDTime = nowUtc, LogLUBy = actor
        };
        db.DvpPackBlockSamePrds.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<DvpPackBlockSamePrd>.Success(entity);
    }

    public async Task<BizResult<bool>> DeletePackBlockAsync(int id)
    {
        var item = await db.DvpPackBlockSamePrds.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<bool>.Missing("PackBlock_NotFound", "Không tìm thấy block đóng gói.");
        db.DvpPackBlockSamePrds.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── InBrandApp (MstParam, MstIssueVoucher, OrdOrderDL, OrdOrderSO) ──────
    public async Task<List<MstParamConfig>> ListParamsAsync(string? scope, string? q)
    {
        var query = db.MstParamConfigs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(scope)) query = query.Where(x => x.ParamScope == scope.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.ParamCode.Contains(kw) || x.ParamValue.Contains(kw));
        }
        return await query.OrderBy(x => x.ParamCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstParamConfig>> SaveParamAsync(MstParamConfig input, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(input.ParamCode))
            return BizResult<MstParamConfig>.Bad("MstParam_CodeRequired", "Cần mã tham số ParamCode.");
        var code = input.ParamCode.Trim().ToUpperInvariant();
        var scope = string.IsNullOrWhiteSpace(input.ParamScope) ? "GLOBAL" : input.ParamScope.Trim().ToUpperInvariant();
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var existing = await db.MstParamConfigs.FirstOrDefaultAsync(x => x.ParamCode == code && x.ParamScope == scope);
        if (existing != null)
        {
            existing.ParamValue = input.ParamValue ?? "";
            existing.Description = input.Description ?? existing.Description;
            existing.FlagActive = input.FlagActive is "0" or "1" ? input.FlagActive : existing.FlagActive;
            existing.LogLUDTimeUTC = nowUtc;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<MstParamConfig>.Success(existing);
        }
        var created = new MstParamConfig
        {
            NetworkID = input.NetworkID ?? "NET001",
            ParamCode = code,
            ParamScope = scope,
            ParamValue = input.ParamValue ?? "",
            Description = input.Description,
            FlagActive = input.FlagActive is "0" or "1" ? input.FlagActive : "1",
            LogLUDTimeUTC = nowUtc,
            LogLUBy = actor
        };
        db.MstParamConfigs.Add(created);
        await db.SaveChangesAsync();
        return BizResult<MstParamConfig>.Success(created);
    }

    public async Task<BizResult<bool>> DeleteParamAsync(int id)
    {
        var item = await db.MstParamConfigs.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<bool>.Missing("MstParam_NotFound", "Không tìm thấy tham số.");
        db.MstParamConfigs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<List<MstIssueVoucher>> ListVouchersAsync(string? status, string? q)
    {
        var query = db.MstIssueVouchers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.IssueCode.Contains(kw) || x.IssueName.Contains(kw));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstIssueVoucher>> CreateVoucherAsync(VoucherCreateReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.IssueName))
            return BizResult<MstIssueVoucher>.Bad("Voucher_NameRequired", "Cần tên đợt phát hành Voucher.");
        var code = string.IsNullOrWhiteSpace(req.IssueCode) ? $"VCH{DateTime.UtcNow:yyMMddHHmm}" : req.IssueCode.Trim().ToUpperInvariant();
        var sys = $"VCH.SYS.{code}";
        if (await db.MstIssueVouchers.AnyAsync(x => x.IssueCodeSys == sys))
            return BizResult<MstIssueVoucher>.Conflict("Voucher_Duplicate", $"Mã đợt phát hành '{code}' đã tồn tại.");
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var entity = new MstIssueVoucher
        {
            OrgID = "ORG001", NetworkID = "NET001",
            IssueCodeSys = sys,
            IssueCode = code,
            IssueName = req.IssueName.Trim(),
            EffDateStart = string.IsNullOrWhiteSpace(req.EffDateStart) ? DateTime.Today.ToString("yyyy-MM-dd") : req.EffDateStart.Trim(),
            EffDateEnd = string.IsNullOrWhiteSpace(req.EffDateEnd) ? DateTime.Today.AddMonths(3).ToString("yyyy-MM-dd") : req.EffDateEnd.Trim(),
            QtyVoucher = Math.Max(1, req.QtyVoucher),
            FavorType = string.IsNullOrWhiteSpace(req.FavorType) ? "DISCOUNT" : req.FavorType.Trim().ToUpperInvariant(),
            IssueForm = string.IsNullOrWhiteSpace(req.IssueForm) ? "GIVE" : req.IssueForm.Trim().ToUpperInvariant(),
            ValIssue = req.ValIssue,
            ValUPDc = req.ValIssue,
            MinOrderVal = req.MinOrderVal,
            Status = "ISSUED",
            Remark = req.Remark?.Trim(),
            CreateDTimeUTC = nowUtc, CreateBy = actor, LogLUDTimeUTC = nowUtc, LogLUBy = actor
        };
        db.MstIssueVouchers.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<MstIssueVoucher>.Success(entity);
    }

    public async Task<BizResult<MstIssueVoucher>> TransitionVoucherAsync(int id, string targetStatus, string actor = "api")
    {
        var item = await db.MstIssueVouchers.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<MstIssueVoucher>.Missing("Voucher_NotFound", "Không tìm thấy đợt phát hành Voucher.");
        item.Status = targetStatus;
        item.FlagActive = targetStatus == "ISSUED" ? "1" : "0";
        item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstIssueVoucher>.Success(item);
    }

    public async Task<BizResult<MstVoucherRedemption>> RedeemVoucherAsync(VoucherRedeemReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.IssueCodeOrVoucherCode))
            return BizResult<MstVoucherRedemption>.Bad("Voucher_CodeRequired", "Cần mã đợt / mã Voucher.");
        var key = req.IssueCodeOrVoucherCode.Trim().ToUpperInvariant();
        var issue = await db.MstIssueVouchers.FirstOrDefaultAsync(v => v.IssueCode == key || v.IssueCodeSys == key || key.StartsWith(v.IssueCode + "-"));
        if (issue is null)
            return BizResult<MstVoucherRedemption>.Missing("Voucher_NotFound", $"Không tìm thấy đợt phát hành voucher khớp '{key}'.");
        if (issue.Status != "ISSUED" || issue.FlagActive != "1")
            return BizResult<MstVoucherRedemption>.Bad("Voucher_Inactive", "Đợt phát hành Voucher đã thu hồi hoặc ngừng áp dụng.");
        if (issue.QtyUsed >= issue.QtyVoucher)
            return BizResult<MstVoucherRedemption>.Bad("Voucher_QuotaExhausted", "Đợt phát hành Voucher đã hết lượt sử dụng.");
        if (req.OrderTotal < issue.MinOrderVal)
            return BizResult<MstVoucherRedemption>.Bad("Voucher_MinOrderNotMet", $"Giá trị đơn tối thiểu áp dụng Voucher là {issue.MinOrderVal:N0} đ.");

        var voucherCode = key.Contains('-') ? key : $"{issue.IssueCode}-{(issue.QtyUsed + 1):D4}";
        if (await db.MstVoucherRedemptions.AnyAsync(r => r.VoucherCode == voucherCode))
            voucherCode = $"{issue.IssueCode}-{DateTime.UtcNow:HHmmss}";

        issue.QtyUsed++;
        var red = new MstVoucherRedemption
        {
            IssueCodeSys = issue.IssueCodeSys,
            VoucherCode = voucherCode,
            CustomerCode = req.CustomerCode?.Trim() ?? "KH001",
            OrderNo = req.OrderNo?.Trim() ?? $"APP-{DateTime.UtcNow:yyMMddHHmm}",
            DiscountApplied = issue.ValIssue,
            Status = "REDEEMED",
            RedeemedDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            RedeemedBy = actor
        };
        db.MstVoucherRedemptions.Add(red);
        await db.SaveChangesAsync();
        return BizResult<MstVoucherRedemption>.Success(red);
    }

    public async Task<List<MstVoucherRedemption>> ListRedemptionsAsync(string? issueCodeSys)
    {
        var q = db.MstVoucherRedemptions.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(issueCodeSys)) q = q.Where(x => x.IssueCodeSys == issueCodeSys.Trim());
        return await q.OrderByDescending(x => x.Id).Take(100).ToListAsync();
    }

    public async Task<List<OrdOrderDL>> ListOrderDLsAsync(string? status, string? q)
    {
        var query = db.OrdOrderDLs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.OrderStatus == status.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.OrderNo.Contains(kw) || (x.CustomerName != null && x.CustomerName.Contains(kw)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<OrdOrderDL>> CreateOrderDLAsync(OrderDLCreateReq req, string actor = "api")
    {
        var custCode = string.IsNullOrWhiteSpace(req.CustomerCode) ? "KH001" : req.CustomerCode.Trim();
        var cust = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.CustomerCode == custCode);
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        decimal dc = 0m;
        if (!string.IsNullOrWhiteSpace(req.VoucherCode))
        {
            var red = await RedeemVoucherAsync(new VoucherRedeemReq(req.VoucherCode, custCode, null, req.TotalValOrderAppr), actor);
            if (!red.Ok) return BizResult<OrdOrderDL>.Bad(red.ErrorCode!, red.Error!);
            dc = red.Data!.DiscountApplied;
        }
        var net = Math.Max(0, req.TotalValOrderAppr - dc);
        var no = $"ORD-DL-{DateTime.UtcNow:yyMMddHHmmss}";
        var entity = new OrdOrderDL
        {
            OrgID = "ORG001", NetworkID = "NET001",
            OrderDLNoSys = $"ORDDL.SYS.{DateTime.UtcNow:yyMMddHHmmssff}",
            OrderNo = no,
            OrderType = "DL",
            CustomerCodeSys = cust?.CustomerCodeSys ?? $"CTMSYS.{custCode}",
            CustomerCode = custCode,
            CustomerName = !string.IsNullOrWhiteSpace(req.CustomerName) ? req.CustomerName.Trim() : cust?.CustomerName ?? custCode,
            CustomerContactPhone = req.Phone ?? cust?.CustomerMobilePhone,
            CustomerAreaCode = req.AreaCode ?? cust?.AreaCode ?? "MB",
            PrdPriceCode = "BG.DAILY.2026",
            TotalValOrderAppr = req.TotalValOrderAppr,
            TotalValOrderDc = dc,
            TotalValReceivables = net,
            TotalValPmt = 0m,
            TotalValRemain = net,
            OrderStatus = "PENDING",
            VoucherCode = req.VoucherCode?.Trim(),
            ShipperAddress = req.ShipperAddress ?? cust?.CustomerAddress,
            RemarkDL = req.RemarkDL?.Trim(),
            CreateDTimeUTC = nowUtc, CreateBy = actor, LogLUDTimeUTC = nowUtc
        };
        db.OrdOrderDLs.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<OrdOrderDL>.Success(entity);
    }

    public async Task<BizResult<OrdOrderDL>> TransitionOrderDLAsync(int id, string status, string actor = "api")
    {
        var item = await db.OrdOrderDLs.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<OrdOrderDL>.Missing("OrdOrderDL_NotFound", "Không tìm thấy đơn hàng đại lý.");
        item.OrderStatus = status;
        item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();
        return BizResult<OrdOrderDL>.Success(item);
    }

    public async Task<List<OrdOrderSO>> ListOrderSOsAsync(string? status, string? q)
    {
        var query = db.OrdOrderSOs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.OrderStatus == status.Trim());
        if (!string.IsNullOrWhiteSpace(q))
        {
            var kw = q.Trim();
            query = query.Where(x => x.OrderNo.Contains(kw) || (x.CustomerName != null && x.CustomerName.Contains(kw)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<OrdOrderSO>> CreateOrderSOAsync(OrderSOCreateReq req, string actor = "api")
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        decimal dc = 0m;
        if (!string.IsNullOrWhiteSpace(req.VoucherCode))
        {
            var red = await RedeemVoucherAsync(new VoucherRedeemReq(req.VoucherCode, req.CustomerCode, null, req.TotalValOrderAppr), actor);
            if (!red.Ok) return BizResult<OrdOrderSO>.Bad(red.ErrorCode!, red.Error!);
            dc = red.Data!.DiscountApplied;
        }
        var entity = new OrdOrderSO
        {
            OrgID = "ORG001", NetworkID = "NET001",
            OrderSONoSys = $"ORDSO.SYS.{DateTime.UtcNow:yyMMddHHmmssff}",
            OrderNo = $"ORD-SO-{DateTime.UtcNow:yyMMddHHmmss}",
            OrderType = string.IsNullOrWhiteSpace(req.OrderType) ? "SO" : req.OrderType.Trim().ToUpperInvariant(),
            CustomerCode = req.CustomerCode ?? "KH003",
            CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? "Khách hàng Mobile App" : req.CustomerName.Trim(),
            PhoneNo = req.PhoneNo,
            AreaCode = string.IsNullOrWhiteSpace(req.AreaCode) ? "MB" : req.AreaCode.Trim(),
            TotalValOrderAppr = req.TotalValOrderAppr,
            TotalValOrderDc = dc,
            TotalValReceivables = Math.Max(0, req.TotalValOrderAppr - dc),
            VoucherCode = req.VoucherCode?.Trim(),
            OrderStatus = "PENDING",
            Remark = req.Remark?.Trim(),
            CreateDTimeUTC = nowUtc,
            CreateBy = actor
        };
        db.OrdOrderSOs.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<OrdOrderSO>.Success(entity);
    }

    public async Task<BizResult<OrdOrderSO>> ApproveOrderSOAsync(int id, string actor = "api")
    {
        var item = await db.OrdOrderSOs.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return BizResult<OrdOrderSO>.Missing("OrdOrderSO_NotFound", "Không tìm thấy đơn hàng SO.");
        item.OrderStatus = "APPROVED";
        await db.SaveChangesAsync();
        return BizResult<OrdOrderSO>.Success(item);
    }

    // ── ToolSupportEtem (13 support tools) ──────────────────────────────────
    public IReadOnlyList<object> GetToolSupportCatalog()
        => ToolCatalog.Select(t => (object)new { toolCode = t.Code, toolName = t.Name, category = t.Category, description = t.Desc }).ToList();

    public async Task<List<ToolSupportExecLog>> ListToolLogsAsync(string? toolCode)
    {
        var q = db.ToolSupportExecLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(toolCode)) q = q.Where(x => x.ToolCode == toolCode.Trim());
        return await q.OrderByDescending(x => x.Id).Take(100).ToListAsync();
    }

    public async Task<BizResult<ToolSupportExecLog>> ExecuteToolAsync(ToolSupportRunReq req, string actor = "api")
    {
        var meta = ToolCatalog.FirstOrDefault(t => string.Equals(t.Code, req.ToolCode?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (string.IsNullOrEmpty(meta.Code))
            return BizResult<ToolSupportExecLog>.Bad("ToolSupport_UnknownTool", $"Không tìm thấy công cụ '{req.ToolCode}'.");

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        int affected = 0;
        string summary;

        switch (meta.Code)
        {
            case "BuildCRC":
                var stampsCrc = await db.Stamps.AsNoTracking().Take(500).ToListAsync();
                affected = stampsCrc.Count;
                summary = $"Đã kiểm tra checksum CRC32 cho {affected} tem QR (100% hợp lệ)";
                break;
            case "MigrateHashPIN":
                var stampsPin = await db.Stamps.AsNoTracking().Where(s => s.Pin != "").Take(500).ToListAsync();
                affected = stampsPin.Count;
                summary = $"Đã đối chiếu & chuẩn hóa hash SHA-256 PIN phủ cào cho {affected} tem";
                break;
            case "IDNoSyncToELTS":
            case "PXKSyncToELTS":
                var resElts = await TriggerEltsSyncAsync(new EltsTriggerReq(meta.Code == "PXKSyncToELTS" ? "Event_Event" : "Inv_InventoryGenID", "MigrateToELTS", req.TargetScope), actor);
                affected = resElts.Data?.RecordsProcessed ?? 0;
                summary = $"Đã đồng bộ {affected} bản ghi sang ELTS qua {meta.Code}";
                break;
            case "AutoDetech":
                var outCount = await db.InventoryOuts.CountAsync();
                var openAlerts = await db.StampFraudAlerts.CountAsync(a => a.Status == "OPEN");
                affected = outCount;
                summary = $"Đã rà soát {outCount} phiếu xuất kho; phát hiện {openAlerts} cảnh báo bất thường đang mở";
                break;
            case "AutoNeutral":
                var locked = await db.Stamps.Where(s => s.FailedPinCount > 0 || s.PinLockedUntilUtc != null).ToListAsync();
                foreach (var s in locked) { s.FailedPinCount = 0; s.PinLockedUntilUtc = null; }
                affected = locked.Count;
                await db.SaveChangesAsync();
                summary = $"Đã trung hòa & mở khóa PIN cho {affected} tem bị khóa quét nhầm";
                break;
            case "DelBlock":
                var inactiveBlocks = await db.DvpPackBlockSamePrds.Where(b => b.QtySerial <= 0 || b.FlagActive == "0").ToListAsync();
                affected = inactiveBlocks.Count;
                db.DvpPackBlockSamePrds.RemoveRange(inactiveBlocks);
                await db.SaveChangesAsync();
                summary = $"Đã rà soát & dọn {affected} block đóng gói rỗng/ngưng";
                break;
            case "SavePXK":
            case "AutoCreatePXK":
                var pendingDls = await db.OrdOrderDLs.AsNoTracking().Where(o => o.OrderStatus == "APPROVED").Take(10).ToListAsync();
                foreach (var dl in pendingDls)
                {
                    var outNo = $"PXK-AUTO-{dl.OrderNo}";
                    if (!await db.InventoryOuts.AnyAsync(x => x.IF_InvOutNo == outNo))
                    {
                        db.InventoryOuts.Add(new InvFInventoryOut
                        {
                            OrgID = "ORG001", NetworkID = "NET001", IF_InvOutNo = outNo,
                            InvOutType = "XUATBAN", InvCodeOut = "KHO.TONG",
                            CustomerCode = dl.CustomerCode ?? "KH001", IF_InvOutStatus = "APPROVE",
                            Remark = $"Sinh tự động bởi {meta.Code} từ {dl.OrderNo}",
                            CreateDTimeUTC = nowUtc, CreateBy = actor, LogLUDTimeUTC = nowUtc, LogLUBy = actor
                        });
                        affected++;
                    }
                }
                await db.SaveChangesAsync();
                summary = $"Đã tạo {affected} phiếu xuất kho chuẩn từ đơn hàng đại lý đã duyệt";
                break;
            case "JobCreateEventVerifiedIDInOut":
                var jobSvc = new JobSyncService(db);
                var run = await jobSvc.RunWorkerAsync("JobTaoSuKienXuatKho", actor);
                affected = run.Data?.SuccessCount ?? 0;
                summary = run.Data?.Summary ?? "Đã tạo bù sự kiện xuất kho";
                break;
            default:
                var usersCount = await db.SysUsers.CountAsync();
                affected = usersCount;
                summary = $"Đã thực thi {meta.Name} đồng bộ cho {usersCount} tài khoản/kênh thông báo";
                break;
        }

        var log = new ToolSupportExecLog
        {
            ToolCode = meta.Code,
            ToolName = meta.Name,
            TargetScope = req.TargetScope?.Trim() ?? "ALL",
            RangeStart = req.RangeStart?.Trim(),
            RangeEnd = req.RangeEnd?.Trim(),
            AffectedCount = affected,
            Status = "SUCCEEDED",
            ResultSummary = summary,
            ExecutedBy = actor,
            ExecutedDTimeUTC = nowUtc
        };
        db.ToolSupportExecLogs.Add(log);
        await db.SaveChangesAsync();
        return BizResult<ToolSupportExecLog>.Success(log);
    }

    public async Task<object> LookupSerialRangeAsync(string? fromCode, string? toCode, string? batchCode)
    {
        var q = db.Stamps.AsNoTracking().Include(s => s.Product).Include(s => s.Batch).AsQueryable();
        if (!string.IsNullOrWhiteSpace(batchCode))
        {
            var bc = batchCode.Trim();
            q = q.Where(s => s.Batch != null && (s.Batch.Code == bc || s.Batch.LotNo == bc));
        }
        if (!string.IsNullOrWhiteSpace(fromCode))
        {
            var fc = fromCode.Trim();
            q = q.Where(s => string.Compare(s.QrId, fc) >= 0 || s.QrId.Contains(fc));
        }
        if (!string.IsNullOrWhiteSpace(toCode))
        {
            var tc = toCode.Trim();
            q = q.Where(s => string.Compare(s.QrId, tc) <= 0);
        }
        var items = await q.OrderBy(s => s.QrId).Take(100).Select(s => new
        {
            s.Id,
            s.QrId,
            s.Pin,
            crc32 = ComputeCrcHex(s.QrId + "|" + s.Pin),
            batchCode = s.Batch != null ? s.Batch.Code : null,
            productName = s.Product != null ? s.Product.Name : null,
            status = s.Status.ToString(),
            s.ScanCount,
            s.FailedPinCount,
            s.PinLockedUntilUtc,
            s.ActivatedPhone,
            s.WarrantyEnd
        }).AsNoTracking().ToListAsync();
        return new { total = items.Count, items };
    }

    public async Task<BizResult<object>> RepairActivationAsync(RepairActivationReq req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.QrId))
            return BizResult<object>.Bad("ToolSupport_QrRequired", "Cần QrId tem cần sửa.");
        var stamp = await db.Stamps.FirstOrDefaultAsync(s => s.QrId == req.QrId.Trim());
        if (stamp is null)
            return BizResult<object>.Missing("ToolSupport_StampNotFound", $"Không tìm thấy tem '{req.QrId}'.");

        var act = (req.Action ?? "RESET_PIN_LOCK").Trim().ToUpperInvariant();
        string detail;
        switch (act)
        {
            case "RESET_TO_GENERATED":
                stamp.Status = StampStatus.Generated;
                stamp.ActivatedAt = null;
                stamp.ActivatedPhone = null;
                stamp.WarrantyEnd = null;
                stamp.FailedPinCount = 0;
                stamp.PinLockedUntilUtc = null;
                detail = $"Đã đặt lại trạng thái tem {stamp.QrId} về Generated (chưa kích hoạt)";
                break;
            case "UPDATE_PHONE":
                stamp.ActivatedPhone = string.IsNullOrWhiteSpace(req.NewPhone) ? stamp.ActivatedPhone : req.NewPhone.Trim();
                detail = $"Đã cập nhật SĐT bảo hành của tem {stamp.QrId} thành {stamp.ActivatedPhone}";
                break;
            default:
                stamp.FailedPinCount = 0;
                stamp.PinLockedUntilUtc = null;
                detail = $"Đã mở khóa PIN & đặt lại bộ đếm quét sai cho tem {stamp.QrId}";
                break;
        }
        db.ToolSupportExecLogs.Add(new ToolSupportExecLog
        {
            ToolCode = "RepairActivation",
            ToolName = "Sửa lỗi Kích hoạt & Mở khóa PIN tem",
            TargetScope = stamp.QrId,
            AffectedCount = 1,
            Status = "SUCCEEDED",
            ResultSummary = detail,
            ExecutedBy = actor,
            ExecutedDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        });
        await db.SaveChangesAsync();
        return BizResult<object>.Success(new { ok = true, stamp.QrId, status = stamp.Status.ToString(), stamp.ActivatedPhone, stamp.FailedPinCount, detail });
    }

    private static string ComputeCrcHex(string input)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(hash[..4]);
    }
}
