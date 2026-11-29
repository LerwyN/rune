using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RUNE.Controllers;

[Authorize]
public class WishlistController : Controller
{
    public IActionResult Index() => View();
}


