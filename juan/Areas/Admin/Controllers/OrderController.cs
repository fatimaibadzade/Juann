using juan.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            return View(await _orderService.GetPagedAsync(page));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var order = await _orderService.GetOneAsync(id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var updated = await _orderService.UpdateStatusAsync(id, status);
            TempData[updated ? "Message" : "Error"] = updated
                ? "Order status updated."
                : "Order status could not be updated.";
            return RedirectToAction(nameof(Detail), new { id });
        }
    }
}
