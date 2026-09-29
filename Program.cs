using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Serilog;

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;   // giữ claim gốc từ MiniSSO
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
FleetObs.ConfigureLogger("ministamp");

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=ministamp.db";
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (DbUtil.IsPostgres(conn)) o.UseNpgsql(DbUtil.ToNpgsql(conn));
    else o.UseSqlite(conn);
});
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<IStampService, StampService>();
builder.Services.AddHttpClient();   // đồng bộ danh mục từ MiniPIM
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
// SSO chung: tin token MiniSSO (OIDC RS256).
var ssoAuthority = Environment.GetEnvironmentVariable("SSO_AUTHORITY") ?? "https://minisso.onrender.com";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.Authority = ssoAuthority;
    o.RequireHttpsMetadata = ssoAuthority.StartsWith("https");
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = ssoAuthority,
        ValidateAudience = false, ValidateLifetime = true, NameClaimType = "name", RoleClaimType = "role"
    };
});
builder.Services.AddAuthorization();
builder.Services.AddFleetObs();
builder.Services.AddControllersWithViews();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    await Seeder.SeedAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());

app.UseFleetObs();
FleetObs.ReportLicense(ssoAuthority, "ministamp");
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// SSO chung: endpoint xác thực bằng token MiniSSO.
app.MapGet("/api/whoami", (ClaimsPrincipal u) => Results.Ok(new
{
    app = "ministamp",
    sub = u.FindFirst("sub")?.Value, name = u.Identity?.Name ?? u.FindFirst("name")?.Value,
    email = u.FindFirst("email")?.Value, tenant = u.FindFirst("tenant")?.Value,
    roles = u.FindAll("role").Select(c => c.Value)
})).RequireAuthorization();

// Multi-tenant (admin): org = cookie org_key / header X-Api-Key. Trang tra cứu công khai KHÔNG cần.
app.Use(async (ctx, next) =>
{
    var key = ctx.Request.Headers["X-Api-Key"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(key)) ctx.Request.Cookies.TryGetValue(TenantContext.CookieName, out key);
    if (!string.IsNullOrWhiteSpace(key))
    {
        using var lookup = app.Services.CreateScope();
        var ldb = lookup.ServiceProvider.GetRequiredService<AppDbContext>();
        var org = await ldb.Orgs.FirstOrDefaultAsync(o => o.ApiKey == key);
        if (org != null) ctx.RequestServices.GetRequiredService<ITenantContext>().OrgId = org.Id;
    }
    await next();
});

app.UseStaticFiles();
app.MapGet("/healthz", () => "ok");

// API tra cứu tem công khai (cho app/ứng dụng bên thứ 3)
app.MapGet("/api/verify", async (string code, IStampService svc, HttpContext ctx) =>
{
    var r = await svc.VerifyAsync(code, ctx.Connection.RemoteIpAddress?.ToString());
    return Results.Ok(new
    {
        found = r.Found, genuine = r.Genuine, title = r.Title, message = r.Message,
        product = r.Product?.Name, manufacturer = r.Product?.Manufacturer,
        lot = r.Batch?.LotNo, mfgDate = r.Batch?.MfgDate.ToString("yyyy-MM-dd"),
        scanCount = r.Stamp?.ScanCount, warnings = r.Warnings
    });
});

// API tích hợp: MiniService tra tình trạng bảo hành xe theo VIN
app.MapGet("/api/warranty", async (string vin, IStampService svc) =>
{
    var w = await svc.WarrantyByVinAsync(vin);
    if (w is null || !w.Found) return Results.NotFound(new { vin, found = false });
    return Results.Ok(new
    {
        vin, found = true, active = w.Active, product = w.Product, qrId = w.QrId,
        warrantyEnd = w.WarrantyEnd?.ToString("yyyy-MM-dd"), daysLeft = w.DaysLeft
    });
});

