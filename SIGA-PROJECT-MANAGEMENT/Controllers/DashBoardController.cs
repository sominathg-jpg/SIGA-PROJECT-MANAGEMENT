using Microsoft.AspNetCore.Mvc;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Project()
        {
            return PartialView("_Project");
        }

        public IActionResult Team()
        {
            return PartialView("_Team");
        }

        public IActionResult Profile()
        {
            return PartialView("_Profile");
        }

        public IActionResult Organization()
        {
            return PartialView("_Organization");
        }
    }
}
