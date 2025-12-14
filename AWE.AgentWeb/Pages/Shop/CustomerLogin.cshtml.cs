using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using AWE.BLL;
using AWE.AgentWeb.Services;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Customer login page.
    /// FR-01: Customer Login
    /// </summary>
    public class CustomerLoginModel : PageModel
    {
        private readonly LoginAttemptService _loginAttemptService;

        [BindProperty]
        public string Email { get; set; } = string.Empty;
        
        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public int RemainingAttempts { get; set; } = 5;
        public bool IsLockedOut { get; set; }
        public int LockoutMinutes { get; set; }

        private readonly CustomerBLL _customerBll = new CustomerBLL();

        public CustomerLoginModel(LoginAttemptService loginAttemptService)
        {
            _loginAttemptService = loginAttemptService;
        }

        public void OnGet()
        {
            if (TempData["SuccessMessage"] != null)
            {
                SuccessMessage = TempData["SuccessMessage"]?.ToString() ?? string.Empty;
            }

            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            IsLockedOut = _loginAttemptService.IsLockedOut(clientIp);
            RemainingAttempts = _loginAttemptService.GetRemainingAttempts(clientIp);
            LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (_loginAttemptService.IsLockedOut(clientIp))
            {
                IsLockedOut = true;
                LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
                ErrorMessage = $"Account temporarily locked. Please try again in {LockoutMinutes} minutes.";
                return Page();
            }

            var result = _customerBll.Login(Email, Password);
            if (!result.Success)
            {
                _loginAttemptService.RecordFailedAttempt(clientIp);
                RemainingAttempts = _loginAttemptService.GetRemainingAttempts(clientIp);
                
                if (RemainingAttempts == 0)
                {
                    IsLockedOut = true;
                    LockoutMinutes = _loginAttemptService.GetLockoutMinutes();
                    ErrorMessage = $"Account temporarily locked. Please try again in {LockoutMinutes} minutes.";
                }
                else
                {
                    ErrorMessage = $"{result.Message} {RemainingAttempts} attempts remaining.";
                }
                return Page();
            }

            _loginAttemptService.ClearAttempts(clientIp);

            var customer = _customerBll.GetCustomerByEmail(Email);
            string fullName = customer?["FullName"]?.ToString() ?? Email;
            int customerId = customer != null ? Convert.ToInt32(customer["Id"]) : 0;

            // Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Email, Email ?? string.Empty),
                new Claim(ClaimTypes.Role, "Customer"),
                new Claim("CustomerId", customerId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToPage("/Shop/Index");
        }
    }
}
