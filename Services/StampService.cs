using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public record StampDash(int Products, int Batches, int Stamps, int Activated, int Scans,
    List<(string Product, int Count)> ByProduct);

/// <summary>Kết quả tra cứu công khai 1 con tem.</summary>
public record VerifyResult(bool Found, bool Genuine, string Title, string Message,
    Stamp? Stamp, Product? Product, StampBatch? Batch, List<string> Warnings);

/// <summary>Tình trạng bảo hành 1 xe (tra theo VIN) — cho MiniService.</summary>
public record VehicleWarranty(bool Found, bool Active, string Product, string? QrId, DateTime? WarrantyEnd, int? DaysLeft);

/// <summary>Mã tem mẫu lấy từ DB để hiển thị gợi ý thử nhanh trên trang tra cứu công khai.</summary>
public record SampleStampItem(string QrId, string ProductName, string ProductCode, string LotNo, StampStatus Status, int WarrantyMonths);

public interface IStampService
{
    // admin
    Task<List<Product>> ProductsAsync();
    Task<Product?> GetProductAsync(int id);
    Task<int> CreateProductAsync(Product p);
    Task<List<StampBatch>> BatchesAsync();
    Task<StampBatch?> GetBatchAsync(int id);
    Task<int> GenerateBatchAsync(StampBatch batch, int quantity);
    Task<int> RevokeBatchAsync(int id);
    Task<List<Stamp>> StampsAsync(string? q, int? batchId);
    Task<List<LotteryReward>> RewardsAsync();
    Task<StampDash> DashboardAsync();
    // tích hợp: MiniShowroom giao xe → phát 1 tem chính hãng + kích hoạt bảo hành theo VIN
    Task<(string qrId, string pin, string product, DateTime? warrantyEnd)> CreateVehicleStampAsync(
        string vehicleModel, string? vin, string? plate, string? buyerPhone);
    // tích hợp: MiniService tra bảo hành xe theo VIN (tem có LotNo = VIN)
    Task<VehicleWarranty?> WarrantyByVinAsync(string vin);
    // tích hợp: MiniWMS nhập kho → phát nguyên lô tem chính hãng cho lô hàng (LotNo = số phiếu)
    Task<(string batchCode, int quantity, string? firstQrId, string product)> CreateWarehouseBatchAsync(
        string productName, string lotNo, int quantity, string? manufacturer);
    Task<(int added, int updated, int total)> ImportFromPimAsync();   // đồng bộ danh mục từ MiniPIM
    // consumer (công khai, xuyên tenant theo QrId)
    Task<List<SampleStampItem>> SampleStampsAsync(int count = 3);
    Task<VerifyResult> VerifyAsync(string qrId, string? ip);
    Task<(bool ok, string msg)> ActivateAsync(string qrId, string phone);
    Task<(bool ok, string prize)> SpinAsync(string qrId);
}

public class StampService(AppDbContext db, IHttpClientFactory httpFactory, IAuditTrailService? audit = null) : IStampService
{
    private readonly IAuditTrailService _audit = audit ?? new AuditTrailService(db);
    // Đồng bộ danh mục chuẩn từ MiniPIM (nguồn master data) — upsert theo Code.
    public async Task<(int added, int updated, int total)> ImportFromPimAsync()
    {
        var pimUrl = (Environment.GetEnvironmentVariable("PIM_URL") ?? "https://minipim-26na.onrender.com").TrimEnd('/');
        var http = httpFactory.CreateClient(); http.Timeout = TimeSpan.FromSeconds(20);
        var items = await http.GetFromJsonAsync<List<PimProduct>>($"{pimUrl}/api/products") ?? [];
        int added = 0, updated = 0;
        foreach (var it in items)
        {
            if (string.IsNullOrWhiteSpace(it.code)) continue;
            var p = await db.Products.FirstOrDefaultAsync(x => x.Code == it.code);
            if (p == null) { p = new Product { Code = it.code.Trim(), WarrantyMonths = 12 }; db.Products.Add(p); added++; }
            else updated++;
            p.Name = it.name ?? p.Name;
            p.Description = it.group ?? p.Description;
        }
        await db.SaveChangesAsync();
        return (added, updated, added + updated);
    }
    private sealed record PimProduct(string code, string? name, string? group, string? uom, string? barcode, decimal costPrice, decimal salePrice);

