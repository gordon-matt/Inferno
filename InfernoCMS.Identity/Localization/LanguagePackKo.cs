using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Korean text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "관리자 역할의 구성원은 모든 권한을 보유하므로 여기에서 선택할 항목이 없습니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "본인이 보유한 권한만 부여할 수 있습니다. 부여되지 않음: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "{0}에서" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "역할이 부여하는 권한에 더해 이 사용자에게 직접 부여됩니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "이 역할의 모든 구성원이 이러한 권한을 보유합니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "다른 권한에 포함됨" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "권한을 로드하는 중…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "이 권한은 볼 수 있지만 변경할 수는 없습니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "해당 역할이 더 이상 없습니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "이 사용자는 관리자 역할에 있으므로 여기에서 무엇을 선택하든 모든 권한을 갖습니다." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "해당 사용자가 더 이상 없습니다." },
    };
}
