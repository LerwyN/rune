using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Database;

public static class DevelopmentStoreSnapshotExporter
{
    public static async Task ExportAsync(ApplicationDbContext context, string snapshotPath)
    {
        var games = await context.Games
            .AsNoTracking()
            .Include(game => game.Genre)
            .Include(game => game.Tag)
            .Include(game => game.Images)
            .Include(game => game.Videos)
            .Include(game => game.PurchaseOptions)
            .Include(game => game.SystemRequirement)
            .OrderBy(game => game.DisplayOrder)
            .ThenBy(game => game.Id)
            .ToListAsync();

        var gameTitles = games.ToDictionary(game => game.Id, game => game.Title);
        var snapshot = new DevelopmentStoreSnapshot
        {
            Version = 3,
            Games = games.Select(game => new DevelopmentGameSnapshot
            {
                Title = game.Title,
                Description = game.Description,
                Price = game.Price,
                Slug = game.Slug,
                Developer = game.Developer,
                Publisher = game.Publisher,
                ReleaseDate = game.ReleaseDate?.ToString("O", CultureInfo.InvariantCulture),
                CoverImagePath = game.CoverImagePath,
                BannerImagePath = game.BannerImagePath,
                IsPublished = game.IsPublished,
                IsBestSeller = game.IsBestSeller,
                IsFreeGame = game.IsFreeGame,
                OriginalPrice = game.OriginalPrice,
                FreeGameImagePath = game.FreeGameImagePath,
                FreeUntilUtc = game.FreeUntilUtc?.ToString("O", CultureInfo.InvariantCulture),
                ShowInPopular = game.ShowInPopular,
                ShowInFeatured = game.ShowInFeatured,
                ShowInUpcoming = game.ShowInUpcoming,
                ShowInDeals = game.ShowInDeals,
                ShowInFreeToPlay = game.ShowInFreeToPlay,
                ShowInNewReleases = game.ShowInNewReleases,
                DisplayOrder = game.DisplayOrder,
                Genres = game.Genre.Select(genre => genre.Name).Order(StringComparer.Ordinal).ToList(),
                Tags = game.Tag.Select(tag => tag.Name).Order(StringComparer.Ordinal).ToList(),
                Images = game.Images.OrderBy(image => image.DisplayOrder).Select(image => new DevelopmentImageSnapshot
                {
                    DisplayOrder = image.DisplayOrder,
                    ImageType = image.ImageType,
                    ImageUrl = image.ImageUrl,
                    MediaSource = image.MediaSource
                }).ToList(),
                Videos = game.Videos.OrderBy(video => video.DisplayOrder).Select(video => new DevelopmentVideoSnapshot
                {
                    DisplayOrder = video.DisplayOrder,
                    VideoType = video.VideoType,
                    VideoUrl = video.VideoUrl,
                    Title = video.Title,
                    MediaSource = video.MediaSource
                }).ToList(),
                PurchaseOptions = game.PurchaseOptions.OrderBy(option => option.DisplayOrder).Select(option => new DevelopmentPurchaseOptionSnapshot
                {
                    Name = option.Name,
                    Description = option.Description,
                    Price = option.Price,
                    OriginalPrice = option.OriginalPrice,
                    DiscountPercentage = option.DiscountPercentage,
                    DisplayOrder = option.DisplayOrder,
                    IsEnabled = option.IsEnabled
                }).ToList(),
                SystemRequirements = game.SystemRequirement is null ? null : new DevelopmentSystemRequirementsSnapshot
                {
                    MinimumOS = game.SystemRequirement.MinimumOS,
                    MinimumProcessor = game.SystemRequirement.MinimumProcessor,
                    MinimumMemory = game.SystemRequirement.MinimumMemory,
                    MinimumGraphics = game.SystemRequirement.MinimumGraphics,
                    MinimumStorage = game.SystemRequirement.MinimumStorage,
                    RecommendedOS = game.SystemRequirement.RecommendedOS,
                    RecommendedProcessor = game.SystemRequirement.RecommendedProcessor,
                    RecommendedMemory = game.SystemRequirement.RecommendedMemory,
                    RecommendedGraphics = game.SystemRequirement.RecommendedGraphics,
                    RecommendedStorage = game.SystemRequirement.RecommendedStorage
                }
            }).ToList(),
            BannerSlides = (await context.StoreBannerSlides.AsNoTracking().OrderBy(slide => slide.Position).ToListAsync())
                .Select(slide => new DevelopmentBannerSnapshot
                {
                    Position = slide.Position,
                    GameTitle = slide.GameId is int gameId && gameTitles.TryGetValue(gameId, out var title) ? title : null,
                    Title = slide.Title,
                    Description = slide.Description,
                    ButtonText = slide.ButtonText,
                    TargetUrl = slide.TargetUrl,
                    ImagePath = slide.ImagePath,
                    CoverImagePath = slide.CoverImagePath,
                    SecondaryAction = slide.SecondaryAction,
                    IsActive = slide.IsActive
                }).ToList(),
            FreeGameOffers = (await context.FreeGameOffers.AsNoTracking().OrderBy(offer => offer.Position).ToListAsync())
                .Select(offer => new DevelopmentFreeGameSnapshot
                {
                    Position = offer.Position,
                    GameTitle = offer.GameId is int gameId && gameTitles.TryGetValue(gameId, out var title) ? title : null,
                    Title = offer.Title,
                    Description = offer.Description,
                    ImagePath = offer.ImagePath,
                    ButtonText = offer.ButtonText,
                    TargetUrl = offer.TargetUrl,
                    FreeUntilUtc = offer.FreeUntilUtc?.ToString("O", CultureInfo.InvariantCulture),
                    IsActive = offer.IsActive
                }).ToList()
        };

        var json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(snapshotPath, json);
        Console.WriteLine($"Mağaza anlık görüntüsü güncellendi: {snapshot.Games.Count} oyun, {snapshot.BannerSlides.Count} banner, {snapshot.FreeGameOffers.Count} ücretsiz oyun.");
    }
}
