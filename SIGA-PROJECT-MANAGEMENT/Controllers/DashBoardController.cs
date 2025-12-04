using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.Repositories.Services;
using SIGA_PROJECT_MANAGEMENT.ViewModels;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{

    [Authorize]
    public class DashBoardController : Controller
    {
        private readonly IOrganization _organization;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITeam _team;
        private readonly IProject _project;
        public DashBoardController(UserManager<ApplicationUser> userManager, IOrganization organization, ITeam team, IProject project)
        {
            _userManager = userManager;
            _organization = organization;
            _team = team;
            _project = project;
        }
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var org =await _organization.GetOrganizationByUserrId(userId);

            ViewBag.SubscriptionPlan = org[0]?.SubscriptionPlan ?? "Starter";
            return View();
        }
        // return the project that are available in the db
        public async Task<IActionResult> Project()
        {
            var user = await _userManager.GetUserAsync(User);
            List<Project> projects = await _project.GetProjectByUserID(user.Id);
            foreach (var item in projects)
            {
                item.ProjectOwner = await _userManager.FindByIdAsync(item.OwnerID);
            }
            return PartialView("_Project", projects);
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
        public async Task<IActionResult> Pannel()
        {
            var user = await _userManager.GetUserAsync(User);

            var projects = await _project.GetProjectByUserID(user.Id);


            var projects2 = projects.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.ProjectTitle
            }).ToList();

            PannelViewModel model = new PannelViewModel
            {
                projectlist = projects2,
            };

            return PartialView("_Pannel", model);
        }

        public async Task<IActionResult> Organization()
        {
            var user = await _userManager.GetUserAsync(User);
            List<Organization> oranizations = await _organization.GetOrganizationByUserrId(user.Id);

            return PartialView("_Organization", oranizations);
        }

    }
}
