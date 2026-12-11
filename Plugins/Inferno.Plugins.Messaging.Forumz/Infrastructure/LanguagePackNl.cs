using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Dutch text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forums" },
        { ForumzLocalizableStrings.Moderate, "Forums modereren" },
        { ForumzLocalizableStrings.ModerateDescription, "Forums maken, onderwerpen verplaatsen en elk bericht bewerken." },
        { ForumzLocalizableStrings.OpenInNewTab, "Openen in een nieuw tabblad" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Het forum behoudt zijn eigen bovenbalk. Laat dit uitgeschakeld om het onder het sitemenu weer te geven." },
        { ForumzLocalizableStrings.Post, "Plaatsen in forums" },
        { ForumzLocalizableStrings.PostDescription, "Onderwerpen starten en reageren. Opent het beheergebied niet vanzelf." },
        { ForumzLocalizableStrings.Title, "Forums" },
    };
}
