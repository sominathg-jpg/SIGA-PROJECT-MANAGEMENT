using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IOrganization? _organization;
        private readonly ITeam? _team;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProject _project;
        private readonly ITeamMember _teamMember;
        public ProjectController(IOrganization? organization, ITeam? team, UserManager<ApplicationUser> userManager, IProject project, ITeamMember teamMember)
        {
            _organization = organization;
            _team = team;
            _userManager = userManager;
            _project = project;
            _teamMember = teamMember;
        }


        // form for adding project
        [HttpGet]
        public async Task<IActionResult> AddProject()
        {

            List<Organization> orglist = await _organization.GetOrganizations();
            var organizationSelectList = orglist
             .Select(o => new SelectListItem
             {
                 Value = o.Id.ToString(),
                 Text = o.OrganizationName
             })
             .ToList();
            List<Team> teams = await _team.GetTeams();
            var teamSelectList = teams.Select(
                team => new SelectListItem
                {
                    Value = team.Id.ToString(),
                    Text = team.TeamName.ToString()
                }
                ).ToList();
            var statuslistitems = new List<SelectListItem>
             {
                 new SelectListItem { Value = ProcessStatus.Active.ToString(), Text = ProcessStatus.Active.ToString() },
                 new SelectListItem { Value = ProcessStatus.OnHold .ToString(), Text = ProcessStatus.OnHold.ToString() },
                 new SelectListItem { Value = ProcessStatus.Pending .ToString(), Text = ProcessStatus.Pending.ToString() },
             };
            var user = await _userManager.GetUserAsync(User);
            ProjectViewModel model = new ViewModels.ProjectViewModel
            {
                OwnerID = user.Id,
                statulist = statuslistitems,
                teamList = teamSelectList,
                orgnizationslist = organizationSelectList
            };
            return View(model);
        }

        // backend route for adding a project

        [HttpPost]
        public async Task<IActionResult> AddProject(ProjectViewModel model)
        {
            string message = await _project.AddProject(model);
            TempData["SuccessMessage"] = message;
            return RedirectToAction("Index", "Dashboard");
        }

        // dashboard update form 
        [HttpGet]
        public async Task<IActionResult> UpdateProject(int id)
        {
            List<Organization> orglist = await _organization.GetOrganizations();
            var organizationSelectList = orglist.Select(o => new SelectListItem
            {
                Value = o.Id.ToString(),
                Text = o.OrganizationName
            }).ToList();
            List<Team> teams = await _team.GetTeams();
            var teamSelectList = teams.Select(
                team => new SelectListItem
                {
                    Value = team.Id.ToString(),
                    Text = team.TeamName.ToString()
                }
                ).ToList();
            var statuslistitems = new List<SelectListItem>
             {
                 new SelectListItem { Value = ProcessStatus.Active.ToString(), Text = ProcessStatus.Active.ToString() },
                 new SelectListItem { Value = ProcessStatus.OnHold .ToString(), Text = ProcessStatus.OnHold.ToString() },
                 new SelectListItem { Value = ProcessStatus.Pending .ToString(), Text = ProcessStatus.Pending.ToString() },
             };
            Project project = await _project.GetProjectById(id);
            ProjectViewModel model = new ProjectViewModel
            {
                ProjectTitle = project.ProjectTitle,
                Description = project.Description,
                StartedAt = project.StartedAt,
                EndingAt = project.EndingAt,
                ProcessStatu = project.ProcessStatus,
                OwnerID = project.OwnerID,
                OrgID = project.OrgID,
                TeamID = project.TeamID,
                orgnizationslist = organizationSelectList,
                statulist = statuslistitems,
                teamList = teamSelectList,
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProject(int id, ProjectViewModel model)
        {
            string message = await _project.UpdateProject(id, model);
            TempData["SuccessMessage"] = message;
            return RedirectToAction("Index", "Dashboard");
        }

        // details page
        [HttpGet]

        public async Task<IActionResult> ProjectDetails(int id)
        {

            Project project = await _project.GetProjectById(id);

            List<TeamMember> members = await _teamMember.GetTeamMembersByTeamId(project.TeamID);

            ProjectViewModel model = new ProjectViewModel();
            model.ProjectTitle = project.ProjectTitle;
            model.Description = project.Description;
            model.StartedAt = project.StartedAt;
            model.EndingAt = project.EndingAt;
            model.ProcessStatu = project.ProcessStatus;
            model.OwnerID = project.OwnerID;
            model.OrgID = project.OrgID;
            model.TeamID = project.TeamID;
            model.ProjectId = project.Id;
            foreach (var item in members)
            {
                var user = await _userManager.FindByIdAsync(item.UserId);
                if (user != null)
                {
                    model.members.Add(new Member
                    {
                        UserId = item.UserId,
                        FullName = user.UserName,
                        Role = item.Role.ToString()
                    });
                }

            }

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> ProjectDelete(int id)
        {
            await _project.DeleteProject(id);
            var user = await _userManager.GetUserAsync(User);
            List<Project> projects = await _project.GetProjectByUserID(user.Id);
            foreach (var item in projects)
            {
                item.ProjectOwner = await _userManager.FindByIdAsync(item.OwnerID);
            }
            return PartialView("~/View/DashBoard/_Project", projects);

        }


    }
}
