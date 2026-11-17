using juan.Data;
using juan.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = juan.Security.AdminAuthenticationDefaults.Scheme, Roles = "Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();
            return View(sliders);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Slider());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (slider.ImageFile == null || slider.ImageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "Zəhmət olmasa slayd üçün şəkil seçin.");
            }

            if (!ModelState.IsValid)
            {
                return View(slider);
            }

            slider.ImageUrl = await SaveImageAsync(slider.ImageFile!);
            if (string.IsNullOrWhiteSpace(slider.ButtonText))
            {
                slider.ButtonText = "SHOP NOW";
            }

            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Yeni slayd uğurla əlavə edildi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider != null)
            {
                _context.Sliders.Remove(slider);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Slayd silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "img", "slider");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(folder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"img/slider/{fileName}";
        }
    }
}