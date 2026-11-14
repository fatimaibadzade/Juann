namespace juan.ViewModels.Product
{
    public class ProductDetailVM
    {
        public Models.Product Product { get; set; } = null!;
        public List<Models.Product> RelatedProducts { get; set; } = new();
    }
}