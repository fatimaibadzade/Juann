using System.ComponentModel.DataAnnotations;

namespace juan.ViewModels.Account
{
    public class ResetPasswordVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Token { get; set; } = null!;
        [Required, DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;
        [Required, DataType(DataType.Password), Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = null!;
    }
}