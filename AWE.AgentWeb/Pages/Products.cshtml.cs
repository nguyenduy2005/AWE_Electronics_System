using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AWE.AgentWeb.Pages
{
    /// <summary>
    /// Redirect old Products page to Admin Products.
    /// </summary>
    public class ProductsModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/Admin/Products");
        }

        public IActionResult OnPostDelete(int id)
        {
            return RedirectToPage("/Admin/Products");
        }
    }
}
