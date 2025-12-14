using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class OrdersModel : PageModel
    {
        private readonly OrderBLL _orderBll = new OrderBLL();
        private const int DefaultPageSize = 10;

        public DataTable? Orders { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = string.Empty;

        public string[] ValidStatuses { get; set; } = Array.Empty<string>();
        
        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; } = DefaultPageSize;
        
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }

        public void OnGet()
        {
            ValidStatuses = _orderBll.GetValidStatuses();
            
            if (TempData["Message"] != null)
            {
                Message = TempData["Message"]?.ToString() ?? string.Empty;
                IsSuccess = TempData["IsSuccess"] as bool? ?? false;
            }
            
            DataTable allOrders = !string.IsNullOrEmpty(StatusFilter) && StatusFilter != "All"
                ? _orderBll.GetOrdersByStatus(StatusFilter)
                : _orderBll.GetAllOrders();

            TotalItems = allOrders.Rows.Count;
            TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize);
            
            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Orders = GetPagedData(allOrders, CurrentPage, PageSize);
        }

        private DataTable GetPagedData(DataTable source, int page, int pageSize)
        {
            var result = source.Clone();
            int startIndex = (page - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, source.Rows.Count);
            for (int i = startIndex; i < endIndex; i++)
                result.ImportRow(source.Rows[i]);
            return result;
        }

        public string GetStatusBadgeClass(string status) => status switch
        {
            "Pending" => "bg-warning text-dark",
            "Paid" => "bg-info",
            "Processing" => "bg-primary",
            "Shipped" => "bg-secondary",
            "Delivered" => "bg-success",
            "Cancelled" => "bg-danger",
            _ => "bg-secondary"
        };

        public string GetStatusText(string status) => status switch
        {
            "Pending" => "Pending",
            "Paid" => "Paid",
            "Processing" => "Processing",
            "Shipped" => "Shipped",
            "Delivered" => "Delivered",
            "Cancelled" => "Cancelled",
            _ => status
        };
    }
}
