using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Vietnamese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Thêm khóa tài khoản dịch vụ." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Thêm khối tập lệnh" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Phân tích" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Đã lưu một khóa. Để trống mục này nếu muốn giữ khóa đó." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Không thể kết nối với Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 ngày" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 ngày" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 ngày" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Thiết bị" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Máy tính để bàn, thiết bị di động và máy tính bảng trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics đã trả về phản hồi trống." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "Khóa tài khoản dịch vụ không phải là JSON hợp lệ." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Dán khóa JSON của tài khoản dịch vụ có quyền Người xem đối với tài sản. Khóa chỉ dùng để đọc báo cáo." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "Khóa cần email máy khách và khóa riêng." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google không chấp nhận khóa tài khoản dịch vụ." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Không thể đọc khóa tài khoản dịch vụ." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Quản lý Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Lưu ID đo lường, tài sản Analytics và tài khoản dịch vụ mà bảng điều khiển sử dụng." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Từ thẻ Google, ví dụ G-AB12CD34. Một khối nội dung có thể ghi đè giá trị này." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID đo lường" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "ID đo lường phải có dạng G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Để trống để dùng ID đo lường từ cài đặt Google Analytics. Thêm khối vào vùng Scripts để nó chạy trên mọi trang." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Không có lượt xem trang trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Không có phiên nào trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Không có khách truy cập trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Không có lượt truy cập trong khoảng này." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Thêm ID tài sản GA4 và khóa tài khoản dịch vụ để hiện số lượng khách truy cập." },
        { GoogleAnalyticsLocalizableStrings.Page, "Trang" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "ID số của tài sản GA4. Quản trị, Cài đặt tài sản." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID tài sản" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "ID tài sản phải là số từ tài sản GA4, hoặc properties/ theo sau bởi số đó." },
        { GoogleAnalyticsLocalizableStrings.Range, "Phạm vi" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics đã từ chối yêu cầu." },
        { GoogleAnalyticsLocalizableStrings.Saved, "Đã lưu cài đặt Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "ID đo lường được gửi cùng mọi trang." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Khóa tài khoản dịch vụ" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Cài đặt Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "ID đo lường được gửi cùng mọi trang. Tài sản và tài khoản dịch vụ cung cấp dữ liệu cho các tiện ích trên bảng điều khiển." },
        { GoogleAnalyticsLocalizableStrings.Show, "Hiển thị" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Hôm nay" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Trang hàng đầu" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Các trang được xem nhiều nhất trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Lưu lượng" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Khách truy cập và lượt xem trang trong 7, 28 hoặc 90 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Nguồn lưu lượng" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Lượt truy cập đến từ đâu trong 28 ngày qua." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics đã trả về phản hồi không thể đọc." },
        { GoogleAnalyticsLocalizableStrings.Views, "Lượt xem" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} lượt xem" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Khách truy cập" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Người dùng hoạt động và lượt xem trang cho hôm nay, 7 ngày qua và 28 ngày qua." },
    };
}
