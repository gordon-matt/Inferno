using Inferno.Web.Messaging.Services;

namespace InfernoCMS.Infrastructure;

/// <summary>
/// Sends Identity confirmation and password-reset mail through Inferno's SMTP sender.
/// The Kourier plugin replaces this when it is installed.
/// </summary>
public sealed class SmtpIdentityEmailSender(IEmailSender emailSender)
    : Microsoft.AspNetCore.Identity.UI.Services.IEmailSender
{
    /// <inheritdoc />
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        emailSender.Send(subject, htmlMessage, email);
        return Task.CompletedTask;
    }
}

/// <summary>Sends Inferno Identity controller mail through the same SMTP sender.</summary>
public sealed class SmtpInfernoIdentityEmailSender(IEmailSender emailSender)
    : Inferno.Identity.Services.IEmailSender
{
    /// <inheritdoc />
    public Task SendEmailAsync(string email, string subject, string message)
    {
        emailSender.Send(subject, message, email);
        return Task.CompletedTask;
    }
}
