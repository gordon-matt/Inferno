using Inferno.Web;
using Inferno.Web.ContentManagement;
using Inferno.Web.ContentManagement.Areas.Admin.Dashboard;

namespace Inferno.Web.ContentManagement.Areas.Admin.Dashboard.Widgets;

/// <summary>Shows one <see cref="DashboardMetrics"/> count from the shared snapshot.</summary>
public partial class StatWidget
{
    private string Metric => Option("metric", DashboardMetrics.PublishedPages) ?? DashboardMetrics.PublishedPages;

    private string Label => Metric switch
    {
        DashboardMetrics.PublishedPosts => T[InfernoCmsLocalizableStrings.Dashboard.PublishedPosts],
        DashboardMetrics.Drafts => T[InfernoCmsLocalizableStrings.Dashboard.Drafts],
        DashboardMetrics.ScheduledPosts => T[InfernoCmsLocalizableStrings.Dashboard.ScheduledPosts],
        DashboardMetrics.Attention => T[InfernoCmsLocalizableStrings.Dashboard.NeedsAttention],
        DashboardMetrics.Users => T[InfernoCmsLocalizableStrings.Dashboard.Accounts],
        _ => T[InfernoCmsLocalizableStrings.Dashboard.PublishedPages],
    };

    private string UnavailableReason
    {
        get
        {
            if (Snapshot is null || Metric == DashboardMetrics.Attention)
            {
                return null;
            }

            if (Metric == DashboardMetrics.Users)
            {
                return Snapshot.CanReadUsers ? null : T[InfernoCmsLocalizableStrings.Dashboard.CannotViewAccounts];
            }

            if (Metric == DashboardMetrics.PublishedPages)
            {
                return Snapshot.CanReadPages ? null : T[InfernoCmsLocalizableStrings.Dashboard.CannotViewPages];
            }

            if (Metric is DashboardMetrics.PublishedPosts or DashboardMetrics.ScheduledPosts)
            {
                return PostReason();
            }

            if (!Snapshot.CanReadPages && PostReason() is not null)
            {
                return Snapshot.CanReadPages ? PostReason() : T[InfernoCmsLocalizableStrings.Dashboard.CannotViewPagesOrPosts];
            }

            return null;
        }
    }

    private string Value
    {
        get
        {
            if (Snapshot is null)
            {
                return "0";
            }

            return Metric switch
            {
                DashboardMetrics.PublishedPosts => Snapshot.PublishedPosts.ToString(),
                DashboardMetrics.Drafts => (PageDrafts + PostDrafts).ToString(),
                DashboardMetrics.ScheduledPosts => Snapshot.ScheduledPosts.ToString(),
                DashboardMetrics.Attention => Snapshot.AttentionCount.ToString(),
                DashboardMetrics.Users => Snapshot.Users.ToString(),
                _ => Snapshot.PublishedPages.ToString(),
            };
        }
    }

    private string Detail
    {
        get
        {
            if (Snapshot is null || UnavailableReason is not null || Metric != DashboardMetrics.Drafts)
            {
                return Snapshot is { CanReadPages: true, ArchivedPages: > 0 } && Metric == DashboardMetrics.PublishedPages
                    ? T[InfernoCmsLocalizableStrings.Dashboard.ArchivedFormat, Snapshot.ArchivedPages].Value
                    : null;
            }

            if (Snapshot.CanReadPages && PostsAvailable)
            {
                return T[InfernoCmsLocalizableStrings.Dashboard.DraftsDetailFormat, Snapshot.DraftPages, Snapshot.DraftPosts].Value;
            }

            return null;
        }
    }

    private string Href
    {
        get
        {
            if (UnavailableReason is not null)
            {
                return Metric is DashboardMetrics.PublishedPosts or DashboardMetrics.ScheduledPosts && Snapshot is { BlogEnabled: false }
                    ? DashboardLinks.Settings
                    : null;
            }

            return Metric switch
            {
                DashboardMetrics.PublishedPosts or DashboardMetrics.ScheduledPosts => DashboardLinks.Posts,
                DashboardMetrics.Drafts when PostsAvailable && !Snapshot.CanReadPages => DashboardLinks.Posts,
                DashboardMetrics.Drafts => DashboardLinks.Pages,
                DashboardMetrics.Users => DashboardLinks.Membership,
                DashboardMetrics.PublishedPages => DashboardLinks.Pages,
                _ => null,
            };
        }
    }

    private int PageDrafts => Snapshot.CanReadPages ? Snapshot.DraftPages : 0;

    private int PostDrafts => PostsAvailable ? Snapshot.DraftPosts : 0;

    private bool PostsAvailable => Snapshot.BlogEnabled && Snapshot.CanReadPosts;

    private string PostReason()
    {
        if (!Snapshot.BlogEnabled)
        {
            return T[InfernoCmsLocalizableStrings.Dashboard.BlogOff];
        }

        return Snapshot.CanReadPosts ? null : T[InfernoCmsLocalizableStrings.Dashboard.CannotViewPosts];
    }
}
