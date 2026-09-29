using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Controllers;

// ═══════════════════════════════════════════════════════════════════════════════
// PORT 1:1 ba màn lõi của 2019.6.InBrandCloud (V21 — idn.Skycic.InBrand.Web)
//   1) Views/Inv_GenTimes/Index.cshtml            → GenTimesController
//   2) Views/Inv_InventoryBox/Index.cshtml+_Create → InventoryBoxController
//   3) Views/Inv_InventoryVerifiedID/Index.cshtml → VerifiedIdController
// Mặc định nguồn giữ nguyên: recordcount = 10 (BaseController.cs:125 PageSizeConfig = 10),
// và khi init == "init" thì KHÔNG truy vấn, chỉ đặt ngày mặc định
// = ngày 01 tháng hiện tại (Utils.cs:151-159 GetDateToSearch).
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng dùng chung cho ba màn port 1:1 từ InBrandCloud.</summary>
public static class InBrandConst
{
    /// <summary>Nguồn: BaseController.cs:125 <c>PageSizeConfig = 10</c>.</summary>
    public const int PageSizeConfig = 10;

    /// <summary>
    /// Nguồn: Utils.cs:151-159 <c>CUtils.GetDateToSearch</c> — ngày 01 của tháng hiện tại,
    /// format <c>yyyy-MM-dd</c> (KHÔNG phải "10 ngày trước" — dòng đó bị comment ở nguồn).
    /// </summary>
    public static string DateToSearch()
        => new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToString("yyyy-MM-dd");

    /// <summary>Nguồn: BaseController.cs:188-201 <c>Today</c> theo <c>DATE_TIME_FORMAT = "yyyy-MM-dd"</c>.</summary>
    public static string Today() => DateTime.Now.ToString("yyyy-MM-dd");

    // Tiền tố URL tem, nguồn đọc từ Web.config AppSettings
    // (Inv_InventoryVerifiedIDController.cs:73-75; Index.cshtml:35-38).
    public const string UrlProduct = "https://ministamp.local/p/";
    public const string UrlBox = "https://ministamp.local/b/";
    public const string UrlCarton = "https://ministamp.local/c/";
    public const string UrlPin = "https://ministamp.local/pin/";

    /// <summary>Ngày "từ" ở nguồn nối " 00:00:00" (Inv_GenTimesController.cs:203).</summary>
    public static DateTime? FromDate(string? s)
        => DateTime.TryParse(s, out var d) ? d.Date : null;

    /// <summary>Ngày "đến" ở nguồn nối " 23:59:59" (Inv_GenTimesController.cs:209).</summary>
    public static DateTime? ToDate(string? s)
        => DateTime.TryParse(s, out var d) ? d.Date.AddDays(1).AddSeconds(-1) : null;
}

/// <summary>
/// QUẢN LÝ SINH SỐ — port 1:1 <c>Views/Inv_GenTimes/Index.cshtml</c> (bảng <c>Inv_GenTimes</c>).
/// Nguồn controller: idn.Skycic.InBrand.Web/Controllers/Inv_GenTimesController.cs:19-98.
/// Quyền nguồn: <c>MENU_QL_SINH_SO</c> (:21) — xem ghi chú RBAC ở mục 5 báo cáo.
/// </summary>
public class GenTimesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? fromdate, string? todate,
        string init = "init", int page = 0, int recordcount = InBrandConst.PageSizeConfig)
    {
        var rows = new List<GenTimes>();
        int itemCount = 0, pageCount = 0;

        // Nguồn :42-88 — chỉ truy vấn khi init != "init"; lần vào đầu tiên chỉ đặt ngày mặc định.
        if (init != "init")
        {
            var q = db.GenTimes.AsQueryable();

            // Nguồn :201-212 strWhereClause_Inv_GenTimes — lọc theo LogLUDTimeUTC,
            // KHÔNG phải CreateDTimeUTC (bẫy: lưới cũng hiển thị LogLUDTimeUTC, :159).
            var f = InBrandConst.FromDate(fromdate);
            if (f != null) q = q.Where(x => x.LogLUDTimeUTC >= f);
            var t = InBrandConst.ToDate(todate);
            if (t != null) q = q.Where(x => x.LogLUDTimeUTC <= t);

            itemCount = await q.CountAsync();
            rows = await q.OrderByDescending(x => x.LogLUDTimeUTC)
                          .Skip(page * recordcount).Take(recordcount).ToListAsync();
            // Nguồn :78 — pageCount chia theo PageSizeConfig (không phải recordcount).
            pageCount = itemCount == 0 ? 0
                : (itemCount % InBrandConst.PageSizeConfig == 0
                    ? itemCount / InBrandConst.PageSizeConfig
                    : itemCount / InBrandConst.PageSizeConfig + 1);
        }
        else
        {
            init = "search";
            fromdate = InBrandConst.DateToSearch();   // nguồn :87
        }

        ViewBag.FromDate = fromdate; ViewBag.ToDate = todate;   // nguồn :89-90
        ViewBag.Init = init;
        ViewBag.PageCur = page; ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount; ViewBag.PageCount = pageCount;
        ViewBag.StartCount = page * recordcount;                 // nguồn :96 — số thứ tự dòng
        // Nguồn :33 ViewBag.OrgID = userState.Mst_NNT.OrgID (ô "Mã tổ chức" chỉ đọc).
        ViewBag.OrgID = rows.FirstOrDefault()?.OrgID ?? "ORG001";
        return View(rows);
    }
}

