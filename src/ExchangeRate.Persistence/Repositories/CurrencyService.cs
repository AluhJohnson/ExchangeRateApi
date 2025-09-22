using Microsoft.Extensions.Logging;
using ExchangeRate.Application.Interfaces.Repositories;
using ExchangeRate.Domain.Models;
namespace ExchangeRate.Persistence.Repositories
{
    public class CurrencyService : ICurrencyRepository
    {
        private readonly ExchangeRateDbContext _dbContext;
        private readonly IExternalCurrencyProviderRepository _externalProvider;
        private readonly ILogger<CurrencyService> _logger;

        public CurrencyService(
            ExchangeRateDbContext dbContext,
            IExternalCurrencyProviderRepository externalProvider,
            ILogger<CurrencyService> logger
            )
        {
            _dbContext = dbContext;
            _externalProvider = externalProvider;
            _logger = logger;
        }

        public async Task FetchAndStoreRealTimeRatesAsync()
        {
            try
            {
                var response = await _externalProvider.GetRealTimeRatesAsync("USD"); // base currency
                var entities = new List<ExchangeRateTbl>();
                if (response != null)
                {
                    foreach (var rate in response.Rates)
                    {
                        var entity = new ExchangeRateTbl
                        {
                            BaseCurrency = response.Base,
                            TargetCurrency = rate.Key,
                            Rate = rate.Value,
                            TimestampUtc = DateTime.UtcNow.Date,
                            IsRealTime = true,
                            Source = "external : GetRealTimeRatesAsync"
                        };
                        entities.Add(entity);
                    }

                    _ = _dbContext.ExchangeRates.AddRangeAsync(entities);

                    var s = await _dbContext.SaveChangesAsync();
                }
                else
                {
                    _logger.LogWarning("No data returned from external provider.");
                }
            }
            catch (Exception ex)
            {

            }
        }

        public async Task FetchAndStoreHistoricalRatesAsync()
        {
            var response = await _externalProvider.GetHistoricalRatesAsync("USD"); // base currency

            if (response != null)
            {
                foreach (var rate in response.Rates)
                {
                    var entity = new ExchangeRateTbl
                    {
                        BaseCurrency = response.Base,
                        TargetCurrency = rate.Key,
                        Rate = rate.Value,
                        TimestampUtc = DateTime.UtcNow.Date,
                        IsRealTime = false
                    };

                    _dbContext.ExchangeRates.Add(entity);
                }

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning("No data returned from external provider.");
            }
        }
    }
}
