using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// WAVE 10 MVC CONTROLLERS (12 MÀN PORT 1:1 TỪ 2019.6.InBrandCloud/Dev/V21)
// ═════════════════════════════════════════════════════════════════════════════

// ── 1/12: Import/MappingInfoData.cshtml ──
public partial class ImportController
{
    [HttpGet("/Import/MappingInfoData")]
    public async Task<IActionResult> MappingInfoData(string? ifSuiNo, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.DvpInvStampUsers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifSuiNo))
        {
            var code = ifSuiNo.Trim();
            query = query.Where(x => x.IF_SUINo == code);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.IF_SUINo, pat)
                                  || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;

        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();
        var selectedNo = !string.IsNullOrWhiteSpace(ifSuiNo) ? ifSuiNo.Trim() : items.FirstOrDefault()?.IF_SUINo ?? "";
        var dtls = string.IsNullOrWhiteSpace(selectedNo)
            ? []
            : await db.DvpInvStampUserDtls.AsNoTracking().Where(d => d.IF_SUINo == selectedNo).OrderBy(d => d.Id).ToListAsync();

        ViewBag.Today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        ViewBag.IfSuiNo = ifSuiNo ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.SelectedNo = selectedNo;
        ViewBag.Details = dtls;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("MappingInfoData", items);
    }

    [HttpPost("/Import/MappingInfoData"), ValidateAntiForgeryToken]
    public async Task<IActionResult> MappingInfoDataPost(
        string? ifSuiNo, string? importDTime, string? remark, string? idNoUserRemarks, bool allowOverwrite, IFormFile? file)
    {
        var lines = new List<string>();
        if (file is { Length: > 0 })
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext is not (".csv" or ".txt"))
            {
                TempData["Error"] = "File import hỗ trợ .csv / .txt (cột IDNo_UserRemark).";
                return RedirectToAction(nameof(MappingInfoData));
            }
            using var reader = new StreamReader(file.OpenReadStream(), Encoding.UTF8);
            var isFirst = true;
            while (!reader.EndOfStream)
            {
                var raw = (await reader.ReadLineAsync() ?? "").Trim();
                if (string.IsNullOrWhiteSpace(raw)) continue;
                if (isFirst && raw.Contains("IDNo_UserRemark", StringComparison.OrdinalIgnoreCase))
                {
                    isFirst = false;
                    continue;
                }
                isFirst = false;
                lines.Add(raw);
            }
        }
        else if (!string.IsNullOrWhiteSpace(idNoUserRemarks))
        {
            foreach (var raw in idNoUserRemarks.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                if (!string.IsNullOrWhiteSpace(raw)) lines.Add(raw);
        }

        var res = await biz.SaveStampUserMappingAsync(new StampUserMappingSaveRequest
        {
            IF_SUINo = ifSuiNo ?? "",
            ImportDTime = importDTime,
            Remark = remark,
            AllowOverwrite = allowOverwrite,
            IDNoUserRemarks = lines
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã import mapping thành công {res.Data!.Details.Count} dòng tem vào đợt '{res.Data.Master.IF_SUINo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(MappingInfoData), new { ifSuiNo = res.Ok ? res.Data!.Master.IF_SUINo : ifSuiNo });
    }

    [HttpGet("/Import/ExportTemplateMappingInfoData")]
    public IActionResult ExportTemplateMappingInfoData()
    {
        var csv = "IDNo_UserRemark\r\nUZ8936012340011-0001\r\nUZ8936012340011-0002\r\n";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv; charset=utf-8", "Template_MappingInfoData.csv");
    }

    [HttpPost("/Import/DeleteMappingInfoData/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMappingInfoData(int id)
    {
        var res = await biz.DeleteStampUserMappingAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa đợt mapping tem." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(MappingInfoData));
    }
}

// ── 2/12, 3/12, 4/12: InvF_InventoryOutController Wave 10 actions ──
public partial class InvF_InventoryOutController
{
    // ── 2/12: InvF_InventoryOut/lstHangHoaXacThuc.cshtml ──
    [HttpGet("/InvF_InventoryOut/lstHangHoaXacThuc")]
    public async Task<IActionResult> lstHangHoaXacThuc(string? ifInvOutNo, string? productCode, string? qrType, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.InvFInventoryOutQRs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(ifInvOutNo))
        {
            var no = ifInvOutNo.Trim();
            query = query.Where(x => x.IF_InvOutNo == no);
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pc = productCode.Trim();
            query = query.Where(x => x.ProductCode == pc || x.mp_ProductCodeUser == pc);
        }
        if (!string.IsNullOrWhiteSpace(qrType))
        {
            var qt = qrType.Trim().ToUpperInvariant();
            query = query.Where(x => x.QRType == qt);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.QRCode, pat)
                                  || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat))
                                  || (x.BoxNo != null && EF.Functions.Like(x.BoxNo, pat))
                                  || (x.CanNo != null && EF.Functions.Like(x.CanNo, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderByDescending(x => x.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        var invOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        var selectedOut = !string.IsNullOrWhiteSpace(ifInvOutNo)
            ? invOuts.FirstOrDefault(o => o.IF_InvOutNo == ifInvOutNo.Trim())
            : invOuts.FirstOrDefault();

        ViewBag.IfInvOutNo = ifInvOutNo ?? selectedOut?.IF_InvOutNo ?? "";
        ViewBag.InvStatus = selectedOut?.IF_InvOutStatus ?? "PENDING";
        ViewBag.ProductCode = productCode ?? "";
        ViewBag.QrType = qrType ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.InventoryOuts = invOuts;
        ViewBag.Products = products;
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("lstHangHoaXacThuc", items);
    }

    [HttpPost("/InvF_InventoryOut/SaveHangHoaXacThuc"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveHangHoaXacThuc(
        string ifInvOutNo, string productCode, string qrCode, string? qrType, string? boxNo, string? canNo, string? ifInvInNo)
    {
        var res = await biz.SaveInventoryOutQRsAsync(new InvOutQrBatchSaveRequest
        {
            IF_InvOutNo = ifInvOutNo,
            Scoped = true,
            Items = [new InvOutQrItemReq
            {
                ProductCode = productCode,
                QRCode = qrCode,
                QRType = qrType ?? "TEM",
                BoxNo = boxNo,
                CanNo = canNo,
                IF_InvInNo = ifInvInNo
            }]
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu mã xác thực '{qrCode}' ({qrType}) vào phiếu '{ifInvOutNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(lstHangHoaXacThuc), new { ifInvOutNo });
    }

    [HttpPost("/InvF_InventoryOut/DeleteHangHoaXacThuc/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHangHoaXacThuc(int id, string? ifInvOutNo)
    {
        var res = await biz.DeleteInventoryOutQRWave10Async(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa dòng xác thực." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(lstHangHoaXacThuc), new { ifInvOutNo });
    }

    // ── 3/12: InvF_InventoryOut/showOptionProductInOrder.cshtml ──
    [HttpGet("/InvF_InventoryOut/showOptionProductInOrder")]
    public async Task<IActionResult> showOptionProductInOrder(string? orderNoSys, string? customerCodeSys, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.RptOrderSummaryTotalProductForInvs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(orderNoSys))
        {
            var ord = orderNoSys.Trim();
            query = query.Where(x => x.OrderNoSys == ord || x.OrderNo == ord);
        }
        if (!string.IsNullOrWhiteSpace(customerCodeSys))
        {
            var c = customerCodeSys.Trim();
            query = query.Where(x => x.CustomerCodeSys == c);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProductCode, pat)
                                  || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, pat))
                                  || (x.ProductName != null && EF.Functions.Like(x.ProductName, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.OrderNoSys).ThenBy(x => x.ProductCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.OrderNoSys = orderNoSys ?? "";
        ViewBag.CustomerCodeSys = customerCodeSys ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Orders = await db.OrdOrderTemps.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(c => c.CustomerCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("showOptionProductInOrder", items);
    }

    [HttpPost("/InvF_InventoryOut/SaveOptionProductInOrder"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveOptionProductInOrder(
        string orderNoSys, string productCode, string? customerCodeSys, decimal qtyAppr, decimal qtyInvOutAvail, decimal qtyTotalOK, decimal upSell)
    {
        var ord = await db.OrdOrderTemps.AsNoTracking().FirstOrDefaultAsync(x => x.OrderSRNoSys == orderNoSys.Trim());
        var res = await biz.UpsertOrderSummaryProductAsync(new RptOrderSummaryTotalProductForInv
        {
            OrderNoSys = orderNoSys,
            OrderNo = ord?.OrderNo ?? orderNoSys,
            OrderType = ord?.OrderType ?? "ORDERTEMP",
            CustomerCodeSys = string.IsNullOrWhiteSpace(customerCodeSys) ? ord?.CustomerCodeSys : customerCodeSys,
            ProductCode = productCode,
            QtyAppr = qtyAppr,
            QtyInvOutAvail = qtyInvOutAvail,
            QtyTotalOK = qtyTotalOK,
            UPSell = upSell
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu sản phẩm '{productCode}' trong đơn hàng '{orderNoSys}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(showOptionProductInOrder), new { orderNoSys });
    }

    // ── 4/12: InvF_InventoryOut/ShowPopupProFile.cshtml ──
    [HttpGet("/InvF_InventoryOut/ShowPopupProFile")]
    public async Task<IActionResult> ShowPopupProFile(string? ifInvOutNo)
    {
        var invOuts = await db.InventoryOuts.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        var master = !string.IsNullOrWhiteSpace(ifInvOutNo)
            ? invOuts.FirstOrDefault(x => x.IF_InvOutNo == ifInvOutNo.Trim())
            : invOuts.FirstOrDefault();
        var outNo = master?.IF_InvOutNo ?? ifInvOutNo ?? "";
        var files = string.IsNullOrWhiteSpace(outNo)
            ? []
            : await db.InvFInventoryOutAttachFiles.AsNoTracking().Where(f => f.IF_InvOutNo == outNo).OrderBy(f => f.Idx).ToListAsync();

        ViewBag.IfInvOutNo = outNo;
        ViewBag.Master = master;
        ViewBag.InventoryOuts = invOuts;
        return View("ShowPopupProFile", files);
    }

    [HttpPost("/InvF_InventoryOut/UpdProfile"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdProfile(
        string ifInvOutNo, string? profileStatus, string? remark, string? attachFileName, string? attachFilePath, string? attachFileDesc, bool replaceFiles = false)
    {
        var files = new List<InvOutAttachFileReq>();
        if (!string.IsNullOrWhiteSpace(attachFileName))
        {
            files.Add(new InvOutAttachFileReq
            {
                AttachFileName = attachFileName.Trim(),
                AttachFilePath = attachFilePath,
                AttachFileDesc = attachFileDesc,
                FlagIsFilePath = "1",
                FlagActive = "1"
            });
        }
        var res = await biz.SaveOutProfileAsync(new InvOutProfileSaveRequest
        {
            IF_InvOutNo = ifInvOutNo,
            ProfileStatus = profileStatus ?? "",
            Remark = remark,
            ReplaceFiles = replaceFiles,
            Files = files
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã cập nhật hồ sơ phiếu xuất '{ifInvOutNo}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupProFile), new { ifInvOutNo });
    }

    [HttpPost("/InvF_InventoryOut/DeleteAttachFile/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAttachFile(int id, string? ifInvOutNo)
    {
        var res = await biz.DeleteOutAttachFileAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa tệp đính kèm." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupProFile), new { ifInvOutNo });
    }
}

// ── 5/12: InvF_InvOut/LoadMst_MarketArea.cshtml ──
public partial class InvF_InvOutController
{
    [HttpGet("/InvF_InvOut/LoadMst_MarketArea")]
    public async Task<IActionResult> LoadMst_MarketArea(string? q, string? flagActive, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.MstMarketAreas.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); query = query.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.MarketAreaCode, pat)
                                  || EF.Functions.Like(x.MarketAreaName, pat)
                                  || (x.MarketAreaDesc != null && EF.Functions.Like(x.MarketAreaDesc, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.MarketAreaCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Q = q ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_MarketArea", items);
    }

    [HttpPost("/InvF_InvOut/SaveMarketArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMarketArea(
        string marketAreaCode, string marketAreaName, string? marketAreaType, string? marketAreaDesc, string? flagActive)
    {
        var existing = await db.MstMarketAreas.AsNoTracking().FirstOrDefaultAsync(x => x.MarketAreaCode == marketAreaCode.Trim());
        if (existing != null)
        {
            var up = await biz.UpdateMarketAreaAsync(existing.Id, new MarketAreaPatch
            {
                MarketAreaName = marketAreaName,
                MarketAreaType = marketAreaType,
                MarketAreaDesc = marketAreaDesc,
                FlagActive = flagActive ?? "0"
            }, "web");
            TempData[up.Ok ? "Success" : "Error"] = up.Ok ? $"Đã cập nhật vùng thị trường '{marketAreaCode}'." : $"{up.Error} ({up.ErrorCode})";
        }
        else
        {
            var cr = await biz.CreateMarketAreaAsync(new MstMarketArea
            {
                MarketAreaCode = marketAreaCode,
                MarketAreaName = marketAreaName,
                MarketAreaType = marketAreaType,
                MarketAreaDesc = marketAreaDesc,
                FlagActive = flagActive ?? "0"
            }, "web");
            TempData[cr.Ok ? "Success" : "Error"] = cr.Ok ? $"Đã tạo vùng thị trường '{marketAreaCode}'." : $"{cr.Error} ({cr.ErrorCode})";
        }
        return RedirectToAction(nameof(LoadMst_MarketArea));
    }

    [HttpPost("/InvF_InvOut/DeleteMarketArea/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMarketArea(int id)
    {
        var res = await biz.DeleteMarketAreaAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa vùng thị trường." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_MarketArea));
    }
}

// ── 6/12: LoadData/LoadMst_Ward.cshtml ──
public partial class LoadDataController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/LoadData")]
    [HttpGet("/LoadData/LoadMst_Ward")]
    public async Task<IActionResult> LoadMst_Ward(string? provinceCode, string? districtCode, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.MstWards.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(provinceCode)) { var pc = provinceCode.Trim(); query = query.Where(x => x.ProvinceCode == pc); }
        if (!string.IsNullOrWhiteSpace(districtCode)) { var dc = districtCode.Trim(); query = query.Where(x => x.DistrictCode == dc); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.WardCode, pat) || EF.Functions.Like(x.WardName, pat));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.ProvinceCode).ThenBy(x => x.DistrictCode).ThenBy(x => x.WardCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.ProvinceCode = provinceCode ?? "";
        ViewBag.DistrictCode = districtCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Provinces = await db.MstProvinces.AsNoTracking().OrderBy(p => p.ProvinceCode).ToListAsync();
        ViewBag.Districts = await db.MstDistricts.AsNoTracking().OrderBy(d => d.ProvinceCode).ThenBy(d => d.DistrictCode).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_Ward", items);
    }

    [HttpPost("/LoadData/SaveWard"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveWard(string wardCode, string provinceCode, string districtCode, string wardName, string? flagActive)
    {
        var res = await biz.CreateWardAsync(new MstWard
        {
            WardCode = wardCode,
            ProvinceCode = provinceCode,
            DistrictCode = districtCode,
            WardName = wardName,
            FlagActive = flagActive ?? "0"
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã thêm phường/xã '{wardName}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Ward), new { provinceCode, districtCode });
    }

    [HttpPost("/LoadData/DeleteWard/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWard(int id, string? provinceCode, string? districtCode)
    {
        var res = await biz.DeleteWardAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa phường/xã." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Ward), new { provinceCode, districtCode });
    }
}

// ── 7/12: LoadDataCustomer/LoadMst_Province.cshtml ──
public partial class LoadDataCustomerController
{
    [HttpGet("/LoadDataCustomer/LoadMst_Province")]
    public async Task<IActionResult> LoadMst_Province(string? q, string? flagActive, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var query = db.MstProvinces.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(flagActive)) { var fa = flagActive.Trim(); query = query.Where(x => x.FlagActive == fa); }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.ProvinceCode, pat) || EF.Functions.Like(x.ProvinceName, pat));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(x => x.ProvinceCode).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.Q = q ?? "";
        ViewBag.FlagActive = flagActive ?? "";
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadMst_Province", items);
    }

    [HttpPost("/LoadDataCustomer/SaveProvince"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProvince(string provinceCode, string provinceName, string? flagActive)
    {
        var res = await biz.CreateProvinceAsync(new MstProvince
        {
            ProvinceCode = provinceCode,
            ProvinceName = provinceName,
            FlagActive = flagActive ?? "0"
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã thêm tỉnh/thành '{provinceName}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Province));
    }

    [HttpPost("/LoadDataCustomer/DeleteProvince/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProvince(int id)
    {
        var res = await biz.DeleteProvinceAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa tỉnh/thành." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadMst_Province));
    }
}

// ── 8/12: Mst_CTE/ShowPopupMappingCTE_KDE.cshtml ──
public partial class Mst_CTEController
{
    [HttpGet("/Mst_CTE/ShowPopupMappingCTE_KDE")]
    public async Task<IActionResult> ShowPopupMappingCTE_KDE(string? cteCode, string? q)
    {
        var ctes = await db.MstCTEs.AsNoTracking().OrderBy(c => c.CTECode).ToListAsync();
        var selCte = !string.IsNullOrWhiteSpace(cteCode) ? cteCode.Trim() : ctes.FirstOrDefault()?.CTECode ?? "";

        var kdesQ = db.MstKDEs.AsNoTracking().Where(k => k.FlagActive == "1");
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            kdesQ = kdesQ.Where(k => EF.Functions.Like(k.KDECode, pat) || (k.KDEDesc != null && EF.Functions.Like(k.KDEDesc, pat)));
        }
        var kdes = await kdesQ.OrderBy(k => k.KDECode).ToListAsync();
        var mapped = string.IsNullOrWhiteSpace(selCte)
            ? []
            : await db.CteKdes.AsNoTracking().Where(m => m.CTECode == selCte).ToListAsync();

        ViewBag.CTECode = selCte;
        ViewBag.Q = q ?? "";
        ViewBag.CTEs = ctes;
        ViewBag.Mapped = mapped;
        return View("ShowPopupMappingCTE_KDE", kdes);
    }

    [HttpPost("/Mst_CTE/CTE_KDE_Save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CTE_KDE_Save(
        string cteCode, string[]? selectedKdes, string[]? flagOsOrgViewKdes, string[]? flagKeyKdes, string[]? visibleKdes)
    {
        var selSet = (selectedKdes ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var osSet = (flagOsOrgViewKdes ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var keySet = (flagKeyKdes ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var items = selSet.Select(k => new CteKdeMappingItemReq
        {
            KDECode = k,
            FlagOSOrgView = osSet.Contains(k) ? "1" : "0",
            FlagKey = keySet.Contains(k) ? "1" : "0"
        }).ToList();

        var res = await biz.SaveCteKdeMappingAsync(new CteKdeMappingSaveRequest
        {
            CTECode = cteCode,
            Scoped = visibleKdes is { Length: > 0 },
            ScopeKDECodes = visibleKdes?.ToList(),
            Items = items
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu mapping {res.Data!.Count} KDE cho sự kiện '{cteCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ShowPopupMappingCTE_KDE), new { cteCode });
    }
}

// ── 9/12 & 10/12: Mst_Customer/MainInformation.cshtml & Modals.cshtml ──
public partial class Mst_CustomerController(AppDbContext db, IInBrandBizService biz) : Controller
{
    [HttpGet("/Mst_Customer/MainInformation")]
    public async Task<IActionResult> MainInformation(string? customerCodeSys, string? mode)
    {
        var customers = await db.Customers.AsNoTracking().OrderByDescending(c => c.Id).ToListAsync();
        MstCustomer model;
        if (string.Equals(mode, "create", StringComparison.OrdinalIgnoreCase))
        {
            model = new MstCustomer { CustomerType = "CANHAN", CustomerGender = "MALE", FlagEndUser = "1", FlagActive = "1" };
        }
        else if (!string.IsNullOrWhiteSpace(customerCodeSys))
        {
            model = customers.FirstOrDefault(c => c.CustomerCodeSys == customerCodeSys.Trim() || c.CustomerCode == customerCodeSys.Trim())
                ?? customers.FirstOrDefault() ?? new MstCustomer();
        }
        else
        {
            model = customers.FirstOrDefault() ?? new MstCustomer();
        }

        ViewBag.Mode = string.Equals(mode, "create", StringComparison.OrdinalIgnoreCase) ? "create" : "update";
        ViewBag.Customers = customers;
        ViewBag.CustomerTypes = await db.MstCustomerTypes.AsNoTracking().OrderBy(t => t.CustomerType).ToListAsync();
        ViewBag.CustomerGroups = await db.MstCustomerGroups.AsNoTracking().OrderBy(g => g.CustomerGrpCode).ToListAsync();
        ViewBag.CustomerSources = await db.MstCustomerSources.AsNoTracking().OrderBy(s => s.CustomerSourceCode).ToListAsync();
        ViewBag.Provinces = await db.MstProvinces.AsNoTracking().OrderBy(p => p.ProvinceCode).ToListAsync();
        ViewBag.Districts = await db.MstDistricts.AsNoTracking().OrderBy(d => d.DistrictCode).ToListAsync();
        ViewBag.Wards = await db.MstWards.AsNoTracking().OrderBy(w => w.WardCode).ToListAsync();
        ViewBag.Areas = await db.MstAreas.AsNoTracking().OrderBy(a => a.AreaCode).ToListAsync();
        return View("MainInformation", model);
    }

    [HttpPost("/Mst_Customer/SaveMainInformation"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMainInformation(CustomerMainInfoRequest req)
    {
        var res = await biz.SaveCustomerMainInfoAsync(req, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu thông tin chính khách hàng '{res.Data!.CustomerCode}' — {res.Data.CustomerName}."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(MainInformation), new { customerCodeSys = res.Ok ? res.Data!.CustomerCodeSys : req.CustomerCodeSys });
    }

    [HttpGet("/Mst_Customer/Modals")]
    public async Task<IActionResult> Modals(string? checkCode, string? checkName, string? checkPhone)
    {
        var dynRow = await db.CustomerDynamicFields.AsNoTracking().FirstOrDefaultAsync();
        List<CustomerDynamicFieldParamDto> fields = [];
        if (dynRow != null && !string.IsNullOrWhiteSpace(dynRow.Detail))
        {
            try { fields = JsonSerializer.Deserialize<List<CustomerDynamicFieldParamDto>>(dynRow.Detail) ?? []; }
            catch { fields = []; }
        }
        var dupes = await biz.CheckCustomerDuplicateAsync(checkCode, checkName, checkPhone);

        ViewBag.CheckCode = checkCode ?? "";
        ViewBag.CheckName = checkName ?? "";
        ViewBag.CheckPhone = checkPhone ?? "";
        ViewBag.Duplicates = dupes;
        ViewBag.CustomerGroups = await db.MstCustomerGroups.AsNoTracking().OrderBy(g => g.CustomerGrpCode).ToListAsync();
        ViewBag.CustomerSources = await db.MstCustomerSources.AsNoTracking().OrderBy(s => s.CustomerSourceCode).ToListAsync();
        ViewBag.Areas = await db.MstAreas.AsNoTracking().OrderBy(a => a.AreaCode).ToListAsync();
        return View("Modals", fields);
    }

    [HttpPost("/Mst_Customer/SaveDynamicField"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveDynamicField(string action, string code, string? title, int dataType = 1, int controlType = 1, string? defaultValue = null)
    {
        var res = await biz.SaveCustomerDynamicFieldAsync(new CustomerDynamicFieldSaveRequest
        {
            Action = action,
            Code = code,
            Title = title ?? "",
            DataType = dataType,
            ControlType = controlType,
            DefaultValue = defaultValue
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã cập nhật trường động '{code}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Modals));
    }

    [HttpPost("/Mst_Customer/QuickAddGroup"), ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickAddGroup(string customerGrpCode, string customerGrpName, string? customerGrpDesc)
    {
        var res = await biz.CreateCustomerGroupAsync(new MstCustomerGroup
        {
            CustomerGrpCode = customerGrpCode,
            CustomerGrpName = customerGrpName,
            CustomerGrpDesc = customerGrpDesc,
            FlagActive = "1"
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo nhóm KH '{customerGrpName}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Modals));
    }

    [HttpPost("/Mst_Customer/QuickAddSource"), ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickAddSource(string customerSourceCode, string customerSourceName, string? customerSourceDesc)
    {
        var res = await biz.CreateCustomerSourceAsync(new MstCustomerSource
        {
            CustomerSourceCode = customerSourceCode,
            CustomerSourceName = customerSourceName,
            CustomerSourceDesc = customerSourceDesc,
            FlagActive = "1"
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo nguồn KH '{customerSourceName}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Modals));
    }

    [HttpPost("/Mst_Customer/QuickAddArea"), ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickAddArea(string areaCode, string areaName, string? areaCodeParent)
    {
        var res = await biz.CreateAreaAsync(new MstArea
        {
            AreaCode = areaCode,
            AreaName = areaName,
            AreaCodeParent = areaCodeParent,
            FlagActive = "1"
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? $"Đã tạo khu vực '{areaName}'." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(Modals));
    }
}

// ── 11/12: Mst_LoyaltyProgram/LoadTable_Mst_LoyaltyProgramDtl.cshtml ──
public partial class Mst_LoyaltyProgramController
{
    [HttpGet("/Mst_LoyaltyProgram/LoadTable_Mst_LoyaltyProgramDtl")]
    public async Task<IActionResult> LoadTable_Mst_LoyaltyProgramDtl(string? programNoSys, string? q, int page = 0, int recordcount = 20)
    {
        if (page < 0) page = 0;
        if (recordcount <= 0) recordcount = 20;

        var progs = await db.MstLoyaltyPrograms.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
        var selProg = !string.IsNullOrWhiteSpace(programNoSys) ? programNoSys.Trim() : progs.FirstOrDefault()?.ProgramNoSys ?? "";

        var query = db.MstLoyaltyProgramDtls.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(selProg)) query = query.Where(d => d.ProgramNoSys == selProg);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(d => EF.Functions.Like(d.ProductCode, pat)
                                  || (d.ProductName != null && EF.Functions.Like(d.ProductName, pat))
                                  || (d.ProductCodeUser != null && EF.Functions.Like(d.ProductCodeUser, pat)));
        }

        var itemCount = await query.CountAsync();
        var pageCount = itemCount == 0 ? 0 : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);
        if (pageCount > 0 && page >= pageCount) page = pageCount - 1;
        var items = await query.OrderBy(d => d.Id).Skip(page * recordcount).Take(recordcount).ToListAsync();

        ViewBag.ProgramNoSys = selProg;
        ViewBag.Q = q ?? "";
        ViewBag.Programs = progs;
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.PageCur = page;
        ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount;
        ViewBag.PageCount = pageCount;
        return View("LoadTable_Mst_LoyaltyProgramDtl", items);
    }

    [HttpPost("/Mst_LoyaltyProgram/SaveLoyaltyProgramDtl"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveLoyaltyProgramDtl(string programNoSys, string productCode, decimal valPoint, decimal? valETemCoin, string? remark)
    {
        var res = await biz.UpsertLoyaltyProgramDtlAsync(new MstLoyaltyProgramDtl
        {
            ProgramNoSys = programNoSys,
            ProductCode = productCode,
            ValPoint = valPoint,
            ValeTEMCoin = valETemCoin,
            Remark = remark
        }, "web");
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu điểm tích lũy ({valPoint}) cho sản phẩm '{productCode}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTable_Mst_LoyaltyProgramDtl), new { programNoSys });
    }

    [HttpPost("/Mst_LoyaltyProgram/DeleteLoyaltyProgramDtl/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLoyaltyProgramDtl(int id, string? programNoSys)
    {
        var res = await biz.DeleteLoyaltyProgramDtlAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok ? "Đã xóa dòng sản phẩm tích điểm." : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(LoadTable_Mst_LoyaltyProgramDtl), new { programNoSys });
    }
}

// ── 12/12: Mst_Product/ProductIngredient.cshtml ──
public partial class Mst_ProductController
{
    [HttpGet("/Mst_Product/ProductIngredient")]
    public async Task<IActionResult> ProductIngredient(string? productCodeParent, string? q)
    {
        var products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        var selParent = !string.IsNullOrWhiteSpace(productCodeParent)
            ? productCodeParent.Trim()
            : products.FirstOrDefault(p => p.ProductCode == "PRD.SP001")?.ProductCode ?? products.FirstOrDefault()?.ProductCode ?? "";

        var query = db.PrdBoms.AsNoTracking().Where(b => b.ProductCodeParent == selParent);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(b => EF.Functions.Like(b.ProductCode, pat)
                                  || (b.mp_ProductCodeUser != null && EF.Functions.Like(b.mp_ProductCodeUser, pat))
                                  || (b.mp_ProductName != null && EF.Functions.Like(b.mp_ProductName, pat)));
        }
        var items = await query.OrderBy(b => b.Id).ToListAsync();
        decimal totalBuy = items.Sum(x => x.mp_UPBuy * x.Qty);
        decimal totalSell = items.Sum(x => x.mp_UPSell * x.Qty);

        ViewBag.ProductCodeParent = selParent;
        ViewBag.Q = q ?? "";
        ViewBag.Products = products;
        ViewBag.TotalUPBuyAmount = totalBuy;
        ViewBag.TotalUPSellAmount = totalSell;
        return View("ProductIngredient", items);
    }

    [HttpPost("/Mst_Product/SaveProductIngredient"), ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProductIngredient(string productCodeParent, string productCode, decimal qty)
    {
        var res = await biz.SaveProductIngredientsAsync(new ProductIngredientsSaveRequest
        {
            ProductCodeParent = productCodeParent,
            Scoped = true,
            Items = [new ProductIngredientLineReq { ProductCode = productCode, Qty = qty, FlagActive = "1" }]
        }, "web");

        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Đã lưu thành phần '{productCode}' (SL: {qty}) cho '{productCodeParent}'."
            : $"{res.Error} ({res.ErrorCode})";
        return RedirectToAction(nameof(ProductIngredient), new { productCodeParent });
    }
}
