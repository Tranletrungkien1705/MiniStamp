using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Controllers;

// ═══════════════════════════════════════════════════════════════════════════════
// PORT 1:1 ĐỢT 2 — ba màn nối tiếp vòng đời tem của 2019.6.InBrandCloud (bản V21)
//   4) CẤP PHÁT  : Views/Inv_InventorySecret/Index.cshtml        → InventorySecretController
//   5) XUẤT KHO  : InvFInventoryOutHistController.cs (API thuần) → OutHistController
//   6) TRA CỨU   : InvInventoryVerifiedIDController.cs (API thuần, action
//                  WA_Inv_InvVerifiedID_OutHistByIDNo_Get)       → StampOutHistController
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>Hằng nghiệp vụ nguồn dùng cho ba màn đợt 2 — lấy nguyên văn giá trị ở nguồn.</summary>
public static class InBrandConst2
{
    // Const.Main.BE.cs:511-518 — class IF_InvOutHistStatus
    public const string StatusPending = "PENDING";
    public const string StatusApprove = "APPROVE";
    public const string StatusCancel = "CANCEL";
    public const string StatusFinish = "FINISH";
    public const string StatusError = "ERROR";

    // Const.Main.BE.cs:478-482 — class FormOutType
    public const string FormOutTypeMaVach = "MAVACH";
    public const string FormOutTypeKhongMaVach = "KHONGMAVACH";

    // Const.Main.BE.cs:484-488 — class InvFOutType (guard bắt buộc khi lưu phiếu)
    public const string InvFOutTypeThuongMai = "OUTTHUONGMAI";
    public const string InvFOutTypeEndCus = "OUTENDCUS";

    // XuatGhep.cs:2112-2117 — ba FunctionName ĐƯỢC TÍNH là hành động xuất kho của tem.
    // Nguồn dùng `in (...)` khớp CHUỖI ĐẦY ĐỦ, KHÔNG dùng like (comment nguồn :2103 nói rõ).
    public const string FnCancel = "INV_VERIFIEDIDINOUT_CANCELX";
    public const string FnOutAdd = "INV_INVVERIFIEDID_OUTGENINANDOUT|INV_INVENTORYVERIFIEDID_ADDMULTIX";
    public const string FnOutUpd = "INV_INVVERIFIEDID_OUTGENINANDOUT_UPD|INV_INVENTORYVERIFIEDID_ADDMULTIX";

    /// <summary>Ba FunctionName được tính (XuatGhep.cs:2113-2117, 2161-2165, 2196-2200).</summary>
    public static readonly string[] FnTinh = { FnCancel, FnOutAdd, FnOutUpd };

    /// <summary>Hai FunctionName thuộc "họ ADD" dùng để tính FirstAddTime (XuatGhep.cs:2151-2154).</summary>
    public static readonly string[] FnHoAdd = { FnOutAdd, FnOutUpd };

    /// <summary>
    /// Suy RefType (hành động với tem) từ FunctionName — port 1:1 case-when XuatGhep.cs:2133-2139.
    /// CANCELX ⇒ DELETE · ..._UPD|... ⇒ UPDATE · còn lại ⇒ ADD.
    /// </summary>
    public static string RefTypeTuFunctionName(string? fn) => fn switch
    {
        FnCancel => "DELETE",
        FnOutUpd => "UPDATE",
        _ => "ADD"
    };

