using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Polish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Dodaj klucz konta usługi." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Dodaj blok skryptu" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analityka" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Klucz jest już zapisany. Pozostaw to pole puste, aby go zachować." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Nie można połączyć się z Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 dni" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 dni" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 dni" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Urządzenia" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Komputer, telefon i tablet z ostatnich 28 dni." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics zwrócił pustą odpowiedź." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Klucz konta usługi nie jest prawidłowym JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Wklej klucz JSON konta usługi z dostępem przeglądającego do usługi. Służy wyłącznie do odczytu raportów." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Klucz wymaga adresu e-mail klienta i klucza prywatnego." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google nie zaakceptował klucza konta usługi." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Nie można odczytać klucza konta usługi." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Zarządzaj Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Zapisz ID pomiaru, właściwość Analytics i konto usługi używane przez pulpit." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Ze znacznika Google, na przykład G-AB12CD34. Blok treści może go zastąpić." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID pomiaru" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "ID pomiaru powinien wyglądać jak G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Pozostaw puste, aby użyć ID pomiaru z ustawień Google Analytics. Dodaj blok do strefy Scripts, aby działał na każdej stronie." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Brak wyświetleń stron w ciągu ostatnich 28 dni." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Brak sesji w ciągu ostatnich 28 dni." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Brak odwiedzających w ciągu ostatnich 28 dni." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Brak wizyt w tym zakresie." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Dodaj ID właściwości GA4 oraz klucz konta usługi, aby pokazać liczby odwiedzających." },
        { GoogleAnalyticsLocalizableStrings.Page, "Strona" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "Numeryczny ID usługi GA4. Administracja, Ustawienia usługi." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID usługi" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "ID usługi powinien być numerem z usługi GA4 albo properties/ z tym numerem." },
        { GoogleAnalyticsLocalizableStrings.Range, "Zakres" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics odrzucił żądanie." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Ustawienia Google Analytics zostały zapisane." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "ID pomiaru jest wysyłany z każdą stroną." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Klucz konta usługi" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Ustawienia Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "ID pomiaru jest wysyłany z każdą stroną. Usługa i konto usługi zasilają widżety pulpitu." },
        { GoogleAnalyticsLocalizableStrings.Show, "Pokaż" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Dzisiaj" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Najpopularniejsze strony" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Najczęściej wyświetlane strony z ostatnich 28 dni." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Ruch" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Odwiedzający i wyświetlenia stron z ostatnich 7, 28 lub 90 dni." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Źródła ruchu" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Skąd pochodziły wizyty w ostatnich 28 dniach." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics zwrócił odpowiedź, której nie można odczytać." },
        { GoogleAnalyticsLocalizableStrings.Views, "Wyświetlenia" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} wyświetleń" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Odwiedzający" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Aktywni użytkownicy i wyświetlenia stron na dziś, ostatnie 7 dni i ostatnie 28 dni." },
    };
}
