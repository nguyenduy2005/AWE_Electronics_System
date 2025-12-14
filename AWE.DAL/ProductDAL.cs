using System.Data;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    public class ProductDAL
    {
        public DataTable GetAllProducts()
        {
            const string sql = "SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products";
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

        public DataRow? GetProductById(int id)
        {
            const string sql = "SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products WHERE Id = @id";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                da.Fill(dt);
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Searches products by keyword (name match).
        /// </summary>
        public DataTable GetProductsBySearch(string keyword)
        {
            const string sql = @"SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products 
                                WHERE Name LIKE @keyword ORDER BY Name";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Gets products with optional filtering.
        /// </summary>
        public DataTable GetProductsFiltered(string? keyword = null, decimal? minPrice = null, 
            decimal? maxPrice = null, bool? inStockOnly = null)
        {
            var sql = @"SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products WHERE 1=1";
            
            if (!string.IsNullOrEmpty(keyword))
                sql += " AND Name LIKE @keyword";
            if (minPrice.HasValue)
                sql += " AND Price >= @minPrice";
            if (maxPrice.HasValue)
                sql += " AND Price <= @maxPrice";
            if (inStockOnly == true)
                sql += " AND Quantity > 0";
            
            sql += " ORDER BY Name";

            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (!string.IsNullOrEmpty(keyword))
                    cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
                if (minPrice.HasValue)
                    cmd.Parameters.AddWithValue("@minPrice", minPrice.Value);
                if (maxPrice.HasValue)
                    cmd.Parameters.AddWithValue("@maxPrice", maxPrice.Value);
                
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Gets products with optional filtering and server-side pagination.
        /// </summary>
        public (DataTable Products, int TotalCount) GetProductsFilteredPaged(
            string? keyword = null, decimal? minPrice = null, 
            decimal? maxPrice = null, bool? inStockOnly = null,
            int page = 1, int pageSize = 12, string? sortColumn = null, bool sortAsc = true)
        {
            var whereClause = "WHERE 1=1";
            
            if (!string.IsNullOrEmpty(keyword))
                whereClause += " AND Name LIKE @keyword";
            if (minPrice.HasValue)
                whereClause += " AND Price >= @minPrice";
            if (maxPrice.HasValue)
                whereClause += " AND Price <= @maxPrice";
            if (inStockOnly == true)
                whereClause += " AND Quantity > 0";

            // Validate sort column to prevent SQL injection
            var validSortColumns = new[] { "Name", "Price", "Quantity", "Id" };
            var orderBy = "ORDER BY Name";
            if (!string.IsNullOrEmpty(sortColumn) && validSortColumns.Contains(sortColumn, StringComparer.OrdinalIgnoreCase))
            {
                orderBy = $"ORDER BY {sortColumn} {(sortAsc ? "ASC" : "DESC")}";
            }

            int offset = (page - 1) * pageSize;

            // Count query
            var countSql = $"SELECT COUNT(*) FROM Products {whereClause}";
            
            // Data query with pagination
            var dataSql = $@"SELECT Id, Name, Price, Quantity, ImageUrl, Description 
                            FROM Products {whereClause} 
                            {orderBy}
                            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            var dt = new DataTable();
            int totalCount = 0;

            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();

                // Get total count
                using (var countCmd = new SqlCommand(countSql, conn))
                {
                    AddFilterParameters(countCmd, keyword, minPrice, maxPrice);
                    totalCount = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                // Get paged data
                using (var cmd = new SqlCommand(dataSql, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    AddFilterParameters(cmd, keyword, minPrice, maxPrice);
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    da.Fill(dt);
                }
            }

            return (dt, totalCount);
        }

        private void AddFilterParameters(SqlCommand cmd, string? keyword, decimal? minPrice, decimal? maxPrice)
        {
            if (!string.IsNullOrEmpty(keyword))
                cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
            if (minPrice.HasValue)
                cmd.Parameters.AddWithValue("@minPrice", minPrice.Value);
            if (maxPrice.HasValue)
                cmd.Parameters.AddWithValue("@maxPrice", maxPrice.Value);
        }

        public bool InsertProduct(string name, decimal price, int quantity, string? imageUrl = null, string? description = null)
        {
            const string sql = "INSERT INTO Products (Name, Price, Quantity, ImageUrl, Description) VALUES (@name, @price, @qty, @imageUrl, @description)";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@imageUrl", (object?)imageUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@description", (object?)description ?? DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateProduct(int id, string name, decimal price, int quantity, string? imageUrl = null, string? description = null)
        {
            const string sql = "UPDATE Products SET Name = @name, Price = @price, Quantity = @qty, ImageUrl = @imageUrl, Description = @description WHERE Id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@imageUrl", (object?)imageUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@description", (object?)description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Updates only the quantity of a product.
        /// </summary>
        public bool UpdateProductQuantity(int id, int quantity)
        {
            const string sql = "UPDATE Products SET Quantity = @qty WHERE Id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>
        /// Updates only the image URL of a product.
        /// </summary>
        public bool UpdateProductImage(int id, string? imageUrl)
        {
            const string sql = "UPDATE Products SET ImageUrl = @imageUrl WHERE Id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@imageUrl", (object?)imageUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteProduct(int id)
        {
            const string sql = "DELETE FROM Products WHERE Id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        #region Async Methods for Web Performance

        /// <summary>
        /// Asynchronously retrieves all products from the database.
        /// </summary>
        public async Task<DataTable> GetAllProductsAsync()
        {
            const string sql = "SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products";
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
        /// Asynchronously retrieves a product by ID.
        /// </summary>
        public async Task<DataRow?> GetProductByIdAsync(int id)
        {
            const string sql = "SELECT Id, Name, Price, Quantity, ImageUrl, Description FROM Products WHERE Id = @id";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    dt.Load(reader);
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Asynchronously gets products with filtering and server-side pagination.
        /// </summary>
        public async Task<(DataTable Products, int TotalCount)> GetProductsFilteredPagedAsync(
            string? keyword = null, decimal? minPrice = null, 
            decimal? maxPrice = null, bool? inStockOnly = null,
            int page = 1, int pageSize = 12, string? sortColumn = null, bool sortAsc = true)
        {
            var whereClause = "WHERE 1=1";
            
            if (!string.IsNullOrEmpty(keyword))
                whereClause += " AND Name LIKE @keyword";
            if (minPrice.HasValue)
                whereClause += " AND Price >= @minPrice";
            if (maxPrice.HasValue)
                whereClause += " AND Price <= @maxPrice";
            if (inStockOnly == true)
                whereClause += " AND Quantity > 0";

            var validSortColumns = new[] { "Name", "Price", "Quantity", "Id" };
            var orderBy = "ORDER BY Name";
            if (!string.IsNullOrEmpty(sortColumn) && validSortColumns.Contains(sortColumn, StringComparer.OrdinalIgnoreCase))
            {
                orderBy = $"ORDER BY {sortColumn} {(sortAsc ? "ASC" : "DESC")}";
            }

            int offset = (page - 1) * pageSize;

            var countSql = $"SELECT COUNT(*) FROM Products {whereClause}";
            var dataSql = $@"SELECT Id, Name, Price, Quantity, ImageUrl, Description 
                             FROM Products {whereClause} 
                             {orderBy}
                             OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            var dt = new DataTable();
            int totalCount = 0;

            using (var conn = DBConnection.GetConnection())
            {
                await conn.OpenAsync();

                using (var countCmd = new SqlCommand(countSql, conn))
                {
                    AddFilterParameters(countCmd, keyword, minPrice, maxPrice);
                    var result = await countCmd.ExecuteScalarAsync();
                    totalCount = Convert.ToInt32(result);
                }

                using (var cmd = new SqlCommand(dataSql, conn))
                {
                    AddFilterParameters(cmd, keyword, minPrice, maxPrice);
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return (dt, totalCount);
        }

        #endregion
    }
}
