using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Portuguese (Brazil) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtBR : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-BR";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Confirmar a nova senha" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Confirmar a senha" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Editar o meu perfil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Editar perfil" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nome de usuário ou senha inválidos." },
        { InfernoIdentityLocalizableStrings.Login, "Entrar" },
        { InfernoIdentityLocalizableStrings.LogOut, "Terminar sessão" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "A sua senha foi alterada." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Ocorreu um erro." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "O início de sessão externo foi removido." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "A sua senha foi definida." },
        { InfernoIdentityLocalizableStrings.MyProfile, "O meu perfil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nova senha" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Nenhum usuário encontrado." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Palavra-passe atual" },
        { InfernoIdentityLocalizableStrings.Password, "Palavra-passe" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Perfil de '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Registar" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Lembrar-me?" },
        { InfernoIdentityLocalizableStrings.Title, "Conta" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "O usuário não existe ou não está confirmado." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Código de autenticação" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Novo e-mail" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Número de telefone" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Código de recuperação" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Lembrar este equipamento" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Código de verificação" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Erro ao carregar as informações de início de sessão externo durante a confirmação." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Erro ao carregar as informações de início de sessão externo." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "A nova senha e a senha de confirmação não coincidem." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "A senha e a senha de confirmação não coincidem." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} tem de ter pelo menos {2} e no máximo {1} caracteres." },
    };
}
