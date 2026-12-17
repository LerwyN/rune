using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RUNE.Services;
using RUNE.Models;
using RUNE.Models.Entities;


namespace RUNE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GamesController : Controller
    {
        private readonly IAdminGameService _games;

        public GamesController(IAdminGameService games) => _games = games;

        public async Task<ActionResult> Index() => View(await _games.GetAllAsync());

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulatePickListsAsync();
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
            NormalizeBlankPurchaseOptionNumbers(game);
            ValidateEnabledPurchaseOptionNames(game);
            if (!ModelState.IsValid)
            {
                await PopulatePickListsAsync();
                return View(game);
            }

            try
            {
                await _games.CreateAsync(
                    game, genreIds, tagIds, CoverImageFile, BannerImageFile,
                    GalleryImages, GalleryImageUrls, cancellationToken);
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
            var game = await _games.GetForEditAsync(id);
            if (game is null)
                return NotFound();

            game.SystemRequirement ??= new GameSystemRequirement();
            if (string.Equals(game.Title, "Red Dead Redemption II", StringComparison.OrdinalIgnoreCase))
                FillMissingRdr2Requirements(game.SystemRequirement);
            await PopulatePickListsAsync(game);
            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(110_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 110_000_000)]
        public async Task<IActionResult> Edit(
            int id,
            Game game,
            List<int> genreIds,
            List<int> tagIds,
            IFormFile? CoverImageFile,
            IFormFile? BannerImageFile,
            List<IFormFile>? GalleryImages,
            string? GalleryImageUrls,
            List<int>? RemoveGalleryImageIds,
            List<int>? RemoveGameVideoIds,
            List<IFormFile>? TrailerFiles,
            string? TrailerUrls,
            CancellationToken cancellationToken)
        {
            var existingGame = await _games.GetForUpdateAsync(id, cancellationToken);
            if (existingGame is null)
                return NotFound();

            NormalizeBlankPurchaseOptionNumbers(game);
            ValidateEnabledPurchaseOptionNames(game);
            if (ModelState.IsValid)
            {
                try
                {
                    await _games.UpdateAsync(
                        existingGame, game, genreIds, tagIds, CoverImageFile, BannerImageFile,
                        GalleryImages, GalleryImageUrls, RemoveGalleryImageIds, RemoveGameVideoIds,
                        TrailerFiles, TrailerUrls, cancellationToken);
                }
                catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or VideoStorageNotConfiguredException or ArgumentException)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    await PopulatePickListsAsync(existingGame);
                    return View(existingGame);
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulatePickListsAsync(existingGame);
            return View(game);
        }

        private async Task PopulatePickListsAsync(Game? game = null)
        {
            var genres = await _games.GetGenresAsync();
            var tags = await _games.GetTagsAsync();
            ViewBag.Genres = new MultiSelectList(genres, "Id", "Name", game?.Genre.Select(item => item.Id));
            ViewBag.Tags = new MultiSelectList(tags, "Id", "Name", game?.Tag.Select(item => item.Id));
        }

        private void ValidateEnabledPurchaseOptionNames(Game game)
        {
            for (var index = 0; index < game.PurchaseOptions.Count; index++)
            {
                var option = game.PurchaseOptions.ElementAt(index);
                if (option.IsEnabled && string.IsNullOrWhiteSpace(option.Name))
                    ModelState.AddModelError($"PurchaseOptions[{index}].Name", "Etkin paket için bir ad yazın.");
            }
        }

        private void NormalizeBlankPurchaseOptionNumbers(Game game)
        {
            for (var index = 0; index < game.PurchaseOptions.Count; index++)
            {
                var option = game.PurchaseOptions.ElementAt(index);
                var priceKey = $"PurchaseOptions[{index}].Price";
                if (ModelState.TryGetValue(priceKey, out var priceEntry)
                    && string.IsNullOrWhiteSpace(priceEntry.AttemptedValue))
                {
                    option.Price = 0m;
                    ModelState.Remove(priceKey);
                }

                var discountKey = $"PurchaseOptions[{index}].DiscountPercentage";
                if (ModelState.TryGetValue(discountKey, out var discountEntry)
                    && string.IsNullOrWhiteSpace(discountEntry.AttemptedValue))
                {
                    option.DiscountPercentage = 0;
                    ModelState.Remove(discountKey);
                }
            }
        }

        private static void FillMissingRdr2Requirements(GameSystemRequirement requirements)
        {
            if (string.IsNullOrWhiteSpace(requirements.MinimumOS)) requirements.MinimumOS = "Windows 10 64-bit";
            if (string.IsNullOrWhiteSpace(requirements.MinimumProcessor)) requirements.MinimumProcessor = "Intel Core i5-2500K / AMD FX-6300";
            if (string.IsNullOrWhiteSpace(requirements.MinimumMemory)) requirements.MinimumMemory = "8 GB RAM";
            if (string.IsNullOrWhiteSpace(requirements.MinimumGraphics)) requirements.MinimumGraphics = "NVIDIA GeForce GTX 770 2 GB / AMD Radeon R9 280 3 GB";
            if (string.IsNullOrWhiteSpace(requirements.MinimumStorage)) requirements.MinimumStorage = "150 GB";
            if (string.IsNullOrWhiteSpace(requirements.RecommendedOS)) requirements.RecommendedOS = "Windows 10 64-bit";
            if (string.IsNullOrWhiteSpace(requirements.RecommendedProcessor)) requirements.RecommendedProcessor = "Intel Core i7-4770K / AMD Ryzen 5 1500X";
            if (string.IsNullOrWhiteSpace(requirements.RecommendedMemory)) requirements.RecommendedMemory = "12 GB RAM";
            if (string.IsNullOrWhiteSpace(requirements.RecommendedGraphics)) requirements.RecommendedGraphics = "NVIDIA GeForce GTX 1060 6 GB / AMD Radeon RX 480 4 GB";
            if (string.IsNullOrWhiteSpace(requirements.RecommendedStorage)) requirements.RecommendedStorage = "150 GB";
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _games.DeleteAsync(id))
                return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}


