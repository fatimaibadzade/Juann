using juan.Data;
using juan.Models;
using juan.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace juan.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(string? search, int? categoryId, int page, int pageSize)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Product>> GetAllAsync() =>
            await _context.Products.Include(p => p.Category).OrderByDescending(p => p.CreatedDate).ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) =>
            await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId) =>
            await _context.Products.Where(p => p.CategoryId == categoryId && p.Id != excludeProductId).Take(4).ToListAsync();

        public async Task AddAsync(Product product) => await _context.Products.AddAsync(product);

        public void Update(Product product) => _context.Products.Update(product);

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}