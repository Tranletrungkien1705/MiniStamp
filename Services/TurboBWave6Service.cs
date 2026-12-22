using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ═════════════════════════════════════════════════════════════════════════════
// MiniStamp Turbo-B Wave 6 — Service & DTOs (12 màn hình 1:1 từ GenEngine V10)
// Không dùng mã lỗi bịa: toàn bộ ErrorCode lấy trực tiếp từ Error.idN.TVAN.cs / Error.DMS.Chain.cs.
// ═════════════════════════════════════════════════════════════════════════════

public class ChangePasswordCheckOldRequest
{
    public string UserCode { get; set; } = "";
    public string OldPassword { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmPassword { get; set; } = "";
}

public class SaveObjectGroupsRequest
{
    public string ObjectCode { get; set; } = "";
    public List<string> GroupCodes { get; set; } = new();
    public List<string>? VisibleGroupCodes { get; set; }
    public bool Scoped { get; set; }
}

public class CheckOrderStatusRequest
{
    public string? OrderNo { get; set; }
    public string? MST { get; set; }
}

public class BuyLicenseItem
{
    public string PackageCode { get; set; } = "";
    public string PackageName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int QtyLicensePerUnit { get; set; }
    public int Qty { get; set; }
}

public class BuyLicenseRequest
{
    public string MST { get; set; } = "";
    public string? NetworkID { get; set; }
    public List<BuyLicenseItem> Items { get; set; } = new();
}

public class TempInvoicePatch
{
    public string? TInvoiceName { get; set; }
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceType { get; set; }
    public string? EffDateStart { get; set; }
    public string? EffDateEnd { get; set; }
    public string? StartInvoiceNo { get; set; }
    public string? EndInvoiceNo { get; set; }
    public string? TInvoiceStatus { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public class RptSvInvoiceSummary01Patch
{
    public string? NNTFullName { get; set; }
    public string? NNTAddress { get; set; }
    public decimal? TotalIssued { get; set; }
    public string? InvoiceNoFrom { get; set; }
    public string? InvoiceNoTo { get; set; }
    public decimal? InvoiceTotal { get; set; }
    public decimal? TotalUsed { get; set; }
    public decimal? TotalDel { get; set; }
    public string? ListInvoiceNoDel { get; set; }
}

public class InvoiceViewData
{
    public InvoiceInvoice Invoice { get; set; } = new();
    public List<InvoiceInvoiceDtl> Details { get; set; } = new();
    public List<List<InvoiceInvoiceDtl>> Pages { get; set; } = new();
    public InvoiceTempInvoice? TempInvoice { get; set; }
    public MstNNT? Nnt { get; set; }
    public decimal TienHHKhongChiuThue { get; set; }
    public decimal TienHHThueSuat0 { get; set; }
    public decimal TienHHThueSuat5 { get; set; }
    public decimal TienHHThueSuat10 { get; set; }
    public decimal TienThueKhongChiuThue { get; set; }
    public decimal TienThueThueSuat0 { get; set; }
    public decimal TienThueThueSuat5 { get; set; }
    public decimal TienThueThueSuat10 { get; set; }
    public decimal TongTienChuaThue { get; set; }
    public decimal TongTienThue { get; set; }
    public decimal TongTienCoThue { get; set; }
    public string SoTienBangChu { get; set; } = "";
}

public class LicenseDashboardData
{
    public List<InvoiceLicense> Licenses { get; set; } = new();
    public decimal TotalQty { get; set; }
    public decimal TotalQtyIssued { get; set; }
    public decimal TotalQtyUsed { get; set; }
    public decimal TotalQtyRemain { get; set; }
    public List<InvoiceTempInvoice> TempInvoices { get; set; } = new();
    public int ItemCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int PageCount { get; set; }
}

public class GenNetworkResult
{
    public InosLicOrder Order { get; set; } = new();
    public MstNetwork? Network { get; set; }
    public bool NetworkGenerated { get; set; }
    public string? RedirectUrl { get; set; }
}

public interface ITurboBWave6Service
{
    Task<BizResult<InvoiceViewData>> GetInvoiceViewAsync(string? invoiceCode, bool requireIfSpecified = true);
    Task<(List<InvoiceInvoice> Items, int Total)> SearchInvoicesAsync(string? invoiceCode, string? mst, string? customerName, string? status, string? fromDate, string? toDate, int page, int pageSize);
    Task<BizResult<InvoiceInvoice>> IssueInvoiceAsync(string invoiceCode, string? serialNumberCa, string actor);
    Task<(List<MstCustomerNNT> Items, int Total)> SearchCustomerNntsAsync(string? customerMst, string? phone, string? code, string? name, int page, int pageSize);
    Task<BizResult<GenNetworkResult>> CheckOrderStatusAndGenNetworkAsync(CheckOrderStatusRequest req, string actor);
    Task<BizResult<SysUser>> ChangePasswordCheckOldAsync(ChangePasswordCheckOldRequest req, string actor);
    Task<BizResult<(SysObject Obj, List<SysAccess> Accesses, List<SysGroup> AllGroups)>> GetAccessDetailDataAsync(string objectCode);
    Task<BizResult<List<SysAccess>>> SaveAccessGroupsForObjectAsync(SaveObjectGroupsRequest req, string actor);
    Task<List<InvoiceTempGroup>> ListAllTempGroupsAsync(string? keyword, string? vatType);
    Task<BizResult<bool>> DeleteTempGroupAsync(string invoiceTGroupCode);
    Task<List<RptSvRptInvoiceSummary01>> GetInvoiceSummary01Async(string? fromDate, string? toDate, string? mst);
    Task<BizResult<RptSvRptInvoiceSummary01>> CreateInvoiceSummary01Async(RptSvRptInvoiceSummary01 item, string actor);
    Task<BizResult<RptSvRptInvoiceSummary01>> UpdateInvoiceSummary01Async(int id, RptSvInvoiceSummary01Patch patch, string actor);
    Task<List<RptInvoiceInvoiceResultUsed>> GetResultUsedAsync(string? mst, string? invoiceType, string? formNo, string? sign, string? fromDate, string? toDate);
    Task<BizResult<RptInvoiceInvoiceResultUsed>> CreateResultUsedAsync(RptInvoiceInvoiceResultUsed item, string actor);
    Task<string> ExportResultUsedXmlAsync(string? mst, string? invoiceType, string? formNo, string? sign, string? fromDate, string? toDate, string kieuKy, string kyKk);
    Task<LicenseDashboardData> GetLicenseDashboardAsync(string? mst, string? fromDate, string? toDate, int page, int pageSize);
    Task<BizResult<(InosLicOrder Order, InvoiceLicense License)>> BuyLicensePackageAsync(BuyLicenseRequest req, string actor);
    Task<BizResult<InvoiceTempInvoice>> CreateTempInvoiceAsync(InvoiceTempInvoice item, string actor);
    Task<BizResult<InvoiceTempInvoice>> UpdateTempInvoiceAsync(string tInvoiceCode, TempInvoicePatch patch, string actor);
}

public class TurboBWave6Service(AppDbContext db) : ITurboBWave6Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static BizResult<T> Fail<T>(string code, string msg, int status = 400) => new(false, status, code, msg, default);

    private static string HashPassword(string raw)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    // ── 1, 2, 3. ViewInvoice, ViewInvoice1VAT, ViewInvoiceMultiPage ──────────
    public async Task<BizResult<InvoiceViewData>> GetInvoiceViewAsync(string? invoiceCode, bool requireIfSpecified = true)
    {
        InvoiceInvoice? inv = null;
        if (!string.IsNullOrWhiteSpace(invoiceCode))
        {
            var code = invoiceCode.Trim();
            inv = await db.InvoiceInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.InvoiceCode == code);
            if (inv == null && requireIfSpecified)
                return Fail<InvoiceViewData>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{code}'.", 404);
        }
        inv ??= await db.InvoiceInvoices.AsNoTracking().OrderByDescending(x => x.Id).FirstOrDefaultAsync()
            ?? new InvoiceInvoice
            {
                InvoiceCode = "DEMO-1VAT",
                MST = "0106881234",
                FormNo = "01GTKT0/001",
                Sign = "LT/26E",
                InvoiceNo = "0000001",
                InvoiceDateUTC = DateTime.Today.ToString("yyyy-MM-dd"),
                PaymentMethodCode = "TM/CK",
                mpm_PaymentMethodName = "Tiền mặt / Chuyển khoản",
                NNTFullName = "CÔNG TY CỔ PHẦN SUPE PHỐT PHÁT VÀ HÓA CHẤT LÂM THAO",
                NNTFullAdress = "Khu 9, Thị trấn Lâm Thao, Phú Thọ",
                CustomerNNTName = "Khách hàng mẫu 1VAT",
                CustomerMST = "0101234567"
            };

        var details = await db.InvoiceInvoiceDtls.AsNoTracking()
            .Where(d => d.InvoiceCode == inv.InvoiceCode)
            .OrderBy(d => d.Idx)
            .ToListAsync();

        var tempInv = !string.IsNullOrWhiteSpace(inv.TInvoiceCode)
            ? await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(t => t.TInvoiceCode == inv.TInvoiceCode)
            : await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(t => t.MST == inv.MST);

        var nnt = !string.IsNullOrWhiteSpace(inv.MST)
            ? await db.MstNNTs.AsNoTracking().FirstOrDefaultAsync(n => n.MST == inv.MST)
            : null;

        // Tính tổng tiền theo từng nhóm thuế suất (phía client để tránh SumAsync decimal trên SQLite)
        var data = new InvoiceViewData
        {
            Invoice = inv,
            Details = details,
            TempInvoice = tempInv,
            Nnt = nnt,
            TienHHKhongChiuThue = details.Where(d => d.VATRate < 0).Sum(d => d.ValInvoice),
            TienHHThueSuat0 = details.Where(d => d.VATRate == 0).Sum(d => d.ValInvoice),
            TienHHThueSuat5 = details.Where(d => d.VATRate == 5).Sum(d => d.ValInvoice),
            TienHHThueSuat10 = details.Where(d => d.VATRate == 10).Sum(d => d.ValInvoice),
            TienThueKhongChiuThue = details.Where(d => d.VATRate < 0).Sum(d => d.ValTax),
            TienThueThueSuat0 = details.Where(d => d.VATRate == 0).Sum(d => d.ValTax),
            TienThueThueSuat5 = details.Where(d => d.VATRate == 5).Sum(d => d.ValTax),
            TienThueThueSuat10 = details.Where(d => d.VATRate == 10).Sum(d => d.ValTax),
        };
        data.TongTienChuaThue = details.Count > 0 ? details.Sum(d => d.ValInvoice) : inv.TotalValInvoice;
        data.TongTienThue = details.Count > 0 ? details.Sum(d => d.ValTax) : inv.TotalValVAT;
        data.TongTienCoThue = details.Count > 0 ? (data.TongTienChuaThue + data.TongTienThue) : inv.TotalValPmt;
        data.SoTienBangChu = DocTienBangChu(data.TongTienCoThue);

        // Phân trang chi tiết cho ViewInvoiceMultiPage (trang đầu 10 dòng, các trang sau tối đa 18 dòng)
        if (details.Count == 0)
        {
            data.Pages.Add(new List<InvoiceInvoiceDtl>());
        }
        else
        {
            const int firstPageSize = 10;
            const int nextPageSize = 18;
            data.Pages.Add(details.Take(firstPageSize).ToList());
            for (int offset = firstPageSize; offset < details.Count; offset += nextPageSize)
                data.Pages.Add(details.Skip(offset).Take(nextPageSize).ToList());
        }

        return BizResult<InvoiceViewData>.Success(data);
    }

