using ExchangeRate.Application.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ExchangeRate.Application.EventStore
{
    public class RealTimeRateFetcherJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RealTimeRateFetcherJob> _logger;

        public RealTimeRateFetcherJob(
            IServiceProvider serviceProvider,
            ILogger<RealTimeRateFetcherJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("RealTimeRateFetcherJob is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Fetching real-time exchange rates...");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var currencyService = scope.ServiceProvider.GetRequiredService<ICurrencyRepository>();
                        await currencyService.FetchAndStoreRealTimeRatesAsync();
                    }

                    _logger.LogInformation("Real-time exchange rates fetched and stored.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while fetching/storing exchange rates.");
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }

            _logger.LogInformation("RealTimeRateFetcherJob is stopping.");
        }
    }


}
