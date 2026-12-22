using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Hebrew text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHe : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "he";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "אישור סיסמה חדשה" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "אישור סיסמה" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "ערוך את הפרופיל שלי" },
        { InfernoIdentityLocalizableStrings.EditProfile, "ערוך פרופיל" },
        { InfernoIdentityLocalizableStrings.Email, "דואר אלקטרוני" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "שם משתמש או סיסמה לא חוקיים." },
        { InfernoIdentityLocalizableStrings.Login, "כניסה" },
        { InfernoIdentityLocalizableStrings.LogOut, "יציאה" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "הסיסמה שלך שונתה." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "אירעה שגיאה." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "הכניסה החיצונית הוסרה." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "הסיסמה שלך הוגדרה." },
        { InfernoIdentityLocalizableStrings.MyProfile, "הפרופיל שלי" },
        { InfernoIdentityLocalizableStrings.NewPassword, "סיסמה חדשה" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "לא נמצא משתמש." },
        { InfernoIdentityLocalizableStrings.OldPassword, "סיסמה נוכחית" },
        { InfernoIdentityLocalizableStrings.Password, "סיסמה" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "פרופיל עבור '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "הרשמה" },
        { InfernoIdentityLocalizableStrings.RememberMe, "לזכור אותי?" },
        { InfernoIdentityLocalizableStrings.Title, "חשבון" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "המשתמש אינו קיים או שאינו מאושר." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "קוד אימות" },
        { InfernoIdentityLocalizableStrings.NewEmail, "דוא״ל חדש" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "מספר טלפון" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "קוד שחזור" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "זכור מחשב זה" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "קוד אימות" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "שגיאה בטעינת פרטי כניסה חיצונית במהלך האישור." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "שגיאה בטעינת פרטי כניסה חיצונית." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "הסיסמה החדשה וסיסמת האישור אינן תואמות." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "הסיסמה וסיסמת האישור אינן תואמות." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} חייב להיות באורך של {2} תווים לפחות ולכל היותר {1} תווים." },
    };
}
