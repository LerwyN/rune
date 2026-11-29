using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.Controllers;

public class GamesController : Controller
{
    private readonly IGameQueryService _games;

    public GamesController(IGameQueryService games) => _games = games;

    public IActionResult Index() => RedirectToAction("Index", "Home");

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null or <= 0)
            return NotFound();

        var game = await _games.GetPublishedGameAsync(id.Value);
        return game is null ? NotFound() : View(game);
    }
}

