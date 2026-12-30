using Microsoft.AspNetCore.Mvc;

namespace RUNE.Controllers
{
    public class CommunityController : Controller
    {
        // Topluluk denetleyicisinin GET işlemleri
        public ActionResult Index()
        {
            return View();
        }

    }
}


