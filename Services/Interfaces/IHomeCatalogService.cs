using RUNE.Models;
using RUNE.Models.ReleaseNotes;
using RUNE.Models.Entities;

namespace RUNE.Services;

public interface IHomeCatalogService
{
    Task<IReadOnlyList<Game>> GetPublishedGamesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StoreBannerSlide>> GetBannerSlidesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FreeGameOffer>> GetFreeGameOffersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default);
}

