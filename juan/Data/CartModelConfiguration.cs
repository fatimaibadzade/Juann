using juan.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace juan.Data;

internal static class CartModelConfiguration
{
    public static void ConfigureCart(this ModelBuilder builder)
    {
        builder.Entity<Variant>(variant =>
        {
            variant.ToTable("Variants", table => table.HasCheckConstraint("CK_Variants_Stock", "[Stock] >= 0"));
            variant.Property(item => item.Color).HasMaxLength(80).IsRequired();
            variant.Property(item => item.Size).HasMaxLength(40).IsRequired();
            variant.HasIndex(item => new { item.ProductId, item.Color, item.Size }).IsUnique();
            variant.HasAlternateKey(item => new { item.ProductId, item.Id });
            variant.HasOne<Product>().WithMany(product => product.Variants)
                .HasForeignKey(item => item.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Cart>(cart =>
        {
            cart.HasIndex(item => item.UserId).IsUnique();
            cart.HasOne(item => item.User).WithMany()
                .HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
            cart.HasMany(item => item.Items).WithOne()
                .HasForeignKey(item => item.CartId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CartItem>(item =>
        {
            item.ToTable("CartItems", table => table.HasCheckConstraint("CK_CartItems_Quantity", "[Quantity] > 0"));
            item.HasIndex(line => new { line.CartId, line.ProductId, line.VariantId })
                .IsUnique().HasFilter(null);
            item.HasOne(line => line.Product).WithMany()
                .HasForeignKey(line => line.ProductId).OnDelete(DeleteBehavior.NoAction);
            item.HasOne(line => line.Variant).WithMany()
                .HasForeignKey(line => new { line.ProductId, line.VariantId })
                .HasPrincipalKey(variant => new { variant.ProductId, variant.Id })
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
