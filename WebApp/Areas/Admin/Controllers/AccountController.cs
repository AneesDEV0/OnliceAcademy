using Azure.Core;
using Data.Models.IdentityModels;
using Infrastructre.MvcResources;
using Infrastructre.Services.ApiServices.JwtService;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApp.Areas.Admin.ViewModel;
using WebApp.Filters;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;

        public AccountController(SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IJwtService jwtService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public async Task<IActionResult> Login(LoginViewModel input)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage)
                                              .ToList();

                return Json(new { success = false, errors });
            }

            var user = await _userManager.FindByNameAsync(input.UserName);
            if (user == null || !user.IsActive || user.IsDeleted)
            {
                return Json(new { success = false, errors = new[] { Global.InvalidLogin } });
            }

            var isStudent = await _userManager.IsInRoleAsync(user, "Student");
            if (isStudent)
            {
                return Json(new { success = false, errors = new[] { Global.InvalidLogin } });
            }
            var isTeatcher = await _userManager.IsInRoleAsync(user, "Teacher");
            if (isTeatcher)
            {
                return Json(new { success = false, errors = new[] { Global.InvalidLogin } });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, input.Password, false);
            if (!result.Succeeded)
            {
                return Json(new { success = false, errors = new[] { Global.InvalidLogin } });
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            // Re-fetch user to get updated security stamp
            user = await _userManager.FindByIdAsync(user.Id.ToString());

            var jwtToken = await _jwtService.GenerateAccessToken(user, 720); // 12 hours

            //HttpContext.Session.SetString("ApiToken", jwtToken.JwtToken);

            //Response.Cookies.Append("ApiAccessToken", jwtToken.JwtToken, new CookieOptions
            //{
            //    HttpOnly = false, // must be false to read in JS
            //    Secure = true, // Only over HTTPS
            //    SameSite = SameSiteMode.Lax,
            //    Expires = DateTimeOffset.UtcNow.AddMinutes(300)
            //});

            return Json(new { success = true, accessToken = jwtToken.JwtToken, returnUrl = input.ReturnUrl });
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public IActionResult NotFoundPage() => View();

    }

}
