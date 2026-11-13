using juan.Services.Interfaces;
using juan.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace juan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var model = await _productService.GetPagedAsync(search, null, page, 8);
            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _productService.GetOneAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        public async Task<IActionResult> Create()
        {
            var model = new ProductFormVM
            {
                Categories = await _categoryService.GetAllAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormVM model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _categoryService.GetAllAsync();
                return View(model);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var error = await _productService.CreateAsync(model, baseUrl);
            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                model.Categories = await _categoryService.GetAllAsync();
                return View(model);
            }

            TempData["Message"] = "Product created. Subscribers were emailed a link to the product.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            var product = await _productService.GetOneAsync(id);
            if (product == null)
                return NotFound();

            var model = new ProductFormVM
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                CategoryId = product.CategoryId,
                StockCount = product.StockCount,
                Description = product.Description,
                ExistingImage = product.ImageUrl,
                Categories = await _categoryService.GetAllAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProductFormVM model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _categoryService.GetAllAsync();
                return View(model);
            }

            var error = await _productService.UpdateAsync(model);
            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                model.Categories = await _categoryService.GetAllAsync();
                return View(model);
            }

            TempData["Message"] = "Product updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            TempData[result.Success ? "Message" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}
