using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

﻿using System.ComponentModel.DataAnnotations;

namespace Inferno.Identity.Models.ManageViewModels;

/// <summary>The current and new passwords posted to the change-password form.</summary>
public class ChangePasswordViewModel
{
    /// <summary>The current password.</summary>
    [Required]
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.OldPassword)]
    public string OldPassword { get; set; }

    /// <summary>The replacement password.</summary>
    [Required]
    [LocalizedStringLength(100, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.NewPassword)]
    public string NewPassword { get; set; }

    /// <summary>The replacement password typed a second time. It must match <see cref="NewPassword"/>.</summary>
    [DataType(DataType.Password)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.ConfirmNewPassword)]
    [LocalizedCompare("NewPassword", InfernoIdentityLocalizableStrings.Validation.NewPasswordMismatch)]
    public string ConfirmPassword { get; set; }

    /// <summary>A message from the previous manage action.</summary>
    public string StatusMessage { get; set; }
}