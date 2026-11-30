using System.Text.Json;
using Wfe.Application.Registration;
using Wfe.Infrastructure.Outbox;

namespace Wfe.Infrastructure.Email;

/// <summary>Delivers <see cref="VerificationEmailIssuer.OutboxType"/> rows as emails.</summary>
internal sealed class VerificationEmailOutboxHandler(IEmailSender sender) : IOutboxMessageHandler
{
    public string Type => VerificationEmailIssuer.OutboxType;

    public async Task DeliverAsync(string payload, CancellationToken cancellationToken)
    {
        var message = JsonSerializer.Deserialize<VerificationEmailMessage>(payload, OutboxWriter.PayloadJson)
            ?? throw new InvalidOperationException("The verification email payload is empty.");

        await sender.SendAsync(VerificationEmailComposer.Compose(message), cancellationToken);
    }
}
