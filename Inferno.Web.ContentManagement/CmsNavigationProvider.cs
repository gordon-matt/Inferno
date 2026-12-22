using Dependo;
using Inferno.Web.Navigation;
using Microsoft.Extensions.Localization;
using Pluginz.Registry;

namespace Inferno.Web.ContentManagement;

/// <summary>Adds the CMS and messaging groups to the admin menu.</summary>
public class CmsNavigationProvider : INavigationProvider
{
    /// <summary>Resolves <see cref="T"/> from the dependency container.</summary>
    public CmsNavigationProvider()
    {
        T = DependoResolver.Instance.Resolve<IStringLocalizer>();
    }

    /// <summary>Localizer used for the menu captions.</summary>
    public IStringLocalizer T { get; set; }

    #region INavigationProvider Members

    /// <summary>The admin menu these items belong to.</summary>
    public string MenuName => InfernoWebConstants.Areas.Admin;

    /// <summary>Adds the CMS group, and the built-in messaging group when Kourier is not handling email.</summary>
    /// <param name="builder">The admin menu being built.</param>
    public void GetNavigation(NavigationBuilder builder)
    {
        builder.Add(T[InfernoCmsLocalizableStrings.Navigation.CMS].Value, "2", BuildCmsMenu);
        if (!KourierIsActive())
        {
            builder.Add(T[InfernoCmsLocalizableStrings.Messaging.Title].Value, "2", BuildMessagingMenu);
        }
    }

    #endregion INavigationProvider Members

    private void BuildCmsMenu(NavigationItemBuilder builder)
    {
        builder.Icon("fas fa-edit");

        // Blog
        builder.Add(T[InfernoCmsLocalizableStrings.Blog.Title].Value, "5", blog =>
        {
            blog.Icon("fas fa-paperclip").Permission(CmsConstants.Policies.BlogWrite);

            blog.Add(T[InfernoCmsLocalizableStrings.Blog.Posts].Value, "1", item => item
                .Url("/admin/blog/posts")
                .Icon("fas fa-file")
                .Permission(CmsConstants.Policies.BlogWrite));

            blog.Add(T[InfernoCmsLocalizableStrings.Blog.Categories].Value, "2", item => item
                .Url("/admin/blog/categories")
                .Icon("fas fa-folder")
                .Permission(CmsConstants.Policies.BlogWrite));

            blog.Add(T[InfernoCmsLocalizableStrings.Blog.Tags].Value, "3", item => item
                .Url("/admin/blog/tags")
                .Icon("fas fa-tag")
                .Permission(CmsConstants.Policies.BlogWrite));
        });

        // Content Blocks
        builder.Add(T[InfernoCmsLocalizableStrings.ContentBlocks.Title].Value, "5", item => item
            .Url("/admin/blocks/content-blocks")
            .Icon("grid")
            .Permission(CmsConstants.Policies.ContentBlocksRead));

        // Media
        builder.Add(T[InfernoCmsLocalizableStrings.Media.Title].Value, "5", item => item
            .Url("/admin/media/index")
            .Icon("image")
            .Permission(CmsConstants.Policies.MediaRead));

        // Menus
        builder.Add(T[InfernoCmsLocalizableStrings.Menus.Title].Value, "5", item => item
            .Url("/admin/menus/index")
            .Icon("menu")
            .Permission(CmsConstants.Policies.MenusRead));

        // Pages
        builder.Add(T[InfernoCmsLocalizableStrings.Pages.Title].Value, "5", item => item
            .Url("/admin/pages/index")
            .Icon("fas fa-code")
            .Permission(CmsConstants.Policies.PagesRead));

        // Subscribers
        builder.Add(T[InfernoCmsLocalizableStrings.Newsletters.Subscribers].Value, "5", item => item
            .Url("/admin/newsletters/subscribers")
            .Icon("fas fa-users")
            .Permission(CmsConstants.Policies.NewsletterRead));

        // XML Sitemap
        builder.Add(T[InfernoCmsLocalizableStrings.Sitemap.XMLSitemap].Value, "5", item => item
            .Url("/admin/sitemap/xml-sitemap")
            .Icon("fas fa-map")
            .Permission(CmsConstants.Policies.SitemapRead));
    }

    private void BuildMessagingMenu(NavigationItemBuilder builder)
    {
        builder.Icon("fas fa-envelope");

        builder.Add(T[InfernoCmsLocalizableStrings.Messaging.MessageTemplates].Value, "5", item => item
            .Url("/admin/messaging/templates")
            .Icon("fas fa-envelope")
            .Permission(CmsConstants.Policies.MessagingRead));

        builder.Add(T[InfernoCmsLocalizableStrings.Messaging.QueuedEmails].Value, "5", item => item
            .Url("/admin/messaging/queued-emails")
            .Icon("fas fa-inbox")
            .Permission(CmsConstants.Policies.MessagingRead));
    }

    /// <summary>Kourier replaces the built-in templates and queue, so those menu items stay hidden while it is loaded.</summary>
    private static bool KourierIsActive()
    {
        try
        {
            return DependoResolver.Instance.Resolve<IPluginRegistry>()
                .IsActive("Inferno.Plugins.Messaging.Kourier");
        }
        catch (Exception)
        {
            return false;
        }
    }

}