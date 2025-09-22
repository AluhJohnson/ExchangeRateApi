using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ExchangeRate.Api.Extensions
{
    public class CustomHeaderFilter
    {
        public class AddRequiredHeaderParameter : IOperationFilter
        {
            public void Apply(OpenApiOperation operation, OperationFilterContext context)
            {
                if (operation.Parameters == null)
                    operation.Parameters = new List<OpenApiParameter>();

                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "X-API-KEY",
                    In = ParameterLocation.Header,
                    Required = false,
                    Description = "API Key (Required)"
                });
            }
        }
    }
}
