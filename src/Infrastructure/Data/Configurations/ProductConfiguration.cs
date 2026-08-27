using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> e)
    {
        e.ToTable("Product");
        e.HasKey(x => x.Id);
        e.Property(x => x.ProductName).HasMaxLength(255).IsRequired();
        e.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
        e.Property(x => x.CreatedOn).IsRequired();
        e.Property(x => x.ModifiedBy).HasMaxLength(100);
        e.HasIndex(x => x.ProductName);
    }
}
