using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Swedish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Lägg till tjänstekontonyckeln." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Lägg till skriptblocket" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analys" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "En nyckel är redan sparad. Lämna detta tomt för att behålla den." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics kunde inte nås." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 dagar" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 dagar" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 dagar" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Enheter" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Dator, mobil och surfplatta under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics returnerade ett tomt svar." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Tjänstekontonyckeln är inte giltig JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Klistra in JSON-nyckeln för ett tjänstekonto med läsaråtkomst till egenskapen. Den används endast för att läsa rapporter." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Nyckeln behöver en klient-e-postadress och en privat nyckel." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google accepterade inte tjänstekontonyckeln." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Det gick inte att läsa tjänstekontonyckeln." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Hantera Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Spara mätnings-ID, Analytics-egenskapen och tjänstekontot som översikten använder." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Från Google-taggen, till exempel G-AB12CD34. Ett innehållsblock kan åsidosätta det." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "Mät-ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "Mätnings-ID bör se ut som G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Lämna tomt för att använda mät-ID från inställningarna för Google Analytics. Lägg till blocket i zonen Scripts så att det körs på varje sida." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Inga sidvisningar under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Inga sessioner under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Inga besökare under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Inga besök i det här intervallet." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Lägg till ett GA4-egenskaps-ID och en tjänstekontonyckel för att visa besökarantal." },
        { GoogleAnalyticsLocalizableStrings.Page, "Sida" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "Det numeriska GA4-egenskaps-ID:t. Administration, Egenskapsinställningar." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "Egenskaps-ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "Egenskaps-ID:t bör vara numret från GA4-egenskapen, eller properties/ följt av det numret." },
        { GoogleAnalyticsLocalizableStrings.Range, "Intervall" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics avvisade begäran." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Inställningarna för Google Analytics har sparats." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "Mätnings-ID skickas med varje sida." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Tjänstekontonyckel" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Inställningar för Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "Mätnings-ID skickas med varje sida. Egenskapen och tjänstekontot matar instrumentpanelens widgetar." },
        { GoogleAnalyticsLocalizableStrings.Show, "Visa" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Idag" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Populäraste sidorna" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "De mest visade sidorna under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Trafik" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Besökare och sidvisningar under de senaste 7, 28 eller 90 dagarna." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Trafikkällor" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Var besöken kom ifrån under de senaste 28 dagarna." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics returnerade ett svar som inte kunde läsas." },
        { GoogleAnalyticsLocalizableStrings.Views, "Visningar" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} visningar" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Besökare" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Aktiva användare och sidvisningar för idag, de senaste 7 dagarna och de senaste 28 dagarna." },
    };
}
