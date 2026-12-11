using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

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
        { GoogleAnalyticsLocalizableStrings.AddKey, "Добавьте ключ учётной записи службы." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Добавить блок сценария" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Аналитика" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Ключ уже сохранён. Оставьте поле пустым, чтобы сохранить его." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Не удалось связаться с Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 дней" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 дней" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 дней" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Устройства" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Настольные компьютеры, мобильные устройства и планшеты за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics вернул пустой ответ." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Ключ учетной записи службы не является допустимым JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Вставьте ключ JSON учётной записи службы с доступом читателя к ресурсу. Он используется только для чтения отчётов." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Ключу требуются электронная почта клиента и закрытый ключ." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google не принял ключ учётной записи службы." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Не удалось прочитать ключ учетной записи службы." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Управление Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Сохраните ID измерения, ресурс Analytics и учётную запись службы, которые использует панель." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Из тега Google, например G-AB12CD34. Блок содержимого может переопределить его." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID измерения" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "ID измерения должен иметь вид G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Оставьте пустым, чтобы использовать ID измерения из параметров Google Analytics. Добавьте блок в зону Scripts, чтобы он выполнялся на каждой странице." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Нет просмотров страниц за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Нет сеансов за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Нет посетителей за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Нет визитов в этом диапазоне." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Добавьте ID ресурса GA4 и ключ учётной записи службы, чтобы показывать число посетителей." },
        { GoogleAnalyticsLocalizableStrings.Page, "Страница" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "Числовой ID ресурса GA4. Администрирование, параметры ресурса." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID ресурса" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "ID ресурса должен быть номером ресурса GA4 или properties/ с этим номером после него." },
        { GoogleAnalyticsLocalizableStrings.Range, "Диапазон" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics отклонил запрос." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Параметры Google Analytics сохранены." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "ID измерения отправляется с каждой страницей." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Ключ учётной записи службы" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Параметры Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "ID измерения отправляется с каждой страницей. Ресурс и учетная запись службы наполняют виджеты панели мониторинга." },
        { GoogleAnalyticsLocalizableStrings.Show, "Показать" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Сегодня" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Популярные страницы" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Самые просматриваемые страницы за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Трафик" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Посетители и просмотры страниц за последние 7, 28 или 90 дней." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Источники трафика" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Откуда пришли посещения за последние 28 дней." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics вернул ответ, который не удалось прочитать." },
        { GoogleAnalyticsLocalizableStrings.Views, "Просмотры" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} просмотров" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Посетители" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Активные пользователи и просмотры страниц за сегодня, последние 7 дней и последние 28 дней." },
    };
}
