using juan.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace juan.Controllers;

[Route("Cart")]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CartController(ICartService cart) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await cart.GetAsync(cancellationToken));

    [HttpGet("/cart.html")]
    public IActionResult LegacyCart() => RedirectToAction(nameof(Index));

    [HttpPost("Add")]
    public Task<IActionResult> Add(int productId, int? variantId, int quantity, bool fromDetail, CancellationToken cancellationToken) =>
        ChangeAsync(CartOperation.Add, productId, variantId, quantity, cancellationToken, fromDetail);

    [HttpPost("Increase")]
    public Task<IActionResult> Increase(int productId, int? variantId, CancellationToken cancellationToken) =>
        ChangeAsync(CartOperation.Increase, productId, variantId, 1, cancellationToken);

    [HttpPost("Decrease")]
    public Task<IActionResult> Decrease(int productId, int? variantId, CancellationToken cancellationToken) =>
        ChangeAsync(CartOperation.Decrease, productId, variantId, 1, cancellationToken);

    [HttpPost("Remove")]
    public Task<IActionResult> Remove(int productId, int? variantId, CancellationToken cancellationToken) =>
        ChangeAsync(CartOperation.Remove, productId, variantId, 1, cancellationToken);

    private async Task<IActionResult> ChangeAsync(CartOperation operation, int productId, int? variantId,
        int quantity, CancellationToken cancellationToken, bool fromDetail = false)
    {
        var result = ModelState.IsValid
            ? await cart.ChangeAsync(operation, productId, variantId, quantity, cancellationToken)
            : new CartResult("Məhsul, variant və miqdar dəyərlərini yoxlayın.");

        if (result.Error is not null) TempData["CartError"] = result.Error;
        if (operation == CartOperation.Add && (fromDetail || result.RequiresVariant))
        {
            if (result.Error is null) TempData["DetailCartAdded"] = true;
            return RedirectToAction("Detail", "Home", new { id = productId, variantId });
        }

        return RedirectToAction(nameof(Index));
    }
}
