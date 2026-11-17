using juan.Models;
using System.ComponentModel.DataAnnotations;

namespace juan.ViewModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Email ünvanını daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrəni daxil edin.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Email ünvanını daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrəni daxil edin.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvol olmalıdır.")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Şifrədə ən azı bir böyük hərf və bir rəqəm olmalıdır.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public sealed class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Email ünvanını daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    public string Email { get; set; } = string.Empty;
}

public sealed class ResendConfirmationViewModel
{
    [Required(ErrorMessage = "Email ünvanını daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    public string Email { get; set; } = string.Empty;
}

public sealed class ResetPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifrəni daxil edin.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifrə ən azı 6 simvol olmalıdır.")]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Şifrədə ən azı bir böyük hərf və bir rəqəm olmalıdır.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrə təkrarını daxil edin.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr uyğun gəlmir.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class MyAccountViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "İstifadəçi adını daxil edin.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email ünvanını daxil edin.")]
    [EmailAddress(ErrorMessage = "Düzgün email ünvanı daxil edin.")]
    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? CurrentPassword { get; set; }

    [MinLength(6, ErrorMessage = "Şifrə ən azı 6 simvol olmalıdır.")]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [Compare(nameof(NewPassword), ErrorMessage = "Yeni şifrələr uyğun gəlmir.")]
    [DataType(DataType.Password)]
    public string? ConfirmNewPassword { get; set; }

    public List<Order> Orders { get; set; } = new();
}