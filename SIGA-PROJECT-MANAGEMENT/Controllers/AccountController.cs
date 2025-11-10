using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.ViewModels;

namespace SIGA_PROJECT_MANAGEMENT.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _signInManager = signInManager;
            _userManager = userManager;
        }


        // register form
        public IActionResult Register()
        {
            return View();
        }
        // register form
        public IActionResult Login()
        {
            return View();
        }


        // backend controller for the register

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
                // ✅ Ensure role exists
                if (!await _roleManager.RoleExistsAsync(model.Role))
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));

                // ✅ Assign role to user
                await _userManager.AddToRoleAsync(user, model.Role);

                // ✅ Sign in user
                //await _signInManager.SignInAsync(user, isPersistent: false);

                TempData["SuccessMessage"] = "Successfully registered!";
                return RedirectToAction("Login", "Account");
            }
            // ❌ Handle validation errors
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
    }
}

