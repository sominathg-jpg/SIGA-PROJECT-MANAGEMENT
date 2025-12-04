using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IFileUpload _file;
        private readonly ApplicationDbContext _context;

        public AccountController(
            RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IFileUpload file,
            ApplicationDbContext context)
        {
            _roleManager = roleManager;
            _signInManager = signInManager;
            _userManager = userManager;
            _file = file;
            _context = context;
        }

        // --------------------- REGISTER ---------------------
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields!";
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                TempData["ErrorMessage"] = "User already exists!";
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                UserType = model.userType.Value
            };

            // Create Identity User
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                TempData["ErrorMessage"] = "Registration Failed";
                return View(model);
            }

            // Create Role if not exists
            string role = model.userType == UserType.Organization ? "Organization" : "User";
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(user, role);

            // --------------------- ORGANIZATION CREATION ---------------------
            if (model.userType == UserType.Organization)
            {
                var org = new Organization
                {
                    OrganizationName = model.OrganizationName,
                    OwnerId = user.Id
                };

                _context.Organizations.Add(org);
                await _context.SaveChangesAsync();

                // Assign user to organization
                user.OrganizationId = org.Id;
                await _userManager.UpdateAsync(user);
            }

            TempData["SuccessMessage"] = "Registered Successfully!";
            return RedirectToAction("Login");
        }

        // --------------------- LOGIN ---------------------
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid login!";
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Invalid login attempt!";
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, model.Password, false, false);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Invalid login attempt!";
                return View(model);
            }

            // --------------------- LOGIN REDIRECTION ---------------------
            return await RedirectAfterLogin(user);
        }

        private async Task<IActionResult> RedirectAfterLogin(ApplicationUser user)
        {
            // Organization Login
            if (user.UserType == UserType.Organization)
            {
                var org = await _context.Organizations.FirstOrDefaultAsync(o => o.Id == user.OrganizationId);

                if (org == null)
                    return RedirectToAction("Error", "Home");

                // Check subscription
                if (org.SubscriptionExpires == null || org.SubscriptionExpires < DateTime.UtcNow)
                    return RedirectToAction("Subscription", "Organization");

                return RedirectToAction("Index", "DashBoard");
            }

            // Normal User Login
            return RedirectToAction("Index", "Dashboard");
        }

        // --------------------- LOGOUT ---------------------
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["InfoMessage"] = "Logged out successfully.";
            return RedirectToAction("Login");
        }

        // --------------------- UPDATE PROFILE ---------------------
        public async Task<IActionResult> UpdateProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            var model = new RegisterViewModel
            {
                Name = user.UserName,
                ProfilePic = user.ProfilePic,
                Description = user.Description,
                MobileNo = user.MobileNo,
                Email = user.Email
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            // Profile Pic Update
            if (model.File != null)
            {
                string filePath = await _file.UploadFileAsync(model.File);
                model.ProfilePic = filePath;
            }

            // Update fields
            user.UserName = model.Name ?? user.UserName;
            user.Description = model.Description ?? user.Description;
            user.MobileNo = model.MobileNo ?? user.MobileNo;
            user.Email = model.Email ?? user.Email;
            user.ProfilePic = model.ProfilePic ?? user.ProfilePic;

            // Password Update
            if (!string.IsNullOrEmpty(model.Password) &&
                !string.IsNullOrEmpty(model.NewPassword) &&
                model.NewPassword == model.ConfirmPassword)
            {
                var passwordCheck = await _userManager.CheckPasswordAsync(user, model.Password);
                if (!passwordCheck)
                {
                    ModelState.AddModelError("", "Current password incorrect.");
                    return View(model);
                }

                var passResult = await _userManager.ChangePasswordAsync(user, model.Password, model.NewPassword);
                if (!passResult.Succeeded)
                {
                    foreach (var err in passResult.Errors)
                        ModelState.AddModelError("", err.Description);

                    return View(model);
                }
            }

            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = "Profile updated!";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
