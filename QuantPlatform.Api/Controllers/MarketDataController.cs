using Microsoft.AspNetCore.Mvc;
using QuantPlatform.Application.MarketData;

namespace QuantPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketDataController : ControllerBase
{
    private readonly IMarketDataProvider _marketDataProvider;

    public MarketDataController(
        IMarketDataProvider marketDataProvider)
    {
        _marketDataProvider = marketDataProvider;
    }

    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetDailyPrices(
        string symbol,
        CancellationToken cancellationToken)
    {
        var candles = await _marketDataProvider.GetDailyPricesAsync(
            symbol,
            cancellationToken);

        return Ok(candles);
    }
}