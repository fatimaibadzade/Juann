using juan.ViewModels.Basket;
using Microsoft.AspNetCore.Identity;

namespace juan.Models
{
    public class Basket : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public IdentityUser User { get; set; } = null!;
        public ICollection<BasketItem> BasketItems { get; set; } = new List<BasketItem>();
    }
}