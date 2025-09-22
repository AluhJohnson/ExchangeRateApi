using ExchangeRate.Common.Generic;
using ExchangeRate.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeRate.Application.Interfaces.Repositories
{
    public interface IExchangeRateRepository
    {
        Task<Response<object>> ConvertCurrency(string baseCurrency, string targetCurrency, decimal amount);
        Task<Response<object>> ConvertHistorical(string baseCurrency, string targetCurrency, decimal amount, DateTime date);
        Task<Response<IEnumerable<ExchangeRateTbl>>> GetHistoricalRates(string baseCurrency, string targetCurrency, DateTime start, DateTime end);
    }
}
