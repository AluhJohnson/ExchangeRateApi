using ExchangeRate.Common.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Text;

namespace ExchangeRate.Application.Middlewares
{
    public class HeaderMiddleware
    {
        private readonly RequestDelegate _next;

        public HeaderMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            //var fullUrl = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
            var Host = $"{context.Request.Host}";
            var path = $"{context.Request.Path}";

            if (path.Contains("HealthChecks"))
            { }
            else
            {
                // Check if the "Client-ID" header is present
                //if (!context.Request.Headers.ContainsKey("Client-Id"))
                if (!context.Request.Headers.ContainsKey("X-API-KEY"))
                {
                    await WriteResponseAsync(context, "Invalid API Key", 401, true);
                    return;
                }
                // Extract client ID from the "Client-ID" header
                //var clientId = context.Request.Headers["Client-ID"].ToString();
                var clientId = context.Request.Headers["X-API-KEY"].ToString();
                var configuration = context.RequestServices.GetRequiredService<IConfiguration>();

                if (clientId != configuration["AppSettings:XAPIKey"])
                {
                    await WriteResponseAsync(context, "Invalid API Key", 401, true);
                    return;
                }
            }

            // Call the next middleware in the pipeline
            await _next(context);
        }
        private async Task WriteResponseAsync(HttpContext context, string message, int code, bool hasError)
        {
            var output = new Response
            {
                StatusCode = code,
                Message = message,
            };

            string responseString = JsonConvert.SerializeObject(output);
            byte[] responseBytes = Encoding.UTF8.GetBytes(responseString);
            context.Response.StatusCode = 401;
            await context.Response.Body.WriteAsync(responseBytes, 0, responseBytes.Length);
        }
    }
}
