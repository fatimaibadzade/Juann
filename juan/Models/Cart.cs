using Microsoft.AspNetCore.Identity;

namespace juan.Models;

public sealed class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public IdentityUser User { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public List<CartItem> Items { get; set; } = [];
}
