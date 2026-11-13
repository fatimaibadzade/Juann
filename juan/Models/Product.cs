using System.ComponentModel.DataAnnotations.Schema;

namespace juan.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int StockCount { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        [NotMapped]
        public decimal SalePrice =>
            DiscountPrice.HasValue && DiscountPrice.Value > 0 && DiscountPrice.Value < Price
                ? DiscountPrice.Value
                : Price;
    }
}
