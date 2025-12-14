using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop.Payment
{
    /// <summary>
    /// Trang thanh toán qua PayPal (mô ph?ng).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class PayPalModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();
        private readonly PaymentBLL _paymentBll = new PaymentBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public decimal CartTotalUSD => Math.Round(CartTotal / 24000, 2); // Approximate VND to USD
        public string ShippingAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;

        [BindProperty]
        public string PayPalEmail { get; set; } = string.Empty;

        [BindProperty]
        public string PayPalPassword { get; set; } = string.Empty;

        public bool ShowConfirmation { get; set; }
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

            // Initialize payment
            var paymentResult = _paymentBll.InitiatePayment(
                $"ORD-{DateTime.Now:yyyyMMddHHmmss}",
                CartTotal,
                PaymentMethod.PayPal
            );

            PaymentId = paymentResult.PaymentId ?? string.Empty;
            TempData["PayPalPaymentId"] = PaymentId;

            return Page();
        }

        public async Task<IActionResult> OnPostLoginAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            PaymentId = TempData["PayPalPaymentId"]?.ToString() ?? string.Empty;
            TempData.Keep();

            if (string.IsNullOrEmpty(PayPalEmail))
            {
                Message = "Vui l?ng nh?p email PayPal.";
                IsError = true;
                return Page();
            }

            if (!PayPalEmail.Contains("@"))
            {
                Message = "Email không h?p l?.";
                IsError = true;
                return Page();
            }

            if (string.IsNullOrEmpty(PayPalPassword))
            {
                Message = "Vui l?ng nh?p m?t kh?u PayPal.";
                IsError = true;
                return Page();
            }

            // Simulate PayPal login success
            ShowConfirmation = true;
            TempData["PayPalEmail"] = PayPalEmail;

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            PaymentId = TempData["PayPalPaymentId"]?.ToString() ?? string.Empty;
            PayPalEmail = TempData["PayPalEmail"]?.ToString() ?? string.Empty;
            TempData.Keep();

            // Validate cart
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                IsError = true;
                ShowConfirmation = true;
                return Page();
            }

            // Process PayPal payment (simulation)
            var paymentResult = _paymentBll.ProcessPayPalPayment(PaymentId, PayPalEmail, simulateSuccess: true);

            if (!paymentResult.Success)
            {
                Message = paymentResult.Message;
                IsError = true;
                ShowConfirmation = true;
                return Page();
            }

            // Create order with PayPal payment
            var notesWithPayment = $"[PAYPAL - {paymentResult.TransactionId}] {Notes}".Trim();
            var orderResult = await _orderBll.CreateOrderFromCartAsync(customerId, ShippingAddress, notesWithPayment);

            if (!orderResult.Success)
            {
                Message = orderResult.Message ?? "Không th? t?o ðõn hàng. Thanh toán s? ðý?c hoàn l?i.";
                IsError = true;
                ShowConfirmation = true;
                return Page();
            }

            // Update order status to Paid
            await _orderBll.UpdateOrderStatusAsync(orderResult.OrderId, "Paid");

            // Clear TempData
            TempData.Clear();

            return RedirectToPage("/Shop/OrderSuccess", new { id = orderResult.OrderId, method = "paypal", txn = paymentResult.TransactionId });
        }
    }
}
