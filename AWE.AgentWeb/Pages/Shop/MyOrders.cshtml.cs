using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Customer order history page.
    /// Optimized with async operations.
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class MyOrdersModel : PageModel
    {
        private readonly OrderBLL _orderBll = new OrderBLL();

        public DataTable? Orders { get; set; }

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public async Task OnGetAsync()
        {
            int customerId = GetCustomerId();
            Orders = await _orderBll.GetCustomerOrdersAsync(customerId);
        }
    }
}
