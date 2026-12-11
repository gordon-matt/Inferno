using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Turkish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forumlar" },
        { ForumzLocalizableStrings.Moderate, "Forumları denetle" },
        { ForumzLocalizableStrings.ModerateDescription, "Forumlar oluşturun, konuları taşıyın ve herhangi bir gönderiyi düzenleyin." },
        { ForumzLocalizableStrings.OpenInNewTab, "Yeni sekmede aç" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Forum kendi üst çubuğunu korur. Site menüsünün altında göstermek için bunu kapalı bırakın." },
        { ForumzLocalizableStrings.Post, "Forumlarda gönderi" },
        { ForumzLocalizableStrings.PostDescription, "Konu başlatma ve yanıtlama. Yönetim alanını tek başına açmaz." },
        { ForumzLocalizableStrings.Title, "Forumlar" },
    };
}
