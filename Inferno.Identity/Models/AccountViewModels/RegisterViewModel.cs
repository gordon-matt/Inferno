using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

﻿using System.ComponentModel.DataAnnotations;

namespace Inferno.Identity.Models.AccountViewModels;

/// <summary>The email and password posted to the registration form.</summary>
public class RegisterViewModel
{
    /// <summary>The email address, which is also stored as the user name.</summary>
    [Required]
    [EmailAddress]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.Email)]
    public string Email { get; set; }

    /// <summary>The password for the new account.</summary>
    [Required]
    [LocalizedStringLength(100, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.Password)]
    public string Password { get; set; }

    /// <summary>The password typed a second time. It must match <see cref="Password"/>.</summary>
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.ConfirmPassword)]
    [LocalizedCompare("Password", InfernoIdentityLocalizableStrings.Validation.PasswordMismatch)]
    public string ConfirmPassword { get; set; }
}