using System.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public partial class AppDbContext
{
    public DbSet<LotGenealogyEdge> LotGenealogyEdges => Set<LotGenealogyEdge>();
    public DbSet<RecallCampaign> RecallCampaigns => Set<RecallCampaign>();
    public DbSet<EntityAuditLog> EntityAuditLogs => Set<EntityAuditLog>();

    private void OnModelCreatingEnterpriseTraceAudit(ModelBuilder b)
    {
        b.Entity<LotGenealogyEdge>(e =>
        {
            e.ToTable("LotGenealogyEdges");
            e.HasIndex(x => new { x.OrgId, x.EdgeCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.FromNodeType, x.FromNodeCode });
            e.HasIndex(x => new { x.OrgId, x.ToNodeType, x.ToNodeCode });
            e.HasIndex(x => new { x.OrgId, x.LotNo });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        b.Entity<RecallCampaign>(e =>
        {
            e.ToTable("RecallCampaigns");
            e.HasIndex(x => new { x.OrgId, x.CampaignCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.LotCode, x.Status });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });

        b.Entity<EntityAuditLog>(e =>
        {
            e.ToTable("EntityAuditLogs");
            e.HasIndex(x => new { x.OrgId, x.EntryCode }).IsUnique();
            e.HasIndex(x => new { x.OrgId, x.EntityType, x.EntityId });
            e.HasIndex(x => new { x.OrgId, x.CreatedAtUtc });
            e.HasQueryFilter(x => x.OrgId == _orgId);
        });
    }
}

public static class EnterpriseTraceAuditMigration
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
                catch (Exception ex) { System.Diagnostics.Trace.TraceWarning("EnterpriseTraceAudit PG DDL: " + ex.Message); }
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
        @"CREATE TABLE IF NOT EXISTS ""LotGenealogyEdges"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""EdgeCode"" TEXT NOT NULL DEFAULT '', ""FromNodeType"" TEXT NOT NULL DEFAULT '', ""FromNodeCode"" TEXT NOT NULL DEFAULT '', ""FromNodeLabel"" TEXT NOT NULL DEFAULT '', ""ToNodeType"" TEXT NOT NULL DEFAULT '', ""ToNodeCode"" TEXT NOT NULL DEFAULT '', ""ToNodeLabel"" TEXT NOT NULL DEFAULT '', ""RelationType"" TEXT NOT NULL DEFAULT '', ""ProductCode"" TEXT NULL, ""ProductName"" TEXT NULL, ""LotNo"" TEXT NULL, ""Quantity"" TEXT NOT NULL DEFAULT '0', ""Unit"" TEXT NULL, ""EventRefNo"" TEXT NULL, ""AreaCode"" TEXT NULL, ""EventAtUtc"" TEXT NOT NULL, ""MetadataJson"" TEXT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_EdgeCode"" ON ""LotGenealogyEdges"" (""OrgId"", ""EdgeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_From"" ON ""LotGenealogyEdges"" (""OrgId"", ""FromNodeType"", ""FromNodeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_To"" ON ""LotGenealogyEdges"" (""OrgId"", ""ToNodeType"", ""ToNodeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_LotNo"" ON ""LotGenealogyEdges"" (""OrgId"", ""LotNo"");",

        @"CREATE TABLE IF NOT EXISTS ""RecallCampaigns"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""CampaignCode"" TEXT NOT NULL DEFAULT '', ""LotCode"" TEXT NOT NULL DEFAULT '', ""BatchCode"" TEXT NULL, ""ProductCode"" TEXT NULL, ""ProductName"" TEXT NULL, ""Reason"" TEXT NOT NULL DEFAULT '', ""Status"" TEXT NOT NULL DEFAULT 'SIMULATED', ""ImpactedWarehousesCount"" INTEGER NOT NULL DEFAULT 0, ""ImpactedDealersCount"" INTEGER NOT NULL DEFAULT 0, ""ImpactedCartonsCount"" INTEGER NOT NULL DEFAULT 0, ""ImpactedStampsCount"" INTEGER NOT NULL DEFAULT 0, ""ImpactedScansCount"" INTEGER NOT NULL DEFAULT 0, ""BlastRadiusJson"" TEXT NULL, ""NoticeSummary"" TEXT NULL, ""SimulatedBy"" TEXT NULL, ""SimulatedAtUtc"" TEXT NOT NULL, ""QuarantinedBy"" TEXT NULL, ""QuarantinedAtUtc"" TEXT NULL, ""QuarantinedStampsCount"" INTEGER NOT NULL DEFAULT 0);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RecallCampaigns_OrgId_CampaignCode"" ON ""RecallCampaigns"" (""OrgId"", ""CampaignCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_RecallCampaigns_OrgId_LotCode_Status"" ON ""RecallCampaigns"" (""OrgId"", ""LotCode"", ""Status"");",

        @"CREATE TABLE IF NOT EXISTS ""EntityAuditLogs"" (""Id"" INTEGER PRIMARY KEY AUTOINCREMENT, ""OrgId"" TEXT NOT NULL, ""EntryCode"" TEXT NOT NULL DEFAULT '', ""EntityType"" TEXT NOT NULL DEFAULT '', ""EntityId"" TEXT NOT NULL DEFAULT '', ""EntityDisplay"" TEXT NOT NULL DEFAULT '', ""Action"" TEXT NOT NULL DEFAULT '', ""Actor"" TEXT NOT NULL DEFAULT 'api', ""ActorRole"" TEXT NULL, ""Reason"" TEXT NULL, ""BeforeJson"" TEXT NULL, ""AfterJson"" TEXT NULL, ""ChangedFieldsJson"" TEXT NULL, ""ChangedCount"" INTEGER NOT NULL DEFAULT 0, ""CreatedAtUtc"" TEXT NOT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_EntryCode"" ON ""EntityAuditLogs"" (""OrgId"", ""EntryCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_EntityType_EntityId"" ON ""EntityAuditLogs"" (""OrgId"", ""EntityType"", ""EntityId"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_CreatedAtUtc"" ON ""EntityAuditLogs"" (""OrgId"", ""CreatedAtUtc"");"
    ];

    private static string[] PostgresStatements() =>
    [
        @"CREATE TABLE IF NOT EXISTS ministamp.""LotGenealogyEdges"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""EdgeCode"" text NOT NULL DEFAULT '', ""FromNodeType"" text NOT NULL DEFAULT '', ""FromNodeCode"" text NOT NULL DEFAULT '', ""FromNodeLabel"" text NOT NULL DEFAULT '', ""ToNodeType"" text NOT NULL DEFAULT '', ""ToNodeCode"" text NOT NULL DEFAULT '', ""ToNodeLabel"" text NOT NULL DEFAULT '', ""RelationType"" text NOT NULL DEFAULT '', ""ProductCode"" text NULL, ""ProductName"" text NULL, ""LotNo"" text NULL, ""Quantity"" numeric NOT NULL DEFAULT 0, ""Unit"" text NULL, ""EventRefNo"" text NULL, ""AreaCode"" text NULL, ""EventAtUtc"" timestamp without time zone NOT NULL, ""MetadataJson"" text NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_EdgeCode"" ON ministamp.""LotGenealogyEdges"" (""OrgId"", ""EdgeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_From"" ON ministamp.""LotGenealogyEdges"" (""OrgId"", ""FromNodeType"", ""FromNodeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_To"" ON ministamp.""LotGenealogyEdges"" (""OrgId"", ""ToNodeType"", ""ToNodeCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_LotGenealogyEdges_OrgId_LotNo"" ON ministamp.""LotGenealogyEdges"" (""OrgId"", ""LotNo"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""RecallCampaigns"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""CampaignCode"" text NOT NULL DEFAULT '', ""LotCode"" text NOT NULL DEFAULT '', ""BatchCode"" text NULL, ""ProductCode"" text NULL, ""ProductName"" text NULL, ""Reason"" text NOT NULL DEFAULT '', ""Status"" text NOT NULL DEFAULT 'SIMULATED', ""ImpactedWarehousesCount"" integer NOT NULL DEFAULT 0, ""ImpactedDealersCount"" integer NOT NULL DEFAULT 0, ""ImpactedCartonsCount"" integer NOT NULL DEFAULT 0, ""ImpactedStampsCount"" integer NOT NULL DEFAULT 0, ""ImpactedScansCount"" integer NOT NULL DEFAULT 0, ""BlastRadiusJson"" text NULL, ""NoticeSummary"" text NULL, ""SimulatedBy"" text NULL, ""SimulatedAtUtc"" timestamp without time zone NOT NULL, ""QuarantinedBy"" text NULL, ""QuarantinedAtUtc"" timestamp without time zone NULL, ""QuarantinedStampsCount"" integer NOT NULL DEFAULT 0);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_RecallCampaigns_OrgId_CampaignCode"" ON ministamp.""RecallCampaigns"" (""OrgId"", ""CampaignCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_RecallCampaigns_OrgId_LotCode_Status"" ON ministamp.""RecallCampaigns"" (""OrgId"", ""LotCode"", ""Status"");",

        @"CREATE TABLE IF NOT EXISTS ministamp.""EntityAuditLogs"" (""Id"" integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, ""OrgId"" uuid NOT NULL, ""EntryCode"" text NOT NULL DEFAULT '', ""EntityType"" text NOT NULL DEFAULT '', ""EntityId"" text NOT NULL DEFAULT '', ""EntityDisplay"" text NOT NULL DEFAULT '', ""Action"" text NOT NULL DEFAULT '', ""Actor"" text NOT NULL DEFAULT 'api', ""ActorRole"" text NULL, ""Reason"" text NULL, ""BeforeJson"" text NULL, ""AfterJson"" text NULL, ""ChangedFieldsJson"" text NULL, ""ChangedCount"" integer NOT NULL DEFAULT 0, ""CreatedAtUtc"" timestamp without time zone NOT NULL);",
        @"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_EntryCode"" ON ministamp.""EntityAuditLogs"" (""OrgId"", ""EntryCode"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_EntityType_EntityId"" ON ministamp.""EntityAuditLogs"" (""OrgId"", ""EntityType"", ""EntityId"");",
        @"CREATE INDEX IF NOT EXISTS ""IX_EntityAuditLogs_OrgId_CreatedAtUtc"" ON ministamp.""EntityAuditLogs"" (""OrgId"", ""CreatedAtUtc"");"
    ];
}

public static class EnterpriseTraceAuditSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var now = DateTime.UtcNow;

        if (!await db.LotGenealogyEdges.AnyAsync())
        {
            var firstQr = await db.Stamps.AsNoTracking()
                .Where(s => s.Batch != null && s.Batch.Code == "LOTSEED01")
                .OrderBy(s => s.Id)
                .Select(s => s.QrId)
                .FirstOrDefaultAsync() ?? "QR-SEED-0001";

            db.LotGenealogyEdges.AddRange(
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-001",
                    FromNodeType = "RAW_BATCH",
                    FromNodeCode = "RAW-NPK-2026-01",
                    FromNodeLabel = "Lô nguyên liệu NPK 16-16-8 #01",
                    ToNodeType = "STAMP_BATCH",
                    ToNodeCode = "LOTSEED01",
                    ToNodeLabel = "Lô tem LOTSEED01 (L2026-001 · 30 tem)",
                    RelationType = "ISSUED_TO_BATCH",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 30,
                    Unit = "TEM",
                    EventRefNo = "LENH-IN-2601",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-5)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-002",
                    FromNodeType = "STAMP_BATCH",
                    FromNodeCode = "LOTSEED01",
                    FromNodeLabel = "Lô tem LOTSEED01 (L2026-001 · 30 tem)",
                    ToNodeType = "CARTON",
                    ToNodeCode = "BOX-2026-001",
                    ToNodeLabel = "Thùng QR BOX-2026-001 (20 bao)",
                    RelationType = "PACKED_INTO_CARTON",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 20,
                    Unit = "BAO",
                    EventRefNo = "BLK-SAME-001",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-4)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-003",
                    FromNodeType = "CARTON",
                    FromNodeCode = "BOX-2026-001",
                    FromNodeLabel = "Thùng QR BOX-2026-001 (20 bao)",
                    ToNodeType = "PALLET",
                    ToNodeCode = "PLT-HN-01",
                    ToNodeLabel = "Pallet PLT-HN-01 (Khu A · Kho Hà Nội)",
                    RelationType = "PALLETIZED_TO",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 1,
                    Unit = "PALLET",
                    EventRefNo = "PNK20260001",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-3)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-004",
                    FromNodeType = "PALLET",
                    FromNodeCode = "PLT-HN-01",
                    FromNodeLabel = "Pallet PLT-HN-01 (Khu A · Kho Hà Nội)",
                    ToNodeType = "WAREHOUSE",
                    ToNodeCode = "KHO.HN.A01",
                    ToNodeLabel = "Kho Hà Nội - Kệ A01",
                    RelationType = "STORED_AT",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 250,
                    Unit = "BAO",
                    EventRefNo = "PNK20260001",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-3)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-005",
                    FromNodeType = "WAREHOUSE",
                    FromNodeCode = "KHO.HN.A01",
                    FromNodeLabel = "Kho Hà Nội - Kệ A01",
                    ToNodeType = "DEALER",
                    ToNodeCode = "KH001",
                    ToNodeLabel = "Đại lý Cấp 1 · Phân phối Minh Phát",
                    RelationType = "SHIPPED_TO_DEALER",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 40,
                    Unit = "BAO",
                    EventRefNo = "PXK20260001",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-2)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-006",
                    FromNodeType = "DEALER",
                    FromNodeCode = "KH001",
                    FromNodeLabel = "Đại lý Cấp 1 · Phân phối Minh Phát",
                    ToNodeType = "DEALER",
                    ToNodeCode = "KH002",
                    ToNodeLabel = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    RelationType = "SHIPPED_TO_DEALER",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 15,
                    Unit = "BAO",
                    EventRefNo = "ORD-DL-2601",
                    AreaCode = "MB",
                    EventAtUtc = now.AddDays(-1)
                },
                new LotGenealogyEdge
                {
                    EdgeCode = "EDGE-SEED-007",
                    FromNodeType = "DEALER",
                    FromNodeCode = "KH002",
                    FromNodeLabel = "Đại lý Vật tư Nông nghiệp Hòa Bình",
                    ToNodeType = "CONSUMER_SCAN",
                    ToNodeCode = firstQr,
                    ToNodeLabel = $"Người tiêu dùng quét QR {firstQr} (Hòa Bình)",
                    RelationType = "SCANNED_BY_CONSUMER",
                    ProductCode = "PRD.SP001",
                    ProductName = "Phân bón NPK Lâm Thao 20kg",
                    LotNo = "L2026-001",
                    Quantity = 1,
                    Unit = "SCAN",
                    EventRefNo = firstQr,
                    AreaCode = "MB",
                    EventAtUtc = now.AddHours(-6)
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.RecallCampaigns.AnyAsync())
        {
            var blastJson = JsonSerializer.Serialize(new
            {
                lotCode = "L2026-001",
                batchCodes = new[] { "LOTSEED01" },
                warehouses = new[] { "KHO.HN.A01" },
                dealers = new[] { "KH001 - Công ty TNHH Phân phối Minh Phát", "KH002 - Đại lý Vật tư Nông nghiệp Hòa Bình" },
                cartons = new[] { "BOX-2026-001", "PLT-HN-01" },
                stampCount = 30,
                consumerScanCount = 1
            });

            db.RecallCampaigns.Add(new RecallCampaign
            {
                CampaignCode = "RCL-2026-0001",
                LotCode = "L2026-001",
                BatchCode = "LOTSEED01",
                ProductCode = "PRD.SP001",
                ProductName = "Phân bón NPK Lâm Thao 20kg",
                Reason = "Diễn tập kiểm tra độ ẩm bao bì & truy vết chuỗi cung ứng Q1/2026",
                Status = "SIMULATED",
                ImpactedWarehousesCount = 1,
                ImpactedDealersCount = 2,
                ImpactedCartonsCount = 2,
                ImpactedStampsCount = 30,
                ImpactedScansCount = 1,
                BlastRadiusJson = blastJson,
                NoticeSummary = "THÔNG BÁO MÔ PHỎNG THU HỒI LÔ L2026-001 (LOTSEED01) · Phạm vi ảnh hưởng: 1 kho, 2 đại lý, 2 kiện/pallet, 30 tem QR.",
                SimulatedBy = "seed",
                SimulatedAtUtc = now.AddHours(-4),
                QuarantinedStampsCount = 0
            });
            await db.SaveChangesAsync();
        }

        if (!await db.EntityAuditLogs.AnyAsync())
        {
            var batchBefore = new { code = "LOTSEED01", lotNo = "L2026-001", lifecycleStatus = "Generated", assignedOutNo = (string?)null, assignedDealerCode = (string?)null, assignedAreaCode = "MB", quantity = 30 };
            var batchAfter = new { code = "LOTSEED01", lotNo = "L2026-001", lifecycleStatus = "AssignedToOutbound", assignedOutNo = "PXK20260001", assignedDealerCode = "KH001", assignedAreaCode = "MB", quantity = 30 };
            var batchChanges = new[]
            {
                new FieldChange("lifecycleStatus", "Trạng thái vòng đời", "Generated", "AssignedToOutbound", "MODIFIED"),
                new FieldChange("assignedOutNo", "Phiếu xuất kho", null, "PXK20260001", "ADDED"),
                new FieldChange("assignedDealerCode", "Mã đại lý", null, "KH001", "ADDED")
            };

            var invOutBefore = new { iF_InvOutNo = "PXK20260001", invCodeOut = "KHO.HN.A01", customerCode = "KH001", iF_InvOutStatus = "PENDING", totalValOutAfterDesc = 10400000m, remark = "Phiếu chờ duyệt xuất giao Minh Phát" };
            var invOutAfter = new { iF_InvOutNo = "PXK20260001", invCodeOut = "KHO.HN.A01", customerCode = "KH001", iF_InvOutStatus = "APPROVE", totalValOutAfterDesc = 10400000m, remark = "Đã duyệt xuất kho kèm 40 bao NPK & tem QR" };
            var invOutChanges = new[]
            {
                new FieldChange("iF_InvOutStatus", "Trạng thái phiếu", "PENDING", "APPROVE", "MODIFIED"),
                new FieldChange("remark", "Ghi chú", "Phiếu chờ duyệt xuất giao Minh Phát", "Đã duyệt xuất kho kèm 40 bao NPK & tem QR", "MODIFIED")
            };

            var invInBefore = new { iF_InvInNo = "PNK20260001", invCodeIn = "KHO.HN.A01", iF_InvInStatus = "PENDING", flagQR = "0", totalValInAfterDesc = 42000000m, remark = "Chờ kiểm đếm KCS" };
            var invInAfter = new { iF_InvInNo = "PNK20260001", invCodeIn = "KHO.HN.A01", iF_InvInStatus = "APPROVE", flagQR = "1", totalValInAfterDesc = 42000000m, remark = "Đã duyệt nhập kho & sinh dải QR LOTSEED01" };
            var invInChanges = new[]
            {
                new FieldChange("iF_InvInStatus", "Trạng thái phiếu", "PENDING", "APPROVE", "MODIFIED"),
                new FieldChange("flagQR", "Cờ sinh mã QR", "0", "1", "MODIFIED"),
                new FieldChange("remark", "Ghi chú", "Chờ kiểm đếm KCS", "Đã duyệt nhập kho & sinh dải QR LOTSEED01", "MODIFIED")
            };

            db.EntityAuditLogs.AddRange(
                new EntityAuditLog
                {
                    EntryCode = "AUD-2026-00001",
                    EntityType = "StampBatch",
                    EntityId = "LOTSEED01",
                    EntityDisplay = "Lô tem LOTSEED01 · Phân bón NPK Lâm Thao 20kg",
                    Action = "ASSIGN_OUTBOUND",
                    Actor = "admin@lamthao.vn",
                    ActorRole = "Quản trị Kho & Tem",
                    Reason = "Gắn lô tem LOTSEED01 vào phiếu xuất PXK20260001 giao đại lý Minh Phát",
                    BeforeJson = JsonSerializer.Serialize(batchBefore),
                    AfterJson = JsonSerializer.Serialize(batchAfter),
                    ChangedFieldsJson = JsonSerializer.Serialize(batchChanges),
                    ChangedCount = batchChanges.Length,
                    CreatedAtUtc = now.AddHours(-5)
                },
                new EntityAuditLog
                {
                    EntryCode = "AUD-2026-00002",
                    EntityType = "InvFInventoryIn",
                    EntityId = "PNK20260001",
                    EntityDisplay = "Phiếu nhập kho PNK20260001 · KHO.HN.A01",
                    Action = "APPROVE",
                    Actor = "kcs@lamthao.vn",
                    ActorRole = "Kiểm soát chất lượng (KCS)",
                    Reason = "Hoàn tất kiểm đếm KCS và duyệt nhập kho kèm sinh tem QR",
                    BeforeJson = JsonSerializer.Serialize(invInBefore),
                    AfterJson = JsonSerializer.Serialize(invInAfter),
                    ChangedFieldsJson = JsonSerializer.Serialize(invInChanges),
                    ChangedCount = invInChanges.Length,
                    CreatedAtUtc = now.AddHours(-3)
                },
                new EntityAuditLog
                {
                    EntryCode = "AUD-2026-00003",
                    EntityType = "InvFInventoryOut",
                    EntityId = "PXK20260001",
                    EntityDisplay = "Phiếu xuất kho PXK20260001 · Đại lý Minh Phát",
                    Action = "APPROVE",
                    Actor = "admin@lamthao.vn",
                    ActorRole = "Trưởng bộ phận Kho",
                    Reason = "Duyệt xuất kho phân phối Miền Bắc",
                    BeforeJson = JsonSerializer.Serialize(invOutBefore),
                    AfterJson = JsonSerializer.Serialize(invOutAfter),
                    ChangedFieldsJson = JsonSerializer.Serialize(invOutChanges),
                    ChangedCount = invOutChanges.Length,
                    CreatedAtUtc = now.AddHours(-2)
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
