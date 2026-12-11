using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "管理者ロールのメンバーはすべての権限を持っているため、ここで選ぶものはありません。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "自分自身が持っているアクセス許可のみを付与できます。付与されないもの: {0}。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "{0} から" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "ロールが与えるものに加えて、このユーザーに直接付与されています。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "このロールのすべてのメンバーがこれらの権限を持っています。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "別の権限に含まれています" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "権限を読み込んでいます…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "これらのアクセス許可は表示できますが、変更はできません。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "その役割はもう存在しません。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "このユーザーは管理者ロールに属しているため、ここで何がオンになっていてもすべてのアクセス許可を持っています。" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "そのユーザーはもう存在しません。" },
    };
}
