using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// API JSON cho SPA React (admin) và các màn hình port 1:1 từ InBrandCloud (Mst_Product, Mst_Customer, InvF_InventoryOutDtl).
/// Đủ 3 tầng: Bảng & cột (100%), Nghiệp vụ (guard + mã lỗi Biz + công thức + vòng đời PENDING/APPROVE/CANCEL), Projection trả đủ cột.
/// </summary>
[ApiController]
[Route("api/v1")]
[Produces("application/json")]
public class ApiV1Controller(IStampService svc, AppDbContext db, ICache cache, ITenantContext tenant) : ControllerBase
{
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRx = new(@"^[0-9+\-\s().]{7,18}$", RegexOptions.Compiled);

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var key = $"stamp:dash:{tenant.OrgId}";
        var hit = await cache.GetAsync<DashDto>(key);
        if (hit != null) { Response.Headers["X-Cache"] = "HIT"; return Ok(hit); }
        var d = await svc.DashboardAsync();
        var dto = new DashDto(d.Products, d.Batches, d.Stamps, d.Activated, d.Scans,
            d.ByProduct.Select(x => new ByProductDto(x.Product, x.Count)).ToList());
        await cache.SetAsync(key, dto, TimeSpan.FromSeconds(30));
        Response.Headers["X-Cache"] = "MISS";
        return Ok(dto);
    }

    // ── Mst_Product (68 cột nguồn + 6 cột MiniStamp gốc) ─────────────────────────────────────
    private static object ProjectProduct(Product p) => new
    {
        p.Id, p.Code, p.Name, p.Manufacturer, p.Description, p.WarrantyMonths,
        p.OrgID, p.ProductCode, p.NetworkID, p.ProductLevelSys, p.ProductCodeUser,
        p.BrandCode, p.ProductType, p.ProductGrpCode, p.ProductName, p.ProductNameEN,
        p.ProductBarCode, p.ProductCodeNetwork, p.ProductCodeBase, p.ProductCodeRoot,
        p.ProductImagePathList, p.ProductFilePathList, p.FlagSerial, p.FlagLot,
        p.ValConvert, p.VATRateCode, p.UnitCode, p.FlagSell, p.FlagBuy,
        p.UPBuy, p.UPSell, p.QtyMaxSt, p.QtyMinSt, p.QtyEffSt,
        p.ListOfPrdDynamicFieldValue, p.ProductStd, p.ProductExpiry, p.ProductQuyCach,
        p.ProductMnfUrl, p.ProductIntro, p.ProductUserGuide, p.ProductDrawing, p.ProductOrigin,
        p.FlagFG, p.CreateDTimeUTC, p.CreateBy, p.LUDTimeUTC, p.LUBy,
        p.FlagActive, p.Remark, p.LogLUDTimeUTC, p.LogLUBy,
        p.ListAttribute, p.ListBOM, p.ProductDelType,
        p.mb_BrandName, p.mpg_ProductGrpName, p.mpt_ProductType, p.mpt_ProductTypeName, p.mvat_VATRate,
        p.DTimeUsed, p.CustomField1, p.CustomField2, p.CustomField3, p.CustomField4, p.CustomField5,
        p.SolutionCode, p.CodeGuid, p.GTIN, p.SSCCType, p.FlagProduct, p.ppdtl_ValPrice,
        p.ELTSMSTId, p.FunctionActionType
    };

    [HttpGet("products")]
    public async Task<IActionResult> Products([FromQuery] string? q, [FromQuery] string? productType, [FromQuery] string? flagActive)
    {
        var query = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(p => EF.Functions.Like(p.Name, pat)
                                  || EF.Functions.Like(p.Code, pat)
                                  || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat))
                                  || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                                  || (p.ProductBarCode != null && EF.Functions.Like(p.ProductBarCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(productType))
            query = query.Where(p => p.ProductType != null && EF.Functions.Like(p.ProductType, productType.Trim()));
        if (!string.IsNullOrWhiteSpace(flagActive))
            query = query.Where(p => p.FlagActive == flagActive.Trim());

        var rows = await query.OrderBy(p => p.Code).ToListAsync();
        return Ok(rows.Select(ProjectProduct));
    }

    [HttpGet("products/{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
        return p == null
            ? NotFound(new { errorCode = "Mst_Product_CheckDB_ProductCodeNotFound", error = "Không tìm thấy sản phẩm." })
            : Ok(ProjectProduct(p));
    }

    /// <summary>Đồng bộ danh mục sản phẩm từ MiniPIM (nguồn master data) — upsert theo mã.</summary>
    [HttpPost("products/import-pim")]
    public async Task<IActionResult> ImportFromPim()
    {
        try
        {
            var (added, updated, total) = await svc.ImportFromPimAsync();
            return Ok(new { ok = true, added, updated, total, msg = $"Đồng bộ từ PIM: +{added} mới, {updated} cập nhật ({total} SP)." });
        }
        catch (Exception ex) { return BadRequest(new { ok = false, error = "Không kết nối được MiniPIM: " + ex.Message }); }
    }

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] ProductReq r)
    {
        // Guard 1:1 từ Mst_Product.js:83-86,125 & Biz/Product/Product.cs:4218,4304
        var prodName = (r.ProductName ?? r.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prodName))
            return BadRequest(new { errorCode = "Mst_Product_Input_ProductNameRequired", error = "Tên hàng không được trống!" });

        var code = (r.ProductCodeUser ?? r.Code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code)) code = $"SP{await db.Products.CountAsync() + 1:D3}";
        var sysCode = string.IsNullOrWhiteSpace(r.ProductCode) ? "PRD." + code : r.ProductCode.Trim();

        if (r.FlagSerial == "1" && r.ValConvert != 0 && r.ValConvert != 1)
            return BadRequest(new { errorCode = "Mst_Product_InvalidSerialUnitConvert", error = "Cờ quản lý Serial không có đơn vị quy đổi!" });
        if (r.UPBuy < 0 || r.UPSell < 0 || r.QtyMinSt < 0 || r.QtyEffSt < 0 || r.QtyMaxSt < 0)
            return BadRequest(new { errorCode = "Mst_Product_InvalidNumericRange", error = "Giá mua/bán và định mức tồn kho không được âm!" });

        if (await db.Products.AnyAsync(p => EF.Functions.Like(p.Code, code) || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, code))))
            return BadRequest(new { errorCode = "Mst_Product_CheckDB_ProductCodeUserExist", error = $"Mã hàng hóa '{code}' đã tồn tại!" });
        if (await db.Products.AnyAsync(p => p.ProductCode != null && EF.Functions.Like(p.ProductCode, sysCode)))
            return BadRequest(new { errorCode = "Mst_Product_CheckDB_ProductCodeExist", error = $"Mã hệ thống '{sysCode}' đã tồn tại!" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var entity = new Product
        {
            Code = code,
            Name = prodName,
            Manufacturer = r.Manufacturer ?? r.mb_BrandName,
            Description = r.Description ?? r.Remark,
            WarrantyMonths = r.WarrantyMonths <= 0 ? 12 : r.WarrantyMonths,
            OrgID = string.IsNullOrWhiteSpace(r.OrgID) ? "ORG001" : r.OrgID.Trim(),
            ProductCode = sysCode,
            NetworkID = string.IsNullOrWhiteSpace(r.NetworkID) ? "NET001" : r.NetworkID.Trim(),
            ProductLevelSys = string.IsNullOrWhiteSpace(r.ProductLevelSys) ? "ROOTPRD" : r.ProductLevelSys.Trim(),
            ProductCodeUser = code,
            BrandCode = r.BrandCode,
            ProductType = string.IsNullOrWhiteSpace(r.ProductType) ? "PRODUCT" : r.ProductType.Trim(),
            ProductGrpCode = r.ProductGrpCode,
            ProductName = prodName,
            ProductNameEN = r.ProductNameEN,
            ProductBarCode = r.ProductBarCode,
            ProductCodeNetwork = r.ProductCodeNetwork,
            ProductCodeBase = string.IsNullOrWhiteSpace(r.ProductCodeBase) ? sysCode : r.ProductCodeBase.Trim(),
            ProductCodeRoot = string.IsNullOrWhiteSpace(r.ProductCodeRoot) ? sysCode : r.ProductCodeRoot.Trim(),
            ProductImagePathList = r.ProductImagePathList,
            ProductFilePathList = r.ProductFilePathList,
            FlagSerial = r.FlagSerial ?? "0",
            FlagLot = r.FlagLot ?? "0",
            ValConvert = r.ValConvert <= 0 ? 1 : r.ValConvert,
            VATRateCode = r.VATRateCode,
            UnitCode = r.UnitCode,
            FlagSell = r.FlagSell ?? "1",
            FlagBuy = r.FlagBuy ?? "1",
            UPBuy = r.UPBuy,
            UPSell = r.UPSell,
            QtyMaxSt = r.QtyMaxSt,
            QtyMinSt = r.QtyMinSt,
            QtyEffSt = r.QtyEffSt,
            ListOfPrdDynamicFieldValue = r.ListOfPrdDynamicFieldValue,
            ProductStd = r.ProductStd,
            ProductExpiry = r.ProductExpiry,
            ProductQuyCach = r.ProductQuyCach,
            ProductMnfUrl = r.ProductMnfUrl,
            ProductIntro = r.ProductIntro,
            ProductUserGuide = r.ProductUserGuide,
            ProductDrawing = r.ProductDrawing,
            ProductOrigin = r.ProductOrigin,
            FlagFG = r.FlagFG ?? "0",
            CreateDTimeUTC = r.CreateDTimeUTC ?? nowUtc,
            CreateBy = r.CreateBy ?? "api",
            LUDTimeUTC = nowUtc,
            LUBy = r.LUBy ?? "api",
            FlagActive = r.FlagActive ?? "1",
            Remark = r.Remark,
            LogLUDTimeUTC = nowUtc,
            LogLUBy = r.LogLUBy ?? "api",
            ListAttribute = r.ListAttribute,
            ListBOM = r.ListBOM,
            ProductDelType = r.ProductDelType,
            mb_BrandName = r.mb_BrandName,
            mpg_ProductGrpName = r.mpg_ProductGrpName,
            mpt_ProductType = r.mpt_ProductType ?? r.ProductType,
            mpt_ProductTypeName = r.mpt_ProductTypeName,
            mvat_VATRate = r.mvat_VATRate,
            DTimeUsed = r.DTimeUsed,
            CustomField1 = r.CustomField1,
            CustomField2 = r.CustomField2,
            CustomField3 = r.CustomField3,
            CustomField4 = r.CustomField4,
            CustomField5 = r.CustomField5,
            SolutionCode = r.SolutionCode,
            CodeGuid = r.CodeGuid ?? Guid.NewGuid().ToString("N"),
            GTIN = r.GTIN,
            SSCCType = r.SSCCType,
            FlagProduct = r.FlagProduct ?? "1",
            ppdtl_ValPrice = r.ppdtl_ValPrice,
            ELTSMSTId = r.ELTSMSTId,
            FunctionActionType = r.FunctionActionType ?? "CREATE"
        };

        var id = await svc.CreateProductAsync(entity);
        return Ok(new { id, product = ProjectProduct(entity) });
    }

    [HttpPut("products/{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductReq r)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound(new { errorCode = "Mst_Product_CheckDB_ProductCodeNotFound", error = "Không tìm thấy sản phẩm." });

        var prodName = (r.ProductName ?? r.Name ?? p.ProductName ?? p.Name).Trim();
        var code = (r.ProductCodeUser ?? r.Code ?? p.ProductCodeUser ?? p.Code).Trim();
        if (string.IsNullOrWhiteSpace(prodName))
            return BadRequest(new { errorCode = "Mst_Product_Input_ProductNameRequired", error = "Tên hàng không được trống!" });
        if ((r.FlagSerial ?? p.FlagSerial) == "1" && r.ValConvert > 0 && r.ValConvert != 1)
            return BadRequest(new { errorCode = "Mst_Product_InvalidSerialUnitConvert", error = "Cờ quản lý Serial không có đơn vị quy đổi!" });
        if (r.UPBuy < 0 || r.UPSell < 0 || r.QtyMinSt < 0 || r.QtyEffSt < 0 || r.QtyMaxSt < 0)
            return BadRequest(new { errorCode = "Mst_Product_InvalidNumericRange", error = "Giá mua/bán và định mức tồn kho không được âm!" });

        if (!string.Equals(code, p.Code, StringComparison.OrdinalIgnoreCase) &&
            await db.Products.AnyAsync(x => x.Id != id && EF.Functions.Like(x.Code, code)))
            return BadRequest(new { errorCode = "Mst_Product_CheckDB_ProductCodeUserExist", error = $"Mã hàng hóa '{code}' đã tồn tại!" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        p.Code = code;
        p.Name = prodName;
        p.Manufacturer = r.Manufacturer ?? r.mb_BrandName ?? p.Manufacturer;
        p.Description = r.Description ?? r.Remark ?? p.Description;
        if (r.WarrantyMonths > 0) p.WarrantyMonths = r.WarrantyMonths;

        if (r.OrgID != null) p.OrgID = r.OrgID;
        if (r.ProductCode != null) p.ProductCode = r.ProductCode;
        if (r.NetworkID != null) p.NetworkID = r.NetworkID;
        if (r.ProductLevelSys != null) p.ProductLevelSys = r.ProductLevelSys;
        p.ProductCodeUser = code;
        if (r.BrandCode != null) p.BrandCode = r.BrandCode;
        if (r.ProductType != null) p.ProductType = r.ProductType;
        if (r.ProductGrpCode != null) p.ProductGrpCode = r.ProductGrpCode;
        p.ProductName = prodName;
        if (r.ProductNameEN != null) p.ProductNameEN = r.ProductNameEN;
        if (r.ProductBarCode != null) p.ProductBarCode = r.ProductBarCode;
        if (r.ProductCodeNetwork != null) p.ProductCodeNetwork = r.ProductCodeNetwork;
        if (r.ProductCodeBase != null) p.ProductCodeBase = r.ProductCodeBase;
        if (r.ProductCodeRoot != null) p.ProductCodeRoot = r.ProductCodeRoot;
        if (r.ProductImagePathList != null) p.ProductImagePathList = r.ProductImagePathList;
        if (r.ProductFilePathList != null) p.ProductFilePathList = r.ProductFilePathList;
        if (r.FlagSerial != null) p.FlagSerial = r.FlagSerial;
        if (r.FlagLot != null) p.FlagLot = r.FlagLot;
        if (r.ValConvert > 0) p.ValConvert = r.ValConvert;
        if (r.VATRateCode != null) p.VATRateCode = r.VATRateCode;
        if (r.UnitCode != null) p.UnitCode = r.UnitCode;
        if (r.FlagSell != null) p.FlagSell = r.FlagSell;
        if (r.FlagBuy != null) p.FlagBuy = r.FlagBuy;
        p.UPBuy = r.UPBuy;
        p.UPSell = r.UPSell;
        p.QtyMaxSt = r.QtyMaxSt;
        p.QtyMinSt = r.QtyMinSt;
        p.QtyEffSt = r.QtyEffSt;
        if (r.ListOfPrdDynamicFieldValue != null) p.ListOfPrdDynamicFieldValue = r.ListOfPrdDynamicFieldValue;
        if (r.ProductStd != null) p.ProductStd = r.ProductStd;
        if (r.ProductExpiry != null) p.ProductExpiry = r.ProductExpiry;
        if (r.ProductQuyCach != null) p.ProductQuyCach = r.ProductQuyCach;
        if (r.ProductMnfUrl != null) p.ProductMnfUrl = r.ProductMnfUrl;
        if (r.ProductIntro != null) p.ProductIntro = r.ProductIntro;
        if (r.ProductUserGuide != null) p.ProductUserGuide = r.ProductUserGuide;
        if (r.ProductDrawing != null) p.ProductDrawing = r.ProductDrawing;
        if (r.ProductOrigin != null) p.ProductOrigin = r.ProductOrigin;
        if (r.FlagFG != null) p.FlagFG = r.FlagFG;
        if (r.FlagActive != null) p.FlagActive = r.FlagActive;
        if (r.Remark != null) p.Remark = r.Remark;
        if (r.ListAttribute != null) p.ListAttribute = r.ListAttribute;
        if (r.ListBOM != null) p.ListBOM = r.ListBOM;
        if (r.ProductDelType != null) p.ProductDelType = r.ProductDelType;
        if (r.mb_BrandName != null) p.mb_BrandName = r.mb_BrandName;
        if (r.mpg_ProductGrpName != null) p.mpg_ProductGrpName = r.mpg_ProductGrpName;
        if (r.mpt_ProductType != null) p.mpt_ProductType = r.mpt_ProductType;
        if (r.mpt_ProductTypeName != null) p.mpt_ProductTypeName = r.mpt_ProductTypeName;
        if (r.mvat_VATRate != null) p.mvat_VATRate = r.mvat_VATRate;
        if (r.DTimeUsed != null) p.DTimeUsed = r.DTimeUsed;
        if (r.CustomField1 != null) p.CustomField1 = r.CustomField1;
        if (r.CustomField2 != null) p.CustomField2 = r.CustomField2;
        if (r.CustomField3 != null) p.CustomField3 = r.CustomField3;
        if (r.CustomField4 != null) p.CustomField4 = r.CustomField4;
        if (r.CustomField5 != null) p.CustomField5 = r.CustomField5;
        if (r.SolutionCode != null) p.SolutionCode = r.SolutionCode;
        if (r.CodeGuid != null) p.CodeGuid = r.CodeGuid;
        if (r.GTIN != null) p.GTIN = r.GTIN;
        if (r.SSCCType != null) p.SSCCType = r.SSCCType;
        if (r.FlagProduct != null) p.FlagProduct = r.FlagProduct;
        if (r.ppdtl_ValPrice != null) p.ppdtl_ValPrice = r.ppdtl_ValPrice;
        if (r.ELTSMSTId != null) p.ELTSMSTId = r.ELTSMSTId;
        p.FunctionActionType = r.FunctionActionType ?? "UPDATE";
        p.LUBy = r.LUBy ?? "api";
        p.LUDTimeUTC = nowUtc;
        p.LogLUBy = r.LogLUBy ?? "api";
        p.LogLUDTimeUTC = nowUtc;

        await db.SaveChangesAsync();
        return Ok(ProjectProduct(p));
    }

    // ── Mst_Customer (76 cột nguồn + guard Mst_Customer.js:111-191 + Biz/Customer/Customer.cs:969-1053) ──
    private static object ProjectCustomer(MstCustomer c) => new
    {
        c.Id,
        c.OrgID, c.CustomerCodeSys, c.NetworkID, c.CustomerCode, c.CustomerType,
        c.CustomerGrpCode, c.CustomerSourceCode, c.CustomerName, c.CustomerNameEN,
        c.CustomerGender, c.CustomerPhoneNo, c.CustomerMobilePhone,
        c.ProvinceCode, c.DistrictCode, c.WardCode, c.AreaCode,
        c.CustomerAvatarName, c.CustomerAvatarSpec, c.FlagCustomerAvatarPath, c.CustomerAvatarPath,
        c.CustomerAddress, c.CustomerEmail, c.CustomerDateOfBirth,
        c.GovIDType, c.GovIDCardNo, c.GovIDCardDate, c.GovIDCardPlace,
        c.TaxCode, c.BankCode, c.BankName, c.BankAccountNo,
        c.RepresentName, c.RepresentPosition, c.UserCodeOwner,
        c.ContactName, c.ContactPhone, c.ContactEmail, c.Fax, c.Facebook,
        c.InvoiceCustomerName, c.InvoiceCustomerAddress, c.InvoiceOrgName, c.InvoiceEmailSend,
        c.MST, c.ListOfCustDynamicFieldValue,
        c.FlagDealer, c.FlagSupplier, c.FlagEndUser, c.FlagShipper, c.FlagBank, c.FlagInsurrance,
        c.DTimeUsed, c.CreateDTimeUTC, c.CreateBy, c.LUDTimeUTC, c.LUBy,
        c.FlagActive, c.GLN, c.Remark, c.Coordinates, c.LogLUDTimeUTC, c.LogLUBy,
        c.Org_NNTFullName, c.Network_NNTFullName,
        c.mct_CustomerTypeName, c.mcg_CustomerGrpName, c.mcs_CustomerSourceName,
        c.mp_ProvinceName, c.md_DistrictName, c.mw_WardName, c.ma_AreaName, c.mg_GovIDTypeName,
        c.SolutionCode, c.FunctionActionType, c.OrgIDCTMInvoice, c.CTMCodeSysInvoice
    };

    private static string? ValidateCustomerInput(CustomerReq r, bool requireCode)
    {
        if (requireCode && string.IsNullOrWhiteSpace(r.CustomerCode)) return "Mã khách hàng không được trống!";
        if (string.IsNullOrWhiteSpace(r.CustomerName)) return "Tên khách hàng không được trống!";
        if (!string.IsNullOrWhiteSpace(r.ContactEmail) && !EmailRx.IsMatch(r.ContactEmail.Trim())) return "Email liên hệ không hợp lệ!";
        if (!string.IsNullOrWhiteSpace(r.InvoiceEmailSend) && !EmailRx.IsMatch(r.InvoiceEmailSend.Trim())) return "Email nhận HĐ không hợp lệ!";
        if (!string.IsNullOrWhiteSpace(r.CustomerPhoneNo) && !PhoneRx.IsMatch(r.CustomerPhoneNo.Trim())) return "Số diện thoại cố dịnh không hợp lệ!";
        if (!string.IsNullOrWhiteSpace(r.CustomerMobilePhone) && !PhoneRx.IsMatch(r.CustomerMobilePhone.Trim())) return "Số diện thoại di động không hợp lệ!";
        if (!string.IsNullOrWhiteSpace(r.ContactPhone) && !PhoneRx.IsMatch(r.ContactPhone.Trim())) return "Số diện thoại người liên hệ không hợp lệ!";
        return null;
    }

    [HttpGet("customers")]
    public async Task<IActionResult> Customers(
        [FromQuery] string? customerName, [FromQuery] string? customerType,
        [FromQuery] string? customerGrpCode, [FromQuery] string? customerSourceCode,
        [FromQuery] string? customerMobilePhone, [FromQuery] string? contactEmail,
        [FromQuery] string? flagDealer, [FromQuery] string? flagSupplier,
        [FromQuery] string? flagShipper, [FromQuery] string? flagEndUser,
        [FromQuery] string? flagBank, [FromQuery] string? flagInsurrance)
    {
        // Toán tử 1:1 theo Mst_CustomerController.cs:345-429:
        // - customerType / customerGrpCode / customerSourceCode: exact "=" (hỗ trợ nhiều giá trị cách nhau bởi dấu phẩy → OR)
        // - customerName: LIKE %...% trên CustomerName OR CustomerCode
        // - customerMobilePhone / contactEmail: LIKE %...%
        // - 6 cờ FlagDealer..FlagInsurrance: "=" ghép OR khi có chọn
        var q = db.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var pat = $"%{customerName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat) || EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(customerType))
        {
            var types = customerType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerType != null && types.Contains(x.CustomerType));
        }
        if (!string.IsNullOrWhiteSpace(customerGrpCode))
        {
            var grps = customerGrpCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerGrpCode != null && grps.Contains(x.CustomerGrpCode));
        }
        if (!string.IsNullOrWhiteSpace(customerSourceCode))
        {
            var srcs = customerSourceCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = q.Where(x => x.CustomerSourceCode != null && srcs.Contains(x.CustomerSourceCode));
        }
        if (!string.IsNullOrWhiteSpace(customerMobilePhone))
            q = q.Where(x => x.CustomerMobilePhone != null && EF.Functions.Like(x.CustomerMobilePhone, $"%{customerMobilePhone.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(contactEmail))
            q = q.Where(x => x.ContactEmail != null && EF.Functions.Like(x.ContactEmail, $"%{contactEmail.Trim()}%"));

        bool fDealer = flagDealer == "1", fSupplier = flagSupplier == "1", fShipper = flagShipper == "1",
             fEndUser = flagEndUser == "1", fBank = flagBank == "1", fInsur = flagInsurrance == "1";
        if (fDealer || fSupplier || fShipper || fEndUser || fBank || fInsur)
        {
            q = q.Where(x => (fDealer && x.FlagDealer == "1")
                          || (fSupplier && x.FlagSupplier == "1")
                          || (fShipper && x.FlagShipper == "1")
                          || (fEndUser && x.FlagEndUser == "1")
                          || (fBank && x.FlagBank == "1")
                          || (fInsur && x.FlagInsurrance == "1"));
        }

        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectCustomer));
    }

    [HttpGet("customers/{id:int}")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        return c == null
            ? NotFound(new { errorCode = "Mst_Customer_CheckDB_CustomerNotFound", error = "Không tìm thấy khách hàng." })
            : Ok(ProjectCustomer(c));
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer([FromBody] CustomerReq r)
    {
        var err = ValidateCustomerInput(r, requireCode: true);
        if (err != null) return BadRequest(new { errorCode = "Mst_Customer_Create_Input_Mst_CustomerTblInvalid", error = err });

        var code = r.CustomerCode!.Trim();
        var codeSys = string.IsNullOrWhiteSpace(r.CustomerCodeSys) ? $"CTMSYS.{code}" : r.CustomerCodeSys.Trim();
        if (await db.Customers.AnyAsync(x => EF.Functions.Like(x.CustomerCode, code) || EF.Functions.Like(x.CustomerCodeSys, codeSys)))
            return BadRequest(new { errorCode = "Mst_Customer_CheckDB_CustomerExist", error = $"Mã khách hàng '{code}' đã tồn tại!" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var entity = new MstCustomer
        {
            OrgID = string.IsNullOrWhiteSpace(r.OrgID) ? "ORG001" : r.OrgID.Trim(),
            CustomerCodeSys = codeSys,
            NetworkID = string.IsNullOrWhiteSpace(r.NetworkID) ? "NET001" : r.NetworkID.Trim(),
            CustomerCode = code,
            CustomerType = r.CustomerType,
            CustomerGrpCode = r.CustomerGrpCode,
            CustomerSourceCode = r.CustomerSourceCode,
            CustomerName = r.CustomerName!.Trim(),
            CustomerNameEN = string.IsNullOrWhiteSpace(r.CustomerNameEN) ? r.CustomerName!.Trim() : r.CustomerNameEN.Trim(),
            CustomerGender = r.CustomerGender,
            CustomerPhoneNo = r.CustomerPhoneNo,
            CustomerMobilePhone = r.CustomerMobilePhone,
            ProvinceCode = r.ProvinceCode,
            DistrictCode = r.DistrictCode,
            WardCode = r.WardCode,
            AreaCode = r.AreaCode,
            CustomerAvatarName = r.CustomerAvatarName,
            CustomerAvatarSpec = r.CustomerAvatarSpec,
            FlagCustomerAvatarPath = r.FlagCustomerAvatarPath,
            CustomerAvatarPath = r.CustomerAvatarPath,
            CustomerAddress = r.CustomerAddress,
            CustomerEmail = r.CustomerEmail,
            CustomerDateOfBirth = r.CustomerDateOfBirth,
            GovIDType = r.GovIDType,
            GovIDCardNo = r.GovIDCardNo,
            GovIDCardDate = r.GovIDCardDate,
            GovIDCardPlace = r.GovIDCardPlace,
            TaxCode = r.TaxCode,
            BankCode = r.BankCode,
            BankName = r.BankName,
            BankAccountNo = r.BankAccountNo,
            RepresentName = r.RepresentName,
            RepresentPosition = r.RepresentPosition,
            UserCodeOwner = r.UserCodeOwner,
            ContactName = r.ContactName,
            ContactPhone = r.ContactPhone,
            ContactEmail = r.ContactEmail,
            Fax = r.Fax,
            Facebook = r.Facebook,
            InvoiceCustomerName = r.InvoiceCustomerName,
            InvoiceCustomerAddress = r.InvoiceCustomerAddress,
            InvoiceOrgName = r.InvoiceOrgName,
            // Side-effect 1:1 từ Mst_Customer.js:189-191
            InvoiceEmailSend = string.IsNullOrWhiteSpace(r.InvoiceEmailSend) ? r.ContactEmail?.Trim() : r.InvoiceEmailSend.Trim(),
            MST = r.MST,
            ListOfCustDynamicFieldValue = r.ListOfCustDynamicFieldValue,
            FlagDealer = r.FlagDealer ?? "0",
            FlagSupplier = r.FlagSupplier ?? "0",
            FlagEndUser = r.FlagEndUser ?? "0",
            FlagShipper = r.FlagShipper ?? "0",
            FlagBank = r.FlagBank ?? "0",
            FlagInsurrance = r.FlagInsurrance ?? "0",
            DTimeUsed = r.DTimeUsed,
            CreateDTimeUTC = r.CreateDTimeUTC ?? nowUtc,
            CreateBy = r.CreateBy ?? "api",
            LUDTimeUTC = nowUtc,
            LUBy = r.LUBy ?? "api",
            FlagActive = r.FlagActive ?? "1",
            GLN = r.GLN,
            Remark = r.Remark,
            Coordinates = r.Coordinates,
            LogLUDTimeUTC = nowUtc,
            LogLUBy = r.LogLUBy ?? "api",
            Org_NNTFullName = r.Org_NNTFullName,
            Network_NNTFullName = r.Network_NNTFullName,
            mct_CustomerTypeName = r.mct_CustomerTypeName,
            mcg_CustomerGrpName = r.mcg_CustomerGrpName,
            mcs_CustomerSourceName = r.mcs_CustomerSourceName,
            mp_ProvinceName = r.mp_ProvinceName,
            md_DistrictName = r.md_DistrictName,
            mw_WardName = r.mw_WardName,
            ma_AreaName = r.ma_AreaName,
            mg_GovIDTypeName = r.mg_GovIDTypeName,
            SolutionCode = r.SolutionCode,
            FunctionActionType = r.FunctionActionType ?? "CREATE",
            OrgIDCTMInvoice = r.OrgIDCTMInvoice,
            CTMCodeSysInvoice = r.CTMCodeSysInvoice
        };

        db.Customers.Add(entity);
        await db.SaveChangesAsync();
        return Ok(new { id = entity.Id, message = "Tạo mới khách hàng thành công!", customer = ProjectCustomer(entity) });
    }

    [HttpPut("customers/{id:int}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerReq r)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound(new { errorCode = "Mst_Customer_CheckDB_CustomerNotFound", error = "Không tìm thấy khách hàng." });

        var err = ValidateCustomerInput(r, requireCode: false);
        if (err != null) return BadRequest(new { errorCode = "Mst_Customer_Create_Input_Mst_CustomerTblInvalid", error = err });

        if (!string.IsNullOrWhiteSpace(r.CustomerCode) &&
            !string.Equals(r.CustomerCode.Trim(), c.CustomerCode, StringComparison.OrdinalIgnoreCase) &&
            await db.Customers.AnyAsync(x => x.Id != id && EF.Functions.Like(x.CustomerCode, r.CustomerCode.Trim())))
            return BadRequest(new { errorCode = "Mst_Customer_CheckDB_CustomerExist", error = $"Mã khách hàng '{r.CustomerCode.Trim()}' đã tồn tại!" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        c.OrgID = r.OrgID ?? c.OrgID;
        c.NetworkID = r.NetworkID ?? c.NetworkID;
        if (!string.IsNullOrWhiteSpace(r.CustomerCode)) c.CustomerCode = r.CustomerCode.Trim();
        if (!string.IsNullOrWhiteSpace(r.CustomerName)) c.CustomerName = r.CustomerName.Trim();
        c.CustomerType = r.CustomerType ?? c.CustomerType;
        c.CustomerGrpCode = r.CustomerGrpCode ?? c.CustomerGrpCode;
        c.CustomerSourceCode = r.CustomerSourceCode ?? c.CustomerSourceCode;
        c.CustomerNameEN = r.CustomerNameEN ?? c.CustomerNameEN;
        c.CustomerGender = r.CustomerGender ?? c.CustomerGender;
        c.CustomerPhoneNo = r.CustomerPhoneNo ?? c.CustomerPhoneNo;
        c.CustomerMobilePhone = r.CustomerMobilePhone ?? c.CustomerMobilePhone;
        c.ProvinceCode = r.ProvinceCode ?? c.ProvinceCode;
        c.DistrictCode = r.DistrictCode ?? c.DistrictCode;
        c.WardCode = r.WardCode ?? c.WardCode;
        c.AreaCode = r.AreaCode ?? c.AreaCode;
        c.CustomerAvatarName = r.CustomerAvatarName ?? c.CustomerAvatarName;
        c.CustomerAvatarSpec = r.CustomerAvatarSpec ?? c.CustomerAvatarSpec;
        c.FlagCustomerAvatarPath = r.FlagCustomerAvatarPath ?? c.FlagCustomerAvatarPath;
        c.CustomerAvatarPath = r.CustomerAvatarPath ?? c.CustomerAvatarPath;
        c.CustomerAddress = r.CustomerAddress ?? c.CustomerAddress;
        c.CustomerEmail = r.CustomerEmail ?? c.CustomerEmail;
        c.CustomerDateOfBirth = r.CustomerDateOfBirth ?? c.CustomerDateOfBirth;
        c.GovIDType = r.GovIDType ?? c.GovIDType;
        c.GovIDCardNo = r.GovIDCardNo ?? c.GovIDCardNo;
        c.GovIDCardDate = r.GovIDCardDate ?? c.GovIDCardDate;
        c.GovIDCardPlace = r.GovIDCardPlace ?? c.GovIDCardPlace;
        c.TaxCode = r.TaxCode ?? c.TaxCode;
        c.BankCode = r.BankCode ?? c.BankCode;
        c.BankName = r.BankName ?? c.BankName;
        c.BankAccountNo = r.BankAccountNo ?? c.BankAccountNo;
        c.RepresentName = r.RepresentName ?? c.RepresentName;
        c.RepresentPosition = r.RepresentPosition ?? c.RepresentPosition;
        c.UserCodeOwner = r.UserCodeOwner ?? c.UserCodeOwner;
        c.ContactName = r.ContactName ?? c.ContactName;
        c.ContactPhone = r.ContactPhone ?? c.ContactPhone;
        c.ContactEmail = r.ContactEmail ?? c.ContactEmail;
        c.Fax = r.Fax ?? c.Fax;
        c.Facebook = r.Facebook ?? c.Facebook;
        c.InvoiceCustomerName = r.InvoiceCustomerName ?? c.InvoiceCustomerName;
        c.InvoiceCustomerAddress = r.InvoiceCustomerAddress ?? c.InvoiceCustomerAddress;
        c.InvoiceOrgName = r.InvoiceOrgName ?? c.InvoiceOrgName;
        c.InvoiceEmailSend = r.InvoiceEmailSend ?? c.InvoiceEmailSend;
        c.MST = r.MST ?? c.MST;
        c.ListOfCustDynamicFieldValue = r.ListOfCustDynamicFieldValue ?? c.ListOfCustDynamicFieldValue;
        c.FlagDealer = r.FlagDealer ?? c.FlagDealer;
        c.FlagSupplier = r.FlagSupplier ?? c.FlagSupplier;
        c.FlagEndUser = r.FlagEndUser ?? c.FlagEndUser;
        c.FlagShipper = r.FlagShipper ?? c.FlagShipper;
        c.FlagBank = r.FlagBank ?? c.FlagBank;
        c.FlagInsurrance = r.FlagInsurrance ?? c.FlagInsurrance;
        c.DTimeUsed = r.DTimeUsed ?? c.DTimeUsed;
        c.FlagActive = r.FlagActive ?? c.FlagActive;
        c.GLN = r.GLN ?? c.GLN;
        c.Remark = r.Remark ?? c.Remark;
        c.Coordinates = r.Coordinates ?? c.Coordinates;
        c.Org_NNTFullName = r.Org_NNTFullName ?? c.Org_NNTFullName;
        c.Network_NNTFullName = r.Network_NNTFullName ?? c.Network_NNTFullName;
        c.mct_CustomerTypeName = r.mct_CustomerTypeName ?? c.mct_CustomerTypeName;
        c.mcg_CustomerGrpName = r.mcg_CustomerGrpName ?? c.mcg_CustomerGrpName;
        c.mcs_CustomerSourceName = r.mcs_CustomerSourceName ?? c.mcs_CustomerSourceName;
        c.mp_ProvinceName = r.mp_ProvinceName ?? c.mp_ProvinceName;
        c.md_DistrictName = r.md_DistrictName ?? c.md_DistrictName;
        c.mw_WardName = r.mw_WardName ?? c.mw_WardName;
        c.ma_AreaName = r.ma_AreaName ?? c.ma_AreaName;
        c.mg_GovIDTypeName = r.mg_GovIDTypeName ?? c.mg_GovIDTypeName;
        c.SolutionCode = r.SolutionCode ?? c.SolutionCode;
        c.FunctionActionType = r.FunctionActionType ?? "UPDATE";
        c.OrgIDCTMInvoice = r.OrgIDCTMInvoice ?? c.OrgIDCTMInvoice;
        c.CTMCodeSysInvoice = r.CTMCodeSysInvoice ?? c.CTMCodeSysInvoice;
        c.LUBy = r.LUBy ?? "api";
        c.LUDTimeUTC = nowUtc;
        c.LogLUBy = r.LogLUBy ?? "api";
        c.LogLUDTimeUTC = nowUtc;

        await db.SaveChangesAsync();
        return Ok(ProjectCustomer(c));
    }

    [HttpDelete("customers/{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound(new { errorCode = "Mst_Customer_CheckDB_CustomerNotFound", error = "Không tìm thấy khách hàng." });
        db.Customers.Remove(c);
        await db.SaveChangesAsync();
        return Ok(new { ok = true, id });
    }

    // ── InvF_InventoryOutDtl (26 cột nguồn + 7 cột Cover/Lot/Serial + công thức + vòng đời PENDING/APPROVE/CANCEL) ──
    private static object ProjectOutDtl(InvFInventoryOutDtl d) => new
    {
        d.Id,
        d.IF_InvOutNo, d.InvCodeOutActual, d.ProductCodeRoot, d.ProductCode, d.NetworkID,
        d.Qty, d.UPOut, d.UPOutDesc, d.ValOut, d.ValOutDesc, d.ValOutAfterDesc,
        d.UnitCode, d.IF_InvOutStatusDtl, d.Remark, d.LogLUDTimeUTC, d.LogLUBy,
        d.FlagLot, d.FlagSerial, d.ProductType,
        d.mp_ProductCodeUser, d.mp_ProductCodeBase, d.mp_ProductName,
        d.ValConvert, d.QtyInv, d.mii_InvCode, d.mii_InvName,
        d.OrgID, d.ListInvCodeOutActual, d.QtyTotalOK,
        d.ProductLotNo, d.ProductionDate, d.ExpiredDate, d.SerialNo
    };

    [HttpGet("inventory-out-dtl")]
    public async Task<IActionResult> InventoryOutDtls(
        [FromQuery] string? ifInvOutNo, [FromQuery] string? productCode, [FromQuery] string? invCodeOutActual, [FromQuery] string? status)
    {
        var q = db.InventoryOutDtls.AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
            q = q.Where(x => EF.Functions.Like(x.IF_InvOutNo, $"%{ifInvOutNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pat = $"%{productCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ProductCode, pat)
                          || (x.mp_ProductCodeUser != null && EF.Functions.Like(x.mp_ProductCodeUser, pat))
                          || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }
        if (!string.IsNullOrWhiteSpace(invCodeOutActual))
            q = q.Where(x => x.InvCodeOutActual != null && EF.Functions.Like(x.InvCodeOutActual, $"%{invCodeOutActual.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(x => x.IF_InvOutStatusDtl != null && EF.Functions.Like(x.IF_InvOutStatusDtl, status.Trim()));

        var list = await q.OrderByDescending(x => x.Id).ToListAsync();
        return Ok(list.Select(ProjectOutDtl));
    }

    [HttpGet("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> GetInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        return d == null
            ? NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." })
            : Ok(ProjectOutDtl(d));
    }

    [HttpPost("inventory-out-dtl")]
    public async Task<IActionResult> CreateInventoryOutDtl([FromBody] InvOutDtlReq r)
    {
        // Guard 1:1 từ Biz/DVP/Inventory.cs:8158-8168,8392,8661-8683 & InvF_InventoryOut.js:18
        if (string.IsNullOrWhiteSpace(r.IF_InvOutNo))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", error = "Số phiếu xuất không được trống!" });
        if (string.IsNullOrWhiteSpace(r.ProductCode))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblInvalid", error = "Mã hàng hóa không được trống!" });
        if (r.Qty < 0 || r.UPOut < 0 || r.UPOutDesc < 0)
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", error = "Số lượng và đơn giá xuất không được âm!" });

        // Không cho thêm dòng vào phiếu đã APPROVE/CANCEL (Inventory.cs:8197-8205)
        var nonPending = await db.InventoryOutDtls.FirstOrDefaultAsync(x =>
            EF.Functions.Like(x.IF_InvOutNo, r.IF_InvOutNo.Trim()) &&
            x.IF_InvOutStatusDtl != null && x.IF_InvOutStatusDtl != "PENDING");
        if (nonPending != null)
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidStatus", error = $"Trạng thái phiếu xuất {r.IF_InvOutNo.Trim()} không hợp lệ.! (hiện tại: {nonPending.IF_InvOutStatusDtl})" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        var valOut = r.Qty * r.UPOut;
        var valOutDesc = r.Qty * r.UPOutDesc;
        var entity = new InvFInventoryOutDtl
        {
            OrgID = string.IsNullOrWhiteSpace(r.OrgID) ? "ORG001" : r.OrgID.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(r.NetworkID) ? "NET001" : r.NetworkID.Trim(),
            IF_InvOutNo = r.IF_InvOutNo.Trim(),
            InvCodeOutActual = r.InvCodeOutActual,
            ProductCode = r.ProductCode.Trim(),
            ProductCodeRoot = string.IsNullOrWhiteSpace(r.ProductCodeRoot) ? r.ProductCode.Trim() : r.ProductCodeRoot.Trim(),
            Qty = r.Qty,
            UPOut = r.UPOut,
            UPOutDesc = r.UPOutDesc,
            // Công thức 1:1 InvF_InventoryOut.js:949,1022,1096,1148
            ValOut = valOut,
            ValOutDesc = valOutDesc,
            ValOutAfterDesc = r.Qty * (r.UPOut - r.UPOutDesc),
            UnitCode = r.UnitCode,
            IF_InvOutStatusDtl = "PENDING", // trạng thái khởi tạo chuẩn nguồn (TConst.IF_InvOutStatus.Pending)
            Remark = r.Remark,
            LogLUDTimeUTC = nowUtc,
            LogLUBy = r.LogLUBy ?? "api",
            FlagLot = r.FlagLot ?? (string.IsNullOrWhiteSpace(r.ProductLotNo) ? "0" : "1"),
            FlagSerial = r.FlagSerial ?? (string.IsNullOrWhiteSpace(r.SerialNo) ? "0" : "1"),
            ProductType = r.ProductType ?? "PRODUCT",
            mp_ProductCodeUser = r.mp_ProductCodeUser,
            mp_ProductCodeBase = r.mp_ProductCodeBase,
            mp_ProductName = r.mp_ProductName,
            ValConvert = r.ValConvert <= 0 ? 1 : r.ValConvert,
            QtyInv = r.QtyInv,
            mii_InvCode = r.mii_InvCode ?? r.InvCodeOutActual,
            mii_InvName = r.mii_InvName,
            ListInvCodeOutActual = r.ListInvCodeOutActual ?? r.InvCodeOutActual,
            QtyTotalOK = r.QtyTotalOK == 0 ? r.QtyInv : r.QtyTotalOK,
            ProductLotNo = r.ProductLotNo,
            ProductionDate = r.ProductionDate,
            ExpiredDate = r.ExpiredDate,
            SerialNo = r.SerialNo
        };

        db.InventoryOutDtls.Add(entity);
        await db.SaveChangesAsync();
        return Ok(new { id = entity.Id, item = ProjectOutDtl(entity) });
    }

    [HttpPut("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> UpdateInventoryOutDtl(int id, [FromBody] InvOutDtlReq r)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidStatus", error = $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!" });
        if (r.Qty < 0 || r.UPOut < 0 || r.UPOutDesc < 0)
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", error = "Số lượng và đơn giá xuất không được âm!" });

        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        if (!string.IsNullOrWhiteSpace(r.IF_InvOutNo)) d.IF_InvOutNo = r.IF_InvOutNo.Trim();
        if (!string.IsNullOrWhiteSpace(r.ProductCode)) d.ProductCode = r.ProductCode.Trim();
        d.InvCodeOutActual = r.InvCodeOutActual ?? d.InvCodeOutActual;
        d.ProductCodeRoot = r.ProductCodeRoot ?? d.ProductCodeRoot;
        d.NetworkID = r.NetworkID ?? d.NetworkID;
        d.Qty = r.Qty;
        d.UPOut = r.UPOut;
        d.UPOutDesc = r.UPOutDesc;
        d.ValOut = r.Qty * r.UPOut;
        d.ValOutDesc = r.Qty * r.UPOutDesc;
        d.ValOutAfterDesc = r.Qty * (r.UPOut - r.UPOutDesc);
        d.UnitCode = r.UnitCode ?? d.UnitCode;
        d.Remark = r.Remark ?? d.Remark;
        d.FlagLot = r.FlagLot ?? d.FlagLot;
        d.FlagSerial = r.FlagSerial ?? d.FlagSerial;
        d.ProductType = r.ProductType ?? d.ProductType;
        d.mp_ProductCodeUser = r.mp_ProductCodeUser ?? d.mp_ProductCodeUser;
        d.mp_ProductCodeBase = r.mp_ProductCodeBase ?? d.mp_ProductCodeBase;
        d.mp_ProductName = r.mp_ProductName ?? d.mp_ProductName;
        if (r.ValConvert > 0) d.ValConvert = r.ValConvert;
        d.QtyInv = r.QtyInv;
        d.mii_InvCode = r.mii_InvCode ?? d.mii_InvCode;
        d.mii_InvName = r.mii_InvName ?? d.mii_InvName;
        d.OrgID = r.OrgID ?? d.OrgID;
        d.ListInvCodeOutActual = r.ListInvCodeOutActual ?? d.ListInvCodeOutActual;
        d.QtyTotalOK = r.QtyTotalOK;
        d.ProductLotNo = r.ProductLotNo ?? d.ProductLotNo;
        d.ProductionDate = r.ProductionDate ?? d.ProductionDate;
        d.ExpiredDate = r.ExpiredDate ?? d.ExpiredDate;
        d.SerialNo = r.SerialNo ?? d.SerialNo;
        d.LogLUBy = r.LogLUBy ?? "api";
        d.LogLUDTimeUTC = nowUtc;

        await db.SaveChangesAsync();
        return Ok(ProjectOutDtl(d));
    }

    // Vòng đời trạng thái 1:1 InvF_InventoryOut.js:143-149 (PENDING → APPROVE)
    [HttpPost("inventory-out-dtl/{id:int}/approve")]
    public async Task<IActionResult> ApproveInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidStatus", error = $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!" });
        d.IF_InvOutStatusDtl = "APPROVE";
        d.LogLUBy = "api";
        d.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();
        return Ok(ProjectOutDtl(d));
    }

    // Vòng đời trạng thái 1:1 InvF_InventoryOut.js:268-274 (PENDING → CANCEL)
    [HttpPost("inventory-out-dtl/{id:int}/cancel")]
    public async Task<IActionResult> CancelInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidStatus", error = $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!" });
        d.IF_InvOutStatusDtl = "CANCEL";
        d.LogLUBy = "api";
        d.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        await db.SaveChangesAsync();
        return Ok(ProjectOutDtl(d));
    }

    [HttpDelete("inventory-out-dtl/{id:int}")]
    public async Task<IActionResult> DeleteInventoryOutDtl(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null) return NotFound(new { errorCode = "InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", error = "Không tìm thấy chi tiết xuất kho." });
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { errorCode = "InvF_InventoryOut_SaveX_InvalidStatus", error = $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!" });
        db.InventoryOutDtls.Remove(d);
        await db.SaveChangesAsync();
        return Ok(new { ok = true, id });
    }

    // ── Existing Batches / Stamps / Rewards / Verify ─────────────────────────────────────────
    [HttpGet("batches")]
    public async Task<IActionResult> Batches()
        => Ok((await svc.BatchesAsync()).Select(b => new { b.Id, b.Code, b.ProductId, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity, b.CreatedAt }));

    [HttpGet("batches/{id:int}")]
    public async Task<IActionResult> Batch(int id)
    {
        var b = await svc.GetBatchAsync(id);
        if (b == null) return NotFound(new { error = "Không tìm thấy lô." });
        return Ok(new
        {
            b.Id, b.Code, product = b.Product?.Name, b.LotNo, b.MfgDate, b.Quantity,
            activated = b.Stamps.Count(s => s.Status == StampStatus.Activated),
            stamps = b.Stamps.Take(200).Select(s => new { s.Id, s.QrId, s.Pin, status = (int)s.Status, statusText = Ui.Status(s.Status).text, s.ScanCount })
        });
    }

    [HttpPost("batches")]
    public async Task<IActionResult> Generate([FromBody] BatchReq r)
    {
        if (r.ProductId <= 0) return BadRequest(new { error = "Cần chọn sản phẩm." });
        var id = await svc.GenerateBatchAsync(new StampBatch { ProductId = r.ProductId, LotNo = r.LotNo ?? "", MfgDate = r.MfgDate == default ? DateTime.Today : r.MfgDate, CreatedBy = "api" }, r.Quantity);
        return Ok(new { id });
    }

    [HttpGet("stamps")]
    public async Task<IActionResult> Stamps([FromQuery] string? q, [FromQuery] int? batchId)
        => Ok((await svc.StampsAsync(q, batchId)).Select(s => new
        {
            s.Id, s.QrId, s.Pin, product = s.Product?.Name, batch = s.Batch?.Code,
            status = (int)s.Status, statusText = Ui.Status(s.Status).text, s.ScanCount, s.ActivatedPhone, s.WarrantyEnd, s.PrizeWon
        }));

    [HttpGet("rewards")]
    public async Task<IActionResult> Rewards()
        => Ok((await svc.RewardsAsync()).Select(r => new { r.Id, r.Name, r.Weight, r.Stock, r.IsLose }));

    // ── Consumer (xuyên tenant theo QrId) ──
    [HttpGet("verify/{code}")]
    public async Task<IActionResult> Verify(string code)
    {
        var v = await svc.VerifyAsync(code, HttpContext.Connection.RemoteIpAddress?.ToString());
        return Ok(new
        {
            v.Found, v.Genuine, v.Title, v.Message, v.Warnings,
            product = v.Product == null ? null : new { v.Product.Name, v.Product.Manufacturer, v.Product.WarrantyMonths },
            batch = v.Batch == null ? null : new { v.Batch.LotNo, v.Batch.MfgDate },
            stamp = v.Stamp == null ? null : new { v.Stamp.ScanCount, v.Stamp.Status, activated = v.Stamp.ActivatedAt, warrantyEnd = v.Stamp.WarrantyEnd, hasSpun = v.Stamp.HasSpun, prize = v.Stamp.PrizeWon }
        });
    }

    [HttpPost("verify/{code}/activate")]
    public async Task<IActionResult> Activate(string code, [FromBody] ActivateReq r)
    {
        var (ok, msg) = await svc.ActivateAsync(code, r.Phone ?? "");
        return ok ? Ok(new { ok, msg }) : BadRequest(new { ok, error = msg });
    }

    [HttpPost("verify/{code}/spin")]
    public async Task<IActionResult> Spin(string code)
    {
        var (ok, prize) = await svc.SpinAsync(code);
        return ok ? Ok(new { ok, prize }) : BadRequest(new { ok, error = prize });
    }
}

public record DashDto(int Products, int Batches, int Stamps, int Activated, int Scans, List<ByProductDto> ByProduct);
public record ByProductDto(string Product, int Count);

public class ProductReq
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? Manufacturer { get; set; }
    public string? Description { get; set; }
    public int WarrantyMonths { get; set; } = 12;

    // 68 cột nguồn Mst_Product
    public string? OrgID { get; set; }
    public string? ProductCode { get; set; }
    public string? NetworkID { get; set; }
    public string? ProductLevelSys { get; set; }
    public string? ProductCodeUser { get; set; }
    public string? BrandCode { get; set; }
    public string? ProductType { get; set; }
    public string? ProductGrpCode { get; set; }
    public string? ProductName { get; set; }
    public string? ProductNameEN { get; set; }
    public string? ProductBarCode { get; set; }
    public string? ProductCodeNetwork { get; set; }
    public string? ProductCodeBase { get; set; }
    public string? ProductCodeRoot { get; set; }
    public string? ProductImagePathList { get; set; }
    public string? ProductFilePathList { get; set; }
    public string? FlagSerial { get; set; }
    public string? FlagLot { get; set; }
    public decimal ValConvert { get; set; } = 1;
    public string? VATRateCode { get; set; }
    public string? UnitCode { get; set; }
    public string? FlagSell { get; set; }
    public string? FlagBuy { get; set; }
    public decimal UPBuy { get; set; }
    public decimal UPSell { get; set; }
    public decimal QtyMaxSt { get; set; }
    public decimal QtyMinSt { get; set; }
    public decimal QtyEffSt { get; set; }
    public string? ListOfPrdDynamicFieldValue { get; set; }
    public string? ProductStd { get; set; }
    public string? ProductExpiry { get; set; }
    public string? ProductQuyCach { get; set; }
    public string? ProductMnfUrl { get; set; }
    public string? ProductIntro { get; set; }
    public string? ProductUserGuide { get; set; }
    public string? ProductDrawing { get; set; }
    public string? ProductOrigin { get; set; }
    public string? FlagFG { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LUDTimeUTC { get; set; }
    public string? LUBy { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? ListAttribute { get; set; }
    public string? ListBOM { get; set; }
    public string? ProductDelType { get; set; }
    public string? mb_BrandName { get; set; }
    public string? mpg_ProductGrpName { get; set; }
    public string? mpt_ProductType { get; set; }
    public string? mpt_ProductTypeName { get; set; }
    public decimal? mvat_VATRate { get; set; }
    public string? DTimeUsed { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
    public string? SolutionCode { get; set; }
    public string? CodeGuid { get; set; }
    public string? GTIN { get; set; }
    public string? SSCCType { get; set; }
    public string? FlagProduct { get; set; }
    public decimal? ppdtl_ValPrice { get; set; }
    public string? ELTSMSTId { get; set; }
    public string? FunctionActionType { get; set; }
}

public class CustomerReq
{
    public string? OrgID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? NetworkID { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerNameEN { get; set; }
    public string? CustomerGender { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerMobilePhone { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? CustomerAvatarName { get; set; }
    public string? CustomerAvatarSpec { get; set; }
    public string? FlagCustomerAvatarPath { get; set; }
    public string? CustomerAvatarPath { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? GovIDType { get; set; }
    public string? GovIDCardNo { get; set; }
    public string? GovIDCardDate { get; set; }
    public string? GovIDCardPlace { get; set; }
    public string? TaxCode { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNo { get; set; }
    public string? RepresentName { get; set; }
    public string? RepresentPosition { get; set; }
    public string? UserCodeOwner { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Fax { get; set; }
    public string? Facebook { get; set; }
    public string? InvoiceCustomerName { get; set; }
    public string? InvoiceCustomerAddress { get; set; }
    public string? InvoiceOrgName { get; set; }
    public string? InvoiceEmailSend { get; set; }
    public string? MST { get; set; }
    public string? ListOfCustDynamicFieldValue { get; set; }
    public string? FlagDealer { get; set; }
    public string? FlagSupplier { get; set; }
    public string? FlagEndUser { get; set; }
    public string? FlagShipper { get; set; }
    public string? FlagBank { get; set; }
    public string? FlagInsurrance { get; set; }
    public string? DTimeUsed { get; set; }
    public string? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public string? LUDTimeUTC { get; set; }
    public string? LUBy { get; set; }
    public string? FlagActive { get; set; }
    public string? GLN { get; set; }
    public string? Remark { get; set; }
    public string? Coordinates { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? Org_NNTFullName { get; set; }
    public string? Network_NNTFullName { get; set; }
    public string? mct_CustomerTypeName { get; set; }
    public string? mcg_CustomerGrpName { get; set; }
    public string? mcs_CustomerSourceName { get; set; }
    public string? mp_ProvinceName { get; set; }
    public string? md_DistrictName { get; set; }
    public string? mw_WardName { get; set; }
    public string? ma_AreaName { get; set; }
    public string? mg_GovIDTypeName { get; set; }
    public string? SolutionCode { get; set; }
    public string? FunctionActionType { get; set; }
    public string? OrgIDCTMInvoice { get; set; }
    public string? CTMCodeSysInvoice { get; set; }
}

public class InvOutDtlReq
{
    public string? IF_InvOutNo { get; set; }
    public string? InvCodeOutActual { get; set; }
    public string? ProductCodeRoot { get; set; }
    public string? ProductCode { get; set; }
    public string? NetworkID { get; set; }
    public decimal Qty { get; set; }
    public decimal UPOut { get; set; }
    public decimal UPOutDesc { get; set; }
    public decimal ValOut { get; set; }
    public decimal ValOutDesc { get; set; }
    public decimal ValOutAfterDesc { get; set; }
    public string? UnitCode { get; set; }
    public string? IF_InvOutStatusDtl { get; set; }
    public string? Remark { get; set; }
    public string? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public string? FlagLot { get; set; }
    public string? FlagSerial { get; set; }
    public string? ProductType { get; set; }
    public string? mp_ProductCodeUser { get; set; }
    public string? mp_ProductCodeBase { get; set; }
    public string? mp_ProductName { get; set; }
    public decimal ValConvert { get; set; } = 1;
    public decimal QtyInv { get; set; }
    public string? mii_InvCode { get; set; }
    public string? mii_InvName { get; set; }
    public string? OrgID { get; set; }
    public string? ListInvCodeOutActual { get; set; }
    public decimal QtyTotalOK { get; set; }
    public string? ProductLotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? SerialNo { get; set; }
}

public class BatchReq { public int ProductId { get; set; } public string? LotNo { get; set; } public DateTime MfgDate { get; set; } public int Quantity { get; set; } = 100; }
public class ActivateReq { public string? Phone { get; set; } }
