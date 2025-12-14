using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AWE.AgentWeb.Pages
{
    public class OrdersModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/Admin/Orders");
        }
    }
}
