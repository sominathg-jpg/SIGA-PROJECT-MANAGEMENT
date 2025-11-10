using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{

    public class DashBoardController : Controller
    {
        private readonly IOrganization _organization;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashBoardController(UserManager<ApplicationUser> userManager, IOrganization organization)
        {
            _userManager = userManager;
            _organization = organization;
        }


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

        public async Task<IActionResult> Organization()
        {
            var user = await _userManager.GetUserAsync(User);
            List<Organization> oranizations = await _organization.GetOrganizationByUserrId(user.Id);

            return PartialView("_Organization", oranizations);
        }
    }
}
