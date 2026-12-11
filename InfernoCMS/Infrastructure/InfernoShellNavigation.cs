using Heroicsoft.NetForge.Abstractions.Navigation;
using Heroicsoft.NetForge.Components.Layout;
using Microsoft.Extensions.Localization;

namespace InfernoCMS.Infrastructure;

/// <summary>
/// The user-menu link back to the public site. The title is read on each render so it follows the current culture.
/// Sidebar sections stay with the shared admin menu, so this returns none.
/// </summary>
public sealed class InfernoShellNavigation(IStringLocalizer localizer) : IShellNavigation
{
    /// <inheritdoc />
    public IReadOnlyList<ForgeNavItem> UserMenuItems =>
    [
        new ForgeNavItem
        {
            Title = localizer[LocalizableStrings.Dashboard.ViewSite],
            Href = "/",
            Icon = "home",
        },
    ];

    /// <inheritdoc />
    public Task<IReadOnlyList<ForgeNavSection>> GetSectionsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ForgeNavSection>>([]);
}
