namespace Wfe.Infrastructure.Email;

/// <summary>
/// Sends a composed email. Implementations: <see cref="PickupDirectoryEmailSender"/> (local
/// development) and test fakes; an SMTP or provider adapter is added before going live.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
