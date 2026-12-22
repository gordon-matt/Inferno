using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>The invariant-culture strings for the membership permission screen.</summary>
[LocalizePack]
public sealed class LanguagePackInvariant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Members of the Administrators role hold every permission, so there is nothing to choose here." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "You can only grant permissions you hold yourself. Not granted: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "From {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Granted to this user directly, on top of what their roles give them." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Every member of this role holds these permissions." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Included with another permission" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Loading permissions…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "You can see these permissions but not change them." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "That role no longer exists." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "This user is in the Administrators role, so they hold every permission whatever is ticked here." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "That user no longer exists." },
    };
}
