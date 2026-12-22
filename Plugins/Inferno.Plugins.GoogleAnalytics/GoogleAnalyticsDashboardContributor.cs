using System.Text.Json.Nodes;
using GridKrafter.Components;
using GridKrafter.Models;
using Inferno.Plugins.GoogleAnalytics.Dashboard;
using Inferno.Web.Dashboard;

namespace Inferno.Plugins.GoogleAnalytics;

/// <summary>Adds the visitor, traffic, top-page, source, and device widgets, and an Analytics section on a new dashboard.</summary>
public sealed class GoogleAnalyticsDashboardContributor : IDashboardContributor
{
    /// <inheritdoc />
    public int Order => 100;

    /// <inheritdoc />
    public IReadOnlyList<WidgetDefinition> Widgets =>
    [
        WidgetDefinition.For<VisitorWidget>("ga.visitors", Text(GoogleAnalyticsLocalizableStrings.Visitors)).With(definition =>
        {
            definition.Description = Text(GoogleAnalyticsLocalizableStrings.VisitorsDescription);
            definition.Icon = "users";
            definition.Color = "sky";
            definition.W = 4;
            definition.H = 3;
            definition.MinW = 3;
            definition.MinH = 2;
            definition.Single = true;
        }),
        WidgetDefinition.For<TrafficWidget>("ga.traffic", Text(GoogleAnalyticsLocalizableStrings.Traffic)).With(definition =>
        {
            definition.Description = Text(GoogleAnalyticsLocalizableStrings.TrafficDescription);
            definition.Icon = "chart";
            definition.Color = "blue";
            definition.W = 8;
            definition.H = 5;
            definition.MinW = 4;
            definition.MinH = 4;
            definition.Single = true;
            definition.Options =
            [
                WidgetOption.Select("days", Text(GoogleAnalyticsLocalizableStrings.Range), "28", ("7", Text(GoogleAnalyticsLocalizableStrings.Days7)), ("28", Text(GoogleAnalyticsLocalizableStrings.Days28)), ("90", Text(GoogleAnalyticsLocalizableStrings.Days90))),
            ];
        }),
        WidgetDefinition.For<TopPagesWidget>("ga.top-pages", Text(GoogleAnalyticsLocalizableStrings.TopPages)).With(definition =>
        {
            definition.Description = Text(GoogleAnalyticsLocalizableStrings.TopPagesDescription);
            definition.Icon = "file";
            definition.W = 6;
            definition.H = 5;
            definition.MinW = 3;
            definition.MinH = 3;
            definition.Single = true;
        }),
        Breakdown("ga.sources", Text(GoogleAnalyticsLocalizableStrings.TrafficSources), Text(GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription), "globe", "sources"),
        Breakdown("ga.devices", Text(GoogleAnalyticsLocalizableStrings.Devices), Text(GoogleAnalyticsLocalizableStrings.DevicesDescription), "monitor", "devices"),
    ];

    /// <inheritdoc />
    public void AddDefaults(DashboardBoard board)
    {
        board.Sections.Add(new DashboardSection { Id = "analytics", Title = Text(GoogleAnalyticsLocalizableStrings.Analytics), Icon = "chart" });
        board.Items.Add(Item("ga.visitors", "ga-visitors", Text(GoogleAnalyticsLocalizableStrings.Visitors), "users", "sky", 0, 0, 4, 3));
        board.Items.Add(Item("ga.traffic", "ga-traffic", Text(GoogleAnalyticsLocalizableStrings.Traffic), "chart", "blue", 4, 0, 8, 5, new JsonObject { ["days"] = "28" }));
        board.Items.Add(Item("ga.top-pages", "ga-pages", Text(GoogleAnalyticsLocalizableStrings.TopPages), "file", null, 0, 5, 6, 5));
        board.Items.Add(Item("ga.sources", "ga-sources", Text(GoogleAnalyticsLocalizableStrings.TrafficSources), "globe", "teal", 6, 5, 3, 5, new JsonObject { ["series"] = "sources" }));
        board.Items.Add(Item("ga.devices", "ga-devices", Text(GoogleAnalyticsLocalizableStrings.Devices), "monitor", "indigo", 9, 5, 3, 5, new JsonObject { ["series"] = "devices" }));
    }

    private static string Text(string key) => Inferno.Web.Localization.LocalText.Get(key);

    private static WidgetDefinition Breakdown(string kind, string name, string description, string icon, string series) =>
        WidgetDefinition.For<RankWidget>(kind, name).With(definition =>
        {
            definition.Description = description;
            definition.Icon = icon;
            definition.W = 3;
            definition.H = 5;
            definition.MinW = 2;
            definition.MinH = 3;
            definition.Single = true;
            definition.Options =
            [
                WidgetOption.Select("series", Text(GoogleAnalyticsLocalizableStrings.Show), series, ("sources", Text(GoogleAnalyticsLocalizableStrings.TrafficSources)), ("devices", Text(GoogleAnalyticsLocalizableStrings.Devices))),
            ];
        });

    private static DashboardItem Item(string kind, string id, string title, string icon, string? color, int x, int y, int w, int h, JsonObject? options = null) =>
        new()
        {
            Id = id,
            Kind = kind,
            Section = "analytics",
            Title = title,
            Icon = icon,
            Color = color,
            X = x,
            Y = y,
            W = w,
            H = h,
            Options = options,
        };
}

/// <summary>Lets a widget definition be changed and then returned from the same call.</summary>
internal static class WidgetDefinitionExtensions
{
    /// <summary>Runs <paramref name="configure"/> and returns <paramref name="definition"/>.</summary>
    /// <param name="definition">The definition to change.</param>
    /// <param name="configure">The changes to apply.</param>
    /// <returns>The same definition.</returns>
    public static WidgetDefinition With(this WidgetDefinition definition, Action<WidgetDefinition> configure)
    {
        configure(definition);
        return definition;
    }
}
