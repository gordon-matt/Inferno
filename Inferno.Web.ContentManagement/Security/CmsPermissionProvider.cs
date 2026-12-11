using Inferno.Web.Security.Permissions;
using Policies = Inferno.Web.ContentManagement.CmsConstants.Policies;

namespace Inferno.Web.ContentManagement.Security;

/// <summary>Declares the CMS permissions, grouped as Content and Marketing, including which ones imply another.</summary>
public sealed class CmsPermissionProvider : IPermissionProvider
{
    /// <summary>Returns the page, block, menu, media, blog, newsletter, messaging, and sitemap permissions.</summary>
    /// <returns>The permissions, with imply links where a write or restore permission includes its read permission.</returns>
    public IEnumerable<Permission> GetPermissions() =>
    [
        new(Policies.PagesRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewPages),
        new(Policies.PagesWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.EditPages) { Implies = [Policies.PagesRead] },
        new(Policies.PageHistoryRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewPageHistory),
        new(Policies.PageHistoryRestore, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.RestorePageVersions) { Implies = [Policies.PageHistoryRead] },
        new(Policies.PageHistoryWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.DeletePageHistory) { Implies = [Policies.PageHistoryRead] },
        new(Policies.ContentBlocksRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewContentBlocks),
        new(Policies.ContentBlocksWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.EditContentBlocks) { Implies = [Policies.ContentBlocksRead] },
        new(Policies.ContentZonesRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewContentZones),
        new(Policies.ContentZonesWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.EditContentZones) { Implies = [Policies.ContentZonesRead] },
        new(Policies.MenusRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewMenus),
        new(Policies.MenusWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.EditMenus) { Implies = [Policies.MenusRead] },
        new(Policies.MediaRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewMedia),
        new(Policies.MediaWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.UploadMedia) { Implies = [Policies.MediaRead] },
        new(Policies.BlogRead, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.ViewBlog),
        new(Policies.BlogWrite, InfernoCmsLocalizableStrings.Permissions.CategoryContent, InfernoCmsLocalizableStrings.Permissions.WriteBlog) { Implies = [Policies.BlogRead] },

        new(Policies.NewsletterRead, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.ViewSubscribers),
        new(Policies.NewsletterWrite, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.ManageSubscribers) { Implies = [Policies.NewsletterRead] },
        new(Policies.MessagingRead, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.ViewMessaging),
        new(Policies.MessagingWrite, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.ManageMessaging) { Implies = [Policies.MessagingRead] },
        new(Policies.SitemapRead, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.ViewSitemap),
        new(Policies.SitemapWrite, InfernoCmsLocalizableStrings.Permissions.CategoryMarketing, InfernoCmsLocalizableStrings.Permissions.EditSitemap) { Implies = [Policies.SitemapRead] },
    ];
}
