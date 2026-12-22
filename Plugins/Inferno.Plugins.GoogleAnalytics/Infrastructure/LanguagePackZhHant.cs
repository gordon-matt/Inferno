using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Chinese (Traditional) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "新增服務帳戶密钥。" },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "新增脚本塊" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "分析" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "已儲存密钥。將此項留空即可保留它。" },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "無法連接到 Google Analytics。" },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 天" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 天" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 天" },
        { GoogleAnalyticsLocalizableStrings.Devices, "裝置" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "過去 28 天的桌面裝置、移動裝置和平板電腦。" },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics 返回了空響應。" },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "服務帐號密钥不是有效的 JSON。" },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "粘贴對媒體資源具有查看者權限的服務账號 JSON 密钥。它僅用於讀取报告。" },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "密钥需要客戶端電子郵件和私钥。" },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google 未接受服務帳戶密钥。" },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "無法讀取服務帐號密钥。" },
        { GoogleAnalyticsLocalizableStrings.Manage, "管理 Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "儲存衡量 ID、Analytics 媒體資源以及儀表板使用的服務账號。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "來自 Google 代碼，例如 G-AB12CD34。內容塊可以覆蓋它。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "衡量 ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "衡量 ID 的格式應類似 G-AB12CD34。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "留空以使用 Google Analytics 設定中的衡量 ID。將此塊新增到 Scripts 區域，以便它在每個頁面上運行。" },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "過去 28 天沒有頁面瀏覽量。" },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "過去 28 天沒有會話。" },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "過去 28 天內沒有訪客。" },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "此范圍內沒有訪問。" },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "新增 GA4 媒體資源 ID 和服務帳戶密钥以顯示訪客数量。" },
        { GoogleAnalyticsLocalizableStrings.Page, "頁面" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 媒體資源的数字 ID。管理、媒體資源設定。" },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "媒體資源 ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "媒體資源 ID 應為 GA4 媒體資源中的編號，或 properties/ 後接該編號。" },
        { GoogleAnalyticsLocalizableStrings.Range, "范圍" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics 拒絕了該請求。" },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics 設定已儲存。" },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "衡量 ID 會隨每個頁面發送。" },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "服務账號密钥" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics 設定" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "衡量 ID 會隨每個頁面發送。媒體資源和服務帐號為儀表板小組件提供数據。" },
        { GoogleAnalyticsLocalizableStrings.Show, "顯示" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "今天" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "熱門頁面" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "過去 28 天瀏覽量最高的頁面。" },
        { GoogleAnalyticsLocalizableStrings.Traffic, "流量" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "過去 7、28 或 90 天的訪客和頁面瀏覽量。" },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "流量來源" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "過去 28 天的訪問來源。" },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics 返回了無法讀取的響應。" },
        { GoogleAnalyticsLocalizableStrings.Views, "瀏覽量" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} 次瀏覽" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "訪客" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "今天、過去 7 天和過去 28 天的活躍使用者與頁面瀏覽量。" },
    };
}
