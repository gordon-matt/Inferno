using Ardalis.Result;
using Inferno.Web.Messaging.Entities;

namespace Inferno.Web.Messaging.Services;

/// <summary>The subject and HTML body produced from a message template.</summary>
/// <param name="Subject">The rendered subject.</param>
/// <param name="Body">The rendered HTML body.</param>
public sealed record RenderedMessageTemplate(string Subject, string Body);

/// <summary>Loads a template, checks its declared tokens, and fills the subject and body.</summary>
public interface IMessageTemplateRendererService
{
    /// <summary>
    /// Renders <paramref name="templateName"/> for <paramref name="tenantId"/>.
    /// A missing, disabled, or incomplete template is a failed result rather than an empty message.
    /// </summary>
    /// <param name="tenantId">The tenant that owns the template.</param>
    /// <param name="templateName">The template name. The match is exact.</param>
    /// <param name="cultureCode">The preferred culture. Empty uses the version with no culture.</param>
    /// <param name="tokens">Values for the template. Every token listed on the template must be present.</param>
    /// <returns>The rendered subject and body, or why the template could not be used.</returns>
    Result<RenderedMessageTemplate> Render(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens);
}

/// <inheritdoc cref="IMessageTemplateRendererService" />
public sealed class MessageTemplateRenderer(
    IMessageTemplateService templates,
    IMessageTemplateVersionService versions,
    ITokenizer tokenizer,
    IEnumerable<IMessageTemplateRenderer> bodyRenderers) : IMessageTemplateRendererService
{
    /// <inheritdoc />
    public Result<RenderedMessageTemplate> Render(
        int tenantId,
        string templateName,
        string cultureCode,
        IEnumerable<Token> tokens)
    {
        if (string.IsNullOrWhiteSpace(templateName))
        {
            return Result<RenderedMessageTemplate>.Invalid(new ValidationError
            {
                Identifier = "Template",
                ErrorMessage = "The template name is required.",
            });
        }

        var supplied = tokens as IList<Token> ?? tokens?.ToList() ?? [];
        var template = templates.Find(tenantId, templateName);
        if (template is null)
        {
            return Result<RenderedMessageTemplate>.NotFound($"The message template '{templateName}' was not found.");
        }

        if (!template.Enabled)
        {
            return Result<RenderedMessageTemplate>.Invalid(new ValidationError
            {
                Identifier = "Template",
                ErrorMessage = $"The message template '{templateName}' is disabled.",
            });
        }

        var missing = MessageTemplateTokens.Missing(template.Tokens, supplied);
        if (missing.Count > 0)
        {
            return Result<RenderedMessageTemplate>.Invalid(new ValidationError
            {
                Identifier = "Tokens",
                ErrorMessage = $"The message template '{templateName}' needs values for {string.Join(", ", missing)}.",
            });
        }

        var version = versions.FindOne(template.Id, cultureCode);
        if (version is null)
        {
            return Result<RenderedMessageTemplate>.NotFound($"The message template '{templateName}' has no version to send.");
        }

        string subject = tokenizer.Replace(version.Subject, supplied, htmlEncode: false);
        string bodySource = version.Data ?? string.Empty;
        foreach (var renderer in bodyRenderers)
        {
            string rendered = renderer.ToHtml(bodySource, version.Subject);
            if (rendered is not null)
            {
                bodySource = rendered;
                break;
            }
        }

        string body = tokenizer.Replace(bodySource, supplied, htmlEncode: true);
        return Result.Success(new RenderedMessageTemplate(subject ?? string.Empty, body ?? string.Empty));
    }
}
