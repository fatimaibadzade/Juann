using juan.Data;
using juan.Models;
using juan.Data;
using juan.Models;
using juan.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;

namespace juan.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;

        public HomeController(IHomeService homeService, IEmailService emailService, AppDbContext context)
        {
            _homeService = homeService;
            _emailService = emailService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = await _homeService.GetHomeViewModelAsync();
            return View(viewModel);
        }

        public async Task<IActionResult> Detail(int id, int? variantId)
        {
            var product = await _homeService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["SelectedVariant"] = variantId;
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(int productId, int quantity, string customerName, string customerEmail, string phone, string address)
        {
            var orderId = await _homeService.PlaceOrderAsync(productId, quantity, customerName, customerEmail, phone, address);
            if (orderId == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(customerEmail))
            {
                try
                {
                    var safeName = HtmlEncoder.Default.Encode(customerName ?? string.Empty);
                    var safeAddress = HtmlEncoder.Default.Encode(address ?? string.Empty);
                    await _emailService.SendEmailAsync(
                        customerEmail,
                        $"Заказ #{orderId} в магазине Juan оформлен",
                        $"<h3>Здравствуйте, {safeName}!</h3><p>Ваш заказ <b>#{orderId}</b> (количество: {quantity} шт.) успешно принят и передан в обработку.</p><p>Адрес доставки: {safeAddress}</p>"
                    );
                }
                catch (EmailDeliveryException)
                {
                    TempData["OrderEmailWarning"] = "Bildiriş emailini göndərmək alınmadı, lakin sifarişiniz qeydə alınıb.";
                }
            }

            TempData["OrderSuccess"] = $"Спасибо, {customerName}! Ваш заказ #{orderId} успешно оформлен.";
            return RedirectToAction(nameof(Detail), new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            var returnUrl = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = Url.Action(nameof(Index), "Home")!;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["SubscribeError"] = "Введите корректный Email.";
                return Redirect(returnUrl);
            }

            var normalizedEmail = email.Trim().ToLower();
            var exists = await _context.Subscribers.AnyAsync(s => s.Email.ToLower() == normalizedEmail);

            if (exists)
            {
                TempData["SubscribeMessage"] = "Вы уже подписаны на рассылку!";
                return Redirect(returnUrl);
            }

            _context.Subscribers.Add(new Subscriber { Email = email.Trim() });
            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendEmailAsync(
                    email.Trim(),
                    "Подписка на новости магазина Juan",
                    "<h3>Спасибо за подписку!</h3><p>Теперь вы будете первыми получать уведомления о новых товарах в магазине Juan.</p>"
                );
                TempData["SubscribeMessage"] = "Вы успешно подписались на рассылку!";
            }
            catch (EmailDeliveryException)
            {
                TempData["SubscribeError"] = "Abunəlik qeydə alındı, lakin bildiriş emailini göndərmək mümkün olmadı.";
            }

            return Redirect(returnUrl);
        }

        public IActionResult BlogDetails()
        {
            return View();
        }

        public IActionResult ProductDetails()
        {
            return View();
        }
    }
}
