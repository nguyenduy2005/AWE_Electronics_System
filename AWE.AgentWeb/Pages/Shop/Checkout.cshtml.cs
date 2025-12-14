using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;
using System.Security.Claims;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Checkout page for placing orders.
    /// FR-04: Checkout and Payment
    /// Optimized with async operations.
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class CheckoutModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();
        private readonly CustomerBLL _customerBll = new CustomerBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public DataRow? Customer { get; set; }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string ShippingAddress { get; set; } = string.Empty;

        [BindProperty]
        public string Notes { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new List<string>();

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            if (CartItems == null || CartItems.Rows.Count == 0)
            {
                return RedirectToPage("/Shop/Cart");
            }

            Customer = _customerBll.GetCustomerById(customerId);
            if (Customer != null)
            {
                FullName = Customer["FullName"]?.ToString() ?? string.Empty;
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
                Phone = Customer["Phone"]?.ToString() ?? string.Empty;
                ShippingAddress = Customer["Address"]?.ToString() ?? string.Empty;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            if (CartItems == null || CartItems.Rows.Count == 0)
            {
                Message = "Gi? hàng tr?ng.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(ShippingAddress))
            {
                Message = "Vui l?ng ði?n ð?y ð? thông tin giao hàng.";
                return Page();
            }

            // Validate cart before checkout
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                Errors = validation.Errors;
                return Page();
            }

            // Store shipping info in TempData and redirect to payment selection
            TempData["ShippingAddress"] = ShippingAddress;
            TempData["Notes"] = Notes;
            TempData["CartTotal"] = CartTotal.ToString();

            return RedirectToPage("/Shop/Payment/Index");
        }
    }
}
