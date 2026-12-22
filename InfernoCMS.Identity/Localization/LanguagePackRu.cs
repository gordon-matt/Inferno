using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Russian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Участники роли «Администраторы» обладают всеми разрешениями, поэтому здесь нечего выбирать." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Вы можете предоставлять только те разрешения, которые есть у вас. Не предоставлено: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "От {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Предоставлено этому пользователю напрямую, сверх того, что дают его роли." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Каждый участник этой роли обладает этими разрешениями." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Входит в другое разрешение" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Загрузка разрешений…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Вы можете видеть эти разрешения, но не изменять их." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Эта роль больше не существует." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Этот пользователь входит в роль администраторов, поэтому у него есть все разрешения независимо от того, что отмечено здесь." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Этот пользователь больше не существует." },
    };
}
