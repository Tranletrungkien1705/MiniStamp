using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 3 — MVC Controllers cho 12 màn hình 1:1
// ═════════════════════════════════════════════════════════════════════════════

// ── 1. Views/Mst_LoyaltyProgram/ShowPopupSearchProduct.cshtml ────────────────
public partial class Mst_LoyaltyProgramController
{
    [HttpGet]
    public async Task<IActionResult> ShowPopupSearchProduct(
        [FromServices] ITurboBWave3Service w3,
        string? productgroupcodePU, string? productcodePU, int? programId)
    {
        var products = await w3.SearchLoyaltyProductsAsync(productgroupcodePU, productcodePU);
        ViewBag.ListMstProductGroup = await db.MstProductGroups.AsNoTracking()
            .Where(g => g.FlagActive == "1").OrderBy(g => g.ProductGrpCode).ToListAsync();
        ViewBag.Programs = await db.MstLoyaltyPrograms.AsNoTracking()
            .OrderByDescending(p => p.Id).ToListAsync();
        ViewBag.ProductGroupCodePU = productgroupcodePU ?? "";
        ViewBag.ProductCodePU = productcodePU ?? "";
        ViewBag.ProgramId = programId ?? 0;
        return View("ShowPopupSearchProduct", products);
    }

    [HttpGet]
    public async Task<IActionResult> DoSearchProduct(
        [FromServices] ITurboBWave3Service w3,
        string? productcodePU = "", string? productgroupcodePU = "")
    {
        var list = await w3.SearchLoyaltyProductsAsync(productgroupcodePU, productcodePU);
        return Json(new
        {
            success = true,
            items = list.Select(p => new
            {
                p.Id,
                p.ProductCode,
                p.ProductCodeUser,
                p.Code,
                ProductName = p.ProductName ?? p.Name,
                p.ProductGrpCode,
                p.mpg_ProductGrpName,
                p.UnitCode,
                p.UPBuy,
                p.UPSell
            })
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProductsFromPopup(int programId, string[]? selectedProducts, decimal valPoint = 10, decimal valEtemCoin = 1000)
    {
        if (programId <= 0 || selectedProducts == null || selectedProducts.Length == 0)
        {
            TempData["Error"] = "Vui lòng chọn chương trình tích điểm và ít nhất 1 hàng hóa.";
            return RedirectToAction(nameof(ShowPopupSearchProduct), new { programId });
        }
        int added = 0;
        foreach (var prdCode in selectedProducts.Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            var r = await w2.AddLoyaltyProgramDetailAsync(programId, new MstLoyaltyProgramDtl
            {
                ProductCode = prdCode.Trim(),
                ValPoint = valPoint,
                ValeTEMCoin = valEtemCoin
            }, "web");
            if (r.Ok) added++;
        }
        TempData["Success"] = $"Đã gắn {added} sản phẩm vào chương trình tích điểm.";
        return RedirectToAction(nameof(Mst_LoyaltyProgramInfo), new { selectedId = programId });
    }
}

// ── 2. Views/RptSvND_StorePoint/ShowpopupStorePoint.cshtml ───────────────────
public class RptSvND_StorePointController(AppDbContext db, ITurboBWave3Service w3) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? phonenumber, string? programno)
        => ShowpopupStorePoint(phonenumber, programno);

    [HttpGet]
    public async Task<IActionResult> ShowpopupStorePoint(string? phonenumber, string? programno)
    {
        var (masters, details) = await w3.GetStorePointsAsync(phonenumber, programno);
        ViewBag.ListRptSvND_StorePoint = masters;
        ViewBag.ListRptSvND_StorePointDtl = details;
        ViewBag.Programs = await db.MstLoyaltyPrograms.AsNoTracking().OrderBy(p => p.ProgramNo).ToListAsync();
        ViewBag.PhoneNumber = phonenumber ?? "";
        ViewBag.ProgramNo = programno ?? "";
        return View("ShowpopupStorePoint", details);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDetail(RptSvNDStorePointDtl input)
    {
        var res = await w3.CreateStorePointDetailAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận +{res.Data!.ValPoint} điểm cho SĐT '{res.Data.PhoneNumber}'.";
        return RedirectToAction(nameof(ShowpopupStorePoint), new { phonenumber = input.PhoneNumber });
    }
}

// ── 3. Views/Reports/ShowPopupTonKhoLot.cshtml ───────────────────────────────
public partial class ReportsController
{
    [HttpGet]
    public async Task<IActionResult> ShowPopupTonKhoLot(
        [FromServices] ITurboBWave3Service w3,
        string? productcode, string? listInvCode, string? q)
    {
        var rows = await w3.GetTonKhoLotAsync(productcode, listInvCode, q);
        ViewBag.ProductCode = productcode ?? "";
        ViewBag.ListInvCode = listInvCode ?? "";
        ViewBag.Q = q ?? "";
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.Inventories = await db.MstInventories.AsNoTracking().OrderBy(i => i.InvCode).ToListAsync();
        return View("ShowPopupTonKhoLot", rows);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTonKhoLot(
        [FromServices] ITurboBWave3Service w3,
        RptInvInventoryBalanceLot input)
    {
        var res = await w3.CreateTonKhoLotAsync(input);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã lưu tồn kho lô '{res.Data!.ProductLotNo}' tại kho '{res.Data.InvCode}'.";
        return RedirectToAction(nameof(ShowPopupTonKhoLot));
    }
}

// ── 4 & 11. Views/Register/BuyPackage.cshtml & Register/VnPayReturn.cshtml ───
public partial class RegisterController
{
    [HttpGet]
    public async Task<IActionResult> BuyPackage(
        [FromServices] ITurboBWave3Service w3,
        string? orgID)
    {
        var pkgs = await w3.GetPackagesAsync(activeOnly: true);
        ViewBag.OrgId = orgID ?? "ORG001";
        ViewBag.ListOS_Inos_Package = pkgs;
        ViewBag.RecentOrders = await db.InosLicOrders.AsNoTracking().OrderByDescending(o => o.Id).Take(8).ToListAsync();
        return View("BuyPackage", new MstNNT { OrgID = orgID ?? "ORG001" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BuyPackageOrder(
        [FromServices] ITurboBWave3Service w3,
        string[]? packageIds, int[]? qtys, string[]? activeFlags,
        string? discountCode, string? paymentMethod, string? orgIdRef, string? mst, string? remark)
    {
        var items = new List<BuyPackageItemInput>();
        if (packageIds != null)
        {
            for (int i = 0; i < packageIds.Length; i++)
            {
                var qty = (qtys != null && i < qtys.Length) ? qtys[i] : 1;
                var flag = (activeFlags != null && activeFlags.Contains(packageIds[i])) ? "1" : "0";
                items.Add(new BuyPackageItemInput { PackageId = packageIds[i], Qty = qty, FlagActive = flag });
            }
        }
        var res = await w3.BuyPackageOrderAsync(new BuyPackageRequest
        {
            OrgIdRef = orgIdRef,
            MST = mst,
            DiscountCode = discountCode,
            PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) || paymentMethod.Trim().Equals("false", StringComparison.OrdinalIgnoreCase) ? "VNPAY" : paymentMethod.Trim(),
            Remark = remark,
            Packages = items
        }, "web");

        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(BuyPackage), new { orgID = orgIdRef });
        }
        TempData["Success"] = $"Đã tạo đơn mua gói '{res.Data!.OrderNo}' (Tổng thanh toán: {res.Data.TotalCost:N0} đ).";
        return RedirectToAction(nameof(VnPayReturn), new
        {
            orderNo = res.Data.OrderNo,
            vnp_TxnRef = res.Data.PaymentCode,
            vnp_Amount = ((long)(res.Data.TotalCost * 100)).ToString(),
            vnp_ResponseCode = "00"
        });
    }

    [HttpGet]
    public async Task<IActionResult> VnPayReturn(
        [FromServices] ITurboBWave3Service w3,
        string? orderNo, string? vnp_TxnRef, string? vnp_Amount, string? vnp_ResponseCode,
        string? vnp_TransactionNo, string? vnp_BankCode, string? vnp_PayDate, string? vnp_OrderInfo, string? vnp_SecureHash)
    {
        var orders = await db.InosLicOrders.AsNoTracking().OrderByDescending(o => o.Id).Take(10).ToListAsync();
        ViewBag.Orders = orders;
        if (!string.IsNullOrWhiteSpace(orderNo) || !string.IsNullOrWhiteSpace(vnp_TxnRef) || !string.IsNullOrWhiteSpace(vnp_ResponseCode))
        {
            var res = await w3.ProcessVnPayReturnAsync(new VnPayReturnInput
            {
                OrderNo = orderNo,
                vnp_TxnRef = vnp_TxnRef,
                vnp_Amount = vnp_Amount,
                vnp_ResponseCode = vnp_ResponseCode,
                vnp_TransactionNo = vnp_TransactionNo,
                vnp_BankCode = vnp_BankCode,
                vnp_PayDate = vnp_PayDate,
                vnp_OrderInfo = vnp_OrderInfo,
                vnp_SecureHash = vnp_SecureHash
            }, "REGISTER", "web");

            ViewBag.Msg = res.Ok ? res.Data.Tx.Message : res.Error;
            ViewBag.IsSuccess = res.Ok && res.Data.Tx.PaymentStatus == "PAID";
            ViewBag.Transaction = res.Ok ? res.Data.Tx : null;
            ViewBag.Order = res.Ok ? res.Data.Order : null;
        }
        else
        {
            ViewBag.Msg = "Sẵn sàng tiếp nhận kết quả thanh toán VNPay cho đơn đăng ký mới.";
            ViewBag.IsSuccess = true;
        }
        return View("VnPayReturn");
    }

    [HttpPost]
    public async Task<IActionResult> CheckOrderStatus(
        [FromServices] ITurboBWave3Service w3,
        string? orderNo, string? paymentCode)
    {
        var res = await w3.CheckOrderStatusAsync(orderNo, paymentCode);
        if (!res.Ok) return Json(new { success = false, errorCode = res.ErrorCode, detail = res.Error });
        return Json(new
        {
            success = true,
            orderNo = res.Data!.OrderNo,
            paymentCode = res.Data.PaymentCode,
            paymentStatus = res.Data.PaymentStatus,
            totalCost = res.Data.TotalCost
        });
    }
}

// ── 5. Views/Sys_User/ChangePassword.cshtml ──────────────────────────────────
public partial class Sys_UserController(AppDbContext db, ITurboBWave3Service w3) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? usercode) => ChangePassword(usercode);

    [HttpGet]
    public async Task<IActionResult> ChangePassword(string? usercode)
    {
        var users = await db.SysUsers.AsNoTracking().OrderBy(u => u.UserCode).ToListAsync();
        ViewBag.Users = users;
        ViewBag.SelectedUserCode = string.IsNullOrWhiteSpace(usercode)
            ? (users.FirstOrDefault(u => u.UserCode == "demo@inbrand.vn")?.UserCode ?? users.FirstOrDefault()?.UserCode ?? "")
            : usercode.Trim();
        return View("ChangePassword");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string usercode, string userpassword, string userpasswordnew, string? confirmuserpasswordnew)
    {
        var res = await w3.ChangePasswordAsync(new ChangePasswordRequest
        {
            UserCode = usercode,
            OldPassword = userpassword,
            NewPassword = userpasswordnew,
            ConfirmPassword = string.IsNullOrWhiteSpace(confirmuserpasswordnew) ? userpasswordnew : confirmuserpasswordnew,
            RequireOldPassword = true
        }, "web");

        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Thay đổi mật khẩu thành công cho tài khoản '{res.Data!.UserCode}'!";
        return RedirectToAction(nameof(ChangePassword), new { usercode });
    }
}

// ── 6. Views/Invoice_Invoice/CopyAndCreate.cshtml ────────────────────────────
public partial class Invoice_InvoiceController(AppDbContext db, ITurboBWave3Service w3) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? invoiceCode) => CopyAndCreate(invoiceCode);

    [HttpGet]
    public async Task<IActionResult> CopyAndCreate(string? invoiceCode)
    {
        var all = await w3.ListInvoicesAsync(null);
        var source = !string.IsNullOrWhiteSpace(invoiceCode)
            ? all.FirstOrDefault(x => x.InvoiceCode == invoiceCode.Trim())
            : all.FirstOrDefault();

        var details = source != null
            ? await db.InvoiceInvoiceDtls.AsNoTracking().Where(d => d.InvoiceCode == source.InvoiceCode).OrderBy(d => d.Idx).ToListAsync()
            : new List<InvoiceInvoiceDtl>();

        ViewBag.AllInvoices = all;
        ViewBag.SourceInvoiceCode = source?.InvoiceCode ?? "";
        ViewBag.ObjDtl = details;
        ViewBag.Customers = await db.Customers.AsNoTracking().OrderBy(c => c.CustomerCode).ToListAsync();
        ViewBag.TempGroups = await db.InvoiceTempGroups.AsNoTracking().OrderBy(t => t.InvoiceTGroupCode).ToListAsync();
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Code).ToListAsync();
        ViewBag.NewInvoiceCode = $"INV{DateTime.UtcNow:yyyyMMddHHmmss}";
        return View("CopyAndCreate", source ?? new InvoiceInvoice { InvoiceDateUTC = DateTime.Today.ToString("yyyy-MM-dd") });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CopyAndCreate(
        InvoiceInvoice invoice, string? copyFromInvoiceCode,
        string[]? specCodes, string[]? specNames, string[]? unitCodes,
        decimal[]? qtys, decimal[]? unitPrices, decimal[]? vatRates)
    {
        invoice.FlagConfirm = TurboBPagination.FormFlag(Request, "FlagConfirm");
        var details = new List<InvoiceInvoiceDtl>();
        if (specCodes != null)
        {
            for (int i = 0; i < specCodes.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(specCodes[i])) continue;
                details.Add(new InvoiceInvoiceDtl
                {
                    SpecCode = specCodes[i].Trim(),
                    ProductID = specCodes[i].Trim(),
                    SpecName = (specNames != null && i < specNames.Length) ? specNames[i] : specCodes[i],
                    ProductName = (specNames != null && i < specNames.Length) ? specNames[i] : specCodes[i],
                    UnitCode = (unitCodes != null && i < unitCodes.Length) ? unitCodes[i] : "CAI",
                    UnitName = (unitCodes != null && i < unitCodes.Length) ? unitCodes[i] : "Cái",
                    Qty = (qtys != null && i < qtys.Length) ? qtys[i] : 1,
                    UnitPrice = (unitPrices != null && i < unitPrices.Length) ? unitPrices[i] : 0,
                    VATRate = (vatRates != null && i < vatRates.Length) ? vatRates[i] : 10
                });
            }
        }
        var res = await w3.CopyAndCreateInvoiceAsync(new InvoiceCopyCreateInput
        {
            SourceInvoiceCode = copyFromInvoiceCode,
            Invoice = invoice,
            Details = details
        }, "web");

        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(CopyAndCreate), new { invoiceCode = copyFromInvoiceCode });
        }
        TempData["Success"] = $"Đã Copy & Tạo mới hóa đơn '{res.Data.Invoice.InvoiceCode}' — Tổng thanh toán: {res.Data.Invoice.TotalValPmt:N0} đ.";
        return RedirectToAction(nameof(CopyAndCreate), new { invoiceCode = res.Data.Invoice.InvoiceCode });
    }
}