    // Mã lỗi nguồn — giữ NGUYÊN VĂN chuỗi hằng (không có bản dịch tiếng Việt trong repo nguồn).
    public const string ErrEmptyIDNo = "ErridInBrand.Inv_InvVerifiedID_OutHistByIDNo_Get_EmptyIDNo";
    public const string ErrOutHistNoNotFound = "ErridInBrand.InvF_InventoryOutHist_CheckDB_InvOutHistNoNotFound";
    public const string ErrStatusNotMatched = "ErridInBrand.InvF_InventoryOutHist_CheckDB_StatusNotMatched";
    public const string ErrSaveInvalidNo = "ErridInBrand.InvF_InventoryOutHist_Save_InvalidIF_InvOutHistNo";
    public const string ErrSaveInvalidStatus = "ErridInBrand.InvF_InventoryOutHist_Save_InvalidStatus";
    public const string ErrSaveInvalidOutType = "ErridInBrand.InvF_InventoryOutHist_Save_InvalidInvFOutType";
    public const string ErrSaveDtlNotFound = "ErridInBrand.InvF_InventoryOutHist_Save_InvFInventoryOutHistDtlTblNotFound";
    public const string ErrSaveDtlInvalid = "ErridInBrand.InvF_InventoryOutHist_Save_InvFInventoryOutDtlTblInvalid";

    /// <summary>
    /// Gói ký tự đặc biệt của LIKE trước khi ghép <c>%...%</c>.
    /// 🔴 KHAI BÁO GAP (bẫy #24): SQLite LIKE chỉ bỏ hoa/thường với ASCII — <c>%Văn%</c> ra 0 dòng
    /// trong khi <c>%VĂN%</c> ra 1. Vậy <c>EF.Functions.Like</c> KHÔNG khép hết khoảng cách với
    /// collation tiếng Việt của SQL Server ở nguồn. Đây là gap 1-1 còn lại, KHÔNG được nói
    /// "đã tương đương". Các ô tìm ở ba màn này đều là mã ASCII (IDNo/SerialNo/số phiếu) nên
    /// thực tế không đụng gap, nhưng ô "Tên khách hàng" thì có ⇒ ghi rõ ở báo cáo.
    /// </summary>
    public static string EscapeLike(string s)
        => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}

/// <summary>
/// QUẢN LÝ CẤP SỐ IN TEM — port 1:1 <c>Views/Inv_InventorySecret/Index.cshtml</c>
/// (bảng <c>Inv_InventorySecret</c>).
/// Nguồn controller: <c>idn.Skycic.InBrand.Web/Controllers/Inv_InventorySecretController.cs</c>
/// (Index :20-136, Export :142-337, where-clause :353-365).
/// Ghi chú nguồn tại chỗ: ":18 // Quản lý cấp số in tem".
/// </summary>
public class InventorySecretController(AppDbContext db) : Controller
{
    /// <summary>MST của tổ chức demo — nguồn lấy từ <c>UserState.Mst_NNT.MST</c> (BaseController.cs:3044).</summary>
    private const string DemoMst = "0100100101";