/// <summary>
/// QUẢN LÝ MÃ BLOCK (nguồn ghi "MÃ HỘP") — port 1:1
/// <c>Views/Inv_InventoryBox/Index.cshtml</c> + <c>_Create.cshtml</c> (bảng <c>Inv_InventoryBox</c>).
/// Nguồn controller: idn.Skycic.InBrand.Web/Controllers/Inv_InventoryBoxController.cs:19-198.
/// </summary>
public class InventoryBoxController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? orgid, int qty = 100, string? fromdate = null,
        string? todate = null, string? tt = null, string? ttnk = null, string? qr_hop = null,
        string init = "init", int page = 0, int recordcount = InBrandConst.PageSizeConfig)
    {
        var rows = new List<InventoryBox>();
        int itemCount = 0, pageCount = 0;

        if (init != "init")   // nguồn :40
        {
            var q = db.InventoryBoxes.AsQueryable();

            // Nguồn :343-380 strWhereClause_Inv_InventoryBox — 6 điều kiện, nối AND.
            if (!string.IsNullOrWhiteSpace(orgid)) q = q.Where(x => x.OrgID == orgid);          // :351 "="
            if (!string.IsNullOrWhiteSpace(tt)) q = q.Where(x => x.FlagUsed == tt);             // :355 FlagUsed = trạng thái IN
            if (!string.IsNullOrWhiteSpace(ttnk)) q = q.Where(x => x.FlagMap == ttnk);          // :359 FlagMap = trạng thái NHẬP KHO
            var f = InBrandConst.FromDate(fromdate);
            if (f != null) q = q.Where(x => x.LogLUDTimeUTC >= f);                              // :365
            var t = InBrandConst.ToDate(todate);
            if (t != null) q = q.Where(x => x.LogLUDTimeUTC <= t);                              // :371
            // :379 — QR_BoxNo so khớp CHÍNH XÁC ("="), không phải like.
            if (!string.IsNullOrWhiteSpace(qr_hop)) q = q.Where(x => x.QR_BoxNo == qr_hop);

            // Nguồn :74 nTop = qty — ô "Số lượng" là giới hạn TOP N bản ghi lấy về,
            // không phải một điều kiện lọc theo cột.
            var nTop = qty <= 0 ? 100 : qty;
            var capped = await q.OrderByDescending(x => x.LogLUDTimeUTC).Take(nTop).ToListAsync();

            itemCount = capped.Count;
            rows = capped.Skip(page * recordcount).Take(recordcount).ToList();
            pageCount = itemCount == 0 ? 0
                : (itemCount % InBrandConst.PageSizeConfig == 0
                    ? itemCount / InBrandConst.PageSizeConfig
                    : itemCount / InBrandConst.PageSizeConfig + 1);
        }
        else
        {
            init = "search";
            fromdate = InBrandConst.DateToSearch();   // nguồn :94
        }

        ViewBag.OrgID = string.IsNullOrWhiteSpace(orgid) ? "ORG001" : orgid;   // nguồn :30
        ViewBag.Qty = qty; ViewBag.FromDate = fromdate; ViewBag.ToDate = todate;
        ViewBag.FlagUsed = tt; ViewBag.FlagMap = ttnk; ViewBag.QR_BoxNo = qr_hop;  // nguồn :97-107
        ViewBag.Init = init;
        ViewBag.PageCur = page; ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount; ViewBag.PageCount = pageCount;
        ViewBag.StartCount = page * recordcount;   // nguồn :108
        return View(rows);
    }

    /// <summary>Popup "Sinh mã Hộp" — port 1:1 <c>_Create.cshtml</c> (nguồn Controller:121-137).</summary>
    public IActionResult Create()
    {
        ViewBag.OrgID = "ORG001";
        ViewBag.Qty = 100;
        return View();
    }

    /// <summary>
    /// Sinh hàng loạt mã block — port 1:1 <c>Inv_InventoryBoxController.Create</c> (:138-198).
    /// Guard lấy từ <c>_Create.cshtml</c>:45-62 (JS <c>CheckForm</c>):
    ///   - Tổ chức không được trống (:46)
    ///   - Chưa nhập số lượng (:51)
    ///   - Số lượng nhập &lt;= 100000 (:57-60)
    /// Nguồn lấy <c>GenTimesBoxNo</c> từ <c>Seq_Common</c> loại <c>SeqType.GenTimesNo</c> (:149,167).
    /// </summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? orgId, int qty)
    {
        if (string.IsNullOrWhiteSpace(orgId))
        {
            TempData["Error"] = "Tổ chức không được trống!";        // nguồn _Create.cshtml:46
            ViewBag.OrgID = orgId; ViewBag.Qty = qty; return View();
        }
        if (qty <= 0)
        {
            TempData["Error"] = "Chưa nhập số lượng!";              // nguồn _Create.cshtml:51
            ViewBag.OrgID = orgId; ViewBag.Qty = qty; return View();
        }
        if (qty > 100000)
        {
            TempData["Error"] = "số lượng nhập <= 100000";          // nguồn _Create.cshtml:58 (giữ nguyên văn)
            ViewBag.OrgID = orgId; ViewBag.Qty = qty; return View();
        }

        // Thay Seq_Common bằng số tuần tự cục bộ: đích không có dịch vụ cấp số dùng chung.
        var seq = await db.InventoryBoxes.CountAsync();
        var genTimesBoxNo = $"GENBOX{DateTime.Now:yyyyMMddHHmmss}";
        var now = DateTime.Now;
        for (int i = 1; i <= qty; i++)
        {
            var boxNo = $"BOX{now:yyyyMMdd}{(seq + i):D6}";
            db.InventoryBoxes.Add(new InventoryBox
            {
                BoxNo = boxNo,
                QR_BoxNo = InBrandConst.UrlBox + boxNo,
                OrgID = orgId.Trim(),
                GenTimesBoxNo = genTimesBoxNo,
                SecretNo = Random.Shared.Next(100000, 999999).ToString(),
                FlagMap = "0",       // chưa nhập kho
                FlagUsed = "0",      // chưa in
                LogLUDTimeUTC = now,
                LogLUBy = "web"
            });
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Sinh mã hộp thành công!";            // nguồn Controller:187 (giữ nguyên văn)
        return RedirectToAction(nameof(Index), new { init = "search", orgid = orgId, qty = 100 });
    }
}

