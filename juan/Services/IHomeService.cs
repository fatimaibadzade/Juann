using juan.Models;

namespace juan.Services
{
    public interface IHomeService
    {
        Task<HomeViewModel> GetHomeViewModelAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<int?> PlaceOrderAsync(int productId, int quantity, string customerName, string customerEmail, string phone, string address);
    }
}