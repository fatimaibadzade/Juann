using juan.Models;
using Microsoft.EntityFrameworkCore;

namespace juan.Data.SeedData
{
    public static class CategorySeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Men Shoes", CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsDeleted = false },
                new Category { Id = 2, Name = "Women Shoes", CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsDeleted = false },
                new Category { Id = 3, Name = "Sports", CreatedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsDeleted = false }
            );
        }
    }
}