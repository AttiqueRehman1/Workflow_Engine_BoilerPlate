namespace Wfe.Contracts.V1.Management.Auth;

/// <summary>Exchanges the current refresh token for new tokens. The old refresh token stops working.</summary>
public sealed record RefreshSessionRequest
{
    public required string CompanyCode { get; init; }

    public required string RefreshToken { get; init; }
}
