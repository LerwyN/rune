using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.ViewComponents;

public sealed class WishlistCountViewComponent(IWishlistService wishlist) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var count = string.IsNullOrWhiteSpace(userId) ? 0 : await wishlist.GetCountAsync(userId);
        return View(count);
    }
}
