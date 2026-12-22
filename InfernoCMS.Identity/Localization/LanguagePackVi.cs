using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Thành viên của vai trò Quản trị viên có mọi quyền, vì vậy không có gì để chọn ở đây." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Bạn chỉ có thể cấp những quyền mà chính bạn có. Chưa cấp: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Từ {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Được cấp trực tiếp cho người dùng này, ngoài những gì vai trò của họ cung cấp." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Mọi thành viên của vai trò này đều có các quyền này." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Đi kèm với một quyền khác" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Đang tải quyền…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Bạn có thể xem các quyền này nhưng không thể thay đổi chúng." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Vai trò đó không còn tồn tại." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Người dùng này thuộc vai trò Quản trị viên, nên họ có mọi quyền bất kể mục nào được chọn ở đây." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Người dùng đó không còn tồn tại." },
    };
}
