using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AWE.AgentWeb.Pages
{
    /// <summary>
    /// Redirect old Dashboard to Admin Dashboard.
    /// </summary>
    public class DashboardModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/Admin/Dashboard");
        }
    }
}
