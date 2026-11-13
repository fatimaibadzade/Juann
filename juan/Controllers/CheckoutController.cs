using juan.Models;
using juan.Services.Interfaces;
using juan.ViewModels.Checkout;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;

        public CheckoutController(
            IBasketService basketService,
            IOrderService orderService,
            UserManager<AppUser> userManager)
        {
            _basketService = basketService;
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            var basket = await _basketService.GetBasketAsync(user.Id);
            if (basket.Items.Count == 0)
            {
                TempData["Error"] = "Your basket is empty.";
                return RedirectToAction("Index", "Basket");
            }

            var model = new CheckoutVM
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Basket = basket
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutVM model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            model.Basket = await _basketService.GetBasketAsync(user.Id);
            if (!ModelState.IsValid)
                return View(model);

            var result = await _orderService.CheckoutAsync(user.Id, model);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            return RedirectToAction(nameof(Success), new { id = result.OrderId });
        }

        public async Task<IActionResult> Success(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _orderService.GetOneAsync(id);
            if (order == null || order.AppUserId != userId)
                return NotFound();

            return View(order);
        }
    }
}
