using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Neues Passwort bestätigen" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Passwort bestätigen" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Mein Profil bearbeiten" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Profil bearbeiten" },
        { InfernoIdentityLocalizableStrings.Email, "E-Mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Ungültiger Benutzername oder ungültiges Kennwort." },
        { InfernoIdentityLocalizableStrings.Login, "Einloggen" },
        { InfernoIdentityLocalizableStrings.LogOut, "Abmelden" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Ihr Kennwort wurde geändert." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Ein Fehler ist aufgetreten." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Die externe Anmeldung wurde entfernt." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Ihr Kennwort wurde festgelegt." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Mein Profil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Neues Kennwort" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Kein Benutzer gefunden." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Aktuelles Passwort" },
        { InfernoIdentityLocalizableStrings.Password, "Passwort" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profil für '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registrieren" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Angemeldet bleiben?" },
        { InfernoIdentityLocalizableStrings.Title, "Konto" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Der Benutzer ist entweder nicht vorhanden oder nicht bestätigt." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Authentifizierungscode" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Neue E-Mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Telefonnummer" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Wiederherstellungscode" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Diesen Computer merken" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Bestätigungscode" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Fehler beim Laden der Informationen zur externen Anmeldung während der Bestätigung." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Fehler beim Laden der Informationen zur externen Anmeldung." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Das neue Kennwort und das Bestätigungskennwort stimmen nicht überein." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Das Kennwort und das Bestätigungskennwort stimmen nicht überein." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} muss mindestens {2} und höchstens {1} Zeichen lang sein." },
    };
}
