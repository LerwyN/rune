using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RUNE.Services;

namespace RUNE.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cart;
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public CartController(ICartService cart) => _cart = cart;

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _cart.GetItemsAsync(UserId));

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var items = await _cart.GetItemsAsync(UserId);
            return items.Count == 0 ? RedirectToAction(nameof(Index)) : View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int gameId, int? purchaseOptionId)
        {
            await _cart.AddAsync(UserId, gameId, purchaseOptionId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int gameId, int? purchaseOptionId)
        {
            await _cart.RemoveAsync(UserId, gameId, purchaseOptionId);
            return RedirectToAction(nameof(Index));
        }
    }
}

