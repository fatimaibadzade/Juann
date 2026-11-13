using juan.Models;

namespace juan.ViewModels.Product
{
    public class ProductDetailVM
    {
        public juan.Models.Product Product { get; set; }
        public List<juan.Models.Product> RelatedProducts { get; set; }
    }
}