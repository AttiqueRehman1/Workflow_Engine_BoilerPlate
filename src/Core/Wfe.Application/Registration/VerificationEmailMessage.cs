namespace Wfe.Application.Registration;

/// <summary>Outbox payload of <see cref="VerificationEmailIssuer.OutboxType"/>. Holds secrets; scrubbed once sent.</summary>
public sealed record VerificationEmailMessage(
    string To,
    string RecipientName,
    string CompanyName,
    string CompanyCode,
    Uri Link,
    string Code,
    string Language,
    DateTimeOffset ExpiresAt);
