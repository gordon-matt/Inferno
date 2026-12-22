using Dependo;
using Inferno.Tenants.Entities;
using Inferno.Tenants.Services;
using Inferno.Web.Infrastructure;
using Inferno.Web.Messaging;
using Inferno.Web.Messaging.Entities;
using Inferno.Web.Messaging.Services;

namespace Inferno.Web.ContentManagement.Areas.Admin.Messaging;

/// <summary>
/// Creates the account confirmation and password-reset templates for each tenant the first time the site starts.
/// </summary>
public class IdentityTemplateStartupTask : IStartupTask
{
    /// <summary>Runs after startup tasks with a lower order.</summary>
    public int Order => 200;

    /// <summary>Creates the account message templates for every tenant that does not already have them.</summary>
    public async Task ExecuteAsync()
    {
        var tenantService = DependoResolver.Instance.Resolve<ITenantService>();
        var templateService = DependoResolver.Instance.Resolve<IMessageTemplateService>();
        var versionService = DependoResolver.Instance.Resolve<IMessageTemplateVersionService>();

        IEnumerable<Tenant> tenants;
        using (var connection = tenantService.OpenConnection())
        {
            tenants = connection.Query().ToList();
        }

        foreach (var tenant in tenants)
        {
            await EnsureAsync(
                templateService,
                versionService,
                tenant.Id,
                SystemMessageTemplates.ConfirmEmail,
                "Confirm your email",
                MessageTemplateDocuments.Email("<p>Please confirm your account by <a href=\"{{ Link }}\">clicking here</a>.</p>"));

            await EnsureAsync(
                templateService,
                versionService,
                tenant.Id,
                SystemMessageTemplates.ResetPassword,
                "Reset Password",
                MessageTemplateDocuments.Email("<p>Please reset your password by <a href=\"{{ Link }}\">clicking here</a>.</p>"));
        }
    }

    private static async Task EnsureAsync(
        IMessageTemplateService templateService,
        IMessageTemplateVersionService versionService,
        int tenantId,
        string name,
        string subject,
        string body)
    {
        var existing = templateService.Find(tenantId, name);
        if (existing != null)
        {
            return;
        }

        var template = await templateService.InsertAsync(new MessageTemplate
        {
            TenantId = tenantId,
            Name = name,
            Enabled = true,
            Tokens = MessageTemplateTokens.Write(SystemMessageTemplates.AccountTokens)
        });

        await versionService.InsertAsync(new MessageTemplateVersion
        {
            MessageTemplateId = template.Id,
            CultureCode = null,
            Subject = subject,
            Data = body,
            DateCreatedUtc = DateTime.UtcNow,
            DateModifiedUtc = DateTime.UtcNow
        });
    }
}