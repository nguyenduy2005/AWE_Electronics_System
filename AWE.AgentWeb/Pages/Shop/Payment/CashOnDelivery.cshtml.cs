using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop.Payment
{
    /// <summary>
    /// Trang thanh toán khi nh?n hàng (COD).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class CashOnDeliveryModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();
        private readonly CustomerBLL _customerBll = new CustomerBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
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

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            TempData.Keep();

            if (string.IsNullOrEmpty(ShippingAddress))
            {
                return RedirectToPage("/Shop/Payment/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;

            if (CartItems == null || CartItems.Rows.Count == 0)
            {
                return RedirectToPage("/Shop/Cart");
            }

            // Validate cart
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                IsError = true;
                TempData.Keep();
                return Page();
            }

            // Create order with COD payment
            var notesWithPayment = $"[COD] {Notes}".Trim();
            var result = await _orderBll.CreateOrderFromCartAsync(customerId, ShippingAddress, notesWithPayment);

            if (!result.Success)
            {
                Message = result.Message ?? "Không th? t?o ðõn hàng. Vui l?ng th? l?i.";
                IsError = true;
                TempData.Keep();
                return Page();
            }

            // Clear TempData
            TempData.Clear();

            return RedirectToPage("/Shop/OrderSuccess", new { id = result.OrderId, method = "cod" });
        }
    }
}
