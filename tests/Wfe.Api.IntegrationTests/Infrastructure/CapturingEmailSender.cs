using System.Collections.Concurrent;
using Wfe.Infrastructure.Email;

namespace Wfe.Api.IntegrationTests.Infrastructure;

/// <summary>Keeps sent emails in memory.</summary>
public sealed class CapturingEmailSender : IEmailSender
{
    public ConcurrentQueue<EmailMessage> Sent { get; } = new();

    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        Sent.Enqueue(message);
        return Task.CompletedTask;
    }
}
