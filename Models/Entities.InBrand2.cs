namespace MiniStamp.Models;

// ═══════════════════════════════════════════════════════════════════════════════
// PORT 1:1 ĐỢT 2 từ nguồn 2019.6.InBrandCloud — bản canonical **V21**
//   (căn cứ chọn bản: xem AGENT_MiniStamp_dot2.md mục "Bản canonical")
//
// Ba màn của vòng đời tem nối tiếp đợt 1 (sinh số → mã block → tem xác thực):
//   4) Inv_InventorySecret          — CẤP PHÁT: cấp số in tem (serial chưa dùng)
//   5) InvF_InventoryOutHist (+2 bảng con) — XUẤT KHO: phiếu xuất kho + duyệt
//   6) Inv_InventoryVerifiedIDHist  — TRA CỨU: lịch sử xuất kho theo mã tem
//
// Tên cột giữ NGUYÊN VĂN tên cột DB nguồn để đo parity cột được bằng máy.
// Bẫy đã biết và đã xử: SQLite/Postgres KHÔNG phân biệt hoa-thường tên cột nên
// khoá multi-tenant "OrgId" của app đích đụng cột nguồn "OrgID" ⇒ mọi bảng có
// cột nguồn OrgID phải map khoá tenant sang "TenantOrgId" (AppDbContext).
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Cấp số in tem — port 1:1 bảng <c>Inv_InventorySecret</c>.
/// Nguồn cột: <c>idn.Skycic.InBrand.Common/Models/Inv_InventorySecret.cs:11-33</c> (12 thuộc tính);
/// tên cột DB thật: <c>idn.Skycic.InBrand.Constants/Const.Main.cs:1917-1931</c>
/// (<c>class TblInv_InventorySecret</c>); tên bảng DB: <c>Const.Main.cs:410</c>.
/// Màn nguồn: <c>idn.Skycic.InBrand.Web/Views/Inv_InventorySecret/Index.cshtml:4</c>
/// ("QUẢN LÝ CẤP SỐ IN TEM").
/// LƯU Ý bẫy #20: <c>DB_BANG.tsv</c>/<c>DB_COT.tsv</c> sinh từ <c>DbDefine.cs</c> của 2010.HTC,
/// phủ 0% dự án này — từ điển đúng là <c>Const.Main.cs</c> ở trên.
/// </summary>
public class InventorySecret : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                  // khoá multi-tenant của app đích (không có ở nguồn)

    public string SerialNo { get; set; } = "";       // Số serial — khoá nghiệp vụ (Const.Main.cs:1919)
    public string? NetworkID { get; set; }           // Mã mạng lưới
    public string? MST { get; set; }                 // Mã số thuế doanh nghiệp — bộ lọc quota (Controller:41)
    public string? OrgID { get; set; }               // Mã tổ chức (nguồn: model :17; KHÔNG có trong TblInv_InventorySecret — xem báo cáo)
    public string? GenTimesNo { get; set; }          // Mã lần sinh — cột lưới "Mã lần sinh" (Index.cshtml:151-152,178)
    public string? SecretNo { get; set; }            // Mã bảo mật của serial
    public string? QR_SerialNo { get; set; }         // Số serial dạng QR — cột lưới "Số Serial" (Index.cshtml:148-149,177)
    public string? FlagMap { get; set; }             // Cờ đã ghép (nguồn đọc vào biến flagMap, Index.cshtml:171)
    public string? FlagUsed { get; set; }            // 0 = chưa dùng, 1 = đã dùng — BỘ LỌC CỐ ĐỊNH (Controller:69,172)
    public string? Remark { get; set; }
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Hạn mức (quota) tem/hoá đơn theo MST — port 1:1 bảng <c>Invoice_license</c>.
/// Nguồn cột: <c>Models/Invoice_license.cs:11-27</c> (9 thuộc tính).
/// Nguồn dùng: <c>BaseController.cs:3022-3051 WA_Invoice_license_Get_By_MST()</c> —
/// lấy toàn bộ license rồi lọc <c>x.MST == UserState.Mst_NNT.MST</c> ở tầng web (:3045).
/// Màn "QUẢN LÝ CẤP SỐ IN TEM" đọc bảng này để tính "Số lượng còn lại"
/// (<c>Inv_InventorySecretController.cs:41-53</c>).
/// </summary>
public class InvoiceLicense : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                  // khoá multi-tenant của app đích

    public string MST { get; set; } = "";            // Mã số thuế — khoá lọc (BaseController.cs:3045)
    public string? NetworkID { get; set; }
    public long TotalQty { get; set; }               // Đã mua (Index.cshtml:104 "Đã mua")
    public long TotalQtyIssued { get; set; }         // Đã phát hành (Index.cshtml:112 "Đã phát hành")
    public long TotalQtyUsed { get; set; }           // Đã dùng (Index.cshtml:107 "Đã dùng")
    public string? FlagActive { get; set; }
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
    public long Qty { get; set; }                    // SL của lần cấp license gần nhất
}

