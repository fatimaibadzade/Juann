using juan.Models;
using juan.Repositories.Interfaces;
using juan.Services.Interfaces;

namespace juan.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo) => _repo = repo;

        public async Task<List<Category>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Category?> GetOneAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Category category)
        {
            await _repo.AddAsync(category);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _repo.Update(category);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category != null)
            {
                category.IsDeleted = true;
                _repo.Update(category);
                await _repo.SaveChangesAsync();
            }
        }
    }
}