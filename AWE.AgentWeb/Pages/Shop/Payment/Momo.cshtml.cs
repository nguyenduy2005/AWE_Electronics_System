using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop.Payment
{
    /// <summary>
    /// Trang thanh toán qua ví Momo (mô ph?ng).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class MomoModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();
        private readonly PaymentBLL _paymentBll = new PaymentBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;

        [BindProperty]
        public string PhoneNumber { get; set; } = string.Empty;

        [BindProperty]
        public string OtpCode { get; set; } = string.Empty;

        public bool ShowOtpInput { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsError { get; set; }
        public bool IsSuccess { get; set; }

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
                PaymentMethod.Momo
            );

            PaymentId = paymentResult.PaymentId ?? string.Empty;
            TempData["MomoPaymentId"] = PaymentId;

            return Page();
        }

        public async Task<IActionResult> OnPostSendOtpAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            PaymentId = TempData["MomoPaymentId"]?.ToString() ?? string.Empty;
            TempData.Keep();

            if (string.IsNullOrEmpty(PhoneNumber))
            {
                Message = "Vui l?ng nh?p s? ði?n tho?i Momo.";
                IsError = true;
                return Page();
            }

            // Validate phone format
            var phone = PhoneNumber.Replace(" ", "").Replace("-", "");
            if (!phone.StartsWith("0") || phone.Length != 10)
            {
                Message = "S? ði?n tho?i không h?p l?. Vui l?ng nh?p s? ði?n tho?i 10 s?.";
                IsError = true;
                return Page();
            }

            // Simulate sending OTP
            ShowOtpInput = true;
            Message = $"M? OTP ð? ðý?c g?i ð?n s? {PhoneNumber}. Vui l?ng ki?m tra tin nh?n.";
            IsSuccess = true;
            TempData["MomoPhone"] = PhoneNumber;

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            PaymentId = TempData["MomoPaymentId"]?.ToString() ?? string.Empty;
            PhoneNumber = TempData["MomoPhone"]?.ToString() ?? string.Empty;
            TempData.Keep();

            if (string.IsNullOrEmpty(OtpCode) || OtpCode.Length != 6)
            {
                Message = "Vui l?ng nh?p m? OTP 6 s?.";
                IsError = true;
                ShowOtpInput = true;
                return Page();
            }

            // Validate cart
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                IsError = true;
                ShowOtpInput = true;
                return Page();
            }

            // Process Momo payment (simulation)
            var paymentResult = _paymentBll.ProcessMomoPayment(PaymentId, PhoneNumber, OtpCode, simulateSuccess: true);

            if (!paymentResult.Success)
            {
                Message = paymentResult.Message;
                IsError = true;
                ShowOtpInput = true;
                return Page();
            }

            // Create order with Momo payment
            var notesWithPayment = $"[MOMO - {paymentResult.TransactionId}] {Notes}".Trim();
            var orderResult = await _orderBll.CreateOrderFromCartAsync(customerId, ShippingAddress, notesWithPayment);

            if (!orderResult.Success)
            {
                // Refund simulation would go here
                Message = orderResult.Message ?? "Không th? t?o ðõn hàng. Thanh toán s? ðý?c hoàn l?i.";
                IsError = true;
                ShowOtpInput = true;
                return Page();
            }

            // Update order status to Paid
            await _orderBll.UpdateOrderStatusAsync(orderResult.OrderId, "Paid");

            // Clear TempData
            TempData.Clear();

            return RedirectToPage("/Shop/OrderSuccess", new { id = orderResult.OrderId, method = "momo", txn = paymentResult.TransactionId });
        }
    }
}
