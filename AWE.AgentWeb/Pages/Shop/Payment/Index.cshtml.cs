using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop.Payment
{
    /// <summary>
    /// Trang ch?n phýõng th?c thanh toán.
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class IndexModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly PaymentBLL _paymentBll = new PaymentBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public List<(PaymentMethod Method, string Name, string Description, string Icon)> PaymentMethods { get; set; } = new();

        [BindProperty]
        public PaymentMethod SelectedMethod { get; set; } = PaymentMethod.CashOnDelivery;

        [BindProperty]
        public string ShippingAddress { get; set; } = string.Empty;

        [BindProperty]
        public string Notes { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public bool IsError { get; set; }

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

            PaymentMethods = _paymentBll.GetPaymentMethods();

            // Get shipping address from session or customer profile
            if (TempData["ShippingAddress"] != null)
            {
                ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
                TempData.Keep("ShippingAddress");
            }

            if (TempData["Notes"] != null)
            {
                Notes = TempData["Notes"]?.ToString() ?? string.Empty;
                TempData.Keep("Notes");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);
            PaymentMethods = _paymentBll.GetPaymentMethods();

            if (CartItems == null || CartItems.Rows.Count == 0)
            {
                return RedirectToPage("/Shop/Cart");
            }

            if (string.IsNullOrWhiteSpace(ShippingAddress))
            {
                Message = "Vui l?ng nh?p ð?a ch? giao hàng.";
                IsError = true;
                return Page();
            }

            // Validate cart
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                IsError = true;
                return Page();
            }

            // Store shipping info in TempData for payment pages
            TempData["ShippingAddress"] = ShippingAddress;
            TempData["Notes"] = Notes;
            TempData["CartTotal"] = CartTotal.ToString();

            // Redirect based on payment method
            return SelectedMethod switch
            {
                PaymentMethod.CashOnDelivery => RedirectToPage("/Shop/Payment/CashOnDelivery"),
                PaymentMethod.BankTransfer => RedirectToPage("/Shop/Payment/BankTransfer"),
                PaymentMethod.Momo => RedirectToPage("/Shop/Payment/Momo"),
                PaymentMethod.PayPal => RedirectToPage("/Shop/Payment/PayPal"),
                _ => RedirectToPage("/Shop/Payment/CashOnDelivery")
            };
        }
    }
}
