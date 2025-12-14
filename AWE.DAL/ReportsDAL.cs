using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AWE.DAL
{
    public class ReportsDAL
    {
        /// <summary>
        /// Gets sales summary by date range.
        /// </summary>
        public DataTable GetSalesByDateRange(DateTime from, DateTime to)
        {
            // Using Orders table for sales data
            const string sql = @"SELECT CAST(OrderDate AS DATE) AS SaleDate, 
                                COUNT(*) AS TotalOrders, 
                                SUM(TotalAmount) AS TotalAmount 
                                FROM Orders 
                                WHERE OrderDate >= @from AND OrderDate <= @to 
                                GROUP BY CAST(OrderDate AS DATE) 
                                ORDER BY SaleDate";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Gets top N best-selling products.
        /// </summary>
        public DataTable GetTopSellingProducts(int topN = 5)
        {
            string sql = $@"SELECT TOP {topN} p.Id, p.Name, 
                           ISNULL(SUM(oi.Quantity), 0) AS TotalSold,
                           ISNULL(SUM(oi.Subtotal), 0) AS TotalRevenue
                           FROM Products p
                           LEFT JOIN OrderItems oi ON p.Id = oi.ProductId
                           GROUP BY p.Id, p.Name
                           ORDER BY TotalSold DESC";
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
        /// Gets products with low stock (below threshold).
        /// </summary>
        public DataTable GetLowStockProducts(int threshold = 10)
        {
            const string sql = @"SELECT Id, Name, Price, Quantity 
                                FROM Products 
                                WHERE Quantity < @threshold 
                                ORDER BY Quantity ASC";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@threshold", threshold);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Gets basic statistics summary for dashboard.
        /// </summary>
        public DataTable GetBasicStatistics()
        {
            const string sql = @"SELECT 
                (SELECT COUNT(*) FROM Products) AS TotalProducts,
                (SELECT ISNULL(SUM(Quantity), 0) FROM Products) AS TotalInventory,
                (SELECT COUNT(*) FROM Products WHERE Quantity < 10) AS LowStockCount,
                (SELECT COUNT(*) FROM Orders) AS TotalOrders,
                (SELECT COUNT(*) FROM Orders WHERE Status = 'Pending') AS PendingOrders,
                (SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE Status != 'Cancelled') AS TotalRevenue,
                (SELECT COUNT(*) FROM Deliveries) AS TotalDeliveries,
                (SELECT COUNT(*) FROM Receipts) AS TotalReceipts";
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
        /// Gets monthly sales summary.
        /// </summary>
        public DataTable GetMonthlySalesSummary(int year)
        {
            const string sql = @"SELECT MONTH(OrderDate) AS Month, 
                                COUNT(*) AS TotalOrders, 
                                ISNULL(SUM(TotalAmount), 0) AS TotalRevenue
                                FROM Orders 
                                WHERE YEAR(OrderDate) = @year AND Status != 'Cancelled'
                                GROUP BY MONTH(OrderDate) 
                                ORDER BY Month";
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@year", year);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Gets inventory value summary.
        /// </summary>
        public DataTable GetInventoryValueSummary()
        {
            const string sql = @"SELECT Id, Name, Price, Quantity, 
                                (Price * Quantity) AS TotalValue
                                FROM Products 
                                ORDER BY TotalValue DESC";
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
    }
}
