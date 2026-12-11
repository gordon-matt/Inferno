using Dependo;
using Inferno.Tasks;
using Localize;

namespace Inferno.Caching;

/// <summary>
/// Clears the application cache. The cache is process-wide, so this is a host job rather than a per-tenant one.
/// </summary>
public class ClearCacheTask : ITask
{
    /// <summary>The name shown for this job.</summary>
    public string Name => LocalizeRuntime.GetString(CachingLocalizableStrings.ClearCacheTask);

    /// <summary>Ten minutes, until an administrator changes it.</summary>
    public int DefaultInterval => 600;

    /// <summary>Clears the shared <see cref="ICacheManager"/>.</summary>
    public void Execute() => DependoResolver.Instance.Resolve<ICacheManager>().Clear();
}