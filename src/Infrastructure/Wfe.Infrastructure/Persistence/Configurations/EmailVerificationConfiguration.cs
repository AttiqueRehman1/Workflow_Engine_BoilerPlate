using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Tenants;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class EmailVerificationConfiguration : IEntityTypeConfiguration<EmailVerification>
{
    private const int HashLength = 64;

    public void Configure(EntityTypeBuilder<EmailVerification> builder)
    {
        builder.ToTable("EmailVerifications");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();
        builder.Property(v => v.Email).HasMaxLength(EmailVerification.MaxEmailLength).IsRequired();
        builder.Property(v => v.TokenHash).HasMaxLength(HashLength).IsFixedLength().IsRequired();
        builder.Property(v => v.CodeHash).HasMaxLength(HashLength).IsFixedLength().IsRequired();

        builder.HasOne<PortalUser>().WithMany().HasForeignKey(v => v.PortalUserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(v => v.TenantId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => new { v.TenantId, v.PortalUserId, v.CreatedAt });
        builder.HasIndex(v => v.TokenHash).IsUnique();
    }
}
