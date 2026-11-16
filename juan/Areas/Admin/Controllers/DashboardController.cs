using juan.Data;
using juan.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(AuthenticationSchemes = juan.Security.AdminAuthenticationDefaults.Scheme, Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();

            ViewBag.TotalProducts = products.Count;
            ViewBag.TotalValue = products.Sum(p => p.Price);
            ViewBag.AveragePrice = products.Count > 0 ? Math.Round(products.Average(p => p.Price), 2) : 0;

            return View();
        }
    }
}
