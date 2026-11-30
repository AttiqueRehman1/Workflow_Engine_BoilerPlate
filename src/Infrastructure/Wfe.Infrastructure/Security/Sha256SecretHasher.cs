using System.Security.Cryptography;
using System.Text;
using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Security;

/// <summary>SHA-256 over <c>purpose:secret</c>, hex encoded. Comparison is constant time.</summary>
internal sealed class Sha256SecretHasher : ISecretHasher
{
    public string Hash(string secret, string purpose)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(purpose);

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{purpose}:{secret}")));
    }

    public bool Matches(string secret, string purpose, string hash)
    {
        ArgumentNullException.ThrowIfNull(hash);

        var expected = Encoding.ASCII.GetBytes(hash);
        var actual = Encoding.ASCII.GetBytes(Hash(secret, purpose));
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
