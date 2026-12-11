using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RUNE.Models.ViewModels.Admin;
using RUNE.Services;

namespace RUNE.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public sealed class StorefrontController(IAdminHomeContentService content) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Banner(CancellationToken cancellationToken) =>
        View(await content.GetBannerEditorAsync(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(70_000_000)]
    public async Task<IActionResult> SaveBanner(BannerEditorViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            await content.SaveBannerSlidesAsync(model, cancellationToken);
            TempData["StorefrontMessage"] = "Banner ayarları kaydedildi.";
            return RedirectToAction(nameof(Banner));
        }
        catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Slides ??= [];
            model.Games = (await content.GetBannerEditorAsync(cancellationToken)).Games;
            return View("Banner", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> FreeGames(CancellationToken cancellationToken) =>
        View(await content.GetFreeGameEditorAsync(cancellationToken));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(100_000_000)]
    public async Task<IActionResult> SaveFreeGames(FreeGameEditorViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            await content.SaveFreeGamesAsync(model, cancellationToken);
            TempData["StorefrontMessage"] = "Ücretsiz oyun ayarları kaydedildi.";
            return RedirectToAction(nameof(FreeGames));
        }
        catch (Exception ex) when (ex is InvalidDataException or ImageStorageNotConfiguredException or ArgumentException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Offers ??= [];
            model.Games = (await content.GetFreeGameEditorAsync(cancellationToken)).Games;
            return View("FreeGames", model);
        }
    }
}
