using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;

namespace MiniStamp.Services;

public record BizResult<T>(bool Ok, int StatusCode, string? ErrorCode, string? Error, T? Data)
{
    public static BizResult<T> Success(T data) => new(true, 200, null, null, data);
    public static BizResult<T> Bad(string errorCode, string error) => new(false, 400, errorCode, error, default);
    public static BizResult<T> Missing(string errorCode, string error) => new(false, 404, errorCode, error, default);
    public static BizResult<T> Conflict(string errorCode, string error) => new(false, 409, errorCode, error, default);
}

/// <summary>
/// Tầng Biz LIVE 1:1 cho các nghiệp vụ InBrandCloud V21 trong MiniStamp (Wave 1 audit fix + Wave 2).
/// Toàn bộ guard, mã lỗi ErridInBrand, công thức tính toán và side-effect đều tập trung tại đây để MVC, API và Unit Tests dùng chung.
/// </summary>
public partial interface IInBrandBizService
{
    // ── Wave 1 (Audit Fix Queue) ──
    Task<BizResult<Product>> ValidateAndCreateProductAsync(Product input, string actor = "api");
    Task<BizResult<Product>> ValidateAndUpdateProductAsync(int id, ProductPatch patch, string actor = "api");
    Task<BizResult<MstCustomer>> ValidateAndCreateCustomerAsync(MstCustomer input, string actor = "api");
    Task<BizResult<MstCustomer>> ValidateAndUpdateCustomerAsync(int id, CustomerPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCustomerAsync(int id);
    Task<BizResult<InvFInventoryOutDtl>> ValidateAndCreateOutDtlAsync(InvFInventoryOutDtl input, string actor = "api");
    Task<BizResult<InvFInventoryOutDtl>> ValidateAndUpdateOutDtlAsync(int id, InvOutDtlPatch patch, string actor = "api");
    Task<BizResult<List<InvFInventoryOutDtl>>> ApproveVoucherOutAsync(string ifInvOutNo, string actor = "api");
    Task<BizResult<List<InvFInventoryOutDtl>>> CancelVoucherOutAsync(string ifInvOutNo, string actor = "api");
    Task<BizResult<bool>> DeleteOutDtlAsync(int id);

    // ── Wave 2 (1/4): Prm_Promotion_Product_PrdPrice ──
    Task<BizResult<PrmPromotionProductPrdPrice>> CreatePromotionProductAsync(PrmPromotionProductPrdPrice input);
    Task<BizResult<PrmPromotionProductPrdPrice>> UpdatePromotionProductAsync(int id, PromotionProductPatch patch);
    Task<BizResult<bool>> DeletePromotionProductAsync(int id);
    Task<BizResult<List<PrmPromotionProductPrdPrice>>> ExpandPromotionProductGroupAsync(string prmCodeSys, string productGrpCode);
    decimal CalcPromotionNetUnitPrice(PrmPromotionProductPrdPrice p);

    // ── Wave 2 (2/4): Temp_PrintTemp ──
    Task<BizResult<TempPrintTemp>> CreatePrintTempAsync(TempPrintTemp input, string actor = "api");
    Task<BizResult<TempPrintTemp>> UpdatePrintTempAsync(int id, PrintTempPatch patch, string actor = "api");
    Task<BizResult<TempPrintTemp>> ApprovePrintTempAsync(int id, string? remark, string actor = "api");
    Task<BizResult<TempPrintTemp>> CancelPrintTempAsync(int id, string? remark, string actor = "api");
    Task<BizResult<bool>> DeletePrintTempAsync(int id);

    // ── Wave 2 (3/4): InvF_InventoryOut (Master) ──
    Task<BizResult<InvFInventoryOut>> CreateInventoryOutAsync(InvFInventoryOut input, string actor = "api");
    Task<BizResult<InvFInventoryOut>> UpdateInventoryOutAsync(int id, InventoryOutPatch patch, string actor = "api");
    Task<BizResult<InvFInventoryOut>> ApproveInventoryOutAsync(int id, string? remark, string actor = "api");
    Task<BizResult<InvFInventoryOut>> CancelInventoryOutAsync(int id, string? remark, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryOutAsync(int id);

    // ── Wave 2 (4/4): InvF_InventoryIn (Master) ──
    Task<BizResult<InvFInventoryIn>> CreateInventoryInAsync(InvFInventoryIn input, string actor = "api");
    Task<BizResult<InvFInventoryIn>> UpdateInventoryInAsync(int id, InventoryInPatch patch, string actor = "api");
    Task<BizResult<InvFInventoryIn>> ApproveInventoryInAsync(int id, string? remark, string actor = "api");
    Task<BizResult<InvFInventoryIn>> CancelInventoryInAsync(int id, string? remark, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryInAsync(int id);

    // ── Wave 3 (1/6): TrademarkProtection (Inv_GenTimes) ──
    Task<TrademarkLicenseSummary> GetTrademarkLicenseSummaryAsync();
    Task<BizResult<InvGenTimes>> CreateGenTimesAsync(InvGenTimes input, string actor = "api");
    Task<BizResult<bool>> DeleteGenTimesAsync(int id);

    // ── Wave 3 (2/6): OS_PrdCenter_Mst_Spec (Mst_Spec) ──
    Task<BizResult<OSPrdCenterMstSpec>> CreateMstSpecAsync(OSPrdCenterMstSpec input, string actor = "api");
    Task<BizResult<OSPrdCenterMstSpec>> UpdateMstSpecAsync(int id, MstSpecPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteMstSpecAsync(int id);

    // ── Wave 3 (3/6 & 5/6): Mst_NNT (Update & Detail) ──
    Task<BizResult<MstNNT>> CreateMstNNTAsync(MstNNT input, string actor = "api");
    Task<BizResult<MstNNT>> UpdateMstNNTAsync(int id, MstNNTPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteMstNNTAsync(int id);

    // ── Wave 3 (4/6): Ord_OrderTemp/LoadPromotion (Prm_Promotion + Prm_Promotion_Product_PrdPrice) ──
    Task<BizResult<PrmPromotion>> CreatePromotionAsync(PrmPromotion input, string actor = "api");
    Task<BizResult<PrmPromotion>> UpdatePromotionAsync(int id, PromotionPatch patch, string actor = "api");
    Task<BizResult<bool>> DeletePromotionAsync(int id);
    Task<List<LoadedPromotionBundle>> LoadOrderPromotionsAsync(string? q, string? prmMainType, string? prmStatus, int orderQty = 1);

    // ── Wave 3 (6/6): Inv_InventoryVerifiedID ──
    Task<BizResult<InvInventoryVerifiedID>> CreateVerifiedIDAsync(InvInventoryVerifiedID input, string actor = "api");
    Task<BizResult<InvInventoryVerifiedID>> UpdateVerifiedIDAsync(int id, InventoryVerifiedIDPatch patch, string actor = "api");
    Task<BizResult<InvInventoryVerifiedID>> ActivateWarrantyVerifiedIDAsync(int id, string? phoneNoUser, string? dealerNameUser, string? areaName, string? ipAddress, string actor = "api");
    Task<List<VerifiedAreaCheckItem>> CheckAreaByVerifiedIDAsync(string? idNo, string? productCode);
    Task<BizResult<bool>> DeleteVerifiedIDAsync(int id);

    // ── Wave 4 (1/6): Mst_Product/Index batch actions ──
    Task<BizResult<int>> BatchSetProductActiveAsync(IEnumerable<int> ids, bool active, string actor = "api");
    Task<BizResult<int>> BatchDeleteProductsAsync(IEnumerable<int> ids);

    // ── Wave 4 (2/6): InvF_InventoryIn/Load_Table_InvF_InventoryInDtl ──
    Task<BizResult<InvFInventoryInDtl>> CreateInDtlAsync(InvFInventoryInDtl input, string actor = "api");
    Task<BizResult<InvFInventoryInDtl>> UpdateInDtlAsync(int id, InvInDtlPatch patch, string actor = "api");
    Task<BizResult<List<InvFInventoryInDtl>>> ApproveVoucherInAsync(string ifInvInNo, string actor = "api");
    Task<BizResult<List<InvFInventoryInDtl>>> CancelVoucherInAsync(string ifInvInNo, string actor = "api");
    Task<BizResult<bool>> DeleteInDtlAsync(int id);

    // ── Wave 4 (3/6): Inv_InventoryBox/Index ──
    Task<BizResult<List<InvInventoryBox>>> GenerateInventoryBoxesAsync(string? orgId, string? networkId, int qty, string? remark, string actor = "api");
    Task<BizResult<InvInventoryBox>> UpdateInventoryBoxAsync(int id, InventoryBoxPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryBoxAsync(int id);

    // ── Wave 4 (4/6, 5/6, 6/6): Register (Create, CreateNetwork, CreateNetworkNoCreateOrg) ──
    DiscountCheckResult EvaluateRegisterDiscount(string? discountCode, decimal totalAmount);
    Task<BizResult<RegisterResult>> RegisterCreateAsync(RegisterCreateRequest req, string actor = "web");
    Task<BizResult<RegisterResult>> RegisterCreateNetworkAsync(RegisterCreateNetworkRequest req, string actor = "web");
    Task<BizResult<RegisterResult>> RegisterCreateNetworkNoCreateOrgAsync(RegisterCreateNetworkNoOrgRequest req, string actor = "web");
    Task<BizResult<InosLicOrder>> PayRegisterOrderAsync(int orderId, string paymentMethod, string actor = "web");

    // ── Wave 5 (2/6..6/6): Mst_Inventory, Mst_KDE, Mst_CTE, Mst_CustomerType, InvF_InventoryOut (Full) ──
    Task<BizResult<MstInventory>> CreateInventoryAsync(MstInventory input, string actor = "api");
    Task<BizResult<MstInventory>> UpdateInventoryAsync(int id, MstInventoryPatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteInventoryAsync(int id);

    Task<BizResult<MstKde>> CreateKdeAsync(MstKde input, string actor = "api");
    Task<BizResult<MstKde>> UpdateKdeAsync(int id, MstKdePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteKdeAsync(int id);

    Task<BizResult<MstCte>> CreateCteAsync(MstCte input, string actor = "api");
    Task<BizResult<MstCte>> UpdateCteAsync(int id, MstCtePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCteAsync(int id);

    Task<BizResult<MstCustomerType>> CreateCustomerTypeAsync(MstCustomerType input, string actor = "api");
    Task<BizResult<MstCustomerType>> UpdateCustomerTypeAsync(int id, MstCustomerTypePatch patch, string actor = "api");
    Task<BizResult<bool>> DeleteCustomerTypeAsync(int id);

    Task<BizResult<InvOutFullResult>> CreateInventoryOutFullAsync(InvOutFullRequest req, string actor = "api");
    Task<BizResult<InvOutFullResult>> UpdateInventoryOutFullAsync(int id, InvOutFullRequest req, string actor = "api");
}

// ── Patch DTOs (mọi decimal/int là nullable để partial PUT không reset về 0) ──
public class ProductPatch
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? Manufacturer { get; set; }
    public string? Description { get; set; }
    public int? WarrantyMonths { get; set; }
    public string? OrgID { get; set; }
    public string? ProductCode { get; set; }
    public string? NetworkID { get; set; }
    public string? ProductLevelSys { get; set; }
    public string? ProductCodeUser { get; set; }
    public string? BrandCode { get; set; }
    public string? ProductType { get; set; }
    public string? ProductGrpCode { get; set; }
    public string? ProductName { get; set; }
    public string? ProductNameEN { get; set; }
    public string? ProductBarCode { get; set; }
    public string? ProductCodeNetwork { get; set; }
    public string? ProductCodeBase { get; set; }
    public string? ProductCodeRoot { get; set; }
    public string? ProductImagePathList { get; set; }
    public string? ProductFilePathList { get; set; }
    public string? FlagSerial { get; set; }
    public string? FlagLot { get; set; }
    public decimal? ValConvert { get; set; }
    public string? VATRateCode { get; set; }
    public string? UnitCode { get; set; }
    public string? FlagSell { get; set; }
    public string? FlagBuy { get; set; }
    public decimal? UPBuy { get; set; }
    public decimal? UPSell { get; set; }
    public decimal? QtyMaxSt { get; set; }
    public decimal? QtyMinSt { get; set; }
    public decimal? QtyEffSt { get; set; }
    public string? ListOfPrdDynamicFieldValue { get; set; }
    public string? ProductStd { get; set; }
    public string? ProductExpiry { get; set; }
    public string? ProductQuyCach { get; set; }
    public string? ProductMnfUrl { get; set; }
    public string? ProductIntro { get; set; }
    public string? ProductUserGuide { get; set; }
    public string? ProductDrawing { get; set; }
    public string? ProductOrigin { get; set; }
    public string? FlagFG { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public string? ListAttribute { get; set; }
    public string? ListBOM { get; set; }
    public string? ProductDelType { get; set; }
    public string? mb_BrandName { get; set; }
    public string? mpg_ProductGrpName { get; set; }
    public string? mpt_ProductType { get; set; }
    public string? mpt_ProductTypeName { get; set; }
    public decimal? mvat_VATRate { get; set; }
    public string? DTimeUsed { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
    public string? SolutionCode { get; set; }
    public string? CodeGuid { get; set; }
    public string? GTIN { get; set; }
    public string? SSCCType { get; set; }
    public string? FlagProduct { get; set; }
    public decimal? ppdtl_ValPrice { get; set; }
    public string? ELTSMSTId { get; set; }
    public string? FunctionActionType { get; set; }
    public string? LUBy { get; set; }
    public string? LogLUBy { get; set; }
}

public class CustomerPatch
{
    public string? OrgID { get; set; }
    public string? CustomerCodeSys { get; set; }
    public string? NetworkID { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerGrpCode { get; set; }
    public string? CustomerSourceCode { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerNameEN { get; set; }
    public string? CustomerGender { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerMobilePhone { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? WardCode { get; set; }
    public string? AreaCode { get; set; }
    public string? CustomerAvatarName { get; set; }
    public string? CustomerAvatarSpec { get; set; }
    public string? FlagCustomerAvatarPath { get; set; }
    public string? CustomerAvatarPath { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerDateOfBirth { get; set; }
    public string? GovIDType { get; set; }
    public string? GovIDCardNo { get; set; }
    public string? GovIDCardDate { get; set; }
    public string? GovIDCardPlace { get; set; }
    public string? TaxCode { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNo { get; set; }
    public string? RepresentName { get; set; }
    public string? RepresentPosition { get; set; }
    public string? UserCodeOwner { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Fax { get; set; }
    public string? Facebook { get; set; }
    public string? InvoiceCustomerName { get; set; }
    public string? InvoiceCustomerAddress { get; set; }
    public string? InvoiceOrgName { get; set; }
    public string? InvoiceEmailSend { get; set; }
    public string? MST { get; set; }
    public string? ListOfCustDynamicFieldValue { get; set; }
    public string? FlagDealer { get; set; }
    public string? FlagSupplier { get; set; }
    public string? FlagEndUser { get; set; }
    public string? FlagShipper { get; set; }
    public string? FlagBank { get; set; }
    public string? FlagInsurrance { get; set; }
    public string? DTimeUsed { get; set; }
    public string? FlagActive { get; set; }
    public string? GLN { get; set; }
    public string? Remark { get; set; }
    public string? Coordinates { get; set; }
    public string? Org_NNTFullName { get; set; }
    public string? Network_NNTFullName { get; set; }
    public string? mct_CustomerTypeName { get; set; }
    public string? mcg_CustomerGrpName { get; set; }
    public string? mcs_CustomerSourceName { get; set; }
    public string? mp_ProvinceName { get; set; }
    public string? md_DistrictName { get; set; }
    public string? mw_WardName { get; set; }
    public string? ma_AreaName { get; set; }
    public string? mg_GovIDTypeName { get; set; }
    public string? SolutionCode { get; set; }
    public string? FunctionActionType { get; set; }
    public string? OrgIDCTMInvoice { get; set; }
    public string? CTMCodeSysInvoice { get; set; }
    public string? LUBy { get; set; }
}

public class InvOutDtlPatch
{
    public string? IF_InvOutNo { get; set; }
    public string? InvCodeOutActual { get; set; }
    public string? ProductCodeRoot { get; set; }
    public string? ProductCode { get; set; }
    public string? NetworkID { get; set; }
    public decimal? Qty { get; set; }
    public decimal? UPOut { get; set; }
    public decimal? UPOutDesc { get; set; }
    public string? UnitCode { get; set; }
    public string? Remark { get; set; }
    public string? FlagLot { get; set; }
    public string? FlagSerial { get; set; }
    public string? ProductType { get; set; }
    public string? mp_ProductCodeUser { get; set; }
    public string? mp_ProductCodeBase { get; set; }
    public string? mp_ProductName { get; set; }
    public decimal? ValConvert { get; set; }
    public decimal? QtyInv { get; set; }
    public string? mii_InvCode { get; set; }
    public string? mii_InvName { get; set; }
    public string? OrgID { get; set; }
    public string? ListInvCodeOutActual { get; set; }
    public decimal? QtyTotalOK { get; set; }
    public string? ProductLotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? SerialNo { get; set; }
    public string? LogLUBy { get; set; }
}

public class PromotionProductPatch
{
    public string? OrgID { get; set; }
    public string? PRMCodeSys { get; set; }
    public string? PRMCode { get; set; }
    public string? PRMMainType { get; set; }
    public string? PRMPrdType { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductCodeUser { get; set; }
    public string? ProductName { get; set; }
    public string? UnitCode { get; set; }
    public string? VATRateCode { get; set; }
    public decimal? VATRate { get; set; }
    public int? Idx { get; set; }
    public int? MapIdx { get; set; }
    public string? RefCode { get; set; }
    public string? RefType { get; set; }
    public decimal? Qty { get; set; }
    public decimal? UPDc { get; set; }
    public decimal? UPRateDc { get; set; }
    public decimal? UPDcMax { get; set; }
    public decimal? ValOrdDc { get; set; }
    public decimal? ValOrdRateDc { get; set; }
    public decimal? ValOrdDcMax { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal? ExchangeRate { get; set; }
    public string? FlagOverwriteUPSell { get; set; }
    public string? FlagActive { get; set; }
    public decimal? ValPrice { get; set; }
    public decimal? CommissionRate { get; set; }
    public string? ProductImagePath { get; set; }
    public string? ProductImagePathList { get; set; }
    public string? PrdPriceCode { get; set; }
    public string? CmsPolicyCodeSys { get; set; }
}

public class PrintTempPatch
{
    public string? PrintTempCodeUser { get; set; }
    public string? PrintTempName { get; set; }
    public string? PrintTempDesc { get; set; }
    public string? PrintTempBody { get; set; }
    public string? LogoFilePath { get; set; }
    public string? LogoFilePathBase64 { get; set; }
    public string? LogoFilePathName { get; set; }
    public string? FlagUploadLogoFilePathBase64 { get; set; }
    public string? BackgroundFilePath { get; set; }
    public string? BackgroundFilePathBase64 { get; set; }
    public string? BackgroundFilePathName { get; set; }
    public string? FlagUploadBackgroundFilePathBase64 { get; set; }
    public string? PrintTempBUCode { get; set; }
    public string? PrintTempBUPattern { get; set; }
    public int? PrintTempLevel { get; set; }
    public string? NNTName { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? FlagPIN { get; set; }
    public string? PrintTempType { get; set; }
    public string? mptt_PrintTempTypeName { get; set; }
    public string? BusinessType { get; set; }
    public string? mbt_BusinessTypeName { get; set; }
    public string? TempType { get; set; }
    public string? mttp_TempTypeName { get; set; }
    public string? StampMaterial { get; set; }
    public string? GlueType { get; set; }
    public string? ManufactureType { get; set; }
    public string? StampType { get; set; }
    public string? PrintInkType { get; set; }
    public string? ImageUrl { get; set; }
    public string? ImageUrlName { get; set; }
    public string? FlagUploadImageUrlBase64 { get; set; }
    public string? TempFilePath { get; set; }
    public string? TempFileName { get; set; }
    public string? FlagUploadTempFilePathBase64 { get; set; }
    public string? LQRefNo { get; set; }
    public string? LQRefNoSys { get; set; }
    public string? LQOrgID { get; set; }
    public string? PrintTempParent { get; set; }
    public decimal? t_mpf_UPSell { get; set; }
    public string? FlagUsed { get; set; }
    public string? DVSDNNTName { get; set; }
    public string? LastUsedDTimeUTC { get; set; }
    public string? TemBody { get; set; }
    public string? FilePathLocal { get; set; }
}

public class InventoryOutPatch
{
    public string? InvOutType { get; set; }
    public string? miot_InvOutTypeName { get; set; }
    public string? InvCodeOut { get; set; }
    public string? mii_InvName { get; set; }
    public string? IF_InvAudNo { get; set; }
    public string? CustomerCode { get; set; }
    public string? mct_CustomerName { get; set; }
    public string? OrderNoSys { get; set; }
    public string? OrderNo { get; set; }
    public string? OrderType { get; set; }
    public string? RefNoSys { get; set; }
    public string? RefNo { get; set; }
    public string? RefType { get; set; }
    public string? UseReceive { get; set; }
    public decimal? TotalValOut { get; set; }
    public decimal? TotalValOutDesc { get; set; }
    public string? ProfileStatus { get; set; }
    public string? Remark { get; set; }
    public string? InvFCFOutCode01 { get; set; }
    public string? InvFCFOutCode02 { get; set; }
    public string? InvFCFOutCode03 { get; set; }
    public string? InvFCFOutCode04 { get; set; }
    public string? InvFCFOutCode05 { get; set; }
    public string? InvFCFOutCode06 { get; set; }
    public string? InvFCFOutCode07 { get; set; }
    public string? InvFCFOutCode08 { get; set; }
    public string? InvFCFOutCode09 { get; set; }
    public string? InvFCFOutCode10 { get; set; }
    public string? IF_InvOutNo_Root { get; set; }
    public string? FlagCallInBrand { get; set; }
    public string? FlagNotify { get; set; }
    public string? ShippingCustomerCode { get; set; }
    public string? ShippingAreaCode { get; set; }
    public string? AreaCode { get; set; }
}

public class InventoryInPatch
{
    public string? IF_InvInNo_User { get; set; }
    public string? InvInType { get; set; }
    public string? miit_InvInTypeName { get; set; }
    public string? InvCodeIn { get; set; }
    public string? mii_InvName { get; set; }
    public string? InvInDTime { get; set; }
    public string? IF_InvAudNo { get; set; }
    public string? CustomerCode { get; set; }
    public string? mct_CustomerName { get; set; }
    public string? AreaCode { get; set; }
    public string? InvoiceNo { get; set; }
    public string? OrderNoSys { get; set; }
    public string? OrderNo { get; set; }
    public string? OrderType { get; set; }
    public string? RefNoSys { get; set; }
    public string? RefNo { get; set; }
    public string? RefType { get; set; }
    public string? UserDeliver { get; set; }
    public decimal? TotalValIn { get; set; }
    public decimal? TotalValInDesc { get; set; }
    public string? FlagQR { get; set; }
    public string? Remark { get; set; }
    public string? InfoJson { get; set; }
    public string? InvFCFInCode01 { get; set; }
    public string? InvFCFInCode02 { get; set; }
    public string? InvFCFInCode03 { get; set; }
    public string? InvFCFInCode04 { get; set; }
    public string? InvFCFInCode05 { get; set; }
    public string? InvFCFInCode06 { get; set; }
    public string? InvFCFInCode07 { get; set; }
    public string? InvFCFInCode08 { get; set; }
    public string? InvFCFInCode09 { get; set; }
    public string? InvFCFInCode10 { get; set; }
}

// ── Wave 3 DTOs & Patch DTOs ──
public record TrademarkLicenseSummary(int TotalQty, int TotalQtyIssued, int TotalQtyUsed, int RemainingQty);

public record LoadedPromotionLine(PrmPromotionProductPrdPrice Line, decimal NetUnitPrice, decimal DiscountPerUnit, decimal TotalDiscount);

public record LoadedPromotionBundle(PrmPromotion Promotion, List<LoadedPromotionLine> Lines, string SummaryLabel);

public record VerifiedAreaCheckItem(
    int Id, string IDNo, string? ProductCode, string? ProductName,
    string? CustomerCode, string? CustomerName,
    string? AllocatedAreaCode, string? AllocatedAreaName,
    string? ActualAreaName, bool IsOutOfArea,
    string? WarrantyDateStart, string? IPAddress);

public class MstSpecPatch
{
    public string? OrgID { get; set; }
    public string? NetworkID { get; set; }
    public string? SpecName { get; set; }
    public string? SpecDesc { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecType1 { get; set; }
    public string? SpecType2 { get; set; }
    public string? Color { get; set; }
    public string? FlagHasSerial { get; set; }
    public string? FlagHasLOT { get; set; }
    public string? DefaultUnitCode { get; set; }
    public string? StandardUnitCode { get; set; }
    public string? NetworkSpecCode { get; set; }
    public string? Remark { get; set; }
    public string? FlagActive { get; set; }
    public string? CustomField1 { get; set; }
    public string? CustomField2 { get; set; }
    public string? CustomField3 { get; set; }
    public string? CustomField4 { get; set; }
    public string? CustomField5 { get; set; }
    public string? CustomField6 { get; set; }
    public string? CustomField7 { get; set; }
    public string? CustomField8 { get; set; }
    public string? CustomField9 { get; set; }
    public string? CustomField10 { get; set; }
    public string? mst1_SpecType1Name { get; set; }
    public string? mst2_SpecType2Name { get; set; }
    public string? mb_BrandCode { get; set; }
    public string? mb_BrandName { get; set; }
    public string? msp_UnitCode { get; set; }
    public decimal? msp_BuyPrice { get; set; }
    public decimal? msp_SellPrice { get; set; }
    public string? msp_UnitName { get; set; }
}

public class MstNNTPatch
{
    public string? OrgID { get; set; }
    public string? NNTFullName { get; set; }
    public string? MSTParent { get; set; }
    public string? ProvinceCode { get; set; }
    public string? mp_ProvinceName { get; set; }
    public string? DistrictCode { get; set; }
    public string? md_DistrictName { get; set; }
    public string? DLCode { get; set; }
    public string? NNTAddress { get; set; }
    public string? NNTMobile { get; set; }
    public string? NNTPhone { get; set; }
    public string? NNTFax { get; set; }
    public string? PresentBy { get; set; }
    public string? BusinessRegNo { get; set; }
    public string? NNTPosition { get; set; }
    public string? PresentIDNo { get; set; }
    public string? PresentIDType { get; set; }
    public string? GovTaxID { get; set; }
    public string? mgt_GovTaxName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Website { get; set; }
    public string? CANumber { get; set; }
    public string? CAOrg { get; set; }
    public string? CAEffDTimeUTCStart { get; set; }
    public string? CAEffDTimeUTCEnd { get; set; }
    public string? PackageCode { get; set; }
    public string? AccNo { get; set; }
    public string? AccHolder { get; set; }
    public string? BankName { get; set; }
    public string? BizType { get; set; }
    public string? BizFieldCode { get; set; }
    public string? BizSizeCode { get; set; }
    public string? DealerType { get; set; }
    public string? RegisterStatus { get; set; }
    public string? TCTStatus { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public int? QtyLicense { get; set; }
    public string? LogoFilePath { get; set; }
    public string? LogoFilePathName { get; set; }
    public string? GLN { get; set; }
    public string? ma_AreaName { get; set; }
    public string? UserName { get; set; }
    public string? UserPassword { get; set; }
    public string? UserPasswordRepeat { get; set; }
    public string? CTSPath { get; set; }
    public string? CTSPwd { get; set; }
    public string? msio_OrderId { get; set; }
    public string? ipmio_Status { get; set; }
    public string? FunctionActionType { get; set; }
}

public class PromotionPatch
{
    public string? PRMCode { get; set; }
    public string? PRMMainType { get; set; }
    public string? PRMPrdType { get; set; }
    public string? PRMName { get; set; }
    public decimal? BudgetVal { get; set; }
    public string? EffDTimeStart { get; set; }
    public string? EffDTimeEnd { get; set; }
    public string? FlagParallel { get; set; }
    public string? FlagMulti { get; set; }
    public string? FlagAllOrg { get; set; }
    public string? PRMStatus { get; set; }
    public string? FlagShow { get; set; }
    public string? Remark { get; set; }
    public string? mprmmt_PRMMainTypeName { get; set; }
    public string? mprmpt_PRMPrmTypeName { get; set; }
}

public class InventoryVerifiedIDPatch
{
    public string? PIN { get; set; }
    public string? ProductCode { get; set; }
    public string? ProductionLotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ShiftInCode { get; set; }
    public string? UserKCS { get; set; }
    public string? BoxNo { get; set; }
    public string? CanNo { get; set; }
    public string? IF_InvInNo { get; set; }
    public string? IF_InvOutNo { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? InvCode { get; set; }
    public string? InvName { get; set; }
    public string? FlagNG { get; set; }
    public string? FlagMap { get; set; }
    public string? FlagBox { get; set; }
    public string? FlagCan { get; set; }
    public string? FlagSales { get; set; }
    public string? mma_AreaCode { get; set; }
    public string? mma_AreaName { get; set; }
    public string? AreaName { get; set; }
    public string? DealerNameUser { get; set; }
    public string? PhoneNoUser { get; set; }
    public string? PlateNo { get; set; }
    public string? MoocNo { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhoneNo { get; set; }
    public string? QR_PIN { get; set; }
}

// ── Wave 4 DTOs & Patch DTOs ──
public class InvInDtlPatch
{
    public string? IF_InvInNo { get; set; }
    public string? InvCodeIn { get; set; }
    public string? InvCodeInActual { get; set; }
    public string? ProductCode { get; set; }
    public string? UnitCode { get; set; }
    public string? UserUnitCode { get; set; }
    public decimal? Qty { get; set; }
    public decimal? UserQty { get; set; }
    public decimal? QtyReturn { get; set; }
    public decimal? UPIn { get; set; }
    public decimal? UPInDesc { get; set; }
    public decimal? Price { get; set; }
    public decimal? UserPrice { get; set; }
    public decimal? mp_ValConvert { get; set; }
    public string? LotNo { get; set; }
    public string? ProductionDate { get; set; }
    public string? ExpiredDate { get; set; }
    public string? SerialNo { get; set; }
    public string? Remark { get; set; }
    public string? mii_InvCode { get; set; }
    public string? mii_InvName { get; set; }
}

public class InventoryBoxPatch
{
    public string? FlagMap { get; set; }
    public string? FlagUsed { get; set; }
    public string? Remark { get; set; }
}

public record DiscountCheckResult(bool Valid, string? DiscountCode, decimal DiscountPercent, decimal DiscountAmount, decimal TotalAmountActual, string Message);

public record RegisterResult(MstNNT Nnt, MstNetwork? Network, SysUser? User, InosLicOrder Order);

public class RegisterCreateRequest
{
    public string? PackageId { get; set; } = "PKG-PRO";
    public string? PackageName { get; set; } = "Gói Chuyên nghiệp InBrand Pro";
    public decimal PackagePrice { get; set; } = 6000000;
    public int Qty { get; set; } = 1;
    public string? DLCode { get; set; } = "DL-VN-01";
    public string? DiscountCode { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public string? NNTMobile { get; set; }
    public string? BizFieldCode { get; set; }
    public string? BizSizeCode { get; set; }
    public string? BizType { get; set; }
    public string? ProvinceCode { get; set; }
    public string? DistrictCode { get; set; }
    public string? NNTAddress { get; set; }
    public string? UserCode { get; set; }
    public string? Password { get; set; }
    public string? Repassword { get; set; }
    public string? VerificationCode { get; set; }
    public string? PaymentMethod { get; set; } = "VNPAY";
    public bool AgreeTerms { get; set; }
}

public class RegisterCreateNetworkRequest
{
    public string? UserCodeLogin { get; set; }
    public string? NetworkID { get; set; }
    public string? NetworkName { get; set; }
    public string? GroupNetworkID { get; set; }
    public string? SolutionCode { get; set; } = "INBRAND";
    public string? PackageId { get; set; } = "PKG-PRO";
    public string? PackageName { get; set; } = "Gói Chuyên nghiệp InBrand Pro";
    public decimal PackagePrice { get; set; } = 6000000;
    public int Qty { get; set; } = 1;
    public string? DLCode { get; set; } = "DL-VN-01";
    public string? DiscountCode { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public string? NNTMobile { get; set; }
    public string? BizFieldCode { get; set; }
    public string? BizSizeCode { get; set; }
    public string? BizType { get; set; }
    public string? PaymentMethod { get; set; } = "VNPAY";
    public bool AgreeTerms { get; set; }
}

public class RegisterCreateNetworkNoOrgRequest
{
    public string? UserCodeLogin { get; set; }
    public string? InosNetwork { get; set; }
    public string? PackageId { get; set; } = "PKG-PRO";
    public string? PackageName { get; set; } = "Gói Chuyên nghiệp InBrand Pro";
    public decimal PackagePrice { get; set; } = 6000000;
    public int Qty { get; set; } = 1;
    public string? DLCode { get; set; } = "DL-VN-01";
    public string? DiscountCode { get; set; }
    public string? MST { get; set; }
    public string? NNTFullName { get; set; }
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public string? NNTMobile { get; set; }
    public string? BizFieldCode { get; set; }
    public string? BizSizeCode { get; set; }
    public string? PaymentMethod { get; set; } = "VNPAY";
    public bool AgreeTerms { get; set; }
}

// ── Wave 5 Patch / Request DTOs ──
public class MstInventoryPatch
{
    public string? OrgID { get; set; }
    public string? InvCode { get; set; }
    public string? NetworkID { get; set; }
    public string? InvCodeParent { get; set; }
    public string? InvBUCode { get; set; }
    public string? InvBUPattern { get; set; }
    public int? InvLevel { get; set; }
    public string? InvLevelType { get; set; }
    public string? InvType { get; set; }
    public string? InvName { get; set; }
    public string? InvAddress { get; set; }
    public string? InvContactName { get; set; }
    public string? InvContactPhone { get; set; }
    public string? InvContactEmail { get; set; }
    public string? FlagIn_Out { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
    public string? GLNCode { get; set; }
    public string? mgln_GLNName { get; set; }
    public string? mgln_GPSLat { get; set; }
    public string? mgln_GPSLong { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstKdePatch
{
    public string? NetworkID { get; set; }
    public string? KDEDesc { get; set; }
    public string? DataType { get; set; }
    public string? RefNoList { get; set; }
    public string? TplNWType { get; set; }
    public string? FlagList { get; set; }
    public string? FlagQuery { get; set; }
    public string? FlagActive { get; set; }
    public string? ELTSKDEId { get; set; }
    public string? FunctionActionType { get; set; }
    public string? APIsLink { get; set; }
    public string? FlagOSOrgView { get; set; }
    public string? FlagKey { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstCtePatch
{
    public string? NetworkID { get; set; }
    public string? CTEDesc { get; set; }
    public string? TplNWType { get; set; }
    public string? TplVECode { get; set; }
    public string? APIsLink { get; set; }
    public string? FlagActive { get; set; }
    public string? ELTSCTEId { get; set; }
    public string? FunctionActionType { get; set; }
    public string? mtve_TplVEDetail { get; set; }
    public string? LogLUBy { get; set; }
}

public class MstCustomerTypePatch
{
    public string? NetworkID { get; set; }
    public string? CustomerTypeName { get; set; }
    public string? CustomerTypeDesc { get; set; }
    public string? FlagActive { get; set; }
    public string? LogLUBy { get; set; }
}

public class InvOutFullRequest
{
    public InvFInventoryOut Master { get; set; } = new();
    public List<InvFInventoryOutDtl> Details { get; set; } = new();
    public bool ApproveNow { get; set; }
}

public record InvOutFullResult(InvFInventoryOut Master, List<InvFInventoryOutDtl> Details);

public partial class InBrandBizService(AppDbContext db, IAuditTrailService? audit = null) : IInBrandBizService
{
    private readonly IAuditTrailService _audit = audit ?? new AuditTrailService(db);

    private static object SnapshotInvOut(InvFInventoryOut o) => new
    {
        iF_InvOutNo = o.IF_InvOutNo,
        invCodeOut = o.InvCodeOut,
        customerCode = o.CustomerCode,
        mct_CustomerName = o.mct_CustomerName,
        iF_InvOutStatus = o.IF_InvOutStatus,
        totalValOut = o.TotalValOut,
        totalValOutDesc = o.TotalValOutDesc,
        totalValOutAfterDesc = o.TotalValOutAfterDesc,
        areaCode = o.AreaCode,
        shippingAreaCode = o.ShippingAreaCode,
        apprBy = o.ApprBy,
        remark = o.Remark
    };

    private static object SnapshotInvIn(InvFInventoryIn i) => new
    {
        iF_InvInNo = i.IF_InvInNo,
        invCodeIn = i.InvCodeIn,
        iF_InvInStatus = i.IF_InvInStatus,
        flagQR = i.FlagQR,
        totalValIn = i.TotalValIn,
        totalValInDesc = i.TotalValInDesc,
        totalValInAfterDesc = i.TotalValInAfterDesc,
        userDeliver = i.UserDeliver,
        areaCode = i.AreaCode,
        apprBy = i.ApprBy,
        cancelBy = i.CancelBy,
        remark = i.Remark
    };
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    private static readonly Regex PhoneRx = new(@"^[0-9+\-\s().]{7,18}$", RegexOptions.Compiled);
    private static readonly Regex NumericOnlyRx = new(@"^\d+$", RegexOptions.Compiled);
    private static readonly HashSet<string> ValidPromotionRefTypes = new(StringComparer.OrdinalIgnoreCase)
        { "PRODUCT", "PRODUCTGROUP", "VOUCHERISSUE" };
    private static readonly HashSet<string> ValidProductTypes = new(StringComparer.OrdinalIgnoreCase)
        { "PRODUCT", "COMBO", "SERVICE" };

    private static string NowUtc() => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    private static string NormFlag(string? v, string def = "0") => v?.Trim().ToLowerInvariant() switch
    {
        "1" or "on" or "true" => "1",
        "0" or "false" or "off" => "0",
        _ => def
    };

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 1 AUDIT FIXES — Mst_Product, Mst_Customer, InvF_InventoryOutDtl
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<Product>> ValidateAndCreateProductAsync(Product input, string actor = "api")
    {
        var prodType = (input.ProductType ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(prodType) || !ValidProductTypes.Contains(prodType))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductTypeRequired", "Loại hàng hóa (ProductType) phải là PRODUCT, COMBO hoặc SERVICE!");

        var prodCodeUser = (input.ProductCodeUser ?? input.Code ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prodCodeUser))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductCodeUserRequired", "Mã hàng hóa (ProductCodeUser) không được trống!");

        var prodName = (input.ProductName ?? input.Name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prodName))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductNameRequired", "Tên hàng hóa (ProductName) không được trống!");

        var prodGrp = (input.ProductGrpCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prodGrp))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductGrpCodeRequired", "Chưa chọn nhóm hàng hóa (ProductGrpCode)!");

        var flagSerial = NormFlag(input.FlagSerial, "0");
        var flagLot = NormFlag(input.FlagLot, "0");
        var valConvert = input.ValConvert == 0 ? 1 : input.ValConvert;
        if (flagSerial == "1" && valConvert != 1)
            return BizResult<Product>.Bad("Mst_Product_InvalidSerialUnitConvert", "Cờ quản lý Serial không có đơn vị quy đổi (ValConvert phải = 1)!");

        if (input.UPBuy < 0 || input.UPSell < 0 || input.QtyMinSt < 0 || input.QtyEffSt < 0 || input.QtyMaxSt < 0)
            return BizResult<Product>.Bad("Mst_Product_InvalidNumericRange", "Giá mua/bán và định mức tồn kho không được âm!");

        // Guard GTIN (Biz/Product/Product.cs): phải là chữ số + không trùng
        var gtin = input.GTIN?.Trim();
        if (!string.IsNullOrEmpty(gtin))
        {
            if (!NumericOnlyRx.IsMatch(gtin))
                return BizResult<Product>.Bad("Mst_Product_Create_IsNotNumberGTIN", $"Mã GTIN '{gtin}' phải là chuỗi số!");
            if (await db.Products.AnyAsync(p => p.GTIN != null && EF.Functions.Like(p.GTIN, gtin)))
                return BizResult<Product>.Bad("Mst_Product_Create_InvalidGTIN", $"Mã GTIN '{gtin}' đã tồn tại trên hệ thống!");
        }

        // Guard COMBO bắt buộc BOM (Biz/Product/Product.cs)
        if (prodType == "COMBO" && string.IsNullOrWhiteSpace(input.ListBOM))
            return BizResult<Product>.Bad("Mst_Product_Create_InvalidCOMBO", "Hàng hóa loại COMBO bắt buộc phải khai báo thành phần BOM (ListBOM)!");

        var sysCode = string.IsNullOrWhiteSpace(input.ProductCode) ? "PRD." + prodCodeUser : input.ProductCode.Trim();
        if (await db.Products.AnyAsync(p => EF.Functions.Like(p.Code, prodCodeUser)
            || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, prodCodeUser))))
            return BizResult<Product>.Bad("Mst_Product_CheckDB_ProductCodeUserExist", $"Mã hàng hóa '{prodCodeUser}' đã tồn tại!");

        if (await db.Products.AnyAsync(p => p.ProductCode != null && EF.Functions.Like(p.ProductCode, sysCode)))
            return BizResult<Product>.Bad("Mst_Product_CheckDB_ProductCodeExist", $"Mã hệ thống '{sysCode}' đã tồn tại!");

        var now = NowUtc();
        input.Code = prodCodeUser;
        input.Name = prodName;
        input.ProductCodeUser = prodCodeUser;
        input.ProductName = prodName;
        input.ProductCode = sysCode;
        input.ProductCodeBase = string.IsNullOrWhiteSpace(input.ProductCodeBase) ? sysCode : input.ProductCodeBase.Trim();
        input.ProductCodeRoot = string.IsNullOrWhiteSpace(input.ProductCodeRoot) ? sysCode : input.ProductCodeRoot.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.ProductLevelSys = string.IsNullOrWhiteSpace(input.ProductLevelSys) ? "ROOTPRD" : input.ProductLevelSys.Trim().ToUpperInvariant();
        input.ProductType = prodType;
        input.mpt_ProductType = string.IsNullOrWhiteSpace(input.mpt_ProductType) ? prodType : input.mpt_ProductType.Trim();
        input.ProductGrpCode = prodGrp;
        input.GTIN = string.IsNullOrEmpty(gtin) ? null : gtin;
        input.ValConvert = valConvert;
        input.FlagSerial = flagSerial;
        input.FlagLot = flagLot;
        input.FlagSell = NormFlag(input.FlagSell, "1");
        input.FlagBuy = NormFlag(input.FlagBuy, "1");
        input.FlagFG = NormFlag(input.FlagFG, "0");
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagProduct = NormFlag(input.FlagProduct, "1");
        input.Manufacturer = string.IsNullOrWhiteSpace(input.Manufacturer) ? input.mb_BrandName : input.Manufacturer.Trim();
        input.Description = string.IsNullOrWhiteSpace(input.Description) ? input.Remark : input.Description.Trim();
        input.WarrantyMonths = input.WarrantyMonths < 0 ? 0 : input.WarrantyMonths;
        input.CodeGuid = string.IsNullOrWhiteSpace(input.CodeGuid) ? Guid.NewGuid().ToString("N") : input.CodeGuid;
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? now : input.CreateDTimeUTC;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;
        input.FunctionActionType = string.IsNullOrWhiteSpace(input.FunctionActionType) ? "CREATE" : input.FunctionActionType;

        db.Products.Add(input);
        await db.SaveChangesAsync();
        return BizResult<Product>.Success(input);
    }

    public async Task<BizResult<Product>> ValidateAndUpdateProductAsync(int id, ProductPatch r, string actor = "api")
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p == null)
            return BizResult<Product>.Missing("Mst_Product_CheckDB_ProductCodeNotFound", "Không tìm thấy sản phẩm.");

        var isL2 = string.Equals(p.ProductLevelSys, "L2PRD", StringComparison.OrdinalIgnoreCase);

        // Guard khóa L2PRD phía server (ProductInformation_Update.cshtml + Biz/Product/Product.cs)
        if (isL2)
        {
            if (r.ProductType != null && !string.Equals(r.ProductType.Trim(), p.ProductType ?? "", StringComparison.OrdinalIgnoreCase))
                return BizResult<Product>.Bad("Mst_Product_Update_L2PRDLockedField", "Hàng hóa cấp L2PRD không được thay đổi Loại sản phẩm (ProductType)!");
            if (r.ProductGrpCode != null && !string.Equals(r.ProductGrpCode.Trim(), p.ProductGrpCode ?? "", StringComparison.OrdinalIgnoreCase))
                return BizResult<Product>.Bad("Mst_Product_Update_L2PRDLockedField", "Hàng hóa cấp L2PRD không được thay đổi Nhóm hàng hóa (ProductGrpCode)!");
            if (r.UnitCode != null && !string.Equals(r.UnitCode.Trim(), p.UnitCode ?? "", StringComparison.OrdinalIgnoreCase))
                return BizResult<Product>.Bad("Mst_Product_Update_L2PRDLockedField", "Hàng hóa cấp L2PRD không được thay đổi Đơn vị tính (UnitCode)!");
        }

        // Guard khóa FlagSerial / FlagLot khi sản phẩm đã phát sinh sử dụng (DTimeUsed != null — Biz/Product/Product.cs:8562-8589)
        if (!string.IsNullOrWhiteSpace(p.DTimeUsed))
        {
            if (r.FlagSerial != null && !string.Equals(NormFlag(r.FlagSerial, p.FlagSerial ?? "0"), p.FlagSerial ?? "0", StringComparison.OrdinalIgnoreCase))
                return BizResult<Product>.Bad("Mst_Product_Update_FlagSerialLockedAfterUsed", "Sản phẩm đã phát sinh giao dịch (DTimeUsed != null), không được thay đổi cờ quản lý Serial!");
            if (r.FlagLot != null && !string.Equals(NormFlag(r.FlagLot, p.FlagLot ?? "0"), p.FlagLot ?? "0", StringComparison.OrdinalIgnoreCase))
                return BizResult<Product>.Bad("Mst_Product_Update_FlagLotLockedAfterUsed", "Sản phẩm đã phát sinh giao dịch (DTimeUsed != null), không được thay đổi cờ quản lý Lô!");
        }

        var nextName = (r.ProductName ?? r.Name ?? p.ProductName ?? p.Name ?? "").Trim();
        var nextCode = (r.ProductCodeUser ?? r.Code ?? p.ProductCodeUser ?? p.Code ?? "").Trim();
        var nextType = (r.ProductType ?? p.ProductType ?? "PRODUCT").Trim().ToUpperInvariant();
        var nextGrp = (r.ProductGrpCode ?? p.ProductGrpCode ?? "").Trim();
        var nextFlagSerial = r.FlagSerial != null ? NormFlag(r.FlagSerial, p.FlagSerial ?? "0") : (p.FlagSerial ?? "0");
        var nextValConvert = r.ValConvert ?? p.ValConvert;
        var nextBom = r.ListBOM ?? p.ListBOM;

        if (string.IsNullOrWhiteSpace(nextName))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductNameRequired", "Tên hàng không được trống!");
        if (string.IsNullOrWhiteSpace(nextCode))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductCodeUserRequired", "Mã hàng không được trống!");
        if (string.IsNullOrWhiteSpace(nextType) || !ValidProductTypes.Contains(nextType))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductTypeRequired", "Loại hàng hóa (ProductType) không hợp lệ!");
        if (string.IsNullOrWhiteSpace(nextGrp))
            return BizResult<Product>.Bad("Mst_Product_Input_ProductGrpCodeRequired", "Nhóm hàng hóa (ProductGrpCode) không được trống!");
        if (nextFlagSerial == "1" && nextValConvert != 0 && nextValConvert != 1)
            return BizResult<Product>.Bad("Mst_Product_InvalidSerialUnitConvert", "Cờ quản lý Serial không có đơn vị quy đổi!");
        if (nextType == "COMBO" && string.IsNullOrWhiteSpace(nextBom))
            return BizResult<Product>.Bad("Mst_Product_Create_InvalidCOMBO", "Hàng hóa loại COMBO bắt buộc phải khai báo thành phần BOM (ListBOM)!");

        var nextUpBuy = r.UPBuy ?? p.UPBuy;
        var nextUpSell = r.UPSell ?? p.UPSell;
        var nextMin = r.QtyMinSt ?? p.QtyMinSt;
        var nextEff = r.QtyEffSt ?? p.QtyEffSt;
        var nextMax = r.QtyMaxSt ?? p.QtyMaxSt;
        if (nextUpBuy < 0 || nextUpSell < 0 || nextMin < 0 || nextEff < 0 || nextMax < 0)
            return BizResult<Product>.Bad("Mst_Product_InvalidNumericRange", "Giá mua/bán và định mức tồn kho không được âm!");

        // Trùng mã hàng hóa (400 thay vì crash unique index 500)
        if (!string.Equals(nextCode, p.Code, StringComparison.OrdinalIgnoreCase) &&
            await db.Products.AnyAsync(x => x.Id != id && (EF.Functions.Like(x.Code, nextCode)
                || (x.ProductCodeUser != null && EF.Functions.Like(x.ProductCodeUser, nextCode)))))
            return BizResult<Product>.Bad("Mst_Product_CheckDB_ProductCodeUserExist", $"Mã hàng hóa '{nextCode}' đã tồn tại!");

        // Kiểm tra GTIN nếu có gửi lên và không rỗng
        if (r.GTIN != null)
        {
            var gtin = r.GTIN.Trim();
            if (!string.IsNullOrEmpty(gtin))
            {
                if (!NumericOnlyRx.IsMatch(gtin))
                    return BizResult<Product>.Bad("Mst_Product_Create_IsNotNumberGTIN", $"Mã GTIN '{gtin}' phải là chuỗi số!");
                if (await db.Products.AnyAsync(x => x.Id != id && x.GTIN != null && EF.Functions.Like(x.GTIN, gtin)))
                    return BizResult<Product>.Bad("Mst_Product_Create_InvalidGTIN", $"Mã GTIN '{gtin}' đã tồn tại trên hệ thống!");
                p.GTIN = gtin;
            }
            else
            {
                p.GTIN = null;
            }
        }

        // Chỉ cập nhật các trường được gửi lên (không ghi đè null xóa mất dữ liệu cũ trên 10 cột ẩn)
        var now = NowUtc();
        p.Code = nextCode;
        p.Name = nextName;
        p.ProductCodeUser = nextCode;
        p.ProductName = nextName;
        if (r.Manufacturer != null) p.Manufacturer = r.Manufacturer.Trim();
        else if (r.mb_BrandName != null) p.Manufacturer = r.mb_BrandName.Trim();
        if (r.Description != null) p.Description = r.Description.Trim();
        else if (r.Remark != null) p.Description = r.Remark.Trim();
        if (r.WarrantyMonths.HasValue && r.WarrantyMonths.Value >= 0) p.WarrantyMonths = r.WarrantyMonths.Value;

        if (r.OrgID != null) p.OrgID = r.OrgID.Trim();
        if (r.NetworkID != null) p.NetworkID = r.NetworkID.Trim();
        if (!string.IsNullOrWhiteSpace(r.ProductCode)) p.ProductCode = r.ProductCode.Trim();
        if (r.ProductLevelSys != null) p.ProductLevelSys = r.ProductLevelSys.Trim().ToUpperInvariant();
        if (r.BrandCode != null) p.BrandCode = r.BrandCode;
        if (!isL2)
        {
            p.ProductType = nextType;
            p.ProductGrpCode = nextGrp;
            if (r.UnitCode != null) p.UnitCode = r.UnitCode;
        }
        if (r.ProductNameEN != null) p.ProductNameEN = r.ProductNameEN;
        if (r.ProductBarCode != null) p.ProductBarCode = r.ProductBarCode;
        if (r.ProductCodeNetwork != null) p.ProductCodeNetwork = r.ProductCodeNetwork;
        if (r.ProductCodeBase != null) p.ProductCodeBase = r.ProductCodeBase;
        if (r.ProductCodeRoot != null) p.ProductCodeRoot = r.ProductCodeRoot;
        if (r.ProductImagePathList != null) p.ProductImagePathList = r.ProductImagePathList;
        if (r.ProductFilePathList != null) p.ProductFilePathList = r.ProductFilePathList;
        if (r.FlagSerial != null) p.FlagSerial = nextFlagSerial;
        if (r.FlagLot != null) p.FlagLot = NormFlag(r.FlagLot, p.FlagLot ?? "0");
        if (r.ValConvert.HasValue && r.ValConvert.Value > 0) p.ValConvert = r.ValConvert.Value;
        if (r.VATRateCode != null) p.VATRateCode = r.VATRateCode;
        if (r.FlagSell != null) p.FlagSell = NormFlag(r.FlagSell, p.FlagSell ?? "1");
        if (r.FlagBuy != null) p.FlagBuy = NormFlag(r.FlagBuy, p.FlagBuy ?? "1");
        p.UPBuy = nextUpBuy;
        p.UPSell = nextUpSell;
        p.QtyMaxSt = nextMax;
        p.QtyMinSt = nextMin;
        p.QtyEffSt = nextEff;
        if (r.ListOfPrdDynamicFieldValue != null) p.ListOfPrdDynamicFieldValue = r.ListOfPrdDynamicFieldValue;
        if (r.ProductStd != null) p.ProductStd = r.ProductStd;
        if (r.ProductExpiry != null) p.ProductExpiry = r.ProductExpiry;
        if (r.ProductQuyCach != null) p.ProductQuyCach = r.ProductQuyCach;
        if (r.ProductMnfUrl != null) p.ProductMnfUrl = r.ProductMnfUrl;
        if (r.ProductIntro != null) p.ProductIntro = r.ProductIntro;
        if (r.ProductUserGuide != null) p.ProductUserGuide = r.ProductUserGuide;
        if (r.ProductDrawing != null) p.ProductDrawing = r.ProductDrawing;
        if (r.ProductOrigin != null) p.ProductOrigin = r.ProductOrigin;
        if (r.FlagFG != null) p.FlagFG = NormFlag(r.FlagFG, p.FlagFG ?? "0");
        if (r.FlagActive != null) p.FlagActive = NormFlag(r.FlagActive, p.FlagActive ?? "1");
        if (r.Remark != null) p.Remark = r.Remark;
        if (r.ListAttribute != null) p.ListAttribute = r.ListAttribute;
        if (r.ListBOM != null) p.ListBOM = r.ListBOM;
        if (r.ProductDelType != null) p.ProductDelType = r.ProductDelType;
        if (r.mb_BrandName != null) p.mb_BrandName = r.mb_BrandName;
        if (r.mpg_ProductGrpName != null) p.mpg_ProductGrpName = r.mpg_ProductGrpName;
        if (r.mpt_ProductType != null) p.mpt_ProductType = r.mpt_ProductType;
        else if (!isL2 && r.ProductType != null) p.mpt_ProductType = nextType;
        if (r.mpt_ProductTypeName != null) p.mpt_ProductTypeName = r.mpt_ProductTypeName;
        if (r.mvat_VATRate.HasValue) p.mvat_VATRate = r.mvat_VATRate;
        if (r.DTimeUsed != null) p.DTimeUsed = r.DTimeUsed;
        if (r.CustomField1 != null) p.CustomField1 = r.CustomField1;
        if (r.CustomField2 != null) p.CustomField2 = r.CustomField2;
        if (r.CustomField3 != null) p.CustomField3 = r.CustomField3;
        if (r.CustomField4 != null) p.CustomField4 = r.CustomField4;
        if (r.CustomField5 != null) p.CustomField5 = r.CustomField5;
        if (r.SolutionCode != null) p.SolutionCode = r.SolutionCode;
        if (r.CodeGuid != null) p.CodeGuid = r.CodeGuid;
        if (r.SSCCType != null) p.SSCCType = r.SSCCType;
        if (r.FlagProduct != null) p.FlagProduct = NormFlag(r.FlagProduct, p.FlagProduct ?? "1");
        if (r.ppdtl_ValPrice.HasValue) p.ppdtl_ValPrice = r.ppdtl_ValPrice;
        if (r.ELTSMSTId != null) p.ELTSMSTId = r.ELTSMSTId;

        p.FunctionActionType = r.FunctionActionType ?? "UPDATE";
        p.LUBy = r.LUBy ?? actor;
        p.LUDTimeUTC = now;
        p.LogLUBy = r.LogLUBy ?? actor;
        p.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        return BizResult<Product>.Success(p);
    }

    private static (string? ErrorCode, string? Error) ValidateCustomerFields(
        string? code, string? name, string? phoneNo, string? mobilePhone, string? contactPhone,
        string? contactEmail, string? invoiceEmail, bool requireCode)
    {
        if (requireCode && string.IsNullOrWhiteSpace(code))
            return ("Mst_Customer_Input_Invalid", "Mã khách hàng không được trống!");
        if (string.IsNullOrWhiteSpace(name))
            return ("Mst_Customer_Input_Invalid", "Tên khách hàng không được trống!");
        if (!string.IsNullOrWhiteSpace(contactEmail) && !EmailRx.IsMatch(contactEmail.Trim()))
            return ("Mst_Customer_Input_Invalid", "Email liên hệ không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(invoiceEmail) && !EmailRx.IsMatch(invoiceEmail.Trim()))
            return ("Mst_Customer_Input_Invalid", "Email nhận HĐ không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(phoneNo) && !PhoneRx.IsMatch(phoneNo.Trim()))
            return ("Mst_Customer_Input_Invalid", "Số điện thoại cố định không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(mobilePhone) && !PhoneRx.IsMatch(mobilePhone.Trim()))
            return ("Mst_Customer_Input_Invalid", "Số điện thoại di động không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(contactPhone) && !PhoneRx.IsMatch(contactPhone.Trim()))
            return ("Mst_Customer_Input_Invalid", "Số điện thoại người liên hệ không hợp lệ!");
        return (null, null);
    }

    public async Task<BizResult<MstCustomer>> ValidateAndCreateCustomerAsync(MstCustomer input, string actor = "api")
    {
        var (errCode, err) = ValidateCustomerFields(input.CustomerCode, input.CustomerName,
            input.CustomerPhoneNo, input.CustomerMobilePhone, input.ContactPhone,
            input.ContactEmail, input.InvoiceEmailSend, requireCode: true);
        if (err != null) return BizResult<MstCustomer>.Bad(errCode!, err);

        var code = input.CustomerCode.Trim();
        var codeSys = string.IsNullOrWhiteSpace(input.CustomerCodeSys) ? $"CTMSYS.{code}" : input.CustomerCodeSys.Trim();
        if (await db.Customers.AnyAsync(x => EF.Functions.Like(x.CustomerCode, code) || EF.Functions.Like(x.CustomerCodeSys, codeSys)))
            return BizResult<MstCustomer>.Bad("Mst_Customer_CheckDB_CustomerExist", $"Mã khách hàng '{code}' đã tồn tại!");

        var now = NowUtc();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.CustomerCode = code;
        input.CustomerCodeSys = codeSys;
        input.CustomerName = input.CustomerName.Trim();
        input.CustomerNameEN = string.IsNullOrWhiteSpace(input.CustomerNameEN) ? input.CustomerName : input.CustomerNameEN.Trim();
        // Đủ cả 4 auto-fill hóa đơn chuẩn Mst_Customer.js:
        if (string.IsNullOrWhiteSpace(input.InvoiceCustomerName) && !string.IsNullOrWhiteSpace(input.ContactName))
            input.InvoiceCustomerName = input.ContactName.Trim();
        if (string.IsNullOrWhiteSpace(input.InvoiceOrgName))
            input.InvoiceOrgName = input.CustomerName;
        if (string.IsNullOrWhiteSpace(input.InvoiceCustomerAddress) && !string.IsNullOrWhiteSpace(input.CustomerAddress))
            input.InvoiceCustomerAddress = input.CustomerAddress.Trim();
        if (string.IsNullOrWhiteSpace(input.InvoiceEmailSend) && !string.IsNullOrWhiteSpace(input.ContactEmail))
            input.InvoiceEmailSend = input.ContactEmail.Trim();

        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagDealer = NormFlag(input.FlagDealer, "0");
        input.FlagSupplier = NormFlag(input.FlagSupplier, "0");
        input.FlagEndUser = NormFlag(input.FlagEndUser, "0");
        input.FlagShipper = NormFlag(input.FlagShipper, "0");
        input.FlagBank = NormFlag(input.FlagBank, "0");
        input.FlagInsurrance = NormFlag(input.FlagInsurrance, "0");
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? now : input.CreateDTimeUTC;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.Customers.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstCustomer>.Success(input);
    }

    public async Task<BizResult<MstCustomer>> ValidateAndUpdateCustomerAsync(int id, CustomerPatch r, string actor = "api")
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null)
            return BizResult<MstCustomer>.Missing("Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy khách hàng.");

        var nextCode = (r.CustomerCode ?? c.CustomerCode).Trim();
        var nextName = (r.CustomerName ?? c.CustomerName).Trim();
        var (errCode, err) = ValidateCustomerFields(nextCode, nextName,
            r.CustomerPhoneNo ?? c.CustomerPhoneNo,
            r.CustomerMobilePhone ?? c.CustomerMobilePhone,
            r.ContactPhone ?? c.ContactPhone,
            r.ContactEmail ?? c.ContactEmail,
            r.InvoiceEmailSend ?? c.InvoiceEmailSend,
            requireCode: true);
        if (err != null) return BizResult<MstCustomer>.Bad(errCode!, err);

        if (!string.Equals(nextCode, c.CustomerCode, StringComparison.OrdinalIgnoreCase) &&
            await db.Customers.AnyAsync(x => x.Id != id && EF.Functions.Like(x.CustomerCode, nextCode)))
            return BizResult<MstCustomer>.Bad("Mst_Customer_CheckDB_CustomerExist", $"Mã khách hàng '{nextCode}' đã tồn tại!");

        var now = NowUtc();
        c.CustomerCode = nextCode;
        c.CustomerName = nextName;
        if (r.OrgID != null) c.OrgID = r.OrgID;
        if (r.CustomerCodeSys != null) c.CustomerCodeSys = r.CustomerCodeSys;
        if (r.NetworkID != null) c.NetworkID = r.NetworkID;
        if (r.CustomerType != null) c.CustomerType = r.CustomerType;
        if (r.CustomerGrpCode != null) c.CustomerGrpCode = r.CustomerGrpCode;
        if (r.CustomerSourceCode != null) c.CustomerSourceCode = r.CustomerSourceCode;
        if (r.CustomerNameEN != null) c.CustomerNameEN = r.CustomerNameEN;
        if (r.CustomerGender != null) c.CustomerGender = r.CustomerGender;
        if (r.CustomerPhoneNo != null) c.CustomerPhoneNo = r.CustomerPhoneNo;
        if (r.CustomerMobilePhone != null) c.CustomerMobilePhone = r.CustomerMobilePhone;
        if (r.ProvinceCode != null) c.ProvinceCode = r.ProvinceCode;
        if (r.DistrictCode != null) c.DistrictCode = r.DistrictCode;
        if (r.WardCode != null) c.WardCode = r.WardCode;
        if (r.AreaCode != null) c.AreaCode = r.AreaCode;
        if (r.CustomerAvatarName != null) c.CustomerAvatarName = r.CustomerAvatarName;
        if (r.CustomerAvatarSpec != null) c.CustomerAvatarSpec = r.CustomerAvatarSpec;
        if (r.FlagCustomerAvatarPath != null) c.FlagCustomerAvatarPath = r.FlagCustomerAvatarPath;
        if (r.CustomerAvatarPath != null) c.CustomerAvatarPath = r.CustomerAvatarPath;
        if (r.CustomerAddress != null) c.CustomerAddress = r.CustomerAddress;
        if (r.CustomerEmail != null) c.CustomerEmail = r.CustomerEmail;
        if (r.CustomerDateOfBirth != null) c.CustomerDateOfBirth = r.CustomerDateOfBirth;
        if (r.GovIDType != null) c.GovIDType = r.GovIDType;
        if (r.GovIDCardNo != null) c.GovIDCardNo = r.GovIDCardNo;
        if (r.GovIDCardDate != null) c.GovIDCardDate = r.GovIDCardDate;
        if (r.GovIDCardPlace != null) c.GovIDCardPlace = r.GovIDCardPlace;
        if (r.TaxCode != null) c.TaxCode = r.TaxCode;
        if (r.BankCode != null) c.BankCode = r.BankCode;
        if (r.BankName != null) c.BankName = r.BankName;
        if (r.BankAccountNo != null) c.BankAccountNo = r.BankAccountNo;
        if (r.RepresentName != null) c.RepresentName = r.RepresentName;
        if (r.RepresentPosition != null) c.RepresentPosition = r.RepresentPosition;
        if (r.UserCodeOwner != null) c.UserCodeOwner = r.UserCodeOwner;
        if (r.ContactName != null) c.ContactName = r.ContactName;
        if (r.ContactPhone != null) c.ContactPhone = r.ContactPhone;
        if (r.ContactEmail != null) c.ContactEmail = r.ContactEmail;
        if (r.Fax != null) c.Fax = r.Fax;
        if (r.Facebook != null) c.Facebook = r.Facebook;
        if (r.InvoiceCustomerName != null) c.InvoiceCustomerName = r.InvoiceCustomerName;
        if (r.InvoiceCustomerAddress != null) c.InvoiceCustomerAddress = r.InvoiceCustomerAddress;
        if (r.InvoiceOrgName != null) c.InvoiceOrgName = r.InvoiceOrgName;
        if (r.InvoiceEmailSend != null) c.InvoiceEmailSend = r.InvoiceEmailSend;
        if (r.MST != null) c.MST = r.MST;
        if (r.ListOfCustDynamicFieldValue != null) c.ListOfCustDynamicFieldValue = r.ListOfCustDynamicFieldValue;
        if (r.FlagDealer != null) c.FlagDealer = NormFlag(r.FlagDealer, "0");
        if (r.FlagSupplier != null) c.FlagSupplier = NormFlag(r.FlagSupplier, "0");
        if (r.FlagEndUser != null) c.FlagEndUser = NormFlag(r.FlagEndUser, "0");
        if (r.FlagShipper != null) c.FlagShipper = NormFlag(r.FlagShipper, "0");
        if (r.FlagBank != null) c.FlagBank = NormFlag(r.FlagBank, "0");
        if (r.FlagInsurrance != null) c.FlagInsurrance = NormFlag(r.FlagInsurrance, "0");
        if (r.DTimeUsed != null) c.DTimeUsed = r.DTimeUsed;
        if (r.FlagActive != null) c.FlagActive = NormFlag(r.FlagActive, "1");
        if (r.GLN != null) c.GLN = r.GLN;
        if (r.Remark != null) c.Remark = r.Remark;
        if (r.Coordinates != null) c.Coordinates = r.Coordinates;
        if (r.Org_NNTFullName != null) c.Org_NNTFullName = r.Org_NNTFullName;
        if (r.Network_NNTFullName != null) c.Network_NNTFullName = r.Network_NNTFullName;
        if (r.mct_CustomerTypeName != null) c.mct_CustomerTypeName = r.mct_CustomerTypeName;
        if (r.mcg_CustomerGrpName != null) c.mcg_CustomerGrpName = r.mcg_CustomerGrpName;
        if (r.mcs_CustomerSourceName != null) c.mcs_CustomerSourceName = r.mcs_CustomerSourceName;
        if (r.mp_ProvinceName != null) c.mp_ProvinceName = r.mp_ProvinceName;
        if (r.md_DistrictName != null) c.md_DistrictName = r.md_DistrictName;
        if (r.mw_WardName != null) c.mw_WardName = r.mw_WardName;
        if (r.ma_AreaName != null) c.ma_AreaName = r.ma_AreaName;
        if (r.mg_GovIDTypeName != null) c.mg_GovIDTypeName = r.mg_GovIDTypeName;
        if (r.SolutionCode != null) c.SolutionCode = r.SolutionCode;
        if (r.FunctionActionType != null) c.FunctionActionType = r.FunctionActionType;
        if (r.OrgIDCTMInvoice != null) c.OrgIDCTMInvoice = r.OrgIDCTMInvoice;
        if (r.CTMCodeSysInvoice != null) c.CTMCodeSysInvoice = r.CTMCodeSysInvoice;

        // Auto-fill hóa đơn nếu còn trống sau cập nhật
        if (string.IsNullOrWhiteSpace(c.InvoiceCustomerName) && !string.IsNullOrWhiteSpace(c.ContactName)) c.InvoiceCustomerName = c.ContactName;
        if (string.IsNullOrWhiteSpace(c.InvoiceOrgName)) c.InvoiceOrgName = c.CustomerName;
        if (string.IsNullOrWhiteSpace(c.InvoiceCustomerAddress) && !string.IsNullOrWhiteSpace(c.CustomerAddress)) c.InvoiceCustomerAddress = c.CustomerAddress;
        if (string.IsNullOrWhiteSpace(c.InvoiceEmailSend) && !string.IsNullOrWhiteSpace(c.ContactEmail)) c.InvoiceEmailSend = c.ContactEmail;

        c.LUBy = r.LUBy ?? actor;
        c.LUDTimeUTC = now;
        c.LogLUBy = r.LUBy ?? actor;
        c.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        return BizResult<MstCustomer>.Success(c);
    }

    public async Task<BizResult<bool>> DeleteCustomerAsync(int id)
    {
        var c = await db.Customers.FirstOrDefaultAsync(x => x.Id == id);
        if (c == null)
            return BizResult<bool>.Missing("Mst_Customer_CheckDB_CustomerNotFound", "Không tìm thấy khách hàng.");
        // Guard Biz/Customer/Customer.cs: cấm xóa KH đã sử dụng (DTimeUsed != null)
        if (!string.IsNullOrWhiteSpace(c.DTimeUsed))
            return BizResult<bool>.Bad("Mst_Customer_Delete_InvalidDtimeUsedNotNull", $"Khách hàng '{c.CustomerCode}' đã phát sinh sử dụng (DTimeUsed={c.DTimeUsed}), không được xóa!");

        db.Customers.Remove(c);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<BizResult<InvFInventoryOutDtl>> ValidateAndCreateOutDtlAsync(InvFInventoryOutDtl input, string actor = "api")
    {
        if (string.IsNullOrWhiteSpace(input.IF_InvOutNo))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất không được trống!");
        if (string.IsNullOrWhiteSpace(input.ProductCode))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblInvalid", "Mã hàng hóa không được trống!");
        if (input.Qty <= 0)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", "Số lượng xuất (Qty) phải lớn hơn 0!");
        if (input.UPOut < 0 || input.UPOutDesc < 0 || input.UPOutDesc > input.UPOut)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", "Đơn giá xuất không được âm và giảm giá (UPOutDesc) không được vượt quá đơn giá bán (UPOut)!");
        if (input.QtyInv > 0 && input.Qty > input.QtyInv)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", $"Số lượng xuất ({input.Qty}) vượt quá tồn kho ({input.QtyInv})!");

        var invNo = input.IF_InvOutNo.Trim();
        // Không cho thêm dòng vào phiếu đã APPROVE / CANCEL (kiểm cả master & detail)
        var nonPendingDtl = await db.InventoryOutDtls.FirstOrDefaultAsync(x =>
            EF.Functions.Like(x.IF_InvOutNo, invNo) && x.IF_InvOutStatusDtl != null && x.IF_InvOutStatusDtl != "PENDING");
        if (nonPendingDtl != null)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {invNo} không hợp lệ.! (hiện tại: {nonPendingDtl.IF_InvOutStatusDtl})");

        var masterOut = await db.InventoryOuts.FirstOrDefaultAsync(x => EF.Functions.Like(x.IF_InvOutNo, invNo));
        if (masterOut != null && !string.Equals(masterOut.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất {invNo} đang ở trạng thái {masterOut.IF_InvOutStatus}, không thể thêm dòng!");

        // Guard Mst_Product: tồn tại + FlagActive=="1" + ProductType=="PRODUCT" + UnitCode khớp (Biz/DVP/Inventory.cs:8661-8683)
        var reqProdCode = input.ProductCode.Trim();
        var prod = await db.Products.FirstOrDefaultAsync(p =>
            (p.ProductCode != null && EF.Functions.Like(p.ProductCode, reqProdCode))
            || EF.Functions.Like(p.Code, reqProdCode)
            || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, reqProdCode)));
        if (prod == null)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_ProductCodeNotFound", $"Mã hàng hóa '{reqProdCode}' không tồn tại trong danh mục sản phẩm!");
        if (prod.FlagActive != "1")
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_ProductCodeFlagActiveNotMatch", $"Hàng hóa '{prod.Code}' đang ngừng kinh doanh (FlagActive != 1)!");
        if (!string.Equals(prod.ProductType ?? "PRODUCT", "PRODUCT", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvalidProductType", $"Hàng hóa '{prod.Code}' thuộc loại {prod.ProductType}, chỉ cho phép xuất kho loại PRODUCT!");
        if (!string.IsNullOrWhiteSpace(input.UnitCode) && !string.IsNullOrWhiteSpace(prod.UnitCode) &&
            !string.Equals(input.UnitCode.Trim(), prod.UnitCode.Trim(), StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", $"Đơn vị tính '{input.UnitCode}' không khớp với Mst_Product.UnitCode ('{prod.UnitCode}')!");

        var now = NowUtc();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.IF_InvOutNo = invNo;
        input.ProductCode = prod.ProductCode ?? prod.Code;
        input.ProductCodeRoot = string.IsNullOrWhiteSpace(input.ProductCodeRoot) ? (prod.ProductCodeRoot ?? input.ProductCode) : input.ProductCodeRoot.Trim();
        input.mp_ProductCodeBase ??= prod.ProductCodeBase ?? input.ProductCode;
        input.mp_ProductCodeUser ??= prod.ProductCodeUser ?? prod.Code;
        input.mp_ProductName = string.IsNullOrWhiteSpace(input.mp_ProductName) ? (prod.ProductName ?? prod.Name) : input.mp_ProductName;
        input.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? prod.UnitCode : input.UnitCode.Trim();
        input.ProductType = prod.ProductType ?? "PRODUCT";
        if (input.UPOut == 0 && prod.UPSell > 0) input.UPOut = prod.UPSell;
        input.ValConvert = input.ValConvert <= 0 ? 1 : input.ValConvert;
        input.ValOut = input.Qty * input.UPOut;
        input.ValOutDesc = input.Qty * input.UPOutDesc;
        input.ValOutAfterDesc = input.Qty * (input.UPOut - input.UPOutDesc);
        input.ListInvCodeOutActual = string.IsNullOrWhiteSpace(input.ListInvCodeOutActual) ? input.InvCodeOutActual : input.ListInvCodeOutActual;
        input.mii_InvCode ??= input.InvCodeOutActual;
        input.QtyTotalOK = input.QtyTotalOK == 0 ? input.QtyInv : input.QtyTotalOK;
        input.FlagLot = NormFlag(input.FlagLot, string.IsNullOrWhiteSpace(input.ProductLotNo) ? "0" : "1");
        input.FlagSerial = NormFlag(input.FlagSerial, string.IsNullOrWhiteSpace(input.SerialNo) ? "0" : "1");
        input.IF_InvOutStatusDtl = "PENDING";
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;
        input.LogLUDTimeUTC = now;

        db.InventoryOutDtls.Add(input);
        await db.SaveChangesAsync();
        await SyncMasterInventoryOutTotalsAsync(invNo);
        return BizResult<InvFInventoryOutDtl>.Success(input);
    }

    public async Task<BizResult<InvFInventoryOutDtl>> ValidateAndUpdateOutDtlAsync(int id, InvOutDtlPatch r, string actor = "api")
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null)
            return BizResult<InvFInventoryOutDtl>.Missing("InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", "Không tìm thấy chi tiết xuất kho.");
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!");

        var nextQty = r.Qty ?? d.Qty;
        var nextUpOut = r.UPOut ?? d.UPOut;
        var nextUpDesc = r.UPOutDesc ?? d.UPOutDesc;
        var nextQtyInv = r.QtyInv ?? d.QtyInv;
        var nextProdCode = !string.IsNullOrWhiteSpace(r.ProductCode) ? r.ProductCode.Trim() : d.ProductCode;
        var nextUnit = r.UnitCode ?? d.UnitCode;

        if (nextQty <= 0)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", "Số lượng xuất (Qty) phải lớn hơn 0!");
        if (nextUpOut < 0 || nextUpDesc < 0 || nextUpDesc > nextUpOut)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", "Đơn giá xuất không được âm và giảm giá không được vượt quá đơn giá bán!");
        if (nextQtyInv > 0 && nextQty > nextQtyInv)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvalidValues", $"Số lượng xuất ({nextQty}) vượt quá tồn kho ({nextQtyInv})!");

        var prod = await db.Products.FirstOrDefaultAsync(p =>
            (p.ProductCode != null && EF.Functions.Like(p.ProductCode, nextProdCode))
            || EF.Functions.Like(p.Code, nextProdCode)
            || (p.ProductCodeUser != null && EF.Functions.Like(p.ProductCodeUser, nextProdCode)));
        if (prod == null)
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_ProductCodeNotFound", $"Mã hàng hóa '{nextProdCode}' không tồn tại!");
        if (prod.FlagActive != "1")
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_ProductCodeFlagActiveNotMatch", $"Hàng hóa '{prod.Code}' đang ngừng kinh doanh!");
        if (!string.Equals(prod.ProductType ?? "PRODUCT", "PRODUCT", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvalidProductType", $"Chỉ cho phép xuất kho loại PRODUCT!");
        if (!string.IsNullOrWhiteSpace(nextUnit) && !string.IsNullOrWhiteSpace(prod.UnitCode) &&
            !string.Equals(nextUnit.Trim(), prod.UnitCode.Trim(), StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOutDtl>.Bad("InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct", $"Đơn vị tính '{nextUnit}' không khớp Mst_Product.UnitCode ('{prod.UnitCode}')!");

        var now = NowUtc();
        if (!string.IsNullOrWhiteSpace(r.IF_InvOutNo)) d.IF_InvOutNo = r.IF_InvOutNo.Trim();
        d.ProductCode = prod.ProductCode ?? prod.Code;
        if (r.InvCodeOutActual != null) d.InvCodeOutActual = r.InvCodeOutActual;
        if (r.ProductCodeRoot != null) d.ProductCodeRoot = r.ProductCodeRoot;
        if (r.NetworkID != null) d.NetworkID = r.NetworkID;
        d.Qty = nextQty;
        d.UPOut = nextUpOut;
        d.UPOutDesc = nextUpDesc;
        d.ValOut = nextQty * nextUpOut;
        d.ValOutDesc = nextQty * nextUpDesc;
        d.ValOutAfterDesc = nextQty * (nextUpOut - nextUpDesc);
        if (r.UnitCode != null) d.UnitCode = r.UnitCode;
        if (r.Remark != null) d.Remark = r.Remark;
        if (r.FlagLot != null) d.FlagLot = NormFlag(r.FlagLot, d.FlagLot ?? "0");
        if (r.FlagSerial != null) d.FlagSerial = NormFlag(r.FlagSerial, d.FlagSerial ?? "0");
        if (r.ProductType != null) d.ProductType = r.ProductType;
        if (r.mp_ProductCodeUser != null) d.mp_ProductCodeUser = r.mp_ProductCodeUser;
        if (r.mp_ProductCodeBase != null) d.mp_ProductCodeBase = r.mp_ProductCodeBase;
        if (r.mp_ProductName != null) d.mp_ProductName = r.mp_ProductName;
        if (r.ValConvert.HasValue && r.ValConvert.Value > 0) d.ValConvert = r.ValConvert.Value;
        d.QtyInv = nextQtyInv;
        if (r.mii_InvCode != null) d.mii_InvCode = r.mii_InvCode;
        if (r.mii_InvName != null) d.mii_InvName = r.mii_InvName;
        if (r.OrgID != null) d.OrgID = r.OrgID;
        if (r.ListInvCodeOutActual != null) d.ListInvCodeOutActual = r.ListInvCodeOutActual;
        if (r.QtyTotalOK.HasValue) d.QtyTotalOK = r.QtyTotalOK.Value;
        if (r.ProductLotNo != null) d.ProductLotNo = r.ProductLotNo;
        if (r.ProductionDate != null) d.ProductionDate = r.ProductionDate;
        if (r.ExpiredDate != null) d.ExpiredDate = r.ExpiredDate;
        if (r.SerialNo != null) d.SerialNo = r.SerialNo;
        d.LogLUBy = r.LogLUBy ?? actor;
        d.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        await SyncMasterInventoryOutTotalsAsync(d.IF_InvOutNo);
        return BizResult<InvFInventoryOutDtl>.Success(d);
    }

    /// <summary>Duyệt đồng bộ TOÀN BỘ dòng của phiếu IF_InvOutNo + trừ tồn QtyInv/QtyTotalOK + đồng bộ Master InvFInventoryOut.</summary>
    public async Task<BizResult<List<InvFInventoryOutDtl>>> ApproveVoucherOutAsync(string ifInvOutNo, string actor = "api")
    {
        var invNo = (ifInvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<List<InvFInventoryOutDtl>>.Bad("InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất không được trống!");

        var rows = await db.InventoryOutDtls.Where(x => EF.Functions.Like(x.IF_InvOutNo, invNo)).ToListAsync();
        if (rows.Count == 0)
            return BizResult<List<InvFInventoryOutDtl>>.Missing("InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", $"Không tìm thấy chi tiết của phiếu xuất '{invNo}'.");

        if (rows.Any(x => !string.Equals(x.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
            return BizResult<List<InvFInventoryOutDtl>>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {invNo} không hợp lệ.! (chỉ duyệt phiếu PENDING)");

        foreach (var r in rows)
        {
            if (r.QtyInv > 0 && r.Qty > r.QtyInv)
                return BizResult<List<InvFInventoryOutDtl>>.Bad("InvF_InventoryOut_SaveX_InvalidValues", $"Hàng hóa '{r.ProductCode}' vượt tồn kho ({r.Qty} > {r.QtyInv})!");
        }

        var now = NowUtc();
        foreach (var r in rows)
        {
            r.IF_InvOutStatusDtl = "APPROVE";
            r.QtyInv = Math.Max(0, r.QtyInv - r.Qty);
            r.QtyTotalOK = Math.Max(0, r.QtyTotalOK - r.Qty);
            r.LogLUBy = actor;
            r.LogLUDTimeUTC = now;
        }

        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => EF.Functions.Like(x.IF_InvOutNo, invNo));
        if (master != null && string.Equals(master.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            master.IF_InvOutStatus = "APPROVE";
            master.ApprBy = actor;
            master.ApprDTimeUTC = now;
            master.LUBy = actor;
            master.LUDTimeUTC = now;
            master.LogLUBy = actor;
            master.LogLUDTimeUTC = now;
        }

        await db.SaveChangesAsync();
        return BizResult<List<InvFInventoryOutDtl>>.Success(rows);
    }

    /// <summary>Hủy đồng bộ TOÀN BỘ dòng của phiếu IF_InvOutNo + đồng bộ Master InvFInventoryOut.</summary>
    public async Task<BizResult<List<InvFInventoryOutDtl>>> CancelVoucherOutAsync(string ifInvOutNo, string actor = "api")
    {
        var invNo = (ifInvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<List<InvFInventoryOutDtl>>.Bad("InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất không được trống!");

        var rows = await db.InventoryOutDtls.Where(x => EF.Functions.Like(x.IF_InvOutNo, invNo)).ToListAsync();
        if (rows.Count == 0)
            return BizResult<List<InvFInventoryOutDtl>>.Missing("InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", $"Không tìm thấy chi tiết của phiếu xuất '{invNo}'.");

        if (rows.Any(x => !string.Equals(x.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
            return BizResult<List<InvFInventoryOutDtl>>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {invNo} không hợp lệ.! (chỉ hủy phiếu PENDING)");

        var now = NowUtc();
        foreach (var r in rows)
        {
            r.IF_InvOutStatusDtl = "CANCEL";
            r.LogLUBy = actor;
            r.LogLUDTimeUTC = now;
        }

        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => EF.Functions.Like(x.IF_InvOutNo, invNo));
        if (master != null && string.Equals(master.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            master.IF_InvOutStatus = "CANCEL";
            master.LUBy = actor;
            master.LUDTimeUTC = now;
            master.LogLUBy = actor;
            master.LogLUDTimeUTC = now;
        }

        await db.SaveChangesAsync();
        return BizResult<List<InvFInventoryOutDtl>>.Success(rows);
    }

    public async Task<BizResult<bool>> DeleteOutDtlAsync(int id)
    {
        var d = await db.InventoryOutDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (d == null)
            return BizResult<bool>.Missing("InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", "Không tìm thấy chi tiết xuất kho.");
        if (!string.Equals(d.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {d.IF_InvOutNo} không hợp lệ.!");

        var invNo = d.IF_InvOutNo;
        db.InventoryOutDtls.Remove(d);
        await db.SaveChangesAsync();
        await SyncMasterInventoryOutTotalsAsync(invNo);
        return BizResult<bool>.Success(true);
    }

    private async Task SyncMasterInventoryOutTotalsAsync(string ifInvOutNo)
    {
        var master = await db.InventoryOuts.FirstOrDefaultAsync(x => EF.Functions.Like(x.IF_InvOutNo, ifInvOutNo));
        if (master == null) return;
        var dtls = await db.InventoryOutDtls.AsNoTracking().Where(x => EF.Functions.Like(x.IF_InvOutNo, ifInvOutNo)).ToListAsync();
        if (dtls.Count == 0) return;
        master.TotalValOut = dtls.Sum(x => x.ValOut);
        master.TotalValOutDesc = dtls.Sum(x => x.ValOutDesc);
        master.TotalValOutAfterDesc = dtls.Sum(x => x.ValOutAfterDesc);
        await db.SaveChangesAsync();
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (1/4): Prm_Promotion_Product_PrdPrice (ShowPopupSelectPromotionProduct.cshtml)
    // ═════════════════════════════════════════════════════════════════════════

    public decimal CalcPromotionNetUnitPrice(PrmPromotionProductPrdPrice p)
    {
        var price = Math.Max(0, p.ValPrice);
        decimal disc = 0;
        if (p.UPRateDc > 0)
        {
            disc = Math.Round(price * p.UPRateDc / 100m, 2);
            if (p.UPDcMax > 0 && disc > p.UPDcMax) disc = p.UPDcMax;
        }
        else if (p.UPDc > 0)
        {
            disc = p.UPDc;
        }
        return Math.Max(0, price - disc);
    }

    private static (string? Code, string? Err) ValidatePromotionNumbers(
        decimal qty, decimal valPrice, decimal upDc, decimal upRateDc, decimal upDcMax,
        decimal valOrdDc, decimal valOrdRateDc, decimal valOrdDcMax, decimal commissionRate, decimal exchangeRate)
    {
        if (qty < 0 || valPrice < 0 || upDc < 0 || upDcMax < 0 || valOrdDc < 0 || valOrdDcMax < 0)
            return ("Prm_Promotion_InvalidNumericValue", "Số lượng, giá bán và mức giảm giá khuyến mại không được âm!");
        if (upRateDc < 0 || upRateDc > 100 || valOrdRateDc < 0 || valOrdRateDc > 100 || commissionRate < 0 || commissionRate > 100)
            return ("Prm_Promotion_InvalidNumericValue", "Tỷ lệ giảm giá (%) và hoa hồng (%) phải nằm trong khoảng 0..100!");
        if (exchangeRate <= 0)
            return ("Prm_Promotion_InvalidNumericValue", "Tỷ giá quy đổi (ExchangeRate) phải lớn hơn 0!");
        return (null, null);
    }

    public async Task<BizResult<PrmPromotionProductPrdPrice>> CreatePromotionProductAsync(PrmPromotionProductPrdPrice input)
    {
        var prmSys = (input.PRMCodeSys ?? "").Trim();
        var prodCode = (input.ProductCode ?? "").Trim();
        var refType = string.IsNullOrWhiteSpace(input.RefType) ? "PRODUCT" : input.RefType.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(prmSys))
            return BizResult<PrmPromotionProductPrdPrice>.Bad("Prm_Promotion_InvalidPRMCodeSys", "Mã chương trình khuyến mại hệ thống (PRMCodeSys) không được trống!");
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<PrmPromotionProductPrdPrice>.Bad("Prm_Promotion_InvalidProductCode", "Mã hàng hóa / nhóm hàng khuyến mại (ProductCode) không được trống!");
        if (!ValidPromotionRefTypes.Contains(refType))
            return BizResult<PrmPromotionProductPrdPrice>.Bad("Prm_Promotion_InvalidRefType", $"Loại tham chiếu (RefType='{refType}') không hợp lệ (PRODUCT / PRODUCTGROUP / VOUCHERISSUE)!");

        var exRate = input.ExchangeRate == 0 ? 1 : input.ExchangeRate;
        var (nc, ne) = ValidatePromotionNumbers(input.Qty, input.ValPrice, input.UPDc, input.UPRateDc, input.UPDcMax,
            input.ValOrdDc, input.ValOrdRateDc, input.ValOrdDcMax, input.CommissionRate, exRate);
        if (ne != null) return BizResult<PrmPromotionProductPrdPrice>.Bad(nc!, ne);

        if (await db.PromotionProducts.AnyAsync(x =>
            EF.Functions.Like(x.PRMCodeSys, prmSys) && EF.Functions.Like(x.ProductCode, prodCode) && x.Idx == input.Idx))
            return BizResult<PrmPromotionProductPrdPrice>.Bad("Prm_Promotion_CheckDB_ProductExist", $"Hàng hóa '{prodCode}' (Idx={input.Idx}) đã tồn tại trong CTKM '{prmSys}'!");

        // Auto-enrich thông tin hàng hóa từ Mst_Product nếu RefType == PRODUCT
        if (refType == "PRODUCT")
        {
            var prod = await db.Products.FirstOrDefaultAsync(p =>
                (p.ProductCode != null && EF.Functions.Like(p.ProductCode, prodCode)) || EF.Functions.Like(p.Code, prodCode));
            if (prod != null)
            {
                input.ProductCode = prod.ProductCode ?? prod.Code;
                input.ProductCodeUser = string.IsNullOrWhiteSpace(input.ProductCodeUser) ? (prod.ProductCodeUser ?? prod.Code) : input.ProductCodeUser;
                input.ProductName = string.IsNullOrWhiteSpace(input.ProductName) ? (prod.ProductName ?? prod.Name) : input.ProductName;
                input.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? prod.UnitCode : input.UnitCode;
                input.VATRateCode = string.IsNullOrWhiteSpace(input.VATRateCode) ? prod.VATRateCode : input.VATRateCode;
                if (input.VATRate == 0 && prod.mvat_VATRate.HasValue) input.VATRate = prod.mvat_VATRate.Value;
                if (input.ValPrice == 0) input.ValPrice = prod.ppdtl_ValPrice ?? prod.UPSell;
            }
        }

        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.PRMCodeSys = prmSys;
        input.PRMCode = string.IsNullOrWhiteSpace(input.PRMCode) ? prmSys : input.PRMCode.Trim();
        input.RefType = refType;
        input.RefCode = string.IsNullOrWhiteSpace(input.RefCode) ? input.ProductCode : input.RefCode.Trim();
        input.CurrencyCode = string.IsNullOrWhiteSpace(input.CurrencyCode) ? "VND" : input.CurrencyCode.Trim();
        input.ExchangeRate = exRate;
        input.Qty = input.Qty == 0 ? 1 : input.Qty;
        input.FlagOverwriteUPSell = NormFlag(input.FlagOverwriteUPSell, "0");
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.ProductImagePathList ??= input.ProductImagePath;

        db.PromotionProducts.Add(input);
        await db.SaveChangesAsync();
        return BizResult<PrmPromotionProductPrdPrice>.Success(input);
    }

    public async Task<BizResult<PrmPromotionProductPrdPrice>> UpdatePromotionProductAsync(int id, PromotionProductPatch r)
    {
        var item = await db.PromotionProducts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<PrmPromotionProductPrdPrice>.Missing("Prm_Promotion_CheckDB_NotFound", "Không tìm thấy hàng hóa khuyến mại.");

        var nextRefType = r.RefType != null ? r.RefType.Trim().ToUpperInvariant() : (item.RefType ?? "PRODUCT");
        if (!ValidPromotionRefTypes.Contains(nextRefType))
            return BizResult<PrmPromotionProductPrdPrice>.Bad("Prm_Promotion_InvalidRefType", $"Loại tham chiếu '{nextRefType}' không hợp lệ!");

        var nextQty = r.Qty ?? item.Qty;
        var nextValPrice = r.ValPrice ?? item.ValPrice;
        var nextUPDc = r.UPDc ?? item.UPDc;
        var nextUPRateDc = r.UPRateDc ?? item.UPRateDc;
        var nextUPDcMax = r.UPDcMax ?? item.UPDcMax;
        var nextValOrdDc = r.ValOrdDc ?? item.ValOrdDc;
        var nextValOrdRateDc = r.ValOrdRateDc ?? item.ValOrdRateDc;
        var nextValOrdDcMax = r.ValOrdDcMax ?? item.ValOrdDcMax;
        var nextCms = r.CommissionRate ?? item.CommissionRate;
        var nextEx = r.ExchangeRate ?? item.ExchangeRate;

        var (nc, ne) = ValidatePromotionNumbers(nextQty, nextValPrice, nextUPDc, nextUPRateDc, nextUPDcMax,
            nextValOrdDc, nextValOrdRateDc, nextValOrdDcMax, nextCms, nextEx);
        if (ne != null) return BizResult<PrmPromotionProductPrdPrice>.Bad(nc!, ne);

        if (r.OrgID != null) item.OrgID = r.OrgID;
        if (!string.IsNullOrWhiteSpace(r.PRMCodeSys)) item.PRMCodeSys = r.PRMCodeSys.Trim();
        if (r.PRMCode != null) item.PRMCode = r.PRMCode;
        if (r.PRMMainType != null) item.PRMMainType = r.PRMMainType;
        if (r.PRMPrdType != null) item.PRMPrdType = r.PRMPrdType;
        if (!string.IsNullOrWhiteSpace(r.ProductCode)) item.ProductCode = r.ProductCode.Trim();
        if (r.ProductCodeUser != null) item.ProductCodeUser = r.ProductCodeUser;
        if (r.ProductName != null) item.ProductName = r.ProductName;
        if (r.UnitCode != null) item.UnitCode = r.UnitCode;
        if (r.VATRateCode != null) item.VATRateCode = r.VATRateCode;
        if (r.VATRate.HasValue) item.VATRate = r.VATRate.Value;
        if (r.Idx.HasValue) item.Idx = r.Idx.Value;
        if (r.MapIdx.HasValue) item.MapIdx = r.MapIdx.Value;
        if (r.RefCode != null) item.RefCode = r.RefCode;
        item.RefType = nextRefType;
        item.Qty = nextQty;
        item.UPDc = nextUPDc;
        item.UPRateDc = nextUPRateDc;
        item.UPDcMax = nextUPDcMax;
        item.ValOrdDc = nextValOrdDc;
        item.ValOrdRateDc = nextValOrdRateDc;
        item.ValOrdDcMax = nextValOrdDcMax;
        if (r.CurrencyCode != null) item.CurrencyCode = r.CurrencyCode;
        item.ExchangeRate = nextEx;
        if (r.FlagOverwriteUPSell != null) item.FlagOverwriteUPSell = NormFlag(r.FlagOverwriteUPSell, "0");
        if (r.FlagActive != null) item.FlagActive = NormFlag(r.FlagActive, "1");
        item.ValPrice = nextValPrice;
        item.CommissionRate = nextCms;
        if (r.ProductImagePath != null) item.ProductImagePath = r.ProductImagePath;
        if (r.ProductImagePathList != null) item.ProductImagePathList = r.ProductImagePathList;
        if (r.PrdPriceCode != null) item.PrdPriceCode = r.PrdPriceCode;
        if (r.CmsPolicyCodeSys != null) item.CmsPolicyCodeSys = r.CmsPolicyCodeSys;

        await db.SaveChangesAsync();
        return BizResult<PrmPromotionProductPrdPrice>.Success(item);
    }

    public async Task<BizResult<bool>> DeletePromotionProductAsync(int id)
    {
        var item = await db.PromotionProducts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Prm_Promotion_CheckDB_NotFound", "Không tìm thấy hàng hóa khuyến mại.");
        db.PromotionProducts.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    /// <summary>
    /// Port 1:1 Ord_OrderTempController.cs:2343-2450: mở rộng dòng RefType=PRODUCTGROUP sang các Product cụ thể thuộc ProductGrpCode,
    /// bỏ qua sản phẩm đã có trong cùng PRMCodeSys.
    /// </summary>
    public async Task<BizResult<List<PrmPromotionProductPrdPrice>>> ExpandPromotionProductGroupAsync(string prmCodeSys, string productGrpCode)
    {
        if (string.IsNullOrWhiteSpace(prmCodeSys) || string.IsNullOrWhiteSpace(productGrpCode))
            return BizResult<List<PrmPromotionProductPrdPrice>>.Bad("Prm_Promotion_InvalidProductCode", "Cần PRMCodeSys và ProductGrpCode để mở rộng nhóm hàng!");

        var grpRule = await db.PromotionProducts.FirstOrDefaultAsync(x =>
            EF.Functions.Like(x.PRMCodeSys, prmCodeSys.Trim()) &&
            EF.Functions.Like(x.RefType ?? "", "PRODUCTGROUP") &&
            (EF.Functions.Like(x.ProductCode, productGrpCode.Trim()) || EF.Functions.Like(x.RefCode ?? "", productGrpCode.Trim())));
        if (grpRule == null)
            return BizResult<List<PrmPromotionProductPrdPrice>>.Missing("Prm_Promotion_CheckDB_NotFound", $"Không tìm thấy cấu hình nhóm hàng '{productGrpCode}' trong CTKM '{prmCodeSys}'.");

        var productsInGrp = await db.Products.AsNoTracking().Where(p =>
            p.ProductGrpCode != null && EF.Functions.Like(p.ProductGrpCode, productGrpCode.Trim()) && p.FlagActive == "1").ToListAsync();
        if (productsInGrp.Count == 0)
            return BizResult<List<PrmPromotionProductPrdPrice>>.Bad("Prm_Promotion_EmptyProductGroup", $"Nhóm hàng '{productGrpCode}' không có hàng hóa nào đang kinh doanh!");

        var existingCodes = (await db.PromotionProducts.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PRMCodeSys, prmCodeSys.Trim()) && EF.Functions.Like(x.RefType ?? "", "PRODUCT"))
            .Select(x => x.ProductCode).ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = new List<PrmPromotionProductPrdPrice>();
        var nextIdx = (await db.PromotionProducts.Where(x => EF.Functions.Like(x.PRMCodeSys, prmCodeSys.Trim())).MaxAsync(x => (int?)x.Idx) ?? 0) + 1;
        foreach (var prod in productsInGrp)
        {
            var pCode = prod.ProductCode ?? prod.Code;
            if (existingCodes.Contains(pCode)) continue;
            var row = new PrmPromotionProductPrdPrice
            {
                OrgID = grpRule.OrgID,
                PRMCodeSys = grpRule.PRMCodeSys,
                PRMCode = grpRule.PRMCode,
                PRMMainType = grpRule.PRMMainType,
                PRMPrdType = grpRule.PRMPrdType,
                ProductCode = pCode,
                ProductCodeUser = prod.ProductCodeUser ?? prod.Code,
                ProductName = prod.ProductName ?? prod.Name,
                UnitCode = prod.UnitCode,
                VATRateCode = prod.VATRateCode,
                VATRate = prod.mvat_VATRate ?? 0,
                Idx = nextIdx++,
                MapIdx = grpRule.MapIdx,
                RefCode = pCode,
                RefType = "PRODUCT",
                Qty = grpRule.Qty,
                UPDc = grpRule.UPDc,
                UPRateDc = grpRule.UPRateDc,
                UPDcMax = grpRule.UPDcMax,
                ValOrdDc = grpRule.ValOrdDc,
                ValOrdRateDc = grpRule.ValOrdRateDc,
                ValOrdDcMax = grpRule.ValOrdDcMax,
                CurrencyCode = grpRule.CurrencyCode,
                ExchangeRate = grpRule.ExchangeRate,
                FlagOverwriteUPSell = grpRule.FlagOverwriteUPSell,
                FlagActive = grpRule.FlagActive,
                ValPrice = prod.ppdtl_ValPrice ?? prod.UPSell,
                CommissionRate = grpRule.CommissionRate,
                ProductImagePath = grpRule.ProductImagePath,
                ProductImagePathList = prod.ProductImagePathList ?? grpRule.ProductImagePath,
                PrdPriceCode = grpRule.PrdPriceCode,
                CmsPolicyCodeSys = grpRule.CmsPolicyCodeSys
            };
            db.PromotionProducts.Add(row);
            added.Add(row);
            existingCodes.Add(pCode);
        }

        await db.SaveChangesAsync();
        return BizResult<List<PrmPromotionProductPrdPrice>>.Success(added);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (2/4): Temp_PrintTemp (Tab_InfoTemp.cshtml + Biz/Temp.cs)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<TempPrintTemp>> CreatePrintTempAsync(TempPrintTemp input, string actor = "api")
    {
        var code = (input.PrintTempCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidPrintTempCode", "Mã mẫu tem (PrintTempCode) không được trống!");

        var flagPin = (input.FlagPIN ?? "").Trim();
        if (flagPin != "0" && flagPin != "1")
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidFlagPIN", "Cờ có số PIN (FlagPIN) bắt buộc là '0' hoặc '1'!");

        if (!string.IsNullOrWhiteSpace(input.TempFileName) &&
            !input.TempFileName.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BizResult<TempPrintTemp>.Bad("Temp_PrintTemp_InvalidTempFileType", "File mẫu tem (TempFileName) chỉ hỗ trợ định dạng PDF!");

        if (await db.PrintTemps.AnyAsync(x => EF.Functions.Like(x.PrintTempCode, code)))
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempExist", $"Mã mẫu tem '{code}' đã tồn tại!");

        var now = NowUtc();
        input.PrintTempCode = code;
        input.PrintTempCodeUser = string.IsNullOrWhiteSpace(input.PrintTempCodeUser) ? code : input.PrintTempCodeUser.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagPIN = flagPin;
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagUsed = NormFlag(input.FlagUsed, "0");
        input.PrintTempStatus = "PENDING";
        input.PrintTempBUCode = string.IsNullOrWhiteSpace(input.PrintTempBUCode) ? "X" : input.PrintTempBUCode;
        input.PrintTempBUPattern = string.IsNullOrWhiteSpace(input.PrintTempBUPattern) ? "X" : input.PrintTempBUPattern;
        input.PrintTempLevel = input.PrintTempLevel <= 0 ? 1 : input.PrintTempLevel;
        input.mptt_PrintTempType ??= input.PrintTempType;
        input.mbt_BusinessType ??= input.BusinessType;
        input.mttp_TempType ??= input.TempType;
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? now : input.CreateDTimeUTC;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.PrintTemps.Add(input);
        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(input);
    }

    public async Task<BizResult<TempPrintTemp>> UpdatePrintTempAsync(int id, PrintTempPatch r, string actor = "api")
    {
        var t = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null)
            return BizResult<TempPrintTemp>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy mẫu tem trong hệ thống!");

        if (r.FlagPIN != null && r.FlagPIN.Trim() != "0" && r.FlagPIN.Trim() != "1")
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_InvalidFlagPIN", "Cờ có số PIN (FlagPIN) bắt buộc là '0' hoặc '1'!");

        if (!string.IsNullOrWhiteSpace(r.TempFileName) &&
            !r.TempFileName.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return BizResult<TempPrintTemp>.Bad("Temp_PrintTemp_InvalidTempFileType", "File mẫu tem (TempFileName) chỉ hỗ trợ định dạng PDF!");

        // Port 1:1 Temp_PrintTemp_UpdateX (Biz/Temp.cs:4625-4634) & Tab_InfoTemp.cshtml
        var now = NowUtc();
        if (r.PrintTempCodeUser != null) t.PrintTempCodeUser = r.PrintTempCodeUser.Trim();
        if (r.PrintTempName != null) t.PrintTempName = r.PrintTempName;
        if (r.PrintTempDesc != null) t.PrintTempDesc = r.PrintTempDesc;
        if (r.PrintTempBody != null) t.PrintTempBody = r.PrintTempBody;
        if (r.LogoFilePath != null) t.LogoFilePath = r.LogoFilePath;
        if (r.LogoFilePathBase64 != null) t.LogoFilePathBase64 = r.LogoFilePathBase64;
        if (r.LogoFilePathName != null) t.LogoFilePathName = r.LogoFilePathName;
        if (r.FlagUploadLogoFilePathBase64 != null) t.FlagUploadLogoFilePathBase64 = r.FlagUploadLogoFilePathBase64;
        if (r.BackgroundFilePath != null) t.BackgroundFilePath = r.BackgroundFilePath;
        if (r.BackgroundFilePathBase64 != null) t.BackgroundFilePathBase64 = r.BackgroundFilePathBase64;
        if (r.BackgroundFilePathName != null) t.BackgroundFilePathName = r.BackgroundFilePathName;
        if (r.FlagUploadBackgroundFilePathBase64 != null) t.FlagUploadBackgroundFilePathBase64 = r.FlagUploadBackgroundFilePathBase64;
        if (r.PrintTempBUCode != null) t.PrintTempBUCode = r.PrintTempBUCode;
        if (r.PrintTempBUPattern != null) t.PrintTempBUPattern = r.PrintTempBUPattern;
        if (r.PrintTempLevel.HasValue && r.PrintTempLevel.Value > 0) t.PrintTempLevel = r.PrintTempLevel.Value;
        if (r.NNTName != null) t.NNTName = r.NNTName;
        if (r.Remark != null) t.Remark = r.Remark;
        if (r.FlagActive != null) t.FlagActive = NormFlag(r.FlagActive, t.FlagActive ?? "1");
        if (r.FlagPIN != null) t.FlagPIN = r.FlagPIN.Trim();
        if (r.PrintTempType != null) { t.PrintTempType = r.PrintTempType; t.mptt_PrintTempType = r.PrintTempType; }
        if (r.mptt_PrintTempTypeName != null) t.mptt_PrintTempTypeName = r.mptt_PrintTempTypeName;
        if (r.BusinessType != null) { t.BusinessType = r.BusinessType; t.mbt_BusinessType = r.BusinessType; }
        if (r.mbt_BusinessTypeName != null) t.mbt_BusinessTypeName = r.mbt_BusinessTypeName;
        if (r.TempType != null) { t.TempType = r.TempType; t.mttp_TempType = r.TempType; }
        if (r.mttp_TempTypeName != null) t.mttp_TempTypeName = r.mttp_TempTypeName;
        if (r.StampMaterial != null) t.StampMaterial = r.StampMaterial;
        if (r.GlueType != null) t.GlueType = r.GlueType;
        if (r.ManufactureType != null) t.ManufactureType = r.ManufactureType;
        if (r.StampType != null) t.StampType = r.StampType;
        if (r.PrintInkType != null) t.PrintInkType = r.PrintInkType;
        if (r.ImageUrl != null) t.ImageUrl = r.ImageUrl;
        if (r.ImageUrlName != null) t.ImageUrlName = r.ImageUrlName;
        if (r.FlagUploadImageUrlBase64 != null) t.FlagUploadImageUrlBase64 = r.FlagUploadImageUrlBase64;
        if (r.TempFilePath != null) t.TempFilePath = r.TempFilePath;
        if (r.TempFileName != null) t.TempFileName = r.TempFileName;
        if (r.FlagUploadTempFilePathBase64 != null) t.FlagUploadTempFilePathBase64 = r.FlagUploadTempFilePathBase64;
        if (r.LQRefNo != null) t.LQRefNo = r.LQRefNo;
        if (r.LQRefNoSys != null) t.LQRefNoSys = r.LQRefNoSys;
        if (r.LQOrgID != null) t.LQOrgID = r.LQOrgID;
        if (r.PrintTempParent != null) t.PrintTempParent = r.PrintTempParent;
        if (r.t_mpf_UPSell.HasValue && r.t_mpf_UPSell.Value >= 0) t.t_mpf_UPSell = r.t_mpf_UPSell.Value;
        if (r.FlagUsed != null) t.FlagUsed = NormFlag(r.FlagUsed, t.FlagUsed ?? "0");
        if (r.DVSDNNTName != null) t.DVSDNNTName = r.DVSDNNTName;
        if (r.LastUsedDTimeUTC != null) t.LastUsedDTimeUTC = r.LastUsedDTimeUTC;
        if (r.TemBody != null) t.TemBody = r.TemBody;
        if (r.FilePathLocal != null) t.FilePathLocal = r.FilePathLocal;

        t.LUBy = actor;
        t.LUDTimeUTC = now;
        t.LogLUBy = actor;
        t.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(t);
    }

    // Port 1:1 Temp_PrintTemp_ApprovedX (Biz/Temp.cs:3257-3315): chỉ duyệt khi đang PENDING
    public async Task<BizResult<TempPrintTemp>> ApprovePrintTempAsync(int id, string? remark, string actor = "api")
    {
        var t = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null)
            return BizResult<TempPrintTemp>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy mẫu tem.");
        if (!string.Equals(t.PrintTempStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Chỉ được duyệt mẫu tem ở trạng thái PENDING (hiện tại: {t.PrintTempStatus})!");

        var now = NowUtc();
        t.PrintTempStatus = "APPROVE";
        t.ApprBy = actor;
        t.ApprDTimeUTC = now;
        if (!string.IsNullOrWhiteSpace(remark)) t.Remark = remark.Trim();
        t.LUBy = actor;
        t.LUDTimeUTC = now;
        t.LogLUBy = actor;
        t.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(t);
    }

    // Port 1:1 Temp_PrintTemp_CancelX (Biz/Temp.cs:3619-3680): chỉ hủy khi đang APPROVE
    public async Task<BizResult<TempPrintTemp>> CancelPrintTempAsync(int id, string? remark, string actor = "api")
    {
        var t = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null)
            return BizResult<TempPrintTemp>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy mẫu tem.");
        if (!string.Equals(t.PrintTempStatus, "APPROVE", StringComparison.OrdinalIgnoreCase))
            return BizResult<TempPrintTemp>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Chỉ được hủy mẫu tem đã duyệt APPROVE (hiện tại: {t.PrintTempStatus})!");

        var now = NowUtc();
        t.PrintTempStatus = "CANCEL";
        t.CancelBy = actor;
        t.CancelDTimeUTC = now;
        if (!string.IsNullOrWhiteSpace(remark)) t.Remark = remark.Trim();
        t.LUBy = actor;
        t.LUDTimeUTC = now;
        t.LogLUBy = actor;
        t.LogLUDTimeUTC = now;

        await db.SaveChangesAsync();
        return BizResult<TempPrintTemp>.Success(t);
    }

    // Port 1:1 Temp_PrintTemp_SaveX delete guard (Biz/Temp.cs:2321-2332): chặn xóa khi FlagUsed=="1" (đã sinh tem Inv_GenTimes)
    public async Task<BizResult<bool>> DeletePrintTempAsync(int id)
    {
        var t = await db.PrintTemps.FirstOrDefaultAsync(x => x.Id == id);
        if (t == null)
            return BizResult<bool>.Missing("ErridInBrand.Temp_PrintTemp_CheckDB_PrintTempNotFound", "Không tìm thấy mẫu tem.");
        if (t.FlagUsed == "1")
            return BizResult<bool>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_PrintTempCode_ExistInv_GenTimesTbl", $"Mẫu tem '{t.PrintTempCode}' đã được sử dụng sinh tem (Inv_GenTimes), không được xóa!");
        if (string.Equals(t.PrintTempStatus, "APPROVE", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("ErridInBrand.Temp_PrintTemp_SaveX_StatusNotMatched", $"Mẫu tem '{t.PrintTempCode}' đang ở trạng thái APPROVE, không được xóa!");

        db.PrintTemps.Remove(t);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (3/4): InvF_InventoryOut Master (BindDataInFInventoryOut.cshtml)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<InvFInventoryOut>> CreateInventoryOutAsync(InvFInventoryOut input, string actor = "api")
    {
        var invNo = (input.IF_InvOutNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Số phiếu xuất kho (IF_InvOutNo) không được trống!");
        if (string.IsNullOrWhiteSpace(input.InvCodeOut))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvCodeActualNotFound", "Mã kho xuất (InvCodeOut) không được trống!");
        if (input.TotalValOut < 0 || input.TotalValOutDesc < 0 || input.TotalValOutDesc > input.TotalValOut)
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", "Tổng tiền xuất không được âm và giảm giá không vượt tổng tiền!");

        if (await db.InventoryOuts.AnyAsync(x => EF.Functions.Like(x.IF_InvOutNo, invNo)))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", $"Số phiếu xuất kho '{invNo}' đã tồn tại!");

        // Auto-enrich tên khách hàng từ Mst_Customer
        if (!string.IsNullOrWhiteSpace(input.CustomerCode))
        {
            var cust = await db.Customers.FirstOrDefaultAsync(c =>
                EF.Functions.Like(c.CustomerCode, input.CustomerCode.Trim()) || EF.Functions.Like(c.CustomerCodeSys, input.CustomerCode.Trim()));
            if (cust != null)
            {
                input.mct_CustomerCode = cust.CustomerCode;
                input.mct_CustomerCodeSys = cust.CustomerCodeSys;
                if (string.IsNullOrWhiteSpace(input.mct_CustomerName)) input.mct_CustomerName = cust.CustomerName;
            }
        }

        var now = NowUtc();
        input.IF_InvOutNo = invNo;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.InvCodeOut = input.InvCodeOut.Trim();
        input.mii_InvCode ??= input.InvCodeOut;
        input.miot_InvOutType ??= input.InvOutType;
        input.TotalValOutAfterDesc = input.TotalValOut - input.TotalValOutDesc;
        input.IF_InvOutStatus = "PENDING";
        input.FlagCallInBrand = NormFlag(input.FlagCallInBrand, "0");
        input.FlagNotify = NormFlag(input.FlagNotify, "0");
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? now : input.CreateDTimeUTC;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.InventoryOuts.Add(input);
        _audit.AddEntry(
            "InvFInventoryOut",
            input.IF_InvOutNo,
            $"Phiếu xuất kho {input.IF_InvOutNo} · {input.InvCodeOut}",
            "CREATE",
            actor,
            null,
            SnapshotInvOut(input),
            reason: $"Khởi tạo phiếu xuất kho {input.IF_InvOutNo}");
        await db.SaveChangesAsync();
        await SyncMasterInventoryOutTotalsAsync(invNo);
        return BizResult<InvFInventoryOut>.Success(input);
    }

    public async Task<BizResult<InvFInventoryOut>> UpdateInventoryOutAsync(int id, InventoryOutPatch r, string actor = "api")
    {
        var item = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryOut>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Không tìm thấy phiếu xuất kho.");
        if (!string.Equals(item.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất {item.IF_InvOutNo} đang ở trạng thái {item.IF_InvOutStatus}, chỉ được sửa phiếu PENDING!");

        var nextTotal = r.TotalValOut ?? item.TotalValOut;
        var nextDesc = r.TotalValOutDesc ?? item.TotalValOutDesc;
        if (nextTotal < 0 || nextDesc < 0 || nextDesc > nextTotal)
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", "Tổng tiền xuất không được âm và giảm giá không vượt tổng tiền!");

        var before = SnapshotInvOut(item);
        var now = NowUtc();
        if (r.InvOutType != null) { item.InvOutType = r.InvOutType; item.miot_InvOutType = r.InvOutType; }
        if (r.miot_InvOutTypeName != null) item.miot_InvOutTypeName = r.miot_InvOutTypeName;
        if (!string.IsNullOrWhiteSpace(r.InvCodeOut)) { item.InvCodeOut = r.InvCodeOut.Trim(); item.mii_InvCode = item.InvCodeOut; }
        if (r.mii_InvName != null) item.mii_InvName = r.mii_InvName;
        if (r.IF_InvAudNo != null) item.IF_InvAudNo = r.IF_InvAudNo;
        if (r.CustomerCode != null) item.CustomerCode = r.CustomerCode;
        if (r.mct_CustomerName != null) item.mct_CustomerName = r.mct_CustomerName;
        if (r.OrderNoSys != null) item.OrderNoSys = r.OrderNoSys;
        if (r.OrderNo != null) item.OrderNo = r.OrderNo;
        if (r.OrderType != null) item.OrderType = r.OrderType;
        if (r.RefNoSys != null) item.RefNoSys = r.RefNoSys;
        if (r.RefNo != null) item.RefNo = r.RefNo;
        if (r.RefType != null) item.RefType = r.RefType;
        if (r.UseReceive != null) item.UseReceive = r.UseReceive;
        item.TotalValOut = nextTotal;
        item.TotalValOutDesc = nextDesc;
        item.TotalValOutAfterDesc = nextTotal - nextDesc;
        if (r.ProfileStatus != null) item.ProfileStatus = r.ProfileStatus;
        if (r.Remark != null) item.Remark = r.Remark;
        if (r.InvFCFOutCode01 != null) item.InvFCFOutCode01 = r.InvFCFOutCode01;
        if (r.InvFCFOutCode02 != null) item.InvFCFOutCode02 = r.InvFCFOutCode02;
        if (r.InvFCFOutCode03 != null) item.InvFCFOutCode03 = r.InvFCFOutCode03;
        if (r.InvFCFOutCode04 != null) item.InvFCFOutCode04 = r.InvFCFOutCode04;
        if (r.InvFCFOutCode05 != null) item.InvFCFOutCode05 = r.InvFCFOutCode05;
        if (r.InvFCFOutCode06 != null) item.InvFCFOutCode06 = r.InvFCFOutCode06;
        if (r.InvFCFOutCode07 != null) item.InvFCFOutCode07 = r.InvFCFOutCode07;
        if (r.InvFCFOutCode08 != null) item.InvFCFOutCode08 = r.InvFCFOutCode08;
        if (r.InvFCFOutCode09 != null) item.InvFCFOutCode09 = r.InvFCFOutCode09;
        if (r.InvFCFOutCode10 != null) item.InvFCFOutCode10 = r.InvFCFOutCode10;
        if (r.IF_InvOutNo_Root != null) item.IF_InvOutNo_Root = r.IF_InvOutNo_Root;
        if (r.FlagCallInBrand != null) item.FlagCallInBrand = NormFlag(r.FlagCallInBrand, "0");
        if (r.FlagNotify != null) item.FlagNotify = NormFlag(r.FlagNotify, "0");
        if (r.ShippingCustomerCode != null) item.ShippingCustomerCode = r.ShippingCustomerCode;
        if (r.ShippingAreaCode != null) item.ShippingAreaCode = r.ShippingAreaCode;
        if (r.AreaCode != null) item.AreaCode = r.AreaCode;

        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;

        _audit.AddEntry(
            "InvFInventoryOut",
            item.IF_InvOutNo,
            $"Phiếu xuất kho {item.IF_InvOutNo} · {item.InvCodeOut}",
            "UPDATE",
            actor,
            before,
            SnapshotInvOut(item),
            reason: $"Cập nhật phiếu xuất kho {item.IF_InvOutNo}");

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOut>.Success(item);
    }

    /// <summary>Duyệt phiếu xuất master → side-effect duyệt đồng bộ toàn bộ InvFInventoryOutDtls + trừ tồn QtyInv/QtyTotalOK.</summary>
    public async Task<BizResult<InvFInventoryOut>> ApproveInventoryOutAsync(int id, string? remark, string actor = "api")
    {
        var item = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryOut>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Không tìm thấy phiếu xuất kho.");
        if (!string.Equals(item.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {item.IF_InvOutNo} không hợp lệ.! (hiện tại: {item.IF_InvOutStatus})");

        var dtls = await db.InventoryOutDtls.Where(d => EF.Functions.Like(d.IF_InvOutNo, item.IF_InvOutNo)).ToListAsync();
        foreach (var d in dtls)
        {
            if (d.QtyInv > 0 && d.Qty > d.QtyInv)
                return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidValues", $"Chi tiết '{d.ProductCode}' vượt tồn kho ({d.Qty} > {d.QtyInv})!");
        }

        var before = SnapshotInvOut(item);
        var now = NowUtc();
        item.IF_InvOutStatus = "APPROVE";
        item.ApprBy = actor;
        item.ApprDTimeUTC = now;
        if (!string.IsNullOrWhiteSpace(remark)) item.Remark = remark.Trim();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;

        // Side-effect đồng bộ chi tiết xuất kho + trừ tồn kho thực trên Product.QtyEffSt
        foreach (var d in dtls.Where(x => string.Equals(x.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
        {
            d.IF_InvOutStatusDtl = "APPROVE";
            d.QtyInv = Math.Max(0, d.QtyInv - d.Qty);
            d.QtyTotalOK = Math.Max(0, d.QtyTotalOK - d.Qty);
            d.LogLUBy = actor;
            d.LogLUDTimeUTC = now;
            var prd = await db.Products.FirstOrDefaultAsync(p => p.ProductCode == d.ProductCode || p.Code == d.ProductCode || p.ProductCodeUser == d.ProductCode);
            if (prd != null && prd.QtyEffSt >= d.Qty)
                prd.QtyEffSt -= d.Qty;
        }
        if (dtls.Count > 0)
        {
            item.TotalValOut = dtls.Sum(x => x.ValOut);
            item.TotalValOutDesc = dtls.Sum(x => x.ValOutDesc);
            item.TotalValOutAfterDesc = dtls.Sum(x => x.ValOutAfterDesc);
        }

        _audit.AddEntry(
            "InvFInventoryOut",
            item.IF_InvOutNo,
            $"Phiếu xuất kho {item.IF_InvOutNo} · {item.InvCodeOut}",
            "APPROVE",
            actor,
            before,
            SnapshotInvOut(item),
            reason: string.IsNullOrWhiteSpace(remark) ? $"Phê duyệt xuất kho {item.IF_InvOutNo}" : remark.Trim());

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOut>.Success(item);
    }

    public async Task<BizResult<InvFInventoryOut>> CancelInventoryOutAsync(int id, string? remark, string actor = "api")
    {
        var item = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryOut>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Không tìm thấy phiếu xuất kho.");
        if (!string.Equals(item.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryOut>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Trạng thái phiếu xuất {item.IF_InvOutNo} không hợp lệ.! (hiện tại: {item.IF_InvOutStatus})");

        var before = SnapshotInvOut(item);
        var now = NowUtc();
        item.IF_InvOutStatus = "CANCEL";
        if (!string.IsNullOrWhiteSpace(remark)) item.Remark = remark.Trim();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;

        var dtls = await db.InventoryOutDtls.Where(d => EF.Functions.Like(d.IF_InvOutNo, item.IF_InvOutNo)).ToListAsync();
        foreach (var d in dtls.Where(x => string.Equals(x.IF_InvOutStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
        {
            d.IF_InvOutStatusDtl = "CANCEL";
            d.LogLUBy = actor;
            d.LogLUDTimeUTC = now;
        }

        _audit.AddEntry(
            "InvFInventoryOut",
            item.IF_InvOutNo,
            $"Phiếu xuất kho {item.IF_InvOutNo} · {item.InvCodeOut}",
            "CANCEL",
            actor,
            before,
            SnapshotInvOut(item),
            reason: string.IsNullOrWhiteSpace(remark) ? $"Hủy phiếu xuất kho {item.IF_InvOutNo}" : remark.Trim());

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryOut>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInventoryOutAsync(int id)
    {
        var item = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Không tìm thấy phiếu xuất kho.");
        if (!string.Equals(item.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Không thể xóa phiếu xuất {item.IF_InvOutNo} đang ở trạng thái {item.IF_InvOutStatus}!");

        var dtls = await db.InventoryOutDtls.Where(d => EF.Functions.Like(d.IF_InvOutNo, item.IF_InvOutNo)).ToListAsync();
        if (dtls.Count > 0) db.InventoryOutDtls.RemoveRange(dtls);
        db.InventoryOuts.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 2 (4/4): InvF_InventoryIn Master (BindDataInvF_InventoryIn.cshtml)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<InvFInventoryIn>> CreateInventoryInAsync(InvFInventoryIn input, string actor = "api")
    {
        var invNo = (input.IF_InvInNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidIF_InvInNo", "Số phiếu nhập kho (IF_InvInNo) không được trống!");
        if (string.IsNullOrWhiteSpace(input.InvCodeIn))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInDtlTbl_InvCodeActualFlagActiveNotMath", "Mã kho nhập (InvCodeIn) không được trống!");
        if (input.TotalValIn < 0 || input.TotalValInDesc < 0 || input.TotalValInDesc > input.TotalValIn)
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidValues", "Tổng tiền nhập không được âm và giảm giá không vượt tổng tiền!");

        if (await db.InventoryIns.AnyAsync(x => EF.Functions.Like(x.IF_InvInNo, invNo)))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidIF_InvInNo", $"Số phiếu nhập kho '{invNo}' đã tồn tại!");

        if (!string.IsNullOrWhiteSpace(input.CustomerCode))
        {
            var cust = await db.Customers.FirstOrDefaultAsync(c =>
                EF.Functions.Like(c.CustomerCode, input.CustomerCode.Trim()) || EF.Functions.Like(c.CustomerCodeSys, input.CustomerCode.Trim()));
            if (cust != null)
            {
                input.mct_CustomerCode = cust.CustomerCode;
                input.mct_CustomerCodeSys = cust.CustomerCodeSys;
                if (string.IsNullOrWhiteSpace(input.mct_CustomerName)) input.mct_CustomerName = cust.CustomerName;
            }
        }

        var now = NowUtc();
        input.IF_InvInNo = invNo;
        input.IF_InvInNo_User = string.IsNullOrWhiteSpace(input.IF_InvInNo_User) ? invNo : input.IF_InvInNo_User.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.InvCodeIn = input.InvCodeIn.Trim();
        input.mii_InvCode ??= input.InvCodeIn;
        input.miit_InvInType ??= input.InvInType;
        input.InvInDTime = string.IsNullOrWhiteSpace(input.InvInDTime) ? now : input.InvInDTime;
        input.TotalValInAfterDesc = input.TotalValIn - input.TotalValInDesc;
        input.FlagQR = NormFlag(input.FlagQR, "0");
        input.IF_InvInStatus = "PENDING";
        input.CreateBy = string.IsNullOrWhiteSpace(input.CreateBy) ? actor : input.CreateBy;
        input.CreateDTime = string.IsNullOrWhiteSpace(input.CreateDTime) ? now : input.CreateDTime;
        input.CreateDTimeUTC = string.IsNullOrWhiteSpace(input.CreateDTimeUTC) ? input.CreateDTime : input.CreateDTimeUTC;
        input.su_UserCode_Create ??= input.CreateBy;
        input.LUBy = actor;
        input.LUDTime = now;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTime = now;
        input.LogLUDTimeUTC = now;

        db.InventoryIns.Add(input);
        _audit.AddEntry(
            "InvFInventoryIn",
            input.IF_InvInNo,
            $"Phiếu nhập kho {input.IF_InvInNo} · {input.InvCodeIn}",
            "CREATE",
            actor,
            null,
            SnapshotInvIn(input),
            reason: $"Khởi tạo phiếu nhập kho {input.IF_InvInNo}");
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryIn>.Success(input);
    }

    public async Task<BizResult<InvFInventoryIn>> UpdateInventoryInAsync(int id, InventoryInPatch r, string actor = "api")
    {
        var item = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryIn>.Missing("ErridInBrand.InvF_InventoryIn_SaveX_InvalidIF_InvInNo", "Không tìm thấy phiếu nhập kho.");
        if (!string.Equals(item.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Phiếu nhập {item.IF_InvInNo} đang ở trạng thái {item.IF_InvInStatus}, chỉ được sửa phiếu PENDING!");

        var nextTotal = r.TotalValIn ?? item.TotalValIn;
        var nextDesc = r.TotalValInDesc ?? item.TotalValInDesc;
        if (nextTotal < 0 || nextDesc < 0 || nextDesc > nextTotal)
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidValues", "Tổng tiền nhập không được âm và giảm giá không vượt tổng tiền!");

        var before = SnapshotInvIn(item);
        var now = NowUtc();
        if (r.IF_InvInNo_User != null) item.IF_InvInNo_User = r.IF_InvInNo_User;
        if (r.InvInType != null) { item.InvInType = r.InvInType; item.miit_InvInType = r.InvInType; }
        if (r.miit_InvInTypeName != null) item.miit_InvInTypeName = r.miit_InvInTypeName;
        if (!string.IsNullOrWhiteSpace(r.InvCodeIn)) { item.InvCodeIn = r.InvCodeIn.Trim(); item.mii_InvCode = item.InvCodeIn; }
        if (r.mii_InvName != null) item.mii_InvName = r.mii_InvName;
        if (r.InvInDTime != null) item.InvInDTime = r.InvInDTime;
        if (r.IF_InvAudNo != null) item.IF_InvAudNo = r.IF_InvAudNo;
        if (r.CustomerCode != null) item.CustomerCode = r.CustomerCode;
        if (r.mct_CustomerName != null) item.mct_CustomerName = r.mct_CustomerName;
        if (r.AreaCode != null) item.AreaCode = r.AreaCode;
        if (r.InvoiceNo != null) item.InvoiceNo = r.InvoiceNo;
        if (r.OrderNoSys != null) item.OrderNoSys = r.OrderNoSys;
        if (r.OrderNo != null) item.OrderNo = r.OrderNo;
        if (r.OrderType != null) item.OrderType = r.OrderType;
        if (r.RefNoSys != null) item.RefNoSys = r.RefNoSys;
        if (r.RefNo != null) item.RefNo = r.RefNo;
        if (r.RefType != null) item.RefType = r.RefType;
        if (r.UserDeliver != null) item.UserDeliver = r.UserDeliver;
        item.TotalValIn = nextTotal;
        item.TotalValInDesc = nextDesc;
        item.TotalValInAfterDesc = nextTotal - nextDesc;
        if (r.FlagQR != null) item.FlagQR = NormFlag(r.FlagQR, "0");
        if (r.Remark != null) item.Remark = r.Remark;
        if (r.InfoJson != null) item.InfoJson = r.InfoJson;
        if (r.InvFCFInCode01 != null) item.InvFCFInCode01 = r.InvFCFInCode01;
        if (r.InvFCFInCode02 != null) item.InvFCFInCode02 = r.InvFCFInCode02;
        if (r.InvFCFInCode03 != null) item.InvFCFInCode03 = r.InvFCFInCode03;
        if (r.InvFCFInCode04 != null) item.InvFCFInCode04 = r.InvFCFInCode04;
        if (r.InvFCFInCode05 != null) item.InvFCFInCode05 = r.InvFCFInCode05;
        if (r.InvFCFInCode06 != null) item.InvFCFInCode06 = r.InvFCFInCode06;
        if (r.InvFCFInCode07 != null) item.InvFCFInCode07 = r.InvFCFInCode07;
        if (r.InvFCFInCode08 != null) item.InvFCFInCode08 = r.InvFCFInCode08;
        if (r.InvFCFInCode09 != null) item.InvFCFInCode09 = r.InvFCFInCode09;
        if (r.InvFCFInCode10 != null) item.InvFCFInCode10 = r.InvFCFInCode10;

        item.LUBy = actor;
        item.LUDTime = now;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTime = now;
        item.LogLUDTimeUTC = now;
        AppendInventoryInAuditLog(item, "UPDATED", "Cập nhật thông tin phiếu nhập", $"Chỉnh sửa thông tin phiếu {item.IF_InvInNo} (Kho: {item.InvCodeIn}).", actor, now);
        _audit.AddEntry(
            "InvFInventoryIn",
            item.IF_InvInNo,
            $"Phiếu nhập kho {item.IF_InvInNo} · {item.InvCodeIn}",
            "UPDATE",
            actor,
            before,
            SnapshotInvIn(item),
            reason: $"Cập nhật thông tin phiếu {item.IF_InvInNo}");

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryIn>.Success(item);
    }

    public async Task<BizResult<InvFInventoryIn>> ApproveInventoryInAsync(int id, string? remark, string actor = "api")
    {
        var item = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryIn>.Missing("ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound", "Không tìm thấy phiếu nhập kho.");
        if (!string.Equals(item.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Trạng thái phiếu nhập {item.IF_InvInNo} không hợp lệ.! (hiện tại: {item.IF_InvInStatus})");

        var before = SnapshotInvIn(item);
        var now = NowUtc();
        item.IF_InvInStatus = "APPROVE";
        item.ApprBy = actor;
        item.ApprDTime = now;
        item.ApprDTimeUTC = now;
        if (!string.IsNullOrWhiteSpace(remark)) item.Remark = remark.Trim();
        item.LUBy = actor;
        item.LUDTime = now;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTime = now;
        item.LogLUDTimeUTC = now;

        var dtls = await db.InventoryInDtls.Where(d => d.IF_InvInNo == item.IF_InvInNo).ToListAsync();
        foreach (var d in dtls.Where(x => string.Equals(x.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
        {
            d.IF_InvInStatusDtl = "APPROVE";
            d.LogLUBy = actor;
            d.LogLUDTime = now;
            d.LogLUDTimeUTC = now;
        }
        AppendInventoryInAuditLog(item, "APPROVED", "Phê duyệt phiếu nhập kho", string.IsNullOrWhiteSpace(remark) ? $"Đã duyệt phiếu {item.IF_InvInNo} ({dtls.Count} dòng SP)." : remark.Trim(), actor, now);
        _audit.AddEntry(
            "InvFInventoryIn",
            item.IF_InvInNo,
            $"Phiếu nhập kho {item.IF_InvInNo} · {item.InvCodeIn}",
            "APPROVE",
            actor,
            before,
            SnapshotInvIn(item),
            reason: string.IsNullOrWhiteSpace(remark) ? $"Phê duyệt phiếu nhập {item.IF_InvInNo}" : remark.Trim());

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryIn>.Success(item);
    }

    public async Task<BizResult<InvFInventoryIn>> CancelInventoryInAsync(int id, string? remark, string actor = "api")
    {
        var item = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryIn>.Missing("ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound", "Không tìm thấy phiếu nhập kho.");
        if (!string.Equals(item.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryIn>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Trạng thái phiếu nhập {item.IF_InvInNo} không hợp lệ.! (hiện tại: {item.IF_InvInStatus})");

        var before = SnapshotInvIn(item);
        var now = NowUtc();
        item.IF_InvInStatus = "CANCEL";
        item.CancelBy = actor;
        item.CancelDTime = now;
        if (!string.IsNullOrWhiteSpace(remark)) item.Remark = remark.Trim();
        item.LUBy = actor;
        item.LUDTime = now;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTime = now;
        item.LogLUDTimeUTC = now;

        var dtls = await db.InventoryInDtls.Where(d => d.IF_InvInNo == item.IF_InvInNo).ToListAsync();
        foreach (var d in dtls.Where(x => string.Equals(x.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
        {
            d.IF_InvInStatusDtl = "CANCEL";
            d.LogLUBy = actor;
            d.LogLUDTime = now;
            d.LogLUDTimeUTC = now;
        }
        AppendInventoryInAuditLog(item, "CANCELLED", "Hủy phiếu nhập kho", string.IsNullOrWhiteSpace(remark) ? $"Đã hủy phiếu {item.IF_InvInNo}." : remark.Trim(), actor, now);
        _audit.AddEntry(
            "InvFInventoryIn",
            item.IF_InvInNo,
            $"Phiếu nhập kho {item.IF_InvInNo} · {item.InvCodeIn}",
            "CANCEL",
            actor,
            before,
            SnapshotInvIn(item),
            reason: string.IsNullOrWhiteSpace(remark) ? $"Hủy phiếu nhập {item.IF_InvInNo}" : remark.Trim());

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryIn>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInventoryInAsync(int id)
    {
        var item = await db.InventoryIns.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.InvF_InventoryIn_ApprX_InventoryInTblNotFound", "Không tìm thấy phiếu nhập kho.");
        if (!string.Equals(item.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvalidStatus", $"Không thể xóa phiếu nhập {item.IF_InvInNo} đang ở trạng thái {item.IF_InvInStatus}!");

        db.InventoryIns.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (1/6): TrademarkProtection — Inv_GenTimes (32 cột)
    // ═════════════════════════════════════════════════════════════════════════

    private static readonly Regex MstRx = new(@"^\d{10}(-\d{3})?$", RegexOptions.Compiled);
    private static readonly HashSet<string> ValidQrTypes = new(StringComparer.OrdinalIgnoreCase)
        { "PRODID", "BOX", "CARTON" };

    public async Task<TrademarkLicenseSummary> GetTrademarkLicenseSummaryAsync()
    {
        var licenseSum = await db.MstNNTs.AsNoTracking().SumAsync(x => (int?)x.QtyLicense) ?? 0;
        var totalQty = licenseSum > 0 ? licenseSum : 10000;
        var issued = await db.GenTimes.AsNoTracking().SumAsync(x => (int?)x.Qty) ?? 0;
        var usedVerified = await db.InventoryVerifiedIDs.AsNoTracking().CountAsync(x => x.WarrantyDateStart != null && x.WarrantyDateStart != "");
        var usedStamps = await db.Stamps.AsNoTracking().CountAsync(x => x.Status == StampStatus.Activated);
        var used = usedVerified + usedStamps;
        var remain = Math.Max(0, totalQty - issued);
        return new TrademarkLicenseSummary(totalQty, issued, used, remain);
    }

    public async Task<BizResult<InvGenTimes>> CreateGenTimesAsync(InvGenTimes input, string actor = "api")
    {
        if (input.Qty <= 0)
            return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_InvalidQty", "Số lượng tem phát hành phải lớn hơn 0.");

        var summary = await GetTrademarkLicenseSummaryAsync();
        if (input.Qty > summary.RemainingQty)
            return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_ExceedLicenseQuota",
                $"Số lượng ({input.Qty}) vượt quá số tem license còn lại ({summary.RemainingQty}).");

        var qrType = string.IsNullOrWhiteSpace(input.QRType) ? "PRODID" : input.QRType.Trim().ToUpperInvariant();
        if (!ValidQrTypes.Contains(qrType))
            return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_InvalidQRType", "Loại tem (QRType) phải là PRODID, BOX hoặc CARTON.");

        var flagMap = NormFlag(input.FlagMap, "0");
        var flagPin = NormFlag(input.FlagPIN, "0");

        if (flagMap == "1")
        {
            var prodKey = (input.ProductCode ?? "").Trim();
            if (string.IsNullOrWhiteSpace(prodKey))
                return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_ProductRequired", "Khi ghép thông tin xác thực phải nhập Mã sản phẩm!");
            var prd = await db.Products.FirstOrDefaultAsync(p =>
                p.Code == prodKey || p.ProductCode == prodKey || p.ProductCodeUser == prodKey);
            if (prd == null)
                return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_ProductNotFound", "Mã sản phẩm không tồn tại!");
            input.ProductCode = prd.ProductCode ?? prd.Code;
            input.ProductName = string.IsNullOrWhiteSpace(input.ProductName) ? (prd.ProductName ?? prd.Name) : input.ProductName.Trim();
        }

        var now = NowUtc();
        if (!string.IsNullOrWhiteSpace(input.PrintTempCode))
        {
            var tplCode = input.PrintTempCode.Trim();
            var tpl = await db.PrintTemps.FirstOrDefaultAsync(t => t.PrintTempCode == tplCode);
            if (tpl != null)
            {
                input.PrintTempCode = tpl.PrintTempCode;
                if (string.IsNullOrWhiteSpace(input.PrintTempBody)) input.PrintTempBody = tpl.PrintTempBody;
                if (string.IsNullOrWhiteSpace(input.NNTName)) input.NNTName = tpl.NNTName;
                if (string.IsNullOrWhiteSpace(input.LogoFilePath)) input.LogoFilePath = tpl.LogoFilePath;
                if (string.IsNullOrWhiteSpace(input.BackgroundFilePath)) input.BackgroundFilePath = tpl.BackgroundFilePath;
                tpl.FlagUsed = "1";
                tpl.LastUsedDTimeUTC = now;
            }
        }

        var genNo = string.IsNullOrWhiteSpace(input.GenTimesNo)
            ? $"GT{DateTime.UtcNow:yyyyMMdd}{await db.GenTimes.CountAsync() + 1:D4}"
            : input.GenTimesNo.Trim();
        if (await db.GenTimes.AnyAsync(x => x.GenTimesNo == genNo))
            return BizResult<InvGenTimes>.Bad("ErridInBrand.Inv_GenTimes_DuplicateNo", $"Số đợt sinh tem '{genNo}' đã tồn tại.");

        input.GenTimesNo = genNo;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.QRType = qrType;
        input.FlagMap = flagMap;
        input.FlagPIN = flagPin;
        input.QtyPrintStart = summary.TotalQtyIssued + 1;
        input.QtyPrintEnd = summary.TotalQtyIssued + input.Qty;
        input.QtyPrintTotal = input.Qty;
        input.QtyPrintedTotal = input.Qty;
        input.QtyPrintRemain = 0;
        input.CreateBy = actor;
        input.CreateDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.GenTimes.Add(input);

        if (flagMap == "1" && !string.IsNullOrWhiteSpace(input.ProductCode))
        {
            var batchCount = Math.Min(input.Qty, 20);
            var existingCnt = await db.InventoryVerifiedIDs.CountAsync();
            for (int k = 1; k <= batchCount; k++)
            {
                var idNo = $"ID{DateTime.UtcNow:yyyyMMdd}{existingCnt + k:D6}";
                if (await db.InventoryVerifiedIDs.AnyAsync(x => x.IDNo == idNo)) continue;
                db.InventoryVerifiedIDs.Add(new InvInventoryVerifiedID
                {
                    IDNo = idNo,
                    PIN = flagPin == "1" ? $"{Random.Shared.Next(100000, 999999)}" : null,
                    NetworkID = input.NetworkID,
                    OrgID = input.OrgID,
                    ProductCode = input.ProductCode,
                    mp_ProductCode = input.ProductCode,
                    mp_ProductName = input.ProductName,
                    ProductionLotNo = input.ProductionLotNo,
                    ProductionDate = input.ProductionDate,
                    ShiftInCode = input.ShiftInCode,
                    UserKCS = input.UserKCS,
                    FlagMap = "1",
                    FlagPIN = flagPin,
                    FlagUI = "1",
                    FlagShow = "1",
                    IDType = qrType == "BOX" ? "BOX" : "NORMAL",
                    StampCode = idNo,
                    StampType = qrType == "CARTON" ? "CAN" : qrType == "BOX" ? "BOX" : "ID",
                    MapIDDTimeUTC = now,
                    MapIDBy = actor,
                    CreateBy = actor,
                    CreateDTimeUTC = now,
                    LUBy = actor,
                    LUDTimeUTC = now,
                    LogLUBy = actor,
                    LogLUDTimeUTC = now
                });
            }
        }

        await db.SaveChangesAsync();
        return BizResult<InvGenTimes>.Success(input);
    }

    public async Task<BizResult<bool>> DeleteGenTimesAsync(int id)
    {
        var item = await db.GenTimes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Inv_GenTimes_NotFound", "Không tìm thấy đợt sinh tem.");
        db.GenTimes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (2/6): OS_PrdCenter_Mst_Spec — Mst_Spec (41 cột)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<OSPrdCenterMstSpec>> CreateMstSpecAsync(OSPrdCenterMstSpec input, string actor = "api")
    {
        var code = (input.SpecCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_SpecCodeRequired", "Mã hàng hóa (SpecCode) không được để trống!");

        var name = (input.SpecName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_SpecNameRequired", "Tên hàng hóa (SpecName) không được để trống!");

        if (input.msp_BuyPrice < 0 || input.msp_SellPrice < 0)
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_InvalidPrice", "Giá mua / giá bán không được âm.");

        if (await db.MstSpecs.AnyAsync(x => x.SpecCode == code))
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_Add_DuplicateSpecCode", $"Mã hàng hóa '{code}' đã tồn tại!");

        var now = NowUtc();
        input.SpecCode = code;
        input.SpecName = name;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagHasSerial = NormFlag(input.FlagHasSerial, "0");
        input.FlagHasLOT = NormFlag(input.FlagHasLOT, "0");
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagExist = NormFlag(input.FlagExist, "1");
        input.mst1_SpecType1 = input.SpecType1;
        input.mst2_SpecType2 = input.SpecType2;
        input.mm_ModelCode = input.ModelCode;
        input.msp_UnitCode = string.IsNullOrWhiteSpace(input.msp_UnitCode) ? input.DefaultUnitCode : input.msp_UnitCode;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.MstSpecs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpec>.Success(input);
    }

    public async Task<BizResult<OSPrdCenterMstSpec>> UpdateMstSpecAsync(int id, MstSpecPatch patch, string actor = "api")
    {
        var item = await db.MstSpecs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<OSPrdCenterMstSpec>.Missing("ErridInBrand.Mst_Spec_CheckDB_SpecNotFound", "Không tìm thấy hàng hóa thông số kỹ thuật.");

        if (patch.SpecName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.SpecName))
                return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_SpecNameRequired", "Tên hàng hóa (SpecName) không được để trống!");
            item.SpecName = patch.SpecName.Trim();
        }
        if (patch.msp_BuyPrice.HasValue && patch.msp_BuyPrice.Value < 0)
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_InvalidPrice", "Giá mua không được âm.");
        if (patch.msp_SellPrice.HasValue && patch.msp_SellPrice.Value < 0)
            return BizResult<OSPrdCenterMstSpec>.Bad("ErridInBrand.OS_PrdCenter_Mst_Spec_InvalidPrice", "Giá bán không được âm.");

        if (patch.OrgID != null) item.OrgID = patch.OrgID.Trim();
        if (patch.NetworkID != null) item.NetworkID = patch.NetworkID.Trim();
        if (patch.SpecDesc != null) item.SpecDesc = patch.SpecDesc;
        if (patch.ModelCode != null) { item.ModelCode = patch.ModelCode.Trim(); item.mm_ModelCode = item.ModelCode; }
        if (patch.SpecType1 != null) { item.SpecType1 = patch.SpecType1.Trim(); item.mst1_SpecType1 = item.SpecType1; }
        if (patch.SpecType2 != null) { item.SpecType2 = patch.SpecType2.Trim(); item.mst2_SpecType2 = item.SpecType2; }
        if (patch.Color != null) item.Color = patch.Color.Trim();
        if (patch.FlagHasSerial != null) item.FlagHasSerial = NormFlag(patch.FlagHasSerial, item.FlagHasSerial ?? "0");
        if (patch.FlagHasLOT != null) item.FlagHasLOT = NormFlag(patch.FlagHasLOT, item.FlagHasLOT ?? "0");
        if (patch.DefaultUnitCode != null) item.DefaultUnitCode = patch.DefaultUnitCode.Trim();
        if (patch.StandardUnitCode != null) item.StandardUnitCode = patch.StandardUnitCode.Trim();
        if (patch.NetworkSpecCode != null) item.NetworkSpecCode = patch.NetworkSpecCode.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark;
        if (patch.FlagActive != null) item.FlagActive = NormFlag(patch.FlagActive, item.FlagActive ?? "1");
        if (patch.CustomField1 != null) item.CustomField1 = patch.CustomField1;
        if (patch.CustomField2 != null) item.CustomField2 = patch.CustomField2;
        if (patch.CustomField3 != null) item.CustomField3 = patch.CustomField3;
        if (patch.CustomField4 != null) item.CustomField4 = patch.CustomField4;
        if (patch.CustomField5 != null) item.CustomField5 = patch.CustomField5;
        if (patch.CustomField6 != null) item.CustomField6 = patch.CustomField6;
        if (patch.CustomField7 != null) item.CustomField7 = patch.CustomField7;
        if (patch.CustomField8 != null) item.CustomField8 = patch.CustomField8;
        if (patch.CustomField9 != null) item.CustomField9 = patch.CustomField9;
        if (patch.CustomField10 != null) item.CustomField10 = patch.CustomField10;
        if (patch.mst1_SpecType1Name != null) item.mst1_SpecType1Name = patch.mst1_SpecType1Name;
        if (patch.mst2_SpecType2Name != null) item.mst2_SpecType2Name = patch.mst2_SpecType2Name;
        if (patch.mb_BrandCode != null) item.mb_BrandCode = patch.mb_BrandCode.Trim();
        if (patch.mb_BrandName != null) item.mb_BrandName = patch.mb_BrandName;
        if (patch.msp_UnitCode != null) item.msp_UnitCode = patch.msp_UnitCode.Trim();
        if (patch.msp_BuyPrice.HasValue) item.msp_BuyPrice = patch.msp_BuyPrice.Value;
        if (patch.msp_SellPrice.HasValue) item.msp_SellPrice = patch.msp_SellPrice.Value;
        if (patch.msp_UnitName != null) item.msp_UnitName = patch.msp_UnitName;

        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<OSPrdCenterMstSpec>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteMstSpecAsync(int id)
    {
        var item = await db.MstSpecs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Spec_CheckDB_SpecNotFound", "Không tìm thấy hàng hóa thông số kỹ thuật.");
        db.MstSpecs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (3/6 & 5/6): Mst_NNT (Update & Detail — 64 cột)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<MstNNT>> CreateMstNNTAsync(MstNNT input, string actor = "api")
    {
        var mst = (input.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mst) || !MstRx.IsMatch(mst))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidMST", "Mã số thuế (MST) bắt buộc gồm 10 chữ số (hoặc 10-3 chữ số chi nhánh)!");

        var fullName = (input.NNTFullName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(fullName))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidNNTFullName", "Tên doanh nghiệp / người nộp thuế (NNTFullName) không được trống!");

        if (!string.IsNullOrWhiteSpace(input.ContactEmail) && !EmailRx.IsMatch(input.ContactEmail.Trim()))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidEmail", "Email liên hệ (ContactEmail) không đúng định dạng!");

        foreach (var ph in new[] { input.NNTMobile, input.NNTPhone, input.ContactPhone })
            if (!string.IsNullOrWhiteSpace(ph) && !PhoneRx.IsMatch(ph.Trim()))
                return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidPhone", $"Số điện thoại '{ph}' không hợp lệ!");

        if (await db.MstNNTs.AnyAsync(x => x.MST == mst))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_DuplicateMST", $"Mã số thuế '{mst}' đã tồn tại trong hệ thống!");

        var now = NowUtc();
        input.MST = mst;
        input.NNTFullName = fullName;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? $"ORG-{mst}" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        input.CreateDTime = now;
        input.CreateBy = actor;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.MstNNTs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstNNT>.Success(input);
    }

    public async Task<BizResult<MstNNT>> UpdateMstNNTAsync(int id, MstNNTPatch patch, string actor = "api")
    {
        var item = await db.MstNNTs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstNNT>.Missing("ErridInBrand.Mst_NNT_NotFound", "Không tìm thấy đơn vị / người nộp thuế (Mst_NNT).");

        if (patch.NNTFullName != null)
        {
            if (string.IsNullOrWhiteSpace(patch.NNTFullName))
                return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidNNTFullName", "Tên doanh nghiệp (NNTFullName) không được để trống!");
            item.NNTFullName = patch.NNTFullName.Trim();
        }
        if (!string.IsNullOrWhiteSpace(patch.ContactEmail) && !EmailRx.IsMatch(patch.ContactEmail.Trim()))
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidEmail", "Email liên hệ (ContactEmail) không đúng định dạng!");
        foreach (var ph in new[] { patch.NNTMobile, patch.NNTPhone, patch.ContactPhone })
            if (!string.IsNullOrWhiteSpace(ph) && !PhoneRx.IsMatch(ph.Trim()))
                return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidPhone", $"Số điện thoại '{ph}' không hợp lệ!");
        if (patch.QtyLicense.HasValue && patch.QtyLicense.Value < 0)
            return BizResult<MstNNT>.Bad("ErridInBrand.Mst_NNT_InvalidQtyLicense", "Số lượng license không được âm.");

        if (patch.OrgID != null) item.OrgID = patch.OrgID.Trim();
        if (patch.MSTParent != null) item.MSTParent = patch.MSTParent.Trim();
        if (patch.ProvinceCode != null) { item.ProvinceCode = patch.ProvinceCode.Trim(); item.mp_ProvinceCode = item.ProvinceCode; }
        if (patch.mp_ProvinceName != null) item.mp_ProvinceName = patch.mp_ProvinceName;
        if (patch.DistrictCode != null) { item.DistrictCode = patch.DistrictCode.Trim(); item.md_DistrictCode = item.DistrictCode; }
        if (patch.md_DistrictName != null) item.md_DistrictName = patch.md_DistrictName;
        if (patch.DLCode != null) item.DLCode = patch.DLCode.Trim();
        if (patch.NNTAddress != null) item.NNTAddress = patch.NNTAddress.Trim();
        if (patch.NNTMobile != null) item.NNTMobile = patch.NNTMobile.Trim();
        if (patch.NNTPhone != null) item.NNTPhone = patch.NNTPhone.Trim();
        if (patch.NNTFax != null) item.NNTFax = patch.NNTFax.Trim();
        if (patch.PresentBy != null) item.PresentBy = patch.PresentBy.Trim();
        if (patch.BusinessRegNo != null) item.BusinessRegNo = patch.BusinessRegNo.Trim();
        if (patch.NNTPosition != null) item.NNTPosition = patch.NNTPosition.Trim();
        if (patch.PresentIDNo != null) item.PresentIDNo = patch.PresentIDNo.Trim();
        if (patch.PresentIDType != null) item.PresentIDType = patch.PresentIDType.Trim();
        if (patch.GovTaxID != null) { item.GovTaxID = patch.GovTaxID.Trim(); item.mgt_GovTaxID = item.GovTaxID; }
        if (patch.mgt_GovTaxName != null) item.mgt_GovTaxName = patch.mgt_GovTaxName;
        if (patch.ContactName != null) item.ContactName = patch.ContactName.Trim();
        if (patch.ContactPhone != null) item.ContactPhone = patch.ContactPhone.Trim();
        if (patch.ContactEmail != null) item.ContactEmail = patch.ContactEmail.Trim();
        if (patch.Website != null) item.Website = patch.Website.Trim();
        if (patch.CANumber != null) item.CANumber = patch.CANumber.Trim();
        if (patch.CAOrg != null) item.CAOrg = patch.CAOrg.Trim();
        if (patch.CAEffDTimeUTCStart != null) item.CAEffDTimeUTCStart = patch.CAEffDTimeUTCStart;
        if (patch.CAEffDTimeUTCEnd != null) item.CAEffDTimeUTCEnd = patch.CAEffDTimeUTCEnd;
        if (patch.PackageCode != null) item.PackageCode = patch.PackageCode.Trim();
        if (patch.AccNo != null) item.AccNo = patch.AccNo.Trim();
        if (patch.AccHolder != null) item.AccHolder = patch.AccHolder.Trim();
        if (patch.BankName != null) item.BankName = patch.BankName.Trim();
        if (patch.BizType != null) item.BizType = patch.BizType.Trim();
        if (patch.BizFieldCode != null) item.BizFieldCode = patch.BizFieldCode.Trim();
        if (patch.BizSizeCode != null) item.BizSizeCode = patch.BizSizeCode.Trim();
        if (patch.DealerType != null) item.DealerType = patch.DealerType.Trim();
        if (patch.RegisterStatus != null) item.RegisterStatus = patch.RegisterStatus.Trim();
        if (patch.TCTStatus != null) item.TCTStatus = patch.TCTStatus.Trim();
        if (patch.FlagActive != null) item.FlagActive = NormFlag(patch.FlagActive, item.FlagActive ?? "1");
        if (patch.Remark != null) item.Remark = patch.Remark;
        if (patch.DepartmentCode != null) item.DepartmentCode = patch.DepartmentCode.Trim();
        if (patch.DepartmentName != null) item.DepartmentName = patch.DepartmentName;
        if (patch.QtyLicense.HasValue) item.QtyLicense = patch.QtyLicense.Value;
        if (patch.LogoFilePath != null) item.LogoFilePath = patch.LogoFilePath;
        if (patch.LogoFilePathName != null) item.LogoFilePathName = patch.LogoFilePathName;
        if (patch.GLN != null) item.GLN = patch.GLN.Trim();
        if (patch.ma_AreaName != null) item.ma_AreaName = patch.ma_AreaName;
        if (patch.UserName != null) item.UserName = patch.UserName.Trim();
        if (patch.UserPassword != null) item.UserPassword = patch.UserPassword;
        if (patch.UserPasswordRepeat != null) item.UserPasswordRepeat = patch.UserPasswordRepeat;
        if (patch.CTSPath != null) item.CTSPath = patch.CTSPath.Trim();
        if (patch.CTSPwd != null) item.CTSPwd = patch.CTSPwd;
        if (patch.msio_OrderId != null) item.msio_OrderId = patch.msio_OrderId.Trim();
        if (patch.ipmio_Status != null) item.ipmio_Status = patch.ipmio_Status.Trim();
        if (patch.FunctionActionType != null) item.FunctionActionType = patch.FunctionActionType.Trim();

        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstNNT>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteMstNNTAsync(int id)
    {
        var item = await db.MstNNTs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_NNT_NotFound", "Không tìm thấy đơn vị / người nộp thuế.");
        db.MstNNTs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (4/6): Ord_OrderTemp/LoadPromotion — Prm_Promotion (37 cột)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<PrmPromotion>> CreatePromotionAsync(PrmPromotion input, string actor = "api")
    {
        var prmCode = (input.PRMCode ?? "").Trim();
        var prmName = (input.PRMName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prmCode) || string.IsNullOrWhiteSpace(prmName))
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_InvalidInput", "Mã chương trình (PRMCode) và Tên chương trình (PRMName) không được trống!");

        if (input.BudgetVal < 0)
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_InvalidBudget", "Ngân sách khuyến mãi không được âm.");

        if (!string.IsNullOrWhiteSpace(input.EffDTimeStart) && !string.IsNullOrWhiteSpace(input.EffDTimeEnd)
            && string.CompareOrdinal(input.EffDTimeStart.Trim(), input.EffDTimeEnd.Trim()) > 0)
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_InvalidDateRange", "Ngày bắt đầu hiệu lực phải nhỏ hơn hoặc bằng ngày kết thúc!");

        var codeSys = string.IsNullOrWhiteSpace(input.PRMCodeSys)
            ? $"PRMSYS.{DateTime.UtcNow:yyyyMMdd}.{await db.Promotions.CountAsync() + 1:D3}"
            : input.PRMCodeSys.Trim();
        if (await db.Promotions.AnyAsync(x => x.PRMCodeSys == codeSys))
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_DuplicateCode", $"Mã CTKM hệ thống '{codeSys}' đã tồn tại!");

        var now = NowUtc();
        input.PRMCodeSys = codeSys;
        input.PRMCode = prmCode;
        input.PRMName = prmName;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.PRMMainType = string.IsNullOrWhiteSpace(input.PRMMainType) ? "PRODUCT" : input.PRMMainType.Trim().ToUpperInvariant();
        input.PRMPrdType = string.IsNullOrWhiteSpace(input.PRMPrdType) ? "PRODUCTUPDCBYQTY" : input.PRMPrdType.Trim().ToUpperInvariant();
        input.FlagParallel = NormFlag(input.FlagParallel, "0");
        input.FlagMulti = NormFlag(input.FlagMulti, "1");
        input.FlagAllOrg = NormFlag(input.FlagAllOrg, "1");
        input.FlagShow = NormFlag(input.FlagShow, "1");
        input.PRMStatus = string.IsNullOrWhiteSpace(input.PRMStatus) ? "ACTIVE" : input.PRMStatus.Trim().ToUpperInvariant();
        input.CreateBy = actor;
        input.CreateDTimeUTC = now;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.Promotions.Add(input);
        await db.SaveChangesAsync();
        return BizResult<PrmPromotion>.Success(input);
    }

    public async Task<BizResult<PrmPromotion>> UpdatePromotionAsync(int id, PromotionPatch patch, string actor = "api")
    {
        var item = await db.Promotions.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<PrmPromotion>.Missing("ErridInBrand.Prm_Promotion_NotFound", "Không tìm thấy chương trình khuyến mãi.");

        if (patch.BudgetVal.HasValue && patch.BudgetVal.Value < 0)
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_InvalidBudget", "Ngân sách khuyến mãi không được âm.");

        var nextStart = patch.EffDTimeStart ?? item.EffDTimeStart;
        var nextEnd = patch.EffDTimeEnd ?? item.EffDTimeEnd;
        if (!string.IsNullOrWhiteSpace(nextStart) && !string.IsNullOrWhiteSpace(nextEnd)
            && string.CompareOrdinal(nextStart.Trim(), nextEnd.Trim()) > 0)
            return BizResult<PrmPromotion>.Bad("ErridInBrand.Prm_Promotion_InvalidDateRange", "Ngày bắt đầu hiệu lực phải nhỏ hơn hoặc bằng ngày kết thúc!");

        if (patch.PRMCode != null) item.PRMCode = patch.PRMCode.Trim();
        if (patch.PRMName != null && !string.IsNullOrWhiteSpace(patch.PRMName)) item.PRMName = patch.PRMName.Trim();
        if (patch.PRMMainType != null) item.PRMMainType = patch.PRMMainType.Trim().ToUpperInvariant();
        if (patch.PRMPrdType != null) item.PRMPrdType = patch.PRMPrdType.Trim().ToUpperInvariant();
        if (patch.BudgetVal.HasValue) item.BudgetVal = patch.BudgetVal.Value;
        if (patch.EffDTimeStart != null) item.EffDTimeStart = patch.EffDTimeStart.Trim();
        if (patch.EffDTimeEnd != null) item.EffDTimeEnd = patch.EffDTimeEnd.Trim();
        if (patch.FlagParallel != null) item.FlagParallel = NormFlag(patch.FlagParallel, item.FlagParallel ?? "0");
        if (patch.FlagMulti != null) item.FlagMulti = NormFlag(patch.FlagMulti, item.FlagMulti ?? "1");
        if (patch.FlagAllOrg != null) item.FlagAllOrg = NormFlag(patch.FlagAllOrg, item.FlagAllOrg ?? "1");
        if (patch.PRMStatus != null)
        {
            item.PRMStatus = patch.PRMStatus.Trim().ToUpperInvariant();
            if (item.PRMStatus == "INACTIVE") { item.InActiveBy = actor; item.InActiveDTimeUTC = NowUtc(); }
        }
        if (patch.FlagShow != null) item.FlagShow = NormFlag(patch.FlagShow, item.FlagShow ?? "1");
        if (patch.Remark != null) item.Remark = patch.Remark;
        if (patch.mprmmt_PRMMainTypeName != null) item.mprmmt_PRMMainTypeName = patch.mprmmt_PRMMainTypeName;
        if (patch.mprmpt_PRMPrmTypeName != null) item.mprmpt_PRMPrmTypeName = patch.mprmpt_PRMPrmTypeName;

        var now = NowUtc();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;
        await db.SaveChangesAsync();
        return BizResult<PrmPromotion>.Success(item);
    }

    public async Task<BizResult<bool>> DeletePromotionAsync(int id)
    {
        var item = await db.Promotions.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Prm_Promotion_NotFound", "Không tìm thấy chương trình khuyến mãi.");
        db.Promotions.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    public async Task<List<LoadedPromotionBundle>> LoadOrderPromotionsAsync(string? q, string? prmMainType, string? prmStatus, int orderQty = 1)
    {
        if (orderQty <= 0) orderQty = 1;
        var pq = db.Promotions.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var pat = $"%{q.Trim()}%";
            pq = pq.Where(x => EF.Functions.Like(x.PRMCode, pat)
                            || EF.Functions.Like(x.PRMCodeSys, pat)
                            || EF.Functions.Like(x.PRMName, pat));
        }
        if (!string.IsNullOrWhiteSpace(prmMainType))
            pq = pq.Where(x => x.PRMMainType != null && x.PRMMainType == prmMainType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(prmStatus))
            pq = pq.Where(x => x.PRMStatus != null && x.PRMStatus == prmStatus.Trim().ToUpperInvariant());

        var promos = await pq.OrderBy(x => x.PRMCodeSys).AsNoTracking().ToListAsync();
        var prmCodes = promos.Select(x => x.PRMCodeSys).ToList();
        var allLines = await db.PromotionProducts.AsNoTracking()
            .Where(x => prmCodes.Contains(x.PRMCodeSys))
            .OrderBy(x => x.Idx)
            .ThenBy(x => x.Id)
            .ToListAsync();

        var result = new List<LoadedPromotionBundle>();
        foreach (var prm in promos)
        {
            var lines = allLines.Where(l => string.Equals(l.PRMCodeSys, prm.PRMCodeSys, StringComparison.OrdinalIgnoreCase)).ToList();
            var calcLines = new List<LoadedPromotionLine>();
            foreach (var line in lines)
            {
                var netUnit = CalcPromotionNetUnitPrice(line);
                var discUnit = Math.Max(0, line.ValPrice - netUnit);
                var minQty = line.Qty > 0 ? line.Qty : 1m;
                var times = prm.FlagMulti == "1" ? Math.Floor(orderQty / minQty) : (orderQty >= minQty ? 1m : 0m);
                var totalDisc = discUnit * times;
                calcLines.Add(new LoadedPromotionLine(line, netUnit, discUnit, totalDisc));
            }
            var lbl = lines.Count == 0
                ? "Chưa gán sản phẩm"
                : $"{lines.Count} sản phẩm / nhóm hàng";
            result.Add(new LoadedPromotionBundle(prm, calcLines, lbl));
        }
        return result;
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 3 (6/6): Inv_InventoryVerifiedID (74 cột)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<InvInventoryVerifiedID>> CreateVerifiedIDAsync(InvInventoryVerifiedID input, string actor = "api")
    {
        var idNo = (input.IDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(idNo))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_IDNoRequired", "Mã xác thực (IDNo) không được trống!");

        if (await db.InventoryVerifiedIDs.AnyAsync(x => x.IDNo == idNo))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_DuplicateIDNo", $"Mã xác thực '{idNo}' đã tồn tại!");

        if (!string.IsNullOrWhiteSpace(input.PhoneNoUser) && !PhoneRx.IsMatch(input.PhoneNoUser.Trim()))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_InvalidPhone", "SĐT khách hàng kích hoạt bảo hành không hợp lệ!");

        if (!string.IsNullOrWhiteSpace(input.ProductCode))
        {
            var pKey = input.ProductCode.Trim();
            var prd = await db.Products.FirstOrDefaultAsync(p => p.Code == pKey || p.ProductCode == pKey || p.ProductCodeUser == pKey);
            if (prd != null)
            {
                input.ProductCode = prd.ProductCode ?? prd.Code;
                input.mp_ProductCode = input.ProductCode;
                input.mp_ProductCodeUser ??= prd.ProductCodeUser ?? prd.Code;
                input.mp_ProductName ??= prd.ProductName ?? prd.Name;
            }
        }

        var now = NowUtc();
        input.IDNo = idNo;
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagPIN = NormFlag(input.FlagPIN, string.IsNullOrWhiteSpace(input.PIN) ? "0" : "1");
        input.FlagMap = NormFlag(input.FlagMap, string.IsNullOrWhiteSpace(input.ProductCode) ? "0" : "1");
        input.FlagBox = NormFlag(input.FlagBox, string.IsNullOrWhiteSpace(input.BoxNo) ? "0" : "1");
        input.FlagCan = NormFlag(input.FlagCan, string.IsNullOrWhiteSpace(input.CanNo) ? "0" : "1");
        input.FlagNG = NormFlag(input.FlagNG, "0");
        input.FlagSales = NormFlag(input.FlagSales, "0");
        input.FlagUI = NormFlag(input.FlagUI, "1");
        input.FlagShow = NormFlag(input.FlagShow, "1");
        input.StampCode ??= idNo;
        input.StampType ??= "ID";
        if (input.FlagMap == "1" && string.IsNullOrWhiteSpace(input.MapIDDTimeUTC))
        {
            input.MapIDDTimeUTC = now;
            input.MapIDBy = actor;
        }
        input.CreateBy = actor;
        input.CreateDTimeUTC = now;
        input.LUBy = actor;
        input.LUDTimeUTC = now;
        input.LogLUBy = actor;
        input.LogLUDTimeUTC = now;

        db.InventoryVerifiedIDs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvInventoryVerifiedID>.Success(input);
    }

    public async Task<BizResult<InvInventoryVerifiedID>> UpdateVerifiedIDAsync(int id, InventoryVerifiedIDPatch patch, string actor = "api")
    {
        var item = await db.InventoryVerifiedIDs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvInventoryVerifiedID>.Missing("ErridInBrand.Inv_InventoryVerifiedID_NotFound", "Không tìm thấy thông tin xác thực kho.");

        if (!string.IsNullOrWhiteSpace(patch.PhoneNoUser) && !PhoneRx.IsMatch(patch.PhoneNoUser.Trim()))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_InvalidPhone", "SĐT khách hàng không hợp lệ!");

        if (patch.PIN != null) { item.PIN = patch.PIN.Trim(); item.FlagPIN = string.IsNullOrWhiteSpace(item.PIN) ? "0" : "1"; }
        if (patch.ProductCode != null) { item.ProductCode = patch.ProductCode.Trim(); item.mp_ProductCode = item.ProductCode; }
        if (patch.ProductionLotNo != null) item.ProductionLotNo = patch.ProductionLotNo.Trim();
        if (patch.ProductionDate != null) item.ProductionDate = patch.ProductionDate.Trim();
        if (patch.ShiftInCode != null) item.ShiftInCode = patch.ShiftInCode.Trim();
        if (patch.UserKCS != null) item.UserKCS = patch.UserKCS.Trim();
        if (patch.BoxNo != null) { item.BoxNo = patch.BoxNo.Trim(); item.FlagBox = string.IsNullOrWhiteSpace(item.BoxNo) ? "0" : "1"; }
        if (patch.CanNo != null) { item.CanNo = patch.CanNo.Trim(); item.FlagCan = string.IsNullOrWhiteSpace(item.CanNo) ? "0" : "1"; }
        if (patch.IF_InvInNo != null) item.IF_InvInNo = patch.IF_InvInNo.Trim();
        if (patch.IF_InvOutNo != null) item.IF_InvOutNo = patch.IF_InvOutNo.Trim();
        if (patch.CustomerCode != null) { item.CustomerCode = patch.CustomerCode.Trim(); item.CustomerCodeCurr = item.CustomerCode; item.mc_CustomerCode = item.CustomerCode; }
        if (patch.CustomerName != null) { item.CustomerName = patch.CustomerName.Trim(); item.mc_CustomerName = item.CustomerName; }
        if (patch.InvCode != null) item.InvCode = patch.InvCode.Trim();
        if (patch.InvName != null) item.InvName = patch.InvName;
        if (patch.FlagNG != null) item.FlagNG = NormFlag(patch.FlagNG, item.FlagNG ?? "0");
        if (patch.FlagMap != null) item.FlagMap = NormFlag(patch.FlagMap, item.FlagMap ?? "0");
        if (patch.FlagBox != null) item.FlagBox = NormFlag(patch.FlagBox, item.FlagBox ?? "0");
        if (patch.FlagCan != null) item.FlagCan = NormFlag(patch.FlagCan, item.FlagCan ?? "0");
        if (patch.FlagSales != null) item.FlagSales = NormFlag(patch.FlagSales, item.FlagSales ?? "0");
        if (patch.mma_AreaCode != null) item.mma_AreaCode = patch.mma_AreaCode.Trim();
        if (patch.mma_AreaName != null) item.mma_AreaName = patch.mma_AreaName;
        if (patch.AreaName != null) item.AreaName = patch.AreaName;
        if (patch.DealerNameUser != null) item.DealerNameUser = patch.DealerNameUser.Trim();
        if (patch.PhoneNoUser != null) item.PhoneNoUser = patch.PhoneNoUser.Trim();
        if (patch.PlateNo != null) item.PlateNo = patch.PlateNo.Trim();
        if (patch.MoocNo != null) item.MoocNo = patch.MoocNo.Trim();
        if (patch.DriverName != null) item.DriverName = patch.DriverName.Trim();
        if (patch.DriverPhoneNo != null) item.DriverPhoneNo = patch.DriverPhoneNo.Trim();
        if (patch.QR_PIN != null) item.QR_PIN = patch.QR_PIN.Trim();

        var now = NowUtc();
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryVerifiedID>.Success(item);
    }

    public async Task<BizResult<InvInventoryVerifiedID>> ActivateWarrantyVerifiedIDAsync(
        int id, string? phoneNoUser, string? dealerNameUser, string? areaName, string? ipAddress, string actor = "api")
    {
        var item = await db.InventoryVerifiedIDs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvInventoryVerifiedID>.Missing("ErridInBrand.Inv_InventoryVerifiedID_NotFound", "Không tìm thấy mã xác thực kho.");

        if (!string.IsNullOrWhiteSpace(item.WarrantyDateStart))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_AlreadyActivated", $"Mã '{item.IDNo}' đã được kích hoạt bảo hành trước đó!");

        if (!string.IsNullOrWhiteSpace(phoneNoUser) && !PhoneRx.IsMatch(phoneNoUser.Trim()))
            return BizResult<InvInventoryVerifiedID>.Bad("ErridInBrand.Inv_InventoryVerifiedID_InvalidPhone", "SĐT kích hoạt bảo hành không hợp lệ!");

        var now = NowUtc();
        item.WarrantyDateStart = now;
        item.WarrantyNo = $"BH-{DateTime.UtcNow:yyyyMMdd}-{item.Id:D4}";
        if (!string.IsNullOrWhiteSpace(phoneNoUser)) item.PhoneNoUser = phoneNoUser.Trim();
        if (!string.IsNullOrWhiteSpace(dealerNameUser)) item.DealerNameUser = dealerNameUser.Trim();
        if (!string.IsNullOrWhiteSpace(areaName)) item.AreaName = areaName.Trim();
        if (!string.IsNullOrWhiteSpace(ipAddress)) item.IPAddress = ipAddress.Trim();
        item.FlagSales = "1";
        item.LUBy = actor;
        item.LUDTimeUTC = now;
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = now;
        await db.SaveChangesAsync();
        return BizResult<InvInventoryVerifiedID>.Success(item);
    }

    public async Task<List<VerifiedAreaCheckItem>> CheckAreaByVerifiedIDAsync(string? idNo, string? productCode)
    {
        var q = db.InventoryVerifiedIDs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(idNo))
        {
            var key = idNo.Trim();
            q = q.Where(x => EF.Functions.Like(x.IDNo, $"%{key}%"));
        }
        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var pk = productCode.Trim();
            q = q.Where(x => x.ProductCode == pk || x.mp_ProductCodeUser == pk);
        }

        var rows = await q.OrderByDescending(x => x.Id).Take(50).AsNoTracking().ToListAsync();
        return rows.Select(x =>
        {
            var isOut = !string.IsNullOrWhiteSpace(x.mma_AreaName)
                        && !string.IsNullOrWhiteSpace(x.AreaName)
                        && !string.Equals(x.mma_AreaName.Trim(), x.AreaName.Trim(), StringComparison.OrdinalIgnoreCase);
            return new VerifiedAreaCheckItem(
                x.Id, x.IDNo, x.ProductCode, x.mp_ProductName,
                x.CustomerCode, x.CustomerName ?? x.mc_CustomerName,
                x.mma_AreaCode, x.mma_AreaName, x.AreaName, isOut,
                x.WarrantyDateStart, x.IPAddress);
        }).ToList();
    }

    public async Task<BizResult<bool>> DeleteVerifiedIDAsync(int id)
    {
        var item = await db.InventoryVerifiedIDs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Inv_InventoryVerifiedID_NotFound", "Không tìm thấy mã xác thực kho.");
        db.InventoryVerifiedIDs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (1/6): Mst_Product/Index — Batch FlagActive / Delete
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<int>> BatchSetProductActiveAsync(IEnumerable<int> ids, bool active, string actor = "api")
    {
        var idList = ids.Where(x => x > 0).Distinct().ToList();
        if (idList.Count == 0)
            return BizResult<int>.Bad("Mst_Product_NoSelection", "Vui lòng chọn ít nhất 1 hàng hóa.");

        var products = await db.Products.Where(p => idList.Contains(p.Id)).ToListAsync();
        if (products.Count == 0)
            return BizResult<int>.Missing("Mst_Product_NotFound", "Không tìm thấy hàng hóa đã chọn.");

        var now = NowUtc();
        var flag = active ? "1" : "0";
        foreach (var p in products)
        {
            p.FlagActive = flag;
            p.LUBy = actor;
            p.LUDTimeUTC = now;
            p.LogLUBy = actor;
            p.LogLUDTimeUTC = now;
        }
        await db.SaveChangesAsync();
        return BizResult<int>.Success(products.Count);
    }

    public async Task<BizResult<int>> BatchDeleteProductsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Where(x => x > 0).Distinct().ToList();
        if (idList.Count == 0)
            return BizResult<int>.Bad("Mst_Product_NoSelection", "Vui lòng chọn ít nhất 1 hàng hóa để xóa.");

        var products = await db.Products.Where(p => idList.Contains(p.Id)).ToListAsync();
        if (products.Count == 0)
            return BizResult<int>.Missing("Mst_Product_NotFound", "Không tìm thấy hàng hóa đã chọn.");

        foreach (var p in products)
        {
            if (!string.IsNullOrWhiteSpace(p.DTimeUsed))
                return BizResult<int>.Bad("Mst_Product_Delete_AlreadyUsed", $"Hàng hóa '{p.ProductCodeUser ?? p.Code}' đã phát sinh giao dịch (DTimeUsed), không thể xóa.");

            var hasBatch = await db.Batches.AnyAsync(b => b.ProductId == p.Id);
            var code1 = p.ProductCode ?? p.Code;
            var code2 = p.Code;
            var hasOut = await db.InventoryOutDtls.AnyAsync(d => d.ProductCode == code1 || d.ProductCode == code2);
            var hasIn = await db.InventoryInDtls.AnyAsync(d => d.ProductCode == code1 || d.ProductCode == code2);
            if (hasBatch || hasOut || hasIn)
                return BizResult<int>.Bad("Mst_Product_Delete_AlreadyUsed", $"Hàng hóa '{p.ProductCodeUser ?? p.Code}' đã có lô tem hoặc phiếu nhập/xuất kho, chỉ được Ngừng kinh doanh.");
        }

        db.Products.RemoveRange(products);
        await db.SaveChangesAsync();
        return BizResult<int>.Success(products.Count);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (2/6): InvF_InventoryInDtl (Load_Table_InvF_InventoryInDtl)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<InvFInventoryInDtl>> CreateInDtlAsync(InvFInventoryInDtl input, string actor = "api")
    {
        var invNo = (input.IF_InvInNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidIF_InvInNo", "Số phiếu nhập kho (IF_InvInNo) không được trống!");

        var prodCode = (input.ProductCode ?? input.UserProductCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(prodCode))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidProductCode", "Mã sản phẩm (ProductCode) không được trống!");

        if (input.Qty <= 0)
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidQty", "Số lượng nhập (Qty) phải lớn hơn 0!");
        if (input.UserQty < 0 || input.UserPrice < 0)
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidQty", "Số lượng và đơn giá người dùng nhập (UserQty, UserPrice) không được âm!");
        if (input.UPIn < 0 || input.UPInDesc < 0 || input.UPInDesc > input.UPIn)
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidPrice", "Đơn giá nhập và giảm giá không hợp lệ (UPIn >= UPInDesc >= 0)!");

        var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p =>
            p.ProductCode == prodCode || p.ProductCodeUser == prodCode || p.Code == prodCode);
        if (prod != null && !string.IsNullOrWhiteSpace(input.UnitCode) && !string.IsNullOrWhiteSpace(prod.UnitCode)
            && !string.Equals(input.UnitCode.Trim(), prod.UnitCode.Trim(), StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryInDtl>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct",
                $"Đơn vị tính '{input.UnitCode}' không khớp với sản phẩm '{prod.ProductCodeUser ?? prod.Code}' ({prod.UnitCode})!");

        var flagLot = prod?.FlagLot == "1" || input.mp_FlagLot == "1" ? "1" : "0";
        var flagSerial = prod?.FlagSerial == "1" || input.mp_FlagSerial == "1" ? "1" : "0";
        if (flagLot == "1" && string.IsNullOrWhiteSpace(input.LotNo))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_LotRequired", $"Sản phẩm '{prodCode}' quản lý theo Lô — bắt buộc nhập Số lô (LotNo)!");
        if (flagSerial == "1" && string.IsNullOrWhiteSpace(input.SerialNo))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_SerialRequired", $"Sản phẩm '{prodCode}' quản lý theo Serial — bắt buộc nhập Số Serial (SerialNo)!");

        var now = NowUtc();
        input.IF_InvInNo = invNo;
        input.ProductCode = prod?.ProductCode ?? prodCode;
        input.ProductCodeRoot = string.IsNullOrWhiteSpace(input.ProductCodeRoot) ? (prod?.ProductCodeRoot ?? input.ProductCode) : input.ProductCodeRoot.Trim();
        input.ProductCodeBase = string.IsNullOrWhiteSpace(input.ProductCodeBase) ? (prod?.ProductCodeBase ?? input.ProductCode) : input.ProductCodeBase.Trim();
        input.UserProductCode = string.IsNullOrWhiteSpace(input.UserProductCode) ? (prod?.ProductCodeUser ?? prodCode) : input.UserProductCode.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.InvCodeInActual = string.IsNullOrWhiteSpace(input.InvCodeInActual) ? "KHO.HN" : input.InvCodeInActual.Trim();
        input.InvCodeIn ??= input.InvCodeInActual;
        input.mii_InvCode ??= input.InvCodeInActual;
        input.mii_InvName ??= input.InvCodeInActual == "KHO.HCM" ? "Kho miền Nam TP.HCM" : "Kho tổng Hà Nội";
        input.UnitCode = string.IsNullOrWhiteSpace(input.UnitCode) ? (prod?.UnitCode ?? "CAI") : input.UnitCode.Trim();
        input.UserUnitCode = string.IsNullOrWhiteSpace(input.UserUnitCode) ? input.UnitCode : input.UserUnitCode.Trim();
        input.UserQty = input.UserQty > 0 ? input.UserQty : input.Qty;
        input.Price = input.Price > 0 ? input.Price : input.UPIn;
        input.UserPrice = input.UserPrice > 0 ? input.UserPrice : input.UPIn;
        input.mp_ValConvert = input.mp_ValConvert > 0 ? input.mp_ValConvert : (prod?.ValConvert > 0 ? prod.ValConvert : 1);
        input.ValInvIn = input.Qty * input.UPIn;
        input.ValInDesc = input.Qty * input.UPInDesc;
        input.ValInAfterDesc = input.ValInvIn - input.ValInDesc;
        input.IF_InvInStatusDtl = "PENDING";
        input.mp_ProductCode = input.ProductCode;
        input.mp_ProductCodeUser = input.UserProductCode;
        input.mp_ProductCodeBase = input.ProductCodeBase;
        input.mp_ProductName = string.IsNullOrWhiteSpace(input.mp_ProductName) ? (prod?.ProductName ?? prod?.Name ?? prodCode) : input.mp_ProductName.Trim();
        input.mp_FlagLot = flagLot;
        input.mp_FlagSerial = flagSerial;
        input.LogLUBy = actor;
        input.LogLUDTime = now;
        input.LogLUDTimeUTC = now;

        db.InventoryInDtls.Add(input);
        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInDtl>.Success(input);
    }

    public async Task<BizResult<InvFInventoryInDtl>> UpdateInDtlAsync(int id, InvInDtlPatch patch, string actor = "api")
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvFInventoryInDtl>.Missing("InvF_InventoryInDtl_NotFound", "Không tìm thấy dòng chi tiết phiếu nhập kho.");

        if (!string.Equals(item.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidStatus", $"Chỉ được sửa dòng đang ở trạng thái PENDING (hiện tại: {item.IF_InvInStatusDtl}).");

        if (patch.Qty.HasValue && patch.Qty.Value <= 0)
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidQty", "Số lượng nhập (Qty) phải lớn hơn 0!");
        if ((patch.UserQty.HasValue && patch.UserQty.Value < 0) || (patch.UserPrice.HasValue && patch.UserPrice.Value < 0))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidQty", "Số lượng và đơn giá người dùng nhập (UserQty, UserPrice) không được âm!");
        var nextUpIn = patch.UPIn ?? item.UPIn;
        var nextUpDesc = patch.UPInDesc ?? item.UPInDesc;
        if (nextUpIn < 0 || nextUpDesc < 0 || nextUpDesc > nextUpIn)
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_InvalidPrice", "Đơn giá nhập và giảm giá không hợp lệ (UPIn >= UPInDesc >= 0)!");

        var nextProdCode = string.IsNullOrWhiteSpace(patch.ProductCode) ? item.ProductCode : patch.ProductCode.Trim();
        var nextUnit = patch.UnitCode != null ? patch.UnitCode.Trim() : item.UnitCode;
        var prod = await db.Products.AsNoTracking().FirstOrDefaultAsync(p =>
            p.ProductCode == nextProdCode || p.ProductCodeUser == nextProdCode || p.Code == nextProdCode);
        if (prod != null && !string.IsNullOrWhiteSpace(nextUnit) && !string.IsNullOrWhiteSpace(prod.UnitCode)
            && !string.Equals(nextUnit, prod.UnitCode.Trim(), StringComparison.OrdinalIgnoreCase))
            return BizResult<InvFInventoryInDtl>.Bad("ErridInBrand.InvF_InventoryIn_SaveX_InvF_InventoryInDtlTbl_UnitCodeNotEqualUnitCodeInMstProduct",
                $"Đơn vị tính '{nextUnit}' không khớp với sản phẩm '{prod.ProductCodeUser ?? prod.Code}' ({prod.UnitCode})!");

        if (patch.IF_InvInNo != null && !string.IsNullOrWhiteSpace(patch.IF_InvInNo))
            item.IF_InvInNo = patch.IF_InvInNo.Trim();
        if (patch.InvCodeIn != null) item.InvCodeIn = patch.InvCodeIn.Trim();
        if (patch.InvCodeInActual != null)
        {
            item.InvCodeInActual = patch.InvCodeInActual.Trim();
            item.mii_InvCode = item.InvCodeInActual;
        }
        if (patch.ProductCode != null && !string.IsNullOrWhiteSpace(patch.ProductCode))
            item.ProductCode = patch.ProductCode.Trim();
        if (patch.UnitCode != null) item.UnitCode = patch.UnitCode.Trim();
        if (patch.UserUnitCode != null) item.UserUnitCode = patch.UserUnitCode.Trim();
        if (patch.Qty.HasValue) item.Qty = patch.Qty.Value;
        if (patch.UserQty.HasValue) item.UserQty = patch.UserQty.Value;
        if (patch.QtyReturn.HasValue) item.QtyReturn = patch.QtyReturn.Value;
        if (patch.UPIn.HasValue) item.UPIn = patch.UPIn.Value;
        if (patch.UPInDesc.HasValue) item.UPInDesc = patch.UPInDesc.Value;
        if (patch.Price.HasValue) item.Price = patch.Price.Value;
        if (patch.UserPrice.HasValue) item.UserPrice = patch.UserPrice.Value;
        if (patch.mp_ValConvert.HasValue && patch.mp_ValConvert.Value > 0) item.mp_ValConvert = patch.mp_ValConvert.Value;
        if (patch.LotNo != null) item.LotNo = patch.LotNo.Trim();
        if (patch.ProductionDate != null) item.ProductionDate = patch.ProductionDate.Trim();
        if (patch.ExpiredDate != null) item.ExpiredDate = patch.ExpiredDate.Trim();
        if (patch.SerialNo != null) item.SerialNo = patch.SerialNo.Trim();
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();
        if (patch.mii_InvCode != null) item.mii_InvCode = patch.mii_InvCode.Trim();
        if (patch.mii_InvName != null) item.mii_InvName = patch.mii_InvName.Trim();

        if (item.mp_FlagLot == "1" && string.IsNullOrWhiteSpace(item.LotNo))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_LotRequired", "Sản phẩm quản lý theo Lô — LotNo không được trống!");
        if (item.mp_FlagSerial == "1" && string.IsNullOrWhiteSpace(item.SerialNo))
            return BizResult<InvFInventoryInDtl>.Bad("InvF_InventoryInDtl_SerialRequired", "Sản phẩm quản lý theo Serial — SerialNo không được trống!");

        item.ValInvIn = item.Qty * item.UPIn;
        item.ValInDesc = item.Qty * item.UPInDesc;
        item.ValInAfterDesc = item.ValInvIn - item.ValInDesc;
        item.LogLUBy = actor;
        var updNow = NowUtc();
        item.LogLUDTime = updNow;
        item.LogLUDTimeUTC = updNow;

        await db.SaveChangesAsync();
        return BizResult<InvFInventoryInDtl>.Success(item);
    }

    public async Task<BizResult<List<InvFInventoryInDtl>>> ApproveVoucherInAsync(string ifInvInNo, string actor = "api")
    {
        var invNo = (ifInvInNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<List<InvFInventoryInDtl>>.Bad("InvF_InventoryInDtl_InvalidIF_InvInNo", "Số phiếu nhập không được trống!");

        var rows = await db.InventoryInDtls.Where(x => x.IF_InvInNo == invNo).ToListAsync();
        if (rows.Count == 0)
            return BizResult<List<InvFInventoryInDtl>>.Missing("InvF_InventoryInDtl_NotFound", $"Không tìm thấy chi tiết của phiếu nhập '{invNo}'.");

        if (rows.Any(x => !string.Equals(x.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
            return BizResult<List<InvFInventoryInDtl>>.Bad("InvF_InventoryInDtl_InvalidStatus", $"Chỉ được duyệt phiếu nhập ở trạng thái PENDING ({invNo}).");

        var now = NowUtc();
        foreach (var r in rows)
        {
            r.IF_InvInStatusDtl = "APPROVE";
            r.LogLUBy = actor;
            r.LogLUDTimeUTC = now;
            var prod = await db.Products.FirstOrDefaultAsync(p =>
                p.ProductCode == r.ProductCode || p.ProductCodeUser == r.ProductCode || p.Code == r.ProductCode);
            if (prod != null)
            {
                prod.QtyEffSt += r.Qty;
                prod.LUBy = actor;
                prod.LUDTimeUTC = now;
            }
        }

        var master = await db.InventoryIns.FirstOrDefaultAsync(x => x.IF_InvInNo == invNo);
        if (master != null && string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            master.IF_InvInStatus = "APPROVE";
            master.TotalValIn = rows.Sum(x => x.ValInvIn);
            master.TotalValInDesc = rows.Sum(x => x.ValInDesc);
            master.TotalValInAfterDesc = rows.Sum(x => x.ValInAfterDesc);
            master.ApprBy = actor;
            master.ApprDTime = now;
            master.ApprDTimeUTC = now;
            master.LUBy = actor;
            master.LUDTimeUTC = now;
            master.LogLUBy = actor;
            master.LogLUDTimeUTC = now;
        }

        await db.SaveChangesAsync();
        return BizResult<List<InvFInventoryInDtl>>.Success(rows);
    }

    public async Task<BizResult<List<InvFInventoryInDtl>>> CancelVoucherInAsync(string ifInvInNo, string actor = "api")
    {
        var invNo = (ifInvInNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invNo))
            return BizResult<List<InvFInventoryInDtl>>.Bad("InvF_InventoryInDtl_InvalidIF_InvInNo", "Số phiếu nhập không được trống!");

        var rows = await db.InventoryInDtls.Where(x => x.IF_InvInNo == invNo).ToListAsync();
        if (rows.Count == 0)
            return BizResult<List<InvFInventoryInDtl>>.Missing("InvF_InventoryInDtl_NotFound", $"Không tìm thấy chi tiết của phiếu nhập '{invNo}'.");

        if (rows.Any(x => !string.Equals(x.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase)))
            return BizResult<List<InvFInventoryInDtl>>.Bad("InvF_InventoryInDtl_InvalidStatus", $"Chỉ được hủy phiếu nhập ở trạng thái PENDING ({invNo}).");

        var now = NowUtc();
        foreach (var r in rows)
        {
            r.IF_InvInStatusDtl = "CANCEL";
            r.LogLUBy = actor;
            r.LogLUDTimeUTC = now;
        }

        var master = await db.InventoryIns.FirstOrDefaultAsync(x => x.IF_InvInNo == invNo);
        if (master != null && string.Equals(master.IF_InvInStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
        {
            master.IF_InvInStatus = "CANCEL";
            master.CancelBy = actor;
            master.CancelDTime = now;
            master.LUBy = actor;
            master.LUDTimeUTC = now;
            master.LogLUBy = actor;
            master.LogLUDTimeUTC = now;
        }

        await db.SaveChangesAsync();
        return BizResult<List<InvFInventoryInDtl>>.Success(rows);
    }

    public async Task<BizResult<bool>> DeleteInDtlAsync(int id)
    {
        var item = await db.InventoryInDtls.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("InvF_InventoryInDtl_NotFound", "Không tìm thấy dòng chi tiết phiếu nhập kho.");
        if (!string.Equals(item.IF_InvInStatusDtl, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<bool>.Bad("InvF_InventoryInDtl_InvalidStatus", $"Chỉ được xóa dòng chi tiết đang PENDING (hiện tại: {item.IF_InvInStatusDtl}).");
        db.InventoryInDtls.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (3/6): Inv_InventoryBox — Sinh & quản lý mã hộp
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<List<InvInventoryBox>>> GenerateInventoryBoxesAsync(string? orgId, string? networkId, int qty, string? remark, string actor = "api")
    {
        if (qty <= 0)
            return BizResult<List<InvInventoryBox>>.Bad("Inv_InventoryBox_InvalidQty", "Số lượng mã hộp sinh ra phải > 0!");
        if (qty > 100000)
            return BizResult<List<InvInventoryBox>>.Bad("ErroriNOSInBrand.Inv_GenTimesBox_AddX_InvalidQty", "Số lượng mã hộp mỗi lần sinh tối đa là 100.000!");

        var effOrg = string.IsNullOrWhiteSpace(orgId) ? "ORG001" : orgId.Trim();
        var effNet = string.IsNullOrWhiteSpace(networkId) ? "NET001" : networkId.Trim();
        var existingCount = await db.InventoryBoxes.CountAsync();
        var genNo = $"GTB{DateTime.UtcNow:yyyyMMddHHmmss}{existingCount + 1:D2}";
        var now = NowUtc();

        var created = new List<InvInventoryBox>(qty);
        for (int i = 1; i <= qty; i++)
        {
            var seq = existingCount + i;
            var boxNo = $"BOX{DateTime.UtcNow:yyyyMMdd}{seq:D5}";
            while (await db.InventoryBoxes.AnyAsync(x => x.BoxNo == boxNo))
            {
                seq++;
                boxNo = $"BOX{DateTime.UtcNow:yyyyMMdd}{seq:D5}";
            }
            var box = new InvInventoryBox
            {
                BoxNo = boxNo,
                NetworkID = effNet,
                OrgID = effOrg,
                GenTimesBoxNo = genNo,
                SecretNo = $"SEC-{Random.Shared.Next(100000, 999999)}",
                QR_BoxNo = $"https://ministamp-adcz.onrender.com/box/{boxNo}",
                FlagMap = "0",
                FlagUsed = "0",
                Qty = qty,
                Remark = string.IsNullOrWhiteSpace(remark) ? $"Sinh đợt {genNo}" : remark.Trim(),
                CreateDTimeUTC = now,
                LogLUDTimeUTC = now,
                LogLUBy = actor
            };
            created.Add(box);
            db.InventoryBoxes.Add(box);
        }

        await db.SaveChangesAsync();
        return BizResult<List<InvInventoryBox>>.Success(created);
    }

    public async Task<BizResult<InvInventoryBox>> UpdateInventoryBoxAsync(int id, InventoryBoxPatch patch, string actor = "api")
    {
        var item = await db.InventoryBoxes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<InvInventoryBox>.Missing("Inv_InventoryBox_NotFound", "Không tìm thấy mã hộp.");

        if (patch.FlagUsed != null)
        {
            var nextUsed = NormFlag(patch.FlagUsed, item.FlagUsed ?? "0");
            if (item.FlagUsed == "1" && nextUsed == "1")
                return BizResult<InvInventoryBox>.Bad("Inv_InventoryBox_UpdateFlagUsed_InvalidFlagUsed", $"Mã hộp '{item.BoxNo}' đã ở trạng thái Đã in (FlagUsed=1), không thể đánh dấu in lại!");
            item.FlagUsed = nextUsed;
        }
        if (patch.FlagMap != null) item.FlagMap = NormFlag(patch.FlagMap, item.FlagMap ?? "0");
        if (patch.Remark != null) item.Remark = patch.Remark.Trim();
        item.LogLUBy = actor;
        item.LogLUDTimeUTC = NowUtc();

        await db.SaveChangesAsync();
        return BizResult<InvInventoryBox>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInventoryBoxAsync(int id)
    {
        var item = await db.InventoryBoxes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("Inv_InventoryBox_NotFound", "Không tìm thấy mã hộp.");
        if (item.FlagMap == "1")
            return BizResult<bool>.Bad("Inv_InventoryBox_AlreadyMapped", $"Mã hộp '{item.BoxNo}' đã nhập kho, không thể xóa.");
        db.InventoryBoxes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 4 (4/6, 5/6, 6/6): Register (Create, CreateNetwork, CreateNetworkNoCreateOrg)
    // ═════════════════════════════════════════════════════════════════════════

    public DiscountCheckResult EvaluateRegisterDiscount(string? discountCode, decimal totalAmount)
    {
        var code = (discountCode ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code))
            return new DiscountCheckResult(true, null, 0, 0, totalAmount, "Không áp dụng mã giảm giá.");

        return code switch
        {
            "PROMO10" => new DiscountCheckResult(true, code, 10, Math.Round(totalAmount * 0.10m, 0), Math.Max(0, totalAmount - Math.Round(totalAmount * 0.10m, 0)), "Áp dụng mã PROMO10 giảm 10% thành công."),
            "WELCOME20" => new DiscountCheckResult(true, code, 20, Math.Round(totalAmount * 0.20m, 0), Math.Max(0, totalAmount - Math.Round(totalAmount * 0.20m, 0)), "Áp dụng mã WELCOME20 giảm 20% thành công."),
            "INBRAND50K" => new DiscountCheckResult(true, code, 0, Math.Min(totalAmount, 50000m), Math.Max(0, totalAmount - Math.Min(totalAmount, 50000m)), "Áp dụng mã INBRAND50K giảm 50.000đ thành công."),
            _ => new DiscountCheckResult(false, code, 0, 0, totalAmount, $"Mã giảm giá '{code}' không hợp lệ hoặc đã hết hạn.")
        };
    }

    public async Task<BizResult<RegisterResult>> RegisterCreateAsync(RegisterCreateRequest req, string actor = "web")
    {
        if (!req.AgreeTerms)
            return BizResult<RegisterResult>.Bad("Register_MustAgreeTerms", "Bạn phải đọc và đồng ý với Thỏa thuận sử dụng dịch vụ của InBrand!");
        if (req.Qty <= 0 || req.PackagePrice < 0)
            return BizResult<RegisterResult>.Bad("Register_InvalidPackage", "Thông tin gói giải pháp và số lượng không hợp lệ!");
        if (string.IsNullOrWhiteSpace(req.DLCode))
            return BizResult<RegisterResult>.Bad("Register_DLCodeRequired", "Mã đại lý (DLCode) không được để trống!");
        if (string.IsNullOrWhiteSpace(req.ContactName) || string.IsNullOrWhiteSpace(req.NNTFullName) || string.IsNullOrWhiteSpace(req.ContactEmail))
            return BizResult<RegisterResult>.Bad("Register_RequiredFields", "Vui lòng nhập đủ Họ tên, Tên tổ chức và Email liên hệ!");
        if (!EmailRx.IsMatch(req.ContactEmail.Trim()))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_InvalidEmail", "Email liên hệ không đúng định dạng!");
        if (!string.IsNullOrWhiteSpace(req.NNTMobile) && !PhoneRx.IsMatch(req.NNTMobile.Trim()))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_InvalidPhone", "Số điện thoại không hợp lệ!");

        var mst = (req.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mst) || !MstRx.IsMatch(mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_InvalidMST", "Mã số thuế (MST) bắt buộc gồm 10 chữ số (hoặc 10-3 chữ số chi nhánh)!");
        if (await db.MstNNTs.AnyAsync(x => x.MST == mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_DuplicateMST", $"Mã số thuế '{mst}' đã tồn tại trong hệ thống!");

        var userCode = string.IsNullOrWhiteSpace(req.UserCode) ? req.ContactEmail.Trim() : req.UserCode.Trim();
        if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
            return BizResult<RegisterResult>.Bad("Register_InvalidPassword", "Mật khẩu phải có ít nhất 6 ký tự!");
        if (req.Repassword != null && req.Password != req.Repassword)
            return BizResult<RegisterResult>.Bad("Register_PasswordMismatch", "Mật khẩu nhập lại không khớp!");
        if (TenantContext.IsBlockedSampleKey(req.Password))
            return BizResult<RegisterResult>.Bad("Register_InvalidPassword", StampPassword.BlockedMessage);
        var codeLower = userCode.ToLower();
        var emailLower = req.ContactEmail.Trim().ToLower();
        if (await db.SysUsers.AnyAsync(u => u.UserCode.ToLower() == codeLower || u.UserCode.ToLower() == emailLower
                || (u.EMail != null && (u.EMail.ToLower() == codeLower || u.EMail.ToLower() == emailLower))))
            return BizResult<RegisterResult>.Bad("Register_DuplicateUserCode", $"Tài khoản '{userCode}' đã tồn tại!");

        var totalAmount = req.PackagePrice * req.Qty;
        var disc = EvaluateRegisterDiscount(req.DiscountCode, totalAmount);
        if (!disc.Valid)
            return BizResult<RegisterResult>.Bad("Register_InvalidDiscountCode", disc.Message);

        var now = NowUtc();
        var countNet = await db.MstNetworks.CountAsync() + 1;
        var networkId = $"NET{DateTime.UtcNow:yyMMdd}{countNet:D3}";
        var orgId = $"ORG-{mst}";

        var network = new MstNetwork
        {
            NetworkID = networkId,
            NetworkName = req.NNTFullName.Trim(),
            GroupNetworkID = "GRP.VINACORE",
            MST = mst,
            OrgIDSln = $"SLN.{orgId}",
            SolutionCode = "INBRAND",
            FunctionActionType = "CREATE",
            FlagActive = "1",
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var nnt = new MstNNT
        {
            MST = mst,
            OrgID = orgId,
            NetworkID = networkId,
            NNTFullName = req.NNTFullName.Trim(),
            ContactName = req.ContactName.Trim(),
            ContactEmail = req.ContactEmail.Trim(),
            NNTMobile = req.NNTMobile?.Trim(),
            DLCode = req.DLCode.Trim(),
            BizFieldCode = req.BizFieldCode?.Trim(),
            BizSizeCode = req.BizSizeCode?.Trim(),
            BizType = req.BizType?.Trim(),
            ProvinceCode = req.ProvinceCode?.Trim(),
            DistrictCode = req.DistrictCode?.Trim(),
            NNTAddress = req.NNTAddress?.Trim(),
            PackageCode = req.PackageId?.Trim() ?? "PKG-PRO",
            RegisterStatus = "PENDING",
            TCTStatus = "1",
            FlagActive = "1",
            QtyLicense = req.Qty,
            CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            CreateDTime = now,
            CreateBy = actor,
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var user = new SysUser
        {
            UserCode = userCode,
            NetworkID = networkId,
            UserName = req.ContactName.Trim(),
            UserPassword = StampPassword.Hash(req.Password),
            PhoneNo = req.NNTMobile?.Trim(),
            EMail = req.ContactEmail.Trim(),
            MST = mst,
            OrganCode = orgId,
            OrgID = orgId,
            mo_OrganCode = orgId,
            mo_OrganName = req.NNTFullName.Trim(),
            UUID = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            FlagNNTAdmin = "0",
            FlagActive = "0", // ai có tài khoản MiniSSO cũng gọi được đường này: quản trị viên chọn vai và bật rồi mới dùng được
            ACEmail = req.ContactEmail.Trim(),
            ACName = req.ContactName.Trim(),
            ACPhone = req.NNTMobile?.Trim(),
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var orderCount = await db.InosLicOrders.CountAsync() + 1;
        var order = new InosLicOrder
        {
            OrderNo = $"REG{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            PaymentCode = $"PAY{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            OrgIdRef = orgId,
            NetworkID = networkId,
            MST = mst,
            PackageId = req.PackageId?.Trim() ?? "PKG-PRO",
            PackageName = req.PackageName?.Trim() ?? "Gói Chuyên nghiệp InBrand Pro",
            PackagePrice = req.PackagePrice,
            Qty = req.Qty,
            DLCode = req.DLCode.Trim(),
            DiscountCode = disc.DiscountCode,
            TotalAmount = totalAmount,
            DiscountAmount = disc.DiscountAmount,
            TotalCost = disc.TotalAmountActual,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "VNPAY" : req.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentStatus = "PENDING",
            PaymentStatusDesc = "Chờ thanh toán",
            Status = "PENDING",
            AgreeTerms = true,
            Remark = $"Đăng ký mới tổ chức + mạng lưới {networkId}",
            CreateUserId = userCode,
            CreateDTime = now,
            CreateDTimeUTC = now
        };

        db.MstNetworks.Add(network);
        db.MstNNTs.Add(nnt);
        db.SysUsers.Add(user);
        db.InosLicOrders.Add(order);
        await db.SaveChangesAsync();

        return BizResult<RegisterResult>.Success(new RegisterResult(nnt, network, user, order));
    }

    public async Task<BizResult<RegisterResult>> RegisterCreateNetworkAsync(RegisterCreateNetworkRequest req, string actor = "web")
    {
        if (!req.AgreeTerms)
            return BizResult<RegisterResult>.Bad("Register_MustAgreeTerms", "Bạn phải đồng ý với Thỏa thuận sử dụng dịch vụ của InBrand!");

        var userCode = (req.UserCodeLogin ?? "").Trim();
        if (string.IsNullOrWhiteSpace(userCode))
            return BizResult<RegisterResult>.Bad("Register_UserRequired", "Cần thông tin tài khoản hiện có (UserCodeLogin) để tạo mạng lưới mới!");
        var existingUser = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == userCode);
        if (existingUser == null)
            return BizResult<RegisterResult>.Missing("Register_UserNotFound", $"Không tìm thấy tài khoản '{userCode}' trong hệ thống.");

        if (req.Qty <= 0 || req.PackagePrice < 0)
            return BizResult<RegisterResult>.Bad("Register_InvalidPackage", "Thông tin gói giải pháp không hợp lệ!");
        if (string.IsNullOrWhiteSpace(req.DLCode))
            return BizResult<RegisterResult>.Bad("Register_DLCodeRequired", "Mã đại lý (DLCode) không được để trống!");
        if (string.IsNullOrWhiteSpace(req.ContactName) || string.IsNullOrWhiteSpace(req.NNTFullName))
            return BizResult<RegisterResult>.Bad("Register_RequiredFields", "Vui lòng nhập đủ Họ tên và Tên tổ chức!");

        var mst = (req.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mst) || !MstRx.IsMatch(mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_InvalidMST", "Mã số thuế (MST) bắt buộc gồm 10 chữ số (hoặc 10-3 chữ số chi nhánh)!");
        if (await db.MstNNTs.AnyAsync(x => x.MST == mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_DuplicateMST", $"Mã số thuế '{mst}' đã tồn tại trong hệ thống!");

        var totalAmount = req.PackagePrice * req.Qty;
        var disc = EvaluateRegisterDiscount(req.DiscountCode, totalAmount);
        if (!disc.Valid)
            return BizResult<RegisterResult>.Bad("Register_InvalidDiscountCode", disc.Message);

        var now = NowUtc();
        var countNet = await db.MstNetworks.CountAsync() + 1;
        var networkId = string.IsNullOrWhiteSpace(req.NetworkID) ? $"NET{DateTime.UtcNow:yyMMdd}{countNet:D3}" : req.NetworkID.Trim();
        if (await db.MstNetworks.AnyAsync(n => n.NetworkID == networkId))
            return BizResult<RegisterResult>.Bad("Register_DuplicateNetworkID", $"Mã mạng lưới '{networkId}' đã tồn tại!");

        var orgId = $"ORG-{mst}";
        var network = new MstNetwork
        {
            NetworkID = networkId,
            NetworkName = string.IsNullOrWhiteSpace(req.NetworkName) ? req.NNTFullName.Trim() : req.NetworkName.Trim(),
            GroupNetworkID = string.IsNullOrWhiteSpace(req.GroupNetworkID) ? "GRP.VINACORE" : req.GroupNetworkID.Trim(),
            MST = mst,
            OrgIDSln = $"SLN.{orgId}",
            SolutionCode = string.IsNullOrWhiteSpace(req.SolutionCode) ? "INBRAND" : req.SolutionCode.Trim(),
            FunctionActionType = "CREATE",
            FlagActive = "1",
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var nnt = new MstNNT
        {
            MST = mst,
            OrgID = orgId,
            NetworkID = networkId,
            NNTFullName = req.NNTFullName.Trim(),
            ContactName = req.ContactName.Trim(),
            ContactEmail = string.IsNullOrWhiteSpace(req.ContactEmail) ? existingUser.EMail : req.ContactEmail.Trim(),
            NNTMobile = req.NNTMobile?.Trim(),
            DLCode = req.DLCode.Trim(),
            BizFieldCode = req.BizFieldCode?.Trim(),
            BizSizeCode = req.BizSizeCode?.Trim(),
            BizType = req.BizType?.Trim(),
            PackageCode = req.PackageId?.Trim() ?? "PKG-PRO",
            RegisterStatus = "PENDING",
            TCTStatus = "1",
            FlagActive = "1",
            QtyLicense = req.Qty,
            CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            CreateDTime = now,
            CreateBy = userCode,
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var orderCount = await db.InosLicOrders.CountAsync() + 1;
        var order = new InosLicOrder
        {
            OrderNo = $"REG{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            PaymentCode = $"PAY{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            OrgIdRef = orgId,
            NetworkID = networkId,
            MST = mst,
            PackageId = req.PackageId?.Trim() ?? "PKG-PRO",
            PackageName = req.PackageName?.Trim() ?? "Gói Chuyên nghiệp InBrand Pro",
            PackagePrice = req.PackagePrice,
            Qty = req.Qty,
            DLCode = req.DLCode.Trim(),
            DiscountCode = disc.DiscountCode,
            TotalAmount = totalAmount,
            DiscountAmount = disc.DiscountAmount,
            TotalCost = disc.TotalAmountActual,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "VNPAY" : req.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentStatus = "PENDING",
            PaymentStatusDesc = "Chờ thanh toán",
            Status = "PENDING",
            AgreeTerms = true,
            Remark = $"Tạo mạng lưới mới {networkId} + tổ chức {orgId} cho user {userCode}",
            CreateUserId = userCode,
            CreateDTime = now,
            CreateDTimeUTC = now
        };

        db.MstNetworks.Add(network);
        db.MstNNTs.Add(nnt);
        db.InosLicOrders.Add(order);
        await db.SaveChangesAsync();

        return BizResult<RegisterResult>.Success(new RegisterResult(nnt, network, existingUser, order));
    }

    public async Task<BizResult<RegisterResult>> RegisterCreateNetworkNoCreateOrgAsync(RegisterCreateNetworkNoOrgRequest req, string actor = "web")
    {
        if (!req.AgreeTerms)
            return BizResult<RegisterResult>.Bad("Register_MustAgreeTerms", "Bạn phải đồng ý với Thỏa thuận sử dụng dịch vụ của InBrand!");

        var userCode = (req.UserCodeLogin ?? "").Trim();
        if (string.IsNullOrWhiteSpace(userCode))
            return BizResult<RegisterResult>.Bad("Register_UserRequired", "Cần tài khoản hiện có (UserCodeLogin)!");
        var existingUser = await db.SysUsers.FirstOrDefaultAsync(u => u.UserCode == userCode);
        if (existingUser == null)
            return BizResult<RegisterResult>.Missing("Register_UserNotFound", $"Không tìm thấy tài khoản '{userCode}' trong hệ thống.");

        var inosNetwork = (req.InosNetwork ?? "").Trim();
        if (string.IsNullOrWhiteSpace(inosNetwork))
            return BizResult<RegisterResult>.Bad("Register_NetworkRequired", "Vui lòng chọn hoặc nhập mã mạng lưới hiện có (InosNetwork)!");
        var existingNet = await db.MstNetworks.FirstOrDefaultAsync(n => n.NetworkID == inosNetwork);
        if (existingNet == null)
            return BizResult<RegisterResult>.Missing("Register_NetworkNotFound", $"Không tìm thấy mạng lưới '{inosNetwork}' để liên kết (không tạo mới Org).");

        if (req.Qty <= 0 || req.PackagePrice < 0)
            return BizResult<RegisterResult>.Bad("Register_InvalidPackage", "Thông tin gói giải pháp không hợp lệ!");
        if (string.IsNullOrWhiteSpace(req.DLCode))
            return BizResult<RegisterResult>.Bad("Register_DLCodeRequired", "Mã đại lý (DLCode) không được để trống!");
        if (string.IsNullOrWhiteSpace(req.ContactName) || string.IsNullOrWhiteSpace(req.NNTFullName))
            return BizResult<RegisterResult>.Bad("Register_RequiredFields", "Vui lòng nhập đủ Họ tên và Tên đơn vị/tổ chức!");

        var mst = (req.MST ?? "").Trim();
        if (string.IsNullOrWhiteSpace(mst) || !MstRx.IsMatch(mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_InvalidMST", "Mã số thuế (MST) bắt buộc gồm 10 chữ số (hoặc 10-3 chữ số chi nhánh)!");
        if (await db.MstNNTs.AnyAsync(x => x.MST == mst))
            return BizResult<RegisterResult>.Bad("ErridInBrand.Mst_NNT_DuplicateMST", $"Mã số thuế '{mst}' đã tồn tại trong hệ thống!");

        var totalAmount = req.PackagePrice * req.Qty;
        var disc = EvaluateRegisterDiscount(req.DiscountCode, totalAmount);
        if (!disc.Valid)
            return BizResult<RegisterResult>.Bad("Register_InvalidDiscountCode", disc.Message);

        var now = NowUtc();
        var orgId = $"ORG-{mst}";
        var nnt = new MstNNT
        {
            MST = mst,
            OrgID = orgId,
            NetworkID = existingNet.NetworkID,
            MSTParent = existingNet.MST,
            NNTFullName = req.NNTFullName.Trim(),
            ContactName = req.ContactName.Trim(),
            ContactEmail = string.IsNullOrWhiteSpace(req.ContactEmail) ? existingUser.EMail : req.ContactEmail.Trim(),
            NNTMobile = req.NNTMobile?.Trim(),
            DLCode = req.DLCode.Trim(),
            BizFieldCode = req.BizFieldCode?.Trim(),
            BizSizeCode = req.BizSizeCode?.Trim(),
            PackageCode = req.PackageId?.Trim() ?? "PKG-PRO",
            RegisterStatus = "PENDING",
            TCTStatus = "1",
            FlagActive = "1",
            QtyLicense = req.Qty,
            CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            CreateDTime = now,
            CreateBy = userCode,
            LogLUBy = actor,
            LogLUDTimeUTC = now
        };
        var orderCount = await db.InosLicOrders.CountAsync() + 1;
        var order = new InosLicOrder
        {
            OrderNo = $"REG{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            PaymentCode = $"PAY{DateTime.UtcNow:yyyyMMdd}{orderCount:D4}",
            OrgIdRef = orgId,
            NetworkID = existingNet.NetworkID,
            MST = mst,
            PackageId = req.PackageId?.Trim() ?? "PKG-PRO",
            PackageName = req.PackageName?.Trim() ?? "Gói Chuyên nghiệp InBrand Pro",
            PackagePrice = req.PackagePrice,
            Qty = req.Qty,
            DLCode = req.DLCode.Trim(),
            DiscountCode = disc.DiscountCode,
            TotalAmount = totalAmount,
            DiscountAmount = disc.DiscountAmount,
            TotalCost = disc.TotalAmountActual,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "VNPAY" : req.PaymentMethod.Trim().ToUpperInvariant(),
            PaymentStatus = "PENDING",
            PaymentStatusDesc = "Chờ thanh toán",
            Status = "PENDING",
            AgreeTerms = true,
            Remark = $"Gắn mạng lưới có sẵn {existingNet.NetworkID} (không tạo Org mới) cho user {userCode}",
            CreateUserId = userCode,
            CreateDTime = now,
            CreateDTimeUTC = now
        };

        db.MstNNTs.Add(nnt);
        db.InosLicOrders.Add(order);
        await db.SaveChangesAsync();

        return BizResult<RegisterResult>.Success(new RegisterResult(nnt, existingNet, existingUser, order));
    }

    public async Task<BizResult<InosLicOrder>> PayRegisterOrderAsync(int orderId, string paymentMethod, string actor = "web")
    {
        var order = await db.InosLicOrders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null)
            return BizResult<InosLicOrder>.Missing("Register_OrderNotFound", "Không tìm thấy đơn hàng đăng ký.");
        if (string.Equals(order.PaymentStatus, "PAID", StringComparison.OrdinalIgnoreCase))
            return BizResult<InosLicOrder>.Bad("Register_OrderAlreadyPaid", "Đơn hàng đã được thanh toán trước đó.");

        var now = NowUtc();
        order.PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? (order.PaymentMethod ?? "VNPAY") : paymentMethod.Trim().ToUpperInvariant();
        order.PaymentStatus = "PAID";
        order.PaymentStatusDesc = "Đã thanh toán";
        order.Status = "APPROVE";
        order.ApproveDTime = now;
        order.ApproveDTimeUTC = now;

        if (!string.IsNullOrWhiteSpace(order.MST))
        {
            var nnt = await db.MstNNTs.FirstOrDefaultAsync(n => n.MST == order.MST);
            if (nnt != null)
            {
                nnt.RegisterStatus = "APPROVE";
                nnt.LogLUBy = actor;
                nnt.LogLUDTimeUTC = now;
            }
        }
        await db.SaveChangesAsync();
        return BizResult<InosLicOrder>.Success(order);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (2/6): Mst_Inventory (23 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<MstInventory>> CreateInventoryAsync(MstInventory input, string actor = "api")
    {
        var invCode = (input.InvCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invCode))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create_InvalidInvCode", "Mã kho (InvCode) không được trống!");

        var invName = (input.InvName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(invName))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create_InvalidInvName", "Tên kho (InvName) không được trống!");

        if (!string.IsNullOrWhiteSpace(input.InvContactEmail) && !EmailRx.IsMatch(input.InvContactEmail.Trim()))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create", "Email liên hệ kho không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(input.InvContactPhone) && !PhoneRx.IsMatch(input.InvContactPhone.Trim()))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create", "Số điện thoại liên hệ kho không hợp lệ!");

        // Kiểm tra trùng mã kho bằng == chính xác
        if (await db.MstInventories.AnyAsync(x => x.InvCode == invCode))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryExist", $"Mã kho '{invCode}' đã tồn tại!");

        var parentCode = (input.InvCodeParent ?? "").Trim();
        var level = 1;
        var buPrefix = "";
        if (!string.IsNullOrEmpty(parentCode))
        {
            if (string.Equals(parentCode, invCode, StringComparison.Ordinal))
                return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create_InvalidInvCode", "Mã kho cha không được trùng với mã kho!");

            var parent = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == parentCode);
            if (parent == null)
                return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", $"Kho cha '{parentCode}' không tồn tại!");
            if (parent.FlagActive != "1")
                return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho cha '{parentCode}' đang ngừng hoạt động!");

            level = Math.Max(1, parent.InvLevel + 1);
            buPrefix = string.IsNullOrWhiteSpace(parent.InvBUCode) ? "001" : parent.InvBUCode.Trim();
        }

        var siblingCount = await db.MstInventories.CountAsync(x => (x.InvCodeParent ?? "") == parentCode) + 1;
        var buCode = string.IsNullOrEmpty(buPrefix) ? $"{siblingCount:D3}" : $"{buPrefix}.{siblingCount:D3}";

        var now = NowUtc();
        input.OrgID = string.IsNullOrWhiteSpace(input.OrgID) ? "ORG001" : input.OrgID.Trim();
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.InvCode = invCode;
        input.InvCodeParent = parentCode;
        input.InvName = invName;
        input.InvLevel = !string.IsNullOrEmpty(parentCode) ? level : (input.InvLevel > 0 ? input.InvLevel : level);
        input.InvLevelType = string.IsNullOrWhiteSpace(input.InvLevelType) ? (level == 1 ? "TW" : "CN") : input.InvLevelType.Trim();
        input.InvType = string.IsNullOrWhiteSpace(input.InvType) ? "KHOBAN" : input.InvType.Trim();
        input.InvBUCode = string.IsNullOrWhiteSpace(input.InvBUCode) ? buCode : input.InvBUCode.Trim();
        input.InvBUPattern = string.IsNullOrWhiteSpace(input.InvBUPattern) ? $"{input.InvBUCode}.%" : input.InvBUPattern.Trim();
        input.FlagIn_Out = NormFlag(input.FlagIn_Out, "1");
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;
        input.LogLUDTimeUTC = now;

        db.MstInventories.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstInventory>.Success(input);
    }

    public async Task<BizResult<MstInventory>> UpdateInventoryAsync(int id, MstInventoryPatch r, string actor = "api")
    {
        var item = await db.MstInventories.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstInventory>.Missing("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", "Không tìm thấy kho.");

        if (r.InvName != null && string.IsNullOrWhiteSpace(r.InvName))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Update_InvalidInvName", "Tên kho (InvName) không được trống!");
        if (!string.IsNullOrWhiteSpace(r.InvContactEmail) && !EmailRx.IsMatch(r.InvContactEmail.Trim()))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Update", "Email liên hệ kho không hợp lệ!");
        if (!string.IsNullOrWhiteSpace(r.InvContactPhone) && !PhoneRx.IsMatch(r.InvContactPhone.Trim()))
            return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Update", "Số điện thoại liên hệ kho không hợp lệ!");

        if (r.InvCodeParent != null)
        {
            var nextParent = r.InvCodeParent.Trim();
            if (!string.IsNullOrEmpty(nextParent))
            {
                if (nextParent == item.InvCode)
                    return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_Create_InvalidInvCode", "Mã kho cha không được trùng mã kho!");
                var parent = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == nextParent);
                if (parent == null)
                    return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", $"Kho cha '{nextParent}' không tồn tại!");
                if (parent.FlagActive != "1")
                    return BizResult<MstInventory>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho cha '{nextParent}' đang ngừng hoạt động!");
                item.InvLevel = parent.InvLevel + 1;
            }
            else
            {
                item.InvLevel = 1;
            }
            item.InvCodeParent = nextParent;
        }

        if (r.OrgID != null) item.OrgID = r.OrgID.Trim();
        if (r.NetworkID != null) item.NetworkID = r.NetworkID.Trim();
        if (r.InvBUCode != null) item.InvBUCode = r.InvBUCode.Trim();
        if (r.InvBUPattern != null) item.InvBUPattern = r.InvBUPattern.Trim();
        if (r.InvLevel.HasValue && r.InvLevel.Value > 0) item.InvLevel = r.InvLevel.Value;
        if (r.InvLevelType != null) item.InvLevelType = r.InvLevelType.Trim();
        if (r.InvType != null) item.InvType = r.InvType.Trim();
        if (r.InvName != null) item.InvName = r.InvName.Trim();
        if (r.InvAddress != null) item.InvAddress = r.InvAddress.Trim();
        if (r.InvContactName != null) item.InvContactName = r.InvContactName.Trim();
        if (r.InvContactPhone != null) item.InvContactPhone = r.InvContactPhone.Trim();
        if (r.InvContactEmail != null) item.InvContactEmail = r.InvContactEmail.Trim();
        if (r.FlagIn_Out != null) item.FlagIn_Out = NormFlag(r.FlagIn_Out, item.FlagIn_Out ?? "1");
        if (r.FlagActive != null) item.FlagActive = NormFlag(r.FlagActive, item.FlagActive ?? "1");
        if (r.Remark != null) item.Remark = r.Remark.Trim();
        if (r.GLNCode != null) item.GLNCode = r.GLNCode.Trim();
        if (r.mgln_GLNName != null) item.mgln_GLNName = r.mgln_GLNName.Trim();
        if (r.mgln_GPSLat != null) item.mgln_GPSLat = r.mgln_GPSLat.Trim();
        if (r.mgln_GPSLong != null) item.mgln_GPSLong = r.mgln_GPSLong.Trim();

        item.LogLUBy = r.LogLUBy ?? actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstInventory>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteInventoryAsync(int id)
    {
        var item = await db.MstInventories.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", "Không tìm thấy kho.");

        if (await db.MstInventories.AnyAsync(x => x.InvCodeParent == item.InvCode))
            return BizResult<bool>.Bad("ErridInBrand.Mst_Inventory_Delete", $"Kho '{item.InvCode}' đang có kho con trực thuộc, không thể xóa!");
        if (await db.InventoryOuts.AnyAsync(x => x.InvCodeOut == item.InvCode)
            || await db.InventoryIns.AnyAsync(x => x.InvCodeIn == item.InvCode))
            return BizResult<bool>.Bad("ErridInBrand.Mst_Inventory_Delete", $"Kho '{item.InvCode}' đã phát sinh phiếu nhập/xuất kho, không thể xóa!");

        db.MstInventories.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (3/6): Mst_KDE (16 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════

    private static readonly HashSet<string> ValidKdeDataTypes = new(StringComparer.OrdinalIgnoreCase)
        { "STRING", "NUMBER", "DATE", "DATETIME", "SELECTLIST", "MASTER", "IMAGE", "FILE", "BOOL" };

    private static bool IsValidApiLink(string? link)
    {
        if (string.IsNullOrWhiteSpace(link)) return true;
        var s = link.Trim();
        if (Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps))
            return true;
        return s.StartsWith("/") && !s.Any(char.IsWhiteSpace);
    }

    public async Task<BizResult<MstKde>> CreateKdeAsync(MstKde input, string actor = "api")
    {
        var code = (input.KDECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create_InvalidKDECode", "Mã KDE (KDECode) không được trống!");

        var desc = (input.KDEDesc ?? "").Trim();
        if (string.IsNullOrWhiteSpace(desc))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create_InvalidKDEDesc", "Mô tả KDE (KDEDesc) không được trống!");

        var dataType = string.IsNullOrWhiteSpace(input.DataType) ? "STRING" : input.DataType.Trim().ToUpperInvariant();
        if (await db.MstDataTypes.AsNoTracking().AnyAsync())
        {
            if (!await db.MstDataTypes.AsNoTracking().AnyAsync(x => x.DataType == dataType && x.FlagActive == "1"))
                return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create", $"DataType '{dataType}' không tồn tại hoặc đã khóa trong Mst_DataType!");
        }
        else if (!ValidKdeDataTypes.Contains(dataType))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create", $"DataType '{dataType}' không hợp lệ!");

        if ((dataType == "SELECTLIST" || dataType == "MASTER") && string.IsNullOrWhiteSpace(input.RefNoList))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create", $"DataType '{dataType}' bắt buộc nhập RefNoList!");

        if (dataType == "MASTER" && await db.MstMasterDatas.AsNoTracking().AnyAsync())
        {
            var refMd = (input.RefNoList ?? "").Trim();
            if (!await db.MstMasterDatas.AsNoTracking().AnyAsync(x => x.MDCode == refMd && x.FlagActive == "1"))
                return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create", $"MasterData '{refMd}' không tồn tại hoặc không hoạt động!");
        }

        if (input.FlagList is not (null or "0" or "1" or "on" or "true"))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create_InvalidFlagList", "FlagList phải là '0' hoặc '1'!");
        if ((dataType == "SELECTLIST" || dataType == "MASTER") && NormFlag(input.FlagList, "0") == "1")
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create_InvalidFlagList", $"DataType '{dataType}' không được tích chọn FlagList!");
        if (input.FlagQuery is not (null or "0" or "1" or "on" or "true"))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Create_InvalidFlagQuery", "FlagQuery phải là '0' hoặc '1'!");

        if (await db.MstKDEs.AnyAsync(x => x.KDECode == code))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_CheckDB_MstKDEExist", $"Mã KDE '{code}' đã tồn tại!");

        var now = NowUtc();
        input.KDECode = code;
        input.KDEDesc = desc;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.DataType = dataType;
        input.RefNoList = input.RefNoList?.Trim() ?? "";
        input.FlagList = NormFlag(input.FlagList, "0");
        input.FlagQuery = NormFlag(input.FlagQuery, "0");
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.FlagOSOrgView = NormFlag(input.FlagOSOrgView, "0");
        input.FlagKey = NormFlag(input.FlagKey, "0");
        input.ELTSKDEId = string.IsNullOrWhiteSpace(input.ELTSKDEId) ? $"ELTS-KDE-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}" : input.ELTSKDEId.Trim();
        input.FunctionActionType = string.IsNullOrWhiteSpace(input.FunctionActionType) ? "CREATE" : input.FunctionActionType;
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;
        input.LogLUDTime = now;

        db.MstKDEs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstKde>.Success(input);
    }

    public async Task<BizResult<MstKde>> UpdateKdeAsync(int id, MstKdePatch r, string actor = "api")
    {
        var item = await db.MstKDEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstKde>.Missing("ErridInBrand.Mst_KDE_CheckDB_MstKDENotFound", "Không tìm thấy KDE.");

        if (r.KDEDesc != null && string.IsNullOrWhiteSpace(r.KDEDesc))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update_InvalidKDEDesc", "Mô tả KDE (KDEDesc) không được trống!");

        var nextDataType = r.DataType != null ? r.DataType.Trim().ToUpperInvariant() : (item.DataType ?? "STRING");
        if (await db.MstDataTypes.AsNoTracking().AnyAsync())
        {
            if (!await db.MstDataTypes.AsNoTracking().AnyAsync(x => x.DataType == nextDataType && x.FlagActive == "1"))
                return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update", $"DataType '{nextDataType}' không tồn tại hoặc đã khóa trong Mst_DataType!");
        }
        else if (!ValidKdeDataTypes.Contains(nextDataType))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update", $"DataType '{nextDataType}' không hợp lệ!");

        var nextRef = r.RefNoList != null ? r.RefNoList.Trim() : (item.RefNoList ?? "");
        if ((nextDataType == "SELECTLIST" || nextDataType == "MASTER") && string.IsNullOrWhiteSpace(nextRef))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update", $"DataType '{nextDataType}' bắt buộc nhập RefNoList!");

        if (nextDataType == "MASTER" && await db.MstMasterDatas.AsNoTracking().AnyAsync())
        {
            if (!await db.MstMasterDatas.AsNoTracking().AnyAsync(x => x.MDCode == nextRef && x.FlagActive == "1"))
                return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update", $"MasterData '{nextRef}' không tồn tại hoặc không hoạt động!");
        }

        if (r.FlagList != null && r.FlagList is not ("0" or "1" or "on" or "true"))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update_InvalidFlagList", "FlagList phải là '0' hoặc '1'!");
        var nextFlagList = r.FlagList != null ? NormFlag(r.FlagList, item.FlagList ?? "0") : (item.FlagList ?? "0");
        if ((nextDataType == "SELECTLIST" || nextDataType == "MASTER") && nextFlagList == "1")
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update_InvalidFlagList", $"DataType '{nextDataType}' không được tích chọn FlagList!");
        if (r.FlagQuery != null && r.FlagQuery is not ("0" or "1" or "on" or "true"))
            return BizResult<MstKde>.Bad("ErridInBrand.Mst_KDE_Update_InvalidFlagQuery", "FlagQuery phải là '0' hoặc '1'!");

        if (r.NetworkID != null) item.NetworkID = r.NetworkID.Trim();
        if (r.KDEDesc != null) item.KDEDesc = r.KDEDesc.Trim();
        if (r.DataType != null) item.DataType = nextDataType;
        if (r.RefNoList != null) item.RefNoList = nextRef;
        if (r.TplNWType != null) item.TplNWType = r.TplNWType.Trim();
        if (r.FlagList != null) item.FlagList = NormFlag(r.FlagList, item.FlagList ?? "0");
        if (r.FlagQuery != null) item.FlagQuery = NormFlag(r.FlagQuery, item.FlagQuery ?? "0");
        if (r.FlagActive != null) item.FlagActive = NormFlag(r.FlagActive, item.FlagActive ?? "1");
        if (r.ELTSKDEId != null) item.ELTSKDEId = r.ELTSKDEId.Trim();
        if (r.APIsLink != null) item.APIsLink = r.APIsLink.Trim();
        if (r.FlagOSOrgView != null) item.FlagOSOrgView = NormFlag(r.FlagOSOrgView, item.FlagOSOrgView ?? "0");
        if (r.FlagKey != null) item.FlagKey = NormFlag(r.FlagKey, item.FlagKey ?? "0");

        item.FunctionActionType = r.FunctionActionType ?? "UPDATE";
        item.LogLUBy = r.LogLUBy ?? actor;
        item.LogLUDTime = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstKde>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteKdeAsync(int id)
    {
        var item = await db.MstKDEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_KDE_CheckDB_MstKDENotFound", "Không tìm thấy KDE.");

        db.MstKDEs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (4/6): Mst_CTE (12 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<MstCte>> CreateCteAsync(MstCte input, string actor = "api")
    {
        var code = (input.CTECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Create_InvalidCTECode", "Mã CTE (CTECode) không được trống!");

        var desc = (input.CTEDesc ?? "").Trim();
        if (string.IsNullOrWhiteSpace(desc))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Create_InvalidCTEDesc", "Mô tả CTE (CTEDesc) không được trống!");

        var tplVECode = (input.TplVECode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(tplVECode))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Create_InvalidTplVECode", "Mã Template (TplVECode) không được trống!");
        if (await db.MstTplViewEvents.AsNoTracking().AnyAsync())
        {
            if (!await db.MstTplViewEvents.AsNoTracking().AnyAsync(x => x.TplVECode == tplVECode && x.FlagActive == "1"))
                return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Create_InvalidTplVECode", $"Template '{tplVECode}' không tồn tại hoặc không hoạt động!");
        }
        if (!IsValidApiLink(input.APIsLink))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Create", "APIsLink không hợp lệ!");

        if (await db.MstCTEs.AnyAsync(x => x.CTECode == code))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_CheckDB_MstCTEExist", $"Mã CTE '{code}' đã tồn tại!");

        var now = NowUtc();
        input.CTECode = code;
        input.CTEDesc = desc;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.TplVECode = tplVECode;
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.ELTSCTEId = string.IsNullOrWhiteSpace(input.ELTSCTEId) ? $"ELTS-CTE-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}" : input.ELTSCTEId.Trim();
        input.FunctionActionType = string.IsNullOrWhiteSpace(input.FunctionActionType) ? "CREATE" : input.FunctionActionType;
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;
        input.LogLUDTime = now;

        db.MstCTEs.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstCte>.Success(input);
    }

    public async Task<BizResult<MstCte>> UpdateCteAsync(int id, MstCtePatch r, string actor = "api")
    {
        var item = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstCte>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", "Không tìm thấy CTE.");

        if (r.CTEDesc != null && string.IsNullOrWhiteSpace(r.CTEDesc))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Update_InvalidCTEDesc", "Mô tả CTE (CTEDesc) không được trống!");
        if (r.TplVECode != null)
        {
            var tv = r.TplVECode.Trim();
            if (string.IsNullOrWhiteSpace(tv))
                return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Update_InvalidTplVECode", "Mã Template (TplVECode) không được trống!");
            if (await db.MstTplViewEvents.AsNoTracking().AnyAsync()
                && !await db.MstTplViewEvents.AsNoTracking().AnyAsync(x => x.TplVECode == tv && x.FlagActive == "1"))
                return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Update_InvalidTplVECode", $"Template '{tv}' không tồn tại hoặc không hoạt động!");
        }
        if (r.APIsLink != null && !IsValidApiLink(r.APIsLink))
            return BizResult<MstCte>.Bad("ErridInBrand.Mst_CTE_Update", "APIsLink không hợp lệ!");

        if (r.NetworkID != null) item.NetworkID = r.NetworkID.Trim();
        if (r.CTEDesc != null) item.CTEDesc = r.CTEDesc.Trim();
        if (r.TplNWType != null) item.TplNWType = r.TplNWType.Trim();
        if (r.TplVECode != null) item.TplVECode = r.TplVECode.Trim();
        if (r.APIsLink != null) item.APIsLink = r.APIsLink.Trim();
        if (r.FlagActive != null) item.FlagActive = NormFlag(r.FlagActive, item.FlagActive ?? "1");
        if (r.ELTSCTEId != null) item.ELTSCTEId = r.ELTSCTEId.Trim();
        if (r.mtve_TplVEDetail != null) item.mtve_TplVEDetail = r.mtve_TplVEDetail.Trim();

        item.FunctionActionType = r.FunctionActionType ?? "UPDATE";
        item.LogLUBy = r.LogLUBy ?? actor;
        item.LogLUDTime = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstCte>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteCteAsync(int id)
    {
        var item = await db.MstCTEs.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_CTE_CheckDB_MstCTENotFound", "Không tìm thấy CTE.");

        db.MstCTEs.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (5/6): Mst_CustomerType (7 cột nguồn)
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<MstCustomerType>> CreateCustomerTypeAsync(MstCustomerType input, string actor = "api")
    {
        var code = (input.CustomerType ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            return BizResult<MstCustomerType>.Bad("ErrProductCenter.Mst_CustomerType_Create_InvalidCustomerType", "Mã loại khách hàng (CustomerType) không được trống!");

        var name = (input.CustomerTypeName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BizResult<MstCustomerType>.Bad("ErrProductCenter.Mst_CustomerType_Create_InvalidOrganName", "Tên loại khách hàng (CustomerTypeName) không được trống!");

        if (await db.MstCustomerTypes.AnyAsync(x => x.CustomerType == code))
            return BizResult<MstCustomerType>.Bad("ErridInBrand.Mst_CustomerType_CheckDB_OrganExist", $"Loại khách hàng '{code}' đã tồn tại!");

        var now = NowUtc();
        input.CustomerType = code;
        input.CustomerTypeName = name;
        input.NetworkID = string.IsNullOrWhiteSpace(input.NetworkID) ? "NET001" : input.NetworkID.Trim();
        input.FlagActive = NormFlag(input.FlagActive, "1");
        input.LogLUBy = string.IsNullOrWhiteSpace(input.LogLUBy) ? actor : input.LogLUBy;
        input.LogLUDTimeUTC = now;

        db.MstCustomerTypes.Add(input);
        await db.SaveChangesAsync();
        return BizResult<MstCustomerType>.Success(input);
    }

    public async Task<BizResult<MstCustomerType>> UpdateCustomerTypeAsync(int id, MstCustomerTypePatch r, string actor = "api")
    {
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<MstCustomerType>.Missing("ErridInBrand.Mst_CustomerType_CheckDB_OrganNotFound", "Không tìm thấy loại khách hàng.");

        if (r.CustomerTypeName != null && string.IsNullOrWhiteSpace(r.CustomerTypeName))
            return BizResult<MstCustomerType>.Bad("ErrProductCenter.Mst_CustomerType_UpdateX_InvalidOrganName", "Tên loại khách hàng (CustomerTypeName) không được trống!");

        if (r.NetworkID != null) item.NetworkID = r.NetworkID.Trim();
        if (r.CustomerTypeName != null) item.CustomerTypeName = r.CustomerTypeName.Trim();
        if (r.CustomerTypeDesc != null) item.CustomerTypeDesc = r.CustomerTypeDesc.Trim();
        if (r.FlagActive != null) item.FlagActive = NormFlag(r.FlagActive, item.FlagActive ?? "1");

        item.LogLUBy = r.LogLUBy ?? actor;
        item.LogLUDTimeUTC = NowUtc();
        await db.SaveChangesAsync();
        return BizResult<MstCustomerType>.Success(item);
    }

    public async Task<BizResult<bool>> DeleteCustomerTypeAsync(int id)
    {
        var item = await db.MstCustomerTypes.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return BizResult<bool>.Missing("ErridInBrand.Mst_CustomerType_CheckDB_OrganNotFound", "Không tìm thấy loại khách hàng.");

        if (await db.Customers.AnyAsync(c => c.CustomerType == item.CustomerType))
            return BizResult<bool>.Bad("ErrProductCenter.Mst_CustomerType_Delete", $"Loại khách hàng '{item.CustomerType}' đang được sử dụng bởi khách hàng, không thể xóa!");

        db.MstCustomerTypes.Remove(item);
        await db.SaveChangesAsync();
        return BizResult<bool>.Success(true);
    }

    // ═════════════════════════════════════════════════════════════════════════
    // WAVE 5 (6/6): InvF_InventoryOut Full Create/Update + Kiểm tra kho & Trừ tồn
    // ═════════════════════════════════════════════════════════════════════════

    public async Task<BizResult<InvOutFullResult>> CreateInventoryOutFullAsync(InvOutFullRequest req, string actor = "api")
    {
        var master = req.Master;
        var invCodeOut = (master.InvCodeOut ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(invCodeOut))
        {
            var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == invCodeOut);
            if (inv == null && await db.MstInventories.AnyAsync())
                return BizResult<InvOutFullResult>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", $"Không tìm thấy kho xuất '{invCodeOut}'!");
            if (inv != null)
            {
                if (inv.FlagActive != "1")
                    return BizResult<InvOutFullResult>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho xuất '{invCodeOut}' đang ngừng hoạt động!");
                if (inv.FlagIn_Out != "1")
                    return BizResult<InvOutFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvF_InventoryOutDtlTbl_InvCodeActualNotFound", $"Kho '{invCodeOut}' không cho phép nhập/xuất (FlagIn_Out != 1)!");
                master.mii_InvName ??= inv.InvName;
            }
        }

        if (req.Details.Count == 0)
            return BizResult<InvOutFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvFInventoryOutDtlTblNotFound", "Phiếu xuất kho phải có ít nhất 1 dòng hàng hóa chi tiết!");

        await using var tx = await db.Database.BeginTransactionAsync();
        var resMaster = await CreateInventoryOutAsync(master, actor);
        if (!resMaster.Ok)
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            return new BizResult<InvOutFullResult>(false, resMaster.StatusCode, resMaster.ErrorCode, resMaster.Error, null);
        }

        var savedDetails = new List<InvFInventoryOutDtl>();
        foreach (var d in req.Details)
        {
            d.IF_InvOutNo = resMaster.Data!.IF_InvOutNo;
            if (string.IsNullOrWhiteSpace(d.InvCodeOutActual))
                d.InvCodeOutActual = resMaster.Data.InvCodeOut;
            var resDtl = await ValidateAndCreateOutDtlAsync(d, actor);
            if (!resDtl.Ok)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return new BizResult<InvOutFullResult>(false, resDtl.StatusCode, resDtl.ErrorCode, resDtl.Error, null);
            }
            savedDetails.Add(resDtl.Data!);
        }

        if (req.ApproveNow)
        {
            var appr = await ApproveInventoryOutAsync(resMaster.Data!.Id, resMaster.Data.Remark, actor);
            if (!appr.Ok)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return new BizResult<InvOutFullResult>(false, appr.StatusCode, appr.ErrorCode, appr.Error, null);
            }
            await tx.CommitAsync();
            savedDetails = await db.InventoryOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == resMaster.Data.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();
            return BizResult<InvOutFullResult>.Success(new InvOutFullResult(appr.Data!, savedDetails));
        }

        await tx.CommitAsync();
        return BizResult<InvOutFullResult>.Success(new InvOutFullResult(resMaster.Data!, savedDetails));
    }

    public async Task<BizResult<InvOutFullResult>> UpdateInventoryOutFullAsync(int id, InvOutFullRequest req, string actor = "api")
    {
        var existing = await db.InventoryOuts.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return BizResult<InvOutFullResult>.Missing("ErridInBrand.InvF_InventoryOut_SaveX_InvalidIF_InvOutNo", "Không tìm thấy phiếu xuất kho.");
        if (!string.Equals(existing.IF_InvOutStatus, "PENDING", StringComparison.OrdinalIgnoreCase))
            return BizResult<InvOutFullResult>.Bad("ErridInBrand.InvF_InventoryOut_SaveX_InvalidStatus", $"Phiếu xuất {existing.IF_InvOutNo} đang ở trạng thái {existing.IF_InvOutStatus}, chỉ được sửa phiếu PENDING!");

        var invCodeOut = (req.Master.InvCodeOut ?? existing.InvCodeOut ?? "").Trim();
        var inv = await db.MstInventories.AsNoTracking().FirstOrDefaultAsync(x => x.InvCode == invCodeOut);
        if (inv == null && !string.IsNullOrWhiteSpace(invCodeOut) && await db.MstInventories.AnyAsync())
            return BizResult<InvOutFullResult>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryNotFound", $"Không tìm thấy kho xuất '{invCodeOut}'!");
        if (inv != null && (inv.FlagActive != "1" || inv.FlagIn_Out != "1"))
            return BizResult<InvOutFullResult>.Bad("ErridInBrand.Mst_Inventory_CheckDB_InventoryStatusNotMatched", $"Kho xuất '{invCodeOut}' không hợp lệ hoặc không cho phép xuất!");

        var patch = new InventoryOutPatch
        {
            InvOutType = req.Master.InvOutType,
            miot_InvOutTypeName = req.Master.miot_InvOutTypeName,
            InvCodeOut = req.Master.InvCodeOut,
            mii_InvName = inv?.InvName ?? req.Master.mii_InvName,
            CustomerCode = req.Master.CustomerCode,
            mct_CustomerName = req.Master.mct_CustomerName,
            RefNo = req.Master.RefNo,
            RefType = req.Master.RefType,
            RefNoSys = req.Master.RefNoSys,
            Remark = req.Master.Remark,
            InvFCFOutCode01 = req.Master.InvFCFOutCode01,
            InvFCFOutCode02 = req.Master.InvFCFOutCode02,
            InvFCFOutCode03 = req.Master.InvFCFOutCode03,
            ShippingCustomerCode = req.Master.ShippingCustomerCode,
            ShippingAreaCode = req.Master.ShippingAreaCode,
            AreaCode = req.Master.AreaCode
        };

        await using var tx = await db.Database.BeginTransactionAsync();
        var resMaster = await UpdateInventoryOutAsync(id, patch, actor);
        if (!resMaster.Ok)
            return new BizResult<InvOutFullResult>(false, resMaster.StatusCode, resMaster.ErrorCode, resMaster.Error, null);

        if (req.Details.Count > 0)
        {
            var oldDtls = await db.InventoryOutDtls.Where(d => d.IF_InvOutNo == existing.IF_InvOutNo).ToListAsync();
            if (oldDtls.Count > 0)
            {
                db.InventoryOutDtls.RemoveRange(oldDtls);
                await db.SaveChangesAsync();
            }

            foreach (var d in req.Details)
            {
                d.IF_InvOutNo = existing.IF_InvOutNo;
                if (string.IsNullOrWhiteSpace(d.InvCodeOutActual))
                    d.InvCodeOutActual = existing.InvCodeOut;
                var resDtl = await ValidateAndCreateOutDtlAsync(d, actor);
                if (!resDtl.Ok)
                {
                    await tx.RollbackAsync();
                    db.ChangeTracker.Clear();
                    return new BizResult<InvOutFullResult>(false, resDtl.StatusCode, resDtl.ErrorCode, resDtl.Error, null);
                }
            }
        }

        if (req.ApproveNow)
        {
            var appr = await ApproveInventoryOutAsync(existing.Id, req.Master.Remark, actor);
            if (!appr.Ok)
            {
                await tx.RollbackAsync();
                db.ChangeTracker.Clear();
                return new BizResult<InvOutFullResult>(false, appr.StatusCode, appr.ErrorCode, appr.Error, null);
            }
        }

        await SyncMasterInventoryOutTotalsAsync(existing.IF_InvOutNo);
        await tx.CommitAsync();
        var finalMaster = await db.InventoryOuts.AsNoTracking().FirstAsync(x => x.Id == id);
        var finalDetails = await db.InventoryOutDtls.AsNoTracking().Where(d => d.IF_InvOutNo == existing.IF_InvOutNo).OrderBy(d => d.Id).ToListAsync();
        return BizResult<InvOutFullResult>.Success(new InvOutFullResult(finalMaster, finalDetails));
    }
}
