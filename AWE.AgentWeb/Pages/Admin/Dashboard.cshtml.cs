using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using AWE.AgentWeb.Services;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class DashboardModel : PageModel
    {
        private readonly CachedProductService _cachedService;
        private readonly OrderBLL _orderBll = new OrderBLL();

        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int TotalCustomers { get; set; }

        public DashboardModel(CachedProductService cachedService)
        {
            _cachedService = cachedService;
        }

        public void OnGet()
        {
            try
            {
                // Use cached statistics for better performance
                var stats = _cachedService.GetBasicStatistics();
                if (stats != null && stats.Rows.Count > 0)
                {
                    TotalProducts = stats.Rows[0]["TotalProducts"] != DBNull.Value 
                        ? Convert.ToInt32(stats.Rows[0]["TotalProducts"]) : 0;
                    TotalOrders = stats.Rows[0]["TotalOrders"] != DBNull.Value 
                        ? Convert.ToInt32(stats.Rows[0]["TotalOrders"]) : 0;
                    PendingOrders = stats.Rows[0]["PendingOrders"] != DBNull.Value 
                        ? Convert.ToInt32(stats.Rows[0]["PendingOrders"]) : 0;
                }
            }
            catch
            {
                TotalProducts = 0;
                TotalOrders = 0;
                PendingOrders = 0;
                TotalCustomers = 0;
            }
        }
    }
}
