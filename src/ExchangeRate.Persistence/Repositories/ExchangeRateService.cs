using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Polly.Retry;
using System.Data;
using ExchangeRate.Application.Interfaces.Repositories;
using ExchangeRate.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExchangeRate.Common.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Http.HttpResults;
namespace ExchangeRate.Persistence.Repositories
{
    public class ExchangeRateService : IExchangeRateRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ExternalCurrencyProvider> _logger;
        private readonly IDbConnection _dbConnection;
        private readonly HttpClient _httpClient;
        private readonly ExchangeRateDbContext _db;
        private readonly AsyncRetryPolicy _retryPolicy;
        public ExchangeRateService(
            IConfiguration configuration,
            ExchangeRateDbContext? db, 
            IHttpContextAccessor httpContextAccessor, 
            IDbConnection dbConnection,
            AsyncRetryPolicy retryPolicy
            )
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _dbConnection = dbConnection;
            _retryPolicy = retryPolicy;

        }

        [ProducesDefaultResponseType]
        public async Task<Response<object>> ConvertCurrency(string baseCurrency, string targetCurrency, decimal amount)
        {
            var rate = await _db.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency && r.TargetCurrency == targetCurrency && r.IsRealTime)
                .OrderByDescending(r => r.Date)
                .FirstOrDefaultAsync();

            var result = amount * rate.Rate;
            return new Response<object> { Code = "00", Message = "", Data = new { baseCurrency, targetCurrency, amount, converted = result } };
        }

        [HttpGet("convert-historical")]
        public async Task<Response<object>> ConvertHistorical(string baseCurrency, string targetCurrency, decimal amount, DateTime date)
        {
            var rate = await _db.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency && r.TargetCurrency == targetCurrency && r.Date.Date == date.Date)
                .FirstOrDefaultAsync();

            if (rate == null) return new Response<object> { Code = "99", Message = "Rate not found."};

            var result = amount * rate.Rate;
            return new Response<object> { Code = "00", Message = "", Data = new { baseCurrency, targetCurrency, amount, date, converted = result } };
        }

        [HttpGet("historical")]
        public async Task<Response<IEnumerable<ExchangeRateTbl>>> GetHistoricalRates(string baseCurrency, string targetCurrency, DateTime start, DateTime end)
        {
            var rates = await _db.ExchangeRates
                .Where(r => r.BaseCurrency == baseCurrency && r.TargetCurrency == targetCurrency && r.Date >= start && r.Date <= end)
                .OrderBy(r => r.Date)
                .ToListAsync();

            return new Response<IEnumerable<ExchangeRateTbl>> { Code = rates.Any() ? "00" : "99", Message = rates.Any() ? $"{rates.Count} record(s) found" : "Not found", Data = rates };
        }
    }
}
