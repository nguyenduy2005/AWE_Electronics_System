using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    /// <summary>
    /// Data Access Layer for Shopping Cart management.
    /// </summary>
    public class CartDAL
    {
        /// <summary>
        /// Gets all cart items for a customer.
        /// </summary>
        public DataTable GetCartItems(int customerId)
        {
            const string sql = @"SELECT c.Id, c.ProductId, c.Quantity, c.AddedAt,
                                p.Name AS ProductName, p.Price, p.Quantity AS StockQuantity,
                                (c.Quantity * p.Price) AS Subtotal
                                FROM CartItems c
                                INNER JOIN Products p ON c.ProductId = p.Id
                                WHERE c.CustomerId = @customerId
                                ORDER BY c.AddedAt DESC";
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
        /// Adds a product to the cart or updates quantity if exists.
        /// </summary>
        public bool AddToCart(int customerId, int productId, int quantity)
        {
            if (quantity <= 0) return false;

            // Use MERGE to insert or update
            const string sql = @"
                MERGE CartItems AS target
                USING (SELECT @customerId AS CustomerId, @productId AS ProductId) AS source
                ON target.CustomerId = source.CustomerId AND target.ProductId = source.ProductId
                WHEN MATCHED THEN
                    UPDATE SET Quantity = target.Quantity + @qty, AddedAt = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (CustomerId, ProductId, Quantity, AddedAt)
                    VALUES (@customerId, @productId, @qty, GETDATE());";

            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@qty", quantity);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Updates cart item quantity.
        /// </summary>
        public bool UpdateCartItemQuantity(int customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                return RemoveFromCart(customerId, productId);

            const string sql = "UPDATE CartItems SET Quantity = @qty WHERE CustomerId = @customerId AND ProductId = @productId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Removes an item from the cart.
        /// </summary>
        public bool RemoveFromCart(int customerId, int productId)
        {
            const string sql = "DELETE FROM CartItems WHERE CustomerId = @customerId AND ProductId = @productId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Clears all items from a customer's cart.
        /// </summary>
        public bool ClearCart(int customerId)
        {
            const string sql = "DELETE FROM CartItems WHERE CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
        }

        /// <summary>
        /// Gets the total number of items in the cart.
        /// </summary>
        public int GetCartItemCount(int customerId)
        {
            const string sql = "SELECT ISNULL(SUM(Quantity), 0) FROM CartItems WHERE CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        /// <summary>
        /// Gets the cart total amount.
        /// </summary>
        public decimal GetCartTotal(int customerId)
        {
            const string sql = @"SELECT ISNULL(SUM(c.Quantity * p.Price), 0) 
                                FROM CartItems c 
                                INNER JOIN Products p ON c.ProductId = p.Id 
                                WHERE c.CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        #region Async Methods for Web Performance

        /// <summary>
        /// Asynchronously gets all cart items for a customer.
        /// </summary>
        public async Task<DataTable> GetCartItemsAsync(int customerId)
        {
            const string sql = @"SELECT c.Id, c.ProductId, c.Quantity, c.AddedAt,
                                p.Name AS ProductName, p.Price, p.Quantity AS StockQuantity,
                                (c.Quantity * p.Price) AS Subtotal
                                FROM CartItems c
                                INNER JOIN Products p ON c.ProductId = p.Id
                                WHERE c.CustomerId = @customerId
                                ORDER BY c.AddedAt DESC";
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
        /// Asynchronously adds a product to the cart or updates quantity if exists.
        /// </summary>
        public async Task<bool> AddToCartAsync(int customerId, int productId, int quantity)
        {
            if (quantity <= 0) return false;

            const string sql = @"
                MERGE CartItems AS target
                USING (SELECT @customerId AS CustomerId, @productId AS ProductId) AS source
                ON target.CustomerId = source.CustomerId AND target.ProductId = source.ProductId
                WHEN MATCHED THEN
                    UPDATE SET Quantity = target.Quantity + @qty, AddedAt = GETDATE()
                WHEN NOT MATCHED THEN
                    INSERT (CustomerId, ProductId, Quantity, AddedAt)
                    VALUES (@customerId, @productId, @qty, GETDATE());";

            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@qty", quantity);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        /// <summary>
        /// Asynchronously updates cart item quantity.
        /// </summary>
        public async Task<bool> UpdateCartItemQuantityAsync(int customerId, int productId, int quantity)
        {
            if (quantity <= 0)
                return await RemoveFromCartAsync(customerId, productId);

            const string sql = "UPDATE CartItems SET Quantity = @qty WHERE CustomerId = @customerId AND ProductId = @productId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        /// <summary>
        /// Asynchronously removes an item from the cart.
        /// </summary>
        public async Task<bool> RemoveFromCartAsync(int customerId, int productId)
        {
            const string sql = "DELETE FROM CartItems WHERE CustomerId = @customerId AND ProductId = @productId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                cmd.Parameters.AddWithValue("@productId", productId);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        /// <summary>
        /// Asynchronously clears all items from a customer's cart.
        /// </summary>
        public async Task<bool> ClearCartAsync(int customerId)
        {
            const string sql = "DELETE FROM CartItems WHERE CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
        }

        /// <summary>
        /// Asynchronously gets the total number of items in the cart.
        /// </summary>
        public async Task<int> GetCartItemCountAsync(int customerId)
        {
            const string sql = "SELECT ISNULL(SUM(Quantity), 0) FROM CartItems WHERE CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        /// <summary>
        /// Asynchronously gets the cart total amount.
        /// </summary>
        public async Task<decimal> GetCartTotalAsync(int customerId)
        {
            const string sql = @"SELECT ISNULL(SUM(c.Quantity * p.Price), 0) 
                                FROM CartItems c 
                                INNER JOIN Products p ON c.ProductId = p.Id 
                                WHERE c.CustomerId = @customerId";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@customerId", customerId);
                await conn.OpenAsync();
                var result = await cmd.ExecuteScalarAsync();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        #endregion
    }
}
