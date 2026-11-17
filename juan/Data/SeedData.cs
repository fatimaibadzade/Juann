using juan.Data;
using juan.Models;
using Microsoft.EntityFrameworkCore;

namespace juan.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { Name = "Mens Shoes" },
                        new Category { Name = "Womens Shoes" },
                        new Category { Name = "Sports & Running" }
                    );
                    context.SaveChanges();
                }

                if (!context.Products.Any())
                {
                    var mensCategory = context.Categories.FirstOrDefault(c => c.Name == "Mens Shoes");
                    var womensCategory = context.Categories.FirstOrDefault(c => c.Name == "Womens Shoes");

                    context.Products.AddRange(
                        new Product { Name = "Leather Mens Slipper", Description = "Comfortable leather slipper for men", Price = 80.00m, ImageUrl = "~/img/product/product-1.jpg", CategoryId = mensCategory?.Id },
                        new Product { Name = "Quickiin Mens shoes", Description = "Stylish everyday mens shoes", Price = 75.00m, ImageUrl = "~/img/product/product-2.jpg", CategoryId = mensCategory?.Id },
                        new Product { Name = "Rexpo Womens shoes", Description = "Elegant womens shoes", Price = 90.00m, ImageUrl = "~/img/product/product-3.jpg", CategoryId = womensCategory?.Id },
                        new Product { Name = "Exclusive womens shoe", Description = "Premium quality womens shoe", Price = 85.00m, ImageUrl = "~/img/product/product-4.jpg", CategoryId = womensCategory?.Id }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}