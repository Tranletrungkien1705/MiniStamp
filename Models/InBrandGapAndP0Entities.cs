using System.Text.Json.Serialization;

namespace MiniStamp.Models;

// ══════════════════════════════════════════════════════════════════════════════
// P3 GAP ENTITIES: ELTSSyncManual, QueSync, InvInventoryManufacturedID, PackBlockSamePrd, MstIssueVoucher
// P0 ENTITIES: PrinterMng, JobSync, InBrandApp, ToolSupportEtem
// ══════════════════════════════════════════════════════════════════════════════

public class EltsSyncManualJob : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string JobNo { get; set; } = "";
    public string? NetworkID { get; set; }
    public string? MST { get; set; }
    public string SyncScope { get; set; } = "Rpt_Inv_InventoryVerifiedIDForSearch";
    public string ActionType { get; set; } = "SyncToELTS";
    public string? RefNoSys { get; set; }
    public string? TargetIndex { get; set; }
    public string Status { get; set; } = "SYNCED";
    public int RecordsProcessed { get; set; }
    public int WarningCount { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorDetail { get; set; }
    public string? ExecutedDTimeUTC { get; set; }
    public string? ExecutedBy { get; set; }
}

public class WrnWarningSyncEs : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string WarningNo { get; set; } = "";
    public string? RefNoSys { get; set; }
    public string? TableCode { get; set; }
    public string? IndexName { get; set; }
    public string WarningType { get; set; } = "SYNC_DELAY";
    public string Message { get; set; } = "";
    public string? WarningDTimeUTC { get; set; }
    public string FlagResolved { get; set; } = "0";
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstSvQueSync : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? NetworkID { get; set; }
    public string QueSyncNo { get; set; } = "";
    public string TableCode { get; set; } = "Event_Event";
    public string? RefNo { get; set; }
    public string FlagSync { get; set; } = "0";
    public string FlagSyncBL { get; set; } = "0";
    public int RetryCount { get; set; }
    public string? PayloadSummary { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstSvQueSyncLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? NetworkID { get; set; }
    public string QueSyncNo { get; set; } = "";
    public string TableCode { get; set; } = "";
    public string? ErrorCode { get; set; }
    public string? ErrorDetail { get; set; }
    public string? FixSyncDTimeUTC { get; set; }
    public string? FixSyncNextDTimeUTC { get; set; }
    public int QtyFix { get; set; }
    public string FlagFixSuccess { get; set; } = "0";
    public string? FixRQ { get; set; }
    public string? FixErrorCode { get; set; }
    public string? FixErrorDetail { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class InvInventoryManufacturedID : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string IDNo { get; set; } = "";
    public string? IManufacturedIDNo { get; set; }
    public string? BoxNo { get; set; }
    public string? LineCode { get; set; }
    public string? LineRootCode { get; set; }
    public string? ShiftCode { get; set; }
    public string? ProductionLotNo { get; set; }
    public string? RefNoLine { get; set; }
    public string? ProductCode { get; set; }
    public string? InvCode { get; set; }
    public string? ManufactureStartDTime { get; set; }
    public string? MobileSendDTime { get; set; }
    public int MobileIndex { get; set; }
    public string? MobileScanDTime { get; set; }
    public string FlagMap { get; set; } = "0";
    public string FlagCompleted { get; set; } = "0";
    public string FlagBroken { get; set; } = "0";
    public string? BrokenReason { get; set; }
    public string? PositionCode { get; set; }
    public string PositionActive { get; set; } = "1";
    public string? MapDTimeUTC { get; set; }
    public string? MapBy { get; set; }
    public string? CompleteDTimeUTC { get; set; }
    public string? CompleteBy { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class DvpPackBlockSamePrd : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string BlockNo { get; set; } = "";
    public string BlockType { get; set; } = "SAME_PRD";
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public decimal Qty { get; set; }
    public int QtySerial { get; set; }
    public string? IF_InvInNo { get; set; }
    public string? IF_InvOutNo { get; set; }
    public string? InvCode { get; set; }
    public string? InvLocalCode { get; set; }
    public string? LotNo { get; set; }
    public string? BoxNo { get; set; }
    public string? SampleIdNo { get; set; }
    public string? BlockPX1 { get; set; }
    public string? BlockPX2 { get; set; }
    public string? BlockPY1 { get; set; }
    public string? BlockPY2 { get; set; }
    public string FlagActive { get; set; } = "1";
    public string? Remark { get; set; }
    public string? CreateDTime { get; set; }
    public string? CreateBy { get; set; }
    public string? LogLUDTime { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstIssueVoucher : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string IssueCodeSys { get; set; } = "";
    public string IssueCode { get; set; } = "";
    public string IssueName { get; set; } = "";
    public string? EffDateStart { get; set; }
    public string? EffDateEnd { get; set; }
    public int QtyVoucher { get; set; }
    public int QtyUsed { get; set; }
    public int QtyDateUse { get; set; } = 30;
    public string FlagActive { get; set; } = "1";
    public string FavorType { get; set; } = "DISCOUNT";
    public string IssueForm { get; set; } = "GIVE";
    public string FlagConditionUsePrd { get; set; } = "1";
    public string FlagScopeBranch { get; set; } = "1";
    public string FlagScopeOrderCreate { get; set; } = "1";
    public string FlagScopeCusType { get; set; } = "1";
    public decimal ValIssue { get; set; }
    public decimal ValUPDc { get; set; }
    public decimal ValUPRateDc { get; set; }
    public decimal MinOrderVal { get; set; }
    public string Status { get; set; } = "ISSUED";
    public string? Remark { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstVoucherRedemption : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string IssueCodeSys { get; set; } = "";
    public string VoucherCode { get; set; } = "";
    public string? CustomerCode { get; set; }
    public string? OrderNo { get; set; }
    public decimal DiscountApplied { get; set; }
    public string Status { get; set; } = "ISSUED";
    public string? RedeemedDTimeUTC { get; set; }
    public string? RedeemedBy { get; set; }
}

// ── PrinterMng (Honeywell Thermal Label Printer Hub) ─────────────────────────
public class MstPrintOrderJob : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string PrintOrdNoSys { get; set; } = "";
    public string PrintOrdNo { get; set; } = "";
    public string? OrderPDNo { get; set; }
    public string ProductCode { get; set; } = "";
    public string? ProductCodeUser { get; set; }
    public string ProductName { get; set; } = "";
    public string? SupplierCode { get; set; }
    public int PrintQty { get; set; }
    public int PrintedQty { get; set; }
    public int PrintRemainQty { get; set; }
    public string FlagOffset { get; set; } = "0"; // 0 = Lệnh thường, 1 = In bù lỗi
    public string PrinterName { get; set; } = "Honeywell PX940 (203dpi)";
    public string TemplateCode { get; set; } = "TEM40X30.ZPL";
    public int SeqStart { get; set; } = 1;
    public int SeqEnd { get; set; }
    public int KeyPerJob { get; set; } = 7;
    public string Status { get; set; } = "READY";
    public string? CreatedBy { get; set; }
    public string? CreatedDTimeUTC { get; set; }
    public string? LogLUDTimeUTC { get; set; }
}

public class PrintSpoolErrorLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string PrintOrdNo { get; set; } = "";
    public string ErrorCode { get; set; } = "";
    public string ErrorDetail { get; set; } = "";
    public string ActionTaken { get; set; } = "REPRINT";
    public int ReprintFromSeq { get; set; }
    public int ReprintToSeq { get; set; }
    public string ResolvedFlag { get; set; } = "0";
    public string? CreatedDTimeUTC { get; set; }
    public string? CreatedBy { get; set; }
}

public class HoneywellScannerQcLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string PrintOrdNo { get; set; } = "";
    public string ScannerPort1 { get; set; } = "COM3 · Honeywell 1950g";
    public string ScannerPort2 { get; set; } = "COM4 · Honeywell HF600";
    public string QrIdScanned { get; set; } = "";
    public string? PinScanned { get; set; }
    public bool ReadOk { get; set; }
    public string QcMessage { get; set; } = "";
    public bool AlarmTriggered { get; set; }
    public string? ScannedDTimeUTC { get; set; }
}

// ── JobSync (Blockchain / Elasticsearch / Outbound Event Sync Workers) ───────
public class JobSyncWorkerState : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string WorkerCode { get; set; } = "";
    public string WorkerName { get; set; } = "";
    public string? Description { get; set; }
    public string TargetEndpoint { get; set; } = "";
    public int IntervalSeconds { get; set; } = 60;
    public bool IsEnabled { get; set; } = true;
    public string Status { get; set; } = "IDLE";
    public int TotalRuns { get; set; }
    public int TotalRecordsSynced { get; set; }
    public string? LastRunDTimeUTC { get; set; }
    public string? NextRunDTimeUTC { get; set; }
    public string? LastMessage { get; set; }
    [JsonIgnore] public string? RunningUntilUTC { get; set; }   // đang có tiến trình giữ việc này tới lúc nào
}

