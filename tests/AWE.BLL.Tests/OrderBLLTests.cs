using System.Collections.Generic;
using AWE.BLL;
using Xunit;

namespace AWE.BLL.Tests
{
    /// <summary>
    /// Unit tests for OrderBLL class.
    /// Tests order validation, number generation, and business logic.
    /// </summary>
    public class OrderBLLTests
    {
        private readonly OrderBLL _orderBll = new OrderBLL();

        #region GenerateOrderNumber Tests

        [Fact]
        public void GenerateOrderNumber_ReturnsValidFormat()
        {
            // Act
            string orderNumber = _orderBll.GenerateOrderNumber();

            // Assert
            Assert.NotNull(orderNumber);
            Assert.StartsWith("ORD-", orderNumber);
            Assert.True(orderNumber.Length > 10);
        }

        [Fact]
        public void GenerateOrderNumber_GeneratesUniqueNumbers()
        {
            // Act
            string orderNumber1 = _orderBll.GenerateOrderNumber();
            string orderNumber2 = _orderBll.GenerateOrderNumber();

            // Assert
            Assert.NotEqual(orderNumber1, orderNumber2);
        }

        #endregion

        #region GetValidStatuses Tests

        [Fact]
        public void GetValidStatuses_ReturnsAllExpectedStatuses()
        {
            // Act
            string[] statuses = _orderBll.GetValidStatuses();

            // Assert
            Assert.NotNull(statuses);
            Assert.Equal(6, statuses.Length);
            Assert.Contains("Pending", statuses);
            Assert.Contains("Paid", statuses);
            Assert.Contains("Processing", statuses);
            Assert.Contains("Shipped", statuses);
            Assert.Contains("Delivered", statuses);
            Assert.Contains("Cancelled", statuses);
        }

        #endregion

        #region CalculateTotal Tests - Equivalence Partitioning

        [Fact]
        public void CalculateTotal_WithValidItems_ReturnsCorrectTotal()
        {
            // Arrange
            var items = new List<OrderItemBLL>
            {
                new OrderItemBLL { ProductId = 1, ProductName = "Product A", Quantity = 2, UnitPrice = 100m },
                new OrderItemBLL { ProductId = 2, ProductName = "Product B", Quantity = 3, UnitPrice = 50m }
            };

            // Act
            decimal total = _orderBll.CalculateTotal(items);

            // Assert - (2*100) + (3*50) = 200 + 150 = 350
            Assert.Equal(350m, total);
        }

        [Fact]
        public void CalculateTotal_WithEmptyList_ReturnsZero()
        {
            // Arrange
            var items = new List<OrderItemBLL>();

            // Act
            decimal total = _orderBll.CalculateTotal(items);

            // Assert
            Assert.Equal(0m, total);
        }

        [Fact]
        public void CalculateTotal_WithNullList_ReturnsZero()
        {
            // Act
            decimal total = _orderBll.CalculateTotal(null);

            // Assert
            Assert.Equal(0m, total);
        }

        [Fact]
        public void CalculateTotal_WithSingleItem_ReturnsCorrectSubtotal()
        {
            // Arrange
            var items = new List<OrderItemBLL>
            {
                new OrderItemBLL { ProductId = 1, ProductName = "Product A", Quantity = 5, UnitPrice = 25.50m }
            };

            // Act
            decimal total = _orderBll.CalculateTotal(items);

            // Assert - 5 * 25.50 = 127.50
            Assert.Equal(127.50m, total);
        }

        #endregion

        #region ValidateStockAvailability Tests - Equivalence Partitioning

        [Fact]
        public void ValidateStockAvailability_WithNullItems_ReturnsFalse()
        {
            // Act
            var result = _orderBll.ValidateStockAvailability(null);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("at least one product", result.Message.ToLower());
        }

        [Fact]
        public void ValidateStockAvailability_WithEmptyItems_ReturnsFalse()
        {
            // Arrange
            var items = new List<OrderItemBLL>();

            // Act
            var result = _orderBll.ValidateStockAvailability(items);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("at least one product", result.Message.ToLower());
        }

        #endregion

        #region OrderItemBLL Subtotal Calculation Tests - BVA

        [Fact]
        public void OrderItemBLL_Subtotal_CalculatesCorrectly()
        {
            // Arrange
            var item = new OrderItemBLL 
            { 
                ProductId = 1, 
                ProductName = "Test", 
                Quantity = 10, 
                UnitPrice = 15.5m 
            };

            // Act
            decimal subtotal = item.Subtotal;

            // Assert - 10 * 15.5 = 155
            Assert.Equal(155m, subtotal);
        }

        [Fact]
        public void OrderItemBLL_Subtotal_WithZeroQuantity_ReturnsZero()
        {
            // Arrange - BVA: Boundary at quantity = 0
            var item = new OrderItemBLL 
            { 
                ProductId = 1, 
                ProductName = "Test", 
                Quantity = 0, 
                UnitPrice = 100m 
            };

            // Act
            decimal subtotal = item.Subtotal;

            // Assert
            Assert.Equal(0m, subtotal);
        }

        [Fact]
        public void OrderItemBLL_Subtotal_WithZeroPrice_ReturnsZero()
        {
            // Arrange - BVA: Boundary at price = 0
            var item = new OrderItemBLL 
            { 
                ProductId = 1, 
                ProductName = "Test", 
                Quantity = 100, 
                UnitPrice = 0m 
            };

            // Act
            decimal subtotal = item.Subtotal;

            // Assert
            Assert.Equal(0m, subtotal);
        }

        [Fact]
        public void OrderItemBLL_Subtotal_WithLargeValues_CalculatesCorrectly()
        {
            // Arrange - BVA: Large boundary values
            var item = new OrderItemBLL 
            { 
                ProductId = 1, 
                ProductName = "Test", 
                Quantity = 10000, 
                UnitPrice = 999.99m 
            };

            // Act
            decimal subtotal = item.Subtotal;

            // Assert - 10000 * 999.99 = 9,999,900
            Assert.Equal(9999900m, subtotal);
        }

        #endregion
    }
}
