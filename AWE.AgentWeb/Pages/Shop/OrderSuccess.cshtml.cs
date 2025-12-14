using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;

namespace AWE.AgentWeb.Pages.Shop
{
    [Authorize(Roles = "Customer")]
    public class OrderSuccessModel : PageModel
    {
        public string Message { get; set; } = string.Empty;
        public int OrderId { get; set; }
        
        // Payment information
        public string PaymentMethod { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public string? BankCode { get; set; }
        public string? TransferContent { get; set; }
        public BankInfo? SelectedBank { get; set; }

        public void OnGet(int? id, string? method, string? txn, string? bank, string? content)
        {
            OrderId = id ?? 0;
            PaymentMethod = method ?? "cod";
            TransactionId = txn;
            BankCode = bank;
            TransferContent = content;

            // Get bank info if bank transfer
            if (!string.IsNullOrEmpty(BankCode))
            {
                SelectedBank = PaymentBLL.SupportedBanks.FirstOrDefault(b => b.BankCode == BankCode);
            }

            // Set message based on payment method
            Message = PaymentMethod switch
            {
                "cod" => "Ðõn hàng ð? ðý?c ð?t thành công! Vui l?ng chu?n b? ti?n m?t khi nh?n hàng.",
                "momo" => $"Thanh toán Momo thành công! M? giao d?ch: {TransactionId}",
                "paypal" => $"Thanh toán PayPal thành công! M? giao d?ch: {TransactionId}",
                "bank" => "Ðõn hàng ð? ðý?c t?o! Vui l?ng hoàn t?t chuy?n kho?n theo hý?ng d?n.",
                _ => TempData["OrderSuccess"]?.ToString() ?? "Ðõn hàng c?a b?n ð? ðý?c ð?t thành công!"
            };
        }
    }
}
