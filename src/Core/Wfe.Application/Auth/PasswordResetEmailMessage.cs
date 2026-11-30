namespace Wfe.Application.Auth;

/// <summary>Outbox payload of <see cref="RequestPasswordResetHandler.OutboxType"/>. Holds a secret; scrubbed once sent.</summary>
public sealed record PasswordResetEmailMessage(
    string To,
    string RecipientName,
    string CompanyName,
    string CompanyCode,
    Uri Link,
    string Language,
    DateTimeOffset ExpiresAt);
