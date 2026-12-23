using Microsoft.EntityFrameworkCore;
using FlowerDelivery.Models;

namespace FlowerDelivery.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Bouquet> Bouquets { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=dbsrv\\ZH2026;Database=FlowerDeliveryDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}