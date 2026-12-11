using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Japanese text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackJa : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ja";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "新しいパスワードの確認" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "パスワードの確認" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "自分のプロファイルを編集" },
        { InfernoIdentityLocalizableStrings.EditProfile, "プロファイルを編集" },
        { InfernoIdentityLocalizableStrings.Email, "メール" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "ユーザー名またはパスワードが無効です。" },
        { InfernoIdentityLocalizableStrings.Login, "ログイン" },
        { InfernoIdentityLocalizableStrings.LogOut, "ログアウト" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "パスワードが変更されました。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "エラーが発生しました。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "外部ログインは削除されました。" },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "パスワードが設定されました。" },
        { InfernoIdentityLocalizableStrings.MyProfile, "マイプロフィール" },
        { InfernoIdentityLocalizableStrings.NewPassword, "新しいパスワード" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "ユーザーが見つかりません。" },
        { InfernoIdentityLocalizableStrings.OldPassword, "現在のパスワード" },
        { InfernoIdentityLocalizableStrings.Password, "パスワード" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "'{0}' のプロフィール" },
        { InfernoIdentityLocalizableStrings.Register, "登録" },
        { InfernoIdentityLocalizableStrings.RememberMe, "ログイン状態を保持しますか？" },
        { InfernoIdentityLocalizableStrings.Title, "アカウント" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "ユーザーが存在しないか、確認されていません。" },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "認証コード" },
        { InfernoIdentityLocalizableStrings.NewEmail, "新しいメール" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "電話番号" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "回復コード" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "この端末を記憶する" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "確認コード" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "確認中に外部ログイン情報を読み込めませんでした。" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "外部ログイン情報を読み込めませんでした。" },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "新しいパスワードと確認用パスワードが一致しません。" },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "パスワードと確認用パスワードが一致しません。" },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} は {2} 文字以上 {1} 文字以下である必要があります。" },
    };
}
