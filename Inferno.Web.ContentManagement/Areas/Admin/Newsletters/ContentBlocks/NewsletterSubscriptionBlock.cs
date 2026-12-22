using Inferno.Security.Membership;
using Localize;
using Inferno.Web.ContentManagement.Areas.Admin.ContentBlocks;

namespace Inferno.Web.ContentManagement.Areas.Admin.Newsletters.ContentBlocks;

/// <summary>A form that subscribes a visitor to the current tenant's newsletter.</summary>
public class NewsletterSubscriptionBlock : ContentBlockBase
{
    /// <inheritdoc />
    public override string Name => LocalizeRuntime.GetString(InfernoCmsLocalizableStrings.ContentBlocks.NewsletterBlockName);

    /// <inheritdoc />
    public override Type EditorType => typeof(Components.NewsletterSubscriptionBlockEditor);

    /// <inheritdoc />
    public override Type DisplayType => typeof(Components.NewsletterSubscriptionBlockDisplay);
}
