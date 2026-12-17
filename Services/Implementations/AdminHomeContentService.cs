using RUNE.Models.Entities;
using RUNE.Models.ViewModels.Admin;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class AdminHomeContentService(
    IStorefrontRepository storefront,
    IGameRepository games,
    IImageStorageService imageStorage) : IAdminHomeContentService
{
    public async Task<BannerEditorViewModel> GetBannerEditorAsync(CancellationToken cancellationToken = default)
    {
        var savedSlides = await storefront.GetBannerSlidesAsync(cancellationToken: cancellationToken);
        var availableGames = await games.GetAllForAdminAsync(cancellationToken);
        return new BannerEditorViewModel
        {
            Games = availableGames.OrderBy(game => game.Title).ToList(),
            Slides = Enumerable.Range(1, 6).Select(position =>
            {
                var slide = savedSlides.FirstOrDefault(item => item.Position == position);
                return slide is null
                    ? new BannerSlideEditViewModel { Position = position }
                    : new BannerSlideEditViewModel
                    {
                        Position = position,
                        GameId = slide.GameId,
                        Title = slide.Title,
                        Description = slide.Description,
                        ButtonText = slide.ButtonText,
                        TargetUrl = slide.TargetUrl,
                        ImagePath = slide.ImagePath,
                        CoverImagePath = slide.CoverImagePath ?? slide.ImagePath,
                        SecondaryAction = slide.SecondaryAction,
                        GiftActionEnabled = slide.SecondaryAction.Split(',', StringSplitOptions.TrimEntries).Contains("Gift"),
                        WishlistActionEnabled = slide.SecondaryAction.Split(',', StringSplitOptions.TrimEntries).Contains("Wishlist"),
                        IsActive = slide.IsActive
                    };
            }).ToList()
        };
    }

    public async Task SaveBannerSlidesAsync(BannerEditorViewModel model, CancellationToken cancellationToken = default)
    {
        var previous = await storefront.GetBannerSlidesAsync(cancellationToken: cancellationToken);
        var slides = new List<StoreBannerSlide>(6);

        for (var position = 1; position <= 6; position++)
        {
            var submitted = model.Slides?.FirstOrDefault(item => item is not null && item.Position == position)
                ?? new BannerSlideEditViewModel { Position = position };
            var old = previous.FirstOrDefault(item => item.Position == position);
            var imagePath = string.IsNullOrWhiteSpace(submitted.ImagePath) && submitted.GameId == old?.GameId
                ? old?.ImagePath
                : submitted.ImagePath;
            if (submitted.ImageFile is { Length: > 0 })
                imagePath = await imageStorage.StoreAsync(submitted.ImageFile, cancellationToken);
            var coverImagePath = string.IsNullOrWhiteSpace(submitted.CoverImagePath) && submitted.GameId == old?.GameId
                ? old?.CoverImagePath ?? old?.ImagePath
                : submitted.CoverImagePath;
            if (submitted.CoverImageFile is { Length: > 0 })
                coverImagePath = await imageStorage.StoreAsync(submitted.CoverImageFile, cancellationToken);
            var enabledActions = new List<string>();
            if (submitted.GiftActionEnabled) enabledActions.Add("Gift");
            if (submitted.WishlistActionEnabled) enabledActions.Add("Wishlist");
            var secondaryAction = enabledActions.Count == 0 ? "None" : string.Join(",", enabledActions);

            if (submitted.IsActive)
            {
                if (string.IsNullOrWhiteSpace(submitted.Title) || string.IsNullOrWhiteSpace(imagePath)
                    || string.IsNullOrWhiteSpace(coverImagePath)
                    || string.IsNullOrWhiteSpace(submitted.ButtonText)
                    || secondaryAction != "None" && !submitted.GameId.HasValue
                    || (submitted.GameId.HasValue && await games.GetPublishedByIdAsync(submitted.GameId.Value, cancellationToken) is null)
                    || (!submitted.GameId.HasValue && !IsSafeTarget(submitted.TargetUrl))
                    || !string.IsNullOrWhiteSpace(submitted.TargetUrl) && !IsSafeTarget(submitted.TargetUrl))
                    throw new InvalidDataException($"{position}. banner etkinse başlık, banner ve kapak görseli, düğme ve hedef adresi zorunludur. Katalog oyunu seçmek isteğe bağlıdır.");
            }

            var targetUrl = string.IsNullOrWhiteSpace(submitted.TargetUrl) && submitted.GameId.HasValue
                ? $"/Games/Details/{submitted.GameId.Value}"
                : IsSafeTarget(submitted.TargetUrl) ? submitted.TargetUrl.Trim() : "/";

            slides.Add(new StoreBannerSlide
            {
                Position = position,
                GameId = submitted.GameId,
                Title = submitted.Title?.Trim() ?? string.Empty,
                Description = submitted.Description?.Trim() ?? string.Empty,
                ButtonText = string.IsNullOrWhiteSpace(submitted.ButtonText) ? "İncele" : submitted.ButtonText.Trim(),
                TargetUrl = targetUrl,
                ImagePath = imagePath,
                CoverImagePath = coverImagePath,
                SecondaryAction = secondaryAction,
                IsActive = submitted.IsActive
            });
        }

        await storefront.ReplaceBannerSlidesAsync(slides, cancellationToken);
    }

    public async Task<FreeGameEditorViewModel> GetFreeGameEditorAsync(CancellationToken cancellationToken = default)
    {
        var existingOffers = await storefront.GetFreeGameOffersAsync(cancellationToken: cancellationToken);
        var availableGames = await games.GetAllForAdminAsync(cancellationToken);
        return new FreeGameEditorViewModel
        {
            Games = availableGames.OrderBy(game => game.Title).ToList(),
            Offers = Enumerable.Range(1, 6).Select(position =>
            {
                var offer = existingOffers.FirstOrDefault(item => item.Position == position);
                return offer is null
                    ? new FreeGameOfferEditViewModel { Position = position }
                    : new FreeGameOfferEditViewModel
                    {
                        Position = position,
                        GameId = offer.GameId,
                        Title = offer.Title,
                        Description = offer.Description,
                        ImagePath = offer.ImagePath,
                        ButtonText = offer.ButtonText,
                        TargetUrl = offer.TargetUrl,
                        FreeUntilLocal = offer.FreeUntilUtc.HasValue
                            ? TimeZoneInfo.ConvertTime(offer.FreeUntilUtc.Value, IstanbulTimeZone()).DateTime
                            : null,
                        IsActive = offer.IsActive
                    };
            }).ToList()
        };
    }

    public async Task SaveFreeGamesAsync(FreeGameEditorViewModel model, CancellationToken cancellationToken = default)
    {
        var previous = await storefront.GetFreeGameOffersAsync(cancellationToken: cancellationToken);
        var offers = new List<FreeGameOffer>(6);

        for (var position = 1; position <= 6; position++)
        {
            var submitted = model.Offers?.FirstOrDefault(item => item is not null && item.Position == position)
                ?? new FreeGameOfferEditViewModel { Position = position };
            var old = previous.FirstOrDefault(item => item.Position == position);
            var imagePath = old?.ImagePath;
            if (submitted.ImageFile is { Length: > 0 })
                imagePath = await imageStorage.StoreAsync(submitted.ImageFile, cancellationToken);

            if (submitted.IsActive)
            {
                if (string.IsNullOrWhiteSpace(submitted.Title) || string.IsNullOrWhiteSpace(imagePath)
                    || string.IsNullOrWhiteSpace(submitted.ButtonText) || !submitted.FreeUntilLocal.HasValue
                    || (!submitted.GameId.HasValue && !IsSafeTarget(submitted.TargetUrl))
                    || (submitted.GameId.HasValue && await games.GetPublishedByIdAsync(submitted.GameId.Value, cancellationToken) is null)
                    || (!string.IsNullOrWhiteSpace(submitted.TargetUrl) && !IsSafeTarget(submitted.TargetUrl)))
                    throw new InvalidDataException($"{position}. ücretsiz kampanya etkinse başlık, görsel, bitiş zamanı ve geçerli hedef zorunludur. Katalog oyunu seçmek isteğe bağlıdır.");

                if (submitted.FreeUntilLocal.Value <= TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, IstanbulTimeZone()).DateTime)
                    throw new InvalidDataException($"{position}. ücretsiz oyun için bitiş zamanı gelecekte olmalıdır.");
            }

            DateTimeOffset? freeUntilUtc = submitted.FreeUntilLocal.HasValue
                ? new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(submitted.FreeUntilLocal.Value, DateTimeKind.Unspecified), IstanbulTimeZone()), TimeSpan.Zero)
                : null;
            var targetUrl = string.IsNullOrWhiteSpace(submitted.TargetUrl) && submitted.GameId.HasValue
                ? $"/Games/Details/{submitted.GameId.Value}"
                : IsSafeTarget(submitted.TargetUrl) ? submitted.TargetUrl.Trim() : "/";

            offers.Add(new FreeGameOffer
            {
                Position = position,
                GameId = submitted.GameId,
                Title = submitted.Title?.Trim() ?? string.Empty,
                Description = submitted.Description?.Trim() ?? string.Empty,
                ImagePath = imagePath,
                ButtonText = string.IsNullOrWhiteSpace(submitted.ButtonText) ? "Oyunu İncele" : submitted.ButtonText.Trim(),
                TargetUrl = targetUrl,
                FreeUntilUtc = freeUntilUtc,
                IsActive = submitted.IsActive
            });
        }

        await storefront.ReplaceFreeGameOffersAsync(offers, cancellationToken);
    }

    private static bool IsSafeTarget(string? target) =>
        !string.IsNullOrWhiteSpace(target)
        && (target.StartsWith('/') && !target.StartsWith("//", StringComparison.Ordinal)
            || Uri.TryCreate(target, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);

    private static TimeZoneInfo IstanbulTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time"); }
    }
}
