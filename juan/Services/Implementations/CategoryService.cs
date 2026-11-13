using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetOneAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CreateAsync(Category category)
        {
            category.CreatedDate = DateTime.UtcNow;
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Id == category.Id);
            if (existing == null)
                return false;

            existing.Name = category.Name.Trim();
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var existing = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existing == null)
                return (false, "Category was not found.");

            if (existing.Products.Count > 0)
                return (false, "This category still has products.");

            _context.Categories.Remove(existing);
            await _context.SaveChangesAsync();
            return (true, "Category deleted.");
        }
    }
}
