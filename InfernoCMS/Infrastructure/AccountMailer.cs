using Ardalis.Result;
using Heroicsoft.NetForge.Results;
using Inferno.Web;
using Inferno.Web.Messaging;
using Inferno.Web.Messaging.Services;

namespace InfernoCMS.Infrastructure;

/// <summary>Sends Identity confirmation and password-reset mail from the site's message templates.</summary>
public interface IAccountMailer
{
    /// <summary>Sends <see cref="SystemMessageTemplates.ConfirmEmail"/>.</summary>
    Task<Result> SendConfirmEmailAsync(string email, string link);

    /// <summary>Sends <see cref="SystemMessageTemplates.ResetPassword"/>.</summary>
    Task<Result> SendResetPasswordAsync(string email, string link);
}

/// <inheritdoc cref="IAccountMailer" />
public sealed class AccountMailer(
    IMessageService messages,
    IWorkContext workContext,
    ILogger<AccountMailer> logger) : IAccountMailer
{
    /// <inheritdoc />
    public Task<Result> SendConfirmEmailAsync(string email, string link) =>
        Task.FromResult(Send(SystemMessageTemplates.ConfirmEmail, email, link));

    /// <inheritdoc />
    public Task<Result> SendResetPasswordAsync(string email, string link) =>
        Task.FromResult(Send(SystemMessageTemplates.ResetPassword, email, link));

    private Result Send(string templateName, string email, string link)
    {
        var tenant = workContext.CurrentTenant;
        if (tenant is null)
        {
            logger.LogWarning("Account mail {TemplateName} was not sent because no tenant is current", templateName);
            return Result.Error("The current tenant could not be resolved.");
        }

        var sent = messages.SendEmailMessage(
            tenant.Id,
            templateName,
            workContext.CurrentCultureCode,
            [
                new Token("Email", email),
                new Token("Link", link, htmlEncoded: false),
            ],
            email);

        if (!sent.IsSuccess)
        {
            logger.LogWarning(
                "Account mail {TemplateName} was not sent to {Email}: {Reason}",
                templateName,
                email,
                sent.GetDisplayMessage());
            return sent.Status == ResultStatus.NotFound
                ? Result.NotFound(sent.Errors.FirstOrDefault() ?? "The account email could not be sent.")
                : sent.ValidationErrors.Any()
                    ? Result.Invalid(sent.ValidationErrors)
                    : Result.Error(sent.Errors.FirstOrDefault() ?? "The account email could not be sent.");
        }

        return Result.Success();
    }
}
