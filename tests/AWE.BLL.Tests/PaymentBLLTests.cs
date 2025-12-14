using System;
using Xunit;
using AWE.BLL;

namespace AWE.BLL.Tests
{
    /// <summary>
    /// Unit tests for PaymentBLL.
    /// Tests payment processing for Momo, PayPal, and Bank Transfer.
    /// </summary>
    public class PaymentBLLTests
    {
        private readonly PaymentBLL _paymentBll;

        public PaymentBLLTests()
        {
            _paymentBll = new PaymentBLL();
        }

        #region GeneratePaymentId Tests

        [Fact]
        public void GeneratePaymentId_ReturnsUniqueId()
        {
            // Act
            var id1 = _paymentBll.GeneratePaymentId();
            var id2 = _paymentBll.GeneratePaymentId();

            // Assert
            Assert.NotNull(id1);
            Assert.NotNull(id2);
            Assert.NotEqual(id1, id2);
            Assert.StartsWith("PAY-", id1);
            Assert.StartsWith("PAY-", id2);
        }

        #endregion

        #region GenerateTransferContent Tests

        [Fact]
        public void GenerateTransferContent_ReturnsCorrectFormat()
        {
            // Arrange
            var orderNumber = "ORD-20240101-ABCD1234";

            // Act
            var content = _paymentBll.GenerateTransferContent(orderNumber);

            // Assert
            Assert.Equal("AWE ORD-20240101-ABCD1234", content);
        }

        #endregion

        #region InitiatePayment Tests

        [Fact]
        public void InitiatePayment_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var orderNumber = "ORD-123";
            var amount = 100000m;
            var method = PaymentMethod.Momo;

