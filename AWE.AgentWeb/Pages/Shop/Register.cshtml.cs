using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWE.BLL;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Customer registration page.
    /// FR-01: Customer Registration
    /// </summary>
    public class RegisterModel : PageModel
    {
        private readonly CustomerBLL _customerBll = new CustomerBLL();

        [BindProperty]
        public string Email { get; set; } = string.Empty;
        
        [BindProperty]
        public string Password { get; set; } = string.Empty;
        
        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;
        
        [BindProperty]
        public string FullName { get; set; } = string.Empty;
        
        [BindProperty]
        public string Phone { get; set; } = string.Empty;
        
        [BindProperty]
        public string Address { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match.";
                return Page();
            }

            var result = _customerBll.RegisterCustomer(Email, Password, ConfirmPassword, FullName, Phone, Address);
            if (!result.Success)
            {
                ErrorMessage = result.Message ?? "Registration failed.";
                return Page();
            }

            TempData["SuccessMessage"] = "Registration successful! Please login.";
            return RedirectToPage("/Shop/CustomerLogin");
        }
    }
}
