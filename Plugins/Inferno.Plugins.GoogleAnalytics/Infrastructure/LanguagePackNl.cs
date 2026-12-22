using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Dutch text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Voeg de serviceaccountsleutel toe." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Het scriptblok toevoegen" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analyse" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Er is al een sleutel opgeslagen. Laat dit leeg om die te behouden." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics kon niet worden bereikt." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 dagen" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 dagen" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 dagen" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Apparaten" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Computer, mobiel apparaat en tablet in de afgelopen 28 dagen." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics heeft een leeg antwoord geretourneerd." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "De serviceaccountsleutel is geen geldige JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Plak de JSON-sleutel van een serviceaccount met leestoegang tot de property. Deze wordt alleen gebruikt om rapporten te lezen." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "De sleutel heeft een client-e-mailadres en een persoonlijke sleutel nodig." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google heeft de serviceaccountsleutel niet geaccepteerd." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "De serviceaccountsleutel kon niet worden gelezen." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analytics beheren" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Sla de metings-ID, de Analytics-property en het serviceaccount op dat door het overzicht wordt gebruikt." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Uit de Google-tag, bijvoorbeeld G-AB12CD34. Een inhoudsblok kan deze waarde overschrijven." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "Meet-ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "De metings-ID moet eruitzien als G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Laat leeg om de meet-ID uit de Google Analytics-instellingen te gebruiken. Voeg het blok toe aan de zone Scripts zodat het op elke pagina wordt uitgevoerd." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Geen paginaweergaven in de afgelopen 28 dagen." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Geen sessies in de afgelopen 28 dagen." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Geen bezoekers in de afgelopen 28 dagen." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Geen bezoeken in dit bereik." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Voeg een GA4-eigenschaps-ID en een serviceaccountsleutel toe om bezoekersaantallen te tonen." },
        { GoogleAnalyticsLocalizableStrings.Page, "Pagina" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "De numerieke GA4-property-ID. Beheer, Property-instellingen." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "Property-ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "De property-ID moet het nummer van de GA4-property zijn, of properties/ gevolgd door dat nummer." },
        { GoogleAnalyticsLocalizableStrings.Range, "Bereik" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics heeft het verzoek geweigerd." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics-instellingen opgeslagen." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "De metings-ID wordt met elke pagina verzonden." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Serviceaccountsleutel" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics-instellingen" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "De metings-ID wordt met elke pagina verzonden. De property en het serviceaccount voeden de dashboardwidgets." },
        { GoogleAnalyticsLocalizableStrings.Show, "Weergeven" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Vandaag" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Populairste pagina's" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "De meest bekeken pagina's in de afgelopen 28 dagen." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Verkeer" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Bezoekers en paginaweergaven in de afgelopen 7, 28 of 90 dagen." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Verkeersbronnen" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Waar bezoeken in de afgelopen 28 dagen vandaan kwamen." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics heeft een antwoord geretourneerd dat niet kon worden gelezen." },
        { GoogleAnalyticsLocalizableStrings.Views, "Weergaven" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} weergaven" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Bezoekers" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Actieve gebruikers en paginaweergaven voor vandaag, de afgelopen 7 dagen en de afgelopen 28 dagen." },
    };
}
