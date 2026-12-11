using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>English text for the forum plugin's Inferno screens.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forums" },
        { ForumzLocalizableStrings.Moderate, "Moderate forums" },
        { ForumzLocalizableStrings.ModerateDescription, "Create forums, move topics, and edit any post." },
        { ForumzLocalizableStrings.OpenInNewTab, "Open in a new tab" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "The forum keeps its own top bar. Leave this off to show it under the site menu." },
        { ForumzLocalizableStrings.Post, "Post in forums" },
        { ForumzLocalizableStrings.PostDescription, "Start topics and reply. Does not open the admin area by itself." },
        { ForumzLocalizableStrings.Title, "Forums" },
    };
}
