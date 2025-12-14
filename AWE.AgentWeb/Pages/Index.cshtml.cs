using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace AWE.AgentWeb.Pages
{
    /// <summary>
    /// Landing page - public access
    /// </summary>
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Redirect logged-in users to appropriate pages
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Customer"))
                {
                    return RedirectToPage("/Shop/Index");
                }
                else if (User.IsInRole("Agent") || User.IsInRole("Staff"))
                {
                    return RedirectToPage("/Admin/Dashboard");
                }
            }
            return Page();
        }
    }
}
