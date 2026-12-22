using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Italian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackIt : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "it";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "I membri del ruolo Amministratori dispongono di ogni autorizzazione, quindi non c'è nulla da scegliere." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Può concedere solo le autorizzazioni che possiede. Non concesse: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Da {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Concesso direttamente a questo utente, in aggiunta a ciò che i suoi ruoli gli assegnano." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Ogni membro di questo ruolo dispone di queste autorizzazioni." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Incluso con un'altra autorizzazione" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Caricamento delle autorizzazioni…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Può vedere queste autorizzazioni ma non modificarle." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Quel ruolo non esiste più." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Questo utente ha il ruolo Amministratori, quindi dispone di ogni autorizzazione indipendentemente da ciò che è selezionato qui." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Quell'utente non esiste più." },
    };
}
