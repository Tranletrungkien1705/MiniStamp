using System.Data;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

/// <summary>
/// Mở rộng AppDbContext cho toàn bộ thực thể P3 (ELTSSyncManual, QueSync, InvInventoryManufacturedID,
/// PackBlockSamePrd, MstIssueVoucher) và P0 (PrinterMng, JobSync, InBrandApp, ToolSupportEtem).
/// </summary>
public partial class AppDbContext
{
    public DbSet<EltsSyncManualJob> EltsSyncManualJobs => Set<EltsSyncManualJob>();
    public DbSet<WrnWarningSyncEs> WrnWarningSyncEsLogs => Set<WrnWarningSyncEs>();
    public DbSet<MstSvQueSync> MstSvQueSyncs => Set<MstSvQueSync>();
    public DbSet<MstSvQueSyncLog> MstSvQueSyncLogs => Set<MstSvQueSyncLog>();
    public DbSet<InvInventoryManufacturedID> InvInventoryManufacturedIDs => Set<InvInventoryManufacturedID>();
    public DbSet<DvpPackBlockSamePrd> DvpPackBlockSamePrds => Set<DvpPackBlockSamePrd>();
    public DbSet<MstIssueVoucher> MstIssueVouchers => Set<MstIssueVoucher>();
    public DbSet<MstVoucherRedemption> MstVoucherRedemptions => Set<MstVoucherRedemption>();

    public DbSet<MstPrintOrderJob> MstPrintOrderJobs => Set<MstPrintOrderJob>();
    public DbSet<PrintSpoolErrorLog> PrintSpoolErrorLogs => Set<PrintSpoolErrorLog>();
    public DbSet<HoneywellScannerQcLog> HoneywellScannerQcLogs => Set<HoneywellScannerQcLog>();

    public DbSet<JobSyncWorkerState> JobSyncWorkerStates => Set<JobSyncWorkerState>();
    public DbSet<JobSyncExecutionLog> JobSyncExecutionLogs => Set<JobSyncExecutionLog>();

    public DbSet<MstParamConfig> MstParamConfigs => Set<MstParamConfig>();
    public DbSet<OrdOrderDL> OrdOrderDLs => Set<OrdOrderDL>();
    public DbSet<OrdOrderSO> OrdOrderSOs => Set<OrdOrderSO>();

    public DbSet<ToolSupportExecLog> ToolSupportExecLogs => Set<ToolSupportExecLog>();

