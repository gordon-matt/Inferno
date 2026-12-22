using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Nieuw wachtwoord bevestigen" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Wachtwoord bevestigen" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Mijn profiel bewerken" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Profiel bewerken" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Ongeldige gebruikersnaam of ongeldig wachtwoord." },
        { InfernoIdentityLocalizableStrings.Login, "Aanmelden" },
        { InfernoIdentityLocalizableStrings.LogOut, "Afmelden" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Uw wachtwoord is gewijzigd." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Er is een fout opgetreden." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "De externe aanmelding is verwijderd." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Uw wachtwoord is ingesteld." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Mijn profiel" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nieuw wachtwoord" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Geen gebruiker gevonden." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Huidig wachtwoord" },
        { InfernoIdentityLocalizableStrings.Password, "Wachtwoord" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profiel voor '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registreren" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Onthoud mij?" },
        { InfernoIdentityLocalizableStrings.Title, "Account" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "De gebruiker bestaat niet of is niet bevestigd." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Verificatiecode" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Nieuwe e-mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Telefoonnummer" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Herstelcode" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Deze computer onthouden" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Verificatiecode" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Fout bij het laden van externe aanmeldingsgegevens tijdens de bevestiging." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Fout bij het laden van externe aanmeldingsgegevens." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Het nieuwe wachtwoord en het bevestigingswachtwoord komen niet overeen." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Het wachtwoord en het bevestigingswachtwoord komen niet overeen." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} moet ten minste {2} en ten hoogste {1} tekens lang zijn." },
    };
}
