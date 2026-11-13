using juan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers
{
    public class SubscribeController : Controller
    {
        private readonly ISubscriberService _subscriberService;

        public SubscribeController(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string email, string? returnUrl)
        {
            TempData["Message"] = await _subscriberService.SubscribeAsync(email);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
