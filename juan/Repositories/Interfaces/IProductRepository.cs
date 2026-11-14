using juan.Models;

namespace juan.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<(List<Product> Items, int TotalCount)> GetPagedAsync(string? search, int? categoryId, int page, int pageSize);
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId);
        Task AddAsync(Product product);
        void Update(Product product);
        Task SaveChangesAsync();
    }
}