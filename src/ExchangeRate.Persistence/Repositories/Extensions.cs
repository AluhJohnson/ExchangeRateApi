using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Polly.Retry;
using Polly;
using ExchangeRate.Application.BaseHelpers;
using ExchangeRate.Application.Interfaces.Repositories;
using ExchangeRate.Application.EventStore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace ExchangeRate.Persistence.Repositories
{
    public static class Extensions
    {
        public static IServiceCollection AddRepository(this IServiceCollection services)
        {
            services.AddScoped<HttpContextServiceClient>();
            services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<ICurrencyRepository, CurrencyService>();
            services.AddScoped<IExternalCurrencyProviderRepository, ExternalCurrencyProvider>();
            services.AddScoped<IExchangeRateRepository, ExchangeRateService>();
            services.AddHostedService<RealTimeRateFetcherJob>();
            //services.AddHostedService<RealTimeRateFetcherJob>();
            //services.AddTransient<IErrorLogger, ErrorLoggerService>();
            // Register the retry policy
            services.AddSingleton<AsyncRetryPolicy>(sp =>
            Policy
            .Handle<Exception>()
            //.Handle<HttpRequestException>()
            .WaitAndRetryAsync(3, retryAttempt =>
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
            ));


            //services.AddRateLimiter(options =>
            //{
            //    options.AddFixedWindowLimiter("fixed", limiterOptions =>
            //    {
            //        limiterOptions.Window = TimeSpan.FromSeconds(10);
            //        limiterOptions.PermitLimit = 5;
            //        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            //        limiterOptions.QueueLimit = 2;
            //    });
            //});

            return services;
        }
    }
}
