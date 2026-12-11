using Localize;

namespace Inferno.Identity.Infrastructure;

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
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Confirmar a nova palavra-passe" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Confirmar a palavra-passe" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Editar o meu perfil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Editar perfil" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nome de utilizador ou palavra-passe inválidos." },
        { InfernoIdentityLocalizableStrings.Login, "Iniciar sessão" },
        { InfernoIdentityLocalizableStrings.LogOut, "Terminar sessão" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "A sua palavra-passe foi alterada." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Ocorreu um erro." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "O início de sessão externo foi removido." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "A sua palavra-passe foi definida." },
        { InfernoIdentityLocalizableStrings.MyProfile, "O meu perfil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nova palavra-passe" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Nenhum utilizador encontrado." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Palavra-passe atual" },
        { InfernoIdentityLocalizableStrings.Password, "Palavra-passe" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Perfil de '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registar" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Lembrar-me?" },
        { InfernoIdentityLocalizableStrings.Title, "Conta" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "O utilizador não existe ou não está confirmado." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Código de autenticação" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Novo e-mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Número de telefone" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Código de recuperação" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Lembrar este equipamento" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Código de verificação" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Erro ao carregar as informações de início de sessão externo durante a confirmação." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Erro ao carregar as informações de início de sessão externo." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "A nova palavra-passe e a palavra-passe de confirmação não coincidem." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "A palavra-passe e a palavra-passe de confirmação não coincidem." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} tem de ter pelo menos {2} e no máximo {1} caracteres." },
    };
}
