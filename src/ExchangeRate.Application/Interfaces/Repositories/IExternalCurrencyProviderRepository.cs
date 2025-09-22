using ExchangeRate.Domain.Models;

namespace ExchangeRate.Application.Interfaces.Repositories
{
    public interface IExternalCurrencyProviderRepository
    {
        Task<MorphedRatesRealTime?> GetRealTimeRatesAsync(string baseCurrency);
        Task<HistoricalMorphedRates?> GetHistoricalRatesAsync(string baseCurrency);
    }
}
