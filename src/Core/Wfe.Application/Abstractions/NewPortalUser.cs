using Wfe.Domain.Users;

namespace Wfe.Application.Abstractions;

/// <summary>A portal user to create in the current tenant.</summary>
public sealed record NewPortalUser(string FullName, string? JobTitle, string Email, string? Mobile, PortalRole Role, string PreferredLanguage);
