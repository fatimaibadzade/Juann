using juan.Models;
using juan.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace juan.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Variant> Variants => Set<Variant>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ConfigureCart();

            builder.Entity<Product>().Property(product => product.Price).HasColumnType("decimal(18,2)");
            builder.Entity<Order>().Property(order => order.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Entity<OrderItem>().Property(item => item.UnitPrice).HasColumnType("decimal(18,2)");
        }
    }
}