// API tích hợp: MiniWMS nhập kho → phát nguyên lô tem chính hãng cho lô hàng (LotNo = số phiếu)
app.MapPost("/api/ext/wh-batch", async (WhBatchDto dto, IStampService svc, HttpContext ctx) =>
{
    if (string.IsNullOrWhiteSpace(dto.Product) || string.IsNullOrWhiteSpace(dto.LotNo))
        return Results.BadRequest(new { error = "Cần Product và LotNo." });
    if (dto.Quantity <= 0) return Results.BadRequest(new { error = "Số lượng phải > 0." });
    var (batchCode, quantity, firstQrId, product) = await svc.CreateWarehouseBatchAsync(
        dto.Product, dto.LotNo, dto.Quantity, dto.Manufacturer);
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    return Results.Ok(new
    {
        batchCode, quantity, product, firstQrId,
        sampleVerifyUrl = firstQrId is null ? null : $"{baseUrl}/Verify?code={firstQrId}"
    });
});

// API tích hợp: MiniShowroom giao xe → phát tem chính hãng + kích hoạt bảo hành theo VIN
app.MapPost("/api/ext/vehicle-stamp", async (VehicleStampDto dto, IStampService svc, HttpContext ctx) =>
{
    var (qrId, pin, product, warrantyEnd) = await svc.CreateVehicleStampAsync(
        dto.VehicleModel, dto.Vin, dto.Plate, dto.BuyerPhone);
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    return Results.Ok(new
    {
        qrId, pin, product,
        warrantyEnd = warrantyEnd?.ToString("yyyy-MM-dd"),
        verifyUrl = $"{baseUrl}/Verify?code={qrId}"
    });
});

// Đăng ký nhà sản xuất mới (nhận khách)
// Import hàng loạt Product thật từ Mst_CarModel (SQL nguồn 2010.HTC) — model xe = sản phẩm được dán tem/QR.
app.MapPost("/api/import/products", async (List<ImportProductDto> rows, AppDbContext db) =>
{
    if (rows is null || rows.Count == 0) return Results.BadRequest(new { error = "Không có dữ liệu import." });
    int added = 0, skipped = 0;
    foreach (var r in rows)
    {
        if (string.IsNullOrWhiteSpace(r.ModelCode) || string.IsNullOrWhiteSpace(r.ModelName)) { skipped++; continue; }
        var code = r.ModelCode.Trim();
        if (await db.Products.AnyAsync(p => p.Code == code)) { skipped++; continue; }
        db.Products.Add(new Product
        {
            Code = code, Name = r.ModelName.Trim(), Manufacturer = "Hyundai Thành Công",
            Description = r.SegmentType, WarrantyMonths = 36
        });
        added++;
    }
    await db.SaveChangesAsync();
    return Results.Ok(new { added, skipped, total = rows.Count });
});

app.MapPost("/api/orgs/register", async (RegisterOrgDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Name)) return Results.BadRequest(new { error = "Cần Name." });
    var org = new Org { Name = dto.Name.Trim(), ApiKey = "stp_" + Guid.NewGuid().ToString("N") };
    db.Orgs.Add(org);
    await db.SaveChangesAsync();
    return Results.Ok(new { orgId = org.Id, apiKey = org.ApiKey });
});

// ═══════════════════════════════════════════════════════════════════════════════
// API port 1:1 ba màn lõi 2019.6.InBrandCloud (V21). Tên trường giữ NGUYÊN VĂN tên cột
// DB nguồn (Const.Main.cs:1906/2082/2249) để đo parity cột được bằng máy.
// ═══════════════════════════════════════════════════════════════════════════════

