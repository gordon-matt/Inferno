using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Hindi text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "नया पासवर्ड पुष्टि करें" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "पासवर्ड की पुष्टि करें" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "मेरी प्रोफ़ाइल संपादित करें" },
        { InfernoIdentityLocalizableStrings.EditProfile, "प्रोफ़ाइल संपादित करें" },
        { InfernoIdentityLocalizableStrings.Email, "ईमेल" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "उपयोगकर्ता नाम या पासवर्ड अमान्य है." },
        { InfernoIdentityLocalizableStrings.Login, "लॉग इन करें" },
        { InfernoIdentityLocalizableStrings.LogOut, "लॉग आउट करें" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "आपका पासवर्ड बदल दिया गया है." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "एक त्रुटि हुई है।" },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "बाहरी प्रवेश हटा दिया गया." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "आपका पासवर्ड सेट कर दिया गया है." },
        { InfernoIdentityLocalizableStrings.MyProfile, "मेरी प्रोफ़ाइल" },
        { InfernoIdentityLocalizableStrings.NewPassword, "नया पासवर्ड" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "कोई उपयोगकर्ता नहीं मिला." },
        { InfernoIdentityLocalizableStrings.OldPassword, "वर्तमान पासवर्ड" },
        { InfernoIdentityLocalizableStrings.Password, "पासवर्ड" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}' के लिए प्रोफ़ाइल" },
        { InfernoIdentityLocalizableStrings.Register, "पंजीकरण करें" },
        { InfernoIdentityLocalizableStrings.RememberMe, "मुझे याद रखें?" },
        { InfernoIdentityLocalizableStrings.Title, "खाता" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "उपयोगकर्ता या तो मौजूद नहीं है या उसकी पुष्टि नहीं हुई है." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "प्रमाणक कोड" },
        { InfernoIdentityLocalizableStrings.NewEmail, "नया ईमेल" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "फ़ोन नंबर" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "पुनर्प्राप्ति कोड" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "इस मशीन को याद रखें" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "सत्यापन कोड" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "पुष्टि के दौरान बाहरी लॉगिन जानकारी लोड करने में त्रुटि." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "बाहरी लॉगिन जानकारी लोड करने में त्रुटि." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "नया पासवर्ड और पुष्टि पासवर्ड मेल नहीं खाते." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "पासवर्ड और पुष्टि पासवर्ड मेल नहीं खाते." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} कम से कम {2} और अधिकतम {1} वर्ण लंबा होना चाहिए." },
    };
}
