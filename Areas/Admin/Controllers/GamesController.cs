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
            await PopulatePickListsAsync(game);
            return View(game);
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
            var existingGame = await _games.GetForUpdateAsync(id, cancellationToken);
            if (existingGame is null)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _games.UpdateAsync(
                        existingGame, game, genreIds, tagIds, CoverImageFile, BannerImageFile,
                        GalleryImages, GalleryImageUrls, cancellationToken);
                }
                catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or ArgumentException)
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


