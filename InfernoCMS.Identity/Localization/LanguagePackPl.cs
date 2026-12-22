using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Polish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPl : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pl";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Członkowie roli Administratorzy mają wszystkie uprawnienia, więc nie ma tu nic do wybrania." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Możesz nadawać tylko uprawnienia, które sam posiadasz. Nie przyznano: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Od {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Przyznane temu użytkownikowi bezpośrednio, oprócz tego, co dają jego role." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Każdy członek tej roli ma te uprawnienia." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Uwzględnione w innym uprawnieniu" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Ładowanie uprawnień…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Możesz zobaczyć te uprawnienia, ale nie możesz ich zmienić." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Ta rola już nie istnieje." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Ten użytkownik ma rolę Administratorzy, więc ma każde uprawnienie niezależnie od tego, co jest tu zaznaczone." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Ten użytkownik już nie istnieje." },
    };
}
