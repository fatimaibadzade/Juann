using juan.Models;
using Microsoft.EntityFrameworkCore;

namespace juan.Data.SeedData
{
    public static class ProductSeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Leather Mens Slipper",
                    Description = "High quality leather casual slipper for men.",
                    Price = 80.00m,
                    StockCount = 25,
                    ImageUrl = "product-1.jpg",
                    CategoryId = 1,
                    CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsDeleted = false
                },
                new Product
                {
                    Id = 2,
                    Name = "Quickiin Mens Shoes",
                    Description = "Comfortable everyday running and walking shoes.",
                    Price = 120.00m,
                    StockCount = 15,
                    ImageUrl = "product-2.jpg",
                    CategoryId = 3,
                    CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsDeleted = false
                },
                new Product
                {
                    Id = 3,
                    Name = "Rexpo Womens Shoes",
                    Description = "Stylish modern shoes for women.",
                    Price = 95.00m,
                    StockCount = 30,
                    ImageUrl = "product-3.jpg",
                    CategoryId = 2,
                    CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    IsDeleted = false
                }
            );
        }
    }
}