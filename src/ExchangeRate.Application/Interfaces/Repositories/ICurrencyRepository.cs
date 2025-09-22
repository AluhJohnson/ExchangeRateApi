namespace ExchangeRate.Application.Interfaces.Repositories
{
    public interface ICurrencyRepository
    {
        Task FetchAndStoreRealTimeRatesAsync();
    }
}
