namespace juan.ViewModels.Basket
{
    public class BasketItemVM
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Count { get; set; }
        public int Stock { get; set; }
        public decimal LineTotal => Price * Count;
    }

    public class BasketVM
    {
        public List<BasketItemVM> Items { get; set; } = new();
        public decimal Total => Items.Sum(i => i.LineTotal);
    }
}
