using Microsoft.EntityFrameworkCore;
using juan.Data;
using juan.Models;

namespace juan.Services
{
    public class HomeService : IHomeService
    {
        private readonly AppDbContext _context;

        public HomeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<HomeViewModel> GetHomeViewModelAsync()
        {
            var products = await _context.Products.AsNoTracking().Include(product => product.Variants).ToListAsync();
            var sliders = await _context.Sliders.AsNoTracking().ToListAsync();

            return new HomeViewModel
            {
                Products = products,
                Sliders = sliders
            };
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.AsNoTracking().Include(product => product.Variants).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int?> PlaceOrderAsync(int productId, int quantity, string customerName, string customerEmail, string phone, string address)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return null;

            if (quantity < 1) quantity = 1;

            var order = new Order
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                Phone = phone,
                Address = address,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = product.Price * quantity,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = quantity,
                        UnitPrice = product.Price
                    }
                }
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order.Id;
        }
    }
}