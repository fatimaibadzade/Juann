using juan.Models;
using juan.ViewModels.Product;

namespace juan.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductIndexVM> GetCatalogAsync(string? search, int? categoryId, int page, int pageSize = 6);
        Task<ProductDetailVM?> GetDetailAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetOneAsync(int id);
        Task CreateAsync(Product product, IFormFile? imageFile, string baseUrl);
        Task UpdateAsync(Product product, IFormFile? imageFile);
        Task DeleteAsync(int id);
    }
}