using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Italian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forum" },
        { ForumzLocalizableStrings.Moderate, "Modera i forum" },
        { ForumzLocalizableStrings.ModerateDescription, "Creare forum, spostare argomenti e modificare qualsiasi intervento." },
        { ForumzLocalizableStrings.OpenInNewTab, "Apri in una nuova scheda" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Il forum mantiene la propria barra superiore. La lasci disattivata per mostrarlo sotto il menu del sito." },
        { ForumzLocalizableStrings.Post, "Pubblicare nei forum" },
        { ForumzLocalizableStrings.PostDescription, "Avviare discussioni e rispondere. Non apre l'area di amministrazione da solo." },
        { ForumzLocalizableStrings.Title, "Forum" },
    };
}
