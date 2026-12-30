using Microsoft.AspNetCore.Mvc;

namespace RUNE.Controllers
{
    public class NewsController : Controller
    {
        // Haberler denetleyicisinin GET işlemleri
        public ActionResult Index()
        {
            return View();
        }

    }
}