    // ── 9. Invoice_Invoice/Search ────────────────────────────────────────────
    public async Task<(List<InvoiceInvoice> Items, int Total)> SearchInvoicesAsync(
        string? invoiceCode, string? mst, string? customerName, string? status, string? fromDate, string? toDate, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.InvoiceInvoices.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(invoiceCode))
        {
            var p = $"%{invoiceCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceCode, p) || (x.InvoiceNo != null && EF.Functions.Like(x.InvoiceNo, p)));
        }
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            q = q.Where(x => x.MST == m || x.CustomerMST == m);
        }
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var p = $"%{customerName.Trim()}%";
            q = q.Where(x => x.CustomerNNTName != null && EF.Functions.Like(x.CustomerNNTName, p));
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            q = q.Where(x => x.InvoiceStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(x => x.InvoiceDateUTC != null && string.Compare(x.InvoiceDateUTC, td) <= 0);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    public async Task<BizResult<InvoiceInvoice>> IssueInvoiceAsync(string invoiceCode, string? serialNumberCa, string actor)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_SaveX_InvalidInvoiceCode", "Mã hóa đơn không được trống.", 400);

        var code = invoiceCode.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var inv = await db.InvoiceInvoices.FirstOrDefaultAsync(x => x.InvoiceCode == code);
            if (inv == null)
                return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_CheckDB_InvoiceNotFound", $"Không tìm thấy hóa đơn '{code}'.", 404);
            if (string.Equals(inv.InvoiceStatus, "CANCEL", StringComparison.OrdinalIgnoreCase)
                || string.Equals(inv.InvoiceStatus, "ISSUED", StringComparison.OrdinalIgnoreCase))
                return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_SaveX_StatusNotMatched", "Chỉ hóa đơn chưa phát hành (không phải ISSUED/CANCEL) mới được phát hành.", 400);

            if (string.IsNullOrWhiteSpace(inv.InvoiceNo))
            {
                var existingCount = await db.InvoiceInvoices.CountAsync(x => x.MST == inv.MST && x.InvoiceNo != null && x.InvoiceNo != "");
                inv.InvoiceNo = (existingCount + 1).ToString("D7");
            }

            var now = NowUtc();
            inv.InvoiceStatus = "ISSUED";
            inv.InvoiceNoDTimeUTC ??= now;
            inv.InvoiceNoBy ??= actor;
            inv.SignDTimeUTC = now;
            inv.SignBy = string.IsNullOrWhiteSpace(serialNumberCa) ? actor : $"{actor} (CA:{serialNumberCa.Trim()})";
            inv.IssuedDTimeUTC = now;
            inv.IssuedBy = actor;
            inv.InvoicePDFFilePath = string.IsNullOrWhiteSpace(inv.InvoicePDFFilePath)
                ? $"/files/invoices/{inv.InvoiceCode}.pdf"
                : inv.InvoicePDFFilePath;
            inv.LUDTimeUTC = now;
            inv.LUBy = actor;
            inv.LogLUDTimeUTC = now;
            inv.LogLUBy = actor;

            if (!string.IsNullOrWhiteSpace(inv.TInvoiceCode))
            {
                var tpl = await db.InvoiceTempInvoices.FirstOrDefaultAsync(t => t.TInvoiceCode == inv.TInvoiceCode);
                if (tpl != null)
                {
                    tpl.QtyUsed += 1;
                    tpl.LogLUDTimeUTC = now;
                    tpl.LogLUBy = actor;
                }
            }

            var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(l => l.MST == inv.MST);
            if (lic != null)
            {
                lic.TotalQtyUsed += 1;
                lic.Qty = Math.Max(0, lic.TotalQty - lic.TotalQtyUsed);
                lic.LogLUDTimeUTC = now;
                lic.LogLUBy = actor;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<InvoiceInvoice>.Success(inv);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<InvoiceInvoice>("ErridNTVAN.Invoice_Invoice_SaveX", ex.Message, 400);
        }
    }

