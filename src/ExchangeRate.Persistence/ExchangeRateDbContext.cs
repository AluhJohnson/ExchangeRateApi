using Microsoft.EntityFrameworkCore;
using ExchangeRate.Domain.Models;

namespace ExchangeRate.Persistence
{
    public class ExchangeRateDbContext : DbContext//, IExchangeRateDbContext
    {
        public DbSet<ExchangeRateTbl> ExchangeRates { get; set; }

        public ExchangeRateDbContext(DbContextOptions<ExchangeRateDbContext> options)
       : base(options) { }

    }
}
