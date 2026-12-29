using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.CollectionSections;
using Jellyfin.Plugin.CollectionSections.Model;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Playlists;
using MediaBrowser.Model.Dto;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CollectionSections.Tests;

/// <summary>
/// A collection's row shows what the collection holds now, not what it held when Jellyfin started (upstream's #29).
/// The plugin remembers each viewer's collections at start (<see cref="LibraryCache"/>), to find one by its name.
/// </summary>
public sealed class CurrentContentsTests : IDisposable
{
    private readonly User _viewer = new("alice", "provider", "provider");

    public void Dispose() => LibraryCache.CachedCollections.Remove(_viewer.Id);

    [Fact]
    public void ARowShowsTheCollectionAsItIsNow()
    {
        var id = Guid.NewGuid();
        Remember(new Shelf("Trending", "Gone Since") { Id = id });
        var now = new Shelf("Trending", "New One", "Another") { Id = id };

        Assert.Equal(["New One", "Another"], Row("Trending", asked => asked == id ? now : null));
    }

    [Fact]
    public void ACollectionMadeAgainUnderItsNameIsFound()
    {
        Remember(new Shelf("Trending", "Gone Since") { Id = Guid.NewGuid() });

        Assert.Equal(["New One"], Row("Trending", _ => null, new Shelf("Trending", "New One")));
    }

    [Fact]
    public void ACollectionMadeSinceTheStartIsFound()
    {
        Remember(new Shelf("Something Else", "Not This"));

        Assert.Equal(["New One"], Row("Trending", _ => null, new Shelf("Trending", "New One")));
    }

    [Fact]
    public void ADeletedCollectionsRowIsEmpty()
    {
        Remember(new Shelf("Trending", "Gone Since") { Id = Guid.NewGuid() });

        Assert.Empty(Row("Trending", _ => null));
    }

    private void Remember(params BoxSet[] atStart) => LibraryCache.CachedCollections[_viewer.Id] = [.. atStart];

    /// <summary>The titles in the row, given what Jellyfin answers for an id and which collections it has now.</summary>
    private string[] Row(string name, Func<Guid, BaseItem?> byId, params BoxSet[] now)
    {
        var handler = new ResultsHandler(
            Collections.Of(now),
            Fake<IPlaylistManager>.With(),
            Fake<IUserManager>.With(("GetUserById", _ => _viewer)),
            Fake<IDtoService>.With(("GetBaseItemDtos", a => ((IReadOnlyList<BaseItem>)a[0]!).Select(i => new BaseItemDto { Name = i.Name }).ToList())),
            NullLogger<ResultsHandler>.Instance,
            Fake<ILibraryManager>.With(("GetItemById", a => byId((Guid)a[0]!))));

        return [.. handler.GetCollectionResults(new HomeScreenSectionPayload { UserId = _viewer.Id, AdditionalData = name }).Items.Select(i => i.Name!)];
    }

    /// <summary>A collection that holds films of these names, without Jellyfin's database behind it.</summary>
    private sealed class Shelf : BoxSet
    {
        private readonly BaseItem[] _films;

        public Shelf(string name, params string[] films)
        {
            Name = name;
            _films = [.. films.Select(f => new Movie { Name = f })];
        }

        public override IReadOnlyList<BaseItem> GetChildren(User user, bool includeLinkedChildren, InternalItemsQuery query) => _films;
    }
}
