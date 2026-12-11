using RUNE.Models.Entities;

namespace RUNE.Repository;

public interface IStorefrontRepository
{
    Task<IReadOnlyList<StoreBannerSlide>> GetBannerSlidesAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task ReplaceBannerSlidesAsync(IReadOnlyList<StoreBannerSlide> slides, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FreeGameOffer>> GetFreeGameOffersAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task ReplaceFreeGameOffersAsync(IReadOnlyList<FreeGameOffer> offers, CancellationToken cancellationToken = default);
}