    // ── ADMIN ────────────────────────────────────────────────────────
    public Task<List<Product>> ProductsAsync() => db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
    public Task<Product?> GetProductAsync(int id) => db.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<int> CreateProductAsync(Product p)
    {
        if (string.IsNullOrWhiteSpace(p.Code)) p.Code = $"SP{await db.Products.CountAsync() + 1:D3}";
        db.Products.Add(p);
        await db.SaveChangesAsync();
        return p.Id;
    }

    public Task<List<StampBatch>> BatchesAsync() =>
        db.Batches.AsNoTracking().Include(x => x.Product).OrderByDescending(x => x.CreatedAt).ToListAsync();

    public Task<StampBatch?> GetBatchAsync(int id) =>
        db.Batches.Include(x => x.Product).Include(x => x.Stamps).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<int> GenerateBatchAsync(StampBatch batch, int quantity)
    {
        quantity = Math.Clamp(quantity, 1, 5000);
        batch.Code = $"LOT{DateTime.Now:yyMMddHHmm}{await db.Batches.CountAsync() + 1:D2}";
        batch.Quantity = quantity;
        for (int i = 0; i < quantity; i++)
            batch.Stamps.Add(new Stamp
            {
                ProductId = batch.ProductId,
                QrId = NewQrId(),
                Pin = Random.Shared.Next(100000, 999999).ToString(),
                Status = StampStatus.Generated
            });
        db.Batches.Add(batch);
        await db.SaveChangesAsync();
        await _audit.RecordAsync(
            "StampBatch",
            batch.Code,
            $"Lô tem {batch.Code} (Lô SX {batch.LotNo})",
            "CREATE",
            string.IsNullOrWhiteSpace(batch.CreatedBy) ? "api" : batch.CreatedBy,
            null,
            new
            {
                batch.Code,
                batch.LotNo,
                batch.Quantity,
                batch.LifecycleStatus,
                batch.AssignedAreaCode
            },
            reason: $"Phát hành lô tem {batch.Code} ({quantity} tem QR)");
        return batch.Id;
    }

    public async Task<int> RevokeBatchAsync(int id)
    {
        var b = await db.Batches.Include(x => x.Stamps).FirstOrDefaultAsync(x => x.Id == id);
        if (b == null) return -1;
        var before = new
        {
            b.Code,
            b.LotNo,
            b.LifecycleStatus,
            voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void)
        };
        int count = 0;
        foreach (var s in b.Stamps)
        {
            if (s.Status != StampStatus.Void)
            {
                s.Status = StampStatus.Void;
                count++;
            }
        }
        b.LifecycleStatus = "Revoked";
        b.RecalledAt = DateTime.UtcNow;
        b.RecallReason ??= "Vô hiệu hóa toàn bộ lô tem";
        _audit.AddEntry(
            "StampBatch",
            b.Code,
            $"Lô tem {b.Code} (Lô SX {b.LotNo})",
            "REVOKE",
            "api",
            before,
            new
            {
                b.Code,
                b.LotNo,
                b.LifecycleStatus,
                b.RecallReason,
                voidCount = b.Stamps.Count(s => s.Status == StampStatus.Void),
                revokedCount = count
            },
            reason: b.RecallReason);
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<List<Stamp>> StampsAsync(string? q, int? batchId)
    {
        var query = db.Stamps.Include(s => s.Product).Include(s => s.Batch).AsQueryable();
        if (batchId.HasValue) query = query.Where(s => s.BatchId == batchId.Value);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(s => s.QrId.Contains(q) || s.Pin == q);
        return await query.OrderByDescending(s => s.Id).Take(500).AsNoTracking().ToListAsync();
    }

