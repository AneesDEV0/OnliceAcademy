using Data.Constants;
using Data.DbContext;
using Data.Models.IdentityModels;
using Infrastructre.MvcResources;
using Infrastructre.Services.ApiServices.JwtService;
using Infrastructre.Services.EmailService;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Net;
using System.Text.Encodings.Web;
using WebApp.Filters;
using WebApp.ViewModel.Account;

namespace WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;
        private readonly IEmailSender _emailSender;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;



        public AccountController(SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IJwtService jwtService,
                RoleManager<ApplicationRole> roleManager,
            IEmailSender emailSender,
            ApplicationDbContext context,
            ILogger<AccountController> logger
            )
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _jwtService = jwtService;
            _emailSender = emailSender;
            _roleManager = roleManager;
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public async Task<IActionResult> SignUp(SignUpViewModel input)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validate model
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values  
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, errors });
                }

                // 2. Validate role exists
                if (!await _roleManager.RoleExistsAsync(input.AccountType))
                {
                    return Json(new
                    {
                        success = false,
                        errors = new[] { Global.InvalidAccountType }
                    });
                }

                // 3. Check if email already exists
                var existingUser = await _userManager.FindByEmailAsync(input.Email);
                if (existingUser != null)
                {
                    return Json(new { success = false, errors = new[] { Global.UserAlreadyExists } });
                }

                // 4. Create user
                var user = new ApplicationUser
                {
                    FullName = input.FullName?.Trim(),
                    UserName = input.Email?.Trim(),
                    Email = input.Email?.Trim(),
                    Gender = input.Gender,
                    IsActive = true,
                    IsDeleted = false,
                    DateCreated = DateTime.UtcNow,
                    EmailConfirmed = true,

                };
                // 5. Create user
                var result = await _userManager.CreateAsync(user, input.Password);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, errors = result.Errors.Select(e => e.Description).ToArray() });
                }

                // 6. Assign role
                var roleResult = await _userManager.AddToRoleAsync(user, input.AccountType);
                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, errors = new[] { "Failed to assign role" } });
                }

                // if the user is student or teacher, create profile
                if (input.AccountType == RoleNames.Student)
                {
                    _context.StudentProfiles.Add(new Data.Models.StudentProfile
                    {
                        ApplicationUserId = user.Id,
                    });
                }
                else if (input.AccountType == RoleNames.Teacher)
                {
                    _context.TeacherProfiles.Add(new Data.Models.TeacherProfile
                    {
                        ApplicationUserId = user.Id,
                        IsVerified = false,
                    });
                }
                else
                {
                    await transaction.RollbackAsync();
                    return Json(new
                    {
                        success = false,
                        errors = new[] { Global.Failed }
                    });

                }
                await _context.SaveChangesAsync();
                TempData["RegisteredEmail"] = user.Email;

                // 7. Send email
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var callbackUrl = Url.Action("ConfirmEmail", "Account",
                    new { userId = user.Id, token = token },
                    protocol: Request.Scheme);
                var subject = Global.ConfirmEmailSubject;
                var body = string.Format(Global.ConfirmationEmailBody,
                    HtmlEncoder.Default.Encode(callbackUrl));
                try
                {
                    await _emailSender.SendEmailAsync(
                        input.Email,
                        subject,
                        body);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send email to {Email}", input.Email);
                    await transaction.RollbackAsync();

                    return Json(new
                    {
                        success = false,
                        errors = new[] { Global.FalidSendEmail }
                    });
                }

                // Commit all changes
                await transaction.CommitAsync();

                return Json(new
                {
                    success = true,
                    message = "Registration successful. Please check your email."
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error during registration");

                return Json(new
                {
                    success = false,
                    errors = new[] { Global.Failed }
                });
            }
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

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel input)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors });
            }

            var email = input.Email?.Trim();
            ApplicationUser? user = null;

            if (!string.IsNullOrWhiteSpace(email))
            {
                user = await _userManager.FindByEmailAsync(email);
            }

            if (user == null || user.IsDeleted || !user.IsActive || !await _userManager.IsEmailConfirmedAsync(user))
            {
                return Json(new { success = false, errors = new[] { Global.EmailInvalid } });
            }

            try
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var callbackUrl = Url.Action("ResetPassword", "Account",
                    new { userId = user.Id, token },
                    protocol: Request.Scheme);

                var subject = Global.ResetPasswordEmailSubject;
                var body = string.Format(Global.ResetPasswordEmailBody,
                    HtmlEncoder.Default.Encode(callbackUrl));

                await _emailSender.SendEmailAsync(email!, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send reset password email to {Email}", email);
                return Json(new { success = false, errors = new[] { Global.FalidSendEmail } });
            }

            return Json(new { success = true, message = Global.ResetLinkSent });
        }

        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                TempData["ErrorMessage"] = Global.InvalidResetPasswordToken;
                return RedirectToAction(nameof(Login));
            }

            return View(new ResetPasswordViewModel
            {
                UserId = userId,
                Token = token
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AjaxOnly]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel input)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors });
            }

            var user = await _userManager.FindByIdAsync(input.UserId);

            if (user == null || user.IsDeleted || !user.IsActive)
            {
                return Json(new { success = false, errors = new[] { Global.InvalidResetPasswordToken } });
            }

            var resetResult = await _userManager.ResetPasswordAsync(user, input.Token, input.NewPassword);

            if (!resetResult.Succeeded)
            {
                var errors = resetResult.Errors.Select(e => e.Description).ToList();
                return Json(new { success = false, errors });
            }

            return Json(new
            {
                success = true,
                message = Global.PasswordResetSuccess,
                redirectUrl = Url.Action(nameof(Login))
            });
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

            //if (!await _userManager.IsEmailConfirmedAsync(user))
            //{
            //    return Json(new { success = false, errors = new[] { Global.EmailNotconfirmed } });
            //}

            var isAdmin = await _userManager.IsInRoleAsync(user, RoleNames.Admin);
            if (isAdmin)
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

            // get Role Name for the Currunt User
            var reoleName = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

            //HttpContext.Session.SetString("ApiToken", jwtToken.JwtToken);

            //Response.Cookies.Append("ApiAccessToken", jwtToken.JwtToken, new CookieOptions
            //{
            //    HttpOnly = false, // must be false to read in JS
            //    Secure = true, // Only over HTTPS
            //    SameSite = SameSiteMode.Lax,
            //    Expires = DateTimeOffset.UtcNow.AddMinutes(300)
            //});

            return Json(new { success = true, accessToken = jwtToken.JwtToken,roleName = reoleName, returnUrl = input.ReturnUrl });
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

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return View("ConfirmEmailFailed");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return View("ConfirmEmailSuccess");
            }

            return View("ConfirmEmailFailed");
        }

        [HttpGet]
        public IActionResult VerifyEmail(string email)
        {
            ViewBag.RegisteredEmail = email;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ResendVerificationEmail(string email)
        {
            ViewBag.RegisteredEmail = email;

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.ErrorMessage = Global.EmailInvalid;
                return View("VerifyEmail");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || user.IsDeleted || !user.IsActive)
            {
                ViewBag.ErrorMessage = Global.EmailInvalid;
                return View("VerifyEmail");
            }

            if (await _userManager.IsEmailConfirmedAsync(user))
            {
                ViewBag.ErrorMessage = Global.EmailAlreadyConfirmed;
                return View("VerifyEmail");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var callbackUrl = Url.Action("ConfirmEmail", "Account",
                new { userId = user.Id, token },
                protocol: Request.Scheme);

            var subject = Global.ConfirmEmailSubject;
            var body = string.Format(Global.ConfirmationEmailBody, HtmlEncoder.Default.Encode(callbackUrl));

            try
            {
                await _emailSender.SendEmailAsync(email, subject, body);
                ViewBag.Message = Global.VerificationEmailResent;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to resend confirmation email to {Email}", email);
                ViewBag.ErrorMessage = Global.FalidSendEmail;
            }

            return View("VerifyEmail");
        }
    }

}
