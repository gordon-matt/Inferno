using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Korean text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "서비스 계정 키를 추가하세요." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "스크립트 블록 추가" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "분석" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "키가 이미 저장되어 있습니다. 유지하려면 이 칸을 비워 두세요." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Google Analytics에 연결할 수 없습니다." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28일" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7일" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90일" },
        { GoogleAnalyticsLocalizableStrings.Devices, "장치" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "최근 28일간의 데스크톱, 모바일, 태블릿입니다." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics가 빈 응답을 반환했습니다." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "서비스 계정 키가 올바른 JSON이 아닙니다." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "속성에 대한 보기 권한이 있는 서비스 계정의 JSON 키를 붙여넣으세요. 보고서를 읽는 데만 사용됩니다." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "키에는 클라이언트 이메일과 비공개 키가 필요합니다." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google이 서비스 계정 키를 수락하지 않았습니다." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "서비스 계정 키를 읽을 수 없습니다." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Google Analytics 관리" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "측정 ID, Analytics 속성, 화면에서 사용하는 서비스 계정을 저장하세요." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Google 태그에서 가져옵니다. 예: G-AB12CD34. 콘텐츠 블록이 이를 바꿀 수 있습니다." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "측정 ID" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "측정 ID는 G-AB12CD34 형식이어야 합니다." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "비워 두면 Google Analytics 설정의 측정 ID가 사용됩니다. 모든 페이지에서 실행되도록 블록을 Scripts 영역에 추가하세요." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "최근 28일 동안 페이지 조회가 없습니다." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "최근 28일 동안 세션이 없습니다." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "지난 28일 동안 방문자가 없습니다." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "이 범위에는 방문이 없습니다." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "방문자 수를 표시하려면 GA4 속성 ID와 서비스 계정 키를 추가하세요." },
        { GoogleAnalyticsLocalizableStrings.Page, "페이지" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "GA4 속성의 숫자 ID입니다. 관리, 속성 설정." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "속성 ID" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "속성 ID는 GA4 속성의 번호이거나, properties/ 뒤에 해당 번호가 와야 합니다." },
        { GoogleAnalyticsLocalizableStrings.Range, "범위" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics가 요청을 거부했습니다." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Google Analytics 설정이 저장되었습니다." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "측정 ID는 모든 페이지와 함께 전송됩니다." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "서비스 계정 키" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Google Analytics 설정" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "측정 ID는 모든 페이지와 함께 전송됩니다. 속성과 서비스 계정이 대시보드 위젯에 데이터를 제공합니다." },
        { GoogleAnalyticsLocalizableStrings.Show, "표시" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "오늘" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "상위 페이지" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "최근 28일간 가장 많이 본 페이지입니다." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "트래픽" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "최근 7, 28 또는 90일간의 방문자와 페이지 조회수입니다." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "트래픽 소스" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "최근 28일간 방문의 출처입니다." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics가 읽을 수 없는 응답을 반환했습니다." },
        { GoogleAnalyticsLocalizableStrings.Views, "조회수" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "조회수 {0}" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "방문자" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "오늘, 최근 7일, 최근 28일의 활성 사용자 및 페이지 조회수입니다." },
    };
}
