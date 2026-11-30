using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Tenants;
using Wfe.Domain.Users;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

/// <summary>
/// Portal sessions in <c>wfe.PortalSessions</c>. The <c>xmin</c> concurrency token makes two
/// refreshes of the same token race safely: only one rotation commits.
/// </summary>
internal sealed class PortalSessionConfiguration : IEntityTypeConfiguration<PortalSession>
{
    private const int HashLength = 64;

    public void Configure(EntityTypeBuilder<PortalSession> builder)
    {
        builder.ToTable("PortalSessions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.RefreshTokenHash).HasMaxLength(HashLength).IsFixedLength().IsRequired();
        builder.Property(s => s.PreviousRefreshTokenHash).HasMaxLength(HashLength).IsFixedLength();
        builder.Property(s => s.UserAgent).HasMaxLength(PortalSession.MaxUserAgentLength);
        builder.Property(s => s.IpAddress).HasMaxLength(PortalSession.MaxIpAddressLength);
        builder.Property(s => s.EndReason).HasConversion<string>().HasMaxLength(32);
        builder.Ignore(s => s.LastActiveAt);

        // PostgreSQL system column xmin (provider-specific; rowversion on SQL Server).
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasOne<PortalUser>().WithMany().HasForeignKey(s => s.PortalUserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(s => s.RefreshTokenHash).IsUnique();
        builder.HasIndex(s => s.PreviousRefreshTokenHash);
        builder.HasIndex(s => new { s.TenantId, s.PortalUserId, s.ExpiresAt });
    }
}
