using QuantPlatform.Domain.Entities;

namespace QuantPlatform.Application.MarketData;

public interface IMarketDataProvider
{
    Task<IReadOnlyCollection<MarketCandle>> GetDailyPricesAsync(
        string symbol,
        CancellationToken cancellationToken = default);
}