// Inv_GenTimes — QUẢN LÝ SINH SỐ (Views/Inv_GenTimes/Index.cshtml)
// Lọc theo LogLUDTimeUTC, KHÔNG phải CreateDTimeUTC (Inv_GenTimesController.cs:205,211).
app.MapGet("/api/gentimes", async (string? fromdate, string? todate, int? page_, int? recordcount_, AppDbContext db) =>
{
    var page = page_ ?? 0;
    var recordcount = recordcount_ ?? 10;                 // BaseController.cs:125 PageSizeConfig = 10
    if (recordcount <= 0) recordcount = 10;
    var q = db.GenTimes.AsQueryable();
    if (DateTime.TryParse(fromdate, out var f)) q = q.Where(x => x.LogLUDTimeUTC >= f.Date);
    if (DateTime.TryParse(todate, out var t)) q = q.Where(x => x.LogLUDTimeUTC <= t.Date.AddDays(1).AddSeconds(-1));
    var itemCount = await q.CountAsync();
    var rows = await q.OrderByDescending(x => x.LogLUDTimeUTC)
        .Skip(page * recordcount).Take(recordcount)
        .Select(x => new
        {
            x.GenTimesNo, x.NetworkID, x.OrgID, x.PrintTempCode, x.ConfigDomain, x.PrintTempBody,
            x.NNTName, x.LogoFilePath, x.BackgroundFilePath, x.ProductCode, x.ProductName,
            x.QRType, x.QRTemplate, x.FlagMap, x.FlagPIN, x.Qty, x.Remark,
            x.CreateDTimeUTC, x.CreateBy, x.PrintOrdNo, x.QtyPrintStart, x.QtyPrintEnd,
            x.QtyPrintTotal, x.QtyPrintedTotal, x.QtyPrintRemain, x.OrderSRNoSys,
            x.ProductionLotNo, x.ProductionDate, x.ShiftInCode, x.UserKCS,
            x.LogLUDTimeUTC, x.LogLUBy
        }).ToListAsync();
    return Results.Ok(new { itemCount, page, recordcount, rows });
});

// Inv_InventoryBox — QUẢN LÝ MÃ BLOCK (Views/Inv_InventoryBox/Index.cshtml)
// qty = nTop (Inv_InventoryBoxController.cs:74), không phải điều kiện lọc cột.
app.MapGet("/api/inventoryboxes", async (string? orgid, int? qty_, string? fromdate, string? todate,
    string? tt, string? ttnk, string? qr_hop, AppDbContext db) =>
{
    var qty = qty_ ?? 100;
    if (qty <= 0) qty = 100;
    var q = db.InventoryBoxes.AsQueryable();
    if (!string.IsNullOrWhiteSpace(orgid)) q = q.Where(x => x.OrgID == orgid);
    if (!string.IsNullOrWhiteSpace(tt)) q = q.Where(x => x.FlagUsed == tt);      // trạng thái IN
    if (!string.IsNullOrWhiteSpace(ttnk)) q = q.Where(x => x.FlagMap == ttnk);   // trạng thái NHẬP KHO
    if (DateTime.TryParse(fromdate, out var f)) q = q.Where(x => x.LogLUDTimeUTC >= f.Date);
    if (DateTime.TryParse(todate, out var t)) q = q.Where(x => x.LogLUDTimeUTC <= t.Date.AddDays(1).AddSeconds(-1));
    if (!string.IsNullOrWhiteSpace(qr_hop)) q = q.Where(x => x.QR_BoxNo == qr_hop);   // "=" chứ không like
    var rows = await q.OrderByDescending(x => x.LogLUDTimeUTC).Take(qty)
        .Select(x => new
        {
            x.BoxNo, x.NetworkID, x.OrgID, x.GenTimesBoxNo, x.SecretNo, x.QR_BoxNo,
            x.FlagMap, x.FlagUsed, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
        }).ToListAsync();
    return Results.Ok(new { itemCount = rows.Count, nTop = qty, rows });
});

