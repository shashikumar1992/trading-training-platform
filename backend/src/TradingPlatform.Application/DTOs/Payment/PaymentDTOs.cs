using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Application.DTOs.Payment;

public class CreateOrderRequest
{
    public int CourseId { get; set; }
    public string? CouponCode { get; set; }
}

public class CreateOrderResponse
{
    public string OrderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public string KeyId { get; set; } = string.Empty;
    public decimal? DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
}

public class VerifyPaymentRequest
{
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string RazorpayPaymentId { get; set; } = string.Empty;
    public string RazorpaySignature { get; set; } = string.Empty;
    public int CourseId { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? CourseId { get; set; }
    public string? CourseTitle { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? Description { get; set; }
    public string? CouponCode { get; set; }
    public decimal? DiscountAmount { get; set; }
}

public class SubscriptionPlanDto
{
    public string PlanId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public decimal AnnualPrice { get; set; }
    public List<string> Features { get; set; } = new();
}

public class CreateSubscriptionRequest
{
    public string PlanId { get; set; } = string.Empty;
    public bool IsAnnual { get; set; }
}

public class CouponValidationRequest
{
    public string CouponCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class CouponValidationResponse
{
    public bool IsValid { get; set; }
    public string? Message { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
}
