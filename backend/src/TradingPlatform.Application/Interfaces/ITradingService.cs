using TradingPlatform.Application.DTOs.Trading;

namespace TradingPlatform.Application.Interfaces;

public interface ITradingService
{
    Task<PortfolioDto> GetPortfolioAsync(int userId);
    Task<PortfolioDto> InitializePortfolioAsync(int userId);
    Task<TradeResponse> BuyStockAsync(int userId, TradeRequest request);
    Task<TradeResponse> SellStockAsync(int userId, TradeRequest request);
    Task<List<TradeDto>> GetTradeHistoryAsync(int userId, int? limit = null);
    Task<List<LeaderboardEntryDto>> GetLeaderboardAsync(int limit = 10);
    Task<StockQuoteDto?> GetStockQuoteAsync(string symbol);
    Task<List<StockSearchResult>> SearchStocksAsync(string query);
    Task ResetPortfolioAsync(int userId);
}
