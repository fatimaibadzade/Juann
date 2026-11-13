using juan.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int page = 1)
        {
            var model = await _productService.GetPagedAsync(search, categoryId, page);
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _productService.GetOneAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
