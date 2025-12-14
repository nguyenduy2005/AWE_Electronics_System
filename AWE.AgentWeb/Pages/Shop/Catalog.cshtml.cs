using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AWE.BLL;
using System.Data;

namespace AWE.AgentWeb.Pages.Shop
{
    /// <summary>
    /// Product catalog page with search and filter.
    /// FR-02: Browse Catalogue with Search and Filter
    /// Optimized with server-side pagination and async operations.
    /// </summary>
    public class CatalogModel : PageModel
    {
        private readonly ProductBLL _productBll = new ProductBLL();
        private const int DefaultPageSize = 12;

        public DataTable? Products { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public string Search { get; set; } = string.Empty;
        
        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }
        
        [BindProperty(SupportsGet = true)]
        public bool InStockOnly { get; set; } = true;
        
        [BindProperty(SupportsGet = true)]
        public string Sort { get; set; } = string.Empty;

        // Pagination
        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; } = DefaultPageSize;

        public async Task OnGetAsync()
        {
            if (CurrentPage < 1) CurrentPage = 1;

            // Parse sort parameter
            string? sortColumn = null;
            bool sortAsc = true;
            if (!string.IsNullOrEmpty(Sort))
            {
                switch (Sort)
                {
                    case "price_asc":
                        sortColumn = "Price";
                        sortAsc = true;
                        break;
                    case "price_desc":
                        sortColumn = "Price";
                        sortAsc = false;
                        break;
                    case "name_asc":
                        sortColumn = "Name";
                        sortAsc = true;
                        break;
                    case "name_desc":
                        sortColumn = "Name";
                        sortAsc = false;
                        break;
                }
            }

            // Use async server-side pagination - only fetch what we need
            var (products, totalCount) = await _productBll.GetProductsFilteredPagedAsync(
                Search, MinPrice, MaxPrice, InStockOnly,
                CurrentPage, PageSize, sortColumn, sortAsc);

            Products = products;
            TotalItems = totalCount;
            TotalPages = (int)Math.Ceiling((double)TotalItems / PageSize);
            
            if (CurrentPage > TotalPages && TotalPages > 0) 
            {
                CurrentPage = TotalPages;
                // Re-fetch with corrected page
                (Products, TotalItems) = await _productBll.GetProductsFilteredPagedAsync(
                    Search, MinPrice, MaxPrice, InStockOnly,
                    CurrentPage, PageSize, sortColumn, sortAsc);
            }
        }
    }
}
