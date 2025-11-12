using Microsoft.AspNetCore.Mvc;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class ProjectController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
