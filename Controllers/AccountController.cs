using GymSystem.Entities.Identity;
using GymSystem.MailHelpers;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailService mailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,
            IMailService mailService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailService = mailService;
        }
        #region Login
        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);
            var user = await userManager.FindByEmailAsync(login.Email);
            if (user is not null)
            {
                var result = await signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if(result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked , Try Again Later...");
                    return View(login);
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
            return View(login);

        }
        #endregion

        #region LogOut
        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region Access Denied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        #endregion

        #region Forget Password
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if(user is not  null)
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action(
                    action: "ResetPassword",
                    controller: "Account",
                    values: new { email = model.Email, token = token },
                    protocol: Request.Scheme,
                    host: Request.Host.Value
                );
                await mailService.SendEmailAsync(new MailHelpers.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Email",
                    Body = EmailTempelates.ResetPassword(user.FirstName, resetLink)
                });
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string email ,string token)
        {
            if (email is null || token is null) return BadRequest();

            return View(new ResetPasswordViewModel() { Email = email, Token = token });

        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction(nameof(Login));
            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if(result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed Successfully";
                return RedirectToAction(nameof(Login));
            }
            foreach (var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            return View(model);
        }
        
        #endregion

        }
}
