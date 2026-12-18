using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Models;

namespace MiniStamp.Services;

public sealed record InventoryInHeaderDto(
    int Id,
    string IF_InvInNo,
    string? IF_InvInNo_User,
    string? InvInDTime,
    string? InvCodeIn,
    string? mii_InvName,
    string? InvInType,
    string? miit_InvInTypeName,
    string IF_InvInStatus,
    string? CustomerCode,
    string? mct_CustomerName,
    string? AreaCode,
    string? RefNo,
    string? InvoiceNo,
    string? UserDeliver,
    string? ProductionBatch,
    string? ContractNo,
    string? ContainerNo,
    string? PlateNo,
    string? CreateBy,
    string? su_UserName_Create,
    string? CreateDTime,
    string? CreateDTimeUTC,
    string? ApprBy,
    string? ApprDTime,
    string? ApprDTimeUTC,
    string? CancelBy,
    string? CancelDTime,
    string? LUBy,
    string? LUDTimeUTC,
    string? Remark,
    string FlagQR,
    decimal TotalProductQty,
    int TotalLineCount,
    int TotalQrCount,
    decimal TotalValIn,
    decimal TotalValInDesc,
    decimal TotalValInAfterDesc,
    decimal TotalAmount);

public sealed record InventoryInLineDto(
    int Id,
    string IF_InvInNo,
    string ProductCode,
    string? UserProductCode,
    string ProductName,
    string Unit,
    string? UserUnitCode,
    string? LotNo,
    string? ManufactureDate,
    string? ProductionDate,
    string? ExpiryDate,
    string? ExpiredDate,
    string ExpiryStatus,
    int? DaysUntilExpiry,
    decimal Qty,
    decimal UserQty,
    decimal ValConvert,
    decimal UnitPrice,
    decimal UPIn,
    decimal Discount,
    decimal Amount,
    string? SerialNo,
    string Status,
    int QrCount,
    string? Remark);

public sealed record InventoryInQrItemDto(
    int Id,
    string QrCode,
    string SecretPin,
    string ProductCode,
    string ProductName,
    string? LotNo,
    string? ManufactureDate,
    string? ExpiryDate,
    string? BoxNo,
    string? CanNo,
    string? InvCode,
    string Status,
    string StatusLabel,
    string VerifyUrl,
    string QrSvgUrl,
    string? CreatedAt,
    string? CreatedBy,
    string? WarrantyNo,
    string? PhoneNoUser);

public sealed record InventoryInAuditLogDto(
    string Action,
    string Title,
    string Detail,
    string Actor,
    string Timestamp,
    string Tone);

public sealed record InventoryInQrProductOption(string ProductCode, string ProductName, int Count);

public sealed record InventoryInDetailResult(
    InventoryInHeaderDto Header,
    List<InventoryInLineDto> Lines,
    List<InventoryInQrItemDto> QrItems,
    int QrTotal,
    int QrPage,
    int QrPageSize,
    List<InventoryInQrProductOption> QrProductOptions,
    List<InventoryInAuditLogDto> AuditLogs);

public sealed class InventoryInFullLineRequest
{
    public string? ProductCode { get; set; }
    public string? ProductName { get; set; }
    public string? UserUnitCode { get; set; }
    public decimal UserQty { get; set; } = 1;
    public decimal? ValConvert { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? Discount { get; set; }
    public string? LotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ManufactureDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? ExpiryDate { get; set; }
    public string? SerialNo { get; set; }
    public string? Remark { get; set; }
}

public sealed class InventoryInFullCreateRequest
{
    public string? IF_InvInNo { get; set; }
    public string? IF_InvInNo_User { get; set; }
    public string? InvCodeIn { get; set; }
    public string? mii_InvName { get; set; }
    public string? InvInType { get; set; }
    public string? miit_InvInTypeName { get; set; }
    public string? InvInDTime { get; set; }
    public string? CustomerCode { get; set; }
    public string? mct_CustomerName { get; set; }
    public string? AreaCode { get; set; }
    public string? RefNo { get; set; }
    public string? InvoiceNo { get; set; }
    public string? UserDeliver { get; set; }
    public string? ContractNo { get; set; }
    public string? ContainerNo { get; set; }
    public string? PlateNo { get; set; }
    public string? Remark { get; set; }
    public bool ApproveNow { get; set; }
    public bool AutoGenerateQrs { get; set; } = true;
    public int QrsPerLine { get; set; } = 6;
    public List<InventoryInFullLineRequest> Lines { get; set; } = [];
}

public sealed class InventoryInGenerateQrRequest
{
    public string? ProductCode { get; set; }
    public int? LineId { get; set; }
    public int QtyPerLine { get; set; } = 10;
    public string? BoxPrefix { get; set; }
    public string? Remark { get; set; }
}

public sealed record InventoryInGenerateQrResult(
    int Id,
    string IF_InvInNo,
    int GeneratedCount,
    int TotalQrCount,
    List<InventoryInQrItemDto> QrItems);

public partial interface IInBrandBizService
{
    Task<BizResult<InventoryInDetailResult>> GetInventoryInDetailAsync(
        int id,
        string? qrSearch = null,
        string? qrProductCode = null,
        string? qrStatus = null,
        int qrPage = 1,
        int qrPageSize = 20,
        string? verifyBaseUrl = null);

    Task<BizResult<InventoryInDetailResult>> CreateInventoryInFullAsync(
        InventoryInFullCreateRequest req,
        string actor = "api",
        string? verifyBaseUrl = null);

