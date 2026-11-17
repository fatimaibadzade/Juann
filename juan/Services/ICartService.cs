using juan.ViewModels;

namespace juan.Services;

public enum CartOperation { Add, Increase, Decrease, Remove }

public sealed record CartResult(string? Error = null, bool RequiresVariant = false);

public interface ICartService
{
    Task<CartViewModel> GetAsync(CancellationToken cancellationToken = default);
    Task<CartResult> ChangeAsync(CartOperation operation, int productId, int? variantId,
        int quantity, CancellationToken cancellationToken = default);
    Task ClearGuestAsync(CancellationToken cancellationToken = default);
}
