using Localize;

namespace InfernoCMS.Identity.Localization;

/// <summary>
/// Indonesian text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackId : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "id";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { InfernoCmsIdentityLocalizableStrings.Permissions.AdministratorsChooseNothing, "Anggota peran Pengelola memiliki setiap izin, jadi tidak ada yang dapat dipilih di sini." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.BeyondReachFormat, "Anda hanya dapat memberikan izin yang Anda miliki. Tidak diberikan: {0}." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.FromRolesFormat, "Dari {0}" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.GrantedDirectly, "Diberikan langsung kepada pengguna ini, di samping apa yang diberikan perannya." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.HeldByRole, "Setiap anggota peran ini memiliki izin ini." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.IncludedWithAnother, "Disertakan dengan izin lain" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.Loading, "Memuat izin…" },
        { InfernoCmsIdentityLocalizableStrings.Permissions.ReadOnly, "Anda dapat melihat izin ini tetapi tidak dapat mengubahnya." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing, "Peran itu sudah tidak ada." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserHoldsAll, "Pengguna ini berada dalam peran Administrator, jadi mereka memegang setiap izin apa pun yang dicentang di sini." },
        { InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing, "Pengguna itu sudah tidak ada." },
    };
}