    public Task<List<LotteryReward>> RewardsAsync() => db.Rewards.AsNoTracking().OrderByDescending(r => r.Weight).ToListAsync();

    public async Task<StampDash> DashboardAsync()
    {
        var stamps = await db.Stamps.AsNoTracking().Include(s => s.Product).ToListAsync();
        var byProduct = stamps.GroupBy(s => s.Product.Name).Select(g => (g.Key, g.Count()))
            .OrderByDescending(x => x.Item2).Take(6).ToList();
        return new StampDash(
            await db.Products.CountAsync(),
            await db.Batches.CountAsync(),
            stamps.Count,
            stamps.Count(s => s.Status == StampStatus.Activated),
            await db.ScanLogs.CountAsync(),
            byProduct);
    }

    // ── CONSUMER (công khai) ─────────────────────────────────────────
    public async Task<List<SampleStampItem>> SampleStampsAsync(int count = 3)
    {
        var candidates = await db.Stamps.IgnoreQueryFilters()
            .AsNoTracking()
            .Include(s => s.Product)
            .Include(s => s.Batch)
            .Where(s => s.Status != StampStatus.Void)
            .OrderByDescending(s => s.Product.WarrantyMonths > 0 ? 1 : 0)
            .ThenBy(s => s.Status == StampStatus.Generated ? 0 : 1)
            .ThenBy(s => s.Id)
            .Take(120)
            .AsNoTracking().ToListAsync();

        var picked = new List<Stamp>();
        var usedProducts = new HashSet<int>();

        var freshWarranty = candidates.FirstOrDefault(s => s.Status == StampStatus.Generated && s.Product.WarrantyMonths > 0);
        if (freshWarranty != null) { picked.Add(freshWarranty); usedProducts.Add(freshWarranty.ProductId); }

        var activated = candidates.FirstOrDefault(s => s.Status == StampStatus.Activated && !usedProducts.Contains(s.ProductId));
        if (activated != null && picked.Count < count) { picked.Add(activated); usedProducts.Add(activated.ProductId); }

        foreach (var c in candidates)
        {
            if (picked.Count >= count) break;
            if (picked.Any(x => x.Id == c.Id)) continue;
            if (usedProducts.Add(c.ProductId)) picked.Add(c);
        }
        foreach (var c in candidates)
        {
            if (picked.Count >= count) break;
            if (!picked.Any(x => x.Id == c.Id)) picked.Add(c);
        }

        return picked.Select(s => new SampleStampItem(
            s.QrId,
            s.Product?.Name ?? "Sản phẩm chính hãng",
            s.Product?.Code ?? "",
            s.Batch?.LotNo ?? "",
            s.Status,
            s.Product?.WarrantyMonths ?? 0)).ToList();
    }

    public async Task<VerifyResult> VerifyAsync(string qrId, string? ip)
    {
        qrId = (qrId ?? "").Trim();
        var s = await db.Stamps.IgnoreQueryFilters()
            .Include(x => x.Product).Include(x => x.Batch)
            .FirstOrDefaultAsync(x => x.QrId == qrId);

        if (s == null)
            return new VerifyResult(false, false, "KHÔNG XÁC THỰC ĐƯỢC",
                "Mã tem không tồn tại trong hệ thống — sản phẩm có thể là HÀNG GIẢ.", null, null, null, []);

        // ghi nhận lượt quét (đếm + log) — chống giả bằng số lần/địa điểm quét bất thường
        s.ScanCount++;
        s.FirstScanAt ??= DateTime.Now;
        s.LastScanAt = DateTime.Now;
        db.ScanLogs.Add(new ScanLog { OrgId = s.OrgId, StampId = s.Id, Ip = ip, Result = "Scan" });

        var warnings = new List<string>();
        if (s.Status == StampStatus.Void) warnings.Add("Tem đã bị thu hồi/vô hiệu.");
        if (s.ScanCount > 20) warnings.Add($"Tem này đã được quét {s.ScanCount} lần — bất thường, cảnh giác hàng giả sao chép mã.");
        if (s.ActivatedAt != null) warnings.Add($"Tem đã được kích hoạt bảo hành ngày {s.ActivatedAt:dd/MM/yyyy}.");

        var genuine = s.Status != StampStatus.Void;
        await db.SaveChangesAsync();

        return new VerifyResult(true, genuine,
            genuine ? "SẢN PHẨM CHÍNH HÃNG" : "TEM ĐÃ VÔ HIỆU",
            genuine ? "Tem hợp lệ do nhà sản xuất phát hành." : "Tem này đã bị thu hồi.",
            s, s.Product, s.Batch, warnings);
    }

