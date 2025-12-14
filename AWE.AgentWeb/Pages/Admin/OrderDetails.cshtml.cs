using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class OrderDetailsModel : PageModel
    {
        private readonly OrderBLL _orderBll = new OrderBLL();

        public DataRow? Order { get; set; }
        public DataTable? OrderItems { get; set; }
        public string[] ValidStatuses { get; set; } = Array.Empty<string>();
        public string Message { get; set; } = string.Empty;

        public IActionResult OnGet(int id)
        {
            ValidStatuses = _orderBll.GetValidStatuses();
            Order = _orderBll.GetOrderById(id);
            
            if (Order == null)
                return NotFound();

            OrderItems = _orderBll.GetOrderItems(id);
            return Page();
        }

        public IActionResult OnPostUpdateStatus(int id, string status)
        {
            var result = _orderBll.UpdateOrderStatus(id, status);
            TempData["Message"] = result.Success ? "Status updated successfully!" : result.Message;
            TempData["IsSuccess"] = result.Success;
            return RedirectToPage(new { id });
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
