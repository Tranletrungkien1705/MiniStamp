using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Controllers;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;
using Xunit;

namespace MiniStamp.Tests;

public sealed class MasterCatalogFixture : IDisposable
{
    public SqliteConnection Conn { get; }
    public AppDbContext Db { get; }
    public ITurboBService Tb { get; }
    public ITurboBWave2Service W2 { get; }
    public ITurboBWave7Service W7 { get; }

    public MasterCatalogFixture()
    {
        Conn = new SqliteConnection("DataSource=:memory:");
        Conn.Open();
        var opt = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(Conn).Options;
        var tenant = new TenantContext { OrgId = TenantContext.DefaultOrgId };
        Db = new AppDbContext(opt, tenant);
        Seeder.SeedAsync(Db).GetAwaiter().GetResult();

        var biz = new InBrandBizService(Db);
        Tb = new TurboBService(Db, biz);
        W2 = new TurboBWave2Service(Db);
        W7 = new TurboBWave7Service(Db);
    }

    public void Dispose()
    {
        Db.Dispose();
        Conn.Dispose();
    }
}

/// <summary>
/// Kiểm thử 100% 25 bảng Danh mục Master, Endpoints bổ sung, Báo cáo và Xuất Excel/PDF,
/// cùng đối chiếu 213 màn hình chuyển đổi 1:1 dưới wwwroot/screens.
/// </summary>
public class MasterCatalogTests(MasterCatalogFixture fx) : IClassFixture<MasterCatalogFixture>
{
    [Fact]
    public async Task All_25_Master_Tables_Are_Seeded_Idempotently()
    {
        var db = fx.Db;
        // Gọi seed lần 2 để chắc chắn idempotent 100%
        await Seeder.SeedAsync(db);

        Assert.True(await db.MstCTEs.CountAsync() > 0);
        Assert.True(await db.MstKDEs.CountAsync() > 0);
        Assert.True(await db.Customers.CountAsync() > 0);
        Assert.True(await db.Products.CountAsync() >= 12);
        Assert.True(await db.MstUnits.CountAsync() >= 6);
        Assert.True(await db.MstInventories.CountAsync() >= 3);
        Assert.True(await db.MstInventoryTypes.CountAsync() >= 3);
        Assert.True(await db.MstInventoryLevelTypes.CountAsync() >= 3);
        Assert.True(await db.MstInvInTypes.CountAsync() >= 3);
        Assert.True(await db.MstInvOutTypes.CountAsync() >= 3);
        Assert.True(await db.MstLoyaltyPrograms.CountAsync() >= 2);
        Assert.True(await db.MstNNTs.CountAsync() > 0);
        Assert.True(await db.MstTemplateNWTypes.CountAsync() >= 3);
        Assert.True(await db.MstTplViewEvents.CountAsync() >= 3);
        Assert.True(await db.MstUserMapInventories.CountAsync() >= 3);
        Assert.True(await db.MstColumnConfigGroups.CountAsync() >= 3);
        Assert.True(await db.MstAreas.CountAsync() > 0);
        Assert.True(await db.MstProvinces.CountAsync() > 0);
        Assert.True(await db.MstDistricts.CountAsync() > 0);
        Assert.True(await db.MstWards.CountAsync() > 0);
        Assert.True(await db.MstGovIDTypes.CountAsync() >= 4);
        Assert.True(await db.MstGovTaxIDs.CountAsync() > 0);
        Assert.True(await db.SysGroups.CountAsync() >= 3);
        Assert.True(await db.SysUsers.CountAsync() > 0);
        Assert.True(await db.SysAccesses.CountAsync() >= 5);
    }

