using Wfe.Domain.Users;

namespace Wfe.Application.Abstractions;

/// <summary>What use cases need to know about a portal user.</summary>
public sealed record PortalUserSummary(Guid Id, string Email, string FullName, PortalRole Role, bool EmailConfirmed);
