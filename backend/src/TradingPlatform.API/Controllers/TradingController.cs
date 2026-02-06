using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPlatform.Application.DTOs.Common;
using TradingPlatform.Application.DTOs.Trading;
using TradingPlatform.Application.Interfaces;

namespace TradingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TradingController : ControllerBase
{
    private readonly ITradingService _tradingService;
    private readonly ILogger<TradingController> _logger;

    public TradingController(ITradingService tradingService, ILogger<TradingController> logger)
    {
        _tradingService = tradingService;
        _logger = logger;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("portfolio")]
    [ProducesResponseType(typeof(ApiResponse<PortfolioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPortfolio()
    {
        var portfolio = await _tradingService.GetPortfolioAsync(GetUserId());
        return Ok(ApiResponse<PortfolioDto>.SuccessResponse(portfolio));
    }

    [HttpPost("portfolio/initialize")]
    [ProducesResponseType(typeof(ApiResponse<PortfolioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> InitializePortfolio()
    {
        var portfolio = await _tradingService.InitializePortfolioAsync(GetUserId());
        return Ok(ApiResponse<PortfolioDto>.SuccessResponse(portfolio, "Portfolio initialized with ₹1,00,000"));
    }

    [HttpPost("buy")]
    [ProducesResponseType(typeof(ApiResponse<TradeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> BuyStock([FromBody] TradeRequest request)
    {
        var result = await _tradingService.BuyStockAsync(GetUserId(), request);
        if (!result.Success)
            return BadRequest(ApiResponse<TradeResponse>.FailureResponse(result.Message));
        return Ok(ApiResponse<TradeResponse>.SuccessResponse(result, "Buy order executed"));
    }

    [HttpPost("sell")]
    [ProducesResponseType(typeof(ApiResponse<TradeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SellStock([FromBody] TradeRequest request)
    {
        var result = await _tradingService.SellStockAsync(GetUserId(), request);
        if (!result.Success)
            return BadRequest(ApiResponse<TradeResponse>.FailureResponse(result.Message));
        return Ok(ApiResponse<TradeResponse>.SuccessResponse(result, "Sell order executed"));
    }

    [HttpGet("history")]
    [ProducesResponseType(typeof(ApiResponse<List<TradeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTradeHistory([FromQuery] int? limit = null)
    {
        var trades = await _tradingService.GetTradeHistoryAsync(GetUserId(), limit);
        return Ok(ApiResponse<List<TradeDto>>.SuccessResponse(trades));
    }

    [HttpGet("leaderboard")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<LeaderboardEntryDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int limit = 10)
    {
        var leaderboard = await _tradingService.GetLeaderboardAsync(limit);
        return Ok(ApiResponse<List<LeaderboardEntryDto>>.SuccessResponse(leaderboard));
    }

    [HttpGet("quote/{symbol}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<StockQuoteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStockQuote(string symbol)
    {
        var quote = await _tradingService.GetStockQuoteAsync(symbol);
        if (quote == null)
            return NotFound(ApiResponse<StockQuoteDto>.FailureResponse("Stock not found"));
        return Ok(ApiResponse<StockQuoteDto>.SuccessResponse(quote));
    }

    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<StockSearchResult>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchStocks([FromQuery] string query)
    {
        var results = await _tradingService.SearchStocksAsync(query);
        return Ok(ApiResponse<List<StockSearchResult>>.SuccessResponse(results));
    }

    [HttpPost("portfolio/reset")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ResetPortfolio()
    {
        await _tradingService.ResetPortfolioAsync(GetUserId());
        return Ok(ApiResponse<bool>.SuccessResponse(true, "Portfolio reset to ₹1,00,000"));
    }
}
