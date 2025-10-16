using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.RegistrationHandlers;
using AthleteConnect.Application.Models.ResendHandlers;
using AthleteConnect.Infrastructure.Identity;
using AthleteConnect.Infrastructure.Services.System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AthleteConnect.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly CaptchaService _captchaService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;

        public AccountController(IUserService userService,
            CaptchaService captchaService,
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IConfiguration config)
        {
            _userService = userService;
            _captchaService = captchaService;
            _userManager = userManager;
            _emailSender = emailSender;
            _config = config;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var captchaValid = await _captchaService.VerifyTokenAsync(model.CaptchaToken, "register");
            if (!captchaValid)
            {
                ModelState.AddModelError(string.Empty, "CAPTCHA validation failed.");
                return View(model);
            }

            try
            {
                await _userService.RegisterAsync(model);
                TempData["SuccessMessage"] = "Registration successful. Please check your email.";
                return RedirectToAction("Register");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerifyEmail(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                TempData["ErrorMessage"] = "Verification token is missing.";
                return View();
            }

            var result = await _userService.VerifyEmailAsync(token);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
            return View();
        }
               
        [HttpGet]
        public IActionResult ResendVerification()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendVerification(string email)
        {
            try
            {
                var request = new ResendVerificationRequest { Email = email };
                var chain = ResendVerificationChainBuilder.Build(_userManager, _emailSender, _config);
                await chain.HandleAsync(request);

                TempData["SuccessMessage"] = "Verification email resent.";
                return RedirectToAction("ResendVerification");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

    }
}
