namespace Wfe.Application.Abstractions;

/// <summary>The authenticated caller: a portal user, a host app's API client or a job.</summary>
public interface ICurrentUser
{
    /// <summary>Stable id of the caller, or null when anonymous.</summary>
    string? UserId { get; }

    string? DisplayName { get; }

    /// <summary>The portal session of the access token (<c>sid</c>), or null for other callers.</summary>
    Guid? SessionId { get; }
}
