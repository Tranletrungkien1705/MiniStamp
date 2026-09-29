using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Data;

public static class Seeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await CreateMissingTablesAsync(db);   // DB cu (SQLite/Postgres) chua co bang moi port 1:1
        await MigrateSqliteColumnsAsync(db);  // DB cu da co bang nhung THIEU COT moi
        await MigratePostgresAsync(db);

        if (!await db.Orgs.AnyAsync(o => o.Id == TenantContext.DefaultOrgId))
        {
            db.Orgs.Add(new Org { Id = TenantContext.DefaultOrgId, Name = "Demo Stamp", ApiKey = TenantContext.DefaultApiKey });
            await db.SaveChangesAsync();
        }

        if (!await db.Rewards.AnyAsync())
        {
            db.Rewards.AddRange(
                new LotteryReward { Name = "Chúc bạn may mắn lần sau", Weight = 60, IsLose = true, Stock = 0 },
                new LotteryReward { Name = "Voucher 20.000đ", Weight = 25, Stock = 500 },
                new LotteryReward { Name = "Voucher 50.000đ", Weight = 12, Stock = 100 },
                new LotteryReward { Name = "Nạp thẻ 100.000đ", Weight = 3, Stock = 20 });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var p1 = new Product { Code = "SP001", Name = "Phân bón NPK Lâm Thao 20kg", Manufacturer = "Supe Lâm Thao", WarrantyMonths = 0, Description = "Phân bón tổng hợp NPK." };
            var p2 = new Product { Code = "SP002", Name = "Rượu vang Đà Lạt 750ml", Manufacturer = "Vang Đà Lạt", WarrantyMonths = 0 };
            var p3 = new Product { Code = "SP003", Name = "Máy lọc nước Karofi", Manufacturer = "Karofi", WarrantyMonths = 24 };
            db.Products.AddRange(p1, p2, p3);
            await db.SaveChangesAsync();

            // 1 lô tem mẫu 30 tem cho SP001 để demo quét
            var batch = new StampBatch { ProductId = p1.Id, LotNo = "L2026-001", MfgDate = DateTime.Today.AddDays(-10), CreatedBy = "seed", Code = "LOTSEED01", Quantity = 30 };
            for (int i = 0; i < 30; i++)
                batch.Stamps.Add(new Stamp
                {
                    ProductId = p1.Id,
                    QrId = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
                    Pin = Random.Shared.Next(100000, 999999).ToString(),
                    Status = StampStatus.Generated
                });
            db.Batches.Add(batch);
            await db.SaveChangesAsync();
        }

        await SeedInBrandAsync(db);
        await SeedInBrand2Async(db);
    }

    /// <summary>
    /// Dữ liệu mẫu cho ba màn port 1:1 ĐỢT 2 (cấp phát → xuất kho → tra cứu lịch sử).
    /// Các con số được chọn để KIỂM CHỨNG GUARD bằng số thật (ca biên / sai / trùng):
    ///   · <c>Invoice_license</c>: TotalQty 100.000 − TotalQtyIssued 99.000 ⇒ Còn lại = <b>1.000</b>
    ///     ⇒ qty 1.000 phải CHO, qty 1.001 phải CHẶN, qty 100.001 phải chặn bằng thông báo khác.
    ///   · 3 phiếu xuất kho: PENDING (duyệt được) · APPROVE · CANCEL (đều phải bị chặn khi duyệt).
    ///   · Lịch sử tem <c>ID2026000001</c>: 4 hành động, trong đó 1 phiếu ĐÃ HUỶ ⇒ RefNoSys NULL.
    /// </summary>
    private static async Task SeedInBrand2Async(AppDbContext db)
    {
        const string mst = "0100100101";     // khớp InventorySecretController.DemoMst

        // ── Invoice_license (quota) ────────────────────────────────────────────
        if (!await db.InvoiceLicenses.AnyAsync())
        {
            db.InvoiceLicenses.Add(new InvoiceLicense
            {
                MST = mst, NetworkID = "NW01",
                TotalQty = 100_000, TotalQtyIssued = 99_000, TotalQtyUsed = 500,
                FlagActive = "1", Qty = 100_000,
                LogLUDTimeUTC = DateTime.Now.AddDays(-30), LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // ── Inv_InventorySecret: 50 serial chưa dùng + 5 đã dùng ──────────────
        if (!await db.InventorySecrets.AnyAsync())
        {
            var now = DateTime.Now;
            for (int i = 1; i <= 55; i++)
            {
                var serial = $"SR2026{i:D6}";
                db.InventorySecrets.Add(new InventorySecret
                {
                    SerialNo = serial,
                    QR_SerialNo = "https://ministamp.local/s/" + serial,
                    NetworkID = "NW01", MST = mst, OrgID = "ORG001",
                    GenTimesNo = "GEN20260001",
                    SecretNo = Random.Shared.Next(100000, 999999).ToString(),
                    FlagMap = "0",
                    FlagUsed = i > 50 ? "1" : "0",     // 5 serial cuối đã dùng
                    LogLUDTimeUTC = now.AddDays(-7), LogLUBy = "seed"
                });
            }
            await db.SaveChangesAsync();
        }

        // ── InvF_InventoryOutHist + 2 bảng con: 3 phiếu, 3 trạng thái ─────────
        if (!await db.OutHists.AnyAsync())
        {
            var now = DateTime.Now;
            var mau = new[]
            {
                (No: "PXK009746-2026", St: "PENDING", Plate: "29C-123.45", Cus: "Đại lý Lâm Thao 1", Out: "OUTTHUONGMAI"),
                (No: "PXK009747-2026", St: "APPROVE", Plate: "29C-678.90", Cus: "Đại lý Vĩnh Phúc", Out: "OUTTHUONGMAI"),
                (No: "PXK009748-2026", St: "CANCEL",  Plate: "88A-111.22", Cus: "Khách lẻ Hà Nội",  Out: "OUTENDCUS"),
            };
            int k = 0;
            foreach (var m in mau)
            {
                k++;
                db.OutHists.Add(new InventoryOutHist
                {
                    IF_InvOutHistNo = m.No, NetworkID = "NW01", MST = mst,
                    FormOutType = k == 3 ? "MAVACH" : "KHONGMAVACH",
                    InvOutType = "XUATBAN", InvCode = "KHO01", PMType = "FG",
                    InvFOutType = m.Out,
                    PlateNo = m.Plate, MoocNo = k == 1 ? "MOOC-01" : null,
                    DriverName = $"Tài xế {k}", DriverPhoneNo = $"09123456{k:D2}",
                    AgentCode = $"AG00{k}", CustomerName = m.Cus,
                    CreateDTimeUTC = now.AddDays(-k), CreateBy = "seed",
                    LUDTime = now.AddDays(-k), LUBy = "seed",
                    ApprDTimeUTC = m.St == "APPROVE" ? now.AddDays(-k).AddHours(2) : null,
                    ApprBy = m.St == "APPROVE" ? "seed" : null,
                    IF_InvOutHistStatus = m.St,
                    Remark = $"Phiếu mẫu {k}",
                    LogLUDTimeUTC = now.AddDays(-k), LogLUBy = "seed"
                });
                // 2 dòng hàng hoá / phiếu
                for (int d = 1; d <= 2; d++)
                    db.OutHistDtls.Add(new InventoryOutHistDtl
                    {
                        IF_InvOutHistNo = m.No, PartCode = $"PART{d:D3}", NetworkID = "NW01",
                        Qty = d * 100, IF_InvOutHistStatusDtl = m.St,
                        LogLUDTimeUTC = now.AddDays(-k), LogLUBy = "seed"
                    });
                // 3 serial / phiếu
                for (int s = 1; s <= 3; s++)
                    db.OutHistSerials.Add(new InventoryOutHistInstSerial
                    {
                        IF_InvOutHistNo = m.No, PartCode = "PART001",
                        SerialNo = $"SR2026{(k * 10 + s):D6}", NetworkID = "NW01",
                        FlagInitBase = "1", FlagCurrent = "1",
                        IF_InvOutHistISStatus = m.St,
                        LogLUDTimeUTC = now.AddDays(-k), LogLUBy = "seed"
                    });
            }
            await db.SaveChangesAsync();
        }

        // ── Inv_VerifiedIDInOut + Inv_InventoryVerifiedIDHist ─────────────────
        // XG20260001 = phiếu CÒN SỐNG  ⇒ có dòng trong Inv_VerifiedIDInOut ⇒ RefNoSys có giá trị.
        // XG20260002 = phiếu ĐÃ HUỶ    ⇒ KHÔNG có dòng (nguồn xoá khỏi bảng này, XuatGhep.cs:2105)
        //                              ⇒ RefNoSys NULL, phải nhận diện phiếu qua IF_InvOutNo.
        if (!await db.VerifiedIdHists.AnyAsync())
        {
            var now = DateTime.Now;
            var t1 = now.AddDays(-6).Date.AddHours(8);      // ADD lần đầu (3 tem)
            var t2 = now.AddDays(-6).Date.AddHours(10);     // UPDATE quét thêm (2 tem mới)
            var t3 = now.AddDays(-4).Date.AddHours(9);      // ADD ở phiếu thứ hai (2 tem)
            var t4 = now.AddDays(-4).Date.AddHours(15);     // CANCELX phiếu thứ hai (2 tem)

            db.VerifiedIdInOuts.Add(new VerifiedIdInOut
            {
                IVerifiedIDInOutNo = "XG20260001", OrgID = "ORG001",
                ProductCode = "SP001", ProductName = "Phân bón NPK Lâm Thao 20kg",
                QtyInit = 5, QtyVerified = 5, QtyPlan = 5,
                RefNoSys = "PXK009746-2026", RefNo = "DH-2026-0001", RefType = "ORDER",
                InvOutType = "XUATBAN", InvCode = "KHO01",
                PlateNo = "29C-123.45", DVT = "T", SL = 0.1,
                FlagIsAddBlock = "0", FlagProduct = "1", ProductType = "PRODUCT",
                SalesDTime = t1, PackageDate = t1,
                CreateDTimeUTC = t1, CreateBy = "seed",
                LogLUDTimeUTC = t2, LogLUBy = "seed"
            });
            // CỐ Ý không thêm dòng cho XG20260002 — mô phỏng phiếu đã huỷ.

            int seq = 0;
            void Hist(string voucher, string fn, DateTime luc, string idno, string? ifInvOutNo)
            {
                seq++;
                db.VerifiedIdHists.Add(new InventoryVerifiedIdHist
                {
                    IInvVIDHistNo = $"HIST2026{seq:D6}",
                    IDNo = idno, NetworkID = "NW01", OrgID = "ORG001",
                    ProductCode = "SP001", ProductionLotNo = "L2026-001",
                    BoxNo = "BOX20260001", CanNo = "CAN20260001",
                    IVerifiedIDInOutNo = voucher,
                    IF_InvOutNo = ifInvOutNo,
                    FunctionName = fn,
                    RefType = "INV_INVENTORYVERIFIEDID",   // LUÔN là loại entity (XuatGhep.cs:14665)
                    FlagMap = "1", FlagBox = "1", FlagPIN = "1", FlagNG = "0",
                    LogLUDTimeUTC = luc, LogLUBy = "seed"
                });
            }

            const string fnAdd = "INV_INVVERIFIEDID_OUTGENINANDOUT|INV_INVENTORYVERIFIEDID_ADDMULTIX";
            const string fnUpd = "INV_INVVERIFIEDID_OUTGENINANDOUT_UPD|INV_INVENTORYVERIFIEDID_ADDMULTIX";
            const string fnCan = "INV_VERIFIEDIDINOUT_CANCELX";

            // Phiếu 1 — ADD 3 tem lúc t1, rồi UPDATE lúc t2 với 5 tem (3 cũ + 2 MỚI).
            // Kỳ vọng: dòng t1 QtyIDNo = 3; dòng t2 QtyIDNo = 2 (chỉ tem xuất hiện LẦN ĐẦU ở t2).
            for (int i = 1; i <= 3; i++) Hist("XG20260001", fnAdd, t1, $"ID2026{i:D6}", null);
            for (int i = 1; i <= 5; i++) Hist("XG20260001", fnUpd, t2, $"ID2026{i:D6}", null);

            // Phiếu 2 — ADD 2 tem lúc t3, rồi HUỶ lúc t4. Dòng huỷ đếm HẾT tem ⇒ QtyIDNo = 2.
            // Dòng huỷ mang IF_InvOutNo (nguồn: dòng create NULL, dòng cancel có — XuatGhep.cs:2104).
            for (int i = 1; i <= 2; i++) Hist("XG20260002", fnAdd, t3, $"ID2026{i:D6}", null);
            for (int i = 1; i <= 2; i++) Hist("XG20260002", fnCan, t4, $"ID2026{i:D6}", "PX.G3B.20170");

            // Một FunctionName KHÔNG nằm trong 3 giá trị được tính — phải bị LOẠI khỏi kết quả.
            Hist("XG20260001", "INV_INVENTORYVERIFIEDID_ACTIVATEBYTBH", t1.AddMinutes(5), "ID2026000001", null);

            await db.SaveChangesAsync();
        }

        // Gán tem hiện có vào phiếu XG20260001 để QtyIDNo_Current (số tem HIỆN còn) đo được thật.
        var chuaGan = await db.VerifiedIds.Where(x => x.IVerifiedIDInOutNo == null).ToListAsync();
        if (chuaGan.Count > 0)
        {
            foreach (var v in chuaGan) v.IVerifiedIDInOutNo = "XG20260001";
            await db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// ALTER/CREATE bù cho DB đã tồn tại: <c>EnsureCreated</c> KHÔNG tạo thêm bảng mới khi
    /// DB cũ đã có sẵn, nên 3 bảng port 1:1 từ 2019.6.InBrandCloud sẽ vắng mặt.
    /// Chạy lại script sinh bởi EF và bỏ qua câu nào đã tồn tại.
    /// </summary>
    private static async Task CreateMissingTablesAsync(AppDbContext db)
    {
        string script;
        try { script = db.Database.GenerateCreateScript(); } catch { return; }
        foreach (var stmt in script.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var sql = stmt.Trim();
            if (sql.Length == 0) continue;
            // Chỉ chạy CREATE — không chạy INSERT/DROP để không đụng dữ liệu đang có.
            if (!sql.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase)) continue;
            try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
        }
    }

    /// <summary>
    /// 🔴 BẪY #28 — phần CÒN LẠI mà <c>CreateMissingTablesAsync</c> KHÔNG vá được:
    /// <c>EnsureCreated()</c> là NO-OP khi DB đã tồn tại, và <c>GenerateCreateScript()</c> chỉ sinh
    /// <c>CREATE TABLE</c> — nên bảng ĐÃ CÓ mà THÊM CỘT mới thì cột đó vắng mặt trên DB cũ,
    /// build vẫn <c>0 Errors</c> nhưng runtime báo <c>SQLite Error 1: no such column</c>.
    /// Cách vá (theo yêu cầu: KHÔNG gõ tay DDL): đọc metadata EF để biết bảng/cột/kiểu, đối chiếu
    /// với <c>pragma_table_info(&lt;bảng&gt;)</c> của DB thật, rồi chỉ <c>ALTER TABLE ... ADD COLUMN</c>
    /// cho cột nào còn thiếu. Luôn thêm dạng NULL-able vì SQLite không cho ADD COLUMN NOT NULL
    /// mà không có DEFAULT.
    /// </summary>
    private static async Task MigrateSqliteColumnsAsync(AppDbContext db)
    {
        if (!db.Database.IsSqlite()) return;

        foreach (var et in db.Model.GetEntityTypes())
        {
            var table = et.GetTableName();
            if (string.IsNullOrEmpty(table)) continue;

            // Cột đang CÓ THẬT trên đĩa — đọc từ pragma_table_info, không đoán.
            var coHien = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"select name from pragma_table_info('{table.Replace("'", "''")}')";
                using var rd = await cmd.ExecuteReaderAsync();
                while (await rd.ReadAsync()) coHien.Add(rd.GetString(0));
            }
            catch { continue; }
            if (coHien.Count == 0) continue;   // bảng chưa tồn tại — CreateMissingTables lo

            foreach (var p in et.GetProperties())
            {
                var col = p.GetColumnName();
                if (string.IsNullOrEmpty(col) || coHien.Contains(col)) continue;
                // Kiểu cột lấy từ metadata EF (không gõ tay), thêm dạng NULL-able.
                var kieu = p.GetColumnType();
                if (string.IsNullOrEmpty(kieu)) kieu = p.FindRelationalTypeMapping()?.StoreType;
                if (string.IsNullOrEmpty(kieu)) continue;
                var sql = $"ALTER TABLE \"{table}\" ADD COLUMN \"{col}\" {kieu} NULL";
                try { await db.Database.ExecuteSqlRawAsync(sql); } catch { }
            }
        }
    }

    /// <summary>
    /// Dữ liệu mẫu cho 3 màn port 1:1 từ 2019.6.InBrandCloud:
    /// Inv_GenTimes (lần sinh số) → Inv_InventoryBox (mã block) → Inv_InventoryVerifiedID (tem).
    /// </summary>
    private static async Task SeedInBrandAsync(AppDbContext db)
    {
        if (await db.GenTimes.AnyAsync()) return;
        var prd = await db.Products.OrderBy(p => p.Id).FirstOrDefaultAsync();
        if (prd is null) return;

        var now = DateTime.Now;
        // ── Lần sinh số (Inv_GenTimes) ────────────────────────────────────────
        var gen = new GenTimes
        {
            GenTimesNo = "GEN20260001", OrgID = "ORG001", NetworkID = "NW01",
            PrintTempCode = "TPL01", ConfigDomain = "https://ministamp.local/",
            NNTName = prd.Manufacturer, ProductCode = prd.Code, ProductName = prd.Name,
            QRType = "NORMAL", QRTemplate = "QR-A4-24", FlagMap = "1", FlagPIN = "1",
            Qty = 30, Remark = "Sinh số tem mẫu cho demo",
            ProductionLotNo = "L2026-001", ProductionDate = now.Date.AddDays(-10),
            ShiftInCode = "CA1", UserKCS = "kcs01",
            PrintOrdNo = "PO2026-001", QtyPrintStart = 1, QtyPrintEnd = 30,
            QtyPrintTotal = 30, QtyPrintedTotal = 30, QtyPrintRemain = 0,
            CreateDTimeUTC = now.AddDays(-10), CreateBy = "seed",
            LogLUDTimeUTC = now.AddDays(-10), LogLUBy = "seed"
        };
        db.GenTimes.Add(gen);

        // ── Mã block tem (Inv_InventoryBox) — 3 block ─────────────────────────
        for (int i = 1; i <= 3; i++)
            db.InventoryBoxes.Add(new InventoryBox
            {
                BoxNo = $"BOX2026{i:D4}", QR_BoxNo = $"https://ministamp.local/b/BOX2026{i:D4}",
                OrgID = "ORG001", NetworkID = "NW01", GenTimesBoxNo = "GENBOX20260001",
                SecretNo = Random.Shared.Next(100000, 999999).ToString(),
                FlagMap = i == 1 ? "1" : "0",      // 1 = đã nhập kho
                FlagUsed = i <= 2 ? "1" : "0",     // 1 = đã in
                LogLUDTimeUTC = now.AddDays(-9), LogLUBy = "seed"
            });

        // ── Tem xác thực (Inv_InventoryVerifiedID) — 5 tem ────────────────────
        for (int i = 1; i <= 5; i++)
            db.VerifiedIds.Add(new InventoryVerifiedId
            {
                IDNo = $"ID2026{i:D6}", PIN = Random.Shared.Next(100000, 999999).ToString(),
                OrgID = "ORG001", NetworkID = "NW01",
                ProductId = prd.Id, ProductCode = prd.Code,
                ProductionLotNo = "L2026-001", ProductionDate = now.Date.AddDays(-10),
                ShiftInCode = "CA1", UserKCS = "kcs01",
                BoxNo = "BOX20260001", CanNo = "CAN20260001",
                IDType = "BOX", FlagPIN = "1", FlagMap = "1",
                FlagBox = "1", FlagCan = i <= 3 ? "1" : "0",
                FlagSales = i <= 2 ? "1" : "0", FlagNG = "0",
                MapIDDTimeUTC = now.AddDays(-9), MapIDBy = "seed",
                MapBoxDTimeUTC = now.AddDays(-9), MapBoxBy = "seed",
                MapCanDTimeUTC = now.AddDays(-8), MapCanBy = "seed",
                IF_InvInNo = "PN2026-001", InvInDTime = now.AddDays(-8), InvBy = "seed",
                IF_InvOutNo = i <= 2 ? "PX2026-001" : null,
                InvOutDTime = i <= 2 ? now.AddDays(-5) : null, InvOutBy = i <= 2 ? "seed" : null,
                CustomerCode = i <= 2 ? "KH001" : null, CustomerName = i <= 2 ? "Đại lý Lâm Thao 1" : null,
                WarrantyDateStart = i == 1 ? now.AddDays(-3) : null,
                DealerNameUser = i == 1 ? "KH001" : null, WarrantyNo = i == 1 ? "1" : null,
                PhoneNoUser = i == 1 ? "0912345678" : null,
                IPAddress = i == 1 ? "113.160.1.1" : null,
                MapLatitude = i == 1 ? "21.0278" : null, MapLongitude = i == 1 ? "105.8342" : null,
                InvCode = "KHO01", InvName = "Kho tem trung tâm", OrgID_Inv = "ORG001",
                PackageDate = now.AddDays(-8), PrintDate = now.AddDays(-9),
                StampCode = $"ID2026{i:D6}", StampType = "ID",
                CreateDTimeUTC = now.AddDays(-10), CreateBy = "seed",
                LogLUDTimeUTC = now.AddDays(-9), LogLUBy = "seed"
            });

        await db.SaveChangesAsync();
    }

    private static async Task MigratePostgresAsync(AppDbContext db)
    {
        if (!db.Database.IsNpgsql()) return;
        var def = TenantContext.DefaultOrgId;
        var tables = new[] { "Products", "Batches", "Stamps", "ScanLogs", "Rewards" };
        // 3 bảng port 1:1 InBrandCloud giữ cột nguồn "OrgID", nên khoá tenant tên "TenantOrgId".
        // Đợt 2: thêm InvoiceLicenses/OutHists/OutHistDtls/OutHistSerials (không có cột OrgID nguồn)
        // và InventorySecrets/VerifiedIdInOuts/VerifiedIdHists (CÓ cột OrgID ⇒ khoá tenant TenantOrgId).
        tables = tables.Concat(new[] { "InvoiceLicenses", "OutHists", "OutHistDtls", "OutHistSerials" }).ToArray();
        var tablesTenant = new[] { "GenTimes", "InventoryBoxes", "VerifiedIds",
                                   "InventorySecrets", "VerifiedIdInOuts", "VerifiedIdHists" };
        var sql = new List<string>
        {
            "CREATE TABLE IF NOT EXISTS ministamp.\"Orgs\" (\"Id\" uuid PRIMARY KEY, \"Name\" text NOT NULL DEFAULT '', \"ApiKey\" text NOT NULL DEFAULT '', \"CreatedAt\" timestamp NOT NULL DEFAULT now())",
            "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Orgs_ApiKey\" ON ministamp.\"Orgs\" (\"ApiKey\")",
        };
        foreach (var t in tables)
            sql.Add($"ALTER TABLE ministamp.\"{t}\" ADD COLUMN IF NOT EXISTS \"OrgId\" uuid NOT NULL DEFAULT '{def}'");
        foreach (var t in tablesTenant)
            sql.Add($"ALTER TABLE ministamp.\"{t}\" ADD COLUMN IF NOT EXISTS \"TenantOrgId\" uuid NOT NULL DEFAULT '{def}'");
        foreach (var s in sql)
            try { await db.Database.ExecuteSqlRawAsync(s); } catch { }
    }
}
