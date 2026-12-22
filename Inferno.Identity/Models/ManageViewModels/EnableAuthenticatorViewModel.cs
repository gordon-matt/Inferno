using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

namespace Inferno.Identity.Models.ManageViewModels;

/// <summary>The shared key and verification code for turning on an authenticator app.</summary>
public class EnableAuthenticatorViewModel
{
    /// <summary>The verification code from the authenticator app. Spaces and hyphens are removed before it is checked.</summary>
    [Required]
    [LocalizedStringLength(7, InfernoIdentityLocalizableStrings.Validation.StringLength, MinimumLength = 6)]
    [DataType(DataType.Text)]
    [LocalizedDisplayName(InfernoIdentityLocalizableStrings.VerificationCode)]
    public string Code { get; set; }

    /// <summary>The authenticator key, grouped and shown in lower case.</summary>
    [ReadOnly(true)]
    public string SharedKey { get; set; }

    /// <summary>The otpauth URI for the QR code.</summary>
    public string AuthenticatorUri { get; set; }
}