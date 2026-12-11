using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Russian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "Форумы" },
        { ForumzLocalizableStrings.Moderate, "Модерировать форумы" },
        { ForumzLocalizableStrings.ModerateDescription, "Создание форумов, перемещение тем и правка любых сообщений." },
        { ForumzLocalizableStrings.OpenInNewTab, "Открыть в новой вкладке" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "Форум сохраняет собственную верхнюю панель. Оставьте этот параметр выключенным, чтобы показать ее под меню сайта." },
        { ForumzLocalizableStrings.Post, "Публикация на форумах" },
        { ForumzLocalizableStrings.PostDescription, "Создание тем и ответы. Само по себе не открывает область администрирования." },
        { ForumzLocalizableStrings.Title, "Форумы" },
    };
}
