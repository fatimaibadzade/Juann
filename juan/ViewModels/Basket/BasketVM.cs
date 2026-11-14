using juan.Models;

namespace juan.ViewModels.Basket
{
    public class BasketVM
    {
        public List<BasketItem> Items { get; set; } = new();
        public decimal TotalPrice => Items.Sum(i => i.Product.Price * i.Count);
    }
}