using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Arabic text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackAr : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ar";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "تأكيد كلمة المرور الجديدة" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "تأكيد كلمة المرور" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "تحرير ملفي الشخصي" },
        { InfernoIdentityLocalizableStrings.EditProfile, "تحرير الملف الشخصي" },
        { InfernoIdentityLocalizableStrings.Email, "البريد الإلكتروني" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "اسم المستخدم أو كلمة المرور غير صالح." },
        { InfernoIdentityLocalizableStrings.Login, "تسجيل الدخول" },
        { InfernoIdentityLocalizableStrings.LogOut, "تسجيل الخروج" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "تم تغيير كلمة المرور." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "حدث خطأ." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "تمت إزالة تسجيل الدخول الخارجي." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "تم تعيين كلمة المرور." },
        { InfernoIdentityLocalizableStrings.MyProfile, "ملفي الشخصي" },
        { InfernoIdentityLocalizableStrings.NewPassword, "كلمة مرور جديدة" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "لم يتم العثور على مستخدم." },
        { InfernoIdentityLocalizableStrings.OldPassword, "كلمة المرور الحالية" },
        { InfernoIdentityLocalizableStrings.Password, "كلمة المرور" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "الملف الشخصي لـ '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "تسجيل" },
        { InfernoIdentityLocalizableStrings.RememberMe, "تذكرني؟" },
        { InfernoIdentityLocalizableStrings.Title, "حساب" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "المستخدم غير موجود أو غير مؤكد." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "رمز المصادقة" },
        { InfernoIdentityLocalizableStrings.NewEmail, "بريد إلكتروني جديد" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "رقم الهاتف" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "رمز الاسترداد" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "تذكر هذا الجهاز" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "رمز التحقق" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "خطأ أثناء تحميل معلومات تسجيل الدخول الخارجي في أثناء التأكيد." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "خطأ أثناء تحميل معلومات تسجيل الدخول الخارجي." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "كلمة المرور الجديدة وتأكيد كلمة المرور غير متطابقين." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "كلمة المرور وتأكيد كلمة المرور غير متطابقين." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "يجب أن يكون {0} بطول {2} حرفًا على الأقل و{1} حرفًا كحد أقصى." },
    };
}
