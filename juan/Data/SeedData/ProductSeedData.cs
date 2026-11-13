using juan.Models;
using Microsoft.EntityFrameworkCore;

namespace juan.Data.SeedData
{
    public static class ProductSeedData
    {
        private static readonly DateTime SeedDate = new(2026, 1, 1);

        public static void Seed(ModelBuilder builder)
        {
            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Leather Mens Slipper", Price = 80m, DiscountPrice = 70m, ImageUrl = "product-1.jpg", CategoryId = 1, StockCount = 25, Description = "Classic leather slipper for everyday wear.", CreatedDate = SeedDate },
                new Product { Id = 2, Name = "Quickiin Mens Shoes", Price = 95m, DiscountPrice = 80m, ImageUrl = "product-2.jpg", CategoryId = 1, StockCount = 15, Description = "Comfortable daily shoes with a soft sole.", CreatedDate = SeedDate },
                new Product { Id = 3, Name = "Rexpo Womens Shoes", Price = 110m, DiscountPrice = 90m, ImageUrl = "product-3.jpg", CategoryId = 2, StockCount = 30, Description = "Elegant womens footwear for city walks.", CreatedDate = SeedDate },
                new Product { Id = 4, Name = "Primitive Mens Shoes", Price = 120m, DiscountPrice = 99m, ImageUrl = "product-4.jpg", CategoryId = 1, StockCount = 12, Description = "Premium mens shoes with a clean finish.", CreatedDate = SeedDate },
                new Product { Id = 5, Name = "Simple Fabric Shoe", Price = 75m, DiscountPrice = 65m, ImageUrl = "product-5.jpg", CategoryId = 2, StockCount = 20, Description = "Light fabric shoe for warm days.", CreatedDate = SeedDate },
                new Product { Id = 6, Name = "Sports Runner", Price = 140m, DiscountPrice = 119m, ImageUrl = "product-6.jpg", CategoryId = 3, StockCount = 18, Description = "Lightweight runner built for training.", CreatedDate = SeedDate },
                new Product { Id = 7, Name = "Court Sneaker", Price = 130m, DiscountPrice = null, ImageUrl = "product-7.jpg", CategoryId = 3, StockCount = 10, Description = "Court sneaker with extra grip.", CreatedDate = SeedDate },
                new Product { Id = 8, Name = "Weekend Loafer", Price = 88m, DiscountPrice = 76m, ImageUrl = "product-8.jpg", CategoryId = 1, StockCount = 14, Description = "Soft loafer for weekends.", CreatedDate = SeedDate }
            );
        }
    }
}
