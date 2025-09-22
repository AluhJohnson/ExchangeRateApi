using Microsoft.AspNetCore.Http;
using ExchangeRate.Application.Interfaces.Repositories;

namespace ExchangeRate.Application.BaseHelpers;

public class HttpContextServiceClient
{
    public HttpContextServiceClient(ICurrencyRepository currencyService, IHttpContextAccessor contextAccessor)
    {
        this.currencyService = currencyService;
        this.contextAccessor = contextAccessor;
    }

    // Public properties for encapsulation
    public IHttpContextAccessor? contextAccessor { get; }
    public ICurrencyRepository? currencyService { get; set; }
}