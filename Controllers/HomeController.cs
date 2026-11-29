using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.Controllers;

public class HomeController : Controller
{
    private readonly IHomeCatalogService _catalog;

    public HomeController(IHomeCatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Index(string searchTerm)
    {
        var games = await _catalog.GetPublishedGamesAsync();
        ViewData["ReleaseNotes"] = await _catalog.GetReleaseNotesAsync();
        return View(games);
    }
}

