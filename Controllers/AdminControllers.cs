using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

public partial class HomeController : Controller
{
    // SPA React (admin) mặc định ở "/" (phục vụ trực tiếp, không redirect /index.html). Trang tra cứu công khai /Verify (Razor) + QR giữ nguyên cho người tiêu dùng.
    public IActionResult Index([FromServices] IWebHostEnvironment env)
        => PhysicalFile(Path.Combine(env.WebRootPath, "index.html"), "text/html; charset=utf-8");
}

public class LegacyController(IStampService svc) : Controller
{
    public async Task<IActionResult> Index() { ViewBag.Dash = await svc.DashboardAsync(); return View("~/Views/Home/Index.cshtml"); }
}

public class ProductController(IStampService svc, AppDbContext db, IInBrandBizService biz) : Controller
{
    public async Task<IActionResult> Index() => View(await svc.ProductsAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? code, string? manufacturer, int warrantyMonths, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) { TempData["Error"] = "Cần tên sản phẩm."; return View(); }
        var c = string.IsNullOrWhiteSpace(code) ? $"SP{await db.Products.CountAsync() + 1:D3}" : code.Trim();
        var res = await biz.ValidateAndCreateProductAsync(new Product
        {
            Name = name.Trim(), Code = c, Manufacturer = manufacturer, WarrantyMonths = warrantyMonths, Description = description,
            ProductCodeUser = c, ProductName = name.Trim(), ProductGrpCode = "GRP.GENERAL", ProductType = "PRODUCT",
            FlagActive = "1", FlagSell = "1", FlagBuy = "1", ValConvert = 1
        }, "web");
        if (!res.Ok) { TempData["Error"] = $"{res.Error} ({res.ErrorCode})"; return View(); }
        TempData["Success"] = "Đã tạo sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    // ── Port 1:1 Views/Mst_Product/ProductInformation.cshtml (Tạo mới hàng hóa Mst_Product) ──
    [HttpGet]
    public async Task<IActionResult> ProductInformation()
    {
        var nextNo = await db.Products.CountAsync() + 1;
        var model = new Product
        {
            OrgID = "ORG001",
            NetworkID = "NET001",
            ProductCode = $"PRD.SP{nextNo:D3}",
            ProductCodeBase = $"PRD.SP{nextNo:D3}",
            ProductCodeRoot = $"PRD.SP{nextNo:D3}",
            ProductLevelSys = "ROOTPRD",
            ProductType = "PRODUCT",
            ValConvert = 1,
            FlagSell = "1",
            FlagBuy = "1",
            FlagActive = "1",
            FlagProduct = "1",
            WarrantyMonths = 12
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductInformation(Product input)
    {
        var res = await biz.ValidateAndCreateProductAsync(input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return View(input);
        }
        TempData["Success"] = $"Đã lưu hàng hóa '{res.Data!.ProductCodeUser} — {res.Data.ProductName}'.";
        return RedirectToAction(nameof(ProductInformation_Update), new { id = res.Data.Id });
    }

    // ── Port 1:1 Views/Mst_Product/ProductInformation_Update.cshtml (Cập nhật hàng hóa Mst_Product) ──
    [HttpGet]
    public async Task<IActionResult> ProductInformation_Update(int? id, string? prcode)
    {
        var all = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.AllProducts = all;
        Product? prod = null;
        if (id.HasValue && id.Value > 0)
            prod = all.FirstOrDefault(p => p.Id == id.Value);
        else if (!string.IsNullOrWhiteSpace(prcode))
            prod = all.FirstOrDefault(p =>
                string.Equals(p.ProductCode, prcode, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.ProductCodeUser, prcode, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(p.Code, prcode, StringComparison.OrdinalIgnoreCase));
        prod ??= all.FirstOrDefault();

        if (prod == null)
        {
            TempData["Error"] = "Chưa có sản phẩm nào để cập nhật.";
            return RedirectToAction(nameof(ProductInformation));
        }
        return View(prod);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductInformation_Update(int id, ProductPatch input)
    {
        var existing = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (existing == null) return NotFound();

        // Chống mất dữ liệu 10 cột không có trên form + tôn trọng khóa L2PRD + khóa DTimeUsed
        var isL2 = string.Equals(existing.ProductLevelSys, "L2PRD", StringComparison.OrdinalIgnoreCase);
        var hasUsed = !string.IsNullOrWhiteSpace(existing.DTimeUsed);

        // Checkbox HTML không submit giá trị khi bỏ tích -> đọc rõ từ form khi không bị khóa
        input.FlagActive = Request.Form.ContainsKey("FlagActive") ? "1" : "0";
        input.FlagSell = Request.Form.ContainsKey("FlagSell") ? "1" : "0";
        input.FlagBuy = Request.Form.ContainsKey("FlagBuy") ? "1" : "0";
        input.FlagFG = Request.Form.ContainsKey("FlagFG") ? "1" : "0";
        if (!hasUsed)
        {
            input.FlagSerial = Request.Form.ContainsKey("FlagSerial") ? "1" : "0";
            input.FlagLot = Request.Form.ContainsKey("FlagLot") ? "1" : "0";
        }
        else
        {
            input.FlagSerial = null;
            input.FlagLot = null;
        }
        if (isL2)
        {
            // Khi form disabled 3 trường L2PRD, browser không gửi lên -> giữ null để không ghi đè; nếu gửi giả mạo khác giá trị cũ thì service chặn 400
            if (!Request.Form.ContainsKey("ProductType")) input.ProductType = null;
            if (!Request.Form.ContainsKey("ProductGrpCode")) input.ProductGrpCode = null;
            if (!Request.Form.ContainsKey("UnitCode")) input.UnitCode = null;
        }

        // 10 cột ẩn không có trên form MVC phải giữ nguyên null trong Patch để service KHÔNG ghi đè xóa trắng dữ liệu cũ
        if (!Request.Form.ContainsKey("ProductImagePathList")) input.ProductImagePathList = null;
        if (!Request.Form.ContainsKey("ProductFilePathList")) input.ProductFilePathList = null;
        if (!Request.Form.ContainsKey("ProductCodeNetwork")) input.ProductCodeNetwork = null;
        if (!Request.Form.ContainsKey("mpt_ProductTypeName")) input.mpt_ProductTypeName = null;
        if (!Request.Form.ContainsKey("mvat_VATRate")) input.mvat_VATRate = null;
        if (!Request.Form.ContainsKey("ProductDelType")) input.ProductDelType = null;
        if (!Request.Form.ContainsKey("DTimeUsed")) input.DTimeUsed = null;
        if (!Request.Form.ContainsKey("SolutionCode")) input.SolutionCode = null;
        if (!Request.Form.ContainsKey("ppdtl_ValPrice")) input.ppdtl_ValPrice = null;
        if (!Request.Form.ContainsKey("ELTSMSTId")) input.ELTSMSTId = null;

        var res = await biz.ValidateAndUpdateProductAsync(id, input, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            ViewBag.AllProducts = await db.Products.OrderBy(p => p.Code).ToListAsync();
            return View(existing);
        }

        TempData["Success"] = $"Đã cập nhật hàng hóa '{res.Data!.ProductCodeUser} — {res.Data.ProductName}'.";
        return RedirectToAction(nameof(ProductInformation_Update), new { id = res.Data.Id });
    }
}

public class BatchController(IStampService svc) : Controller
{
    public async Task<IActionResult> Index() => View(await svc.BatchesAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await svc.ProductsAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int productId, string lotNo, DateTime mfgDate, int quantity)
    {
        if (productId <= 0) { TempData["Error"] = "Chọn sản phẩm."; ViewBag.Products = await svc.ProductsAsync(); return View(); }
        var id = await svc.GenerateBatchAsync(new StampBatch { ProductId = productId, LotNo = lotNo ?? "", MfgDate = mfgDate == default ? DateTime.Today : mfgDate, CreatedBy = "web" }, quantity);
        TempData["Success"] = $"Đã sinh {quantity} tem QR.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    public async Task<IActionResult> Detail(int id)
    {
        var b = await svc.GetBatchAsync(id);
        if (b == null) return NotFound();
        return View(b);
    }
}

public class StampController(IStampService svc) : Controller
{
    public async Task<IActionResult> Index(string? q, int? batchId)
    {
        ViewBag.Q = q; ViewBag.BatchId = batchId;
        return View(await svc.StampsAsync(q, batchId));
    }

    // Ảnh QR của 1 tem (mã hóa link tra cứu công khai)
    public IActionResult Qr(string code, int px = 6)
    {
        var url = $"{Request.Scheme}://{Request.Host}/Verify?code={code}";
        return File(QrService.PngBytes(url, px), "image/png");
    }
}
