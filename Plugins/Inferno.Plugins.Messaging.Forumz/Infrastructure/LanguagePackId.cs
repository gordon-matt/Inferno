using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Indonesian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Forum" },
        { ForumzLocalizableStrings.Moderate, "Moderasi forum" },
        { ForumzLocalizableStrings.ModerateDescription, "Buat forum, pindahkan topik, dan sunting kiriman apa pun." },
        { ForumzLocalizableStrings.OpenInNewTab, "Buka di lembar baru" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Forum mempertahankan bilah atasnya sendiri. Biarkan ini nonaktif untuk menampilkannya di bawah menu situs." },
        { ForumzLocalizableStrings.Post, "Kirim di forum" },
        { ForumzLocalizableStrings.PostDescription, "Memulai topik dan membalas. Tidak membuka area pengelola dengan sendirinya." },
        { ForumzLocalizableStrings.Title, "Forum" },
    };
}