// ── 7 & 8. Views/Mst_NNT/StopService.cshtml & Mst_NNT/UpdateidnAdmin.cshtml ──
public partial class Mst_NNTController
{
    [HttpGet]
    public async Task<IActionResult> StopService(int? id, string? mst)
    {
        var all = await db.MstNNTs.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        ViewBag.AllNNTs = all;
        var current = !string.IsNullOrWhiteSpace(mst)
            ? all.FirstOrDefault(x => string.Equals(x.MST, mst.Trim(), StringComparison.OrdinalIgnoreCase))
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());
        return View("StopService", current ?? new MstNNT());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> StopService(
        [FromServices] ITurboBWave3Service w3,
        int? id, string? mst, string serviceStopReason, string? serviceStopDetails)
    {
        var res = await w3.StopServiceAsync(new StopServiceRequest
        {
            Id = id,
            MST = mst,
            ServiceStopReason = serviceStopReason,
            ServiceStopDetails = serviceStopDetails
        }, "web");

        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận yêu cầu ngừng dịch vụ (Lý do {res.Data!.ServiceStopReason}: {res.Data.ServiceStopDetails}) cho MST '{res.Data.MST}'.";
        return RedirectToAction(nameof(StopService), new { id = res.Ok ? res.Data!.Id : id, mst });
    }

