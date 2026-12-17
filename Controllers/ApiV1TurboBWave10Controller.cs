using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// JSON API 1:1 cho 13 màn hình MiniStamp Turbo-B Wave 10.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/turbo-b/w10")]
[Produces("application/json")]
public class ApiV1TurboBWave10Controller(ITurboBWave10Service w10) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r, Func<T, object> map)
    {
        if (r.Ok) return Ok(map(r.Data!));
        return r.StatusCode switch
        {
            404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
            409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
            _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
        };
    }

    private static object ProjectUnit(OSPrdCenterMstUnit x) => new
    {
        x.Id, x.UnitCode, x.NetworkID, x.UnitName, x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectVATRate(OSPrdCenterMstVATRate x) => new
    {
        x.Id, x.VATRateCode, x.NetworkID, x.VATRate, x.VATDesc, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectSpecCustomField(OSPrdCenterMstSpecCustomField x) => new
    {
        x.Id, x.SpecCustomFieldCode, x.OrgID, x.NetworkID, x.SpecCustomFieldName,
        x.DBPhysicalType, x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectOSProductId(OSPrdCenterPrdProductID x) => new
    {
        x.Id, x.OrgID, x.ProductID, x.SpecCode, x.PrdCustomFieldCode, x.ProductionDate,
        x.LOTNo, x.BuyDate, x.SecretNo, x.WarrantyStartDate, x.WarrantyExpiredDate,
        x.WarrantyDuration, x.RefNo1, x.RefBiz1, x.RefNo2, x.RefBiz2, x.RefNo3, x.RefBiz3,
        x.Buyer, x.NetworkProductIDCode, x.ProductIDStatus,
        x.CustomField1, x.CustomField2, x.CustomField3, x.CustomField4, x.CustomField5,
        x.FlagExist, x.ms_SpecCode, x.ms_SpecName, x.ms_SpecDesc,
        x.ppidc_PrdCustomFieldCode, x.ppidc_PrdCustomFieldName,
        x.mm_ModelCode, x.mb_BrandCode, x.mb_BrandName, x.msp_UnitCode, x.msp_UnitName,
        x.ms_CustomField1, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectPrdIDCustomField(OSPrdCenterPrdPrdIDCustomField x) => new
    {
        x.Id, x.OrgID, x.PrdCustomFieldCode, x.NetworkID, x.PrdCustomFieldName,
        x.DBPhysicalType, x.Remark, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectProductCustomField(ProductCustomField x) => new
    {
        x.Id, x.OrgID, x.ProductCustomFieldCode, x.NetworkID, x.ProductCustomFieldName,
        x.DBPhysicalType, x.FlagActive, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectInvoiceCustomFields(InvoiceCustomFieldVm vm) => new
    {
        vm.NetworkID, vm.OrgID,
        masterFields = vm.MasterFields.Select(m => new
        {
            m.Id, m.InvoiceCustomFieldCode, m.OrgID, m.NetworkID, m.InvoiceCustomFieldName,
            m.DBPhysicalType, m.FlagActive, m.LogLUDTimeUTC, m.LogLUBy
        }),
        detailFields = vm.DetailFields.Select(d => new
        {
            d.Id, d.InvoiceDtlCustomFieldCode, d.OrgID, d.NetworkID, d.InvoiceDtlCustomFieldName,
            d.DBPhysicalType, d.FlagActive, d.LogLUDTimeUTC, d.LogLUBy
        })
    };

    private static object ProjectNotification(InosNotification x) => new
    {
        x.Id, x.NotifyCode, x.NetworkId, x.SolutionCode, x.TypeCode, x.SubType,
        x.UserId, x.UserCode, x.Title, x.Detail, x.Params, x.Status,
        x.EmailStatus, x.FirebaseStatus, x.CreateDTimeUTC, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectOrderSR(OrdOrderSR x) => new
    {
        x.Id, x.OrderSRNoSys, x.OrderNo, x.NetworkID, x.OrgID, x.OrderType,
        x.CustomerCodeSys, x.CustomerCode, x.CustomerName, x.CustomerContactName, x.CustomerContactPhone,
        x.ct_MST, x.PrdPriceCode, x.FlagInvoice, x.FlagContract, x.FlagLQ,
        x.TotalValOrderAppr, x.TotalValOrderApprAfterDiffer, x.TotalValOrderDc,
        x.TotalValReceivables, x.TotalValPmt, x.TotalValRemain,
        x.PaymentMethodCode, x.EstimatedDeliverDate, x.CurrencyCode, x.ExchangeRate,
        x.OrderStatus, x.DeliverStatus, x.InvoiceStatus, x.PaymentStatus,
        x.Remark, x.CreateDTimeUTC, x.CreateBy, x.ApprDTimeUTC, x.ApprBy,
        x.CancelDTimeUTC, x.CancelBy, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectOrderSRDetail(OrdOrderSRDtl d) => new
    {
        d.Id, d.OrderSRNoSys, d.OrgID, d.ProductCode, d.NetworkID, d.ProductName,
        d.UnitCode, d.UnitName, d.QtyOrd, d.QtyAppr, d.UPOrd, d.UPAppr, d.UPDc,
        d.UPActual, d.TPOrd, d.TPAppr, d.OrderStatusDtl, d.Remark, d.LogLUDTimeUTC, d.LogLUBy
    };

    private static object ProjectPrintTemp(TempPrintTemp x) => new
    {
        x.Id, x.PrintTempCode, x.PrintTempCodeUser, x.PrintTempName, x.PrintTempDesc,
        x.OrgID, x.NetworkID, x.PrintTempType, x.TempType, x.StampMaterial,
        x.LQRefNo, x.t_mpf_UPSell, x.FlagPIN, x.FlagActive, x.FlagUsed,
        x.PrintTempStatus, x.Remark, x.CreateDTimeUTC, x.CreateBy,
        x.ApprDTimeUTC, x.ApprBy, x.CancelDTimeUTC, x.CancelBy, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectRenderPdfJob(RenderPdfJob x) => new
    {
        x.Id, x.JobCode, x.PdfUrl, x.PageNumber, x.ImageWidth, x.ImageFormat,
        x.Status, x.OutputPreviewInfo, x.Remark, x.LogLUDTimeUTC, x.LogLUBy
    };

    private static object ProjectExchangePoint(RptSvNDExchangePoint x) => new
    {
        x.Id, x.ExchangeNo, x.OrgID, x.NetworkID, x.PhoneNumber, x.UserID,
        x.ValUsedPoint, x.MST, x.NNTFullName, x.CreateDTimeUTC, x.CreateBy,
        x.LUDTimeUTC, x.LUBy, x.FlagActive, x.Remark, x.ContentType, x.LogLUDTimeUTC, x.LogLUBy
    };

    // ── 1. OS_PrdCenter_Mst_Unit ─────────────────────────────────────────────
    [HttpGet("units")]
    public async Task<IActionResult> ListUnits(string? unitCode, string? keyword, string? flagActive, int page = 0, int pageSize = 20)
    {
        var (items, total) = await w10.SearchUnitsAsync(unitCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, items = items.Select(ProjectUnit) });
    }
    [HttpPost("units")] public async Task<IActionResult> CreateUnit([FromBody] OSPrdCenterMstUnit body) => FromBiz(await w10.CreateUnitAsync(body, "api"), ProjectUnit);
    [HttpPut("units/{unitCode}")] public async Task<IActionResult> UpdateUnit(string unitCode, [FromBody] OSPrdUnitPatch body) => FromBiz(await w10.UpdateUnitAsync(unitCode, body, "api"), ProjectUnit);
    [HttpDelete("units/{unitCode}")] public async Task<IActionResult> DeleteUnit(string unitCode) => FromBiz(await w10.DeleteUnitAsync(unitCode), ok => new { deleted = ok, unitCode });

    // ── 2. OS_PrdCenter_Mst_VATRate ──────────────────────────────────────────
    [HttpGet("vat-rates")]
    public async Task<IActionResult> ListVATRates(string? vatRateCode, string? keyword, string? flagActive, int page = 0, int pageSize = 20)
    {
        var (items, total) = await w10.SearchVATRatesAsync(vatRateCode, keyword, flagActive, page, pageSize);
        return Ok(new { total, items = items.Select(ProjectVATRate) });
    }
    [HttpPost("vat-rates")] public async Task<IActionResult> CreateVATRate([FromBody] OSPrdCenterMstVATRate body) => FromBiz(await w10.CreateVATRateAsync(body, "api"), ProjectVATRate);
    [HttpPut("vat-rates/{vatRateCode}")] public async Task<IActionResult> UpdateVATRate(string vatRateCode, [FromBody] OSPrdVATRatePatch body) => FromBiz(await w10.UpdateVATRateAsync(vatRateCode, body, "api"), ProjectVATRate);
    [HttpDelete("vat-rates/{vatRateCode}")] public async Task<IActionResult> DeleteVATRate(string vatRateCode) => FromBiz(await w10.DeleteVATRateAsync(vatRateCode), ok => new { deleted = ok, vatRateCode });

    // ── 3. OS_PrdCenter_Mst_SpecCustomField ──────────────────────────────────
    [HttpGet("spec-custom-fields")]
    public async Task<IActionResult> ListSpecCustomFields(string? flagActive)
        => Ok(new { items = (await w10.ListSpecCustomFieldsAsync(flagActive)).Select(ProjectSpecCustomField) });
    [HttpPost("spec-custom-fields")]
    public async Task<IActionResult> SaveSpecCustomFields([FromBody] List<SpecCustomFieldSaveItem> items)
        => FromBiz(await w10.SaveSpecCustomFieldsAsync(items, "api"), list => new { total = list.Count, items = list.Select(ProjectSpecCustomField) });
    [HttpPut("spec-custom-fields/{code}")]
    public async Task<IActionResult> UpdateSpecCustomField(string code, [FromBody] SpecCustomFieldSaveItem body)
        => FromBiz(await w10.UpdateSpecCustomFieldAsync(code, body, "api"), ProjectSpecCustomField);

    // ── 4. OS_PrdCenter_Prd_ProductID ────────────────────────────────────────
    [HttpGet("os-product-ids")]
    public async Task<IActionResult> ListOSProductIds(string? orgId, string? productId, string? specCode, string? specName, string? buyer, string? brand, string? modelCode, int page = 0, int pageSize = 20)
    {
        var (items, total) = await w10.SearchOSProductIdsAsync(orgId, productId, specCode, specName, buyer, brand, modelCode, page, pageSize);
        return Ok(new { total, items = items.Select(ProjectOSProductId) });
    }
    [HttpPost("os-product-ids")] public async Task<IActionResult> CreateOSProductId([FromBody] OSPrdCenterPrdProductID body) => FromBiz(await w10.CreateOSProductIdAsync(body, "api"), ProjectOSProductId);
    [HttpPut("os-product-ids/{productId}")] public async Task<IActionResult> UpdateOSProductId(string productId, [FromBody] ProductIdPatch body) => FromBiz(await w10.UpdateOSProductIdAsync(productId, body, "api"), ProjectOSProductId);
    [HttpDelete("os-product-ids/{productId}")] public async Task<IActionResult> DeleteOSProductId(string productId) => FromBiz(await w10.DeleteOSProductIdAsync(productId), ok => new { deleted = ok, productId });

    // ── 5. OS_PrdCenter_PrdPrdIDCustomField ──────────────────────────────────
    [HttpGet("prdid-custom-fields")]
    public async Task<IActionResult> ListPrdIDCustomFields(string? flagActive)
        => Ok(new { items = (await w10.ListPrdIDCustomFieldsAsync(flagActive)).Select(ProjectPrdIDCustomField) });
    [HttpPost("prdid-custom-fields")]
    public async Task<IActionResult> SavePrdIDCustomFields([FromBody] List<PrdIDCustomFieldSaveItem> items)
        => FromBiz(await w10.SavePrdIDCustomFieldsAsync(items, "api"), list => new { total = list.Count, items = list.Select(ProjectPrdIDCustomField) });
    [HttpPut("prdid-custom-fields/{code}")]
    public async Task<IActionResult> UpdatePrdIDCustomField(string code, [FromBody] PrdIDCustomFieldSaveItem body)
        => FromBiz(await w10.UpdatePrdIDCustomFieldAsync(code, body, "api"), ProjectPrdIDCustomField);

    // ── 6. Product_CustomField ───────────────────────────────────────────────
    [HttpGet("product-custom-fields")]
    public async Task<IActionResult> ListProductCustomFields(string? flagActive)
        => Ok(new { items = (await w10.ListProductCustomFieldsAsync(flagActive)).Select(ProjectProductCustomField) });
    [HttpPost("product-custom-fields")]
    public async Task<IActionResult> SaveProductCustomFields([FromBody] List<ProductCustomFieldSaveItem> items)
        => FromBiz(await w10.SaveProductCustomFieldsAsync(items, "api"), list => new { total = list.Count, items = list.Select(ProjectProductCustomField) });

    // ── 7. Invoice_CustomField ───────────────────────────────────────────────
    [HttpGet("invoice-custom-fields")]
    public async Task<IActionResult> GetInvoiceCustomFields(string? networkId, string? orgId)
        => Ok(ProjectInvoiceCustomFields(await w10.GetInvoiceCustomFieldsAsync(networkId, orgId)));
    [HttpPost("invoice-custom-fields")]
    public async Task<IActionResult> SaveInvoiceCustomFields([FromBody] InvoiceCustomFieldBatchRequest req)
        => FromBiz(await w10.SaveInvoiceCustomFieldsAsync(req, "api"), ProjectInvoiceCustomFields);

    // ── 8. Notification/Index ────────────────────────────────────────────────
    [HttpGet("notifications")]
    public async Task<IActionResult> ListNotifications(string? status, string? keyword, int page = 0, int pageSize = 20)
    {
        var (items, total, unread) = await w10.SearchNotificationsAsync(status, keyword, page, pageSize);
        return Ok(new { total, unreadCount = unread, items = items.Select(ProjectNotification) });
    }
    [HttpPost("notifications")] public async Task<IActionResult> CreateNotification([FromBody] InosNotification body) => FromBiz(await w10.CreateNotificationAsync(body, "api"), ProjectNotification);
    [HttpPost("notifications/{notifyCode}/read")] public async Task<IActionResult> MarkNotificationRead(string notifyCode) => FromBiz(await w10.MarkNotificationReadAsync(notifyCode, "api"), ProjectNotification);
    [HttpPost("notifications/read-all")] public async Task<IActionResult> MarkAllNotificationsRead() => FromBiz(await w10.MarkAllNotificationsReadAsync("api"), count => new { markedRead = count });

    // ── 9. Ord_OrderTemp/Index ───────────────────────────────────────────────
    [HttpGet("order-srs")]
    public async Task<IActionResult> ListOrderSRs(string? orderNo, string? printTempCode, string? orderStatus, string? fromDate, string? toDate, int page = 0, int pageSize = 20)
    {
        var vm = await w10.SearchOrderSRsAsync(orderNo, printTempCode, orderStatus, fromDate, toDate, page, pageSize);
        return Ok(new { vm.Total, vm.SumTotalOrder, vm.SumTotalPaid, vm.SumTotalRemain, items = vm.Orders.Select(ProjectOrderSR) });
    }
    [HttpGet("order-srs/{orderNo}")]
    public async Task<IActionResult> GetOrderSR(string orderNo)
    {
        var (ord, dtls) = await w10.GetOrderSRAsync(orderNo);
        if (ord == null) return NotFound(new { errorCode = "ErridInBrand.Temp_PrintTemp_VerifyIDInfor_CreateX_InvalidOrderSRNoSys", error = $"Không tìm thấy đơn hàng '{orderNo}'." });
        return Ok(new { order = ProjectOrderSR(ord), details = dtls.Select(ProjectOrderSRDetail) });
    }
    [HttpPost("order-srs")]
    public async Task<IActionResult> CreateOrderSR([FromBody] OrdOrderSRCreateRequest req)
        => FromBiz(await w10.CreateOrderSRAsync(req, "api"), r => new { order = ProjectOrderSR(r.Order), details = r.Details.Select(ProjectOrderSRDetail) });
    [HttpPost("order-srs/{orderNo}/status")]
    public async Task<IActionResult> ChangeOrderSRStatus(string orderNo, [FromQuery] string targetStatus)
        => FromBiz(await w10.ChangeOrderSRStatusAsync(orderNo, targetStatus, "api"), ProjectOrderSR);
    [HttpDelete("order-srs/{orderNo}")]
    public async Task<IActionResult> DeleteOrderSR(string orderNo)
        => FromBiz(await w10.DeleteOrderSRsAsync(new[] { orderNo }), cnt => new { deleted = cnt, orderNo });

    // ── 10. Temp_PrintTemp/Index ─────────────────────────────────────────────
    [HttpGet("print-temps")]
    public async Task<IActionResult> ListPrintTemps(string? printTempCode, string? fromDate, string? toDate, string? stampMaterial, string? printTempType, string? productCode, string? flagActive, int page = 0, int pageSize = 20)
    {
        var (items, total) = await w10.SearchPrintTempsIndexAsync(printTempCode, fromDate, toDate, stampMaterial, printTempType, productCode, flagActive, page, pageSize);
        return Ok(new { total, items = items.Select(ProjectPrintTemp) });
    }
    [HttpPost("print-temps")] public async Task<IActionResult> CreatePrintTemp([FromBody] TempPrintTemp body) => FromBiz(await w10.CreatePrintTempAsync(body, "api"), ProjectPrintTemp);
    [HttpPut("print-temps/{printTempCode}")] public async Task<IActionResult> UpdatePrintTemp(string printTempCode, [FromBody] W10PrintTempPatch body) => FromBiz(await w10.UpdatePrintTempAsync(printTempCode, body, "api"), ProjectPrintTemp);
    [HttpPost("print-temps/{printTempCode}/status")] public async Task<IActionResult> ChangePrintTempStatus(string printTempCode, [FromQuery] string targetStatus) => FromBiz(await w10.ChangePrintTempStatusAsync(printTempCode, targetStatus, "api"), ProjectPrintTemp);

    // ── 11. RenderPdfToImage/Index ───────────────────────────────────────────
    [HttpGet("render-pdf")]
    public async Task<IActionResult> ListRenderPdfJobs()
        => Ok(new { items = (await w10.ListRenderPdfJobsAsync()).Select(ProjectRenderPdfJob) });
    [HttpPost("render-pdf")]
    public async Task<IActionResult> RecordRenderPdfJob([FromBody] RenderPdfJob body)
        => FromBiz(await w10.RecordRenderPdfJobAsync(body, "api"), ProjectRenderPdfJob);

    // ── 12. RptSvND_ExchangePoint/Index ──────────────────────────────────────
    [HttpGet("exchange-points")]
    public async Task<IActionResult> GetExchangePoint(string? phoneNumber)
    {
        var vm = await w10.GetExchangePointViewAsync(phoneNumber);
        return Ok(new
        {
            vm.ExchangeNo, vm.PhoneNumber, vm.TotalPoint, vm.TotalPointUsed, vm.TotalPointExpired, vm.TotalPointAvail,
            history = vm.History.Select(ProjectExchangePoint)
        });
    }
    [HttpPost("exchange-points")]
    public async Task<IActionResult> SaveExchangePoint([FromBody] ExchangePointCreateRequest body)
        => FromBiz(await w10.SaveExchangePointAsync(body, "api"), ProjectExchangePoint);

    // ── 13. RptSvND_StorePoint/Index ─────────────────────────────────────────
    [HttpGet("store-points")]
    public async Task<IActionResult> ListStorePoints(string? phoneNumber, string? programNo, int page = 0, int pageSize = 20)
    {
        var vm = await w10.SearchStorePointsIndexAsync(phoneNumber, programNo, page, pageSize);
        return Ok(new
        {
            vm.Total, vm.PhoneNumber, vm.ProgramNo,
            vm.SumTotalValPoint, vm.SumTotalValPointUsed, vm.SumTotalValPointExpired, vm.SumTotalValPointAvail,
            items = vm.Items.Select(x => new
            {
                x.Id, x.PhoneNumber, x.ProgramNoSys, x.ProgramNo, x.OrgID, x.NetworkID,
                x.TotalValPoint, x.TotalValPointUsed, x.TotalValPointExpired, x.TotalValPointAvail,
                x.ExpiryDTime, x.FlagActive, x.FlagGift, x.MST, x.NNTFullName, x.LogLUDTimeUTC, x.LogLUBy
            }),
            details = vm.Details.Select(d => new
            {
                d.Id, d.PhoneNumber, d.ProgramNoSys, d.ProductID, d.WarrantyNo, d.WarrantyDTimeUTC,
                d.ValPoint, d.mlp_ProgramNo, d.mlpdl_ProductCodeUser, d.mlpdl_ProductName
            })
        });
    }
}