/// <summary>
/// QUẢN LÝ THÔNG TIN XÁC THỰC KHO — port 1:1
/// <c>Views/Inv_InventoryVerifiedID/Index.cshtml</c> (bảng <c>Inv_InventoryVerifiedID</c>).
/// Nguồn controller: idn.Skycic.InBrand.Web/Controllers/Inv_InventoryVerifiedIDController.cs:26-215.
/// Quyền nguồn: <c>MENU_QL_XAC_THUC_TT_SAN_PHAM</c> (:28).
/// </summary>
public class VerifiedIdController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? orgid, string? productcode, string? idno,
        string? canbox, string? mapiddtimeutcfrom, string? mapiddtimeutcto,
        string init = "init", int page = 0, int recordcount = InBrandConst.PageSizeConfig)
    {
        var rows = new List<InventoryVerifiedId>();
        int itemCount = 0, pageCount = 0;
        var idnoRe = idno; var canboxRe = canbox;   // nguồn :52-53 — giữ giá trị gốc để trả lại ô tìm

        if (init != "init")   // nguồn :55
        {
            // Nguồn :58-64 — đổi "mã SP người dùng" sang "mã SP hệ thống" trước khi lọc;
            // ở đích Product.Code chính là mã người dùng nên map sang ProductId.
            int? productId = null;
            if (!string.IsNullOrWhiteSpace(productcode))
                productId = (await db.Products.FirstOrDefaultAsync(p => p.Code == productcode))?.Id ?? -1;

            // Nguồn :65-76 — cắt tiền tố URL nếu người dùng dán nguyên link QR vào ô tìm.
            if (!string.IsNullOrEmpty(idno) && idno.Contains(InBrandConst.UrlProduct))
                idno = idno.Replace(InBrandConst.UrlProduct, "");
            if (!string.IsNullOrWhiteSpace(canbox) && canbox.Contains(InBrandConst.UrlBox))
                canbox = canbox.Replace(InBrandConst.UrlBox, "");
            if (!string.IsNullOrWhiteSpace(canbox) && canbox.Contains(InBrandConst.UrlCarton))
                canbox = canbox.Replace(InBrandConst.UrlCarton, "");

            var q = db.VerifiedIds.Include(x => x.Product).AsQueryable();

            // Nguồn :176-214 strWhereClause_Inv_InventoryVerifiedID
            if (!string.IsNullOrWhiteSpace(orgid)) q = q.Where(x => x.OrgID == orgid);        // :183 "="
            if (productId != null) q = q.Where(x => x.ProductId == productId);                // :187 "="
            // ⚠ Nguồn :83-84 gán CanNo = BoxNo = canbox, rồi :191 và :195 thêm HAI điều kiện
            // NỐI AND. Nghĩa là một ô tìm duy nhất "Mã QR thùng/hộp" đòi CẢ HAI cột cùng chứa
            // chuỗi đó. Port 1:1 giữ nguyên AND; nghi là lỗi nguồn (lẽ ra OR) — xem mục 5 báo cáo.
            if (!string.IsNullOrWhiteSpace(canbox))
            {
                // BẪY ĐÃ SẬP: string.Contains bị EF dịch thành instr() trên SQLite ⇒ PHÂN BIỆT
                // hoa/thường, nên tìm "id2026" ra 0 dòng dù có "ID2026000001" (build vẫn 0 Errors).
                // Nguồn dùng like %..% với collation SQL Server KHÔNG phân biệt ⇒ phải dùng
                // EF.Functions.Like để giữ đúng hành vi nguồn.
                var cb = "%" + canbox + "%";
                q = q.Where(x => x.CanNo != null && EF.Functions.Like(x.CanNo, cb));          // :191 like %..%
                q = q.Where(x => x.BoxNo != null && EF.Functions.Like(x.BoxNo, cb));          // :195 like %..%
            }
            if (!string.IsNullOrWhiteSpace(idno))
            {
                var s = "%" + idno + "%";
                q = q.Where(x => EF.Functions.Like(x.IDNo, s));                               // :199 like %..%
            }
            var f = InBrandConst.FromDate(mapiddtimeutcfrom);
            if (f != null) q = q.Where(x => x.MapIDDTimeUTC >= f);                            // :201-206
            var t = InBrandConst.ToDate(mapiddtimeutcto);
            if (t != null) q = q.Where(x => x.MapIDDTimeUTC <= t);                            // :207-212

            itemCount = await q.CountAsync();
            rows = await q.OrderByDescending(x => x.MapIDDTimeUTC)
                          .Skip(page * recordcount).Take(recordcount).ToListAsync();
            // Nguồn :116 — ở màn này pageCount chia theo recordcount (khác 2 màn trên).
            pageCount = itemCount == 0 ? 0
                : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);

            // Nạp các cột KẾT QUẢ JOIN mà nguồn lấy từ Mst_Product / Mst_Customer.
            foreach (var r in rows)
            {
                r.mp_ProductCode = r.Product?.Code;
                r.mp_ProductCodeUser = r.Product?.Code;       // đích không tách mã hệ thống / mã người dùng
                r.mp_ProductName = r.Product?.Name;
                r.mc_CustomerCode = r.CustomerCode;
                r.mc_CustomerName = r.CustomerName;
                r.QR_PIN = string.IsNullOrWhiteSpace(r.PIN) ? null : InBrandConst.UrlPin + r.PIN;
            }
        }
        else
        {
            init = "search";
            mapiddtimeutcfrom = InBrandConst.DateToSearch();   // nguồn :122
            mapiddtimeutcto = InBrandConst.Today();            // nguồn :123
        }

        // Nguồn :126-137 — trả lại ô tìm GIÁ TRỊ GỐC (còn tiền tố URL), không phải giá trị đã cắt.
        ViewBag.OrgID = orgid; ViewBag.ProductCode = productcode;
        ViewBag.IDNo = idnoRe; ViewBag.CanBoxNo = canboxRe;
        ViewBag.MapIDDTimeUTCFrom = mapiddtimeutcfrom; ViewBag.MapIDDTimeUTCTo = mapiddtimeutcto;
        ViewBag.Init = init;
        // Nguồn :46 ViewBag.ListMst_Org — combobox mã tổ chức.
        ViewBag.ListOrg = await db.VerifiedIds.Select(x => x.OrgID)
            .Where(x => x != null).Distinct().ToListAsync();
        ViewBag.Products = await db.Products.OrderBy(p => p.Code).ToListAsync();
        ViewBag.PageCur = page; ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount; ViewBag.PageCount = pageCount;
        ViewBag.StartCount = page * recordcount;   // nguồn :145
        return View(rows);
    }
}
