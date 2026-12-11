using System.Text.Json.Nodes;
using GridKrafter.Components;
using GridKrafter.Models;
using Inferno.Web.ContentManagement.Areas.Admin.Dashboard.Widgets;
using Inferno.Web.Dashboard;

namespace Inferno.Web.ContentManagement.Areas.Admin.Dashboard;

/// <summary>Widget kind identifiers registered by <see cref="ContentDashboardContributor"/>.</summary>
public static class DashboardKinds
{
    /// <summary>A single count.</summary>
    public const string Stat = "inferno.stat";

    /// <summary>Pages and posts updated over recent weeks.</summary>
    public const string Activity = "inferno.activity";

    /// <summary>How pages and posts are split by status.</summary>
    public const string Mix = "inferno.mix";

    /// <summary>The pages and posts edited most recently.</summary>
    public const string Recent = "inferno.recent";

    /// <summary>Posts that will be published later.</summary>
    public const string Scheduled = "inferno.scheduled";

    /// <summary>Drafts, missing search text, switched-off pages, and locked accounts.</summary>
    public const string Attention = "inferno.attention";

    /// <summary>How many accounts are in each role.</summary>
    public const string Roles = "inferno.roles";

    /// <summary>Accounts on this site.</summary>
    public const string Accounts = "inferno.accounts";

    /// <summary>Admin sections the account can open.</summary>
    public const string Shortcuts = "inferno.shortcuts";
}

/// <summary>Values of the statistic widget's metric option.</summary>
public static class DashboardMetrics
{
    /// <summary>Enabled pages that have a published version.</summary>
    public const string PublishedPages = "published-pages";

    /// <summary>Posts that are published and not scheduled for later.</summary>
    public const string PublishedPosts = "published-posts";

    /// <summary>Page drafts and post drafts.</summary>
    public const string Drafts = "drafts";

    /// <summary>Posts whose publish time is still in the future.</summary>
    public const string ScheduledPosts = "scheduled-posts";

    /// <summary>Items the snapshot marks as needing attention.</summary>
    public const string Attention = "attention";

    /// <summary>Accounts on the tenant.</summary>
    public const string Users = "users";
}

/// <summary>Registers the CMS dashboard widgets and the default Overview, Content, and People layout.</summary>
public sealed class ContentDashboardContributor : IDashboardContributor
{
    /// <summary>Runs before contributors with a higher order.</summary>
    public int Order => 0;

