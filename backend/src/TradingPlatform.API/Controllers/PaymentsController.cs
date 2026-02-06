using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Payment;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IPaymentService paymentService, ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("create-order")]
    [ProducesResponseType(typeof(ApiResponse<CreateOrderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var order = await _paymentService.CreateOrderAsync(GetUserId(), request);
            return Ok(ApiResponse<CreateOrderResponse>.SuccessResponse(order));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CreateOrderResponse>.FailureResponse(ex.Message));
        }
    }

    [HttpPost("verify")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentRequest request)
    {
        try
        {
            var payment = await _paymentService.VerifyPaymentAsync(GetUserId(), request);
            return Ok(ApiResponse<PaymentDto>.SuccessResponse(payment, "Payment verified successfully"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Payment verification failed: {Message}", ex.Message);
            return BadRequest(ApiResponse<PaymentDto>.FailureResponse(ex.Message));
        }
    }

    [HttpGet("history")]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentHistory()
    {
        var payments = await _paymentService.GetPaymentHistoryAsync(GetUserId());
        return Ok(ApiResponse<List<PaymentDto>>.SuccessResponse(payments));
    }

    [HttpPost("validate-coupon")]
    [ProducesResponseType(typeof(ApiResponse<CouponValidationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ValidateCoupon([FromBody] CouponValidationRequest request)
    {
        var result = await _paymentService.ValidateCouponAsync(request);
        return Ok(ApiResponse<CouponValidationResponse>.SuccessResponse(result));
    }

    [HttpGet("subscription-plans")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<SubscriptionPlanDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubscriptionPlans()
    {
        var plans = await _paymentService.GetSubscriptionPlansAsync();
        return Ok(ApiResponse<List<SubscriptionPlanDto>>.SuccessResponse(plans));
    }

    [HttpPost("subscribe")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Subscribe([FromBody] CreateSubscriptionRequest request)
    {
        try
        {
            var payment = await _paymentService.CreateSubscriptionAsync(GetUserId(), request);
            return Ok(ApiResponse<PaymentDto>.SuccessResponse(payment, "Subscription created"));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<PaymentDto>.FailureResponse(ex.Message));
        }
    }
}
