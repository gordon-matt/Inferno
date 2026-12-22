using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// French (Canada) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackFrCA : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "fr-CA";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Confirmer le nouveau mot de passe" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Confirmer le mot de passe" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Modifier mon profil" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Modifier le profil" },
        { InfernoIdentityLocalizableStrings.Email, "E-mail" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Nom d'utilisateur ou mot de passe non valide." },
        { InfernoIdentityLocalizableStrings.Login, "Ouvrir une session" },
        { InfernoIdentityLocalizableStrings.LogOut, "Se déconnecter" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Votre mot de passe a été modifié." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Une erreur s'est produite." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "La connexion externe a été supprimée." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Votre mot de passe a été défini." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Mon profil" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Nouveau mot de passe" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Aucun utilisateur trouvé." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Mot de passe actuel" },
        { InfernoIdentityLocalizableStrings.Password, "Mot de passe" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profil de '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "S'inscrire" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Se souvenir de moi ?" },
        { InfernoIdentityLocalizableStrings.Title, "Compte" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "L'utilisateur n'existe pas ou n'est pas confirmé." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Code d'authentification" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Nouvel courriel" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Numéro de téléphone" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Code de récupération" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Mémoriser cet appareil" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Code de vérification" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Erreur lors du chargement des informations de connexion externe pendant la confirmation." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Erreur lors du chargement des informations de connexion externe." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Le nouveau mot de passe et la confirmation du mot de passe ne correspondent pas." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Le mot de passe et la confirmation du mot de passe ne correspondent pas." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} doit contenir au moins {2} et au plus {1} caractères." },
    };
}
