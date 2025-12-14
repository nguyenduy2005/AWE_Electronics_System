using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AWE.AgentWeb.Pages
{
    public class ProductEditModel : PageModel
    {
        public IActionResult OnGet(int? id)
        {
            return RedirectToPage("/Admin/ProductEdit", new { id });
        }

        public IActionResult OnPost()
        {
            return RedirectToPage("/Admin/Products");
        }
    }
}
