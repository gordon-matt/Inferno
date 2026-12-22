namespace Inferno.Plugins.Kourier;

/// <summary>Values for the newsletter subscribe and unsubscribe templates.</summary>
/// <param name="UserName">Sign-in name or email.</param>
/// <param name="Email">Address.</param>
/// <param name="Password">Generated password on subscribe, otherwise empty.</param>
public sealed record NewsletterEmailModel(string UserName, string Email, string Password);
