using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class PortalUserClaimConfiguration : IEntityTypeConfiguration<PortalUserClaim>
{
    public void Configure(EntityTypeBuilder<PortalUserClaim> builder) => builder.ToTable("PortalUserClaims");
}
