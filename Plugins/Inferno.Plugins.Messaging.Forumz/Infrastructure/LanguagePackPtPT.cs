using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Portuguese (Portugal) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Fóruns" },
        { ForumzLocalizableStrings.Moderate, "Moderar fóruns" },
        { ForumzLocalizableStrings.ModerateDescription, "Criar fóruns, mover tópicos e editar qualquer publicação." },
        { ForumzLocalizableStrings.OpenInNewTab, "Abrir num novo separador" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "O fórum mantém a sua própria barra superior. Deixe isto desligado para o mostrar sob o menu do site." },
        { ForumzLocalizableStrings.Post, "Publicar nos fóruns" },
        { ForumzLocalizableStrings.PostDescription, "Iniciar tópicos e responder. Não abre a área de administração por si só." },
        { ForumzLocalizableStrings.Title, "Fóruns" },
    };
}
