using System.Text.Json.Serialization;

namespace MoneyAppSimple
{
    public class ExchangeRate
    {
        public Currency Currency { get; set; }
        public string Symbol { get; set; } = "";
        public string Flag { get; set; } = "";
        public decimal RateToMDL { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class ExchangeRateResponse
    {
        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }
}