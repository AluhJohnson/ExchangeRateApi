using Serilog;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace ExchangeRate.Application.Config;

public static class SerilogConfig
{
    public static Serilog.ILogger Configure()
    {
        Log.Logger = new LoggerConfiguration().MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File("log/ExchangeateApi_logs.txt", rollingInterval: RollingInterval.Hour).CreateLogger();

        return Log.Logger;
    }
}