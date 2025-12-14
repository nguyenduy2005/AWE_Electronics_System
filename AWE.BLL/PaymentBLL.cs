using System;
using System.Collections.Generic;

namespace AWE.BLL
{
    /// <summary>
    /// Các phýõng th?c thanh toán ðý?c h? tr?.
    /// </summary>
    public enum PaymentMethod
    {
        CashOnDelivery,     // Thanh toán khi nh?n hàng
        BankTransfer,       // Chuy?n kho?n ngân hàng
        Momo,               // Ví Momo
        PayPal              // PayPal
    }

    /// <summary>
    /// Tr?ng thái thanh toán.
    /// </summary>
    public enum PaymentStatus
    {
        Pending,            // Ch? thanh toán
        Processing,         // Ðang x? l?
        Completed,          // Hoàn thành
        Failed,             // Th?t b?i
        Refunded,           // Ð? hoàn ti?n
        Cancelled           // Ð? h?y
    }

    /// <summary>
    /// Thông tin thanh toán.
    /// </summary>
    public class PaymentInfo
    {
        public string PaymentId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? TransactionId { get; set; }
        public string? PayerEmail { get; set; }
        public string? PayerPhone { get; set; }
        public string? BankCode { get; set; }
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// K?t qu? thanh toán.
    /// </summary>
    public class PaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PaymentId { get; set; }
        public string? TransactionId { get; set; }
        public string? RedirectUrl { get; set; }
        public PaymentStatus Status { get; set; }
    }

    /// <summary>
    /// Thông tin ngân hàng cho chuy?n kho?n.
    /// </summary>
    public class BankInfo
    {
        public string BankCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
    }

    /// <summary>
    /// Business Logic Layer cho thanh toán.
    /// H? tr?: PayPal, Momo, Chuy?n kho?n ngân hàng (mô ph?ng).
    /// </summary>
    public class PaymentBLL
    {
        // Lýu tr? thanh toán t?m th?i (trong production s? lýu vào database)
        private static readonly Dictionary<string, PaymentInfo> _payments = new();
        private static readonly object _lock = new();

        /// <summary>
        /// Danh sách ngân hàng h? tr?.
        /// </summary>
        public static List<BankInfo> SupportedBanks => new()
        {
            new BankInfo 
            { 
                BankCode = "VCB", 
                BankName = "Vietcombank", 
                AccountNumber = "1234567890123",
                AccountName = "CONG TY AWE ELECTRONICS",
                Branch = "Chi nhánh H? Chí Minh"
            },
            new BankInfo 
            { 
                BankCode = "TCB", 
                BankName = "Techcombank", 
                AccountNumber = "19001234567890",
                AccountName = "CONG TY AWE ELECTRONICS",
                Branch = "Chi nhánh Hà N?i"
            },
            new BankInfo 
            { 
                BankCode = "VTB", 
                BankName = "Vietinbank", 
                AccountNumber = "1234567890",
                AccountName = "CONG TY AWE ELECTRONICS",
                Branch = "Chi nhánh Ðà N?ng"
            },
            new BankInfo 
            { 
                BankCode = "BIDV", 
                BankName = "BIDV", 
                AccountNumber = "31410001234567",
                AccountName = "CONG TY AWE ELECTRONICS",
                Branch = "Chi nhánh C?u Gi?y"
            },
            new BankInfo 
            { 
                BankCode = "MB", 
                BankName = "MB Bank", 
                AccountNumber = "0123456789012",
                AccountName = "CONG TY AWE ELECTRONICS",
                Branch = "Chi nhánh Th? Ð?c"
            }
        };

