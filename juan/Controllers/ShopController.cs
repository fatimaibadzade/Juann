using juan.Services;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers;

[Route("Shop")]
public sealed class ShopController(IShopService shopService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        [FromQuery] List<int>? categoryIds,
        [FromQuery] List<string>? colors,
        [FromQuery] List<string>? sizes,
        decimal? minPrice,
        decimal? maxPrice,
        string? search,
        string? sortBy = "default",
        string? view = "grid",
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var model = await shopService.GetCatalogAsync(categoryIds, colors, sizes, minPrice, maxPrice, search, sortBy, view, page, cancellationToken);
        return View(model);
    }

    [HttpGet("Search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? query,
        CancellationToken cancellationToken = default)
    {
        var cleanQuery = string.IsNullOrWhiteSpace(query) ? null : query.Trim();
        var model = await shopService.GetCatalogAsync(null, null, null, null, null, cleanQuery, "default", "grid", 1, cancellationToken);

        return View("Index", model);
    }
}