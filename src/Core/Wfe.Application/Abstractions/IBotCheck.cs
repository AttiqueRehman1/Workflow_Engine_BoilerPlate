namespace Wfe.Application.Abstractions;

/// <summary>Verifies a bot-check widget token (ADR-017). The provider adapter lives in Infrastructure.</summary>
public interface IBotCheck
{
    /// <param name="action">What the user is doing, for example <c>register</c>.</param>
    Task<bool> VerifyAsync(string? token, string action, CancellationToken cancellationToken);
}
