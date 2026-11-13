using System.ComponentModel.DataAnnotations;

namespace juan.ViewModels.Account
{
    public class LoginTwoStepVM
    {
        [Required]
        [Display(Name = "Security code")]
        public string Code { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
