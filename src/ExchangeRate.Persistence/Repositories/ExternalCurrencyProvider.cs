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
namespace ExchangeRate.Persistence.Repositories
{
    public class ExternalCurrencyProvider : IExternalCurrencyProviderRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string? _schema;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ExternalCurrencyProvider> _logger;
        private readonly IDbConnection _dbConnection;
        private readonly HttpClient _httpClient;
        private readonly ExchangeRateDbContext _db;
        private readonly AsyncRetryPolicy _retryPolicy;
        public ExternalCurrencyProvider(
            IConfiguration configuration,
            ExchangeRateDbContext? db, 
            IHttpContextAccessor httpContextAccessor, 
            IDbConnection dbConnection,
            AsyncRetryPolicy retryPolicy
            )
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _schema = _configuration["db.schema"];
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _dbConnection = dbConnection;
            _retryPolicy = retryPolicy;

        }

        public async Task<MorphedRatesRealTime?> GetRealTimeRatesAsync(string baseCurrency)
        {
            var res = await _retryPolicy.ExecuteAsync( () =>
            {
                var realTimeRates = _configuration
                .GetSection("SimulatedExchangeService:RealTimeRates")
                .Get<MorphedRatesRealTime>();

                if (realTimeRates == null)
                    throw new Exception("Configuration value is missing or empty.");

                return Task.FromResult(realTimeRates);
            });

            return res;
        }

        public async Task<HistoricalMorphedRates?> GetHistoricalRatesAsync(string baseCurrency)
        {
            var res = await _retryPolicy.ExecuteAsync(async () =>
            {
                var section = _configuration.GetSection("SimulatedExchangeService:HistoricalRates");
                var data = section.Get<HistoricalMorphedRates>();

                if (data == null)
                    throw new Exception("Configuration value is missing or empty.");

                return Task.FromResult(data);
            });

            return res.Result;
        }
    }
}
