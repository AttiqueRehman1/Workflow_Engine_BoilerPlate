using Microsoft.AspNetCore.Identity;
using Wfe.Domain.Common;
using Wfe.Domain.Users;

namespace Wfe.Infrastructure.Identity;

/// <summary>
/// A company portal user (ASP.NET Core Identity, ADR-014), stored in <c>wfe.PortalUsers</c>.
/// <c>UserName</c> is the email. Emails are unique across all companies.
/// </summary>
public sealed class PortalUser : IdentityUser<Guid>, ITenantOwned
{
    public const int MaxFullNameLength = 200;
    public const int MaxJobTitleLength = 100;
    public const int MaxLanguageLength = 8;

    /// <summary>Stamped from the tenant context on insert.</summary>
    public Guid TenantId { get; private set; }

    public string FullName { get; set; } = string.Empty;

    public string? JobTitle { get; set; }

    public PortalRole Role { get; set; }

    /// <summary><c>en</c> or <c>ar</c>.</summary>
    public string PreferredLanguage { get; set; } = "en";

    public DateTimeOffset CreatedAt { get; set; }
}
