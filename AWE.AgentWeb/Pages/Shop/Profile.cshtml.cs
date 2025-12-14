using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    [Authorize(Roles = "Customer")]
    public class ProfileModel : PageModel
    {
        private readonly CustomerBLL _customerBll = new CustomerBLL();

        public DataRow? Customer { get; set; }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string Address { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public void OnGet()
        {
            int customerId = GetCustomerId();
            Customer = _customerBll.GetCustomerById(customerId);

            if (Customer != null)
            {
                FullName = Customer["FullName"]?.ToString() ?? string.Empty;
                Phone = Customer["Phone"]?.ToString() ?? string.Empty;
                Address = Customer["Address"]?.ToString() ?? string.Empty;
            }
        }

        public IActionResult OnPost()
        {
            int customerId = GetCustomerId();

            if (string.IsNullOrWhiteSpace(FullName))
            {
                Message = "Full name is required.";
                IsSuccess = false;
                Customer = _customerBll.GetCustomerById(customerId);
                return Page();
            }

            var result = _customerBll.UpdateProfile(customerId, FullName, Phone, Address);
            Message = result.Message;
            IsSuccess = result.Success;

            Customer = _customerBll.GetCustomerById(customerId);
            return Page();
        }
    }
}
