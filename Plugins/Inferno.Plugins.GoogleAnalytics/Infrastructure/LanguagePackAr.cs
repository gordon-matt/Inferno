using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Arabic text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "أضف مفتاح حساب الخدمة." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "إضافة كتلة البرنامج النصي" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "التحليلات" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "المفتاح محفوظ بالفعل. اترك هذا فارغاً للإبقاء عليه." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "تعذر الوصول إلى Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 يوماً" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 أيام" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 يوماً" },
        { GoogleAnalyticsLocalizableStrings.Devices, "الأجهزة" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "أجهزة سطح المكتب والجوال واللوحي خلال آخر 28 يوماً." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "أرجع Google Analytics استجابة فارغة." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "مفتاح حساب الخدمة ليس JSON صالحًا." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "الصق مفتاح JSON لحساب خدمة لديه صلاحية المشاهد على الخاصية. يُستخدم فقط لقراءة التقارير." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "يحتاج المفتاح إلى بريد إلكتروني للعميل ومفتاح خاص." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "لم يقبل Google مفتاح حساب الخدمة." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "تعذر قراءة مفتاح حساب الخدمة." },
        { GoogleAnalyticsLocalizableStrings.Manage, "إدارة Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "احفظ معرّف القياس وخاصية Analytics وحساب الخدمة الذي تستخدمه لوحة المعلومات." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "من علامة Google، على سبيل المثال G-AB12CD34. يمكن لكتلة محتوى أن تتجاوزها." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID القياس" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "يجب أن يبدو ID القياس مثل G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "اتركه فارغًا لاستخدام ID القياس من إعدادات Google Analytics. أضف الكتلة إلى منطقة Scripts حتى تعمل في كل صفحة." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "لا توجد مشاهدات للصفحات خلال آخر 28 يومًا." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "لا توجد جلسات خلال آخر 28 يومًا." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "لا يوجد زوار خلال آخر 28 يومًا." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "لا توجد زيارات في هذا النطاق." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "أضف ID خاصية GA4 ومفتاح حساب خدمة لعرض أعداد الزوار." },
        { GoogleAnalyticsLocalizableStrings.Page, "صفحة" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "ID الرقمي لخاصية GA4. المسؤول، إعدادات الخاصية." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "معرّف الخاصية" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "يجب أن يكون ID الخاصية هو الرقم من خاصية GA4، أو properties/ متبوعًا بذلك الرقم." },
        { GoogleAnalyticsLocalizableStrings.Range, "النطاق" },
        { GoogleAnalyticsLocalizableStrings.Refused, "رفض Google Analytics الطلب." },
        { GoogleAnalyticsLocalizableStrings.Saved, "تم حفظ إعدادات Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "يُرسل ID القياس مع كل صفحة." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "مفتاح حساب الخدمة" },
        { GoogleAnalyticsLocalizableStrings.Settings, "إعدادات Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "يُرسل ID القياس مع كل صفحة. تغذي الخاصية وحساب الخدمة عناصر لوحة المعلومات." },
        { GoogleAnalyticsLocalizableStrings.Show, "إظهار" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "اليوم" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "الصفحات الأكثر زيارة" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "الصفحات الأكثر مشاهدة خلال آخر 28 يومًا." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "عدد الزيارات" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "الزوار ومشاهدات الصفحات خلال آخر 7 أو 28 أو 90 يومًا." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "مصادر الزيارات" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "مصدر الزيارات خلال آخر 28 يومًا." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "أرجع Google Analytics استجابة تعذر قراءتها." },
        { GoogleAnalyticsLocalizableStrings.Views, "المشاهدات" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} مشاهدات" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "الزوار" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "المستخدمون النشطون ومشاهدات الصفحات لليوم ولآخر 7 أيام ولآخر 28 يوماً." },
    };
}
