using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{

    [Authorize]
    public class DashBoardController : Controller
    {
        private readonly IOrganization _organization;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITeam _team;
        public DashBoardController(UserManager<ApplicationUser> userManager, IOrganization organization, ITeam team)
        {
            _userManager = userManager;
            _organization = organization;
            _team = team;
        }


        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Project()
        {
            return PartialView("_Project");
        }

        public async Task<IActionResult> Team()
        {
            var user = await _userManager.GetUserAsync(User);
            List<Team> teams = await _team.SelectTeamsByUserId(user.Id);
            var dbusers = _userManager.Users.ToList();

            var model = new ShareContent
            {
                users = dbusers,
                Teams = teams
            };
            return PartialView("_Team", model);
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            return PartialView("_Profile", user);
        }

        public async Task<IActionResult> Organization()
        {
            var user = await _userManager.GetUserAsync(User);
            List<Organization> oranizations = await _organization.GetOrganizationByUserrId(user.Id);

            return PartialView("_Organization", oranizations);
        }
    }
}
