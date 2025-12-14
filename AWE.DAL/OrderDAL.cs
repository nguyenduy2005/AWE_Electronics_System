using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    /// <summary>
    /// Represents an order item for order creation.
    /// </summary>
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => Quantity * UnitPrice;
    }

    /// <summary>
    /// Data Access Layer for Order management.
    /// </summary>
    public class OrderDAL
    {
        /// <summary>
        /// Retrieves all orders from the database.
        /// </summary>
        public DataTable GetAllOrders()
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerName, CustomerEmail, CustomerPhone, 
                                ShippingAddress, OrderDate, Status, TotalAmount, Notes 
                                FROM Orders ORDER BY OrderDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Retrieves orders by customer ID.
        /// </summary>
        public DataTable GetOrdersByCustomerId(int customerId)
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerName, OrderDate, Status, TotalAmount 
                                FROM Orders WHERE CustomerId = @customerId ORDER BY OrderDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Retrieves orders by status.
        /// </summary>
        public DataTable GetOrdersByStatus(string status)
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerName, CustomerEmail, CustomerPhone,
                                ShippingAddress, OrderDate, Status, TotalAmount 
                                FROM Orders WHERE Status = @status ORDER BY OrderDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@status", status);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Retrieves a single order by ID with its items.
        /// </summary>
        public DataRow? GetOrderById(int orderId)
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerId, CustomerName, CustomerEmail, 
                                CustomerPhone, ShippingAddress, OrderDate, Status, TotalAmount, Notes 
                                FROM Orders WHERE Id = @id";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@id", orderId);
                conn.Open();
                da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Retrieves order items for a specific order.
        /// </summary>
        public DataTable GetOrderItems(int orderId)
        {
            const string sql = @"SELECT Id, ProductId, ProductName, Quantity, UnitPrice, Subtotal 
                                FROM OrderItems WHERE OrderId = @orderId";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@orderId", orderId);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Creates a new order with items. Validates stock availability and DEDUCTS STOCK.
        /// </summary>
        public bool CreateOrder(string orderNumber, int? customerId, string customerName, 
            string? customerEmail, string? customerPhone, string shippingAddress, 
            List<OrderItem> items, string? notes = null)
        {
            if (items == null || items.Count == 0) return false;

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Calculate total
                        decimal total = 0;
                        foreach (var item in items) total += item.Subtotal;

                        // Insert order
                        var insertOrder = new SqlCommand(@"INSERT INTO Orders 
                            (OrderNumber, CustomerId, CustomerName, CustomerEmail, CustomerPhone, 
                             ShippingAddress, OrderDate, Status, TotalAmount, Notes) 
                            VALUES (@num, @custId, @name, @email, @phone, @addr, @date, @status, @total, @notes);
                            SELECT SCOPE_IDENTITY();", conn, tran);
                        
                        insertOrder.Parameters.AddWithValue("@num", orderNumber);
                        insertOrder.Parameters.AddWithValue("@custId", customerId.HasValue ? (object)customerId.Value : DBNull.Value);
                        insertOrder.Parameters.AddWithValue("@name", customerName);
                        insertOrder.Parameters.AddWithValue("@email", string.IsNullOrEmpty(customerEmail) ? DBNull.Value : customerEmail);
                        insertOrder.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(customerPhone) ? DBNull.Value : customerPhone);
                        insertOrder.Parameters.AddWithValue("@addr", shippingAddress);
                        insertOrder.Parameters.AddWithValue("@date", DateTime.Now);
                        insertOrder.Parameters.AddWithValue("@status", "Pending");
                        insertOrder.Parameters.AddWithValue("@total", total);
                        insertOrder.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? DBNull.Value : notes);

                        var orderIdObj = insertOrder.ExecuteScalar();
                        int orderId = Convert.ToInt32(orderIdObj);

                        // Insert items, validate stock, and DEDUCT STOCK
                        foreach (var item in items)
                        {
                            // Check current stock
                            var checkCmd = new SqlCommand("SELECT ISNULL(Quantity,0) FROM Products WHERE Id = @pid", conn, tran);
                            checkCmd.Parameters.AddWithValue("@pid", item.ProductId);
                            var currentObj = checkCmd.ExecuteScalar();
                            int currentQty = currentObj == null ? 0 : Convert.ToInt32(currentObj);

                            if (currentQty < item.Quantity)
                            {
                                throw new InvalidOperationException($"Insufficient stock for product {item.ProductName}");
                            }

                            // Insert order item
                            var insertItem = new SqlCommand(@"INSERT INTO OrderItems 
                                (OrderId, ProductId, ProductName, Quantity, UnitPrice, Subtotal) 
                                VALUES (@oid, @pid, @pname, @qty, @price, @subtotal)", conn, tran);
                            insertItem.Parameters.AddWithValue("@oid", orderId);
                            insertItem.Parameters.AddWithValue("@pid", item.ProductId);
                            insertItem.Parameters.AddWithValue("@pname", item.ProductName);
                            insertItem.Parameters.AddWithValue("@qty", item.Quantity);
                            insertItem.Parameters.AddWithValue("@price", item.UnitPrice);
                            insertItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                            insertItem.ExecuteNonQuery();

                            // DEDUCT STOCK - Critical fix!
                            var deductStock = new SqlCommand(
                                "UPDATE Products SET Quantity = Quantity - @qty WHERE Id = @pid AND Quantity >= @qty", 
                                conn, tran);
                            deductStock.Parameters.AddWithValue("@qty", item.Quantity);
                            deductStock.Parameters.AddWithValue("@pid", item.ProductId);
                            int rowsAffected = deductStock.ExecuteNonQuery();
                            
                            if (rowsAffected == 0)
                            {
                                throw new InvalidOperationException($"Failed to deduct stock for product {item.ProductName}");
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Updates the status of an order. Restores stock if cancelled.
        /// </summary>
        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Get current status
                        var getStatus = new SqlCommand("SELECT Status FROM Orders WHERE Id = @id", conn, tran);
                        getStatus.Parameters.AddWithValue("@id", orderId);
                        var currentStatus = getStatus.ExecuteScalar()?.ToString();

                        // If cancelling order, restore stock
                        if (newStatus == "Cancelled" && currentStatus != "Cancelled")
                        {
                            var getItems = new SqlCommand("SELECT ProductId, Quantity FROM OrderItems WHERE OrderId = @oid", conn, tran);
                            getItems.Parameters.AddWithValue("@oid", orderId);
                            using (var reader = getItems.ExecuteReader())
                            {
                                var itemsToRestore = new List<(int ProductId, int Quantity)>();
                                while (reader.Read())
                                {
                                    itemsToRestore.Add((reader.GetInt32(0), reader.GetInt32(1)));
                                }
                                reader.Close();

                                foreach (var item in itemsToRestore)
                                {
                                    var restoreStock = new SqlCommand(
                                        "UPDATE Products SET Quantity = Quantity + @qty WHERE Id = @pid", 
                                        conn, tran);
                                    restoreStock.Parameters.AddWithValue("@qty", item.Quantity);
                                    restoreStock.Parameters.AddWithValue("@pid", item.ProductId);
                                    restoreStock.ExecuteNonQuery();
                                }
                            }
                        }

                        // Update status
                        var updateCmd = new SqlCommand("UPDATE Orders SET Status = @status WHERE Id = @id", conn, tran);
                        updateCmd.Parameters.AddWithValue("@status", newStatus);
                        updateCmd.Parameters.AddWithValue("@id", orderId);
                        int result = updateCmd.ExecuteNonQuery();

                        tran.Commit();
                        return result > 0;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves order count by status for dashboard statistics.
        /// </summary>
        public DataTable GetOrderCountByStatus()
        {
            const string sql = @"SELECT Status, COUNT(*) AS OrderCount 
                                FROM Orders GROUP BY Status ORDER BY Status";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        #region Async Methods for Web Performance

        /// <summary>
        /// Asynchronously retrieves all orders from the database.
        /// </summary>
        public async Task<DataTable> GetAllOrdersAsync()
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerName, CustomerEmail, CustomerPhone, 
                                ShippingAddress, OrderDate, Status, TotalAmount, Notes 
                                FROM Orders ORDER BY OrderDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        /// <summary>
        /// Asynchronously retrieves orders by customer ID.
        /// </summary>
        public async Task<DataTable> GetOrdersByCustomerIdAsync(int customerId)
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerName, OrderDate, Status, TotalAmount 
                                FROM Orders WHERE CustomerId = @customerId ORDER BY OrderDate DESC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        /// <summary>
        /// Asynchronously retrieves a single order by ID.
        /// </summary>
        public async Task<DataRow?> GetOrderByIdAsync(int orderId)
        {
            const string sql = @"SELECT Id, OrderNumber, CustomerId, CustomerName, CustomerEmail, 
                                CustomerPhone, ShippingAddress, OrderDate, Status, TotalAmount, Notes 
                                FROM Orders WHERE Id = @id";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", orderId);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Asynchronously retrieves order items for a specific order.
        /// </summary>
        public async Task<DataTable> GetOrderItemsAsync(int orderId)
        {
            const string sql = @"SELECT Id, ProductId, ProductName, Quantity, UnitPrice, Subtotal 
                                FROM OrderItems WHERE OrderId = @orderId";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@orderId", orderId);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        /// <summary>
        /// Asynchronously creates a new order with items.
        /// </summary>
        public async Task<bool> CreateOrderAsync(string orderNumber, int? customerId, string customerName, 
            string? customerEmail, string? customerPhone, string shippingAddress, 
            List<OrderItem> items, string? notes = null)
        {
            if (items == null || items.Count == 0) return false;

            using (var conn = DBConnection.GetConnection())
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        decimal total = 0;
                        foreach (var item in items) total += item.Subtotal;

                        var insertOrder = new SqlCommand(@"INSERT INTO Orders 
                            (OrderNumber, CustomerId, CustomerName, CustomerEmail, CustomerPhone, 
                             ShippingAddress, OrderDate, Status, TotalAmount, Notes) 
                            VALUES (@num, @custId, @name, @email, @phone, @addr, @date, @status, @total, @notes);
                            SELECT SCOPE_IDENTITY();", conn, tran);
                        
                        insertOrder.Parameters.AddWithValue("@num", orderNumber);
                        insertOrder.Parameters.AddWithValue("@custId", customerId.HasValue ? (object)customerId.Value : DBNull.Value);
                        insertOrder.Parameters.AddWithValue("@name", customerName);
                        insertOrder.Parameters.AddWithValue("@email", string.IsNullOrEmpty(customerEmail) ? DBNull.Value : customerEmail);
                        insertOrder.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(customerPhone) ? DBNull.Value : customerPhone);
                        insertOrder.Parameters.AddWithValue("@addr", shippingAddress);
                        insertOrder.Parameters.AddWithValue("@date", DateTime.Now);
                        insertOrder.Parameters.AddWithValue("@status", "Pending");
                        insertOrder.Parameters.AddWithValue("@total", total);
                        insertOrder.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? DBNull.Value : notes);

                        var orderIdObj = await insertOrder.ExecuteScalarAsync();
                        int orderId = Convert.ToInt32(orderIdObj);

                        foreach (var item in items)
                        {
                            var checkCmd = new SqlCommand("SELECT ISNULL(Quantity,0) FROM Products WHERE Id = @pid", conn, tran);
                            checkCmd.Parameters.AddWithValue("@pid", item.ProductId);
                            var currentObj = await checkCmd.ExecuteScalarAsync();
                            int currentQty = currentObj == null ? 0 : Convert.ToInt32(currentObj);

                            if (currentQty < item.Quantity)
                            {
                                throw new InvalidOperationException($"Insufficient stock for product {item.ProductName}");
                            }

                            var insertItem = new SqlCommand(@"INSERT INTO OrderItems 
                                (OrderId, ProductId, ProductName, Quantity, UnitPrice, Subtotal) 
                                VALUES (@oid, @pid, @pname, @qty, @price, @subtotal)", conn, tran);
                            insertItem.Parameters.AddWithValue("@oid", orderId);
                            insertItem.Parameters.AddWithValue("@pid", item.ProductId);
                            insertItem.Parameters.AddWithValue("@pname", item.ProductName);
                            insertItem.Parameters.AddWithValue("@qty", item.Quantity);
                            insertItem.Parameters.AddWithValue("@price", item.UnitPrice);
                            insertItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                            await insertItem.ExecuteNonQueryAsync();

                            var deductStock = new SqlCommand(
                                "UPDATE Products SET Quantity = Quantity - @qty WHERE Id = @pid AND Quantity >= @qty", 
                                conn, tran);
                            deductStock.Parameters.AddWithValue("@qty", item.Quantity);
                            deductStock.Parameters.AddWithValue("@pid", item.ProductId);
                            int rowsAffected = await deductStock.ExecuteNonQueryAsync();
                            
                            if (rowsAffected == 0)
                            {
                                throw new InvalidOperationException($"Failed to deduct stock for product {item.ProductName}");
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        return false;
                    }
                }
            }
        }

        /// <summary>
        /// Asynchronously updates the status of an order.
        /// </summary>
        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            using (var conn = DBConnection.GetConnection())
            {
                await conn.OpenAsync();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        var getStatus = new SqlCommand("SELECT Status FROM Orders WHERE Id = @id", conn, tran);
                        getStatus.Parameters.AddWithValue("@id", orderId);
                        var currentStatus = (await getStatus.ExecuteScalarAsync())?.ToString();

                        if (newStatus == "Cancelled" && currentStatus != "Cancelled")
                        {
                            var getItems = new SqlCommand("SELECT ProductId, Quantity FROM OrderItems WHERE OrderId = @oid", conn, tran);
                            getItems.Parameters.AddWithValue("@oid", orderId);
                            var itemsToRestore = new List<(int ProductId, int Quantity)>();
                            
                            using (var reader = await getItems.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    itemsToRestore.Add((reader.GetInt32(0), reader.GetInt32(1)));
                                }
                            }

                            foreach (var item in itemsToRestore)
                            {
                                var restoreStock = new SqlCommand(
                                    "UPDATE Products SET Quantity = Quantity + @qty WHERE Id = @pid", 
                                    conn, tran);
                                restoreStock.Parameters.AddWithValue("@qty", item.Quantity);
                                restoreStock.Parameters.AddWithValue("@pid", item.ProductId);
                                await restoreStock.ExecuteNonQueryAsync();
                            }
                        }

                        var updateCmd = new SqlCommand("UPDATE Orders SET Status = @status WHERE Id = @id", conn, tran);
                        updateCmd.Parameters.AddWithValue("@status", newStatus);
                        updateCmd.Parameters.AddWithValue("@id", orderId);
                        int result = await updateCmd.ExecuteNonQueryAsync();

                        tran.Commit();
                        return result > 0;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        return false;
                    }
                }
            }
        }

        #endregion
    }
}
