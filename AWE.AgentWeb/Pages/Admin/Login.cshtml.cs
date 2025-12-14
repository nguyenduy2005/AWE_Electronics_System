using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AWE.BLL;
using AWE.AgentWeb.Services;

namespace AWE.AgentWeb.Pages.Admin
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
            // Redirect if already logged in as Agent
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Agent"))
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            IsLockedOut = _loginAttemptService.IsLockedOut($"admin_{clientIp}");
            RemainingAttempts = _loginAttemptService.GetRemainingAttempts($"admin_{clientIp}");
            LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var lockKey = $"admin_{clientIp}";

            if (_loginAttemptService.IsLockedOut(lockKey))
            {
                IsLockedOut = true;
                LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
                ErrorMessage = $"Tài kho?n b? khóa t?m th?i. Vui l?ng th? l?i sau {LockoutMinutes} phút.";
                return Page();
            }

            bool ok = _userBll.ValidateLogin(Username, Password);
            if (!ok)
            {
                _loginAttemptService.RecordFailedAttempt(lockKey);
                RemainingAttempts = _loginAttemptService.GetRemainingAttempts(lockKey);
                
                if (RemainingAttempts == 0)
                {
                    IsLockedOut = true;
                    LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
                    ErrorMessage = $"Tài kho?n b? khóa t?m th?i. Vui l?ng th? l?i sau {LockoutMinutes} phút.";
                }
                else
                {
                    ErrorMessage = $"Tên ðãng nh?p ho?c m?t kh?u không ðúng. C?n {RemainingAttempts} l?n th?.";
                }
                return Page();
            }

            _loginAttemptService.ClearAttempts(lockKey);

            var claims = new List<Claim> 
            { 
                new Claim(ClaimTypes.Name, Username ?? string.Empty),
                new Claim(ClaimTypes.Role, "Agent")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToPage("/Admin/Dashboard");
        }
    }
}
