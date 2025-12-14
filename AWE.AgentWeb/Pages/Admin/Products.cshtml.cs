using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Admin
{
    [Authorize(Roles = "Agent")]
    public class ProductsModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();
        private const int DefaultPageSize = 12;

        public DataTable? Products { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string SearchKeyword { get; set; } = string.Empty;
        
        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public bool InStockOnly { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; } = DefaultPageSize;
        
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }

        public void OnGet()
        {
            if (TempData["Message"] != null)
            {
                Message = TempData["Message"]?.ToString() ?? string.Empty;
                IsSuccess = TempData["IsSuccess"] as bool? ?? false;
            }

            bool hasFilters = !string.IsNullOrEmpty(SearchKeyword) || MinPrice.HasValue || MaxPrice.HasValue || InStockOnly;
            
            DataTable allProducts = hasFilters 
                ? _productBll.GetProductsFiltered(SearchKeyword, MinPrice, MaxPrice, InStockOnly)
                : _productBll.GetAllProducts();

            TotalItems = allProducts.Rows.Count;
            TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize);
            
            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Products = GetPagedData(allProducts, CurrentPage, PageSize);
        }

        private DataTable GetPagedData(DataTable source, int page, int pageSize)
        {
            var result = source.Clone();
            int startIndex = (page - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, source.Rows.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                result.ImportRow(source.Rows[i]);
            }
            return result;
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                bool ok = _productBll.DeleteProduct(id);
                TempData["Message"] = ok ? "Product deleted successfully!" : "Cannot delete product. It may be used in orders.";
                TempData["IsSuccess"] = ok;
            }
            catch (Exception)
            {
                TempData["Message"] = "Cannot delete product. It is used in existing orders or cart items.";
                TempData["IsSuccess"] = false;
            }
            return RedirectToPage(new { CurrentPage, SearchKeyword, MinPrice, MaxPrice, InStockOnly });
        }
    }
}
