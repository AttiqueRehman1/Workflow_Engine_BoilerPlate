using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Infrastructure.Identity;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class PortalUserLoginConfiguration : IEntityTypeConfiguration<PortalUserLogin>
{
    public void Configure(EntityTypeBuilder<PortalUserLogin> builder) => builder.ToTable("PortalUserLogins");
}
