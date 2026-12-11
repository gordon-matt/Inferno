using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Japanese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "フォーラム" },
        { ForumzLocalizableStrings.Moderate, "フォーラムをモデレート" },
        { ForumzLocalizableStrings.ModerateDescription, "フォーラムの作成、トピックの移動、任意の投稿の編集ができます。" },
        { ForumzLocalizableStrings.OpenInNewTab, "新しいタブで開く" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "フォーラムは独自の上部バーを保持します。サイト メニューの下に表示するには、これをオフのままにしてください。" },
        { ForumzLocalizableStrings.Post, "フォーラムに投稿" },
        { ForumzLocalizableStrings.PostDescription, "トピックの開始と返信ができます。これだけでは管理領域は開きません。" },
        { ForumzLocalizableStrings.Title, "フォーラム" },
    };
}
