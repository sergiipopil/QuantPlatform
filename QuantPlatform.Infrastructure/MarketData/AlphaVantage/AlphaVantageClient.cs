using System.Globalization;
using System.Net.Http.Json;
using QuantPlatform.Application.MarketData;
using QuantPlatform.Domain.Entities;

namespace QuantPlatform.Infrastructure.MarketData.AlphaVantage;

public class AlphaVantageClient : IMarketDataProvider
{
    private readonly HttpClient _httpClient;
    private readonly AlphaVantageOptions _options;

    public AlphaVantageClient(
        HttpClient httpClient,
        AlphaVantageOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<IReadOnlyCollection<MarketCandle>> GetDailyPricesAsync(
        string symbol,
        CancellationToken cancellationToken = default)
    {
        var url =
            $"query?function=TIME_SERIES_DAILY" +
            $"&symbol={symbol}" +
            $"&outputsize=compact" +
            $"&apikey={_options.ApiKey}";

        var response = await _httpClient.GetFromJsonAsync<AlphaVantageDailyResponse>(
            url,
            cancellationToken);

        if (response?.TimeSeries == null)
        {
            return Array.Empty<MarketCandle>();
        }

        var candles = response.TimeSeries
            .Select(x => new MarketCandle
            {
                OpenTime = DateTimeOffset.Parse(
                    x.Key,
                    CultureInfo.InvariantCulture),

                Open = x.Value.Open,
                High = x.Value.High,
                Low = x.Value.Low,
                Close = x.Value.Close,
                Volume = x.Value.Volume
            })
            .OrderBy(x => x.OpenTime)
            .ToList();

        return candles;
    }
}