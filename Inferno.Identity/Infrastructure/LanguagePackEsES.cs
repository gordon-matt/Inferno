using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Spanish (Spain) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsES : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-ES";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Confirmar la nueva contraseña" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Confirmar contraseña" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Editar mi perfil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Editar perfil" },
        { InfernoIdentityLocalizableStrings.Email, "Correo electrónico" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nombre de usuario o contraseña no válidos." },
        { InfernoIdentityLocalizableStrings.Login, "Iniciar sesión" },
        { InfernoIdentityLocalizableStrings.LogOut, "Cerrar sesión" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Su contraseña se ha cambiado." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Se ha producido un error." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Se ha quitado el inicio de sesión externo." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Su contraseña se ha establecido." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Mi perfil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nueva contraseña" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "No se ha encontrado ningún usuario." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Contraseña actual" },
        { InfernoIdentityLocalizableStrings.Password, "Contraseña" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Perfil de '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registrarse" },
        { InfernoIdentityLocalizableStrings.RememberMe, "¿Recordarme?" },
        { InfernoIdentityLocalizableStrings.Title, "Cuenta" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "El usuario no existe o no está confirmado." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Código de autenticación" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Nuevo correo electrónico" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Número de teléfono" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Código de recuperación" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Recordar este equipo" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Código de verificación" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Error al cargar la información de inicio de sesión externo durante la confirmación." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Error al cargar la información de inicio de sesión externo." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "La nueva contraseña y la contraseña de confirmación no coinciden." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "La contraseña y la contraseña de confirmación no coinciden." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} debe tener al menos {2} y como máximo {1} caracteres." },
    };
}
