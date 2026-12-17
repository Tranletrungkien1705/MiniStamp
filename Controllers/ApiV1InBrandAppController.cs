using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStamp.Data;
using MiniStamp.Models;
using MiniStamp.Services;

namespace MiniStamp.Controllers;

/// <summary>
/// API Mobile &amp; Đồng bộ InBrandApp (Mst_Param, Mst_IssueVoucher, Ord_OrderDL, Ord_OrderSO, Ord_OrderSR).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/inbrand-app")]
public class ApiV1InBrandAppController(IInBrandGapService gap, AppDbContext db) : ControllerBase
{
    private IActionResult FromBiz<T>(BizResult<T> r) => r.Ok ? Ok(r.Data) : r.StatusCode switch
    {
        404 => NotFound(new { errorCode = r.ErrorCode, error = r.Error }),
        409 => Conflict(new { errorCode = r.ErrorCode, error = r.Error }),
        _ => BadRequest(new { errorCode = r.ErrorCode, error = r.Error })
    };

    // ── Mst_Param & Mst_ParamPrivate ──
    [HttpGet("params")]
    public async Task<IActionResult> ListParams([FromQuery] string? scope, [FromQuery] string? q)
        => Ok(new { items = await gap.ListParamsAsync(scope, q) });

    [HttpPost("params")]
    public async Task<IActionResult> SaveParam([FromBody] MstParamConfig req)
        => FromBiz(await gap.SaveParamAsync(req, "mobile-api"));

    [HttpDelete("params/{id:int}")]
    public async Task<IActionResult> DeleteParam(int id)
        => FromBiz(await gap.DeleteParamAsync(id));

    // ── Mst_IssueVoucher + Mobile Voucher Redemption ──
    [HttpGet("vouchers")]
    [HttpGet("/api/v1/vouchers")]
    public async Task<IActionResult> ListVouchers([FromQuery] string? status, [FromQuery] string? q)
        => Ok(new { items = await gap.ListVouchersAsync(status, q) });

    [HttpPost("vouchers")]
    [HttpPost("/api/v1/vouchers")]
    public async Task<IActionResult> CreateVoucher([FromBody] VoucherCreateReq req)
        => FromBiz(await gap.CreateVoucherAsync(req, "api"));

    [HttpPost("vouchers/{id:int}/issue")]
    [HttpPost("/api/v1/vouchers/{id:int}/issue")]
    public async Task<IActionResult> IssueVoucher(int id)
        => FromBiz(await gap.TransitionVoucherAsync(id, "ISSUED", "api"));

    [HttpPost("vouchers/{id:int}/evict")]
    [HttpPost("/api/v1/vouchers/{id:int}/evict")]
    public async Task<IActionResult> EvictVoucher(int id)
        => FromBiz(await gap.TransitionVoucherAsync(id, "EVICTED", "api"));

    [HttpPost("vouchers/{id:int}/cancel")]
    [HttpPost("/api/v1/vouchers/{id:int}/cancel")]
    public async Task<IActionResult> CancelVoucher(int id)
        => FromBiz(await gap.TransitionVoucherAsync(id, "CANCELLED", "api"));

    [HttpPost("vouchers/redeem")]
    [HttpPost("/api/v1/vouchers/redeem")]
    public async Task<IActionResult> RedeemVoucher([FromBody] VoucherRedeemReq req)
        => FromBiz(await gap.RedeemVoucherAsync(req, "mobile-app"));

    [HttpGet("vouchers/redemptions")]
    public async Task<IActionResult> ListRedemptions([FromQuery] string? issueCodeSys)
        => Ok(new { items = await gap.ListRedemptionsAsync(issueCodeSys) });

    // ── Order.DL / Order.SO / Order.SR ──
    [HttpGet("orders/dl")]
    public async Task<IActionResult> ListOrderDLs([FromQuery] string? status, [FromQuery] string? q)
        => Ok(new { items = await gap.ListOrderDLsAsync(status, q) });

