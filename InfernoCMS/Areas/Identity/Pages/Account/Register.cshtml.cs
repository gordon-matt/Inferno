// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Inferno.Identity;
using Inferno.Web.Localization;
using Localize;

namespace InfernoCMS.Areas.Identity.Pages.Account;

/// <summary>Creates an account when the tenant allows self-registration, then sends a confirmation email.</summary>
public class RegisterModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUserStore<ApplicationUser> _userStore;
    private readonly IUserEmailStore<ApplicationUser> _emailStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    private readonly Inferno.Web.Configuration.SiteSettings _siteSettings;

    /// <summary>Creates the page with the account services.</summary>
    /// <param name="userManager">Creates the account and the confirmation token.</param>
    /// <param name="userStore">Stores the user name. It must also support email.</param>
    /// <param name="signInManager">Lists external schemes and signs the user in when confirmation is not required.</param>
    /// <param name="logger">Records a created account.</param>
    /// <param name="emailSender">Sends the confirmation message.</param>
    /// <param name="siteSettings">Decides whether this tenant allows self-registration.</param>
    /// <exception cref="NotSupportedException">The user store does not support email.</exception>
    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        IUserStore<ApplicationUser> userStore,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        Inferno.Web.Configuration.SiteSettings siteSettings)
    {
        _siteSettings = siteSettings;
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
    }

    /// <summary>The email and password posted by the form.</summary>
    [BindProperty]
    public InputModel Input { get; set; }

    /// <summary>The URL to open after registration. May be <see langword="null"/> on the initial request.</summary>
    public string ReturnUrl { get; set; }

    /// <summary>External authentication schemes offered on the form.</summary>
    public IList<AuthenticationScheme> ExternalLogins { get; set; }

    /// <summary>The fields posted by the registration form.</summary>
    public class InputModel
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

    /// <summary>Shows the form when this tenant allows registration.</summary>
    /// <param name="returnUrl">The URL to open after registration. May be <see langword="null"/>.</param>
    /// <returns>This page, or not found when self-registration is off.</returns>
    public async Task<IActionResult> OnGetAsync(string returnUrl = null)
    {
        // Accounts are made by an administrator unless this tenant has opted in to self-registration.
        if (!_siteSettings.AllowRegistration)
        {
            return NotFound();
        }

        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        return Page();
    }

    /// <summary>
    /// Creates the account, emails a confirmation link, and either signs the user in or opens the confirmation page.
    /// </summary>
    /// <param name="returnUrl">The local URL to open when confirmation is not required. <see langword="null"/> becomes the site root.</param>
    /// <returns>Not found when registration is off. Otherwise the confirmation page, a local redirect, or this page with the Identity errors.</returns>
    /// <exception cref="InvalidOperationException"><see cref="ApplicationUser"/> cannot be constructed.</exception>
    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        if (!_siteSettings.AllowRegistration)
        {
            return NotFound();
        }

        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        if (ModelState.IsValid)
        {
            var user = CreateUser();

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("User created a new account with password.");

                string userId = await _userManager.GetUserIdAsync(user);
                string code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                string callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId, code, returnUrl },
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                {
                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });
                }
                else
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        // If we got this far, something failed, redisplay form
        return Page();
    }

    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
        }
    }

    private IUserEmailStore<ApplicationUser> GetEmailStore() => !_userManager.SupportsUserEmail
            ? throw new NotSupportedException("The default UI requires a user store with email support.")
            : (IUserEmailStore<ApplicationUser>)_userStore;
}