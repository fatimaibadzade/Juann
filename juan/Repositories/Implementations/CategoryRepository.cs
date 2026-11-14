using juan.Data;
using juan.Models;
using juan.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) => _context = context;

        public async Task<List<Category>> GetAllAsync() =>
            await _context.Categories.Include(c => c.Products).ToListAsync();

        public async Task<Category?> GetByIdAsync(int id) =>
            await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddAsync(Category category) => await _context.Categories.AddAsync(category);

        public void Update(Category category) => _context.Categories.Update(category);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}