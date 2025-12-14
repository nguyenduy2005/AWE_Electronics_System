using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;
using System.Text;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class ReportsModel : PageModel
    {
        private readonly ReportsBLL _reportsBll = new ReportsBLL();
        private readonly ProductBLL _productBll = new ProductBLL();
        private readonly OrderBLL _orderBll = new OrderBLL();

        public DataTable? Statistics { get; set; }
        public DataTable? TopProducts { get; set; }
        public DataTable? LowStockProducts { get; set; }

        public int TotalProducts { get; set; }
        public int TotalInventory { get; set; }
        public int LowStockCount { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalDeliveries { get; set; }
        public int TotalReceipts { get; set; }

        public void OnGet()
        {
            LoadData();
        }

        private void LoadData()
        {
            var dashboardData = _reportsBll.GetDashboardData();
            Statistics = dashboardData.Stats;
            TopProducts = dashboardData.TopProducts;
            LowStockProducts = dashboardData.LowStock;

            if (Statistics != null && Statistics.Rows.Count > 0)
            {
                var row = Statistics.Rows[0];
                TotalProducts = row["TotalProducts"] != DBNull.Value ? Convert.ToInt32(row["TotalProducts"]) : 0;
                TotalInventory = row["TotalInventory"] != DBNull.Value ? Convert.ToInt32(row["TotalInventory"]) : 0;
                LowStockCount = row["LowStockCount"] != DBNull.Value ? Convert.ToInt32(row["LowStockCount"]) : 0;
                TotalOrders = row["TotalOrders"] != DBNull.Value ? Convert.ToInt32(row["TotalOrders"]) : 0;
                PendingOrders = row["PendingOrders"] != DBNull.Value ? Convert.ToInt32(row["PendingOrders"]) : 0;
                TotalRevenue = row["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(row["TotalRevenue"]) : 0;
                TotalDeliveries = row["TotalDeliveries"] != DBNull.Value ? Convert.ToInt32(row["TotalDeliveries"]) : 0;
                TotalReceipts = row["TotalReceipts"] != DBNull.Value ? Convert.ToInt32(row["TotalReceipts"]) : 0;
            }
        }

        public IActionResult OnGetExportProducts()
        {
            var products = _productBll.GetAllProducts();
            var csv = ExportToCsv(products, "Danh sách s?n ph?m");
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"Products_{DateTime.Now:yyyyMMdd}.csv");
        }

        public IActionResult OnGetExportOrders()
        {
            var orders = _orderBll.GetAllOrders();
            var csv = ExportToCsv(orders, "Danh sách ðõn hàng");
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"Orders_{DateTime.Now:yyyyMMdd}.csv");
        }

        public IActionResult OnGetExportLowStock()
        {
            LoadData();
            if (LowStockProducts == null) return NotFound();
            var csv = ExportToCsv(LowStockProducts, "S?n ph?m s?p h?t hàng");
            return File(Encoding.UTF8.GetBytes(csv), "text/csv", $"LowStock_{DateTime.Now:yyyyMMdd}.csv");
        }

        private string ExportToCsv(DataTable table, string title)
        {
            var sb = new StringBuilder();
            sb.Append('\uFEFF');
            sb.AppendLine($"# {title}");
            sb.AppendLine($"# Xu?t ngày: {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine();

            var headers = new List<string>();
            foreach (DataColumn col in table.Columns)
                headers.Add(EscapeCsv(col.ColumnName));
            sb.AppendLine(string.Join(",", headers));

            foreach (DataRow row in table.Rows)
            {
                var values = new List<string>();
                foreach (DataColumn col in table.Columns)
                    values.Add(EscapeCsv(row[col]?.ToString() ?? ""));
                sb.AppendLine(string.Join(",", values));
            }
            return sb.ToString();
        }

        private string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
