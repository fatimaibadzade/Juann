using juan.Services.Interfaces;
using juan.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IOrderService _orderService;
        private readonly ISubscriberService _subscriberService;
        private readonly IUserService _userService;

        public DashboardController(
            IProductService productService,
            ICategoryService categoryService,
            IOrderService orderService,
            ISubscriberService subscriberService,
            IUserService userService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _orderService = orderService;
            _subscriberService = subscriberService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardVM
            {
                ProductCount = await _productService.CountAsync(),
                CategoryCount = (await _categoryService.GetAllAsync()).Count,
                OrderCount = await _orderService.CountAsync(),
                SubscriberCount = await _subscriberService.CountAsync(),
                UserCount = await _userService.CountAsync(),
                TotalSales = await _orderService.GetTotalSalesAsync(),
                RecentOrders = await _orderService.GetRecentAsync(5)
            };
            return View(model);
        }
    }
}
