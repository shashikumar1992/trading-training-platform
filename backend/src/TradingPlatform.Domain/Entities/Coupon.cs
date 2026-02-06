using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public decimal? MinPurchaseAmount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int? MaxUsageCount { get; set; }
    public int CurrentUsageCount { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}