    public async Task<(bool ok, string msg)> ActivateAsync(string qrId, string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return (false, "Cần số điện thoại.");
        var s = await db.Stamps.IgnoreQueryFilters().Include(x => x.Product).Include(x => x.Batch)
            .FirstOrDefaultAsync(x => x.QrId == qrId.Trim());
        if (s == null) return (false, "Mã tem không tồn tại.");
        if (s.Status == StampStatus.Void) return (false, "Tem đã vô hiệu.");
        if (s.ActivatedAt != null) return (false, $"Tem đã kích hoạt bảo hành ngày {s.ActivatedAt:dd/MM/yyyy}.");

        s.ActivatedAt = DateTime.Now;
        s.ActivatedPhone = phone.Trim();
        s.Status = StampStatus.Activated;
        s.WarrantyEnd = DateTime.Today.AddMonths(s.Product?.WarrantyMonths ?? 12);
        await db.SaveChangesAsync();
        return (true, $"Kích hoạt bảo hành thành công — hết hạn {s.WarrantyEnd:dd/MM/yyyy}.");
    }

    public async Task<(bool ok, string prize)> SpinAsync(string qrId)
    {
        var s = await db.Stamps.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.QrId == qrId.Trim());
        if (s == null) return (false, "Mã tem không tồn tại.");
        if (s.Status == StampStatus.Void) return (false, "Tem đã vô hiệu.");
        if (s.HasSpun) return (false, $"Tem này đã quay thưởng: {s.PrizeWon}.");

        var rewards = await db.Rewards.IgnoreQueryFilters().Where(r => r.OrgId == s.OrgId && (r.IsLose || r.Stock > 0)).ToListAsync();
        if (rewards.Count == 0) return (false, "Chương trình chưa cấu hình quà.");

        var total = rewards.Sum(r => r.Weight);
        var roll = Random.Shared.Next(0, total);
        LotteryReward? picked = null;
        foreach (var r in rewards) { if (roll < r.Weight) { picked = r; break; } roll -= r.Weight; }
        picked ??= rewards[0];

