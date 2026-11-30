namespace Wfe.Application.Auth;

/// <summary>A refresh token for the response and the hash to store. The token itself is never stored.</summary>
public sealed record NewRefreshToken(string Token, string Hash);
