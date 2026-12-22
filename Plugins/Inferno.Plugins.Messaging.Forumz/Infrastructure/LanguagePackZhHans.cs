using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Chinese (Simplified) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "论坛" },
        { ForumzLocalizableStrings.Moderate, "管理论坛" },
        { ForumzLocalizableStrings.ModerateDescription, "创建论坛、移动主题并编辑任何帖子。" },
        { ForumzLocalizableStrings.OpenInNewTab, "在新标签页中打开" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "论坛保留自己的顶栏。关闭此项可将其显示在网站菜单下方。" },
        { ForumzLocalizableStrings.Post, "在论坛中发帖" },
        { ForumzLocalizableStrings.PostDescription, "发起主题并回复。此项本身不会打开管理区域。" },
        { ForumzLocalizableStrings.Title, "论坛" },
    };
}
