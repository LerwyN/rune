using Microsoft.AspNetCore.Mvc;

namespace RUNE.Controllers;

public class NotificationsController : Controller
{
    [HttpGet]
    public IActionResult Index() => View("~/Views/Shared/Notifications.cshtml");
}
