using juan.Data;
using juan.Models;
using juan.Services.Interfaces;
using juan.ViewModels.Basket;
using Microsoft.EntityFrameworkCore;

namespace juan.Services.Implementations
{
    public class BasketService : IBasketService
    {
        private readonly AppDbContext _context;

        public BasketService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BasketVM> GetBasketAsync(string userId)
        {
            var basket = await LoadAsync(userId);
            return Map(basket);
        }

        public async Task<string?> AddAsync(string userId, int productId, int count)
        {
            if (count < 1)
                count = 1;

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
                return "Product was not found.";

            if (product.StockCount < 1)
                return "This product is out of stock.";

            var basket = await LoadAsync(userId);
            var item = basket.BasketItems.FirstOrDefault(i => i.ProductId == productId);
            var nextCount = (item?.Count ?? 0) + count;
            if (nextCount > product.StockCount)
                nextCount = product.StockCount;

            if (item == null)
                basket.BasketItems.Add(new BasketItem { ProductId = productId, Count = nextCount });
            else
                item.Count = nextCount;

            await _context.SaveChangesAsync();
            return null;
        }

        public async Task UpdateCountAsync(string userId, int productId, int count)
        {
            var basket = await LoadAsync(userId);
            var item = basket.BasketItems.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
                return;

            if (count < 1)
            {
                _context.BasketItems.Remove(item);
            }
            else
            {
                var stock = item.Product?.StockCount ?? count;
                item.Count = count > stock ? stock : count;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int productId)
        {
            var basket = await LoadAsync(userId);
            var item = basket.BasketItems.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
                return;

            _context.BasketItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        public async Task ClearAsync(string userId)
        {
            var basket = await _context.Baskets
                .Include(b => b.BasketItems)
                .FirstOrDefaultAsync(b => b.AppUserId == userId);

            if (basket == null || basket.BasketItems.Count == 0)
                return;

            _context.BasketItems.RemoveRange(basket.BasketItems);
            await _context.SaveChangesAsync();
        }

        private async Task<Basket> LoadAsync(string userId)
        {
            var basket = await _context.Baskets
                .Include(b => b.BasketItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(b => b.AppUserId == userId);

            if (basket != null)
                return basket;

            basket = new Basket { AppUserId = userId };
            await _context.Baskets.AddAsync(basket);
            await _context.SaveChangesAsync();
            return basket;
        }

        private static BasketVM Map(Basket basket)
        {
            return new BasketVM
            {
                Items = basket.BasketItems
                    .Where(i => i.Product != null)
                    .Select(i => new BasketItemVM
                    {
                        ProductId = i.ProductId,
                        Name = i.Product.Name,
                        ImageUrl = i.Product.ImageUrl,
                        Price = i.Product.SalePrice,
                        Count = i.Count,
                        Stock = i.Product.StockCount
                    })
                    .ToList()
            };
        }
    }
}
