using TradingPlatform.Domain.Enums;

namespace TradingPlatform.Application.DTOs.Trading;

public class PortfolioDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal InitialBalance { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal TotalInvested { get; set; }
    public decimal TotalProfitLoss { get; set; }
    public decimal TotalProfitLossPercentage { get; set; }
    public decimal PortfolioValue { get; set; }
    public List<HoldingDto> Holdings { get; set; } = new();
}

public class HoldingDto
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal AveragePrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal InvestedAmount { get; set; }
    public decimal CurrentValue { get; set; }
    public decimal ProfitLoss { get; set; }
    public decimal ProfitLossPercentage { get; set; }
}

public class TradeRequest
{
    public string Symbol { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class TradeResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public TradeDto? Trade { get; set; }
}

public class TradeDto
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public TradeType TradeType { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime TradeDate { get; set; }
}

public class StockQuoteDto
{
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercentage { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Open { get; set; }
    public decimal PreviousClose { get; set; }
    public long Volume { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public decimal TotalProfitLoss { get; set; }
    public decimal TotalProfitLossPercentage { get; set; }
    public decimal PortfolioValue { get; set; }
    public int TotalTrades { get; set; }
}

public class StockSearchResult
{
    public string Symbol { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Exchange { get; set; } = string.Empty;
}
