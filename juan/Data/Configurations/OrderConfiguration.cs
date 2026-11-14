using juan.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace juan.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.FullName).IsRequired().HasMaxLength(150);
            builder.Property(o => o.Address).IsRequired().HasMaxLength(300);
            builder.Property(o => o.Phone).IsRequired().HasMaxLength(30);
            builder.Property(o => o.TotalPrice).HasColumnType("decimal(18,2)");
        }
    }
}