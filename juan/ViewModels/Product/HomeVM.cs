using juan.Models;

namespace juan.ViewModels.Product
{
    public class HomeVM
    {
        public List<ProductDetailVM> Products { get; set; } = [];
        public List<Category> Categories { get; set; } = new();

    }
}
