using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Vietnamese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Diễn đàn" },
        { ForumzLocalizableStrings.Moderate, "Kiểm duyệt diễn đàn" },
        { ForumzLocalizableStrings.ModerateDescription, "Tạo diễn đàn, chuyển chủ đề và sửa mọi bài viết." },
        { ForumzLocalizableStrings.OpenInNewTab, "Mở trong thẻ mới" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Diễn đàn giữ thanh trên của riêng nó. Hãy tắt mục này để hiển thị nó bên dưới menu trang web." },
        { ForumzLocalizableStrings.Post, "Đăng trong diễn đàn" },
        { ForumzLocalizableStrings.PostDescription, "Bắt đầu chủ đề và trả lời. Quyền này tự nó không mở khu vực quản trị." },
        { ForumzLocalizableStrings.Title, "Diễn đàn" },
    };
}
