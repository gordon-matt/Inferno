using System.Net.Mail;
using System.Text;
using Ardalis.Result;
using Extenso.Data.Entity;
using Inferno.Caching;
using Inferno.Data.Services;
using Inferno.Web.Messaging.Entities;
using Heroicsoft.NetForge.Results;
using Microsoft.Extensions.Logging;

namespace Inferno.Web.Messaging.Services;

/// <summary>Sends mail. Subject-and-body messages wait in the queue until <see cref="Inferno.Web.Messaging.ProcessQueuedMailTask"/> runs. Template messages are delivered immediately.</summary>
public interface IMessageService : IGenericDataService<QueuedEmail>
{
    /// <summary>Queues an HTML message. The body is not encoded again.</summary>
    /// <param name="tenantId">The tenant the row is stored for.</param>
    /// <param name="subject">The subject. <see langword="null"/> is stored as empty.</param>
    /// <param name="body">The HTML body. <see langword="null"/> is stored as empty.</param>
    /// <param name="toEmailAddress">The recipient address.</param>
    /// <param name="toName">The recipient display name. <see langword="null"/> is stored as empty.</param>
    /// <returns>The queued row id.</returns>
    Guid SendEmailMessage(int tenantId, string subject, string body, string toEmailAddress, string toName = null);

    /// <summary>Queues <paramref name="mailMessage"/> at priority 5. The first recipient is copied onto the row.</summary>
    /// <param name="tenantId">The tenant the row is stored for.</param>
    /// <param name="mailMessage">The message to store. Its first recipient is required.</param>
    /// <returns>The queued row id.</returns>
    Guid SendEmailMessage(int tenantId, MailMessage mailMessage);

    /// <summary>
    /// Sends a message from an enabled template. The requested culture is used, then a version with no culture.
    /// The subject is filled without HTML encoding. The body is passed to the first <see cref="IMessageTemplateRenderer"/>
    /// that returns HTML, then filled with HTML encoding. The default sender delivers the message immediately
    /// and records it in the queue as already sent. A mail plugin may send it through its own templates instead.
    /// </summary>
    /// <param name="tenantId">The tenant whose template is loaded.</param>
    /// <param name="templateName">The template name.</param>
    /// <param name="cultureCode">The preferred culture. Empty skips the culture match and uses the version with no culture.</param>
    /// <param name="tokens">Values substituted into the subject and body.</param>
    /// <param name="toEmailAddress">The recipient address.</param>
    /// <param name="toName">The recipient display name. <see langword="null"/> is stored as empty.</param>
    /// <returns>The queued row id, or a failed result when the template cannot be sent.</returns>
    Result<Guid> SendEmailMessage(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens,
        string toEmailAddress,
        string toName = null);
}

/// <inheritdoc cref="IMessageService" />
public class MessageService : GenericDataService<QueuedEmail>, IMessageService, IQueuedMessageProvider
{
    private readonly IMessageTemplateRendererService templateRenderer;
    private readonly IEmailSender emailSender;
    private readonly ILogger<MessageService> logger;

    /// <summary>Creates the service.</summary>
    /// <param name="cacheManager">Passed to the data service.</param>
    /// <param name="queuedEmailRepository">The queue table.</param>
    /// <param name="templateRenderer">Loads the template, checks its tokens, and fills the subject and body.</param>
    /// <param name="emailSender">Sends template mail immediately. Account confirmation cannot wait for the queue task.</param>
    /// <param name="logger">Records a template that could not be queued.</param>
    public MessageService(
        ICacheManager cacheManager,
        IRepository<QueuedEmail> queuedEmailRepository,
        IMessageTemplateRendererService templateRenderer,
        IEmailSender emailSender,
        ILogger<MessageService> logger)
        : base(cacheManager, queuedEmailRepository)
    {
        this.templateRenderer = templateRenderer;
        this.emailSender = emailSender;
        this.logger = logger;
    }

