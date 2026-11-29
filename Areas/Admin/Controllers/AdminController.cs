using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RUNE.Services;
using RUNE.Models.ViewModels;

namespace RUNE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminDashboardService _dashboard;

        public AdminController(IAdminDashboardService dashboard) => _dashboard = dashboard;

        public async Task<IActionResult> Index()
        {
            var games = await _dashboard.GetGamesAsync();
            var genres = await _dashboard.GetGenresAsync();
            var model = new AdminDashboardViewModel
            {
                Games = games.ToList(),
                Genres = genres.ToList(),
                TotalGames = games.Count,
                PublishedGames = games.Count(game => game.IsPublished),
                TotalGenres = genres.Count
            };

            return View(model);
        }

        public IActionResult Create() => View();
    }
}

