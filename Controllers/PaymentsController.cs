using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController(PaymentService paymentService) : ControllerBase
{
    private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "System";

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string provider = "",
        [FromQuery] string status = "",
        [FromQuery] string dateFilter = "",
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] string search = "")
        => Ok(await paymentService.GetTransactionsAsync(page, pageSize, provider, status, dateFilter, fromDate, toDate, search));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tx = await paymentService.GetTransactionByIdAsync(id);
        return tx is null ? NotFound(new ApiResponse<string>(false, "Transaction not found.")) : Ok(new ApiResponse<PaymentTransactionDto>(true, "OK", tx));
    }

    [HttpGet("invoice/{invoiceId:int}")]
    public async Task<IActionResult> GetByInvoice(int invoiceId)
        => Ok(new ApiResponse<List<PaymentTransactionDto>>(true, "OK", await paymentService.GetByInvoiceAsync(invoiceId)));

    [HttpGet("reports")]
    public async Task<IActionResult> GetReports([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        => Ok(new ApiResponse<PaymentReportDto>(true, "OK", await paymentService.GetReportsAsync(fromDate, toDate)));

    [HttpPost("cash")]
    public async Task<IActionResult> RecordCash([FromBody] CreateCashPaymentRequest req)
    {
        var res = await paymentService.RecordCashPaymentAsync(req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("aurapay/create")]
    public async Task<IActionResult> CreateAuraPay([FromBody] CreateGatewayPaymentRequest req)
    {
        var res = await paymentService.CreateAuraPayOrderAsync(req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("cashfree/create")]
    public async Task<IActionResult> CreateCashfree([FromBody] CreateGatewayPaymentRequest req)
    {
        var res = await paymentService.CreateCashfreeOrderAsync(req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("{id:int}/submit-utr")]
    public async Task<IActionResult> SubmitUtr(int id, [FromBody] SubmitUtrRequest req)
    {
        var res = await paymentService.SubmitAuraPayUtrAsync(id, req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("{id:int}/verify-settlement")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> VerifySettlement(int id, [FromBody] VerifySettlementRequest req)
    {
        var res = await paymentService.VerifySettlementAsync(id, req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("{id:int}/fail")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> MarkFailed(int id, [FromBody] MarkFailedRequest req)
    {
        var res = await paymentService.MarkFailedAsync(id, req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [HttpPost("{id:int}/refund")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> InitiateRefund(int id, [FromBody] InitiateRefundRequest req)
    {
        var res = await paymentService.InitiateRefundAsync(id, req, CurrentUserName);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [AllowAnonymous]
    [HttpPost("aurapay/webhook")]
    public async Task<IActionResult> AuraPayWebhook([FromBody] GatewayWebhookRequest req)
    {
        var sig = Request.Headers["X-AuraPay-Signature"].FirstOrDefault();
        var res = await paymentService.ProcessWebhookAsync("AuraPay", req, sig);
        return res.Success ? Ok(res) : BadRequest(res);
    }

    [AllowAnonymous]
    [HttpPost("cashfree/webhook")]
    public async Task<IActionResult> CashfreeWebhook([FromBody] GatewayWebhookRequest req)
    {
        var sig = Request.Headers["X-Cashfree-Signature"].FirstOrDefault();
        var res = await paymentService.ProcessWebhookAsync("Cashfree", req, sig);
        return res.Success ? Ok(res) : BadRequest(res);
    }
}
