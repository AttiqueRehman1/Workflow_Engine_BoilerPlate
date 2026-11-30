namespace Wfe.Infrastructure.Email;

/// <summary>A composed email ready to send.</summary>
public sealed record EmailMessage(string To, string Subject, string HtmlBody, string TextBody, string Language);