// Inv_InventoryVerifiedID — QUẢN LÝ THÔNG TIN XÁC THỰC KHO
// (Views/Inv_InventoryVerifiedID/Index.cshtml). Ô "canbox" ở nguồn nối AND cho CẢ CanNo và BoxNo
// (Inv_InventoryVerifiedIDController.cs:83-84, 191, 195) — port 1:1 giữ nguyên AND.
app.MapGet("/api/verifiedids", async (string? orgid, string? productcode, string? idno, string? canbox,
    string? mapiddtimeutcfrom, string? mapiddtimeutcto, int? page_, int? recordcount_, AppDbContext db) =>
{
    var page = page_ ?? 0;
    var recordcount = recordcount_ ?? 10;
    if (recordcount <= 0) recordcount = 10;
    var q = db.VerifiedIds.Include(x => x.Product).AsQueryable();
    if (!string.IsNullOrWhiteSpace(orgid)) q = q.Where(x => x.OrgID == orgid);
    if (!string.IsNullOrWhiteSpace(productcode))
        q = q.Where(x => x.Product != null && x.Product.Code == productcode);
    if (!string.IsNullOrWhiteSpace(canbox))
    {
        // EF.Functions.Like (KHÔNG .Contains): .Contains → instr() trên SQLite ⇒ phân biệt hoa/thường,
        // lệch hành vi like của SQL Server ở nguồn và trả 0 dòng mà build vẫn xanh.
        var cb = "%" + canbox.Replace("https://ministamp.local/b/", "").Replace("https://ministamp.local/c/", "") + "%";
        q = q.Where(x => x.CanNo != null && EF.Functions.Like(x.CanNo, cb));
        q = q.Where(x => x.BoxNo != null && EF.Functions.Like(x.BoxNo, cb));
    }
    if (!string.IsNullOrWhiteSpace(idno))
    {
        var s2 = "%" + idno.Replace("https://ministamp.local/p/", "") + "%";
        q = q.Where(x => EF.Functions.Like(x.IDNo, s2));
    }
    if (DateTime.TryParse(mapiddtimeutcfrom, out var f)) q = q.Where(x => x.MapIDDTimeUTC >= f.Date);
    if (DateTime.TryParse(mapiddtimeutcto, out var t)) q = q.Where(x => x.MapIDDTimeUTC <= t.Date.AddDays(1).AddSeconds(-1));
    var itemCount = await q.CountAsync();
    var rows = await q.OrderByDescending(x => x.MapIDDTimeUTC)
        .Skip(page * recordcount).Take(recordcount)
        .Select(x => new
        {
            x.IDNo, x.PIN, x.NetworkID, x.OrgID, x.ProductCode, x.ProductionLotNo, x.ProductionDate,
            x.ShiftInCode, x.UserKCS, x.BoxNo, x.CanNo, x.CreateDTimeUTC, x.CreateBy, x.LUDTimeUTC, x.LUBy,
            x.MapIDDTimeUTC, x.MapIDBy, x.MapBoxDTimeUTC, x.MapBoxBy, x.MapCanDTimeUTC, x.MapCanBy,
            x.IF_InvInNo, x.InvInDTime, x.InvBy, x.IF_InvOutNo, x.InvOutDTime, x.InvOutBy,
            x.CustomerCode, x.CustomerCodeCurr, x.SecretNo, x.WarrantyDateStart, x.PackageDate, x.PrintDate,
            x.DealerNameUser, x.WarrantyNo, x.IVerifiedIDInOutNo, x.PhoneNoUser,
            x.FlagNG, x.FlagMap, x.FlagUI, x.FlagSales, x.FlagBox, x.FlagCan, x.FlagPIN,
            x.ProofImagePath, x.ProofImagePathName, x.OrgID_Inv, x.InvCode, x.InvName, x.FlagShow,
            x.LogLUDTimeUTC, x.LogLUBy, x.IDType, x.IPAddress, x.MapLatitude, x.MapLongitude,
            x.StampCode, x.StampType, x.RefNoSys, x.CustomerName, x.AreaName,
            x.PlateNo, x.MoocNo, x.DriverName, x.DriverPhoneNo,
            // cột KẾT QUẢ JOIN ở nguồn (Mst_Product / Mst_Customer / Mst_Agent / Mst_MarketArea)
            mp_ProductCode = x.Product != null ? x.Product.Code : null,
            mp_ProductCodeUser = x.Product != null ? x.Product.Code : null,
            mp_ProductName = x.Product != null ? x.Product.Name : null,
            mg_AgentCode = x.OrgID, mg_AgentName = (string?)null,
            mg_MST = (string?)null, mg_NNTFullName = x.Product != null ? x.Product.Manufacturer : null,
            mc_CustomerCodeSys = x.CustomerCode, mc_CustomerCode = x.CustomerCode, mc_CustomerName = x.CustomerName,
            mma_AreaCode = (string?)null, mma_AreaName = x.AreaName,
            QR_PIN = x.PIN
        }).ToListAsync();
    return Results.Ok(new { itemCount, page, recordcount, rows });
});


// ═══════════════════════════════════════════════════════════════════════════════
// API port 1:1 ĐỢT 2 — ba màn vòng đời tem (cấp phát → xuất kho → tra cứu lịch sử).
// Tên trường giữ NGUYÊN VĂN tên cột DB nguồn để đo parity cột được bằng máy.
// ═══════════════════════════════════════════════════════════════════════════════

