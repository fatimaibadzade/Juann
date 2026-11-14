using juan.Models;

namespace juan.ViewModels.Admin
{
    public class OrderVM
    {
        public Order Order { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
    }
}