using System.ComponentModel.DataAnnotations.Schema;

namespace MiniStamp.Models;

// ═══════════════════════════════════════════════════════════════════════════════
// PORT 1:1 từ nguồn 2019.6.InBrandCloud (V21 — idn.Skycic.InBrand)
// Ba bảng lõi của nghiệp vụ tem/truy xuất nguồn gốc:
//   Inv_GenTimes             — lần sinh số tem (cấp tem)
//   Inv_InventoryBox         — mã block tem (BoxNo = mã BLOCK, KHÔNG dịch "thùng")
//   Inv_InventoryVerifiedID  — tem xác thực (quản lý tem)
// Tên cột giữ NGUYÊN VĂN tên cột DB nguồn để đo parity cột được bằng máy.
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Lần sinh số tem — port 1:1 bảng <c>Inv_GenTimes</c>.
/// Nguồn cột: idn.Skycic.InBrand.Common/Models/Inv_GenTimes.cs:11-71 (32 cột).
/// Tên bảng DB thật: idn.Skycic.InBrand.Constants/Const.Main.cs:411 (<c>Inv_GenTimes</c>).
/// Màn nguồn: idn.Skycic.InBrand.Web/Views/Inv_GenTimes/Index.cshtml:7 ("QUẢN LÝ SINH SỐ").
/// </summary>
public class GenTimes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                     // khoá multi-tenant của app đích (không có ở nguồn)

    // ── Khoá + định danh tổ chức (Inv_GenTimes.cs:11-17) ─────────────────────
    public string GenTimesNo { get; set; } = "";        // Mã lần sinh số — khoá nghiệp vụ (Index.cshtml:122,162)
    public string? NetworkID { get; set; }              // Mã mạng lưới (multi-network của nguồn)
    public string? OrgID { get; set; }                  // Mã tổ chức — ô tìm "Mã tổ chức" (Index.cshtml:53)
    public string? PrintTempCode { get; set; }          // Mã mẫu tem in — ghép ConfigDomain khi xuất Excel (Controller:154)

    // ── Mẫu tem / thương hiệu (Inv_GenTimes.cs:19-27) ────────────────────────
    public string? ConfigDomain { get; set; }           // Tên miền tra cứu, nối trước PrintTempCode (Controller:154)
    public string? PrintTempBody { get; set; }          // Thân mẫu tem (HTML)
    public string? NNTName { get; set; }                // Tên công ty (nguồn ghi rõ ở :23)
    public string? LogoFilePath { get; set; }           // Logo
    public string? BackgroundFilePath { get; set; }     // Ảnh nền tem

    // ── Hàng hoá được dán tem (Inv_GenTimes.cs:29-31) ────────────────────────
    public string? ProductCode { get; set; }            // Mã hàng hoá
    public string? ProductName { get; set; }            // Tên hàng hoá

    // ── Loại tem + cờ (Inv_GenTimes.cs:33-39) ────────────────────────────────
    public string? QRType { get; set; }                 // Loại tem — cột lưới "Loại temp" (Index.cshtml:128,169)
    public string? QRTemplate { get; set; }             // Mã URL template
    public string? FlagMap { get; set; }                // Cờ ghép thông tin sản phẩm (1-ghép, 0-không)
    public string? FlagPIN { get; set; }                // 1 = sinh có PIN, 0 = không PIN (Index.cshtml:137,179)

    // ── Số lượng + ghi chú (Inv_GenTimes.cs:41-43) ───────────────────────────
    public int Qty { get; set; }                        // SL tem xác thực SP (Index.cshtml:134,175)
    public string? Remark { get; set; }                 // Ghi chú (Index.cshtml:140,182)

    // ── Vết tạo (Inv_GenTimes.cs:45-47) ──────────────────────────────────────
    public DateTime? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }               // Người tạo (Index.cshtml:131,172)

    // ── Lệnh in (Inv_GenTimes.cs:49-53, 67-71 — mốc 20210401/20210603) ───────
    public string? PrintOrdNo { get; set; }             // Mã đơn hàng in
    public int? QtyPrintStart { get; set; }             // Giá trị bắt đầu của lệnh in
    public int? QtyPrintEnd { get; set; }               // Giá trị kết thúc của lệnh in
    public int? QtyPrintTotal { get; set; }             // Tổng số lượng của đơn hàng
    public int? QtyPrintedTotal { get; set; }           // Tổng số lượng đã in
    public int? QtyPrintRemain { get; set; }            // Số lượng còn lại phải in
    public string? OrderSRNoSys { get; set; }           // Mã đơn hàng mua (20210603)

    // ── Lô sản xuất (Inv_GenTimes.cs:59-65) ──────────────────────────────────
    public string? ProductionLotNo { get; set; }        // Lô sản xuất
    public DateTime? ProductionDate { get; set; }       // Ngày sản xuất
    public string? ShiftInCode { get; set; }            // Ca sản xuất
    public string? UserKCS { get; set; }                // KCS

    // ── Vết sửa cuối (Inv_GenTimes.cs:55-57) — LÀ cột "Ngày sinh số" của lưới
    // Bẫy: lưới hiển thị LogLUDTimeUTC chứ KHÔNG phải CreateDTimeUTC
    // (Index.cshtml:159 ReturnDateTimeUtcToLocalTime(it.LogLUDTimeUTC));
    // where-clause lọc ngày cũng dùng LogLUDTimeUTC (Controller:205,211).
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Mã BLOCK tem — port 1:1 bảng <c>Inv_InventoryBox</c>.
/// Nguồn cột: idn.Skycic.InBrand.Common/Models/Inv_InventoryBox.cs:11-31 (11 cột);
/// tên cột DB: idn.Skycic.InBrand.Constants/Const.Main.cs:2082-2094.
/// Màn nguồn: idn.Skycic.InBrand.Web/Views/Inv_InventoryBox/Index.cshtml:9 ("QUẢN LÝ MÃ HỘP").
/// Thuật ngữ: <c>BoxNo</c> = mã BLOCK tem (nguồn gọi "hộp"), KHÔNG phải "thùng" —
/// "thùng" ở nguồn là <c>CanNo</c> (bảng Inv_InventoryCarton), một bảng khác.
/// </summary>
public class InventoryBox : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                     // khoá multi-tenant của app đích

    public string BoxNo { get; set; } = "";             // Mã block — khoá nghiệp vụ (Controller:283,375)
    public string? NetworkID { get; set; }              // Mã mạng lưới (_Create.cshtml:15)
    public string? OrgID { get; set; }                  // Mã tổ chức — ô tìm (Index.cshtml:58; Controller:351)
    public string? GenTimesBoxNo { get; set; }          // Mã lần sinh block, lấy từ Seq_Common (Controller:149,167)
    public string? SecretNo { get; set; }               // Mã bảo mật của block
    public string? QR_BoxNo { get; set; }               // Mã QR block — cột lưới + ô tìm (Index.cshtml:134,181,216)
    public string? FlagMap { get; set; }                // 0 = chưa nhập kho, 1 = đã nhập kho (Index.cshtml:126-127,219-226)
    public string? FlagUsed { get; set; }               // 0 = chưa in, 1 = đã in (Index.cshtml:108-109,229-236)
    public string? Remark { get; set; }
    public DateTime? LogLUDTimeUTC { get; set; }        // Ngày tạo hiển thị trên lưới (Index.cshtml:210,217)
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Tem xác thực — port 1:1 bảng <c>Inv_InventoryVerifiedID</c>.
/// Nguồn cột: idn.Skycic.InBrand.Common/Models/Inv_InventoryVerifiedID.cs:11-152 (78 thuộc tính).
/// Màn nguồn: idn.Skycic.InBrand.Web/Views/Inv_InventoryVerifiedID/Index.cshtml:9
/// ("QUẢN LÝ THÔNG TIN XÁC THỰC KHO"), quyền <c>MENU_QL_XAC_THUC_TT_SAN_PHAM</c>
/// (Inv_InventoryVerifiedIDController.cs:28).
/// Các thuộc tính tiền tố <c>mg_ / mp_ / mc_ / mma_</c> ở nguồn là cột KẾT QUẢ JOIN
/// (Mst_Agent / Mst_Product / Mst_Customer / Mst_MarketArea), không nằm trong bảng —
/// nên ở đích khai <c>[NotMapped]</c> và nạp lúc đọc, không lưu trùng.
/// </summary>
public class InventoryVerifiedId : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }                     // khoá multi-tenant của app đích

    // ── Khoá tem + PIN (:11-19) ──────────────────────────────────────────────
    public string IDNo { get; set; } = "";              // Mã xác thực — ô tìm + cột lưới (Index.cshtml:74,203)
    public string? PIN { get; set; }                     // Mã PIN cào (Index.cshtml:236)
    public string? NetworkID { get; set; }
    public string? OrgID { get; set; }                   // Mã tổ chức quản lý (Index.cshtml:84-95, cột ORG)

    // ── Sản phẩm + lô sản xuất (:21-29) ──────────────────────────────────────
    public string? ProductCode { get; set; }             // Mã sản phẩm ghép với IDNo (Controller:187)
    public string? ProductionLotNo { get; set; }         // Lô sản xuất (Index.cshtml:221)
    public DateTime? ProductionDate { get; set; }        // Ngày sản xuất (Index.cshtml:218)
    public string? ShiftInCode { get; set; }             // Ca sản xuất (Index.cshtml:224)
    public string? UserKCS { get; set; }                 // KCS (Index.cshtml:227)

    // ── Đóng block / đóng thùng (:31-33) ─────────────────────────────────────
    public string? BoxNo { get; set; }                   // Mã block chứa tem (Index.cshtml:212; Controller:195 like)
    public string? CanNo { get; set; }                   // Mã thùng chứa block (Index.cshtml:215; Controller:191 like)

    // ── Vết tạo / sửa (:35-41) ───────────────────────────────────────────────
    public DateTime? CreateDTimeUTC { get; set; }
    public string? CreateBy { get; set; }                // Người map xác thực (Index.cshtml:233)
    public DateTime? LUDTimeUTC { get; set; }
    public string? LUBy { get; set; }

    // ── Ba mốc map: tem↔SP, tem↔block, block↔thùng (:43-53) ──────────────────
    public DateTime? MapIDDTimeUTC { get; set; }         // Ngày map xác thực — ô tìm từ/đến (Controller:205,211)
    public string? MapIDBy { get; set; }
    public DateTime? MapBoxDTimeUTC { get; set; }
    public string? MapBoxBy { get; set; }
    public DateTime? MapCanDTimeUTC { get; set; }
    public string? MapCanBy { get; set; }

    // ── Nhập / xuất kho tem (:55-65) ─────────────────────────────────────────
    public string? IF_InvInNo { get; set; }              // Mã phiếu nhập kho (Index.cshtml:246)
    public DateTime? InvInDTime { get; set; }            // Ngày nhập kho (Index.cshtml:246)
    public string? InvBy { get; set; }
    public string? IF_InvOutNo { get; set; }             // Mã phiếu xuất kho (Index.cshtml:257)
    public DateTime? InvOutDTime { get; set; }           // Ngày xuất kho (Index.cshtml:253)
    public string? InvOutBy { get; set; }

    // ── Khách hàng / đại lý (:67-71) ─────────────────────────────────────────
    public string? CustomerCode { get; set; }
    public string? CustomerCodeCurr { get; set; }
    public string? SecretNo { get; set; }

    // ── Bảo hành + đóng gói + in (:73-85) ────────────────────────────────────
    public DateTime? WarrantyDateStart { get; set; }     // Ngày kích hoạt bảo hành (Index.cshtml:238)
    public DateTime? PackageDate { get; set; }           // Thời điểm đóng gói (= thời điểm nhập kho)
    public DateTime? PrintDate { get; set; }
    public string? DealerNameUser { get; set; }          // Mã đại lý kích hoạt bảo hành (text) (Index.cshtml:262)
    public string? WarrantyNo { get; set; }              // STT kích hoạt bảo hành (Index.cshtml:265)
    public string? IVerifiedIDInOutNo { get; set; }      // Mã lần xuất ghép
    public string? PhoneNoUser { get; set; }             // SĐT KH nhập sau khi nhập PIN (Index.cshtml:268)

    // ── Bảy cờ trạng thái (:87-99) ───────────────────────────────────────────
    public string? FlagNG { get; set; }                  // tem lỗi
    public string? FlagMap { get; set; }                 // đã map với sản phẩm
    public string? FlagUI { get; set; }
    public string? FlagSales { get; set; }               // đã bán
    public string? FlagBox { get; set; }                 // đã đóng block
    public string? FlagCan { get; set; }                 // đã đóng thùng
    public string? FlagPIN { get; set; }                 // 1 = IDNo có kèm PIN, 0 = không

    // ── Ảnh bằng chứng kích hoạt tem trắng (:101-102 — mốc 20210224/25) ──────
    public string? ProofImagePath { get; set; }
    public string? ProofImagePathName { get; set; }

    // ── Kho lưu tem (:104-108 — mốc 20210227/20210312) ───────────────────────
    public string? OrgID_Inv { get; set; }
    public string? InvCode { get; set; }                 // Mã kho
    public string? InvName { get; set; }                 // Tên kho
    public string? FlagShow { get; set; }                // 1 = người dùng Phòng bán hàng, 0 = người dùng xưởng

    // ── Vết sửa cuối (:110-112) ──────────────────────────────────────────────
    public DateTime? LogLUDTimeUTC { get; set; }
    public string? LogLUBy { get; set; }

    // ── Loại tem (:135 — mốc 20201119) ───────────────────────────────────────
    public string? IDType { get; set; }                  // BOX = IDNo thuộc block, NORMAL = IDNo thường

    // ── Vết quét khi khách hàng bảo hành (:139-141 — mốc 20210915) ───────────
    public string? IPAddress { get; set; }               // IPAddress khi KHBH (Index.cshtml:272)
    public string? MapLatitude { get; set; }             // Vĩ độ vị trí KHBH (Index.cshtml:275)
    public string? MapLongitude { get; set; }            // Kinh độ vị trí KHBH (Index.cshtml:275)

    // ── Tem truyền vào từ app quét (:142-143 — mốc 20220601) ─────────────────
    public string? StampCode { get; set; }               // Tem truyền vào (IDNo/BoxNo/CanNo)
    public string? StampType { get; set; }               // Loại tem truyền vào: ID/BOX/CAN

    // ── Phiếu xuất + xe giao hàng (:146-152 — mốc 20230712) ──────────────────
    public string? RefNoSys { get; set; }
    public string? CustomerName { get; set; }
    public string? AreaName { get; set; }
    public string? PlateNo { get; set; }                 // Biển số xe giao
    public string? MoocNo { get; set; }                  // Số mooc
    public string? DriverName { get; set; }
    public string? DriverPhoneNo { get; set; }

    // ── Cột KẾT QUẢ JOIN ở nguồn (:115-133, 137-138) — KHÔNG lưu trong bảng ──
    // Nguồn lấy qua join Mst_Agent / Mst_Product / Mst_Customer / Mst_MarketArea.
    // Ở đích nạp lúc đọc từ navigation Product (xem VerifiedIdController.Index).
    [NotMapped] public string? mg_AgentCode { get; set; }
    [NotMapped] public string? mg_AgentName { get; set; }
    [NotMapped] public string? mp_ProductCode { get; set; }
    [NotMapped] public string? mp_ProductName { get; set; }      // Tên sản phẩm trên lưới (Index.cshtml:209,284)
    [NotMapped] public string? mp_ProductCodeUser { get; set; }  // Mã SP người dùng thấy (Index.cshtml:206,283)
    [NotMapped] public string? mg_MST { get; set; }              // Mã số thuế tổ chức quản lý (Index.cshtml:241)
    [NotMapped] public string? mg_NNTFullName { get; set; }      // Tên tổ chức quản lý (Index.cshtml:244)
    [NotMapped] public string? QR_PIN { get; set; }              // Link QR của mã PIN
    [NotMapped] public string? mc_CustomerCodeSys { get; set; }
    [NotMapped] public string? mc_CustomerCode { get; set; }     // Đại lý mua (Index.cshtml:259)
    [NotMapped] public string? mc_CustomerName { get; set; }     // Tên đại lý mua (Index.cshtml:259)
    [NotMapped] public string? mma_AreaCode { get; set; }        // Mã vùng thị trường theo khách hàng
    [NotMapped] public string? mma_AreaName { get; set; }        // Tên vùng thị trường theo khách hàng

    // Liên kết sang danh mục sản phẩm sẵn có của app đích (nguồn dùng Mst_Product).
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
}
