using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 3 — Service & Partial Patch DTOs (12 màn hình 1:1)
// ═════════════════════════════════════════════════════════════════════════════

public class ProductGroupPatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? ProductGrpCodeParent { get; set; }
    public string? ProductGrpBUCode { get; set; }
    public string? ProductGrpBUPattern { get; set; }
    public string? ProductGrpName { get; set; }
    public string? ProductGrpDesc { get; set; }
    public string? BrandCode { get; set; }
    public string? ProductGrpLevel { get; set; }
    public string? FlagActive { get; set; }
}

public class InventoryBalanceLotPatch
{
    public string? OrgID { get; set; }
    public string? ProductCodeUser { get; set; }
    public string? ProductName { get; set; }
    public string? ProductNameEN { get; set; }
    public string? FlagLot { get; set; }
    public string? FlagSerial { get; set; }
    public string? ProductType { get; set; }
    public string? UnitCode { get; set; }
    public decimal? ValConvert { get; set; }
    public decimal? Qty { get; set; }
}

public class OSInosPackagePatch
{
    public string? OrgID { get; set; }
    public string? Name { get; set; }
    public string? LicenseType { get; set; }
    public string? Subscription { get; set; }
    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? IntroUrl { get; set; }
    public string? Description { get; set; }
    public string? Detail { get; set; }
    public string? FlagActive { get; set; }
    public string? IsDiscountable { get; set; }
}

public class BuyPackageItemInput
{
    public string PackageId { get; set; } = "";
    public int Qty { get; set; } = 1;
    public string? FlagActive { get; set; } = "1";
}

public class BuyPackageRequest
{
    public string? OrgIdRef { get; set; }
    public string? MST { get; set; }
    public string? NetworkID { get; set; }
    public string? DiscountCode { get; set; }
    public string? PaymentMethod { get; set; } = "VNPAY";
    public string? Remark { get; set; }
    public List<BuyPackageItemInput> Packages { get; set; } = new();
}

public class ChangePasswordRequest
{
    public string UserCode { get; set; } = "";
    public string? OldPassword { get; set; }
    public string NewPassword { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
    public bool RequireOldPassword { get; set; } = true;
}

public class StopServiceRequest
{
    public int? Id { get; set; }
    public string? MST { get; set; }
    public string ServiceStopReason { get; set; } = "";
    public string? ServiceStopDetails { get; set; }
}

public class MstNNTAdminPatch : MstNNTPatch
{
    public string? CreatedDate { get; set; }
    public string? ServiceStopStatus { get; set; }
    public string? ServiceStopReason { get; set; }
    public string? ServiceStopDetails { get; set; }
}

public class InvoiceTempGroupCreateInput
{
    public InvoiceTempGroup Group { get; set; } = new();
    public List<InvoiceTempGroupField> Fields { get; set; } = new();
}

public class InvoiceTempGroupPatch
{
    public string? MST { get; set; }
    public string? VATType { get; set; }
    public string? InvoiceTGroupName { get; set; }
    public string? InvoiceTGroupBody { get; set; }
    public string? FilePathThumbnail { get; set; }
    public string? Spec_Prd_Type { get; set; }
    public string? FlagActive { get; set; }
    public string? TTType { get; set; }
    public List<InvoiceTempGroupField>? Fields { get; set; }
}

public class InvoiceCopyCreateInput
{
    public string? SourceInvoiceCode { get; set; }
    public InvoiceInvoice Invoice { get; set; } = new();
    public List<InvoiceInvoiceDtl> Details { get; set; } = new();
}

public class InvoiceInvoicePatch
{
    public string? InvoiceDateUTC { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? CustomerNNTCode { get; set; }
    public string? CustomerNNTName { get; set; }
    public string? CustomerNNTAddress { get; set; }
    public string? CustomerNNTPhone { get; set; }
    public string? CustomerNNTBankName { get; set; }
    public string? CustomerNNTEmail { get; set; }
    public string? CustomerNNTAccNo { get; set; }
    public string? CustomerNNTBuyerName { get; set; }
    public string? CustomerMST { get; set; }
    public string? TInvoiceCode { get; set; }
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceStatus { get; set; }
    public string? FlagConfirm { get; set; }
    public string? Remark { get; set; }
    public List<InvoiceInvoiceDtl>? Details { get; set; }
}

public class VnPayReturnInput
{
    public string? OrderNo { get; set; }
    public string? PaymentCode { get; set; }
    public string? vnp_TxnRef { get; set; }
    public string? vnp_Amount { get; set; }
    public string? vnp_OrderInfo { get; set; }
    public string? vnp_ResponseCode { get; set; }
    public string? vnp_TransactionNo { get; set; }
    public string? vnp_BankCode { get; set; }
    public string? vnp_PayDate { get; set; }
    public string? vnp_SecureHash { get; set; }
    public string? vnp_TmnCode { get; set; }
    public string? vnp_TransactionStatus { get; set; }
    public int? LicenseQtyAdd { get; set; }

    /// <summary>Các trường vnp_* khác VNPay gửi kèm: chữ ký tính trên tất cả nên phải giữ lại.</summary>
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }

