using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// French (Canada) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Ajoutez la clé du compte de service." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Ajouter le bloc de script" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analytique" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Une clé est déjà enregistrée. Laissez ce champ vide pour la conserver." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics n'a pas pu être joint." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 jours" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 jours" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 jours" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Appareils" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Ordinateur, mobile et tablette au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics a renvoyé une réponse vide." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "La clé du compte de service n'est pas un JSON valide." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Collez la clé JSON d'un compte de service disposant d'un accès Lecteur à la propriété. Elle sert uniquement à lire les rapports." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "La clé nécessite un courriel client et une clé privée." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google n'a pas accepté la clé du compte de service." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "La clé du compte de service n'a pas pu être lue." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Gérer Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Enregistrez l'ID de mesure, la propriété Analytics et le compte de service utilisés par le tableau de bord." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Issu de la balise Google, par exemple G-AB12CD34. Un bloc de contenu peut le remplacer." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID de mesure" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "L'ID de mesure doit ressembler à G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Laissez vide pour utiliser l'ID de mesure des paramètres Google Analytics. Ajoutez le bloc à la zone Scripts afin qu'il s'exécute sur chaque page." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Aucune page vue au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Aucune session au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Aucun visiteur au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Aucune visite dans cette plage." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Ajoutez un ID de propriété GA4 et une clé de compte de service pour afficher le nombre de visiteurs." },
        { GoogleAnalyticsLocalizableStrings.Page, "Page" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "L'ID numérique de la propriété GA4. Administration, Paramètres de la propriété." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID de la propriété" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "L'ID de propriété doit être le numéro de la propriété GA4, ou properties/ suivi de ce numéro." },
        { GoogleAnalyticsLocalizableStrings.Range, "Plage" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics a refusé la demande." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Les paramètres Google Analytics ont été enregistrés." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "L'ID de mesure est envoyé avec chaque page." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Clé du compte de service" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Paramètres Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "L'ID de mesure est envoyé avec chaque page. La propriété et le compte de service alimentent les widgets du tableau de bord." },
        { GoogleAnalyticsLocalizableStrings.Show, "Afficher" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Aujourd'hui" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Pages les plus consultées" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Les pages les plus consultées au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Trafic" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Visiteurs et pages vues au cours des 7, 28 ou 90 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Sources de trafic" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Origine des visites au cours des 28 derniers jours." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics a renvoyé une réponse qui n'a pas pu être lue." },
        { GoogleAnalyticsLocalizableStrings.Views, "Vues" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} vues" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Visiteurs" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Utilisateurs actifs et pages vues pour aujourd'hui, les 7 derniers jours et les 28 derniers jours." },
    };
}
