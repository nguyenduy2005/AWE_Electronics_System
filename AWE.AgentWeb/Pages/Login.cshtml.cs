using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AWE.BLL;
using AWE.AgentWeb.Services;

namespace AWE.AgentWeb.Pages
{
    public class LoginModel : PageModel
    {
        private readonly LoginAttemptService _loginAttemptService;

        [BindProperty]
        public string Username { get; set; } = string.Empty;
        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public int RemainingAttempts { get; set; } = 5;
        public bool IsLockedOut { get; set; }
        public int LockoutMinutes { get; set; }

        private readonly UserBLL _userBll = new UserBLL();

        public LoginModel(LoginAttemptService loginAttemptService)
        {
            _loginAttemptService = loginAttemptService;
        }

        public IActionResult OnGet()
        {
            // Redirect to Admin portal login
            return RedirectToPage("/Admin/Login");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Redirect POST to Admin login as well
            return RedirectToPage("/Admin/Login");
        }
    }
}
