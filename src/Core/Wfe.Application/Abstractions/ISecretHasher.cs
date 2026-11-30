namespace Wfe.Application.Abstractions;

/// <summary>
/// One-way hashes for link tokens and codes. <c>purpose</c> separates uses and can carry a
/// per-record value so equal codes never share a hash.
/// </summary>
public interface ISecretHasher
{
    string Hash(string secret, string purpose);

    /// <summary>Compares in constant time.</summary>
    bool Matches(string secret, string purpose, string hash);
}
