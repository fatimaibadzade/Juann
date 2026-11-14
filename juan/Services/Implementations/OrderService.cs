using juan.Models;
using juan.Repositories.Interfaces;
using juan.Services.Interfaces;
using juan.ViewModels.Checkout;

namespace juan.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IBasketService _basketService;
        private readonly IProductRepository _productRepo;

        public OrderService(IOrderRepository orderRepo, IBasketService basketService, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _basketService = basketService;
            _productRepo = productRepo;
        }

        public async Task<List<Order>> GetAllOrdersAsync() => await _orderRepo.GetAllAsync();
        public async Task<Order?> GetOrderByIdAsync(int id) => await _orderRepo.GetByIdAsync(id);

        public async Task<int> CreateOrderAsync(string userId, CheckoutVM model)
        {
            var basket = await _basketService.GetUserBasketAsync(userId);
            if (!basket.Items.Any()) throw new InvalidOperationException("Basket is empty");

            var order = new Order
            {
                UserId = userId,
                FullName = model.FullName,
                Address = model.Address,
                Phone = model.Phone,
                TotalPrice = basket.TotalPrice,
                Status = "Pending",
                OrderItems = basket.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Count = i.Count,
                    Price = i.Product.Price
                }).ToList()
            };

            foreach (var item in basket.Items)
            {
                item.Product.StockCount = Math.Max(0, item.Product.StockCount - item.Count);
                _productRepo.Update(item.Product);
            }

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();
            await _basketService.ClearBasketAsync(userId);

            return order.Id;
        }

        public async Task UpdateStatusAsync(int orderId, string status)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                _orderRepo.Update(order);
                await _orderRepo.SaveChangesAsync();
            }
        }
    }
}