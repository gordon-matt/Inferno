using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Korean text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackKo : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ko";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "새 암호 확인" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "암호 확인" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "내 프로필 편집" },
        { InfernoIdentityLocalizableStrings.EditProfile, "프로필 편집" },
        { InfernoIdentityLocalizableStrings.Email, "이메일" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "사용자 이름 또는 암호가 올바르지 않습니다." },
        { InfernoIdentityLocalizableStrings.Login, "로그인" },
        { InfernoIdentityLocalizableStrings.LogOut, "로그아웃" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "비밀번호가 변경되었습니다." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "오류가 발생했습니다." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "외부 로그인이 제거되었습니다." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "비밀번호가 설정되었습니다." },
        { InfernoIdentityLocalizableStrings.MyProfile, "내 프로필" },
        { InfernoIdentityLocalizableStrings.NewPassword, "새 암호" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "사용자를 찾을 수 없습니다." },
        { InfernoIdentityLocalizableStrings.OldPassword, "현재 암호" },
        { InfernoIdentityLocalizableStrings.Password, "비밀번호" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}'의 프로필" },
        { InfernoIdentityLocalizableStrings.Register, "등록" },
        { InfernoIdentityLocalizableStrings.RememberMe, "로그인 유지?" },
        { InfernoIdentityLocalizableStrings.Title, "계정" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "사용자가 없거나 확인되지 않았습니다." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "인증 코드" },
        { InfernoIdentityLocalizableStrings.NewEmail, "새 이메일" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "전화 번호" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "복구 코드" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "이 기기 기억" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "인증 코드" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "확인 중 외부 로그인 정보를 로드하는 동안 오류가 발생했습니다." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "외부 로그인 정보를 로드하는 동안 오류가 발생했습니다." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "새 비밀번호와 확인 비밀번호가 일치하지 않습니다." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "비밀번호와 확인 비밀번호가 일치하지 않습니다." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0}은(는) {2}자 이상 {1}자 이하여야 합니다." },
    };
}
