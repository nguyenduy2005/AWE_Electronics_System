using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AWE.AgentWeb.Pages
{
    public class OrderDetailsModel : PageModel
    {
        public IActionResult OnGet(int id)
        {
            return RedirectToPage("/Admin/OrderDetails", new { id });
        }
    }
}