    public IEnumerable<KeyValuePair<string, string?>> VnPayFields() => new Dictionary<string, string?>
    {
        [nameof(vnp_TxnRef)] = vnp_TxnRef, [nameof(vnp_Amount)] = vnp_Amount, [nameof(vnp_OrderInfo)] = vnp_OrderInfo,
        [nameof(vnp_ResponseCode)] = vnp_ResponseCode, [nameof(vnp_TransactionNo)] = vnp_TransactionNo,
        [nameof(vnp_BankCode)] = vnp_BankCode, [nameof(vnp_PayDate)] = vnp_PayDate, [nameof(vnp_SecureHash)] = vnp_SecureHash,
        [nameof(vnp_TmnCode)] = vnp_TmnCode, [nameof(vnp_TransactionStatus)] = vnp_TransactionStatus
    }.Concat((Extra ?? []).Select(x => KeyValuePair.Create(x.Key, (string?)x.Value.ToString())));
}

public interface ITurboBWave3Service
{
    // 1. Mst_LoyaltyProgram/ShowPopupSearchProduct + Mst_ProductGroup
    Task<List<Product>> SearchLoyaltyProductsAsync(string? productGroupCode, string? productCode);
    Task<BizResult<MstProductGroup>> CreateProductGroupAsync(MstProductGroup input, string actor = "api");
    Task<BizResult<MstProductGroup>> UpdateProductGroupAsync(int id, ProductGroupPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteProductGroupAsync(int id);

    // 2. RptSvND_StorePoint/ShowpopupStorePoint
    Task<(List<RptSvNDStorePoint> Masters, List<RptSvNDStorePointDtl> Details)> GetStorePointsAsync(string? phoneNumber, string? programNo);
    Task<BizResult<RptSvNDStorePointDtl>> CreateStorePointDetailAsync(RptSvNDStorePointDtl input, string actor = "api");

    // 3. Reports/ShowPopupTonKhoLot
    Task<List<RptInvInventoryBalanceLot>> GetTonKhoLotAsync(string? productCode, string? listInvCode, string? q);
    Task<BizResult<RptInvInventoryBalanceLot>> CreateTonKhoLotAsync(RptInvInventoryBalanceLot input);
    Task<BizResult<RptInvInventoryBalanceLot>> UpdateTonKhoLotAsync(int id, InventoryBalanceLotPatch patch);
    Task<BizResult<bool>> DeleteTonKhoLotAsync(int id);

    // 4. Register/BuyPackage
    Task<List<OSInosPackage>> GetPackagesAsync(bool activeOnly = true);
    Task<BizResult<OSInosPackage>> CreatePackageAsync(OSInosPackage input, string actor = "api");
    Task<BizResult<OSInosPackage>> UpdatePackageAsync(int id, OSInosPackagePatch patch, string actor = "api");
    Task<BizResult<InosLicOrder>> BuyPackageOrderAsync(BuyPackageRequest req, string actor = "web");

    // 5. Sys_User/ChangePassword
    Task<BizResult<SysUser>> ChangePasswordAsync(ChangePasswordRequest req, string actor = "web");

    // 6. Invoice_Invoice/CopyAndCreate
    Task<List<InvoiceInvoice>> ListInvoicesAsync(string? q);
    Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> GetInvoiceAsync(int id);
    Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> CopyAndCreateInvoiceAsync(InvoiceCopyCreateInput input, string actor = "web");
    Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> UpdateInvoiceAsync(int id, InvoiceInvoicePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvoiceAsync(int id);

    // 7. Mst_NNT/StopService
    Task<BizResult<MstNNT>> StopServiceAsync(StopServiceRequest req, string actor = "web");

    // 8. Mst_NNT/UpdateidnAdmin
    Task<BizResult<MstNNT>> UpdateNNTAdminAsync(int id, MstNNTAdminPatch patch, string actor = "web");

    // 9 & 10. InvoiceTempGroup/ViewCreate & ViewUpdate
    Task<List<InvoiceTempGroup>> ListInvoiceTempGroupsAsync(string? q);
    Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> GetInvoiceTempGroupAsync(int id);
    Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> CreateInvoiceTempGroupAsync(InvoiceTempGroup input, List<InvoiceTempGroupField>? fields, string actor = "web");
    Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> UpdateInvoiceTempGroupAsync(int id, InvoiceTempGroupPatch patch, string actor = "web");
    Task<BizResult<bool>> DeleteInvoiceTempGroupAsync(int id);

    // 11 & 12. Register/VnPayReturn & License/VnPayReturnLiceseAdd
    Task<BizResult<(VnPayTransaction Tx, InosLicOrder? Order)>> ProcessVnPayReturnAsync(VnPayReturnInput input, string returnType, string actor = "vnpay");
    Task<BizResult<InosLicOrder>> CheckOrderStatusAsync(string? orderNo, string? paymentCode);
}

public class TurboBWave3Service(AppDbContext db, IInBrandBizService coreBiz) : ITurboBWave3Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static bool ValidFlag(string? v) => v is "0" or "1";

    // ═════════════════════════════════════════════════════════════════════════
    // 1. Mst_LoyaltyProgram/ShowPopupSearchProduct + Mst_ProductGroup
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<Product>> SearchLoyaltyProductsAsync(string? productGroupCode, string? productCode)
    {
        var query = db.Products.AsNoTracking().Where(p => p.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(productGroupCode))
        {
            var grp = productGroupCode.Trim();
            query = query.Where(p => p.ProductGrpCode == grp);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pat = $"%{productCode.Trim()}%";
            query = query.Where(p => EF.Functions.Like(p.Code, pat)
                                  || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, pat))
                                  || (p.ProductCode != null && EF.Functions.Like(p.ProductCode, pat))
                                  || EF.Functions.Like(p.Name, pat)
                                  || (p.ProductName != null && EF.Functions.Like(p.ProductName, pat)));
        }
        return await query.OrderBy(p => p.Code).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<MstProductGroup>> CreateProductGroupAsync(MstProductGroup input, string actor = "api")
    {
        var code = input.ProductGrpCode?.Trim() ?? "";
        var name = input.ProductGrpName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_Create_InvalidProductGrpCode", "Mã nhóm hàng hóa không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_Create_InvalidProductGrpName", "Tên nhóm hàng hóa không được để trống.");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.MstProductGroups.AnyAsync(x => x.ProductGrpCode == code))
            return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_CheckDB_ProductGroupExist", $"Nhóm hàng hóa '{code}' đã tồn tại.");

        var row = new MstProductGroup
        {
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            ProductGrpCode = code,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            ProductGrpCodeParent = input.ProductGrpCodeParent?.Trim(),
            ProductGrpBUCode = input.ProductGrpBUCode?.Trim(),
            ProductGrpBUPattern = input.ProductGrpBUPattern?.Trim(),
            ProductGrpName = name,
            ProductGrpDesc = input.ProductGrpDesc?.Trim(),
            BrandCode = input.BrandCode?.Trim(),
            ProductGrpLevel = input.ProductGrpLevel?.Trim(),
            FlagActive = flag,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.MstProductGroups.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstProductGroup>.Success(row);
    }

    public async Task<BizResult<MstProductGroup>> UpdateProductGroupAsync(int id, ProductGroupPatch patch, string actor = "api")
    {
        var row = await db.MstProductGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstProductGroup>.Missing("ErridInBrand.Mst_ProductGroup_CheckDB_ProductGroupNotFound", "Không tìm thấy nhóm hàng hóa.");

        if (patch.ProductGrpName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.ProductGrpName))
                return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_Update", "Tên nhóm hàng hóa không được để trống.");
            row.ProductGrpName = patch.ProductGrpName.Trim();
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<MstProductGroup>.Bad("ErridInBrand.Mst_ProductGroup_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.ProductGrpCodeParent != null) row.ProductGrpCodeParent = patch.ProductGrpCodeParent.Trim();
        if (patch.ProductGrpBUCode != null) row.ProductGrpBUCode = patch.ProductGrpBUCode.Trim();
        if (patch.ProductGrpBUPattern != null) row.ProductGrpBUPattern = patch.ProductGrpBUPattern.Trim();
        if (patch.ProductGrpDesc != null) row.ProductGrpDesc = patch.ProductGrpDesc.Trim();
        if (patch.BrandCode != null) row.BrandCode = patch.BrandCode.Trim();
        if (patch.ProductGrpLevel != null) row.ProductGrpLevel = patch.ProductGrpLevel.Trim();

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstProductGroup>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteProductGroupAsync(int id)
    {
        var row = await db.MstProductGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_ProductGroup_CheckDB_ProductGroupNotFound", "Không tìm thấy nhóm hàng hóa.");
        db.MstProductGroups.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 2. RptSvND_StorePoint/ShowpopupStorePoint
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<(List<RptSvNDStorePoint> Masters, List<RptSvNDStorePointDtl> Details)> GetStorePointsAsync(
        string? phoneNumber, string? programNo)
    {
        var mq = db.RptSvNDStorePoints.AsNoTracking().AsQueryable();
        var dq = db.RptSvNDStorePointDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var pat = $"%{phoneNumber.Trim()}%";
            mq = mq.Where(x => EF.Functions.Like(x.PhoneNumber, pat));
            dq = dq.Where(x => EF.Functions.Like(x.PhoneNumber, pat));
        }
        if (!string.IsNullOrWhiteSpace(programNo))
        {
            var pat = $"%{programNo.Trim()}%";
            mq = mq.Where(x => EF.Functions.Like(x.ProgramNo, pat) || EF.Functions.Like(x.ProgramNoSys, pat));
            dq = dq.Where(x => EF.Functions.Like(x.ProgramNoSys, pat) || (x.mlp_ProgramNo != null && EF.Functions.Like(x.mlp_ProgramNo, pat)));
        }
        var masters = await mq.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
        var details = await dq.OrderByDescending(x => x.Id).ToListAsync();
        return (masters, details);
    }

    public async Task<BizResult<RptSvNDStorePointDtl>> CreateStorePointDetailAsync(RptSvNDStorePointDtl input, string actor = "api")
    {
        var phone = input.PhoneNumber?.Trim() ?? "";
        var prodId = input.ProductID?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(prodId))
            return BizResult<RptSvNDStorePointDtl>.Bad("ErridInBrand.RptSvND_StorePoint_Add", "Cần Số điện thoại và ID sản phẩm.");
        if (input.ValPoint < 0)
            return BizResult<RptSvNDStorePointDtl>.Bad("ErridInBrand.RptSvND_StorePoint_Add", "Điểm tích được phải >= 0.");

        var progSys = string.IsNullOrWhiteSpace(input.ProgramNoSys) ? "LP.SYS.202601" : input.ProgramNoSys.Trim();
        var progNo = string.IsNullOrWhiteSpace(input.mlp_ProgramNo) ? "LP2026-01" : input.mlp_ProgramNo.Trim();
        var now = NowUtc();

        var dtl = new RptSvNDStorePointDtl
        {
            PhoneNumber = phone,
            ProgramNoSys = progSys,
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            ProductID = prodId,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            WarrantyNo = string.IsNullOrWhiteSpace(input.WarrantyNo) ? $"BH-{DateTime.UtcNow:yyyyMMddHHmmss}" : input.WarrantyNo.Trim(),
            WarrantyDTimeUTC = string.IsNullOrWhiteSpace(input.WarrantyDTimeUTC) ? now : input.WarrantyDTimeUTC.Trim(),
            WarrantyBy = string.IsNullOrWhiteSpace(input.WarrantyBy) ? phone : input.WarrantyBy.Trim(),
            WarrantyGPSLat = string.IsNullOrWhiteSpace(input.WarrantyGPSLat) ? "21.0285" : input.WarrantyGPSLat.Trim(),
            WarrantyGPSLong = string.IsNullOrWhiteSpace(input.WarrantyGPSLong) ? "105.8542" : input.WarrantyGPSLong.Trim(),
            ValPoint = input.ValPoint,
            ContentType = string.IsNullOrWhiteSpace(input.ContentType) ? "WARRANTY" : input.ContentType.Trim(),
            mlp_ProgramNo = progNo,
            mlpdl_ProductCodeUser = input.mlpdl_ProductCodeUser?.Trim(),
            mlpdl_ProductName = input.mlpdl_ProductName?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.RptSvNDStorePointDtls.Add(dtl);

        // Cập nhật bảng tổng hợp StorePoint
        var master = await db.RptSvNDStorePoints.FirstOrDefaultAsync(x => x.PhoneNumber == phone && x.ProgramNoSys == progSys);
        if (master == null)
        {
            master = new RptSvNDStorePoint
            {
                PhoneNumber = phone,
                ProgramNoSys = progSys,
                ProgramNo = progNo,
                OrgID = dtl.OrgID,
                NetworkID = dtl.NetworkID,
                TotalValPoint = dtl.ValPoint,
                TotalValPointAvail = dtl.ValPoint,
                FlagActive = "1",
                FlagGift = "1",
                ProductID = dtl.ProductID,
                WarrantyNo = dtl.WarrantyNo,
                WarrantyDTimeUTC = dtl.WarrantyDTimeUTC,
                WarrantyGPSLat = dtl.WarrantyGPSLat,
                WarrantyGPSLong = dtl.WarrantyGPSLong,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            db.RptSvNDStorePoints.Add(master);
        }
        else
        {
            master.TotalValPoint += dtl.ValPoint;
            master.TotalValPointAvail = master.TotalValPoint - master.TotalValPointUsed - master.TotalValPointExpired;
            master.ProductID = dtl.ProductID;
            master.WarrantyNo = dtl.WarrantyNo;
            master.WarrantyDTimeUTC = dtl.WarrantyDTimeUTC;
            master.LogLUDTimeUTC = now;
            master.LogLUBy = actor;
        }
        await db.SaveChangesAsync();
        return BizResult<RptSvNDStorePointDtl>.Success(dtl);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 3. Reports/ShowPopupTonKhoLot
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvInventoryBalanceLot>> GetTonKhoLotAsync(string? productCode, string? listInvCode, string? q)
    {
        var query = db.RptInvInventoryBalanceLots.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            query = query.Where(x => x.ProductCode == pc || x.ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(listInvCode))
        {
            var invs = listInvCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (invs.Length > 0) query = query.Where(x => invs.Contains(x.InvCode));
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductLotNo, pat)
                                  || EF.Functions.Like(x.InvCode, pat)
                                  || EF.Functions.Like(x.ProductCode, pat)
                                  || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat)));
        }
        return await query.OrderBy(x => x.InvCode).ThenBy(x => x.ProductCode).ThenBy(x => x.ProductLotNo).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<RptInvInventoryBalanceLot>> CreateTonKhoLotAsync(RptInvInventoryBalanceLot input)
    {
        var invCode = input.InvCode?.Trim() ?? "";
        var prdCode = input.ProductCode?.Trim() ?? "";
        var lotNo = input.ProductLotNo?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<RptInvInventoryBalanceLot>.Bad("ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound", "Mã kho (InvCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(prdCode) || string.IsNullOrWhiteSpace(lotNo) || input.Qty < 0)
            return BizResult<RptInvInventoryBalanceLot>.Bad("ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Cần Mã sản phẩm, Mã LOT và Số lượng >= 0.");

        var prd = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductCode == prdCode || p.Code == prdCode);
        var existing = await db.RptInvInventoryBalanceLots.FirstOrDefaultAsync(x => x.InvCode == invCode && x.ProductCode == prdCode && x.ProductLotNo == lotNo);
        if (existing != null)
        {
            existing.Qty = input.Qty;
            existing.UnitCode = input.UnitCode?.Trim() ?? existing.UnitCode;
            existing.ProductName = input.ProductName?.Trim() ?? existing.ProductName;
            await db.SaveChangesAsync();
            return BizResult<RptInvInventoryBalanceLot>.Success(existing);
        }

        var row = new RptInvInventoryBalanceLot
        {
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            InvCode = invCode,
            ProductLotNo = lotNo,
            ProductCode = prd?.ProductCode ?? prdCode,
            ProductCodeBase = input.ProductCodeBase?.Trim() ?? prd?.ProductCodeBase ?? prdCode,
            ProductCodeRoot = input.ProductCodeRoot?.Trim() ?? prd?.ProductCodeRoot ?? prdCode,
            ProductCodeUser = input.ProductCodeUser?.Trim() ?? prd?.ProductCodeUser ?? prd?.Code ?? prdCode,
            ProductName = input.ProductName?.Trim() ?? prd?.ProductName ?? prd?.Name ?? prdCode,
            ProductNameEN = input.ProductNameEN?.Trim() ?? prd?.ProductNameEN,
            FlagLot = string.IsNullOrWhiteSpace(input.FlagLot) ? "1" : input.FlagLot.Trim(),
            FlagSerial = string.IsNullOrWhiteSpace(input.FlagSerial) ? "0" : input.FlagSerial.Trim(),
            ProductType = string.IsNullOrWhiteSpace(input.ProductType) ? "PRODUCT" : input.ProductType.Trim(),
            UnitCode = input.UnitCode?.Trim() ?? prd?.UnitCode ?? "CAI",
            ValConvert = input.ValConvert > 0 ? input.ValConvert : 1,
            Qty = input.Qty
        };
        db.RptInvInventoryBalanceLots.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptInvInventoryBalanceLot>.Success(row);
    }

    public async Task<BizResult<RptInvInventoryBalanceLot>> UpdateTonKhoLotAsync(int id, InventoryBalanceLotPatch patch)
    {
        var row = await db.RptInvInventoryBalanceLots.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<RptInvInventoryBalanceLot>.Missing("ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound", "Không tìm thấy tồn kho theo Lô.");

        if (patch.Qty.HasValue)
        {
            if (patch.Qty.Value < 0)
                return BizResult<RptInvInventoryBalanceLot>.Bad("ErridInBrand.Rpt_Inv_InventoryBalanceLot", "Số lượng tồn không được âm.");
            row.Qty = patch.Qty.Value;
        }
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        if (patch.ProductCodeUser != null) row.ProductCodeUser = patch.ProductCodeUser.Trim();
        if (patch.ProductName != null) row.ProductName = patch.ProductName.Trim();
        if (patch.ProductNameEN != null) row.ProductNameEN = patch.ProductNameEN.Trim();
        if (patch.FlagLot != null) row.FlagLot = patch.FlagLot.Trim();
        if (patch.FlagSerial != null) row.FlagSerial = patch.FlagSerial.Trim();
        if (patch.ProductType != null) row.ProductType = patch.ProductType.Trim();
        if (patch.UnitCode != null) row.UnitCode = patch.UnitCode.Trim();
        if (patch.ValConvert.HasValue && patch.ValConvert.Value > 0) row.ValConvert = patch.ValConvert.Value;

        await db.SaveChangesAsync();
        return BizResult<RptInvInventoryBalanceLot>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteTonKhoLotAsync(int id)
    {
        var row = await db.RptInvInventoryBalanceLots.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Rpt_Inv_InventoryBalanceLotX_InventoryNotFound", "Không tìm thấy tồn kho theo Lô.");
        db.RptInvInventoryBalanceLots.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 4. Register/BuyPackage
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<OSInosPackage>> GetPackagesAsync(bool activeOnly = true)
    {
        var q = db.OSInosPackages.AsNoTracking().AsQueryable();
        if (activeOnly) q = q.Where(x => x.FlagActive == "1");
        var list = await q.ToListAsync();
        return list.OrderBy(x => x.Price).ToList();
    }

    public async Task<BizResult<OSInosPackage>> CreatePackageAsync(OSInosPackage input, string actor = "api")
    {
        var pkgId = input.PackageId?.Trim() ?? "";
        var name = input.Name?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(pkgId) || string.IsNullOrWhiteSpace(name) || input.Price < 0)
            return BizResult<OSInosPackage>.Bad("ErridNTVAN.RptSv_OS_Inos_Package_Get", "Mã gói, tên gói và đơn giá (>=0) là bắt buộc.");
        if (await db.OSInosPackages.AnyAsync(x => x.PackageId == pkgId))
            return BizResult<OSInosPackage>.Bad("ErridNTVAN.RptSv_OS_Inos_Package_Get", $"Gói '{pkgId}' đã tồn tại.");

        var row = new OSInosPackage
        {
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            PackageId = pkgId,
            Name = name,
            LicenseType = string.IsNullOrWhiteSpace(input.LicenseType) ? "YEAR" : input.LicenseType.Trim(),
            Subscription = string.IsNullOrWhiteSpace(input.Subscription) ? "12M" : input.Subscription.Trim(),
            Price = input.Price,
            ImageUrl = input.ImageUrl?.Trim(),
            IntroUrl = input.IntroUrl?.Trim(),
            Description = input.Description?.Trim(),
            Detail = input.Detail?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim(),
            IsDiscountable = string.IsNullOrWhiteSpace(input.IsDiscountable) ? "1" : input.IsDiscountable.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.OSInosPackages.Add(row);
        await db.SaveChangesAsync();
        return BizResult<OSInosPackage>.Success(row);
    }

    public async Task<BizResult<OSInosPackage>> UpdatePackageAsync(int id, OSInosPackagePatch patch, string actor = "api")
    {
        var row = await db.OSInosPackages.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<OSInosPackage>.Missing("ErridNTVAN.RptSv_OS_Inos_Package_Get", "Không tìm thấy gói dịch vụ.");

        if (patch.Name != null) row.Name = patch.Name.Trim();
        if (patch.Price.HasValue)
        {
            if (patch.Price.Value < 0)
                return BizResult<OSInosPackage>.Bad("ErridNTVAN.RptSv_OS_Inos_Package_Get", "Đơn giá gói không được âm.");
            row.Price = patch.Price.Value;
        }
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        if (patch.LicenseType != null) row.LicenseType = patch.LicenseType.Trim();
        if (patch.Subscription != null) row.Subscription = patch.Subscription.Trim();
        if (patch.ImageUrl != null) row.ImageUrl = patch.ImageUrl.Trim();
        if (patch.IntroUrl != null) row.IntroUrl = patch.IntroUrl.Trim();
        if (patch.Description != null) row.Description = patch.Description.Trim();
        if (patch.Detail != null) row.Detail = patch.Detail.Trim();
        if (patch.FlagActive != null) row.FlagActive = patch.FlagActive.Trim();
        if (patch.IsDiscountable != null) row.IsDiscountable = patch.IsDiscountable.Trim();

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<OSInosPackage>.Success(row);
    }

    public async Task<BizResult<InosLicOrder>> BuyPackageOrderAsync(BuyPackageRequest req, string actor = "web")
    {
        var activeItems = req.Packages.Where(p => p.FlagActive == "1" && p.Qty > 0).ToList();
        if (activeItems.Count == 0)
            return BizResult<InosLicOrder>.Bad("ErridNTVAN.WAS_OS_Inos_OrderService_CreateOrder", "Vui lòng chọn ít nhất 1 gói dịch vụ.");

        var dbPkgs = await db.OSInosPackages.AsNoTracking().ToListAsync();
        decimal totalAmount = 0;
        var names = new List<string>();
        var pkgIds = new List<string>();
        int totalQty = 0;

        foreach (var item in activeItems)
        {
            var pkg = dbPkgs.FirstOrDefault(p => p.PackageId == item.PackageId.Trim());
            if (pkg == null)
                return BizResult<InosLicOrder>.Bad("ErridNTVAN.RptSv_OS_Inos_Package_Get", $"Không tìm thấy gói '{item.PackageId}'.");
            totalAmount += pkg.Price * item.Qty;
            names.Add(pkg.Name);
            pkgIds.Add(pkg.PackageId);
            totalQty += item.Qty;
        }

        var disc = coreBiz.EvaluateRegisterDiscount(req.DiscountCode, totalAmount);
        if (!string.IsNullOrWhiteSpace(req.DiscountCode) && !disc.Valid)
            return BizResult<InosLicOrder>.Bad("ErridNTVAN.WAS_OS_Inos_OrderService_GetDiscountCode", disc.Message);

        var now = NowUtc();
        var count = await db.InosLicOrders.CountAsync() + 1;
        var order = new InosLicOrder
        {
            OrderNo = $"PKG{DateTime.UtcNow:yyyyMMdd}{count:D4}",
            PaymentCode = $"PAY{DateTime.UtcNow:yyyyMMddHHmmss}{count:D2}",
            OrgIdRef = string.IsNullOrWhiteSpace(req.OrgIdRef) ? "ORG001" : req.OrgIdRef.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(req.NetworkID) ? "NET001" : req.NetworkID.Trim(),
            MST = string.IsNullOrWhiteSpace(req.MST) ? "0106881234" : req.MST.Trim(),
            PackageId = string.Join(",", pkgIds),
            PackageName = string.Join(" + ", names),
            PackagePrice = totalAmount,
            Qty = totalQty,
            DLCode = "DL-VN-01",
            DiscountCode = disc.DiscountCode,
            TotalAmount = totalAmount,
            DiscountAmount = disc.DiscountAmount,
            TotalCost = disc.TotalAmountActual,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) || req.PaymentMethod.Trim().Equals("false", StringComparison.OrdinalIgnoreCase)
                ? "VNPAY"
                : req.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentStatus = "PENDING",
            AgreeTerms = true,
            Remark = string.IsNullOrWhiteSpace(req.Remark) ? "Thanh toán mua gói giải pháp" : req.Remark.Trim(),
            CreateUserId = actor,
            CreateDTimeUTC = now
        };
        db.InosLicOrders.Add(order);
        await db.SaveChangesAsync();
        return BizResult<InosLicOrder>.Success(order);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 5. Sys_User/ChangePassword
    // ═════════════════════════════════════════════════════════════════════════
    private static bool VerifyPasswordMatch(string? stored, string input)
    {
        if (string.IsNullOrEmpty(stored)) return false;
        if (stored == TurboBWave3Seeder.HashPassword(input)) return true;
        var sha256Hex = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(input)));
        if (string.Equals(stored, sha256Hex, StringComparison.OrdinalIgnoreCase)) return true;
        if (stored == $"HASH:{input.GetHashCode():X8}") return true;
        if (stored == input) return true;
        return false;
    }

    public async Task<BizResult<SysUser>> ChangePasswordAsync(ChangePasswordRequest req, string actor = "web")
    {
        var userCode = req.UserCode?.Trim() ?? "";
        var oldPwd = req.OldPassword?.Trim() ?? "";
        var newPwd = req.NewPassword?.Trim() ?? "";
        var confPwd = req.ConfirmPassword?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(userCode))
            return BizResult<SysUser>.Bad("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng không được để trống.");

        var user = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == userCode);
        if (user == null)
            return BizResult<SysUser>.Missing("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Mã người dùng '{userCode}' không có trong hệ thống!");

