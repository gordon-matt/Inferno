using Localize;

namespace InfernoCMS.Identity.Localization;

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
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "व्यवस्थापक भूमिका के सदस्यों के पास हर अनुमति है, इसलिए यहाँ चुनने के लिए कुछ नहीं है." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "आप केवल वे अनुमतियाँ दे सकते हैं जो स्वयं आपके पास हैं. नहीं दी गईं: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "{0} से" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "इस उपयोगकर्ता को सीधे दी गई, उसकी भूमिकाओं द्वारा दी गई अनुमतियों के अतिरिक्त." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "इस भूमिका का प्रत्येक सदस्य ये अनुमतियाँ रखता है." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "किसी अन्य अनुमति के साथ शामिल" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "अनुमतियाँ लोड हो रही हैं…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "आप ये अनुमतियाँ देख सकते हैं लेकिन उन्हें बदल नहीं सकते." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "वह भूमिका अब मौजूद नहीं है।" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "यह उपयोगकर्ता व्यवस्थापक भूमिका में है, इसलिए यहाँ जो भी चिह्नित हो, उसके पास हर अनुमति है." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "वह उपयोगकर्ता अब मौजूद नहीं है।" },
    };
}
