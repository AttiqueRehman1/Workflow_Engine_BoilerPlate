using System.ComponentModel.DataAnnotations;

namespace Wfe.Infrastructure.Outbox;

/// <summary>Configuration section <c>Outbox</c>.</summary>
public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    [Range(1, 200)]
    public int BatchSize { get; set; } = 20;

    [Range(1, 50)]
    public int MaxAttempts { get; set; } = 10;

    [Range(1, 300)]
    public int PollSeconds { get; set; } = 5;
}
