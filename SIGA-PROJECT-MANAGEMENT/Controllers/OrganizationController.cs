using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

        // user is come first time and then don't want to create organization then this will navigate Dashboard directly instated of creating a organization

        public async Task<IActionResult> Skip()
        {
            // RETURN ON THE DASHBORAD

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
                    OwnerID = user.Id,
                    Owner = user
                };
                try
                {
                    var result = await _organization.CreateOrganization(org);
                }
                catch (Exception e)
                {
                    TempData["Error"] = e.Message.ToString();
                    return RedirectToAction("Index", model);
                }
                TempData["Success"] = "Organization Created Successfully!";
                return RedirectToAction("Index", "Dashboard");
            }
            TempData["Error"] = "Provide a all the fields";
            return RedirectToAction("Index", model);
        }
    }
}
