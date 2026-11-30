using System.Globalization;
using System.Text;
using Microsoft.Extensions.Options;
using Wfe.Application.Abstractions;

namespace Wfe.Infrastructure.Email;

/// <summary>
/// Development sender: writes each email as an .eml file (open it in any mail client) into
/// <see cref="EmailOptions.PickupDirectory"/>, or <c>%TEMP%/wfe-mail</c> by default.
/// </summary>
internal sealed class PickupDirectoryEmailSender(IOptions<EmailOptions> options, IIdGenerator ids, IClock clock) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        var settings = options.Value;
        var directory = settings.PickupDirectory ?? Path.Combine(Path.GetTempPath(), "wfe-mail");
        Directory.CreateDirectory(directory);

        var boundary = $"wfe-{ids.NewId():N}";
        var eml = new StringBuilder()
            .Append(CultureInfo.InvariantCulture, $"From: {Encode(settings.FromName)} <{settings.FromAddress}>\r\n")
            .Append(CultureInfo.InvariantCulture, $"To: {message.To}\r\n")
            .Append(CultureInfo.InvariantCulture, $"Subject: {Encode(message.Subject)}\r\n")
            .Append(CultureInfo.InvariantCulture, $"Date: {clock.UtcNow:R}\r\n")
            .Append("MIME-Version: 1.0\r\n")
            .Append(CultureInfo.InvariantCulture, $"Content-Language: {message.Language}\r\n")
            .Append(CultureInfo.InvariantCulture, $"Content-Type: multipart/alternative; boundary=\"{boundary}\"\r\n\r\n")
            .Append(CultureInfo.InvariantCulture, $"--{boundary}\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: 8bit\r\n\r\n{message.TextBody}\r\n")
            .Append(CultureInfo.InvariantCulture, $"--{boundary}\r\nContent-Type: text/html; charset=utf-8\r\nContent-Transfer-Encoding: 8bit\r\n\r\n{message.HtmlBody}\r\n")
            .Append(CultureInfo.InvariantCulture, $"--{boundary}--\r\n");

        var fileName = $"{clock.UtcNow:yyyyMMddHHmmssfff}-{ids.NewId():N}.eml";
        await File.WriteAllTextAsync(Path.Combine(directory, fileName), eml.ToString(), new UTF8Encoding(false), cancellationToken);
    }

    private static string Encode(string header) => $"=?utf-8?B?{Convert.ToBase64String(Encoding.UTF8.GetBytes(header))}?=";
}