        s.HasSpun = true;
        s.PrizeWon = picked.Name;
        if (!picked.IsLose && picked.Stock > 0) picked.Stock--;
        await db.SaveChangesAsync();
        return (true, picked.Name);
    }

    // ── TÍCH HỢP (MiniShowroom giao xe) ──────────────────────────────
    public async Task<(string qrId, string pin, string product, DateTime? warrantyEnd)> CreateVehicleStampAsync(
        string vehicleModel, string? vin, string? plate, string? buyerPhone)
    {
        vehicleModel = string.IsNullOrWhiteSpace(vehicleModel) ? "Xe Hyundai" : vehicleModel.Trim();
        // find-or-create SP theo tên mẫu xe (bảo hành xe mặc định 36 tháng)
        var product = await db.Products.FirstOrDefaultAsync(p => p.Name == vehicleModel);
        if (product == null)
        {
            product = new Product { Name = vehicleModel, Manufacturer = "Hyundai", WarrantyMonths = 36,
                Code = $"XE{await db.Products.CountAsync() + 1:D3}", Description = "Xe giao qua MiniShowroom" };
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }

        // 1 lô = 1 con tem cho đúng chiếc xe này; LotNo PHẢI = VIN (WarrantyByVinAsync tra cứu theo Batch.LotNo == vin) —
        // KHÔNG fallback sang plate, nếu không sẽ làm /api/warranty?vin=... không bao giờ tìm thấy record (đã xác nhận bug thật).
        var lotNo = !string.IsNullOrWhiteSpace(vin) ? vin.Trim() : (string.IsNullOrWhiteSpace(plate) ? "" : $"NOVIN-{plate.Trim()}");
        var batch = new StampBatch
        {
            ProductId = product.Id, LotNo = lotNo, MfgDate = DateTime.Today,
            Quantity = 1, CreatedBy = "MiniShowroom",
            Code = $"XE{DateTime.Now:yyMMddHHmm}{await db.Batches.CountAsync() + 1:D2}"
        };
        var stamp = new Stamp { ProductId = product.Id, QrId = NewQrId(), Pin = Random.Shared.Next(100000, 999999).ToString() };
        // giao xe = kích hoạt bảo hành ngay (mốc bắt đầu bảo hành = ngày giao)
        if (!string.IsNullOrWhiteSpace(buyerPhone))
        {
            stamp.Status = StampStatus.Activated;
            stamp.ActivatedAt = DateTime.Now;
            stamp.ActivatedPhone = buyerPhone.Trim();
            stamp.WarrantyEnd = DateTime.Today.AddMonths(product.WarrantyMonths);
        }
        batch.Stamps.Add(stamp);
        db.Batches.Add(batch);
        await db.SaveChangesAsync();
        return (stamp.QrId, stamp.Pin, product.Name, stamp.WarrantyEnd);
    }

    public async Task<(string batchCode, int quantity, string? firstQrId, string product)> CreateWarehouseBatchAsync(
        string productName, string lotNo, int quantity, string? manufacturer)
    {
        productName = string.IsNullOrWhiteSpace(productName) ? "Hàng hóa" : productName.Trim();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Name == productName);
        if (product == null)
        {
            product = new Product { Name = productName, Manufacturer = manufacturer ?? "MiniWMS", WarrantyMonths = 12,
                Code = $"SP{await db.Products.CountAsync() + 1:D3}", Description = "Nhập kho qua MiniWMS" };
            db.Products.Add(product); await db.SaveChangesAsync();
        }
        var batch = new StampBatch { ProductId = product.Id, LotNo = lotNo, MfgDate = DateTime.Today, CreatedBy = "MiniWMS" };
        var id = await GenerateBatchAsync(batch, quantity);   // clamp 1..5000, sinh N tem
        var b = await GetBatchAsync(id);
        return (b!.Code, b.Quantity, b.Stamps.FirstOrDefault()?.QrId, product.Name);
    }

    public async Task<VehicleWarranty?> WarrantyByVinAsync(string vin)
    {
        vin = (vin ?? "").Trim();
        if (vin.Length == 0) return null;
        // tem của xe = tem có LotNo (lô) = VIN; lấy tem mới nhất; xuyên tenant (MiniService khác org)
        var s = await db.Stamps.IgnoreQueryFilters()
            .Include(x => x.Product).Include(x => x.Batch)
            .Where(x => x.Batch.LotNo == vin)
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync();
        if (s == null) return new VehicleWarranty(false, false, "", null, null, null);
        var active = s.Status != StampStatus.Void && s.WarrantyEnd != null && s.WarrantyEnd >= DateTime.Today;
        var daysLeft = s.WarrantyEnd != null ? (int?)(s.WarrantyEnd.Value.Date - DateTime.Today).TotalDays : null;
        return new VehicleWarranty(true, active, s.Product?.Name ?? "", s.QrId, s.WarrantyEnd, daysLeft);
    }

    private static string NewQrId()
        => Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();   // 12 ký tự hex — ngắn gọn cho QR
}
