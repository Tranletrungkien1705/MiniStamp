using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 5 — MVC Controllers cho 12 màn hình 1:1
// Tách file riêng để hạn chế xung đột khi merge về master.
// ═════════════════════════════════════════════════════════════════════════════

// ── 1, 3, 5, 6. Register: CreateOld, CustomerX201VAT, ForgetPassword, GenerateQRCode ──
public partial class RegisterController
{
    // 1. Views/Register/CreateOld.cshtml
    [HttpGet]
    public async Task<IActionResult> CreateOld([FromServices] ITurboBWave3Service w3, string? promote)
    {
        await PopulateRegisterLookupsAsync();
        ViewBag.Packages = await w3.GetPackagesAsync(activeOnly: true);
        ViewBag.GovIDTypes = await db.MstGovIDTypes.AsNoTracking().Where(g => g.FlagActive == "1").OrderBy(g => g.GovIDType).ToListAsync();
        return View("CreateOld", new CreateOldRequest
        {
            DiscountCode = promote,
            DLCode = "idocNet",
            PackageId = "PKG-PRO",
            PackageName = "Gói Chuyên nghiệp InBrand Pro",
            PackagePrice = 6000000,
            Qty = 1,
            PaymentMethod = "VNPAY"
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOld(
        [FromServices] ITurboBWave5Service w5,
        [FromServices] ITurboBWave3Service w3,
        CreateOldRequest req)
    {
        req.AgreeTerms = Request.Form["AgreeTerms"].Any(v => v is "true" or "1" or "on");
        var res = await w5.RegisterCreateOldAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            await PopulateRegisterLookupsAsync();
            ViewBag.Packages = await w3.GetPackagesAsync(activeOnly: true);
            ViewBag.GovIDTypes = await db.MstGovIDTypes.AsNoTracking().Where(g => g.FlagActive == "1").OrderBy(g => g.GovIDType).ToListAsync();
            return View("CreateOld", req);
        }
        TempData["Success"] = $"Đăng ký (CreateOld) thành công MST '{res.Data!.Nnt.MST}' — Network '{res.Data.Network!.NetworkID}' — Đơn '{res.Data.Order.OrderNo}'.";
        return RedirectToAction(nameof(CreateOld));
    }

    // 3. Views/Register/CustomerX201VAT.cshtml
    [HttpGet]
    public async Task<IActionResult> CustomerX201VAT([FromServices] ITurboBWave5Service w5, string? invoiceCode)
    {
        var summary = await w5.GetCustomerX201VatAsync(invoiceCode);
        ViewBag.AllInvoices = await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        return View("CustomerX201VAT", summary);
    }

    // 5. Views/Register/ForgetPassword.cshtml
    [HttpGet]
    public async Task<IActionResult> ForgetPassword([FromServices] ITurboBWave5Service w5, string? q)
    {
        ViewBag.Logs = await w5.ListPasswordResetLogsAsync(q);
        ViewBag.Q = q ?? "";
        return View("ForgetPassword");
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("ForgetPassword")]
    public async Task<IActionResult> ForgetPasswordSubmit([FromServices] ITurboBWave5Service w5, string email)
    {
        var res = await w5.RequestForgetPasswordAsync(new ForgetPasswordRequest { Email = email }, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo yêu cầu khôi phục mật khẩu '{res.Data!.ResetCode}' cho email '{res.Data.Email}'.";
        return RedirectToAction("ForgetPassword");
    }

    // 6. Views/Register/GenerateQRCode.cshtml
    [HttpGet]
    public async Task<IActionResult> GenerateQRCode([FromServices] ITurboBWave5Service w5, string? qrcode, string? refType, string? refCode)
    {
        if (!string.IsNullOrWhiteSpace(qrcode))
        {
            ViewBag.QRCodeImage = QrService.DataUri(qrcode.Trim(), 6);
            ViewBag.QrContent = qrcode.Trim();
        }
        else
        {
            var latest = (await w5.ListQrCodesAsync(null)).FirstOrDefault();
            ViewBag.QRCodeImage = latest?.QrCodeBase64;
            ViewBag.QrContent = latest?.QrContent ?? "";
        }
        ViewBag.RefType = refType ?? "CUSTOM";
        ViewBag.RefCode = refCode ?? "";
        ViewBag.History = await w5.ListQrCodesAsync(null);
        return View("GenerateQRCode");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateQRCodePost(
        [FromServices] ITurboBWave5Service w5,
        string qrcode, string? refType, string? refCode)
    {
        var res = await w5.GenerateQrCodeAsync(qrcode, refType, refCode, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(GenerateQRCode));
        }
        TempData["Success"] = $"Đã tạo & lưu mã QR cho '{res.Data!.QrContent}'.";
        return RedirectToAction(nameof(GenerateQRCode), new { qrcode = res.Data.QrContent, refType = res.Data.RefType, refCode = res.Data.RefCode });
    }
}

// ── 2. Views/Invoice_TempInvoice/CreateReportbro.cshtml ───────────────────────
public partial class Invoice_TempInvoiceController(AppDbContext db, ITurboBWave5Service w5, ITurboBWave3Service w3) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? invoiceTGroupCode) => CreateReportbro(invoiceTGroupCode);

    [HttpGet]
    public async Task<IActionResult> CreateReportbro(string? invoiceTGroupCode)
    {
        var groups = await w3.ListInvoiceTempGroupsAsync(null);
        var selected = !string.IsNullOrWhiteSpace(invoiceTGroupCode)
            ? groups.FirstOrDefault(x => x.InvoiceTGroupCode == invoiceTGroupCode.Trim())
            : groups.FirstOrDefault();

        ViewBag.Groups = groups;
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.SelectedGroupCode = selected?.InvoiceTGroupCode ?? "";
        var bodyRes = selected != null ? await w5.LoadReportbroBodyAsync(selected.InvoiceTGroupCode) : null;
        ViewBag.InitialBody = bodyRes is { Ok: true } ? bodyRes.Data : (selected?.InvoiceTGroupBody ?? "");
        return View("CreateReportbro", selected ?? new InvoiceTempGroup { FlagActive = "1", VATType = "1VAT", Spec_Prd_Type = "SPEC" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveReportbro(ReportbroSaveRequest req)
    {
        req.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w5.SaveReportbroTemplateAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(CreateReportbro));
        }
        TempData["Success"] = $"Đã lưu mẫu ReportBro '{res.Data.Group.InvoiceTGroupCode} — {res.Data.Group.InvoiceTGroupName}'.";
        return RedirectToAction(nameof(CreateReportbro), new { invoiceTGroupCode = res.Data.Group.InvoiceTGroupCode });
    }

    [HttpPost]
    public async Task<IActionResult> LoadBodyInvoiceTemGroupCustomize(string invoiceTGroupCode)
    {
        var res = await w5.LoadReportbroBodyAsync(invoiceTGroupCode);
        if (!res.Ok) return Json(new { Success = false, Detail = res.Error, ErrorCode = res.ErrorCode });
        return Json(new { Success = true, Data = res.Data });
    }
}

// ── 4. Views/Account/Forget.cshtml ────────────────────────────────────────────
public partial class AccountController(AppDbContext db, ITurboBWave5Service w5) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? q) => Forget(q);

