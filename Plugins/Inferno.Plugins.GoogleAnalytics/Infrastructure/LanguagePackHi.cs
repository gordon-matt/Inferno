using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Hindi text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "सेवा खाता कुंजी जोड़ें।" },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "स्क्रिप्ट ब्लॉक जोड़ें" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "विश्लेषण" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "एक कुंजी पहले से सहेजी गई है। इसे रखने के लिए इसे खाली छोड़ें।" },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics तक नहीं पहुँचा जा सका." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 दिन" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 दिन" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 दिन" },
        { GoogleAnalyticsLocalizableStrings.Devices, "उपकरण" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "पिछले 28 दिनों में डेस्कटॉप, मोबाइल और टैबलेट।" },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics ने एक खाली प्रतिक्रिया लौटाई." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "सेवा खाता कुंजी मान्य JSON नहीं है." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "उस सेवा खाते की JSON कुंजी चिपकाएँ जिसके पास प्रॉपर्टी पर दर्शक पहुँच है। इसका उपयोग केवल रिपोर्ट पढ़ने के लिए होता है।" },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "कुंजी के लिए क्लाइंट ईमेल और निजी कुंजी आवश्यक है." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google ने सेवा खाता कुंजी स्वीकार नहीं की." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "सेवा खाता कुंजी पढ़ी नहीं जा सकी." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analytics प्रबंधित करें" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "माप ID, Analytics प्रॉपर्टी और पटल द्वारा उपयोग किया जाने वाला सेवा खाता सहेजें।" },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Google टैग से, उदाहरण के लिए G-AB12CD34. एक सामग्री ब्लॉक इसे बदल सकता है." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "माप ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "मापन ID G-AB12CD34 जैसा दिखना चाहिए." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Google Analytics सेटिंग्स से माप ID का उपयोग करने के लिए खाली छोड़ दें. ब्लॉक को Scripts क्षेत्र में जोड़ें ताकि यह हर पृष्ठ पर चले." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "पिछले 28 दिनों में कोई पृष्ठ दृश्य नहीं." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "पिछले 28 दिनों में कोई सत्र नहीं." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "पिछले 28 दिनों में कोई आगंतुक नहीं।" },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "इस सीमा में कोई आगमन नहीं।" },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "आगंतुक संख्या दिखाने के लिए एक GA4 प्रॉपर्टी ID और एक सेवा खाता कुंजी जोड़ें।" },
        { GoogleAnalyticsLocalizableStrings.Page, "पृष्ठ" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 प्रॉपर्टी का सांख्यिक ID. व्यवस्थापन, प्रॉपर्टी सेटिंग्स." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "प्रॉपर्टी ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "प्रॉपर्टी ID, GA4 प्रॉपर्टी की संख्या होनी चाहिए, या properties/ के बाद वह संख्या." },
        { GoogleAnalyticsLocalizableStrings.Range, "सीमा" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics ने अनुरोध अस्वीकार कर दिया." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics सेटिंग्स सहेजी गईं." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "मापन ID हर पृष्ठ के साथ भेजा जाता है." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "सेवा खाता कुंजी" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics सेटिंग्स" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "मापन ID हर पृष्ठ के साथ भेजा जाता है. प्रॉपर्टी और सेवा खाता डैशबोर्ड विजेट को डेटा देते हैं." },
        { GoogleAnalyticsLocalizableStrings.Show, "दिखाएँ" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "आज" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "शीर्ष पृष्ठ" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "पिछले 28 दिनों में सबसे अधिक देखे गए पृष्ठ." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "ट्रैफ़िक" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "पिछले 7, 28 या 90 दिनों में आगंतुक और पृष्ठ दृश्य." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "ट्रैफ़िक स्रोत" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "पिछले 28 दिनों में आगमन कहाँ से हुए." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics ने एक ऐसी प्रतिक्रिया लौटाई जिसे पढ़ा नहीं जा सका." },
        { GoogleAnalyticsLocalizableStrings.Views, "दृश्य" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} दृश्य" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "आगंतुक" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "आज, पिछले 7 दिनों और पिछले 28 दिनों के सक्रिय उपयोगकर्ता और पृष्ठ दृश्य।" },
    };
}
