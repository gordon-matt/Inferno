using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

﻿using System.ComponentModel.DataAnnotations;

namespace Inferno.Identity.Models.AccountViewModels;

/// <summary>The email, new password, and reset token posted to the reset form.</summary>
public class ResetPasswordViewModel
{
    /// <summary>The account email.</summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    /// <summary>The new password.</summary>
    [Required]
    [LocalizedStringLength(100, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    /// <summary>The new password typed a second time. It must match <see cref="Password"/>.</summary>
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.ConfirmPassword)]
    [LocalizedCompare("Password", InfernoIdentityLocalizableStrings.Validation.PasswordMismatch)]
    public string ConfirmPassword { get; set; }

    /// <summary>The password-reset token from the email link.</summary>
    public string Code { get; set; }
}