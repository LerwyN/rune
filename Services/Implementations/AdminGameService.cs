using Microsoft.AspNetCore.Http;
using RUNE.Models;
using RUNE.Models.Entities;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class AdminGameService : IAdminGameService
{
    private readonly IGameRepository _games;
    private readonly ICatalogRepository _catalog;
    private readonly IImageStorageService _imageStorage;
    private readonly IVideoStorageService _videoStorage;

    public AdminGameService(IGameRepository games, ICatalogRepository catalog, IImageStorageService imageStorage, IVideoStorageService videoStorage)
    {
        _games = games;
        _catalog = catalog;
        _imageStorage = imageStorage;
        _videoStorage = videoStorage;
    }

    public Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _games.GetAllForAdminAsync(cancellationToken);

    public Task<Game?> GetForEditAsync(int id, CancellationToken cancellationToken = default) =>
        _games.GetForEditAsync(id, cancellationToken);

    public Task<Game?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
        _games.GetForUpdateAsync(id, cancellationToken);

    public Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default) =>
        _catalog.GetGenresAsync(cancellationToken);

    public Task<IReadOnlyList<Tag>> GetTagsAsync(CancellationToken cancellationToken = default) =>
        _catalog.GetTagsAsync(cancellationToken);

    public async Task CreateAsync(
        Game game, List<int> genreIds, List<int> tagIds, IFormFile? cover, IFormFile? banner,
        List<IFormFile>? gallery, string? galleryUrls, CancellationToken cancellationToken = default)
    {
        ApplyDiscount(game, game.Price, game.DiscountPercentage);
        game.PurchaseOptions = PreparePurchaseOptions(game.PurchaseOptions);

        if (cover is { Length: > 0 })
            game.CoverImagePath = await _imageStorage.StoreAsync(cover, cancellationToken);
        else if (!string.IsNullOrWhiteSpace(game.CoverImagePath))
            game.CoverImagePath = NormalizeImageUrl(game.CoverImagePath);

        if (banner is { Length: > 0 })
            game.BannerImagePath = await _imageStorage.StoreAsync(banner, cancellationToken);
        else if (!string.IsNullOrWhiteSpace(game.BannerImagePath))
            game.BannerImagePath = NormalizeImageUrl(game.BannerImagePath);

        game.Genre = await _catalog.GetGenresByIdsAsync(genreIds, cancellationToken);
        game.Tag = await _catalog.GetTagsByIdsAsync(tagIds, cancellationToken);
        await _games.AddAsync(game, cancellationToken);

        var images = await StoreGalleryAsync(game, gallery, galleryUrls, cancellationToken);
        if (images.Count > 0)
            game.Images = images;

        await _games.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Game existingGame, Game submittedGame, List<int> genreIds, List<int> tagIds,
        IFormFile? cover, IFormFile? banner, List<IFormFile>? gallery, string? galleryUrls,
        List<int>? removeGalleryImageIds, List<int>? removeGameVideoIds,
        List<IFormFile>? trailerFiles, string? trailerUrls,
        CancellationToken cancellationToken = default)
    {
        existingGame.Title = submittedGame.Title;
        ApplyDiscount(existingGame, submittedGame.Price, submittedGame.DiscountPercentage);
        existingGame.Description = submittedGame.Description;
        existingGame.Developer = submittedGame.Developer;
        existingGame.Publisher = submittedGame.Publisher;
        existingGame.Slug = submittedGame.Slug;
        existingGame.ReleaseDate = submittedGame.ReleaseDate;
        existingGame.DisplayOrder = submittedGame.DisplayOrder;
        existingGame.IsPublished = submittedGame.IsPublished;
        existingGame.ShowInPopular = submittedGame.ShowInPopular;
        existingGame.ShowInFeatured = submittedGame.ShowInFeatured;
        existingGame.IsBestSeller = submittedGame.IsBestSeller;
        existingGame.ShowInUpcoming = submittedGame.ShowInUpcoming;
        existingGame.ShowInDeals = submittedGame.ShowInDeals;
        existingGame.ShowInFreeToPlay = submittedGame.ShowInFreeToPlay;
        existingGame.ShowInNewReleases = submittedGame.ShowInNewReleases;
        existingGame.PurchaseOptions.Clear();
        foreach (var option in PreparePurchaseOptions(submittedGame.PurchaseOptions))
            existingGame.PurchaseOptions.Add(option);

        var selectedGenres = await _catalog.GetGenresByIdsAsync(genreIds, cancellationToken);
        existingGame.Genre.Clear();
        foreach (var genre in selectedGenres)
            existingGame.Genre.Add(genre);

        var selectedTags = await _catalog.GetTagsByIdsAsync(tagIds, cancellationToken);
        existingGame.Tag.Clear();
        foreach (var tag in selectedTags)
            existingGame.Tag.Add(tag);

        if (cover is { Length: > 0 })
            existingGame.CoverImagePath = await _imageStorage.StoreAsync(cover, cancellationToken);
        else if (!string.IsNullOrWhiteSpace(submittedGame.CoverImagePath))
            existingGame.CoverImagePath = NormalizeImageUrl(submittedGame.CoverImagePath);

        if (banner is { Length: > 0 })
            existingGame.BannerImagePath = await _imageStorage.StoreAsync(banner, cancellationToken);
        else if (!string.IsNullOrWhiteSpace(submittedGame.BannerImagePath))
            existingGame.BannerImagePath = NormalizeImageUrl(submittedGame.BannerImagePath);

        if (removeGalleryImageIds is { Count: > 0 })
        {
            foreach (var image in existingGame.Images.Where(image => removeGalleryImageIds.Contains(image.Id)).ToList())
                existingGame.Images.Remove(image);
        }

        var galleryItems = await StoreGalleryAsync(existingGame, gallery, galleryUrls, cancellationToken);
        foreach (var image in galleryItems)
            existingGame.Images.Add(image);

        if (removeGameVideoIds is { Count: > 0 })
        {
            foreach (var video in existingGame.Videos.Where(video => removeGameVideoIds.Contains(video.Id)).ToList())
                existingGame.Videos.Remove(video);
        }

        var videoOrder = existingGame.Videos.Count == 0 ? 0 : existingGame.Videos.Max(video => video.DisplayOrder) + 1;
        foreach (var file in trailerFiles ?? [])
        {
            if (file.Length == 0)
                continue;

            existingGame.Videos.Add(new GameVideo
            {
                VideoUrl = await _videoStorage.StoreAsync(file, cancellationToken),
                VideoType = "Trailer",
                MediaSource = "Upload",
                Title = "Oyun fragmanı",
                DisplayOrder = videoOrder++
            });
        }

        foreach (var line in (trailerUrls ?? string.Empty).Split(
            '\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var videoUrl = NormalizeVideoUrl(line.TrimEnd('\r'));
            existingGame.Videos.Add(new GameVideo
            {
                VideoUrl = videoUrl,
                VideoType = "Trailer",
                MediaSource = "URL",
                Title = "Oyun fragmanı",
                DisplayOrder = videoOrder++
            });
        }

        if (submittedGame.SystemRequirement is not null)
        {
            existingGame.SystemRequirement ??= new GameSystemRequirement { GameId = existingGame.Id };
            existingGame.SystemRequirement.MinimumOS = submittedGame.SystemRequirement.MinimumOS;
            existingGame.SystemRequirement.MinimumProcessor = submittedGame.SystemRequirement.MinimumProcessor;
            existingGame.SystemRequirement.MinimumMemory = submittedGame.SystemRequirement.MinimumMemory;
            existingGame.SystemRequirement.MinimumGraphics = submittedGame.SystemRequirement.MinimumGraphics;
            existingGame.SystemRequirement.MinimumStorage = submittedGame.SystemRequirement.MinimumStorage;
            existingGame.SystemRequirement.RecommendedOS = submittedGame.SystemRequirement.RecommendedOS;
            existingGame.SystemRequirement.RecommendedProcessor = submittedGame.SystemRequirement.RecommendedProcessor;
            existingGame.SystemRequirement.RecommendedMemory = submittedGame.SystemRequirement.RecommendedMemory;
            existingGame.SystemRequirement.RecommendedGraphics = submittedGame.SystemRequirement.RecommendedGraphics;
            existingGame.SystemRequirement.RecommendedStorage = submittedGame.SystemRequirement.RecommendedStorage;
        }

        await _games.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var game = await _games.FindAsync(id, cancellationToken);
        if (game is null)
            return false;

        _games.Remove(game);
        await _games.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<List<GameImage>> StoreGalleryAsync(
        Game game, List<IFormFile>? uploads, string? urls, CancellationToken cancellationToken)
    {
        var images = new List<GameImage>();
        var displayOrder = game.Images.Count == 0 ? 0 : game.Images.Max(image => image.DisplayOrder) + 1;
        foreach (var upload in uploads ?? [])
        {
            if (upload.Length == 0)
                continue;
            var url = await _imageStorage.StoreAsync(upload, cancellationToken);
            images.Add(NewGameImage(game, url, displayOrder++));
        }
        foreach (var line in (urls ?? string.Empty).Split(
            '\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var url = NormalizeImageUrl(line.TrimEnd('\r'));
            images.Add(NewGameImage(game, url, displayOrder++));
        }
        return images;
    }

    private static GameImage NewGameImage(Game game, string url, int displayOrder) => new()
    {
        Game = game,
        ImageUrl = url,
        ImageType = "Screenshot",
        MediaSource = url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase) ? "Upload" : "URL",
        DisplayOrder = displayOrder
    };

    private static void ApplyDiscount(Game game, decimal basePrice, int percentage)
    {
        var discount = Math.Clamp(percentage, 0, 100);
        game.DiscountPercentage = discount;
        game.OriginalPrice = discount > 0 && basePrice > 0 ? basePrice : null;
        game.Price = Math.Round(basePrice * (100m - discount) / 100m, 2, MidpointRounding.AwayFromZero);
    }

    private static ICollection<GamePurchaseOption> PreparePurchaseOptions(ICollection<GamePurchaseOption>? submittedOptions)
    {
        return (submittedOptions ?? [])
            .Where(option => option.IsEnabled && !string.IsNullOrWhiteSpace(option.Name))
            .Take(3)
            .Select((option, index) =>
            {
                var price = CalculatePurchaseOptionPrice(option, out var originalPrice, out var discount);
                return new GamePurchaseOption
                {
                    Name = option.Name.Trim(),
                    Description = string.IsNullOrWhiteSpace(option.Description) ? null : option.Description.Trim(),
                    Price = price,
                    OriginalPrice = originalPrice,
                    DiscountPercentage = discount,
                    DisplayOrder = index,
                    IsEnabled = true
                };
            })
            .ToList();
    }

    private static decimal CalculatePurchaseOptionPrice(GamePurchaseOption option, out decimal? originalPrice, out int discount)
    {
        var basePrice = Math.Max(0m, option.OriginalPrice ?? option.Price);
        discount = Math.Clamp(option.DiscountPercentage, 0, 100);
        originalPrice = discount > 0 && basePrice > 0 ? basePrice : null;
        return Math.Round(basePrice * (100m - discount) / 100m, 2, MidpointRounding.AwayFromZero);
    }

    private static string NormalizeImageUrl(string value)
    {
        var url = value.Trim();
        if (Uri.TryCreate(url, UriKind.Absolute, out var absolute)
            && (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
            return absolute.ToString();
        if (url.StartsWith("/images/", StringComparison.Ordinal) && !url.Contains("..", StringComparison.Ordinal))
            return url;
        throw new ArgumentException("Görsel URL'si https:// veya http:// ile başlamalı ya da /images/ altında olmalı.");
    }

    private static string NormalizeVideoUrl(string value)
    {
        var url = value.Trim();
        if (Uri.TryCreate(url, UriKind.Absolute, out var absolute)
            && (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
            return absolute.ToString();
        if (url.StartsWith("/videos/", StringComparison.Ordinal) && !url.Contains("..", StringComparison.Ordinal))
            return url;
        throw new ArgumentException("Video adresi https:// veya http:// ile başlamalı ya da /videos/ altında olmalı.");
    }
}


