namespace Wfe.Application.Abstractions;

/// <summary>
/// The tenant of the current request or job, resolved once from the caller's credential.
/// Never taken from a request body, query string or UI state.
/// </summary>
public interface ITenantContext
{
    /// <summary>The current tenant, or <see cref="Guid.Empty"/> when unresolved.</summary>
    Guid TenantId { get; }

    bool IsResolved { get; }
}
