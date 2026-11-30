using Wfe.Application.Abstractions;
using Wfe.Domain.Tenants;

namespace Wfe.Application.Registration;

/// <summary>
/// Creates a verification (hashed link token and code) and queues its email in the current
/// unit of work. Shared by registration and resend; it never commits.
/// </summary>
public sealed class VerificationEmailIssuer(
    IEmailVerificationRepository verifications,
    ISecretGenerator secrets,
    ISecretHasher hasher,
    IOutbox outbox,
    IPortalLinks links,
    IIdGenerator ids,
    IClock clock)
{
    public const string OutboxType = "email.company-verification";
    public const string TokenPurpose = "email-verification-token";
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    public static string CodePurpose(Guid verificationId) => $"email-verification-code:{verificationId:N}";

    public EmailVerification Issue(Tenant tenant, PortalUserSummary user, string language)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(user);

        var id = ids.NewId();
        var token = secrets.NewToken();
        var code = secrets.NewNumericCode(RegistrationRules.VerificationCodeLength);
        var now = clock.UtcNow;

        var verification = EmailVerification.Issue(
            id,
            user.Id,
            user.Email,
            hasher.Hash(token, TokenPurpose),
            hasher.Hash(code, CodePurpose(id)),
            now,
            Lifetime);
        verifications.Add(verification);

        outbox.Enqueue(
            OutboxType,
            new VerificationEmailMessage(
                user.Email,
                user.FullName,
                tenant.Name,
                tenant.Code,
                links.EmailVerification(tenant.Code, token),
                code,
                language,
                verification.ExpiresAt),
            containsSecrets: true);

        return verification;
    }
}
