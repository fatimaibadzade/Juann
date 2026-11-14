using juan.Data.SeedData;
using juan.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace juan.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Basket> Baskets { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Автоматически применяет все IEntityTypeConfiguration из папки Configurations
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Глобальный фильтр для Soft Delete
            builder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            builder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);

            // Seed Data
            CategorySeedData.Seed(builder);
            ProductSeedData.Seed(builder);
        }
    }
}