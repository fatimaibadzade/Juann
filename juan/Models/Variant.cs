namespace juan.Models;

public sealed class Variant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Color { get; set; } = "";
    public string Size { get; set; } = "";
    public int Stock { get; set; }
}
