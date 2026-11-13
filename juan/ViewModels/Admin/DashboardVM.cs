using juan.Models;

namespace juan.ViewModels.Admin
{
    public class DashboardVM
    {
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int OrderCount { get; set; }
        public int SubscriberCount { get; set; }
        public int UserCount { get; set; }
        public decimal TotalSales { get; set; }
        public List<Order> RecentOrders { get; set; } = new();
    }

    public class UserRowVM
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
    }

    public class OrderListVM
    {
        public List<Order> Orders { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
