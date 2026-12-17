using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Endpoints;

/// <summary>
/// Các endpoint CRUD chuẩn hóa và bổ sung cho 25 bảng Danh mục Master InBrandCloud
/// (không trùng lặp các route Controller hiện có) cùng seeder dữ liệu Việt Nam idempotent.
/// </summary>
public static class MasterCatalogEndpoints
{
    public static void MapMasterCatalogEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/v1").RequireAuthorization();

        // ── 1. Bổ sung DELETE cho Mst_Product (/api/v1/products/{id}) ──
        g.MapDelete("/products/{id:int}", async (int id, AppDbContext db) =>
        {
            var prod = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (prod is null)
                return Results.NotFound(new { errorCode = "Mst_Product_NotFound", error = "Không tìm thấy sản phẩm." });

            if (await db.Batches.AnyAsync(b => b.ProductId == id))
                return Results.Conflict(new { errorCode = "Mst_Product_InUse", error = "Sản phẩm đã phát hành lô tem, không thể xóa." });

            db.Products.Remove(prod);
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true, deleted = true, id });
        });

        // ── 2. Bổ sung PUT & DELETE cho Mst_District (/api/v1/districts/{id}) ──
        g.MapPut("/districts/{id:int}", async (int id, DistrictUpdateDto dto, AppDbContext db) =>
        {
            var item = await db.MstDistricts.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                return Results.NotFound(new { errorCode = "Mst_District_NotFound", error = "Không tìm thấy quận/huyện." });

            if (!string.IsNullOrWhiteSpace(dto.DistrictName)) item.DistrictName = dto.DistrictName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.ProvinceCode)) item.ProvinceCode = dto.ProvinceCode.Trim();
            if (dto.FlagActive is "0" or "1") item.FlagActive = dto.FlagActive;
            item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            item.LogLUBy = "api";
            await db.SaveChangesAsync();
            return Results.Ok(new { item.Id, item.DistrictCode, item.ProvinceCode, item.DistrictName, item.FlagActive, item.LogLUDTimeUTC, item.LogLUBy });
        });

        g.MapDelete("/districts/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.MstDistricts.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
                return Results.NotFound(new { errorCode = "Mst_District_NotFound", error = "Không tìm thấy quận/huyện." });
            db.MstDistricts.Remove(item);
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true, deleted = true, id });
        });

        // ── 3. Bổ sung PUT cho Sys_Group (/api/v1/turbo-b/w11/sys-groups/{groupCode}) ──
        g.MapPut("/turbo-b/w11/sys-groups/{groupCode}", async (string groupCode, SysGroupUpdateDto dto, AppDbContext db) =>
        {
            var code = groupCode.Trim();
            var item = await db.SysGroups.FirstOrDefaultAsync(x => x.GroupCode == code);
            if (item is null)
                return Results.NotFound(new { errorCode = "Sys_Group_NotFound", error = "Không tìm thấy nhóm người dùng." });

            if (!string.IsNullOrWhiteSpace(dto.GroupName)) item.GroupName = dto.GroupName.Trim();
            if (dto.MST is not null) item.MST = dto.MST.Trim();
            if (dto.FlagActive is "0" or "1") item.FlagActive = dto.FlagActive;
            item.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            item.LogLUBy = "api";
            await db.SaveChangesAsync();
            return Results.Ok(new { item.Id, item.GroupCode, item.GroupName, item.MST, item.FlagActive, item.LogLUDTimeUTC, item.LogLUBy });
        });

        // ── 4. Mst_LoyaltyProgram CRUD phẳng (/api/v1/master/loyalty-programs) ──
        g.MapGet("/master/loyalty-programs", async (string? q, string? flagActive, int page = 0, int pageSize = 50, AppDbContext db = null!) =>
        {
            var query = db.MstLoyaltyPrograms.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var pat = $"%{q.Trim()}%";
                query = query.Where(x => EF.Functions.Like(x.ProgramNo, pat)
                                      || EF.Functions.Like(x.ProgramName, pat)
                                      || EF.Functions.Like(x.ProgramNoSys, pat));
            }
            if (flagActive is "0" or "1")
                query = query.Where(x => x.FlagActive == flagActive);

            var total = await query.CountAsync();
            var ps = pageSize > 0 ? Math.Min(pageSize, 200) : 50;
            var pg = Math.Max(0, page);
            var items = await query.OrderByDescending(x => x.Id).Skip(pg * ps).Take(ps).Select(x => new
            {
                x.Id, x.ProgramNoSys, x.ProgramNo, x.ProgramName,
                x.EffDateProgramStart, x.EffDateProgramEnd,
                x.EffDatePointStart, x.EffDatePointEnd,
                x.FlagActive, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
            }).AsNoTracking().ToListAsync();
            return Results.Ok(new { total, page = pg, pageSize = ps, items });
        });

        g.MapGet("/master/loyalty-programs/{id:int}", async (int id, AppDbContext db) =>
        {
            var x = await db.MstLoyaltyPrograms.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
            return x is null
                ? Results.NotFound(new { errorCode = "Mst_LoyaltyProgram_NotFound", error = "Không tìm thấy chương trình tích điểm." })
                : Results.Ok(x);
        });

        g.MapPost("/master/loyalty-programs", async (LoyaltyProgramFlatDto dto, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.ProgramNo) || string.IsNullOrWhiteSpace(dto.ProgramName))
                return Results.BadRequest(new { errorCode = "Mst_LoyaltyProgram_Invalid", error = "Cần mã chương trình và tên chương trình." });

            var no = dto.ProgramNo.Trim().ToUpperInvariant();
            var sys = string.IsNullOrWhiteSpace(dto.ProgramNoSys) ? $"LP.SYS.{no}" : dto.ProgramNoSys.Trim();
            if (await db.MstLoyaltyPrograms.AnyAsync(x => x.ProgramNo == no || x.ProgramNoSys == sys))
                return Results.Conflict(new { errorCode = "Mst_LoyaltyProgram_Duplicate", error = $"Mã chương trình '{no}' đã tồn tại." });

            var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            var entity = new MstLoyaltyProgram
            {
                OrgID = "ORG001",
                NetworkID = "NET001",
                ProgramNoSys = sys,
                ProgramNo = no,
                ProgramName = dto.ProgramName.Trim(),
                EffDateProgramStart = string.IsNullOrWhiteSpace(dto.EffDateProgramStart) ? today : dto.EffDateProgramStart.Trim(),
                EffDateProgramEnd = string.IsNullOrWhiteSpace(dto.EffDateProgramEnd) ? DateTime.Today.AddMonths(12).ToString("yyyy-MM-dd") : dto.EffDateProgramEnd.Trim(),
                EffDatePointStart = string.IsNullOrWhiteSpace(dto.EffDatePointStart) ? today : dto.EffDatePointStart.Trim(),
                EffDatePointEnd = string.IsNullOrWhiteSpace(dto.EffDatePointEnd) ? DateTime.Today.AddMonths(15).ToString("yyyy-MM-dd") : dto.EffDatePointEnd.Trim(),
                FlagActive = dto.FlagActive is "0" or "1" ? dto.FlagActive : "1",
                Remark = dto.Remark?.Trim(),
                CreateDTimeUTC = nowUtc, CreateBy = "api",
                LUDTimeUTC = nowUtc, LUBy = "api",
                LogLUDTimeUTC = nowUtc, LogLUBy = "api"
            };
            db.MstLoyaltyPrograms.Add(entity);
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapPut("/master/loyalty-programs/{id:int}", async (int id, LoyaltyProgramFlatDto dto, AppDbContext db) =>
        {
            var entity = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Mst_LoyaltyProgram_NotFound", error = "Không tìm thấy chương trình tích điểm." });

            if (!string.IsNullOrWhiteSpace(dto.ProgramName)) entity.ProgramName = dto.ProgramName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.EffDateProgramStart)) entity.EffDateProgramStart = dto.EffDateProgramStart.Trim();
            if (!string.IsNullOrWhiteSpace(dto.EffDateProgramEnd)) entity.EffDateProgramEnd = dto.EffDateProgramEnd.Trim();
            if (!string.IsNullOrWhiteSpace(dto.EffDatePointStart)) entity.EffDatePointStart = dto.EffDatePointStart.Trim();
            if (!string.IsNullOrWhiteSpace(dto.EffDatePointEnd)) entity.EffDatePointEnd = dto.EffDatePointEnd.Trim();
            if (dto.FlagActive is "0" or "1") entity.FlagActive = dto.FlagActive;
            if (dto.Remark is not null) entity.Remark = dto.Remark.Trim();
            var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            entity.LUDTimeUTC = nowUtc; entity.LUBy = "api";
            entity.LogLUDTimeUTC = nowUtc; entity.LogLUBy = "api";
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapDelete("/master/loyalty-programs/{id:int}", async (int id, AppDbContext db) =>
        {
            var entity = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Mst_LoyaltyProgram_NotFound", error = "Không tìm thấy chương trình tích điểm." });
            db.MstLoyaltyPrograms.Remove(entity);
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true, deleted = true, id });
        });

        // ── 5. Mst_UserMapInventory CRUD (/api/v1/master/user-map-inventory) ──
        g.MapGet("/master/user-map-inventory", async (string? q, string? invCode, string? userCode, int page = 0, int pageSize = 50, AppDbContext db = null!) =>
        {
            var query = db.MstUserMapInventories.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(invCode)) query = query.Where(x => x.InvCode == invCode.Trim());
            if (!string.IsNullOrWhiteSpace(userCode)) query = query.Where(x => x.UserCode == userCode.Trim());
            if (!string.IsNullOrWhiteSpace(q))
            {
                var pat = $"%{q.Trim()}%";
                query = query.Where(x => EF.Functions.Like(x.InvCode, pat)
                                      || EF.Functions.Like(x.UserCode, pat)
                                      || (x.Remark != null && EF.Functions.Like(x.Remark, pat)));
            }
            var total = await query.CountAsync();
            var ps = pageSize > 0 ? Math.Min(pageSize, 200) : 50;
            var pg = Math.Max(0, page);
            var items = await query.OrderBy(x => x.InvCode).ThenBy(x => x.UserCode).Skip(pg * ps).Take(ps).Select(x => new
            {
                x.Id, x.OrgID, x.NetworkID, x.InvCode, x.UserCode, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
            }).ToListAsync();
            return Results.Ok(new { total, page = pg, pageSize = ps, items });
        });

        g.MapPost("/master/user-map-inventory", async (UserMapInventoryDto dto, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.InvCode) || string.IsNullOrWhiteSpace(dto.UserCode))
                return Results.BadRequest(new { errorCode = "Mst_UserMapInventory_Invalid", error = "Cần Mã kho (InvCode) và Mã người dùng (UserCode)." });

            var inv = dto.InvCode.Trim();
            var usr = dto.UserCode.Trim();
            if (await db.MstUserMapInventories.AnyAsync(x => x.InvCode == inv && x.UserCode == usr))
                return Results.Conflict(new { errorCode = "Mst_UserMapInventory_Duplicate", error = $"Người dùng '{usr}' đã được gán kho '{inv}'." });

            var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var entity = new MstUserMapInventory
            {
                OrgID = "ORG001", NetworkID = "NET001",
                InvCode = inv, UserCode = usr,
                Remark = dto.Remark?.Trim(),
                LogLUDTimeUTC = nowUtc, LogLUBy = "api"
            };
            db.MstUserMapInventories.Add(entity);
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapPut("/master/user-map-inventory/{id:int}", async (int id, UserMapInventoryDto dto, AppDbContext db) =>
        {
            var entity = await db.MstUserMapInventories.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Mst_UserMapInventory_NotFound", error = "Không tìm thấy phân quyền kho." });

            if (!string.IsNullOrWhiteSpace(dto.InvCode)) entity.InvCode = dto.InvCode.Trim();
            if (!string.IsNullOrWhiteSpace(dto.UserCode)) entity.UserCode = dto.UserCode.Trim();
            if (dto.Remark is not null) entity.Remark = dto.Remark.Trim();
            entity.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            entity.LogLUBy = "api";
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapDelete("/master/user-map-inventory/{id:int}", async (int id, AppDbContext db) =>
        {
            var entity = await db.MstUserMapInventories.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Mst_UserMapInventory_NotFound", error = "Không tìm thấy phân quyền kho." });
            db.MstUserMapInventories.Remove(entity);
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true, deleted = true, id });
        });

        // ── 6. Sys_Access CRUD phẳng (/api/v1/master/sys-access) ──
        g.MapGet("/master/sys-access", async (string? q, string? groupCode, string? objectCode, int page = 0, int pageSize = 50, AppDbContext db = null!) =>
        {
            var query = db.SysAccesses.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(groupCode)) query = query.Where(x => x.GroupCode == groupCode.Trim());
            if (!string.IsNullOrWhiteSpace(objectCode)) query = query.Where(x => x.ObjectCode == objectCode.Trim());
            if (!string.IsNullOrWhiteSpace(q))
            {
                var pat = $"%{q.Trim()}%";
                query = query.Where(x => EF.Functions.Like(x.GroupCode, pat)
                                      || EF.Functions.Like(x.ObjectCode, pat)
                                      || (x.so_ObjectName != null && EF.Functions.Like(x.so_ObjectName, pat)));
            }
            var total = await query.CountAsync();
            var ps = pageSize > 0 ? Math.Min(pageSize, 200) : 50;
            var pg = Math.Max(0, page);
            var items = await query.OrderBy(x => x.GroupCode).ThenBy(x => x.ObjectCode).Skip(pg * ps).Take(ps).Select(x => new
            {
                x.Id, x.GroupCode, x.ObjectCode,
                x.so_ObjectName, x.so_ObjectType, x.so_ServiceCode, x.so_FlagActive,
                x.LogLUDTimeUTC, x.LogLUBy
            }).ToListAsync();
            return Results.Ok(new { total, page = pg, pageSize = ps, items });
        });

        g.MapPost("/master/sys-access", async (SysAccessDto dto, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.GroupCode) || string.IsNullOrWhiteSpace(dto.ObjectCode))
                return Results.BadRequest(new { errorCode = "Sys_Access_Invalid", error = "Cần Mã nhóm (GroupCode) và Mã chức năng (ObjectCode)." });

            var grp = dto.GroupCode.Trim();
            var objCode = dto.ObjectCode.Trim();
            if (await db.SysAccesses.AnyAsync(x => x.GroupCode == grp && x.ObjectCode == objCode))
                return Results.Conflict(new { errorCode = "Sys_Access_Duplicate", error = $"Nhóm '{grp}' đã có quyền '{objCode}'." });

            var sysObj = await db.SysObjects.AsNoTracking().FirstOrDefaultAsync(o => o.ObjectCode == objCode);
            var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            var entity = new SysAccess
            {
                GroupCode = grp,
                ObjectCode = objCode,
                so_ObjectCode = objCode,
                so_ObjectName = !string.IsNullOrWhiteSpace(dto.ObjectName) ? dto.ObjectName.Trim() : (sysObj?.ObjectName ?? objCode),
                so_ObjectType = !string.IsNullOrWhiteSpace(dto.ObjectType) ? dto.ObjectType.Trim() : (sysObj?.ObjectType ?? "MENU"),
                so_ServiceCode = !string.IsNullOrWhiteSpace(dto.ServiceCode) ? dto.ServiceCode.Trim() : (sysObj?.ServiceCode ?? "INBRAND"),
                so_FlagExecModal = sysObj?.FlagExecModal ?? "0",
                so_FlagActive = dto.FlagActive is "0" or "1" ? dto.FlagActive : (sysObj?.FlagActive ?? "1"),
                LogLUDTimeUTC = nowUtc,
                LogLUBy = "api"
            };
            db.SysAccesses.Add(entity);
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapPut("/master/sys-access/{id:int}", async (int id, SysAccessDto dto, AppDbContext db) =>
        {
            var entity = await db.SysAccesses.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Sys_Access_NotFound", error = "Không tìm thấy bản ghi phân quyền." });

            if (!string.IsNullOrWhiteSpace(dto.ObjectName)) entity.so_ObjectName = dto.ObjectName.Trim();
            if (!string.IsNullOrWhiteSpace(dto.ObjectType)) entity.so_ObjectType = dto.ObjectType.Trim();
            if (!string.IsNullOrWhiteSpace(dto.ServiceCode)) entity.so_ServiceCode = dto.ServiceCode.Trim();
            if (dto.FlagActive is "0" or "1") entity.so_FlagActive = dto.FlagActive;
            entity.LogLUDTimeUTC = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
            entity.LogLUBy = "api";
            await db.SaveChangesAsync();
            return Results.Ok(entity);
        });

        g.MapDelete("/master/sys-access/{id:int}", async (int id, AppDbContext db) =>
        {
            var entity = await db.SysAccesses.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
                return Results.NotFound(new { errorCode = "Sys_Access_NotFound", error = "Không tìm thấy bản ghi phân quyền." });
            db.SysAccesses.Remove(entity);
            await db.SaveChangesAsync();
            return Results.Ok(new { ok = true, deleted = true, id });
        });

        // ── 7. Thống kê nhanh 25 bảng Danh mục Master ──
        g.MapGet("/master/catalog-summary", async (AppDbContext db) =>
        {
            var counts = new Dictionary<string, int>
            {
                ["Mst_CTE"] = await db.MstCTEs.CountAsync(),
                ["Mst_KDE"] = await db.MstKDEs.CountAsync(),
                ["Mst_Customer"] = await db.Customers.CountAsync(),
                ["Mst_Product"] = await db.Products.CountAsync(),
                ["Mst_Unit"] = await db.MstUnits.CountAsync(),
                ["Mst_Inventory"] = await db.MstInventories.CountAsync(),
                ["Mst_InventoryType"] = await db.MstInventoryTypes.CountAsync(),
                ["Mst_InventoryLevelType"] = await db.MstInventoryLevelTypes.CountAsync(),
                ["Mst_InvInType"] = await db.MstInvInTypes.CountAsync(),
                ["Mst_InvOutType"] = await db.MstInvOutTypes.CountAsync(),
                ["Mst_LoyaltyProgram"] = await db.MstLoyaltyPrograms.CountAsync(),
                ["Mst_NNT"] = await db.MstNNTs.CountAsync(),
                ["Mst_TemplateNWType"] = await db.MstTemplateNWTypes.CountAsync(),
                ["Mst_TplViewEvent"] = await db.MstTplViewEvents.CountAsync(),
                ["Mst_UserMapInventory"] = await db.MstUserMapInventories.CountAsync(),
                ["Mst_ColumnConfigGroup"] = await db.MstColumnConfigGroups.CountAsync(),
                ["Mst_Area"] = await db.MstAreas.CountAsync(),
                ["Mst_Province"] = await db.MstProvinces.CountAsync(),
                ["Mst_District"] = await db.MstDistricts.CountAsync(),
                ["Mst_Ward"] = await db.MstWards.CountAsync(),
                ["Mst_GovIDType"] = await db.MstGovIDTypes.CountAsync(),
                ["Mst_GovTaxID"] = await db.MstGovTaxIDs.CountAsync(),
                ["Sys_Group"] = await db.SysGroups.CountAsync(),
                ["Sys_User"] = await db.SysUsers.CountAsync(),
                ["Sys_Access"] = await db.SysAccesses.CountAsync()
            };
            return Results.Ok(new { totalTables = counts.Count, counts });
        });
    }

    public record DistrictUpdateDto(string? DistrictName, string? ProvinceCode, string? FlagActive);
    public record SysGroupUpdateDto(string? GroupName, string? MST, string? FlagActive);
    public record LoyaltyProgramFlatDto(
        string? ProgramNoSys, string? ProgramNo, string? ProgramName,
        string? EffDateProgramStart, string? EffDateProgramEnd,
        string? EffDatePointStart, string? EffDatePointEnd,
        string? FlagActive, string? Remark);
    public record UserMapInventoryDto(string? InvCode, string? UserCode, string? Remark);
    public record SysAccessDto(string? GroupCode, string? ObjectCode, string? ObjectName, string? ObjectType, string? ServiceCode, string? FlagActive);
}