    public async Task<IActionResult> Index(string? qty, string init = "init",
        int recordcount = InBrandConst.PageSizeConfig, int page = 0)
    {
        var rows = new List<InventorySecret>();
        int itemCount = 0, pageCount = 0;

        // Nguồn :40-54 — quota license theo MST. LƯU Ý phép tính khác thường:
        // tongSoLuongConLai = TotalQty - TotalQtyIssued  (dùng ĐÃ PHÁT HÀNH, KHÔNG dùng ĐÃ DÙNG),
        // trong khi lưới lại hiện cả ba số (Index.cshtml:104,107,112,115). Port 1:1 giữ nguyên.
        long totalQty = 0, totalQtyIssued = 0, totalQtyUsed = 0;
        var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(x => x.MST == DemoMst);
        if (lic != null)
        {
            totalQty = lic.TotalQty;            // nguồn :44
            totalQtyIssued = lic.TotalQtyIssued; // nguồn :45
            totalQtyUsed = lic.TotalQtyUsed;     // nguồn :46
        }
        var tongSoLuongConLai = totalQty - totalQtyIssued;   // nguồn :48

        if (init != "init")   // nguồn :55
        {
            // Nguồn :59 Convert.ToInt32(qty) — nguồn KHÔNG bọc try nên qty rỗng/chữ sẽ nổ.
            // Ở đích chặn mềm và trả về thông báo của JS nguồn (Index.cshtml:238).
            if (!int.TryParse(qty, out var iQty) || iQty <= 0)
            {
                TempData["Error"] = "Chưa nhập số lượng in!";     // nguồn Index.cshtml:238 (nguyên văn)
                init = "search";
            }
            else if (iQty > 100000)
            {
                TempData["Error"] = "số lượng nhập <= 100000";    // nguồn Index.cshtml:243 (nguyên văn)
                init = "search";
            }
            else if (iQty > tongSoLuongConLai)
            {
                // nguồn Index.cshtml:252 — giữ nguyên văn kèm số thật
                TempData["Error"] = $"Chọn số lượng in <= Số lượng còn lại ({tongSoLuongConLai:N0})";
                init = "search";
            }
            else
            {
                // Nguồn :60-63 — recordcount bị KẸP xuống iQty nếu lớn hơn.
                if (recordcount > iQty) recordcount = iQty;
                if (recordcount <= 0) recordcount = InBrandConst.PageSizeConfig;

                // Nguồn :65 — tổng số trang tính theo iQty (không theo tổng bản ghi trong DB).
                var iPageCount = (iQty % recordcount == 0) ? iQty / recordcount : iQty / recordcount + 1;

                // Nguồn :72-81 — số bản ghi lấy về của trang cuối chỉ bằng phần CÒN THIẾU
                // so với iQty, không phải nguyên recordcount.
                var iRecordCount = page * recordcount;
                var _recordcount = (iQty - iRecordCount) > recordcount ? recordcount : iQty - iRecordCount;
                if (_recordcount < 0) _recordcount = 0;

                // Nguồn :67-70 + :353-365 — bộ lọc CỐ ĐỊNH FlagUsed = '0' (chưa dùng).
                // Màn không có ô tìm nào khác: "số lượng in" là TOP N, không phải điều kiện cột.
                var q = db.InventorySecrets.Where(x => x.FlagUsed == "0");

                itemCount = await q.CountAsync();
                if (itemCount > iQty) itemCount = iQty;      // nguồn :107-110

                rows = await q.OrderBy(x => x.SerialNo)
                              .Skip(iRecordCount).Take(_recordcount).ToListAsync();

                if (rows.Count > 0)
                {
                    pageCount = (itemCount % recordcount == 0)
                        ? itemCount / recordcount : itemCount / recordcount + 1;
                    if (pageCount > iPageCount) pageCount = iPageCount;   // nguồn :117-120
                }
            }
        }
        else
        {
            init = "search";   // nguồn :126
        }

        ViewBag.Qty = qty; ViewBag.Init = init;               // nguồn :28
        ViewBag.TotalQty = totalQty; ViewBag.TotalQtyIssued = totalQtyIssued;
        ViewBag.TotalQtyUsed = totalQtyUsed; ViewBag.TongSoLuongConLai = tongSoLuongConLai;
        ViewBag.PageCur = page; ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount; ViewBag.PageCount = pageCount;
        ViewBag.StartCount = page * recordcount;              // nguồn :133
        return View(rows);
    }

