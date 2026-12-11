using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Polish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Fora" },
        { ForumzLocalizableStrings.Moderate, "Moderuj fora" },
        { ForumzLocalizableStrings.ModerateDescription, "Tworzenie forów, przenoszenie tematów i edytowanie dowolnego wpisu." },
        { ForumzLocalizableStrings.OpenInNewTab, "Otwórz w nowej karcie" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Forum zachowuje własny górny pasek. Pozostaw to wyłączone, aby wyświetlić je pod menu witryny." },
        { ForumzLocalizableStrings.Post, "Pisanie na forach" },
        { ForumzLocalizableStrings.PostDescription, "Rozpoczynanie tematów i odpowiadanie. Samo w sobie nie otwiera obszaru administracyjnego." },
        { ForumzLocalizableStrings.Title, "Fora" },
    };
}
