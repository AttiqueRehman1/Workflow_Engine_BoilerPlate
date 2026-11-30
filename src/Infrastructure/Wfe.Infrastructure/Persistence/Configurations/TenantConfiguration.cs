using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Tenants;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public const string CodeIndexName = "IX_Tenants_Code";
    private const int EnumLength = 32;

    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Code).HasMaxLength(CompanyCode.MaxLength).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(Tenant.MaxNameLength).IsRequired();
        builder.Property(t => t.Industry).HasConversion<string>().HasMaxLength(EnumLength);
        builder.Property(t => t.Size).HasConversion<string>().HasMaxLength(EnumLength);
        builder.Property(t => t.Country).HasMaxLength(2).IsFixedLength().IsRequired();
        builder.Property(t => t.TimeZone).HasMaxLength(64).IsRequired();
        builder.Property(t => t.DefaultLanguage).HasConversion<string>().HasMaxLength(EnumLength);
        builder.Property(t => t.BrandColor).HasMaxLength(7).IsFixedLength().IsRequired();
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(EnumLength);
        builder.Property(t => t.Environment).HasConversion<string>().HasMaxLength(EnumLength);

        builder.HasIndex(t => t.Code).IsUnique().HasDatabaseName(CodeIndexName);
        builder.HasIndex(t => t.Status);
    }
}
