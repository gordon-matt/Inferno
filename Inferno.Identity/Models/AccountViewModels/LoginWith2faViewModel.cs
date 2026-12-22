using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

﻿using System.ComponentModel.DataAnnotations;

namespace Inferno.Identity.Models.AccountViewModels;

/// <summary>The authenticator step that follows a successful password check.</summary>
public class LoginWith2faViewModel
{
    /// <summary>The code from the authenticator app. Spaces and hyphens are removed before it is checked.</summary>
    [Required]
    [LocalizedStringLength(7, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Text)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.AuthenticatorCode)]
    public string TwoFactorCode { get; set; }

    /// <summary>Whether this browser should skip authenticator prompts later.</summary>
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.RememberMachine)]
    public bool RememberMachine { get; set; }

    /// <summary>Whether the sign-in cookie should persist. Copied from the password step.</summary>
    public bool RememberMe { get; set; }
}