        if (req.RequireOldPassword)
        {
            if (oldPwd.Length < 6)
                return BizResult<SysUser>.Bad("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordOld", "Mật khẩu cũ từ 6 ký tự trở lên.");
            if (!VerifyPasswordMatch(user.UserPassword, oldPwd))
                return BizResult<SysUser>.Bad("ErridNTVAN.Sys_User_CheckAuthentication_InvalidPassword", "Mật khẩu cũ không đúng.");
        }

        if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 6)
            return BizResult<SysUser>.Bad("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Mật khẩu mới phải chứa ít nhất 6 ký tự.");
        if (!string.Equals(newPwd, confPwd, StringComparison.Ordinal))
            return BizResult<SysUser>.Bad("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Nhập lại mật khẩu mới không khớp.");

        user.UserPassword = TurboBWave3Seeder.HashPassword(newPwd);
        user.LogLUDTimeUTC = NowUtc();
        user.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysUser>.Success(user);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 6. Invoice_Invoice/CopyAndCreate
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<InvoiceInvoice>> ListInvoicesAsync(string? q)
    {
        var query = db.InvoiceInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvoiceCode, pat)
                                  || (x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, pat))
                                  || (x.CustomerMST != null && EF.Functions.Like(x.CustomerMST, pat)));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> GetInvoiceAsync(int id)
    {
        var inv = await db.InvoiceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (inv == null)
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Missing("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Không tìm thấy hóa đơn.");
        var dtls = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == inv.InvoiceCode).OrderBy(d => d.Idx).ToListAsync();
        return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Success((inv, dtls));
    }

    public async Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> CopyAndCreateInvoiceAsync(
        InvoiceCopyCreateInput input, string actor = "web")
    {
        var invIn = input.Invoice ?? new InvoiceInvoice();
        var invCode = string.IsNullOrWhiteSpace(invIn.InvoiceCode)
            ? $"INV{DateTime.UtcNow:yyyyMMddHHmmssfff}"
            : invIn.InvoiceCode.Trim();

        if (await db.InvoiceInvoices.AnyAsync(x => x.InvoiceCode == invCode))
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceExist", $"Số tra cứu hóa đơn '{invCode}' đã tồn tại.");
        if (string.IsNullOrWhiteSpace(invIn.InvoiceDateUTC))
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_AllocatedInv_InvoiceDateUTCIsNotNull", "Ngày hóa đơn không được trống.");
        if (input.Details == null || input.Details.Count == 0)
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblNotFound", "Hóa đơn phải có ít nhất 1 dòng hàng hóa.");

        var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var now = NowUtc();
        var dtlRows = new List<InvoiceInvoiceDtl>();
        decimal totalValInvoice = 0;
        decimal totalValVat = 0;
        int idx = 1;

        foreach (var d in input.Details)
        {
            var itemKey = !string.IsNullOrWhiteSpace(d.SpecCode) ? d.SpecCode.Trim() : (d.ProductID?.Trim() ?? "");
            if (string.IsNullOrWhiteSpace(itemKey))
                return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblInvalid", "Dòng hàng hóa thiếu mã hàng hóa (SpecCode/ProductID).");
            if (!seenCodes.Add(itemKey))
                return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtl_SpecCodeDuplicate", $"Mã hàng hóa '{itemKey}' bị trùng trong hóa đơn.");
            if (d.Qty <= 0 || d.UnitPrice < 0)
                return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.myCheck_Invoice_Invoice_Total_InvalidValue", "Số lượng phải > 0 và đơn giá >= 0.");

            var valInv = d.ValInvoice > 0 ? d.ValInvoice : Math.Round(d.Qty * d.UnitPrice - d.ValDiscount, 2);
            var valTax = d.ValTax > 0 ? d.ValTax : Math.Round(valInv * d.VATRate / 100m, 2);
            totalValInvoice += valInv;
            totalValVat += valTax;

            dtlRows.Add(new InvoiceInvoiceDtl
            {
                InvoiceCode = invCode,
                Idx = idx++,
                NetworkID = string.IsNullOrWhiteSpace(invIn.NetworkID) ? "NET001" : invIn.NetworkID.Trim(),
                SpecCode = d.SpecCode?.Trim() ?? itemKey,
                SpecName = d.SpecName?.Trim() ?? d.ProductName?.Trim() ?? itemKey,
                ProductID = d.ProductID?.Trim() ?? itemKey,
                ProductName = d.ProductName?.Trim() ?? d.SpecName?.Trim() ?? itemKey,
                VATRateCode = string.IsNullOrWhiteSpace(d.VATRateCode) ? $"VAT{(int)d.VATRate}" : d.VATRateCode.Trim(),
                VATRate = d.VATRate,
                VATDesc = string.IsNullOrWhiteSpace(d.VATDesc) ? $"{d.VATRate}%" : d.VATDesc.Trim(),
                UnitCode = string.IsNullOrWhiteSpace(d.UnitCode) ? "CAI" : d.UnitCode.Trim(),
                UnitName = string.IsNullOrWhiteSpace(d.UnitName) ? (d.UnitCode?.Trim() ?? "Cái") : d.UnitName.Trim(),
                UnitPrice = d.UnitPrice,
                Qty = d.Qty,
                ValInvoice = valInv,
                ValTax = valTax,
                InventoryCode = d.InventoryCode?.Trim(),
                DiscountRate = d.DiscountRate,
                ValDiscount = d.ValDiscount,
                InvoiceDtlStatus = "ACTIVE",
                Remark = d.Remark?.Trim(),
                InvoiceDCF1 = d.InvoiceDCF1?.Trim(),
                InvoiceDCF2 = d.InvoiceDCF2?.Trim(),
                InvoiceDCF3 = d.InvoiceDCF3?.Trim(),
                InvoiceDCF4 = d.InvoiceDCF4?.Trim(),
                InvoiceDCF5 = d.InvoiceDCF5?.Trim(),
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
        }

        var row = new InvoiceInvoice
        {
            InvoiceCode = invCode,
            MST = string.IsNullOrWhiteSpace(invIn.MST) ? "0106881234" : invIn.MST.Trim(),
            NetworkID = string.IsNullOrWhiteSpace(invIn.NetworkID) ? "NET001" : invIn.NetworkID.Trim(),
            RefNo = invIn.RefNo?.Trim(),
            FormNo = string.IsNullOrWhiteSpace(invIn.FormNo) ? "1" : invIn.FormNo.Trim(),
            Sign = string.IsNullOrWhiteSpace(invIn.Sign) ? "C26TLA" : invIn.Sign.Trim(),
            SourceInvoiceCode = string.IsNullOrWhiteSpace(invIn.SourceInvoiceCode) ? "INVOICEROOT" : invIn.SourceInvoiceCode.Trim(),
            InvoiceAdjType = invIn.InvoiceAdjType?.Trim(),
            PaymentMethodCode = string.IsNullOrWhiteSpace(invIn.PaymentMethodCode) ? "TM/CK" : invIn.PaymentMethodCode.Trim(),
            InvoiceType2 = invIn.InvoiceType2?.Trim(),
            InvoiceDateUTC = invIn.InvoiceDateUTC.Trim(),
            CustomerNNTCode = invIn.CustomerNNTCode?.Trim(),
            CustomerNNTName = invIn.CustomerNNTName?.Trim(),
            CustomerNNTAddress = invIn.CustomerNNTAddress?.Trim(),
            CustomerNNTPhone = invIn.CustomerNNTPhone?.Trim(),
            CustomerNNTBankName = invIn.CustomerNNTBankName?.Trim(),
            CustomerNNTEmail = invIn.CustomerNNTEmail?.Trim(),
            CustomerNNTAccNo = invIn.CustomerNNTAccNo?.Trim(),
            CustomerNNTBuyerName = invIn.CustomerNNTBuyerName?.Trim(),
            CustomerMST = invIn.CustomerMST?.Trim(),
            TInvoiceCode = string.IsNullOrWhiteSpace(invIn.TInvoiceCode) ? "TPL.01GTKT.001" : invIn.TInvoiceCode.Trim(),
            InvoiceNo = invIn.InvoiceNo?.Trim(),
            EmailSend = invIn.EmailSend?.Trim() ?? invIn.CustomerNNTEmail?.Trim(),
            TotalValInvoice = totalValInvoice,
            TotalValVAT = totalValVat,
            TotalValPmt = totalValInvoice + totalValVat,
            CurrencyCode = string.IsNullOrWhiteSpace(invIn.CurrencyCode) ? "VND" : invIn.CurrencyCode.Trim(),
            CurrencyRate = invIn.CurrencyRate > 0 ? invIn.CurrencyRate : 1,
            NNTFullName = invIn.NNTFullName?.Trim() ?? "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao",
            NNTFullAdress = invIn.NNTFullAdress?.Trim(),
            NNTPhone = invIn.NNTPhone?.Trim(),
            NNTFax = invIn.NNTFax?.Trim(),
            NNTEmail = invIn.NNTEmail?.Trim(),
            NNTWebsite = invIn.NNTWebsite?.Trim(),
            NNTAccNo = invIn.NNTAccNo?.Trim(),
            NNTBankName = invIn.NNTBankName?.Trim(),
            Remark = invIn.Remark?.Trim(),
            InvoiceCF9 = invIn.InvoiceCF9?.Trim(),
            InvoiceStatus = string.IsNullOrWhiteSpace(invIn.InvoiceStatus) ? "DRAFT" : invIn.InvoiceStatus.Trim(),
            FlagChange = string.IsNullOrWhiteSpace(invIn.FlagChange) ? "1" : invIn.FlagChange.Trim(),
            FlagConfirm = string.IsNullOrWhiteSpace(invIn.FlagConfirm) ? "0" : invIn.FlagConfirm.Trim(),
            FlagCheckCustomer = string.IsNullOrWhiteSpace(invIn.FlagCheckCustomer) ? "0" : invIn.FlagCheckCustomer.Trim(),
            iti_InvoiceTGroupCode = invIn.iti_InvoiceTGroupCode?.Trim() ?? "TGP.01GTKT",
            iti_InvoiceType = invIn.iti_InvoiceType?.Trim() ?? "01GTKT",
            itg_InvoiceTGroupCode = invIn.itg_InvoiceTGroupCode?.Trim() ?? "TGP.01GTKT",
            itg_Spec_Prd_Type = invIn.itg_Spec_Prd_Type?.Trim() ?? "SPEC",
            itg_VATType = invIn.itg_VATType?.Trim() ?? "nVAT",
            CopiedFromInvoiceCode = input.SourceInvoiceCode?.Trim(),
            AttachedDelFileSpec = invIn.AttachedDelFileSpec?.Trim(),
            AttachedDelFilePath = invIn.AttachedDelFilePath?.Trim(),
            ChangeDTimeUTC = invIn.ChangeDTimeUTC?.Trim(),
            ChangeBy = invIn.ChangeBy?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = actor,
            LUDTimeUTC = now,
            LUBy = actor,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };

        db.InvoiceInvoices.Add(row);
        db.InvoiceInvoiceDtls.AddRange(dtlRows);
        await db.SaveChangesAsync();
        return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Success((row, dtlRows));
    }

    public async Task<BizResult<(InvoiceInvoice Invoice, List<InvoiceInvoiceDtl> Details)>> UpdateInvoiceAsync(
        int id, InvoiceInvoicePatch patch, string actor = "api")
    {
        var row = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Missing("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Không tìm thấy hóa đơn.");

        if (patch.InvoiceDateUTC != null) row.InvoiceDateUTC = patch.InvoiceDateUTC.Trim();
        if (patch.PaymentMethodCode != null) row.PaymentMethodCode = patch.PaymentMethodCode.Trim();
        if (patch.CustomerNNTCode != null) row.CustomerNNTCode = patch.CustomerNNTCode.Trim();
        if (patch.CustomerNNTName != null) row.CustomerNNTName = patch.CustomerNNTName.Trim();
        if (patch.CustomerNNTAddress != null) row.CustomerNNTAddress = patch.CustomerNNTAddress.Trim();
        if (patch.CustomerNNTPhone != null) row.CustomerNNTPhone = patch.CustomerNNTPhone.Trim();
        if (patch.CustomerNNTBankName != null) row.CustomerNNTBankName = patch.CustomerNNTBankName.Trim();
        if (patch.CustomerNNTEmail != null) row.CustomerNNTEmail = patch.CustomerNNTEmail.Trim();
        if (patch.CustomerNNTAccNo != null) row.CustomerNNTAccNo = patch.CustomerNNTAccNo.Trim();
        if (patch.CustomerNNTBuyerName != null) row.CustomerNNTBuyerName = patch.CustomerNNTBuyerName.Trim();
        if (patch.CustomerMST != null) row.CustomerMST = patch.CustomerMST.Trim();
        if (patch.TInvoiceCode != null) row.TInvoiceCode = patch.TInvoiceCode.Trim();
        if (patch.FormNo != null) row.FormNo = patch.FormNo.Trim();
        if (patch.Sign != null) row.Sign = patch.Sign.Trim();
        if (patch.InvoiceStatus != null) row.InvoiceStatus = patch.InvoiceStatus.Trim();
        if (patch.FlagConfirm != null) row.FlagConfirm = patch.FlagConfirm.Trim();
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();

        var now = NowUtc();
        if (patch.Details != null)
        {
            if (patch.Details.Count == 0)
                return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Bad("ErridNTVAN.Invoice_Invoice_SaveX_Input_InvoiceDtlTblNotFound", "Chi tiết hóa đơn không được rỗng.");

            var oldDtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == row.InvoiceCode).ToListAsync();
            db.InvoiceInvoiceDtls.RemoveRange(oldDtls);
            decimal sumInv = 0, sumVat = 0;
            int idx = 1;
            foreach (var d in patch.Details)
            {
                var valInv = d.ValInvoice > 0 ? d.ValInvoice : Math.Round(d.Qty * d.UnitPrice - d.ValDiscount, 2);
                var valTax = d.ValTax > 0 ? d.ValTax : Math.Round(valInv * d.VATRate / 100m, 2);
                sumInv += valInv;
                sumVat += valTax;
                db.InvoiceInvoiceDtls.Add(new InvoiceInvoiceDtl
                {
                    InvoiceCode = row.InvoiceCode,
                    Idx = idx++,
                    NetworkID = row.NetworkID,
                    SpecCode = d.SpecCode?.Trim(),
                    SpecName = d.SpecName?.Trim(),
                    ProductID = d.ProductID?.Trim(),
                    ProductName = d.ProductName?.Trim(),
                    VATRateCode = d.VATRateCode?.Trim(),
                    VATRate = d.VATRate,
                    UnitCode = d.UnitCode?.Trim(),
                    UnitName = d.UnitName?.Trim(),
                    UnitPrice = d.UnitPrice,
                    Qty = d.Qty,
                    ValInvoice = valInv,
                    ValTax = valTax,
                    InvoiceDtlStatus = "ACTIVE",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
            row.TotalValInvoice = sumInv;
            row.TotalValVAT = sumVat;
            row.TotalValPmt = sumInv + sumVat;
        }

        row.LUDTimeUTC = now;
        row.LUBy = actor;
        row.LogLUDTimeUTC = now;
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        var dtls = await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == row.InvoiceCode).OrderBy(d => d.Idx).ToListAsync();
        return BizResult<(InvoiceInvoice, List<InvoiceInvoiceDtl>)>.Success((row, dtls));
    }

    public async Task<BizResult<bool>> DeleteInvoiceAsync(int id)
    {
        var row = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", "Không tìm thấy hóa đơn.");
        var dtls = await db.InvoiceInvoiceDtls.Where(d => d.InvoiceCode == row.InvoiceCode).ToListAsync();
        db.InvoiceInvoiceDtls.RemoveRange(dtls);
        db.InvoiceInvoices.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 7. Mst_NNT/StopService
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstNNT>> StopServiceAsync(StopServiceRequest req, string actor = "web")
    {
        MstNNT? nnt = null;
        if (req.Id.HasValue && req.Id.Value > 0)
            nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.Id == req.Id.Value);
        else if (!string.IsNullOrWhiteSpace(req.MST))
        {
            var mst = req.MST.Trim();
            nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.MST == mst);
        }
        else
        {
            nnt = await db.MstNNTs.OrderBy(x => x.Id).FirstOrDefaultAsync();
        }

        if (nnt == null)
            return BizResult<MstNNT>.Missing("ErridNTVAN.Mst_NNT_CheckDB_NNTNotFound", "Không tìm thấy đơn vị NNT.");

        var reason = req.ServiceStopReason?.Trim() ?? "";
        var details = req.ServiceStopDetails?.Trim() ?? "";

        if (reason is not ("1" or "2" or "3" or "4"))
            return BizResult<MstNNT>.Bad("ErridNTVAN.Mst_NNT_UpdServiceStop_InvalidServiceStopStatus", "Lý do ngừng dịch vụ phải chọn 1 trong các mã 1, 2, 3, 4.");

        if (reason == "4" && string.IsNullOrWhiteSpace(details))
            return BizResult<MstNNT>.Bad("ErridNTVAN.Mst_NNT_UpdServiceStop", "Khi chọn Lý do khác (4) bắt buộc nhập chi tiết lý do.");

        if (string.IsNullOrWhiteSpace(details))
        {
            details = reason switch
            {
                "1" => "Đường truyền mạng không đảm bảo",
                "2" => "Thời gian giao dịch quá lâu",
                "3" => "Dịch vụ không đáp ứng được yêu cầu",
                _ => details
            };
        }

        var now = NowUtc();
        nnt.ServiceStopReason = reason;
        nnt.ServiceStopDetails = details;
        nnt.ServiceStopStatus = "PENDING";
        nnt.ServiceStopDTimeUTC = now;
        nnt.ServiceStopBy = actor;
        nnt.LogLUDTimeUTC = now;
        nnt.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstNNT>.Success(nnt);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 8. Mst_NNT/UpdateidnAdmin
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstNNT>> UpdateNNTAdminAsync(int id, MstNNTAdminPatch patch, string actor = "web")
    {
        var baseRes = await coreBiz.UpdateMstNNTAsync(id, patch, actor);
        if (!baseRes.Ok) return baseRes;

        var nnt = baseRes.Data!;
        bool extraChanged = false;
        if (patch.CreatedDate != null) { nnt.CreatedDate = patch.CreatedDate.Trim(); extraChanged = true; }
        if (patch.ServiceStopStatus != null) { nnt.ServiceStopStatus = patch.ServiceStopStatus.Trim(); extraChanged = true; }
        if (patch.ServiceStopReason != null) { nnt.ServiceStopReason = patch.ServiceStopReason.Trim(); extraChanged = true; }
        if (patch.ServiceStopDetails != null) { nnt.ServiceStopDetails = patch.ServiceStopDetails.Trim(); extraChanged = true; }
        if (extraChanged)
        {
            nnt.LogLUDTimeUTC = NowUtc();
            nnt.LogLUBy = actor;
            await db.SaveChangesAsync();
        }
        return BizResult<MstNNT>.Success(nnt);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 9 & 10. InvoiceTempGroup/ViewCreate & ViewUpdate
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<InvoiceTempGroup>> ListInvoiceTempGroupsAsync(string? q)
    {
        var query = db.InvoiceTempGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvoiceTGroupCode, pat)
                                  || EF.Functions.Like(x.InvoiceTGroupName, pat)
                                  || EF.Functions.Like(x.MST, pat));
        }
        return await query.OrderByDescending(x => x.FlagActive).ThenBy(x => x.InvoiceTGroupCode).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> GetInvoiceTempGroupAsync(int id)
    {
        var g = await db.InvoiceTempGroups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (g == null)
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Missing("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", "Không tìm thấy loại mẫu hóa đơn.");
        var fields = await db.InvoiceTempGroupFields.AsNoTracking().Where(f => f.InvoiceTGroupCode == g.InvoiceTGroupCode).OrderBy(f => f.Id).ToListAsync();
        return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Success((g, fields));
    }

    public async Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> CreateInvoiceTempGroupAsync(
        InvoiceTempGroup input, List<InvoiceTempGroupField>? fields, string actor = "web")
    {
        var code = input.InvoiceTGroupCode?.Trim() ?? "";
        var name = input.InvoiceTGroupName?.Trim() ?? "";
        var vatType = input.VATType?.Trim() ?? "";
        var specType = input.Spec_Prd_Type?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(code))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidInvoiceTGroupCode", "Mã loại mẫu không được trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidInvoiceTGroupName", "Tên loại mẫu không được trống.");
        if (specType is not ("SPEC" or "PROCDUCT_ID"))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidSpec_Prd_Type", "Loại sản phẩm phải là SPEC hoặc PROCDUCT_ID.");
        if (vatType is not ("1VAT" or "nVAT"))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidVATType", "Loại hóa đơn VAT phải là 1VAT hoặc nVAT.");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.InvoiceTempGroups.AnyAsync(x => x.InvoiceTGroupCode == code))
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeExist", $"Mã loại mẫu '{code}' đã tồn tại.");

        var now = NowUtc();
        var row = new InvoiceTempGroup
        {
            InvoiceTGroupCode = code,
            MST = string.IsNullOrWhiteSpace(input.MST) ? "0106881234" : input.MST.Trim(),
            VATType = vatType,
            InvoiceTGroupName = name,
            InvoiceTGroupBody = input.InvoiceTGroupBody,
            FilePathThumbnail = input.FilePathThumbnail?.Trim(),
            Spec_Prd_Type = specType,
            FlagActive = flag,
            TTType = string.IsNullOrWhiteSpace(input.TTType) ? "TT78" : input.TTType.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };

        var fieldRows = new List<InvoiceTempGroupField>();
        if (fields != null)
        {
            foreach (var f in fields.Where(x => !string.IsNullOrWhiteSpace(x.DBFieldName)))
            {
                fieldRows.Add(new InvoiceTempGroupField
                {
                    InvoiceTGroupCode = code,
                    DBFieldName = f.DBFieldName.Trim(),
                    NetworkID = string.IsNullOrWhiteSpace(f.NetworkID) ? "NET001" : f.NetworkID.Trim(),
                    TCFType = string.IsNullOrWhiteSpace(f.TCFType) ? "Master" : f.TCFType.Trim(),
                    FlagActive = "1",
                    DBPhysicalType = f.DBPhysicalType?.Trim(),
                    icf_InvoiceCustomFieldCode = f.icf_InvoiceCustomFieldCode?.Trim(),
                    icf_InvoiceCustomFieldName = f.icf_InvoiceCustomFieldName?.Trim(),
                    idcf_InvoiceDtlCustomFieldCode = f.idcf_InvoiceDtlCustomFieldCode?.Trim(),
                    idcf_InvoiceDtlCustomFieldName = f.idcf_InvoiceDtlCustomFieldName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
        }

        db.InvoiceTempGroups.Add(row);
        if (fieldRows.Count > 0) db.InvoiceTempGroupFields.AddRange(fieldRows);
        await db.SaveChangesAsync();
        return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Success((row, fieldRows));
    }

    public async Task<BizResult<(InvoiceTempGroup Group, List<InvoiceTempGroupField> Fields)>> UpdateInvoiceTempGroupAsync(
        int id, InvoiceTempGroupPatch patch, string actor = "web")
    {
        var row = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Missing("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", "Không tìm thấy loại mẫu hóa đơn.");

        if (patch.InvoiceTGroupName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.InvoiceTGroupName))
                return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Update", "Tên loại mẫu không được trống.");
            row.InvoiceTGroupName = patch.InvoiceTGroupName.Trim();
        }
        if (patch.Spec_Prd_Type != null)
        {
            var st = patch.Spec_Prd_Type.Trim();
            if (st is not ("SPEC" or "PROCDUCT_ID"))
                return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Update_InvalidSpec_Prd_Type", "Loại sản phẩm phải là SPEC hoặc PROCDUCT_ID.");
            row.Spec_Prd_Type = st;
        }
        if (patch.VATType != null)
        {
            var vt = patch.VATType.Trim();
            if (vt is not ("1VAT" or "nVAT"))
                return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_Create_InvalidVATType", "Loại hóa đơn VAT phải là 1VAT hoặc nVAT.");
            row.VATType = vt;
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Bad("ErridNTVAN.Invoice_TempGroup_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.MST != null) row.MST = patch.MST.Trim();
        if (patch.InvoiceTGroupBody != null) row.InvoiceTGroupBody = patch.InvoiceTGroupBody;
        if (patch.FilePathThumbnail != null) row.FilePathThumbnail = patch.FilePathThumbnail.Trim();
        if (patch.TTType != null) row.TTType = patch.TTType.Trim();

        var now = NowUtc();
        row.LogLUDTimeUTC = now;
        row.LogLUBy = actor;

        if (patch.Fields != null)
        {
            var oldFields = await db.InvoiceTempGroupFields.Where(f => f.InvoiceTGroupCode == row.InvoiceTGroupCode).ToListAsync();
            db.InvoiceTempGroupFields.RemoveRange(oldFields);
            foreach (var f in patch.Fields.Where(x => !string.IsNullOrWhiteSpace(x.DBFieldName)))
            {
                db.InvoiceTempGroupFields.Add(new InvoiceTempGroupField
                {
                    InvoiceTGroupCode = row.InvoiceTGroupCode,
                    DBFieldName = f.DBFieldName.Trim(),
                    NetworkID = string.IsNullOrWhiteSpace(f.NetworkID) ? "NET001" : f.NetworkID.Trim(),
                    TCFType = string.IsNullOrWhiteSpace(f.TCFType) ? "Master" : f.TCFType.Trim(),
                    FlagActive = string.IsNullOrWhiteSpace(f.FlagActive) ? "1" : f.FlagActive.Trim(),
                    DBPhysicalType = f.DBPhysicalType?.Trim(),
                    icf_InvoiceCustomFieldCode = f.icf_InvoiceCustomFieldCode?.Trim(),
                    icf_InvoiceCustomFieldName = f.icf_InvoiceCustomFieldName?.Trim(),
                    idcf_InvoiceDtlCustomFieldCode = f.idcf_InvoiceDtlCustomFieldCode?.Trim(),
                    idcf_InvoiceDtlCustomFieldName = f.idcf_InvoiceDtlCustomFieldName?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
        }

        await db.SaveChangesAsync();
        var updatedFields = await db.InvoiceTempGroupFields.AsNoTracking().Where(f => f.InvoiceTGroupCode == row.InvoiceTGroupCode).OrderBy(f => f.Id).ToListAsync();
        return BizResult<(InvoiceTempGroup, List<InvoiceTempGroupField>)>.Success((row, updatedFields));
    }

    public async Task<BizResult<bool>> DeleteInvoiceTempGroupAsync(int id)
    {
        var row = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", "Không tìm thấy loại mẫu hóa đơn.");
        var fields = await db.InvoiceTempGroupFields.Where(f => f.InvoiceTGroupCode == row.InvoiceTGroupCode).ToListAsync();
        db.InvoiceTempGroupFields.RemoveRange(fields);
        db.InvoiceTempGroups.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 11 & 12. Register/VnPayReturn & License/VnPayReturnLiceseAdd
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<(VnPayTransaction Tx, InosLicOrder? Order)>> ProcessVnPayReturnAsync(
        VnPayReturnInput input, string returnType, string actor = "vnpay")
    {
        var orderNo = input.OrderNo?.Trim() ?? "";
        var payCode = input.vnp_TxnRef?.Trim() ?? input.PaymentCode?.Trim() ?? "";

        InosLicOrder? order = null;
        if (!string.IsNullOrWhiteSpace(orderNo))
            order = await db.InosLicOrders.FirstOrDefaultAsync(o => o.OrderNo == orderNo);
        else if (!string.IsNullOrWhiteSpace(payCode))
            order = await db.InosLicOrders.FirstOrDefaultAsync(o => o.PaymentCode == payCode);

        if (order == null)
            return BizResult<(VnPayTransaction, InosLicOrder?)>.Missing("ErridNTVAN.WAS_OS_Inos_OrderService_CheckOrderStatus", "Không tìm thấy giao dịch / đơn hàng.");

        var rspCode = input.vnp_ResponseCode?.Trim() ?? "";
        var rejected = VnPaySignature.Reject(input.VnPayFields());
        var sigValid = rejected == null;
        // Mã đơn không nằm trong chữ ký: phải đúng là đơn mà VNPay báo kết quả.
        if (sigValid && (string.IsNullOrEmpty(payCode) || (payCode != order.PaymentCode && payCode != order.OrderNo)))
            rejected = "Mã giao dịch VNPay không khớp đơn hàng.";
        else if (sigValid && !VnPaySignature.AmountMatches(input.vnp_Amount, order.TotalCost))
            rejected = "Số tiền VNPay báo về không khớp đơn hàng.";

        string payStatus;
        string msg;
        if (rejected != null)
        {
            payStatus = sigValid ? "REJECTED" : "INVALID_SIG";
            msg = rejected;
        }
        else if (VnPaySignature.IsPaid(rspCode, input.vnp_TransactionStatus))
        {
            payStatus = "PAID";
            msg = "Giao dịch được thực hiện thành công. Cảm ơn quý khách đã sử dụng dịch vụ";
        }
        else
        {
            payStatus = "FAILED";
            msg = "Giao dịch bị lỗi trong quá trình xử lý";
        }

        var now = NowUtc();
        int qtyAdded = 0;
        if (payStatus == "PAID")
        {
            // Gọi lặp không cộng giấy phép lần hai; gọi cùng lúc thì cột PaymentStatus chống ghi đè chặn khi lưu.
            var wasPaid = string.Equals(order.PaymentStatus, "PAID", StringComparison.OrdinalIgnoreCase);
            order.PaymentStatus = "PAID";
            order.ApproveDTimeUTC ??= now;

            if (returnType == "LICENSE_ADD" && !wasPaid)
            {
                // Số giấy phép lấy từ đơn; số do người gọi gửi lên không được VNPay ký.
                qtyAdded = Math.Max(1, order.Qty) * 1000;
                var nnt = !string.IsNullOrWhiteSpace(order.MST)
                    ? await db.MstNNTs.FirstOrDefaultAsync(n => n.MST == order.MST)
                    : await db.MstNNTs.OrderBy(n => n.Id).FirstOrDefaultAsync();
                if (nnt != null)
                {
                    nnt.QtyLicense += qtyAdded;
                    nnt.LogLUDTimeUTC = now;
                    nnt.LogLUBy = actor;
                }
            }
        }

        decimal amt = order.TotalCost;
        if (decimal.TryParse(input.vnp_Amount, out var parsedAmt) && parsedAmt > 0)
            amt = parsedAmt >= 100 ? parsedAmt / 100m : parsedAmt;

        var tx = new VnPayTransaction
        {
            OrderNo = order.OrderNo,
            PaymentCode = string.IsNullOrWhiteSpace(payCode) ? (order.PaymentCode ?? order.OrderNo) : payCode,
            ReturnType = returnType,
            NetworkID = order.NetworkID,
            MST = order.MST,
            Amount = amt,
            vnp_ResponseCode = rspCode,
            vnp_TransactionNo = input.vnp_TransactionNo?.Trim() ?? "",
            vnp_BankCode = input.vnp_BankCode?.Trim() ?? "",
            vnp_PayDate = string.IsNullOrWhiteSpace(input.vnp_PayDate) ? DateTime.UtcNow.ToString("yyyyMMddHHmmss") : input.vnp_PayDate.Trim(),
            vnp_OrderInfo = input.vnp_OrderInfo?.Trim() ?? order.Remark,
            vnp_SecureHash = input.vnp_SecureHash?.Trim() ?? "",
            SignatureValid = sigValid,
            PaymentStatus = payStatus,
            Message = msg,
            LicenseQtyAdded = qtyAdded,
            CreateDTimeUTC = now,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.VnPayTransactions.Add(tx);
        await db.SaveChangesAsync();
        return BizResult<(VnPayTransaction, InosLicOrder?)>.Success((tx, order));
    }

    public async Task<BizResult<InosLicOrder>> CheckOrderStatusAsync(string? orderNo, string? paymentCode)
    {
        InosLicOrder? order = null;
        if (!string.IsNullOrWhiteSpace(orderNo))
            order = await db.InosLicOrders.AsNoTracking().FirstOrDefaultAsync(o => o.OrderNo == orderNo.Trim());
        if (order == null && !string.IsNullOrWhiteSpace(paymentCode))
            order = await db.InosLicOrders.AsNoTracking().FirstOrDefaultAsync(o => o.PaymentCode == paymentCode.Trim());
        if (order == null)
            return BizResult<InosLicOrder>.Missing("ErridNTVAN.WAS_OS_Inos_OrderService_CheckOrderStatus", "Không tìm thấy đơn hàng.");
        return BizResult<InosLicOrder>.Success(order);
    }
}
