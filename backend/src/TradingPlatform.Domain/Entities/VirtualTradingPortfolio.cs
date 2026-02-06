using TradingPlatform.Domain.Common;

namespace TradingPlatform.Domain.Entities;

public class VirtualTradingPortfolio : BaseEntity
{
    public int UserId { get; set; }
    public decimal InitialBalance { get; set; } = 100000m; // ₹1,00,000
    public decimal CurrentBalance { get; set; } = 100000m;
    public decimal TotalInvested { get; set; } = 0;
    public decimal TotalProfitLoss { get; set; } = 0;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<VirtualTrade> Trades { get; set; } = new List<VirtualTrade>();
    public virtual ICollection<PortfolioHolding> Holdings { get; set; } = new List<PortfolioHolding>();
}
