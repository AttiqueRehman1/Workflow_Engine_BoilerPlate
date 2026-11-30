namespace Wfe.Application.Abstractions;

/// <summary>Cryptographically random secrets for links and codes.</summary>
public interface ISecretGenerator
{
    /// <summary>A URL-safe token with at least 256 bits of entropy.</summary>
    string NewToken();

    /// <summary>A numeric code with exactly <paramref name="digits"/> digits.</summary>
    string NewNumericCode(int digits);
}
