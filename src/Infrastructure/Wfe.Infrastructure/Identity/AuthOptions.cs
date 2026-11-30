using System.ComponentModel.DataAnnotations;

namespace Wfe.Infrastructure.Identity;

/// <summary>
/// Configuration section <c>Auth</c>: issuing and validating Wfe access tokens (ADR-014).
/// The signing key comes from user secrets or <c>Auth__SigningKey</c>, never appsettings.json.
/// </summary>
public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256 key, at least 32 characters.</summary>
    [Required]
    [MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Range(1, 60)]
    public int AccessTokenMinutes { get; set; } = 15;
}
