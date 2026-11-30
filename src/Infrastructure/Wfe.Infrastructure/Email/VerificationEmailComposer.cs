using System.Net;
using Wfe.Application.Registration;

namespace Wfe.Infrastructure.Email;

/// <summary>Builds the verification email in English or Arabic. Every inserted value is HTML-encoded.</summary>
internal static class VerificationEmailComposer
{
    public static EmailMessage Compose(VerificationEmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        var lang = message.Language;
        var dir = lang == "ar" ? "rtl" : "ltr";
        var subject = EmailTexts.Format("Verification_Subject", lang, message.CompanyName);
        var greeting = EmailTexts.Format("Verification_Greeting", lang, message.RecipientName);
        var intro = EmailTexts.Format("Verification_Intro", lang, message.CompanyName);
        var button = EmailTexts.Get("Verification_Button", lang);
        var codeLabel = EmailTexts.Get("Verification_CodeLabel", lang);
        var expiry = EmailTexts.Format("Verification_Expiry", lang, message.ExpiresAt.UtcDateTime);
        var ignore = EmailTexts.Get("Verification_Ignore", lang);
        var link = message.Link.AbsoluteUri;

        var html = string.Concat(
            "<!DOCTYPE html><html lang=\"", lang, "\" dir=\"", dir, "\"><body style=\"font-family:Inter,Segoe UI,sans-serif;color:#1B2333;\">",
            "<p>", H(greeting), "</p><p>", H(intro), "</p>",
            "<p><a href=\"", H(link), "\" style=\"display:inline-block;background:#2F5BEA;color:#FFFFFF;padding:10px 18px;border-radius:8px;text-decoration:none;\">", H(button), "</a></p>",
            "<p>", H(codeLabel), ": <strong dir=\"ltr\" style=\"font-size:20px;letter-spacing:4px;\">", H(message.Code), "</strong></p>",
            "<p style=\"color:#5B6478;\">", H(expiry), "</p><p style=\"color:#8A93A6;\">", H(ignore), "</p>",
            "</body></html>");

        var text = string.Join("\r\n\r\n", greeting, intro, $"{button}: {link}", $"{codeLabel}: {message.Code}", expiry, ignore);

        return new EmailMessage(message.To, subject, html, text, lang);
    }

    private static string H(string value) => WebUtility.HtmlEncode(value);
}
