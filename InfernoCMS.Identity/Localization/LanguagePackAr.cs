using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "يمتلك أعضاء دور المسؤولين كل إذن، لذا لا يوجد ما يمكن اختياره هنا." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "يمكنك منح الأذونات التي تملكها أنت فقط. غير ممنوحة: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "من {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "ممنوحة لهذا المستخدم مباشرة، إضافة إلى ما تمنحه أدواره." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "كل عضو في هذا الدور يمتلك هذه الأذونات." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "مضمّن مع إذن آخر" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "جارٍ تحميل الأذونات…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "يمكنك رؤية هذه الأذونات ولكن لا يمكنك تغييرها." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "ذلك الدور لم يعد موجودًا." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "هذا المستخدم في دور المسؤولين، لذا يمتلك كل إذن بغض النظر عما يتم تحديده هنا." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "ذلك المستخدم لم يعد موجودًا." },
    };
}
