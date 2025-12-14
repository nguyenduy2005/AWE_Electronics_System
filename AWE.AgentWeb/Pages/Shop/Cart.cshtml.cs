using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Shopping cart page.
    /// FR-03: Cart Management
    /// Optimized with async operations.
    /// </summary>
    [Authorize(Roles = "Customer")]
    public class CartModel : PageModel
    {
        private readonly CartBLL _cartBll = new CartBLL();

        public DataTable? CartItems { get; set; }
        public decimal CartTotal { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }

        private int GetCustomerId()
        {
            var claim = User.FindFirst("CustomerId");
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        public async Task OnGetAsync()
        {
            int customerId = GetCustomerId();
            CartItems = await _cartBll.GetCartItemsAsync(customerId);
            CartTotal = await _cartBll.GetCartTotalAsync(customerId);
            
            if (TempData["Message"] != null)
            {
                Message = TempData["Message"]?.ToString() ?? string.Empty;
                IsSuccess = TempData["IsSuccess"] as bool? ?? true;
            }
        }

        public async Task<IActionResult> OnPostUpdateQuantityAsync(int productId, int quantity)
        {
            int customerId = GetCustomerId();
            
            if (quantity <= 0)
            {
                await _cartBll.RemoveFromCartAsync(customerId, productId);
                TempData["Message"] = "Product removed from cart.";
            }
            else
            {
                var result = await _cartBll.UpdateCartItemAsync(customerId, productId, quantity);
                TempData["Message"] = result.Message;
                TempData["IsSuccess"] = result.Success;
                return RedirectToPage();
            }
            TempData["IsSuccess"] = true;
            
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int productId)
        {
            int customerId = GetCustomerId();
            var result = await _cartBll.RemoveFromCartAsync(customerId, productId);
            TempData["Message"] = result.Message;
            TempData["IsSuccess"] = result.Success;
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearAsync()
        {
            int customerId = GetCustomerId();
            await _cartBll.ClearCartAsync(customerId);
            TempData["Message"] = "Cart cleared.";
            TempData["IsSuccess"] = true;
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostQuickAddAsync(int productId, int quantity = 1)
        {
            int customerId = GetCustomerId();
            var result = await _cartBll.AddToCartAsync(customerId, productId, quantity);
            TempData["Message"] = result.Message;
            TempData["IsSuccess"] = result.Success;
            return RedirectToPage("/Shop/Cart");
        }
    }
}
