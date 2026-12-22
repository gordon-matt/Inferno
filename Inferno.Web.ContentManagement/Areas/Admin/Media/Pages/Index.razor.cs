namespace Inferno.Web.ContentManagement.Areas.Admin.Media.Pages;

/// <summary>Hosts the WebFilez browser after the interactive circuit is running, so prerender does not start and then abort that frame.</summary>
public partial class Index
{
    private bool browserReady;

    /// <inheritdoc />
    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            browserReady = true;
            StateHasChanged();
        }
    }
}
