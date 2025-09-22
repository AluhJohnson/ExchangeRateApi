using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Exchangeate.Application.Validaor;

namespace ExchangeRate.Application.Config;

public static class RegisterFluentValidationServices
{
    public static IServiceCollection AddFluentValidationServices(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();

        services.AddValidatorsFromAssemblyContaining<ConvertRequestValidator>();

        return services;
    }
}