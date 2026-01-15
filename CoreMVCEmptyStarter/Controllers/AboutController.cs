using Microsoft.AspNetCore.Mvc;

namespace CoreMVCEmptyStarter.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "About";
            return View();
        }

        public IActionResult Team()
        {
            ViewData["Title"] = "Team";
            return View();
        }
    }
}
