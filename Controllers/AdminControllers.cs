using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

public class HomeController : Controller
{
    // SPA React (admin) mặc định ở "/". Trang tra cứu công khai /Verify (Razor) + QR giữ nguyên cho người tiêu dùng.
    public IActionResult Index() => Redirect("/index.html");
}

public class LegacyController(IStampService svc) : Controller
{
    public async Task<IActionResult> Index() { ViewBag.Dash = await svc.DashboardAsync(); return View("~/Views/Home/Index.cshtml"); }
}

public class ProductController(IStampService svc, AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await svc.ProductsAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? code, string? manufacturer, int warrantyMonths, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) { TempData["Error"] = "Cần tên sản phẩm."; return View(); }
        var c = string.IsNullOrWhiteSpace(code) ? $"SP{await db.Products.CountAsync() + 1:D3}" : code.Trim();
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await svc.CreateProductAsync(new Product
        {
            Name = name.Trim(), Code = c, Manufacturer = manufacturer, WarrantyMonths = warrantyMonths, Description = description,
            OrgID = "ORG001", NetworkID = "NET001", ProductCode = "PRD." + c, ProductCodeBase = "PRD." + c, ProductCodeRoot = "PRD." + c,
            ProductCodeUser = c, ProductName = name.Trim(), ProductLevelSys = "ROOTPRD", ProductType = "PRODUCT",
            FlagActive = "1", FlagSell = "1", FlagBuy = "1", ValConvert = 1,
            CreateBy = "web", CreateDTimeUTC = nowUtc, LUBy = "web", LUDTimeUTC = nowUtc, LogLUBy = "web", LogLUDTimeUTC = nowUtc
        });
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
        var prodType = (input.ProductType ?? "").Trim();
        var prodCodeUser = (input.ProductCodeUser ?? input.Code ?? "").Trim();
        var prodName = (input.ProductName ?? input.Name ?? "").Trim();
        var prodGrp = (input.ProductGrpCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(prodType)) { TempData["Error"] = "Chưa chọn loại hàng!"; return View(input); }
        if (string.IsNullOrWhiteSpace(prodCodeUser)) { TempData["Error"] = "Mã hàng không được trống!"; return View(input); }
        if (string.IsNullOrWhiteSpace(prodName)) { TempData["Error"] = "Tên hàng không được trống!"; return View(input); }
        if (string.IsNullOrWhiteSpace(prodGrp)) { TempData["Error"] = "Chưa chọn nhóm hàng!"; return View(input); }
        if (input.FlagSerial == "1" && input.ValConvert != 0 && input.ValConvert != 1)
        {
            TempData["Error"] = "Cờ quản lý Serial không có đơn vị quy đổi!";
            return View(input);
        }
        if (input.UPBuy < 0 || input.UPSell < 0 || input.QtyMinSt < 0 || input.QtyEffSt < 0 || input.QtyMaxSt < 0)
        {
            TempData["Error"] = "Giá mua/bán và định mức tồn kho không được âm!";
            return View(input);
        }

        if (await db.Products.AnyAsync(p => EF.Functions.Like(p.Code, prodCodeUser) || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, prodCodeUser))))
        {
            TempData["Error"] = $"Mã hàng hóa '{prodCodeUser}' đã tồn tại! (Mst_Product_CheckDB_ProductCodeUserExist)";
            return View(input);
        }

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var sysCode = string.IsNullOrWhiteSpace(input.ProductCode) ? "PRD." + prodCodeUser : input.ProductCode.Trim();
        input.Code = prodCodeUser;
        input.Name = prodName;
        input.ProductCodeUser = prodCodeUser;
        input.ProductName = prodName;
        input.ProductCode = sysCode;
        input.ProductCodeBase = string.IsNullOrWhiteSpace(input.ProductCodeBase) ? sysCode : input.ProductCodeBase.Trim();
        input.ProductCodeRoot = string.IsNullOrWhiteSpace(input.ProductCodeRoot) ? sysCode : input.ProductCodeRoot.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.ProductLevelSys = string.IsNullOrWhiteSpace(input.ProductLevelSys) ? "ROOTPRD" : input.ProductLevelSys.Trim();
        input.ProductType = string.IsNullOrWhiteSpace(input.ProductType) ? "PRODUCT" : input.ProductType.Trim();
        input.ValConvert = input.ValConvert <= 0 ? 1 : input.ValConvert;
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.FlagSell = input.FlagSell == "1" ? "1" : "0";
        input.FlagBuy = input.FlagBuy == "1" ? "1" : "0";
        input.FlagLot = input.FlagLot == "1" ? "1" : "0";
        input.FlagSerial = input.FlagSerial == "1" ? "1" : "0";
        input.FlagFG = input.FlagFG == "1" ? "1" : "0";
        input.FlagProduct = input.FlagProduct == "0" ? "0" : "1";
        input.Manufacturer = string.IsNullOrWhiteSpace(input.Manufacturer) ? input.mb_BrandName : input.Manufacturer.Trim();
        input.Description = string.IsNullOrWhiteSpace(input.Description) ? input.Remark : input.Description.Trim();
        input.CodeGuid = string.IsNullOrWhiteSpace(input.CodeGuid) ? Guid.NewGuid().ToString("N") : input.CodeGuid;
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? "web" : input.CreateBy;
        input.CreateDTimeUTC = nowUtc;
        input.LUBy = "web";
        input.LUDTimeUTC = nowUtc;
        input.LogLUBy = "web";
        input.LogLUDTimeUTC = nowUtc;

        db.Products.Add(input);
        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã lưu hàng hóa '{input.ProductCodeUser} — {input.ProductName}'.";
        return RedirectToAction(nameof(ProductInformation_Update), new { id = input.Id });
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
    public async Task<IActionResult> ProductInformation_Update(int id, Product input)
    {
        var existing = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (existing == null) return NotFound();

        var prodName = (input.ProductName ?? input.Name ?? "").Trim();
        var prodCodeUser = (input.ProductCodeUser ?? input.Code ?? existing.Code).Trim();
        if (string.IsNullOrWhiteSpace(prodName))
        {
            TempData["Error"] = "Tên hàng hóa (ProductName) không được để trống.";
            ViewBag.AllProducts = await db.Products.OrderBy(p => p.Code).ToListAsync();
            return View(existing);
        }

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        existing.Code = prodCodeUser;
        existing.Name = prodName;
        existing.Manufacturer = string.IsNullOrWhiteSpace(input.Manufacturer) ? input.mb_BrandName ?? existing.Manufacturer : input.Manufacturer.Trim();
        existing.Description = string.IsNullOrWhiteSpace(input.Description) ? input.Remark ?? existing.Description : input.Description.Trim();
        existing.WarrantyMonths = input.WarrantyMonths;

        existing.OrgID = input.OrgID ?? existing.OrgID;
        existing.NetworkID = input.NetworkID ?? existing.NetworkID;
        existing.ProductCode = string.IsNullOrWhiteSpace(input.ProductCode) ? existing.ProductCode : input.ProductCode.Trim();
        existing.ProductLevelSys = input.ProductLevelSys ?? existing.ProductLevelSys;
        existing.ProductCodeUser = prodCodeUser;
        existing.BrandCode = input.BrandCode;
        existing.mb_BrandName = input.mb_BrandName;
        existing.ProductType = input.ProductType ?? existing.ProductType;
        existing.mpt_ProductType = input.mpt_ProductType ?? input.ProductType;
        existing.mpt_ProductTypeName = input.mpt_ProductTypeName;
        existing.ProductGrpCode = input.ProductGrpCode;
        existing.mpg_ProductGrpName = input.mpg_ProductGrpName;
        existing.ProductName = prodName;
        existing.ProductNameEN = input.ProductNameEN;
        existing.ProductBarCode = input.ProductBarCode;
        existing.ProductCodeNetwork = input.ProductCodeNetwork;
        existing.ProductCodeBase = input.ProductCodeBase ?? existing.ProductCodeBase;
        existing.ProductCodeRoot = input.ProductCodeRoot ?? existing.ProductCodeRoot;
        existing.ProductImagePathList = input.ProductImagePathList;
        existing.ProductFilePathList = input.ProductFilePathList;
        existing.FlagSerial = input.FlagSerial == "1" ? "1" : "0";
        existing.FlagLot = input.FlagLot == "1" ? "1" : "0";
        existing.ValConvert = input.ValConvert <= 0 ? 1 : input.ValConvert;
        existing.VATRateCode = input.VATRateCode;
        existing.mvat_VATRate = input.mvat_VATRate;
        existing.UnitCode = input.UnitCode;
        existing.FlagSell = input.FlagSell == "1" ? "1" : "0";
        existing.FlagBuy = input.FlagBuy == "1" ? "1" : "0";
        existing.UPBuy = input.UPBuy;
        existing.UPSell = input.UPSell;
        existing.QtyMaxSt = input.QtyMaxSt;
        existing.QtyMinSt = input.QtyMinSt;
        existing.QtyEffSt = input.QtyEffSt;
        existing.ListOfPrdDynamicFieldValue = input.ListOfPrdDynamicFieldValue;
        existing.ProductStd = input.ProductStd;
        existing.ProductExpiry = input.ProductExpiry;
        existing.ProductQuyCach = input.ProductQuyCach;
        existing.ProductMnfUrl = input.ProductMnfUrl;
        existing.ProductIntro = input.ProductIntro;
        existing.ProductUserGuide = input.ProductUserGuide;
        existing.ProductDrawing = input.ProductDrawing;
        existing.ProductOrigin = input.ProductOrigin;
        existing.FlagFG = input.FlagFG == "1" ? "1" : "0";
        existing.FlagActive = input.FlagActive == "1" ? "1" : "0";
        existing.Remark = input.Remark;
        existing.ListAttribute = input.ListAttribute;
        existing.ListBOM = input.ListBOM;
        existing.ProductDelType = input.ProductDelType;
        existing.DTimeUsed = input.DTimeUsed;
        existing.CustomField1 = input.CustomField1;
        existing.CustomField2 = input.CustomField2;
        existing.CustomField3 = input.CustomField3;
        existing.CustomField4 = input.CustomField4;
        existing.CustomField5 = input.CustomField5;
        existing.SolutionCode = input.SolutionCode;
        existing.GTIN = input.GTIN;
        existing.SSCCType = input.SSCCType;
        existing.FlagProduct = input.FlagProduct == "0" ? "0" : "1";
        existing.ppdtl_ValPrice = input.ppdtl_ValPrice;
        existing.ELTSMSTId = input.ELTSMSTId;
        existing.FunctionActionType = "UPDATE";
        existing.LUBy = "web";
        existing.LUDTimeUTC = nowUtc;
        existing.LogLUBy = "web";
        existing.LogLUDTimeUTC = nowUtc;

        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật hàng hóa '{existing.ProductCodeUser} — {existing.ProductName}'.";
        return RedirectToAction(nameof(ProductInformation_Update), new { id = existing.Id });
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
