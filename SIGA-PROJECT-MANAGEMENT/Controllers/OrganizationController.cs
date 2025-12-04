using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    [Authorize]
    public class OrganizationController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileUpload _file;
        private readonly IOrganization _organization;

        public OrganizationController(UserManager<ApplicationUser> userManager, IFileUpload file, IOrganization _organization)
        {
            _userManager = userManager;
            _file = file;
            this._organization = _organization;
        }


        //create a form for the organozation
        public IActionResult Index()
        {
            return View();
        }



        public async Task<IActionResult> Skip()
        {
            var user = await _userManager.GetUserAsync(User);
            var userdb = await _userManager.FindByEmailAsync(user.Email);
            if (userdb.IsFirstLogin == false)
            {
                userdb.IsFirstLogin = true;
                await _userManager.UpdateAsync(userdb);
                var user2 = await _userManager.FindByEmailAsync(user.Email);
            }
            return RedirectToAction("Index", "Dashboard");
        }

        public async Task<ActionResult> Create(OrganizationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var filePath = await _file.UploadFileAsync(model.File);
                var user = await _userManager.GetUserAsync(User);
                Organization org = new Organization
                {
                    OrganizationName = model.OrganizationName,
                    Description = model.Description,
                    ProfilePic = filePath,
                    OwnerId = user.Id,
                    Owner = user
                };
                try
                {
                    var result = await _organization.CreateOrganization(org);
                }
                catch (Exception e)
                {
                    TempData["ErrorMessage"] = e.Message.ToString();
                    return RedirectToAction("Index", model);
                }
                TempData["SuccessMessage"] = "Organization Created Successfully!";
                return RedirectToAction("Index", "Dashboard");
            }
            TempData["ErrorMessage"] = "Provide a all the fields";
            return RedirectToAction("Index", model);
        }
        public async Task<ActionResult> Details(int id)
        {
            Organization organization = await _organization.GetOrganizationById(id);
            organization.Owner = await _userManager.FindByIdAsync(organization.OwnerId);
            return View(organization);
        }
        // update Form
        public async Task<ActionResult> Update(int id)
        {

            Organization organization = await _organization.GetOrganizationById(id);

            OrganizationViewModel model = new OrganizationViewModel
            {
                File = null,
                FilePath = organization.ProfilePic
                ,
                Description = organization.Description,
                OrganizationName = organization.OrganizationName,
                Id = organization.Id
            };

            return View(model);

        }

        [HttpPost]
        public async Task<ActionResult> Update(OrganizationViewModel model)
        {
            if (model.File != null)
            {
                var filePath = await _file.UploadFileAsync(model.File);
                model.FilePath = filePath;
            }
            string message = await _organization.UpdateOrganization((int)model.Id, model);
            TempData["SuccessMessage"] = message;
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {

            string result = await _organization.DeleteOrganization(id);
            TempData["SuccessMessage"] = result;
            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult Subscription()
        {
            return View(); 
        }
    }
}
