using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// German (Germany) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeDE : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-DE";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Fügen Sie den Dienstkontoschlüssel hinzu." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Skriptblock hinzufügen" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analysen" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Ein Schlüssel ist bereits gespeichert. Lassen Sie dieses Feld leer, um ihn zu behalten." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics konnte nicht erreicht werden." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 Tage" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 Tage" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 Tage" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Geräte" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Desktopcomputer, Mobilgerät und Tablet in den letzten 28 Tagen." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics hat eine leere Antwort zurückgegeben." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Der Dienstkontoschlüssel ist kein gültiges JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Fügen Sie den JSON-Schlüssel eines Dienstkontos ein, das Betrachterzugriff auf die Property hat. Er wird nur zum Lesen von Berichten verwendet." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Der Schlüssel benötigt eine Client-E-Mail und einen privaten Schlüssel." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google hat den Dienstkontoschlüssel nicht akzeptiert." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Der Dienstkontoschlüssel konnte nicht gelesen werden." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analytics verwalten" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Speichern Sie die Mess-ID, die Analytics-Property und das Dienstkonto, das die Übersicht verwendet." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Aus dem Google-Tag, zum Beispiel G-AB12CD34. Ein Inhaltsblock kann diesen Wert überschreiben." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "Mess-ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "Die Mess-ID sollte wie G-AB12CD34 aussehen." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Lassen Sie das Feld leer, um die Mess-ID aus den Google Analytics-Einstellungen zu verwenden. Fügen Sie den Block der Zone Scripts hinzu, damit er auf jeder Seite ausgeführt wird." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Keine Seitenaufrufe in den letzten 28 Tagen." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Keine Sitzungen in den letzten 28 Tagen." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Keine Besucher in den letzten 28 Tagen." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Keine Besuche in diesem Bereich." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Fügen Sie eine GA4-Eigenschafts-ID und einen Dienstkontoschlüssel hinzu, um Besucherzahlen anzuzeigen." },
        { GoogleAnalyticsLocalizableStrings.Page, "Seite" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "Die numerische GA4-Property-ID. Verwaltung, Property-Einstellungen." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "Property-ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "Die Property-ID sollte die Nummer aus der GA4-Property sein, oder properties/ gefolgt von dieser Nummer." },
        { GoogleAnalyticsLocalizableStrings.Range, "Bereich" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics hat die Anforderung abgelehnt." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Die Google Analytics-Einstellungen wurden gespeichert." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "Die Mess-ID wird mit jeder Seite gesendet." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Dienstkontoschlüssel" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics-Einstellungen" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "Die Mess-ID wird mit jeder Seite gesendet. Die Property und das Dienstkonto versorgen die Dashboard-Widgets." },
        { GoogleAnalyticsLocalizableStrings.Show, "Anzeigen" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Heute" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Meistbesuchte Seiten" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Die am häufigsten angesehenen Seiten der letzten 28 Tage." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Traffic" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Besucher und Seitenaufrufe der letzten 7, 28 oder 90 Tage." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Trafficquellen" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Woher die Besuche in den letzten 28 Tagen kamen." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics hat eine Antwort zurückgegeben, die nicht gelesen werden konnte." },
        { GoogleAnalyticsLocalizableStrings.Views, "Aufrufe" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} Aufrufe" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Besucher" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Aktive Benutzer und Seitenaufrufe für heute, die letzten 7 Tage und die letzten 28 Tage." },
    };
}
