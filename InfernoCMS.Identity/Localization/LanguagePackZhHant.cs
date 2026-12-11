using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "管理員角色的成員擁有每一項權限，因此這里沒有可選擇的內容。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "您只能授予自己擁有的權限。未授予：{0}。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "來自 {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "直接授予此使用者，在其角色所給予的權限之外。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "此角色的每位成員都擁有這些權限。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "包含在另一項權限中" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "正在加載權限…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "您可以查看這些權限，但不能更改它們。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "該角色已不存在。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "此使用者屬於管理員角色，因此無论此處勾選什麼，他們都擁有所有權限。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "該使用者已不存在。" },
    };
}
