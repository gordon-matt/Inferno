using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// German (Austria) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Foren" },
        { ForumzLocalizableStrings.Moderate, "Foren moderieren" },
        { ForumzLocalizableStrings.ModerateDescription, "Foren erstellen, Themen verschieben und beliebige Beiträge bearbeiten." },
        { ForumzLocalizableStrings.OpenInNewTab, "In einem neuen Tab öffnen" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Das Forum behält seine eigene obere Leiste. Lassen Sie diese Option aus, damit es unter dem Website-Menü angezeigt wird." },
        { ForumzLocalizableStrings.Post, "In Foren schreiben" },
        { ForumzLocalizableStrings.PostDescription, "Themen starten und antworten. Öffnet den Administrationsbereich nicht von selbst." },
        { ForumzLocalizableStrings.Title, "Foren" },
    };
}
