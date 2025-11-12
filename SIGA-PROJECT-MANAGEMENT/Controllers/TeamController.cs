using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class AddMemberRequest
    {
        public string UserId { get; set; }
        public string Role { get; set; }
        public int TeamId { get; set; }
    }
    public class TeamController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOrganization _organization;
        private readonly ITeam _team;
        private readonly ITeamMember _teammember;
        public TeamController(UserManager<ApplicationUser> userManager, IOrganization organization, ITeam team, ITeamMember teammember)
        {
            _userManager = userManager;
            _organization = organization;
            _team = team;
            _teammember = teammember;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            var dbusers = _userManager.Users.ToList(); // get all users
            var organizations = await _organization.GetOrganizationByUserrId(user.Id);

            var organizationSelectList = organizations
                .Select(o => new SelectListItem
                {
                    Value = o.Id.ToString(),
                    Text = o.OrganizationName
                })
                .ToList();
            var roles = new List<SelectListItem>
             {
                 new SelectListItem { Value = UserRoles.Admin.ToString(), Text = UserRoles.Admin.ToString() },
                 new SelectListItem { Value = UserRoles.Manager.ToString(), Text = UserRoles.Manager.ToString() },
                 new SelectListItem { Value = UserRoles.Developer.ToString(), Text = UserRoles.Developer.ToString() },
                 new SelectListItem { Value = UserRoles.Tester.ToString(), Text = UserRoles.Tester.ToString() },
                 new SelectListItem { Value = UserRoles.Client.ToString(), Text = UserRoles.Client.ToString() }
             };

            var users = new List<UserRoleSelection>();
            foreach (var dbus in dbusers)
            {
                var listitem = new UserRoleSelection
                {
                    RoleList = roles,
                    UserId = dbus.Id,
                    SelectedRole = null,
                    UserName = dbus.UserName,
                };
                users.Add(listitem);
            }

            TeamViewModel model = new TeamViewModel
            {

                OwnerId = user.Id,
                organizationlist = organizationSelectList,
                Users = users

            };

            return View(model);
        }

        [HttpPost]

        public async Task<IActionResult> Create(TeamViewModel model)
        {

            var user = await _userManager.GetUserAsync(User);
            model.OwnerId = user.Id;

            await _team.AddTeam(model);
            TempData["SuccessMessage"] = "Team Create Please Add The Members";
            return RedirectToAction("Index", "DashBoard");
        }
        public async Task<IActionResult> Details(int id)
        {
            Team team = await _team.GetTeamByID(id);
            ApplicationUser user = await _userManager.FindByIdAsync(team.OwnerID);
            team.Owner = user;

            var Roles = new List<SelectListItem>
             {
                 new SelectListItem { Value = UserRoles.Admin.ToString(), Text = UserRoles.Admin.ToString() },
                 new SelectListItem { Value = UserRoles.Manager.ToString(), Text = UserRoles.Manager.ToString() },
                 new SelectListItem { Value = UserRoles.Developer.ToString(), Text = UserRoles.Developer.ToString() },
                 new SelectListItem { Value = UserRoles.Tester.ToString(), Text = UserRoles.Tester.ToString() },
                 new SelectListItem { Value = UserRoles.Client.ToString(), Text = UserRoles.Client.ToString() }
             };
            List<TeamMember> members = await _teammember.GetTeamMembersByTeamId(team.Id);
            var dbusers = _userManager.Users.ToList();
            List<SelectListItem> userSelectList = dbusers.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = u.UserName
            }).ToList();
            var filteredUsers = userSelectList
                .Where(u => !members.Any(m => m.UserId == u.Value))
                .ToList();
            AddMemberViewModel model = new AddMemberViewModel
            {
                Id = team.Id,
                Owner = team.Owner,
                teamName = team.TeamName,
                TeamDescription = team.Description,
                Members = members,
                Projects = team.Projects,
                OrgId = team.OrgID,
                CreatedAt = team.CreatedAt,
                UpdatedAt = team.UpdatedAt,
                roles = Roles,
                Users = filteredUsers,
                Vicibility = team.Vicibility,
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Addmember([FromBody] AddMemberRequest useRoleobj)
        {

            try
            {

                string userId = useRoleobj?.UserId;
                string role = useRoleobj?.Role;
                int teamId = (int)useRoleobj?.TeamId;

                // Example validation
                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
                {
                    TempData["ErrorMessage"] = "Unable to Add!";
                    return BadRequest();
                }

                var result = await _team.AddMember(userId, role, teamId);


                TempData["SuccessMessage"] = "User Added!";
                return Ok();
            }
            catch (Exception ex)
            {
                // Handle errors gracefully
                TempData["ErrorMessage"] = ex.Message;
                return StatusCode(500);
            }

        }

        [HttpGet]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            await _team.DeleteTeam(id);
            TempData["SuccessMessage"] = "Team Deleted";
            return RedirectToAction("Index", "DashBoard");
        }

        //updateform
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var visibilities = new List<SelectListItem>
             {
                 new SelectListItem { Value = Vicibility.Public.ToString(), Text = Vicibility.Public.ToString() },
                 new SelectListItem { Value = Vicibility.Organization.ToString(), Text = Vicibility.Organization.ToString() },
                 new SelectListItem { Value = Vicibility.Private.ToString(), Text = Vicibility.Private.ToString() },
             };
            var user = await _userManager.GetUserAsync(User);
            var dbusers = _userManager.Users.ToList(); // get all users
            var organizations = await _organization.GetOrganizationByUserrId(user.Id);
            var organizationSelectList = organizations
                .Select(o => new SelectListItem
                {
                    Value = o.Id.ToString(),
                    Text = o.OrganizationName
                })
                .ToList();
            Team team = await _team.GetTeamByID(id);
            TeamViewModel model = new TeamViewModel
            {
                Id = team.Id
              ,
                TeamDescription = team.Description,
                TeamName = team.TeamName,
                vicibility = team.Vicibility,
                visibilities = visibilities,
                organizationlist = organizationSelectList
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(TeamViewModel info)
        {
            var result = await _team.UpdateTeam((int)info.Id, info);
            TempData["SuccessMessage"] = result;
            return RedirectToAction("Index", "DashBoard");
        }



    }
}