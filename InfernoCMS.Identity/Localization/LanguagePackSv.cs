using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Swedish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackSv : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "sv";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Medlemmar i rollen Administratörer har varje behörighet, så det finns inget att välja här." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Du kan bara bevilja behörigheter som du själv har. Inte beviljade: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Från {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Beviljad direkt till den här användaren, utöver vad rollerna ger." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Varje medlem i den här rollen har dessa behörigheter." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Ingår i en annan behörighet" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Läser in behörigheter…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Du kan se de här behörigheterna men inte ändra dem." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Den rollen finns inte längre." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Den här användaren har rollen Administratörer och har därför varje behörighet oavsett vad som är markerat här." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Den användaren finns inte längre." },
    };
}
