using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using ExchangeRate.Common.DTO;
using ExchangeRate.Application.Interfaces.Repositories;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExchangeRate.Api.Controllers
{
    //[Route("api/[controller]")]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class ExchangeRateController : ControllerBase
    {
        private readonly ICurrencyRepository _currencyService;
        private readonly IExchangeRateRepository _exchangeRepo;
        
        public ExchangeRateController(
            ICurrencyRepository currencyService, 
            IExchangeRateRepository exchangeRepo
            )
        {
            _exchangeRepo = exchangeRepo;
            _currencyService = currencyService;
        }

        [HttpGet("convert")]
        [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
        [ProducesDefaultResponseType]
        public async Task<IActionResult> ConvertCurrency(string baseCurrency, string targetCurrency, decimal amount)
        {
            var rate = await _exchangeRepo.ConvertCurrency(baseCurrency, targetCurrency, amount);

            if (rate == null || rate.Code != "00") return NotFound("Rate not found.");

            return Ok(rate);
        }

        [HttpGet("convert-historical")]
        public async Task<IActionResult> ConvertHistorical(string baseCurrency, string targetCurrency, decimal amount, DateTime date)
        {
            var rate = await _exchangeRepo.ConvertHistorical(baseCurrency, targetCurrency, amount, date);

            if (rate == null || rate.Code != "00") return NotFound("Rate not found.");

            return Ok(rate);
        }

        [HttpGet("historical")]
        public async Task<IActionResult> GetHistoricalRates(string baseCurrency, string targetCurrency, DateTime start, DateTime end)
        {
            var rate = await _exchangeRepo.GetHistoricalRates(baseCurrency, targetCurrency, start, end);
            if (rate == null || rate.Code != "00") return NotFound("Rate not found.");
            return Ok(rate);
        }
    }
}