    // ── 8. Invoice_Invoice/SearchCustomer ────────────────────────────────────
    public async Task<(List<MstCustomerNNT> Items, int Total)> SearchCustomerNntsAsync(
        string? customerMst, string? phone, string? code, string? name, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.MstCustomerNNTs.AsNoTracking().Where(c => c.FlagActive == "1");

        if (!string.IsNullOrWhiteSpace(customerMst))
        {
            var m = customerMst.Trim();
            q = q.Where(c => c.CustomerMST == m);
        }
        if (!string.IsNullOrWhiteSpace(phone))
        {
            var p = $"%{phone.Trim()}%";
            q = q.Where(c => c.CustomerNNTPhone != null && EF.Functions.Like(c.CustomerNNTPhone, p));
        }
        if (!string.IsNullOrWhiteSpace(code))
        {
            var p = $"%{code.Trim()}%";
            q = q.Where(c => EF.Functions.Like(c.CustomerNNTCode, p));
        }
        if (!string.IsNullOrWhiteSpace(name))
        {
            var p = $"%{name.Trim()}%";
            q = q.Where(c => EF.Functions.Like(c.CustomerNNTName, p));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(c => c.CustomerNNTName).Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return (items, total);
    }

    // ── 4. Register/ShowPopupGenNetwork & CheckOrderStatus ───────────────────
    public async Task<BizResult<GenNetworkResult>> CheckOrderStatusAndGenNetworkAsync(CheckOrderStatusRequest req, string actor)
    {
        InosLicOrder? order = null;
        if (!string.IsNullOrWhiteSpace(req.OrderNo))
        {
            var ono = req.OrderNo.Trim();
            order = await db.InosLicOrders.FirstOrDefaultAsync(o => o.OrderNo == ono);
        }
        else if (!string.IsNullOrWhiteSpace(req.MST))
        {
            var mst = req.MST.Trim();
            order = await db.InosLicOrders.OrderByDescending(o => o.Id).FirstOrDefaultAsync(o => o.MST == mst);
        }
        else
        {
            order = await db.InosLicOrders.OrderByDescending(o => o.Id).FirstOrDefaultAsync();
        }

        if (order == null)
            return Fail<GenNetworkResult>("ErridNTVAN.Mst_NNT_CheckDB_NNTNotFound", "Không tìm thấy đơn hàng đăng ký khởi tạo hệ thống.", 404);

        var status = (order.PaymentStatus ?? "").Trim().ToUpperInvariant();
        if (status is not ("APPROVED" or "PAID"))
        {
            return BizResult<GenNetworkResult>.Success(new GenNetworkResult
            {
                Order = order,
                Network = null,
                NetworkGenerated = false,
                RedirectUrl = null
            });
        }

        var mstTarget = !string.IsNullOrWhiteSpace(order.MST) ? order.MST!.Trim() : (req.MST?.Trim() ?? "");
        if (string.IsNullOrWhiteSpace(mstTarget))
            return Fail<GenNetworkResult>("ErridNTVAN.MstSv_Mst_Network_Create_InvalidNetworkID", "Thiếu mã số thuế để khởi tạo Network.", 400);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var netId = !string.IsNullOrWhiteSpace(order.NetworkID) ? order.NetworkID!.Trim() : $"NW_{mstTarget}";
            var network = await db.MstNetworks.FirstOrDefaultAsync(n => n.NetworkID == netId || n.MST == mstTarget);
            var generated = false;
            if (network == null)
            {
                network = new MstNetwork
                {
                    NetworkID = netId,
                    NetworkName = $"Network {mstTarget}",
                    MST = mstTarget,
                    SolutionCode = "GENENGINE",
                    FlagActive = "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.MstNetworks.Add(network);
                generated = true;
            }
            else if (network.FlagActive != "1")
            {
                network.FlagActive = "1";
                network.LogLUDTimeUTC = now;
                network.LogLUBy = actor;
            }

            order.NetworkID = network.NetworkID;
            order.ApproveDTimeUTC ??= now;

            var nnt = await db.MstNNTs.FirstOrDefaultAsync(n => n.MST == mstTarget);
            if (nnt != null)
            {
                nnt.NetworkID = network.NetworkID;
                nnt.RegisterStatus = "ACTIVE";
                nnt.FlagActive = "1";
                nnt.LogLUDTimeUTC = now;
                nnt.LogLUBy = actor;
            }

            var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(l => l.MST == mstTarget);
            if (lic == null)
            {
                db.InvoiceLicenses.Add(new InvoiceLicense
                {
                    MST = mstTarget,
                    NetworkID = network.NetworkID,
                    TotalQty = Math.Max(200, order.Qty * 200),
                    TotalQtyIssued = 0,
                    TotalQtyUsed = 0,
                    Qty = Math.Max(200, order.Qty * 200),
                    FlagActive = "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<GenNetworkResult>.Success(new GenNetworkResult
            {
                Order = order,
                Network = network,
                NetworkGenerated = generated,
                RedirectUrl = "/Account/Login"
            });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<GenNetworkResult>("ErridNTVAN.MstSv_Mst_Network_Create", ex.Message, 400);
        }
    }

    // ── 5. Sys_User/ShowPopupChangePasswordCheckOld ──────────────────────────
    public async Task<BizResult<SysUser>> ChangePasswordCheckOldAsync(ChangePasswordCheckOldRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.UserCode))
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", "Mã người dùng trống!", 400);

        var passNew = (req.NewPassword ?? "").Trim();
        var confPass = (req.ConfirmPassword ?? "").Trim();
        if (passNew.Length < 6 || passNew != confPass)
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordNew", "Mật khẩu mới phải >= 6 ký tự và trùng khớp xác nhận.", 400);

        var uc = req.UserCode.Trim();
        var user = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == uc);
        if (user == null)
            return Fail<SysUser>("ErridNTVAN.Sys_User_CheckDB_UserCodeNotFound", $"Mã người dùng '{uc}' không có trong hệ thống!", 404);

        var oldRaw = req.OldPassword ?? "";
        var oldHash = HashPassword(oldRaw);
        var stored = user.UserPassword ?? "";
        var matched = !string.IsNullOrEmpty(oldRaw) &&
            ((!stored.StartsWith("SHA256:", StringComparison.Ordinal) && !(stored.Length == 64 && stored.All(Uri.IsHexDigit)) && string.Equals(stored, oldRaw, StringComparison.Ordinal)) ||
             string.Equals(stored, oldHash, StringComparison.OrdinalIgnoreCase));
        if (!matched)
            return Fail<SysUser>("ErridNTVAN.Sys_User_ChangePassword_InvalidPasswordOld", "Mật khẩu cũ không đúng!", 400);

        user.UserPassword = HashPassword(passNew);
        user.LogLUDTimeUTC = NowUtc();
        user.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<SysUser>.Success(user);
    }

