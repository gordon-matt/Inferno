using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "לחברי תפקיד המנהלים יש כל הרשאה, ולכן אין כאן מה לבחור." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "באפשרותך להעניק רק הרשאות שיש לך. לא הוענקו: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "מאת {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "הוענקה למשתמש זה ישירות, בנוסף למה שהתפקידים שלו מעניקים." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "כל חבר בתפקיד זה מחזיק בהרשאות אלה." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "כלול עם הרשאה אחרת" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "טוען הרשאות…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "באפשרותך לראות הרשאות אלה, אך לא לשנות אותן." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "התפקיד הזה כבר לא קיים." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "משתמש זה נמצא בתפקיד מנהלים, ולכן יש לו כל הרשאה ללא קשר למה שמסומן כאן." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "המשתמש הזה כבר לא קיים." },
    };
}
