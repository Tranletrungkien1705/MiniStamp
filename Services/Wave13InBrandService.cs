using System.Net;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

/// <summary>
/// Triển khai dịch vụ SOLID cho 26 màn hình hoàn thiện 100% 2019.6.InBrandCloud (Wave 13).
/// Tương thích hoàn toàn với cả SQLite và Neon PostgreSQL (schema ministamp).
/// </summary>
public class Wave13InBrandService(AppDbContext db) : IWave13InBrandService
{
    private static readonly string[] CkFolders = ["/StampTemplates", "/ProductImages", "/Logos", "/Invoices"];

    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    private static string EscapeLike(string raw)
        => raw.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static string GuessMime(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".svg" => "image/svg+xml",
            ".pdf" => "application/pdf",
            ".xlsx" or ".xls" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".csv" => "text/csv",
            ".html" or ".htm" => "text/html",
            _ => "application/octet-stream"
        };
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 1. CKFinder Media Manager (connector, popup, popups, standalone)
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public async Task<List<SysMediaFile>> GetMediaFilesAsync(string? folder, string? q)
    {
        var query = db.SysMediaFiles.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(folder) && folder.Trim() != "/")
        {
            var fl = folder.Trim();
            query = query.Where(x => x.Folder == fl);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.FileName, pat, "\\")
                                  || EF.Functions.Like(x.FileCode, pat, "\\")
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat, "\\")));
        }
        return await query.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task<BizResult<CkFinderConnectorResult>> ExecuteCkFinderCommandAsync(
        string command, string? folder, string? fileName, string? mimeType, long sizeBytes, string? remark, string actor = "api")
    {
        var cmd = string.IsNullOrWhiteSpace(command) ? "GetFiles" : command.Trim();
        var currentFolder = string.IsNullOrWhiteSpace(folder) ? "/StampTemplates" : folder.Trim();
        if (!currentFolder.StartsWith('/')) currentFolder = "/" + currentFolder;

        if (cmd.Equals("QuickUpload", StringComparison.OrdinalIgnoreCase))
        {
            var up = await UploadMediaFileAsync(new MediaUploadRequest
            {
                FileName = fileName ?? "",
                Folder = currentFolder,
                MimeType = mimeType,
                SizeBytes = sizeBytes,
                Remark = remark
            }, actor);
            if (!up.Ok) return BizResult<CkFinderConnectorResult>.Bad(up.ErrorCode!, up.Error!);
            var listAfter = await GetMediaFilesAsync(currentFolder, null);
            return BizResult<CkFinderConnectorResult>.Success(
                new CkFinderConnectorResult(cmd, currentFolder, CkFolders.ToList(), listAfter, up.Data));
        }

        if (cmd.Equals("DeleteFile", StringComparison.OrdinalIgnoreCase))
        {
            var target = await db.SysMediaFiles.FirstOrDefaultAsync(x =>
                x.Folder == currentFolder && (x.FileName == fileName || x.FileCode == fileName));
            if (target is null)
                return BizResult<CkFinderConnectorResult>.Missing("ErridInBrand.CKFinder_FileNotFound", "Không tìm thấy tệp cần xóa.");
            db.SysMediaFiles.Remove(target);
            await db.SaveChangesAsync();
            var listAfter = await GetMediaFilesAsync(currentFolder, null);
            return BizResult<CkFinderConnectorResult>.Success(
                new CkFinderConnectorResult(cmd, currentFolder, CkFolders.ToList(), listAfter, target));
        }

        var files = cmd.Equals("GetFolders", StringComparison.OrdinalIgnoreCase)
            ? []
            : await GetMediaFilesAsync(currentFolder, null);

        return BizResult<CkFinderConnectorResult>.Success(
            new CkFinderConnectorResult(cmd, currentFolder, CkFolders.ToList(), files, null));
    }

    /// <inheritdoc />
    public async Task<BizResult<SysMediaFile>> UploadMediaFileAsync(MediaUploadRequest req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.FileName))
            return BizResult<SysMediaFile>.Bad("ErridInBrand.CKFinder_InvalidFileName", "Tên tệp tải lên không được để trống.");

        var cleanName = Path.GetFileName(req.FileName.Trim());
        var ext = Path.GetExtension(cleanName).ToLowerInvariant();
        var allowed = new[] { ".png", ".jpg", ".jpeg", ".gif", ".svg", ".pdf", ".xlsx", ".xls", ".csv", ".html" };
        if (!allowed.Contains(ext))
            return BizResult<SysMediaFile>.Bad("ErridInBrand.CKFinder_InvalidExtension", $"Định dạng tệp '{ext}' không được phép tải lên.");

        var folder = string.IsNullOrWhiteSpace(req.Folder) ? "/StampTemplates" : req.Folder.Trim();
        if (!folder.StartsWith('/')) folder = "/" + folder;

        var code = $"MED-{DateTime.UtcNow:yyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
        var url = string.IsNullOrWhiteSpace(req.Url)
            ? $"/uploads{folder.ToLowerInvariant()}/{cleanName}"
            : req.Url.Trim();

        var entity = new SysMediaFile
        {
            FileCode = code,
            FileName = cleanName,
            Folder = folder,
            MimeType = string.IsNullOrWhiteSpace(req.MimeType) ? GuessMime(cleanName) : req.MimeType.Trim(),
            SizeBytes = req.SizeBytes > 0 ? req.SizeBytes : 16384,
            Url = url,
            ThumbUrl = url,
            StorageType = "LOCAL",
            UploadedBy = actor,
            CreatedDTimeUTC = NowUtc(),
            FlagActive = "1",
            Remark = req.Remark
        };
        db.SysMediaFiles.Add(entity);
        await db.SaveChangesAsync();
        return BizResult<SysMediaFile>.Success(entity);
    }

    /// <inheritdoc />
    public async Task<BizResult<bool>> DeleteMediaFileAsync(int id)
    {
        var item = await db.SysMediaFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
            return BizResult<bool>.Missing("ErridInBrand.CKFinder_FileNotFound", "Không tìm thấy tệp phương tiện.");
        db.SysMediaFiles.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 2. License Store (ShowPopupLicense)
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public async Task<List<OSInosPackage>> GetLicensePackagesAsync(string? orgId)
    {
        var list = (await db.OSInosPackages.AsNoTracking()
            .Where(x => x.FlagActive == "1")
            .ToListAsync())
            .OrderBy(x => x.Price)
            .ToList();
        if (list.Count > 0) return list;

        return
        [
            new OSInosPackage { PackageId = "PKG-STARTER", Name = "Gói Khởi tạo InBrand Starter", LicenseType = "YEAR", Subscription = "12M", Price = 3000000m, Description = "50.000 tem QR xác thực + 300 hóa đơn điện tử/năm", IsDiscountable = "1", FlagActive = "1" },
            new OSInosPackage { PackageId = "PKG-PRO", Name = "Gói Doanh nghiệp InBrand Pro", LicenseType = "YEAR", Subscription = "12M", Price = 6500000m, Description = "250.000 tem QR + Cảnh báo lấn vùng GPS + 1.000 hóa đơn", IsDiscountable = "1", FlagActive = "1" },
            new OSInosPackage { PackageId = "PKG-ENTERPRISE", Name = "Gói Tập đoàn InBrand Enterprise", LicenseType = "YEAR", Subscription = "12M", Price = 14500000m, Description = "Không giới hạn kho/đại lý + 1.000.000 tem QR + 5.000 hóa đơn", IsDiscountable = "1", FlagActive = "1" }
        ];
    }

    /// <inheritdoc />
    public async Task<BizResult<LicenseCalcSummary>> CalculateLicenseOrderAsync(LicensePurchaseRequest req)
    {
        var validItems = (req.Items ?? []).Where(x => !string.IsNullOrWhiteSpace(x.PackageId) && x.Qty > 0).ToList();
        if (validItems.Count == 0)
            return BizResult<LicenseCalcSummary>.Bad("ErridInBrand.License_EmptyPackageSelection", "Vui lòng chọn ít nhất 1 gói bản quyền có số lượng > 0.");

        var packages = await GetLicensePackagesAsync(req.OrgIdRef);
        var pkgMap = packages.ToDictionary(x => x.PackageId, StringComparer.OrdinalIgnoreCase);

        var lines = new List<LicenseCalcLine>();
        decimal totalAmount = 0m;
        decimal discountableAmount = 0m;

        foreach (var item in validItems)
        {
            if (!pkgMap.TryGetValue(item.PackageId.Trim(), out var pkg))
                return BizResult<LicenseCalcSummary>.Missing("ErridInBrand.License_PackageNotFound", $"Không tìm thấy gói '{item.PackageId}'.");

            var lineAmount = pkg.Price * item.Qty;
            totalAmount += lineAmount;
            var canDisc = pkg.IsDiscountable == "1";
            if (canDisc) discountableAmount += lineAmount;

            lines.Add(new LicenseCalcLine(pkg.PackageId, pkg.Name, item.Qty, pkg.Price, lineAmount, canDisc));
        }

        decimal discRate = 0m;
        if (!string.IsNullOrWhiteSpace(req.DiscountCode))
        {
            var dc = req.DiscountCode.Trim().ToUpperInvariant();
            discRate = dc switch
            {
                "INBRAND10" => 0.10m,
                "VIP20" => 0.20m,
                "LAMTHAO15" => 0.15m,
                _ => -1m
            };
            if (discRate < 0m)
                return BizResult<LicenseCalcSummary>.Bad("Register_InvalidDiscountCode", $"Mã giảm giá '{req.DiscountCode}' không hợp lệ.");
        }

        var discountAmount = Math.Round(discountableAmount * discRate, 0, MidpointRounding.AwayFromZero);
        var totalCost = Math.Max(0m, totalAmount - discountAmount);
        return BizResult<LicenseCalcSummary>.Success(
            new LicenseCalcSummary(totalAmount, discRate, discountAmount, totalCost, lines));
    }

    /// <inheritdoc />
    public async Task<BizResult<LicensePurchaseResult>> PurchaseLicenseBundleAsync(LicensePurchaseRequest req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.MST))
            return BizResult<LicensePurchaseResult>.Bad("ErridInBrand.Mst_NNT_InvalidMST", "Vui lòng nhập Mã số thuế doanh nghiệp.");

        var calc = await CalculateLicenseOrderAsync(req);
        if (!calc.Ok) return BizResult<LicensePurchaseResult>.Bad(calc.ErrorCode!, calc.Error!);

        var sum = calc.Data!;
        var mst = req.MST.Trim();
        var orderNo = $"LIC-{DateTime.UtcNow:yyMMddHHmmss}-{Random.Shared.Next(100, 999)}";
        var nowUtc = NowUtc();
        var first = sum.Lines[0];

        var order = new InosLicOrder
        {
            OrderNo = orderNo,
            PaymentCode = "PAY-" + orderNo,
            OrgIdRef = string.IsNullOrWhiteSpace(req.OrgIdRef) ? "ORG001" : req.OrgIdRef.Trim(),
            NetworkID = "NET001",
            MST = mst,
            PackageId = string.Join(",", sum.Lines.Select(x => x.PackageId)),
            PackageName = string.Join(" + ", sum.Lines.Select(x => $"{x.PackageName} x{x.Qty}")),
            PackagePrice = first.UnitPrice,
            Qty = sum.Lines.Sum(x => x.Qty),
            DiscountCode = req.DiscountCode?.Trim().ToUpperInvariant(),
            TotalAmount = sum.TotalAmount,
            DiscountAmount = sum.DiscountAmount,
            TotalCost = sum.TotalCost,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "VNPAY" : req.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentStatus = "PAID",
            PaymentStatusDesc = "Đã thanh toán & cấp hạn mức tức thời",
            Status = "APPROVE",
            AgreeTerms = true,
            Remark = $"Mua gói bản quyền qua ShowPopupLicense ({sum.Lines.Count} gói)",
            CreateUserId = actor,
            CreateDTime = nowUtc,
            CreateDTimeUTC = nowUtc,
            ApproveDTime = nowUtc,
            ApproveDTimeUTC = nowUtc
        };
        db.InosLicOrders.Add(order);

        int addedInvoices = sum.Lines.Sum(l => l.PackageId.ToUpperInvariant() switch
        {
            "PKG-ENTERPRISE" => 5000 * l.Qty,
            "PKG-PRO" => 1000 * l.Qty,
            _ => 300 * l.Qty
        });
        int addedStamps = sum.Lines.Sum(l => l.PackageId.ToUpperInvariant() switch
        {
            "PKG-ENTERPRISE" => 50000 * l.Qty,
            "PKG-PRO" => 15000 * l.Qty,
            _ => 5000 * l.Qty
        });

        var invLic = await db.InvoiceLicenses.FirstOrDefaultAsync(x => x.MST == mst);
        if (invLic is null)
        {
            invLic = new InvoiceLicense
            {
                MST = mst,
                NetworkID = "NET001",
                TotalQty = addedInvoices,
                Qty = addedInvoices,
                FlagActive = "1",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = actor
            };
            db.InvoiceLicenses.Add(invLic);
        }
        else
        {
            invLic.TotalQty += addedInvoices;
            invLic.Qty += addedInvoices;
            invLic.LogLUDTimeUTC = nowUtc;
            invLic.LogLUBy = actor;
        }

        var nnt = await db.MstNNTs.FirstOrDefaultAsync(x => x.MST == mst);
        int newStampQuota = addedStamps;
        if (nnt != null)
        {
            nnt.QtyLicense += addedStamps;
            nnt.PackageCode = first.PackageId;
            nnt.LogLUDTimeUTC = nowUtc;
            nnt.LogLUBy = actor;
            newStampQuota = nnt.QtyLicense;
        }

        await db.SaveChangesAsync();
        return BizResult<LicensePurchaseResult>.Success(
            new LicensePurchaseResult(order, sum, invLic.TotalQty, newStampQuota));
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 3. User-Inventory Mapping & BindDataMst_Inventory
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public async Task<(List<MstInventory> Items, int Total)> SearchInventoriesPagedAsync(
        string? q, string? invType, string? flagActive, int page = 0, int pageSize = 20)
    {
        if (page < 0) page = 0;
        if (pageSize <= 0) pageSize = 20;

        var query = db.MstInventories.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.InvCode, pat, "\\")
                                  || EF.Functions.Like(x.InvName, pat, "\\")
                                  || (x.InvAddress != null && EF.Functions.Like(x.InvAddress, pat, "\\"))
                                  || (x.InvContactName != null && EF.Functions.Like(x.InvContactName, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(invType))
        {
            var it = invType.Trim();
            query = query.Where(x => x.InvType == it);
        }
        if (!string.IsNullOrWhiteSpace(flagActive))
        {
            var fa = flagActive.Trim();
            query = query.Where(x => x.FlagActive == fa);
        }

        var total = await query.CountAsync();
        var items = await query.OrderBy(x => x.InvCode).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    /// <inheritdoc />
    public async Task<BizResult<UserMapInventoryViewModel>> GetUserMapInventoryAsync(string invCode)
    {
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<UserMapInventoryViewModel>.Bad("ErridInBrand.Mst_Inventory_Create_InvalidInvCode", "Vui lòng chọn mã kho.");

        var code = invCode.Trim();
        var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == code);
        if (inv is null)
            return BizResult<UserMapInventoryViewModel>.Missing("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", $"Không tìm thấy kho '{code}'.");

        var users = await db.SysUsers.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.UserCode).ToListAsync();
        var mappedSet = (await db.MstUserMapInventories.AsNoTracking()
            .Where(x => x.InvCode == code)
            .Select(x => x.UserCode)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var vmUsers = users.Select(u => new UserInventoryMapItem(
            u.UserCode, u.UserName, u.Position, u.PhoneNo, mappedSet.Contains(u.UserCode))).ToList();

        return BizResult<UserMapInventoryViewModel>.Success(new UserMapInventoryViewModel(inv.InvCode, inv.InvName, vmUsers));
    }

    /// <inheritdoc />
    public async Task<BizResult<List<MstUserMapInventory>>> SaveUserMapInventoryAsync(string invCode, List<string> userCodes, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_UserMapInventory_Save_MstUserMapInventoryTblNotFound", "Mã kho không hợp lệ.");

        var code = invCode.Trim();
        var inv = await db.MstInventories.FirstOrDefaultAsync(x => x.InvCode == code);
        if (inv is null)
            return BizResult<List<MstUserMapInventory>>.Missing("Mst_UserMapInventory_Save_MstUserMapInventoryTblNotFound", $"Không tìm thấy kho '{code}'.");
        if (inv.FlagIn_Out != "1")
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho '{code}' không cho phép nhập/xuất.");

        var distinctCodes = (userCodes ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var existing = await db.MstUserMapInventories.Where(x => x.InvCode == code).ToListAsync();
        db.MstUserMapInventories.RemoveRange(existing);

        var nowUtc = NowUtc();
        var added = new List<MstUserMapInventory>();
        foreach (var uc in distinctCodes)
        {
            var row = new MstUserMapInventory
            {
                OrgID = inv.OrgID ?? "ORG001",
                NetworkID = inv.NetworkID ?? "NET001",
                InvCode = code,
                UserCode = uc,
                Remark = "Gán qua GetUserMapInventory",
                LogLUDTimeUTC = nowUtc,
                LogLUBy = actor
            };
            db.MstUserMapInventories.Add(row);
            added.Add(row);
        }

        await db.SaveChangesAsync();
        return BizResult<List<MstUserMapInventory>>.Success(added);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 4. Cascading Lookups (Province, District, Mst_NNT)
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public async Task<List<MstProvince>> LoadProvincesAsync(string? q)
    {
        var query = db.MstProvinces.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.ProvinceCode, pat, "\\") || EF.Functions.Like(x.ProvinceName, pat, "\\"));
        }
        return await query.OrderBy(x => x.ProvinceCode).AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<MstDistrict>> LoadDistrictsAsync(string? provinceCode, string? q)
    {
        var query = db.MstDistricts.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(provinceCode))
        {
            var pc = provinceCode.Trim();
            query = query.Where(x => x.ProvinceCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.DistrictCode, pat, "\\") || EF.Functions.Like(x.DistrictName, pat, "\\"));
        }
        return await query.OrderBy(x => x.DistrictCode).AsNoTracking().ToListAsync();
    }

    /// <inheritdoc />
    public async Task<List<MstNNT>> LoadMstNntsAsync(string? mst, string? q)
    {
        var query = db.MstNNTs.AsNoTracking().Where(x => x.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var patMst = $"%{EscapeLike(mst.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.MST, patMst, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.MST, pat, "\\") || EF.Functions.Like(x.NNTFullName, pat, "\\"));
        }
        return await query.OrderBy(x => x.MST).AsNoTracking().ToListAsync();
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 5. Temp_PrintTemp *_BK
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public async Task<(List<TempPrintTemp> Items, int Total)> SearchPrintTempsBkAsync(
        string? q, string? tempType, string? status, int page = 0, int pageSize = 20)
    {
        if (page < 0) page = 0;
        if (pageSize <= 0) pageSize = 20;

        var query = db.PrintTemps.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.PrintTempCode, pat, "\\")
                                  || (x.PrintTempName != null && EF.Functions.Like(x.PrintTempName, pat, "\\"))
                                  || (x.PrintTempDesc != null && EF.Functions.Like(x.PrintTempDesc, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(tempType))
        {
            var tt = tempType.Trim();
            query = query.Where(x => x.TempType == tt);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.PrintTempStatus == st);
        }

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    /// <inheritdoc />
    public async Task<BizResult<TempPrintTemp>> GetPrintTempBkAsync(string idOrCode)
    {
        TempPrintTemp? item = null;
        if (int.TryParse(idOrCode, out var id))
            item = await db.PrintTemps.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
        {
            var code = (idOrCode ?? "").Trim();
            item = await db.PrintTemps.AsNoTracking().FirstOrDefaultAsync(x => x.PrintTempCode == code);
        }
        return item is null
            ? BizResult<TempPrintTemp>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_NotFound", "Không tìm thấy mẫu tem in.")
            : BizResult<TempPrintTemp>.Success(item);
    }

    /// <inheritdoc />
    public async Task<BizResult<TempPrintTemp>> CreatePrintTempBkAsync(PrintTempBkCreateRequest req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.PrintTempCode))
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", "Mã mẫu tem không được để trống.");

        var code = req.PrintTempCode.Trim();
        if (await db.PrintTemps.AnyAsync(x => x.PrintTempCode == code))
            return BizResult<TempPrintTemp>.Conflict("ErridInBrand.Temp_PrintTemp_CheckDB_Exist", $"Mã mẫu tem '{code}' đã tồn tại.");

        var nowUtc = NowUtc();
        var item = new TempPrintTemp
        {
            PrintTempCode = code,
            PrintTempCodeUser = code,
            OrgID = "ORG001",
            NetworkID = "NET001",
            PrintTempName = string.IsNullOrWhiteSpace(req.PrintTempName) ? (req.PrintTempDesc ?? code) : req.PrintTempName.Trim(),
            PrintTempDesc = req.PrintTempDesc ?? req.PrintTempName ?? code,
            TempType = string.IsNullOrWhiteSpace(req.TempType) ? "TEM40X30" : req.TempType.Trim(),
            mttp_TempType = string.IsNullOrWhiteSpace(req.TempType) ? "TEM40X30" : req.TempType.Trim(),
            StampMaterial = string.IsNullOrWhiteSpace(req.StampMaterial) ? "Decal vỡ chống bóc" : req.StampMaterial.Trim(),
            FlagPIN = req.FlagPIN == "0" ? "0" : "1",
            TempFilePath = string.IsNullOrWhiteSpace(req.TempFilePath) ? $"/files/{code.ToLowerInvariant()}.pdf" : req.TempFilePath.Trim(),
            TempFileName = $"{code.ToLowerInvariant()}.pdf",
            PrintTempStatus = "PENDING",
            FlagActive = "1",
            Remark = req.Remark,
            CreateBy = actor,
            CreateDTimeUTC = string.IsNullOrWhiteSpace(req.CreateDTimeUTC) ? nowUtc : req.CreateDTimeUTC.Trim(),
            LUBy = actor,
            LUDTimeUTC = nowUtc,
            LogLUBy = actor,
            LogLUDTimeUTC = nowUtc
        };
        db.PrintTemps.Add(item);
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(item);
    }

    /// <inheritdoc />
    public async Task<BizResult<TempPrintTemp>> UpdatePrintTempBkAsync(int id, PrintTempPatch patch, string actor = "api")
    {
        var item = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
            return BizResult<TempPrintTemp>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_NotFound", "Không tìm thấy mẫu tem in.");

        if (patch.PrintTempName != null) item.PrintTempName = patch.PrintTempName.Trim();
        if (patch.PrintTempDesc != null) item.PrintTempDesc = patch.PrintTempDesc.Trim();
        if (patch.TempType != null) { item.TempType = patch.TempType.Trim(); item.mttp_TempType = item.TempType; }
        if (patch.StampMaterial != null) item.StampMaterial = patch.StampMaterial.Trim();
        if (patch.FlagPIN != null) item.FlagPIN = patch.FlagPIN == "0" ? "0" : "1";
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive == "0" ? "0" : "1";
        if (patch.TempFilePath != null) item.TempFilePath = patch.TempFilePath.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();

        item.LUBy = actor;
        item.LUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = item.LUDTimeUTC;
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(item);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 6. Invoice Template Presets (1VAT, NVAT, Mau1VAT, MauBasic, MauKHX20, MauNVAT)
    // ═════════════════════════════════════════════════════════════════════════

    private static List<InvoiceTemplatePreset> DefaultInvoicePresets() =>
    [
        new InvoiceTemplatePreset
        {
            PresetCode = "1VAT", PresetName = "Mẫu hóa đơn 1 thuế suất (1VAT)", VATType = "1VAT",
            FormNo = "01GTKT0/001", SignPattern = "IB/26E", IsDefault = "1", FlagActive = "1",
            LayoutDescription = "Bố cục chuẩn Thông tư 78 cho doanh nghiệp áp dụng 1 mức thuế suất GTGT (0%, 5%, 8%, 10%).",
            PreviewHtml = "<div class='inv-tpl'><h3>HÓA ĐƠN GIÁ TRỊ GIA TĂNG (1VAT)</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Địa chỉ: {{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>"
        },
        new InvoiceTemplatePreset
        {
            PresetCode = "NVAT", PresetName = "Mẫu hóa đơn nhiều thuế suất (NVAT)", VATType = "NVAT",
            FormNo = "01GTKT0/002", SignPattern = "IB/26E", IsDefault = "0", FlagActive = "1",
            LayoutDescription = "Bố cục tách cột thuế suất GTGT theo từng dòng hàng hóa dịch vụ (0%, 5%, 8%, 10%, KCT).",
            PreviewHtml = "<div class='inv-tpl'><h3>HÓA ĐƠN GTGT NHIỀU THUẾ SUẤT (NVAT)</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Địa chỉ: {{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>"
        },
        new InvoiceTemplatePreset
        {
            PresetCode = "MAU1VAT", PresetName = "Mẫu đăng ký 1 VAT tiêu chuẩn (Mau1VAT)", VATType = "1VAT",
            FormNo = "01GTKT0/001", SignPattern = "IB/26E", IsDefault = "0", FlagActive = "1",
            LayoutDescription = "Mẫu xem trước khi doanh nghiệp đăng ký phát hành hóa đơn điện tử 1 thuế suất.",
            PreviewHtml = "<div class='inv-tpl'><h3>MẪU HÓA ĐƠN 1 VAT</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Địa chỉ: {{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>"
        },
        new InvoiceTemplatePreset
        {
            PresetCode = "MAUBASIC", PresetName = "Mẫu hóa đơn cơ bản (MauBasic)", VATType = "BASIC",
            FormNo = "02GTTT0/001", SignPattern = "BH/26E", IsDefault = "0", FlagActive = "1",
            LayoutDescription = "Hóa đơn bán hàng thông thường (02GTTT) cho hộ kinh doanh và doanh nghiệp trực tiếp.",
            PreviewHtml = "<div class='inv-tpl'><h3>HÓA ĐƠN BÁN HÀNG CƠ BẢN</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Địa chỉ: {{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>"
        },
        new InvoiceTemplatePreset
        {
            PresetCode = "MAUKHX20", PresetName = "Mẫu hóa đơn song ngữ doanh nghiệp lớn (MauKHX20)", VATType = "1VAT",
            FormNo = "01GTKT4/003", SignPattern = "GT/26E", IsDefault = "0", FlagActive = "1",
            LayoutDescription = "Bố cục song ngữ Việt - Anh chuyên biệt cho doanh nghiệp sản xuất xuất khẩu & đại lý cấp 1.",
            PreviewHtml = "<div class='inv-tpl'><h3>HÓA ĐƠN GIÁ TRỊ GIA TĂNG / V.A.T INVOICE</h3><p>Seller: {{NNTFullName}} — Tax code: {{MST}}</p><p>Address: {{NNTAddress}}</p><p>FormNo: {{FormNo}} · Serial: {{SignPattern}}</p></div>"
        },
        new InvoiceTemplatePreset
        {
            PresetCode = "MAUNVAT", PresetName = "Mẫu đăng ký nhiều thuế suất (MauNVAT)", VATType = "NVAT",
            FormNo = "01GTKT0/004", SignPattern = "NV/26E", IsDefault = "0", FlagActive = "1",
            LayoutDescription = "Mẫu đăng ký phát hành hóa đơn nhiều dòng thuế suất kèm bảng tổng hợp tiền thuế.",
            PreviewHtml = "<div class='inv-tpl'><h3>MẪU HÓA ĐƠN NHIỀU VAT</h3><p>Đơn vị bán: {{NNTFullName}} — MST: {{MST}}</p><p>Địa chỉ: {{NNTAddress}}</p><p>Mẫu số: {{FormNo}} · Ký hiệu: {{SignPattern}}</p></div>"
        }
    ];

    /// <inheritdoc />
    public async Task<List<InvoiceTemplatePreset>> GetInvoiceTemplatePresetsAsync()
    {
        var list = await db.InvoiceTemplatePresets.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        return list.Count > 0 ? list : DefaultInvoicePresets();
    }

    /// <inheritdoc />
    public async Task<BizResult<InvoiceTemplatePreviewDto>> RenderInvoiceTemplatePreviewAsync(string presetCode, string? mst)
    {
        var code = (presetCode ?? "1VAT").Trim().ToUpperInvariant();
        var presets = await GetInvoiceTemplatePresetsAsync();
        var preset = presets.FirstOrDefault(x => x.PresetCode.Equals(code, StringComparison.OrdinalIgnoreCase));
        if (preset is null)
            return BizResult<InvoiceTemplatePreviewDto>.Missing("ErridInBrand.InvoiceTemplate_NotFound", $"Không tìm thấy mẫu hóa đơn '{presetCode}'.");

        var nnt = !string.IsNullOrWhiteSpace(mst)
            ? await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync(x => x.MST == mst.Trim())
            : await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync();

        var nntMst = nnt?.MST ?? (mst ?? "0106881234");
        var nntName = nnt?.NNTFullName ?? "Công ty CP Supe Phốt phát và Hóa chất Lâm Thao";
        var nntAddr = nnt?.NNTAddress ?? "Thị trấn Lâm Thao, Phú Thọ";

        var html = preset.PreviewHtml
            .Replace("{{NNTFullName}}", WebUtility.HtmlEncode(nntName))
            .Replace("{{MST}}", WebUtility.HtmlEncode(nntMst))
            .Replace("{{NNTAddress}}", WebUtility.HtmlEncode(nntAddr))
            .Replace("{{FormNo}}", WebUtility.HtmlEncode(preset.FormNo))
            .Replace("{{SignPattern}}", WebUtility.HtmlEncode(preset.SignPattern));

        return BizResult<InvoiceTemplatePreviewDto>.Success(new InvoiceTemplatePreviewDto(
            preset.PresetCode, preset.PresetName, preset.VATType, preset.FormNo, preset.SignPattern,
            preset.LayoutDescription ?? "", nntMst, nntName, nntAddr, html));
    }

    /// <inheritdoc />
    public async Task<BizResult<InvoiceTempInvoice>> ApplyInvoiceTemplatePresetAsync(
        string presetCode, string mst, string? formNo, string? sign, string actor = "api")
    {
        var prev = await RenderInvoiceTemplatePreviewAsync(presetCode, mst);
        if (!prev.Ok) return BizResult<InvoiceTempInvoice>.Bad(prev.ErrorCode!, prev.Error!);

        var p = prev.Data!;
        var tCode = $"TPL.{p.PresetCode}.{p.MST}";
        var nowUtc = NowUtc();
        var existing = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.TInvoiceCode == tCode);
        if (existing is null)
        {
            existing = new InvoiceTempInvoice
            {
                TInvoiceCode = tCode,
                NetworkID = "NET001",
                MST = p.MST,
                InvoiceType = p.VATType == "BASIC" ? "02GTTT" : "01GTKT",
                TInvoiceName = p.PresetName,
                FormNo = string.IsNullOrWhiteSpace(formNo) ? p.FormNo : formNo.Trim(),
                Sign = string.IsNullOrWhiteSpace(sign) ? p.SignPattern : sign.Trim(),
                EffDateStart = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                EffDateEnd = DateTime.UtcNow.AddYears(2).ToString("yyyy-MM-dd"),
                NNTName = p.NNTFullName,
                NNTAddress = p.NNTAddress,
                TInvoiceBody = p.RenderedHtml,
                StartInvoiceNo = "0000001",
                EndInvoiceNo = "0001000",
                TInvoiceStatus = "ISSUED",
                FlagActive = "1",
                CreateBy = actor,
                CreateDTimeUTC = nowUtc,
                Issuedby = actor,
                IssuedDTimeUTC = nowUtc,
                LogLUBy = actor,
                LogLUDTimeUTC = nowUtc
            };
            db.InvoiceTempInvoices.Add(existing);
        }
        else
        {
            existing.FormNo = string.IsNullOrWhiteSpace(formNo) ? p.FormNo : formNo.Trim();
            existing.Sign = string.IsNullOrWhiteSpace(sign) ? p.SignPattern : sign.Trim();
            existing.TInvoiceBody = p.RenderedHtml;
            existing.LogLUBy = actor;
            existing.LogLUDTimeUTC = nowUtc;
        }

        await db.SaveChangesAsync();
        return BizResult<InvoiceTempInvoice>.Success(existing);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 7. Email Templates & Dispatch Log (SendMail, SendMailActive, SendMailIsDelete, SendMailRegister)
    // ═════════════════════════════════════════════════════════════════════════

    /// <inheritdoc />
    public List<EmailTemplateDefinition> GetEmailTemplateDefinitions() =>
    [
        new("SEND_MAIL_INVOICE", "Hướng dẫn nhận Hóa đơn điện tử / Xác thực", "Register/SendMail.cshtml", "Email thông báo phát hành và link tra cứu hóa đơn cho khách hàng."),
        new("SEND_MAIL_ACTIVE", "Kích hoạt tài khoản dịch vụ InBrand", "Register/SendMailActive.cshtml", "Email chứa liên kết kích hoạt tài khoản doanh nghiệp mới."),
        new("SEND_MAIL_DELETE", "Thông báo xóa bỏ Hóa đơn điện tử", "Register/SendMailIsDelete.cshtml", "Email thông báo hủy/xóa hóa đơn điện tử kèm mã tra cứu."),
        new("SEND_MAIL_REGISTER", "Xác nhận đăng ký tài khoản & đơn đặt hàng", "Register/SendMailRegister.cshtml", "Email xác nhận thông tin đăng nhập, MST và đơn hàng đăng ký mới.")
    ];

    /// <inheritdoc />
    public async Task<BizResult<EmailRenderedPreview>> PreviewEmailTemplateAsync(string templateCode, EmailPreviewRequest req)
    {
        var code = (templateCode ?? "SEND_MAIL_INVOICE").Trim().ToUpperInvariant();
        var nnt = !string.IsNullOrWhiteSpace(req.MST)
            ? await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync(x => x.MST == req.MST.Trim())
            : await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync();

        var orgName = WebUtility.HtmlEncode(req.RecipientName ?? nnt?.NNTFullName ?? "Quý Doanh nghiệp");
        var mst = WebUtility.HtmlEncode(req.MST ?? nnt?.MST ?? "0106881234");
        var refNo = WebUtility.HtmlEncode(req.RefNo ?? "0000128");
        var formNo = WebUtility.HtmlEncode(req.FormNo ?? "01GTKT0/001");
        var sign = WebUtility.HtmlEncode(req.Sign ?? "IB/26E");
        var lookup = WebUtility.HtmlEncode(req.LookupCode ?? "IB202604019988");
        var email = WebUtility.HtmlEncode(req.RecipientEmail ?? nnt?.ContactEmail ?? "ketoan@doanhnghiep.vn");

        var (subject, body) = code switch
        {
            "SEND_MAIL_ACTIVE" => (
                $"Kích hoạt tài khoản InBrandCloud — MST {mst}",
                $"<div style='font-family:sans-serif'><h3>Chào mừng {orgName} đến với VinaCore QR Shield</h3><p>Mã số thuế: <b>{mst}</b></p><p>Nhấn liên kết sau để kích hoạt tài khoản ({email}): <a href='/Register/Active?mst={mst}'>Kích hoạt ngay</a></p></div>"
            ),
            "SEND_MAIL_DELETE" => (
                $"Thông báo xóa bỏ Hóa đơn điện tử số {refNo}",
                $"<div style='font-family:sans-serif'><h3>THÔNG BÁO XÓA HÓA ĐƠN ĐIỆN TỬ</h3><p>Kính gửi: <b>{orgName}</b></p><p>Mẫu số: <b>{formNo}</b> · Ký hiệu: <b>{sign}</b> · Số HĐ: <b>{refNo}</b> · Mã tra cứu: <b>{lookup}</b> đã được xóa bỏ theo quy định.</p></div>"
            ),
            "SEND_MAIL_REGISTER" => (
                $"Xác nhận đăng ký tài khoản & gói dịch vụ InBrand — MST {mst}",
                $"<div style='font-family:sans-serif'><h3>XÁC NHẬN ĐĂNG KÝ DỊCH VỤ INBRAND</h3><p>Kính gửi: <b>{orgName}</b></p><p>MST: <b>{mst}</b> · Tài khoản quản trị: <b>{email}</b> · Đơn hàng: <b>{refNo}</b></p></div>"
            ),
            _ => (
                $"Hướng dẫn nhận Hóa đơn điện tử số {refNo} ({sign})",
                $"<div style='font-family:sans-serif'><h3>HƯỚNG DẪN NHẬN HÓA ĐƠN ĐIỆN TỬ</h3><p>Kính gửi: <b>{orgName}</b></p><p>Mẫu số: <b>{formNo}</b> · Ký hiệu: <b>{sign}</b> · Số HĐ: <b>{refNo}</b> · Mã tra cứu: <b>{lookup}</b></p></div>"
            )
        };

        return BizResult<EmailRenderedPreview>.Success(new EmailRenderedPreview(code, subject, body));
    }

    /// <inheritdoc />
    public async Task<BizResult<SysEmailLog>> SendEmailNotificationAsync(SendEmailRequest req, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(req.RecipientEmail) || !req.RecipientEmail.Contains('@'))
            return BizResult<SysEmailLog>.Bad("ErridInBrand.Email_InvalidRecipient", "Email người nhận không hợp lệ.");

        var prev = await PreviewEmailTemplateAsync(req.TemplateCode, req);
        if (!prev.Ok) return BizResult<SysEmailLog>.Bad(prev.ErrorCode!, prev.Error!);

        var log = new SysEmailLog
        {
            TemplateCode = prev.Data!.TemplateCode,
            MST = req.MST?.Trim(),
            RecipientEmail = req.RecipientEmail.Trim(),
            RecipientName = req.RecipientName?.Trim() ?? "Khách hàng",
            Subject = prev.Data.Subject,
            BodyHtml = prev.Data.BodyHtml,
            RefNo = req.RefNo?.Trim() ?? $"REF-{DateTime.UtcNow:yyMMddHHmm}",
            Status = "SENT",
            SentBy = actor,
            SentDTimeUTC = NowUtc()
        };
        db.SysEmailLogs.Add(log);
        await db.SaveChangesAsync();
        return BizResult<SysEmailLog>.Success(log);
    }

    /// <inheritdoc />
    public async Task<List<SysEmailLog>> GetEmailLogsAsync(string? templateCode, string? mst, string? q)
    {
        var query = db.SysEmailLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(templateCode))
        {
            var tc = templateCode.Trim().ToUpperInvariant();
            query = query.Where(x => x.TemplateCode == tc);
        }
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            query = query.Where(x => x.MST == m);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{EscapeLike(q.Trim())}%";
            query = query.Where(x => EF.Functions.Like(x.RecipientEmail, pat, "\\")
                                  || EF.Functions.Like(x.Subject, pat, "\\")
                                  || (x.RefNo != null && EF.Functions.Like(x.RefNo, pat, "\\")));
        }
        return await query.OrderByDescending(x => x.Id).Take(100).AsNoTracking().ToListAsync();
    }
}
