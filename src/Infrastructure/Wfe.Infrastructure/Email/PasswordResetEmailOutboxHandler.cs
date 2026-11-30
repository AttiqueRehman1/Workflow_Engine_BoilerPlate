using System.Text.Json;
using Wfe.Application.Auth;
using Wfe.Infrastructure.Outbox;

namespace Wfe.Infrastructure.Email;

/// <summary>Delivers <see cref="RequestPasswordResetHandler.OutboxType"/> rows as emails.</summary>
internal sealed class PasswordResetEmailOutboxHandler(IEmailSender sender) : IOutboxMessageHandler
{
    public string Type => RequestPasswordResetHandler.OutboxType;

    public async Task DeliverAsync(string payload, CancellationToken cancellationToken)
    {
        var message = JsonSerializer.Deserialize<PasswordResetEmailMessage>(payload, OutboxWriter.PayloadJson)
            ?? throw new InvalidOperationException("The password-reset email payload is empty.");

        await sender.SendAsync(PasswordResetEmailComposer.Compose(message), cancellationToken);
    }
}
