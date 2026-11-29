using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.Controllers;

[Authorize]
public class WishlistController(IWishlistService wishlist) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> Index() => View(await wishlist.GetItemsAsync(UserId));

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int gameId, string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            var destination = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Home");
            return RedirectToAction("Login", "Account", new { returnUrl = destination });
        }
        var added = await wishlist.AddAsync(UserId, gameId);
        TempData["SuccessTitle"] = added ? "İstek listesi" : "Oyun bulunamadı";
        TempData["SuccessMessage"] = added
            ? "Oyun istek listende."
            : "Bu oyun yayında olmadığı için istek listene eklenemedi.";
        return RedirectToLocalOrIndex(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int gameId)
    {
        await wishlist.RemoveAsync(UserId, gameId);
        TempData["SuccessTitle"] = "İstek listesi";
        TempData["SuccessMessage"] = "Oyun istek listesinden kaldırıldı.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult RedirectToLocalOrIndex(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction(nameof(Index));
}

