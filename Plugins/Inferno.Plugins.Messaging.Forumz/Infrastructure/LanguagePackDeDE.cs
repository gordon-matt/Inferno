using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// German (Germany) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeDE : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-DE";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Foren" },
        { ForumzLocalizableStrings.Moderate, "Foren moderieren" },
        { ForumzLocalizableStrings.ModerateDescription, "Foren erstellen, Themen verschieben und beliebige Beiträge bearbeiten." },
        { ForumzLocalizableStrings.OpenInNewTab, "In einer neuen Registerkarte öffnen" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Das Forum behält seine eigene obere Leiste. Lassen Sie diese Option aus, damit es unter dem Website-Menü angezeigt wird." },
        { ForumzLocalizableStrings.Post, "In Foren schreiben" },
        { ForumzLocalizableStrings.PostDescription, "Themen starten und antworten. Öffnet den Administrationsbereich nicht von selbst." },
        { ForumzLocalizableStrings.Title, "Foren" },
    };
}