    Task<BizResult<InventoryInGenerateQrResult>> GenerateInventoryInQrsAsync(
        int id,
        InventoryInGenerateQrRequest req,
        string actor = "api",
        string? verifyBaseUrl = null);
}

public partial class InBrandBizService
{
    public async Task<BizResult<InventoryInDetailResult>> GetInventoryInDetailAsync(
        int id,
        string? qrSearch = null,
        string? qrProductCode = null,
        string? qrStatus = null,
        int qrPage = 1,
        int qrPageSize = 20,
        string? verifyBaseUrl = null)
    {
        var master = await db.InventoryIns.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<InventoryInDetailResult>.Missing(
                "ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound",
                "Không tìm thấy phiếu nhập kho.");

        var invNo = master.IF_InvInNo;
        var dtls = await db.InventoryInDtls.AsNoTracking()
            .Where(d => d.IF_InvInNo == invNo)
            .OrderBy(d => d.Id)
            .ToListAsync();

        var allQrs = await db.InventoryVerifiedIDs.AsNoTracking()
            .Where(q => q.IF_InvInNo == invNo)
            .OrderByDescending(q => q.Id)
            .ToListAsync();

        // Lookup tên sản phẩm phòng trường hợp dòng detail hoặc QR bị thiếu mp_ProductName
        var prodCodes = dtls.Select(d => d.ProductCode)
            .Concat(allQrs.Select(q => q.ProductCode ?? ""))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var prodList = prodCodes.Count > 0
            ? await db.Products.AsNoTracking()
                .Where(p => (p.ProductCode != null && prodCodes.Contains(p.ProductCode)) || prodCodes.Contains(p.Code))
                .ToListAsync()
            : [];

        var prodByCode = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in prodList)
        {
            if (!string.IsNullOrWhiteSpace(p.ProductCode)) prodByCode[p.ProductCode] = p;
            if (!string.IsNullOrWhiteSpace(p.Code)) prodByCode[p.Code] = p;
        }

        // Map ngày hết hạn theo (ProductCode, LotNo) và fallback theo ProductCode
        var expiryByProdLot = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var expiryByProd = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var mfgByProdLot = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in dtls)
        {
            if (!string.IsNullOrWhiteSpace(d.ExpiredDate))
            {
                if (!string.IsNullOrWhiteSpace(d.LotNo))
                    expiryByProdLot[$"{d.ProductCode}|{d.LotNo}"] = d.ExpiredDate!;
                if (!expiryByProd.ContainsKey(d.ProductCode))
                    expiryByProd[d.ProductCode] = d.ExpiredDate!;
            }
            if (!string.IsNullOrWhiteSpace(d.ProductionDate) && !string.IsNullOrWhiteSpace(d.LotNo))
                mfgByProdLot[$"{d.ProductCode}|{d.LotNo}"] = d.ProductionDate!;
        }

