using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ── Patch DTOs (Partial PUT anti-wipe cho Turbo-B Wave 2) ───────────────────
public class InventoryLevelTypePatch
{
    public string? OrgID { get; set; }
    public string? InvLevelTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public class InventoryTypePatch
{
    public string? OrgID { get; set; }
    public string? InvTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public class MstUnitPatch
{
    public string? OrgID { get; set; }
    public string? UnitCodeUser { get; set; }
    public string? NetworkID { get; set; }
    public string? UnitName { get; set; }
    public string? Remark { get; set; }
    public string? CodeGuid { get; set; }
    public string? FlagActive { get; set; }
}

public class LoyaltyProgramPatch
{
    public string? NetworkID { get; set; }
    public string? OrgID { get; set; }
    public string? ProgramNo { get; set; }
    public string? ProgramName { get; set; }
    public string? EffDateProgramStart { get; set; }
    public string? EffDateProgramEnd { get; set; }
    public string? EffDatePointStart { get; set; }
    public string? EffDatePointEnd { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public List<MstLoyaltyProgramDtl>? Details { get; set; }
}

public class LoyaltyProgramCreateInput
{
    public MstLoyaltyProgram Program { get; set; } = new();
    public List<MstLoyaltyProgramDtl> Details { get; set; } = new();
}

// ── ViewModels cho Reports Wave 2 ───────────────────────────────────────────
public class RptProductionAndBrokenYearRowUI
{
    public string ReportDate { get; set; } = "";
    public int ToTalQtyProduction { get; set; }
    public int ToTalQtyBrokenPrd { get; set; }
    public int ToTalQtyBrokenNK { get; set; }
    public int ToTalQtyBrokenInv { get; set; }
}

public class RptProductionAndBrokenYearUI
{
    public int SumOfToTalQtyProduction { get; set; }
    public int SumOfToTalQtyBrokenPrd { get; set; }
    public int SumOfToTalQtyBrokenNK { get; set; }
    public int SumOfToTalQtyBrokenInv { get; set; }
    public List<RptProductionAndBrokenYearRowUI> ListYear { get; set; } = new();
}

public interface ITurboBWave2Service
{
    // 1. Mst_InventoryLevelType
    Task<BizResult<MstInventoryLevelType>> CreateInventoryLevelTypeAsync(MstInventoryLevelType input, string actor = "api");
    Task<BizResult<MstInventoryLevelType>> UpdateInventoryLevelTypeAsync(int id, InventoryLevelTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryLevelTypeAsync(int id);

    // 2. Mst_InventoryType
    Task<BizResult<MstInventoryType>> CreateInventoryTypeAsync(MstInventoryType input, string actor = "api");
    Task<BizResult<MstInventoryType>> UpdateInventoryTypeAsync(int id, InventoryTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryTypeAsync(int id);

    // 3. Mst_Unit
    Task<BizResult<MstUnit>> CreateUnitAsync(MstUnit input, string actor = "api");
    Task<BizResult<MstUnit>> UpdateUnitAsync(int id, MstUnitPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteUnitAsync(int id);

    // 4. Mst_LoyaltyProgram + Dtl
    Task<BizResult<(MstLoyaltyProgram Program, List<MstLoyaltyProgramDtl> Details)>> CreateLoyaltyProgramAsync(
        MstLoyaltyProgram program, List<MstLoyaltyProgramDtl>? details, string actor = "api");
    Task<BizResult<(MstLoyaltyProgram Program, List<MstLoyaltyProgramDtl> Details)>> UpdateLoyaltyProgramAsync(
        int id, LoyaltyProgramPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteLoyaltyProgramAsync(int id);
    Task<BizResult<MstLoyaltyProgramDtl>> AddLoyaltyProgramDetailAsync(int programId, MstLoyaltyProgramDtl dtl, string actor = "api");
    Task<BizResult<bool>> DeleteLoyaltyProgramDetailAsync(int dtlId);

    // 5. Reports/BindDataRpt_ProductionAndBroken_YEAR
    Task<RptProductionAndBrokenYearUI> GetProductionAndBrokenYearAsync(string? yearFrom, string? yearTo, string? workshopCode);

    // 6. Reports/Rpt_Inv_VerifiedIDInOut_ByPeriod
    Task<List<RptInvVerifiedIDInOutByPeriod>> GetVerifiedIDInOutAsync(string? from, string? to, string? factory);
    Task<BizResult<RptInvVerifiedIDInOutByPeriod>> CreateVerifiedIDInOutAsync(RptInvVerifiedIDInOutByPeriod input);

    // 7. Reports/Rpt_Inv_VerifiedIDInOut_DoubtByPeriod
    Task<List<RptInvVerifiedIDInOutDoubtByPeriod>> GetVerifiedIDInOutDoubtAsync(string? from, string? to, string? factory);
    Task<BizResult<RptInvVerifiedIDInOutDoubtByPeriod>> CreateVerifiedIDInOutDoubtAsync(RptInvVerifiedIDInOutDoubtByPeriod input);

    // 8. Reports/Rpt_InvIVID_LifeCircleIDNoByPeriod
    Task<List<RptInvIVIDLifeCircleIDNoByPeriod>> GetLifeCircleIDNoAsync(string? monthFrom, string? monthTo, string? invCode);
    Task<BizResult<RptInvIVIDLifeCircleIDNoByPeriod>> CreateLifeCircleIDNoAsync(RptInvIVIDLifeCircleIDNoByPeriod input);

    // 9. Reports/Rpt_Map_IDInBox_ByPeriod
    Task<List<RptMapIDInBoxByPeriod>> GetMapIDInBoxAsync(string? from, string? to, string? factory);
    Task<BizResult<RptMapIDInBoxByPeriod>> CreateMapIDInBoxAsync(RptMapIDInBoxByPeriod input);

    // 10. Reports/Rpt_VerifiedIDAndSales_ByPeriod
    Task<List<RptVerifiedIDAndSalesByPeriod>> GetVerifiedIDAndSalesAsync(string? factory, string? dateFrom, string? dateTo);
    Task<BizResult<RptVerifiedIDAndSalesByPeriod>> CreateVerifiedIDAndSalesAsync(RptVerifiedIDAndSalesByPeriod input);

    // 11. Reports/RptInv_BalanceSerial
    Task<List<InvInventoryBalance>> GetBalanceSerialAsync(string? partCode, string? q);
    Task<BizResult<InvInventoryBalance>> CreateBalanceSerialAsync(InvInventoryBalance input, string actor = "api");

    // 12. Reports/RptInv_InventoryBalanceMonth
    Task<List<RptInvInventoryBalanceMonth>> GetInventoryBalanceMonthAsync(string? fromMonth, string? toMonth, string? q);
    Task<BizResult<RptInvInventoryBalanceMonth>> CreateInventoryBalanceMonthAsync(RptInvInventoryBalanceMonth input);
}

public class TurboBWave2Service(AppDbContext db) : ITurboBWave2Service
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    private static bool ValidFlag(string? v) => v is "0" or "1";

    // ═════════════════════════════════════════════════════════════════════════
    // 1. Mst_InventoryLevelType
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstInventoryLevelType>> CreateInventoryLevelTypeAsync(MstInventoryLevelType input, string actor = "api")
    {
        var code = input.InvLevelType?.Trim() ?? "";
        var name = input.InvLevelTypeName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_Create_InvalidInvLevelType", "Mã cấp kho không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_Create_InvalidInvLevelTypeName", "Tên cấp kho không được để trống.");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.MstInventoryLevelTypes.AnyAsync(x => x.InvLevelType == code))
            return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_CheckDB_InvLevelTypeExist", $"Mã cấp kho '{code}' đã tồn tại.");

        var row = new MstInventoryLevelType
        {
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            InvLevelType = code,
            InvLevelTypeName = name,
            FlagActive = flag,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.MstInventoryLevelTypes.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstInventoryLevelType>.Success(row);
    }

    public async Task<BizResult<MstInventoryLevelType>> UpdateInventoryLevelTypeAsync(int id, InventoryLevelTypePatch patch, string actor = "api")
    {
        var row = await db.MstInventoryLevelTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstInventoryLevelType>.Missing("ErridInBrand.Mst_InventoryLevelType_CheckDB_InvLevelTypeNotFound", "Không tìm thấy cấp kho.");

        if (patch.InvLevelTypeName != null)
        {
            var n = patch.InvLevelTypeName.Trim();
            if (string.IsNullOrWhiteSpace(n))
                return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_Update_InvalidInvLevelTypeName", "Tên cấp kho không được để trống.");
            row.InvLevelTypeName = n;
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<MstInventoryLevelType>.Bad("ErridInBrand.Mst_InventoryLevelType_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstInventoryLevelType>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteInventoryLevelTypeAsync(int id)
    {
        var row = await db.MstInventoryLevelTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_InventoryLevelType_CheckDB_InvLevelTypeNotFound", "Không tìm thấy cấp kho.");
        db.MstInventoryLevelTypes.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 2. Mst_InventoryType
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstInventoryType>> CreateInventoryTypeAsync(MstInventoryType input, string actor = "api")
    {
        var code = input.InvType?.Trim() ?? "";
        var name = input.InvTypeName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_Create_InvalidInvType", "Mã loại kho không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_Create_InvalidInvTypeName", "Tên loại kho không được để trống.");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.MstInventoryTypes.AnyAsync(x => x.InvType == code))
            return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_CheckDB_InvTypeExist", $"Mã loại kho '{code}' đã tồn tại.");

        var row = new MstInventoryType
        {
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            InvType = code,
            InvTypeName = name,
            FlagActive = flag,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.MstInventoryTypes.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstInventoryType>.Success(row);
    }

    public async Task<BizResult<MstInventoryType>> UpdateInventoryTypeAsync(int id, InventoryTypePatch patch, string actor = "api")
    {
        var row = await db.MstInventoryTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstInventoryType>.Missing("ErridInBrand.Mst_InventoryType_CheckDB_InvTypeNotFound", "Không tìm thấy loại kho.");

        if (patch.InvTypeName != null)
        {
            var n = patch.InvTypeName.Trim();
            if (string.IsNullOrWhiteSpace(n))
                return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_Update_InvalidInvTypeName", "Tên loại kho không được để trống.");
            row.InvTypeName = n;
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<MstInventoryType>.Bad("ErridInBrand.Mst_InventoryType_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstInventoryType>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteInventoryTypeAsync(int id)
    {
        var row = await db.MstInventoryTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_InventoryType_CheckDB_InvTypeNotFound", "Không tìm thấy loại kho.");
        db.MstInventoryTypes.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 3. Mst_Unit
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<BizResult<MstUnit>> CreateUnitAsync(MstUnit input, string actor = "api")
    {
        var codeUser = input.UnitCodeUser?.Trim();
        var code = !string.IsNullOrWhiteSpace(input.UnitCode)
            ? input.UnitCode.Trim()
            : (!string.IsNullOrWhiteSpace(codeUser) ? $"UNIT.{codeUser}" : "");
        var name = input.UnitName?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_Create_InvalidUnitCode", "Mã đơn vị không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_Create_InvalidUnitName", "Tên đơn vị không được để trống.");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.MstUnits.AnyAsync(x => x.UnitCode == code))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_UnitCodeExist", $"Mã đơn vị '{code}' đã tồn tại.");
        var effectiveCodeUser = string.IsNullOrWhiteSpace(codeUser) ? code : codeUser;
        var allUnits = await db.MstUnits.AsNoTracking().ToListAsync();
        if (allUnits.Any(x => string.Equals(x.UnitCodeUser?.Trim(), effectiveCodeUser, StringComparison.OrdinalIgnoreCase)))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_UnitCodeUserExist", $"Mã đơn vị người dùng '{effectiveCodeUser}' đã tồn tại.");
        if (allUnits.Any(x => string.Equals(x.UnitName?.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_UnitNameExist", $"Tên đơn vị '{name}' đã tồn tại.");

        var row = new MstUnit
        {
            UnitCode = code,
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            UnitCodeUser = effectiveCodeUser,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            UnitName = name,
            Remark = input.Remark?.Trim(),
            CodeGuid = string.IsNullOrWhiteSpace(input.CodeGuid) ? Guid.NewGuid().ToString("N") : input.CodeGuid.Trim(),
            FlagActive = flag,
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.MstUnits.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstUnit>.Success(row);
    }

    public async Task<BizResult<MstUnit>> UpdateUnitAsync(int id, MstUnitPatch patch, string actor = "api")
    {
        var row = await db.MstUnits.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<MstUnit>.Missing("ErridInBrand.Mst_Unit_CheckDB_UnitCodeNotFound", "Không tìm thấy đơn vị.");

        var otherUnits = await db.MstUnits.AsNoTracking().Where(x => x.Id != id).ToListAsync();
        if (patch.UnitName != null)
        {
            var n = patch.UnitName.Trim();
            if (string.IsNullOrWhiteSpace(n))
                return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_Update_InvalidUnitName", "Tên đơn vị không được để trống.");
            if (otherUnits.Any(x => string.Equals(x.UnitName?.Trim(), n, StringComparison.OrdinalIgnoreCase)))
                return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_UnitNameExist", $"Tên đơn vị '{n}' đã tồn tại.");
            row.UnitName = n;
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.UnitCodeUser != null)
        {
            var cu = patch.UnitCodeUser.Trim();
            if (!string.IsNullOrWhiteSpace(cu) && otherUnits.Any(x => string.Equals(x.UnitCodeUser?.Trim(), cu, StringComparison.OrdinalIgnoreCase)))
                return BizResult<MstUnit>.Bad("ErridInBrand.Mst_Unit_CheckDB_UnitCodeUserExist", $"Mã đơn vị người dùng '{cu}' đã tồn tại.");
            row.UnitCodeUser = cu;
        }
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        if (patch.CodeGuid != null) row.CodeGuid = patch.CodeGuid.Trim();

        row.LogLUDTimeUTC = NowUtc();
        row.LogLUBy = actor;
        await db.SaveChangesAsync();
        return BizResult<MstUnit>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteUnitAsync(int id)
    {
        var row = await db.MstUnits.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Unit_CheckDB_UnitCodeNotFound", "Không tìm thấy đơn vị.");
        db.MstUnits.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 4. Mst_LoyaltyProgram + Mst_LoyaltyProgramDtl
    // ═════════════════════════════════════════════════════════════════════════
    private static string? ValidateLoyaltyDates(
        string? effProgStart, string? effProgEnd, string? effPtStart, string? effPtEnd, bool isUpdate = false)
    {
        if (!string.IsNullOrWhiteSpace(effProgStart) && !string.IsNullOrWhiteSpace(effProgEnd)
            && string.CompareOrdinal(effProgStart.Trim(), effProgEnd.Trim()) > 0)
            return isUpdate
                ? "ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidEffDateProgramStart_EffDateProgramEnd"
                : "ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDateProgramStart_EffDateProgramEnd";
        if (!string.IsNullOrWhiteSpace(effPtStart) && !string.IsNullOrWhiteSpace(effPtEnd)
            && string.CompareOrdinal(effPtStart.Trim(), effPtEnd.Trim()) > 0)
            return isUpdate
                ? "ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidEffDatePointStart_EffDatePointEnd"
                : "ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidEffDatePointStart_EffDatePointEnd";
        return null;
    }

    public async Task<BizResult<(MstLoyaltyProgram Program, List<MstLoyaltyProgramDtl> Details)>> CreateLoyaltyProgramAsync(
        MstLoyaltyProgram input, List<MstLoyaltyProgramDtl>? details, string actor = "api")
    {
        var progNo = input.ProgramNo?.Trim() ?? "";
        var progSys = string.IsNullOrWhiteSpace(input.ProgramNoSys)
            ? $"LP.SYS.{DateTime.UtcNow:yyyyMMddHHmmssfff}"
            : input.ProgramNoSys.Trim();
        var progName = input.ProgramName?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(progNo))
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                "ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProgramNo", "Mã chương trình không được để trống.");
        if (string.IsNullOrWhiteSpace(progName))
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                "ErridInBrand.Mst_LoyaltyProgram_Create", "Tên chương trình không được để trống.");

        var dateErr = ValidateLoyaltyDates(input.EffDateProgramStart, input.EffDateProgramEnd, input.EffDatePointStart, input.EffDatePointEnd);
        if (dateErr != null)
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(dateErr, "Khoảng thời gian hiệu lực không hợp lệ (ngày bắt đầu > ngày kết thúc).");

        var flag = string.IsNullOrWhiteSpace(input.FlagActive) ? "1" : input.FlagActive.Trim();
        if (!ValidFlag(flag))
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                "ErridInBrand.Mst_LoyaltyProgram_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");

        if (await db.MstLoyaltyPrograms.AnyAsync(x => x.ProgramNo == progNo || x.ProgramNoSys == progSys))
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                "ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramExist", $"Chương trình '{progNo}' đã tồn tại.");

        var dtlRows = new List<MstLoyaltyProgramDtl>();
        var now = NowUtc();
        if (details != null)
        {
            foreach (var d in details)
            {
                if (string.IsNullOrWhiteSpace(d.ProductCode))
                    return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                        "ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProductCode", "Chi tiết sản phẩm thiếu ProductCode.");
                if (d.ValPoint < 0)
                    return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                        "ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", "Điểm tích lũy phải >= 0.");

                dtlRows.Add(new MstLoyaltyProgramDtl
                {
                    ProgramNoSys = progSys,
                    NetworkID = string.IsNullOrWhiteSpace(d.NetworkID) ? (input.NetworkID ?? "NET001") : d.NetworkID.Trim(),
                    OrgID_PDG = d.OrgID_PDG ?? "ORG001",
                    ProductGrpCode = d.ProductGrpCode?.Trim(),
                    OrgID_PD = d.OrgID_PD ?? "ORG001",
                    ProductCode = d.ProductCode.Trim(),
                    ProductCodeUser = d.ProductCodeUser?.Trim() ?? d.md_ProductCodeUser?.Trim(),
                    md_ProductCodeUser = d.md_ProductCodeUser?.Trim() ?? d.ProductCodeUser?.Trim(),
                    ProductName = d.ProductName?.Trim() ?? d.md_ProductName?.Trim(),
                    md_ProductName = d.md_ProductName?.Trim() ?? d.ProductName?.Trim(),
                    ValPoint = d.ValPoint,
                    ValeTEMCoin = d.ValeTEMCoin,
                    FlagActive = string.IsNullOrWhiteSpace(d.FlagActive) ? "1" : d.FlagActive.Trim(),
                    Remark = d.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
        }

        var row = new MstLoyaltyProgram
        {
            ProgramNoSys = progSys,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            ProgramNo = progNo,
            ProgramName = progName,
            EffDateProgramStart = input.EffDateProgramStart?.Trim(),
            EffDateProgramEnd = input.EffDateProgramEnd?.Trim(),
            EffDatePointStart = input.EffDatePointStart?.Trim(),
            EffDatePointEnd = input.EffDatePointEnd?.Trim(),
            CreateDTimeUTC = now,
            CreateBy = actor,
            LUDTimeUTC = now,
            LUBy = actor,
            FlagActive = flag,
            Remark = input.Remark?.Trim(),
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };

        db.MstLoyaltyPrograms.Add(row);
        if (dtlRows.Count > 0) db.MstLoyaltyProgramDtls.AddRange(dtlRows);
        await db.SaveChangesAsync();
        return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Success((row, dtlRows));
    }

    public async Task<BizResult<(MstLoyaltyProgram Program, List<MstLoyaltyProgramDtl> Details)>> UpdateLoyaltyProgramAsync(
        int id, LoyaltyProgramPatch patch, string actor = "api")
    {
        var row = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Missing(
                "ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", "Không tìm thấy chương trình tích điểm.");

        var nextProgStart = patch.EffDateProgramStart ?? row.EffDateProgramStart;
        var nextProgEnd = patch.EffDateProgramEnd ?? row.EffDateProgramEnd;
        var nextPtStart = patch.EffDatePointStart ?? row.EffDatePointStart;
        var nextPtEnd = patch.EffDatePointEnd ?? row.EffDatePointEnd;
        var dateErr = ValidateLoyaltyDates(nextProgStart, nextProgEnd, nextPtStart, nextPtEnd, isUpdate: true);
        if (dateErr != null)
            return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(dateErr, "Khoảng thời gian hiệu lực không hợp lệ.");

        if (patch.ProgramName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.ProgramName))
                return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                    "ErridInBrand.Mst_LoyaltyProgram_Update", "Tên chương trình không được để trống.");
            row.ProgramName = patch.ProgramName.Trim();
        }
        if (patch.FlagActive != null)
        {
            var f = patch.FlagActive.Trim();
            if (!ValidFlag(f))
                return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                    "ErridInBrand.Mst_LoyaltyProgram_CheckDB_FlagActiveNotMatched", "FlagActive chỉ nhận '1' hoặc '0'.");
            row.FlagActive = f;
        }
        if (patch.ProgramNo != null) row.ProgramNo = patch.ProgramNo.Trim();
        if (patch.NetworkID != null) row.NetworkID = patch.NetworkID.Trim();
        if (patch.OrgID != null) row.OrgID = patch.OrgID.Trim();
        if (patch.EffDateProgramStart != null) row.EffDateProgramStart = patch.EffDateProgramStart.Trim();
        if (patch.EffDateProgramEnd != null) row.EffDateProgramEnd = patch.EffDateProgramEnd.Trim();
        if (patch.EffDatePointStart != null) row.EffDatePointStart = patch.EffDatePointStart.Trim();
        if (patch.EffDatePointEnd != null) row.EffDatePointEnd = patch.EffDatePointEnd.Trim();
        if (patch.Remark != null) row.Remark = patch.Remark.Trim();

        var now = NowUtc();
        row.LUDTimeUTC = now;
        row.LUBy = actor;
        row.LogLUDTimeUTC = now;
        row.LogLUBy = actor;

        if (patch.Details != null)
        {
            foreach (var d in patch.Details)
            {
                if (string.IsNullOrWhiteSpace(d.ProductCode))
                    return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                        "ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidProductCode", "Chi tiết sản phẩm thiếu ProductCode.");
                if (d.ValPoint < 0)
                    return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Bad(
                        "ErridInBrand.Mst_LoyaltyProgram_UpdateX_InvalidValPoint", "Điểm tích lũy phải >= 0.");
            }
            var oldDtls = await db.MstLoyaltyProgramDtls.Where(d => d.ProgramNoSys == row.ProgramNoSys).ToListAsync();
            db.MstLoyaltyProgramDtls.RemoveRange(oldDtls);
            foreach (var d in patch.Details)
            {
                db.MstLoyaltyProgramDtls.Add(new MstLoyaltyProgramDtl
                {
                    ProgramNoSys = row.ProgramNoSys,
                    NetworkID = d.NetworkID ?? row.NetworkID,
                    OrgID_PDG = d.OrgID_PDG ?? row.OrgID,
                    ProductGrpCode = d.ProductGrpCode?.Trim(),
                    OrgID_PD = d.OrgID_PD ?? row.OrgID,
                    ProductCode = d.ProductCode.Trim(),
                    ProductCodeUser = d.ProductCodeUser?.Trim() ?? d.md_ProductCodeUser?.Trim(),
                    md_ProductCodeUser = d.md_ProductCodeUser?.Trim() ?? d.ProductCodeUser?.Trim(),
                    ProductName = d.ProductName?.Trim() ?? d.md_ProductName?.Trim(),
                    md_ProductName = d.md_ProductName?.Trim() ?? d.ProductName?.Trim(),
                    ValPoint = d.ValPoint,
                    ValeTEMCoin = d.ValeTEMCoin,
                    FlagActive = string.IsNullOrWhiteSpace(d.FlagActive) ? "1" : d.FlagActive.Trim(),
                    Remark = d.Remark?.Trim(),
                    LogLUDTimeUTC = now,
                    LogLUBy = actor
                });
            }
        }

        await db.SaveChangesAsync();
        var dtls = await db.MstLoyaltyProgramDtls.Where(d => d.ProgramNoSys == row.ProgramNoSys).OrderBy(d => d.Id).ToListAsync();
        return BizResult<(MstLoyaltyProgram, List<MstLoyaltyProgramDtl>)>.Success((row, dtls));
    }

    public async Task<BizResult<bool>> DeleteLoyaltyProgramAsync(int id)
    {
        var row = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == id);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", "Không tìm thấy chương trình tích điểm.");
        if (!string.IsNullOrWhiteSpace(row.EffDateProgramStart)
            && DateTime.TryParse(row.EffDateProgramStart, out var startDate)
            && DateTime.Today > startDate.Date)
        {
            return BizResult<bool>.Bad(
                "ErridInBrand.Mst_LoyaltyProgram_DeleteX_Input_InvalidToday_EffDateProgramStart",
                "Không thể xóa chương trình tích điểm đã qua ngày bắt đầu hiệu lực.");
        }
        var dtls = await db.MstLoyaltyProgramDtls.Where(d => d.ProgramNoSys == row.ProgramNoSys).ToListAsync();
        db.MstLoyaltyProgramDtls.RemoveRange(dtls);
        db.MstLoyaltyPrograms.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<BizResult<MstLoyaltyProgramDtl>> AddLoyaltyProgramDetailAsync(int programId, MstLoyaltyProgramDtl dtl, string actor = "api")
    {
        var prog = await db.MstLoyaltyPrograms.FirstOrDefaultAsync(x => x.Id == programId);
        if (prog == null)
            return BizResult<MstLoyaltyProgramDtl>.Missing("ErridInBrand.Mst_LoyaltyProgram_CheckDB_Mst_LoyaltyProgramNotFound", "Không tìm thấy chương trình.");
        if (string.IsNullOrWhiteSpace(dtl.ProductCode))
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidProductCode", "Mã sản phẩm không được để trống.");
        if (dtl.ValPoint < 0)
            return BizResult<MstLoyaltyProgramDtl>.Bad("ErridInBrand.Mst_LoyaltyProgram_CreateX_InvalidValPoint", "Điểm tích lũy phải >= 0.");

        var prdCode = dtl.ProductCode.Trim();
        var prd = await db.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductCode == prdCode || p.Code == prdCode || p.ProductCodeUser == prdCode);
        var resolvedName = dtl.ProductName?.Trim() ?? dtl.md_ProductName?.Trim() ?? prd?.ProductName ?? prd?.Name ?? prdCode;
        var resolvedCodeUser = dtl.ProductCodeUser?.Trim() ?? dtl.md_ProductCodeUser?.Trim() ?? prd?.ProductCodeUser ?? prd?.Code ?? prdCode;
        var resolvedGrp = !string.IsNullOrWhiteSpace(dtl.ProductGrpCode) ? dtl.ProductGrpCode.Trim() : prd?.ProductGrpCode;

        var row = new MstLoyaltyProgramDtl
        {
            ProgramNoSys = prog.ProgramNoSys,
            NetworkID = prog.NetworkID,
            OrgID_PDG = dtl.OrgID_PDG ?? prog.OrgID,
            ProductGrpCode = resolvedGrp,
            OrgID_PD = dtl.OrgID_PD ?? prog.OrgID,
            ProductCode = prd?.ProductCode ?? prdCode,
            ProductCodeUser = resolvedCodeUser,
            md_ProductCodeUser = resolvedCodeUser,
            ProductName = resolvedName,
            md_ProductName = resolvedName,
            ValPoint = dtl.ValPoint,
            ValeTEMCoin = dtl.ValeTEMCoin,
            FlagActive = string.IsNullOrWhiteSpace(dtl.FlagActive) ? "1" : dtl.FlagActive.Trim(),
            Remark = dtl.Remark?.Trim(),
            LogLUDTimeUTC = NowUtc(),
            LogLUBy = actor
        };
        db.MstLoyaltyProgramDtls.Add(row);
        await db.SaveChangesAsync();
        return BizResult<MstLoyaltyProgramDtl>.Success(row);
    }

    public async Task<BizResult<bool>> DeleteLoyaltyProgramDetailAsync(int dtlId)
    {
        var row = await db.MstLoyaltyProgramDtls.FirstOrDefaultAsync(x => x.Id == dtlId);
        if (row == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_LoyaltyProgram_CreateX_Input_Mst_LoyaltyProgramDtlTblNotFound", "Không tìm thấy dòng chi tiết.");
        db.MstLoyaltyProgramDtls.Remove(row);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 5. Reports/BindDataRpt_ProductionAndBroken_YEAR
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<RptProductionAndBrokenYearUI> GetProductionAndBrokenYearAsync(string? yearFrom, string? yearTo, string? workshopCode)
    {
        var q = db.RptProductionAndBrokens.Where(x => x.RptType == "YEAR");
        if (!string.IsNullOrWhiteSpace(workshopCode))
        {
            var ws = workshopCode.Trim();
            q = q.Where(x => x.WorkShopCode == ws);
        }
        if (!string.IsNullOrWhiteSpace(yearFrom))
        {
            var yf = yearFrom.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, yf) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(yearTo))
        {
            var yt = yearTo.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, yt) <= 0);
        }

        var raw = await q.OrderBy(x => x.ReportDate).ToListAsync();
        var grouped = raw.GroupBy(x => x.ReportDate).OrderBy(g => g.Key)
            .Select(g => new RptProductionAndBrokenYearRowUI
            {
                ReportDate = g.Key,
                ToTalQtyProduction = g.Sum(r => r.ToTalQtyProduction),
                ToTalQtyBrokenPrd = g.Sum(r => r.ToTalQtyBrokenPrd),
                ToTalQtyBrokenNK = g.Sum(r => r.ToTalQtyBrokenNK),
                ToTalQtyBrokenInv = g.Sum(r => r.ToTalQtyBrokenInv)
            }).ToList();

        return new RptProductionAndBrokenYearUI
        {
            ListYear = grouped,
            SumOfToTalQtyProduction = grouped.Sum(x => x.ToTalQtyProduction),
            SumOfToTalQtyBrokenPrd = grouped.Sum(x => x.ToTalQtyBrokenPrd),
            SumOfToTalQtyBrokenNK = grouped.Sum(x => x.ToTalQtyBrokenNK),
            SumOfToTalQtyBrokenInv = grouped.Sum(x => x.ToTalQtyBrokenInv)
        };
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 6. Reports/Rpt_Inv_VerifiedIDInOut_ByPeriod
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvVerifiedIDInOutByPeriod>> GetVerifiedIDInOutAsync(string? from, string? to, string? factory)
    {
        var q = db.RptInvVerifiedIDInOutByPeriods.AsQueryable();
        if (!string.IsNullOrWhiteSpace(from))
        {
            var f = from.Trim();
            q = q.Where(x => string.Compare(x.CreateDTime, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(to))
        {
            var t = to.Trim();
            q = q.Where(x => string.Compare(x.CreateDTime, t) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(factory))
        {
            var pat = $"%{factory.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.Factory, pat) || EF.Functions.Like(x.RefNoSys, pat));
        }
        return await q.OrderByDescending(x => x.CreateDTime).ThenBy(x => x.RefNoSys).ToListAsync();
    }

    public async Task<BizResult<RptInvVerifiedIDInOutByPeriod>> CreateVerifiedIDInOutAsync(RptInvVerifiedIDInOutByPeriod input)
    {
        var refNo = input.RefNoSys?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(refNo))
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad("ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", "Số phiếu xuất kho (RefNoSys) không được để trống.");
        if (input.QtyInit < 0 || input.QtyVerified < 0)
            return BizResult<RptInvVerifiedIDInOutByPeriod>.Bad("ErridInBrand.Rpt_Inv_VerifiedIDInOut_ByPeriod", "Số lượng không được âm.");

        var row = new RptInvVerifiedIDInOutByPeriod
        {
            RefNoSys = refNo,
            Factory = input.Factory?.Trim() ?? "",
            CreateDTime = string.IsNullOrWhiteSpace(input.CreateDTime) ? DateTime.Today.ToString("yyyy-MM-dd") : input.CreateDTime.Trim(),
            CustomerName = input.CustomerName?.Trim() ?? "",
            AreaName = input.AreaName?.Trim() ?? "",
            ProductName = input.ProductName?.Trim() ?? "",
            QtyInit = input.QtyInit,
            QtyVerified = input.QtyVerified,
            QtyRemain = input.QtyRemain != 0 ? input.QtyRemain : input.QtyInit - input.QtyVerified
        };
        db.RptInvVerifiedIDInOutByPeriods.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptInvVerifiedIDInOutByPeriod>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 7. Reports/Rpt_Inv_VerifiedIDInOut_DoubtByPeriod
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvVerifiedIDInOutDoubtByPeriod>> GetVerifiedIDInOutDoubtAsync(string? from, string? to, string? factory)
    {
        var q = db.RptInvVerifiedIDInOutDoubtByPeriods.AsQueryable();
        if (!string.IsNullOrWhiteSpace(from))
        {
            var f = from.Trim();
            q = q.Where(x => string.Compare(x.CreateDTimeUTC, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(to))
        {
            var t = to.Trim();
            q = q.Where(x => string.Compare(x.CreateDTimeUTC, t) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(factory))
        {
            var pat = $"%{factory.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.Factory, pat) || EF.Functions.Like(x.RefNoSys, pat));
        }
        return await q.OrderByDescending(x => x.CreateDTimeUTC).ThenBy(x => x.RefNoSys).ToListAsync();
    }

    public async Task<BizResult<RptInvVerifiedIDInOutDoubtByPeriod>> CreateVerifiedIDInOutDoubtAsync(RptInvVerifiedIDInOutDoubtByPeriod input)
    {
        var refNo = input.RefNoSys?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(refNo))
            return BizResult<RptInvVerifiedIDInOutDoubtByPeriod>.Bad("ErridInBrand.Rpt_Inv_VerifiedIDInOut_DoubtByPeriod", "Số phiếu xuất kho nghi ngờ không được để trống.");
        if (input.QtyPlan < 0 || input.QtyVerified < 0 || input.QtySaves < 0)
            return BizResult<RptInvVerifiedIDInOutDoubtByPeriod>.Bad("ErridInBrand.Rpt_Inv_VerifiedIDInOut_DoubtByPeriod", "Số lượng/số lần lưu không được âm.");

        var row = new RptInvVerifiedIDInOutDoubtByPeriod
        {
            RefNoSys = refNo,
            Factory = input.Factory?.Trim() ?? "",
            CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? DateTime.Today.ToString("yyyy-MM-dd") : input.CreateDTimeUTC.Trim(),
            ProductName = input.ProductName?.Trim() ?? "",
            CustomerName = input.CustomerName?.Trim() ?? "",
            AreaName = input.AreaName?.Trim() ?? "",
            QtySaves = input.QtySaves,
            QtyPlan = input.QtyPlan,
            QtyVerified = input.QtyVerified,
            QtyRemain = input.QtyRemain != 0 ? input.QtyRemain : input.QtyPlan - input.QtyVerified
        };
        db.RptInvVerifiedIDInOutDoubtByPeriods.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptInvVerifiedIDInOutDoubtByPeriod>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 8. Reports/Rpt_InvIVID_LifeCircleIDNoByPeriod
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvIVIDLifeCircleIDNoByPeriod>> GetLifeCircleIDNoAsync(string? monthFrom, string? monthTo, string? invCode)
    {
        var q = db.RptInvIVIDLifeCircleIDNoByPeriods.AsQueryable();
        if (!string.IsNullOrWhiteSpace(monthFrom))
        {
            var mf = monthFrom.Trim();
            if (mf.Length >= 7) mf = mf[..7];
            q = q.Where(x => string.Compare(x.PeriodMonth, mf) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(monthTo))
        {
            var mt = monthTo.Trim();
            if (mt.Length >= 7) mt = mt[..7];
            q = q.Where(x => string.Compare(x.PeriodMonth, mt) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(invCode))
        {
            var ic = invCode.Trim();
            q = q.Where(x => x.InvCode == ic);
        }
        return await q.OrderBy(x => x.PeriodMonth).ThenBy(x => x.InvCode).ToListAsync();
    }

    public async Task<BizResult<RptInvIVIDLifeCircleIDNoByPeriod>> CreateLifeCircleIDNoAsync(RptInvIVIDLifeCircleIDNoByPeriod input)
    {
        var month = input.PeriodMonth?.Trim() ?? "";
        var invCode = input.InvCode?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(month) || string.IsNullOrWhiteSpace(invCode))
            return BizResult<RptInvIVIDLifeCircleIDNoByPeriod>.Bad("ErridInBrand.Rpt_InvIVID_LifeCircleIDNoByPeriod", "Cần Tháng kỳ (PeriodMonth) và Mã xưởng (InvCode).");

        var row = new RptInvIVIDLifeCircleIDNoByPeriod
        {
            PeriodMonth = month.Length >= 7 ? month[..7] : month,
            OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim(),
            InvCode = invCode,
            InvName = string.IsNullOrWhiteSpace(input.InvName) ? invCode : input.InvName.Trim(),
            QtyVerifiedID = input.QtyVerifiedID,
            DeltaVerifiedID = input.DeltaVerifiedID,
            QtySales = input.QtySales,
            DeltaSales = input.DeltaSales,
            QtySearch = input.QtySearch,
            DeltaSearch = input.DeltaSearch,
            QtyWarranty = input.QtyWarranty,
            DeltaWarranty = input.DeltaWarranty
        };
        db.RptInvIVIDLifeCircleIDNoByPeriods.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptInvIVIDLifeCircleIDNoByPeriod>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 9. Reports/Rpt_Map_IDInBox_ByPeriod
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptMapIDInBoxByPeriod>> GetMapIDInBoxAsync(string? from, string? to, string? factory)
    {
        var q = db.RptMapIDInBoxByPeriods.AsQueryable();
        if (!string.IsNullOrWhiteSpace(from))
        {
            var f = from.Trim();
            q = q.Where(x => string.Compare(x.CreateDTime, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(to))
        {
            var t = to.Trim();
            q = q.Where(x => string.Compare(x.CreateDTime, t) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(factory))
        {
            var pat = $"%{factory.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.Factory, pat) || EF.Functions.Like(x.BoxNo, pat) || EF.Functions.Like(x.InvCode, pat));
        }
        return await q.OrderBy(x => x.BoxNo).ToListAsync();
    }

    public async Task<BizResult<RptMapIDInBoxByPeriod>> CreateMapIDInBoxAsync(RptMapIDInBoxByPeriod input)
    {
        var boxNo = input.BoxNo?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(boxNo))
            return BizResult<RptMapIDInBoxByPeriod>.Bad("ErridInBrand.Rpt_Map_IDInBox_ByPeriod", "Mã Block / Hộp (BoxNo) không được để trống.");
        if (input.QtyPlan < 0 || input.QtyBlock < 0)
            return BizResult<RptMapIDInBoxByPeriod>.Bad("ErridInBrand.Rpt_Map_IDInBox_ByPeriod", "Số lượng không được âm.");

        var row = new RptMapIDInBoxByPeriod
        {
            Factory = input.Factory?.Trim() ?? "",
            InvCode = input.InvCode?.Trim() ?? "",
            BoxNo = boxNo,
            QtyPlan = input.QtyPlan,
            QtyBlock = input.QtyBlock,
            QtyRemain = input.QtyRemain != 0 ? input.QtyRemain : input.QtyPlan - input.QtyBlock,
            CreateDTime = string.IsNullOrWhiteSpace(input.CreateDTime) ? DateTime.Today.ToString("yyyy-MM-dd") : input.CreateDTime.Trim()
        };
        db.RptMapIDInBoxByPeriods.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptMapIDInBoxByPeriod>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 10. Reports/Rpt_VerifiedIDAndSales_ByPeriod
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptVerifiedIDAndSalesByPeriod>> GetVerifiedIDAndSalesAsync(string? factory, string? dateFrom, string? dateTo)
    {
        var q = db.RptVerifiedIDAndSalesByPeriods.AsQueryable();
        if (!string.IsNullOrWhiteSpace(factory))
        {
            var pat = $"%{factory.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.Factory, pat));
        }
        if (!string.IsNullOrWhiteSpace(dateFrom))
        {
            var f = dateFrom.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(dateTo))
        {
            var t = dateTo.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, t) <= 0);
        }
        return await q.OrderBy(x => x.Factory).ThenByDescending(x => x.ReportDate).ToListAsync();
    }

    public async Task<BizResult<RptVerifiedIDAndSalesByPeriod>> CreateVerifiedIDAndSalesAsync(RptVerifiedIDAndSalesByPeriod input)
    {
        if (input.QtyProduced < 0 || input.QtySales < 0)
            return BizResult<RptVerifiedIDAndSalesByPeriod>.Bad("ErridInBrand.Rpt_VerifiedIDAndSales_ByPeriod", "Số lượng tem sản xuất / xuất bán phải >= 0.");

        var row = new RptVerifiedIDAndSalesByPeriod
        {
            Factory = string.IsNullOrWhiteSpace(input.Factory) ? "Xưởng mặc định" : input.Factory.Trim(),
            ReportDate = string.IsNullOrWhiteSpace(input.ReportDate) ? DateTime.Today.ToString("yyyy-MM-dd") : input.ReportDate.Trim(),
            QtyProduced = input.QtyProduced,
            QtySales = input.QtySales
        };
        db.RptVerifiedIDAndSalesByPeriods.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptVerifiedIDAndSalesByPeriod>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 11. Reports/RptInv_BalanceSerial (Inv_InventoryBalance)
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<InvInventoryBalance>> GetBalanceSerialAsync(string? partCode, string? q)
    {
        var query = db.InvInventoryBalances.AsQueryable();
        if (!string.IsNullOrWhiteSpace(partCode) && partCode.Trim() != "Tất cả")
        {
            var pc = partCode.Trim();
            query = query.Where(x => x.PartCode == pc);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.InvCode, pat)
                                  || EF.Functions.Like(x.PartCode, pat)
                                  || (x.PartName != null && EF.Functions.Like(x.PartName, pat)));
        }
        return await query.OrderBy(x => x.InvCode).ThenBy(x => x.PartCode).ToListAsync();
    }

    public async Task<BizResult<InvInventoryBalance>> CreateBalanceSerialAsync(InvInventoryBalance input, string actor = "api")
    {
        var invCode = input.InvCode?.Trim() ?? "";
        var partCode = input.PartCode?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(invCode) || string.IsNullOrWhiteSpace(partCode))
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Inv_InventoryBalance_Get", "Cần Mã kho (InvCode) và Mã sản phẩm (PartCode).");
        if (input.QtyTotalOK < 0 || input.QtyPlanTotal < 0)
            return BizResult<InvInventoryBalance>.Bad("ErridInBrand.Inv_InventoryBalance_Get", "Số lượng tồn không được âm.");

        var existing = await db.InvInventoryBalances.FirstOrDefaultAsync(x => x.InvCode == invCode && x.PartCode == partCode);
        var now = NowUtc();
        if (existing != null)
        {
            existing.PartName = input.PartName?.Trim() ?? existing.PartName;
            existing.QtyTotalOK = input.QtyTotalOK;
            existing.QtyBlockOK = input.QtyBlockOK;
            existing.QtyAvailOK = input.QtyAvailOK != 0 ? input.QtyAvailOK : input.QtyTotalOK - input.QtyBlockOK;
            existing.QtyTotalNG = input.QtyTotalNG;
            existing.QtyBlockNG = input.QtyBlockNG;
            existing.QtyAvailNG = input.QtyAvailNG;
            existing.QtyPlanTotal = input.QtyPlanTotal != 0 ? input.QtyPlanTotal : input.QtyTotalOK;
            existing.QtyPlanBlock = input.QtyPlanBlock;
            existing.QtyPlanAvail = input.QtyPlanAvail;
            existing.LogLUDTimeUTC = now;
            existing.LogLUBy = actor;
            await db.SaveChangesAsync();
            return BizResult<InvInventoryBalance>.Success(existing);
        }

        var row = new InvInventoryBalance
        {
            InvCode = invCode,
            PartCode = partCode,
            PartName = input.PartName?.Trim() ?? partCode,
            NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim(),
            MST = string.IsNullOrWhiteSpace(input.MST) ? "0106881234" : input.MST.Trim(),
            QtyTotalOK = input.QtyTotalOK,
            QtyBlockOK = input.QtyBlockOK,
            QtyAvailOK = input.QtyAvailOK != 0 ? input.QtyAvailOK : input.QtyTotalOK - input.QtyBlockOK,
            QtyTotalNG = input.QtyTotalNG,
            QtyBlockNG = input.QtyBlockNG,
            QtyAvailNG = input.QtyAvailNG,
            QtyPlanTotal = input.QtyPlanTotal != 0 ? input.QtyPlanTotal : input.QtyTotalOK,
            QtyPlanBlock = input.QtyPlanBlock,
            QtyPlanAvail = input.QtyPlanAvail,
            LogLUDTimeUTC = now,
            LogLUBy = actor
        };
        db.InvInventoryBalances.Add(row);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryBalance>.Success(row);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // 12. Reports/RptInv_InventoryBalanceMonth
    // ═════════════════════════════════════════════════════════════════════════
    public async Task<List<RptInvInventoryBalanceMonth>> GetInventoryBalanceMonthAsync(string? fromMonth, string? toMonth, string? q)
    {
        var query = db.RptInvInventoryBalanceMonths.AsQueryable();
        if (!string.IsNullOrWhiteSpace(fromMonth))
        {
            var fm = fromMonth.Trim();
            if (fm.Length >= 7) fm = fm[..7];
            query = query.Where(x => string.Compare(x.PeriodMonth, fm) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toMonth))
        {
            var tm = toMonth.Trim();
            if (tm.Length >= 7) tm = tm[..7];
            query = query.Where(x => string.Compare(x.PeriodMonth, tm) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            query = query.Where(x => EF.Functions.Like(x.PartCode, pat)
                                  || EF.Functions.Like(x.PartName, pat)
                                  || EF.Functions.Like(x.InvCode, pat));
        }
        return await query.OrderBy(x => x.PeriodMonth).ThenBy(x => x.PartCode).ToListAsync();
    }

    public async Task<BizResult<RptInvInventoryBalanceMonth>> CreateInventoryBalanceMonthAsync(RptInvInventoryBalanceMonth input)
    {
        var partCode = input.PartCode?.Trim() ?? "";
        var period = input.PeriodMonth?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(partCode))
            return BizResult<RptInvInventoryBalanceMonth>.Bad("ErridInBrand.WAS_Rpt_InvInventoryBalanceMonth", "Mã sản phẩm (PartCode) không được để trống.");
        if (string.IsNullOrWhiteSpace(period))
            period = DateTime.Today.ToString("yyyy-MM");

        var endQty = input.TotalQtyInvEnd != 0
            ? input.TotalQtyInvEnd
            : input.TotalQtyInvBegin + input.TotalQtyIn - input.TotalQtyOut;

        var row = new RptInvInventoryBalanceMonth
        {
            InvCode = string.IsNullOrWhiteSpace(input.InvCode) ? "KHO.TP1" : input.InvCode.Trim(),
            PartCode = partCode,
            PartName = string.IsNullOrWhiteSpace(input.PartName) ? partCode : input.PartName.Trim(),
            PartType = string.IsNullOrWhiteSpace(input.PartType) ? "TP" : input.PartType.Trim(),
            PartTypeName = string.IsNullOrWhiteSpace(input.PartTypeName) ? "Thành phẩm" : input.PartTypeName.Trim(),
            PeriodMonth = period.Length >= 7 ? period[..7] : period,
            TotalQtyInvBegin = input.TotalQtyInvBegin,
            TotalQtyIn = input.TotalQtyIn,
            TotalQtyOut = input.TotalQtyOut,
            TotalQtyInvEnd = endQty
        };
        db.RptInvInventoryBalanceMonths.Add(row);
        await db.SaveChangesAsync();
        return BizResult<RptInvInventoryBalanceMonth>.Success(row);
    }
}
