using juan.Data.SeedData;
using juan.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace juan.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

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

            builder.Entity<Category>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            });

            builder.Entity<Product>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Price).HasPrecision(18, 2);
                entity.Property(x => x.DiscountPrice).HasPrecision(18, 2);
                entity.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(2000);
                entity.HasOne(x => x.Category)
                    .WithMany(x => x.Products)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Basket>(entity =>
            {
                entity.HasIndex(x => x.AppUserId).IsUnique();
                entity.HasOne(x => x.AppUser)
                    .WithOne(x => x.Basket)
                    .HasForeignKey<Basket>(x => x.AppUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BasketItem>(entity =>
            {
                entity.HasIndex(x => new { x.BasketId, x.ProductId }).IsUnique();
                entity.HasOne(x => x.Basket)
                    .WithMany(x => x.BasketItems)
                    .HasForeignKey(x => x.BasketId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Order>(entity =>
            {
                entity.Property(x => x.TotalPrice).HasPrecision(18, 2);
                entity.Property(x => x.Status).HasMaxLength(30).IsRequired();
                entity.Property(x => x.FullName).HasMaxLength(80).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
                entity.Property(x => x.Phone).HasMaxLength(30).IsRequired();
                entity.Property(x => x.Address).HasMaxLength(250).IsRequired();
                entity.Property(x => x.Note).HasMaxLength(500);
                entity.HasOne(x => x.AppUser)
                    .WithMany(x => x.Orders)
                    .HasForeignKey(x => x.AppUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(x => x.Price).HasPrecision(18, 2);
                entity.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
                entity.HasOne(x => x.Order)
                    .WithMany(x => x.OrderItems)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Subscriber>(entity =>
            {
                entity.HasIndex(x => x.Email).IsUnique();
                entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            });

            CategorySeedData.Seed(builder);
            ProductSeedData.Seed(builder);
            SubscriberSeedData.Seed(builder);
        }
    }
}
