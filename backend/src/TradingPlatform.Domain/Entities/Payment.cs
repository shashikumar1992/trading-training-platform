using TradingPlatform.Domain.Common;
using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Domain.Entities;

public class Payment : BaseEntity
{
    public int UserId { get; set; }
    public int? CourseId { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
    public string? RazorpayOrderId { get; set; }
    public string? RazorpayPaymentId { get; set; }
    public string? RazorpaySignature { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
    public string? CouponCode { get; set; }
    public decimal? DiscountAmount { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Course? Course { get; set; }
}
