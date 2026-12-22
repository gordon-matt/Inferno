using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Arabic text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "المنتديات" },
        { ForumzLocalizableStrings.Moderate, "إدارة المنتديات" },
        { ForumzLocalizableStrings.ModerateDescription, "إنشاء المنتديات ونقل المواضيع وتحرير أي مشاركة." },
        { ForumzLocalizableStrings.OpenInNewTab, "فتح في علامة تبويب جديدة" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "يحتفظ المنتدى بشريطه العلوي الخاص. اترك هذا الخيار متوقفًا لإظهاره أسفل قائمة الموقع." },
        { ForumzLocalizableStrings.Post, "النشر في المنتديات" },
        { ForumzLocalizableStrings.PostDescription, "بدء المواضيع والرد. لا يفتح منطقة الإدارة من تلقاء نفسه." },
        { ForumzLocalizableStrings.Title, "المنتديات" },
    };
}
