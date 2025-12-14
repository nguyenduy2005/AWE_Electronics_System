using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Order detail page for customers.
    /// Optimized with async operations.
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class MyOrderDetailModel : PageModel
    {
        private readonly OrderBLL _orderBll = new OrderBLL();

        public DataRow? Order { get; set; }
        public DataTable? OrderItems { get; set; }

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            int customerId = GetCustomerId();
            Order = await _orderBll.GetOrderByIdAsync(id);

            if (Order == null)
            {
                return NotFound();
            }

            // Verify order belongs to this customer
            int orderCustomerId = Order["CustomerId"] != DBNull.Value ? Convert.ToInt32(Order["CustomerId"]) : 0;
            if (orderCustomerId != customerId)
            {
                return Forbid();
            }

            OrderItems = await _orderBll.GetOrderItemsAsync(id);
            return Page();
        }
    }
}
