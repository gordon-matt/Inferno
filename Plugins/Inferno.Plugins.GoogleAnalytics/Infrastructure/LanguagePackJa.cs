using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Japanese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "サービス アカウント キーを追加します。" },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "スクリプト ブロックを追加" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "分析" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "キーは既に保存されています。そのまま使うには、ここを空のままにしてください。" },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analyticsに接続できませんでした。" },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 日" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 日" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 日" },
        { GoogleAnalyticsLocalizableStrings.Devices, "デバイス" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "過去 28 日間のデスクトップ、モバイル、タブレット。" },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analyticsが空の応答を返しました。" },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "サービス アカウント キーは有効な JSON ではありません。" },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "プロパティの閲覧者権限を持つサービス アカウントの JSON キーを貼り付けます。レポートの読み取りにのみ使用されます。" },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "キーにはクライアントのメールと秘密鍵が必要です。" },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Googleはサービスアカウントキーを受け入れませんでした。" },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "サービス アカウント キーを読み取れませんでした。" },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analyticsを管理" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "測定 ID、Analytics プロパティ、および画面で使うサービス アカウントを保存します。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Googleタグから取得します。例: G-AB12CD34。コンテンツブロックで上書きできます。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "測定ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "測定 ID は G-AB12CD34 のような形式である必要があります。" },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "空のままにすると、Google Analytics設定の測定IDが使われます。すべてのページで実行されるように、ブロックをScriptsゾーンに追加してください。" },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "過去28日間にページビューはありません。" },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "過去28日間にセッションはありません。" },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "過去28日間に訪問者はいません。" },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "この範囲に訪問はありません。" },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "訪問者数を表示するには、GA4 プロパティ ID とサービス アカウント キーを追加します。" },
        { GoogleAnalyticsLocalizableStrings.Page, "ページ" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 プロパティの数値 ID。管理、プロパティ設定。" },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "プロパティ ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "プロパティ ID は、GA4 プロパティの番号、または properties/ の後にその番号を付けたものである必要があります。" },
        { GoogleAnalyticsLocalizableStrings.Range, "範囲" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analyticsが要求を拒否しました。" },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analyticsの設定を保存しました。" },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "測定 ID はすべてのページで送信されます。" },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "サービス アカウント キー" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analyticsの設定" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "測定 ID はすべてのページで送信されます。プロパティとサービス アカウントがダッシュボードのウィジェットにデータを供給します。" },
        { GoogleAnalyticsLocalizableStrings.Show, "表示" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "今日" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "上位のページ" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "過去 28 日間で最も閲覧されたページ。" },
        { GoogleAnalyticsLocalizableStrings.Traffic, "トラフィック" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "過去 7、28、90 日間の訪問者とページビュー。" },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "トラフィック ソース" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "過去 28 日間のアクセス元。" },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analyticsが読み取れない応答を返しました。" },
        { GoogleAnalyticsLocalizableStrings.Views, "閲覧数" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} 回の表示" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "訪問者" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "今日、過去 7 日間、過去 28 日間のアクティブ ユーザーとページ閲覧数。" },
    };
}
