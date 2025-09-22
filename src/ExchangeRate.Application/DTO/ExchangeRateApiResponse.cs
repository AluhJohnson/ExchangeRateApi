namespace ExchangeRate.Application.DTO;

public class ExchangeRateApiApiResponse<T>
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<T>? Data { get; set; } 
}