using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Vietnamese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackVi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "vi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Xác nhận mật khẩu mới" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Xác nhận mật khẩu" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Sửa hồ sơ của tôi" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Sửa hồ sơ" },
        { InfernoIdentityLocalizableStrings.Email, "Thư điện tử" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Tên người dùng hoặc mật khẩu không hợp lệ." },
        { InfernoIdentityLocalizableStrings.Login, "Đăng nhập" },
        { InfernoIdentityLocalizableStrings.LogOut, "Đăng xuất" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Mật khẩu của bạn đã được thay đổi." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Đã xảy ra lỗi." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Đăng nhập bên ngoài đã được xóa." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Mật khẩu của bạn đã được đặt." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Hồ sơ của tôi" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Mật khẩu mới" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Không tìm thấy người dùng." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Mật khẩu hiện tại" },
        { InfernoIdentityLocalizableStrings.Password, "Mật khẩu" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Hồ sơ của '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Đăng ký" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Ghi nhớ tôi?" },
        { InfernoIdentityLocalizableStrings.Title, "Tài khoản" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Người dùng không tồn tại hoặc chưa được xác nhận." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Mã xác thực" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Thư điện tử mới" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Số điện thoại" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Mã khôi phục" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Ghi nhớ máy này" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Mã xác minh" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Lỗi khi tải thông tin đăng nhập bên ngoài trong lúc xác nhận." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Lỗi khi tải thông tin đăng nhập bên ngoài." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Mật khẩu mới và mật khẩu xác nhận không khớp." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Mật khẩu và mật khẩu xác nhận không khớp." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} phải dài ít nhất {2} và tối đa {1} ký tự." },
    };
}
