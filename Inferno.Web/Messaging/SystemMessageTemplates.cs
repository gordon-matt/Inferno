namespace Inferno.Web.Messaging;

/// <summary>Message templates Inferno sends itself. The names match the templates seeded for each tenant.</summary>
public static class SystemMessageTemplates
{
    /// <summary>Sent when an account must confirm an email address.</summary>
    public const string ConfirmEmail = "Account: Confirm email";

    /// <summary>Sent when a user asks to reset a password.</summary>
    public const string ResetPassword = "Account: Reset password";

    /// <summary>Tokens both account templates list.</summary>
    public static readonly string[] AccountTokens = ["{{ Email }}", "{{ Link }}"];
}