/// <summary>
/// Phiếu xuất kho (đầu phiếu) — port 1:1 bảng <c>InvF_InventoryOutHist</c>.
/// Nguồn cột: <c>Models/InvF_InventoryOutHist.cs:11-59</c> (25 thuộc tính).
/// Nguồn nghiệp vụ (API thuần, KHÔNG có file view):
/// <c>idn.Skycic.InBrand.Biz.Web/Controllers/InvFInventoryOutHistController.cs</c>
/// — 3 action: <c>WA_InvF_InventoryOutHist_Get</c> (:20), <c>_SaveSpecial</c> (:94), <c>_Approve</c> (:169);
/// biz thật ở <c>idn.Skycic.InBrand.Biz/InventoryForm.cs</c>: Get :11214/:11387,
/// SaveSpecial :12335/:12523, Approve :12846/:12985, guard :10902 <c>_CheckDB</c>.
///
/// 🔴 BẪY ĐỔI TÊN (loại bẫy #7 — tên thành viên ≠ tên cột DB):
/// model nguồn khai <c>IF_InvOutFGStatus</c> (:51) nhưng cột DB thật là
/// <c>IF_InvOutHistStatus</c> — bằng chứng: SQL guard đọc
/// <c>dtDB_InvF_InventoryOutHist.Rows[0]["IF_InvOutHistStatus"]</c>
/// (<c>InventoryForm.cs:10953,10958,11635</c>) và SQL update ghi
/// <c>t.IF_InvOutHistStatus = f.IF_InvOutHistStatus</c> (<c>:12734</c>).
/// Ở đích dùng tên CỘT DB (<c>IF_InvOutHistStatus</c>), giữ tên model nguồn làm bí danh chỉ đọc.
/// </summary>
public class InventoryOutHist : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                  // khoá multi-tenant của app đích

    // ── Khoá phiếu + định danh (InvF_InventoryOutHist.cs:11-15) ──────────────
    public string IF_InvOutHistNo { get; set; } = "";  // Số phiếu xuất kho — khoá nghiệp vụ (:11)
    public string? NetworkID { get; set; }
    public string? MST { get; set; }                   // Doanh nghiệp — RBAC join Mst_NNT_ViewAbility (InventoryForm.cs:11031)

    // ── Loại phiếu / kho (:17-25) ───────────────────────────────────────────
    public string? FormOutType { get; set; }           // MAVACH / KHONGMAVACH (Const.Main.BE.cs:478-482); rỗng ⇒ mặc định KHONGMAVACH (:11657)
    public string? InvOutType { get; set; }            // Loại xuất kho
    public string? InvCode { get; set; }               // Mã kho
    public string? PMType { get; set; }                // Loại vật tư / thành phẩm
    public string? InvFOutType { get; set; }           // OUTTHUONGMAI / OUTENDCUS — guard bắt buộc (Const.Main.BE.cs:484-488; :11658-11672)

    // ── Xe giao hàng + tài xế (:27-33) ──────────────────────────────────────
    public string? PlateNo { get; set; }               // Biển số xe
    public string? MoocNo { get; set; }                // Số mooc
    public string? DriverName { get; set; }
    public string? DriverPhoneNo { get; set; }

    // ── Đại lý / khách hàng nhận (:35-37) ───────────────────────────────────
    public string? AgentCode { get; set; }
    public string? CustomerName { get; set; }

    // ── Vết tạo / sửa / duyệt (:39-49) ──────────────────────────────────────
    public DateTime? CreateDTimeUTC { get; set; }      // Giữ nguyên khi sửa (:11649 lấy lại từ DB)
    public string? CreateBy { get; set; }              // Giữ nguyên khi sửa (:11650)
    public DateTime? LUDTime { get; set; }             // ⚠ model nguồn đặt tên LUDTime (:43) nhưng cột DB là LUDTimeUTC (:11701) — xem báo cáo
    public string? LUBy { get; set; }
    public DateTime? ApprDTimeUTC { get; set; }        // null khi tạo/sửa (:11718), có giá trị khi duyệt (:12712)
    public string? ApprBy { get; set; }                // null khi tạo/sửa (:11719), = người duyệt khi duyệt (:12713)

    /// <summary>
    /// Trạng thái phiếu: PENDING / APPROVE / CANCEL / FINISH / ERROR
    /// (<c>Const.Main.BE.cs:511-518 IF_InvOutHistStatus</c>). Tạo mới luôn PENDING (:11721).
    /// Tên cột DB thật; model nguồn gọi lệch là <c>IF_InvOutFGStatus</c> — xem chú thích class.
    /// </summary>
    public string? IF_InvOutHistStatus { get; set; }

    /// <summary>Bí danh chỉ đọc theo TÊN THÀNH VIÊN của model nguồn (<c>:51</c>) — không tạo cột riêng.</summary>
    public string? IF_InvOutFGStatus => IF_InvOutHistStatus;

    public string? Remark { get; set; }                // (:53)
    public DateTime? LogLUDTimeUTC { get; set; }       // (:55)
    public string? LogLUBy { get; set; }               // (:57)
    public string? FlagAppr { get; set; }              // (:59) — model nguồn có, SQL save/approve KHÔNG ghi (xem báo cáo)

    public List<InventoryOutHistDtl> Dtl { get; set; } = new();
    public List<InventoryOutHistInstSerial> InstSerial { get; set; } = new();
}

