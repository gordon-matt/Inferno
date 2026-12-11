using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Chinese (Traditional) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "論壇" },
        { ForumzLocalizableStrings.Moderate, "管理論壇" },
        { ForumzLocalizableStrings.ModerateDescription, "創建論壇、移動主題並編輯任何帖子。" },
        { ForumzLocalizableStrings.OpenInNewTab, "在新標签頁中打開" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "論壇保留自己的頂栏。關閉此項可將其顯示在網站選單下方。" },
        { ForumzLocalizableStrings.Post, "在論壇中發帖" },
        { ForumzLocalizableStrings.PostDescription, "發起主題並回復。此項本身不會打開管理區域。" },
        { ForumzLocalizableStrings.Title, "論壇" },
    };
}
