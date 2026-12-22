using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Potwierdź nowe hasło" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Potwierdź hasło" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Edytuj mój profil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Edytuj profil" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nieprawidłowa nazwa użytkownika lub hasło." },
        { InfernoIdentityLocalizableStrings.Login, "Zaloguj się" },
        { InfernoIdentityLocalizableStrings.LogOut, "Wyloguj się" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Hasło zostało zmienione." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Wystąpił błąd." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Logowanie zewnętrzne zostało usunięte." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Hasło zostało ustawione." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Mój profil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nowe hasło" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Nie znaleziono użytkownika." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Bieżące hasło" },
        { InfernoIdentityLocalizableStrings.Password, "Hasło" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profil dla '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Zarejestruj się" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Zapamiętać mnie?" },
        { InfernoIdentityLocalizableStrings.Title, "Konto" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Użytkownik nie istnieje lub nie został potwierdzony." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Kod uwierzytelniający" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Nowy e-mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Numer telefonu" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Kod odzyskiwania" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Zapamiętaj ten komputer" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Kod weryfikacyjny" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Błąd ładowania informacji o logowaniu zewnętrznym podczas potwierdzania." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Błąd ładowania informacji o logowaniu zewnętrznym." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Nowe hasło i hasło potwierdzenia nie są zgodne." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Hasło i hasło potwierdzenia nie są zgodne." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} musi mieć co najmniej {2} i co najwyżej {1} znaków." },
    };
}
