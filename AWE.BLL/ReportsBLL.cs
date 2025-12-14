using System;
using System.Data;
using AWE.DAL;

namespace AWE.BLL
{
    /// <summary>
    /// Business Logic Layer for Reports and Statistics.
    /// Provides methods for generating various business reports.
    /// </summary>
    public class ReportsBLL
    {
        private readonly ReportsDAL _dal = new ReportsDAL();

        /// <summary>
        /// Gets sales summary for a date range.
        /// </summary>
        public DataTable GetSalesByDateRange(DateTime from, DateTime to) 
            => _dal.GetSalesByDateRange(from, to);

        /// <summary>
        /// Gets top N best-selling products.
        /// FR-07: Agent can view basic statistics like "Top 5 Best-Selling Products".
        /// </summary>
        public DataTable GetTopSellingProducts(int topN = 5) 
            => _dal.GetTopSellingProducts(topN);

        /// <summary>
        /// Gets products with low stock.
        /// </summary>
        public DataTable GetLowStockProducts(int threshold = 10) 
            => _dal.GetLowStockProducts(threshold);

        /// <summary>
        /// Gets basic statistics for dashboard.
        /// FR-07: Provides summary statistics for agent viewing.
        /// </summary>
        public DataTable GetBasicStatistics() 
            => _dal.GetBasicStatistics();

        /// <summary>
        /// Gets monthly sales summary for a specific year.
        /// </summary>
        public DataTable GetMonthlySalesSummary(int year) 
            => _dal.GetMonthlySalesSummary(year);

        /// <summary>
        /// Gets inventory value summary.
        /// </summary>
        public DataTable GetInventoryValueSummary() 
            => _dal.GetInventoryValueSummary();

        /// <summary>
        /// Validates date range for reports.
        /// </summary>
        public bool ValidateDateRange(DateTime from, DateTime to)
        {
            return from <= to && to <= DateTime.Now.AddDays(1);
        }

        /// <summary>
        /// Gets comprehensive dashboard data.
        /// </summary>
        public (DataTable Stats, DataTable TopProducts, DataTable LowStock) GetDashboardData()
        {
            var stats = GetBasicStatistics();
            var topProducts = GetTopSellingProducts(5);
            var lowStock = GetLowStockProducts(10);
            return (stats, topProducts, lowStock);
        }
    }
}
