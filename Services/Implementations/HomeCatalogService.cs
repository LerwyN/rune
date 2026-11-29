using RUNE.Models;
using RUNE.Models.ReleaseNotes;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class HomeCatalogService(ICatalogRepository catalog, IGameRepository games) : IHomeCatalogService
{
    public Task<IReadOnlyList<Game>> GetPublishedGamesAsync(CancellationToken cancellationToken = default) =>
        games.GetPublishedAsync(cancellationToken);

    public Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default) =>
        catalog.GetReleaseNotesAsync(cancellationToken);
}

