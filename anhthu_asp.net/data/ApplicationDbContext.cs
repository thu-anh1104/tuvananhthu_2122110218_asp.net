using Microsoft.EntityFrameworkCore;
using anhthu_asp.net.Models;

namespace anhthu_asp.net.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Coin> Coins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coin>().ToTable("coins");

            modelBuilder.Entity<Coin>().HasData(
                new Coin { Id = 1, Symbol = "BTC", Name = "Bitcoin", Price = 85000, Change24h = 2.5m, LastUpdated = DateTime.Now },
                new Coin { Id = 2, Symbol = "ETH", Name = "Ethereum", Price = 3200, Change24h = 1.8m, LastUpdated = DateTime.Now },
                new Coin { Id = 3, Symbol = "BNB", Name = "Binance Coin", Price = 600, Change24h = -0.5m, LastUpdated = DateTime.Now }
            );
        }
    }
}