    // ── 6. Sys_Access/ShowDetailData ─────────────────────────────────────────
    public async Task<BizResult<(SysObject Obj, List<SysAccess> Accesses, List<SysGroup> AllGroups)>> GetAccessDetailDataAsync(string objectCode)
    {
        if (string.IsNullOrWhiteSpace(objectCode))
            return Fail<(SysObject, List<SysAccess>, List<SysGroup>)>("ErridNTVAN.Sys_Access_Save_InputTblDtlNotFound", "Thiếu mã đối tượng phân quyền.", 400);

        var oc = objectCode.Trim();
        var obj = await db.SysObjects.AsNoTracking().FirstOrDefaultAsync(o => o.ObjectCode == oc);
        if (obj == null)
            return Fail<(SysObject, List<SysAccess>, List<SysGroup>)>("ErridNTVAN.Sys_Access_Save_InputTblDtlNotFound", $"Không tìm thấy đối tượng '{oc}'.", 404);

        var accesses = await db.SysAccesses.AsNoTracking()
            .Where(a => a.ObjectCode == oc)
            .OrderBy(a => a.GroupCode)
            .ToListAsync();
        var groups = await db.SysGroups.AsNoTracking()
            .OrderBy(g => g.GroupCode)
            .ToListAsync();

        return BizResult<(SysObject, List<SysAccess>, List<SysGroup>)>.Success((obj, accesses, groups));
    }