// Inv_InventorySecret — QUẢN LÝ CẤP SỐ IN TEM (Views/Inv_InventorySecret/Index.cshtml)
// Bộ lọc CỐ ĐỊNH FlagUsed = '0' (Inv_InventorySecretController.cs:69, where-clause :353-365);
// "qty" là TOP N bản ghi lấy về, KHÔNG phải điều kiện lọc theo cột.
app.MapGet("/api/inventorysecrets", async (string? qty, int? page_, int? recordcount_, AppDbContext db) =>
{
    var page = page_ ?? 0;
    var recordcount = recordcount_ ?? 10;                 // BaseController.cs:125 PageSizeConfig = 10
    if (recordcount <= 0) recordcount = 10;
    if (!int.TryParse(qty, out var iQty) || iQty <= 0)
        return Results.BadRequest(new { error = "Chưa nhập số lượng in!" });   // Index.cshtml:238
    if (iQty > 100000)
        return Results.BadRequest(new { error = "số lượng nhập <= 100000" });  // Index.cshtml:243

    var lic = await db.InvoiceLicenses.FirstOrDefaultAsync();
    long tongQty = lic?.TotalQty ?? 0, daPhatHanh = lic?.TotalQtyIssued ?? 0, daDung = lic?.TotalQtyUsed ?? 0;
    var conLai = tongQty - daPhatHanh;                    // nguồn :48 — dùng ĐÃ PHÁT HÀNH, không phải ĐÃ DÙNG
    if (iQty > conLai)
        return Results.BadRequest(new { error = $"Chọn số lượng in <= Số lượng còn lại ({conLai:N0})" });

    if (recordcount > iQty) recordcount = iQty;           // nguồn :60-63
    var batDau = page * recordcount;
    var layVe = (iQty - batDau) > recordcount ? recordcount : iQty - batDau;   // nguồn :72-81
    if (layVe < 0) layVe = 0;

    var q = db.InventorySecrets.Where(x => x.FlagUsed == "0");
    var itemCount = await q.CountAsync();
    if (itemCount > iQty) itemCount = iQty;               // nguồn :107-110
    var rows = await q.OrderBy(x => x.SerialNo).Skip(batDau).Take(layVe)
        .Select(x => new
        {
            x.SerialNo, x.NetworkID, x.MST, x.OrgID, x.GenTimesNo, x.SecretNo,
            x.QR_SerialNo, x.FlagMap, x.FlagUsed, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
        }).ToListAsync();
    return Results.Ok(new
    {
        itemCount, page, recordcount,
        license = new { TotalQty = tongQty, TotalQtyIssued = daPhatHanh, TotalQtyUsed = daDung, conLai },
        rows
    });
});