    /// <summary>
    /// CẤP PHÁT thật — port 1:1 <c>Inv_InventorySecretController.Export</c> (:142-337).
    /// 🔴 Đây là hành vi có SIDE-EFFECT: nguồn vừa xuất Excel vừa gọi
    /// <c>WA_Inv_InventorySecret_UpdateFlagUsed</c> (:250, :298) để đánh dấu các serial vừa
    /// lấy ra là ĐÃ DÙNG (FlagUsed = 1) ⇒ lần tìm sau sẽ không thấy chúng nữa.
    /// Bỏ phần sinh file Excel (ĐGH) nhưng GIỮ side-effect, vì bỏ nó là sai nghiệp vụ.
    /// </summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Export(string? qty)
    {
        if (!int.TryParse(qty, out var iQty) || iQty <= 0)
        {
            TempData["Error"] = "Chưa nhập số lượng in!";          // nguồn Index.cshtml:268
            return RedirectToAction(nameof(Index));
        }
        long conLai = 0;
        var lic = await db.InvoiceLicenses.FirstOrDefaultAsync(x => x.MST == DemoMst);
        if (lic != null) conLai = lic.TotalQty - lic.TotalQtyIssued;
        if (iQty > conLai)
        {
            TempData["Error"] = $"Chọn số lượng in <= Số lượng còn lại ({conLai:N0})";  // nguồn :286
            return RedirectToAction(nameof(Index), new { qty, init = "search" });
        }

        // Nguồn :170-217 — lấy đúng iQty serial chưa dùng.
        var list = await db.InventorySecrets.Where(x => x.FlagUsed == "0")
                          .OrderBy(x => x.SerialNo).Take(iQty).ToListAsync();
        if (list.Count == 0)
        {
            TempData["Error"] = "Dữ liệu trống!";                   // nguồn :327 (nguyên văn)
            return RedirectToAction(nameof(Index), new { qty, init = "search" });
        }

        var now = DateTime.Now;
        foreach (var it in list)
        {
            it.FlagUsed = "1";              // nguồn WA_Inv_InventorySecret_UpdateFlagUsed (:250)
            it.LogLUDTimeUTC = now;
            it.LogLUBy = "web";
        }
        // Cộng dồn quota "đã phát hành" — ở nguồn việc này do tầng biz license làm; đích làm tại chỗ
        // để giữ đúng bất biến "Còn lại = TotalQty - TotalQtyIssued" sau khi cấp phát.
        if (lic != null) lic.TotalQtyIssued += list.Count;
        await db.SaveChangesAsync();

        TempData["Success"] = $"Đã xuất excel thành công! (cấp phát {list.Count:N0} serial)";  // nguồn :323
        return RedirectToAction(nameof(Index), new { qty, init = "search" });
    }
}