/// <summary>
/// Dòng hàng hoá của phiếu xuất kho — port 1:1 bảng <c>InvF_InventoryOutHistDtl</c>.
/// Nguồn cột: <c>Models/InvF_InventoryOutHistDtl.cs:11-23</c> (7 thuộc tính).
/// Khoá kép ở nguồn: <c>(IF_InvOutHistNo, PartCode)</c> — bằng chứng điều kiện join khi duyệt
/// <c>InventoryForm.cs:12771-12772</c>. Bắt buộc có ≥ 1 dòng khi lưu (:11751-11772).
/// </summary>
public class InventoryOutHistDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string IF_InvOutHistNo { get; set; } = "";  // Số phiếu (:11)
    public string PartCode { get; set; } = "";         // Mã hàng hoá (:13) — StdParam (:11777)
    public string? NetworkID { get; set; }             // (:15)
    public double Qty { get; set; }                    // Số lượng (:17) — nguồn ép kiểu float (:11778)
    public string? IF_InvOutHistStatusDtl { get; set; }// Trạng thái dòng — lan theo đầu phiếu khi duyệt (:12742)
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Serial (tem) trong phiếu xuất kho — port 1:1 bảng <c>InvF_InventoryOutHistInstSerial</c>.
/// Nguồn cột: <c>Models/InvF_InventoryOutHistInstSerial.cs:36-54</c> (10 thuộc tính).
/// Khoá ba ở nguồn: <c>(IF_InvOutHistNo, PartCode, SerialNo)</c> — bằng chứng join khi duyệt
/// <c>InventoryForm.cs:12797-12799</c>.
/// </summary>
public class InventoryOutHistInstSerial : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string IF_InvOutHistNo { get; set; } = "";  // (:36)
    public string PartCode { get; set; } = "";          // (:38)
    public string SerialNo { get; set; } = "";          // Số serial / mã tem (:40)
    public string? NetworkID { get; set; }              // (:42)
    public string? IF_InvOutHistPrevNo { get; set; }    // Phiếu xuất trước đó của serial này (:44)
    public string? FlagInitBase { get; set; }           // (:46)
    public string? FlagCurrent { get; set; }            // (:48)
    public string? IF_InvOutHistISStatus { get; set; }  // Trạng thái serial — lan theo đầu phiếu khi duyệt (:12750)
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Phiếu XUẤT GHÉP tem — port 1:1 bảng <c>Inv_VerifiedIDInOut</c>.
/// Nguồn cột: <c>Models/Inv_VerifiedIDInOut.cs:11-79</c> (33 thuộc tính, comment tiếng Việt tại chỗ).
/// Bảng này là bảng JOIN của màn "tra cứu lịch sử xuất kho theo mã tem" (lấy <c>RefNoSys</c>);
/// nguồn ghi rõ: phiếu bị HUỶ thì dòng bị XOÁ khỏi bảng này nên <c>RefNoSys</c> mất
/// (<c>XuatGhep.cs:2105</c>) ⇒ phải LEFT JOIN, khoá ổn định là <c>IVerifiedIDInOutNo</c>.
/// </summary>
public class VerifiedIdInOut : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public string IVerifiedIDInOutNo { get; set; } = ""; // Mã lần Xuất ghép (:11) — khoá ổn định
    public string? OrgID { get; set; }                    // (:13)
    public string? ProductCode { get; set; }              // Mã sản phẩm (:15)
    public double? QtyInit { get; set; }                  // SL thực tế nhập vào (:17)
    public double? QtyVerified { get; set; }              // SL ghép được (:19)
    public double? QtyPlan { get; set; }                  // SL kế hoạch (:21)
    public DateTime? CreateDTimeUTC { get; set; }         // (:23)
    public string? CreateBy { get; set; }                 // (:25)
    public DateTime? LogLUDTimeUTC { get; set; }          // (:27)
    public string? LogLUBy { get; set; }                  // (:29)
    public string? RefNoSys { get; set; }                 // Mã đơn hàng / SỐ PHIẾU XUẤT hệ thống (:31)
    public string? RefNo { get; set; }                    // Mã đơn hàng (:33)
    public string? RefType { get; set; }                  // Loại đơn hàng (:35)
    public string? UserMoveOrder { get; set; }            // Người điều chuyển (:37)
    public string? TransportType { get; set; }            // Loại phương tiện (:39)
    public string? ReceivePlace { get; set; }             // Địa điểm nhận hàng (:41)
    public string? InvOutType { get; set; }               // Loại xuất kho (:43)
    public string? ProductCodeUser { get; set; }          // (:47 — mốc 20200828)
    public string? ProductName { get; set; }              // (:49)
    public double? ValConvert { get; set; }               // (:51)
    public string? UnitCode { get; set; }                 // (:53)
    public string? DVT { get; set; }                      // Đơn vị tính (T: Tấn) (:55)
    public double? SL { get; set; }                       // Số lượng (:57)
    public string? PlateNo { get; set; }                  // Biển số xe (:60 — mốc 20210208)
    public string? IDNo { get; set; }                     // Mã tem (:63 — mốc 20210226)
    public string? InvCode { get; set; }                  // Mã kho (:65 — mốc 20210415)
    public string? FlagIsAddBlock { get; set; }           // Cờ tạo Block (:67)
    public DateTime? SalesDTime { get; set; }             // Ngày xuất hàng (:70 — mốc 20210423)
    public DateTime? PackageDate { get; set; }            // Ngày đóng hàng (:72)
    public string? FlagProduct { get; set; }              // 0 = SP khuyến mại, 1 = SP sản xuất (:74 — mốc 20211202)
    public double? QtyMaxByProduct { get; set; }          // SL max lọ trong hộp theo loại SP (:75 — mốc 20220531)
    public string? ProductType { get; set; }              // PRODUCT / SERVICE / COMBO (:76 — mốc 20220622)

    /// <summary>
    /// Cờ cho phép sửa phiếu — nguồn KHÔNG khai trong <c>Inv_VerifiedIDInOut.cs</c> nhưng có hàm
    /// <c>WA_Inv_VerifiedIDInOut_UpdFlagAllowModify</c> (<c>InvVerifiedIDInOutController.cs:20</c>)
    /// và màn "Cho phép xe quay đầu" (<c>Views/Inv_VerifiedIDInOut/Index.cshtml</c>) gọi vào.
    /// Tên cột DB: KHÔNG TÌM ĐƯỢC trong <c>Const.Main.cs</c> — xem báo cáo mục 5.
    /// </summary>
    public string? FlagAllowModify { get; set; }
}

