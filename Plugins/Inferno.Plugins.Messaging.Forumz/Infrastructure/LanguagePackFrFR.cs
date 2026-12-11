using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// French (France) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forums" },
        { ForumzLocalizableStrings.Moderate, "Modérer les forums" },
        { ForumzLocalizableStrings.ModerateDescription, "Créer des forums, déplacer des sujets et modifier n'importe quel message." },
        { ForumzLocalizableStrings.OpenInNewTab, "Ouvrir dans un nouvel onglet" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Le forum conserve sa propre barre supérieure. Laissez cette option désactivée pour l'afficher sous le menu du site." },
        { ForumzLocalizableStrings.Post, "Publier dans les forums" },
        { ForumzLocalizableStrings.PostDescription, "Créer des sujets et répondre. N'ouvre pas la zone d'administration à lui seul." },
        { ForumzLocalizableStrings.Title, "Forums" },
    };
}
