using Microsoft.AspNetCore.Mvc;
using RUNE.Services;
using RUNE.Models.ViewModels;

namespace RUNE.Controllers;

public class HomeController : Controller
{
    private readonly IHomeCatalogService _catalog;

    public HomeController(IHomeCatalogService catalog) => _catalog = catalog;

    public async Task<IActionResult> Index(string searchTerm)
    {
        var games = await _catalog.GetPublishedGamesAsync();
        var bannerSlides = await _catalog.GetBannerSlidesAsync();
        var freeGameOffers = await _catalog.GetFreeGameOffersAsync();
        return View(new HomePageViewModel { Games = games, BannerSlides = bannerSlides, FreeGameOffers = freeGameOffers });
    }

    public IActionResult Browse() => View();
}