/// <summary>
/// LỊCH SỬ tem xác thực (bảng ghi vết mọi hành động lên tem) — port 1:1 bảng
/// <c>Inv_InventoryVerifiedIDHist</c>.
/// 🔴 Nguồn KHÔNG có class model cho bảng này (grep <c>Common/Models/Inv_InventoryVerifiedIDHist*</c>
/// = 0 file) — nó là bảng SQL thuần. Danh sách cột lấy từ câu SQL SINH bản ghi lịch sử:
/// <c>idn.Skycic.InBrand.Biz/XuatGhep.cs:14585-14667</c> (78 cột, gồm 6 cột <c>RefCode00..05</c>).
/// Đây là đúng cách làm theo bẫy #20: từ điển bảng/cột của dự án này nằm trong repo nguồn,
/// KHÔNG nằm trong <c>DB_COT.tsv</c> (file đó sinh từ <c>DbDefine.cs</c> của 2010.HTC).
///
/// Bảng này là bảng LÕI của màn "tra cứu lịch sử xuất kho theo mã tem"
/// (<c>InvInventoryVerifiedIDController.cs:24-25 WA_Inv_InvVerifiedID_OutHistByIDNo_Get</c>;
/// biz <c>XuatGhep.cs:1892 / 1964 / 2073</c>).
/// Ghi chú nghiệp vụ nguồn (<c>XuatGhep.cs:2106</c>): <c>RefType</c> ở bảng này LUÔN là
/// <c>'INV_INVENTORYVERIFIEDID'</c> (loại entity) — hành động THẬT nằm ở <c>FunctionName</c>.
/// </summary>
public class InventoryVerifiedIdHist : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    // ── Khoá bản ghi lịch sử (XuatGhep.cs:14588) ────────────────────────────
    public string IInvVIDHistNo { get; set; } = "";  // Mã bản ghi lịch sử

    // ── Ảnh chụp tem tại thời điểm hành động (:14589-14600) ─────────────────
    public string IDNo { get; set; } = "";           // Mã tem — điều kiện lọc duy nhất của màn (:2112)
    public string? PIN { get; set; }
    public string? NetworkID { get; set; }
    public string? OrgID { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductionLotNo { get; set; }
    public DateTime? ProductionDate { get; set; }
    public string? ShiftInCode { get; set; }
    public string? UserKCS { get; set; }
    public string? BoxNo { get; set; }
    public string? CanNo { get; set; }

    // ── Vết tạo / sửa của tem (:14601-14604) ────────────────────────────────
    public DateTime? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }
    public DateTime? LUDTimeUTC { get; set; }
    public string? LUBy { get; set; }

    // ── Ba mốc map (:14605-14610) ───────────────────────────────────────────
    public DateTime? MapIDDTimeUTC { get; set; }
    public string? MapIDBy { get; set; }
    public DateTime? MapBoxDTimeUTC { get; set; }
    public string? MapBoxBy { get; set; }
    public DateTime? MapCanDTimeUTC { get; set; }
    public string? MapCanBy { get; set; }

    // ── Nhập / xuất kho (:14611-14616) ──────────────────────────────────────
    public string? IF_InvInNo { get; set; }
    public DateTime? InvInDTime { get; set; }
    public string? InvBy { get; set; }
    public string? IF_InvOutNo { get; set; }         // Số phiếu xuất kho (voucher) — cột trả về của màn (:2126)
    public DateTime? InvOutDTime { get; set; }
    public string? InvOutBy { get; set; }

    // ── Khách hàng (:14617-14619) ───────────────────────────────────────────
    public string? CustomerCode { get; set; }
    public string? CustomerCodeCurr { get; set; }
    public string? SecretNo { get; set; }

    // ── Bảo hành (:14620-14625, 14655-14656, 14659) ─────────────────────────
    public DateTime? WarrantyDateStart { get; set; }
    public string? WarrantyNo { get; set; }
    public DateTime? WarrantyStartDTime { get; set; }     // chỉ có ở bảng HIST, không có ở Inv_InventoryVerifiedID
    public string? WarrantyStartBy { get; set; }          // chỉ có ở bảng HIST
    public DateTime? WarrantyStartDTimeUTC { get; set; }  // chỉ có ở bảng HIST
    public DateTime? WarrantyEndDTimeUTC { get; set; }    // chỉ có ở bảng HIST
    public string? WarrantyEndBy { get; set; }            // chỉ có ở bảng HIST
    public long? WarrantyCount { get; set; }              // chỉ có ở bảng HIST

    // ── Đại lý + đóng gói + in (:14626-14628) ───────────────────────────────
    public string? DealerNameUser { get; set; }
    public DateTime? PackageDate { get; set; }
    public DateTime? PrintDate { get; set; }

    // ── Vết quét của khách (:14629-14632, 14657-14658) ──────────────────────
    public string? PhoneNoUser { get; set; }
    public string? IPAddress { get; set; }
    public string? MapLongitude { get; set; }
    public string? MapLatitude { get; set; }
    public string? MapLongitudeEnd { get; set; }          // chỉ có ở bảng HIST
    public string? MapLatitudeEnd { get; set; }           // chỉ có ở bảng HIST

    // ── Bảy cờ trạng thái (:14633-14639) ────────────────────────────────────
    public string? FlagNG { get; set; }
    public string? FlagMap { get; set; }
    public string? FlagUI { get; set; }
    public string? FlagSales { get; set; }
    public string? FlagBox { get; set; }
    public string? FlagCan { get; set; }
    public string? FlagPIN { get; set; }

    // ── Liên kết phiếu xuất ghép (:14640) ───────────────────────────────────
    public string? IVerifiedIDInOutNo { get; set; }  // KHOÁ NHÓM của màn tra cứu (:2110,2128)

    // ── Các mốc vòng đời chỉ có ở bảng HIST (:14641-14654) ──────────────────
    public DateTime? CreateIDNoDTimeUTC { get; set; }
    public string? CreateIDNoBy { get; set; }
    public DateTime? DeliveryCusDTimeUTC { get; set; }
    public string? DeliveryCusBy { get; set; }
    public DateTime? ExportFactoryDTimeUTC { get; set; }
    public string? ExportFactoryBy { get; set; }
    public DateTime? SearchFirstDTimeUTC { get; set; }
    public string? SearchFirstBy { get; set; }
    public DateTime? SearchLastDTimeUTC { get; set; }
    public string? SearchLastBy { get; set; }
    public long? SearchCount { get; set; }
    public DateTime? ProductionDTimeUTC { get; set; }     // (:14660)

    // ── Vết ghi lịch sử + phân loại hành động (:14661-14672) ────────────────
    public DateTime? LogLUDTimeUTC { get; set; }     // THỜI ĐIỂM hành động — cột CreateDTimeUTC của màn (:2135,2160)
    public string? LogLUBy { get; set; }             // NGƯỜI thực hiện — cột CreateBy của màn (:2146,2171)
    public string? FunctionName { get; set; }        // HÀNH ĐỘNG THẬT (nguồn ghi UPPER, :14664 + :14680)
    public string? RefType { get; set; }             // LUÔN 'INV_INVENTORYVERIFIEDID' (:14665) — KHÔNG phải ADD/DELETE
    public string? RefCode00 { get; set; }
    public string? RefCode01 { get; set; }
    public string? RefCode02 { get; set; }
    public string? RefCode03 { get; set; }
    public string? RefCode04 { get; set; }
    public string? RefCode05 { get; set; }
}

