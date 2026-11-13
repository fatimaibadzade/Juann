using System.ComponentModel.DataAnnotations;
using juan.ViewModels.Basket;

namespace juan.ViewModels.Checkout
{
    public class CheckoutVM
    {
        [Required]
        [StringLength(80)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Note { get; set; }

        public BasketVM Basket { get; set; } = new();
    }
}