public class JobSyncExecutionLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string WorkerCode { get; set; } = "";
    public string RunNo { get; set; } = "";
    public int BatchCount { get; set; }
    public int SuccessCount { get; set; }
    public int ErrorCount { get; set; }
    public string? BlockChainTxHash { get; set; }
    public string? ElasticIndex { get; set; }
    public string Status { get; set; } = "SUCCEEDED";
    public string? Summary { get; set; }
    public string? StartedDTimeUTC { get; set; }
    public string? FinishedDTimeUTC { get; set; }
}

// ── InBrandApp Mobile Entities (MstParam, OrdOrderDL, OrdOrderSO) ────────────
public class MstParamConfig : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? NetworkID { get; set; }
    public string ParamCode { get; set; } = "";
    public string ParamScope { get; set; } = "GLOBAL";
    public string ParamValue { get; set; } = "";
    public string? Description { get; set; }
    public string FlagActive { get; set; } = "1";
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

public class OrdOrderDL : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string OrderDLNoSys { get; set; } = "";
    public string OrderNo { get; set; } = "";
    public string OrderType { get; set; } = "DL";
    public string? CustomerCodeSys { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerContactPhone { get; set; }
    public string? CustomerAreaCode { get; set; }
    public string? PrdPriceCode { get; set; }
    public decimal TotalValOrderAppr { get; set; }
    public decimal TotalValOrderDc { get; set; }
    public decimal TotalValReceivables { get; set; }
    public decimal TotalValPmt { get; set; }
    public decimal TotalValRemain { get; set; }
    public string OrderStatus { get; set; } = "PENDING";
    public string? InvoiceNo { get; set; }
    public string? VoucherCode { get; set; }
    public string? ShipperAddress { get; set; }
    public string? RemarkDL { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LogLUDTimeUTC { get; set; }
}

public class OrdOrderSO : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string OrderSONoSys { get; set; } = "";
    public string OrderNo { get; set; } = "";
    public string OrderType { get; set; } = "SO";
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? PhoneNo { get; set; }
    public string? AreaCode { get; set; }
    public decimal TotalValOrderAppr { get; set; }
    public decimal TotalValOrderDc { get; set; }
    public decimal TotalValReceivables { get; set; }
    public string? VoucherCode { get; set; }
    public string OrderStatus { get; set; } = "PENDING";
    public string? Remark { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
}

// ── ToolSupportEtem Execution Log ────────────────────────────────────────────
public class ToolSupportExecLog : IOrgOwned
{
    public int Id { get; set; }
    [JsonIgnore] public Guid OrgId { get; set; }
    public string ToolCode { get; set; } = "";
    public string ToolName { get; set; } = "";
    public string? TargetScope { get; set; }
    public string? RangeStart { get; set; }
    public string? RangeEnd { get; set; }
    public int AffectedCount { get; set; }
    public string Status { get; set; } = "SUCCEEDED";
    public string? ResultSummary { get; set; }
    public string? ExecutedBy { get; set; }
    public string? ExecutedDTimeUTC { get; set; }
}
