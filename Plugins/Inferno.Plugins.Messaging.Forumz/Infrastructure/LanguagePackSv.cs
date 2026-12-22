using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Swedish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forum" },
        { ForumzLocalizableStrings.Moderate, "Moderera forum" },
        { ForumzLocalizableStrings.ModerateDescription, "Skapa forum, flytta ämnen och redigera alla inlägg." },
        { ForumzLocalizableStrings.OpenInNewTab, "Öppna i en ny flik" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Forumet behåller sitt eget övre fält. Låt detta vara avstängt för att visa det under webbplatsens meny." },
        { ForumzLocalizableStrings.Post, "Skriva i forum" },
        { ForumzLocalizableStrings.PostDescription, "Starta ämnen och svara. Öppnar inte administratörsområdet av sig själv." },
        { ForumzLocalizableStrings.Title, "Forum" },
    };
}
