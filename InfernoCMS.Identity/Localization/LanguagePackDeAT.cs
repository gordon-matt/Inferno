using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// German (Austria) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackDeAT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "de-AT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Mitglieder der Rolle Administratoren besitzen jede Berechtigung, daher gibt es hier nichts auszuwählen." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Sie können nur Berechtigungen vergeben, die Sie selbst besitzen. Nicht gewährt: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Von {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Diesem Benutzer direkt erteilt, zusätzlich zu dem, was seine Rollen gewähren." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Jedes Mitglied dieser Rolle besitzt diese Berechtigungen." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "In einer weiteren Berechtigung enthalten" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Berechtigungen werden geladen…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Sie können diese Berechtigungen sehen, aber nicht ändern." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Diese Rolle ist nicht mehr vorhanden." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Dieser Benutzer hat die Rolle Administratoren und besitzt daher jede Berechtigung, unabhängig davon, was hier aktiviert ist." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Dieser Benutzer ist nicht mehr vorhanden." },
    };
}
