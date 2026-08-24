using System.Text.Json.Serialization;

namespace QuantPlatform.Infrastructure.MarketData.AlphaVantage;

public class AlphaVantageDailyPrice
{
    [JsonPropertyName("1. open")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal Open { get; set; }

    [JsonPropertyName("2. high")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal High { get; set; }

    [JsonPropertyName("3. low")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal Low { get; set; }

    [JsonPropertyName("4. close")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public decimal Close { get; set; }

    [JsonPropertyName("5. volume")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Volume { get; set; }
}