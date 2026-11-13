using juan.Models;
using juan.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers
{
    [Authorize]
    public class BasketController : Controller
    {
        private readonly IBasketService _basketService;
        private readonly UserManager<AppUser> _userManager;

        public BasketController(IBasketService basketService, UserManager<AppUser> userManager)
        {
            _basketService = basketService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var basket = await _basketService.GetBasketAsync(CurrentUserId());
            return View(basket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int count = 1)
        {
            var error = await _basketService.AddAsync(CurrentUserId(), productId, count);
            TempData[error == null ? "Message" : "Error"] = error ?? "Product added to the basket.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productId, int count)
        {
            await _basketService.UpdateCountAsync(CurrentUserId(), productId, count);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            await _basketService.RemoveAsync(CurrentUserId(), productId);
            TempData["Message"] = "Product removed from the basket.";
            return RedirectToAction(nameof(Index));
        }

        private string CurrentUserId() => _userManager.GetUserId(User)!;
    }
}
