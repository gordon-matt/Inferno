using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Italian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Aggiungere la chiave dell'account di servizio." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Aggiungi il blocco di script" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analisi" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Una chiave è già salvata. Lasciare vuoto questo campo per conservarla." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Non è stato possibile raggiungere Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 giorni" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 giorni" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 giorni" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Dispositivi" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Computer, telefono cellulare e tablet negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics ha restituito una risposta vuota." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "La chiave dell'account di servizio non è un JSON valido." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Incolla la chiave JSON di un account di servizio con accesso Visualizzatore alla proprietà. Viene usata solo per leggere i report." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "La chiave richiede un'e-mail client e una chiave privata." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google non ha accettato la chiave dell'account di servizio." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Non è stato possibile leggere la chiave dell'account di servizio." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Gestisci Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Salva l'ID di misurazione, la proprietà Analytics e l'account di servizio usati dal pannello." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Dal tag di Google, ad esempio G-AB12CD34. Un blocco di contenuto può sostituirlo." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID di misurazione" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "L'ID misurazione deve essere simile a G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Lasciare vuoto per usare l'ID di misurazione delle impostazioni di Google Analytics. Aggiungere il blocco alla zona Scripts in modo che venga eseguito in ogni pagina." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Nessuna visualizzazione di pagina negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Nessuna sessione negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Nessun visitatore negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Nessuna visita in questo intervallo." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Aggiungere un ID proprietà GA4 e una chiave dell'account di servizio per mostrare il numero di visitatori." },
        { GoogleAnalyticsLocalizableStrings.Page, "Pagina" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "L'ID numerico della proprietà GA4. Amministrazione, Impostazioni proprietà." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID proprietà" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "L'ID proprietà deve essere il numero della proprietà GA4, oppure properties/ seguito da tale numero." },
        { GoogleAnalyticsLocalizableStrings.Range, "Intervallo" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics ha rifiutato la richiesta." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Le impostazioni di Google Analytics sono state salvate." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "L'ID misurazione viene inviato con ogni pagina." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Chiave dell'account di servizio" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Impostazioni di Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "L'ID misurazione viene inviato con ogni pagina. La proprietà e l'account di servizio alimentano i widget del cruscotto." },
        { GoogleAnalyticsLocalizableStrings.Show, "Mostra" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Oggi" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Pagine principali" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Le pagine più visualizzate negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Traffico" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Visitatori e visualizzazioni di pagina negli ultimi 7, 28 o 90 giorni." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Origini del traffico" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Da dove provenivano le visite negli ultimi 28 giorni." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics ha restituito una risposta che non è stato possibile leggere." },
        { GoogleAnalyticsLocalizableStrings.Views, "Visualizzazioni" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} visualizzazioni" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Visitatori" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Utenti attivi e visualizzazioni di pagina per oggi, gli ultimi 7 giorni e gli ultimi 28 giorni." },
    };
}
