using Microsoft.EntityFrameworkCore;
using RUNE.Database;
using RUNE.Models.Entities;

namespace RUNE.Repository;

public sealed class StorefrontRepository(ApplicationDbContext db) : IStorefrontRepository
{
    public async Task<IReadOnlyList<StoreBannerSlide>> GetBannerSlidesAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var slides = db.StoreBannerSlides.AsNoTracking();
        if (activeOnly)
            slides = slides.Where(slide => slide.IsActive);

        return await slides.OrderBy(slide => slide.Position).ToListAsync(cancellationToken);
    }

    public async Task ReplaceBannerSlidesAsync(IReadOnlyList<StoreBannerSlide> slides, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.StoreBannerSlides.ExecuteDeleteAsync(cancellationToken);
        await db.StoreBannerSlides.AddRangeAsync(slides, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FreeGameOffer>> GetFreeGameOffersAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var offers = db.FreeGameOffers.AsNoTracking();
        if (activeOnly)
            offers = offers.Where(offer => offer.IsActive);

        return await offers.OrderBy(offer => offer.Position).ToListAsync(cancellationToken);
    }

    public async Task ReplaceFreeGameOffersAsync(IReadOnlyList<FreeGameOffer> offers, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await db.FreeGameOffers.ExecuteDeleteAsync(cancellationToken);
        await db.FreeGameOffers.AddRangeAsync(offers, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
