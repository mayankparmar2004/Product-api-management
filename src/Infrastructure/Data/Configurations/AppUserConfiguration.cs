using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> e)
    {
        e.ToTable("AppUser");
        e.HasKey(x => x.Id);
        e.Property(x => x.Email).HasMaxLength(255).IsRequired();
        e.Property(x => x.PasswordHash).IsRequired();
        e.Property(x => x.Role).HasMaxLength(50).IsRequired();
        e.HasIndex(x => x.Email).IsUnique();
    }
}
