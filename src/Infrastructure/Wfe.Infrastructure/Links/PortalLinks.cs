using Microsoft.Extensions.Options;
using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Links;

internal sealed class PortalLinks(IOptions<PortalOptions> options) : IPortalLinks
{
    public const string VerifyEmailPath = "verify-email";
    public const string ResetPasswordPath = "reset-password";

    public Uri EmailVerification(string companyCode, string token) => Build(VerifyEmailPath, companyCode, token);

    public Uri PasswordReset(string companyCode, string token) => Build(ResetPasswordPath, companyCode, token);

    private Uri Build(string path, string companyCode, string token)
    {
        var baseUrl = options.Value.BaseUrl ?? throw new InvalidOperationException("Portal:BaseUrl is not configured.");
        var query = $"?company={Uri.EscapeDataString(companyCode)}&token={Uri.EscapeDataString(token)}";
        return new Uri(baseUrl, path + query);
    }
}