    private void OnModelCreatingInBrandGap(ModelBuilder b)
    {
        b.Entity<EltsSyncManualJob>(e =>
        {
            e.ToTable("EltsSyncManualJobs");
            e.HasIndex(x => new { x.OrgId, x.JobNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<WrnWarningSyncEs>(e =>
        {
            e.ToTable("WrnWarningSyncEsLogs");
            e.HasIndex(x => new { x.OrgId, x.WarningNo }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvQueSync>(e =>
        {
            e.ToTable("MstSvQueSyncs");
            e.HasIndex(x => new { x.OrgId, x.QueSyncNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.TableCode, x.FlagSync });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstSvQueSyncLog>(e =>
        {
            e.ToTable("MstSvQueSyncLogs");
            e.HasIndex(x => new { x.OrgId, x.QueSyncNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<InvInventoryManufacturedID>(e =>
        {
            e.ToTable("InvInventoryManufacturedIDs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IDNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.LineCode, x.ShiftCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<DvpPackBlockSamePrd>(e =>
        {
            e.ToTable("DvpPackBlockSamePrds");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.BlockNo }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.BoxNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstIssueVoucher>(e =>
        {
            e.ToTable("MstIssueVouchers");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.IssueCodeSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstVoucherRedemption>(e =>
        {
            e.ToTable("MstVoucherRedemptions");
            e.HasIndex(x => new { x.OrgId, x.VoucherCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstPrintOrderJob>(e =>
        {
            e.ToTable("MstPrintOrderJobs");
            e.HasIndex(x => new { x.OrgId, x.PrintOrdNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<PrintSpoolErrorLog>(e =>
        {
            e.ToTable("PrintSpoolErrorLogs");
            e.HasIndex(x => new { x.OrgId, x.PrintOrdNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<HoneywellScannerQcLog>(e =>
        {
            e.ToTable("HoneywellScannerQcLogs");
            e.HasIndex(x => new { x.OrgId, x.PrintOrdNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<JobSyncWorkerState>(e =>
        {
            e.ToTable("JobSyncWorkerStates");
            e.HasIndex(x => new { x.OrgId, x.WorkerCode }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<JobSyncExecutionLog>(e =>
        {
            e.ToTable("JobSyncExecutionLogs");
            e.HasIndex(x => new { x.OrgId, x.WorkerCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<MstParamConfig>(e =>
        {
            e.ToTable("MstParamConfigs");
            e.HasIndex(x => new { x.OrgId, x.ParamCode, x.ParamScope }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderDL>(e =>
        {
            e.ToTable("OrdOrderDLs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderDLNoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<OrdOrderSO>(e =>
        {
            e.ToTable("OrdOrderSOs");
            e.Property(x => x.OrgId).HasColumnName("TenantOrgId");
            e.HasIndex(x => new { x.OrgId, x.OrderSONoSys }).IsUnique();
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
        b.Entity<ToolSupportExecLog>(e =>
        {
            e.ToTable("ToolSupportExecLogs");
            e.HasIndex(x => new { x.OrgId, x.ToolCode });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

/// <summary>
/// Tạo bảng idempotent cho các thực thể P3 + P0 bằng ADO.NET DbCommand trực tiếp
/// (tuyệt đối không dùng ExecuteSqlRawAsync cho PostgreSQL DDL).
/// </summary>
public static class InBrandGapMigration
{
    public static async Task EnsureSchemaAsync(AppDbContext db)
    {
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open) await conn.OpenAsync();

        if (db.Database.IsSqlite())
        {
            foreach (var sql in SqliteStatements())
                await ExecDdlAsync(conn, sql);
        }
        else if (db.Database.IsNpgsql())
        {
            foreach (var sql in PostgresStatements())
            {
                try { await ExecDdlAsync(conn, sql); }
                catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("InBrandGap PG DDL: " + ex.Message); }
            }
        }
    }

    private static async Task ExecDdlAsync(System.Data.Common.DbConnection conn, string sql)
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }

    private static string[] SqliteStatements() =>
    [
        @"CREATE TABLE IF NOT EXISTS ""EltsSyncManualJobs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""JobNo"" TEXT NOT NULL DEFAULT '', ""NetworkID"" TEXT NULL, ""MST"" TEXT NULL, ""SyncScope"" TEXT NOT NULL DEFAULT '', ""ActionType"" TEXT NOT NULL DEFAULT '', ""RefNoSys"" TEXT NULL, ""TargetIndex"" TEXT NULL, ""Status"" TEXT NOT NULL DEFAULT 'SYNCED', ""RecordsProcessed"" INTEGER NOT NULL DEFAULT 0, ""WarningCount"" INTEGER NOT NULL DEFAULT 0, ""ErrorCode"" TEXT NULL, ""ErrorDetail"" TEXT NULL, ""ExecutedDTimeUTC"" TEXT NULL, ""ExecutedBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_EltsSyncManualJobs_OrgId_JobNo"" ON ""EltsSyncManualJobs"" (""OrgId"", ""JobNo"");",

        @"CREATE TABLE IF NOT EXISTS ""WrnWarningSyncEsLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""WarningNo"" TEXT NOT NULL DEFAULT '', ""RefNoSys"" TEXT NULL, ""TableCode"" TEXT NULL, ""IndexName"" TEXT NULL, ""WarningType"" TEXT NOT NULL DEFAULT '', ""Message"" TEXT NOT NULL DEFAULT '', ""WarningDTimeUTC"" TEXT NULL, ""FlagResolved"" TEXT NOT NULL DEFAULT '0', ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_WrnWarningSyncEsLogs_OrgId_WarningNo"" ON ""WrnWarningSyncEsLogs"" (""OrgId"", ""WarningNo"");",

        @"CREATE TABLE IF NOT EXISTS ""MstSvQueSyncs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""NetworkID"" TEXT NULL, ""QueSyncNo"" TEXT NOT NULL DEFAULT '', ""TableCode"" TEXT NOT NULL DEFAULT '', ""RefNo"" TEXT NULL, ""FlagSync"" TEXT NOT NULL DEFAULT '0', ""FlagSyncBL"" TEXT NOT NULL DEFAULT '0', ""RetryCount"" INTEGER NOT NULL DEFAULT 0, ""PayloadSummary"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstSvQueSyncs_OrgId_QueSyncNo"" ON ""MstSvQueSyncs"" (""OrgId"", ""QueSyncNo"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_MstSvQueSyncs_OrgId_TableCode_FlagSync"" ON ""MstSvQueSyncs"" (""OrgId"", ""TableCode"", ""FlagSync"");",

        @"CREATE TABLE IF NOT EXISTS ""MstSvQueSyncLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""NetworkID"" TEXT NULL, ""QueSyncNo"" TEXT NOT NULL DEFAULT '', ""TableCode"" TEXT NOT NULL DEFAULT '', ""ErrorCode"" TEXT NULL, ""ErrorDetail"" TEXT NULL, ""FixSyncDTimeUTC"" TEXT NULL, ""FixSyncNextDTimeUTC"" TEXT NULL, ""QtyFix"" INTEGER NOT NULL DEFAULT 0, ""FlagFixSuccess"" TEXT NOT NULL DEFAULT '0', ""FixRQ"" TEXT NULL, ""FixErrorCode"" TEXT NULL, ""FixErrorDetail"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_MstSvQueSyncLogs_OrgId_QueSyncNo"" ON ""MstSvQueSyncLogs"" (""OrgId"", ""QueSyncNo"");",

        @"CREATE TABLE IF NOT EXISTS ""InvInventoryManufacturedIDs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""TenantOrgId"" TEXT NOT NULL, ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL, ""IDNo"" TEXT NOT NULL DEFAULT '', ""IManufacturedIDNo"" TEXT NULL, ""BoxNo"" TEXT NULL, ""LineCode"" TEXT NULL, ""LineRootCode"" TEXT NULL, ""ShiftCode"" TEXT NULL, ""ProductionLotNo"" TEXT NULL, ""RefNoLine"" TEXT NULL, ""ProductCode"" TEXT NULL, ""InvCode"" TEXT NULL, ""ManufactureStartDTime"" TEXT NULL, ""MobileSendDTime"" TEXT NULL, ""MobileIndex"" INTEGER NOT NULL DEFAULT 0, ""MobileScanDTime"" TEXT NULL, ""FlagMap"" TEXT NOT NULL DEFAULT '0', ""FlagCompleted"" TEXT NOT NULL DEFAULT '0', ""FlagBroken"" TEXT NOT NULL DEFAULT '0', ""BrokenReason"" TEXT NULL, ""PositionCode"" TEXT NULL, ""PositionActive"" TEXT NOT NULL DEFAULT '1', ""MapDTimeUTC"" TEXT NULL, ""MapBy"" TEXT NULL, ""CompleteDTimeUTC"" TEXT NULL, ""CompleteBy"" TEXT NULL, ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvInventoryManufacturedIDs_TenantOrgId_IDNo"" ON ""InvInventoryManufacturedIDs"" (""TenantOrgId"", ""IDNo"");",

        @"CREATE TABLE IF NOT EXISTS ""DvpPackBlockSamePrds"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""TenantOrgId"" TEXT NOT NULL, ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL, ""BlockNo"" TEXT NOT NULL DEFAULT '', ""BlockType"" TEXT NOT NULL DEFAULT 'SAME_PRD', ""ProductCode"" TEXT NULL, ""ProductName"" TEXT NULL, ""Qty"" TEXT NOT NULL DEFAULT '0', ""QtySerial"" INTEGER NOT NULL DEFAULT 0, ""IF_InvInNo"" TEXT NULL, ""IF_InvOutNo"" TEXT NULL, ""InvCode"" TEXT NULL, ""InvLocalCode"" TEXT NULL, ""LotNo"" TEXT NULL, ""BoxNo"" TEXT NULL, ""SampleIdNo"" TEXT NULL, ""BlockPX1"" TEXT NULL, ""BlockPX2"" TEXT NULL, ""BlockPY1"" TEXT NULL, ""BlockPY2"" TEXT NULL, ""FlagActive"" TEXT NOT NULL DEFAULT '1', ""Remark"" TEXT NULL, ""CreateDTime"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LogLUDTime"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_DvpPackBlockSamePrds_TenantOrgId_BlockNo"" ON ""DvpPackBlockSamePrds"" (""TenantOrgId"", ""BlockNo"");",

        @"CREATE TABLE IF NOT EXISTS ""MstIssueVouchers"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""TenantOrgId"" TEXT NOT NULL, ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL, ""IssueCodeSys"" TEXT NOT NULL DEFAULT '', ""IssueCode"" TEXT NOT NULL DEFAULT '', ""IssueName"" TEXT NOT NULL DEFAULT '', ""EffDateStart"" TEXT NULL, ""EffDateEnd"" TEXT NULL, ""QtyVoucher"" INTEGER NOT NULL DEFAULT 0, ""QtyUsed"" INTEGER NOT NULL DEFAULT 0, ""QtyDateUse"" INTEGER NOT NULL DEFAULT 30, ""FlagActive"" TEXT NOT NULL DEFAULT '1', ""FavorType"" TEXT NOT NULL DEFAULT 'DISCOUNT', ""IssueForm"" TEXT NOT NULL DEFAULT 'GIVE', ""FlagConditionUsePrd"" TEXT NOT NULL DEFAULT '1', ""FlagScopeBranch"" TEXT NOT NULL DEFAULT '1', ""FlagScopeOrderCreate"" TEXT NOT NULL DEFAULT '1', ""FlagScopeCusType"" TEXT NOT NULL DEFAULT '1', ""ValIssue"" TEXT NOT NULL DEFAULT '0', ""ValUPDc"" TEXT NOT NULL DEFAULT '0', ""ValUPRateDc"" TEXT NOT NULL DEFAULT '0', ""MinOrderVal"" TEXT NOT NULL DEFAULT '0', ""Status"" TEXT NOT NULL DEFAULT 'ISSUED', ""Remark"" TEXT NULL, ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstIssueVouchers_TenantOrgId_IssueCodeSys"" ON ""MstIssueVouchers"" (""TenantOrgId"", ""IssueCodeSys"");",

        @"CREATE TABLE IF NOT EXISTS ""MstVoucherRedemptions"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""IssueCodeSys"" TEXT NOT NULL DEFAULT '', ""VoucherCode"" TEXT NOT NULL DEFAULT '', ""CustomerCode"" TEXT NULL, ""OrderNo"" TEXT NULL, ""DiscountApplied"" TEXT NOT NULL DEFAULT '0', ""Status"" TEXT NOT NULL DEFAULT 'ISSUED', ""RedeemedDTimeUTC"" TEXT NULL, ""RedeemedBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstVoucherRedemptions_OrgId_VoucherCode"" ON ""MstVoucherRedemptions"" (""OrgId"", ""VoucherCode"");",

        @"CREATE TABLE IF NOT EXISTS ""MstPrintOrderJobs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""PrintOrdNoSys"" TEXT NOT NULL DEFAULT '', ""PrintOrdNo"" TEXT NOT NULL DEFAULT '', ""OrderPDNo"" TEXT NULL, ""ProductCode"" TEXT NOT NULL DEFAULT '', ""ProductCodeUser"" TEXT NULL, ""ProductName"" TEXT NOT NULL DEFAULT '', ""SupplierCode"" TEXT NULL, ""PrintQty"" INTEGER NOT NULL DEFAULT 0, ""PrintedQty"" INTEGER NOT NULL DEFAULT 0, ""PrintRemainQty"" INTEGER NOT NULL DEFAULT 0, ""FlagOffset"" TEXT NOT NULL DEFAULT '0', ""PrinterName"" TEXT NOT NULL DEFAULT '', ""TemplateCode"" TEXT NOT NULL DEFAULT '', ""SeqStart"" INTEGER NOT NULL DEFAULT 1, ""SeqEnd"" INTEGER NOT NULL DEFAULT 1, ""KeyPerJob"" INTEGER NOT NULL DEFAULT 7, ""Status"" TEXT NOT NULL DEFAULT 'READY', ""CreatedBy"" TEXT NULL, ""CreatedDTimeUTC"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstPrintOrderJobs_OrgId_PrintOrdNoSys"" ON ""MstPrintOrderJobs"" (""OrgId"", ""PrintOrdNoSys"");",

        @"CREATE TABLE IF NOT EXISTS ""PrintSpoolErrorLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""PrintOrdNo"" TEXT NOT NULL DEFAULT '', ""ErrorCode"" TEXT NOT NULL DEFAULT '', ""ErrorDetail"" TEXT NOT NULL DEFAULT '', ""ActionTaken"" TEXT NOT NULL DEFAULT 'REPRINT', ""ReprintFromSeq"" INTEGER NOT NULL DEFAULT 0, ""ReprintToSeq"" INTEGER NOT NULL DEFAULT 0, ""ResolvedFlag"" TEXT NOT NULL DEFAULT '0', ""CreatedDTimeUTC"" TEXT NULL, ""CreatedBy"" TEXT NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_PrintSpoolErrorLogs_OrgId_PrintOrdNo"" ON ""PrintSpoolErrorLogs"" (""OrgId"", ""PrintOrdNo"");",

        @"CREATE TABLE IF NOT EXISTS ""HoneywellScannerQcLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""PrintOrdNo"" TEXT NOT NULL DEFAULT '', ""ScannerPort1"" TEXT NOT NULL DEFAULT '', ""ScannerPort2"" TEXT NOT NULL DEFAULT '', ""QrIdScanned"" TEXT NOT NULL DEFAULT '', ""PinScanned"" TEXT NULL, ""ReadOk"" INTEGER NOT NULL DEFAULT 1, ""QcMessage"" TEXT NOT NULL DEFAULT '', ""AlarmTriggered"" INTEGER NOT NULL DEFAULT 0, ""ScannedDTimeUTC"" TEXT NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_HoneywellScannerQcLogs_OrgId_PrintOrdNo"" ON ""HoneywellScannerQcLogs"" (""OrgId"", ""PrintOrdNo"");",

        @"CREATE TABLE IF NOT EXISTS ""JobSyncWorkerStates"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""WorkerCode"" TEXT NOT NULL DEFAULT '', ""WorkerName"" TEXT NOT NULL DEFAULT '', ""Description"" TEXT NULL, ""TargetEndpoint"" TEXT NOT NULL DEFAULT '', ""IntervalSeconds"" INTEGER NOT NULL DEFAULT 60, ""IsEnabled"" INTEGER NOT NULL DEFAULT 1, ""Status"" TEXT NOT NULL DEFAULT 'IDLE', ""TotalRuns"" INTEGER NOT NULL DEFAULT 0, ""TotalRecordsSynced"" INTEGER NOT NULL DEFAULT 0, ""LastRunDTimeUTC"" TEXT NULL, ""NextRunDTimeUTC"" TEXT NULL, ""LastMessage"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_JobSyncWorkerStates_OrgId_WorkerCode"" ON ""JobSyncWorkerStates"" (""OrgId"", ""WorkerCode"");",

        @"CREATE TABLE IF NOT EXISTS ""JobSyncExecutionLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""WorkerCode"" TEXT NOT NULL DEFAULT '', ""RunNo"" TEXT NOT NULL DEFAULT '', ""BatchCount"" INTEGER NOT NULL DEFAULT 0, ""SuccessCount"" INTEGER NOT NULL DEFAULT 0, ""ErrorCount"" INTEGER NOT NULL DEFAULT 0, ""BlockChainTxHash"" TEXT NULL, ""ElasticIndex"" TEXT NULL, ""Status"" TEXT NOT NULL DEFAULT 'SUCCEEDED', ""Summary"" TEXT NULL, ""StartedDTimeUTC"" TEXT NULL, ""FinishedDTimeUTC"" TEXT NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_JobSyncExecutionLogs_OrgId_WorkerCode"" ON ""JobSyncExecutionLogs"" (""OrgId"", ""WorkerCode"");",

        @"CREATE TABLE IF NOT EXISTS ""MstParamConfigs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""NetworkID"" TEXT NULL, ""ParamCode"" TEXT NOT NULL DEFAULT '', ""ParamScope"" TEXT NOT NULL DEFAULT 'GLOBAL', ""ParamValue"" TEXT NOT NULL DEFAULT '', ""Description"" TEXT NULL, ""FlagActive"" TEXT NOT NULL DEFAULT '1', ""LogLUDTimeUTC"" TEXT NULL, ""LogLUBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstParamConfigs_OrgId_ParamCode_ParamScope"" ON ""MstParamConfigs"" (""OrgId"", ""ParamCode"", ""ParamScope"");",

        @"CREATE TABLE IF NOT EXISTS ""OrdOrderDLs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""TenantOrgId"" TEXT NOT NULL, ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL, ""OrderDLNoSys"" TEXT NOT NULL DEFAULT '', ""OrderNo"" TEXT NOT NULL DEFAULT '', ""OrderType"" TEXT NOT NULL DEFAULT 'DL', ""CustomerCodeSys"" TEXT NULL, ""CustomerCode"" TEXT NULL, ""CustomerName"" TEXT NULL, ""CustomerContactPhone"" TEXT NULL, ""CustomerAreaCode"" TEXT NULL, ""PrdPriceCode"" TEXT NULL, ""TotalValOrderAppr"" TEXT NOT NULL DEFAULT '0', ""TotalValOrderDc"" TEXT NOT NULL DEFAULT '0', ""TotalValReceivables"" TEXT NOT NULL DEFAULT '0', ""TotalValPmt"" TEXT NOT NULL DEFAULT '0', ""TotalValRemain"" TEXT NOT NULL DEFAULT '0', ""OrderStatus"" TEXT NOT NULL DEFAULT 'PENDING', ""InvoiceNo"" TEXT NULL, ""VoucherCode"" TEXT NULL, ""ShipperAddress"" TEXT NULL, ""RemarkDL"" TEXT NULL, ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL, ""LogLUDTimeUTC"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderDLs_TenantOrgId_OrderDLNoSys"" ON ""OrdOrderDLs"" (""TenantOrgId"", ""OrderDLNoSys"");",

        @"CREATE TABLE IF NOT EXISTS ""OrdOrderSOs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""TenantOrgId"" TEXT NOT NULL, ""OrgID"" TEXT NULL, ""NetworkID"" TEXT NULL, ""OrderSONoSys"" TEXT NOT NULL DEFAULT '', ""OrderNo"" TEXT NOT NULL DEFAULT '', ""OrderType"" TEXT NOT NULL DEFAULT 'SO', ""CustomerCode"" TEXT NULL, ""CustomerName"" TEXT NULL, ""PhoneNo"" TEXT NULL, ""AreaCode"" TEXT NULL, ""TotalValOrderAppr"" TEXT NOT NULL DEFAULT '0', ""TotalValOrderDc"" TEXT NOT NULL DEFAULT '0', ""TotalValReceivables"" TEXT NOT NULL DEFAULT '0', ""VoucherCode"" TEXT NULL, ""OrderStatus"" TEXT NOT NULL DEFAULT 'PENDING', ""Remark"" TEXT NULL, ""CreateDTimeUTC"" TEXT NULL, ""CreateBy"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderSOs_TenantOrgId_OrderSONoSys"" ON ""OrdOrderSOs"" (""TenantOrgId"", ""OrderSONoSys"");",

        @"CREATE TABLE IF NOT EXISTS ""ToolSupportExecLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""ToolCode"" TEXT NOT NULL DEFAULT '', ""ToolName"" TEXT NOT NULL DEFAULT '', ""TargetScope"" TEXT NULL, ""RangeStart"" TEXT NULL, ""RangeEnd"" TEXT NULL, ""AffectedCount"" INTEGER NOT NULL DEFAULT 0, ""Status"" TEXT NOT NULL DEFAULT 'SUCCEEDED', ""ResultSummary"" TEXT NULL, ""ExecutedBy"" TEXT NULL, ""ExecutedDTimeUTC"" TEXT NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_ToolSupportExecLogs_OrgId_ToolCode"" ON ""ToolSupportExecLogs"" (""OrgId"", ""ToolCode"");"
    ];

    private static string[] PostgresStatements() =>
    [
        @"CREATE TABLE IF NOT EXISTS ministamp.""EltsSyncManualJobs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""JobNo"" text NOT NULL DEFAULT '', ""NetworkID"" text NULL, ""MST"" text NULL, ""SyncScope"" text NOT NULL DEFAULT '', ""ActionType"" text NOT NULL DEFAULT '', ""RefNoSys"" text NULL, ""TargetIndex"" text NULL, ""Status"" text NOT NULL DEFAULT 'SYNCED', ""RecordsProcessed"" integer NOT NULL DEFAULT 0, ""WarningCount"" integer NOT NULL DEFAULT 0, ""ErrorCode"" text NULL, ""ErrorDetail"" text NULL, ""ExecutedDTimeUTC"" text NULL, ""ExecutedBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_EltsSyncManualJobs_OrgId_JobNo"" ON ministamp.""EltsSyncManualJobs"" (""OrgId"", ""JobNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""WrnWarningSyncEsLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""WarningNo"" text NOT NULL DEFAULT '', ""RefNoSys"" text NULL, ""TableCode"" text NULL, ""IndexName"" text NULL, ""WarningType"" text NOT NULL DEFAULT '', ""Message"" text NOT NULL DEFAULT '', ""WarningDTimeUTC"" text NULL, ""FlagResolved"" text NOT NULL DEFAULT '0', ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_WrnWarningSyncEsLogs_OrgId_WarningNo"" ON ministamp.""WrnWarningSyncEsLogs"" (""OrgId"", ""WarningNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstSvQueSyncs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""NetworkID"" text NULL, ""QueSyncNo"" text NOT NULL DEFAULT '', ""TableCode"" text NOT NULL DEFAULT '', ""RefNo"" text NULL, ""FlagSync"" text NOT NULL DEFAULT '0', ""FlagSyncBL"" text NOT NULL DEFAULT '0', ""RetryCount"" integer NOT NULL DEFAULT 0, ""PayloadSummary"" text NULL, ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstSvQueSyncs_OrgId_QueSyncNo"" ON ministamp.""MstSvQueSyncs"" (""OrgId"", ""QueSyncNo"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_MstSvQueSyncs_OrgId_TableCode_FlagSync"" ON ministamp.""MstSvQueSyncs"" (""OrgId"", ""TableCode"", ""FlagSync"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstSvQueSyncLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""NetworkID"" text NULL, ""QueSyncNo"" text NOT NULL DEFAULT '', ""TableCode"" text NOT NULL DEFAULT '', ""ErrorCode"" text NULL, ""ErrorDetail"" text NULL, ""FixSyncDTimeUTC"" text NULL, ""FixSyncNextDTimeUTC"" text NULL, ""QtyFix"" integer NOT NULL DEFAULT 0, ""FlagFixSuccess"" text NOT NULL DEFAULT '0', ""FixRQ"" text NULL, ""FixErrorCode"" text NULL, ""FixErrorDetail"" text NULL, ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_MstSvQueSyncLogs_OrgId_QueSyncNo"" ON ministamp.""MstSvQueSyncLogs"" (""OrgId"", ""QueSyncNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""InvInventoryManufacturedIDs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""TenantOrgId"" uuid NOT NULL, ""OrgID"" text NULL, ""NetworkID"" text NULL, ""IDNo"" text NOT NULL DEFAULT '', ""IManufacturedIDNo"" text NULL, ""BoxNo"" text NULL, ""LineCode"" text NULL, ""LineRootCode"" text NULL, ""ShiftCode"" text NULL, ""ProductionLotNo"" text NULL, ""RefNoLine"" text NULL, ""ProductCode"" text NULL, ""InvCode"" text NULL, ""ManufactureStartDTime"" text NULL, ""MobileSendDTime"" text NULL, ""MobileIndex"" integer NOT NULL DEFAULT 0, ""MobileScanDTime"" text NULL, ""FlagMap"" text NOT NULL DEFAULT '0', ""FlagCompleted"" text NOT NULL DEFAULT '0', ""FlagBroken"" text NOT NULL DEFAULT '0', ""BrokenReason"" text NULL, ""PositionCode"" text NULL, ""PositionActive"" text NOT NULL DEFAULT '1', ""MapDTimeUTC"" text NULL, ""MapBy"" text NULL, ""CompleteDTimeUTC"" text NULL, ""CompleteBy"" text NULL, ""CreateDTimeUTC"" text NULL, ""CreateBy"" text NULL, ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_InvInventoryManufacturedIDs_TenantOrgId_IDNo"" ON ministamp.""InvInventoryManufacturedIDs"" (""TenantOrgId"", ""IDNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""DvpPackBlockSamePrds"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""TenantOrgId"" uuid NOT NULL, ""OrgID"" text NULL, ""NetworkID"" text NULL, ""BlockNo"" text NOT NULL DEFAULT '', ""BlockType"" text NOT NULL DEFAULT 'SAME_PRD', ""ProductCode"" text NULL, ""ProductName"" text NULL, ""Qty"" numeric NOT NULL DEFAULT 0, ""QtySerial"" integer NOT NULL DEFAULT 0, ""IF_InvInNo"" text NULL, ""IF_InvOutNo"" text NULL, ""InvCode"" text NULL, ""InvLocalCode"" text NULL, ""LotNo"" text NULL, ""BoxNo"" text NULL, ""SampleIdNo"" text NULL, ""BlockPX1"" text NULL, ""BlockPX2"" text NULL, ""BlockPY1"" text NULL, ""BlockPY2"" text NULL, ""FlagActive"" text NOT NULL DEFAULT '1', ""Remark"" text NULL, ""CreateDTime"" text NULL, ""CreateBy"" text NULL, ""LogLUDTime"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_DvpPackBlockSamePrds_TenantOrgId_BlockNo"" ON ministamp.""DvpPackBlockSamePrds"" (""TenantOrgId"", ""BlockNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstIssueVouchers"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""TenantOrgId"" uuid NOT NULL, ""OrgID"" text NULL, ""NetworkID"" text NULL, ""IssueCodeSys"" text NOT NULL DEFAULT '', ""IssueCode"" text NOT NULL DEFAULT '', ""IssueName"" text NOT NULL DEFAULT '', ""EffDateStart"" text NULL, ""EffDateEnd"" text NULL, ""QtyVoucher"" integer NOT NULL DEFAULT 0, ""QtyUsed"" integer NOT NULL DEFAULT 0, ""QtyDateUse"" integer NOT NULL DEFAULT 30, ""FlagActive"" text NOT NULL DEFAULT '1', ""FavorType"" text NOT NULL DEFAULT 'DISCOUNT', ""IssueForm"" text NOT NULL DEFAULT 'GIVE', ""FlagConditionUsePrd"" text NOT NULL DEFAULT '1', ""FlagScopeBranch"" text NOT NULL DEFAULT '1', ""FlagScopeOrderCreate"" text NOT NULL DEFAULT '1', ""FlagScopeCusType"" text NOT NULL DEFAULT '1', ""ValIssue"" numeric NOT NULL DEFAULT 0, ""ValUPDc"" numeric NOT NULL DEFAULT 0, ""ValUPRateDc"" numeric NOT NULL DEFAULT 0, ""MinOrderVal"" numeric NOT NULL DEFAULT 0, ""Status"" text NOT NULL DEFAULT 'ISSUED', ""Remark"" text NULL, ""CreateDTimeUTC"" text NULL, ""CreateBy"" text NULL, ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstIssueVouchers_TenantOrgId_IssueCodeSys"" ON ministamp.""MstIssueVouchers"" (""TenantOrgId"", ""IssueCodeSys"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstVoucherRedemptions"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""IssueCodeSys"" text NOT NULL DEFAULT '', ""VoucherCode"" text NOT NULL DEFAULT '', ""CustomerCode"" text NULL, ""OrderNo"" text NULL, ""DiscountApplied"" numeric NOT NULL DEFAULT 0, ""Status"" text NOT NULL DEFAULT 'ISSUED', ""RedeemedDTimeUTC"" text NULL, ""RedeemedBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstVoucherRedemptions_OrgId_VoucherCode"" ON ministamp.""MstVoucherRedemptions"" (""OrgId"", ""VoucherCode"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstPrintOrderJobs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""PrintOrdNoSys"" text NOT NULL DEFAULT '', ""PrintOrdNo"" text NOT NULL DEFAULT '', ""OrderPDNo"" text NULL, ""ProductCode"" text NOT NULL DEFAULT '', ""ProductCodeUser"" text NULL, ""ProductName"" text NOT NULL DEFAULT '', ""SupplierCode"" text NULL, ""PrintQty"" integer NOT NULL DEFAULT 0, ""PrintedQty"" integer NOT NULL DEFAULT 0, ""PrintRemainQty"" integer NOT NULL DEFAULT 0, ""FlagOffset"" text NOT NULL DEFAULT '0', ""PrinterName"" text NOT NULL DEFAULT '', ""TemplateCode"" text NOT NULL DEFAULT '', ""SeqStart"" integer NOT NULL DEFAULT 1, ""SeqEnd"" integer NOT NULL DEFAULT 1, ""KeyPerJob"" integer NOT NULL DEFAULT 7, ""Status"" text NOT NULL DEFAULT 'READY', ""CreatedBy"" text NULL, ""CreatedDTimeUTC"" text NULL, ""LogLUDTimeUTC"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstPrintOrderJobs_OrgId_PrintOrdNoSys"" ON ministamp.""MstPrintOrderJobs"" (""OrgId"", ""PrintOrdNoSys"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""PrintSpoolErrorLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""PrintOrdNo"" text NOT NULL DEFAULT '', ""ErrorCode"" text NOT NULL DEFAULT '', ""ErrorDetail"" text NOT NULL DEFAULT '', ""ActionTaken"" text NOT NULL DEFAULT 'REPRINT', ""ReprintFromSeq"" integer NOT NULL DEFAULT 0, ""ReprintToSeq"" integer NOT NULL DEFAULT 0, ""ResolvedFlag"" text NOT NULL DEFAULT '0', ""CreatedDTimeUTC"" text NULL, ""CreatedBy"" text NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_PrintSpoolErrorLogs_OrgId_PrintOrdNo"" ON ministamp.""PrintSpoolErrorLogs"" (""OrgId"", ""PrintOrdNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""HoneywellScannerQcLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""PrintOrdNo"" text NOT NULL DEFAULT '', ""ScannerPort1"" text NOT NULL DEFAULT '', ""ScannerPort2"" text NOT NULL DEFAULT '', ""QrIdScanned"" text NOT NULL DEFAULT '', ""PinScanned"" text NULL, ""ReadOk"" boolean NOT NULL DEFAULT true, ""QcMessage"" text NOT NULL DEFAULT '', ""AlarmTriggered"" boolean NOT NULL DEFAULT false, ""ScannedDTimeUTC"" text NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_HoneywellScannerQcLogs_OrgId_PrintOrdNo"" ON ministamp.""HoneywellScannerQcLogs"" (""OrgId"", ""PrintOrdNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""JobSyncWorkerStates"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""WorkerCode"" text NOT NULL DEFAULT '', ""WorkerName"" text NOT NULL DEFAULT '', ""Description"" text NULL, ""TargetEndpoint"" text NOT NULL DEFAULT '', ""IntervalSeconds"" integer NOT NULL DEFAULT 60, ""IsEnabled"" boolean NOT NULL DEFAULT true, ""Status"" text NOT NULL DEFAULT 'IDLE', ""TotalRuns"" integer NOT NULL DEFAULT 0, ""TotalRecordsSynced"" integer NOT NULL DEFAULT 0, ""LastRunDTimeUTC"" text NULL, ""NextRunDTimeUTC"" text NULL, ""LastMessage"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_JobSyncWorkerStates_OrgId_WorkerCode"" ON ministamp.""JobSyncWorkerStates"" (""OrgId"", ""WorkerCode"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""JobSyncExecutionLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""WorkerCode"" text NOT NULL DEFAULT '', ""RunNo"" text NOT NULL DEFAULT '', ""BatchCount"" integer NOT NULL DEFAULT 0, ""SuccessCount"" integer NOT NULL DEFAULT 0, ""ErrorCount"" integer NOT NULL DEFAULT 0, ""BlockChainTxHash"" text NULL, ""ElasticIndex"" text NULL, ""Status"" text NOT NULL DEFAULT 'SUCCEEDED', ""Summary"" text NULL, ""StartedDTimeUTC"" text NULL, ""FinishedDTimeUTC"" text NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_JobSyncExecutionLogs_OrgId_WorkerCode"" ON ministamp.""JobSyncExecutionLogs"" (""OrgId"", ""WorkerCode"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""MstParamConfigs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""NetworkID"" text NULL, ""ParamCode"" text NOT NULL DEFAULT '', ""ParamScope"" text NOT NULL DEFAULT 'GLOBAL', ""ParamValue"" text NOT NULL DEFAULT '', ""Description"" text NULL, ""FlagActive"" text NOT NULL DEFAULT '1', ""LogLUDTimeUTC"" text NULL, ""LogLUBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_MstParamConfigs_OrgId_ParamCode_ParamScope"" ON ministamp.""MstParamConfigs"" (""OrgId"", ""ParamCode"", ""ParamScope"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""OrdOrderDLs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""TenantOrgId"" uuid NOT NULL, ""OrgID"" text NULL, ""NetworkID"" text NULL, ""OrderDLNoSys"" text NOT NULL DEFAULT '', ""OrderNo"" text NOT NULL DEFAULT '', ""OrderType"" text NOT NULL DEFAULT 'DL', ""CustomerCodeSys"" text NULL, ""CustomerCode"" text NULL, ""CustomerName"" text NULL, ""CustomerContactPhone"" text NULL, ""CustomerAreaCode"" text NULL, ""PrdPriceCode"" text NULL, ""TotalValOrderAppr"" numeric NOT NULL DEFAULT 0, ""TotalValOrderDc"" numeric NOT NULL DEFAULT 0, ""TotalValReceivables"" numeric NOT NULL DEFAULT 0, ""TotalValPmt"" numeric NOT NULL DEFAULT 0, ""TotalValRemain"" numeric NOT NULL DEFAULT 0, ""OrderStatus"" text NOT NULL DEFAULT 'PENDING', ""InvoiceNo"" text NULL, ""VoucherCode"" text NULL, ""ShipperAddress"" text NULL, ""RemarkDL"" text NULL, ""CreateDTimeUTC"" text NULL, ""CreateBy"" text NULL, ""LogLUDTimeUTC"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderDLs_TenantOrgId_OrderDLNoSys"" ON ministamp.""OrdOrderDLs"" (""TenantOrgId"", ""OrderDLNoSys"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""OrdOrderSOs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""TenantOrgId"" uuid NOT NULL, ""OrgID"" text NULL, ""NetworkID"" text NULL, ""OrderSONoSys"" text NOT NULL DEFAULT '', ""OrderNo"" text NOT NULL DEFAULT '', ""OrderType"" text NOT NULL DEFAULT 'SO', ""CustomerCode"" text NULL, ""CustomerName"" text NULL, ""PhoneNo"" text NULL, ""AreaCode"" text NULL, ""TotalValOrderAppr"" numeric NOT NULL DEFAULT 0, ""TotalValOrderDc"" numeric NOT NULL DEFAULT 0, ""TotalValReceivables"" numeric NOT NULL DEFAULT 0, ""VoucherCode"" text NULL, ""OrderStatus"" text NOT NULL DEFAULT 'PENDING', ""Remark"" text NULL, ""CreateDTimeUTC"" text NULL, ""CreateBy"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_OrdOrderSOs_TenantOrgId_OrderSONoSys"" ON ministamp.""OrdOrderSOs"" (""TenantOrgId"", ""OrderSONoSys"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""ToolSupportExecLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""ToolCode"" text NOT NULL DEFAULT '', ""ToolName"" text NOT NULL DEFAULT '', ""TargetScope"" text NULL, ""RangeStart"" text NULL, ""RangeEnd"" text NULL, ""AffectedCount"" integer NOT NULL DEFAULT 0, ""Status"" text NOT NULL DEFAULT 'SUCCEEDED', ""ResultSummary"" text NULL, ""ExecutedBy"" text NULL, ""ExecutedDTimeUTC"" text NULL);",
        @"CREATE INDEX IF NOT EXISTS ""IX_ToolSupportExecLogs_OrgId_ToolCode"" ON ministamp.""ToolSupportExecLogs"" (""OrgId"", ""ToolCode"");"
    ];
}

public static class InBrandGapSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var today = DateTime.Today.ToString("yyyy-MM-dd");

        if (!await db.MstPrintOrderJobs.AnyAsync())
        {
            db.MstPrintOrderJobs.AddRange(
                new MstPrintOrderJob
                {
                    PrintOrdNoSys = "PIN.SYS.2026.001", PrintOrdNo = "LENH-IN-2601", OrderPDNo = "SX-2026-001",
                    ProductCode = "PRD.SP001", ProductCodeUser = "SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                    SupplierCode = "NCC.TEMQR.01", PrintQty = 700, PrintedQty = 490, PrintRemainQty = 210,
                    FlagOffset = "0", PrinterName = "Honeywell PX940 (203dpi)", TemplateCode = "TEM40X30.ZPL",
                    SeqStart = 1, SeqEnd = 700, KeyPerJob = 7, Status = "PRINTING", CreatedBy = "seed", CreatedDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc
                },
                new MstPrintOrderJob
                {
                    PrintOrdNoSys = "PIN.SYS.2026.002", PrintOrdNo = "LENH-IN-2602", OrderPDNo = "SX-2026-002",
                    ProductCode = "PRD.SP003", ProductCodeUser = "SP003", ProductName = "Máy lọc nước Karofi",
                    SupplierCode = "NCC.TEMQR.01", PrintQty = 350, PrintedQty = 350, PrintRemainQty = 0,
                    FlagOffset = "0", PrinterName = "Honeywell PM45 (300dpi)", TemplateCode = "TEM50X30.ZPL",
                    SeqStart = 701, SeqEnd = 1050, KeyPerJob = 7, Status = "COMPLETED", CreatedBy = "seed", CreatedDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc
                },
                new MstPrintOrderJob
                {
                    PrintOrdNoSys = "PIN.SYS.2026.003", PrintOrdNo = "LENH-IN-BU-03", OrderPDNo = "SX-2026-001",
                    ProductCode = "PRD.SP002", ProductCodeUser = "SP002", ProductName = "Rượu vang Đà Lạt 750ml",
                    SupplierCode = "NCC.TEMQR.02", PrintQty = 70, PrintedQty = 21, PrintRemainQty = 49,
                    FlagOffset = "1", PrinterName = "Honeywell PX940 (203dpi)", TemplateCode = "TEM30X20.ZPL",
                    SeqStart = 1051, SeqEnd = 1120, KeyPerJob = 7, Status = "READY", CreatedBy = "seed", CreatedDTimeUTC = nowUtc, LogLUDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        if (!await db.PrintSpoolErrorLogs.AnyAsync())
        {
            db.PrintSpoolErrorLogs.AddRange(
                new PrintSpoolErrorLog
                {
                    PrintOrdNo = "LENH-IN-2601", ErrorCode = "ERR_SCAN_DUAL",
                    ErrorDetail = "Máy quét Honeywell Port 2 không đọc được QR tem thứ 145 (nhòe mực nhiệt)",
                    ActionTaken = "REPRINT", ReprintFromSeq = 141, ReprintToSeq = 147, ResolvedFlag = "1", CreatedDTimeUTC = nowUtc, CreatedBy = "operator01"
                },
                new PrintSpoolErrorLog
                {
                    PrintOrdNo = "LENH-IN-BU-03", ErrorCode = "ERR_PAPER_JAM",
                    ErrorDetail = "Kẹt cuộn decal phủ cào tại đầu in nhiệt Honeywell PX940",
                    ActionTaken = "PAUSE_SPOOLER", ReprintFromSeq = 1072, ReprintToSeq = 1078, ResolvedFlag = "0", CreatedDTimeUTC = nowUtc, CreatedBy = "operator01"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.HoneywellScannerQcLogs.AnyAsync())
        {
            var sampleQr = await db.Stamps.OrderBy(s => s.Id).Select(s => new { s.QrId, s.Pin }).FirstOrDefaultAsync();
            db.HoneywellScannerQcLogs.AddRange(
                new HoneywellScannerQcLog
                {
                    PrintOrdNo = "LENH-IN-2601", ScannerPort1 = "COM3 · Honeywell 1950g", ScannerPort2 = "COM4 · Honeywell HF600",
                    QrIdScanned = sampleQr?.QrId ?? "QR-SEED-0001", PinScanned = sampleQr?.Pin ?? "123456",
                    ReadOk = true, QcMessage = "Đọc khớp 2 đầu quét QR + PIN phủ cào", AlarmTriggered = false, ScannedDTimeUTC = nowUtc
                },
                new HoneywellScannerQcLog
                {
                    PrintOrdNo = "LENH-IN-2601", ScannerPort1 = "COM3 · Honeywell 1950g", ScannerPort2 = "COM4 · Honeywell HF600",
                    QrIdScanned = "QR-DAMAGED-145", PinScanned = "000000",
                    ReadOk = false, QcMessage = "Cảnh báo QC: Đầu đọc 2 không nhận mã QR — đã tạm dừng cuộn in", AlarmTriggered = true, ScannedDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        if (!await db.MstSvQueSyncs.AnyAsync())
        {
            db.MstSvQueSyncs.AddRange(
                new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-2026-0001", TableCode = "Event_Event", RefNo = "EVT-2026-001", FlagSync = "0", FlagSyncBL = "0", RetryCount = 0, PayloadSummary = "Sự kiện sản xuất lô L2026-001 (SP001)", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-2026-0002", TableCode = "Event_VerifiedIDInOut", RefNo = "PXK20260001", FlagSync = "0", FlagSyncBL = "0", RetryCount = 0, PayloadSummary = "Sự kiện xuất kho 40 bao NPK Lâm Thao", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-2026-0003", TableCode = "InventoryGenBox", RefNo = "BOX-2026-001", FlagSync = "1", FlagSyncBL = "0", RetryCount = 0, PayloadSummary = "Đồng bộ thùng tem QR BOX-2026-001", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-2026-0004", TableCode = "Mst_CTE", RefNo = "CTE.XUATKHO", FlagSync = "1", FlagSyncBL = "1", RetryCount = 0, PayloadSummary = "Danh mục CTE Xuất kho phân phối", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstSvQueSync { NetworkID = "NET001", QueSyncNo = "QS-2026-0005", TableCode = "Rpt_InvVerifiedIDForSearch", RefNo = "LOTSEED01", FlagSync = "0", FlagSyncBL = "1", RetryCount = 1, PayloadSummary = "Chỉ mục tra cứu tem xác thực LOTSEED01", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstSvQueSyncLogs.AnyAsync())
        {
            db.MstSvQueSyncLogs.Add(new MstSvQueSyncLog
            {
                NetworkID = "NET001", QueSyncNo = "QS-2026-0005", TableCode = "Rpt_InvVerifiedIDForSearch",
                ErrorCode = "ES_TIMEOUT_RETRY", ErrorDetail = "Đợi xác nhận commit shard Elasticsearch trong phiên trước",
                FixSyncDTimeUTC = nowUtc, QtyFix = 1, FlagFixSuccess = "1", FixRQ = "{\"requeue\":true}", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.JobSyncWorkerStates.AnyAsync())
        {
            db.JobSyncWorkerStates.AddRange(
                new JobSyncWorkerState
                {
                    WorkerCode = "JobSync_EtemNNToBlockChain", WorkerName = "Đồng bộ Truy xuất eTem lên Blockchain",
                    Description = "Đóng gói Event_Event, Mst_CTE/KDE, Mst_GLN và neo hash giao dịch lên sổ cái Blockchain",
                    TargetEndpoint = "ledger://ministamp-bc/api/SaveLog", IntervalSeconds = 120, IsEnabled = true, Status = "SUCCEEDED",
                    TotalRuns = 12, TotalRecordsSynced = 148, LastRunDTimeUTC = nowUtc, NextRunDTimeUTC = DateTime.UtcNow.AddSeconds(120).ToString("yyyy-MM-dd HH:mm:ss"),
                    LastMessage = "Đã neo block mới thành công"
                },
                new JobSyncWorkerState
                {
                    WorkerCode = "JobSync_EtemNNToElasticSearch", WorkerName = "Đồng bộ Chỉ mục Tìm kiếm Elasticsearch (ELTS)",
                    Description = "Đẩy dữ liệu tem xác thực, hộp/thùng QR và phiếu xuất kho sang chỉ mục tra cứu nhanh ELTS",
                    TargetEndpoint = "elts://inbrand-etem-v2/_bulk", IntervalSeconds = 90, IsEnabled = true, Status = "SUCCEEDED",
                    TotalRuns = 18, TotalRecordsSynced = 420, LastRunDTimeUTC = nowUtc, NextRunDTimeUTC = DateTime.UtcNow.AddSeconds(90).ToString("yyyy-MM-dd HH:mm:ss"),
                    LastMessage = "Đã cập nhật 420 bản ghi chỉ mục ELTS"
                },
                new JobSyncWorkerState
                {
                    WorkerCode = "JobTaoSuKienXuatKho", WorkerName = "Worker Tự động Tạo Sự kiện Xuất kho",
                    Description = "Quét phiếu xuất kho đã duyệt (InvF_InventoryOut) và sinh sự kiện truy xuất Event_Event (CTE.XUATKHO)",
                    TargetEndpoint = "internal://api/v1/events", IntervalSeconds = 120, IsEnabled = true, Status = "SUCCEEDED",
                    TotalRuns = 9, TotalRecordsSynced = 36, LastRunDTimeUTC = nowUtc, NextRunDTimeUTC = DateTime.UtcNow.AddSeconds(120).ToString("yyyy-MM-dd HH:mm:ss"),
                    LastMessage = "Sẵn sàng quét phiếu xuất kho mới"
                });
            await db.SaveChangesAsync();
        }

        if (!await db.JobSyncExecutionLogs.AnyAsync())
        {
            db.JobSyncExecutionLogs.AddRange(
                new JobSyncExecutionLog
                {
                    WorkerCode = "JobSync_EtemNNToBlockChain", RunNo = "RUN-BC-001", BatchCount = 12, SuccessCount = 12, ErrorCount = 0,
                    BlockChainTxHash = "0x9f8a4c2e107b5d3f881a0c4e291d7a65c1b288e3", ElasticIndex = "bc-ledger-v1",
                    Status = "SUCCEEDED", Summary = "Neo 12 sự kiện truy xuất lên Blockchain", StartedDTimeUTC = nowUtc, FinishedDTimeUTC = nowUtc
                },
                new JobSyncExecutionLog
                {
                    WorkerCode = "JobSync_EtemNNToElasticSearch", RunNo = "RUN-ES-001", BatchCount = 30, SuccessCount = 30, ErrorCount = 0,
                    ElasticIndex = "inbrand-etem-v2", Status = "SUCCEEDED", Summary = "Đồng bộ 30 tem QR sang ELTS", StartedDTimeUTC = nowUtc, FinishedDTimeUTC = nowUtc
                },
                new JobSyncExecutionLog
                {
                    WorkerCode = "JobTaoSuKienXuatKho", RunNo = "RUN-XK-001", BatchCount = 3, SuccessCount = 3, ErrorCount = 0,
                    Status = "SUCCEEDED", Summary = "Sinh sự kiện xuất kho cho PXK20260001..0003", StartedDTimeUTC = nowUtc, FinishedDTimeUTC = nowUtc
                });
            await db.SaveChangesAsync();
        }

        if (!await db.EltsSyncManualJobs.AnyAsync())
        {
            db.EltsSyncManualJobs.AddRange(
                new EltsSyncManualJob { JobNo = "ELTS-2026-001", NetworkID = "NET001", MST = "0106881234", SyncScope = "Rpt_Inv_InventoryVerifiedIDForSearch", ActionType = "SyncToELTS", RefNoSys = "LOTSEED01", TargetIndex = "inbrand-verified-id", Status = "SYNCED", RecordsProcessed = 30, WarningCount = 0, ExecutedDTimeUTC = nowUtc, ExecutedBy = "seed" },
                new EltsSyncManualJob { JobNo = "ELTS-2026-002", NetworkID = "NET001", MST = "0106881234", SyncScope = "Event_Event", ActionType = "MigrateToES", RefNoSys = "PXK20260001", TargetIndex = "inbrand-events", Status = "SYNCED", RecordsProcessed = 8, WarningCount = 0, ExecutedDTimeUTC = nowUtc, ExecutedBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.WrnWarningSyncEsLogs.AnyAsync())
        {
            db.WrnWarningSyncEsLogs.Add(new WrnWarningSyncEs
            {
                WarningNo = "WRN-ES-2601", RefNoSys = "LOTSEED01", TableCode = "Inv_InventoryGenID", IndexName = "inbrand-verified-id",
                WarningType = "INDEX_LAG", Message = "Độ trễ đồng bộ chỉ mục 1.8 giây — đã tự động bù lại", WarningDTimeUTC = nowUtc, FlagResolved = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.InvInventoryManufacturedIDs.AnyAsync())
        {
            db.InvInventoryManufacturedIDs.AddRange(
                new InvInventoryManufacturedID { OrgID = "ORG001", NetworkID = "NET001", IDNo = "MFG-2026-0001", IManufacturedIDNo = "LOTSEED01", BoxNo = "BOX-2026-001", LineCode = "LINE-01", LineRootCode = "LINE-ROOT-HN", ShiftCode = "CA1", ProductionLotNo = "L2026-001", RefNoLine = "RL-01", ProductCode = "PRD.SP001", InvCode = "KHO.HN.A01", ManufactureStartDTime = nowUtc, MobileIndex = 1, FlagMap = "1", FlagCompleted = "1", FlagBroken = "0", PositionCode = "POS-A01", PositionActive = "1", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvInventoryManufacturedID { OrgID = "ORG001", NetworkID = "NET001", IDNo = "MFG-2026-0002", IManufacturedIDNo = "LOTSEED01", BoxNo = "BOX-2026-001", LineCode = "LINE-01", LineRootCode = "LINE-ROOT-HN", ShiftCode = "CA1", ProductionLotNo = "L2026-001", RefNoLine = "RL-01", ProductCode = "PRD.SP001", InvCode = "KHO.HN.A01", ManufactureStartDTime = nowUtc, MobileIndex = 2, FlagMap = "1", FlagCompleted = "0", FlagBroken = "0", PositionCode = "POS-A02", PositionActive = "1", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new InvInventoryManufacturedID { OrgID = "ORG001", NetworkID = "NET001", IDNo = "MFG-2026-0003", IManufacturedIDNo = "LOTSEED01", BoxNo = "BOX-2026-002", LineCode = "LINE-02", LineRootCode = "LINE-ROOT-HN", ShiftCode = "CA2", ProductionLotNo = "L2026-002", RefNoLine = "RL-02", ProductCode = "PRD.SP003", InvCode = "KHO.HN.B02", ManufactureStartDTime = nowUtc, MobileIndex = 1, FlagMap = "0", FlagCompleted = "0", FlagBroken = "1", BrokenReason = "Tem rách khi dán dây chuyền 2", PositionCode = "POS-B01", PositionActive = "1", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.DvpPackBlockSamePrds.AnyAsync())
        {
            db.DvpPackBlockSamePrds.AddRange(
                new DvpPackBlockSamePrd { OrgID = "ORG001", NetworkID = "NET001", BlockNo = "BLK-SAME-001", BlockType = "SAME_PRD", ProductCode = "PRD.SP001", ProductName = "Phân bón NPK Lâm Thao 20kg", Qty = 20, QtySerial = 20, IF_InvInNo = "PNK20260001", IF_InvOutNo = "PXK20260001", InvCode = "KHO.HN.A01", InvLocalCode = "KE-A01-T1", LotNo = "L2026-001", BoxNo = "BOX-2026-001", SampleIdNo = "MFG-2026-0001", BlockPX1 = "0", BlockPX2 = "4", BlockPY1 = "0", BlockPY2 = "5", FlagActive = "1", Remark = "Kiện đồng nhất 20 bao NPK", CreateDTime = nowUtc, CreateBy = "seed", LogLUDTime = nowUtc, LogLUBy = "seed" },
                new DvpPackBlockSamePrd { OrgID = "ORG001", NetworkID = "NET001", BlockNo = "BLK-MIX-002", BlockType = "MIX_PRD", ProductCode = "PRD.SP003", ProductName = "Máy lọc nước Karofi", Qty = 5, QtySerial = 5, IF_InvInNo = "PNK20260002", IF_InvOutNo = "PXK20260001", InvCode = "KHO.HN.B02", InvLocalCode = "KE-B02-01", LotNo = "LOT-KAROFI-2026", BoxNo = "BOX-2026-002", SampleIdNo = "MFG-2026-0003", BlockPX1 = "0", BlockPX2 = "5", BlockPY1 = "0", BlockPY2 = "1", FlagActive = "1", Remark = "Block hỗn hợp kèm phụ kiện", CreateDTime = nowUtc, CreateBy = "seed", LogLUDTime = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstParamConfigs.AnyAsync())
        {
            db.MstParamConfigs.AddRange(
                new MstParamConfig { NetworkID = "NET001", ParamCode = "INBRAND_MSTSV_URL", ParamScope = "GLOBAL", ParamValue = "https://ministamp-adcz.onrender.com/api/v1", Description = "Endpoint chuẩn máy chủ VinaCore Mobile", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstParamConfig { NetworkID = "NET001", ParamCode = "INBRAND_MOBILE_APP_VER", ParamScope = "GLOBAL", ParamValue = "4.2.0", Description = "Phiên bản tối thiểu app InBrand Mobile", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstParamConfig { NetworkID = "NET001", ParamCode = "MAX_VOUCHER_PER_ORDER", ParamScope = "PRIVATE", ParamValue = "2", Description = "Số voucher tối đa trên một đơn hàng đại lý", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstParamConfig { NetworkID = "NET001", ParamCode = "ENABLE_GPS_ANTI_FRAUD", ParamScope = "GLOBAL", ParamValue = "1", Description = "Bật kiểm tra tọa độ GPS chống lấn vùng", FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstIssueVouchers.AnyAsync())
        {
            db.MstIssueVouchers.AddRange(
                new MstIssueVoucher { OrgID = "ORG001", NetworkID = "NET001", IssueCodeSys = "VCH.SYS.2601", IssueCode = "TET2026", IssueName = "Đợt phát hành Voucher Đại lý Q1/2026", EffDateStart = today, EffDateEnd = DateTime.Today.AddMonths(3).ToString("yyyy-MM-dd"), QtyVoucher = 500, QtyUsed = 12, QtyDateUse = 90, FlagActive = "1", FavorType = "DISCOUNT", IssueForm = "GIVE", ValIssue = 200000m, ValUPDc = 200000m, ValUPRateDc = 0m, MinOrderVal = 2000000m, Status = "ISSUED", Remark = "Áp dụng cho đơn đặt hàng đại lý từ 2 triệu đ", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
                new MstIssueVoucher { OrgID = "ORG001", NetworkID = "NET001", IssueCodeSys = "VCH.SYS.2602", IssueCode = "FREESHIP26", IssueName = "Miễn phí vận chuyển Đơn hàng Mobile App", EffDateStart = today, EffDateEnd = DateTime.Today.AddMonths(6).ToString("yyyy-MM-dd"), QtyVoucher = 300, QtyUsed = 5, QtyDateUse = 60, FlagActive = "1", FavorType = "FREESHIP", IssueForm = "GIVE", ValIssue = 150000m, ValUPDc = 150000m, ValUPRateDc = 0m, MinOrderVal = 1000000m, Status = "ISSUED", Remark = "Ưu đãi đặt hàng qua app InBrand Mobile", CreateDTimeUTC = nowUtc, CreateBy = "seed", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" });
            await db.SaveChangesAsync();
        }

        if (!await db.MstVoucherRedemptions.AnyAsync())
        {
            db.MstVoucherRedemptions.AddRange(
                new MstVoucherRedemption { IssueCodeSys = "VCH.SYS.2601", VoucherCode = "TET2026-0001", CustomerCode = "KH001", OrderNo = "ORD-DL-2601", DiscountApplied = 200000m, Status = "REDEEMED", RedeemedDTimeUTC = nowUtc, RedeemedBy = "mobile-app" },
                new MstVoucherRedemption { IssueCodeSys = "VCH.SYS.2602", VoucherCode = "FREESHIP26-0001", CustomerCode = "KH002", OrderNo = "ORD-SO-2601", DiscountApplied = 150000m, Status = "REDEEMED", RedeemedDTimeUTC = nowUtc, RedeemedBy = "mobile-app" });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdOrderDLs.AnyAsync())
        {
            db.OrdOrderDLs.AddRange(
                new OrdOrderDL { OrgID = "ORG001", NetworkID = "NET001", OrderDLNoSys = "ORDDL.SYS.2601", OrderNo = "ORD-DL-2601", OrderType = "DL", CustomerCodeSys = "CTMSYS.KH001", CustomerCode = "KH001", CustomerName = "Công ty TNHH Phân phối Minh Phát", CustomerContactPhone = "0912345678", CustomerAreaCode = "MB", PrdPriceCode = "BG.DAILY.2026", TotalValOrderAppr = 10600000m, TotalValOrderDc = 200000m, TotalValReceivables = 10400000m, TotalValPmt = 10400000m, TotalValRemain = 0m, OrderStatus = "APPROVED", InvoiceNo = "0000158", VoucherCode = "TET2026-0001", ShipperAddress = "18 Trần Thái Tông, Cầu Giấy, Hà Nội", RemarkDL = "Đơn đặt hàng đại lý cấp 1 qua Mobile App", CreateDTimeUTC = nowUtc, CreateBy = "mobile-app", LogLUDTimeUTC = nowUtc },
                new OrdOrderDL { OrgID = "ORG001", NetworkID = "NET001", OrderDLNoSys = "ORDDL.SYS.2602", OrderNo = "ORD-DL-2602", OrderType = "DL", CustomerCodeSys = "CTMSYS.KH002", CustomerCode = "KH002", CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình", CustomerContactPhone = "0988776655", CustomerAreaCode = "MB", PrdPriceCode = "BG.DAILY.2026", TotalValOrderAppr = 5300000m, TotalValOrderDc = 0m, TotalValReceivables = 5300000m, TotalValPmt = 0m, TotalValRemain = 5300000m, OrderStatus = "PENDING", ShipperAddress = "45 Cù Chính Lan, TP Hòa Bình", RemarkDL = "Chờ duyệt xuất kho", CreateDTimeUTC = nowUtc, CreateBy = "mobile-app", LogLUDTimeUTC = nowUtc });
            await db.SaveChangesAsync();
        }

        if (!await db.OrdOrderSOs.AnyAsync())
        {
            db.OrdOrderSOs.AddRange(
                new OrdOrderSO { OrgID = "ORG001", NetworkID = "NET001", OrderSONoSys = "ORDSO.SYS.2601", OrderNo = "ORD-SO-2601", OrderType = "SO", CustomerCode = "KH002", CustomerName = "Đại lý Vật tư Nông nghiệp Hòa Bình", PhoneNo = "0988776655", AreaCode = "MB", TotalValOrderAppr = 4440000m, TotalValOrderDc = 150000m, TotalValReceivables = 4290000m, VoucherCode = "FREESHIP26-0001", OrderStatus = "APPROVED", Remark = "Đơn bán hàng SO InBrandApp", CreateDTimeUTC = nowUtc, CreateBy = "mobile-app" },
                new OrdOrderSO { OrgID = "ORG001", NetworkID = "NET001", OrderSONoSys = "ORDSO.SYS.2602", OrderNo = "ORD-SO-2602", OrderType = "SO_ENDUSER", CustomerCode = "KH003", CustomerName = "Phạm Thị Thu Hương", PhoneNo = "0903456789", AreaCode = "MN", TotalValOrderAppr = 5890000m, TotalValOrderDc = 0m, TotalValReceivables = 5890000m, OrderStatus = "PENDING", Remark = "Đơn người tiêu dùng cuối EndUser", CreateDTimeUTC = nowUtc, CreateBy = "mobile-app" });
            await db.SaveChangesAsync();
        }

        if (!await db.ToolSupportExecLogs.AnyAsync())
        {
            db.ToolSupportExecLogs.Add(new ToolSupportExecLog
            {
                ToolCode = "BuildCRC", ToolName = "Kiểm tra & Tính mã CRC32 dải tem QR",
                TargetScope = "LOTSEED01", RangeStart = "0001", RangeEnd = "0030", AffectedCount = 30,
                Status = "SUCCEEDED", ResultSummary = "Đã xác minh 30/30 tem hợp lệ CRC32", ExecutedBy = "seed", ExecutedDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }
    }
}
