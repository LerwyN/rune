using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RUNE.Data;
using RUNE.Models.Entities;
using RUNE.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using RUNE.Services;

namespace RUNE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GamesController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly IImageStorageService _imageStorage;

        public GamesController(ApplicationDbContext applicationDbContext, IImageStorageService imageStorage)
        {
            _applicationDbContext = applicationDbContext;
            _imageStorage = imageStorage;
        }

        public async Task<ActionResult> Index()
        {
            var games = await _applicationDbContext.Games.ToListAsync();
            return View(games);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var genres = await _applicationDbContext.Genres
                .OrderBy(g => g.Name)
                .ToListAsync();

            ViewBag.Genres = new MultiSelectList(
                genres,
                "Id",
                "Name"
            );

            var tags = await _applicationDbContext.Tags.OrderBy(t => t.Name).ToListAsync();
            ViewBag.Tags = new MultiSelectList(tags, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Game game,
            List<int> genreIds,
            List<int> tagIds,
            IFormFile? CoverImageFile,
            IFormFile? BannerImageFile,
            List<IFormFile>? GalleryImages,
            string? GalleryImageUrls,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                await PopulatePickListsAsync();
                return View(game);
            }

            try
            {
                if (CoverImageFile is { Length: > 0 })
                    game.CoverImagePath = await _imageStorage.StoreAsync(CoverImageFile, cancellationToken);
                else if (!string.IsNullOrWhiteSpace(game.CoverImagePath))
                    game.CoverImagePath = NormalizeImageUrl(game.CoverImagePath);

                if (BannerImageFile is { Length: > 0 })
                    game.BannerImagePath = await _imageStorage.StoreAsync(BannerImageFile, cancellationToken);
                else if (!string.IsNullOrWhiteSpace(game.BannerImagePath))
                    game.BannerImagePath = NormalizeImageUrl(game.BannerImagePath);

                game.Genre = await _applicationDbContext.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync(cancellationToken);
                game.Tag = await _applicationDbContext.Tags.Where(t => tagIds.Contains(t.Id)).ToListAsync(cancellationToken);
                await _applicationDbContext.Games.AddAsync(game, cancellationToken);

                var galleryItems = await StoreGalleryAsync(game, GalleryImages, GalleryImageUrls, cancellationToken);
                if (galleryItems.Count > 0)
                    game.Images = galleryItems;

                await _applicationDbContext.SaveChangesAsync(cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or ArgumentException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulatePickListsAsync();
                return View(game);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var existingGame = await _applicationDbContext.Games
                .Include(game => game.SystemRequirement)
                .Include(game => game.Genre)
                .Include(game => game.Tag)
                .Include(game => game.Images)
                .Include(game => game.Videos)
                .FirstOrDefaultAsync(game => game.Id == id);
            if (existingGame == null)
            {
                return NotFound();
            }
            await _applicationDbContext.Genres
                .OrderBy(genre => genre.Name)
                .ToListAsync();

            existingGame.SystemRequirement ??= new GameSystemRequirement();
            var genres = await _applicationDbContext.Genres
                .OrderBy(g => g.Name)
                .ToListAsync();

            var tags = await _applicationDbContext.Tags
                .OrderBy(tag => tag.Name)
                .ToListAsync();

            ViewBag.Genres = new MultiSelectList(
                genres,
                "Id",
                "Name",
                existingGame.Genre.Select(g => g.Id)
            );
            ViewBag.Tags = new MultiSelectList(
                tags,
                "Id",
                "Name",
                existingGame.Tag.Select(g => g.Id)
            );
            return View(existingGame);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Game game,
            List<int> genreIds,
            List<int> tagIds,
            IFormFile? CoverImageFile,
            IFormFile? BannerImageFile,
            List<IFormFile>? GalleryImages,
            string? GalleryImageUrls,
            CancellationToken cancellationToken)
        {
            var existingGame = await _applicationDbContext.Games
                .Include(g => g.SystemRequirement)
                .Include(g => g.Genre)
                .Include(g => g.Tag)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (existingGame == null) return NotFound();

            if (ModelState.IsValid)
            {
                existingGame.Title = game.Title;
                existingGame.Price = game.Price;
                existingGame.Description = game.Description;
                existingGame.Developer = game.Developer;
                existingGame.Publisher = game.Publisher;
                existingGame.Slug = game.Slug;
                existingGame.ReleaseDate = game.ReleaseDate;
                existingGame.DisplayOrder = game.DisplayOrder;
                existingGame.IsPublished = game.IsPublished;

                var selectedGenres = await _applicationDbContext.Genres
                    .Where(genre => genreIds.Contains(genre.Id)).ToListAsync(cancellationToken);

                existingGame.Genre.Clear();

                foreach (var genre in selectedGenres)
                {
                    existingGame.Genre.Add(genre);
                }

                // Seçilen etiketleri getir
                var selectedTags = await _applicationDbContext.Tags
                    .Where(tag => tagIds.Contains(tag.Id))
                    .ToListAsync();

                // Oyunun mevcut etiketlerini temizle
                existingGame.Tag.Clear();

                // Yeni seçilen etiketleri ekle
                foreach (var tag in selectedTags)
                {
                    existingGame.Tag.Add(tag);
                }

                try
                {
                    if (CoverImageFile is { Length: > 0 })
                        existingGame.CoverImagePath = await _imageStorage.StoreAsync(CoverImageFile, cancellationToken);
                    else if (!string.IsNullOrWhiteSpace(game.CoverImagePath))
                        existingGame.CoverImagePath = NormalizeImageUrl(game.CoverImagePath);

                    if (BannerImageFile is { Length: > 0 })
                        existingGame.BannerImagePath = await _imageStorage.StoreAsync(BannerImageFile, cancellationToken);
                    else if (!string.IsNullOrWhiteSpace(game.BannerImagePath))
                        existingGame.BannerImagePath = NormalizeImageUrl(game.BannerImagePath);

                    var galleryItems = await StoreGalleryAsync(existingGame, GalleryImages, GalleryImageUrls, cancellationToken);
                    foreach (var image in galleryItems)
                        existingGame.Images.Add(image);
                }
                catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or ArgumentException)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    await PopulatePickListsAsync(existingGame);
                    return View(existingGame);
                }

                if (game.SystemRequirement != null)
                {
                    existingGame.SystemRequirement ??= new GameSystemRequirement
                    {
                        GameId = existingGame.Id
                    };

                    existingGame.SystemRequirement.MinimumOS =
                        game.SystemRequirement.MinimumOS;
                    existingGame.SystemRequirement.MinimumProcessor =
                        game.SystemRequirement.MinimumProcessor;
                    existingGame.SystemRequirement.MinimumMemory =
                        game.SystemRequirement.MinimumMemory;
                    existingGame.SystemRequirement.MinimumGraphics =
                        game.SystemRequirement.MinimumGraphics;
                    existingGame.SystemRequirement.MinimumStorage =
                        game.SystemRequirement.MinimumStorage;
                    existingGame.SystemRequirement.RecommendedOS =
                        game.SystemRequirement.RecommendedOS;
                    existingGame.SystemRequirement.RecommendedProcessor =
                        game.SystemRequirement.RecommendedProcessor;
                    existingGame.SystemRequirement.RecommendedMemory =
                        game.SystemRequirement.RecommendedMemory;
                    existingGame.SystemRequirement.RecommendedGraphics =
                        game.SystemRequirement.RecommendedGraphics;
                    existingGame.SystemRequirement.RecommendedStorage =
                        game.SystemRequirement.RecommendedStorage;
                }

                await _applicationDbContext.SaveChangesAsync(cancellationToken);
                return RedirectToAction("Index");
            }

            await PopulatePickListsAsync(existingGame);
            return View(game);
        }

        private async Task<List<GameImage>> StoreGalleryAsync(
            Game game,
            List<IFormFile>? uploads,
            string? urls,
            CancellationToken cancellationToken)
        {
            var images = new List<GameImage>();
            var displayOrder = game.Images.Count;

            foreach (var upload in uploads ?? [])
            {
                if (upload.Length == 0) continue;
                var url = await _imageStorage.StoreAsync(upload, cancellationToken);
                images.Add(NewGameImage(game, url, displayOrder++));
            }

            foreach (var line in (urls ?? string.Empty).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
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

        private static string NormalizeImageUrl(string value)
        {
            var url = value.Trim();
            if (Uri.TryCreate(url, UriKind.Absolute, out var absolute)
                && (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
                return absolute.ToString();

            if (url.StartsWith("/images/", StringComparison.Ordinal)
                && !url.Contains("..", StringComparison.Ordinal))
                return url;

            throw new ArgumentException("Görsel URL'si https:// veya http:// ile başlamalı ya da /images/ altında olmalı.");
        }

        private async Task PopulatePickListsAsync(Game? game = null)
        {
            var genres = await _applicationDbContext.Genres.OrderBy(g => g.Name).ToListAsync();
            var tags = await _applicationDbContext.Tags.OrderBy(t => t.Name).ToListAsync();
            ViewBag.Genres = new MultiSelectList(genres, "Id", "Name", game?.Genre.Select(g => g.Id));
            ViewBag.Tags = new MultiSelectList(tags, "Id", "Name", game?.Tag.Select(t => t.Id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var game = await _applicationDbContext.Games.FindAsync(id);
            if (game == null) return NotFound();
            _applicationDbContext.Remove(game);
            await _applicationDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

    }
}
