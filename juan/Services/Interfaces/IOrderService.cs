using juan.Models;
using juan.ViewModels.Checkout;

namespace juan.Services.Interfaces
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(int id);
        Task<int> CreateOrderAsync(string userId, CheckoutVM model);
        Task UpdateStatusAsync(int orderId, string status);
    }
}