/// <summary>
/// Một dòng KẾT QUẢ của màn "tra cứu lịch sử xuất kho theo mã tem" (không phải bảng DB).
/// Port 1:1 <c>Models/RT_Inv_InvVerifiedID_OutHistByIDNo.cs:16-36</c>
/// (<c>class Inv_InvVerifiedID_OutHistItem</c>, 9 trường, comment tiếng Việt tại chỗ).
/// </summary>
public class VerifiedIdOutHistItem
{
    public string? RefNoSys { get; set; }            // Mã phiếu xuất hệ thống; NULL nếu phiếu đã huỷ
    public string? IF_InvOutNo { get; set; }          // Số phiếu xuất kho (voucher)
    public string? IVerifiedIDInOutNo { get; set; }   // Số giao dịch nhập/xuất — key ổn định
    public string? FunctionName { get; set; }         // Tên hàm thực hiện hành động
    public string? RefType { get; set; }              // Hành động với tem: ADD / UPDATE / DELETE (suy từ FunctionName)
    public DateTime? CreateDTimeUTC { get; set; }     // Thời điểm thực hiện (UTC) = LogLUDTimeUTC của bảng hist
    public long QtyIDNo { get; set; }                 // Số tem của hành động này
    public long QtyIDNo_Current { get; set; }         // Số tem HIỆN còn active của phiếu
    public string? CreateBy { get; set; }             // Người thực hiện = LogLUBy
}
