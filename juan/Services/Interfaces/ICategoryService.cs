using juan.Models;

namespace juan.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetOneAsync(int id);
        Task CreateAsync(Category category);
        Task<bool> UpdateAsync(Category category);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}
