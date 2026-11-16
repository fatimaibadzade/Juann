namespace juan.ViewModels;

public sealed record CartLineViewModel(
    int ProductId, int? VariantId, string Name, string ImageUrl,
    string? VariantLabel, decimal UnitPrice, int Quantity, int? Stock)
{
    public decimal Total => UnitPrice * Quantity;
    public bool CanIncrease => Quantity < (Stock ?? int.MaxValue);
    public bool ExceedsStock => Stock.HasValue && Quantity > Stock.Value;
}

public sealed record CartViewModel(IReadOnlyList<CartLineViewModel> Lines)
{
    public long Quantity => Lines.Sum(item => (long)item.Quantity);
    public decimal Total => Lines.Sum(item => item.Total);
}
