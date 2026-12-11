using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Chinese (Traditional) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHant : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hant";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "確認新密碼" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "確認密碼" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "編輯我的個人資料" },
        { InfernoIdentityLocalizableStrings.EditProfile, "編輯個人資料" },
        { InfernoIdentityLocalizableStrings.Email, "電子郵件" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "使用者名或密碼無效。" },
        { InfernoIdentityLocalizableStrings.Login, "登入" },
        { InfernoIdentityLocalizableStrings.LogOut, "注销" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "您的密碼已更改。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "發生了錯誤。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "外部登入已移除。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "您的密碼已設定。" },
        { InfernoIdentityLocalizableStrings.MyProfile, "我的個人資料" },
        { InfernoIdentityLocalizableStrings.NewPassword, "新密碼" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "未找到使用者。" },
        { InfernoIdentityLocalizableStrings.OldPassword, "當前密碼" },
        { InfernoIdentityLocalizableStrings.Password, "密碼" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}' 的個人資料" },
        { InfernoIdentityLocalizableStrings.Register, "注册" },
        { InfernoIdentityLocalizableStrings.RememberMe, "記住我？" },
        { InfernoIdentityLocalizableStrings.Title, "帳戶" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "使用者不存在或尚未確認。" },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "身份驗證器代碼" },
        { InfernoIdentityLocalizableStrings.NewEmail, "新建電子郵件" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "電話號碼" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "恢復代碼" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "記住這台裝置" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "驗證碼" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "確認期間加載外部登入資訊時出錯。" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "加載外部登入資訊時出錯。" },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "新密碼和確認密碼不一致。" },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "密碼和確認密碼不一致。" },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} 的長度必須至少為 {2} 個字符，最多為 {1} 個字符。" },
    };
}
