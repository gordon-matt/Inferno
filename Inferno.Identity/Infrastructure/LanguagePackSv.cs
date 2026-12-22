using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Bekräfta nytt lösenord" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Bekräfta lösenord" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Redigera min profil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Redigera profil" },
        { InfernoIdentityLocalizableStrings.Email, "E-post" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Ogiltigt användarnamn eller lösenord." },
        { InfernoIdentityLocalizableStrings.Login, "Logga in" },
        { InfernoIdentityLocalizableStrings.LogOut, "Logga ut" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Ditt lösenord har ändrats." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Ett fel har inträffat." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Den externa inloggningen togs bort." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Ditt lösenord har angetts." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Min profil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nytt lösenord" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Ingen användare hittades." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Aktuellt lösenord" },
        { InfernoIdentityLocalizableStrings.Password, "Lösenord" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profil för '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registrera" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Kom ihåg mig?" },
        { InfernoIdentityLocalizableStrings.Title, "Konto" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Användaren finns inte eller är inte bekräftad." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Autentiseringskod" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Ny e-post" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Telefonnummer" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Återställningskod" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Kom ihåg den här datorn" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Verifieringskod" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Fel vid inläsning av information om extern inloggning under bekräftelsen." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Fel vid inläsning av information om extern inloggning." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Det nya lösenordet och bekräftelselösenordet matchar inte." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Lösenordet och bekräftelselösenordet matchar inte." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} måste vara minst {2} och högst {1} tecken långt." },
    };
}
