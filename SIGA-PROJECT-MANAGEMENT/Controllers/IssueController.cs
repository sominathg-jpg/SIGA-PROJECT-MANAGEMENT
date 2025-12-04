using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class IssueController : Controller
    {


        // for create for for the  the data population is remain
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Issue issue)
        {
            return View();
        }
    }
}
