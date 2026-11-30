using System.Net;
using Wfe.Application.Auth;

namespace Wfe.Infrastructure.Email;

/// <summary>Builds the password-reset email in English or Arabic. Every inserted value is HTML-encoded.</summary>
internal static class PasswordResetEmailComposer
{
    public static EmailMessage Compose(PasswordResetEmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        var lang = message.Language;
        var dir = lang == "ar" ? "rtl" : "ltr";
        var subject = EmailTexts.Format("PasswordReset_Subject", lang, message.CompanyName);
        var greeting = EmailTexts.Format("PasswordReset_Greeting", lang, message.RecipientName);
        var intro = EmailTexts.Format("PasswordReset_Intro", lang, message.CompanyName);
        var button = EmailTexts.Get("PasswordReset_Button", lang);
        var expiry = EmailTexts.Format("PasswordReset_Expiry", lang, message.ExpiresAt.UtcDateTime);
        var ignore = EmailTexts.Get("PasswordReset_Ignore", lang);
        var link = message.Link.AbsoluteUri;

        var html = string.Concat(
            "<!DOCTYPE html><html lang=\"", lang, "\" dir=\"", dir, "\"><body style=\"font-family:Inter,Segoe UI,sans-serif;color:#1B2333;\">",
            "<p>", H(greeting), "</p><p>", H(intro), "</p>",
            "<p><a href=\"", H(link), "\" style=\"display:inline-block;background:#2F5BEA;color:#FFFFFF;padding:10px 18px;border-radius:8px;text-decoration:none;\">", H(button), "</a></p>",
            "<p style=\"color:#5B6478;\">", H(expiry), "</p><p style=\"color:#8A93A6;\">", H(ignore), "</p>",
            "</body></html>");

        var text = string.Join("\r\n\r\n", greeting, intro, $"{button}: {link}", expiry, ignore);

        return new EmailMessage(message.To, subject, html, text, lang);
    }

    private static string H(string value) => WebUtility.HtmlEncode(value);
}