    [HttpGet]
    public async Task<IActionResult> Forget(string? q)
    {
        ViewBag.Logs = await w5.ListPasswordResetLogsAsync(q);
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.Q = q ?? "";
        return View("Forget");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Forget(AccountForgetRequest req)
    {
        var res = await w5.RequestAccountForgetAsync(req, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo mã đặt lại mật khẩu '{res.Data!.ResetCode}' cho tài khoản '{res.Data.UserCode}' (MST {res.Data.MST}).";
        return RedirectToAction(nameof(Forget));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteReset(CompleteResetPasswordRequest req, string? returnAction)
    {
        var res = await w5.CompletePasswordResetAsync(req, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đặt lại mật khẩu thành công cho '{res.Data!.UserCode}' (Mã '{res.Data.ResetCode}').";
        return returnAction == "RegisterForgetPassword"
            ? RedirectToAction("ForgetPassword", "Register")
            : RedirectToAction(nameof(Forget));
    }
}

// ── 7. Views/Sys_Access/GetFunction.cshtml ────────────────────────────────────
public partial class Sys_AccessController(ITurboBWave5Service w5) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? objectCode, string? keyword) => GetFunction(objectCode, keyword);

    [HttpGet]
    public async Task<IActionResult> GetFunction(string? objectCode, string? keyword)
    {
        var menus = await w5.ListMenuObjectsAsync();
        var activeMenu = string.IsNullOrWhiteSpace(objectCode)
            ? (menus.FirstOrDefault()?.ObjectCode ?? "")
            : objectCode.Trim();
        var funcs = await w5.ListFuncObjectsAsync(keyword);
        var selected = await w5.GetMenuFuncCodesAsync(activeMenu);

        ViewBag.Menus = menus;
        ViewBag.ObjectCode = activeMenu;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.SelectedList = selected;
        return View("GetFunction", funcs);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFuncObjectInMenu(
        string objectCode, string? keyword,
        string[]? selectedFuncCodes, string[]? visibleFuncCodes, bool scoped = false)
    {
        var res = await w5.SaveMenuFunctionsAsync(new SaveMenuFunctionsRequest
        {
            MenuCode = objectCode,
            FuncCodes = selectedFuncCodes?.ToList() ?? new(),
            VisibleFuncCodes = visibleFuncCodes?.ToList(),
            Scoped = scoped
        }, "web");

        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã lưu {res.Data!.Count} FUNC vào Menu '{objectCode}' & cập nhật union quyền các nhóm liên quan.";
        return RedirectToAction(nameof(GetFunction), new { objectCode, keyword });
    }
}

// ── 8 & 9. Views/Sys_Group/GetSysObject.cshtml & Sys_Group/GetSysUser.cshtml ──
public class Sys_GroupController(ITurboBWave5Service w5) : Controller
{
    [HttpGet]
    public Task<IActionResult> Index(string? groupCode, string? keyword) => GetSysObject(groupCode, keyword);

    // 8. Views/Sys_Group/GetSysObject.cshtml (chỉ ObjectType != "FUNC")
    [HttpGet]
    public async Task<IActionResult> GetSysObject(string? groupCode, string? keyword)
    {
        var groups = await w5.ListGroupsAsync(null);
        var activeGroup = string.IsNullOrWhiteSpace(groupCode)
            ? (groups.FirstOrDefault()?.GroupCode ?? "")
            : groupCode.Trim();
        var objects = await w5.ListNonFuncObjectsAsync(keyword);
        var accesses = await w5.GetGroupAccessesAsync(activeGroup);

        ViewBag.Groups = groups;
        ViewBag.GroupCode = activeGroup;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.ListSysAccess = accesses;
        return View("GetSysObject", objects);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveObjectInGroup(
        string groupCode, string? keyword,
        string[]? selectedObjectCodes, string[]? visibleObjectCodes, bool scoped = false)
    {
        var res = await w5.SaveGroupObjectsAsync(new SaveGroupObjectsRequest
        {
            GroupCode = groupCode,
            ObjectCodes = selectedObjectCodes?.ToList() ?? new(),
            VisibleObjectCodes = visibleObjectCodes?.ToList(),
            Scoped = scoped
        }, "web");

        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật quyền nhóm '{groupCode}' ({res.Data!.Count} đối tượng union MENU+BUTTON+FUNC).";
        return RedirectToAction(nameof(GetSysObject), new { groupCode, keyword });
    }

    // 9. Views/Sys_Group/GetSysUser.cshtml
    [HttpGet]
    public async Task<IActionResult> GetSysUser(string? groupCode, string? keyword)
    {
        var groups = await w5.ListGroupsAsync(null);
        var activeGroup = string.IsNullOrWhiteSpace(groupCode)
            ? (groups.FirstOrDefault()?.GroupCode ?? "")
            : groupCode.Trim();
        var users = await w5.ListUsersForGroupAsync(keyword);
        var inGroup = await w5.GetUsersInGroupAsync(activeGroup);

        ViewBag.Groups = groups;
        ViewBag.GroupCode = activeGroup;
        ViewBag.Keyword = keyword ?? "";
        ViewBag.ListUserInGroup = inGroup;
        return View("GetSysUser", users);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveUserInGroup(
        string groupCode, string? keyword,
        string[]? selectedUserCodes, string[]? visibleUserCodes, bool scoped = false)
    {
        var res = await w5.SaveGroupUsersAsync(new SaveGroupUsersRequest
        {
            GroupCode = groupCode,
            UserCodes = selectedUserCodes?.ToList() ?? new(),
            VisibleUserCodes = visibleUserCodes?.ToList(),
            Scoped = scoped
        }, "web");

        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã cập nhật {res.Data!.Count} người dùng trong nhóm '{groupCode}'.";
        return RedirectToAction(nameof(GetSysUser), new { groupCode, keyword });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateGroup(SysGroup input)
    {
        input.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        var res = await w5.CreateGroupAsync(input, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã tạo nhóm '{res.Data!.GroupCode}'.";
        return RedirectToAction(nameof(GetSysObject), new { groupCode = res.Ok ? res.Data!.GroupCode : "" });
    }
}

// ── 10. Views/InvoiceTempGroup/Import.cshtml ──────────────────────────────────
public partial class InvoiceTempGroupController
{
    [HttpGet]
    public async Task<IActionResult> Import()
    {
        await PopulateTempGroupLookupsAsync();
        ViewBag.CustomFields = await db.InvoiceCustomFields.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InvoiceCustomFieldCode).ToListAsync();
        ViewBag.DtlCustomFields = await db.InvoiceDtlCustomFields.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.InvoiceDtlCustomFieldCode).ToListAsync();
        return View("Import", new InvoiceTempGroup { FlagActive = "1", Spec_Prd_Type = "SPEC", VATType = "1VAT" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(
        [FromServices] ITurboBWave5Service w5,
        ReportbroSaveRequest req, IFormFile? jsonFile,
        string[]? masterFields, string[]? detailFields)
    {
        req.FlagActive = TurboBPagination.FormFlag(Request, "FlagActive");
        req.MasterFields = masterFields?.ToList() ?? new();
        req.DetailFields = detailFields?.ToList() ?? new();

        if (jsonFile != null && jsonFile.Length > 0)
        {
            using var sr = new StreamReader(jsonFile.OpenReadStream(), Encoding.UTF8);
            var rawJson = await sr.ReadToEndAsync();
            if (!string.IsNullOrWhiteSpace(rawJson))
                req.InvoiceTGroupBody = rawJson;
        }

        var res = await w5.ImportTempGroupJsonAsync(req, "web");
        if (!res.Ok)
        {
            TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
            return RedirectToAction(nameof(Import));
        }
        TempData["Success"] = $"Đã import mẫu '{res.Data.Group.InvoiceTGroupCode} — {res.Data.Group.InvoiceTGroupName}' ({res.Data.Fields.Count} trường tùy chỉnh).";
        return RedirectToAction(nameof(Import));
    }
}

// ── 11. Views/Invoice_Invoice/InvoiceOut.cshtml ───────────────────────────────
public partial class Invoice_InvoiceController
{
    [HttpGet]
    public async Task<IActionResult> InvoiceOut(
        [FromServices] ITurboBWave5Service w5,
        string? customermst, string? mst, string? NNTFullName,
        string? FormNo, string? Sign, string? InvoiceNo, string? InvoiceCode,
        string? ngayhdfrom, string? ngayhdto,
        int RecordCount = 10, int page = 0)
    {
        var filter = new InvoiceInputSearchFilter
        {
            CustomerMST = customermst,
            MST = mst,
            NNTFullName = NNTFullName,
            FormNo = FormNo,
            Sign = Sign,
            InvoiceNo = InvoiceNo,
            InvoiceCode = InvoiceCode,
            NgayHdFrom = ngayhdfrom,
            NgayHdTo = ngayhdto,
            Page = page,
            RecordCount = RecordCount
        };
        var res = await w5.SearchInvoiceInputsAsync(filter);
        ViewBag.Filter = filter;
        ViewBag.NNTs = await db.MstNNTs.AsNoTracking().OrderBy(n => n.MST).ToListAsync();
        ViewBag.StartCount = res.PageIndex * res.PageSize;
        return View("InvoiceOut", res);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateInvoiceOut(
        [FromServices] ITurboBWave5Service w5,
        InvoiceInvoiceInput input, string specName, decimal qty, decimal unitPrice, decimal vatRate)
    {
        var res = await w5.CreateInvoiceInputAsync(new InvoiceInputCreateDto
        {
            Invoice = input,
            Details = new List<InvoiceInvoiceInputDtl>
            {
                new()
                {
                    SpecCode = string.IsNullOrWhiteSpace(specName) ? "HH01" : specName.Trim(),
                    SpecName = string.IsNullOrWhiteSpace(specName) ? "Hàng hóa dịch vụ đầu vào" : specName.Trim(),
                    Qty = qty <= 0 ? 1 : qty,
                    UnitPrice = unitPrice,
                    VATRate = vatRate
                }
            }
        }, "web");
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = $"Đã ghi nhận hóa đơn đầu vào '{res.Data.Invoice.InvoiceCode}' (Tổng: {res.Data.Invoice.TotalValPmt:N0} đ).";
        return RedirectToAction(nameof(InvoiceOut));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteInvoiceOut([FromServices] ITurboBWave5Service w5, int id)
    {
        var res = await w5.DeleteInvoiceInputAsync(id);
        if (!res.Ok) TempData["Error"] = $"{res.Error} ({res.ErrorCode})";
        else TempData["Success"] = "Đã xóa hóa đơn đầu vào.";
        return RedirectToAction(nameof(InvoiceOut));
    }
}

// ── 12. Views/Mst_NNT/ListNNT.cshtml ──────────────────────────────────────────
public partial class Mst_NNTController
{
    [HttpGet]
    public async Task<IActionResult> ListNNT(
        [FromServices] ITurboBWave5Service w5,
        string? dlcode, string? mst, string? nntfullname,
        string? contactemail, string? contactphone, string? flagactive,
        int RecordCount = 10, int page = 0)
    {
        var filter = new MstNntListFilter
        {
            DLCode = dlcode,
            MST = mst,
            NNTFullName = nntfullname,
            ContactEmail = contactemail,
            ContactPhone = contactphone,
            FlagActive = flagactive,
            Page = page,
            RecordCount = RecordCount
        };
        var res = await w5.SearchNNTsAdminAsync(filter);
        ViewBag.Filter = filter;
        ViewBag.Dealers = await w5.ListDealersAsync();
        ViewBag.StartCount = res.PageIndex * res.PageSize;
        return View("ListNNT", res);
    }

    [HttpGet]
    public async Task<IActionResult> ExportListNNT(
        [FromServices] ITurboBWave5Service w5,
        string? dlcode, string? mst, string? nntfullname,
        string? contactemail, string? contactphone, string? flagactive)
    {
        var res = await w5.SearchNNTsAdminAsync(new MstNntListFilter
        {
            DLCode = dlcode,
            MST = mst,
            NNTFullName = nntfullname,
            ContactEmail = contactemail,
            ContactPhone = contactphone,
            FlagActive = flagactive,
            Page = 0,
            RecordCount = 5000
        });
        var sb = new StringBuilder();
        sb.AppendLine("STT,MST,NNTFullName,DLCode,ContactName,ContactEmail,ContactPhone,FlagActive");
        int i = 1;
        foreach (var x in res.Items)
        {
            sb.AppendLine($"{i++},\"{x.MST}\",\"{x.NNTFullName?.Replace("\"", "\"\"")}\",\"{x.DLCode}\",\"{x.ContactName}\",\"{x.ContactEmail}\",\"{x.ContactPhone ?? x.NNTMobile}\",\"{x.FlagActive}\"");
        }
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray(), "text/csv; charset=utf-8", "ListNNT.csv");
    }
}
