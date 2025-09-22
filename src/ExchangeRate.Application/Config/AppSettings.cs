using System.ComponentModel.DataAnnotations;

namespace ExchangeRate.Application.Config;

public class AppSettings
{
    public string XAPIKey { get; set; } = string.Empty;
}