    [HttpPost("orders/dl")]
    public async Task<IActionResult> CreateOrderDL([FromBody] OrderDLCreateReq req)
        => FromBiz(await gap.CreateOrderDLAsync(req, "mobile-app"));

    [HttpPost("orders/dl/{id:int}/approve")]
    public async Task<IActionResult> ApproveOrderDL(int id)
        => FromBiz(await gap.TransitionOrderDLAsync(id, "APPROVED", "api"));

    [HttpPost("orders/dl/{id:int}/cancel")]
    public async Task<IActionResult> CancelOrderDL(int id)
        => FromBiz(await gap.TransitionOrderDLAsync(id, "CANCELLED", "api"));

    [HttpGet("orders/so")]
    public async Task<IActionResult> ListOrderSOs([FromQuery] string? status, [FromQuery] string? q)
        => Ok(new { items = await gap.ListOrderSOsAsync(status, q) });

    [HttpPost("orders/so")]
    public async Task<IActionResult> CreateOrderSO([FromBody] OrderSOCreateReq req)
        => FromBiz(await gap.CreateOrderSOAsync(req, "mobile-app"));

    [HttpPost("orders/so/{id:int}/approve")]
    public async Task<IActionResult> ApproveOrderSO(int id)
        => FromBiz(await gap.ApproveOrderSOAsync(id, "api"));

    [HttpGet("orders/sr")]
    public async Task<IActionResult> ListOrderSRs([FromQuery] string? status, [FromQuery] int take = 50)
    {
        var q = db.OrdOrderSRs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.OrderStatus == status.Trim());
        var items = await q.OrderByDescending(x => x.Id).Take(Math.Clamp(take, 1, 200)).ToListAsync();
        return Ok(new { items });
    }

    [HttpPost("mobile-sync")]
    public async Task<IActionResult> MobileSync()
    {
        var paramsList = await gap.ListParamsAsync(null, null);
        var activeVouchers = await gap.ListVouchersAsync("ISSUED", null);
        var dlCount = await db.OrdOrderDLs.CountAsync();
        var soCount = await db.OrdOrderSOs.CountAsync();
        var srCount = await db.OrdOrderSRs.CountAsync();
        return Ok(new
        {
            syncedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            paramCount = paramsList.Count,
            activeVoucherCount = activeVouchers.Count,
            orderCounts = new { dl = dlCount, so = soCount, sr = srCount },
            @params = paramsList,
            vouchers = activeVouchers
        });
    }

    // ── InvInventoryDVP & InvInventoryManufacturedID under /api/v1/inbrand-app/* ──
    [HttpGet("dvp-inventory")]
    public async Task<IActionResult> GetDvpInventory([FromQuery] string? productCode, [FromQuery] string? invCode)
        => Ok(await gap.GetDvpBalanceOverviewAsync(productCode, invCode));

    [HttpPost("dvp-inventory/out")]
    public async Task<IActionResult> SaveDvpInventoryOut([FromBody] DvpOutSaveReq req)
        => FromBiz(await gap.SaveDvpOutAsync(req, "mobile-app"));

    [HttpGet("manufactured-ids")]
    public async Task<IActionResult> ListManufacturedIds(
        [FromQuery] string? lineCode, [FromQuery] string? shiftCode, [FromQuery] string? boxNo,
        [FromQuery] string? flagCompleted, [FromQuery] string? flagBroken, [FromQuery] string? q)
        => Ok(new { items = await gap.ListManufacturedIdsAsync(lineCode, shiftCode, boxNo, flagCompleted, flagBroken, q) });

    [HttpPost("manufactured-ids")]
    public async Task<IActionResult> AddManufacturedId([FromBody] MfgIdAddReq req)
        => FromBiz(await gap.AddManufacturedIdAsync(req, "mobile-app"));
}
