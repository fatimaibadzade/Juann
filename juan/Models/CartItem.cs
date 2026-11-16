namespace juan.Models;

public sealed class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? VariantId { get; set; }
    public Variant? Variant { get; set; }
    public int Quantity { get; set; }
}
