using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Turkish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Hizmet hesabı anahtarını ekleyin." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Betik bloğunu ekle" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analiz" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Bir anahtar zaten kayıtlı. Korumak için bunu boş bırakın." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics hizmetine ulaşılamadı." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 gün" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 gün" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 gün" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Cihazlar" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Son 28 gündeki masaüstü, mobil ve tablet." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics boş bir yanıt döndürdü." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Hizmet hesabı anahtarı geçerli bir JSON değil." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Mülke Görüntüleyici erişimi olan bir hizmet hesabının JSON anahtarını yapıştırın. Yalnızca raporları okumak için kullanılır." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Anahtarın bir istemci e-postası ve bir özel anahtarı olmalıdır." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google hizmet hesabı anahtarını kabul etmedi." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Hizmet hesabı anahtarı okunamadı." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analytics hizmetini yönet" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Ölçüm ID'sini, Analytics mülkünü ve panonun kullandığı hizmet hesabını kaydedin." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Google etiketinden, örneğin G-AB12CD34. Bir içerik bloğu bunu geçersiz kılabilir." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "Ölçüm ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "Ölçüm ID'si G-AB12CD34 gibi görünmelidir." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Google Analytics ayarlarındaki ölçüm ID değerini kullanmak için boş bırakın. Her sayfada çalışması için bloğu Scripts bölgesine ekleyin." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Son 28 günde sayfa görüntüleme yok." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Son 28 günde oturum yok." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Son 28 günde ziyaretçi yok." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Bu aralıkta ziyaret yok." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Ziyaretçi sayılarını göstermek için bir GA4 mülk ID ve bir hizmet hesabı anahtarı ekleyin." },
        { GoogleAnalyticsLocalizableStrings.Page, "Sayfa" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 mülkünün sayısal ID'si. Yönetim, Mülk ayarları." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "Mülk ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "Mülk ID'si, GA4 mülkündeki numara veya ardından bu numaranın geldiği properties/ olmalıdır." },
        { GoogleAnalyticsLocalizableStrings.Range, "Aralık" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics isteği reddetti." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics ayarları kaydedildi." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "Ölçüm ID'si her sayfayla gönderilir." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Hizmet hesabı anahtarı" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics ayarları" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "Ölçüm ID'si her sayfayla gönderilir. Mülk ve hizmet hesabı pano parçacıklarını besler." },
        { GoogleAnalyticsLocalizableStrings.Show, "Göster" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Bugün" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "En çok ziyaret edilen sayfalar" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Son 28 gündeki en çok görüntülenen sayfalar." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Trafik" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Son 7, 28 veya 90 gündeki ziyaretçiler ve sayfa görüntülemeleri." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Trafik kaynakları" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Son 28 gündeki ziyaretlerin kaynağı." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics okunamayan bir yanıt döndürdü." },
        { GoogleAnalyticsLocalizableStrings.Views, "Görüntülemeler" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} görüntüleme" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Ziyaretçiler" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Bugün, son 7 gün ve son 28 gün için etkin kullanıcılar ve sayfa görüntülemeleri." },
    };
}
