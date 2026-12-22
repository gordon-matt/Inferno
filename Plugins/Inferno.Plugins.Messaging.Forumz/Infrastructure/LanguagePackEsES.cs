using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Spanish (Spain) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Foros" },
        { ForumzLocalizableStrings.Moderate, "Moderar foros" },
        { ForumzLocalizableStrings.ModerateDescription, "Crear foros, mover temas y editar cualquier publicación." },
        { ForumzLocalizableStrings.OpenInNewTab, "Abrir en una pestaña nueva" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "El foro conserva su propia barra superior. Déjelo desactivado para mostrarlo bajo el menú del sitio." },
        { ForumzLocalizableStrings.Post, "Publicar en foros" },
        { ForumzLocalizableStrings.PostDescription, "Iniciar temas y responder. No abre el área de administración por sí solo." },
        { ForumzLocalizableStrings.Title, "Foros" },
    };
}
