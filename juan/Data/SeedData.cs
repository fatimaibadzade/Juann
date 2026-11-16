using Microsoft.EntityFrameworkCore;
using juan.Models;

namespace juan.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()))
            {
                if (context.Products.Any())
                {
                    return;
                }

                context.Products.AddRange(
                    new Product { Name = "Leather Mens Slipper", Description = "Comfortable leather slipper for men", Price = 80.00m, ImageUrl = "~/img/product/product-1.jpg" },
                    new Product { Name = "Quickiin Mens shoes", Description = "Stylish everyday mens shoes", Price = 75.00m, ImageUrl = "~/img/product/product-2.jpg" },
                    new Product { Name = "Rexpo Womens shoes", Description = "Elegant womens shoes", Price = 90.00m, ImageUrl = "~/img/product/product-3.jpg" },
                    new Product { Name = "Exclusive womens shoe", Description = "Premium quality womens shoe", Price = 85.00m, ImageUrl = "~/img/product/product-4.jpg" }
                );

                context.SaveChanges();
            }
        }
    }
}