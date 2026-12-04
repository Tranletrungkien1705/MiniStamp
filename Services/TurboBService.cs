using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

// ── Patch DTOs (Partial PUT anti-wipe cho Turbo-B) ──────────────────────────
public class TplViewEventPatch
{
    public string? NetworkID { get; set; }
    public string? TplVEDesc { get; set; }
    public string? CTECode { get; set; }
    public string? TplVEDetail { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagBG { get; set; }
    public string? ELTSTplVEId { get; set; }
    public string? mcte_CTEDesc { get; set; }
    public string? FunctionActionType { get; set; }
}

public class ColumnConfigGroupPatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? ColumnGrpName { get; set; }
    public int? ColumnGrpFormat { get; set; }
    public string? ColumnGrpDesc { get; set; }
    public string? FlagActive { get; set; }
}

public class InvInTypePatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? InvInTypeName { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagStatistic { get; set; }
}

public class InvOutTypePatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? InvOutTypeName { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagStatistic { get; set; }
}

public class TemplateNWTypePatch
{
    public string? NetworkID { get; set; }
    public string? TplNWTDesc { get; set; }
    public string? TplNWTStatus { get; set; }
    public string? Remark { get; set; }
}

public class CustomerAdditionalInfoInput
{
    public string? RepresentName { get; set; }
    public string? RepresentPosition { get; set; }
    public string? GovIDCardNo { get; set; }
    public string? GovIDType { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNo { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Fax { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? Facebook { get; set; }
    public string? InvoiceCustomerName { get; set; }
    public string? InvoiceOrgName { get; set; }
    public string? MST { get; set; }
    public string? InvoiceCustomerAddress { get; set; }
    public string? InvoiceEmailSend { get; set; }
    public string? ListOfCustDynamicFieldValue { get; set; }
}

// ── UI ViewModels cho Reports 1:1 ────────────────────────────────────────────
public class RptInvInventoryBalanceUI
{
    public string? OrgID { get; set; }
    public string ProductCode { get; set; } = "";
    public string? mp_ProductCodeBase { get; set; }
    public string? mp_ProductCodeRoot { get; set; }
    public string? mp_ProductCodeUser { get; set; }
    public string? mp_ProductName { get; set; }
    public string? mp_ProductNameEN { get; set; }
    public string? mp_FlagLot { get; set; }
    public string? mp_FlagSerial { get; set; }
    public string? mp_UnitCode { get; set; }
    public decimal mp_ValConvert { get; set; } = 1;
    public decimal QtyTotalOK { get; set; }
    public decimal QtyAvailOK { get; set; }
    public decimal QtyBlockOK { get; set; }
    public decimal ValMixBase { get; set; }
    public string ListInvCode { get; set; } = "";
    public List<RptInvInventoryBalanceUI> ListChild { get; set; } = new();
}

public class RptProductionAndBrokenByShiftUI
{
    public string ReportDate { get; set; } = "";
    public string ShiftCode { get; set; } = "";
    public string ShiftName => ShiftCode switch
    {
        "Shift1" => "Ca sáng",
        "Shift2" => "Ca chiều",
        "Shift3" => "Ca đêm",
        "ShiftAll" => "Tổng ngày",
        _ => ShiftCode
    };
    public int ToTalQtyProduction { get; set; }
    public int ToTalQtyBrokenPrd { get; set; }
    public int ToTalQtyBrokenNK { get; set; }
    public string ToTalQtyBrokenInv { get; set; } = "";
}

public class RptProductionAndBrokenDayUI
{
    public string ReportDate { get; set; } = "";
    public List<RptProductionAndBrokenByShiftUI> Shifts { get; set; } = new();
}

public class RptProductionAndBrokenMonthUI
{
    public string ReportDate { get; set; } = "";
    public int ToTalQtyProduction { get; set; }
    public int ToTalQtyBrokenPrd { get; set; }
    public int ToTalQtyBrokenNK { get; set; }
    public int ToTalQtyBrokenInv { get; set; }
}

public class RptProductionAndBrokenUI
{
    public int SumOfToTalQtyProduction { get; set; }
    public int SumOfToTalQtyBrokenPrd { get; set; }
    public int SumOfToTalQtyBrokenNK { get; set; }
    public int SumOfToTalQtyBrokenInv { get; set; }
    public List<RptProductionAndBrokenDayUI> ListDay { get; set; } = new();
    public List<RptProductionAndBrokenMonthUI> ListMonth { get; set; } = new();
}

public interface ITurboBService
{
    // 1. Mst_Customer/AdditionalInformation
    Task<BizResult<MstCustomer>> UpdateCustomerAdditionalInfoAsync(int id, CustomerAdditionalInfoInput input, string actor = "api");
    Task<BizResult<CustomerDynamicField>> CreateCustomerDynamicFieldAsync(CustomerDynamicField input, string actor = "api");

    // 2. Mst_TplViewEvent
    Task<BizResult<MstTplViewEvent>> CreateTplViewEventAsync(MstTplViewEvent input, string actor = "api");
    Task<BizResult<MstTplViewEvent>> UpdateTplViewEventAsync(int id, TplViewEventPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteTplViewEventAsync(int id);

    // 3. Mst_UserMapInventory
    Task<BizResult<MstInventory>> CreateInventoryAsync(MstInventory input, string actor = "api");
    Task<BizResult<List<MstUserMapInventory>>> SaveUserMapInventoryAsync(string invCode, IEnumerable<string> userCodes, string? remark, string actor = "api");

    // 4. Mst_ColumnConfigGroup
    Task<BizResult<MstColumnConfigGroup>> CreateColumnConfigGroupAsync(MstColumnConfigGroup input, string actor = "api");
    Task<BizResult<MstColumnConfigGroup>> UpdateColumnConfigGroupAsync(int id, ColumnConfigGroupPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteColumnConfigGroupAsync(int id);

    // 5. Mst_InvInType
    Task<BizResult<MstInvInType>> CreateInvInTypeAsync(MstInvInType input, string actor = "api");
    Task<BizResult<MstInvInType>> UpdateInvInTypeAsync(int id, InvInTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvInTypeAsync(int id);

    // 6. Mst_InvOutType
    Task<BizResult<MstInvOutType>> CreateInvOutTypeAsync(MstInvOutType input, string actor = "api");
    Task<BizResult<MstInvOutType>> UpdateInvOutTypeAsync(int id, InvOutTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInvOutTypeAsync(int id);

    // 7. Mst_TemplateNWType
    Task<BizResult<MstTemplateNWType>> CreateTemplateNWTypeAsync(MstTemplateNWType input, string actor = "api");
    Task<BizResult<MstTemplateNWType>> UpdateTemplateNWTypeAsync(int id, TemplateNWTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteTemplateNWTypeAsync(int id);

    // 8. Reports/BindDataRpt_Inv_InventoryBalance
    Task<List<RptInvInventoryBalanceUI>> GetInventoryBalanceReportAsync(IEnumerable<string>? invCodes, string? productCode, string? reportDateUtc);
    Task<List<RptInvInventoryBalanceLot>> GetInventoryBalanceLotAsync(string productCode, IEnumerable<string>? invCodes);
    Task<BizResult<RptInvInventoryBalance>> CreateInventoryBalanceAsync(RptInvInventoryBalance input);

    // 9 & 10. Reports/BindDataRpt_ProductionAndBroken_DAY & MONTH
    Task<RptProductionAndBrokenUI> GetProductionAndBrokenDayAsync(string? fromDate, string? toDate, string? workShopCode);
    Task<RptProductionAndBrokenUI> GetProductionAndBrokenMonthAsync(string? fromDate, string? toDate, string? workShopCode);
    Task<BizResult<RptProductionAndBroken>> CreateProductionAndBrokenAsync(RptProductionAndBroken input);
}

public class TurboBService(AppDbContext db, IInBrandBizService coreBiz) : ITurboBService
{
    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    // ── 1. Mst_Customer/AdditionalInformation ────────────────────────────────
    public async Task<BizResult<MstCustomer>> UpdateCustomerAdditionalInfoAsync(int id, CustomerAdditionalInfoInput input, string actor = "api")
    {
        if (!string.IsNullOrWhiteSpace(input.ListOfCustDynamicFieldValue))
        {
            try
            {
                using var doc = JsonDocument.Parse(input.ListOfCustDynamicFieldValue);
                if (doc.RootElement.ValueKind != JsonValueKind.Object && doc.RootElement.ValueKind != JsonValueKind.Array)
                    return BizResult<MstCustomer>.Bad("Customer_DynamicField_SaveX_Input_TblInvalid", "ListOfCustDynamicFieldValue phải là JSON hợp lệ.");
            }
            catch (JsonException)
            {
                return BizResult<MstCustomer>.Bad("Customer_DynamicField_SaveX_Input_TblInvalid", "ListOfCustDynamicFieldValue không đúng định dạng JSON.");
            }
        }

        if (!string.IsNullOrWhiteSpace(input.GovIDType))
        {
            var gCode = input.GovIDType.Trim();
            var existsGov = await db.MstGovIDTypes.AnyAsync(g => g.GovIDType == gCode && g.FlagActive == "1");
            if (!existsGov)
                return BizResult<MstCustomer>.Bad("Mst_GovIDType_CheckDB_GovIDTypeNotFound", $"Loại giấy tờ '{gCode}' không tồn tại hoặc đã ngừng hoạt động.");
        }

        var patch = new CustomerPatch
        {
            RepresentName = input.RepresentName,
            RepresentPosition = input.RepresentPosition,
            GovIDCardNo = input.GovIDCardNo,
            GovIDType = input.GovIDType,
            BankCode = input.BankCode,
            BankName = input.BankName,
            BankAccountNo = input.BankAccountNo,
            ContactName = input.ContactName,
            ContactPhone = input.ContactPhone,
            ContactEmail = input.ContactEmail,
            Fax = input.Fax,
            CustomerDateOfBirth = input.CustomerDateOfBirth,
            Facebook = input.Facebook,
            InvoiceCustomerName = input.InvoiceCustomerName,
            InvoiceOrgName = input.InvoiceOrgName,
            MST = input.MST,
            InvoiceCustomerAddress = input.InvoiceCustomerAddress,
            InvoiceEmailSend = input.InvoiceEmailSend,
            ListOfCustDynamicFieldValue = input.ListOfCustDynamicFieldValue,
            LUBy = actor
        };
        var res = await coreBiz.ValidateAndUpdateCustomerAsync(id, patch, actor);
        if (res.Ok && res.Data != null && !string.IsNullOrWhiteSpace(res.Data.GovIDType))
        {
            var gov = await db.MstGovIDTypes.FirstOrDefaultAsync(g => g.GovIDType == res.Data.GovIDType);
            if (gov != null)
            {
                res.Data.mg_GovIDTypeName = gov.GovIDTypeName;
                await db.SaveChangesAsync();
            }
        }
        return res;
    }

    public async Task<BizResult<CustomerDynamicField>> CreateCustomerDynamicFieldAsync(CustomerDynamicField input, string actor = "api")
    {
        var code = input.Code?.Trim() ?? "";
        var title = input.Title?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<CustomerDynamicField>.Bad("Customer_DynamicField_SaveX_Input_TblInvalid", "Mã trường bổ sung không được để trống.");
        if (string.IsNullOrWhiteSpace(title))
            return BizResult<CustomerDynamicField>.Bad("Customer_DynamicField_SaveX_Input_TblInvalid", "Tên trường bổ sung không được để trống.");
        if (await db.CustomerDynamicFields.AnyAsync(x => x.Code == code))
            return BizResult<CustomerDynamicField>.Bad("Customer_DynamicField_SaveX_Input_TblInvalid", $"Mã trường '{code}' đã tồn tại.");

        input.Code = code;
        input.Title = title;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = NowUtc();
        db.CustomerDynamicFields.Add(input);
        await db.SaveChangesAsync();
        return BizResult<CustomerDynamicField>.Success(input);
    }

    // ── 2. Mst_TplViewEvent ──────────────────────────────────────────────────
    public async Task<BizResult<MstTplViewEvent>> CreateTplViewEventAsync(MstTplViewEvent input, string actor = "api")
    {
        var code = input.TplVECode?.Trim() ?? "";
        var desc = input.TplVEDesc?.Trim() ?? "";
        var detail = input.TplVEDetail?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_Create_InvalidTplVECode", "Mã template không được để trống.");
        if (string.IsNullOrWhiteSpace(desc))
            return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_Create_InvalidTplVEDesc", "Mô tả template không được để trống.");
        if (string.IsNullOrWhiteSpace(detail))
            return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_Create_InvalidTplVEDetail", "Chi tiết template không được để trống.");
        if (await db.MstTplViewEvents.AnyAsync(x => x.TplVECode == code))
            return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_CheckDB_TplViewEventExist", $"Mã template '{code}' đã tồn tại.");

        var now = NowUtc();
        input.TplVECode = code;
        input.TplVEDesc = desc;
        input.TplVEDetail = detail;
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.FlagBG = input.FlagBG == "1" ? "1" : "0";
        input.CreateBy ??= actor;
        input.CreateDTimeUTC ??= now;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;
        db.MstTplViewEvents.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstTplViewEvent>.Success(input);
    }

    public async Task<BizResult<MstTplViewEvent>> UpdateTplViewEventAsync(int id, TplViewEventPatch patch, string actor = "api")
    {
        var item = await db.MstTplViewEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstTplViewEvent>.Missing("Mst_TplViewEvent_CheckDB_TplViewEventNotFound", "Không tìm thấy template.");
        if (item.FlagBG == "1")
            return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_CheckDB_FlagBGNotMatched", $"Không thể sửa template hệ thống '{item.TplVEDesc}' (FlagBG=1).");

        if (patch.TplVEDesc != null)
        {
            if (string.IsNullOrWhiteSpace(patch.TplVEDesc))
                return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_Update_InvalidTplVEDesc", "Mô tả template không được để trống.");
            item.TplVEDesc = patch.TplVEDesc.Trim();
        }
        if (patch.TplVEDetail != null)
        {
            if (string.IsNullOrWhiteSpace(patch.TplVEDetail))
                return BizResult<MstTplViewEvent>.Bad("Mst_TplViewEvent_Update_InvalidTplVEDetail", "Chi tiết template không được để trống.");
            item.TplVEDetail = patch.TplVEDetail.Trim();
        }
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();
        if (patch.CTECode != null) item.CTECode = patch.CTECode.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark;
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive == "1" ? "1" : "0";
        if (patch.ELTSTplVEId != null) item.ELTSTplVEId = patch.ELTSTplVEId;
        if (patch.mcte_CTEDesc != null) item.mcte_CTEDesc = patch.mcte_CTEDesc;
        if (patch.FunctionActionType != null) item.FunctionActionType = patch.FunctionActionType;

        var now = NowUtc();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;
        await db.SaveChangesAsync();
        return BizResult<MstTplViewEvent>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteTplViewEventAsync(int id)
    {
        var item = await db.MstTplViewEvents.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Mst_TplViewEvent_CheckDB_TplViewEventNotFound", "Không tìm thấy template.");
        if (item.FlagBG == "1")
            return BizResult<bool>.Bad("Mst_TplViewEvent_CheckDB_FlagBGNotMatched", $"Không thể xóa template hệ thống '{item.TplVEDesc}' (FlagBG=1).");
        db.MstTplViewEvents.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 3. Mst_UserMapInventory ──────────────────────────────────────────────
    public async Task<BizResult<MstInventory>> CreateInventoryAsync(MstInventory input, string actor = "api")
    {
        var invCode = input.InvCode?.Trim() ?? "";
        var invName = input.InvName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<MstInventory>.Bad("Mst_Inventory_Create_InvalidInvCode", "Mã kho không được để trống.");
        if (string.IsNullOrWhiteSpace(invName))
            return BizResult<MstInventory>.Bad("Mst_Inventory_Create_InvalidInvName", "Tên kho không được để trống.");
        if (await db.MstInventories.AnyAsync(x => x.InvCode == invCode))
            return BizResult<MstInventory>.Bad("Mst_Inventory_CheckDB_InventoryExist", $"Mã kho '{invCode}' đã tồn tại.");

        input.InvCode = invCode;
        input.InvName = invName;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagIn_Out = input.FlagIn_Out == "0" ? "0" : "1";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = NowUtc();
        db.MstInventories.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstInventory>.Success(input);
    }

    public async Task<BizResult<List<MstUserMapInventory>>> SaveUserMapInventoryAsync(
        string invCode, IEnumerable<string> userCodes, string? remark, string actor = "api")
    {
        var code = invCode?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_UserMapInventory_Save_Mst_UserMapInventoryTblInvalid", "Mã kho không được để trống.");

        var inv = await db.MstInventories.FirstOrDefaultAsync(x => x.InvCode == code);
        if (inv == null)
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_UserMapInventory_Save_MstUserMapInventoryTblNotFound", $"Kho '{code}' không tồn tại.");
        if (inv.FlagActive != "1" || inv.FlagIn_Out != "1")
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho '{code}' không ở trạng thái hoạt động nhập/xuất (FlagActive=1, FlagIn_Out=1).");

        var distinctUsers = userCodes
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (distinctUsers.Count < 1)
            return BizResult<List<MstUserMapInventory>>.Bad("Mst_UserMapInventory_Save_Mst_UserMapInventoryTblInvalid", "Cần chọn ít nhất 1 người dùng để gán vào kho.");

        foreach (var uc in distinctUsers)
        {
            var existsUser = await db.SysUsers.AnyAsync(u => u.UserCode == uc && u.FlagActive == "1");
            if (!existsUser)
                return BizResult<List<MstUserMapInventory>>.Bad("Mst_UserMapInventory_Save_Mst_UserMapInventoryTblInvalid", $"Người dùng '{uc}' không tồn tại hoặc không hoạt động.");
        }

        var existing = await db.MstUserMapInventories.Where(x => x.InvCode == code).ToListAsync();
        if (existing.Count > 0) db.MstUserMapInventories.RemoveRange(existing);

        var now = NowUtc();
        var added = distinctUsers.Select(uc => new MstUserMapInventory
        {
            OrgID = inv.OrgID ?? "ORG001",
            NetworkID = inv.NetworkID ?? "NET001",
            InvCode = code,
            UserCode = uc,
            Remark = remark ?? "",
            LogLUBy = actor,
            LogLUDTimeUTC = now
        }).ToList();

        if (added.Count > 0) db.MstUserMapInventories.AddRange(added);
        await db.SaveChangesAsync();
        return BizResult<List<MstUserMapInventory>>.Success(added);
    }

    // ── 4. Mst_ColumnConfigGroup ─────────────────────────────────────────────
    public async Task<BizResult<MstColumnConfigGroup>> CreateColumnConfigGroupAsync(MstColumnConfigGroup input, string actor = "api")
    {
        var code = input.ColumnConfigGrpCode?.Trim() ?? "";
        var name = input.ColumnGrpName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstColumnConfigGroup>.Bad("Mst_ColumnConfigGroup_Create_InvalidColumnConfigGrpCode", "Mã nhóm cấu hình không được để trống.");
        if (input.ColumnGrpFormat < 0)
            return BizResult<MstColumnConfigGroup>.Bad("Mst_ColumnConfigGroup_Create_Invalid_GrpFormat", "Số chữ số phần thập phân phải >= 0.");
        if (await db.MstColumnConfigGroups.AnyAsync(x => x.ColumnConfigGrpCode == code))
            return BizResult<MstColumnConfigGroup>.Bad("Mst_ColumnConfigGroup_CheckDB_ColumnConfigGrpCodeExist", $"Mã nhóm '{code}' đã tồn tại.");

        input.ColumnConfigGrpCode = code;
        input.ColumnGrpName = string.IsNullOrWhiteSpace(name) ? code : name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = NowUtc();
        db.MstColumnConfigGroups.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstColumnConfigGroup>.Success(input);
    }

    public async Task<BizResult<MstColumnConfigGroup>> UpdateColumnConfigGroupAsync(int id, ColumnConfigGroupPatch patch, string actor = "api")
    {
        var item = await db.MstColumnConfigGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstColumnConfigGroup>.Missing("Mst_ColumnConfigGroup_CheckDB_ColumnConfigGrpCodeNotFound", "Không tìm thấy nhóm cấu hình.");

        if (patch.ColumnGrpFormat.HasValue)
        {
            if (patch.ColumnGrpFormat.Value < 0)
                return BizResult<MstColumnConfigGroup>.Bad("Mst_ColumnConfigGroup_Update_Invalid_GrpFormat", "Số chữ số phần thập phân phải >= 0.");
            item.ColumnGrpFormat = patch.ColumnGrpFormat.Value;
        }
        if (patch.ColumnGrpName != null)
            item.ColumnGrpName = string.IsNullOrWhiteSpace(patch.ColumnGrpName) ? item.ColumnGrpName : patch.ColumnGrpName.Trim();
        if (patch.ColumnGrpDesc != null) item.ColumnGrpDesc = patch.ColumnGrpDesc;
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive == "1" ? "1" : "0";
        if (patch.OrgID != null) item.OrgID = patch.OrgID;
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID;

        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstColumnConfigGroup>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteColumnConfigGroupAsync(int id)
    {
        var item = await db.MstColumnConfigGroups.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Mst_ColumnConfigGroup_CheckDB_ColumnConfigGrpCodeNotFound", "Không tìm thấy nhóm cấu hình.");
        db.MstColumnConfigGroups.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 5. Mst_InvInType ─────────────────────────────────────────────────────
    public async Task<BizResult<MstInvInType>> CreateInvInTypeAsync(MstInvInType input, string actor = "api")
    {
        var code = input.InvInType?.Trim() ?? "";
        var name = input.InvInTypeName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstInvInType>.Bad("Mst_InvInType_Create_InvalidInvInType", "Mã loại nhập kho không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstInvInType>.Bad("Mst_InvInType_Create_InvalidInvInTypeName", "Tên loại nhập kho không được để trống.");
        if (await db.MstInvInTypes.AnyAsync(x => x.InvInType == code))
            return BizResult<MstInvInType>.Bad("Mst_InvInType_CheckDB_InvInTypeExist", $"Mã loại nhập kho '{code}' đã tồn tại.");

        input.InvInType = code;
        input.InvInTypeName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.FlagStatistic = input.FlagStatistic == "0" ? "0" : "1";
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = NowUtc();
        db.MstInvInTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstInvInType>.Success(input);
    }

    public async Task<BizResult<MstInvInType>> UpdateInvInTypeAsync(int id, InvInTypePatch patch, string actor = "api")
    {
        var item = await db.MstInvInTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstInvInType>.Missing("Mst_InvInType_CheckDB_InvInTypeNotFound", "Không tìm thấy loại nhập kho.");

        if (patch.InvInTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.InvInTypeName))
                return BizResult<MstInvInType>.Bad("Mst_InvInType_Update_InvalidInvInTypeName", "Tên loại nhập kho không được để trống.");
            item.InvInTypeName = patch.InvInTypeName.Trim();
        }
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive == "1" ? "1" : "0";
        if (patch.FlagStatistic != null) item.FlagStatistic = patch.FlagStatistic == "1" ? "1" : "0";
        if (patch.OrgID != null) item.OrgID = patch.OrgID;
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID;

        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstInvInType>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInvInTypeAsync(int id)
    {
        var item = await db.MstInvInTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Mst_InvInType_CheckDB_InvInTypeNotFound", "Không tìm thấy loại nhập kho.");
        if (await db.InventoryIns.AnyAsync(x => x.InvInType == item.InvInType))
            return BizResult<bool>.Bad("Mst_InvInType_Delete_InvInTypeNotAllowDelete", $"Loại nhập kho '{item.InvInType}' đang được dùng trong phiếu nhập kho, không thể xóa.");
        db.MstInvInTypes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 6. Mst_InvOutType ────────────────────────────────────────────────────
    public async Task<BizResult<MstInvOutType>> CreateInvOutTypeAsync(MstInvOutType input, string actor = "api")
    {
        var code = input.InvOutType?.Trim() ?? "";
        var name = input.InvOutTypeName?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstInvOutType>.Bad("Mst_InvOutType_Create_InvalidInvOutType", "Mã loại xuất kho không được để trống.");
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstInvOutType>.Bad("Mst_InvOutType_Create_InvalidInvOutTypeName", "Tên loại xuất kho không được để trống.");
        if (await db.MstInvOutTypes.AnyAsync(x => x.InvOutType == code))
            return BizResult<MstInvOutType>.Bad("Mst_InvOutType_CheckDB_InvOutTypeExist", $"Mã loại xuất kho '{code}' đã tồn tại.");

        input.InvOutType = code;
        input.InvOutTypeName = name;
        input.OrgID ??= "ORG001";
        input.NetworkID ??= "NET001";
        input.FlagActive = input.FlagActive == "0" ? "0" : "1";
        input.FlagStatistic = input.FlagStatistic == "0" ? "0" : "1";
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = NowUtc();
        db.MstInvOutTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstInvOutType>.Success(input);
    }

    public async Task<BizResult<MstInvOutType>> UpdateInvOutTypeAsync(int id, InvOutTypePatch patch, string actor = "api")
    {
        var item = await db.MstInvOutTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstInvOutType>.Missing("Mst_InvOutType_CheckDB_InvOutTypeNotFound", "Không tìm thấy loại xuất kho.");

        if (patch.InvOutTypeName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.InvOutTypeName))
                return BizResult<MstInvOutType>.Bad("Mst_InvOutType_Update_InvalidInvOutTypeName", "Tên loại xuất kho không được để trống.");
            item.InvOutTypeName = patch.InvOutTypeName.Trim();
        }
        if (patch.FlagActive != null) item.FlagActive = patch.FlagActive == "1" ? "1" : "0";
        if (patch.FlagStatistic != null) item.FlagStatistic = patch.FlagStatistic == "1" ? "1" : "0";
        if (patch.OrgID != null) item.OrgID = patch.OrgID;
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID;

        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstInvOutType>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInvOutTypeAsync(int id)
    {
        var item = await db.MstInvOutTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Mst_InvOutType_CheckDB_InvOutTypeNotFound", "Không tìm thấy loại xuất kho.");
        if (await db.InventoryOuts.AnyAsync(x => x.InvOutType == item.InvOutType))
            return BizResult<bool>.Bad("Mst_InvOutType_Delete_InvOutTypeNotAllowDelete", $"Loại xuất kho '{item.InvOutType}' đang được dùng trong phiếu xuất kho, không thể xóa.");
        db.MstInvOutTypes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 7. Mst_TemplateNWType ────────────────────────────────────────────────
    private static bool ValidNWTypeStatus(string? s) => s is "PENDING" or "APPROVE" or "CANCEL";

    public async Task<BizResult<MstTemplateNWType>> CreateTemplateNWTypeAsync(MstTemplateNWType input, string actor = "api")
    {
        var code = input.TplNWType?.Trim() ?? "";
        var desc = input.TplNWTDesc?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstTemplateNWType>.Bad("Mst_TemplateNWType_SaveX_InvalidTplNWType", "Mã loại tổ chức mẫu (TplNWType) không được để trống.");

        var status = string.IsNullOrWhiteSpace(input.TplNWTStatus) ? "PENDING" : input.TplNWTStatus.Trim().ToUpperInvariant();
        if (!ValidNWTypeStatus(status))
            return BizResult<MstTemplateNWType>.Bad("Mst_TemplateNWType_SaveX_InvalidStatus", "Trạng thái TplNWTStatus chỉ nhận PENDING / APPROVE / CANCEL.");

        if (await db.MstTemplateNWTypes.AnyAsync(x => x.TplNWType == code))
            return BizResult<MstTemplateNWType>.Bad("Mst_TemplateNWType_CheckDB_TemplateNWTypeExist", $"Loại tổ chức '{code}' đã tồn tại.");

        var now = NowUtc();
        input.TplNWType = code;
        input.TplNWTDesc = desc;
        input.TplNWTStatus = status;
        input.NetworkID ??= "NET001";
        input.CreateBy ??= actor;
        input.CreateDTimeUTC ??= now;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;
        db.MstTemplateNWTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstTemplateNWType>.Success(input);
    }

    public async Task<BizResult<MstTemplateNWType>> UpdateTemplateNWTypeAsync(int id, TemplateNWTypePatch patch, string actor = "api")
    {
        var item = await db.MstTemplateNWTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstTemplateNWType>.Missing("Mst_TemplateNWType_CheckDB_TemplateNWTypeNotFound", "Không tìm thấy loại tổ chức mẫu.");
        if (!string.Equals(item.TplNWTStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<MstTemplateNWType>.Bad("Mst_TemplateNWType_SaveX_InvalidStatus", $"Chỉ được sửa loại tổ chức ở trạng thái PENDING (hiện tại: {item.TplNWTStatus}).");

        if (patch.TplNWTDesc != null)
            item.TplNWTDesc = patch.TplNWTDesc.Trim();
        if (patch.TplNWTStatus != null)
        {
            var st = patch.TplNWTStatus.Trim().ToUpperInvariant();
            if (!ValidNWTypeStatus(st))
                return BizResult<MstTemplateNWType>.Bad("Mst_TemplateNWType_SaveX_InvalidStatus", "Trạng thái TplNWTStatus chỉ nhận PENDING / APPROVE / CANCEL.");
            item.TplNWTStatus = st;
        }
        if (patch.Remark != null) item.Remark = patch.Remark;
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();

        var now = NowUtc();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;
        await db.SaveChangesAsync();
        return BizResult<MstTemplateNWType>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteTemplateNWTypeAsync(int id)
    {
        var item = await db.MstTemplateNWTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Mst_TemplateNWType_CheckDB_TemplateNWTypeNotFound", "Không tìm thấy loại tổ chức mẫu.");
        if (!string.Equals(item.TplNWTStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("Mst_TemplateNWType_SaveX_InvalidStatus", $"Chỉ được xóa loại tổ chức ở trạng thái PENDING (hiện tại: {item.TplNWTStatus}).");
        db.MstTemplateNWTypes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ── 8. Reports/BindDataRpt_Inv_InventoryBalance ──────────────────────────
    public async Task<List<RptInvInventoryBalanceUI>> GetInventoryBalanceReportAsync(
        IEnumerable<string>? invCodes, string? productCode, string? reportDateUtc)
    {
        var q = db.RptInvInventoryBalances.AsQueryable();
        var invList = invCodes?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() ?? [];
        if (invList.Count > 0)
            q = q.Where(x => invList.Contains(x.InvCode));

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pCode = productCode.Trim();
            var pat = $"%{pCode}%";
            q = q.Where(x => x.ProductCode == pCode
                          || (x.mp_ProductCodeUser != null && x.mp_ProductCodeUser == pCode)
                          || (x.mp_ProductName != null && EF.Functions.Like(x.mp_ProductName, pat)));
        }

        if (!string.IsNullOrWhiteSpace(reportDateUtc))
        {
            var d = reportDateUtc.Trim();
            q = q.Where(x => x.ReportDateUTC == null || x.ReportDateUTC == d);
        }

        var rows = await q.OrderBy(x => x.ProductCode).ToListAsync();
        if (rows.Count == 0) return [];

        var allProducts = await db.Products.AsNoTracking().ToListAsync();
        var result = new List<RptInvInventoryBalanceUI>();

        foreach (var grp in rows.GroupBy(r => r.ProductCode))
        {
            var first = grp.First();
            var listInv = grp.Select(x => x.InvCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var totalOk = grp.Sum(x => x.QtyTotalOK);
            var availOk = grp.Sum(x => x.QtyAvailOK);
            var blockOk = grp.Sum(x => x.QtyBlockOK);

            var ui = new RptInvInventoryBalanceUI
            {
                OrgID = first.OrgID,
                ProductCode = first.ProductCode,
                mp_ProductCodeBase = first.mp_ProductCodeBase ?? first.ProductCode,
                mp_ProductCodeRoot = first.mp_ProductCodeRoot ?? first.ProductCode,
                mp_ProductCodeUser = first.mp_ProductCodeUser ?? first.ProductCode,
                mp_ProductName = first.mp_ProductName,
                mp_ProductNameEN = first.mp_ProductNameEN,
                mp_UnitCode = first.mp_UnitCode,
                mp_FlagLot = first.mp_FlagLot,
                mp_FlagSerial = first.mp_FlagSerial,
                mp_ValConvert = first.mp_ValConvert <= 0 ? 1 : first.mp_ValConvert,
                QtyTotalOK = totalOk,
                QtyAvailOK = availOk,
                QtyBlockOK = blockOk,
                ValMixBase = first.ValMixBase,
                ListInvCode = string.Join(",", listInv)
            };

            // Tính các đơn vị quy đổi cùng ProductCodeBase (port 1:1 ReportsController.cs:2025-2054)
            var baseCode = ui.mp_ProductCodeBase;
            var childProducts = allProducts
                .Where(p => p.ProductCodeBase == baseCode && p.ProductCode != ui.ProductCode && p.ValConvert > 0)
                .ToList();
            foreach (var child in childProducts)
            {
                var ratio = ui.mp_ValConvert / child.ValConvert;
                ui.ListChild.Add(new RptInvInventoryBalanceUI
                {
                    OrgID = first.OrgID,
                    ProductCode = child.ProductCode ?? child.Code,
                    mp_ProductCodeUser = child.ProductCodeUser ?? child.Code,
                    mp_ProductCodeRoot = child.ProductCodeRoot,
                    mp_ProductCodeBase = child.ProductCodeBase,
                    mp_ProductName = child.ProductName ?? child.Name,
                    mp_ProductNameEN = child.ProductNameEN,
                    mp_UnitCode = child.UnitCode,
                    mp_FlagLot = child.FlagLot,
                    mp_FlagSerial = child.FlagSerial,
                    mp_ValConvert = child.ValConvert,
                    QtyTotalOK = Math.Round(ui.QtyTotalOK * ratio, 4),
                    QtyAvailOK = Math.Round(ui.QtyAvailOK * ratio, 4),
                    QtyBlockOK = Math.Round(ui.QtyBlockOK * ratio, 4),
                    ListInvCode = ui.ListInvCode
                });
            }

            result.Add(ui);
        }
        return result;
    }

    public async Task<List<RptInvInventoryBalanceLot>> GetInventoryBalanceLotAsync(string productCode, IEnumerable<string>? invCodes)
    {
        var q = db.RptInvInventoryBalanceLots.AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pCode = productCode.Trim();
            q = q.Where(x => x.ProductCode == pCode || x.ProductCodeUser == pCode);
        }
        var invList = invCodes?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() ?? [];
        if (invList.Count > 0)
            q = q.Where(x => invList.Contains(x.InvCode));

        return await q.OrderBy(x => x.InvCode).ThenBy(x => x.ProductLotNo).ToListAsync();
    }

    public async Task<BizResult<RptInvInventoryBalance>> CreateInventoryBalanceAsync(RptInvInventoryBalance input)
    {
        if (string.IsNullOrWhiteSpace(input.InvCode))
            return BizResult<RptInvInventoryBalance>.Bad("Rpt_Inv_InventoryBalance", "Mã kho không được để trống.");
        if (string.IsNullOrWhiteSpace(input.ProductCode))
            return BizResult<RptInvInventoryBalance>.Bad("Rpt_Inv_InventoryBalance", "Mã hàng hóa không được để trống.");
        if (input.QtyTotalOK < 0)
            return BizResult<RptInvInventoryBalance>.Bad("Rpt_Inv_InventoryBalance", "Số lượng tồn không được âm.");

        input.InvCode = input.InvCode.Trim();
        input.ProductCode = input.ProductCode.Trim();
        input.OrgID ??= "ORG001";
        input.mp_ProductCodeBase ??= input.ProductCode;
        input.mp_ProductCodeRoot ??= input.ProductCode;
        input.mp_ValConvert = input.mp_ValConvert <= 0 ? 1 : input.mp_ValConvert;
        input.ReportDateUTC ??= DateTime.Today.ToString("yyyy-MM-dd");
        db.RptInvInventoryBalances.Add(input);
        await db.SaveChangesAsync();
        return BizResult<RptInvInventoryBalance>.Success(input);
    }

    // ── 9 & 10. Reports/BindDataRpt_ProductionAndBroken_DAY & MONTH ──────────
    public async Task<RptProductionAndBrokenUI> GetProductionAndBrokenDayAsync(string? fromDate, string? toDate, string? workShopCode)
    {
        var q = db.RptProductionAndBrokens.Where(x => x.RptType == "DAY");
        if (!string.IsNullOrWhiteSpace(workShopCode))
        {
            var ws = workShopCode.Trim();
            q = q.Where(x => x.WorkShopCode == ws);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var f = fromDate.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var t = toDate.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, t) <= 0);
        }

        var rows = await q.OrderBy(x => x.ReportDate).ToListAsync();
        var ui = new RptProductionAndBrokenUI();
        if (rows.Count == 0) return ui;

        // Port 1:1 ReportsController.cs:2983-3063: mỗi ngày luôn gồm 4 dòng theo thứ tự Shift3 -> Shift1 -> Shift2 -> ShiftAll
        var shiftOrder = new[] { "Shift3", "Shift1", "Shift2", "ShiftAll" };
        foreach (var dayGroup in rows.GroupBy(r => r.ReportDate).OrderBy(g => g.Key))
        {
            var dayUi = new RptProductionAndBrokenDayUI { ReportDate = dayGroup.Key };
            foreach (var sc in shiftOrder)
            {
                var scRows = dayGroup.Where(r => r.ShiftCode == sc).ToList();
                dayUi.Shifts.Add(new RptProductionAndBrokenByShiftUI
                {
                    ReportDate = dayGroup.Key,
                    ShiftCode = sc,
                    ToTalQtyProduction = scRows.Sum(r => r.ToTalQtyProduction),
                    ToTalQtyBrokenPrd = scRows.Sum(r => r.ToTalQtyBrokenPrd),
                    ToTalQtyBrokenNK = scRows.Sum(r => r.ToTalQtyBrokenNK),
                    ToTalQtyBrokenInv = sc == "ShiftAll" ? scRows.Sum(r => r.ToTalQtyBrokenInv).ToString() : ""
                });
            }
            ui.ListDay.Add(dayUi);
        }

        var allShiftRows = rows.Where(r => r.ShiftCode == "ShiftAll").ToList();
        ui.SumOfToTalQtyProduction = allShiftRows.Sum(r => r.ToTalQtyProduction);
        ui.SumOfToTalQtyBrokenPrd = allShiftRows.Sum(r => r.ToTalQtyBrokenPrd);
        ui.SumOfToTalQtyBrokenNK = allShiftRows.Sum(r => r.ToTalQtyBrokenNK);
        ui.SumOfToTalQtyBrokenInv = allShiftRows.Sum(r => r.ToTalQtyBrokenInv);
        return ui;
    }

    public async Task<RptProductionAndBrokenUI> GetProductionAndBrokenMonthAsync(string? fromDate, string? toDate, string? workShopCode)
    {
        var q = db.RptProductionAndBrokens.Where(x => x.RptType == "MONTH");
        if (!string.IsNullOrWhiteSpace(workShopCode))
        {
            var ws = workShopCode.Trim();
            q = q.Where(x => x.WorkShopCode == ws);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            var f = fromDate.Trim().Length >= 7 ? fromDate.Trim()[..7] : fromDate.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, f) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            var t = toDate.Trim().Length >= 7 ? toDate.Trim()[..7] : toDate.Trim();
            q = q.Where(x => string.Compare(x.ReportDate, t) <= 0);
        }

        var rows = await q.OrderBy(x => x.ReportDate).ToListAsync();
        var ui = new RptProductionAndBrokenUI();
        if (rows.Count == 0) return ui;

        foreach (var monthGroup in rows.GroupBy(r => r.ReportDate).OrderBy(g => g.Key))
        {
            ui.ListMonth.Add(new RptProductionAndBrokenMonthUI
            {
                ReportDate = monthGroup.Key,
                ToTalQtyProduction = monthGroup.Sum(r => r.ToTalQtyProduction),
                ToTalQtyBrokenPrd = monthGroup.Sum(r => r.ToTalQtyBrokenPrd),
                ToTalQtyBrokenNK = monthGroup.Sum(r => r.ToTalQtyBrokenNK),
                ToTalQtyBrokenInv = monthGroup.Sum(r => r.ToTalQtyBrokenInv)
            });
        }

        ui.SumOfToTalQtyProduction = rows.Sum(r => r.ToTalQtyProduction);
        ui.SumOfToTalQtyBrokenPrd = rows.Sum(r => r.ToTalQtyBrokenPrd);
        ui.SumOfToTalQtyBrokenNK = rows.Sum(r => r.ToTalQtyBrokenNK);
        ui.SumOfToTalQtyBrokenInv = rows.Sum(r => r.ToTalQtyBrokenInv);
        return ui;
    }

    public async Task<BizResult<RptProductionAndBroken>> CreateProductionAndBrokenAsync(RptProductionAndBroken input)
    {
        var reportDate = input.ReportDate?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(reportDate))
            return BizResult<RptProductionAndBroken>.Bad("Rpt_ProductionAndBroken", "Thời gian báo cáo không được để trống.");
        if (input.ToTalQtyProduction < 0 || input.ToTalQtyBrokenPrd < 0 || input.ToTalQtyBrokenNK < 0 || input.ToTalQtyBrokenInv < 0)
            return BizResult<RptProductionAndBroken>.Bad("Rpt_ProductionAndBroken", "Sản lượng không được âm.");

        var rptType = (input.RptType ?? "DAY").Trim().ToUpperInvariant();
        if (rptType != "DAY" && rptType != "MONTH" && rptType != "YEAR")
            return BizResult<RptProductionAndBroken>.Bad("Rpt_ProductionAndBroken", "Loại báo cáo chỉ nhận DAY / MONTH / YEAR.");

        var shift = string.IsNullOrWhiteSpace(input.ShiftCode) ? "ShiftAll" : input.ShiftCode.Trim();
        if (shift != "Shift1" && shift != "Shift2" && shift != "Shift3" && shift != "ShiftAll")
            return BizResult<RptProductionAndBroken>.Bad("Rpt_ProductionAndBroken", "Mã ca chỉ nhận Shift1 / Shift2 / Shift3 / ShiftAll.");

        input.ReportDate = reportDate;
        input.RptType = rptType;
        input.ShiftCode = shift;
        input.OrgID ??= "ORG001";
        db.RptProductionAndBrokens.Add(input);
        await db.SaveChangesAsync();
        return BizResult<RptProductionAndBroken>.Success(input);
    }
}
