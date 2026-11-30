using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Tenants;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

/// <summary>
/// Identity users in <c>wfe.PortalUsers</c>. Identity's own indexes are kept and made unique, so an
/// email belongs to one user across all companies; the database enforces it even under races.
/// </summary>
internal sealed class PortalUserConfiguration : IEntityTypeConfiguration<PortalUser>
{
    public const string UserNameIndexName = "UserNameIndex";
    public const string EmailIndexName = "EmailIndex";

    public void Configure(EntityTypeBuilder<PortalUser> builder)
    {
        builder.ToTable("PortalUsers");
        builder.Property(u => u.FullName).HasMaxLength(PortalUser.MaxFullNameLength).IsRequired();
        builder.Property(u => u.JobTitle).HasMaxLength(PortalUser.MaxJobTitleLength);
        builder.Property(u => u.PhoneNumber).HasMaxLength(32);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(32);
        builder.Property(u => u.PreferredLanguage).HasMaxLength(PortalUser.MaxLanguageLength).IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(u => u.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => u.NormalizedEmail).IsUnique().HasDatabaseName(EmailIndexName);
        builder.HasIndex(u => u.TenantId);
    }
}