        /// <summary>
        /// T?o m? thanh toán duy nh?t.
        /// </summary>
        public string GeneratePaymentId()
        {
            return $"PAY-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        /// <summary>
        /// T?o n?i dung chuy?n kho?n.
        /// </summary>
        public string GenerateTransferContent(string orderNumber)
        {
            return $"AWE {orderNumber}";
        }

        /// <summary>
        /// Kh?i t?o thanh toán.
        /// </summary>
        public PaymentResult InitiatePayment(string orderNumber, decimal amount, PaymentMethod method, 
            string? payerEmail = null, string? payerPhone = null, string? bankCode = null)
        {
            if (string.IsNullOrEmpty(orderNumber))
                return new PaymentResult { Success = false, Message = "Order number is required." };

            if (amount <= 0)
                return new PaymentResult { Success = false, Message = "Amount must be greater than 0." };

            var paymentId = GeneratePaymentId();
            var payment = new PaymentInfo
            {
                PaymentId = paymentId,
                OrderNumber = orderNumber,
                Amount = amount,
                Method = method,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.Now,
                PayerEmail = payerEmail,
                PayerPhone = payerPhone,
                BankCode = bankCode
            };

            lock (_lock)
            {
                _payments[paymentId] = payment;
            }

            // T?o redirect URL d?a trên phýõng th?c thanh toán
            string? redirectUrl = method switch
            {
                PaymentMethod.PayPal => $"/Shop/Payment/PayPal?paymentId={paymentId}",
                PaymentMethod.Momo => $"/Shop/Payment/Momo?paymentId={paymentId}",
                PaymentMethod.BankTransfer => $"/Shop/Payment/BankTransfer?paymentId={paymentId}",
                PaymentMethod.CashOnDelivery => null,
                _ => null
            };

            return new PaymentResult
            {
                Success = true,
                Message = "Payment initiated successfully.",
                PaymentId = paymentId,
                RedirectUrl = redirectUrl,
                Status = PaymentStatus.Pending
            };
        }

        /// <summary>
        /// L?y thông tin thanh toán.
        /// </summary>
        public PaymentInfo? GetPayment(string paymentId)
        {
            lock (_lock)
            {
                return _payments.TryGetValue(paymentId, out var payment) ? payment : null;
            }
        }

        /// <summary>
        /// Mô ph?ng thanh toán PayPal.
        /// Trong production, s? g?i PayPal API th?c.
        /// </summary>
        public PaymentResult ProcessPayPalPayment(string paymentId, string payerEmail, bool simulateSuccess = true)
        {
            var payment = GetPayment(paymentId);
            if (payment == null)
                return new PaymentResult { Success = false, Message = "Payment not found." };

            if (payment.Status != PaymentStatus.Pending)
                return new PaymentResult { Success = false, Message = "Payment already processed." };

            payment.Status = PaymentStatus.Processing;
            payment.PayerEmail = payerEmail;

            // Mô ph?ng x? l? PayPal (trong th?c t? s? g?i PayPal SDK)
            if (simulateSuccess)
            {
                payment.Status = PaymentStatus.Completed;
                payment.CompletedAt = DateTime.Now;
                payment.TransactionId = $"PAYPAL-{Guid.NewGuid().ToString()[..12].ToUpper()}";

                return new PaymentResult
                {
                    Success = true,
                    Message = "PayPal payment completed successfully.",
                    PaymentId = paymentId,
                    TransactionId = payment.TransactionId,
                    Status = PaymentStatus.Completed
                };
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                payment.ErrorMessage = "PayPal payment was declined.";

                return new PaymentResult
                {
                    Success = false,
                    Message = "PayPal payment failed. Please try again.",
                    PaymentId = paymentId,
                    Status = PaymentStatus.Failed
                };
            }
        }

        /// <summary>
        /// Mô ph?ng thanh toán Momo.
        /// Trong production, s? g?i Momo API th?c.
        /// </summary>
        public PaymentResult ProcessMomoPayment(string paymentId, string phoneNumber, string otp, bool simulateSuccess = true)
        {
            var payment = GetPayment(paymentId);
            if (payment == null)
                return new PaymentResult { Success = false, Message = "Payment not found." };

            if (payment.Status != PaymentStatus.Pending)
                return new PaymentResult { Success = false, Message = "Payment already processed." };

            // Validate phone number format (Vietnam)
            if (!IsValidVietnamesePhone(phoneNumber))
                return new PaymentResult { Success = false, Message = "Invalid phone number format." };

            // Validate OTP (mô ph?ng - trong th?c t? s? verify v?i Momo)
            if (string.IsNullOrEmpty(otp) || otp.Length != 6)
                return new PaymentResult { Success = false, Message = "Invalid OTP. Please enter 6 digits." };

            payment.Status = PaymentStatus.Processing;
            payment.PayerPhone = phoneNumber;

            // Mô ph?ng x? l? Momo
            if (simulateSuccess)
            {
                payment.Status = PaymentStatus.Completed;
                payment.CompletedAt = DateTime.Now;
                payment.TransactionId = $"MOMO-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(100000, 999999)}";

                return new PaymentResult
                {
                    Success = true,
                    Message = "Momo payment completed successfully.",
                    PaymentId = paymentId,
                    TransactionId = payment.TransactionId,
                    Status = PaymentStatus.Completed
                };
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                payment.ErrorMessage = "Momo payment failed. Insufficient balance or invalid OTP.";

                return new PaymentResult
                {
                    Success = false,
                    Message = "Momo payment failed. Please check your balance and try again.",
                    PaymentId = paymentId,
                    Status = PaymentStatus.Failed
                };
            }
        }

        /// <summary>
        /// Xác nh?n chuy?n kho?n ngân hàng.
        /// Trong production, s? tích h?p v?i payment gateway ho?c xác nh?n th? công.
        /// </summary>
        public PaymentResult ConfirmBankTransfer(string paymentId, string transferReference, bool simulateSuccess = true)
        {
            var payment = GetPayment(paymentId);
            if (payment == null)
                return new PaymentResult { Success = false, Message = "Payment not found." };

            if (payment.Status == PaymentStatus.Completed)
                return new PaymentResult { Success = true, Message = "Payment already completed.", Status = PaymentStatus.Completed };

            payment.Status = PaymentStatus.Processing;

            // Mô ph?ng xác nh?n chuy?n kho?n
            if (simulateSuccess)
            {
                payment.Status = PaymentStatus.Completed;
                payment.CompletedAt = DateTime.Now;
                payment.TransactionId = $"BANK-{payment.BankCode}-{transferReference}";

                return new PaymentResult
                {
                    Success = true,
                    Message = "Bank transfer confirmed successfully.",
                    PaymentId = paymentId,
                    TransactionId = payment.TransactionId,
                    Status = PaymentStatus.Completed
                };
            }
            else
            {
                payment.Status = PaymentStatus.Pending;
                payment.ErrorMessage = "Bank transfer not yet confirmed. Please wait for processing.";

                return new PaymentResult
                {
                    Success = false,
                    Message = "Bank transfer is being processed. Please wait for confirmation.",
                    PaymentId = paymentId,
                    Status = PaymentStatus.Pending
                };
            }
        }

        /// <summary>
        /// H?y thanh toán.
        /// </summary>
        public PaymentResult CancelPayment(string paymentId)
        {
            var payment = GetPayment(paymentId);
            if (payment == null)
                return new PaymentResult { Success = false, Message = "Payment not found." };

            if (payment.Status == PaymentStatus.Completed)
                return new PaymentResult { Success = false, Message = "Cannot cancel completed payment." };

            payment.Status = PaymentStatus.Cancelled;

            return new PaymentResult
            {
                Success = true,
                Message = "Payment cancelled.",
                PaymentId = paymentId,
                Status = PaymentStatus.Cancelled
            };
        }

        /// <summary>
        /// Get list of payment methods.
        /// </summary>
        public List<(PaymentMethod Method, string Name, string Description, string Icon)> GetPaymentMethods()
        {
            return new List<(PaymentMethod, string, string, string)>
            {
                (PaymentMethod.CashOnDelivery, "Cash on Delivery", "Pay in cash when you receive your order", "bi-cash-coin"),
                (PaymentMethod.BankTransfer, "Bank Transfer", "Transfer to our bank account", "bi-bank"),
                (PaymentMethod.Momo, "Momo Wallet", "Pay via Momo e-wallet", "bi-phone"),
                (PaymentMethod.PayPal, "PayPal", "International payment via PayPal", "bi-paypal")
            };
        }

        /// <summary>
        /// Ki?m tra s? ði?n tho?i Vi?t Nam h?p l?.
        /// </summary>
        private bool IsValidVietnamesePhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return false;
            
            // Remove spaces and dashes
            phone = phone.Replace(" ", "").Replace("-", "");
            
            // Check Vietnam phone format
            if (phone.StartsWith("+84"))
                phone = "0" + phone[3..];
            
            if (phone.StartsWith("84") && phone.Length == 11)
                phone = "0" + phone[2..];

            // Vietnam mobile: 09x, 08x, 07x, 05x, 03x (10 digits)
            if (phone.Length == 10 && phone.StartsWith("0"))
            {
                var prefix = phone[..2];
                return prefix == "09" || prefix == "08" || prefix == "07" || prefix == "05" || prefix == "03";
            }

            return false;
        }

        /// <summary>
        /// Format s? ti?n theo VND.
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            return string.Format("{0:N0} þ", amount);
        }
    }
}
