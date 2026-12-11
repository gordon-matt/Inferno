using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Turkish text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackTr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "tr";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Yeni parolayı onayla" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Parolayı onayla" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Profilimi düzenle" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Profili düzenle" },
        { InfernoIdentityLocalizableStrings.Email, "E-posta" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Geçersiz kullanıcı adı veya parola." },
        { InfernoIdentityLocalizableStrings.Login, "Oturum aç" },
        { InfernoIdentityLocalizableStrings.LogOut, "Oturumu kapat" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Parolanız değiştirildi." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Bir hata oluştu." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Dış oturum açma kaldırıldı." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Parolanız ayarlandı." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Profilim" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Yeni parola" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Kullanıcı bulunamadı." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Geçerli parola" },
        { InfernoIdentityLocalizableStrings.Password, "Parola" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}' için profil" },
        { InfernoIdentityLocalizableStrings.Register, "Kaydol" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Beni hatırlayın?" },
        { InfernoIdentityLocalizableStrings.Title, "Hesap" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Kullanıcı yok veya onaylanmamış." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Kimlik doğrulayıcı kodu" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Yeni e-posta" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Telefon numarası" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Kurtarma kodu" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Bu makineyi hatırlayın" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Doğrulama kodu" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Onay sırasında harici oturum açma bilgileri yüklenirken hata oluştu." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Harici oturum açma bilgileri yüklenirken hata oluştu." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Yeni parola ve onay parolası eşleşmiyor." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Parola ve onay parolası eşleşmiyor." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} en az {2} ve en fazla {1} karakter uzunluğunda olmalıdır." },
    };
}
