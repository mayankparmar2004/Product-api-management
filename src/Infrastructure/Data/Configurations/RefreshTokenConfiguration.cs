using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> e)
    {
        e.ToTable("RefreshToken");
        e.HasKey(x => x.Id);
        e.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        e.HasIndex(x => x.TokenHash).IsUnique();
        e.HasOne(x => x.AppUser).WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.AppUserId);
    }
}
