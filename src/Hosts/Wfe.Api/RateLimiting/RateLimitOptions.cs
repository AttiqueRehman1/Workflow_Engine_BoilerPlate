using System.ComponentModel.DataAnnotations;

namespace Wfe.Api.RateLimiting;

/// <summary>Configuration section <c>RateLimits:Anonymous</c>: the per-IP window for anonymous endpoints (ADR-017).</summary>
public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimits:Anonymous";

    [Range(1, 10_000)]
    public int PermitLimit { get; set; } = 20;

    [Range(1, 86_400)]
    public int WindowSeconds { get; set; } = 60;
}
