using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Tenants;
using Wfe.Domain.Users;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

/// <summary>Password-reset links in <c>wfe.PasswordResets</c>, stored only as hashes.</summary>
internal sealed class PasswordResetConfiguration : IEntityTypeConfiguration<PasswordReset>
{
    private const int HashLength = 64;

    public void Configure(EntityTypeBuilder<PasswordReset> builder)
    {
        builder.ToTable("PasswordResets");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.TokenHash).HasMaxLength(HashLength).IsFixedLength().IsRequired();

        // Two clicks on one link at once: only one consumes it.
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasOne<PortalUser>().WithMany().HasForeignKey(r => r.PortalUserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => r.TokenHash).IsUnique();
        builder.HasIndex(r => new { r.TenantId, r.PortalUserId, r.CreatedAt });
    }
}
