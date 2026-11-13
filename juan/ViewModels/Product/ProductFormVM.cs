using System.ComponentModel.DataAnnotations;
using juan.Models;

namespace juan.ViewModels.Product
{
    public class ProductFormVM
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Display(Name = "Discount price")]
        public decimal? DiscountPrice { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public List<Category> Categories { get; set; } = new();

        [Range(0, 100000)]
        [Display(Name = "Stock")]
        public int StockCount { get; set; }

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }

        public string? ExistingImage { get; set; }
    }
}
