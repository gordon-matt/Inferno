using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

﻿using System.ComponentModel.DataAnnotations;

namespace Inferno.Identity.Models.ManageViewModels;

/// <summary>The password posted when an account does not have one yet.</summary>
public class SetPasswordViewModel
{
    /// <summary>The password to add.</summary>
    [Required]
    [LocalizedStringLength(100, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.NewPassword)]
    public string NewPassword { get; set; }

    /// <summary>The password typed a second time. It must match <see cref="NewPassword"/>.</summary>
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.ConfirmNewPassword)]
    [LocalizedCompare("NewPassword", InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch)]
    public string ConfirmPassword { get; set; }

    /// <summary>A message from the previous manage action.</summary>
    public string StatusMessage { get; set; }
}