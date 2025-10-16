
using AthleteConnect.Application.Interfaces;
using AthleteConnect.Application.Interfaces.SystemServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;


namespace AthleteConnect.Web.Areas.Identity.Pages.Account
{


    public class ResendVerificationModel : PageModel
    {
        private readonly IUserService _userService;

        public ResendVerificationModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [TempData]
        public string SuccessMessage { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
            // Initial page load
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _userService.ResendVerificationEmailAsync(Input.Email);
                SuccessMessage = "Verification email has been resent.";
                return RedirectToPage();
            }
            catch (System.Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
        }
    }
}
