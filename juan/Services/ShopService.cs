using juan.Data;
using juan.Models;
using juan.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace juan.Services;

public sealed class ShopService(AppDbContext context) : IShopService
{
    private const int PageSize = 9;
    private const decimal MaximumStoredPrice = 9_999_999_999_999_999.99m;

    public async Task<ShopCatalogViewModel> GetCatalogAsync(
        IReadOnlyCollection<int>? categoryIds,
        IReadOnlyCollection<string>? colors,
        IReadOnlyCollection<string>? sizes,
        decimal? minPrice,
        decimal? maxPrice,
        string? search,
        string? sortBy,
        string? viewMode,
        int page,
        CancellationToken cancellationToken = default)
    {
        var allProducts = context.Products.AsNoTracking();
        var priceBounds = await allProducts.GroupBy(_ => 1)
            .Select(group => new { Min = group.Min(p => p.Price), Max = group.Max(p => p.Price) })
            .SingleOrDefaultAsync(cancellationToken);
        var invalidPriceRange = minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value;

        var categoryQuery = context.Categories.AsNoTracking().OrderBy(c => c.Name);
        var categoryEntities = await categoryQuery.ToListAsync(cancellationToken);
        var facetQuery = allProducts;

        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (normalizedSearch is not null)
        {
            var term = normalizedSearch.ToLower();
            facetQuery = facetQuery.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term));
        }

        if (invalidPriceRange || minPrice > MaximumStoredPrice || maxPrice < -MaximumStoredPrice)
        {
            facetQuery = facetQuery.Where(_ => false);
        }
        else
        {
            if (minPrice is decimal minimum && minimum > -MaximumStoredPrice)
            {
                var firstMatchingCent = decimal.Ceiling(minimum * 100) / 100;
                facetQuery = facetQuery.Where(product => product.Price >= firstMatchingCent);
            }

            if (maxPrice is decimal maximum && maximum < MaximumStoredPrice)
            {
                var lastMatchingCent = decimal.Floor(maximum * 100) / 100;
                facetQuery = facetQuery.Where(product => product.Price <= lastMatchingCent);
            }
        }

        var categoryCounts = await facetQuery
            .Where(p => p.CategoryId.HasValue)
            .GroupBy(p => p.CategoryId!.Value)
            .Select(group => new { CategoryId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.CategoryId, item => item.Count, cancellationToken);

        var selectedCategories = categoryIds?
            .Where(id => categoryEntities.Any(category => category.Id == id))
            .Distinct()
            .ToArray() ?? [];

        var query = facetQuery;
        if (selectedCategories.Length > 0)
        {
            query = query.Where(p => p.CategoryId.HasValue && selectedCategories.Contains(p.CategoryId.Value));
        }

        var rawVariants = await context.Variants
            .AsNoTracking()
            .Where(v => query.Any(p => p.Id == v.ProductId))
            .Select(v => new { v.ProductId, v.Color, v.Size })
            .ToListAsync(cancellationToken);

        var colorFacets = rawVariants
            .Where(v => !string.IsNullOrWhiteSpace(v.Color))
            .GroupBy(v => v.Color.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key)
            .Select(g => new ShopVariantFacet
            {
                Value = g.First().Color.Trim(),
                ProductCount = g.Select(x => x.ProductId).Distinct().Count()
            })
            .ToArray();

        var sizeFacets = rawVariants
            .Where(v => !string.IsNullOrWhiteSpace(v.Size))
            .GroupBy(v => v.Size.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key)
            .Select(g => new ShopVariantFacet
            {
                Value = g.First().Size.Trim(),
                ProductCount = g.Select(x => x.ProductId).Distinct().Count()
            })
            .ToArray();

        var selectedColors = colors?
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray() ?? [];

        var selectedSizes = sizes?
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray() ?? [];

        if (selectedColors.Length > 0)
        {
            var normalizedColors = selectedColors.Select(c => c.ToLower()).ToArray();
            query = query.Where(p => p.Variants.Any(v => v.Color != null && normalizedColors.Contains(v.Color.Trim().ToLower())));
        }

        if (selectedSizes.Length > 0)
        {
            var normalizedSizes = selectedSizes.Select(s => s.ToLower()).ToArray();
            query = query.Where(p => p.Variants.Any(v => v.Size != null && normalizedSizes.Contains(v.Size.Trim().ToLower())));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var selectedSort = NormalizeSort(sortBy);
        var orderedQuery = selectedSort switch
        {
            "price-asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price-desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "name-asc" => query.OrderBy(p => p.Name).ThenBy(p => p.Id),
            "name-desc" => query.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            "newest" => query.OrderByDescending(p => p.Id),
            _ => query.OrderBy(p => p.Id)
        };

        var products = await orderedQuery
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Include(product => product.Variants)
            .ToListAsync(cancellationToken);

        return new ShopCatalogViewModel
        {
            Products = products,
            Categories = categoryEntities.Select(category => new ShopCategoryFacet
            {
                Id = category.Id,
                Name = category.Name,
                ProductCount = categoryCounts.GetValueOrDefault(category.Id)
            }).ToArray(),
            SelectedCategoryIds = selectedCategories,
            Colors = colorFacets,
            SelectedColors = selectedColors,
            Sizes = sizeFacets,
            SelectedSizes = selectedSizes,
            Search = normalizedSearch,
            HasCatalogProducts = priceBounds is not null,
            CatalogMinPrice = priceBounds?.Min ?? 0,
            CatalogMaxPrice = priceBounds?.Max ?? 0,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            SortBy = selectedSort,
            ViewMode = string.Equals(viewMode, "list", StringComparison.OrdinalIgnoreCase) ? "list" : "grid",
            ErrorMessage = invalidPriceRange ? "Minimum qiymət maksimum qiymətdən böyük ola bilməz." : null,
            Page = page,
            PageSize = PageSize,
            TotalItems = totalItems
        };
    }

    private static string NormalizeSort(string? sortBy) => sortBy?.Trim().ToLowerInvariant() switch
    {
        "price-asc" => "price-asc",
        "price-desc" => "price-desc",
        "name-asc" => "name-asc",
        "name-desc" => "name-desc",
        "newest" => "newest",
        _ => "default"
    };
}