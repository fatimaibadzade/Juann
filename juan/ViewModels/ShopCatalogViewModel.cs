using juan.Models;


namespace juan.ViewModels;

public sealed class ShopCatalogViewModel
{
    public IReadOnlyList<Product> Products { get; init; } = [];
    public IReadOnlyList<ShopCategoryFacet> Categories { get; init; } = [];
    public IReadOnlyList<int> SelectedCategoryIds { get; init; } = [];
    public IReadOnlyList<ShopVariantFacet> Colors { get; init; } = [];
    public IReadOnlyList<string> SelectedColors { get; init; } = [];
    public IReadOnlyList<ShopVariantFacet> Sizes { get; init; } = [];
    public IReadOnlyList<string> SelectedSizes { get; init; } = [];
    public string? Search { get; init; }
    public bool HasCatalogProducts { get; init; }
    public decimal CatalogMinPrice { get; init; }
    public decimal CatalogMaxPrice { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public string SortBy { get; init; } = "default";
    public string ViewMode { get; init; } = "grid";
    public string? ErrorMessage { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 9;
    public int TotalItems { get; init; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
    public int FirstItem => TotalItems == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItem => (int)Math.Min((long)Page * PageSize, TotalItems);

    public IReadOnlyList<int?> PageNumbers
    {
        get
        {
            if (TotalPages <= 7)
            {
                return Enumerable.Range(1, TotalPages).Select(page => (int?)page).ToArray();
            }

            var numbers = new SortedSet<int> { 1, TotalPages, Page };
            if (Page > 1) numbers.Add(Page - 1);
            if (Page < TotalPages) numbers.Add(Page + 1);

            var result = new List<int?>();
            int? previous = null;
            foreach (var number in numbers)
            {
                if (previous.HasValue && number - previous.Value > 1)
                {
                    result.Add(null);
                }

                result.Add(number);
                previous = number;
            }

            return result;
        }
    }
}

public sealed class ShopCategoryFacet
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int ProductCount { get; init; }
}

public sealed class ShopVariantFacet
{
    public string Value { get; init; } = string.Empty;
    public int ProductCount { get; init; }
}