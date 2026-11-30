using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class PortalUserTokenConfiguration : IEntityTypeConfiguration<PortalUserToken>
{
    public void Configure(EntityTypeBuilder<PortalUserToken> builder) => builder.ToTable("PortalUserTokens");
}
