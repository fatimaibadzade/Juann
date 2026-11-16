using juan.ViewModels;

namespace juan.Services;

public interface IShopService
{
    Task<ShopCatalogViewModel> GetCatalogAsync(
        IReadOnlyCollection<int>? categoryIds,
        IReadOnlyCollection<string>? colors,
        IReadOnlyCollection<string>? sizes,
        decimal? minPrice,
        decimal? maxPrice,
        string? search,
        string? sortBy,
        string? viewMode,
        int page,
        CancellationToken cancellationToken = default);
}