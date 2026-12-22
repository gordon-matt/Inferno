using System.Net.Mail;
using Ardalis.Result;
using System.Linq;

namespace Inferno.Web.Messaging.Services;

/// <summary>
/// Sends a message template immediately through <see cref="IEmailSender"/>.
/// A mail plugin that replaces <see cref="IEmailSender"/> receives these messages as well.
/// </summary>
public interface ITemplateEmailSender
{
    /// <summary>Renders <paramref name="templateName"/> and sends it to <paramref name="toEmailAddress"/>.</summary>
    /// <param name="tenantId">The tenant that owns the template.</param>
    /// <param name="templateName">The template name.</param>
    /// <param name="cultureCode">The preferred culture.</param>
    /// <param name="tokens">Values for the template tokens.</param>
    /// <param name="toEmailAddress">The recipient address.</param>
    /// <param name="toName">The recipient display name.</param>
    /// <param name="configure">Optional changes to the message, such as attachments, before it is sent.</param>
    /// <returns>Success, or why the template could not be sent.</returns>
    Result Send(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens,
        string toEmailAddress,
        string toName = null,
        Action<MailMessage> configure = null);
}

/// <inheritdoc cref="ITemplateEmailSender" />
public sealed class TemplateEmailSender(
    IMessageTemplateRendererService renderer,
    IEmailSender emailSender) : ITemplateEmailSender
{
    /// <inheritdoc />
    public Result Send(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens,
        string toEmailAddress,
        string toName = null,
        Action<MailMessage> configure = null)
    {
        var rendered = renderer.Render(tenantId, templateName, cultureCode, tokens);
        if (!rendered.IsSuccess)
        {
            return rendered.Status == ResultStatus.NotFound
                ? Result.NotFound(rendered.Errors.FirstOrDefault() ?? "The message template could not be sent.")
                : rendered.ValidationErrors.Any()
                    ? Result.Invalid(rendered.ValidationErrors)
                    : Result.Error(rendered.Errors.FirstOrDefault() ?? "The message template could not be sent.");
        }

        using var mailMessage = new MailMessage
        {
            Subject = rendered.Value.Subject,
            Body = rendered.Value.Body,
            IsBodyHtml = true,
            SubjectEncoding = System.Text.Encoding.UTF8,
            BodyEncoding = System.Text.Encoding.UTF8,
        };
        mailMessage.To.Add(new MailAddress(toEmailAddress, toName ?? string.Empty));
        configure?.Invoke(mailMessage);
        emailSender.Send(mailMessage);
        return Result.Success();
    }
}