    public async Task<BizResult<List<SysAccess>>> SaveAccessGroupsForObjectAsync(SaveObjectGroupsRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.ObjectCode))
            return Fail<List<SysAccess>>("ErridNTVAN.Sys_Access_Save_InputTblDtlNotFound", "Mã đối tượng không được trống.", 400);

        var oc = req.ObjectCode.Trim();
        var obj = await db.SysObjects.AsNoTracking().FirstOrDefaultAsync(o => o.ObjectCode == oc);
        if (obj == null)
            return Fail<List<SysAccess>>("ErridNTVAN.Sys_Access_Save_InputTblDtlNotFound", $"Không tìm thấy đối tượng '{oc}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var desired = req.GroupCodes
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Select(g => g.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var validGroups = await db.SysGroups.AsNoTracking().Select(g => g.GroupCode).ToListAsync();
            var validSet = validGroups.ToHashSet(StringComparer.OrdinalIgnoreCase);
            desired.IntersectWith(validSet);

            var existing = await db.SysAccesses.Where(a => a.ObjectCode == oc).ToListAsync();
            var scopeSet = req.Scoped || req.VisibleGroupCodes != null
                ? (req.VisibleGroupCodes ?? new List<string>()).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase)
                : null;
            if (req.Scoped && (scopeSet == null || scopeSet.Count == 0))
            {
                await tx.RollbackAsync();
                return Fail<List<SysAccess>>("ErridNTVAN.Sys_Access_Save_InputTblDtlNotFound", "Không có nhóm hiển thị trong phạm vi lọc để lưu.", 400);
            }

            foreach (var exRow in existing)
            {
                if (scopeSet != null && !scopeSet.Contains(exRow.GroupCode)) continue;
                if (!desired.Contains(exRow.GroupCode))
                    db.SysAccesses.Remove(exRow);
            }

            var now = NowUtc();
            var existingCodes = existing.Select(x => x.GroupCode).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var gc in desired)
            {
                if (existingCodes.Contains(gc)) continue;
                db.SysAccesses.Add(new SysAccess
                {
                    GroupCode = gc,
                    ObjectCode = obj.ObjectCode,
                    so_ObjectCode = obj.ObjectCode,
                    so_ObjectName = obj.ObjectName,
                    so_ServiceCode = obj.ServiceCode,
                    so_ObjectType = obj.ObjectType,
                    so_FlagExecModal = obj.FlagExecModal,
                    so_FlagActive = obj.FlagActive,
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            var result = await db.SysAccesses.AsNoTracking().Where(a => a.ObjectCode == oc).OrderBy(a => a.GroupCode).ToListAsync();
            return BizResult<List<SysAccess>>.Success(result);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<List<SysAccess>>("ErridNTVAN.Sys_Access_Save", ex.Message, 400);
        }
    }

    // ── 7. InvoiceTempGroup/ShowAllInvoiceTempGroup ──────────────────────────
    public async Task<List<InvoiceTempGroup>> ListAllTempGroupsAsync(string? keyword, string? vatType)
    {
        var q = db.InvoiceTempGroups.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var p = $"%{keyword.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.InvoiceTGroupCode, p) || EF.Functions.Like(x.InvoiceTGroupName, p) || EF.Functions.Like(x.MST, p));
        }
        if (!string.IsNullOrWhiteSpace(vatType))
        {
            var vt = vatType.Trim();
            q = q.Where(x => x.VATType == vt);
        }
        return await q.OrderBy(x => x.InvoiceTGroupName).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<bool>> DeleteTempGroupAsync(string invoiceTGroupCode)
    {
        if (string.IsNullOrWhiteSpace(invoiceTGroupCode))
            return Fail<bool>("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", "Chưa chọn bản ghi cần xóa!", 400);

        var code = invoiceTGroupCode.Trim();
        var grp = await db.InvoiceTempGroups.FirstOrDefaultAsync(x => x.InvoiceTGroupCode == code);
        if (grp == null)
            return Fail<bool>("ErridNTVAN.Invoice_TempGroup_CheckDB_InvoiceTGroupCodeNotFound", $"Không tìm thấy loại mẫu '{code}'.", 404);

        var inUse = await db.InvoiceTempInvoices.AnyAsync(t => t.InvoiceTGroupCode == code);
        if (inUse)
            return Fail<bool>("ErridNTVAN.Invoice_TempGroup_Delete", $"Loại mẫu '{code}' đang được sử dụng bởi mẫu hóa đơn.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var fields = await db.InvoiceTempGroupFields.Where(f => f.InvoiceTGroupCode == code).ToListAsync();
            db.InvoiceTempGroupFields.RemoveRange(fields);
            db.InvoiceTempGroups.Remove(grp);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<bool>.Success(true);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<bool>("ErridNTVAN.Invoice_TempGroup_Delete", ex.Message, 400);
        }
    }

    // ── 10. Report/RptSv_Rpt_InvoiceSummary_01 ───────────────────────────────
    public async Task<List<RptSvRptInvoiceSummary01>> GetInvoiceSummary01Async(string? fromDate, string? toDate, string? mst)
    {
        var q = db.RptSvRptInvoiceSummary01s.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            var fdMonth = fd.Length >= 7 ? fd[..7] : fd;
            q = q.Where(x => string.Compare(x.Month, fdMonth) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            var tdMonth = td.Length >= 7 ? td[..7] : td;
            q = q.Where(x => string.Compare(x.Month, tdMonth) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            q = q.Where(x => x.MST == m);
        }
        return await q.OrderByDescending(x => x.Month).ThenBy(x => x.MST).ThenBy(x => x.FormNo).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<RptSvRptInvoiceSummary01>> CreateInvoiceSummary01Async(RptSvRptInvoiceSummary01 item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.Month))
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_Add_InvalidMonth", "Tháng báo cáo không hợp lệ.", 400);
        if (string.IsNullOrWhiteSpace(item.MST))
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_Add_InvalidMST", "Mã số thuế không hợp lệ.", 400);
        if (string.IsNullOrWhiteSpace(item.FormNo))
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_Add_InvalidFormNo", "Mẫu số hóa đơn không hợp lệ.", 400);
        if (string.IsNullOrWhiteSpace(item.Sign))
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_Add_InvalidSign", "Ký hiệu hóa đơn không hợp lệ.", 400);

        item.Month = item.Month.Trim();
        item.MST = item.MST.Trim();
        item.FormNo = item.FormNo.Trim();
        item.Sign = item.Sign.Trim();

        var exists = await db.RptSvRptInvoiceSummary01s.AnyAsync(x =>
            x.Month == item.Month && x.MST == item.MST && x.FormNo == item.FormNo && x.Sign == item.Sign);
        if (exists)
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_CheckDB_MonthExist", "Bản ghi tổng hợp tháng này đã tồn tại.", 409);

        item.LogLUDTimeUTC = NowUtc();
        item.LogLUBy = actor;
        db.RptSvRptInvoiceSummary01s.Add(item);
        await db.SaveChangesAsync();
        return BizResult<RptSvRptInvoiceSummary01>.Success(item);
    }

    public async Task<BizResult<RptSvRptInvoiceSummary01>> UpdateInvoiceSummary01Async(int id, RptSvInvoiceSummary01Patch patch, string actor)
    {
        var row = await db.RptSvRptInvoiceSummary01s.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return Fail<RptSvRptInvoiceSummary01>("ErridNTVAN.RptSv_Rpt_InvoiceSummary_01_CheckDB_MonthNotFound", $"Không tìm thấy dòng báo cáo #{id}.", 404);

        if (patch.NNTFullName != null) row.NNTFullName = patch.NNTFullName.Trim();
        if (patch.NNTAddress != null) row.NNTAddress = patch.NNTAddress.Trim();
        if (patch.TotalIssued.HasValue) row.TotalIssued = patch.TotalIssued.Value;
        if (patch.InvoiceNoFrom != null) row.InvoiceNoFrom = patch.InvoiceNoFrom.Trim();
        if (patch.InvoiceNoTo != null) row.InvoiceNoTo = patch.InvoiceNoTo.Trim();
        if (patch.InvoiceTotal.HasValue) row.InvoiceTotal = patch.InvoiceTotal.Value;
        if (patch.TotalUsed.HasValue) row.TotalUsed = patch.TotalUsed.Value;
        if (patch.TotalDel.HasValue) row.TotalDel = patch.TotalDel.Value;
        if (patch.ListInvoiceNoDel != null) row.ListInvoiceNoDel = patch.ListInvoiceNoDel.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<RptSvRptInvoiceSummary01>.Success(row);
    }

    // ── 11. Report/Rpt_InvoiceInvoice_ResultUsed ─────────────────────────────
    public async Task<List<RptInvoiceInvoiceResultUsed>> GetResultUsedAsync(
        string? mst, string? invoiceType, string? formNo, string? sign, string? fromDate, string? toDate)
    {
        var q = db.RptInvoiceInvoiceResultUseds.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            q = q.Where(x => x.MST == m);
        }
        if (!string.IsNullOrWhiteSpace(invoiceType))
        {
            var it = invoiceType.Trim();
            q = q.Where(x => x.InvoiceType == it);
        }
        if (!string.IsNullOrWhiteSpace(formNo))
        {
            var fn = formNo.Trim();
            q = q.Where(x => x.FormNo == fn);
        }
        if (!string.IsNullOrWhiteSpace(sign))
        {
            var sg = sign.Trim();
            q = q.Where(x => x.Sign == sg);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            q = q.Where(x => x.ReportDTimeTo == null || string.Compare(x.ReportDTimeTo, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim();
            q = q.Where(x => x.ReportDTimeFrom == null || string.Compare(x.ReportDTimeFrom, td) <= 0);
        }
        return await q.OrderBy(x => x.MST).ThenBy(x => x.FormNo).ThenBy(x => x.Sign).AsNoTracking().ToListAsync();
    }

    public async Task<BizResult<RptInvoiceInvoiceResultUsed>> CreateResultUsedAsync(RptInvoiceInvoiceResultUsed item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.TInvoiceCode) || string.IsNullOrWhiteSpace(item.MST)
            || string.IsNullOrWhiteSpace(item.FormNo) || string.IsNullOrWhiteSpace(item.Sign))
            return Fail<RptInvoiceInvoiceResultUsed>("ErridNTVAN.Rpt_InvoiceInvoice_ResultUsed", "Cần đủ MST, TInvoiceCode, FormNo, Sign.", 400);

        item.MST = item.MST.Trim();
        item.TInvoiceCode = item.TInvoiceCode.Trim();
        item.FormNo = item.FormNo.Trim();
        item.Sign = item.Sign.Trim();
        if (string.IsNullOrWhiteSpace(item.InvoiceType)) item.InvoiceType = "01GTKT";
        if (item.K3_EndPeriod_Remain == 0 && item.K1_TongSo > item.K2_Total)
            item.K3_EndPeriod_Remain = item.K1_TongSo - item.K2_Total;

        db.RptInvoiceInvoiceResultUseds.Add(item);
        await db.SaveChangesAsync();
        return BizResult<RptInvoiceInvoiceResultUsed>.Success(item);
    }

    public async Task<string> ExportResultUsedXmlAsync(
        string? mst, string? invoiceType, string? formNo, string? sign, string? fromDate, string? toDate, string kieuKy, string kyKk)
    {
        var list = await GetResultUsedAsync(mst, invoiceType, formNo, sign, fromDate, toDate);
        if (list.Count == 0) return "";
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.Append("<HSoThueDTu xmlns=\"http://kekhaithue.gdt.gov.vn/TKhaiThue\">");
        sb.Append("<HSoKhaiThue><TTinChung><TTinTKhai><TKhaiThue><maTKhai>BC26_AC</maTKhai>");
        sb.Append($"<KyKKhaiThue><kieuKy>{System.Security.SecurityElement.Escape(kieuKy)}</kieuKy>");
        sb.Append($"<kyKKhai>{System.Security.SecurityElement.Escape(kyKk)}</kyKKhai>");
        sb.Append($"<kyKKhaiTuNgay>{System.Security.SecurityElement.Escape(fromDate ?? "")}</kyKKhaiTuNgay>");
        sb.Append($"<kyKKhaiDenNgay>{System.Security.SecurityElement.Escape(toDate ?? "")}</kyKKhaiDenNgay>");
        sb.Append("</KyKKhaiThue></TKhaiThue></TTinTKhai>");
        sb.Append($"<NNT><mst>{System.Security.SecurityElement.Escape(mst ?? list[0].MST)}</mst></NNT>");
        sb.Append("</TTinChung><CTieuTKhaiChinh><ChiTiet>");
        int stt = 1;
        foreach (var r in list)
        {
            sb.Append($"<HoaDon stt=\"{stt++}\">");
            sb.Append($"<maLoaiHDon>{System.Security.SecurityElement.Escape(r.InvoiceType)}</maLoaiHDon>");
            sb.Append($"<tenLoaiHDon>{System.Security.SecurityElement.Escape(r.InvoiceTypeName ?? "")}</tenLoaiHDon>");
            sb.Append($"<mauSo>{System.Security.SecurityElement.Escape(r.FormNo)}</mauSo>");
            sb.Append($"<kyHieu>{System.Security.SecurityElement.Escape(r.Sign)}</kyHieu>");
            sb.Append($"<tongSo>{r.K1_TongSo:0.##}</tongSo><daSuDung>{r.K2_TotalUsed:0.##}</daSuDung><xoaBo>{r.K2_TotalDel:0.##}</xoaBo><tonCuoiKy>{r.K3_EndPeriod_Remain:0.##}</tonCuoiKy>");
            sb.Append("</HoaDon>");
        }
        sb.Append("</ChiTiet></CTieuTKhaiChinh></HSoKhaiThue></HSoThueDTu>");
        return sb.ToString();
    }

    // ── 12. Home/License ─────────────────────────────────────────────────────
    public async Task<LicenseDashboardData> GetLicenseDashboardAsync(string? mst, string? fromDate, string? toDate, int page, int pageSize)
    {
        page = Math.Max(0, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var licQuery = db.InvoiceLicenses.AsNoTracking().AsQueryable();
        var tplQuery = db.InvoiceTempInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(mst))
        {
            var m = mst.Trim();
            licQuery = licQuery.Where(x => x.MST == m);
            tplQuery = tplQuery.Where(x => x.MST == m);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var fd = fromDate.Trim();
            tplQuery = tplQuery.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, fd) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var td = toDate.Trim() + " 23:59:59";
            tplQuery = tplQuery.Where(x => x.CreateDTimeUTC != null && string.Compare(x.CreateDTimeUTC, td) <= 0);
        }

        var licenses = await licQuery.OrderBy(x => x.MST).AsNoTracking().ToListAsync();
        var itemCount = await tplQuery.CountAsync();
        var pageCount = Math.Max(1, (itemCount + pageSize - 1) / pageSize);
        var templates = await tplQuery.OrderByDescending(x => x.Id).Skip(page * pageSize).Take(pageSize).ToListAsync();

        var totalQty = licenses.Sum(x => x.TotalQty);
        var totalIssued = licenses.Sum(x => x.TotalQtyIssued);
        var totalUsed = licenses.Sum(x => x.TotalQtyUsed);
        return new LicenseDashboardData
        {
            Licenses = licenses,
            TotalQty = totalQty,
            TotalQtyIssued = totalIssued,
            TotalQtyUsed = totalUsed,
            TotalQtyRemain = Math.Max(0, totalQty - totalUsed),
            TempInvoices = templates,
            ItemCount = itemCount,
            PageIndex = page,
            PageSize = pageSize,
            PageCount = pageCount
        };
    }

    public async Task<BizResult<(InosLicOrder Order, InvoiceLicense License)>> BuyLicensePackageAsync(BuyLicenseRequest req, string actor)
    {
        if (string.IsNullOrWhiteSpace(req.MST))
            return Fail<(InosLicOrder, InvoiceLicense)>("ErridNTVAN.Mst_NNT_CheckDB_NNTNotFound", "Mã số thuế không được trống.", 400);

        var validItems = req.Items.Where(i => i.Qty > 0).ToList();
        if (validItems.Count == 0)
            return Fail<(InosLicOrder, InvoiceLicense)>("ErridNTVAN.Invoice_license_IncreaseQtyX_InvalidQty", "Số lượng gói license mua phải > 0.", 400);

        var totalAddedQty = validItems.Sum(i => Math.Max(1, i.QtyLicensePerUnit) * i.Qty);
        var totalCost = validItems.Sum(i => i.UnitPrice * i.Qty);
        if (totalAddedQty <= 0)
            return Fail<(InosLicOrder, InvoiceLicense)>("ErridNTVAN.Invoice_license_IncreaseQtyX_InvalidQty", "Số lượng hóa đơn cộng thêm phải > 0.", 400);

        var mst = req.MST.Trim();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = NowUtc();
            var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(l => l.MST == mst);
            if (lic == null)
            {
                lic = new InvoiceLicense
                {
                    MST = mst,
                    NetworkID = req.NetworkID ?? $"NW_{mst}",
                    TotalQty = totalAddedQty,
                    TotalQtyIssued = 0,
                    TotalQtyUsed = 0,
                    Qty = totalAddedQty,
                    FlagActive = "1",
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                };
                db.InvoiceLicenses.Add(lic);
            }
            else
            {
                lic.TotalQty += totalAddedQty;
                lic.Qty = Math.Max(0, lic.TotalQty - lic.TotalQtyUsed);
                lic.LogLUDTimeUTC = now;
                lic.LogLUBy = actor;
            }

            var order = new InosLicOrder
            {
                OrderNo = $"LIC-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
                PaymentCode = $"PAY-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                MST = mst,
                NetworkID = lic.NetworkID,
                PackageId = string.Join(",", validItems.Select(x => x.PackageCode)),
                PackageName = string.Join("; ", validItems.Select(x => $"{x.PackageName} x{x.Qty}")),
                PackagePrice = totalCost,
                Qty = validItems.Sum(x => x.Qty),
                TotalAmount = totalCost,
                TotalCost = totalCost,
                PaymentMethod = "VNPAY",
                PaymentStatus = "PAID",
                AgreeTerms = true,
                CreateUserId = actor,
                CreateDTimeUTC = now,
                ApproveDTimeUTC = now
            };
            db.InosLicOrders.Add(order);

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return BizResult<(InosLicOrder, InvoiceLicense)>.Success((order, lic));
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return Fail<(InosLicOrder, InvoiceLicense)>("ErridNTVAN.Invoice_license_IncreaseQty", ex.Message, 400);
        }
    }

    public async Task<BizResult<InvoiceTempInvoice>> CreateTempInvoiceAsync(InvoiceTempInvoice item, string actor)
    {
        if (string.IsNullOrWhiteSpace(item.TInvoiceCode))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidTInvoiceCode", "Mã mẫu hóa đơn không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.FormNo))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidFormNo", "Mẫu số hóa đơn không được trống.", 400);
        if (string.IsNullOrWhiteSpace(item.Sign))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_SaveX_InvalidSign", "Ký hiệu hóa đơn không được trống.", 400);

        item.TInvoiceCode = item.TInvoiceCode.Trim();
        item.MST = (item.MST ?? "").Trim();
        item.FormNo = item.FormNo.Trim();
        item.Sign = item.Sign.Trim();

        if (await db.InvoiceTempInvoices.AnyAsync(t => t.TInvoiceCode == item.TInvoiceCode))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceExist", $"Mẫu hóa đơn '{item.TInvoiceCode}' đã tồn tại.", 409);

        if (await db.InvoiceTempInvoices.AnyAsync(t => t.MST == item.MST && t.FormNo == item.FormNo && t.Sign == item.Sign))
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckFormNo_ExistFormNo", $"Mẫu số '{item.FormNo}' ký hiệu '{item.Sign}' đã tồn tại cho MST '{item.MST}'.", 409);

        var now = NowUtc();
        item.CreateDTimeUTC ??= now;
        item.CreateBy ??= actor;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = actor;
        item.FlagActive ??= "1";
        item.TInvoiceStatus ??= "PENDING";
        db.InvoiceTempInvoices.Add(item);
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempInvoice>.Success(item);
    }

    public async Task<BizResult<InvoiceTempInvoice>> UpdateTempInvoiceAsync(string tInvoiceCode, TempInvoicePatch patch, string actor)
    {
        var code = (tInvoiceCode ?? "").Trim();
        var item = await db.InvoiceTempInvoices.FirstOrDefaultAsync(t => t.TInvoiceCode == code);
        if (item == null)
            return Fail<InvoiceTempInvoice>("ErridNTVAN.Invoice_TempInvoice_CheckDB_TempInvoiceNotFound", $"Không tìm thấy mẫu hóa đơn '{code}'.", 404);

        if (patch.TInvoiceName != null) item.TInvoiceName = patch.TInvoiceName.Trim();
        if (patch.FormNo != null) item.FormNo = patch.FormNo.Trim();
        if (patch.Sign != null) item.Sign = patch.Sign.Trim();
        if (patch.InvoiceType != null) item.InvoiceType = patch.InvoiceType.Trim();
        if (patch.EffDateStart != null) item.EffDateStart = patch.EffDateStart.Trim();
        if (patch.EffDateEnd != null) item.EffDateEnd = patch.EffDateEnd.Trim();
        if (patch.StartInvoiceNo != null) item.StartInvoiceNo = patch.StartInvoiceNo.Trim();
        if (patch.EndInvoiceNo != null) item.EndInvoiceNo = patch.EndInvoiceNo.Trim();
        if (patch.TInvoiceStatus != null) item.TInvoiceStatus = patch.TInvoiceStatus.Trim();
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();

        var now = NowUtc();
        item.LUDTimeUTC = now;
        item.LUBy = actor;
        item.LogLUDTimeUTC = now;
        item.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<InvoiceTempInvoice>.Success(item);
    }

    // ── Đọc số tiền thành chữ tiếng Việt ──
    public static string DocTienBangChu(decimal amount)
    {
        long n = (long)Math.Round(Math.Abs(amount), 0, MidpointRounding.AwayFromZero);
        if (n == 0) return "Không đồng";
        string[] digits = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        string[] units = { "", " nghìn", " triệu", " tỷ", " nghìn tỷ" };

        string ReadThreeDigits(int val, bool full)
        {
            int tram = val / 100, chuc = (val % 100) / 10, donvi = val % 10;
            var sb = new StringBuilder();
            if (tram > 0 || full)
            {
                sb.Append(digits[tram]).Append(" trăm");
                if (chuc == 0 && donvi > 0) sb.Append(" linh");
            }
            if (chuc > 1)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(digits[chuc]).Append(" mươi");
                if (donvi == 1) sb.Append(" mốt");
                else if (donvi == 5) sb.Append(" lăm");
                else if (donvi > 0) sb.Append(' ').Append(digits[donvi]);
            }
            else if (chuc == 1)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append("mười");
                if (donvi == 5) sb.Append(" lăm");
                else if (donvi > 0) sb.Append(' ').Append(digits[donvi]);
            }
            else if (donvi > 0)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(digits[donvi]);
            }
            return sb.ToString();
        }

        var parts = new List<string>();
        int unitIdx = 0;
        while (n > 0 && unitIdx < units.Length)
        {
            int grp = (int)(n % 1000);
            n /= 1000;
            if (grp > 0)
                parts.Insert(0, ReadThreeDigits(grp, n > 0) + units[unitIdx]);
            unitIdx++;
        }
        var raw = string.Join(" ", parts).Trim();
        return char.ToUpperInvariant(raw[0]) + raw[1..] + " đồng";
    }
}