    /// <inheritdoc />
    public Guid SendEmailMessage(int tenantId, string subject, string body, string toEmailAddress, string toName = null)
    {
        var mailMessage = new MailMessage
        {
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            Subject = subject ?? string.Empty,
            Body = body ?? string.Empty,
            IsBodyHtml = true
        };
        mailMessage.To.Add(new MailAddress(toEmailAddress, toName ?? string.Empty));
        return SendEmailMessage(tenantId, mailMessage);
    }

    /// <inheritdoc />
    public Guid SendEmailMessage(int tenantId, MailMessage mailMessage)
    {
        var queuedEmail = new QueuedEmail
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Priority = 5,
            FromAddress = mailMessage.From?.Address,
            FromName = mailMessage.From?.DisplayName,
            ToAddress = mailMessage.To[0].Address,
            ToName = mailMessage.To[0].DisplayName,
            Subject = mailMessage.Subject,
            MailMessage = MailMessageWrapper.FromMailMessage(mailMessage).ToString(),
            CreatedOnUtc = DateTime.UtcNow
        };

        Insert(queuedEmail);
        return queuedEmail.Id;
    }

    /// <inheritdoc />
    public Result<Guid> SendEmailMessage(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens,
        string toEmailAddress,
        string toName = null)
    {
        var rendered = templateRenderer.Render(tenantId, templateName, cultureCode, tokens);
        if (!rendered.IsSuccess)
        {
            logger.LogWarning(
                "Message template {TemplateName} was not queued for tenant {TenantId}: {Reason}",
                templateName,
                tenantId,
                rendered.GetDisplayMessage());
            return rendered.Status == ResultStatus.NotFound
                ? Result<Guid>.NotFound(rendered.Errors.ToArray())
                : Result<Guid>.Invalid(rendered.ValidationErrors);
        }

        try
        {
            emailSender.Send(rendered.Value.Subject, rendered.Value.Body, toEmailAddress);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Message template {TemplateName} could not be sent for tenant {TenantId}", templateName, tenantId);
            return Result<Guid>.Error("The message could not be sent.");
        }

        using var mailMessage = CreateHtmlMessage(rendered.Value.Subject, rendered.Value.Body, toEmailAddress, toName);
        var queuedEmail = new QueuedEmail
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Priority = 5,
            ToAddress = toEmailAddress,
            ToName = toName ?? string.Empty,
            Subject = rendered.Value.Subject,
            MailMessage = MailMessageWrapper.FromMailMessage(mailMessage).ToString(),
            CreatedOnUtc = DateTime.UtcNow,
            SentOnUtc = DateTime.UtcNow,
        };
        Insert(queuedEmail);
        return Result.Success(queuedEmail.Id);
    }

    private static MailMessage CreateHtmlMessage(string subject, string body, string toEmailAddress, string toName)
    {
        var mailMessage = new MailMessage
        {
            Subject = subject,
            Body = body,
            IsBodyHtml = true,
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
        };
        mailMessage.To.Add(new MailAddress(toEmailAddress, toName ?? string.Empty));
        return mailMessage;
    }

    /// <inheritdoc />
    public IEnumerable<IMailMessage> GetQueuedEmails(int tenantId, int maxSendTries, int maxMessageItems)
    {
        using var connection = OpenConnection();
        return connection
            .Query(x =>
                x.TenantId == tenantId
                && x.SentTries < maxSendTries
                && x.SentOnUtc == null)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.CreatedOnUtc)
            .Take(maxMessageItems)
            .ToList();
    }

    /// <inheritdoc />
    public void OnSendSuccess(IMailMessage mailMessage)
    {
        var entity = (QueuedEmail)mailMessage;
        entity.SentOnUtc = DateTime.UtcNow;
        Update(entity);
    }

    /// <inheritdoc />
    public void OnSendError(IMailMessage mailMessage)
    {
        var entity = (QueuedEmail)mailMessage;
        entity.SentTries++;
        Update(entity);
    }
}