        // Đếm số lượng QR gắn với từng dòng hàng hóa
        var qrCountByProdLot = allQrs
            .GroupBy(q => $"{q.ProductCode ?? ""}|{q.ProductionLotNo ?? ""}", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        var qrCountByProd = allQrs
            .GroupBy(q => q.ProductCode ?? "", StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        var multiLotProducts = dtls
            .GroupBy(d => d.ProductCode, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var today = DateTime.UtcNow.Date;
        var lineDtos = dtls.Select(d =>
        {
            prodByCode.TryGetValue(d.ProductCode, out var prod);
            var prodName = !string.IsNullOrWhiteSpace(d.mp_ProductName)
                ? d.mp_ProductName!
                : (prod?.ProductName ?? prod?.Name ?? d.ProductCode);
            var (expStatus, daysLeft) = ComputeExpiryState(d.ExpiredDate, today);

            var lotKey = $"{d.ProductCode}|{d.LotNo ?? ""}";
            int qrCount;
            if (multiLotProducts.Contains(d.ProductCode) && !string.IsNullOrWhiteSpace(d.LotNo))
                qrCount = qrCountByProdLot.GetValueOrDefault(lotKey, 0);
            else
                qrCount = qrCountByProdLot.TryGetValue(lotKey, out var exact) && exact > 0
                    ? exact
                    : qrCountByProd.GetValueOrDefault(d.ProductCode, 0);

            var qty = d.UserQty > 0 ? d.UserQty : d.Qty;
            var unitPrice = d.UPIn > 0 ? d.UPIn : d.UserPrice;
            var amount = d.ValInAfterDesc > 0 ? d.ValInAfterDesc : (d.ValInvIn > 0 ? d.ValInvIn : qty * unitPrice);

            return new InventoryInLineDto(
                Id: d.Id,
                IF_InvInNo: d.IF_InvInNo,
                ProductCode: d.ProductCode,
                UserProductCode: d.UserProductCode ?? d.mp_ProductCodeUser ?? prod?.Code,
                ProductName: prodName,
                Unit: d.UserUnitCode ?? d.UnitCode ?? prod?.UnitCode ?? "CAI",
                UserUnitCode: d.UserUnitCode ?? d.UnitCode,
                LotNo: d.LotNo,
                ManufactureDate: d.ProductionDate,
                ProductionDate: d.ProductionDate,
                ExpiryDate: d.ExpiredDate,
                ExpiredDate: d.ExpiredDate,
                ExpiryStatus: expStatus,
                DaysUntilExpiry: daysLeft,
                Qty: d.Qty > 0 ? d.Qty : qty,
                UserQty: qty,
                ValConvert: d.mp_ValConvert > 0 ? d.mp_ValConvert : 1m,
                UnitPrice: unitPrice,
                UPIn: unitPrice,
                Discount: d.ValInDesc,
                Amount: amount,
                SerialNo: d.SerialNo,
                Status: d.IF_InvInStatusDtl ?? master.IF_InvInStatus ?? "PENDING",
                QrCount: qrCount,
                Remark: d.Remark);
        }).ToList();

        // Map toàn bộ QR items
        var mappedQrs = allQrs.Select(q => MapQrItem(q, prodByCode, expiryByProdLot, expiryByProd, mfgByProdLot, verifyBaseUrl)).ToList();

        // Dropdown lọc theo SKU trong danh sách QR
        var productOpts = mappedQrs
            .GroupBy(x => x.ProductCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => new InventoryInQrProductOption(g.Key, g.First().ProductName, g.Count()))
            .OrderBy(x => x.ProductCode)
            .ToList();

        // Lọc & phân trang QR
        IEnumerable<InventoryInQrItemDto> filteredQrs = mappedQrs;
        if (!string.IsNullOrWhiteSpace(qrProductCode))
        {
            var pc = qrProductCode.Trim();
            filteredQrs = filteredQrs.Where(x => string.Equals(x.ProductCode, pc, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(qrStatus))
        {
            var st = qrStatus.Trim();
            filteredQrs = filteredQrs.Where(x => string.Equals(x.Status, st, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(qrSearch))
        {
            var kw = qrSearch.Trim();
            filteredQrs = filteredQrs.Where(x =>
                x.QrCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.SecretPin.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.ProductCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.ProductName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || (x.LotNo?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false)
                || (x.BoxNo?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var filteredList = filteredQrs.ToList();
        var safePage = Math.Max(1, qrPage);
        var safePageSize = Math.Clamp(qrPageSize, 5, 200);
        var pagedQrs = filteredList.Skip((safePage - 1) * safePageSize).Take(safePageSize).ToList();

        var distinctLots = lineDtos.Select(l => l.LotNo).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        var productionBatch = distinctLots.Count > 0 ? string.Join(", ", distinctLots.Take(3)) : master.InvFCFInCode02;
        var totalProductQty = lineDtos.Sum(l => l.UserQty);
        var computedAmount = lineDtos.Count > 0 ? lineDtos.Sum(l => l.Amount) : (master.TotalValInAfterDesc > 0 ? master.TotalValInAfterDesc : master.TotalValIn);

        var header = new InventoryInHeaderDto(
            Id: master.Id,
            IF_InvInNo: master.IF_InvInNo,
            IF_InvInNo_User: master.IF_InvInNo_User,
            InvInDTime: master.InvInDTime ?? master.CreateDTimeUTC ?? master.CreateDTime,
            InvCodeIn: master.InvCodeIn,
            mii_InvName: master.mii_InvName,
            InvInType: master.InvInType,
            miit_InvInTypeName: master.miit_InvInTypeName ?? ResolveInvInTypeName(master.InvInType),
            IF_InvInStatus: master.IF_InvInStatus ?? "PENDING",
            CustomerCode: master.CustomerCode,
            mct_CustomerName: master.mct_CustomerName,
            AreaCode: master.AreaCode,
            RefNo: master.RefNo,
            InvoiceNo: master.InvoiceNo,
            UserDeliver: master.UserDeliver,
            ProductionBatch: productionBatch,
            ContractNo: master.InvFCFInCode01,
            ContainerNo: master.InvFCFInCode02,
            PlateNo: master.InvFCFInCode03,
            CreateBy: master.CreateBy,
            su_UserName_Create: master.su_UserName_Create ?? master.CreateBy,
            CreateDTime: master.CreateDTime,
            CreateDTimeUTC: master.CreateDTimeUTC,
            ApprBy: master.ApprBy,
            ApprDTime: master.ApprDTime,
            ApprDTimeUTC: master.ApprDTimeUTC,
            CancelBy: master.CancelBy,
            CancelDTime: master.CancelDTime,
            LUBy: master.LUBy,
            LUDTimeUTC: master.LUDTimeUTC,
            Remark: master.Remark,
            FlagQR: allQrs.Count > 0 ? "1" : (master.FlagQR ?? "0"),
            TotalProductQty: totalProductQty,
            TotalLineCount: lineDtos.Count,
            TotalQrCount: allQrs.Count,
            TotalValIn: master.TotalValIn > 0 ? master.TotalValIn : computedAmount,
            TotalValInDesc: master.TotalValInDesc,
            TotalValInAfterDesc: master.TotalValInAfterDesc > 0 ? master.TotalValInAfterDesc : computedAmount,
            TotalAmount: computedAmount);

        var auditLogs = BuildAuditLogs(master, lineDtos, allQrs);

        return BizResult<InventoryInDetailResult>.Success(new InventoryInDetailResult(
            Header: header,
            Lines: lineDtos,
            QrItems: pagedQrs,
            QrTotal: filteredList.Count,
            QrPage: safePage,
            QrPageSize: safePageSize,
            QrProductOptions: productOpts,
            AuditLogs: auditLogs));
    }

    public async Task<BizResult<InventoryInDetailResult>> CreateInventoryInFullAsync(
        InventoryInFullCreateRequest req,
        string actor = "api",
        string? verifyBaseUrl = null)
    {
        var invNo = string.IsNullOrWhiteSpace(req.IF_InvInNo)
            ? $"PNK{DateTime.UtcNow:yyyyMMddHHmmss}"
            : req.IF_InvInNo.Trim();
        var invCode = (req.InvCodeIn ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<InventoryInDetailResult>.Bad(
                "ErridInBrand.InvF_InventoryIn_SaveX_InvCodeEmpty",
                "Vui lòng chọn Kho nhập (InvCodeIn).");

        var validLines = (req.Lines ?? [])
            .Where(l => !string.IsNullOrWhiteSpace(l.ProductCode) && l.UserQty > 0)
            .ToList();
        if (validLines.Count == 0)
            return BizResult<InventoryInDetailResult>.Bad(
                "ErridInBrand.InvF_InventoryIn_SaveX_EmptyLines",
                "Cần ít nhất 1 dòng hàng hóa có Mã sản phẩm và Số lượng > 0.");

        var masterInput = new InvFInventoryIn
        {
            IF_InvInNo = invNo,
            IF_InvInNo_User = string.IsNullOrWhiteSpace(req.IF_InvInNo_User) ? invNo : req.IF_InvInNo_User.Trim(),
            InvCodeIn = invCode,
            mii_InvCode = invCode,
            mii_InvName = req.mii_InvName?.Trim(),
            InvInType = string.IsNullOrWhiteSpace(req.InvInType) ? "NHAPSX" : req.InvInType.Trim(),
            miit_InvInTypeName = req.miit_InvInTypeName?.Trim(),
            InvInDTime = string.IsNullOrWhiteSpace(req.InvInDTime) ? NowUtc() : req.InvInDTime.Trim(),
            CustomerCode = req.CustomerCode?.Trim(),
            mct_CustomerName = req.mct_CustomerName?.Trim(),
            AreaCode = string.IsNullOrWhiteSpace(req.AreaCode) ? "MB" : req.AreaCode.Trim(),
            RefNo = req.RefNo?.Trim(),
            InvoiceNo = req.InvoiceNo?.Trim(),
            UserDeliver = req.UserDeliver?.Trim(),
            InvFCFInCode01 = req.ContractNo?.Trim(),
            InvFCFInCode02 = req.ContainerNo?.Trim(),
            InvFCFInCode03 = req.PlateNo?.Trim(),
            Remark = req.Remark?.Trim(),
            FlagQR = req.AutoGenerateQrs ? "1" : "0",
            su_UserName_Create = actor
        };

        var createdMaster = await CreateInventoryInAsync(masterInput, actor);
        if (!createdMaster.Ok || createdMaster.Data == null)
            return new BizResult<InventoryInDetailResult>(false, createdMaster.StatusCode, createdMaster.ErrorCode, createdMaster.Error, null);

        var master = createdMaster.Data;
        var now = NowUtc();

        // Giải tên kho nếu chưa có
        if (string.IsNullOrWhiteSpace(master.mii_InvName))
        {
            var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == invCode);
            if (inv != null) master.mii_InvName = inv.InvName;
        }

        decimal totalVal = 0m;
        decimal totalDesc = 0m;

        foreach (var line in validLines)
        {
            var pc = line.ProductCode!.Trim();
            var prod = await db.Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductCode == pc || p.Code == pc);
            var canonCode = prod != null
                ? (string.IsNullOrWhiteSpace(prod.ProductCode) ? prod.Code : prod.ProductCode)
                : pc;
            var valConvert = (line.ValConvert.HasValue && line.ValConvert.Value > 0)
                ? line.ValConvert.Value
                : (prod != null && prod.ValConvert > 0 ? prod.ValConvert : 1m);
            var qty = line.UserQty * valConvert;
            var upIn = line.UnitPrice.HasValue && line.UnitPrice.Value >= 0
                ? line.UnitPrice.Value
                : (prod?.UPBuy ?? 0m);
            var valInv = qty * upIn;
            var lineDesc = Math.Clamp(line.Discount ?? 0m, 0m, valInv);
            var valAfter = valInv - lineDesc;
            var mfgDate = !string.IsNullOrWhiteSpace(line.ProductionDate) ? line.ProductionDate!.Trim() : line.ManufactureDate?.Trim();
            var expDate = !string.IsNullOrWhiteSpace(line.ExpiredDate) ? line.ExpiredDate!.Trim() : line.ExpiryDate?.Trim();

            db.InventoryInDtls.Add(new InvFInventoryInDtl
            {
                IF_InvInNo = invNo,
                InvCodeIn = invCode,
                InvCodeInActual = invCode,
                ProductCode = canonCode,
                ProductCodeRoot = prod?.ProductCodeRoot ?? canonCode,
                ProductCodeBase = prod?.ProductCodeBase ?? canonCode,
                UserProductCode = prod?.ProductCodeUser ?? prod?.Code ?? pc,
                NetworkID = master.NetworkID ?? "NET001",
                OrgID = master.OrgID ?? "ORG001",
                Qty = qty,
                UserQty = line.UserQty,
                UPIn = upIn,
                UPInDesc = qty > 0 ? lineDesc / qty : 0m,
                ValInvIn = valInv,
                ValInDesc = lineDesc,
                ValInAfterDesc = valAfter,
                Price = prod?.UPSell ?? upIn,
                UserPrice = upIn,
                UnitCode = prod?.UnitCode ?? line.UserUnitCode ?? "CAI",
                UserUnitCode = string.IsNullOrWhiteSpace(line.UserUnitCode) ? (prod?.UnitCode ?? "CAI") : line.UserUnitCode.Trim(),
                IF_InvInStatusDtl = "PENDING",
                LotNo = string.IsNullOrWhiteSpace(line.LotNo) ? $"LOT-{DateTime.UtcNow:yyyyMMdd}" : line.LotNo.Trim(),
                ProductionDate = mfgDate,
                ExpiredDate = expDate,
                SerialNo = line.SerialNo?.Trim(),
                Remark = line.Remark?.Trim(),
                mp_ProductCode = canonCode,
                mp_ProductName = !string.IsNullOrWhiteSpace(line.ProductName) ? line.ProductName.Trim() : (prod?.ProductName ?? prod?.Name ?? pc),
                mp_ProductCodeUser = prod?.ProductCodeUser ?? prod?.Code ?? pc,
                mp_ProductCodeBase = prod?.ProductCodeBase ?? canonCode,
                mp_FlagLot = prod?.FlagLot ?? "1",
                mp_FlagSerial = prod?.FlagSerial ?? "0",
                mp_ValConvert = valConvert,
                mii_InvCode = invCode,
                mii_InvName = master.mii_InvName,
                LogLUDTime = now,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            });
            totalVal += valInv;
            totalDesc += lineDesc;
        }

        master.TotalValIn = totalVal;
        master.TotalValInDesc = totalDesc;
        master.TotalValInAfterDesc = totalVal - totalDesc;
        AppendInventoryInAuditLog(
            master,
            "CREATED",
            "Khởi tạo phiếu nhập kho đa dòng",
            $"Đã lập phiếu {invNo} vào kho {invCode} gồm {validLines.Count} dòng hàng hóa (tổng SL {validLines.Sum(x => x.UserQty):N0}).",
            actor,
            now);
        await db.SaveChangesAsync();

        if (req.AutoGenerateQrs)
        {
            var qrPerLine = Math.Clamp(req.QrsPerLine <= 0 ? 6 : req.QrsPerLine, 1, 50);
            await GenerateInventoryInQrsAsync(
                master.Id,
                new InventoryInGenerateQrRequest { QtyPerLine = qrPerLine, Remark = "Tự động sinh & gán mã QR khi lập phiếu nhập" },
                actor,
                verifyBaseUrl);
        }

        if (req.ApproveNow)
        {
            await ApproveInventoryInAsync(master.Id, req.Remark ?? "Duyệt ngay khi lập phiếu", actor);
        }

        return await GetInventoryInDetailAsync(master.Id, qrPage: 1, qrPageSize: 20, verifyBaseUrl: verifyBaseUrl);
    }

    public async Task<BizResult<InventoryInGenerateQrResult>> GenerateInventoryInQrsAsync(
        int id,
        InventoryInGenerateQrRequest req,
        string actor = "api",
        string? verifyBaseUrl = null)
    {
        var master = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (master == null)
            return BizResult<InventoryInGenerateQrResult>.Missing(
                "ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound",
                "Không tìm thấy phiếu nhập kho.");
        if (string.Equals(master.IF_InvInStatus, "CANCEL", StringComparison.OrdinalIgnoreCase))
            return BizResult<InventoryInGenerateQrResult>.Bad(
                "ErridInBrand.InvF_InventoryIn_Cancelled",
                $"Phiếu nhập {master.IF_InvInNo} đã hủy, không thể sinh thêm mã QR.");

        var linesQuery = db.InventoryInDtls.AsNoTracking().Where(d => d.IF_InvInNo == master.IF_InvInNo);
        if (req.LineId.HasValue && req.LineId.Value > 0)
            linesQuery = linesQuery.Where(d => d.Id == req.LineId.Value);
        else if (!string.IsNullOrWhiteSpace(req.ProductCode))
        {
            var pc = req.ProductCode.Trim();
            linesQuery = linesQuery.Where(d => d.ProductCode == pc || d.UserProductCode == pc);
        }

        var targetLines = await linesQuery.AsNoTracking().OrderBy(d => d.Id).ToListAsync();
        if (targetLines.Count == 0)
            return BizResult<InventoryInGenerateQrResult>.Bad(
                "InvF_InventoryInDtl_Empty",
                "Phiếu nhập chưa có dòng hàng hóa phù hợp để sinh mã QR.");

        var qtyPerLine = Math.Clamp(req.QtyPerLine <= 0 ? 10 : req.QtyPerLine, 1, 100);
        var now = NowUtc();
        var invShort = new string(master.IF_InvInNo.Where(char.IsLetterOrDigit).ToArray());
        if (invShort.Length > 10) invShort = invShort[^10..];
        var existingCount = await db.InventoryVerifiedIDs.CountAsync(x => x.IF_InvInNo == master.IF_InvInNo);
        var seq = existingCount;
        var boxPrefix = string.IsNullOrWhiteSpace(req.BoxPrefix) ? $"BOX-{invShort}" : req.BoxPrefix.Trim();

        var prodCodes = targetLines.Select(l => l.ProductCode).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var products = await db.Products
            .AsNoTracking()
            .Where(p => (p.ProductCode != null && prodCodes.Contains(p.ProductCode)) || prodCodes.Contains(p.Code))
            .ToListAsync();
        var prodMap = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in products)
        {
            if (!string.IsNullOrWhiteSpace(p.ProductCode)) prodMap[p.ProductCode] = p;
            if (!string.IsNullOrWhiteSpace(p.Code)) prodMap[p.Code] = p;
        }

        var createdEntities = new List<InvInventoryVerifiedID>();
        var expiryByProdLot = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var expiryByProd = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var mfgByProdLot = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in targetLines)
        {
            if (!string.IsNullOrWhiteSpace(line.ExpiredDate))
            {
                if (!string.IsNullOrWhiteSpace(line.LotNo))
                    expiryByProdLot[$"{line.ProductCode}|{line.LotNo}"] = line.ExpiredDate!;
                expiryByProd[line.ProductCode] = line.ExpiredDate!;
            }
            if (!string.IsNullOrWhiteSpace(line.ProductionDate) && !string.IsNullOrWhiteSpace(line.LotNo))
                mfgByProdLot[$"{line.ProductCode}|{line.LotNo}"] = line.ProductionDate!;

            prodMap.TryGetValue(line.ProductCode, out var prod);
            var prodName = line.mp_ProductName ?? prod?.ProductName ?? prod?.Name ?? line.ProductCode;
            var lotNo = string.IsNullOrWhiteSpace(line.LotNo) ? $"LOT-{DateTime.UtcNow:yyyyMMdd}" : line.LotNo!;
            var mfgStr = string.IsNullOrWhiteSpace(line.ProductionDate) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : line.ProductionDate!;

            StampBatch? stampBatch = null;
            if (prod != null)
            {
                var batchCode = $"IN-{invShort}-{prod.Code}";
                stampBatch = await db.Batches.FirstOrDefaultAsync(b => b.Code == batchCode);
                if (stampBatch == null)
                {
                    DateTime.TryParse(mfgStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var mfgDt);
                    stampBatch = new StampBatch
                    {
                        Code = batchCode,
                        ProductId = prod.Id,
                        LotNo = lotNo,
                        MfgDate = mfgDt == default ? DateTime.Today : mfgDt,
                        Quantity = 0,
                        CreatedBy = actor,
                        LifecycleStatus = "Printed",
                        AssignedAreaCode = master.AreaCode ?? "MB"
                    };
                    db.Batches.Add(stampBatch);
                    await db.SaveChangesAsync();
                }
            }

            for (int k = 0; k < qtyPerLine; k++)
            {
                seq++;
                var suffix = Guid.NewGuid().ToString("N")[..4].ToUpperInvariant();
                var qrId = $"QR{invShort[^Math.Min(6, invShort.Length)..]}-{seq:D4}-{suffix}";
                var pin = Random.Shared.Next(100000, 999999).ToString();
                var boxNo = $"{boxPrefix}-{(seq - 1) / 10 + 1:D2}";
                var canNo = $"CAN-{invShort}-01";

                var vid = new InvInventoryVerifiedID
                {
                    IDNo = qrId,
                    PIN = pin,
                    QR_PIN = $"{qrId}|{pin}",
                    NetworkID = master.NetworkID ?? "NET001",
                    OrgID = master.OrgID ?? "ORG001",
                    ProductCode = line.ProductCode,
                    mp_ProductCode = line.ProductCode,
                    mp_ProductCodeUser = line.UserProductCode ?? prod?.Code,
                    mp_ProductName = prodName,
                    ProductionLotNo = lotNo,
                    ProductionDate = mfgStr,
                    ShiftInCode = "CA1",
                    UserKCS = actor,
                    BoxNo = boxNo,
                    CanNo = canNo,
                    IF_InvInNo = master.IF_InvInNo,
                    InvInDTime = now,
                    InvBy = actor,
                    CustomerCode = master.CustomerCode,
                    mc_CustomerName = master.mct_CustomerName,
                    InvCode = master.InvCodeIn,
                    InvName = master.mii_InvName,
                    OrgID_Inv = master.OrgID ?? "ORG001",
                    mma_AreaCode = master.AreaCode ?? "MB",
                    FlagMap = "1",
                    FlagPIN = "1",
                    FlagBox = "1",
                    FlagCan = "1",
                    FlagSales = "0",
                    FlagNG = "0",
                    FlagUI = "1",
                    FlagShow = "1",
                    IDType = "NORMAL",
                    StampCode = qrId,
                    StampType = "ID",
                    MapIDDTimeUTC = now,
                    MapIDBy = actor,
                    CreateBy = actor,
                    CreateDTimeUTC = now,
                    LUBy = actor,
                    LUDTimeUTC = now,
                    LogLUBy = actor,
                    LogLUDTimeUTC = now
                };
                db.InventoryVerifiedIDs.Add(vid);
                createdEntities.Add(vid);

                if (stampBatch != null && prod != null)
                {
                    db.Stamps.Add(new Stamp
                    {
                        QrId = qrId,
                        Pin = pin,
                        BatchId = stampBatch.Id,
                        ProductId = prod.Id,
                        Status = StampStatus.Generated
                    });
                    stampBatch.Quantity++;
                }
            }
        }

        var beforeQr = SnapshotInvIn(master);
        master.FlagQR = "1";
        master.LUBy = actor;
        master.LUDTime = now;
        master.LUDTimeUTC = now;
        master.LogLUBy = actor;
        master.LogLUDTime = now;
        master.LogLUDTimeUTC = now;

        AppendInventoryInAuditLog(
            master,
            "GENERATE_QR",
            $"Sinh & gán {createdEntities.Count} mã QR cho lô hàng",
            $"Đã tạo và gán {createdEntities.Count} tem QR+PIN cho {targetLines.Count} dòng sản phẩm ({string.Join(", ", targetLines.Select(x => x.ProductCode).Distinct())}).",
            actor,
            now);

        _audit.AddEntry(
            "InvFInventoryIn",
            master.IF_InvInNo,
            $"Phiếu nhập kho {master.IF_InvInNo} · {master.InvCodeIn}",
            "GENERATE_QR",
            actor,
            beforeQr,
            new
            {
                iF_InvInNo = master.IF_InvInNo,
                invCodeIn = master.InvCodeIn,
                iF_InvInStatus = master.IF_InvInStatus,
                flagQR = master.FlagQR,
                qrGeneratedCount = createdEntities.Count,
                totalQrCount = existingCount + createdEntities.Count,
                remark = master.Remark
            },
            reason: $"Sinh & gán {createdEntities.Count} mã QR cho phiếu {master.IF_InvInNo}");

        await db.SaveChangesAsync();

        var totalQr = await db.InventoryVerifiedIDs.CountAsync(x => x.IF_InvInNo == master.IF_InvInNo);
        var mapped = createdEntities
            .Select(q => MapQrItem(q, prodMap, expiryByProdLot, expiryByProd, mfgByProdLot, verifyBaseUrl))
            .ToList();

        return BizResult<InventoryInGenerateQrResult>.Success(new InventoryInGenerateQrResult(
            Id: master.Id,
            IF_InvInNo: master.IF_InvInNo,
            GeneratedCount: createdEntities.Count,
            TotalQrCount: totalQr,
            QrItems: mapped));
    }

    internal static void AppendInventoryInAuditLog(
        InvFInventoryIn master,
        string action,
        string title,
        string detail,
        string actor,
        string? atUtc = null)
    {
        try
        {
            JsonObject root;
            if (!string.IsNullOrWhiteSpace(master.InfoJson))
            {
                root = JsonNode.Parse(master.InfoJson) as JsonObject ?? new JsonObject();
            }
            else
            {
                root = new JsonObject();
            }

            var arr = root["auditTrail"] as JsonArray ?? new JsonArray();
            arr.Add(new JsonObject
            {
                ["action"] = action,
                ["title"] = title,
                ["detail"] = detail,
                ["actor"] = string.IsNullOrWhiteSpace(actor) ? "system" : actor,
                ["timestamp"] = atUtc ?? DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            });
            root["auditTrail"] = arr;
            master.InfoJson = root.ToJsonString();
        }
        catch (Exception ex)
        {
            // Giữ nguyên nếu InfoJson chứa văn bản tự do không phải JSON
            Console.Error.WriteLine($"[MiniStamp] InventoryIn InfoJson audit append skipped ({ex.GetType().Name})");
        }
    }

    private static (string Status, int? DaysUntilExpiry) ComputeExpiryState(string? expiredDate, DateTime todayUtc)
    {
        if (string.IsNullOrWhiteSpace(expiredDate)) return ("NONE", null);
        if (!DateTime.TryParse(expiredDate.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var expDt))
            return ("NONE", null);
        var days = (int)Math.Floor((expDt.Date - todayUtc).TotalDays);
        if (days < 0) return ("EXPIRED", days);
        if (days <= 90) return ("EXPIRING_SOON", days);
        return ("OK", days);
    }

    private static string ResolveInvInTypeName(string? invInType) => (invInType ?? "").ToUpperInvariant() switch
    {
        "NHAPSX" or "NHAPKHO_SX" => "Nhập kho thành phẩm sản xuất",
        "NHAPMUA" => "Nhập mua hàng hóa",
        "NHAPTRA" => "Nhập hàng trả lại",
        "NHAPDC" => "Nhập điều chuyển nội bộ",
        _ => string.IsNullOrWhiteSpace(invInType) ? "Nhập kho tem & hàng hóa" : invInType
    };

    private static InventoryInQrItemDto MapQrItem(
        InvInventoryVerifiedID q,
        Dictionary<string, Product> prodByCode,
        Dictionary<string, string> expiryByProdLot,
        Dictionary<string, string> expiryByProd,
        Dictionary<string, string> mfgByProdLot,
        string? verifyBaseUrl)
    {
        var pCode = q.ProductCode ?? q.mp_ProductCode ?? "";
        prodByCode.TryGetValue(pCode, out var prod);
        var prodName = !string.IsNullOrWhiteSpace(q.mp_ProductName)
            ? q.mp_ProductName!
            : (prod?.ProductName ?? prod?.Name ?? pCode);
        var lotKey = $"{pCode}|{q.ProductionLotNo ?? ""}";
        expiryByProdLot.TryGetValue(lotKey, out var expDate);
        if (string.IsNullOrWhiteSpace(expDate)) expiryByProd.TryGetValue(pCode, out expDate);
        var mfgDate = q.ProductionDate;
        if (string.IsNullOrWhiteSpace(mfgDate)) mfgByProdLot.TryGetValue(lotKey, out mfgDate);

        string status;
        string statusLabel;
        if (q.FlagNG == "1")
        {
            status = "NG";
            statusLabel = "Tem lỗi (NG)";
        }
        else if (!string.IsNullOrWhiteSpace(q.WarrantyDateStart))
        {
            status = "ACTIVATED";
            statusLabel = "Khách đã kích hoạt";
        }
        else if (q.FlagSales == "1")
        {
            status = "SOLD";
            statusLabel = "Đã xuất bán ĐL";
        }
        else if (q.FlagMap == "1")
        {
            status = "MAPPED";
            statusLabel = "Đã gán sản phẩm";
        }
        else
        {
            status = "GENERATED";
            statusLabel = "Mới sinh mã";
        }

        var prefix = string.IsNullOrWhiteSpace(verifyBaseUrl) ? "" : verifyBaseUrl.TrimEnd('/');
        var verifyUrl = $"{prefix}/#/public-verify?code={Uri.EscapeDataString(q.IDNo)}";
        var qrSvgUrl = $"/api/v1/stamps/qr-svg?code={Uri.EscapeDataString(q.IDNo)}&px=4";

        return new InventoryInQrItemDto(
            Id: q.Id,
            QrCode: q.IDNo,
            SecretPin: q.PIN ?? "—",
            ProductCode: pCode,
            ProductName: prodName,
            LotNo: q.ProductionLotNo,
            ManufactureDate: mfgDate,
            ExpiryDate: expDate,
            BoxNo: q.BoxNo,
            CanNo: q.CanNo,
            InvCode: q.InvCode,
            Status: status,
            StatusLabel: statusLabel,
            VerifyUrl: verifyUrl,
            QrSvgUrl: qrSvgUrl,
            CreatedAt: q.CreateDTimeUTC ?? q.InvInDTime,
            CreatedBy: q.CreateBy ?? q.InvBy,
            WarrantyNo: q.WarrantyNo,
            PhoneNoUser: q.PhoneNoUser);
    }

    private static List<InventoryInAuditLogDto> BuildAuditLogs(
        InvFInventoryIn master,
        List<InventoryInLineDto> lines,
        List<InvInventoryVerifiedID> qrs)
    {
        var logs = new List<InventoryInAuditLogDto>();

        // 1. Đọc auditTrail lưu bền vững trong InfoJson (nếu có)
        var hasPersistedCreated = false;
        var hasPersistedApproved = false;
        var hasPersistedCancelled = false;
        if (!string.IsNullOrWhiteSpace(master.InfoJson))
        {
            try
            {
                if (JsonNode.Parse(master.InfoJson) is JsonObject obj && obj["auditTrail"] is JsonArray arr)
                {
                    foreach (var node in arr)
                    {
                        if (node is not JsonObject ev) continue;
                        var act = ev["action"]?.GetValue<string>() ?? "INFO";
                        if (act == "CREATED") hasPersistedCreated = true;
                        if (act == "APPROVED") hasPersistedApproved = true;
                        if (act == "CANCELLED") hasPersistedCancelled = true;
                        logs.Add(new InventoryInAuditLogDto(
                            Action: act,
                            Title: ev["title"]?.GetValue<string>() ?? act,
                            Detail: ev["detail"]?.GetValue<string>() ?? "",
                            Actor: ev["actor"]?.GetValue<string>() ?? "system",
                            Timestamp: ev["timestamp"]?.GetValue<string>() ?? (master.LUDTimeUTC ?? ""),
                            Tone: act switch
                            {
                                "APPROVED" => "success",
                                "CANCELLED" => "danger",
                                "GENERATE_QR" => "info",
                                "UPDATED" => "warning",
                                _ => "primary"
                            }));
                    }
                }
            }
            catch (Exception ex)
            {
                /* bỏ qua InfoJson tự do */
                Console.Error.WriteLine($"[MiniStamp] InventoryIn InfoJson audit parse skipped ({ex.GetType().Name})");
            }
        }

        // 2. Bổ sung các mốc lifecycle chuẩn từ header nếu chưa có trong auditTrail
        if (!hasPersistedCreated)
        {
            logs.Insert(0, new InventoryInAuditLogDto(
                Action: "CREATED",
                Title: "Khởi tạo phiếu nhập kho",
                Detail: $"Lập phiếu {master.IF_InvInNo} tại kho {master.InvCodeIn} ({master.mii_InvName ?? "Kho nhập"}) gồm {lines.Count} dòng SP, tổng SL {lines.Sum(x => x.UserQty):N0}.",
                Actor: master.su_UserName_Create ?? master.CreateBy ?? "system",
                Timestamp: master.CreateDTimeUTC ?? master.CreateDTime ?? master.InvInDTime ?? "",
                Tone: "primary"));
        }

        if (qrs.Count > 0 && !logs.Any(x => x.Action == "GENERATE_QR"))
        {
            var firstQrTime = qrs.Select(q => q.MapIDDTimeUTC ?? q.CreateDTimeUTC).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t))
                ?? master.CreateDTimeUTC ?? "";
            logs.Add(new InventoryInAuditLogDto(
                Action: "GENERATE_QR",
                Title: "Gán mã tem QR chống giả cho lô nhập",
                Detail: $"Đã liên kết {qrs.Count} mã QR định danh từng sản phẩm với phiếu {master.IF_InvInNo}.",
                Actor: qrs.FirstOrDefault()?.MapIDBy ?? master.CreateBy ?? "system",
                Timestamp: firstQrTime,
                Tone: "info"));
        }

        if (!string.IsNullOrWhiteSpace(master.LUDTimeUTC)
            && !string.Equals(master.LUDTimeUTC, master.CreateDTimeUTC, StringComparison.Ordinal)
            && !string.Equals(master.LUDTimeUTC, master.ApprDTimeUTC, StringComparison.Ordinal)
            && !logs.Any(x => x.Action == "UPDATED"))
        {
            logs.Add(new InventoryInAuditLogDto(
                Action: "UPDATED",
                Title: "Cập nhật thông tin phiếu nhập",
                Detail: string.IsNullOrWhiteSpace(master.Remark) ? "Cập nhật thông tin chứng từ & danh mục hàng nhập." : $"Ghi chú mới: {master.Remark}",
                Actor: master.LUBy ?? "system",
                Timestamp: master.LUDTimeUTC!,
                Tone: "warning"));
        }

        if (string.Equals(master.IF_InvInStatus, "APPROVE", StringComparison.OrdinalIgnoreCase) && !hasPersistedApproved)
        {
            logs.Add(new InventoryInAuditLogDto(
                Action: "APPROVED",
                Title: "Phê duyệt nhập kho chính thức",
                Detail: $"Xác nhận nhập tồn kho {master.InvCodeIn} và mở khóa lô tem QR đưa vào lưu thông.",
                Actor: master.ApprBy ?? master.LUBy ?? "admin",
                Timestamp: master.ApprDTimeUTC ?? master.ApprDTime ?? master.LUDTimeUTC ?? "",
                Tone: "success"));
        }

        if (string.Equals(master.IF_InvInStatus, "CANCEL", StringComparison.OrdinalIgnoreCase) && !hasPersistedCancelled)
        {
            logs.Add(new InventoryInAuditLogDto(
                Action: "CANCELLED",
                Title: "Hủy phiếu nhập kho",
                Detail: string.IsNullOrWhiteSpace(master.Remark) ? "Phiếu nhập đã bị hủy bỏ." : $"Lý do: {master.Remark}",
                Actor: master.CancelBy ?? master.LUBy ?? "admin",
                Timestamp: master.CancelDTime ?? master.LUDTimeUTC ?? "",
                Tone: "danger"));
        }

        return logs;
    }
}
