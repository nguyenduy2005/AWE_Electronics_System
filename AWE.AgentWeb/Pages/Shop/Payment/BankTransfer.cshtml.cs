using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop.Payment
{
    /// <summary>
    /// Trang thanh toán chuy?n kho?n ngân hàng (mô ph?ng).
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class BankTransferModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();
        private readonly PaymentBLL _paymentBll = new PaymentBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public string TransferContent { get; set; } = string.Empty;
        public List<BankInfo> Banks { get; set; } = PaymentBLL.SupportedBanks;

        [BindProperty]
        public string SelectedBankCode { get; set; } = "VCB";

        [BindProperty]
        public string TransferReference { get; set; } = string.Empty;

        public bool ShowConfirmation { get; set; }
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

            // Generate unique transfer content
            var orderNumber = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
            TransferContent = _paymentBll.GenerateTransferContent(orderNumber);
            TempData["BankOrderNumber"] = orderNumber;
            TempData["BankTransferContent"] = TransferContent;

            // Initialize payment
            var paymentResult = _paymentBll.InitiatePayment(
                orderNumber,
                CartTotal,
                PaymentMethod.BankTransfer,
                bankCode: SelectedBankCode
            );

            PaymentId = paymentResult.PaymentId ?? string.Empty;
            TempData["BankPaymentId"] = PaymentId;

            return Page();
        }

        public async Task<IActionResult> OnPostConfirmAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);

            ShippingAddress = TempData["ShippingAddress"]?.ToString() ?? string.Empty;
            Notes = TempData["Notes"]?.ToString() ?? string.Empty;
            PaymentId = TempData["BankPaymentId"]?.ToString() ?? string.Empty;
            TransferContent = TempData["BankTransferContent"]?.ToString() ?? string.Empty;
            var orderNumber = TempData["BankOrderNumber"]?.ToString() ?? string.Empty;
            TempData.Keep();

            // Validate cart
            var validation = await _cartBll.ValidateCartForCheckoutAsync(customerId);
            if (!validation.IsValid)
            {
                Message = validation.Message;
                IsError = true;
                return Page();
            }

            // Create order with Bank Transfer payment (pending confirmation)
            var notesWithPayment = $"[BANK TRANSFER - Pending - {SelectedBankCode}] {Notes}".Trim();
            var orderResult = await _orderBll.CreateOrderFromCartAsync(customerId, ShippingAddress, notesWithPayment);

            if (!orderResult.Success)
            {
                Message = orderResult.Message ?? "Không th? t?o ðõn hàng. Vui l?ng th? l?i.";
                IsError = true;
                return Page();
            }

            // Order created but status remains Pending (waiting for bank transfer confirmation)
            // In real system, admin would confirm the payment manually or via bank API

            // Clear TempData
            TempData.Clear();

            return RedirectToPage("/Shop/OrderSuccess", new { 
                id = orderResult.OrderId, 
                method = "bank", 
                bank = SelectedBankCode,
                content = TransferContent
            });
        }
    }
}
