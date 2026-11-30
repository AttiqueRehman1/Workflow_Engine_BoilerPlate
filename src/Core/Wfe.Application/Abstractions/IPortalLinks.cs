namespace Wfe.Application.Abstractions;

/// <summary>Absolute links into Wfe.Portal for emails.</summary>
public interface IPortalLinks
{
    Uri EmailVerification(string companyCode, string token);

    Uri PasswordReset(string companyCode, string token);
}
