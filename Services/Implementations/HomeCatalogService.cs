using RUNE.Models;
using RUNE.Models.ReleaseNotes;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class HomeCatalogService(ICatalogRepository catalog, IGameRepository games, IStorefrontRepository storefront) : IHomeCatalogService
{
    public Task<IReadOnlyList<Game>> GetPublishedGamesAsync(CancellationToken cancellationToken = default) =>
        games.GetPublishedAsync(cancellationToken);

    public Task<IReadOnlyList<RUNE.Models.Entities.StoreBannerSlide>> GetBannerSlidesAsync(CancellationToken cancellationToken = default) =>
        storefront.GetBannerSlidesAsync(cancellationToken: cancellationToken);

    public Task<IReadOnlyList<RUNE.Models.Entities.FreeGameOffer>> GetFreeGameOffersAsync(CancellationToken cancellationToken = default) =>
        storefront.GetFreeGameOffersAsync(activeOnly: true, cancellationToken: cancellationToken);

    public Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default) =>
        catalog.GetReleaseNotesAsync(cancellationToken);
}

