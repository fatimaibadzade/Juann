using juan.Models;
using juan.ViewModels.Product;

namespace juan.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductIndexVM> GetPagedAsync(string? search, int? categoryId, int page, int pageSize = 9);
        Task<List<Product>> GetLatestAsync(int count);
        Task<Product?> GetOneAsync(int id);
        Task<int> CountAsync();
        Task<string?> CreateAsync(ProductFormVM model, string baseUrl);
        Task<string?> UpdateAsync(ProductFormVM model);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}
