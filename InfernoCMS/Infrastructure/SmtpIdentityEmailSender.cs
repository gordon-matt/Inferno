using Inferno.Identity.Services;
using Inferno.Web.Messaging.Services;

namespace InfernoCMS.Infrastructure;

/// <summary>
/// Sends Identity confirmation and password-reset mail from the site's message templates.
/// The active mail plugin receives the message through <see cref="IEmailSender"/>.
/// </summary>
public sealed class SmtpIdentityEmailSender(IAccountMailer accountMailer)
    : Microsoft.AspNetCore.Identity.UI.Services.IEmailSender
{
    /// <inheritdoc />
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        string link = System.Net.WebUtility.HtmlDecode(ExtractLink(htmlMessage));
        if (string.Equals(subject, "Reset Password", StringComparison.OrdinalIgnoreCase))
        {
            await accountMailer.SendResetPasswordAsync(email, link);
            return;
        }

        await accountMailer.SendConfirmEmailAsync(email, link);
    }

    internal static string ExtractLink(string htmlMessage)
    {
        if (string.IsNullOrWhiteSpace(htmlMessage))
        {
            return string.Empty;
        }

        int href = htmlMessage.IndexOf("href=", StringComparison.OrdinalIgnoreCase);
        if (href < 0)
        {
            return htmlMessage;
        }

        int start = href + 5;
        if (start >= htmlMessage.Length)
        {
            return string.Empty;
        }

        char quote = htmlMessage[start];
        if (quote is '\'' or '"')
        {
            int end = htmlMessage.IndexOf(quote, start + 1);
            return end < 0 ? htmlMessage[(start + 1)..] : htmlMessage[(start + 1)..end];
        }

        int space = htmlMessage.IndexOfAny([' ', '>'], start);
        return space < 0 ? htmlMessage[start..] : htmlMessage[start..space];
    }
}

/// <summary>Sends Inferno Identity controller mail through the same account templates.</summary>
public sealed class SmtpInfernoIdentityEmailSender(IAccountMailer accountMailer)
    : Inferno.Identity.Services.IEmailSender
{
    /// <inheritdoc />
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        string link = System.Net.WebUtility.HtmlDecode(SmtpIdentityEmailSender.ExtractLink(message));
        if (string.Equals(subject, "Reset Password", StringComparison.OrdinalIgnoreCase))
        {
            await accountMailer.SendResetPasswordAsync(email, link);
            return;
        }

        await accountMailer.SendConfirmEmailAsync(email, link);
    }
}
