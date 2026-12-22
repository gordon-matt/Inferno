using Localize;

namespace Inferno.Identity.Infrastructure;

/// <inheritdoc cref="ILanguagePack" />
[LocalizePack]
public class LanguagePackInvariant : ILanguagePack
{
    #region ILanguagePack Members

    /// <inheritdoc />
    public string CultureCode => null;

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Confirm New Password" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Confirm Password" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Edit My Profile" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Edit Profile" },
        { InfernoIdentityLocalizableStrings.Email, "Email" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Invalid username or password." },
        { InfernoIdentityLocalizableStrings.Login, "Log in" },
        { InfernoIdentityLocalizableStrings.LogOut, "Log out" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Your password has been changed." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "An error has occurred." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "The external login was removed." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Your password has been set." },
        { InfernoIdentityLocalizableStrings.MyProfile, "My Profile" },
        { InfernoIdentityLocalizableStrings.NewPassword, "New Password" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "No user found." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Current Password" },
        { InfernoIdentityLocalizableStrings.Password, "Password" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Profile For '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Register" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Remember Me?" },
        { InfernoIdentityLocalizableStrings.Title, "Account" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "The user either does not exist or is not confirmed." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Authenticator code" },
        { InfernoIdentityLocalizableStrings.NewEmail, "New email" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Phone number" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Recovery code" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Remember this machine" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Verification code" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Error loading external login information during confirmation." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Error loading external login information." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "The new password and confirmation password do not match." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "The password and confirmation password do not match." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "The {0} must be at least {2} and at max {1} characters long." },
    };

    #endregion ILanguagePack Members
}