/// <summary>
/// Seeder bổ sung đảm bảo toàn bộ 25 bảng Danh mục Master có dữ liệu Việt Nam thực tế, idempotent trên SQLite &amp; PostgreSQL.
/// </summary>
public static class MasterCatalogSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var nowUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        // Bổ sung đơn vị tính chuẩn Mst_Unit
        var existingUnits = (await db.MstUnits.AsNoTracking().Select(x => x.UnitCode).ToListAsync()).ToHashSet();
        var extraUnits = new[]
        {
            new MstUnit { UnitCode = "UNIT.CAI", UnitCodeUser = "CAI", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Cái / Chiếc", Remark = "Đơn vị đếm thiết bị lẻ", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstUnit { UnitCode = "UNIT.HOP", UnitCodeUser = "HOP", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Hộp tiêu chuẩn", Remark = "Đơn vị hộp bán lẻ", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" },
            new MstUnit { UnitCode = "UNIT.KG", UnitCodeUser = "KG", OrgID = "ORG001", NetworkID = "NET001", UnitName = "Kilôgam (kg)", Remark = "Đơn vị khối lượng", CodeGuid = Guid.NewGuid().ToString("N"), FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed" }
        };
        var addUnits = extraUnits.Where(u => !existingUnits.Contains(u.UnitCode)).ToList();
        if (addUnits.Count > 0) { db.MstUnits.AddRange(addUnits); await db.SaveChangesAsync(); }

        // Bổ sung phân quyền kho mẫu
        if (!await db.MstUserMapInventories.AnyAsync(x => x.InvCode == "KHO.DN.B01"))
        {
            db.MstUserMapInventories.Add(new MstUserMapInventory
            {
                OrgID = "ORG001", NetworkID = "NET001", InvCode = "KHO.DN.B01",
                UserCode = "mt@lamthao.vn", Remark = "Thủ kho trung chuyển miền Trung",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Bổ sung nhóm người dùng
        if (!await db.SysGroups.AnyAsync(x => x.GroupCode == "GRP_KHO"))
        {
            db.SysGroups.Add(new SysGroup
            {
                GroupCode = "GRP_KHO", GroupName = "Nhóm Thủ kho & Điều vận Tem",
                FlagActive = "1", MST = "0106881234", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }

        // Bổ sung phân quyền truy cập nếu GRP_KHO chưa có quyền
        if (!await db.SysAccesses.AnyAsync(x => x.GroupCode == "GRP_KHO"))
        {
            db.SysAccesses.Add(new SysAccess
            {
                GroupCode = "GRP_KHO", ObjectCode = "MNU_INVOICE_MNG",
                so_ObjectCode = "MNU_INVOICE_MNG", so_ObjectName = "Quản lý hóa đơn & phiếu kho",
                so_ObjectType = "MENU", so_ServiceCode = "INBRAND", so_FlagExecModal = "0",
                so_FlagActive = "1", LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
        // Bổ sung chương trình tích điểm Mst_LoyaltyProgram (đảm bảo >= 2 chương trình mẫu)
        if (!await db.MstLoyaltyPrograms.AnyAsync(x => x.ProgramNoSys == "LP.SYS.202602"))
        {
            var year = DateTime.Today.Year;
            db.MstLoyaltyPrograms.Add(new MstLoyaltyProgram
            {
                ProgramNoSys = "LP.SYS.202602",
                NetworkID = "NET001",
                OrgID = "ORG001",
                ProgramNo = "LP2026-02",
                ProgramName = "Ưu đãi Khách hàng Thân thiết Q4",
                EffDateProgramStart = $"{year}-10-01",
                EffDateProgramEnd = $"{year}-12-31",
                EffDatePointStart = $"{year}-10-01",
                EffDatePointEnd = $"{year + 1}-06-30",
                CreateDTimeUTC = nowUtc, CreateBy = "seed",
                LUDTimeUTC = nowUtc, LUBy = "seed",
                FlagActive = "1",
                Remark = "Đổi quà & tích điểm khi quét tem chính hãng",
                LogLUDTimeUTC = nowUtc, LogLUBy = "seed"
            });
            await db.SaveChangesAsync();
        }
        // Bổ sung mẫu hiển thị sự kiện Mst_TplViewEvent (đảm bảo >= 3 mẫu)
        if (!await db.MstTplViewEvents.AnyAsync(x => x.TplVECode == "TPL.VE.BH01"))
        {
            db.MstTplViewEvents.Add(new MstTplViewEvent
            {
                TplVECode = "TPL.VE.BH01",
                NetworkID = "NET001",
                CTECode = "CTE.BH",
                TplVEDesc = "Mẫu hiển thị kích hoạt bảo hành QR",
                TplVEDetail = "{\"fields\":[\"IDNo\",\"WarrantyDateStart\",\"DealerNameUser\",\"AreaName\"]}",
                Remark = "Hiển thị trên trang tra cứu công khai",
                FlagActive = "1",
                FlagBG = "0",
                CreateBy = "seed",
                CreateDTimeUTC = nowUtc,
                LUBy = "seed",
                LUDTimeUTC = nowUtc,
                LogLUBy = "seed",
                LogLUDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }
        // Bổ sung GPKD cho Mst_GovIDType (đảm bảo >= 4 loại giấy tờ)
        if (!await db.MstGovIDTypes.AnyAsync(x => x.GovIDType == "GPKD"))
        {
            db.MstGovIDTypes.Add(new MstGovIDType
            {
                NetworkID = "NET001",
                GovIDType = "GPKD",
                GovIDTypeName = "Giấy phép kinh doanh",
                Remark = "Giấy chứng nhận đăng ký doanh nghiệp",
                FlagActive = "1",
                LogLUBy = "seed",
                LogLUDTimeUTC = nowUtc
            });
            await db.SaveChangesAsync();
        }
    }
}