    /// <summary>The statistic, activity, mix, recent, attention, scheduled, shortcut, role, and account widgets.</summary>
    public IReadOnlyList<WidgetDefinition> Widgets =>
    [
        WidgetDefinition.For<StatWidget>(DashboardKinds.Stat, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Statistic)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.StatisticDescription);
            definition.Icon = "activity";
            definition.W = 2;
            definition.H = 2;
            definition.MinW = 2;
            definition.MinH = 2;
            definition.MaxH = 3;
            definition.Chrome = WidgetChrome.Plain;
            definition.Options =
            [
                WidgetOption.Select(
                    "metric",
                    Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ShowMetric),
                    DashboardMetrics.PublishedPages,
                    (DashboardMetrics.PublishedPages, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.PublishedPages)),
                    (DashboardMetrics.PublishedPosts, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.PublishedPosts)),
                    (DashboardMetrics.Drafts, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Drafts)),
                    (DashboardMetrics.ScheduledPosts, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ScheduledPosts)),
                    (DashboardMetrics.Attention, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.NeedsAttention)),
                    (DashboardMetrics.Users, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Accounts))),
            ];
        }),
        WidgetDefinition.For<ActivityWidget>(DashboardKinds.Activity, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ContentActivity)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ContentActivityDescription);
            definition.Icon = "chart";
            definition.Color = "blue";
            definition.W = 8;
            definition.H = 5;
            definition.MinW = 4;
            definition.MinH = 4;
        }),
        WidgetDefinition.For<MixWidget>(DashboardKinds.Mix, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ContentMix)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ContentMixDescription);
            definition.Icon = "layout";
            definition.Color = "violet";
            definition.W = 4;
            definition.H = 5;
            definition.MinW = 3;
            definition.MinH = 4;
        }),
        WidgetDefinition.For<RecentWidget>(DashboardKinds.Recent, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.RecentlyEdited)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.RecentlyEditedDescription);
            definition.Icon = "pencil";
            definition.W = 7;
            definition.H = 6;
            definition.MinW = 4;
            definition.MinH = 4;
        }),
        WidgetDefinition.For<AttentionWidget>(DashboardKinds.Attention, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.NeedsAttention)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.AttentionDescription);
            definition.Icon = "alert";
            definition.Color = "orange";
            definition.W = 5;
            definition.H = 6;
            definition.MinW = 3;
            definition.MinH = 4;
        }),
        WidgetDefinition.For<ScheduledWidget>(DashboardKinds.Scheduled, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ScheduledPosts)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ScheduledPostsDescription);
            definition.Icon = "clock";
            definition.Color = "teal";
            definition.W = 6;
            definition.H = 4;
            definition.MinW = 3;
            definition.MinH = 3;
        }),
        WidgetDefinition.For<ShortcutsWidget>(DashboardKinds.Shortcuts, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Shortcuts)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.ShortcutsDescription);
            definition.Icon = "link";
            definition.W = 6;
            definition.H = 4;
            definition.MinW = 3;
            definition.MinH = 3;
            definition.AutoHeight = true;
        }),
        WidgetDefinition.For<RolesWidget>(DashboardKinds.Roles, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Roles)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.RolesDescription);
            definition.Icon = "users";
            definition.Color = "indigo";
            definition.W = 6;
            definition.H = 5;
            definition.MinW = 3;
            definition.MinH = 4;
        }),
        WidgetDefinition.For<AccountsWidget>(DashboardKinds.Accounts, Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.Accounts)).With(definition =>
        {
            definition.Description = Inferno.Web.Localization.LocalText.Get(InfernoCmsLocalizableStrings.Dashboard.AccountsDescription);
            definition.Icon = "users";
            definition.W = 6;
            definition.H = 5;
            definition.MinW = 3;
            definition.MinH = 3;
        }),
    ];

    /// <summary>Adds the Overview, Content, and People sections and their default widgets.</summary>
    /// <param name="board">The board being filled. Existing items are left in place.</param>
    public void AddDefaults(DashboardBoard board)
    {
        board.Sections.Add(new DashboardSection { Id = "overview", Title = Text(InfernoCmsLocalizableStrings.Dashboard.Overview), Icon = "home" });
        board.Sections.Add(new DashboardSection { Id = "content", Title = Text(InfernoCmsLocalizableStrings.Dashboard.ContentSection), Icon = "pencil" });
        board.Sections.Add(new DashboardSection { Id = "people", Title = Text(InfernoCmsLocalizableStrings.Dashboard.People), Icon = "users" });

        board.Items.Add(Stat("published-pages", Text(InfernoCmsLocalizableStrings.Dashboard.PublishedPages), "code", "green", DashboardMetrics.PublishedPages, 0));
        board.Items.Add(Stat("published-posts", Text(InfernoCmsLocalizableStrings.Dashboard.PublishedPosts), "file", "blue", DashboardMetrics.PublishedPosts, 2));
        board.Items.Add(Stat("drafts", Text(InfernoCmsLocalizableStrings.Dashboard.Drafts), "pencil", "amber", DashboardMetrics.Drafts, 4));
        board.Items.Add(Stat("scheduled", Text(InfernoCmsLocalizableStrings.Dashboard.Scheduled), "clock", "teal", DashboardMetrics.ScheduledPosts, 6));
        board.Items.Add(Stat("attention", Text(InfernoCmsLocalizableStrings.Dashboard.NeedsAttention), "alert", "orange", DashboardMetrics.Attention, 8));
        board.Items.Add(Stat("accounts", Text(InfernoCmsLocalizableStrings.Dashboard.Accounts), "users", "violet", DashboardMetrics.Users, 10));
        board.Items.Add(Item(DashboardKinds.Activity, "activity", Text(InfernoCmsLocalizableStrings.Dashboard.ContentUpdated), "chart", "blue", "overview", 0, 2, 8, 5));
        board.Items.Add(Item(DashboardKinds.Mix, "mix", Text(InfernoCmsLocalizableStrings.Dashboard.ContentMix), "layout", "violet", "overview", 8, 2, 4, 5));

        board.Items.Add(Item(DashboardKinds.Recent, "recent", Text(InfernoCmsLocalizableStrings.Dashboard.RecentlyEdited), "pencil", null, "content", 0, 0, 7, 6));
        board.Items.Add(Item(DashboardKinds.Attention, "needs-attention", Text(InfernoCmsLocalizableStrings.Dashboard.NeedsAttention), "alert", "orange", "content", 7, 0, 5, 6));
        board.Items.Add(Item(DashboardKinds.Scheduled, "scheduled-list", Text(InfernoCmsLocalizableStrings.Dashboard.ScheduledPosts), "clock", "teal", "content", 0, 6, 6, 4));
        board.Items.Add(Item(DashboardKinds.Shortcuts, "shortcuts", Text(InfernoCmsLocalizableStrings.Dashboard.Shortcuts), "link", null, "content", 6, 6, 6, 4));

        board.Items.Add(Item(DashboardKinds.Roles, "roles", Text(InfernoCmsLocalizableStrings.Dashboard.Roles), "users", "indigo", "people", 0, 0, 6, 5));
        board.Items.Add(Item(DashboardKinds.Accounts, "account-list", Text(InfernoCmsLocalizableStrings.Dashboard.Accounts), "users", null, "people", 6, 0, 6, 5));
    }

    private static string Text(string key) => Inferno.Web.Localization.LocalText.Get(key);

    private static DashboardItem Stat(string id, string title, string icon, string color, string metric, int x) =>
        Item(DashboardKinds.Stat, id, title, icon, color, "overview", x, 0, 2, 2, WidgetChrome.Plain, new JsonObject { ["metric"] = metric });

    private static DashboardItem Item(
        string kind,
        string id,
        string title,
        string icon,
        string color,
        string section,
        int x,
        int y,
        int w,
        int h,
        WidgetChrome? chrome = null,
        JsonObject options = null) => new()
        {
            Id = id,
            Kind = kind,
            Title = title,
            Icon = icon,
            Color = color,
            Section = section,
            X = x,
            Y = y,
            W = w,
            H = h,
            Chrome = chrome,
            Options = options,
        };
}

internal static class WidgetDefinitionExtensions
{
    public static WidgetDefinition With(this WidgetDefinition definition, Action<WidgetDefinition> configure)
    {
        configure(definition);
        return definition;
    }
}
