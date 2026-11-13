using Microsoft.AspNetCore.Identity;

namespace juan.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public Basket? Basket { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
