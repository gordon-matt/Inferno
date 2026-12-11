using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// French (France) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrFR : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-FR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Les membres du rôle Administrateurs disposent de toutes les autorisations, il n'y a donc rien à choisir ici." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Vous ne pouvez accorder que les autorisations que vous possédez. Non accordées : {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "De {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Accordé directement à cet utilisateur, en plus de ce que lui donnent ses rôles." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Chaque membre de ce rôle dispose de ces autorisations." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Inclus avec une autre autorisation" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Chargement des autorisations…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Vous pouvez voir ces autorisations, mais pas les modifier." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Ce rôle n'existe plus." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Cet utilisateur a le rôle Administrateurs et détient donc toutes les autorisations, quel que soit ce qui est coché ici." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Cet utilisateur n'existe plus." },
    };
}
