using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Hebrew text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "הוסיפו את מפתח חשבון השירות." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "הוסף את בלוק הסקריפט" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "ניתוח נתונים" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "מפתח כבר שמור. השאר זאת ריק כדי לשמור אותו." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "לא ניתן היה להגיע אל Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 ימים" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 ימים" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 ימים" },
        { GoogleAnalyticsLocalizableStrings.Devices, "מכשירים" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "מחשב שולחני, נייד ומחשב לוח במהלך 28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics החזיר תגובה ריקה." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "מפתח חשבון השירות אינו JSON תקין." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "הדביקו את מפתח ה-JSON של חשבון שירות עם גישת צופה לנכס. הוא משמש רק לקריאת דוחות." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "המפתח זקוק לדואר אלקטרוני של לקוח ולמפתח פרטי." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google לא קיבל את מפתח חשבון השירות." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "לא ניתן היה לקרוא את מפתח חשבון השירות." },
        { GoogleAnalyticsLocalizableStrings.Manage, "נהל את Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "שמרו את מזהה המדידה, נכס Analytics וחשבון השירות שבשימוש לוח הבקרה." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "מתגית Google, לדוגמה G-AB12CD34. בלוק תוכן יכול לעקוף אותו." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID מדידה" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "ID המדידה צריך להיראות כמו G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "השאר ריק כדי להשתמש ב-ID המדידה מהגדרות Google Analytics. הוסף את הבלוק לאזור Scripts כדי שיפעל בכל עמוד." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "אין צפיות בדפים ב-28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "אין הפעלות ב-28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "אין מבקרים ב-28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "אין ביקורים בטווח זה." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "הוסיפו ID של נכס GA4 ומפתח חשבון שירות כדי להציג את מספרי המבקרים." },
        { GoogleAnalyticsLocalizableStrings.Page, "דף" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "ה-ID המספרי של נכס GA4. ניהול, הגדרות נכס." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "מזהה הנכס" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "ID הנכס צריך להיות המספר מנכס GA4, או properties/ ואחריו המספר." },
        { GoogleAnalyticsLocalizableStrings.Range, "טווח" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics דחה את הבקשה." },
        { GoogleAnalyticsLocalizableStrings.Saved, "הגדרות Google Analytics נשמרו." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "ID המדידה נשלח עם כל דף." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "מפתח חשבון שירות" },
        { GoogleAnalyticsLocalizableStrings.Settings, "הגדרות Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "ID המדידה נשלח עם כל דף. הנכס וחשבון השירות מזינים את רכיבי לוח המחוונים." },
        { GoogleAnalyticsLocalizableStrings.Show, "הצגה" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "היום" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "דפים מובילים" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "הדפים הנצפים ביותר ב-28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "תעבורה" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "מבקרים וצפיות בדפים במהלך 7, 28 או 90 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "מקורות תעבורה" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "מאין הגיעו הביקורים ב-28 הימים האחרונים." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics החזיר תגובה שלא ניתן היה לקרוא." },
        { GoogleAnalyticsLocalizableStrings.Views, "צפיות" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} צפיות" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "מבקרים" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "משתמשים פעילים וצפיות בעמודים להיום, ל-7 הימים האחרונים ול-28 הימים האחרונים." },
    };
}
