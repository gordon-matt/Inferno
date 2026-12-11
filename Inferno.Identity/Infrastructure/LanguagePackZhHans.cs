using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Chinese (Simplified) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackZhHans : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "zh-Hans";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "确认新密码" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "确认密码" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "编辑我的个人资料" },
        { InfernoIdentityLocalizableStrings.EditProfile, "编辑个人资料" },
        { InfernoIdentityLocalizableStrings.Email, "电子邮件" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "用户名或密码无效。" },
        { InfernoIdentityLocalizableStrings.Login, "登录" },
        { InfernoIdentityLocalizableStrings.LogOut, "注销" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "您的密码已更改。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "发生了错误。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "外部登录已移除。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "您的密码已设置。" },
        { InfernoIdentityLocalizableStrings.MyProfile, "我的个人资料" },
        { InfernoIdentityLocalizableStrings.NewPassword, "新密码" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "未找到用户。" },
        { InfernoIdentityLocalizableStrings.OldPassword, "当前密码" },
        { InfernoIdentityLocalizableStrings.Password, "密码" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}' 的个人资料" },
        { InfernoIdentityLocalizableStrings.Register, "注册" },
        { InfernoIdentityLocalizableStrings.RememberMe, "记住我？" },
        { InfernoIdentityLocalizableStrings.Title, "帐户" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "用户不存在或尚未确认。" },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "身份验证器代码" },
        { InfernoIdentityLocalizableStrings.NewEmail, "新建电子邮件" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "电话号码" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "恢复代码" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "记住这台设备" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "验证码" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "确认期间加载外部登录信息时出错。" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "加载外部登录信息时出错。" },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "新密码和确认密码不一致。" },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "密码和确认密码不一致。" },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} 的长度必须至少为 {2} 个字符，最多为 {1} 个字符。" },
    };
}
