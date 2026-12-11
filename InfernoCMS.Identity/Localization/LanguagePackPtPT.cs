using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Portuguese (Portugal) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Os membros da função Administradores possuem todas as permissões, pelo que não há nada para escolher aqui." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Só pode conceder permissões que possui. Não concedidas: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "De {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Concedido diretamente a este utilizador, para além do que as respetivas funções lhe atribuem." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Cada membro desta função possui estas permissões." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Incluído noutra permissão" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "A carregar permissões…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Pode ver estas permissões, mas não alterá-las." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Essa função já não existe." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Este utilizador tem a função Administradores, pelo que tem todas as permissões, independentemente do que estiver assinalado aqui." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Esse utilizador já não existe." },
    };
}
