using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    // No [Authorize] - allow anonymous access to view products
    public class ProductDetailModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();
        private readonly CartBLL _cartBll = new CartBLL();

        public DataRow? Product { get; set; }
        
        [BindProperty]
        public int Quantity { get; set; } = 1;

        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public IActionResult OnGet(int id)
        {
            Product = _productBll.GetProductById(id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Product = _productBll.GetProductById(id);
            if (Product == null)
            {
                return NotFound();
            }

            // Check if user is logged in as Customer
            if (!User.Identity?.IsAuthenticated == true || !User.IsInRole("Customer"))
            {
                TempData["ReturnUrl"] = $"/Shop/ProductDetail/{id}";
                return RedirectToPage("/Shop/CustomerLogin");
            }

            int customerId = GetCustomerId();
            if (customerId == 0)
            {
                return RedirectToPage("/Shop/CustomerLogin");
            }

            var result = _cartBll.AddToCart(customerId, id, Quantity);
            Message = result.Message ?? string.Empty;
            IsSuccess = result.Success;

            return Page();
        }
    }
}
