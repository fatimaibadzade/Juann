namespace juan.Models
{
    public class Basket
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;
        public List<BasketItem> BasketItems { get; set; } = new();
    }
}
