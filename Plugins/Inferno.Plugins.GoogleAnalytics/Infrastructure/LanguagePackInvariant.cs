using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>English text for the Google Analytics plugin.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings { get; } = new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Add the service account key." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Add the script block" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analytics" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "A key is already saved. Leave this blank to keep it." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics could not be reached." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 days" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 days" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 days" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Devices" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Desktop, mobile and tablet over the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics returned an empty response." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "The service account key is not valid JSON." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Paste the JSON key of a service account that has Viewer access to the property. It is used only to read reports." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "The key needs a client email and a private key." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google did not accept the service account key." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "The service account key could not be read." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Manage Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Save the measurement ID, the Analytics property and the service account used by the dashboard." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "From the Google tag, for example G-AB12CD34. A content block can override it." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "Measurement ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "The measurement ID should look like G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Leave blank to use the measurement ID from Google Analytics settings. Add the block to the Scripts zone so it runs on every page." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "No page views in the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "No sessions in the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "No visitors in the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "No visits in this range." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Add a GA4 property ID and a service account key to show visitor numbers." },
        { GoogleAnalyticsLocalizableStrings.Page, "Page" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "The numeric GA4 property ID. Admin, Property settings." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "Property ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "The property ID should be the number from the GA4 property, or properties/ followed by that number." },
        { GoogleAnalyticsLocalizableStrings.Range, "Range" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics refused the request." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics settings saved." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "The measurement ID is sent with every page." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Service account key" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics settings" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "The measurement ID is sent with every page. The property and service account feed the dashboard widgets." },
        { GoogleAnalyticsLocalizableStrings.Show, "Show" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Today" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Top pages" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "The most viewed pages in the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Traffic" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Visitors and page views over the last 7, 28 or 90 days." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Traffic sources" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Where visits came from in the last 28 days." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics returned a response that could not be read." },
        { GoogleAnalyticsLocalizableStrings.Views, "Views" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} views" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Visitors" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Active users and page views for today, the last 7 days and the last 28 days." },
    };
}
