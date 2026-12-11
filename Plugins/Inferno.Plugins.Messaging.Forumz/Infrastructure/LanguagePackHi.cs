using Localize;

namespace Inferno.Plugins.Messaging.Forumz.Infrastructure;

/// <summary>
/// Hindi text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackHi : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "hi";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { ForumzLocalizableStrings.Category, "मंच" },
        { ForumzLocalizableStrings.Moderate, "मंचों का मॉडरेशन करें" },
        { ForumzLocalizableStrings.ModerateDescription, "मंच बनाएँ, विषय स्थानांतरित करें और किसी भी प्रविष्टि को संपादित करें।" },
        { ForumzLocalizableStrings.OpenInNewTab, "नए पत्रक में खोलें" },
        { ForumzLocalizableStrings.OpenInNewTabHint, "मंच अपनी ऊपरी पट्टी रखता है. इसे साइट मेनू के नीचे दिखाने के लिए इसे बंद छोड़ें." },
        { ForumzLocalizableStrings.Post, "मंचों में प्रविष्टि" },
        { ForumzLocalizableStrings.PostDescription, "विषय शुरू करें और उत्तर दें। यह अपने आप व्यवस्थापक क्षेत्र नहीं खोलता।" },
        { ForumzLocalizableStrings.Title, "मंच" },
    };
}
