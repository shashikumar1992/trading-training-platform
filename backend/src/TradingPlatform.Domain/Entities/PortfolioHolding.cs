using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class PortfolioHolding : BaseEntity
{
    public int PortfolioId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal InvestedAmount { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal ProfitLoss { get; set; }
    public decimal ProfitLossPercentage { get; set; }

    // Navigation properties
    public virtual VirtualTradingPortfolio Portfolio { get; set; } = null!;
}
