using System.ComponentModel.DataAnnotations;

namespace juan.ViewModels.Checkout
{
    public class CheckoutVM
    {
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        public string Address { get; set; } = null!;
        [Required]
        public string Phone { get; set; } = null!;
        public decimal TotalPrice { get; set; }
    }
}