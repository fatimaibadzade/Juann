using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using juan.ViewModels.Admin;
using juan.ViewModels.Checkout;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private static readonly string[] Statuses = ["Pending", "Confirmed", "Shipped", "Completed"];

        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, int OrderId)> CheckoutAsync(string userId, CheckoutVM model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var basket = await _context.Baskets
                .Include(b => b.BasketItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(b => b.AppUserId == userId);

            if (basket == null || basket.BasketItems.Count == 0)
                return (false, "Your basket is empty.", 0);

            foreach (var item in basket.BasketItems)
            {
                if (item.Product.StockCount < item.Count)
                    return (false, $"{item.Product.Name} does not have enough stock.", 0);
            }

            var order = new Order
            {
                AppUserId = userId,
                CreatedDate = DateTime.UtcNow,
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim(),
                Note = model.Note?.Trim(),
                Status = "Pending"
            };

            foreach (var item in basket.BasketItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Price = item.Product.SalePrice,
                    Count = item.Count
                });
                item.Product.StockCount -= item.Count;
            }

            order.TotalPrice = order.OrderItems.Sum(i => i.Price * i.Count);
            await _context.Orders.AddAsync(order);
            _context.BasketItems.RemoveRange(basket.BasketItems);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, "Order placed.", order.Id);
        }

        public async Task<OrderListVM> GetPagedAsync(int page, int pageSize = 8)
        {
            if (page < 1)
                page = 1;

            var query = _context.Orders
                .Include(o => o.AppUser)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedDate);

            var total = await query.CountAsync();
            var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            var orders = total == 0
                ? new List<Order>()
                : await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return new OrderListVM
            {
                Orders = orders,
                CurrentPage = page,
                TotalPages = totalPages
            };
        }

        public async Task<List<Order>> GetRecentAsync(int count)
        {
            return await _context.Orders
                .Include(o => o.AppUser)
                .OrderByDescending(o => o.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Order>> GetByUserAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.AppUserId == userId)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
        }

        public async Task<Order?> GetOneAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.AppUser)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public Task<int> CountAsync() => _context.Orders.CountAsync();

        public async Task<decimal> GetTotalSalesAsync()
        {
            return await _context.Orders.SumAsync(o => (decimal?)o.TotalPrice) ?? 0m;
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            if (!Statuses.Contains(status))
                return false;

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return false;

            order.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
