using juan.ViewModels.Basket;

namespace juan.Services.Interfaces
{
    public interface IBasketService
    {
        Task<BasketVM> GetBasketAsync(string userId);
        Task<string?> AddAsync(string userId, int productId, int count);
        Task UpdateCountAsync(string userId, int productId, int count);
        Task RemoveAsync(string userId, int productId);
        Task ClearAsync(string userId);
    }
}
