using juan.Services;
using juan.Data;
using juan.Models;
using juan.ViewModels;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using System.Text.Json;

namespace juan.Services;

public sealed class CartService(AppDbContext db, IHttpContextAccessor accessor) : ICartService
{
    private const string GuestKey = "GuestShoppingCart";
    private static readonly SemaphoreSlim GuestWrites = new(1, 1);

    private HttpContext Http => accessor.HttpContext!;
    private string? UserId => Http.User.Identity?.IsAuthenticated == true
        ? Http.User.FindFirstValue(ClaimTypes.NameIdentifier)
        : null;

    public async Task<CartViewModel> GetAsync(CancellationToken cancellationToken = default)
    {
        var userId = UserId;
        List<SavedLine> lines;
        if (userId is null)
        {
            await Http.Session.LoadAsync(cancellationToken);
            lines = ReadGuest();
        }
        else
        {
            lines = await db.Carts.AsNoTracking().Where(cart => cart.UserId == userId)
                .SelectMany(cart => cart.Items).OrderBy(item => item.Id)
                .Select(item => new SavedLine(item.ProductId, item.VariantId, item.Quantity))
                .ToListAsync(cancellationToken);
        }

        if (lines.Count == 0) return new CartViewModel([]);
        var ids = lines.Select(item => item.ProductId).Distinct().ToArray();
        var products = await db.Products.AsNoTracking().Include(product => product.Variants)
            .Where(product => ids.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        var result = new List<CartLineViewModel>();
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product)) continue;
            var variant = product.Variants.Find(item => item.Id == line.VariantId);
            if (line.VariantId.HasValue && variant is null) continue;

            var label = variant is null ? null : $"{variant.Color} / {variant.Size}";
            var stock = variant?.Stock;
            if (variant is null && product.Variants.Count > 0)
            {
                label = "Ölçü və rəngi yenidən seçin";
                stock = 0;
            }
            result.Add(new CartLineViewModel(product.Id, variant?.Id, product.Name,
                product.ImageUrl, label, product.Price, line.Quantity, stock));
        }
        return new CartViewModel(result);
    }

    public async Task<CartResult> ChangeAsync(CartOperation operation, int productId, int? variantId,
        int quantity, CancellationToken cancellationToken = default)
    {
        if (productId <= 0 || variantId <= 0 || quantity <= 0)
            return new CartResult("Məhsul, variant və miqdar dəyərlərini yoxlayın.");

        var userId = UserId;
        if (userId is not null)
        {
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    return await ChangeAccountAsync(userId, operation, productId, variantId, quantity, cancellationToken);
                }
                catch (Exception ex) when (attempt < 2 &&
                    (ex is SqlException { Number: 1205 } || ex.InnerException is SqlException { Number: 1205 }))
                {
                    db.ChangeTracker.Clear();
                }
            }
        }

        // Session caches its snapshot per request. Load and commit while holding the write lock.
        await GuestWrites.WaitAsync(cancellationToken);
        try
        {
            await Http.Session.LoadAsync(cancellationToken);
            var lines = ReadGuest();
            var index = lines.FindIndex(item => item.ProductId == productId && item.VariantId == variantId);
            var current = index >= 0 ? lines[index].Quantity : 0;
            var (result, next) = await GetNextQuantityAsync(operation, productId, variantId, quantity, current, cancellationToken);
            if (result.Error is not null) return result;

            if (index >= 0) lines.RemoveAt(index);
            if (next > 0) lines.Insert(index < 0 ? lines.Count : index, new SavedLine(productId, variantId, next));
            if (lines.Count == 0) Http.Session.Remove(GuestKey);
            else Http.Session.SetString(GuestKey, JsonSerializer.Serialize(lines));
            await Http.Session.CommitAsync(cancellationToken);
            return result;
        }
        finally
        {
            GuestWrites.Release();
        }
    }

    public async Task ClearGuestAsync(CancellationToken cancellationToken = default)
    {
        await GuestWrites.WaitAsync(cancellationToken);
        try
        {
            await Http.Session.LoadAsync(cancellationToken);
            Http.Session.Remove(GuestKey);
            await Http.Session.CommitAsync(cancellationToken);
        }
        finally
        {
            GuestWrites.Release();
        }
    }

    private List<SavedLine> ReadGuest()
    {
        var json = Http.Session.GetString(GuestKey);
        return json is null ? [] : JsonSerializer.Deserialize<List<SavedLine>>(json) ?? [];
    }

    private async Task<CartResult> ChangeAccountAsync(string userId, CartOperation operation,
        int productId, int? variantId, int quantity, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var resource = "ShoppingCart:" + userId;
        // Lock the owner even before their first cart row exists. Other owners remain independent.
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource = {resource},
                @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
            IF @result < 0 THROW 51000, 'Could not lock shopping cart.', 1;
            """, cancellationToken);

        var cart = await db.Carts.SingleOrDefaultAsync(item => item.UserId == userId, cancellationToken);
        var line = cart is null ? null : await db.CartItems.SingleOrDefaultAsync(item =>
            item.CartId == cart.Id && item.ProductId == productId && item.VariantId == variantId, cancellationToken);
        var (result, next) = await GetNextQuantityAsync(operation, productId, variantId, quantity,
            line?.Quantity ?? 0, cancellationToken);
        if (result.Error is not null) return result;
        if (cart is null && next == 0) return result;

        var now = DateTime.UtcNow;
        if (cart is null)
        {
            if (!await db.Users.AnyAsync(user => user.Id == userId, cancellationToken))
                return new CartResult("Hesabınızı yenidən açın.");
            cart = new Cart { UserId = userId, CreatedAtUtc = now };
            db.Carts.Add(cart);
        }

        cart.UpdatedAtUtc = now;
        if (line is null && next > 0)
            cart.Items.Add(new CartItem { ProductId = productId, VariantId = variantId, Quantity = next });
        else if (line is not null && next == 0)
            db.CartItems.Remove(line);
        else if (line is not null)
            line.Quantity = next;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private async Task<(CartResult Result, int Quantity)> GetNextQuantityAsync(CartOperation operation,
        int productId, int? variantId, int quantity, int current, CancellationToken cancellationToken)
    {
        if (operation == CartOperation.Remove) return (new CartResult(), 0);
        if (operation == CartOperation.Decrease) return (new CartResult(), current > 0 ? Math.Max(1, current - 1) : 0);
        if (operation == CartOperation.Increase && current == 0)
            return (new CartResult("Məhsul səbətdə yoxdur."), current);

        var product = await db.Products.AsNoTracking().Include(item => item.Variants)
            .SingleOrDefaultAsync(item => item.Id == productId, cancellationToken);
        if (product is null) return (new CartResult("Məhsul artıq mövcud deyil."), current);
        if (variantId is null && product.Variants.Count > 0)
            return (new CartResult("Ölçü və rəng seçin.", RequiresVariant: true), current);

        var variant = product.Variants.Find(item => item.Id == variantId);
        if (variantId.HasValue && variant is null)
            return (new CartResult("Seçilmiş variant bu məhsula aid deyil."), current);

        var next = (long)current + (operation == CartOperation.Add ? quantity : 1);
        if (variant is not null && next > variant.Stock)
            return (new CartResult($"Bu variant üçün stokda {variant.Stock} ədəd var."), current);
        if (next > int.MaxValue)
            return (new CartResult("Miqdar icazə verilən həddi aşır."), current);
        return (new CartResult(), (int)next);
    }

    private sealed record SavedLine(int ProductId, int? VariantId, int Quantity);
}
