using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Outbox;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class OutboxEventConfiguration : IEntityTypeConfiguration<OutboxEvent>
{
    public void Configure(EntityTypeBuilder<OutboxEvent> builder)
    {
        builder.ToTable("OutboxEvents");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Type).HasMaxLength(OutboxEvent.MaxTypeLength).IsRequired();
        builder.Property(e => e.Payload).HasColumnType(JsonColumnType.Value).IsRequired();
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(e => e.LastError).HasMaxLength(OutboxEvent.MaxErrorLength);

        // Required index from persistence.md. (InstanceId, CreatedAt) arrives with instances (feature 15).
        builder.HasIndex(e => new { e.Status, e.NextAttemptAt });
        builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
    }
}
