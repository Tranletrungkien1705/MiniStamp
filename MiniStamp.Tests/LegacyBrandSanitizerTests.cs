using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using Xunit;

namespace MiniStamp.Tests;

/// <summary>Kiểm thử bộ làm sạch dữ liệu thương hiệu cũ (idempotent boot-time DB sanitizer).</summary>
public class LegacyBrandSanitizerTests
{
    private static (AppDbContext db, SqliteConnection conn) NewDb()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(conn).Options;
        var db = new AppDbContext(opt, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        db.Database.EnsureCreated();
        return (db, conn);
    }

    [Fact]
    public async Task SanitizeLegacyBrandDataAsync_RewritesLegacyInbrandRows_AndIsIdempotent()
    {
        var (db, conn) = NewDb();
        using (conn)
        {
            db.InventoryBoxes.AddRange(
                new InvInventoryBox
                {
                    BoxNo = "BOX20260001",
                    QR_BoxNo = "https://inbrand.vn/box/BOX20260001",
                    Remark = "Seed legacy inbrand.vn"
                },
                new InvInventoryBox
                {
                    BoxNo = "BOX20260002",
                    QR_BoxNo = "https://ministamp.onrender.com/box/BOX20260002"
                });

            db.MstNetworks.Add(new MstNetwork
            {
                NetworkID = "NET-LEGACY",
                NetworkName = "Network Legacy",
                GroupNetworkID = "GRP.INBRAND",
                CoreAddr = "https://core.inbrand.vn",
                PingAddr = "https://ping.inbrand.vn",
                XSysAddr = "https://xsys.inbrand.vn",
                WSUrlAddr = "https://ws.inbrand.vn",
                WSUrlAddrNew = "https://ws2.inbrand.vn",
                DBUrlAddr = "db://inbrand-net001",
                SolutionCode = "INBRAND"
            });

            db.SysUsers.Add(new SysUser
            {
                UserCode = "ops@inbrand.vn",
                UserName = "Ops User",
                EMail = "ops@inbrand.vn",
                ACEmail = "ops@inbrand.vn"
            });

            db.MstDealers.Add(new MstDealer
            {
                DLCode = "DL-OLD-01",
                DLName = "Dealer Old",
                DLEmail = "dealer@inbrand.vn"
            });

            db.MstNNTs.Add(new MstNNT
            {
                MST = "0109998888",
                NNTFullName = "Legacy Corp",
                ContactEmail = "contact@inbrand.vn",
                Website = "https://inbrand.vn/portal",
                SolutionCode = "INBRAND"
            });

            db.MstCTEs.Add(new MstCte
            {
                CTECode = "CTE-OLD",
                CTEDesc = "Legacy CTE",
                APIsLink = "https://inbrand.vn/api/cte"
            });

            db.InventoryVerifiedIDs.Add(new InvInventoryVerifiedID
            {
                IDNo = "ID-OLD-001",
                QR_PIN = "https://inbrand.vn/verify?code=ID-OLD-001"
            });

            db.RptSvSysUsers.Add(new RptSvSysUser
            {
                UserCode = "rpt@inbrand.vn",
                UserName = "Report User"
            });

            db.RptSvSysUserInGroups.Add(new RptSvSysUserInGroup
            {
                GroupCode = "GRP-RPT",
                UserCode = "rpt@inbrand.vn",
                su_UserCode = "rpt@inbrand.vn"
            });

            db.GeneratedQrCodes.Add(new GeneratedQrCode
            {
                QrContent = "https://inbrand.vn/box/BOX20260001",
                QrCodeBase64 = "data:image/png;base64,AAAA"
            });

            db.InvInventorySecrets.Add(new InvInventorySecret
            {
                SerialNo = "SER-OLD-01",
                QR_SerialNo = "https://inbrand.vn/verify?code=SER-OLD-01"
            });

            await db.SaveChangesAsync();

            var firstRunUpdated = await Seeder.SanitizeLegacyBrandDataAsync(db);
            Assert.True(firstRunUpdated >= 11, $"Expected >= 11 sanitized rows, got {firstRunUpdated}");

            var box1 = await db.InventoryBoxes.IgnoreQueryFilters().FirstAsync(x => x.BoxNo == "BOX20260001");
            var box2 = await db.InventoryBoxes.IgnoreQueryFilters().FirstAsync(x => x.BoxNo == "BOX20260002");
            Assert.Equal("https://ministamp-adcz.onrender.com/box/BOX20260001", box1.QR_BoxNo);
            Assert.Equal("https://ministamp-adcz.onrender.com/box/BOX20260002", box2.QR_BoxNo);
            Assert.DoesNotContain("inbrand.vn", box1.Remark ?? "", StringComparison.OrdinalIgnoreCase);

            var net = await db.MstNetworks.IgnoreQueryFilters().FirstAsync(x => x.NetworkID == "NET-LEGACY");
            Assert.Equal("GRP.VINACORE", net.GroupNetworkID);
            Assert.Equal("https://core.vinacore.vn", net.CoreAddr);
            Assert.Equal("db://vinacore-net001", net.DBUrlAddr);
            Assert.Equal("VINACORE", net.SolutionCode);

            var usr = await db.SysUsers.IgnoreQueryFilters().FirstAsync();
            Assert.Equal("ops@vinacore.vn", usr.UserCode);
            Assert.Equal("ops@vinacore.vn", usr.EMail);
            Assert.Equal("ops@vinacore.vn", usr.ACEmail);

            var dealer = await db.MstDealers.IgnoreQueryFilters().FirstAsync(x => x.DLCode == "DL-OLD-01");
            Assert.Equal("dealer@vinacore.vn", dealer.DLEmail);

            var nnt = await db.MstNNTs.IgnoreQueryFilters().FirstAsync(x => x.MST == "0109998888");
            Assert.Equal("contact@vinacore.vn", nnt.ContactEmail);
            Assert.Equal("https://ministamp-adcz.onrender.com/portal", nnt.Website);
            Assert.Equal("VINACORE", nnt.SolutionCode);

            var cte = await db.MstCTEs.IgnoreQueryFilters().FirstAsync(x => x.CTECode == "CTE-OLD");
            Assert.Equal("https://ministamp-adcz.onrender.com/api/cte", cte.APIsLink);

            var vid = await db.InventoryVerifiedIDs.IgnoreQueryFilters().FirstAsync(x => x.IDNo == "ID-OLD-001");
            Assert.Equal("https://ministamp-adcz.onrender.com/verify?code=ID-OLD-001", vid.QR_PIN);

            var rptUser = await db.RptSvSysUsers.IgnoreQueryFilters().FirstAsync();
            Assert.Equal("rpt@vinacore.vn", rptUser.UserCode);

            var rptUg = await db.RptSvSysUserInGroups.IgnoreQueryFilters().FirstAsync();
            Assert.Equal("rpt@vinacore.vn", rptUg.UserCode);
            Assert.Equal("rpt@vinacore.vn", rptUg.su_UserCode);

            var qr = await db.GeneratedQrCodes.IgnoreQueryFilters().FirstAsync();
            Assert.Equal("https://ministamp-adcz.onrender.com/box/BOX20260001", qr.QrContent);

            var sec = await db.InvInventorySecrets.IgnoreQueryFilters().FirstAsync(x => x.SerialNo == "SER-OLD-01");
            Assert.Equal("https://ministamp-adcz.onrender.com/verify?code=SER-OLD-01", sec.QR_SerialNo);

            // Đảm bảo không còn bất kỳ chuỗi "inbrand.vn" nào trong toàn bộ các bảng đã quét
            Assert.DoesNotContain(await db.InventoryBoxes.IgnoreQueryFilters().Select(x => x.QR_BoxNo ?? "").ToListAsync(), s => s.Contains("inbrand.vn", StringComparison.OrdinalIgnoreCase));

            // Lần chạy thứ 2 phải idempotent (0 bản ghi sửa thêm)
            var secondRunUpdated = await Seeder.SanitizeLegacyBrandDataAsync(db);
            Assert.Equal(0, secondRunUpdated);
        }
    }
}
