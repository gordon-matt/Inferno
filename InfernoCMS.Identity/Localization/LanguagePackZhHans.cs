using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "管理员角色的成员拥有每一项权限，因此这里没有可选择的内容。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "您只能授予自己拥有的权限。未授予：{0}。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "来自 {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "直接授予此用户，在其角色所给予的权限之外。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "此角色的每位成员都拥有这些权限。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "包含在另一项权限中" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "正在加载权限…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "您可以查看这些权限，但不能更改它们。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "该角色已不存在。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "此用户属于管理员角色，因此无论此处勾选什么，他们都拥有所有权限。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "该用户已不存在。" },
    };
}
