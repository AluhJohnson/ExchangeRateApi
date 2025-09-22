using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ExchangeRate.Domain.Models
{
    public class MorphedRatesRealTime
    {
        [JsonPropertyName("base")]
        public string Base { get; set; }
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public class HistoricalMorphedRates
    {
        [JsonPropertyName("base")]
        public string Base { get; set; }

        [JsonPropertyName("target")]
        public string Target { get; set; }

        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public class RealTimeRatesResponse
    {
        public static IEnumerable <MorphedRatesRealTime> RealTimeRates()
        {
            return new List<MorphedRatesRealTime>
            {
                new MorphedRatesRealTime
                {
                    Base = "USD",
                    Date = new DateTime(2025, 4, 10),
                    Rates = new Dictionary<string, decimal>
                    {
                        { "GBP", 0.80m },
                        { "EUR", 0.92m },
                        { "JPY", 155.00m }
                    }
                }
            };
        }

        public static IEnumerable<HistoricalMorphedRates> HistoricalRates()
        {
            return new List<HistoricalMorphedRates>
            {
                new HistoricalMorphedRates
                {
                    Base = "USD",
                    Target = "GBP",
                    Rates = new Dictionary<string, decimal>
                    {
                        { "2025-04-01", 0.79m },
                        { "2025-04-02", 0.80m },
                        { "2025-04-03", 0.81m },
                        { "2025-04-04", 0.80m },
                        { "2025-04-05", 0.795m }
                    }
                }
            };
        }
    }
}
