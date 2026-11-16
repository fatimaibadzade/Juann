using juan.Data;
using juan.Models;
using juan.Data;
using juan.Models;
using juan.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = juan.Security.AdminAuthenticationDefaults.Scheme, Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IEmailService _emailService;
        private readonly AccountLinkBuilder _accountLinkBuilder;

        public ProductController(AppDbContext context, IWebHostEnvironment env, IEmailService emailService, AccountLinkBuilder accountLinkBuilder)
        {
            _context = context;
            _env = env;
            _emailService = emailService;
            _accountLinkBuilder = accountLinkBuilder;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "img", "product");
                Directory.CreateDirectory(uploadPath);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "~/img/product/" + fileName;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var subscribers = await _context.Subscribers.ToListAsync();
            if (subscribers.Any())
            {
                try
                {
                    var relativeProductLink = Url.Action("Detail", "Home", new { area = "", id = product.Id });
                    var productLink = string.IsNullOrWhiteSpace(relativeProductLink)
                        ? string.Empty
                        : _accountLinkBuilder.Build(relativeProductLink);

                    var subject = $"Новинка в магазине Juan: {product.Name}";
                    var safeProductName = HtmlEncoder.Default.Encode(product.Name ?? string.Empty);
                    var safeProductLink = HtmlEncoder.Default.Encode(productLink);
                    var body = $"<h3>Новый товар уже в продаже!</h3>" +
                               $"<p><b>{safeProductName}</b> — Цена: <b>${product.Price}</b></p>" +
                               $"<p><a href=\"{safeProductLink}\">Посмотреть товар на сайте</a></p>";

                    var emailFailures = 0;
                    foreach (var subscriber in subscribers)
                    {
                        try
                        {
                            await _emailService.SendEmailAsync(subscriber.Email, subject, body);
                        }
                        catch (EmailDeliveryException)
                        {
                            emailFailures++;
                        }
                    }

                    if (emailFailures > 0)
                    {
                        TempData["EmailWarning"] = "Bəzi abunəçilərə məhsul bildirişi göndərilmədi.";
                    }
                }
                catch (InvalidOperationException)
                {
                    TempData["EmailWarning"] = "AppSettings:BaseUrl qurulmadığı üçün email bildirişi göndərilmədi.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.AsNoTracking().Include(item => item.Variants)
                .SingleOrDefaultAsync(item => item.Id == id);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var uploadPath = Path.Combine(_env.WebRootPath, "img", "product");
                Directory.CreateDirectory(uploadPath);
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "~/img/product/" + fileName;
            }

            _context.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveVariant(int productId, int? variantId, string? color, string? size, int stock)
        {
            color = color?.Trim();
            size = size?.Trim();
            if (!ModelState.IsValid || string.IsNullOrEmpty(color) || color.Length > 80 ||
                string.IsNullOrEmpty(size) || size.Length > 40 || stock < 0)
            {
                TempData["VariantError"] = "Rəngi, ölçünü və stok miqdarını yoxlayın.";
                return RedirectToAction(nameof(Edit), new { id = productId });
            }

            if (!await _context.Products.AnyAsync(item => item.Id == productId)) return NotFound();

            var variant = variantId.HasValue
                ? await _context.Variants.SingleOrDefaultAsync(item => item.Id == variantId && item.ProductId == productId)
                : new Variant { ProductId = productId };
            if (variant is null) return NotFound();

            variant.Color = color;
            variant.Size = size;
            variant.Stock = stock;
            if (!variantId.HasValue) _context.Variants.Add(variant);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                TempData["VariantError"] = "Bu rəng və ölçü artıq mövcuddur.";
            }
            return RedirectToAction(nameof(Edit), new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVariant(int productId, int variantId)
        {
            await _context.Variants.Where(item => item.Id == variantId && item.ProductId == productId)
                .ExecuteDeleteAsync();
            return RedirectToAction(nameof(Edit), new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                await _context.CartItems.Where(item => item.ProductId == id).ExecuteDeleteAsync();
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
