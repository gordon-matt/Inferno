using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Hebrew text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "פורומים" },
        { ForumzLocalizableStrings.Moderate, "נהל פורומים" },
        { ForumzLocalizableStrings.ModerateDescription, "יצירת פורומים, העברת נושאים ועריכת כל פרסום." },
        { ForumzLocalizableStrings.OpenInNewTab, "פתיחה בכרטיסייה חדשה" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "הפורום שומר על הסרגל העליון שלו. השאר אפשרות זו כבויה כדי להציג אותו מתחת לתפריט האתר." },
        { ForumzLocalizableStrings.Post, "פרסום בפורומים" },
        { ForumzLocalizableStrings.PostDescription, "פתיחת נושאים ומענה. אינו פותח את אזור הניהול בפני עצמו." },
        { ForumzLocalizableStrings.Title, "פורומים" },
    };
}
