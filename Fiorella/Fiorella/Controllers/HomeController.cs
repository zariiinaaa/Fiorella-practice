using Microsoft.AspNetCore.Mvc;


namespace Fiorella.Controllers
{
    public class HomeController : Controller
    {

        public async Task<IActionResult> Index()
        {
            return View();
        }

    }
}
