using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Chinese (Simplified) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "添加服务帐户密钥。" },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "添加脚本块" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "分析" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "已保存密钥。将此项留空即可保留它。" },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "无法连接到 Google Analytics。" },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 天" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 天" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 天" },
        { GoogleAnalyticsLocalizableStrings.Devices, "设备" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "过去 28 天的桌面设备、移动设备和平板电脑。" },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics 返回了空响应。" },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "服务帐号密钥不是有效的 JSON。" },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "粘贴对媒体资源具有查看者权限的服务账号 JSON 密钥。它仅用于读取报告。" },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "密钥需要客户端电子邮件和私钥。" },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google 未接受服务帐户密钥。" },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "无法读取服务帐号密钥。" },
        { GoogleAnalyticsLocalizableStrings.Manage, "管理 Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "保存衡量 ID、Analytics 媒体资源以及仪表板使用的服务账号。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "来自 Google 代码，例如 G-AB12CD34。内容块可以覆盖它。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "衡量 ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "衡量 ID 的格式应类似 G-AB12CD34。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "留空以使用 Google Analytics 设置中的衡量 ID。将此块添加到 Scripts 区域，以便它在每个页面上运行。" },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "过去 28 天没有页面浏览量。" },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "过去 28 天没有会话。" },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "过去 28 天内没有访客。" },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "此范围内没有访问。" },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "添加 GA4 媒体资源 ID 和服务帐户密钥以显示访客数量。" },
        { GoogleAnalyticsLocalizableStrings.Page, "页面" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 媒体资源的数字 ID。管理、媒体资源设置。" },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "媒体资源 ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "媒体资源 ID 应为 GA4 媒体资源中的编号，或 properties/ 后接该编号。" },
        { GoogleAnalyticsLocalizableStrings.Range, "范围" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics 拒绝了该请求。" },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics 设置已保存。" },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "衡量 ID 会随每个页面发送。" },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "服务账号密钥" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics 设置" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "衡量 ID 会随每个页面发送。媒体资源和服务帐号为仪表板小组件提供数据。" },
        { GoogleAnalyticsLocalizableStrings.Show, "显示" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "今天" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "热门页面" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "过去 28 天浏览量最高的页面。" },
        { GoogleAnalyticsLocalizableStrings.Traffic, "流量" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "过去 7、28 或 90 天的访客和页面浏览量。" },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "流量来源" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "过去 28 天的访问来源。" },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics 返回了无法读取的响应。" },
        { GoogleAnalyticsLocalizableStrings.Views, "浏览量" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} 次浏览" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "访客" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "今天、过去 7 天和过去 28 天的活跃用户与页面浏览量。" },
    };
}
