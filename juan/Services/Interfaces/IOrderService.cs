using juan.Models;
using juan.ViewModels.Admin;
using juan.ViewModels.Checkout;

namespace juan.Services.Interfaces
{
    public interface IOrderService
    {
        Task<(bool Success, string Message, int OrderId)> CheckoutAsync(string userId, CheckoutVM model);
        Task<OrderListVM> GetPagedAsync(int page, int pageSize = 8);
        Task<List<Order>> GetRecentAsync(int count);
        Task<List<Order>> GetByUserAsync(string userId);
        Task<Order?> GetOneAsync(int id);
        Task<int> CountAsync();
        Task<decimal> GetTotalSalesAsync();
        Task<bool> UpdateStatusAsync(int id, string status);
    }
}