    [HttpGet]
    public async Task<IActionResult> UpdateidnAdmin(int? id, string? mst)
    {
        var all = await db.MstNNTs.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        ViewBag.AllNNTs = all;
        var model = !string.IsNullOrWhiteSpace(mst)
            ? all.FirstOrDefault(x => string.Equals(x.MST, mst.Trim(), StringComparison.OrdinalIgnoreCase))
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());
        return View("UpdateidnAdmin", model ?? new MstNNT { FlagActive = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditidnAdmin(
        [FromServices] ITurboBWave3Service w3,
        int id, MstNNTAdminPatch input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w3.UpdateNNTAdminAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Cập nhật quản trị đơn vị '{res.Data!.MST} — {res.Data.NNTFullName}' thành công!";
        return RedirectToAction(nameof(UpdateidnAdmin), new { id });
    }
}

// ── 9 & 10. Views/InvoiceTempGroup/ViewCreate.cshtml & ViewUpdate.cshtml ─────
public partial class InvoiceTempGroupController(AppDbContext db, ITurboBWave3Service w3) : Controller
{
    private static readonly Dictionary<string, string> SellerFields = new()
    {
        { "NNTFullName", "Đơn vị bán hàng" },
        { "MST", "Mã số thuế" },
        { "NNTFullAdress", "Địa chỉ" },
        { "NNTPhone", "Điện thoại" },
        { "NNTBankNo", "Số tài khoản" },
        { "NNTEmail", "Email" },
        { "NNTFax", "Fax" },
        { "NNTWebsite", "Websites" }
    };

    private static readonly Dictionary<string, string> BuyerFields = new()
    {
        { "CustomerNNTBuyerName", "Họ tên người mua hàng" },
        { "CustomerNNTName", "Tên đơn vị" },
        { "CustomerMST", "Mã số thuế" },
        { "CustomerNNTAddress", "Địa chỉ" },
        { "PaymentMethodCode", "Hình thức thanh toán" },
        { "CustomerNNTAccNo", "Số tài khoản" }
    };

    private async Task PopulateTempGroupLookupsAsync()
    {
        ViewBag.MstNNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.DicNNT = SellerFields;
        ViewBag.DicCustomer = BuyerFields;
        ViewBag.AllGroups = await w3.ListInvoiceTempGroupsAsync(null);
    }

    [HttpGet]
    public Task<IActionResult> Index() => ViewCreate();

    [HttpGet]
    public async Task<IActionResult> ViewCreate()
    {
        await PopulateTempGroupLookupsAsync();
        return View("ViewCreate", new InvoiceTempGroup { FlagActive = "1", Spec_Prd_Type = "SPEC", VATType = "1VAT" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewCreate(
        InvoiceTempGroup input, string[]? masterFields, string[]? detailFields)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var fields = new List<InvoiceTempGroupField>();
        if (masterFields != null)
            fields.AddRange(masterFields.Where(f => !string.IsNullOrWhiteSpace(f))
                .Select(f => new InvoiceTempGroupField { DBFieldName = f.Trim(), TCFType = "Master" }));
        if (detailFields != null)
            fields.AddRange(detailFields.Where(f => !string.IsNullOrWhiteSpace(f))
                .Select(f => new InvoiceTempGroupField { DBFieldName = f.Trim(), TCFType = "Detail" }));

        var res = await w3.CreateInvoiceTempGroupAsync(input, fields, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateTempGroupLookupsAsync();
            return View("ViewCreate", input);
        }
        TempData["Success"] = $"Đã tạo mới loại mẫu hóa đơn '{res.Data.Group.InvoiceTGroupCode}'.";
        return RedirectToAction(nameof(ViewUpdate), new { id = res.Data.Group.Id });
    }

    [HttpGet]
    public async Task<IActionResult> ViewUpdate(int? id, string? invoiceTGroupCode)
    {
        await PopulateTempGroupLookupsAsync();
        var all = (List<InvoiceTempGroup>)ViewBag.AllGroups;
        var current = !string.IsNullOrWhiteSpace(invoiceTGroupCode)
            ? all.FirstOrDefault(x => x.InvoiceTGroupCode == invoiceTGroupCode.Trim())
            : (id.HasValue && id.Value > 0 ? all.FirstOrDefault(x => x.Id == id.Value) : all.FirstOrDefault());

        var selectedFields = current != null
            ? await db.InvoiceTempGroupFields.AsNoTracking()
                .Where(f => f.InvoiceTGroupCode == current.InvoiceTGroupCode)
                .ToListAsync()
            : new List<InvoiceTempGroupField>();

        ViewBag.SelectedFields = selectedFields;
        return View("ViewUpdate", current ?? new InvoiceTempGroup { FlagActive = "1" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewUpdate(
        int id, InvoiceTempGroupPatch input, string[]? masterFields, string[]? detailFields)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var fields = new List<InvoiceTempGroupField>();
        if (masterFields != null)
            fields.AddRange(masterFields.Where(f => !string.IsNullOrWhiteSpace(f))
                .Select(f => new InvoiceTempGroupField { DBFieldName = f.Trim(), TCFType = "Master" }));
        if (detailFields != null)
            fields.AddRange(detailFields.Where(f => !string.IsNullOrWhiteSpace(f))
                .Select(f => new InvoiceTempGroupField { DBFieldName = f.Trim(), TCFType = "Detail" }));
        input.Fields = fields;

        var res = await w3.UpdateInvoiceTempGroupAsync(id, input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật loại mẫu hóa đơn '{res.Data.Group.InvoiceTGroupCode}'.";
        return RedirectToAction(nameof(ViewUpdate), new { id });
    }
}

// ── 12. Views/License/VnPayReturnLiceseAdd.cshtml ────────────────────────────
public class LicenseController(AppDbContext db, ITurboBWave3Service w3) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? orderNo, string? vnp_TxnRef, string? vnp_Amount, string? vnp_ResponseCode)
        => VnPayReturnLiceseAdd(orderNo, vnp_TxnRef, vnp_Amount, vnp_ResponseCode, null, null, null, null, null, null);

    [HttpGet]
    public async Task<IActionResult> VnPayReturnLiceseAdd(
        string? orderNo, string? vnp_TxnRef, string? vnp_Amount, string? vnp_ResponseCode,
        string? vnp_TransactionNo, string? vnp_BankCode, string? vnp_PayDate, string? vnp_OrderInfo, string? vnp_SecureHash,
        int? licenseQtyAdd)
    {
        ViewBag.Orders = await db.InosLicOrders.AsNoTracking().OrderByDescending(o => o.Id).Take(10).ToListAsync();
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.Id).ToListAsync();
        ViewBag.NetworkID = "NET001";

        if (!string.IsNullOrWhiteSpace(orderNo) || !string.IsNullOrWhiteSpace(vnp_TxnRef) || !string.IsNullOrWhiteSpace(vnp_ResponseCode))
        {
            var res = await w3.ProcessVnPayReturnAsync(new VnPayReturnInput
            {
                OrderNo = orderNo,
                vnp_TxnRef = vnp_TxnRef,
                vnp_Amount = vnp_Amount,
                vnp_ResponseCode = vnp_ResponseCode,
                vnp_TransactionNo = vnp_TransactionNo,
                vnp_BankCode = vnp_BankCode,
                vnp_PayDate = vnp_PayDate,
                vnp_OrderInfo = vnp_OrderInfo,
                vnp_SecureHash = vnp_SecureHash,
                LicenseQtyAdd = licenseQtyAdd
            }, "LICENSE_ADD", "web");

            ViewBag.Msg = res.Ok ? res.Data.Tx.Message : res.Error;
            ViewBag.IsSuccess = res.Ok && res.Data.Tx.PaymentStatus == "PAID";
            ViewBag.Transaction = res.Ok ? res.Data.Tx : null;
            ViewBag.Order = res.Ok ? res.Data.Order : null;
        }
        else
        {
            ViewBag.Msg = "Kiểm tra trạng thái thanh toán bổ sung License qua VNPay.";
            ViewBag.IsSuccess = true;
        }
        return View("VnPayReturnLiceseAdd");
    }

    [HttpPost]
    public async Task<IActionResult> CheckOrderStatus(string? orderNo, string? paymentCode)
    {
        var res = await w3.CheckOrderStatusAsync(orderNo, paymentCode);
        if (!res.Ok) return Json(new { success = false, errorCode = res.ErrorCode, detail = res.Error });
        return Json(new
        {
            success = true,
            orderNo = res.Data!.OrderNo,
            paymentCode = res.Data.PaymentCode,
            paymentStatus = res.Data.PaymentStatus,
            totalCost = res.Data.TotalCost
        });
    }
}