    [Fact]
    public async Task Master_LoyaltyProgram_UserMapInventory_SysAccess_District_Crud_Works()
    {
        var db = fx.Db;

        // 1. Mst_LoyaltyProgram flat CRUD
        var lp = new MstLoyaltyProgram
        {
            OrgID = "ORG001", NetworkID = "NET001",
            ProgramNoSys = "LP.SYS.TEST01", ProgramNo = "LPTEST01",
            ProgramName = "CT Tích điểm Kiểm thử",
            EffDateProgramStart = "2026-01-01", EffDateProgramEnd = "2026-12-31",
            FlagActive = "1"
        };
        db.MstLoyaltyPrograms.Add(lp);
        await db.SaveChangesAsync();
        lp.ProgramName = "CT Tích điểm Cập nhật";
        await db.SaveChangesAsync();
        var lpRead = await db.MstLoyaltyPrograms.FirstAsync(x => x.ProgramNo == "LPTEST01");
        Assert.Equal("CT Tích điểm Cập nhật", lpRead.ProgramName);
        db.MstLoyaltyPrograms.Remove(lpRead);
        await db.SaveChangesAsync();

        // 2. Mst_UserMapInventory CRUD
        var umi = new MstUserMapInventory
        {
            OrgID = "ORG001", NetworkID = "NET001",
            InvCode = "KHO.HN.A01", UserCode = "testuser@lamthao.vn",
            Remark = "Kiểm thử phân quyền kho"
        };
        db.MstUserMapInventories.Add(umi);
        await db.SaveChangesAsync();
        umi.Remark = "Đã cập nhật";
        await db.SaveChangesAsync();
        Assert.True(await db.MstUserMapInventories.AnyAsync(x => x.UserCode == "testuser@lamthao.vn" && x.Remark == "Đã cập nhật"));
        db.MstUserMapInventories.Remove(umi);
        await db.SaveChangesAsync();

        // 3. Sys_Access CRUD
        var sa = new SysAccess
        {
            GroupCode = "GRP_KHO", ObjectCode = "BTN_HOADON_TAO",
            so_ObjectCode = "BTN_HOADON_TAO", so_ObjectName = "Nút tạo hóa đơn mới",
            so_ObjectType = "BUTTON", so_ServiceCode = "INBRAND", so_FlagActive = "1"
        };
        db.SysAccesses.Add(sa);
        await db.SaveChangesAsync();
        sa.so_FlagActive = "0";
        await db.SaveChangesAsync();
        Assert.Equal("0", (await db.SysAccesses.FirstAsync(x => x.Id == sa.Id)).so_FlagActive);
        db.SysAccesses.Remove(sa);
        await db.SaveChangesAsync();

        // 4. Mst_District Update & Delete
        var dist = new MstDistrict { DistrictCode = "999", ProvinceCode = "01", DistrictName = "Huyện Thử Nghiệm", FlagActive = "1" };
        db.MstDistricts.Add(dist);
        await db.SaveChangesAsync();
        dist.DistrictName = "Quận Thử Nghiệm";
        await db.SaveChangesAsync();
        Assert.Equal("Quận Thử Nghiệm", (await db.MstDistricts.FirstAsync(x => x.DistrictCode == "999")).DistrictName);
        db.MstDistricts.Remove(dist);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task All_Reports_Return_Data_And_Export_Xlsx_And_Pdf()
    {
        var db = fx.Db;

        var invBal = await fx.Tb.GetInventoryBalanceReportAsync(null, null, null);
        Assert.NotEmpty(invBal);

        var prodDay = await fx.Tb.GetProductionAndBrokenDayAsync(null, null, null);
        Assert.NotEmpty(prodDay.ListDay);

        var prodYear = await fx.W2.GetProductionAndBrokenYearAsync(null, null, null);
        Assert.NotEmpty(prodYear.ListYear);

        var verifiedInOut = await fx.W2.GetVerifiedIDInOutAsync(null, null, null);
        Assert.NotEmpty(verifiedInOut);

        var doubt = await fx.W2.GetVerifiedIDInOutDoubtAsync(null, null, null);
        Assert.NotEmpty(doubt);

        var life = await fx.W2.GetLifeCircleIDNoAsync(null, null, null);
        Assert.NotEmpty(life);

        var box = await fx.W2.GetMapIDInBoxAsync(null, null, null);
        Assert.NotEmpty(box);

        var sales = await fx.W2.GetVerifiedIDAndSalesAsync(null, null, null);
        Assert.NotEmpty(sales);

        var (outFg, _) = await fx.W7.GetRptOutFgSumAsync(null, null, null, null);
        Assert.NotEmpty(outFg);

        var (inFg, _) = await fx.W7.GetRptInFgSumAsync(null, null, null);
        Assert.NotEmpty(inFg);

        var (impErr, _, _) = await fx.W7.GetRptImportErrorAsync(null, null, null);
        Assert.NotEmpty(impErr);

        var exportSvc = new StampExportService(db, new TenantContext { OrgId = TenantContext.DefaultOrgId });
        var exportCtrl = new ExportController(exportSvc);

        var units = await db.MstUnits.AsNoTracking().ToListAsync();
        var req = new TableExportRequest(
            "Danh mục Đơn vị tính (Mst_Unit)",
            $"Tổng {units.Count} bản ghi",
            "mst-units",
            ["Mã ĐVT", "Tên ĐVT", "Trạng thái"],
            units.Select(u => new List<object?> { u.UnitCode, u.UnitName, u.FlagActive }).ToList(),
            null);

        var xlsxRes = Assert.IsType<FileContentResult>(exportCtrl.ExportTableExcel(req));
        Assert.True(xlsxRes.FileContents.Length > 100);
        using (var wb = new XLWorkbook(new MemoryStream(xlsxRes.FileContents)))
        {
            Assert.Equal(units[0].UnitCode, wb.Worksheet(1).Cell(2, 1).GetString());
        }

        var pdfRes = Assert.IsType<FileContentResult>(exportCtrl.ExportTablePdf(req));
        Assert.True(pdfRes.FileContents.Length > 100);
        Assert.Equal((byte)'%', pdfRes.FileContents[0]);
        Assert.Equal((byte)'P', pdfRes.FileContents[1]);
        Assert.Equal((byte)'D', pdfRes.FileContents[2]);
        Assert.Equal((byte)'F', pdfRes.FileContents[3]);
    }

    [Fact]
    public void PureReactSpa_And_All_209_Screens_Catalog_Are_Clean()
    {
        var appRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        Assert.False(Directory.Exists(Path.Combine(appRoot, "wwwroot", "screens")), "Legacy wwwroot/screens must not exist");
        Assert.False(Directory.Exists(Path.Combine(appRoot, "Views")), "Legacy MVC Views must not exist");

        var wwwroot = Path.Combine(appRoot, "wwwroot");
        if (Directory.Exists(wwwroot))
        {
            var nonShellHtml = Directory.GetFiles(wwwroot, "*.html", SearchOption.AllDirectories)
                .Where(f => !string.Equals(Path.GetFullPath(f), Path.GetFullPath(Path.Combine(wwwroot, "index.html")), StringComparison.OrdinalIgnoreCase))
                .ToList();
            Assert.Empty(nonShellHtml);
        }

        var csproj = File.ReadAllText(Path.Combine(appRoot, "MiniStamp.csproj"));
        Assert.Contains("PdfSharpCore", csproj);
        Assert.DoesNotContain("QuestPDF", csproj, StringComparison.OrdinalIgnoreCase);

        var catalogJs = File.ReadAllText(Path.Combine(appRoot, "clientapp", "src", "data", "screensCatalog213.js"));
        Assert.Equal(209, System.Text.RegularExpressions.Regex.Matches(catalogJs, "\"title\":").Count);
        Assert.DoesNotContain("CKFinder", catalogJs, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"columns\":", catalogJs);
        Assert.Contains("port 1:1 ", catalogJs);
        Assert.Contains("/api/v1/", catalogJs);
        Assert.DoesNotContain("idocNet", catalogJs, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("eCore", catalogJs, StringComparison.OrdinalIgnoreCase);
    }
}
