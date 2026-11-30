using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wfe.Domain.Auditing;

namespace Wfe.Infrastructure.Persistence.Configurations;

internal sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.OccurredAt).IsRequired();
        builder.Property(e => e.Action).HasMaxLength(AuditLogEntry.MaxActionLength).IsRequired();
        builder.Property(e => e.TargetType).HasMaxLength(AuditLogEntry.MaxTargetTypeLength).IsRequired();
        builder.Property(e => e.TargetId).HasMaxLength(AuditLogEntry.MaxTargetIdLength).IsRequired();
        builder.Property(e => e.ActorId).HasMaxLength(AuditLogEntry.MaxActorLength);
        builder.Property(e => e.ActorName).HasMaxLength(AuditLogEntry.MaxActorLength);
        builder.Property(e => e.CorrelationId).HasMaxLength(AuditLogEntry.MaxCorrelationIdLength);

        // Before and After hold JSON documents (jsonb on PostgreSQL).
        builder.Property(e => e.Before).HasColumnType(JsonColumnType.Value);
        builder.Property(e => e.After).HasColumnType(JsonColumnType.Value);

        builder.HasIndex(e => new { e.TenantId, e.OccurredAt }).IsDescending(false, true);
        builder.HasIndex(e => new { e.TenantId, e.TargetType, e.TargetId });
    }
}
