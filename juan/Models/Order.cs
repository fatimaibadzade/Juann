using Microsoft.AspNetCore.Identity;

namespace juan.Models
{
    public class Order : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public IdentityUser User { get; set; } = null!;

        public string FullName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Shipped, Delivered

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}