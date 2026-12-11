using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Spanish (Mexico) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Los miembros del rol Administradores tienen todos los permisos, así que no hay nada que elegir aquí." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Solo puede conceder los permisos que usted mismo tiene. No concedidos: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "De {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Concedido directamente a este usuario, además de lo que le otorgan sus roles." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Cada miembro de este rol tiene estos permisos." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Se incluye con otro permiso" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Cargando permisos…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Puede ver estos permisos, pero no cambiarlos." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Ese rol ya no existe." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Este usuario tiene el rol Administradores, por lo que dispone de todos los permisos, sea lo que sea que esté marcado aquí." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Ese usuario ya no existe." },
    };
}
