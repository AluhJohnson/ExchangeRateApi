using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRate.Domain.Models
{
    public class ExchangeRateTbl
	{
        public int Id { get; set; }
        public string BaseCurrency { get; set; }
        public string TargetCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime TimestampUtc { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string Source { get; set; }
        public bool IsRealTime { get; set; }
    }
}
