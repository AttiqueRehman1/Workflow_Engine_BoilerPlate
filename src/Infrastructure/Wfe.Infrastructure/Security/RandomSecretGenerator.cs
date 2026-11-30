using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Security;

internal sealed class RandomSecretGenerator : ISecretGenerator
{
    private const int TokenBytes = 32;

    public string NewToken() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));

    public string NewNumericCode(int digits)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(digits, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(digits, 9);

        var upper = (int)Math.Pow(10, digits);
        return RandomNumberGenerator.GetInt32(0, upper).ToString(CultureInfo.InvariantCulture).PadLeft(digits, '0');
    }
}
