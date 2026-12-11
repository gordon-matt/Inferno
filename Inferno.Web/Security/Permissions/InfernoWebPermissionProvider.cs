using Inferno.Security;

namespace Inferno.Web.Security.Permissions;

/// <summary>The permissions defined by Inferno.Web.</summary>
public sealed class InfernoWebPermissionProvider : IPermissionProvider
{
    /// <inheritdoc />
    public IEnumerable<Permission> GetPermissions() =>
    [
        new(StandardPolicies.AdminAccess, InfernoWebLocalizableStrings.Permissions.CategoryGeneral, InfernoWebLocalizableStrings.Permissions.AdminArea)
        {
            Description = InfernoWebLocalizableStrings.Permissions.AdminAreaDescription,
        },
        new(StandardPolicies.FullAccess, InfernoWebLocalizableStrings.Permissions.CategoryGeneral, InfernoWebLocalizableStrings.Permissions.FullAccess)
        {
            Description = InfernoWebLocalizableStrings.Permissions.FullAccessDescription,
        },

        new(InfernoWebPolicies.LanguagesRead, InfernoWebLocalizableStrings.Permissions.CategoryLocalization, InfernoWebLocalizableStrings.Permissions.ViewLanguages),
        new(InfernoWebPolicies.LanguagesWrite, InfernoWebLocalizableStrings.Permissions.CategoryLocalization, InfernoWebLocalizableStrings.Permissions.ManageLanguages) { Implies = [InfernoWebPolicies.LanguagesRead] },
        new(InfernoWebPolicies.LocalizableStringsRead, InfernoWebLocalizableStrings.Permissions.CategoryLocalization, InfernoWebLocalizableStrings.Permissions.ViewTranslations),
        new(InfernoWebPolicies.LocalizableStringsWrite, InfernoWebLocalizableStrings.Permissions.CategoryLocalization, InfernoWebLocalizableStrings.Permissions.EditTranslations) { Implies = [InfernoWebPolicies.LocalizableStringsRead] },

        new(InfernoWebPolicies.MembershipManage, InfernoWebLocalizableStrings.Permissions.CategoryMembership, InfernoWebLocalizableStrings.Permissions.ManageUsers)
        {
            Description = InfernoWebLocalizableStrings.Permissions.ManageUsersDescription,
        },
        new(InfernoWebPolicies.MembershipPermissionsWrite, InfernoWebLocalizableStrings.Permissions.CategoryMembership, InfernoWebLocalizableStrings.Permissions.AssignPermissions)
        {
            Description = InfernoWebLocalizableStrings.Permissions.AssignPermissionsDescription,
            Implies = [InfernoWebPolicies.MembershipManage],
        },

        new(InfernoWebPolicies.SettingsRead, InfernoWebLocalizableStrings.Permissions.CategoryConfiguration, InfernoWebLocalizableStrings.Permissions.ViewSettings),
        new(InfernoWebPolicies.SettingsWrite, InfernoWebLocalizableStrings.Permissions.CategoryConfiguration, InfernoWebLocalizableStrings.Permissions.EditSettings) { Implies = [InfernoWebPolicies.SettingsRead] },
        new(InfernoWebPolicies.ThemesRead, InfernoWebLocalizableStrings.Permissions.CategoryConfiguration, InfernoWebLocalizableStrings.Permissions.ViewThemes),
        new(InfernoWebPolicies.ThemesWrite, InfernoWebLocalizableStrings.Permissions.CategoryConfiguration, InfernoWebLocalizableStrings.Permissions.ChangeTheme) { Implies = [InfernoWebPolicies.ThemesRead] },
    ];
}
