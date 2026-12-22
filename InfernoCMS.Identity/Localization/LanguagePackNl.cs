using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Dutch text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackNl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "nl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Leden van de rol Beheerders hebben elke machtiging, dus er is hier niets te kiezen." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "U kunt alleen machtigingen verlenen die u zelf hebt. Niet verleend: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Van {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Rechtstreeks aan deze gebruiker verleend, boven op wat de rollen geven." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Elk lid van deze rol heeft deze machtigingen." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Inbegrepen bij een andere machtiging" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Machtigingen laden…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "U kunt deze machtigingen zien, maar niet wijzigen." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Die rol bestaat niet meer." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Deze gebruiker heeft de rol Beheerders en beschikt daarom over elke machtiging, ongeacht wat hier is ingeschakeld." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Die gebruiker bestaat niet meer." },
    };
}
