using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Conferma la nuova password" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Conferma password" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Modifica il mio profilo" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Modifica profilo" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nome utente o password non validi." },
        { InfernoIdentityLocalizableStrings.Login, "Accedi" },
        { InfernoIdentityLocalizableStrings.LogOut, "Esci" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "La password è stata modificata." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Si è verificato un errore." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "L'accesso esterno è stato rimosso." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "La password è stata impostata." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Il mio profilo" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nuova password" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Nessun utente trovato." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Password corrente" },
        { InfernoIdentityLocalizableStrings.Password, "Parola d'ordine" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profilo di '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registrati" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Ricordami?" },
        { InfernoIdentityLocalizableStrings.Title, "Account" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "L'utente non esiste oppure non è confermato." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Codice di autenticazione" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Nuova e-mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Numero di telefono" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Codice di recupero" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Ricorda questo computer" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Codice di verifica" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Errore durante il caricamento delle informazioni di accesso esterno nella conferma." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Errore durante il caricamento delle informazioni di accesso esterno." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "La nuova password e la password di conferma non corrispondono." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "La password e la password di conferma non corrispondono." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} deve contenere almeno {2} e al massimo {1} caratteri." },
    };
}
