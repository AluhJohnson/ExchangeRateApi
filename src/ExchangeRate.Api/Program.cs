using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using ExchangeRate.Application.Config;
using ExchangeRate.Persistence.Repositories;
using ExchangeRate.Persistence;
using ExchangeRate.Api;
using static ExchangeRate.Api.Extensions.CustomHeaderFilter;
using ExchangeRate.Api.Extensions;
using ExchangeRate.Common.Handlers;
using ExchangeRate.Application.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var _config = builder.Configuration;

// Add services to the container.
Log.Logger = SerilogConfig.Configure();
builder.Host.UseSerilog();
builder.Services.AddLogging(opt =>
{
    opt.AddConsole();
    opt.AddDebug();
});
builder.Services.AddCors();
builder.Services.AddResponseCompression();
builder.Services.AddRepository();

var connectionString = builder.Configuration.GetConnectionString("ExchangeRateDbContext");

builder.Services.AddDbContext<ExchangeRateDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ExchangeRateDbContext")));

//builder.Services.AddScoped<IExchangeateApiDbContext>(provider => provider.GetRequiredService<ExchangeRateDbContext>());

builder.Services.AddRepository();
builder.Services.AddMediatR(typeof(APIRoot).Assembly);

builder.Services.AddHttpContextAccessor();
// Dapper � Add a scoped DB connection
builder.Services.AddScoped<IDbConnection>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("ExchangeRateDbContext");
    return new SqlConnection(connectionString);
});

builder.Services.AddApiVersioning(opt =>
{
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.ReportApiVersions = true;
});

builder.Services.AddControllers();
builder.Services.AddDateOnlyTimeOnlyStringConverters();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo() { Title = "ExchangeateApi Ticketing Service", Version = "v1" });
    c.UseDateOnlyTimeOnlyStringConverters();
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please insert the bearer token into this field",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    c.OperationFilter<AddRequiredHeaderParameter>();

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

builder.Services.AddAppClientSettings(_config);
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = false;
    options.SuppressInferBindingSourcesForParameters = false;
    options.SuppressConsumesConstraintForFormFileParameters = true;
});

#region JWT Token

var appSettingsSection = builder.Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(30),
        ValidateIssuerSigningKey = true,
        //ValidIssuer = authSettings?.ApiUrl,
        //ValidAudience = authSettings?.Audiences,
        //IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

#endregion

#region Redis Connection Configuration

#endregion

var app = builder.Build();
//app.UseRateLimiter();

AppSettingsHelper.AppSettingsConfigure(app.Services.GetRequiredService<IConfiguration>());
app.UseMiddleware<ApiKeyMiddleware>();
// Configure the HTTP request pipeline.
app.UseStaticFiles();
app.UseDefaultFiles("/index.html");
// Use rate limiting middleware
if (!app.Configuration.GetValue<bool>("IsLive"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseExceptionHandler("/Error");
}
else
{
    
}

app.UseCors(corsPolicyBuilder =>
{
    corsPolicyBuilder.AllowAnyHeader();
    corsPolicyBuilder.AllowAnyMethod();
    corsPolicyBuilder.AllowAnyOrigin();
});

app.UseHeaderMiddleware();
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();
app.MapControllers();

app.ConfigureCustomExceptionMiddleware();

//app.UseIpRateLimiting();

app.Run();