            // Act
            var result = _paymentBll.InitiatePayment(orderNumber, amount, method);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.PaymentId);
            Assert.Equal(PaymentStatus.Pending, result.Status);
        }

        [Fact]
        public void InitiatePayment_WithEmptyOrderNumber_ReturnsFail()
        {
            // Act
            var result = _paymentBll.InitiatePayment("", 100000m, PaymentMethod.PayPal);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Order number", result.Message);
        }

        [Fact]
        public void InitiatePayment_WithZeroAmount_ReturnsFail()
        {
            // Act
            var result = _paymentBll.InitiatePayment("ORD-123", 0, PaymentMethod.Momo);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Amount", result.Message);
        }

        [Fact]
        public void InitiatePayment_WithNegativeAmount_ReturnsFail()
        {
            // Act
            var result = _paymentBll.InitiatePayment("ORD-123", -100, PaymentMethod.BankTransfer);

            // Assert
            Assert.False(result.Success);
        }

        [Theory]
        [InlineData(PaymentMethod.PayPal, "/Shop/Payment/PayPal")]
        [InlineData(PaymentMethod.Momo, "/Shop/Payment/Momo")]
        [InlineData(PaymentMethod.BankTransfer, "/Shop/Payment/BankTransfer")]
        public void InitiatePayment_ReturnsCorrectRedirectUrl(PaymentMethod method, string expectedUrlPrefix)
        {
            // Act
            var result = _paymentBll.InitiatePayment("ORD-123", 100000m, method);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.RedirectUrl);
            Assert.StartsWith(expectedUrlPrefix, result.RedirectUrl);
        }

        [Fact]
        public void InitiatePayment_COD_NoRedirectUrl()
        {
            // Act
            var result = _paymentBll.InitiatePayment("ORD-123", 100000m, PaymentMethod.CashOnDelivery);

            // Assert
            Assert.True(result.Success);
            Assert.Null(result.RedirectUrl);
        }

        #endregion

        #region ProcessMomoPayment Tests

        [Fact]
        public void ProcessMomoPayment_Success_ReturnsCompleted()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-MOMO-001", 500000m, PaymentMethod.Momo);

            // Act
            var result = _paymentBll.ProcessMomoPayment(initResult.PaymentId!, "0901234567", "123456", simulateSuccess: true);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentStatus.Completed, result.Status);
            Assert.NotNull(result.TransactionId);
            Assert.StartsWith("MOMO-", result.TransactionId);
        }

        [Fact]
        public void ProcessMomoPayment_Failure_ReturnsFailed()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-MOMO-002", 500000m, PaymentMethod.Momo);

            // Act
            var result = _paymentBll.ProcessMomoPayment(initResult.PaymentId!, "0901234567", "123456", simulateSuccess: false);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PaymentStatus.Failed, result.Status);
        }

        [Fact]
        public void ProcessMomoPayment_InvalidPaymentId_ReturnsFail()
        {
            // Act
            var result = _paymentBll.ProcessMomoPayment("INVALID-ID", "0901234567", "123456");

            // Assert
            Assert.False(result.Success);
            Assert.Contains("not found", result.Message);
        }

        [Fact]
        public void ProcessMomoPayment_InvalidOtp_ReturnsFail()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-MOMO-003", 500000m, PaymentMethod.Momo);

            // Act
            var result = _paymentBll.ProcessMomoPayment(initResult.PaymentId!, "0901234567", "12345"); // Only 5 digits

            // Assert
            Assert.False(result.Success);
            Assert.Contains("OTP", result.Message);
        }

        #endregion

        #region ProcessPayPalPayment Tests

        [Fact]
        public void ProcessPayPalPayment_Success_ReturnsCompleted()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-PAYPAL-001", 1000000m, PaymentMethod.PayPal);

            // Act
            var result = _paymentBll.ProcessPayPalPayment(initResult.PaymentId!, "customer@email.com", simulateSuccess: true);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentStatus.Completed, result.Status);
            Assert.NotNull(result.TransactionId);
            Assert.StartsWith("PAYPAL-", result.TransactionId);
        }

        [Fact]
        public void ProcessPayPalPayment_Failure_ReturnsFailed()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-PAYPAL-002", 1000000m, PaymentMethod.PayPal);

            // Act
            var result = _paymentBll.ProcessPayPalPayment(initResult.PaymentId!, "customer@email.com", simulateSuccess: false);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PaymentStatus.Failed, result.Status);
        }

        [Fact]
        public void ProcessPayPalPayment_InvalidPaymentId_ReturnsFail()
        {
            // Act
            var result = _paymentBll.ProcessPayPalPayment("INVALID-ID", "test@email.com");

            // Assert
            Assert.False(result.Success);
        }

        #endregion

        #region ConfirmBankTransfer Tests

        [Fact]
        public void ConfirmBankTransfer_Success_ReturnsCompleted()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-BANK-001", 2000000m, PaymentMethod.BankTransfer, bankCode: "VCB");

            // Act
            var result = _paymentBll.ConfirmBankTransfer(initResult.PaymentId!, "REF123456", simulateSuccess: true);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentStatus.Completed, result.Status);
            Assert.NotNull(result.TransactionId);
            Assert.StartsWith("BANK-", result.TransactionId);
        }

        [Fact]
        public void ConfirmBankTransfer_Pending_ReturnsPending()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-BANK-002", 2000000m, PaymentMethod.BankTransfer);

            // Act
            var result = _paymentBll.ConfirmBankTransfer(initResult.PaymentId!, "REF123456", simulateSuccess: false);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(PaymentStatus.Pending, result.Status);
        }

        #endregion

        #region CancelPayment Tests

        [Fact]
        public void CancelPayment_PendingPayment_ReturnsCancelled()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-CANCEL-001", 100000m, PaymentMethod.Momo);

            // Act
            var result = _paymentBll.CancelPayment(initResult.PaymentId!);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(PaymentStatus.Cancelled, result.Status);
        }

        [Fact]
        public void CancelPayment_CompletedPayment_ReturnsFail()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-CANCEL-002", 100000m, PaymentMethod.PayPal);
            _paymentBll.ProcessPayPalPayment(initResult.PaymentId!, "test@email.com", simulateSuccess: true);

            // Act
            var result = _paymentBll.CancelPayment(initResult.PaymentId!);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("completed", result.Message.ToLower());
        }

        [Fact]
        public void CancelPayment_InvalidPaymentId_ReturnsFail()
        {
            // Act
            var result = _paymentBll.CancelPayment("INVALID-ID");

            // Assert
            Assert.False(result.Success);
        }

        #endregion

        #region GetPaymentMethods Tests

        [Fact]
        public void GetPaymentMethods_ReturnsAllMethods()
        {
            // Act
            var methods = _paymentBll.GetPaymentMethods();

            // Assert
            Assert.Equal(4, methods.Count);
            Assert.Contains(methods, m => m.Method == PaymentMethod.CashOnDelivery);
            Assert.Contains(methods, m => m.Method == PaymentMethod.BankTransfer);
            Assert.Contains(methods, m => m.Method == PaymentMethod.Momo);
            Assert.Contains(methods, m => m.Method == PaymentMethod.PayPal);
        }

        #endregion

        #region SupportedBanks Tests

        [Fact]
        public void SupportedBanks_ReturnsAtLeastOneBank()
        {
            // Act
            var banks = PaymentBLL.SupportedBanks;

            // Assert
            Assert.NotEmpty(banks);
            Assert.True(banks.Count >= 3);
        }

        [Fact]
        public void SupportedBanks_ContainsVietcombank()
        {
            // Act
            var banks = PaymentBLL.SupportedBanks;

            // Assert
            Assert.Contains(banks, b => b.BankCode == "VCB" && b.BankName.Contains("Vietcombank"));
        }

        #endregion

        #region FormatCurrency Tests

        [Theory]
        [InlineData(1000, "1,000 þ")]
        [InlineData(1000000, "1,000,000 þ")]
        [InlineData(99999, "99,999 þ")]
        public void FormatCurrency_ReturnsCorrectFormat(decimal amount, string expected)
        {
            // Act
            var result = PaymentBLL.FormatCurrency(amount);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion

        #region GetPayment Tests

        [Fact]
        public void GetPayment_ExistingPayment_ReturnsPaymentInfo()
        {
            // Arrange
            var initResult = _paymentBll.InitiatePayment("ORD-GET-001", 500000m, PaymentMethod.Momo);

            // Act
            var payment = _paymentBll.GetPayment(initResult.PaymentId!);

            // Assert
            Assert.NotNull(payment);
            Assert.Equal("ORD-GET-001", payment.OrderNumber);
            Assert.Equal(500000m, payment.Amount);
            Assert.Equal(PaymentMethod.Momo, payment.Method);
        }

        [Fact]
        public void GetPayment_NonExistingPayment_ReturnsNull()
        {
            // Act
            var payment = _paymentBll.GetPayment("NON-EXISTING-ID");

            // Assert
            Assert.Null(payment);
        }

        #endregion
    }
}
