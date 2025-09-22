using System.Net;

namespace ExchangeRate.Common.DTO;
public class Response
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}