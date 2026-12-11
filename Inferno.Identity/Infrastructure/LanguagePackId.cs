using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Indonesian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Konfirmasi kata sandi baru" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Konfirmasi kata sandi" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Sunting profil saya" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Sunting profil" },
        { InfernoIdentityLocalizableStrings.Email, "Surel" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nama pengguna atau kata sandi tidak valid." },
        { InfernoIdentityLocalizableStrings.Login, "Masuk" },
        { InfernoIdentityLocalizableStrings.LogOut, "Keluar" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Kata sandi Anda telah diubah." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Terjadi kesalahan." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Masuk eksternal telah dihapus." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Kata sandi Anda telah ditetapkan." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Profil saya" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Kata sandi baru" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Tidak ada pengguna yang ditemukan." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Kata sandi saat ini" },
        { InfernoIdentityLocalizableStrings.Password, "Kata sandi" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profil untuk '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Daftar" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Ingat saya?" },
        { InfernoIdentityLocalizableStrings.Title, "Akun" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Pengguna tidak ada atau belum dikonfirmasi." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Kode autentikator" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Surel baru" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Nomor telepon" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Kode pemulihan" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Ingat mesin ini" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Kode verifikasi" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Kesalahan saat memuat informasi masuk eksternal selama konfirmasi." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Kesalahan saat memuat informasi masuk eksternal." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Kata sandi baru dan kata sandi konfirmasi tidak cocok." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Kata sandi dan kata sandi konfirmasi tidak cocok." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} harus terdiri dari sedikitnya {2} dan paling banyak {1} karakter." },
    };
}
