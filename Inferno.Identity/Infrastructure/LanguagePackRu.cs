using Localize;

namespace Inferno.Identity.Infrastructure;

/// <summary>
/// Russian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackRu : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "ru";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoIdentityLocalizableStrings.ConfirmNewPassword, "Подтвердите новый пароль" },
        { InfernoIdentityLocalizableStrings.ConfirmPassword, "Подтвердите пароль" },
        { InfernoIdentityLocalizableStrings.EditMyProfile, "Изменить мой профиль" },
        { InfernoIdentityLocalizableStrings.EditProfile, "Изменить профиль" },
        { InfernoIdentityLocalizableStrings.Email, "Электронная почта" },
        { InfernoIdentityLocalizableStrings.InvalidUserNameOrPassword, "Неверное имя пользователя или пароль." },
        { InfernoIdentityLocalizableStrings.Login, "Войти" },
        { InfernoIdentityLocalizableStrings.LogOut, "Выйти" },
        { InfernoIdentityLocalizableStrings.ManageMessages.ChangePasswordSuccess, "Ваш пароль изменен." },
        { InfernoIdentityLocalizableStrings.ManageMessages.Error, "Произошла ошибка." },
        { InfernoIdentityLocalizableStrings.ManageMessages.RemoveLoginSuccess, "Внешний вход удален." },
        { InfernoIdentityLocalizableStrings.ManageMessages.SetPasswordSuccess, "Ваш пароль установлен." },
        { InfernoIdentityLocalizableStrings.MyProfile, "Мой профиль" },
        { InfernoIdentityLocalizableStrings.NewPassword, "Новый пароль" },
        { InfernoIdentityLocalizableStrings.NoUserFound, "Пользователь не найден." },
        { InfernoIdentityLocalizableStrings.OldPassword, "Текущий пароль" },
        { InfernoIdentityLocalizableStrings.Password, "Пароль" },
        { InfernoIdentityLocalizableStrings.ProfileForUser, "Профиль для '{0}'" },
        { InfernoIdentityLocalizableStrings.Register, "Регистрация" },
        { InfernoIdentityLocalizableStrings.RememberMe, "Запомнить меня?" },
        { InfernoIdentityLocalizableStrings.Title, "Учётная запись" },
        { InfernoIdentityLocalizableStrings.UserDoesNotExistOrIsNotConfirmed, "Пользователь не существует или не подтвержден." },
        { InfernoIdentityLocalizableStrings.AuthenticatorCode, "Код проверки подлинности" },
        { InfernoIdentityLocalizableStrings.NewEmail, "Новое письмо" },
        { InfernoIdentityLocalizableStrings.PhoneNumber, "Номер телефона" },
        { InfernoIdentityLocalizableStrings.RecoveryCode, "Код восстановления" },
        { InfernoIdentityLocalizableStrings.RememberMachine, "Запомнить этот компьютер" },
        { InfernoIdentityLocalizableStrings.VerificationCode, "Код проверки" },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginConfirmError, "Ошибка загрузки сведений о внешнем входе во время подтверждения." },
        { InfernoIdentityLocalizableStrings.Validation.ExternalLoginError, "Ошибка загрузки сведений о внешнем входе." },
        { InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch, "Новый пароль и подтверждение пароля не совпадают." },
        { InfernoIdentityLocalizableStrings.Validation.PasswordMismatch, "Пароль и подтверждение пароля не совпадают." },
        { InfernoIdentityLocalizableStrings.Validation.StringLength, "{0} должен содержать не менее {2} и не более {1} символов." },
    };
}