// InvF_InventoryOutHist — PHIẾU XUẤT KHO (API thuần: InvFInventoryOutHistController.cs)
// Thứ tự CHỐT: CreateDTimeUTC desc (InventoryForm.cs:11034). Trả kèm 2 bảng con như RT nguồn.
app.MapGet("/api/outhists", async (string? invouthistno, string? mst, string? status, string? plateno,
    int? page_, int? recordcount_, AppDbContext db) =>
{
    var page = page_ ?? 0;
    var recordcount = recordcount_ ?? 10;
    if (recordcount <= 0) recordcount = 10;
    var q = db.OutHists.AsQueryable();
    if (!string.IsNullOrWhiteSpace(invouthistno))
    {
        var s = "%" + InBrandConst2.EscapeLike(invouthistno) + "%";
        q = q.Where(x => EF.Functions.Like(x.IF_InvOutHistNo, s));   // Like, KHÔNG .Contains (bẫy #18)
    }
    if (!string.IsNullOrWhiteSpace(mst)) q = q.Where(x => x.MST == mst);
    if (!string.IsNullOrWhiteSpace(status))
    {
        // Xem chú thích dài ở OutHistController.Index: SQLite `=` phân biệt hoa/thường (collation
        // BINARY) trong khi SQL Server ở nguồn thì KHÔNG ⇒ dùng LIKE không wildcard.
        var st = InBrandConst2.EscapeLike(status);
        q = q.Where(x => x.IF_InvOutHistStatus != null && EF.Functions.Like(x.IF_InvOutHistStatus, st));
    }
    if (!string.IsNullOrWhiteSpace(plateno))
    {
        var s = "%" + InBrandConst2.EscapeLike(plateno) + "%";
        q = q.Where(x => x.PlateNo != null && EF.Functions.Like(x.PlateNo, s));
    }
    var itemCount = await q.CountAsync();
    var rows = await q.OrderByDescending(x => x.CreateDTimeUTC).Skip(page * recordcount).Take(recordcount)
        .Select(x => new
        {
            x.IF_InvOutHistNo, x.NetworkID, x.MST, x.FormOutType, x.InvOutType, x.InvCode, x.PMType,
            x.InvFOutType, x.PlateNo, x.MoocNo, x.DriverName, x.DriverPhoneNo, x.AgentCode, x.CustomerName,
            x.CreateDTimeUTC, x.CreateBy, x.LUDTime, x.LUBy, x.ApprDTimeUTC, x.ApprBy,
            // Cột DB thật là IF_InvOutHistStatus; model nguồn gọi lệch IF_InvOutFGStatus (:51)
            // ⇒ trả CẢ HAI tên, cùng một giá trị, để cả hai phép đo parity đều nhận.
            x.IF_InvOutHistStatus, IF_InvOutFGStatus = x.IF_InvOutHistStatus,
            x.Remark, x.LogLUDTimeUTC, x.LogLUBy, x.FlagAppr
        }).ToListAsync();
    var nos = rows.Select(r => r.IF_InvOutHistNo).ToList();
    var dtl = await db.OutHistDtls.Where(d => nos.Contains(d.IF_InvOutHistNo))
        .Select(d => new { d.IF_InvOutHistNo, d.PartCode, d.NetworkID, d.Qty,
                           d.IF_InvOutHistStatusDtl, d.LogLUDTimeUTC, d.LogLUBy }).ToListAsync();
    var ser = await db.OutHistSerials.Where(s => nos.Contains(s.IF_InvOutHistNo))
        .Select(s => new { s.IF_InvOutHistNo, s.PartCode, s.SerialNo, s.NetworkID,
                           s.IF_InvOutHistPrevNo, s.FlagInitBase, s.FlagCurrent,
                           s.IF_InvOutHistISStatus, s.LogLUDTimeUTC, s.LogLUBy }).ToListAsync();
    return Results.Ok(new
    {
        itemCount, page, recordcount,
        Lst_InvF_InventoryOutHist = rows,
        Lst_InvF_InventoryOutHistDtl = dtl,
        Lst_InvF_InventoryOutHistInstSerial = ser
    });
});

// Inv_InventoryVerifiedIDHist — LỊCH SỬ XUẤT KHO THEO MÃ TEM
// (API thuần: InvInventoryVerifiedIDController.cs, WA_Inv_InvVerifiedID_OutHistByIDNo_Get :24).
// Logic 4 bước port 1:1 từ XuatGhep.cs:2102-2221 — dùng lại đúng controller đã port để không
// nhân đôi nghiệp vụ (nguồn cũng dùng chung một hàm biz cho mọi kênh gọi).
app.MapGet("/api/stampouthist", async (string? idno, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(idno))
        // Nguồn THROW khi IDNo rỗng (XuatGhep.cs:2092-2100), không trả rỗng.
        return Results.BadRequest(new { error = InBrandConst2.ErrEmptyIDNo });
    var ctrl = new StampOutHistController(db);
    var kq = await ctrl.Index(idno) as ViewResult;
    var items = (List<VerifiedIdOutHistItem>)(kq!.Model!);
    return Results.Ok(new { IDNo = idno.Trim(), ListResult = items });
});

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();

record RegisterOrgDto(string Name);
record VehicleStampDto(string VehicleModel, string? Vin, string? Plate, string? BuyerPhone);
record WhBatchDto(string Product, string LotNo, int Quantity, string? Manufacturer);
record ImportProductDto(string? ModelCode, string? ModelName, string? SegmentType, string? FlagActive);
