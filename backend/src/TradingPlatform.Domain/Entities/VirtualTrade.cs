using TradingPlatform.Domain.Common;
using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Domain.Entities;

public class VirtualTrade : BaseEntity
{
    public int PortfolioId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public TradeType TradeType { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime TradeDate { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual VirtualTradingPortfolio Portfolio { get; set; } = null!;
}
