using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Korean text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "포럼" },
        { ForumzLocalizableStrings.Moderate, "포럼 중재" },
        { ForumzLocalizableStrings.ModerateDescription, "포럼을 만들고, 주제를 옮기고, 모든 게시물을 편집합니다." },
        { ForumzLocalizableStrings.OpenInNewTab, "새 탭에서 열기" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "포럼은 자체 상단 표시줄을 유지합니다. 사이트 메뉴 아래에 표시하려면 이 옵션을 끄세요." },
        { ForumzLocalizableStrings.Post, "포럼에 게시" },
        { ForumzLocalizableStrings.PostDescription, "주제를 시작하고 답글을 작성합니다. 이것만으로는 관리 영역이 열리지 않습니다." },
        { ForumzLocalizableStrings.Title, "포럼" },
    };
}
