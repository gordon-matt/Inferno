using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Yöneticiler rolünün üyeleri her izne sahiptir, bu nedenle burada seçilecek bir şey yoktur." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Yalnızca kendinizin sahip olduğu izinleri verebilirsiniz. Verilmedi: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "{0} üzerinden" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Rollerinin verdiğine ek olarak bu kullanıcıya doğrudan verildi." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Bu rolün her üyesi bu izinlere sahiptir." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Başka bir izinle birlikte verilir" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "İzinler yükleniyor…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Bu izinleri görebilir ancak değiştiremezsiniz." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Bu rol artık yok." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Bu kullanıcı Yöneticiler rolündedir, bu nedenle burada ne işaretlenirse işaretlensin her izne sahiptir." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Bu kullanıcı artık yok." },
    };
}
