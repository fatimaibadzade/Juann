using juan.Models;

namespace juan.ViewModels.Account
{
    public class MyAccountVM
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool TwoFactorEnabled { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}
