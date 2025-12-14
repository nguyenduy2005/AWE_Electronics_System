using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Represents an order item for order creation in BLL.
    /// </summary>
    public class OrderItemBLL
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => Quantity * UnitPrice;
    }

    /// <summary>
    /// Business Logic Layer for Order management.
    /// Handles order creation, retrieval, and status updates.
    /// </summary>
    public class OrderBLL
    {
        private readonly OrderDAL _dal = new OrderDAL();
        private readonly ProductDAL _productDal = new ProductDAL();
        private readonly CartDAL _cartDal = new CartDAL();
        private readonly CustomerDAL _customerDal = new CustomerDAL();

        /// <summary>
        /// Retrieves all orders from the database.
        /// </summary>
        public DataTable GetAllOrders() => _dal.GetAllOrders();

        /// <summary>
        /// Retrieves orders for a specific customer.
        /// </summary>
        public DataTable GetCustomerOrders(int customerId) => _dal.GetOrdersByCustomerId(customerId);

        /// <summary>
        /// Retrieves orders filtered by status.
        /// </summary>
        public DataTable GetOrdersByStatus(string status) => _dal.GetOrdersByStatus(status);

        /// <summary>
        /// Retrieves a single order by ID.
        /// </summary>
        public DataRow? GetOrderById(int orderId) => _dal.GetOrderById(orderId);

        /// <summary>
        /// Retrieves items for a specific order.
        /// </summary>
        public DataTable GetOrderItems(int orderId) => _dal.GetOrderItems(orderId);

        /// <summary>
        /// Retrieves order statistics by status.
        /// </summary>
        public DataTable GetOrderCountByStatus() => _dal.GetOrderCountByStatus();

        /// <summary>
        /// Generates a unique order number.
        /// </summary>
        public string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        /// <summary>
        /// Creates an order from cart items for a customer.
        /// FR-03: Customer can place an order from cart.
        /// </summary>
        public (bool Success, string Message, int OrderId, List<string>? Errors) CreateOrderFromCart(
            int customerId, string shippingAddress, string? notes = null)
        {
            var errors = new List<string>();

            // Get customer info
            var customer = _customerDal.GetCustomerById(customerId);
            if (customer == null)
                return (false, "Customer not found.", 0, null);

            string customerName = customer["FullName"]?.ToString() ?? "";
            string customerEmail = customer["Email"]?.ToString() ?? "";
            string customerPhone = customer["Phone"]?.ToString() ?? "";

            // Get cart items
            var cartItems = _cartDal.GetCartItems(customerId);
            if (cartItems == null || cartItems.Rows.Count == 0)
                return (false, "Cart is empty.", 0, null);

            // Validate and build order items
            var orderItems = new List<OrderItemBLL>();
            foreach (DataRow row in cartItems.Rows)
            {
                int productId = Convert.ToInt32(row["ProductId"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                int stockQty = Convert.ToInt32(row["StockQuantity"]);
                string productName = row["ProductName"]?.ToString() ?? "";
                decimal price = Convert.ToDecimal(row["Price"]);

                if (quantity > stockQty)
                {
                    errors.Add($"'{productName}' only has {stockQty} in stock.");
                    continue;
                }

                orderItems.Add(new OrderItemBLL
                {
                    ProductId = productId,
                    ProductName = productName,
                    Quantity = quantity,
                    UnitPrice = price
                });
            }

            if (errors.Count > 0)
                return (false, "Some products are unavailable.", 0, errors);

            if (orderItems.Count == 0)
                return (false, "No valid products in cart.", 0, null);

            // Place order
            var result = PlaceOrder(customerName, customerEmail, customerPhone, 
                shippingAddress, orderItems, customerId, notes);

            if (result.Success)
            {
                // Clear cart after successful order
                _cartDal.ClearCart(customerId);
            }

            // Get order ID from the latest order for this customer
            var orders = GetCustomerOrders(customerId);
            int orderId = orders != null && orders.Rows.Count > 0 
                ? Convert.ToInt32(orders.Rows[0]["Id"]) : 0;

            return (result.Success, result.Message, orderId, null);
        }

        /// <summary>
        /// Validates stock availability for all items.
        /// </summary>
        public (bool IsValid, string Message) ValidateStockAvailability(List<OrderItemBLL> items)
        {
            if (items == null || items.Count == 0)
                return (false, "Order must have at least one product.");

            foreach (var item in items)
            {
                var product = _productDal.GetProductById(item.ProductId);
                if (product == null)
                    return (false, $"Product {item.ProductName} does not exist.");

                int availableQty = Convert.ToInt32(product["Quantity"]);
                if (item.Quantity > availableQty)
                    return (false, $"Product {item.ProductName} only has {availableQty} in stock.");
            }

            return (true, "All products are available.");
        }

        /// <summary>
        /// Calculates the total amount for an order.
        /// </summary>
        public decimal CalculateTotal(List<OrderItemBLL> items)
        {
            if (items == null) return 0;
            decimal total = 0;
            foreach (var item in items)
            {
                total += item.Subtotal;
            }
            return total;
        }

        /// <summary>
        /// Places a new order with validation.
        /// </summary>
        public (bool Success, string Message) PlaceOrder(string customerName, string? customerEmail, 
            string? customerPhone, string shippingAddress, List<OrderItemBLL> items, 
            int? customerId = null, string? notes = null)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(customerName))
                return (false, "Customer name is required.");
            
            if (string.IsNullOrWhiteSpace(shippingAddress))
                return (false, "Shipping address is required.");

            // Validate stock
            var stockValidation = ValidateStockAvailability(items);
            if (!stockValidation.IsValid)
                return (false, stockValidation.Message);

            // Generate order number
            string orderNumber = GenerateOrderNumber();

            // Convert to DAL items
            var dalItems = new List<DAL.OrderItem>();
            foreach (var item in items)
            {
                dalItems.Add(new DAL.OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            // Create order
            bool success = _dal.CreateOrder(orderNumber, customerId, customerName, 
                customerEmail, customerPhone, shippingAddress, dalItems, notes);

            if (success)
                return (true, $"Order {orderNumber} created successfully.");
            else
                return (false, "Failed to create order. Please try again.");
        }

        /// <summary>
        /// Updates order status with validation.
        /// </summary>
        public (bool Success, string Message) UpdateOrderStatus(int orderId, string newStatus)
        {
            // Validate status
            var validStatuses = GetValidStatuses();
            bool isValid = false;
            foreach (var s in validStatuses)
            {
                if (s.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    isValid = true;
                    break;
                }
            }

            if (!isValid)
                return (false, "Invalid order status.");

            bool success = _dal.UpdateOrderStatus(orderId, newStatus);
            if (success)
                return (true, $"Order status updated to {newStatus}.");
            else
                return (false, "Failed to update order status.");
        }

        /// <summary>
        /// Gets list of valid order statuses.
        /// </summary>
        public string[] GetValidStatuses()
        {
            return new[] { "Pending", "Paid", "Processing", "Shipped", "Delivered", "Cancelled" };
        }

        #region Async Methods for Web Performance

        /// <summary>
        /// Asynchronously retrieves all orders.
        /// </summary>
        public Task<DataTable> GetAllOrdersAsync() => _dal.GetAllOrdersAsync();

        /// <summary>
        /// Asynchronously retrieves orders for a specific customer.
        /// </summary>
        public Task<DataTable> GetCustomerOrdersAsync(int customerId) => _dal.GetOrdersByCustomerIdAsync(customerId);

        /// <summary>
        /// Asynchronously retrieves a single order by ID.
        /// </summary>
        public Task<DataRow?> GetOrderByIdAsync(int orderId) => _dal.GetOrderByIdAsync(orderId);

        /// <summary>
        /// Asynchronously retrieves items for a specific order.
        /// </summary>
        public Task<DataTable> GetOrderItemsAsync(int orderId) => _dal.GetOrderItemsAsync(orderId);

        /// <summary>
        /// Asynchronously creates an order from cart items for a customer.
        /// </summary>
        public async Task<(bool Success, string Message, int OrderId, List<string>? Errors)> CreateOrderFromCartAsync(
            int customerId, string shippingAddress, string? notes = null)
        {
            var errors = new List<string>();

            var customer = _customerDal.GetCustomerById(customerId);
            if (customer == null)
                return (false, "Customer not found.", 0, null);

            string customerName = customer["FullName"]?.ToString() ?? "";
            string customerEmail = customer["Email"]?.ToString() ?? "";
            string customerPhone = customer["Phone"]?.ToString() ?? "";

            var cartItems = await _cartDal.GetCartItemsAsync(customerId);
            if (cartItems == null || cartItems.Rows.Count == 0)
                return (false, "Cart is empty.", 0, null);

            var orderItems = new List<OrderItemBLL>();
            foreach (DataRow row in cartItems.Rows)
            {
                int productId = Convert.ToInt32(row["ProductId"]);
                int quantity = Convert.ToInt32(row["Quantity"]);
                int stockQty = Convert.ToInt32(row["StockQuantity"]);
                string productName = row["ProductName"]?.ToString() ?? "";
                decimal price = Convert.ToDecimal(row["Price"]);

                if (quantity > stockQty)
                {
                    errors.Add($"'{productName}' only has {stockQty} in stock.");
                    continue;
                }

                orderItems.Add(new OrderItemBLL
                {
                    ProductId = productId,
                    ProductName = productName,
                    Quantity = quantity,
                    UnitPrice = price
                });
            }

            if (errors.Count > 0)
                return (false, "Some products are unavailable.", 0, errors);

            if (orderItems.Count == 0)
                return (false, "No valid products in cart.", 0, null);

            var result = await PlaceOrderAsync(customerName, customerEmail, customerPhone, 
                shippingAddress, orderItems, customerId, notes);

            if (result.Success)
            {
                await _cartDal.ClearCartAsync(customerId);
            }

            var orders = await GetCustomerOrdersAsync(customerId);
            int orderId = orders != null && orders.Rows.Count > 0 
                ? Convert.ToInt32(orders.Rows[0]["Id"]) : 0;

            return (result.Success, result.Message, orderId, null);
        }

        /// <summary>
        /// Asynchronously validates stock availability.
        /// </summary>
        public async Task<(bool IsValid, string Message)> ValidateStockAvailabilityAsync(List<OrderItemBLL> items)
        {
            if (items == null || items.Count == 0)
                return (false, "Order must have at least one product.");

            foreach (var item in items)
            {
                var product = await _productDal.GetProductByIdAsync(item.ProductId);
                if (product == null)
                    return (false, $"Product {item.ProductName} does not exist.");

                int availableQty = Convert.ToInt32(product["Quantity"]);
                if (item.Quantity > availableQty)
                    return (false, $"Product {item.ProductName} only has {availableQty} in stock.");
            }

            return (true, "All products are available.");
        }

        /// <summary>
        /// Asynchronously places a new order.
        /// </summary>
        public async Task<(bool Success, string Message)> PlaceOrderAsync(string customerName, string? customerEmail, 
            string? customerPhone, string shippingAddress, List<OrderItemBLL> items, 
            int? customerId = null, string? notes = null)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                return (false, "Customer name is required.");
            
            if (string.IsNullOrWhiteSpace(shippingAddress))
                return (false, "Shipping address is required.");

            var stockValidation = await ValidateStockAvailabilityAsync(items);
            if (!stockValidation.IsValid)
                return (false, stockValidation.Message);

            string orderNumber = GenerateOrderNumber();

            var dalItems = new List<DAL.OrderItem>();
            foreach (var item in items)
            {
                dalItems.Add(new DAL.OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });
            }

            bool success = await _dal.CreateOrderAsync(orderNumber, customerId, customerName, 
                customerEmail, customerPhone, shippingAddress, dalItems, notes);

            if (success)
                return (true, $"Order {orderNumber} created successfully.");
            else
                return (false, "Failed to create order. Please try again.");
        }

        /// <summary>
        /// Asynchronously updates order status.
        /// </summary>
        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var validStatuses = GetValidStatuses();
            bool isValid = false;
            foreach (var s in validStatuses)
            {
                if (s.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    isValid = true;
                    break;
                }
            }

            if (!isValid)
                return (false, "Invalid order status.");

            bool success = await _dal.UpdateOrderStatusAsync(orderId, newStatus);
            if (success)
                return (true, $"Order status updated to {newStatus}.");
            else
                return (false, "Failed to update order status.");
        }

        #endregion
    }
}