/// <summary>
/// PHIẾU XUẤT KHO (xem / duyệt) — port 1:1
/// <c>idn.Skycic.InBrand.Biz.Web/Controllers/InvFInventoryOutHistController.cs</c>
/// (bảng <c>InvF_InventoryOutHist</c>). Dự án nguồn KHÔNG có file view cho nghiệp vụ này
/// (grep <c>Views/InvF_InventoryOutHist*</c> = 0) ⇒ nhãn provenance dùng dạng controller.
/// Ba action nguồn: <c>_Get</c> (:20) · <c>_SaveSpecial</c> (:94) · <c>_Approve</c> (:169);
/// biz thật <c>idn.Skycic.InBrand.Biz/InventoryForm.cs</c> :11387 / :12523 / :12985,
/// guard chung :10902 <c>InvF_InventoryOutHist_CheckDB</c>.
/// </summary>
public class OutHistController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? invouthistno, string? mst, string? status,
        string? plateno, int page = 0, int recordcount = InBrandConst.PageSizeConfig)
    {
        if (recordcount <= 0) recordcount = InBrandConst.PageSizeConfig;
        var q = db.OutHists.AsQueryable();

        // Nguồn không có màn tìm riêng: bộ lọc đi qua Ft_WhereClause do bên gọi truyền vào
        // (InventoryForm.cs:11028 zzB_Where_strFilter_zzE). Ở đích mở 4 ô tìm theo đúng 4 cột
        // mà nguồn dùng làm khoá/định danh (IF_InvOutHistNo / MST / trạng thái / biển số).
        if (!string.IsNullOrWhiteSpace(invouthistno))
        {
            var s = "%" + InBrandConst2.EscapeLike(invouthistno) + "%";
            // EF.Functions.Like (KHÔNG .Contains): .Contains → instr() trên SQLite ⇒ phân biệt
            // hoa/thường, lệch hành vi like của SQL Server (bẫy #18 đã sập ở MiniPIM).
            q = q.Where(x => EF.Functions.Like(x.IF_InvOutHistNo, s));
        }
        if (!string.IsNullOrWhiteSpace(mst)) q = q.Where(x => x.MST == mst);   // MST toàn số ⇒ không đụng hoa/thường
        if (!string.IsNullOrWhiteSpace(status))
        {
            // 🔴 BẪY TỰ TEST BẮT ĐƯỢC (cùng họ với bẫy #18 nhưng ở toán tử `=`, không phải `like`):
            // nguồn dùng `AddWhereClause(col, val, "=")` trên SQL Server với collation KHÔNG phân biệt
            // hoa/thường ⇒ `status=pending` VẪN khớp 'PENDING'. Trên SQLite toán tử `=` dùng collation
            // BINARY ⇒ `status=pending` trả **0 dòng** (đo thật: PENDING→1 dòng, pending→0) mà build
            // vẫn 0 Errors. Dùng LIKE KHÔNG wildcard để lấy lại hành vi không-phân-biệt của nguồn.
            var st = InBrandConst2.EscapeLike(status);
            q = q.Where(x => x.IF_InvOutHistStatus != null && EF.Functions.Like(x.IF_InvOutHistStatus, st));
        }
        if (!string.IsNullOrWhiteSpace(plateno))
        {
            var s = "%" + InBrandConst2.EscapeLike(plateno) + "%";
            q = q.Where(x => x.PlateNo != null && EF.Functions.Like(x.PlateNo, s));
        }

        // Nguồn :11026-11033 — Summary đếm trước, rồi cắt trang theo MyIdxSeq;
        // thứ tự CHỐT là CreateDTimeUTC desc (:11034).
        var itemCount = await q.CountAsync();
        var rows = await q.OrderByDescending(x => x.CreateDTimeUTC)
                          .Skip(page * recordcount).Take(recordcount).ToListAsync();
        var pageCount = itemCount == 0 ? 0
            : (itemCount % recordcount == 0 ? itemCount / recordcount : itemCount / recordcount + 1);

        // Nguồn trả kèm 2 bảng con trong cùng ServiceResult (RT_InvF_InventoryOutHist.cs:11-15).
        var nos = rows.Select(r => r.IF_InvOutHistNo).ToList();
        ViewBag.DtlCount = await db.OutHistDtls.Where(d => nos.Contains(d.IF_InvOutHistNo))
                                              .GroupBy(d => d.IF_InvOutHistNo)
                                              .Select(g => new { No = g.Key, N = g.Count() })
                                              .ToDictionaryAsync(x => x.No, x => x.N);
        ViewBag.SerialCount = await db.OutHistSerials.Where(s => nos.Contains(s.IF_InvOutHistNo))
                                              .GroupBy(s => s.IF_InvOutHistNo)
                                              .Select(g => new { No = g.Key, N = g.Count() })
                                              .ToDictionaryAsync(x => x.No, x => x.N);

        ViewBag.InvOutHistNo = invouthistno; ViewBag.MST = mst;
        ViewBag.Status = status; ViewBag.PlateNo = plateno;
        ViewBag.PageCur = page; ViewBag.RecordCount = recordcount;
        ViewBag.ItemCount = itemCount; ViewBag.PageCount = pageCount;
        ViewBag.StartCount = page * recordcount;
        return View(rows);
    }

    /// <summary>Chi tiết phiếu + 2 bảng con — nguồn trả cả 3 bảng trong 1 lần gọi (RT:11-15).</summary>
    public async Task<IActionResult> Detail(string id)
    {
        var hd = await db.OutHists.FirstOrDefaultAsync(x => x.IF_InvOutHistNo == id);
        if (hd == null) return NotFound(new { error = InBrandConst2.ErrOutHistNoNotFound, IF_InvOutHistNo = id });
        hd.Dtl = await db.OutHistDtls.Where(d => d.IF_InvOutHistNo == id).OrderBy(d => d.PartCode).ToListAsync();
        hd.InstSerial = await db.OutHistSerials.Where(s => s.IF_InvOutHistNo == id)
                                              .OrderBy(s => s.PartCode).ThenBy(s => s.SerialNo).ToListAsync();
        return View(hd);
    }

    /// <summary>
    /// DUYỆT phiếu xuất kho — port 1:1 <c>InvF_InventoryOutHist_ApproveX</c>
    /// (<c>InventoryForm.cs:12636-12843</c>).
    /// Guard nguồn (:12671-12683): <c>InvF_InventoryOutHist_CheckDB(No, FlagExist=Yes,
    /// Status=PENDING)</c> ⇒ phiếu PHẢI tồn tại VÀ đang PENDING.
    /// Ghi (:12700-12717): LUDTimeUTC/LUBy/ApprDTimeUTC/ApprBy/Status=APPROVE/Remark/LogLU*.
    /// Lan trạng thái xuống 2 bảng con: Dtl.<c>IF_InvOutHistStatusDtl</c> (:12742) và
    /// InstSerial.<c>IF_InvOutHistISStatus</c> (:12750).
    /// </summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(string id, string? remark)
    {
        var hd = await db.OutHists.FirstOrDefaultAsync(x => x.IF_InvOutHistNo == id);
        if (hd == null)
        {
            // nguồn :10934 InvF_InventoryOutHist_CheckDB_InvOutHistNoNotFound
            TempData["Error"] = $"{InBrandConst2.ErrOutHistNoNotFound} — không thấy phiếu '{id}'.";
            return RedirectToAction(nameof(Index));
        }
        if (!string.Equals(hd.IF_InvOutHistStatus, InBrandConst2.StatusPending, StringComparison.OrdinalIgnoreCase))
        {
            // nguồn :10961 InvF_InventoryOutHist_CheckDB_StatusNotMatched
            TempData["Error"] = $"{InBrandConst2.ErrStatusNotMatched} — phiếu đang '{hd.IF_InvOutHistStatus}', "
                              + $"chỉ duyệt được phiếu '{InBrandConst2.StatusPending}'.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var now = DateTime.Now;
        var by = "web";
        hd.LUDTime = now; hd.LUBy = by;                          // nguồn :12710-12711
        hd.ApprDTimeUTC = now; hd.ApprBy = by;                   // nguồn :12712-12713
        hd.IF_InvOutHistStatus = InBrandConst2.StatusApprove;    // nguồn :12714
        hd.Remark = (remark ?? "").Trim();                       // nguồn :12715 (nguồn Trim, KHÔNG giữ null)
        hd.LogLUDTimeUTC = now; hd.LogLUBy = by;                 // nguồn :12716-12717

        // Nguồn :12742 — chỉ 3 cột của dòng con được ghi: status + LogLUDTimeUTC + LogLUBy.
        foreach (var d in await db.OutHistDtls.Where(x => x.IF_InvOutHistNo == id).ToListAsync())
        {
            d.IF_InvOutHistStatusDtl = InBrandConst2.StatusApprove;
            d.LogLUDTimeUTC = now; d.LogLUBy = by;
        }
        // Nguồn :12750 — tương tự cho bảng serial, cột tên KHÁC (IF_InvOutHistISStatus).
        foreach (var s in await db.OutHistSerials.Where(x => x.IF_InvOutHistNo == id).ToListAsync())
        {
            s.IF_InvOutHistISStatus = InBrandConst2.StatusApprove;
            s.LogLUDTimeUTC = now; s.LogLUBy = by;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = $"Đã duyệt phiếu xuất kho {id}.";
        return RedirectToAction(nameof(Detail), new { id });
    }
}

/// <summary>
/// TRA CỨU LỊCH SỬ XUẤT KHO THEO MÃ TEM — port 1:1
/// <c>idn.Skycic.InBrand.Biz.Web/Controllers/InvInventoryVerifiedIDController.cs</c>
/// action <c>WA_Inv_InvVerifiedID_OutHistByIDNo_Get</c> (:24-25, gọi biz ở :56)
/// (bảng lõi <c>Inv_InventoryVerifiedIDHist</c>).
/// Biz nguồn 4 tầng: <c>XuatGhep.cs:1892</c> (WAS) → <c>:1964</c> (hàm bao) → <c>:2073</c> (GetX, SQL thật).
/// Dự án nguồn KHÔNG có file view cho nghiệp vụ này ⇒ nhãn provenance dùng dạng controller.
///
/// 🔴 KIỂM BẢN SINH ĐÔI (theo cảnh báo đề bài): họ hàm <c>WAS_Inv_InvVerifiedID_OutGenInAndOut*</c>
/// có **41 bản** trong nguồn, phần lớn nằm ở <c>Biz/zTemp.cs</c> (bãi mã chết);
/// bản LIVE là <c>_New20251008</c> ở <c>XuatGhep.cs:2241</c> (controller :718 gọi bản này),
/// và có 2 chỗ gọi BỊ COMMENT ở <c>ELTS.Biz.Web/Controllers/InvInventoryVerifiedIDController.cs:646,1017</c>.
/// Riêng <c>Inv_InvVerifiedID_OutHistByIDNo</c> thì **chỉ có 1 bản duy nhất** (grep ra đúng 3 tầng
/// :1892/:1964/:2073, không có hậu tố <c>_New*</c>) ⇒ không có rủi ro chọn bản chết ở màn này.
/// </summary>
public class StampOutHistController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? idno)
    {
        var items = new List<VerifiedIdOutHistItem>();

        if (string.IsNullOrWhiteSpace(idno))
        {
            // Nguồn :2092-2100 — IDNo rỗng thì THROW, không trả rỗng.
            // Lần vào trang đầu tiên không coi là lỗi (nguồn là API nên không có "lần đầu").
            ViewBag.IDNo = idno; ViewBag.FirstLoad = true;
            ViewBag.ErrCode = InBrandConst2.ErrEmptyIDNo;
            return View(items);
        }

        var ma = idno.Trim();   // nguồn StdParam (:1918)

        // ── Bước 1 (nguồn :2105-2120, #tbl_..._Draft) ────────────────────────
        // Các IVerifiedIDInOutNo mà TEM NÀY từng có hành động, chỉ đếm 3 FunctionName được tính.
        // Chú ý: điều kiện là `IDNo = @strIDNo` (so khớp BẰNG, không like) và
        // `IVerifiedIDInOutNo is not null`.
        var vouchers = await db.VerifiedIdHists
            .Where(h => h.IDNo == ma
                        && h.IVerifiedIDInOutNo != null
                        && InBrandConst2.FnTinh.Contains(h.FunctionName!))
            .Select(h => h.IVerifiedIDInOutNo!)
            .Distinct()
            .ToListAsync();

        if (vouchers.Count == 0)
        {
            ViewBag.IDNo = idno; ViewBag.FirstLoad = false;
            return View(items);
        }

        // Toàn bộ dòng lịch sử của các phiếu đó (mọi tem, mọi FunctionName) — nguồn join lại
        // bảng hist ở cả 3 bước sau. Lấy 1 lần rồi xử lý trong bộ nhớ vì SQLite không có
        // đường ống `select ... into #tmp` như SQL Server; tập dữ liệu giới hạn theo 1 mã tem.
        var histAll = await db.VerifiedIdHists
            .Where(h => h.IVerifiedIDInOutNo != null && vouchers.Contains(h.IVerifiedIDInOutNo!))
            .ToListAsync();

        // ── Bước 2 (nguồn :2122-2143, #tbl_..._Filter) ───────────────────────
        // IF_InvOutNo = max trên TOÀN BỘ dòng hist của phiếu (dòng tạo có NULL, dòng huỷ mới có).
        // RefNoSys = max qua LEFT JOIN Inv_VerifiedIDInOut ⇒ NULL nếu phiếu đã bị huỷ (dòng bị xoá).
        // QtyIDNo_Current = count(distinct IDNo) của Inv_InventoryVerifiedID đang còn theo phiếu.
        var refNoSysMap = await db.VerifiedIdInOuts
            .Where(v => vouchers.Contains(v.IVerifiedIDInOutNo))
            .Select(v => new { v.IVerifiedIDInOutNo, v.RefNoSys })
            .ToListAsync();
        var currentMap = await db.VerifiedIds
            .Where(v => v.IVerifiedIDInOutNo != null && vouchers.Contains(v.IVerifiedIDInOutNo!))
            .Select(v => new { v.IVerifiedIDInOutNo, v.IDNo })
            .ToListAsync();

        var filter = vouchers.ToDictionary(
            v => v,
            v => new
            {
                IF_InvOutNo = histAll.Where(h => h.IVerifiedIDInOutNo == v && h.IF_InvOutNo != null)
                                     .Select(h => h.IF_InvOutNo!)
                                     .DefaultIfEmpty(null!).Max(),
                RefNoSys = refNoSysMap.Where(r => r.IVerifiedIDInOutNo == v && r.RefNoSys != null)
                                      .Select(r => r.RefNoSys!)
                                      .DefaultIfEmpty(null!).Max(),
                QtyIDNo_Current = (long)currentMap.Where(c => c.IVerifiedIDInOutNo == v)
                                                  .Select(c => c.IDNo).Distinct().Count()
            });

        // ── Bước 3 (nguồn :2145-2159, #tbl_FirstAdd) ─────────────────────────
        // Với mỗi (phiếu, tem): thời điểm SỚM NHẤT trong "họ ADD" (create + upd, KHÔNG có CANCELX).
        // Ý nghĩa: mỗi tem chỉ được tính vào đúng lần nó XUẤT HIỆN ĐẦU TIÊN trong phiếu.
        var firstAdd = histAll
            .Where(h => InBrandConst2.FnHoAdd.Contains(h.FunctionName ?? ""))
            .GroupBy(h => new { h.IVerifiedIDInOutNo, h.IDNo })
            .ToDictionary(g => (g.Key.IVerifiedIDInOutNo!, g.Key.IDNo),
                          g => g.Min(h => h.LogLUDTimeUTC));

        // ── Bước 4 (nguồn :2161-2218, câu select trả về) ──────────────────────
        // Gom theo (RefNoSys, IF_InvOutNo, IVerifiedIDInOutNo, FunctionName, RefType,
        //           LogLUDTimeUTC, QtyIDNo_Current, LogLUBy) — đúng 8 khoá group by của nguồn.
        // QtyIDNo: dòng CANCELX đếm HẾT tem; dòng ADD/UPDATE chỉ đếm tem có FirstAddTime == giờ dòng.
        items = histAll
            .Where(h => InBrandConst2.FnTinh.Contains(h.FunctionName ?? ""))
            .GroupBy(h => new
            {
                h.IVerifiedIDInOutNo,
                h.FunctionName,
                h.LogLUDTimeUTC,
                h.LogLUBy
            })
            .Select(g =>
            {
                var v = g.Key.IVerifiedIDInOutNo!;
                var isCancel = g.Key.FunctionName == InBrandConst2.FnCancel;
                return new VerifiedIdOutHistItem
                {
                    RefNoSys = filter[v].RefNoSys,
                    IF_InvOutNo = filter[v].IF_InvOutNo,
                    IVerifiedIDInOutNo = v,
                    FunctionName = g.Key.FunctionName,
                    RefType = InBrandConst2.RefTypeTuFunctionName(g.Key.FunctionName),
                    CreateDTimeUTC = g.Key.LogLUDTimeUTC,
                    QtyIDNo = isCancel
                        ? g.Count()
                        : g.Count(h => firstAdd.TryGetValue((v, h.IDNo), out var ft)
                                       && ft == h.LogLUDTimeUTC),
                    QtyIDNo_Current = filter[v].QtyIDNo_Current,
                    CreateBy = g.Key.LogLUBy
                };
            })
            // Nguồn :2212-2216 — order by IVerifiedIDInOutNo, LogLUDTimeUTC,
            // rồi dòng CANCELX xếp SAU dòng cùng thời điểm (case when ... then 1 else 0).
            .OrderBy(x => x.IVerifiedIDInOutNo)
            .ThenBy(x => x.CreateDTimeUTC)
            .ThenBy(x => x.RefType == "DELETE" ? 1 : 0)
            .ToList();

        ViewBag.IDNo = idno; ViewBag.FirstLoad = false;
        return View(items);
    }
}
