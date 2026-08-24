using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace QuantPlatform.Infrastructure.MarketData.AlphaVantage
{
    public class AlphaVantageDailyResponse
    {
        [JsonPropertyName("Meta Data")]
        public AlphaVantageMetaData MetaData { get; set; }

        [JsonPropertyName("Time Series (Daily)")]
        public Dictionary<string, AlphaVantageDailyPrice> TimeSeries { get; set; }
    }
}
