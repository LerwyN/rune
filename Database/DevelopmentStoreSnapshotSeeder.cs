using System.Globalization;
using System.Security.Cryptography;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Database;

/// <summary>
/// Her anlık görüntü sürümünde, geliştirme mağazasının herkese açık verilerini
/// kaynak denetimindeki güvenli anlık görüntüden uygular. Hesap, sepet, istek
/// listesi ve sipariş verileri bu aktarımın dışındadır.
/// </summary>
public static class DevelopmentStoreSnapshotSeeder
{
    private const string ResourceSuffix = "Database.SeedData.development-storefront.json";

    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        await context.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "AppDataSeedMarkers" (
                "Key" TEXT NOT NULL PRIMARY KEY,
                "AppliedAtUtc" TEXT NOT NULL
            )
            """, cancellationToken);

        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith(ResourceSuffix, StringComparison.Ordinal));
        await using var resource = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("Geliştirme mağaza verisi kaynağı bulunamadı.");
        using var buffer = new MemoryStream();
        await resource.CopyToAsync(buffer, cancellationToken);
        var snapshotBytes = buffer.ToArray();
        var markerKey = $"development-storefront:{Convert.ToHexString(SHA256.HashData(snapshotBytes))}";

        var alreadyApplied = await context.Database.SqlQueryRaw<int>(
            "SELECT COUNT(*) AS \"Value\" FROM \"AppDataSeedMarkers\" WHERE \"Key\" = {0}",
            markerKey).SingleAsync(cancellationToken);
        if (alreadyApplied > 0)
            return;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
        var snapshot = JsonSerializer.Deserialize<DevelopmentStoreSnapshot>(snapshotBytes, jsonOptions)
            ?? throw new InvalidOperationException("Geliştirme mağaza verisi okunamadı.");

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var gamesByTitle = new Dictionary<string, Game>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in snapshot.Games)
        {
            var game = await context.Games
                .Include(candidate => candidate.Genre)
                .Include(candidate => candidate.Tag)
                .Include(candidate => candidate.Images)
                .Include(candidate => candidate.Videos)
                .Include(candidate => candidate.PurchaseOptions)
                .Include(candidate => candidate.SystemRequirement)
                .FirstOrDefaultAsync(candidate => candidate.Title == item.Title
                    || (item.Slug != null && candidate.Slug == item.Slug), cancellationToken);

            if (game is null)
            {
                game = new Game();
                context.Games.Add(game);
            }

            ApplyGameFields(game, item);
            game.Genre.Clear();
            foreach (var genre in await GetGenresAsync(context, item.Genres, cancellationToken))
                game.Genre.Add(genre);

            game.Tag.Clear();
            foreach (var tag in await GetTagsAsync(context, item.Tags, cancellationToken))
                game.Tag.Add(tag);

            context.GameImages.RemoveRange(game.Images.ToList());
            game.Images.Clear();
            foreach (var image in item.Images)
                game.Images.Add(new GameImage
                {
                    DisplayOrder = image.DisplayOrder,
                    ImageType = image.ImageType,
                    ImageUrl = image.ImageUrl,
                    MediaSource = image.MediaSource
                });

            context.GameVideos.RemoveRange(game.Videos.ToList());
            game.Videos.Clear();
            foreach (var video in item.Videos)
                game.Videos.Add(new GameVideo
                {
                    DisplayOrder = video.DisplayOrder,
                    VideoType = video.VideoType,
                    VideoUrl = video.VideoUrl,
                    Title = video.Title,
                    MediaSource = video.MediaSource
                });

            await ApplyPurchaseOptionsAsync(context, game, item.PurchaseOptions, cancellationToken);
            ApplySystemRequirements(context, game, item.SystemRequirements);
            gamesByTitle[item.Title] = game;
        }

        // Geliştirme anlık görüntüsünden çıkarılan oyunları yayındaki katalogdan
        // kaldır; kullanıcıların sepet ve istek listesi kayıtlarını silme.
        var snapshotTitles = snapshot.Games
            .Select(item => item.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var snapshotSlugs = snapshot.Games
            .Where(item => !string.IsNullOrWhiteSpace(item.Slug))
            .Select(item => item.Slug!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var gamesMissingFromSnapshot = await context.Games.ToListAsync(cancellationToken);
        foreach (var game in gamesMissingFromSnapshot)
        {
            if (snapshotTitles.Contains(game.Title)
                || (!string.IsNullOrWhiteSpace(game.Slug) && snapshotSlugs.Contains(game.Slug)))
                continue;

            game.IsPublished = false;
            game.ShowInPopular = false;
            game.ShowInFeatured = false;
            game.ShowInUpcoming = false;
            game.ShowInDeals = false;
            game.ShowInFreeToPlay = false;
            game.ShowInNewReleases = false;
        }

        await context.SaveChangesAsync(cancellationToken);

        var existingSlides = await context.StoreBannerSlides.ToListAsync(cancellationToken);
        context.StoreBannerSlides.RemoveRange(existingSlides);
        var existingOffers = await context.FreeGameOffers.ToListAsync(cancellationToken);
        context.FreeGameOffers.RemoveRange(existingOffers);
        await context.SaveChangesAsync(cancellationToken);

        foreach (var slide in snapshot.BannerSlides)
            context.StoreBannerSlides.Add(new StoreBannerSlide
            {
                Position = slide.Position,
                GameId = FindGameId(gamesByTitle, slide.GameTitle),
                Title = slide.Title,
                Description = slide.Description,
                ButtonText = slide.ButtonText,
                TargetUrl = slide.TargetUrl,
                ImagePath = slide.ImagePath,
                CoverImagePath = slide.CoverImagePath ?? slide.ImagePath,
                SecondaryAction = slide.SecondaryAction ?? "None",
                IsActive = slide.IsActive
            });

        foreach (var offer in snapshot.FreeGameOffers)
            context.FreeGameOffers.Add(new FreeGameOffer
            {
                Position = offer.Position,
                GameId = FindGameId(gamesByTitle, offer.GameTitle),
                Title = offer.Title,
                Description = offer.Description,
                ImagePath = offer.ImagePath,
                ButtonText = offer.ButtonText,
                TargetUrl = offer.TargetUrl,
                FreeUntilUtc = ParseDateTimeOffset(offer.FreeUntilUtc),
                IsActive = offer.IsActive
            });

        await context.SaveChangesAsync(cancellationToken);
        var appliedAtUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO \"AppDataSeedMarkers\" (\"Key\", \"AppliedAtUtc\") VALUES ({markerKey}, {appliedAtUtc})",
            cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static void ApplyGameFields(Game game, DevelopmentGameSnapshot item)
    {
        game.Title = item.Title;
        game.Description = item.Description;
        game.Price = item.Price;
        game.Slug = item.Slug;
        game.Developer = item.Developer;
        game.Publisher = item.Publisher;
        game.ReleaseDate = ParseDateTime(item.ReleaseDate);
        game.CoverImagePath = item.CoverImagePath;
        game.BannerImagePath = item.BannerImagePath;
        game.IsPublished = item.IsPublished;
        game.IsBestSeller = item.IsBestSeller;
        game.IsFreeGame = item.IsFreeGame;
        game.OriginalPrice = item.OriginalPrice;
        game.FreeGameImagePath = item.FreeGameImagePath;
        game.FreeUntilUtc = ParseDateTimeOffset(item.FreeUntilUtc);
        game.ShowInPopular = item.ShowInPopular;
        game.ShowInFeatured = item.ShowInFeatured;
        game.ShowInUpcoming = item.ShowInUpcoming;
        game.ShowInDeals = item.ShowInDeals;
        game.ShowInFreeToPlay = item.ShowInFreeToPlay;
        game.ShowInNewReleases = item.ShowInNewReleases;
        game.DisplayOrder = item.DisplayOrder;
    }

    private static async Task<List<Genre>> GetGenresAsync(
        ApplicationDbContext context,
        IReadOnlyCollection<string> names,
        CancellationToken cancellationToken)
    {
        var result = await context.Genres.Where(genre => names.Contains(genre.Name)).ToListAsync(cancellationToken);
        foreach (var name in names.Except(result.Select(genre => genre.Name), StringComparer.OrdinalIgnoreCase))
        {
            var genre = new Genre { Name = name };
            context.Genres.Add(genre);
            result.Add(genre);
        }
        return result;
    }

    private static async Task<List<Tag>> GetTagsAsync(
        ApplicationDbContext context,
        IReadOnlyCollection<string> names,
        CancellationToken cancellationToken)
    {
        var result = await context.Tags.Where(tag => names.Contains(tag.Name)).ToListAsync(cancellationToken);
        foreach (var name in names.Except(result.Select(tag => tag.Name), StringComparer.OrdinalIgnoreCase))
        {
            var tag = new Tag { Name = name };
            context.Tags.Add(tag);
            result.Add(tag);
        }
        return result;
    }

    private static async Task ApplyPurchaseOptionsAsync(
        ApplicationDbContext context,
        Game game,
        IReadOnlyCollection<DevelopmentPurchaseOptionSnapshot> desiredOptions,
        CancellationToken cancellationToken)
    {
        foreach (var desired in desiredOptions)
        {
            var option = game.PurchaseOptions.FirstOrDefault(current => current.Name == desired.Name);
            if (option is null)
            {
                option = new GamePurchaseOption { Name = desired.Name };
                game.PurchaseOptions.Add(option);
            }

            option.Description = desired.Description;
            option.Price = desired.Price;
            option.OriginalPrice = desired.OriginalPrice;
            option.DiscountPercentage = desired.DiscountPercentage;
            option.DisplayOrder = desired.DisplayOrder;
            option.IsEnabled = desired.IsEnabled;
        }

        foreach (var stale in game.PurchaseOptions.Where(option => desiredOptions.All(desired => desired.Name != option.Name)).ToList())
        {
            var isInCart = await context.CartItems.AnyAsync(item => item.PurchaseOptionId == stale.Id, cancellationToken);
            if (!isInCart)
            {
                game.PurchaseOptions.Remove(stale);
                context.GamePurchaseOptions.Remove(stale);
            }
        }
    }

    private static void ApplySystemRequirements(
        ApplicationDbContext context,
        Game game,
        DevelopmentSystemRequirementsSnapshot? item)
    {
        if (item is null)
        {
            if (game.SystemRequirement is not null)
            {
                context.GameSystemRequirements.Remove(game.SystemRequirement);
                game.SystemRequirement = null;
            }
            return;
        }

        game.SystemRequirement ??= new GameSystemRequirement();
        game.SystemRequirement.MinimumOS = item.MinimumOS;
        game.SystemRequirement.MinimumProcessor = item.MinimumProcessor;
        game.SystemRequirement.MinimumMemory = item.MinimumMemory;
        game.SystemRequirement.MinimumGraphics = item.MinimumGraphics;
        game.SystemRequirement.MinimumStorage = item.MinimumStorage;
        game.SystemRequirement.RecommendedOS = item.RecommendedOS;
        game.SystemRequirement.RecommendedProcessor = item.RecommendedProcessor;
        game.SystemRequirement.RecommendedMemory = item.RecommendedMemory;
        game.SystemRequirement.RecommendedGraphics = item.RecommendedGraphics;
        game.SystemRequirement.RecommendedStorage = item.RecommendedStorage;
    }

    private static int? FindGameId(IReadOnlyDictionary<string, Game> games, string? title) =>
        title is not null && games.TryGetValue(title, out var game) ? game.Id : null;

    private static DateTime? ParseDateTime(string? value) =>
        DateTime.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var parsed)
            ? parsed
            : null;

    private static DateTimeOffset? ParseDateTimeOffset(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed
            : null;
}

public sealed class DevelopmentStoreSnapshot
{
    public int Version { get; set; }
    public List<DevelopmentGameSnapshot> Games { get; set; } = [];
    public List<DevelopmentBannerSnapshot> BannerSlides { get; set; } = [];
    public List<DevelopmentFreeGameSnapshot> FreeGameOffers { get; set; } = [];
}

public sealed class DevelopmentGameSnapshot
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Slug { get; set; }
    public string Developer { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string? ReleaseDate { get; set; }
    public string? CoverImagePath { get; set; }
    public string? BannerImagePath { get; set; }
    public bool IsPublished { get; set; }
    public bool IsBestSeller { get; set; }
    public bool IsFreeGame { get; set; }
    public decimal? OriginalPrice { get; set; }
    public string? FreeGameImagePath { get; set; }
    public string? FreeUntilUtc { get; set; }
    public bool ShowInPopular { get; set; }
    public bool ShowInFeatured { get; set; }
    public bool ShowInUpcoming { get; set; }
    public bool ShowInDeals { get; set; }
    public bool ShowInFreeToPlay { get; set; }
    public bool ShowInNewReleases { get; set; }
    public int DisplayOrder { get; set; }
    public List<string> Genres { get; set; } = [];
    public List<string> Tags { get; set; } = [];
    public List<DevelopmentImageSnapshot> Images { get; set; } = [];
    public List<DevelopmentVideoSnapshot> Videos { get; set; } = [];
    public List<DevelopmentPurchaseOptionSnapshot> PurchaseOptions { get; set; } = [];
    public DevelopmentSystemRequirementsSnapshot? SystemRequirements { get; set; }
}

public sealed class DevelopmentImageSnapshot
{
    public int DisplayOrder { get; set; }
    public string ImageType { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string MediaSource { get; set; } = string.Empty;
}

public sealed class DevelopmentVideoSnapshot
{
    public int DisplayOrder { get; set; }
    public string VideoType { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string MediaSource { get; set; } = string.Empty;
}

public sealed class DevelopmentPurchaseOptionSnapshot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int DiscountPercentage { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
}

public sealed class DevelopmentSystemRequirementsSnapshot
{
    public string? MinimumOS { get; set; }
    public string? MinimumProcessor { get; set; }
    public string? MinimumMemory { get; set; }
    public string? MinimumGraphics { get; set; }
    public string? MinimumStorage { get; set; }
    public string? RecommendedOS { get; set; }
    public string? RecommendedProcessor { get; set; }
    public string? RecommendedMemory { get; set; }
    public string? RecommendedGraphics { get; set; }
    public string? RecommendedStorage { get; set; }
}

public sealed class DevelopmentBannerSnapshot
{
    public int Position { get; set; }
    public string? GameTitle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public string TargetUrl { get; set; } = "/";
    public string? ImagePath { get; set; }
    public string? CoverImagePath { get; set; }
    public string? SecondaryAction { get; set; }
    public bool IsActive { get; set; }
}

public sealed class DevelopmentFreeGameSnapshot
{
    public int Position { get; set; }
    public string? GameTitle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string ButtonText { get; set; } = string.Empty;
    public string TargetUrl { get; set; } = "/";
    public string? FreeUntilUtc { get; set; }
    public bool IsActive { get; set; }
}
