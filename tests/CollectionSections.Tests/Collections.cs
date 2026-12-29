using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Collections;
using MediaBrowser.Controller.Entities.Movies;

namespace CollectionSections.Tests;

/// <summary>
/// Jellyfin's collection manager with these collections. The plugin reads them through a method Jellyfin doesn't
/// publish (Extensions/CollectionManagerProxy.cs), so it's here under the same name and just as hidden.
/// </summary>
public class Collections : Fake<ICollectionManager>
{
    private BoxSet[] _now = [];

    /// <summary>Makes one.</summary>
    /// <param name="now">The collections it has.</param>
    /// <returns>The manager.</returns>
    public static ICollectionManager Of(params BoxSet[] now)
    {
        var manager = Create<ICollectionManager, Collections>();
        ((Collections)(object)manager)._now = now;
        return manager;
    }

    /// <summary>What the plugin calls by name.</summary>
    /// <param name="user">The viewer.</param>
    /// <returns>The collections.</returns>
    protected IEnumerable<BoxSet> GetCollections(User user) => _now;
}
