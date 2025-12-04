using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
        public AccountController(RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, IFileUpload file)
        {
            _roleManager = roleManager;
            _signInManager = signInManager;
            _userManager = userManager;
            _file = file;
        }
        // register form
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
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
                UserName = model.Name,

                Email = model.Email
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (model.Role == string.Empty || model.Role == null)
                {
                    model.Role = "User";
                }

                if (!await _roleManager.RoleExistsAsync(model.Role))
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));
                await _userManager.AddToRoleAsync(user, model.Role);
                TempData["SuccessMessage"] = "Successfully registered!";
                return RedirectToAction("Login", "Account");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
                TempData["ErrorMessage"] = $"{error.Description}";
                return View(model);
            }
            TempData["ErrorMessage"] = "Registration failed. Please check your input.";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Invalid login attempt!";
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, false, false);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Login successful!";
                var userdb = await _userManager.FindByEmailAsync(model.Email);
                if (userdb.IsFirstLogin == false)
                {
                    userdb.IsFirstLogin = true;
                    await _userManager.UpdateAsync(userdb);
                    var user2 = await _userManager.FindByEmailAsync(model.Email);
                    return RedirectToAction("Index", "Organization");
                }
                return RedirectToAction("Index", "Dashboard");
            }

            TempData["ErrorMessage"] = "Invalid login attempt!";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["InfoMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> ForgetPassword()
        {

            return View();
        }

        // update profile page
        public async Task<IActionResult> UpdateProfile()
        {

            var user = await _userManager.GetUserAsync(User);
            RegisterViewModel model = new RegisterViewModel
            {
                Name = user.UserName,
                ProfilePic = user.ProfilePic,
                Description = user.Description,
                MobileNo = user.MobileNo,
                Email = user.Email,

            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Upload file if provided
            if (model.File != null)
            {
                string filePath = await _file.UploadFileAsync(model.File);
                model.ProfilePic = filePath;
            }

            // Get current user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Update profile fields
            user.UserName = model.Name ?? user.UserName;
            user.Description = model.Description ?? user.Description;
            user.MobileNo = model.MobileNo ?? user.MobileNo;
            user.Email = model.Email ?? user.Email;
            user.ProfilePic = model.ProfilePic ?? user.ProfilePic;

            // Update password if provided
            if (!string.IsNullOrWhiteSpace(model.Password) &&
                !string.IsNullOrWhiteSpace(model.NewPassword) &&
                !string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                if (model.NewPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError("", "New password and confirm password do not match.");
                    return View(model);
                }

                var passwordCheck = await _userManager.CheckPasswordAsync(user, model.Password);
                if (!passwordCheck)
                {
                    ModelState.AddModelError("", "Current password is incorrect.");
                    return View(model);
                }

                var passwordChangeResult = await _userManager.ChangePasswordAsync(user, model.Password, model.NewPassword);
                if (!passwordChangeResult.Succeeded)
                {
                    foreach (var error in passwordChangeResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }

            // Save user updates
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("Index", "DashBoard"); // Redirect to profile page
        }
    }
}

