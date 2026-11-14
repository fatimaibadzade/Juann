using juan.Models;

namespace juan.ViewModels.Product
{
    public class ProductIndexVM
    {
        public List<Models.Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }
    }
}