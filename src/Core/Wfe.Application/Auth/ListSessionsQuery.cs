namespace Wfe.Application.Auth;

/// <summary>The signed-in user's active sessions.</summary>
public sealed record ListSessionsQuery(int Page, int PageSize);
